using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class LoadVisibilityViewModel : ObservableObject, IDisposable
{
	private readonly LoadVisibilityHandler OMxjjhKl1Ka;

	private readonly ExternalEvent zGqjjwJ88A9;

	private LoadVisibilityService zt5jjQccwo5;

	private UIDocument GRfjj6lab0v;

	private ObservableCollection<LoadGroupItem> EEkjjrvG8LQ;

	private LoadGroupItem ud8jjXXt8pF;

	private GroupMode T3Hjj0Lvyna;

	private int bQOjj2iAQJZ;

	private int Ocrjjfw3JfZ;

	private bool OIijjIf93u3;

	private ObservableCollection<ComponentColorGroup> MGbjjyZyMol;

	private ComponentColorGroup UWTjjSTrYQF;

	private ObservableCollection<LoadCaseColorGroup> La3jjWpBBcr;

	private LoadCaseColorGroup msFjj8MfCOc;

	private NodeConnectivitySettings kLvjj5Xqagm = new NodeConnectivitySettings();

	[CompilerGenerated]
	private LoadGroupItem equjjuRTTXj;

	[CompilerGenerated]
	private ComponentColorGroup dc2jj1EkGmL;

	[CompilerGenerated]
	private RelayCommand mQBjj7W8ANH;

	[CompilerGenerated]
	private RelayCommand AQSjjOGf1pS;

	[CompilerGenerated]
	private RelayCommand XODjjqnA5yH;

	[CompilerGenerated]
	private RelayCommand n3tjjgP9uOi;

	[CompilerGenerated]
	private RelayCommand wlujjaWAGXo;

	[CompilerGenerated]
	private RelayCommand RjrjjKjVHwf;

	[CompilerGenerated]
	private RelayCommand POijjEo7Gi9;

	[CompilerGenerated]
	private RelayCommand LUKjj4dWHMT;

	[CompilerGenerated]
	private RelayCommand z3hjjomnk9q;

	[CompilerGenerated]
	private RelayCommand G0SjjkVhSof;

	[CompilerGenerated]
	private RelayCommand mm4jjACge4k;

	[CompilerGenerated]
	private RelayCommand fMQjjFOV98G;

	[CompilerGenerated]
	private RelayCommand fu9jjYC1Cci;

	[CompilerGenerated]
	private RelayCommand uB9jjdIEvhV;

	[CompilerGenerated]
	private RelayCommand fdwjjpAxM3X;

	[CompilerGenerated]
	private RelayCommand HrkjjtEWI2s;

	[CompilerGenerated]
	private RelayCommand Q6Djjz1gfFN;

	[CompilerGenerated]
	private RelayCommand PADjNVtR6yX;

	[CompilerGenerated]
	private RelayCommand pGCjNnSXQai;

	internal static object yT6UoG60o8LP0FLDlvfU;

	public ObservableCollection<LoadGroupItem> LoadGroups
	{
		get
		{
			return EEkjjrvG8LQ;
		}
		set
		{
			EEkjjrvG8LQ = value;
			OnPropertyChanged("LoadGroups");
		}
	}

	public LoadGroupItem SelectedGroup
	{
		get
		{
			return ud8jjXXt8pF;
		}
		set
		{
			ud8jjXXt8pF = value;
			OnPropertyChanged("SelectedGroup");
		}
	}

	public GroupMode CurrentGroupMode
	{
		get
		{
			return T3Hjj0Lvyna;
		}
		set
		{
			if (T3Hjj0Lvyna != value)
			{
				T3Hjj0Lvyna = value;
				OnPropertyChanged("CurrentGroupMode");
				itojjn00jWg(LoadVisibilityRequestId.Refresh);
			}
		}
	}

	public int TotalLoadCount
	{
		get
		{
			return bQOjj2iAQJZ;
		}
		set
		{
			bQOjj2iAQJZ = value;
			OnPropertyChanged("TotalLoadCount");
			OnPropertyChanged("StatusText");
		}
	}

	public int VisibleLoadCount
	{
		get
		{
			return Ocrjjfw3JfZ;
		}
		set
		{
			Ocrjjfw3JfZ = value;
			OnPropertyChanged("VisibleLoadCount");
			OnPropertyChanged("StatusText");
		}
	}

	public string StatusText => $"Tong: {TotalLoadCount} tai | Dang hien: {VisibleLoadCount}";

	public bool IsIsolateActive
	{
		get
		{
			return OIijjIf93u3;
		}
		set
		{
			OIijjIf93u3 = value;
			OnPropertyChanged("IsIsolateActive");
		}
	}

	public ObservableCollection<ComponentColorGroup> ComponentColorGroups
	{
		get
		{
			return MGbjjyZyMol;
		}
		set
		{
			MGbjjyZyMol = value;
			OnPropertyChanged("ComponentColorGroups");
		}
	}

	public ComponentColorGroup SelectedComponentGroup
	{
		get
		{
			return UWTjjSTrYQF;
		}
		set
		{
			UWTjjSTrYQF = value;
			OnPropertyChanged("SelectedComponentGroup");
		}
	}

	public ObservableCollection<LoadCaseColorGroup> LoadCaseColorGroups
	{
		get
		{
			return La3jjWpBBcr;
		}
		set
		{
			La3jjWpBBcr = value;
			OnPropertyChanged("LoadCaseColorGroups");
		}
	}

	public LoadCaseColorGroup SelectedLoadCaseGroup
	{
		get
		{
			return msFjj8MfCOc;
		}
		set
		{
			msFjj8MfCOc = value;
			OnPropertyChanged("SelectedLoadCaseGroup");
		}
	}

	public NodeConnectivitySettings NodeSettings
	{
		get
		{
			return kLvjj5Xqagm;
		}
		set
		{
			kLvjj5Xqagm = value;
			OnPropertyChanged("NodeSettings");
		}
	}

	public LoadGroupItem TogglingItem
	{
		[CompilerGenerated]
		get
		{
			return equjjuRTTXj;
		}
		[CompilerGenerated]
		set
		{
			equjjuRTTXj = value;
		}
	}

	public ComponentColorGroup TogglingComponentItem
	{
		[CompilerGenerated]
		get
		{
			return dc2jj1EkGmL;
		}
		[CompilerGenerated]
		set
		{
			dc2jj1EkGmL = value;
		}
	}

	public RelayCommand ShowSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return mQBjj7W8ANH;
		}
		[CompilerGenerated]
		private set
		{
			mQBjj7W8ANH = value;
		}
	}

	public RelayCommand HideSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return AQSjjOGf1pS;
		}
		[CompilerGenerated]
		private set
		{
			AQSjjOGf1pS = value;
		}
	}

	public RelayCommand IsolateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return XODjjqnA5yH;
		}
		[CompilerGenerated]
		private set
		{
			XODjjqnA5yH = value;
		}
	}

	public RelayCommand ResetAllCommand
	{
		[CompilerGenerated]
		get
		{
			return n3tjjgP9uOi;
		}
		[CompilerGenerated]
		private set
		{
			n3tjjgP9uOi = value;
		}
	}

	public RelayCommand CheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return wlujjaWAGXo;
		}
		[CompilerGenerated]
		private set
		{
			wlujjaWAGXo = value;
		}
	}

	public RelayCommand UncheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return RjrjjKjVHwf;
		}
		[CompilerGenerated]
		private set
		{
			RjrjjKjVHwf = value;
		}
	}

	public RelayCommand ZoomToCommand
	{
		[CompilerGenerated]
		get
		{
			return POijjEo7Gi9;
		}
		[CompilerGenerated]
		private set
		{
			POijjEo7Gi9 = value;
		}
	}

	public RelayCommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return LUKjj4dWHMT;
		}
		[CompilerGenerated]
		private set
		{
			LUKjj4dWHMT = value;
		}
	}

	public RelayCommand ToggleItemCommand
	{
		[CompilerGenerated]
		get
		{
			return z3hjjomnk9q;
		}
		[CompilerGenerated]
		private set
		{
			z3hjjomnk9q = value;
		}
	}

	public RelayCommand ToggleComponentItemCommand
	{
		[CompilerGenerated]
		get
		{
			return G0SjjkVhSof;
		}
		[CompilerGenerated]
		private set
		{
			G0SjjkVhSof = value;
		}
	}

	public RelayCommand GroupByLoadCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return mm4jjACge4k;
		}
		[CompilerGenerated]
		private set
		{
			mm4jjACge4k = value;
		}
	}

	public RelayCommand GroupByLevelCommand
	{
		[CompilerGenerated]
		get
		{
			return fMQjjFOV98G;
		}
		[CompilerGenerated]
		private set
		{
			fMQjjFOV98G = value;
		}
	}

	public RelayCommand GroupByLoadTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return fu9jjYC1Cci;
		}
		[CompilerGenerated]
		private set
		{
			fu9jjYC1Cci = value;
		}
	}

	public RelayCommand ApplyComponentColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return uB9jjdIEvhV;
		}
		[CompilerGenerated]
		private set
		{
			uB9jjdIEvhV = value;
		}
	}

	public RelayCommand ResetComponentColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return fdwjjpAxM3X;
		}
		[CompilerGenerated]
		private set
		{
			fdwjjpAxM3X = value;
		}
	}

	public RelayCommand ApplyLoadCaseColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return HrkjjtEWI2s;
		}
		[CompilerGenerated]
		private set
		{
			HrkjjtEWI2s = value;
		}
	}

	public RelayCommand ResetLoadCaseColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return Q6Djjz1gfFN;
		}
		[CompilerGenerated]
		private set
		{
			Q6Djjz1gfFN = value;
		}
	}

	public RelayCommand ApplyNodeColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return PADjNVtR6yX;
		}
		[CompilerGenerated]
		private set
		{
			PADjNVtR6yX = value;
		}
	}

	public RelayCommand ResetNodeColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return pGCjNnSXQai;
		}
		[CompilerGenerated]
		private set
		{
			pGCjNnSXQai = value;
		}
	}

	public LoadVisibilityViewModel(LoadVisibilityHandler loadVisibilityHandler_1, ExternalEvent externalEvent_1, UIDocument uidocument_1)
	{
		OMxjjhKl1Ka = loadVisibilityHandler_1;
		zGqjjwJ88A9 = externalEvent_1;
		GRfjj6lab0v = uidocument_1;
		zt5jjQccwo5 = new LoadVisibilityService(uidocument_1);
		LoadGroups = new ObservableCollection<LoadGroupItem>();
		ComponentColorGroups = new ObservableCollection<ComponentColorGroup>();
		LoadCaseColorGroups = new ObservableCollection<LoadCaseColorGroup>();
		ShowSelectedCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ShowSelected);
		}, (object object_2) => LoadGroups.Any((LoadGroupItem g) => g.IsSelected));
		HideSelectedCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.HideSelected);
		}, (object object_2) => LoadGroups.Any((LoadGroupItem g) => g.IsSelected));
		IsolateSelectedCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.IsolateSelected);
		}, (object object_2) => LoadGroups.Any((LoadGroupItem g) => g.IsSelected || g.IsVisible));
		ResetAllCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ResetAll);
		});
		CheckAllCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ShowSelected);
		}, (object object_2) => LoadGroups.Count > 0);
		UncheckAllCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.HideSelected);
		}, (object object_2) => LoadGroups.Count > 0);
		ToggleItemCommand = new RelayCommand((object object_2) =>
		{
			if (object_2 is LoadGroupItem togglingItem)
			{
				TogglingItem = togglingItem;
				itojjn00jWg(LoadVisibilityRequestId.ToggleGroupVisibility);
			}
		}, (object _) => true);
		ToggleComponentItemCommand = new RelayCommand((object object_2) =>
		{
			if (object_2 is ComponentColorGroup togglingComponentItem)
			{
				TogglingComponentItem = togglingComponentItem;
				itojjn00jWg(LoadVisibilityRequestId.ToggleComponentVisibility);
			}
		}, (object _) => true);
		ZoomToCommand = new RelayCommand((object object_2) =>
		{
			if (object_2 is LoadGroupItem selectedGroup)
			{
				SelectedGroup = selectedGroup;
				itojjn00jWg(LoadVisibilityRequestId.ZoomTo);
			}
		}, (object _) => true);
		RefreshCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.Refresh);
		}, (object _) => true);
		GroupByLoadCaseCommand = new RelayCommand((object object_2) =>
		{
			CurrentGroupMode = GroupMode.ByLoadCase;
		});
		GroupByLevelCommand = new RelayCommand((object object_2) =>
		{
			CurrentGroupMode = GroupMode.ByLevel;
		});
		GroupByLoadTypeCommand = new RelayCommand((object object_2) =>
		{
			CurrentGroupMode = GroupMode.ByLoadType;
		});
		ApplyComponentColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ApplyComponentColors);
		});
		ResetComponentColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ResetComponentColors);
		});
		ApplyLoadCaseColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ApplyLoadCaseColors);
		});
		ResetLoadCaseColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ResetLoadCaseColors);
		});
		ApplyNodeColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ApplyNodeColors);
		});
		ResetNodeColorsCommand = new RelayCommand((object object_2) =>
		{
			itojjn00jWg(LoadVisibilityRequestId.ResetNodeColors);
		});
		itojjn00jWg(LoadVisibilityRequestId.Refresh);
	}

	public void oxljmgPb1d9(UIDocument uidocument_1)
	{
		List<LoadGroupItem> list = LoadGroups.Where((LoadGroupItem g) => g.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Show Selected Loads"))
		{
			transaction.Start();
			List<ElementId> icollection_ = list.SelectMany((LoadGroupItem g) => g.ElementIds).ToList();
			zt5jjQccwo5.uPGjmmhIA1O(activeView, icollection_);
			transaction.Commit();
		}
		foreach (LoadGroupItem item in list)
		{
			item.IsVisible = true;
			item.IsSelected = false;
		}
		HSbjjHWv9kf();
		uidocument_1.RefreshActiveView();
	}

	public void GUMjmaUVDYf(UIDocument uidocument_1)
	{
		List<LoadGroupItem> list = LoadGroups.Where((LoadGroupItem g) => g.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Hide Selected Loads"))
		{
			transaction.Start();
			List<ElementId> icollection_ = list.SelectMany((LoadGroupItem g) => g.ElementIds).ToList();
			zt5jjQccwo5.LRUjmx7G8ro(activeView, icollection_);
			transaction.Commit();
		}
		foreach (LoadGroupItem item in list)
		{
			item.IsVisible = false;
			item.IsSelected = false;
		}
		HSbjjHWv9kf();
		uidocument_1.RefreshActiveView();
	}

	public void yncjmKxI27j(UIDocument uidocument_1)
	{
		List<LoadGroupItem> list = LoadGroups.Where((LoadGroupItem g) => g.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Isolate Selected Loads"))
		{
			transaction.Start();
			List<ElementId> icollection_ = list.SelectMany((LoadGroupItem g) => g.ElementIds).ToList();
			zt5jjQccwo5.AC4jmjRnMVo(activeView, icollection_);
			transaction.Commit();
		}
		foreach (LoadGroupItem loadGroup in LoadGroups)
		{
			loadGroup.IsVisible = loadGroup.IsSelected;
		}
		foreach (LoadGroupItem item in list)
		{
			item.IsSelected = false;
		}
		IsIsolateActive = true;
		HSbjjHWv9kf();
		uidocument_1.RefreshActiveView();
	}

	public void TmCjmEwIqRp(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Reset All Load Visibility"))
		{
			transaction.Start();
			if (IsIsolateActive)
			{
				zt5jjQccwo5.mn5jmNgB4VX(activeView);
			}
			List<ElementId> list = pe9jjsEY4Fm();
			if (list.Count > 0)
			{
				zt5jjQccwo5.uPGjmmhIA1O(activeView, list);
			}
			transaction.Commit();
		}
		foreach (LoadGroupItem loadGroup in LoadGroups)
		{
			loadGroup.IsVisible = true;
			loadGroup.IsSelected = false;
		}
		IsIsolateActive = false;
		HSbjjHWv9kf();
		uidocument_1.RefreshActiveView();
	}

	public void SHejm4e952N(UIDocument uidocument_1)
	{
		if (TogglingItem == null || TogglingItem.ElementIds.Count == 0)
		{
			return;
		}
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Bật/Tắt Nhóm Tải Trọng"))
		{
			transaction.Start();
			if (!TogglingItem.IsVisible)
			{
				zt5jjQccwo5.LRUjmx7G8ro(activeView, TogglingItem.ElementIds);
			}
			else
			{
				zt5jjQccwo5.uPGjmmhIA1O(activeView, TogglingItem.ElementIds);
			}
			transaction.Commit();
		}
		HSbjjHWv9kf();
		uidocument_1.RefreshActiveView();
	}

	public void rRdjmoYwIge(UIDocument uidocument_1)
	{
		if (TogglingComponentItem == null || TogglingComponentItem.ElementIds.Count == 0)
		{
			return;
		}
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Bật/Tắt Cấu Kiện Sơ Đồ Tính"))
		{
			transaction.Start();
			if (TogglingComponentItem.IsVisible)
			{
				zt5jjQccwo5.uPGjmmhIA1O(activeView, TogglingComponentItem.ElementIds);
			}
			else
			{
				zt5jjQccwo5.LRUjmx7G8ro(activeView, TogglingComponentItem.ElementIds);
			}
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void hGEjmktmGI3(UIDocument uidocument_1)
	{
		if (TogglingItem != null && TogglingItem.ElementIds.Count != 0)
		{
			View activeView = uidocument_1.Document.ActiveView;
			using (Transaction transaction = new Transaction(uidocument_1.Document, "Đổi Màu Tải Trọng"))
			{
				transaction.Start();
				zt5jjQccwo5.Xg2jmDyScIh(activeView, TogglingItem.ElementIds, TogglingItem.ColorHex);
				transaction.Commit();
			}
			uidocument_1.RefreshActiveView();
		}
	}

	public void TwqjmAR0RLk(UIDocument uidocument_1)
	{
		if (SelectedGroup != null && SelectedGroup.ElementIds.Count != 0)
		{
			zt5jjQccwo5.l7ijmcntjEB(SelectedGroup.ElementIds);
		}
	}

	public void pZnjmFamiQl(UIDocument uidocument_1)
	{
		GRfjj6lab0v = uidocument_1;
		zt5jjQccwo5 = new LoadVisibilityService(uidocument_1);
		List<LoadGroupItem> list = CurrentGroupMode switch
		{
			GroupMode.ByLoadType => zt5jjQccwo5.IJnjm9Kf1Iq(), 
			GroupMode.ByLevel => zt5jjQccwo5.hFmjmMNDl9S(), 
			_ => zt5jjQccwo5.LQljmlrFnkW(), 
		};
		View activeView = uidocument_1.Document.ActiveView;
		zt5jjQccwo5.fJKjm3VPOW4(activeView, list);
		LoadGroups = new ObservableCollection<LoadGroupItem>(list);
		TotalLoadCount = list.Sum((LoadGroupItem g) => g.Count);
		HSbjjHWv9kf();
		if (LoadGroups.Count > 0)
		{
			SelectedGroup = LoadGroups[0];
		}
		List<ComponentColorGroup> list2 = zt5jjQccwo5.G54jmJqo0r9();
		ComponentColorGroups = new ObservableCollection<ComponentColorGroup>(list2);
		List<LoadCaseColorGroup> list3 = zt5jjQccwo5.vd6jmBsthbu();
		LoadCaseColorGroups = new ObservableCollection<LoadCaseColorGroup>(list3);
		try
		{
			var (connectedCount, unconnectedCount) = zt5jjQccwo5.uuejmwwRw5G(NodeSettings.ToleranceMm);
			NodeSettings.ConnectedCount = connectedCount;
			NodeSettings.UnconnectedCount = unconnectedCount;
		}
		catch
		{
		}
	}

	public void KwFjmYK29OX(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Áp dụng màu cấu kiện sơ đồ tính"))
		{
			transaction.Start();
			zt5jjQccwo5.RF3jmboVMpc(activeView, ComponentColorGroups);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void Px4jmdHVGNo(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Reset màu cấu kiện sơ đồ tính"))
		{
			transaction.Start();
			zt5jjQccwo5.QGQjmvsIbe0(activeView, ComponentColorGroups);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void Mgujmpd3tee(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Áp dụng màu Load Case"))
		{
			transaction.Start();
			zt5jjQccwo5.UevjmGarigM(activeView, LoadCaseColorGroups);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void pL4jmtAKxe8(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Reset màu Load Case"))
		{
			transaction.Start();
			zt5jjQccwo5.IZjjmhNeP3S(activeView, LoadCaseColorGroups);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void GdEjmzvDJxR(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Áp dụng màu Nút sơ đồ tính"))
		{
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new FloorRebarFailuresPreprocessor());
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			transaction.Start();
			zt5jjQccwo5.l8djmQHiRaL(activeView, NodeSettings);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void XgfjjVy7qBU(UIDocument uidocument_1)
	{
		View activeView = uidocument_1.Document.ActiveView;
		using (Transaction transaction = new Transaction(uidocument_1.Document, "Reset màu Nút sơ đồ tính"))
		{
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new FloorRebarFailuresPreprocessor());
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			transaction.Start();
			zt5jjQccwo5.pP2jmrjfT0D(activeView);
			transaction.Commit();
		}
		uidocument_1.RefreshActiveView();
	}

	public void itojjn00jWg(LoadVisibilityRequestId loadVisibilityRequestId_0)
	{
		OMxjjhKl1Ka.Request = loadVisibilityRequestId_0;
		zGqjjwJ88A9.Raise();
	}

	private List<ElementId> pe9jjsEY4Fm()
	{
		return LoadGroups.SelectMany((LoadGroupItem g) => g.ElementIds).ToList();
	}

	private void HSbjjHWv9kf()
	{
		VisibleLoadCount = LoadGroups.Where((LoadGroupItem g) => g.IsVisible).Sum((LoadGroupItem g) => g.Count);
	}

	public void Dispose()
	{
	}

	[CompilerGenerated]
	private void wuDjjU9LlVV(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ShowSelected);
	}

	[CompilerGenerated]
	private bool qQGjjLIGFZ8(object object_2)
	{
		return LoadGroups.Any((LoadGroupItem g) => g.IsSelected);
	}

	[CompilerGenerated]
	private void Cu2jjC6PEBp(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.HideSelected);
	}

	[CompilerGenerated]
	private bool vm5jji9a6wG(object object_2)
	{
		return LoadGroups.Any((LoadGroupItem g) => g.IsSelected);
	}

	[CompilerGenerated]
	private void eo0jjeQqtBq(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.IsolateSelected);
	}

	[CompilerGenerated]
	private bool ub7jjlETQ92(object object_2)
	{
		return LoadGroups.Any((LoadGroupItem g) => g.IsSelected || g.IsVisible);
	}

	[CompilerGenerated]
	private void w70jjMu7x6d(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ResetAll);
	}

	[CompilerGenerated]
	private void RM4jj94NcmS(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ShowSelected);
	}

	[CompilerGenerated]
	private bool D0ijjxYrITI(object object_2)
	{
		return LoadGroups.Count > 0;
	}

	[CompilerGenerated]
	private void FttjjmevbJJ(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.HideSelected);
	}

	[CompilerGenerated]
	private bool VG6jjjihS3v(object object_2)
	{
		return LoadGroups.Count > 0;
	}

	[CompilerGenerated]
	private void Tv9jjNGXXow(object object_2)
	{
		if (object_2 is LoadGroupItem togglingItem)
		{
			TogglingItem = togglingItem;
			itojjn00jWg(LoadVisibilityRequestId.ToggleGroupVisibility);
		}
	}

	[CompilerGenerated]
	private void KFVjjcy2DZP(object object_2)
	{
		if (object_2 is ComponentColorGroup togglingComponentItem)
		{
			TogglingComponentItem = togglingComponentItem;
			itojjn00jWg(LoadVisibilityRequestId.ToggleComponentVisibility);
		}
	}

	[CompilerGenerated]
	private void GeJjjTOsiiu(object object_2)
	{
		if (object_2 is LoadGroupItem selectedGroup)
		{
			SelectedGroup = selectedGroup;
			itojjn00jWg(LoadVisibilityRequestId.ZoomTo);
		}
	}

	[CompilerGenerated]
	private void eiCjj3I4NwZ(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.Refresh);
	}

	[CompilerGenerated]
	private void trpjjZ4BMtr(object object_2)
	{
		CurrentGroupMode = GroupMode.ByLoadCase;
	}

	[CompilerGenerated]
	private void IADjjPVGpsX(object object_2)
	{
		CurrentGroupMode = GroupMode.ByLevel;
	}

	[CompilerGenerated]
	private void hRejjRsHec4(object object_2)
	{
		CurrentGroupMode = GroupMode.ByLoadType;
	}

	[CompilerGenerated]
	private void qN4jjJ6S43G(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ApplyComponentColors);
	}

	[CompilerGenerated]
	private void pkijjD4gkPG(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ResetComponentColors);
	}

	[CompilerGenerated]
	private void smUjjbFcXuY(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ApplyLoadCaseColors);
	}

	[CompilerGenerated]
	private void LSwjjvqkHH4(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ResetLoadCaseColors);
	}

	[CompilerGenerated]
	private void RihjjBAvaeP(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ApplyNodeColors);
	}

	[CompilerGenerated]
	private void lgyjjGfJFUq(object object_2)
	{
		itojjn00jWg(LoadVisibilityRequestId.ResetNodeColors);
	}

	internal static bool JxWyAo60kB7XBTKm0CHS()
	{
		return yT6UoG60o8LP0FLDlvfU == null;
	}
}
