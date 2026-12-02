using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Parameter.CopyViewFromLink;

public class CopyViewFromLinkViewModel : INotifyPropertyChanged
{
	public class W556mtZir1sO43ZeFj7d : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private readonly ElementId SZKZiX5FZXI;

		[CompilerGenerated]
		private readonly string iSgZi0s5KQv;

		[CompilerGenerated]
		private readonly string hccZi2JBuTY;

		private bool M3MZiftCkpD;

		private string NgkZiIC2HMt;

		private string Y88ZiygY4hu = "San sang";

		private static object oVOOpZXcfKx8tJhT4eYL;

		public ElementId SourceViewId
		{
			[CompilerGenerated]
			get
			{
				return SZKZiX5FZXI;
			}
		}

		public string OriginalName
		{
			[CompilerGenerated]
			get
			{
				return iSgZi0s5KQv;
			}
		}

		public string ViewType
		{
			[CompilerGenerated]
			get
			{
				return hccZi2JBuTY;
			}
		}

		public bool IsSelected
		{
			get
			{
				return M3MZiftCkpD;
			}
			set
			{
				if (M3MZiftCkpD != value)
				{
					M3MZiftCkpD = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
				}
			}
		}

		public string NewName
		{
			get
			{
				return NgkZiIC2HMt;
			}
			set
			{
				if (NgkZiIC2HMt != value)
				{
					NgkZiIC2HMt = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("NewName"));
				}
			}
		}

		public string Status
		{
			get
			{
				return Y88ZiygY4hu;
			}
			set
			{
				if (Y88ZiygY4hu != value)
				{
					Y88ZiygY4hu = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Status"));
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public W556mtZir1sO43ZeFj7d(ElementId elementId_1, string string_4, string string_5)
		{
			SZKZiX5FZXI = elementId_1;
			iSgZi0s5KQv = string_4;
			NewName = string_4;
			hccZi2JBuTY = string_5;
		}

		internal static bool QvhacyXcIB9KryPI0VYk()
		{
			return oVOOpZXcfKx8tJhT4eYL == null;
		}
	}

	private readonly UIDocument F1aHxFnevmh;

	private readonly Document JoYHxYSweHN;

	private readonly ExternalEvent OlGHxdXuksF;

	private readonly CopyViewFromLinkHandler U3MHxpocNI6;

	[CompilerGenerated]
	private readonly ObservableCollection<SourceDocumentItem> mdjHxtD8pf0 = new ObservableCollection<SourceDocumentItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> FgGHxzZZpDV = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> C19HmVF1Vm4 = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> Wx2Hmng6KRV = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> WKhHmsedQ0s = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> yMXHmHw5vnx = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ObservableCollection<W556mtZir1sO43ZeFj7d> QG8HmUTSmrl = new ObservableCollection<W556mtZir1sO43ZeFj7d>();

	[CompilerGenerated]
	private readonly ICollectionView AvDHmLEu91b;

	[CompilerGenerated]
	private readonly ICollectionView BiTHmCbi2Wx;

	[CompilerGenerated]
	private readonly ICollectionView bOqHmiZThMb;

	[CompilerGenerated]
	private readonly ICollectionView XgAHmeDAFEW;

	[CompilerGenerated]
	private readonly ICollectionView bdwHml8LjdO;

	[CompilerGenerated]
	private readonly ICommand dGcHmMYT7k0;

	[CompilerGenerated]
	private readonly ICommand c4NHm9RRT2k;

	[CompilerGenerated]
	private readonly ICommand XKIHmxXK2Se;

	[CompilerGenerated]
	private readonly ICommand NtfHmmgkx31;

	[CompilerGenerated]
	private readonly ICommand li3HmjIe7bE;

	[CompilerGenerated]
	private readonly ICommand Ei5HmNEo9sw;

	[CompilerGenerated]
	private readonly ICommand huLHmcPFWYG;

	private SourceDocumentItem hl0HmTndJLK;

	private string rqwHm350j0Y;

	private bool PyuHmZRX9DH;

	private bool FY4HmPv3hSQ;

	private bool eKLHmRMPHRq;

	private bool akNHmJm3U2y;

	private bool uUFHmD189yF;

	private bool ndTHmbb9sAJ;

	private string blAHmv7GTDa = "San sang";

	private int qIuHmB90Z50;

	internal static object HFHUrAwmaBvUHvAUoQec;

	public ObservableCollection<SourceDocumentItem> SourceDocuments
	{
		[CompilerGenerated]
		get
		{
			return mdjHxtD8pf0;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> LegendItems
	{
		[CompilerGenerated]
		get
		{
			return FgGHxzZZpDV;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> DraftingItems
	{
		[CompilerGenerated]
		get
		{
			return C19HmVF1Vm4;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> ScheduleItems
	{
		[CompilerGenerated]
		get
		{
			return Wx2Hmng6KRV;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> TemplateItems
	{
		[CompilerGenerated]
		get
		{
			return WKhHmsedQ0s;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> FilterItems
	{
		[CompilerGenerated]
		get
		{
			return yMXHmHw5vnx;
		}
	}

	public ObservableCollection<W556mtZir1sO43ZeFj7d> SelectedItems
	{
		[CompilerGenerated]
		get
		{
			return QG8HmUTSmrl;
		}
	}

	public ICollectionView LegendItemsView
	{
		[CompilerGenerated]
		get
		{
			return AvDHmLEu91b;
		}
	}

	public ICollectionView DraftingItemsView
	{
		[CompilerGenerated]
		get
		{
			return BiTHmCbi2Wx;
		}
	}

	public ICollectionView ScheduleItemsView
	{
		[CompilerGenerated]
		get
		{
			return bOqHmiZThMb;
		}
	}

	public ICollectionView TemplateItemsView
	{
		[CompilerGenerated]
		get
		{
			return XgAHmeDAFEW;
		}
	}

	public ICollectionView FilterItemsView
	{
		[CompilerGenerated]
		get
		{
			return bdwHml8LjdO;
		}
	}

	public ICommand CheckDuplicatesCommand
	{
		[CompilerGenerated]
		get
		{
			return dGcHmMYT7k0;
		}
	}

	public ICommand CopyCommand
	{
		[CompilerGenerated]
		get
		{
			return c4NHm9RRT2k;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return XKIHmxXK2Se;
		}
	}

	public ICommand SelectAllLegendsCommand
	{
		[CompilerGenerated]
		get
		{
			return NtfHmmgkx31;
		}
	}

	public ICommand SelectAllDraftingCommand
	{
		[CompilerGenerated]
		get
		{
			return li3HmjIe7bE;
		}
	}

	public ICommand SelectAllSchedulesCommand
	{
		[CompilerGenerated]
		get
		{
			return Ei5HmNEo9sw;
		}
	}

	public ICommand RemoveSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return huLHmcPFWYG;
		}
	}

	public SourceDocumentItem SelectedSource
	{
		get
		{
			return hl0HmTndJLK;
		}
		set
		{
			if (hl0HmTndJLK != value)
			{
				hl0HmTndJLK = value;
				OnPropertyChanged("SelectedSource");
				Nm7Hx8a2G1C();
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string SearchText
	{
		get
		{
			return rqwHm350j0Y;
		}
		set
		{
			if (rqwHm350j0Y != value)
			{
				rqwHm350j0Y = value;
				OnPropertyChanged("SearchText");
				ICollectionView legendItemsView = LegendItemsView;
				if (legendItemsView != null)
				{
					legendItemsView.Refresh();
				}
				ICollectionView draftingItemsView = DraftingItemsView;
				if (draftingItemsView != null)
				{
					draftingItemsView.Refresh();
				}
				ICollectionView scheduleItemsView = ScheduleItemsView;
				if (scheduleItemsView != null)
				{
					scheduleItemsView.Refresh();
				}
				ICollectionView templateItemsView = TemplateItemsView;
				if (templateItemsView != null)
				{
					templateItemsView.Refresh();
				}
				ICollectionView filterItemsView = FilterItemsView;
				if (filterItemsView != null)
				{
					filterItemsView.Refresh();
				}
			}
		}
	}

	public bool SelectAllLegends
	{
		get
		{
			return PyuHmZRX9DH;
		}
		set
		{
			PyuHmZRX9DH = value;
			OnPropertyChanged("SelectAllLegends");
			dwXHxuxCdjR(LegendItems, value);
		}
	}

	public bool SelectAllDrafting
	{
		get
		{
			return FY4HmPv3hSQ;
		}
		set
		{
			FY4HmPv3hSQ = value;
			OnPropertyChanged("SelectAllDrafting");
			dwXHxuxCdjR(DraftingItems, value);
		}
	}

	public bool SelectAllSchedules
	{
		get
		{
			return eKLHmRMPHRq;
		}
		set
		{
			eKLHmRMPHRq = value;
			OnPropertyChanged("SelectAllSchedules");
			dwXHxuxCdjR(ScheduleItems, value);
		}
	}

	public bool SelectAllTemplates
	{
		get
		{
			return akNHmJm3U2y;
		}
		set
		{
			akNHmJm3U2y = value;
			OnPropertyChanged("SelectAllTemplates");
			dwXHxuxCdjR(TemplateItems, value);
		}
	}

	public bool SelectAllFilters
	{
		get
		{
			return uUFHmD189yF;
		}
		set
		{
			uUFHmD189yF = value;
			OnPropertyChanged("SelectAllFilters");
			dwXHxuxCdjR(FilterItems, value);
		}
	}

	public bool IsOverwriteExisting
	{
		get
		{
			return ndTHmbb9sAJ;
		}
		set
		{
			if (ndTHmbb9sAJ != value)
			{
				ndTHmbb9sAJ = value;
				OnPropertyChanged("IsOverwriteExisting");
				PqLHxqWWOe2();
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return blAHmv7GTDa;
		}
		set
		{
			blAHmv7GTDa = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return qIuHmB90Z50;
		}
		set
		{
			qIuHmB90Z50 = value;
			OnPropertyChanged("SelectedTabIndex");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CopyViewFromLinkViewModel(UIDocument uidocument_1, ExternalEvent externalEvent_1, CopyViewFromLinkHandler copyViewFromLinkHandler_1)
	{
		F1aHxFnevmh = uidocument_1;
		JoYHxYSweHN = uidocument_1.Document;
		OlGHxdXuksF = externalEvent_1;
		U3MHxpocNI6 = copyViewFromLinkHandler_1;
		U3MHxpocNI6.ViewModel = this;
		AvDHmLEu91b = CollectionViewSource.GetDefaultView(LegendItems);
		LegendItemsView.Filter = B3wHx7wNhlw;
		BiTHmCbi2Wx = CollectionViewSource.GetDefaultView(DraftingItems);
		DraftingItemsView.Filter = B3wHx7wNhlw;
		bOqHmiZThMb = CollectionViewSource.GetDefaultView(ScheduleItems);
		ScheduleItemsView.Filter = B3wHx7wNhlw;
		XgAHmeDAFEW = CollectionViewSource.GetDefaultView(TemplateItems);
		TemplateItemsView.Filter = B3wHx7wNhlw;
		bdwHml8LjdO = CollectionViewSource.GetDefaultView(FilterItems);
		FilterItemsView.Filter = B3wHx7wNhlw;
		dGcHmMYT7k0 = new BeamRelayCommand((object object_1) =>
		{
			cGgHxg9rUtw();
		}, (object object_1) => SelectedItems.Count > 0);
		c4NHm9RRT2k = new BeamRelayCommand((object object_1) =>
		{
			K1GHxKousmE();
		}, (object object_1) => SelectedItems.Count > 0);
		XKIHmxXK2Se = new BeamRelayCommand((object param) =>
		{
			(param as Window)?.Close();
		});
		huLHmcPFWYG = new BeamRelayCommand((object object_1) =>
		{
			UbhHx1rPn8e(object_1);
		});
		D5IHxWjVFpL();
	}

	private void D5IHxWjVFpL()
	{
		SourceDocuments.Clear();
		foreach (RevitLinkInstance item in new FilteredElementCollector(JoYHxYSweHN).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
		{
			Document linkDocument = item.GetLinkDocument();
			string text = item.Name;
			if (linkDocument == null)
			{
				text += " (Chua load)";
			}
			SourceDocuments.Add(new SourceDocumentItem
			{
				DisplayName = "[Link] " + text,
				Document = linkDocument,
				IsLink = true
			});
		}
		foreach (Document document in F1aHxFnevmh.Application.Application.Documents)
		{
			if (!document.IsFamilyDocument && (!(document.PathName == JoYHxYSweHN.PathName) || string.IsNullOrEmpty(document.PathName)) && (!(document.Title == JoYHxYSweHN.Title) || !string.IsNullOrEmpty(document.PathName)))
			{
				SourceDocuments.Add(new SourceDocumentItem
				{
					DisplayName = "[Project] " + ((!string.IsNullOrEmpty(document.Title)) ? document.Title : "Khong ten"),
					Document = document,
					IsLink = false
				});
			}
		}
		if (SourceDocuments.Count > 0)
		{
			SelectedSource = SourceDocuments[0];
		}
	}

	private void Nm7Hx8a2G1C()
	{
		LegendItems.Clear();
		DraftingItems.Clear();
		ScheduleItems.Clear();
		TemplateItems.Clear();
		FilterItems.Clear();
		SelectedItems.Clear();
		if (SelectedSource == null)
		{
			return;
		}
		Document document = SelectedSource.Document;
		if (document != null)
		{
			List<View> list = (from View v in new FilteredElementCollector(document).OfClass(typeof(View))
				where v.ViewType == ViewType.Legend && !v.IsTemplate
				orderby v.Name
				select v).ToList();
			foreach (View item in list)
			{
				W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d = new W556mtZir1sO43ZeFj7d(item.Id, item.Name, "Legend");
				w556mtZir1sO43ZeFj7d.PropertyChanged += ei3Hx576tmE;
				LegendItems.Add(w556mtZir1sO43ZeFj7d);
			}
			List<View> list2 = (from View v in new FilteredElementCollector(document).OfClass(typeof(View))
				where v.ViewType == ViewType.DraftingView && !v.IsTemplate
				orderby v.Name
				select v).ToList();
			foreach (View item2 in list2)
			{
				W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d2 = new W556mtZir1sO43ZeFj7d(item2.Id, item2.Name, "Drafting View");
				w556mtZir1sO43ZeFj7d2.PropertyChanged += ei3Hx576tmE;
				DraftingItems.Add(w556mtZir1sO43ZeFj7d2);
			}
			List<ViewSchedule> list3 = (from ViewSchedule v in new FilteredElementCollector(document).OfClass(typeof(ViewSchedule))
				where !v.IsTitleblockRevisionSchedule && !v.IsTemplate
				orderby v.Name
				select v).ToList();
			foreach (ViewSchedule item3 in list3)
			{
				W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d3 = new W556mtZir1sO43ZeFj7d(item3.Id, item3.Name, "Schedule");
				w556mtZir1sO43ZeFj7d3.PropertyChanged += ei3Hx576tmE;
				ScheduleItems.Add(w556mtZir1sO43ZeFj7d3);
			}
			List<View> list4 = (from View v in new FilteredElementCollector(document).OfClass(typeof(View))
				where v.IsTemplate
				orderby v.Name
				select v).ToList();
			foreach (View item4 in list4)
			{
				W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d4 = new W556mtZir1sO43ZeFj7d(item4.Id, item4.Name, "View Template");
				w556mtZir1sO43ZeFj7d4.PropertyChanged += ei3Hx576tmE;
				TemplateItems.Add(w556mtZir1sO43ZeFj7d4);
			}
			List<ParameterFilterElement> list5 = (from ParameterFilterElement f in new FilteredElementCollector(document).OfClass(typeof(ParameterFilterElement))
				orderby f.Name
				select f).ToList();
			foreach (ParameterFilterElement item5 in list5)
			{
				W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d5 = new W556mtZir1sO43ZeFj7d(item5.Id, item5.Name, "Filter");
				w556mtZir1sO43ZeFj7d5.PropertyChanged += ei3Hx576tmE;
				FilterItems.Add(w556mtZir1sO43ZeFj7d5);
			}
			StatusMessage = $"Da tai: {list.Count} Legends, {list2.Count} Draftings, {list3.Count} Schedules, {list4.Count} Templates, {list5.Count} Filters";
		}
		else
		{
			StatusMessage = (SelectedSource.IsLink ? "Loi: File Link chua duoc load." : "Loi: Khong the truy cap file project.");
		}
	}

	private void ei3Hx576tmE(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "IsSelected" || !(sender is W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d))
		{
			return;
		}
		if (w556mtZir1sO43ZeFj7d.IsSelected)
		{
			if (!SelectedItems.Contains(w556mtZir1sO43ZeFj7d))
			{
				SelectedItems.Add(w556mtZir1sO43ZeFj7d);
				HashSet<string> hashSet = m2uHxOAkvLm();
				string item = (string.IsNullOrWhiteSpace(w556mtZir1sO43ZeFj7d.NewName) ? w556mtZir1sO43ZeFj7d.OriginalName : w556mtZir1sO43ZeFj7d.NewName);
				if (hashSet.Contains(item))
				{
					w556mtZir1sO43ZeFj7d.Status = (IsOverwriteExisting ? "Se ghi de" : "Trung ten!");
				}
				else
				{
					w556mtZir1sO43ZeFj7d.Status = "San sang";
				}
			}
		}
		else
		{
			SelectedItems.Remove(w556mtZir1sO43ZeFj7d);
		}
		CommandManager.InvalidateRequerySuggested();
	}

	private void dwXHxuxCdjR(ObservableCollection<W556mtZir1sO43ZeFj7d> observableCollection_7, bool bool_6)
	{
		foreach (W556mtZir1sO43ZeFj7d item in observableCollection_7)
		{
			item.IsSelected = bool_6;
		}
	}

	private void UbhHx1rPn8e(object object_1)
	{
		if (object_1 is W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d)
		{
			w556mtZir1sO43ZeFj7d.IsSelected = false;
		}
	}

	private bool B3wHx7wNhlw(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			if (object_1 is W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d)
			{
				return w556mtZir1sO43ZeFj7d.OriginalName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	private HashSet<string> m2uHxOAkvLm()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (View item in new FilteredElementCollector(JoYHxYSweHN).OfClass(typeof(View)).Cast<View>().ToList())
		{
			hashSet.Add(item.Name);
		}
		foreach (ViewSchedule item2 in new FilteredElementCollector(JoYHxYSweHN).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().ToList())
		{
			hashSet.Add(item2.Name);
		}
		foreach (ParameterFilterElement item3 in new FilteredElementCollector(JoYHxYSweHN).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().ToList())
		{
			hashSet.Add(item3.Name);
		}
		return hashSet;
	}

	public void PqLHxqWWOe2()
	{
		if (SelectedItems.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = m2uHxOAkvLm();
		int num = 0;
		foreach (W556mtZir1sO43ZeFj7d selectedItem in SelectedItems)
		{
			if (!IsOverwriteExisting)
			{
				string item = ((!string.IsNullOrWhiteSpace(selectedItem.NewName)) ? selectedItem.NewName : selectedItem.OriginalName);
				if (!hashSet.Contains(item))
				{
					selectedItem.Status = "San sang";
					continue;
				}
				selectedItem.Status = "Trung ten!";
				num++;
				continue;
			}
			if (selectedItem.NewName != null && selectedItem.NewName.StartsWith(selectedItem.OriginalName + "_Copy", StringComparison.OrdinalIgnoreCase))
			{
				selectedItem.NewName = selectedItem.OriginalName;
			}
			string item2 = (string.IsNullOrWhiteSpace(selectedItem.NewName) ? selectedItem.OriginalName : selectedItem.NewName);
			if (!hashSet.Contains(item2))
			{
				selectedItem.Status = "San sang";
				continue;
			}
			selectedItem.Status = "Se ghi de";
			num++;
		}
		if (num <= 0)
		{
			StatusMessage = "Khong co ten trung. San sang sao chep!";
			return;
		}
		StatusMessage = ((!IsOverwriteExisting) ? $"Phat hien {num} muc trung ten. Bam 'Kiem tra trung' de tu dong doi ten." : $"Phat hien {num} muc da ton tai. Se ghi de khi sao chep.");
	}

	private void cGgHxg9rUtw()
	{
		if (SelectedItems.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = m2uHxOAkvLm();
		int num = 0;
		foreach (W556mtZir1sO43ZeFj7d selectedItem in SelectedItems)
		{
			if (IsOverwriteExisting)
			{
				string item = (string.IsNullOrWhiteSpace(selectedItem.NewName) ? selectedItem.OriginalName : selectedItem.NewName);
				if (hashSet.Contains(item))
				{
					selectedItem.Status = "Se ghi de";
					num++;
				}
				else
				{
					selectedItem.Status = "San sang";
				}
				continue;
			}
			string newName = selectedItem.NewName;
			if (hashSet.Contains(newName))
			{
				selectedItem.Status = "Trung ten!";
				string text = newName + "_Copy";
				int num2 = 2;
				while (hashSet.Contains(text))
				{
					text = newName + "_Copy" + num2;
					num2++;
				}
				selectedItem.NewName = text;
				num++;
			}
			else
			{
				selectedItem.Status = "San sang";
			}
		}
		if (num <= 0)
		{
			StatusMessage = "Khong co ten trung. San sang sao chep!";
			return;
		}
		StatusMessage = (IsOverwriteExisting ? $"Phat hien {num} muc da ton tai. Se ghi de khi sao chep." : $"Phat hien {num} ten trung. Da tu dong doi ten moi.");
	}

	public List<W556mtZir1sO43ZeFj7d> BL0HxarUVNf()
	{
		return SelectedItems.ToList();
	}

	private void K1GHxKousmE()
	{
		if (SelectedItems.Count != 0)
		{
			StatusMessage = "Dang sao chep...";
			OlGHxdXuksF.Raise();
		}
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void bjnHxEvpOjt(object object_1)
	{
		cGgHxg9rUtw();
	}

	[CompilerGenerated]
	private bool tHYHx4TtODS(object object_1)
	{
		return SelectedItems.Count > 0;
	}

	[CompilerGenerated]
	private void RmnHxo2ld49(object object_1)
	{
		K1GHxKousmE();
	}

	[CompilerGenerated]
	private bool JOWHxkk2Qro(object object_1)
	{
		return SelectedItems.Count > 0;
	}

	[CompilerGenerated]
	private void gy8HxA5MSpq(object object_1)
	{
		UbhHx1rPn8e(object_1);
	}

	internal static bool u7XSU0wmKE0e9hbAw220()
	{
		return HFHUrAwmaBvUHvAUoQec == null;
	}
}
