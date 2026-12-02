using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class MultiMcdDetailingViewModel : ObservableObject
{
	private UIApplication LvTUKIAEtHS;

	private MultiMcdDetailingHandler kdMUKyLOluP;

	private ExternalEvent R6aUKSMwMKB;

	[CompilerGenerated]
	private Action VNgUKWkO3sX;

	[CompilerGenerated]
	private ICommand rjoUK89KhoB;

	[CompilerGenerated]
	private ICommand ldxUK5OxxE4;

	[CompilerGenerated]
	private ObservableCollection<McdViewItem> q04UKu7Mg4D = new ObservableCollection<McdViewItem>();

	[CompilerGenerated]
	private ICollectionView dupUK1xtCKi;

	private string SCLUK7DMwhG = "";

	private bool xN3UKOF4RSM = true;

	[CompilerGenerated]
	private AutoDimRebarMcdViewModel cg9UKqUwlxR;

	internal static object nVuKQTwwpJoRyamwOpMW;

	public Action CloseWindowAction
	{
		[CompilerGenerated]
		get
		{
			return VNgUKWkO3sX;
		}
		[CompilerGenerated]
		set
		{
			VNgUKWkO3sX = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return rjoUK89KhoB;
		}
		[CompilerGenerated]
		private set
		{
			rjoUK89KhoB = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return ldxUK5OxxE4;
		}
		[CompilerGenerated]
		private set
		{
			ldxUK5OxxE4 = value;
		}
	}

	public ObservableCollection<McdViewItem> Views
	{
		[CompilerGenerated]
		get
		{
			return q04UKu7Mg4D;
		}
		[CompilerGenerated]
		set
		{
			q04UKu7Mg4D = value;
		}
	}

	public ICollectionView GroupedViews
	{
		[CompilerGenerated]
		get
		{
			return dupUK1xtCKi;
		}
		[CompilerGenerated]
		private set
		{
			dupUK1xtCKi = value;
		}
	}

	public string SearchText
	{
		get
		{
			return SCLUK7DMwhG;
		}
		set
		{
			SCLUK7DMwhG = value;
			OnPropertyChanged("SearchText");
			ICollectionView groupedViews = GroupedViews;
			if (groupedViews != null)
			{
				groupedViews.Refresh();
			}
		}
	}

	public bool SelectAll
	{
		get
		{
			return xN3UKOF4RSM;
		}
		set
		{
			xN3UKOF4RSM = value;
			OnPropertyChanged("SelectAll");
			foreach (McdViewItem view in Views)
			{
				view.IsSelected = value;
			}
		}
	}

	public AutoDimRebarMcdViewModel ConfigViewModel
	{
		[CompilerGenerated]
		get
		{
			return cg9UKqUwlxR;
		}
		[CompilerGenerated]
		set
		{
			cg9UKqUwlxR = value;
		}
	}

	public MultiMcdDetailingViewModel(UIApplication uiapplication_1, ExternalEvent externalEvent_1, MultiMcdDetailingHandler multiMcdDetailingHandler_1, List<ElementId> list_0 = null)
	{
		LvTUKIAEtHS = uiapplication_1;
		R6aUKSMwMKB = externalEvent_1;
		kdMUKyLOluP = multiMcdDetailingHandler_1;
		ConfigViewModel = new AutoDimRebarMcdViewModel(uiapplication_1.ActiveUIDocument, new List<FamilyInstance>());
		ConfigViewModel.IsAutoDetectMode = true;
		ExecuteCommand = new RelayCommand(DSlUKf927Dn);
		CloseCommand = new RelayCommand(Close);
		AxWUKXi8uNJ(list_0);
	}

	private void AxWUKXi8uNJ(List<ElementId> list_0)
	{
		Views.Clear();
		Document document = LvTUKIAEtHS.ActiveUIDocument.Document;
		List<ViewSection> list = (from ViewSection v in new FilteredElementCollector(document).OfClass(typeof(ViewSection))
			where !v.IsTemplate && (v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail)
			select v).ToList();
		List<Viewport> list2 = new FilteredElementCollector(document).OfClass(typeof(Viewport)).Cast<Viewport>().ToList();
		Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
		foreach (Viewport item in list2)
		{
			if (document.GetElement(item.SheetId) is ViewSheet viewSheet)
			{
				dictionary[item.ViewId] = viewSheet.SheetNumber;
			}
		}
		List<McdViewItem> list3 = new List<McdViewItem>();
		if (list_0 == null)
		{
			foreach (ViewSection item2 in list)
			{
				if (!dictionary.ContainsKey(item2.Id) && (item2.Name.ToUpper().Contains("MCD") || item2.Name.ToUpper().Contains("DẦM") || item2.Name.ToUpper().Contains("DAM") || item2.Name.ToUpper().Contains("D")))
				{
					list3.Add(new McdViewItem
					{
						View = item2,
						IsOnSheet = false,
						SheetNumber = ""
					});
				}
			}
		}
		else
		{
			HashSet<ElementId> D7RPxSiylq7 = new HashSet<ElementId>(list_0);
			foreach (ViewSection item3 in list.Where((ViewSection s) => D7RPxSiylq7.Contains(s.Id)))
			{
				list3.Add(new McdViewItem
				{
					View = item3,
					IsOnSheet = dictionary.ContainsKey(item3.Id),
					SheetNumber = ((!dictionary.ContainsKey(item3.Id)) ? "" : dictionary[item3.Id])
				});
			}
		}
		list3 = list3.OrderBy((McdViewItem x) => x.Name).ToList();
		foreach (McdViewItem item4 in list3)
		{
			Views.Add(item4);
		}
		GroupedViews = CollectionViewSource.GetDefaultView(Views);
		GroupedViews.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("GroupName"));
		GroupedViews.Filter = yJdUK0UrkMc;
	}

	private bool yJdUK0UrkMc(object object_2)
	{
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			if (!(object_2 is McdViewItem { Name: var name }))
			{
				return false;
			}
			if (name != null)
			{
				return name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	public void h5vUK2Mi6Kp(string string_1, string string_2)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		foreach (McdViewItem item in Views.Where((McdViewItem v) => v.GroupName == string_1))
		{
			item.SelectedConfigName = string_2;
		}
	}

	private void DSlUKf927Dn(object object_2)
	{
		List<McdViewItem> list = Views.Where((McdViewItem v) => v.IsSelected).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một view MCD để chạy.");
			return;
		}
		kdMUKyLOluP.SelectedItems = list;
		kdMUKyLOluP.ConfigViewModel = ConfigViewModel;
		R6aUKSMwMKB.Raise();
	}

	private void Close(object obj)
	{
		CloseWindowAction?.Invoke();
	}

	internal static bool fa7I75wwt1QNVkqESeGf()
	{
		return nVuKQTwwpJoRyamwOpMW == null;
	}
}
