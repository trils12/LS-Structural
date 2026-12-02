using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

public class RenameBeamViewsViewModel : INotifyPropertyChanged
{
	private RenameBeamViewsScope C3RLMbgFg6v;

	[CompilerGenerated]
	private bool w5XLMvwomMg = true;

	private string lnRLMBmFFWf = "(Chua chon Sheet)";

	private string aiJLMGjJaGD = "(Chưa chọn Sheet nào bên Cây thư mục)";

	private bool EanLMh2CsAc;

	private string hPWLMwZNEXt = "CHI TIẾT {Category} {Mark}";

	private bool O6dLMQoisgf = true;

	private bool OhHLM6tZBjN = true;

	private ElementCategoryType SU5LMrtvN78 = ElementCategoryType.Beam;

	private string xdHLMXRuvo3 = "all";

	private string rlWLM0GB65i = string.Empty;

	private string QeoLM2acmsT = "Sẵn sàng quét view Dầm, Cột, Móng.";

	[CompilerGenerated]
	private readonly ObservableCollection<BeamViewRenameItem> cxaLMf0sWND = new ObservableCollection<BeamViewRenameItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<RenameSheetItem> w7tLMIvdvmW = new ObservableCollection<RenameSheetItem>();

	[CompilerGenerated]
	private ICollectionView NkVLMyak3eq;

	private static object saC8vyw2pWd7KBg2SZHF;

	public RenameBeamViewsScope SelectedScope
	{
		get
		{
			return C3RLMbgFg6v;
		}
		set
		{
			if (C3RLMbgFg6v != value)
			{
				C3RLMbgFg6v = value;
				eBbLMJJ6aF2("SelectedScope");
				eBbLMJJ6aF2("IsScopeActiveSheet");
				eBbLMJJ6aF2("IsScopeSelectedViews");
				eBbLMJJ6aF2("IsScopeSelectedSheets");
				eBbLMJJ6aF2("IsScopeAllProject");
			}
		}
	}

	public bool IsScopeActiveSheet
	{
		get
		{
			return SelectedScope == RenameBeamViewsScope.ActiveSheet;
		}
		set
		{
			if (value)
			{
				SelectedScope = RenameBeamViewsScope.ActiveSheet;
			}
		}
	}

	public bool IsScopeSelectedViews
	{
		get
		{
			return SelectedScope == RenameBeamViewsScope.SelectedViews;
		}
		set
		{
			if (value)
			{
				SelectedScope = RenameBeamViewsScope.SelectedViews;
			}
		}
	}

	public bool IsScopeSelectedSheets
	{
		get
		{
			return SelectedScope == RenameBeamViewsScope.SelectedSheets;
		}
		set
		{
			if (value)
			{
				SelectedScope = RenameBeamViewsScope.SelectedSheets;
			}
		}
	}

	public bool IsScopeAllProject
	{
		get
		{
			return SelectedScope == RenameBeamViewsScope.AllProject;
		}
		set
		{
			if (value)
			{
				SelectedScope = RenameBeamViewsScope.AllProject;
			}
		}
	}

	public bool IsFirstScan
	{
		[CompilerGenerated]
		get
		{
			return w5XLMvwomMg;
		}
		[CompilerGenerated]
		set
		{
			w5XLMvwomMg = value;
		}
	}

	public string ActiveSheetInfo
	{
		get
		{
			return lnRLMBmFFWf;
		}
		set
		{
			if (lnRLMBmFFWf != value)
			{
				lnRLMBmFFWf = value;
				eBbLMJJ6aF2("ActiveSheetInfo");
			}
		}
	}

	public string BrowserSelectedSheetsInfo
	{
		get
		{
			return aiJLMGjJaGD;
		}
		set
		{
			if (aiJLMGjJaGD != value)
			{
				aiJLMGjJaGD = value;
				eBbLMJJ6aF2("BrowserSelectedSheetsInfo");
			}
		}
	}

	public bool HasBrowserSelectedSheets
	{
		get
		{
			return EanLMh2CsAc;
		}
		set
		{
			if (EanLMh2CsAc != value)
			{
				EanLMh2CsAc = value;
				eBbLMJJ6aF2("HasBrowserSelectedSheets");
			}
		}
	}

	public string McdNamingFormat
	{
		get
		{
			return hPWLMwZNEXt;
		}
		set
		{
			if (hPWLMwZNEXt != value)
			{
				hPWLMwZNEXt = value;
				eBbLMJJ6aF2("McdNamingFormat");
				VWkLMPAnqu5();
			}
		}
	}

	public bool AutoResolveConflict
	{
		get
		{
			return O6dLMQoisgf;
		}
		set
		{
			if (O6dLMQoisgf != value)
			{
				O6dLMQoisgf = value;
				eBbLMJJ6aF2("AutoResolveConflict");
			}
		}
	}

	public bool SyncTitleOnSheet
	{
		get
		{
			return OhHLM6tZBjN;
		}
		set
		{
			if (OhHLM6tZBjN != value)
			{
				OhHLM6tZBjN = value;
				eBbLMJJ6aF2("SyncTitleOnSheet");
			}
		}
	}

	public ElementCategoryType SelectedCategoryFilter
	{
		get
		{
			return SU5LMrtvN78;
		}
		set
		{
			if (SU5LMrtvN78 != value)
			{
				SU5LMrtvN78 = value;
				eBbLMJJ6aF2("SelectedCategoryFilter");
				ICollectionView filteredViewItems = FilteredViewItems;
				if (filteredViewItems != null)
				{
					filteredViewItems.Refresh();
				}
				c1PLMcUHPN9();
			}
		}
	}

	public string ActiveFilter
	{
		get
		{
			return xdHLMXRuvo3;
		}
		set
		{
			if (xdHLMXRuvo3 != value)
			{
				xdHLMXRuvo3 = value;
				eBbLMJJ6aF2("ActiveFilter");
				ICollectionView filteredViewItems = FilteredViewItems;
				if (filteredViewItems != null)
				{
					filteredViewItems.Refresh();
				}
				c1PLMcUHPN9();
			}
		}
	}

	public string SearchText
	{
		get
		{
			return rlWLM0GB65i;
		}
		set
		{
			if (rlWLM0GB65i != value)
			{
				rlWLM0GB65i = value;
				eBbLMJJ6aF2("SearchText");
				ICollectionView filteredViewItems = FilteredViewItems;
				if (filteredViewItems != null)
				{
					filteredViewItems.Refresh();
				}
				c1PLMcUHPN9();
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return QeoLM2acmsT;
		}
		set
		{
			if (QeoLM2acmsT != value)
			{
				QeoLM2acmsT = value;
				eBbLMJJ6aF2("StatusMessage");
			}
		}
	}

	public ObservableCollection<BeamViewRenameItem> ViewItems
	{
		[CompilerGenerated]
		get
		{
			return cxaLMf0sWND;
		}
	}

	public ObservableCollection<RenameSheetItem> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return w7tLMIvdvmW;
		}
	}

	public ICollectionView FilteredViewItems
	{
		[CompilerGenerated]
		get
		{
			return NkVLMyak3eq;
		}
		[CompilerGenerated]
		private set
		{
			NkVLMyak3eq = value;
		}
	}

	public int TotalCount => ViewItems.Count;

	public int FilteredCount
	{
		get
		{
			ICollectionView filteredViewItems = FilteredViewItems;
			if (filteredViewItems != null)
			{
				return ((IEnumerable)filteredViewItems).Cast<object>().Count();
			}
			return 0;
		}
	}

	public int ChangedCount
	{
		get
		{
			ICollectionView filteredViewItems = FilteredViewItems;
			if (filteredViewItems != null)
			{
				return ((IEnumerable)filteredViewItems).Cast<BeamViewRenameItem>().Count((BeamViewRenameItem x) => x.IsChanged);
			}
			return 0;
		}
	}

	public int SelectedCount
	{
		get
		{
			ICollectionView filteredViewItems = FilteredViewItems;
			if (filteredViewItems != null)
			{
				return ((IEnumerable)filteredViewItems).Cast<BeamViewRenameItem>().Count((BeamViewRenameItem x) => x.IsSelected);
			}
			return 0;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public RenameBeamViewsViewModel()
	{
		FilteredViewItems = CollectionViewSource.GetDefaultView(ViewItems);
		FilteredViewItems.Filter = L3TLMNL9k4H;
		ViewItems.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.OldItems != null)
			{
				foreach (BeamViewRenameItem oldItem in e.OldItems)
				{
					oldItem.PropertyChanged -= j1MLMjwWiXy;
				}
			}
			if (e.NewItems != null)
			{
				foreach (BeamViewRenameItem newItem in e.NewItems)
				{
					newItem.PropertyChanged += j1MLMjwWiXy;
				}
			}
			c1PLMcUHPN9();
		};
	}

	private void j1MLMjwWiXy(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" || e.PropertyName == "Status")
		{
			c1PLMcUHPN9();
		}
	}

	private bool L3TLMNL9k4H(object object_1)
	{
		if (!(object_1 is BeamViewRenameItem beamViewRenameItem2))
		{
			return false;
		}
		if (SelectedCategoryFilter == ElementCategoryType.All || beamViewRenameItem2.Category == SelectedCategoryFilter)
		{
			if (!string.IsNullOrWhiteSpace(SearchText))
			{
				string value = SearchText.Trim();
				if ((beamViewRenameItem2.CurrentName == null || beamViewRenameItem2.CurrentName.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0) && (beamViewRenameItem2.NewName == null || beamViewRenameItem2.NewName.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0) && (beamViewRenameItem2.ModelMark == null || beamViewRenameItem2.ModelMark.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0) && (beamViewRenameItem2.OldMark == null || beamViewRenameItem2.OldMark.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0) && (beamViewRenameItem2.SheetInfo == null || beamViewRenameItem2.SheetInfo.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0))
				{
					return false;
				}
			}
			return ActiveFilter switch
			{
				"split" => beamViewRenameItem2.IsSplitSegment, 
				"mcn" => beamViewRenameItem2.ViewRole == BeamViewRole.Mcn, 
				"changed" => beamViewRenameItem2.IsChanged, 
				"mcd" => beamViewRenameItem2.ViewRole == BeamViewRole.Mcd, 
				_ => true, 
			};
		}
		return false;
	}

	public void c1PLMcUHPN9()
	{
		eBbLMJJ6aF2("TotalCount");
		eBbLMJJ6aF2("FilteredCount");
		eBbLMJJ6aF2("ChangedCount");
		eBbLMJJ6aF2("SelectedCount");
	}

	public void b1JLMTJNsBB(bool bool_4)
	{
		if (FilteredViewItems == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)FilteredViewItems)
		{
			if (item is BeamViewRenameItem beamViewRenameItem2)
			{
				beamViewRenameItem2.IsSelected = bool_4;
			}
		}
		c1PLMcUHPN9();
	}

	public void qcALM3u58RG()
	{
		if (FilteredViewItems == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)FilteredViewItems)
		{
			if (item is BeamViewRenameItem beamViewRenameItem2)
			{
				beamViewRenameItem2.IsSelected = beamViewRenameItem2.IsChanged;
			}
		}
		c1PLMcUHPN9();
	}

	public void nXNLMZKFNA2(IEnumerable<BeamViewRenameItem> ienumerable_0, bool? nullable_0 = null)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (BeamViewRenameItem item in ienumerable_0)
		{
			item.IsSelected = ((!nullable_0.HasValue) ? (!item.IsSelected) : nullable_0.Value);
		}
		c1PLMcUHPN9();
	}

	public void VWkLMPAnqu5()
	{
		foreach (BeamViewRenameItem viewItem in ViewItems)
		{
			wEdLMRJs4hU(viewItem);
		}
		ICollectionView filteredViewItems = FilteredViewItems;
		if (filteredViewItems != null)
		{
			filteredViewItems.Refresh();
		}
		c1PLMcUHPN9();
	}

	public void wEdLMRJs4hU(BeamViewRenameItem beamViewRenameItem_0)
	{
		beamViewRenameItem_0.ConflictReason = string.Empty;
		if (!beamViewRenameItem_0.RequiresReview && !string.IsNullOrWhiteSpace(beamViewRenameItem_0.ModelMark))
		{
			if (beamViewRenameItem_0.ViewRole == BeamViewRole.Mcd)
			{
				beamViewRenameItem_0.NewName = BeamViewNameParser.p1oLl2ahjiI(McdNamingFormat, beamViewRenameItem_0.Category, beamViewRenameItem_0.ModelMark, beamViewRenameItem_0.SegmentSuffix);
			}
			else
			{
				beamViewRenameItem_0.NewName = BeamViewNameParser.XZBLlfb669k(beamViewRenameItem_0.CurrentName, beamViewRenameItem_0.OldMark, beamViewRenameItem_0.ModelMark);
			}
			beamViewRenameItem_0.Status = (string.Equals(beamViewRenameItem_0.CurrentName, beamViewRenameItem_0.NewName, StringComparison.OrdinalIgnoreCase) ? ViewRenameStatus.AlreadyMatched : ViewRenameStatus.NeedsRename);
		}
		else
		{
			beamViewRenameItem_0.NewName = beamViewRenameItem_0.CurrentName;
			beamViewRenameItem_0.Status = ViewRenameStatus.NeedsReview;
			beamViewRenameItem_0.IsSelected = false;
		}
	}

	public void eBbLMJJ6aF2([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void mCYLMDPoPjX(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (BeamViewRenameItem oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= j1MLMjwWiXy;
			}
		}
		if (e.NewItems != null)
		{
			foreach (BeamViewRenameItem newItem in e.NewItems)
			{
				newItem.PropertyChanged += j1MLMjwWiXy;
			}
		}
		c1PLMcUHPN9();
	}

	internal static bool jLBvuow2tlisIwcNBHba()
	{
		return saC8vyw2pWd7KBg2SZHF == null;
	}
}
