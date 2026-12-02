using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Selection.ColorManager;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ColorManagerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly UIApplication LIXusiBCF8;

	private readonly UIDocument rH5uHhWN5B;

	private readonly Document VUruUG8le4;

	private readonly ColorManagerHandler ulvuLGumj6;

	private readonly ExternalEvent xnmuCdTLKw;

	private readonly ObservableCollection<ColorCategoryItem> a3kuiSSik4 = new ObservableCollection<ColorCategoryItem>();

	private readonly ObservableCollection<ColorGroupItem> hItueylPuC = new ObservableCollection<ColorGroupItem>();

	private object yGQulIklmy;

	private readonly Dictionary<ColorCategoryItem, List<Element>> JaeuMCHky0 = new Dictionary<ColorCategoryItem, List<Element>>();

	private readonly Dictionary<string, System.Windows.Media.Color?> o74u9ESBrs = new Dictionary<string, System.Windows.Media.Color?>();

	private ColorGroupItem ngNuxkTs8f;

	private bool Mw5umNIRWR = true;

	private static readonly string[] dbDujbrDgj;

	private static readonly System.Windows.Media.Color[] UNVuNVl1nh;

	private bool p9fucHHnwV;

	internal static object C9hB3eh7uB8yFIce6Zlu;

	public ColorManagerWindow(UIApplication uiapplication_1, ColorManagerHandler colorManagerHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		LIXusiBCF8 = uiapplication_1;
		rH5uHhWN5B = uiapplication_1?.ActiveUIDocument;
		VUruUG8le4 = rH5uHhWN5B?.Document;
		ulvuLGumj6 = colorManagerHandler_1;
		xnmuCdTLKw = externalEvent_1;
		pqg5DlfEtE();
		FTA5bPUZ27();
		LstCategories.ItemsSource = a3kuiSSik4;
		yGQulIklmy = CollectionViewSource.GetDefaultView(hItueylPuC);
		((ICollectionView)yGQulIklmy).Filter = Jv950sR13B;
		((ItemsControl)DgColorGroups).ItemsSource = (IEnumerable)yGQulIklmy;
		Mw5umNIRWR = false;
		r225BQhlmA(bool_3: true);
	}

	private void pqg5DlfEtE()
	{
		a3kuiSSik4.Clear();
		a3kuiSSik4.Add(new ColorCategoryItem("Cột kết cấu (Columns)", BuiltInCategory.OST_StructuralColumns, bool_2: true));
		a3kuiSSik4.Add(new ColorCategoryItem("Dầm kết cấu (Framing)", BuiltInCategory.OST_StructuralFraming, bool_2: true));
		a3kuiSSik4.Add(new ColorCategoryItem("Vách kết cấu (Walls)", BuiltInCategory.OST_Walls, bool_2: true));
		a3kuiSSik4.Add(new ColorCategoryItem("Sàn kết cấu (Floors)", BuiltInCategory.OST_Floors, bool_2: true));
		a3kuiSSik4.Add(new ColorCategoryItem("Móng (Foundations)", BuiltInCategory.OST_StructuralFoundation, bool_2: true));
		a3kuiSSik4.Add(new ColorCategoryItem("Cốt thép (Rebar)", BuiltInCategory.OST_Rebar, bool_2: false));
		a3kuiSSik4.Add(new ColorCategoryItem("Liên kết thép (Connections)", BuiltInCategory.OST_StructConnections, bool_2: false));
		a3kuiSSik4.Add(new ColorCategoryItem("Model In-Place", null, bool_2: false, bool_3: true));
	}

	private void FTA5bPUZ27()
	{
		((System.Windows.Controls.Panel)GridPopupSwatches).Children.Clear();
		string[] array = dbDujbrDgj;
		foreach (string text in array)
		{
			System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(text);
			System.Windows.Controls.Button button = new System.Windows.Controls.Button
			{
				Style = (Style)FindResource("PopupSwatchButtonStyle"),
				Background = new SolidColorBrush(color),
				Tag = color,
				ToolTip = text
			};
			button.Click += oqm5g6H67g;
			((System.Windows.Controls.Panel)GridPopupSwatches).Children.Add(button);
		}
	}

	private ColorGroupCriteria jZG5vNHBJZ()
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)RdoGroupCategory).IsChecked == true)
		{
			return ColorGroupCriteria.Category;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)RdoGroupLevel).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)RdoGroupMaterial).IsChecked == true)
			{
				return ColorGroupCriteria.Material;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)RdoGroupMark).IsChecked == true)
			{
				return ColorGroupCriteria.Mark;
			}
			return ColorGroupCriteria.ElementType;
		}
		return ColorGroupCriteria.Level;
	}

	private void r225BQhlmA(bool bool_3)
	{
		if (Mw5umNIRWR || VUruUG8le4 == null || VUruUG8le4.ActiveView == null)
		{
			return;
		}
		JaeuMCHky0.Clear();
		bool valueOrDefault;
		ICollection<ElementId> collection = (((valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)RdoScopeSelection).IsChecked == true) && rH5uHhWN5B != null) ? rH5uHhWN5B.Selection.GetElementIds() : null);
		if (!valueOrDefault || (collection != null && collection.Count != 0))
		{
			Autodesk.Revit.DB.View activeView = VUruUG8le4.ActiveView;
			foreach (ColorCategoryItem item in a3kuiSSik4)
			{
				List<Element> list = UY55GAMF4q(activeView, item, valueOrDefault, collection);
				JaeuMCHky0[item] = list;
				item.Count = list.Count;
			}
			zO25hCcYZN(bool_3);
			return;
		}
		foreach (ColorCategoryItem item2 in a3kuiSSik4)
		{
			item2.Count = 0;
			JaeuMCHky0[item2] = new List<Element>();
		}
		hItueylPuC.Clear();
		PDa5zGXrNw("Chưa có đối tượng nào được chọn trên màn hình.");
	}

	private List<Element> UY55GAMF4q(Autodesk.Revit.DB.View view_0, ColorCategoryItem colorCategoryItem_0, bool bool_3, ICollection<ElementId> icollection_0)
	{
		List<Element> list = new List<Element>();
		try
		{
			FilteredElementCollector filteredElementCollector = ((!bool_3) ? new FilteredElementCollector(VUruUG8le4, view_0.Id) : new FilteredElementCollector(VUruUG8le4, icollection_0));
			if (!colorCategoryItem_0.IsInPlace)
			{
				if (colorCategoryItem_0.Category.HasValue)
				{
					filteredElementCollector.OfCategory(colorCategoryItem_0.Category.Value).WhereElementIsNotElementType();
					foreach (Element item in filteredElementCollector)
					{
						if (!(item is FamilyInstance { Symbol: var symbol } familyInstance) || symbol?.Family == null || !familyInstance.Symbol.Family.IsInPlace)
						{
							list.Add(item);
						}
					}
				}
			}
			else
			{
				filteredElementCollector.OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType();
				foreach (Element item2 in filteredElementCollector)
				{
					if (item2 is FamilyInstance { Symbol: var symbol2 } familyInstance2 && symbol2?.Family != null && familyInstance2.Symbol.Family.IsInPlace)
					{
						list.Add(item2);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private void zO25hCcYZN(bool bool_3)
	{
		if (Mw5umNIRWR || VUruUG8le4 == null)
		{
			return;
		}
		ColorGroupCriteria colorGroupCriteria = jZG5vNHBJZ();
		Dictionary<string, List<ElementId>> dictionary = new Dictionary<string, List<ElementId>>(StringComparer.OrdinalIgnoreCase);
		foreach (ColorCategoryItem item2 in a3kuiSSik4.Where((ColorCategoryItem c) => c.IsChecked))
		{
			if (!JaeuMCHky0.TryGetValue(item2, out var value))
			{
				continue;
			}
			foreach (Element item3 in value)
			{
				if (item3 != null && item3.IsValidObject)
				{
					string key = w5A5wWtBBL(item3, item2, colorGroupCriteria);
					if (!dictionary.TryGetValue(key, out var value2))
					{
						value2 = (dictionary[key] = new List<ElementId>());
					}
					value2.Add(item3.Id);
				}
			}
		}
		hItueylPuC.Clear();
		List<KeyValuePair<string, List<ElementId>>> list2 = dictionary.OrderBy((KeyValuePair<string, List<ElementId>> k) => k.Key, StringComparer.CurrentCultureIgnoreCase).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			string key2 = list2[num].Key;
			string text = $"{colorGroupCriteria}:{key2}";
			System.Windows.Media.Color? color = null;
			if (!o74u9ESBrs.TryGetValue(text, out var value3))
			{
				if (bool_3)
				{
					string value4 = dbDujbrDgj[num % dbDujbrDgj.Length];
					color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value4);
					o74u9ESBrs[text] = color;
				}
			}
			else
			{
				color = value3;
			}
			ColorGroupItem item = new ColorGroupItem
			{
				CacheKey = text,
				GroupName = key2,
				ElementIds = list2[num].Value,
				IsChecked = true,
				AssignedColor = color
			};
			hItueylPuC.Add(item);
		}
		object obj = yGQulIklmy;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
		int value5 = hItueylPuC.Sum((ColorGroupItem r) => r.Count);
		PDa5zGXrNw($"{hItueylPuC.Count} nhóm  |  {value5} cấu kiện");
	}

	private string w5A5wWtBBL(Element element_0, ColorCategoryItem colorCategoryItem_0, ColorGroupCriteria colorGroupCriteria_0)
	{
		return colorGroupCriteria_0 switch
		{
			ColorGroupCriteria.Mark => flp5Xvx8Gs(element_0), 
			ColorGroupCriteria.Category => colorCategoryItem_0.DisplayName, 
			ColorGroupCriteria.ElementType => mEK5QXCaXW(element_0), 
			ColorGroupCriteria.Level => YBx56iOnWD(element_0), 
			ColorGroupCriteria.Material => Yrt5re38cu(element_0), 
			_ => mEK5QXCaXW(element_0), 
		};
	}

	private string mEK5QXCaXW(Element element_0)
	{
		try
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId && VUruUG8le4.GetElement(typeId) is ElementType { FamilyName: var familyName } elementType)
			{
				if (string.IsNullOrWhiteSpace(familyName))
				{
					return elementType.Name;
				}
				return familyName + " : " + elementType.Name;
			}
		}
		catch
		{
		}
		return element_0.Name ?? "<Chưa xác định>";
	}

	private string YBx56iOnWD(Element element_0)
	{
		try
		{
			if (element_0.LevelId != null && element_0.LevelId != ElementId.InvalidElementId && VUruUG8le4.GetElement(element_0.LevelId) is Level { Name: var name })
			{
				return name;
			}
			BuiltInParameter[] array = new BuiltInParameter[6]
			{
				BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
				BuiltInParameter.FAMILY_LEVEL_PARAM,
				BuiltInParameter.SCHEDULE_LEVEL_PARAM,
				BuiltInParameter.WALL_BASE_CONSTRAINT,
				BuiltInParameter.FAMILY_BASE_LEVEL_PARAM,
				BuiltInParameter.LEVEL_PARAM
			};
			foreach (BuiltInParameter parameterId in array)
			{
				Parameter parameter = element_0.get_Parameter(parameterId);
				if (parameter != null && parameter.StorageType == StorageType.ElementId)
				{
					ElementId elementId = parameter.AsElementId();
					if (elementId != null && elementId != ElementId.InvalidElementId && VUruUG8le4.GetElement(elementId) is Level { Name: var name2 })
					{
						return name2;
					}
				}
			}
		}
		catch
		{
		}
		return "<Không có tầng>";
	}

	private string Yrt5re38cu(Element element_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
			if (parameter != null && parameter.StorageType == StorageType.ElementId)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != null && elementId != ElementId.InvalidElementId && VUruUG8le4.GetElement(elementId) is Material { Name: var name })
				{
					return name;
				}
			}
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId && VUruUG8le4.GetElement(typeId) is ElementType elementType)
			{
				Parameter parameter2 = ((Element)elementType).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM) ?? ((Element)elementType).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter2 != null && parameter2.StorageType == StorageType.ElementId)
				{
					ElementId elementId2 = parameter2.AsElementId();
					if (elementId2 != null && elementId2 != ElementId.InvalidElementId && VUruUG8le4.GetElement(elementId2) is Material { Name: var name2 })
					{
						return name2;
					}
				}
				if (elementType is HostObjAttributes hostObjAttributes)
				{
					CompoundStructure compoundStructure = hostObjAttributes.GetCompoundStructure();
					if (compoundStructure != null)
					{
						foreach (CompoundStructureLayer layer in compoundStructure.GetLayers())
						{
							if (layer.MaterialId != ElementId.InvalidElementId && VUruUG8le4.GetElement(layer.MaterialId) is Material { Name: var name3 })
							{
								return name3;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		return "<Chưa gán vật liệu>";
	}

	private string flp5Xvx8Gs(Element element_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null)
			{
				string text = parameter.AsString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text.Trim();
				}
			}
		}
		catch
		{
		}
		return "<Chưa có Mark>";
	}

	private bool Jv950sR13B(object object_3)
	{
		if (!(object_3 is ColorGroupItem colorGroupItem))
		{
			return false;
		}
		string value = ((System.Windows.Controls.TextBox)TxtFilter)?.Text?.Trim();
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		if (colorGroupItem.GroupName == null)
		{
			return false;
		}
		return colorGroupItem.GroupName.IndexOf(value, StringComparison.CurrentCultureIgnoreCase) >= 0;
	}

	private void MVe52vmJQ9(object sender, RoutedEventArgs e)
	{
		if (!Mw5umNIRWR)
		{
			r225BQhlmA(bool_3: true);
		}
	}

	private void sXF5ftfUmj(object sender, RoutedEventArgs e)
	{
		zO25hCcYZN(bool_3: true);
	}

	private void FgW5IP8w3q(object sender, RoutedEventArgs e)
	{
		foreach (ColorCategoryItem item in a3kuiSSik4)
		{
			item.IsChecked = true;
		}
		zO25hCcYZN(bool_3: true);
	}

	private void Se75yescEH(object sender, RoutedEventArgs e)
	{
		foreach (ColorCategoryItem item in a3kuiSSik4)
		{
			item.IsChecked = false;
		}
		zO25hCcYZN(bool_3: false);
	}

	private void RNU5Sd9EWZ(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TxtTransparencyVal != null)
		{
			TxtTransparencyVal.Text = $"{(int)Math.Round(e.NewValue)}%";
		}
	}

	private void A475W32HXb(object sender, RoutedEventArgs e)
	{
		if (!Mw5umNIRWR)
		{
			zO25hCcYZN(bool_3: true);
		}
	}

	private void L8j582ZrK1(object sender, TextChangedEventArgs e)
	{
		if (TxtFilterPlaceholder != null)
		{
			((UIElement)TxtFilterPlaceholder).Visibility = ((!string.IsNullOrEmpty(((System.Windows.Controls.TextBox)TxtFilter).Text)) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		object obj = yGQulIklmy;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
	}

	private void pP155cR0qO(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (ColorGroupItem item in (IEnumerable)yGQulIklmy)
		{
			item.IsChecked = valueOrDefault;
		}
		Xrt5tmdBE1();
	}

	private void egx5uCEPqf(object sender, RoutedEventArgs e)
	{
		Xrt5tmdBE1();
	}

	private void osH51ntAKU(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> list = nk35p1cR8c();
		if (list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				System.Windows.Media.Color value = ((i >= dbDujbrDgj.Length) ? QVbunyXgb4((double)i * 137.508 % 360.0, 0.7, 0.9) : ((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(dbDujbrDgj[i])));
				list[i].AssignedColor = value;
				o74u9ESBrs[list[i].CacheKey] = value;
			}
			XRN5FDAE6y(list, "HT: Phối màu tự động");
		}
		else
		{
			PDa5zGXrNw("Không có nhóm nào được chọn để phối màu.");
		}
	}

	private void QHT57KAfdV(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> list = nk35p1cR8c();
		if (list.Count != 0)
		{
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				System.Windows.Media.Color value = gIRuVTnjd1((count > 1) ? ((double)i / (double)(count - 1)) : 0.0);
				list[i].AssignedColor = value;
				o74u9ESBrs[list[i].CacheKey] = value;
			}
			XRN5FDAE6y(list, "HT: Gán dải màu nhiệt");
		}
		else
		{
			PDa5zGXrNw("Không có nhóm nào được chọn để rải nhiệt.");
		}
	}

	private void pKL5OCyScS(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> list = nk35p1cR8c();
		if (list.Count != 0)
		{
			foreach (ColorGroupItem item in list)
			{
				item.AssignedColor = null;
				o74u9ESBrs[item.CacheKey] = null;
			}
			List<ElementId> list2 = list.SelectMany((ColorGroupItem r) => r.ElementIds).Distinct().ToList();
			IxT5YFMX4M(list2, $"Đã xóa màu của {list.Count} nhóm ({list2.Count} cấu kiện).");
		}
		else
		{
			PDa5zGXrNw("Không có nhóm nào được chọn để xóa màu.");
		}
	}

	private void kCT5qoo5Sd(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: ColorGroupItem tag } button)
		{
			ngNuxkTs8f = tag;
			PopupColorPicker.PlacementTarget = button;
			PopupColorPicker.IsOpen = true;
		}
	}

	private void oqm5g6H67g(object sender, RoutedEventArgs e)
	{
		if (ngNuxkTs8f != null && sender is System.Windows.Controls.Button { Tag: var tag } && tag is System.Windows.Media.Color value)
		{
			ngNuxkTs8f.AssignedColor = value;
			o74u9ESBrs[ngNuxkTs8f.CacheKey] = value;
			PopupColorPicker.IsOpen = false;
			XRN5FDAE6y(new List<ColorGroupItem> { ngNuxkTs8f }, "HT: Gán màu " + ngNuxkTs8f.GroupName);
		}
	}

	private void m9p5afx97e(object sender, RoutedEventArgs e)
	{
		PopupColorPicker.IsOpen = false;
		if (ngNuxkTs8f == null)
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (ngNuxkTs8f.AssignedColor.HasValue)
		{
			System.Windows.Media.Color value = ngNuxkTs8f.AssignedColor.Value;
			colorDialog.Color = System.Drawing.Color.FromArgb(value.R, value.G, value.B);
		}
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			System.Windows.Media.Color value2 = System.Windows.Media.Color.FromRgb(colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B);
			ngNuxkTs8f.AssignedColor = value2;
			o74u9ESBrs[ngNuxkTs8f.CacheKey] = value2;
			XRN5FDAE6y(new List<ColorGroupItem> { ngNuxkTs8f }, "HT: Gán màu " + ngNuxkTs8f.GroupName);
		}
	}

	private void DCV5KQmwPc(object sender, RoutedEventArgs e)
	{
		PopupColorPicker.IsOpen = false;
		if (ngNuxkTs8f != null)
		{
			ngNuxkTs8f.AssignedColor = null;
			o74u9ESBrs[ngNuxkTs8f.CacheKey] = null;
			IxT5YFMX4M(ngNuxkTs8f.ElementIds, "Đã trả về mặc định cho nhóm " + ngNuxkTs8f.GroupName + ".");
		}
	}

	private void kas5ENgYJx(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> source = nk35p1cR8c();
		List<ElementId> DYpTq2LnoYW = source.SelectMany((ColorGroupItem r) => r.ElementIds).Distinct().ToList();
		if (DYpTq2LnoYW.Count != 0)
		{
			ulvuLGumj6.KRjciKTYAx((UIApplication app) =>
			{
				app.ActiveUIDocument?.Selection.SetElementIds(DYpTq2LnoYW);
			});
			xnmuCdTLKw.Raise();
			PDa5zGXrNw($"Đã chọn {DYpTq2LnoYW.Count} cấu kiện trong mô hình Revit.");
		}
		else
		{
			PDa5zGXrNw("Chưa có nhóm cấu kiện nào được tích chọn.");
		}
	}

	private void LDY54J6vZs(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> source = nk35p1cR8c();
		List<ElementId> enOTqIfoCUm = source.SelectMany((ColorGroupItem r) => r.ElementIds).Distinct().ToList();
		ulvuLGumj6.KRjciKTYAx((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument?.Document;
			Autodesk.Revit.DB.View view = document?.ActiveView;
			if (document == null || view == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(document, "HT: Cô lập tạm thời cấu kiện");
			transaction.Start();
			try
			{
				if (enOTqIfoCUm.Count <= 0)
				{
					view.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
				}
				else
				{
					view.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
					view.IsolateElementsTemporary(enOTqIfoCUm);
				}
			}
			catch
			{
			}
			transaction.Commit();
		});
		xnmuCdTLKw.Raise();
		if (enOTqIfoCUm.Count > 0)
		{
			PDa5zGXrNw($"Đã cô lập tạm thời {enOTqIfoCUm.Count} cấu kiện trên View.");
		}
		else
		{
			PDa5zGXrNw("Đã tắt chế độ cô lập tạm thời.");
		}
	}

	private void wCD5oHTUDn(object sender, RoutedEventArgs e)
	{
		foreach (ColorGroupItem item in hItueylPuC)
		{
			item.AssignedColor = null;
		}
		o74u9ESBrs.Clear();
		ulvuLGumj6.KRjciKTYAx((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument?.Document;
			Autodesk.Revit.DB.View view = document?.ActiveView;
			if (document == null || view == null)
			{
				return;
			}
			ICollection<ElementId> collection = new FilteredElementCollector(document, view.Id).WhereElementIsNotElementType().ToElementIds();
			using Transaction transaction = new Transaction(document, "HT: Đặt lại màu hiển thị View");
			transaction.Start();
			try
			{
				view.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
			}
			catch
			{
			}
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			foreach (ElementId item2 in collection)
			{
				try
				{
					view.SetElementOverrides(item2, overrideGraphicSettings);
				}
				catch
				{
				}
			}
			transaction.Commit();
		});
		xnmuCdTLKw.Raise();
		PDa5zGXrNw("Đã đặt lại toàn bộ màu hiển thị và tắt cô lập trên View.");
	}

	private void ufS5kxEuAW(object sender, RoutedEventArgs e)
	{
		List<ColorGroupItem> list = nk35p1cR8c();
		if (list.Count == 0)
		{
			PDa5zGXrNw("Chưa có nhóm nào được tích chọn để áp dụng.");
		}
		else
		{
			XRN5FDAE6y(list, "HT: Áp dụng bảng phân nhóm màu");
		}
	}

	private void oLw5ADytWQ(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void XRN5FDAE6y(List<ColorGroupItem> list_0, string string_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		bool D23Tq8CHSbj = ((System.Windows.Controls.Primitives.ToggleButton)ChkSurfaceFill).IsChecked == true;
		bool bZoTq5jTOa1 = ((System.Windows.Controls.Primitives.ToggleButton)ChkCutFill).IsChecked == true;
		bool W2DTquJnkp4 = ((System.Windows.Controls.Primitives.ToggleButton)ChkLineColor).IsChecked == true;
		int PvWTq1NOI3X = (int)Math.Round(((RangeBase)SldTransparency).Value);
		var PSuTqWnPoVR = list_0.Select((ColorGroupItem r) => new
		{
			ElementIds = r.ElementIds.ToList(),
			Color = r.AssignedColor
		}).ToList();
		int value = PSuTqWnPoVR.Sum(b => b.ElementIds.Count);
		ulvuLGumj6.KRjciKTYAx((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument?.Document;
			Autodesk.Revit.DB.View view = document?.ActiveView;
			if (document == null || view == null)
			{
				return;
			}
			ElementId elementId = WoN5dDVXD7(document);
			using Transaction transaction = new Transaction(document, string_0);
			transaction.Start();
			foreach (var item in PSuTqWnPoVR)
			{
				OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
				if (item.Color.HasValue)
				{
					System.Windows.Media.Color value2 = item.Color.Value;
					Autodesk.Revit.DB.Color color = new Autodesk.Revit.DB.Color(value2.R, value2.G, value2.B);
					if (D23Tq8CHSbj && elementId != ElementId.InvalidElementId)
					{
						overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
						overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
					}
					if (bZoTq5jTOa1 && elementId != ElementId.InvalidElementId)
					{
						overrideGraphicSettings.SetCutForegroundPatternId(elementId);
						overrideGraphicSettings.SetCutForegroundPatternColor(color);
					}
					if (W2DTquJnkp4)
					{
						overrideGraphicSettings.SetProjectionLineColor(color);
						overrideGraphicSettings.SetCutLineColor(color);
					}
					if (PvWTq1NOI3X > 0)
					{
						overrideGraphicSettings.SetSurfaceTransparency(PvWTq1NOI3X);
					}
				}
				foreach (ElementId elementId2 in item.ElementIds)
				{
					try
					{
						view.SetElementOverrides(elementId2, overrideGraphicSettings);
					}
					catch
					{
					}
				}
			}
			transaction.Commit();
		});
		xnmuCdTLKw.Raise();
		PDa5zGXrNw($"Đã áp dụng màu cho {list_0.Count} nhóm ({value} cấu kiện).");
	}

	private void IxT5YFMX4M(List<ElementId> list_0, string string_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<ElementId> u40TqOakjrA = list_0.ToList();
		ulvuLGumj6.KRjciKTYAx((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument?.Document;
			Autodesk.Revit.DB.View view = document?.ActiveView;
			if (document == null || view == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(document, "HT: Xóa màu gán nhóm");
			transaction.Start();
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			foreach (ElementId item in u40TqOakjrA)
			{
				try
				{
					view.SetElementOverrides(item, overrideGraphicSettings);
				}
				catch
				{
				}
			}
			transaction.Commit();
		});
		xnmuCdTLKw.Raise();
		PDa5zGXrNw(string_0);
	}

	private static ElementId WoN5dDVXD7(Document document_1)
	{
		FillPatternElement? fillPatternElement = new FilteredElementCollector(document_1).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement f) => f.GetFillPattern() != null && f.GetFillPattern().IsSolidFill);
		object obj;
		if (fillPatternElement == null)
		{
			obj = null;
		}
		else
		{
			obj = fillPatternElement.Id;
			if (obj != null)
			{
				goto IL_0055;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0055;
		IL_0055:
		return (ElementId)obj;
	}

	private List<ColorGroupItem> nk35p1cR8c()
	{
		return (from ColorGroupItem r in (IEnumerable)yGQulIklmy
			where r.IsChecked
			select r).ToList();
	}

	private void Xrt5tmdBE1()
	{
		List<ColorGroupItem> list = nk35p1cR8c();
		int value = list.Sum((ColorGroupItem r) => r.Count);
		PDa5zGXrNw($"Đang chọn {list.Count}/{hItueylPuC.Count} nhóm  |  {value} cấu kiện");
	}

	private void PDa5zGXrNw(string string_0)
	{
		if (TxtStatus != null)
		{
			TxtStatus.Text = string_0;
		}
	}

	private static System.Windows.Media.Color gIRuVTnjd1(double double_0)
	{
		double_0 = Math.Max(0.0, Math.Min(1.0, double_0));
		double num = double_0 * (double)(UNVuNVl1nh.Length - 1);
		int num2 = (int)Math.Floor(num);
		if (num2 < UNVuNVl1nh.Length - 1)
		{
			double num3 = num - (double)num2;
			System.Windows.Media.Color color = UNVuNVl1nh[num2];
			System.Windows.Media.Color color2 = UNVuNVl1nh[num2 + 1];
			byte r = (byte)Math.Round((double)(int)color.R + (double)(color2.R - color.R) * num3);
			byte g = (byte)Math.Round((double)(int)color.G + (double)(color2.G - color.G) * num3);
			byte b = (byte)Math.Round((double)(int)color.B + (double)(color2.B - color.B) * num3);
			return System.Windows.Media.Color.FromRgb(r, g, b);
		}
		return UNVuNVl1nh[UNVuNVl1nh.Length - 1];
	}

	private static System.Windows.Media.Color QVbunyXgb4(double double_0, double double_1, double double_2)
	{
		int num = Convert.ToInt32(Math.Floor(double_0 / 60.0)) % 6;
		double num2 = double_0 / 60.0 - Math.Floor(double_0 / 60.0);
		double_2 *= 255.0;
		byte b = Convert.ToByte(double_2);
		byte b2 = Convert.ToByte(double_2 * (1.0 - double_1));
		byte b3 = Convert.ToByte(double_2 * (1.0 - num2 * double_1));
		byte b4 = Convert.ToByte(double_2 * (1.0 - (1.0 - num2) * double_1));
		return num switch
		{
			4 => System.Windows.Media.Color.FromRgb(b4, b2, b), 
			0 => System.Windows.Media.Color.FromRgb(b, b4, b2), 
			1 => System.Windows.Media.Color.FromRgb(b3, b, b2), 
			2 => System.Windows.Media.Color.FromRgb(b2, b, b4), 
			3 => System.Windows.Media.Color.FromRgb(b2, b3, b), 
			_ => System.Windows.Media.Color.FromRgb(b, b2, b3), 
		};
	}


	static ColorManagerWindow()
	{
		dbDujbrDgj = new string[10] { "#3498DB", "#2ECC71", "#F0AD4E", "#9B59B6", "#1ABC9C", "#E67E22", "#D9534F", "#5BC0DE", "#A3CB38", "#FDA7DF" };
		UNVuNVl1nh = new System.Windows.Media.Color[6]
		{
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#3498DB"),
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#1ABC9C"),
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2ECC71"),
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#F0AD4E"),
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E67E22"),
			(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#D9534F")
		};
	}

	internal static bool xThvhch716xsti9TAGKi()
	{
		return C9hB3eh7uB8yFIce6Zlu == null;
	}
}
