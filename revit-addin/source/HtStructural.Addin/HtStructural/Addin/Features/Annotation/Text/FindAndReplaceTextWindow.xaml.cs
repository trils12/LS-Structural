using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Annotation.Text;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class FindAndReplaceTextWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private readonly UIApplication pyObDwcOEW;

	private readonly UIDocument cf8bbd7cq1;

	private readonly Document ajxbvDqKt3;

	private readonly ObservableCollection<TextReplacementResult> JsabBaZ1Uk = new ObservableCollection<TextReplacementResult>();

	private readonly ObservableCollection<TextSourceCategory> t0ebGGHewB = new ObservableCollection<TextSourceCategory>();

	private readonly ObservableCollection<TextSourceCategory> B29bhJFjOh = new ObservableCollection<TextSourceCategory>();

	private readonly string ddibwLfkgl;

	private bool hWdbQYfQIX;

	private static object SLt5cih5WcHPvyIoUI94;

	private IEnumerable<TextSourceCategory> AllCategories => t0ebGGHewB.Concat(B29bhJFjOh);

	public event PropertyChangedEventHandler PropertyChanged;

	public FindAndReplaceTextWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		pyObDwcOEW = uiapplication_1;
		cf8bbd7cq1 = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		ajxbvDqKt3 = cf8bbd7cq1.Document;
		ddibwLfkgl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "FindReplaceText.log");
		Directory.CreateDirectory(Path.GetDirectoryName(ddibwLfkgl));
		y5WDAra3w8();
		((ItemsControl)lv_preview).ItemsSource = JsabBaZ1Uk;
		((ItemsControl)lb_categories_2d).ItemsSource = t0ebGGHewB;
		((ItemsControl)lb_categories_3d).ItemsSource = B29bhJFjOh;
		((TextBoxBase)txt_find).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			G0AbVYkbei();
		};
		((TextBoxBase)txt_replace).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			G0AbVYkbei();
		};
		((UIElement)cmb_parameter_name).AddHandler(TextBoxBase.TextChangedEvent, (Delegate)(TextChangedEventHandler)((object sender, TextChangedEventArgs e) =>
		{
			G0AbVYkbei();
		}));
		((Selector)cmb_parameter_name).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			G0AbVYkbei();
		};
		((System.Windows.Controls.Primitives.ToggleButton)chk_case_sensitive).Checked += (object sender, RoutedEventArgs e) =>
		{
			G0AbVYkbei();
		};
		((System.Windows.Controls.Primitives.ToggleButton)chk_case_sensitive).Unchecked += (object sender, RoutedEventArgs e) =>
		{
			G0AbVYkbei();
		};
		RadioButton[] array = new RadioButton[3]
		{
			rb_scope_project,
			(RadioButton)rb_scope_selection,
			(RadioButton)rb_scope_active_view
		};
		for (int num = 0; num < array.Length; num++)
		{
			array[num].Checked += (object sender, RoutedEventArgs e) =>
			{
				G0AbVYkbei();
			};
		}
		PreviewKeyDown += hfMDzCeDyX;
		tayDp41Tvv();
		zX1DtlcqAa();
		G0AbVYkbei();
	}

	private void y5WDAra3w8()
	{
		Action action = () =>
		{
			tayDp41Tvv();
			zX1DtlcqAa();
			G0AbVYkbei();
		};
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Views", typeof(View), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Schedules", typeof(ViewSchedule), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Sheets", typeof(ViewSheet), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Viewports", typeof(Viewport), (Element e) => e.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NAME)?.AsString(), (Element e, string v) =>
		{
			e.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NAME)?.Set(v);
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Text Notes", typeof(TextNote), (Element e) => ((TextNote)e).Text, (Element e, string v) =>
		{
			((TextNote)e).Text = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Grids", typeof(Autodesk.Revit.DB.Grid), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Levels", typeof(Level), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Rooms", typeof(SpatialElement), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action);
		y3fDFR9uPb(SearchCategoryGroup.Annotation, "Dimensions", typeof(Dimension), (Element e) => ((Dimension)e).ValueOverride, (Element e, string v) =>
		{
			((Dimension)e).ValueOverride = v;
		}, action);
		wSODYyNuLx(SearchCategoryGroup.Annotation, "View Types", typeof(ViewFamilyType), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) =>
		{
			switch (scope)
			{
			default:
			{
				ICollection<ElementId> elementIds = uiDoc.Selection.GetElementIds();
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				foreach (ElementId item2 in elementIds)
				{
					if (doc.GetElement(item2) is View view)
					{
						hashSet.Add(view.GetTypeId());
					}
				}
				return from e in hashSet.Select(doc.GetElement)
					where e != null
					select e;
			}
			case SearchScope.Project:
				return new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).ToElements();
			case SearchScope.ActiveView:
			{
				ElementId typeId = doc.ActiveView.GetTypeId();
				Element element = doc.GetElement(typeId);
				if (element != null)
				{
					return new Element[1] { element };
				}
				return Enumerable.Empty<Element>();
			}
			}
		});
		wSODYyNuLx(SearchCategoryGroup.Annotation, "Line Styles", typeof(GraphicsStyle), (Element e) => e.Name, (Element element_0, string string_0) =>
		{
			HX1b9MIS0j(element_0, string_0);
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) =>
		{
			Category category = doc.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category == null)
			{
				return Enumerable.Empty<Element>();
			}
			List<Element> list = new List<Element>();
			foreach (Category subCategory in category.SubCategories)
			{
				GraphicsStyle graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					list.Add(graphicsStyle);
				}
			}
			if (scope != SearchScope.Project)
			{
				HashSet<ElementId> eM4TG1u876i = new HashSet<ElementId>();
				if (scope != SearchScope.ActiveView)
				{
					foreach (ElementId elementId in uiDoc.Selection.GetElementIds())
					{
						if (doc.GetElement(elementId) is CurveElement { LineStyle: GraphicsStyle lineStyle })
						{
							eM4TG1u876i.Add(lineStyle.Id);
						}
					}
				}
				else
				{
					foreach (CurveElement item3 in new FilteredElementCollector(doc, doc.ActiveView.Id).OfClass(typeof(CurveElement)))
					{
						if (item3.LineStyle is GraphicsStyle graphicsStyle2)
						{
							eM4TG1u876i.Add(graphicsStyle2.Id);
						}
					}
				}
				return list.Where((Element s) => eM4TG1u876i.Contains(s.Id));
			}
			return list;
		});
		wSODYyNuLx(SearchCategoryGroup.Annotation, "Line Patterns", typeof(LinePatternElement), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) => new FilteredElementCollector(doc).OfClass(typeof(LinePatternElement)).ToElements());
		wSODYyNuLx(SearchCategoryGroup.Annotation, "Filters", typeof(ParameterFilterElement), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) => scope switch
		{
			SearchScope.Project => new FilteredElementCollector(doc).OfClass(typeof(ParameterFilterElement)).ToElements(), 
			SearchScope.ActiveView => from e in doc.ActiveView.GetFilters().Select(doc.GetElement)
				where e != null
				select e, 
			_ => Enumerable.Empty<Element>(), 
		});
		wSODYyNuLx(SearchCategoryGroup.Model, "Families", typeof(Family), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) =>
		{
			switch (scope)
			{
			default:
			{
				ICollection<ElementId> elementIds = uiDoc.Selection.GetElementIds();
				HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
				foreach (ElementId item4 in elementIds)
				{
					Element element = doc.GetElement(item4);
					if (!(element is Family family))
					{
						if (!(element is FamilySymbol familySymbol))
						{
							if (element is FamilyInstance { Symbol: var symbol2 } && symbol2?.Family != null)
							{
								hashSet2.Add(symbol2.Family.Id);
							}
						}
						else if (familySymbol.Family != null)
						{
							hashSet2.Add(familySymbol.Family.Id);
						}
					}
					else
					{
						hashSet2.Add(family.Id);
					}
				}
				return from e in hashSet2.Select(doc.GetElement)
					where e != null
					select e;
			}
			case SearchScope.Project:
				return new FilteredElementCollector(doc).OfClass(typeof(Family)).ToElements();
			case SearchScope.ActiveView:
			{
				IEnumerable<FamilyInstance> enumerable = new FilteredElementCollector(doc, doc.ActiveView.Id).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>();
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				foreach (FamilyInstance item5 in enumerable)
				{
					FamilySymbol symbol = item5.Symbol;
					if (symbol?.Family != null)
					{
						hashSet.Add(symbol.Family.Id);
					}
				}
				return from e in hashSet.Select(doc.GetElement)
					where e != null
					select e;
			}
			}
		});
		wSODYyNuLx(SearchCategoryGroup.Model, "Family Types", typeof(ElementType), (Element e) => e.Name, (Element e, string v) =>
		{
			e.Name = v;
		}, action, (Document doc, SearchScope scope, UIDocument uiDoc) =>
		{
			switch (scope)
			{
			default:
			{
				ICollection<ElementId> elementIds = uiDoc.Selection.GetElementIds();
				List<Element> list2 = new List<Element>();
				foreach (ElementId item6 in elementIds)
				{
					Element element = doc.GetElement(item6);
					if (!(element is ElementType item))
					{
						if (element != null)
						{
							ElementId typeId2 = element.GetTypeId();
							if (typeId2 != ElementId.InvalidElementId)
							{
								Element element2 = doc.GetElement(typeId2);
								if (element2 is ElementType)
								{
									list2.Add(element2);
								}
							}
						}
					}
					else
					{
						list2.Add(item);
					}
				}
				return from e in list2
					group e by e.Id into g
					select g.First();
			}
			case SearchScope.Project:
				return new FilteredElementCollector(doc).WhereElementIsElementType().ToElements().Where((Element e) =>
				{
					if (e.Category == null)
					{
						return false;
					}
					return e.Category.CategoryType == CategoryType.Model || e.Category.CategoryType == CategoryType.Annotation;
				});
			case SearchScope.ActiveView:
			{
				IList<Element> list = new FilteredElementCollector(doc, doc.ActiveView.Id).WhereElementIsNotElementType().ToElements();
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				foreach (Element item7 in list)
				{
					ElementId typeId = item7.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						hashSet.Add(typeId);
					}
				}
				return from e in hashSet.Select(doc.GetElement)
					where e is ElementType
					select e;
			}
			}
		});
		cRxDd7OUo8(SearchCategoryGroup.Model, "Structural Columns", typeof(FamilyInstance), BuiltInCategory.OST_StructuralColumns, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Structural Framing", typeof(FamilyInstance), BuiltInCategory.OST_StructuralFraming, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Structural Foundations", typeof(FamilyInstance), BuiltInCategory.OST_StructuralFoundation, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Walls", typeof(Wall), BuiltInCategory.OST_Walls, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Floors", typeof(Floor), BuiltInCategory.OST_Floors, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Ceilings", typeof(Ceiling), BuiltInCategory.OST_Ceilings, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Roofs", typeof(RoofBase), BuiltInCategory.OST_Roofs, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Doors", typeof(FamilyInstance), BuiltInCategory.OST_Doors, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Windows", typeof(FamilyInstance), BuiltInCategory.OST_Windows, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Stairs", typeof(Stairs), BuiltInCategory.OST_Stairs, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Railings", typeof(Railing), BuiltInCategory.OST_StairsRailing, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Curtain Panels", typeof(Autodesk.Revit.DB.Panel), BuiltInCategory.OST_CurtainWallPanels, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Curtain Mullions", typeof(Mullion), BuiltInCategory.OST_CurtainWallMullions, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Generic Models", typeof(FamilyInstance), BuiltInCategory.OST_GenericModel, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Furniture", typeof(FamilyInstance), BuiltInCategory.OST_Furniture, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Casework", typeof(FamilyInstance), BuiltInCategory.OST_Casework, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Specialty Equipment", typeof(FamilyInstance), BuiltInCategory.OST_SpecialityEquipment, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Mechanical Equipment", typeof(FamilyInstance), BuiltInCategory.OST_MechanicalEquipment, action);
		cRxDd7OUo8(SearchCategoryGroup.Model, "Plumbing Fixtures", typeof(FamilyInstance), BuiltInCategory.OST_PlumbingFixtures, action);
	}

	private void y3fDFR9uPb(SearchCategoryGroup searchCategoryGroup_0, string string_0, Type type_0, Func<Element, string> func_0, Action<Element, string> action_1, Action action_2)
	{
		TextSourceCategory item = new TextSourceCategory(string_0, type_0, func_0, action_1, action_2);
		if (searchCategoryGroup_0 != SearchCategoryGroup.Annotation)
		{
			B29bhJFjOh.Add(item);
		}
		else
		{
			t0ebGGHewB.Add(item);
		}
	}

	private void wSODYyNuLx(SearchCategoryGroup searchCategoryGroup_0, string string_0, Type type_0, Func<Element, string> func_0, Action<Element, string> action_1, Action action_2, Func<Document, SearchScope, UIDocument, IEnumerable<Element>> func_1)
	{
		TextSourceCategory item = new TextSourceCategory(string_0, type_0, func_0, action_1, action_2, func_1);
		if (searchCategoryGroup_0 != SearchCategoryGroup.Annotation)
		{
			B29bhJFjOh.Add(item);
		}
		else
		{
			t0ebGGHewB.Add(item);
		}
	}

	private void cRxDd7OUo8(SearchCategoryGroup searchCategoryGroup_0, string string_0, Type type_0, BuiltInCategory builtInCategory_0, Action action_1)
	{
		TextSourceCategory item = new TextSourceCategory(string_0, type_0, builtInCategory_0, action_1);
		if (searchCategoryGroup_0 != SearchCategoryGroup.Annotation)
		{
			B29bhJFjOh.Add(item);
		}
		else
		{
			t0ebGGHewB.Add(item);
		}
	}

	private void tayDp41Tvv()
	{
		int num = AllCategories.Count((TextSourceCategory c) => c.IsSelected);
		int num2 = AllCategories.Count();
		string text = ((num != num2) ? $"{num}/{num2}" : "Tất cả");
		lbl_category_summary.Text = "Áp dụng cho đối tượng (Đã chọn: " + text + ")";
	}

	private void zX1DtlcqAa()
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)chk_use_parameter).IsChecked != true)
		{
			return;
		}
		List<TextSourceCategory> list = AllCategories.Where((TextSourceCategory c) => c.IsSelected).ToList();
		if (list.Any())
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (TextSourceCategory item in list)
			{
				Element element = null;
				element = ((!item.BuiltInCategory.HasValue) ? new FilteredElementCollector(ajxbvDqKt3).OfClass(item.Type).WhereElementIsNotElementType().FirstOrDefault() : new FilteredElementCollector(ajxbvDqKt3).OfCategory(item.BuiltInCategory.Value).WhereElementIsNotElementType().FirstOrDefault());
				if (element == null)
				{
					continue;
				}
				foreach (Parameter parameter in element.Parameters)
				{
					if (parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
					{
						hashSet.Add(parameter.Definition.Name);
					}
				}
			}
			List<string> itemsSource = hashSet.OrderBy((string n) => n).ToList();
			string text = ((System.Windows.Controls.ComboBox)cmb_parameter_name).Text;
			((ItemsControl)cmb_parameter_name).ItemsSource = itemsSource;
			((System.Windows.Controls.ComboBox)cmb_parameter_name).Text = text;
		}
		else
		{
			((ItemsControl)cmb_parameter_name).ItemsSource = null;
		}
	}

	private void hfMDzCeDyX(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13)
		{
			Close();
		}
	}

	private void G0AbVYkbei()
	{
		string text = ((System.Windows.Controls.TextBox)txt_find).Text ?? string.Empty;
		string string_ = ((System.Windows.Controls.TextBox)txt_replace).Text ?? string.Empty;
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_use_parameter).IsChecked == true;
		string text2 = ((System.Windows.Controls.ComboBox)cmb_parameter_name).Text?.Trim();
		if (valueOrDefault && string.IsNullOrWhiteSpace(text2))
		{
			JsabBaZ1Uk.Clear();
			lbl_status.Text = "Vui lòng chọn hoặc nhập tên Parameter.";
			return;
		}
		SearchScope searchScope = Dcwbsh8BY9();
		if (searchScope != SearchScope.Selection || cf8bbd7cq1.Selection.GetElementIds().Any())
		{
			bool valueOrDefault2;
			StringComparison stringComparison_ = ((valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)chk_case_sensitive).IsChecked == true) ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
			List<TextReplacementResult> list = new List<TextReplacementResult>();
			foreach (TextSourceCategory item in AllCategories.Where((TextSourceCategory c) => c.IsSelected).ToList())
			{
				foreach (Element item2 in reEbnjPwyn(item, searchScope))
				{
					string text3 = null;
					if (valueOrDefault)
					{
						Parameter parameter = item2.LookupParameter(text2);
						if (parameter != null && parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
						{
							text3 = parameter.AsString();
						}
					}
					else if (item.Getter != null)
					{
						try
						{
							text3 = item.Getter(item2);
						}
						catch
						{
						}
					}
					bool flag = string.IsNullOrEmpty(text) || (text3 != null && ePdbHA3OnF(text3, text, stringComparison_));
					if ((text3 != null) & flag)
					{
						string string_2 = ((!string.IsNullOrEmpty(text)) ? mi5bUa34D0(text3, text, string_, valueOrDefault2) : text3);
						list.Add(new TextReplacementResult(item.DisplayName, text3, string_2, item2.Id));
					}
				}
			}
			JsabBaZ1Uk.Clear();
			foreach (TextReplacementResult item3 in list)
			{
				JsabBaZ1Uk.Add(item3);
			}
			lbl_status.Text = $"Tìm thấy {JsabBaZ1Uk.Count} mục.";
		}
		else
		{
			JsabBaZ1Uk.Clear();
			lbl_status.Text = "Chưa chọn đối tượng nào.";
		}
	}

	private IEnumerable<Element> reEbnjPwyn(TextSourceCategory textSourceCategory_0, SearchScope searchScope_0)
	{
		if (textSourceCategory_0.CustomCollector != null)
		{
			try
			{
				return textSourceCategory_0.CustomCollector(ajxbvDqKt3, searchScope_0, cf8bbd7cq1);
			}
			catch (Exception ex)
			{
				Log("Loi khi quet phan tu cho {0}: {1}", textSourceCategory_0.DisplayName, ex.Message);
				return Enumerable.Empty<Element>();
			}
		}
		FilteredElementCollector filteredElementCollector = ((searchScope_0 == SearchScope.ActiveView) ? new FilteredElementCollector(ajxbvDqKt3, ajxbvDqKt3.ActiveView.Id) : new FilteredElementCollector(ajxbvDqKt3));
		if (!textSourceCategory_0.BuiltInCategory.HasValue)
		{
			filteredElementCollector.OfClass(textSourceCategory_0.Type);
		}
		else
		{
			filteredElementCollector.OfCategory(textSourceCategory_0.BuiltInCategory.Value);
		}
		IList<Element> list = filteredElementCollector.WhereElementIsNotElementType().ToElements();
		if (searchScope_0 != SearchScope.Selection)
		{
			return list;
		}
		ICollection<ElementId> ye4TGOBagaw = cf8bbd7cq1.Selection.GetElementIds();
		return list.Where((Element e) => ye4TGOBagaw.Contains(e.Id));
	}

	private SearchScope Dcwbsh8BY9()
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)rb_scope_selection).IsChecked == true)
		{
			return SearchScope.Selection;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)rb_scope_active_view).IsChecked == true)
		{
			return SearchScope.ActiveView;
		}
		return SearchScope.Project;
	}

	private static bool ePdbHA3OnF(string string_0, string string_1, StringComparison stringComparison_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		return string_0.IndexOf(string_1, stringComparison_0) >= 0;
	}

	private static string mi5bUa34D0(string string_0, string string_1, string string_2, bool bool_2)
	{
		object obj;
		if (bool_2)
		{
			if (string_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = string_0.Replace(string_1, string_2);
				if (obj != null)
				{
					goto IL_000d;
				}
			}
			obj = string.Empty;
			goto IL_000d;
		}
		return Regex.Replace(string_0 ?? string.Empty, Regex.Escape(string_1), string_2 ?? string.Empty, RegexOptions.IgnoreCase);
		IL_000d:
		return (string)obj;
	}

	private void S6nbLcyOFB(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)txt_find).Text))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterSearchText);
			return;
		}
		if (JsabBaZ1Uk.Count != 0)
		{
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_use_parameter).IsChecked == true;
			string text = ((System.Windows.Controls.ComboBox)cmb_parameter_name).Text?.Trim();
			int num = 0;
			Log("--- Bắt đầu phiên thay thế ---");
			using Transaction transaction = new Transaction(ajxbvDqKt3, "Find and Replace Text");
			try
			{
				transaction.Start();
				foreach (TextReplacementResult SE3TGgoJ83A in JsabBaZ1Uk)
				{
					Element element = ajxbvDqKt3.GetElement(SE3TGgoJ83A.ElementId);
					if (element == null)
					{
						continue;
					}
					try
					{
						if (!valueOrDefault)
						{
							TextSourceCategory textSourceCategory2 = AllCategories.FirstOrDefault((TextSourceCategory c) => c.DisplayName == SE3TGgoJ83A.Kind);
							if (textSourceCategory2 != null && textSourceCategory2.Setter != null)
							{
								textSourceCategory2.Setter(element, SE3TGgoJ83A.Replacement);
								num++;
								Log("{0} (ID: {1}): Đổi giá trị từ '{2}' -> '{3}'", SE3TGgoJ83A.Kind, SE3TGgoJ83A.ElementId, SE3TGgoJ83A.Original, SE3TGgoJ83A.Replacement);
							}
						}
						else
						{
							Parameter parameter = element.LookupParameter(text);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(SE3TGgoJ83A.Replacement);
								num++;
								Log("{0} (ID: {1}): Đổi tham số '{2}' từ '{3}' -> '{4}'", SE3TGgoJ83A.Kind, SE3TGgoJ83A.ElementId, text, SE3TGgoJ83A.Original, SE3TGgoJ83A.Replacement);
							}
						}
					}
					catch (Exception ex)
					{
						Log("Lỗi ID {0}: {1}", SE3TGgoJ83A.ElementId, ex.Message);
					}
				}
				transaction.Commit();
				lbl_status.Text = string.Format(Strings.Common_Msg_ReplacedCount, num);
				TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ReplacedCount, num));
				G0AbVYkbei();
				return;
			}
			catch (Exception ex2)
			{
				if (transaction.HasStarted())
				{
					transaction.RollBack();
				}
				Log("Lỗi thực thi: {0}", ex2);
				TaskDialog.Show(Strings.Common_Dialog_Error, "Đã xảy ra lỗi trong quá trình thực thi. Xem log để biết chi tiết.");
				return;
			}
			finally
			{
				Log("--- Kết thúc phiên thay thế ---");
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoItemToReplace);
	}

	private void Log(string message, params object[] args)
	{
		try
		{
			string value = string.Format(message, args);
			File.AppendAllText(ddibwLfkgl, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {value}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void AaKbCBqOyn(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void o9tbiOxVYl(object sender, RoutedEventArgs e)
	{
		TaskDialog.Show(Strings.Common_Msg_UserGuide, "1. Nhập nội dung cần tìm và nội dung thay thế.\n2. Chọn phạm vi tìm kiếm (Toàn bộ dự án, View hiện hành, hoặc Đối tượng đang chọn).\n3. Chọn loại đối tượng muốn áp dụng ở danh sách bên phải (Chia thành 2 cột 2D và 3D).\n4. Tùy chọn 'Tìm theo Parameter': Cho phép tìm và thay thế giá trị của một tham số cụ thể. Danh sách Parameter sẽ tự động tải dựa trên các đối tượng đã chọn.\n5. Nhấn 'Thực thi Thay thế' để áp dụng thay đổi.");
	}

	private void HmibeEb1Yu(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_use_parameter).IsChecked == true;
		((UIElement)grid_parameter_input).Visibility = ((!valueOrDefault) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)lbl_param_hint).Visibility = ((!valueOrDefault) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (valueOrDefault)
		{
			zX1DtlcqAa();
		}
		G0AbVYkbei();
	}

	private void JDwbl5CBhe(object sender, RoutedEventArgs e)
	{
		foreach (TextSourceCategory allCategory in AllCategories)
		{
			allCategory.IsSelected = true;
		}
		tayDp41Tvv();
		zX1DtlcqAa();
		G0AbVYkbei();
	}

	private void f7SbMvWSQb(object sender, RoutedEventArgs e)
	{
		foreach (TextSourceCategory allCategory in AllCategories)
		{
			allCategory.IsSelected = false;
		}
		tayDp41Tvv();
		zX1DtlcqAa();
		G0AbVYkbei();
	}

	private void HX1b9MIS0j(Element element_0, string string_0)
	{
		if (!(element_0 is GraphicsStyle { GraphicsStyleCategory: { } graphicsStyleCategory } graphicsStyle))
		{
			return;
		}
		Category category = ajxbvDqKt3.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category == null)
		{
			return;
		}
		if (category.SubCategories.Contains(string_0))
		{
			GraphicsStyle graphicsStyle2 = category.SubCategories.get_Item(string_0).GetGraphicsStyle(GraphicsStyleType.Projection);
			if (graphicsStyle2 == null)
			{
				return;
			}
			OOPbxgBTBk(graphicsStyle, graphicsStyle2);
			try
			{
				ajxbvDqKt3.Delete(graphicsStyleCategory.Id);
				return;
			}
			catch
			{
				return;
			}
		}
		Category category2 = ajxbvDqKt3.Settings.Categories.NewSubcategory(category, string_0);
		if (category2 == null)
		{
			return;
		}
		category2.LineColor = graphicsStyleCategory.LineColor;
		int? lineWeight = graphicsStyleCategory.GetLineWeight(GraphicsStyleType.Projection);
		if (lineWeight.HasValue)
		{
			category2.SetLineWeight(lineWeight.Value, GraphicsStyleType.Projection);
		}
		ElementId linePatternId = graphicsStyleCategory.GetLinePatternId(GraphicsStyleType.Projection);
		if (linePatternId != null && linePatternId != ElementId.InvalidElementId)
		{
			category2.SetLinePatternId(linePatternId, GraphicsStyleType.Projection);
		}
		GraphicsStyle graphicsStyle3 = category2.GetGraphicsStyle(GraphicsStyleType.Projection);
		if (graphicsStyle3 != null)
		{
			OOPbxgBTBk(graphicsStyle, graphicsStyle3);
		}
		try
		{
			ajxbvDqKt3.Delete(graphicsStyleCategory.Id);
		}
		catch (Exception ex)
		{
			Log("Khong the xoa Line Style cu {0}: {1}", graphicsStyleCategory.Name, ex.Message);
		}
	}

	private void OOPbxgBTBk(GraphicsStyle graphicsStyle_0, GraphicsStyle graphicsStyle_1)
	{
		foreach (CurveElement item in new FilteredElementCollector(ajxbvDqKt3).OfClass(typeof(CurveElement)).Cast<CurveElement>())
		{
			if (item.LineStyle != null && item.LineStyle.Id == graphicsStyle_0.Id)
			{
				try
				{
					item.LineStyle = graphicsStyle_1;
				}
				catch (Exception ex)
				{
					Log("Loi khi gan lai Line Style cho element {0}: {1}", item.Id, ex.Message);
				}
			}
		}
	}

	private void GM2bmTuqqF([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}


	[CompilerGenerated]
	private void lPjbjMr9GR(object sender, TextChangedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void YtZbNHWCAI(object sender, TextChangedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void CFEbcTVEl4(object sender, TextChangedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void hgwbTTQOge(object sender, SelectionChangedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void oQxb3e0y8B(object sender, RoutedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void qi1bZ1mo2r(object sender, RoutedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void BDSbPGtsgI(object sender, RoutedEventArgs e)
	{
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void wBZbRjgy6q()
	{
		tayDp41Tvv();
		zX1DtlcqAa();
		G0AbVYkbei();
	}

	[CompilerGenerated]
	private void oCPbJiDtCY(Element element_0, string string_0)
	{
		HX1b9MIS0j(element_0, string_0);
	}

	internal static bool igmArth58vkEOGiabe99()
	{
		return SLt5cih5WcHPvyIoUI94 == null;
	}
}
