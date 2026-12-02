#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ComponentSelectionDialog : BaseWindow, IComponentConnector
{
	private readonly UIApplication S8SnmSnNxiH;

	private readonly UIDocument QAYnmWDIQmr;

	private readonly Document Dp0nm81y9XB;

	private readonly int bDFnm5347Ri;

	private readonly ObservableCollection<CategoryItem> XQlnmu3cMjW = new ObservableCollection<CategoryItem>();

	private readonly ObservableCollection<ComponentSelectionItem> LFunm1A30UD = new ObservableCollection<ComponentSelectionItem>();

	private readonly List<ComponentSelectionItem> k75nm70RV0y = new List<ComponentSelectionItem>();

	private CollectionViewSource zgJnmOSgxej;

	private readonly List<string> FD1nmqYhJ79 = new List<string>();

	private Category KsOnmgmD5Cx;

	private string nZanmaMgQx5 = string.Empty;

	private string hjanmKMUsen = string.Empty;

	[CompilerGenerated]
	private List<ElementId> wTcnmEw0Mcj;

	private bool F7Dnm4VSW2L;

	internal static object eiUJXhhKHGlWaApnSVRE;

	public List<ElementId> SelectedElements
	{
		[CompilerGenerated]
		get
		{
			return wTcnmEw0Mcj;
		}
		[CompilerGenerated]
		private set
		{
			wTcnmEw0Mcj = value;
		}
	}

	public ComponentSelectionDialog(UIApplication uiapplication_1, int int_1)
	{
		try
		{
			S8SnmSnNxiH = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
			QAYnmWDIQmr = S8SnmSnNxiH.ActiveUIDocument ?? throw new InvalidOperationException(Strings.Common_Msg_NoRevitDocOpen);
			UIDocument qAYnmWDIQmr = QAYnmWDIQmr;
			object obj;
			if (qAYnmWDIQmr == null)
			{
				obj = null;
			}
			else
			{
				obj = qAYnmWDIQmr.Document;
				if (obj != null)
				{
					Dp0nm81y9XB = (Document)obj;
					bDFnm5347Ri = int_1;
					InitializeComponent();
					if (categoryListBox == null)
					{
						throw new InvalidOperationException("categoryListBox không được tìm thấy trong XAML.");
					}
					if (elementsDataGrid == null)
					{
						throw new InvalidOperationException("elementsDataGrid không được tìm thấy trong XAML.");
					}
					((ItemsControl)categoryListBox).ItemsSource = XQlnmu3cMjW;
					zgJnmOSgxej = new CollectionViewSource
					{
						Source = LFunm1A30UD
					};
					((ItemsControl)elementsDataGrid).ItemsSource = (IEnumerable)zgJnmOSgxej.View;
					ktAnmh7IO1j();
					return;
				}
			}
			throw new InvalidOperationException("Không tìm thấy Document.");
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			throw;
		}
	}

	private void ktAnmh7IO1j()
	{
		try
		{
			XQlnmu3cMjW.Clear();
			var array = new[]
			{
				new
				{
					BuiltIn = BuiltInCategory.OST_StructuralFraming,
					DisplayName = "Structural Framing (Beams)"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_StructuralColumns,
					DisplayName = "Structural Columns"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_StructuralFoundation,
					DisplayName = "Foundations"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_Floors,
					DisplayName = "Floors"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_Walls,
					DisplayName = "Walls"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_GenericModel,
					DisplayName = "Generic Models"
				},
				new
				{
					BuiltIn = BuiltInCategory.OST_Rebar,
					DisplayName = "Structural Rebar"
				}
			};
			foreach (var anon in array)
			{
				try
				{
					Category category = Category.GetCategory(Dp0nm81y9XB, anon.BuiltIn);
					if (category != null)
					{
						XQlnmu3cMjW.Add(new CategoryItem
						{
							Category = category,
							Name = anon.DisplayName
						});
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void IL6nmwJbhkA(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (((Selector)categoryListBox)?.SelectedItem is CategoryItem categoryItem2)
			{
				KsOnmgmD5Cx = categoryItem2.Category;
				YqPnmQYQjd3();
				return;
			}
			KsOnmgmD5Cx = null;
			LFunm1A30UD.Clear();
			k75nm70RV0y.Clear();
			FD1nmqYhJ79.Clear();
			Fbinm2ua4Vb();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void YqPnmQYQjd3()
	{
		if (KsOnmgmD5Cx == null)
		{
			return;
		}
		try
		{
			LFunm1A30UD.Clear();
			k75nm70RV0y.Clear();
			FD1nmqYhJ79.Clear();
			List<Element> list = new FilteredElementCollector(Dp0nm81y9XB).OfCategoryId(KsOnmgmD5Cx.Id).WhereElementIsNotElementType().ToElements()
				.ToList();
			if (list.Count != 0)
			{
				Element element = list.First();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (Parameter parameter7 in element.Parameters)
				{
					if (parameter7?.Definition != null && !string.IsNullOrEmpty(parameter7.Definition.Name))
					{
						hashSet.Add(parameter7.Definition.Name);
					}
				}
				Element element2 = Dp0nm81y9XB.GetElement(element.GetTypeId());
				if (element2 != null)
				{
					foreach (Parameter parameter8 in element2.Parameters)
					{
						if (parameter8?.Definition != null && !string.IsNullOrEmpty(parameter8.Definition.Name))
						{
							hashSet.Add(parameter8.Definition.Name);
						}
					}
				}
				FD1nmqYhJ79.AddRange(hashSet.OrderBy((string p) => p));
				Fbinm2ua4Vb();
				foreach (Element item2 in list)
				{
					try
					{
						Parameter parameter3 = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						string text = ((parameter3 == null || !parameter3.HasValue) ? string.Empty : parameter3.AsString());
						string text2 = string.Empty;
						Parameter parameter4 = item2.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? item2.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
						if (parameter4 != null && parameter4.HasValue)
						{
							text2 = parameter4.AsValueString();
							if (string.IsNullOrEmpty(text2))
							{
								text2 = parameter4.AsString();
							}
						}
						if (!string.IsNullOrEmpty(text2) || !(item2.LevelId != ElementId.InvalidElementId))
						{
							goto IL_023f;
						}
						Element element3 = Dp0nm81y9XB.GetElement(item2.LevelId);
						object obj;
						if (element3 == null)
						{
							obj = null;
						}
						else
						{
							obj = element3.Name;
							if (obj != null)
							{
								goto IL_032a;
							}
						}
						obj = string.Empty;
						goto IL_032a;
						IL_032a:
						text2 = (string)obj;
						goto IL_023f;
						IL_02c8:
						ComponentSelectionItem componentSelectionItem;
						object obj2;
						componentSelectionItem.TypeName = (string)obj2;
						componentSelectionItem.CodeDisplay = text ?? string.Empty;
						string text3;
						componentSelectionItem.Dimensions = text3 ?? string.Empty;
						double volume;
						componentSelectionItem.Volume = volume;
						componentSelectionItem.LevelName = text2 ?? string.Empty;
						string text4;
						componentSelectionItem.BaseLevelName = text4 ?? string.Empty;
						ComponentSelectionItem item = componentSelectionItem;
						LFunm1A30UD.Add(item);
						k75nm70RV0y.Add(item);
						continue;
						IL_023f:
						text4 = string.Empty;
						Parameter parameter5 = item2.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
						if (parameter5 != null && parameter5.HasValue)
						{
							text4 = parameter5.AsValueString();
						}
						if (string.IsNullOrEmpty(text4))
						{
							text4 = text2;
						}
						text3 = ElementDimensionHelper.xfqse9vYrgu(item2);
						volume = ElementDimensionHelper.tgcseLGj8pb(item2);
						componentSelectionItem = new ComponentSelectionItem
						{
							Element = item2,
							ElementId = item2.Id,
							Mark = (text ?? string.Empty)
						};
						Parameter parameter6 = item2.get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM);
						if (parameter6 != null)
						{
							obj2 = parameter6.AsValueString();
							if (obj2 != null)
							{
								goto IL_02c8;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = item2.GetType().Name;
						goto IL_02c8;
					}
					catch (Exception ex)
					{
						Trace.WriteLine($"[ComponentSelectionDialog] Error processing element {item2.Id}: {ex.Message}");
					}
				}
				CollectionViewSource collectionViewSource = zgJnmOSgxej;
				if (collectionViewSource != null)
				{
					collectionViewSource.View.Refresh();
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_NoElementInCategory, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void sownm6H49Z4(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)groupLevel1ComboBox)?.SelectedItem is ComboBoxItem { Content: var content }))
		{
			return;
		}
		object obj;
		if (content == null)
		{
			obj = null;
		}
		else
		{
			obj = content.ToString();
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		obj = string.Empty;
		goto IL_0025;
		IL_0025:
		string text = (string)obj;
		nZanmaMgQx5 = ((text == "(Không nhóm)") ? string.Empty : text);
	}

	private void ujFnmr7FbJ5(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)groupLevel2ComboBox)?.SelectedItem is ComboBoxItem { Content: var content }))
		{
			return;
		}
		object obj;
		if (content == null)
		{
			obj = null;
		}
		else
		{
			obj = content.ToString();
			if (obj != null)
			{
				goto IL_0028;
			}
		}
		obj = string.Empty;
		goto IL_0028;
		IL_0028:
		string text = (string)obj;
		hjanmKMUsen = ((!(text == "(Không nhóm)")) ? text : string.Empty);
	}

	private void A2fnmXau4g3(object sender, RoutedEventArgs e)
	{
		go2nm0JV4FM();
	}

	private void go2nm0JV4FM()
	{
		if (k75nm70RV0y.Count == 0)
		{
			return;
		}
		try
		{
			LFunm1A30UD.Clear();
			foreach (ComponentSelectionItem item in k75nm70RV0y)
			{
				LFunm1A30UD.Add(item);
			}
			zgJnmOSgxej.View.GroupDescriptions.Clear();
			if (!string.IsNullOrEmpty(nZanmaMgQx5))
			{
				string text = CKPnmfDlmJm(nZanmaMgQx5);
				if (!string.IsNullOrEmpty(text))
				{
					if (!text.StartsWith("Parameter_"))
					{
						zgJnmOSgxej.View.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription(text));
					}
					else
					{
						NullToNaConverter converter = new NullToNaConverter(text.Substring("Parameter_".Length));
						zgJnmOSgxej.View.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription(".", converter));
					}
				}
			}
			if (!string.IsNullOrEmpty(hjanmKMUsen))
			{
				string text2 = CKPnmfDlmJm(hjanmKMUsen);
				if (!string.IsNullOrEmpty(text2))
				{
					if (!text2.StartsWith("Parameter_"))
					{
						zgJnmOSgxej.View.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription(text2));
					}
					else
					{
						NullToNaConverter converter2 = new NullToNaConverter(text2.Substring("Parameter_".Length));
						zgJnmOSgxej.View.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription(".", converter2));
					}
				}
			}
			zgJnmOSgxej.View.Refresh();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Fbinm2ua4Vb()
	{
		if (groupLevel1ComboBox == null || groupLevel2ComboBox == null)
		{
			return;
		}
		object selectedItem = ((Selector)groupLevel1ComboBox).SelectedItem;
		object selectedItem2 = ((Selector)groupLevel2ComboBox).SelectedItem;
		((ItemsControl)groupLevel1ComboBox).Items.Clear();
		((ItemsControl)groupLevel2ComboBox).Items.Clear();
		ComboBoxItem newItem = new ComboBoxItem
		{
			Content = "(Không nhóm)",
			IsSelected = (selectedItem == null)
		};
		ComboBoxItem newItem2 = new ComboBoxItem
		{
			Content = "(Không nhóm)",
			IsSelected = (selectedItem2 == null)
		};
		((ItemsControl)groupLevel1ComboBox).Items.Add(newItem);
		((ItemsControl)groupLevel2ComboBox).Items.Add(newItem2);
		string[] array = new string[3] { "Base Level", "Type", "Mark" };
		foreach (string text in array)
		{
			ComboBoxItem newItem3 = new ComboBoxItem
			{
				Content = text,
				IsSelected = (selectedItem is ComboBoxItem { Content: var content } && content?.ToString() == text)
			};
			ComboBoxItem newItem4 = new ComboBoxItem
			{
				Content = text,
				IsSelected = (selectedItem2 is ComboBoxItem { Content: var content2 } && content2?.ToString() == text)
			};
			((ItemsControl)groupLevel1ComboBox).Items.Add(newItem3);
			((ItemsControl)groupLevel2ComboBox).Items.Add(newItem4);
		}
		foreach (string item in FD1nmqYhJ79)
		{
			ComboBoxItem newItem5 = new ComboBoxItem
			{
				Content = item,
				IsSelected = (selectedItem is ComboBoxItem { Content: var content3 } && content3?.ToString() == item)
			};
			ComboBoxItem newItem6 = new ComboBoxItem
			{
				Content = item,
				IsSelected = (selectedItem2 is ComboBoxItem { Content: var content4 } && content4?.ToString() == item)
			};
			((ItemsControl)groupLevel1ComboBox).Items.Add(newItem5);
			((ItemsControl)groupLevel2ComboBox).Items.Add(newItem6);
		}
	}

	private string CKPnmfDlmJm(string string_2)
	{
		switch (string_2)
		{
		case "Type":
			return "TypeName";
		default:
			if (!FD1nmqYhJ79.Contains(string_2))
			{
				return string.Empty;
			}
			return "Parameter_" + string_2;
		case "Base Level":
			return "BaseLevelName";
		case "Mark":
			return "Mark";
		}
	}

	private void nDQnmIuxC1n(object sender, RoutedEventArgs e)
	{
		if (((MultiSelector)elementsDataGrid).SelectedItems == null || ((MultiSelector)elementsDataGrid).SelectedItems.Count <= 0)
		{
			SelectedElements = new List<ElementId>();
		}
		else
		{
			SelectedElements = (from ComponentSelectionItem el in ((MultiSelector)elementsDataGrid).SelectedItems
				select el.ElementId).ToList();
		}
		if (SelectedElements.Count == 0)
		{
			MessageBox.Show(Strings.Common_Msg_SelectAtLeast1Element, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			DialogResult = true;
		}
	}

	private void kkNnmyyX16t(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}


	internal static bool Vds6ophKUqcPBCxdaTRM()
	{
		return eiUJXhhKHGlWaApnSVRE == null;
	}
}
