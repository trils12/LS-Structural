using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

using Parameter = Autodesk.Revit.DB.Parameter;

public class CopyElementsFromLinkViewModel : INotifyPropertyChanged
{
	public class IdP1GGZiTUoHxVuN8HsH : ISelectionFilter
	{
		private readonly object k3KZi3DQgQc;

		private readonly List<ElementId> yEuZiZ2ZkIA;

		private static object IiDXH0XcNAclbq28yelO;

		public IdP1GGZiTUoHxVuN8HsH(RevitLinkInstance revitLinkInstance_0, List<ElementId> list_1)
		{
			k3KZi3DQgQc = revitLinkInstance_0;
			yEuZiZ2ZkIA = list_1;
		}

		public bool AllowElement(Element element_0)
		{
			return element_0.Id == ((Element)k3KZi3DQgQc).Id;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			Document linkDocument = ((RevitLinkInstance)k3KZi3DQgQc).GetLinkDocument();
			if (linkDocument != null)
			{
				Element element = linkDocument.GetElement(reference_0.LinkedElementId);
				if (element != null && yEuZiZ2ZkIA.Contains(element.Category.Id))
				{
					return true;
				}
			}
			return false;
		}

		internal static bool pHXvAeXccgTKAw0dA0fM()
		{
			return IiDXH0XcNAclbq28yelO == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public Element OhRZivpWtwV;

		public CopyElementsFromLinkViewModel OdiZiBciYDI;

		private static _003C_003Ec__DisplayClass81_0 YTjyivXcbPNAWQqhy89i;

		internal bool UgGZiDcceV3(CopyElementsFromLinkCategoryFamilyMapping m)
		{
			return m.CategoryId.bqynAg4Pog4() == OhRZivpWtwV.Category.Id.bqynAg4Pog4();
		}

		internal double? CUoZib46Rp5(Element e, string[] names)
		{
			foreach (string name in names)
			{
				Parameter parameter = e.LookupParameter(name);
				if (parameter == null)
				{
					parameter = e.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
				}
				if (parameter == null)
				{
					Element element = OdiZiBciYDI.rSwH9oF2ujs.GetElement(e.GetTypeId());
					if (element != null)
					{
						parameter = element.LookupParameter(name);
					}
				}
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					return parameter.AsDouble();
				}
			}
			return null;
		}

		internal static bool XMLS7nXcv8ZH1I1wGPY9()
		{
			return YTjyivXcbPNAWQqhy89i == null;
		}
	}

	private readonly UIDocument YH2H94pHo9n;

	private readonly Document rSwH9oF2ujs;

	private RevitLinkInstance DZCH9ktAJ4k;

	private bool WLdH9ASgZqr;

	private string eAGH9FmscaJ;

	[CompilerGenerated]
	private readonly ObservableCollection<RevitLinkInstance> ogsH9YPkpIT = new ObservableCollection<RevitLinkInstance>();

	[CompilerGenerated]
	private readonly ObservableCollection<LinkCategoryItem> NvTH9d2pCOx = new ObservableCollection<LinkCategoryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LinkElementItem> FTEH9pGpEh7 = new ObservableCollection<LinkElementItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> hTYH9t0mk2r = new ObservableCollection<string>();

	private string zHCH9zmZWYe;

	private bool VJ0HxVndxwN;

	private string ggfHxnhw5gh;

	[CompilerGenerated]
	private readonly ObservableCollection<CopyElementsFromLinkCategoryFamilyMapping> FIRHxs9suNK = new ObservableCollection<CopyElementsFromLinkCategoryFamilyMapping>();

	private bool lvoHxHNwy0f;

	private string bNXHxU5y6do;

	[CompilerGenerated]
	private readonly ICollectionView q8QHxLfTfc7;

	[CompilerGenerated]
	private readonly ICommand bH2HxCuRQFc;

	[CompilerGenerated]
	private readonly ICommand WEJHxiprAUc;

	[CompilerGenerated]
	private readonly ICommand Dw3HxeKKFaa;

	[CompilerGenerated]
	private readonly ICommand DRoHxlxJK4Q;

	private readonly ExternalEvent CyAHxMHpC3f;

	private readonly CopyElementsHandler BLcHx9RXagQ;

	internal static object jaTV9Ywm6WZJ6nludGeJ;

	public ObservableCollection<RevitLinkInstance> Links
	{
		[CompilerGenerated]
		get
		{
			return ogsH9YPkpIT;
		}
	}

	public ObservableCollection<LinkCategoryItem> Categories
	{
		[CompilerGenerated]
		get
		{
			return NvTH9d2pCOx;
		}
	}

	public ObservableCollection<LinkElementItem> FoundElements
	{
		[CompilerGenerated]
		get
		{
			return FTEH9pGpEh7;
		}
	}

	public ObservableCollection<string> ParameterNames
	{
		[CompilerGenerated]
		get
		{
			return hTYH9t0mk2r;
		}
	}

	public string SelectedParameter
	{
		get
		{
			return zHCH9zmZWYe;
		}
		set
		{
			zHCH9zmZWYe = value;
			OnPropertyChanged("SelectedParameter");
		}
	}

	public bool IsFilterEnabled
	{
		get
		{
			return VJ0HxVndxwN;
		}
		set
		{
			VJ0HxVndxwN = value;
			OnPropertyChanged("IsFilterEnabled");
		}
	}

	public string FilterValue
	{
		get
		{
			return ggfHxnhw5gh;
		}
		set
		{
			ggfHxnhw5gh = value;
			OnPropertyChanged("FilterValue");
		}
	}

	public ObservableCollection<CopyElementsFromLinkCategoryFamilyMapping> Mappings
	{
		[CompilerGenerated]
		get
		{
			return FIRHxs9suNK;
		}
	}

	public bool IsMappingVisible
	{
		get
		{
			return lvoHxHNwy0f;
		}
		set
		{
			lvoHxHNwy0f = value;
			OnPropertyChanged("IsMappingVisible");
		}
	}

	public string CategorySearchText
	{
		get
		{
			return bNXHxU5y6do;
		}
		set
		{
			if (bNXHxU5y6do != value)
			{
				bNXHxU5y6do = value;
				OnPropertyChanged("CategorySearchText");
				CategoriesView.Refresh();
			}
		}
	}

	public ICollectionView CategoriesView
	{
		[CompilerGenerated]
		get
		{
			return q8QHxLfTfc7;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return bH2HxCuRQFc;
		}
	}

	public ICommand CopyCommand
	{
		[CompilerGenerated]
		get
		{
			return WEJHxiprAUc;
		}
	}

	public ICommand RemoveItemCommand
	{
		[CompilerGenerated]
		get
		{
			return Dw3HxeKKFaa;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return DRoHxlxJK4Q;
		}
	}

	public RevitLinkInstance SelectedLink
	{
		get
		{
			return DZCH9ktAJ4k;
		}
		set
		{
			if (DZCH9ktAJ4k != value)
			{
				DZCH9ktAJ4k = value;
				OnPropertyChanged("SelectedLink");
				CubH9QLPBmY();
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool SelectAllCategories
	{
		get
		{
			return WLdH9ASgZqr;
		}
		set
		{
			if (WLdH9ASgZqr == value)
			{
				return;
			}
			WLdH9ASgZqr = value;
			OnPropertyChanged("SelectAllCategories");
			foreach (LinkCategoryItem category in Categories)
			{
				category.IsSelected = value;
			}
			m9pH96coxMO();
			vtVH9rXf2ij();
		}
	}

	public string StatusMessage
	{
		get
		{
			return eAGH9FmscaJ;
		}
		set
		{
			eAGH9FmscaJ = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CopyElementsFromLinkViewModel(UIDocument uidocument_1, ExternalEvent externalEvent_1, CopyElementsHandler copyElementsHandler_1)
	{
		YH2H94pHo9n = uidocument_1;
		rSwH9oF2ujs = uidocument_1.Document;
		CyAHxMHpC3f = externalEvent_1;
		BLcHx9RXagQ = copyElementsHandler_1;
		BLcHx9RXagQ.ViewModel = this;
		q8QHxLfTfc7 = CollectionViewSource.GetDefaultView(Categories);
		CategoriesView.Filter = FilterCategories;
		XEhH9waOxeC();
		bH2HxCuRQFc = new BeamRelayCommand((object object_1) =>
		{
			lAqH905ENgq(object_1);
		}, (object object_1) => OmcH9X5s1tl());
		WEJHxiprAUc = new BeamRelayCommand((object object_1) =>
		{
			yA1H9IWuZH2();
		}, (object object_1) => JlrH9fk0GMq());
		Dw3HxeKKFaa = new BeamRelayCommand((object object_1) =>
		{
			cSPH91YrjFT(object_1);
		});
		DRoHxlxJK4Q = new BeamRelayCommand((object param) =>
		{
			(param as Window)?.Close();
		});
	}

	private void XEhH9waOxeC()
	{
		Links.Clear();
		foreach (RevitLinkInstance item in new FilteredElementCollector(rSwH9oF2ujs).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
		{
			Links.Add(item);
		}
		if (Links.Count > 0)
		{
			SelectedLink = Links[0];
		}
	}

	private void CubH9QLPBmY()
	{
		Categories.Clear();
		if (SelectedLink == null)
		{
			return;
		}
		Document linkDocument = SelectedLink.GetLinkDocument();
		if (linkDocument == null)
		{
			return;
		}
		Categories categories = linkDocument.Settings.Categories;
		List<LinkCategoryItem> list = new List<LinkCategoryItem>();
		foreach (Category item in categories)
		{
			if (item.CategoryType == CategoryType.Model && item.CanAddSubcategory)
			{
				list.Add(new LinkCategoryItem(item));
			}
		}
		foreach (LinkCategoryItem item2 in list.OrderBy((LinkCategoryItem x) => x.Name))
		{
			item2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsSelected")
				{
					m9pH96coxMO();
					vtVH9rXf2ij();
				}
			};
			Categories.Add(item2);
		}
	}

	private void m9pH96coxMO()
	{
		ParameterNames.Clear();
		if (SelectedLink == null)
		{
			return;
		}
		Document linkDocument = SelectedLink.GetLinkDocument();
		if (linkDocument == null)
		{
			return;
		}
		List<LinkCategoryItem> list = Categories.Where((LinkCategoryItem c) => c.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			LinkCategoryItem zbrhNXHxxy75pQu0WIg10 = list.First();
			Element element = new FilteredElementCollector(linkDocument).OfCategoryId(zbrhNXHxxy75pQu0WIg10.Id).WhereElementIsNotElementType().FirstElement();
			if (element == null)
			{
				return;
			}
			List<string> list2 = new List<string>();
			foreach (Parameter parameter in element.Parameters)
			{
				if (!string.IsNullOrEmpty(parameter.Definition.Name))
				{
					list2.Add(parameter.Definition.Name);
				}
			}
			foreach (string item in list2.OrderBy((string n) => n).Distinct())
			{
				ParameterNames.Add(item);
			}
		}
		catch
		{
		}
	}

	private void vtVH9rXf2ij()
	{
		Mappings.Clear();
		List<LinkCategoryItem> list = Categories.Where((LinkCategoryItem c) => c.IsSelected).ToList();
		List<BuiltInCategory> source = new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Floors
		};
		foreach (LinkCategoryItem tEWZiJaxMfM in list)
		{
			if (source.Any((BuiltInCategory mc) => (int)mc == tEWZiJaxMfM.Id.bqynAg4Pog4()))
			{
				List<HostFamilyOption> list2 = new List<HostFamilyOption>();
				list2 = ((tEWZiJaxMfM.Id.bqynAg4Pog4() == -2000032) ? (from t in (from FloorType t in new FilteredElementCollector(rSwH9oF2ujs).OfClass(typeof(FloorType))
						where !t.IsFoundationSlab
						orderby t.Name
						select t).ToList()
					select new HostFamilyOption
					{
						Name = t.Name,
						SourceObject = t
					}).ToList() : (from f in (from Family f in new FilteredElementCollector(rSwH9oF2ujs).OfClass(typeof(Family))
						where f.FamilyCategoryId.bqynAg4Pog4() == tEWZiJaxMfM.Id.bqynAg4Pog4() && f.IsEditable
						orderby f.Name
						select f).ToList()
					select new HostFamilyOption
					{
						Name = f.Name,
						SourceObject = f
					}).ToList());
				if (list2.Any())
				{
					Mappings.Add(new CopyElementsFromLinkCategoryFamilyMapping(tEWZiJaxMfM.Name, tEWZiJaxMfM.Id, list2));
				}
			}
		}
		IsMappingVisible = Mappings.Count > 0;
	}

	private bool FilterCategories(object item)
	{
		if (!string.IsNullOrWhiteSpace(CategorySearchText))
		{
			if (!(item is LinkCategoryItem zbrhNXHxxy75pQu0WIg10))
			{
				return false;
			}
			return zbrhNXHxxy75pQu0WIg10.Name.IndexOf(CategorySearchText, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private bool OmcH9X5s1tl()
	{
		if (SelectedLink != null)
		{
			return Categories.Any((LinkCategoryItem c) => c.IsSelected);
		}
		return false;
	}

	private void lAqH905ENgq(object object_1)
	{
		if (SelectedLink == null)
		{
			return;
		}
		Document linkDocument = SelectedLink.GetLinkDocument();
		if (linkDocument == null)
		{
			return;
		}
		Window window = object_1 as Window;
		window?.Hide();
		try
		{
			List<ElementId> list = (from c in Categories
				where c.IsSelected
				select c.Id).ToList();
			if (list.Count == 0)
			{
				window?.Show();
				MessageBox.Show(Strings.Common_Msg_SelectAtLeast1Category, Strings.Common_Dialog_Notice);
				return;
			}
			IdP1GGZiTUoHxVuN8HsH selectionFilter = new IdP1GGZiTUoHxVuN8HsH(SelectedLink, list);
			IList<Reference> list2 = YH2H94pHo9n.Selection.PickObjects(ObjectType.LinkedElement, selectionFilter, Strings.Common_Msg_SelectFromLink);
			FoundElements.Clear();
			int num = 0;
			foreach (Reference item in list2)
			{
				Element element = linkDocument.GetElement(item.LinkedElementId);
				if (element != null && (!IsFilterEnabled || string.IsNullOrWhiteSpace(SelectedParameter) || eCxH92fwOXV(element)))
				{
					FoundElements.Add(new LinkElementItem(element));
					num++;
				}
			}
			StatusMessage = string.Format(Strings.Common_Msg_SelectedObjects, num);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			StatusMessage = Strings.Common_Msg_CancelledSelect;
		}
		catch (Exception ex2)
		{
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
		}
		finally
		{
			window?.Show();
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private bool eCxH92fwOXV(Element element_0)
	{
		Parameter parameter = element_0.LookupParameter(SelectedParameter);
		if (parameter == null)
		{
			return false;
		}
		string text = "";
		if (parameter.HasValue)
		{
			text = parameter.AsValueString();
			if (string.IsNullOrEmpty(text))
			{
				switch (parameter.StorageType)
				{
				case StorageType.Integer:
					text = parameter.AsInteger().ToString();
					break;
				case StorageType.ElementId:
					text = parameter.AsElementId().bqynAg4Pog4().ToString();
					break;
				case StorageType.String:
					text = parameter.AsString();
					break;
				}
			}
		}
		if (string.IsNullOrWhiteSpace(FilterValue))
		{
			return !string.IsNullOrEmpty(text);
		}
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		return text.IndexOf(FilterValue, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private bool JlrH9fk0GMq()
	{
		return FoundElements.Count > 0;
	}

	private void yA1H9IWuZH2()
	{
		if (FoundElements.Count != 0 && SelectedLink != null)
		{
			StatusMessage = Strings.Common_Msg_Processing;
			CyAHxMHpC3f.Raise();
		}
	}

	public void AilH9yhHDwy(Element element_0)
	{
		_003C_003Ec__DisplayClass81_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass81_0();
		CS_0024_003C_003E8__locals12.OhRZivpWtwV = element_0;
		CS_0024_003C_003E8__locals12.OdiZiBciYDI = this;
		CopyElementsFromLinkCategoryFamilyMapping copyElementsFromLinkCategoryFamilyMapping2 = Mappings.FirstOrDefault((CopyElementsFromLinkCategoryFamilyMapping m) => m.CategoryId.bqynAg4Pog4() == CS_0024_003C_003E8__locals12.OhRZivpWtwV.Category.Id.bqynAg4Pog4());
		if (copyElementsFromLinkCategoryFamilyMapping2 != null && copyElementsFromLinkCategoryFamilyMapping2.SelectedFamily != null)
		{
			double? nullable_ = null;
			double? nullable_2 = null;
			double? nullable_3 = null;
			if (CS_0024_003C_003E8__locals12.OhRZivpWtwV.Category.Id.bqynAg4Pog4() != -2000032)
			{
				nullable_ = CS_0024_003C_003E8__locals12.CUoZib46Rp5(CS_0024_003C_003E8__locals12.OhRZivpWtwV, new string[5] { "b", "Width", "Base", "Rộng", "B" });
				nullable_2 = CS_0024_003C_003E8__locals12.CUoZib46Rp5(CS_0024_003C_003E8__locals12.OhRZivpWtwV, new string[5] { "h", "Height", "Depth", "Cao", "H" });
			}
			else
			{
				nullable_3 = CS_0024_003C_003E8__locals12.CUoZib46Rp5(CS_0024_003C_003E8__locals12.OhRZivpWtwV, new string[5] { "Thickness", "Default Thickness", "Structure", "Chiều dày", "Dày" });
			}
			ElementType elementType = pwkH9S6FTTZ(copyElementsFromLinkCategoryFamilyMapping2.SelectedFamily.SourceObject, nullable_, nullable_2, nullable_3);
			if (elementType != null && elementType.Id != CS_0024_003C_003E8__locals12.OhRZivpWtwV.GetTypeId())
			{
				CS_0024_003C_003E8__locals12.OhRZivpWtwV.ChangeTypeId(elementType.Id);
			}
		}
	}

	private ElementType pwkH9S6FTTZ(object object_1, double? nullable_0, double? nullable_1, double? nullable_2)
	{
		if (object_1 != null)
		{
			string exJZihD7lQv = oHkH9uYRhPH(nullable_0, nullable_1, nullable_2);
			if (!(object_1 is Family family))
			{
				ElementType WRDZiQncmtm = object_1 as ElementType;
				if (WRDZiQncmtm == null)
				{
					return null;
				}
				if (!wHuH9WORwHw(WRDZiQncmtm, nullable_0, nullable_1, nullable_2))
				{
					List<ElementType> list = (from ElementType t in new FilteredElementCollector(rSwH9oF2ujs).OfClass(WRDZiQncmtm.GetType())
						where t.Category.Id.bqynAg4Pog4() == WRDZiQncmtm.Category.Id.bqynAg4Pog4()
						select t).ToList();
					foreach (ElementType item in list)
					{
						if (wHuH9WORwHw(item, nullable_0, nullable_1, nullable_2))
						{
							return item;
						}
					}
					ElementType elementType = list.FirstOrDefault((ElementType t) => t.Name.Equals(exJZihD7lQv, StringComparison.OrdinalIgnoreCase));
					if (elementType == null)
					{
						try
						{
							ElementType elementType2 = WRDZiQncmtm.Duplicate(exJZihD7lQv);
							IbxH95y1C5M(elementType2, nullable_0, nullable_1, nullable_2);
							return elementType2;
						}
						catch
						{
							return WRDZiQncmtm;
						}
					}
					return elementType;
				}
				return WRDZiQncmtm;
			}
			foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
			{
				if (rSwH9oF2ujs.GetElement(familySymbolId) is ElementType elementType3 && wHuH9WORwHw(elementType3, nullable_0, nullable_1, nullable_2))
				{
					if (elementType3 is FamilySymbol { IsActive: false } familySymbol)
					{
						familySymbol.Activate();
					}
					return elementType3;
				}
			}
			foreach (ElementId familySymbolId2 in family.GetFamilySymbolIds())
			{
				if (rSwH9oF2ujs.GetElement(familySymbolId2) is ElementType elementType4 && elementType4.Name.Equals(exJZihD7lQv, StringComparison.OrdinalIgnoreCase))
				{
					if (elementType4 is FamilySymbol { IsActive: false } familySymbol2)
					{
						familySymbol2.Activate();
					}
					return elementType4;
				}
			}
			ElementId elementId = family.GetFamilySymbolIds().FirstOrDefault();
			if (!(elementId == ElementId.InvalidElementId))
			{
				if (rSwH9oF2ujs.GetElement(elementId) is ElementType elementType5)
				{
					try
					{
						ElementType elementType6 = elementType5.Duplicate(exJZihD7lQv);
						if (elementType6 != null)
						{
							IbxH95y1C5M(elementType6, nullable_0, nullable_1, nullable_2);
							if (elementType6 is FamilySymbol { IsActive: false } familySymbol3)
							{
								familySymbol3.Activate();
							}
							return elementType6;
						}
						return null;
					}
					catch (Autodesk.Revit.Exceptions.ArgumentException)
					{
						try
						{
							string name = exJZihD7lQv + "_" + Guid.NewGuid().ToString().Substring(0, 4);
							ElementType elementType7 = elementType5.Duplicate(name);
							IbxH95y1C5M(elementType7, nullable_0, nullable_1, nullable_2);
							if (elementType7 is FamilySymbol { IsActive: false } familySymbol4)
							{
								familySymbol4.Activate();
							}
							return elementType7;
						}
						catch
						{
							return null;
						}
					}
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private bool wHuH9WORwHw(ElementType elementType_0, double? nullable_0, double? nullable_1, double? nullable_2)
	{
		double num = 0.001;
		if (!nullable_2.HasValue)
		{
			if (!nullable_0.HasValue || !nullable_1.HasValue)
			{
				return false;
			}
			double? num2 = aDkH98tRtbi(elementType_0, new string[5] { "b", "Width", "Base", "Rộng", "B" });
			double? num3 = aDkH98tRtbi(elementType_0, new string[5] { "h", "Height", "Depth", "Cao", "H" });
			if (!num2.HasValue || !num3.HasValue || !(Math.Abs(num2.Value - nullable_0.Value) < num))
			{
				return false;
			}
			return Math.Abs(num3.Value - nullable_1.Value) < num;
		}
		double? num4 = aDkH98tRtbi(elementType_0, new string[5] { "Thickness", "Default Thickness", "Structure", "Chiều dày", "Dày" });
		if (!num4.HasValue)
		{
			return false;
		}
		return Math.Abs(num4.Value - nullable_2.Value) < num;
	}

	private double? aDkH98tRtbi(Element element_0, string[] string_4)
	{
		foreach (string name in string_4)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
		}
		return null;
	}

	private void IbxH95y1C5M(ElementType elementType_0, double? nullable_0, double? nullable_1, double? nullable_2)
	{
		if (nullable_2.HasValue)
		{
			HHbH9EaHb70(new string[5] { "Thickness", "Default Thickness", "Structure", "Chiều dày", "Dày" }, nullable_2.Value);
		}
		if (nullable_0.HasValue)
		{
			HHbH9EaHb70(new string[5] { "b", "Width", "Base", "Rộng", "B" }, nullable_0.Value);
		}
		if (nullable_1.HasValue)
		{
			HHbH9EaHb70(new string[5] { "h", "Height", "Depth", "Cao", "H" }, nullable_1.Value);
		}
		void HHbH9EaHb70(string[] string_4, double double_0)
		{
			foreach (string name in string_4)
			{
				Parameter parameter = elementType_0.LookupParameter(name);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(double_0);
					break;
				}
			}
		}
	}

	private string oHkH9uYRhPH(double? nullable_0, double? nullable_1, double? nullable_2)
	{
		if (!nullable_2.HasValue)
		{
			if (!nullable_0.HasValue || !nullable_1.HasValue)
			{
				return "New Type";
			}
			int value = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(nullable_0.Value, UnitTypeId.Millimeters));
			int value2 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(nullable_1.Value, UnitTypeId.Millimeters));
			return $"{value}x{value2}mm";
		}
		int value3 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(nullable_2.Value, UnitTypeId.Millimeters));
		return $"{value3}mm";
	}

	private void cSPH91YrjFT(object object_1)
	{
		List<LinkElementItem> list = new List<LinkElementItem>();
		if (!(object_1 is IList list2))
		{
			if (object_1 is LinkElementItem item)
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (object item3 in list2)
			{
				if (item3 is LinkElementItem item2)
				{
					list.Add(item2);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (LinkElementItem item4 in list)
		{
			FoundElements.Remove(item4);
		}
		StatusMessage = $"Đã xóa {list.Count} đối tượng. Còn lại: {FoundElements.Count}";
		CommandManager.InvalidateRequerySuggested();
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void rTxH97IN4Ux(object object_1)
	{
		lAqH905ENgq(object_1);
	}

	[CompilerGenerated]
	private bool CSWH9OUCHjO(object object_1)
	{
		return OmcH9X5s1tl();
	}

	[CompilerGenerated]
	private void FFxH9qAuA3o(object object_1)
	{
		yA1H9IWuZH2();
	}

	[CompilerGenerated]
	private bool yRLH9gZwc2e(object object_1)
	{
		return JlrH9fk0GMq();
	}

	[CompilerGenerated]
	private void J0XH9aW9NMP(object object_1)
	{
		cSPH91YrjFT(object_1);
	}

	[CompilerGenerated]
	private void Qc4H9KnPiKU(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			m9pH96coxMO();
			vtVH9rXf2ij();
		}
	}

	internal static bool katjpiwmrGTpcbQudCwG()
	{
		return jaTV9Ywm6WZJ6nludGeJ == null;
	}
}
