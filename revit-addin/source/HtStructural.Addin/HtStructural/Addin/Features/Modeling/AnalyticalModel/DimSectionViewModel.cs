using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class DimSectionViewModel : ObservableObject
{
	private readonly UIDocument j7EHCtnYadD;

	private readonly Document PuJHCzwsKE9;

	private string A65HiVwhhCl = "500";

	private string pocHinkggE5 = "500";

	private bool wacHis0FBGL;

	private bool W63HiHJMio7 = true;

	private bool jSSHiU9rn5f = true;

	private bool qpMHiLEPwBT;

	private DimensionType iqxHiCHW9tm;

	private string AEwHiin1NIF;

	private ViewFilterType v44Hiepxdd9;

	private List<SectionViewItem> ancHilY7DLx;

	[CompilerGenerated]
	private ObservableCollection<SectionViewItem> QwsHiMGavGZ;

	[CompilerGenerated]
	private ObservableCollection<DimensionType> LOYHi9OH4wl;

	[CompilerGenerated]
	private bool FcHHixRTqal;

	[CompilerGenerated]
	private readonly ICommand GllHimIgoOA;

	[CompilerGenerated]
	private readonly ICommand o8qHij5UWHb;

	[CompilerGenerated]
	private readonly ICommand NHrHiNhra4l;

	[CompilerGenerated]
	private Action YFVHict1msp;

	[CompilerGenerated]
	private List<ViewSection> UYOHiTxQHPy;

	private static object EmUF2MwxQx40tljAPJ7l;

	public ObservableCollection<SectionViewItem> FilteredViews
	{
		[CompilerGenerated]
		get
		{
			return QwsHiMGavGZ;
		}
		[CompilerGenerated]
		set
		{
			QwsHiMGavGZ = value;
		}
	}

	public ObservableCollection<DimensionType> DimTypes
	{
		[CompilerGenerated]
		get
		{
			return LOYHi9OH4wl;
		}
		[CompilerGenerated]
		set
		{
			LOYHi9OH4wl = value;
		}
	}

	public string OffsetX
	{
		get
		{
			return A65HiVwhhCl;
		}
		set
		{
			A65HiVwhhCl = value;
			OnPropertyChanged("OffsetX");
		}
	}

	public string OffsetY
	{
		get
		{
			return pocHinkggE5;
		}
		set
		{
			pocHinkggE5 = value;
			OnPropertyChanged("OffsetY");
		}
	}

	public bool IsTopChecked
	{
		get
		{
			return wacHis0FBGL;
		}
		set
		{
			wacHis0FBGL = value;
			OnPropertyChanged("IsTopChecked");
		}
	}

	public bool IsBottomChecked
	{
		get
		{
			return W63HiHJMio7;
		}
		set
		{
			W63HiHJMio7 = value;
			OnPropertyChanged("IsBottomChecked");
		}
	}

	public bool IsLeftChecked
	{
		get
		{
			return jSSHiU9rn5f;
		}
		set
		{
			jSSHiU9rn5f = value;
			OnPropertyChanged("IsLeftChecked");
		}
	}

	public bool IsRightChecked
	{
		get
		{
			return qpMHiLEPwBT;
		}
		set
		{
			qpMHiLEPwBT = value;
			OnPropertyChanged("IsRightChecked");
		}
	}

	public DimensionType SelectedDimType
	{
		get
		{
			return iqxHiCHW9tm;
		}
		set
		{
			iqxHiCHW9tm = value;
			OnPropertyChanged("SelectedDimType");
		}
	}

	public string SearchText
	{
		get
		{
			return AEwHiin1NIF;
		}
		set
		{
			AEwHiin1NIF = value;
			oKtHCFIBcYZ();
			OnPropertyChanged("SearchText");
		}
	}

	public bool IsFilterAll
	{
		get
		{
			return v44Hiepxdd9 == ViewFilterType.All;
		}
		set
		{
			if (value)
			{
				v44Hiepxdd9 = ViewFilterType.All;
				OnPropertyChanged("IsFilterAll");
				oKtHCFIBcYZ();
			}
		}
	}

	public bool IsFilterOpen
	{
		get
		{
			return v44Hiepxdd9 == ViewFilterType.Open;
		}
		set
		{
			if (value)
			{
				v44Hiepxdd9 = ViewFilterType.Open;
				OnPropertyChanged("IsFilterOpen");
				oKtHCFIBcYZ();
			}
		}
	}

	public bool IsFilterOnSheet
	{
		get
		{
			return v44Hiepxdd9 == ViewFilterType.OnSheet;
		}
		set
		{
			if (value)
			{
				v44Hiepxdd9 = ViewFilterType.OnSheet;
				OnPropertyChanged("IsFilterOnSheet");
				oKtHCFIBcYZ();
			}
		}
	}

	public bool IsFilterSelected
	{
		get
		{
			return v44Hiepxdd9 == ViewFilterType.Selected;
		}
		set
		{
			if (value)
			{
				v44Hiepxdd9 = ViewFilterType.Selected;
				OnPropertyChanged("IsFilterSelected");
				oKtHCFIBcYZ();
			}
		}
	}

	public bool IsPickOnSheetRequested
	{
		[CompilerGenerated]
		get
		{
			return FcHHixRTqal;
		}
		[CompilerGenerated]
		private set
		{
			FcHHixRTqal = value;
		}
	}

	public ICommand RunCommand
	{
		[CompilerGenerated]
		get
		{
			return GllHimIgoOA;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return o8qHij5UWHb;
		}
	}

	public ICommand SelectOnSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return NHrHiNhra4l;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return YFVHict1msp;
		}
		[CompilerGenerated]
		set
		{
			YFVHict1msp = value;
		}
	}

	public List<ViewSection> ResultViews
	{
		[CompilerGenerated]
		get
		{
			return UYOHiTxQHPy;
		}
		[CompilerGenerated]
		private set
		{
			UYOHiTxQHPy = value;
		}
	}

	public DimSectionViewModel(UIDocument uidocument_1)
	{
		j7EHCtnYadD = uidocument_1;
		PuJHCzwsKE9 = uidocument_1.Document;
		ResultViews = new List<ViewSection>();
		dcFHCAlCM3B();
		GllHimIgoOA = new BeamRelayCommand(lxgHCYFOJ0p);
		o8qHij5UWHb = new BeamRelayCommand(bRUHCdujwul);
		NHrHiNhra4l = new BeamRelayCommand(gDiHCoHK0Om);
	}

	private void gDiHCoHK0Om(object object_2)
	{
		IsPickOnSheetRequested = true;
		CloseAction?.Invoke();
	}

	public void Ei5HCk8mP7s()
	{
		IsPickOnSheetRequested = false;
	}

	public void SelectViews(List<ElementId> viewIds)
	{
		if (viewIds == null || viewIds.Count == 0)
		{
			return;
		}
		foreach (SectionViewItem item in ancHilY7DLx)
		{
			item.IsSelected = false;
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>(viewIds);
		bool flag = false;
		foreach (SectionViewItem item2 in ancHilY7DLx)
		{
			if (hashSet.Contains(item2.View.Id))
			{
				item2.IsSelected = true;
				flag = true;
			}
		}
		if (!flag)
		{
			IsFilterAll = true;
			return;
		}
		IsFilterSelected = true;
		OnPropertyChanged("IsFilterAll");
		OnPropertyChanged("IsFilterOpen");
		OnPropertyChanged("IsFilterOnSheet");
	}

	private void dcFHCAlCM3B()
	{
		List<DimensionType> list = (from DimensionType dt in new FilteredElementCollector(PuJHCzwsKE9).OfClass(typeof(DimensionType))
			where dt.StyleType == DimensionStyleType.Linear || dt.StyleType == DimensionStyleType.LinearFixed
			orderby dt.Name
			select dt).ToList();
		DimTypes = new ObservableCollection<DimensionType>(list);
		DimSectionSettings jyuZCN6Zkyx = DimSectionSettings.Load();
		OffsetX = jyuZCN6Zkyx.OffsetX;
		OffsetY = jyuZCN6Zkyx.OffsetY;
		IsTopChecked = jyuZCN6Zkyx.IsTopChecked;
		IsBottomChecked = jyuZCN6Zkyx.IsBottomChecked;
		IsLeftChecked = jyuZCN6Zkyx.IsLeftChecked;
		IsRightChecked = jyuZCN6Zkyx.IsRightChecked;
		if (!string.IsNullOrEmpty(jyuZCN6Zkyx.SelectedDimTypeName))
		{
			SelectedDimType = DimTypes.FirstOrDefault((DimensionType dt) => dt.Name == jyuZCN6Zkyx.SelectedDimTypeName);
		}
		if (SelectedDimType == null)
		{
			SelectedDimType = DimTypes.FirstOrDefault();
		}
		List<ViewSection> source = (from v in new FilteredElementCollector(PuJHCzwsKE9).OfClass(typeof(ViewSection)).Cast<ViewSection>().Where((ViewSection v) =>
			{
				if (v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail;
			})
			orderby v.Name
			select v).ToList();
		ancHilY7DLx = source.Select((ViewSection v) => new SectionViewItem(v)).ToList();
		oKtHCFIBcYZ();
	}

	private void oKtHCFIBcYZ()
	{
		IEnumerable<SectionViewItem> enumerable = ancHilY7DLx;
		switch (v44Hiepxdd9)
		{
		case ViewFilterType.Selected:
			enumerable = enumerable.Where((SectionViewItem w) => w.IsSelected);
			break;
		case ViewFilterType.OnSheet:
		{
			if (!(PuJHCzwsKE9.ActiveView is ViewSheet viewSheet))
			{
				enumerable = Enumerable.Empty<SectionViewItem>();
				break;
			}
			ISet<ElementId> Ue6ZCZw0drr = viewSheet.GetAllPlacedViews();
			enumerable = enumerable.Where((SectionViewItem w) => Ue6ZCZw0drr.Contains(w.View.Id));
			break;
		}
		case ViewFilterType.Open:
		{
			HashSet<ElementId> Sn4ZCTfow3h = (from uv in j7EHCtnYadD.GetOpenUIViews()
				select uv.ViewId).ToHashSet();
			enumerable = enumerable.Where((SectionViewItem w) => Sn4ZCTfow3h.Contains(w.View.Id));
			break;
		}
		}
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			enumerable = enumerable.Where((SectionViewItem sectionViewItem_0) => sectionViewItem_0.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		FilteredViews = new ObservableCollection<SectionViewItem>(enumerable);
		OnPropertyChanged("FilteredViews");
	}

	private void lxgHCYFOJ0p(object object_2)
	{
		ResultViews = (from w in ancHilY7DLx
			where w.IsSelected
			select w.View).ToList();
		if (ResultViews.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_PleaseSelectView);
		}
		else if (IsTopChecked || IsBottomChecked || IsLeftChecked || IsRightChecked)
		{
			double result;
			if (SelectedDimType == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_SelectDimTypeRequired);
			}
			else if (double.TryParse(OffsetX, out result))
			{
				if (double.TryParse(OffsetY, out var _))
				{
					DimSectionSettings dimSectionSettings = new DimSectionSettings();
					dimSectionSettings.OffsetX = OffsetX;
					dimSectionSettings.OffsetY = OffsetY;
					dimSectionSettings.IsTopChecked = IsTopChecked;
					dimSectionSettings.IsBottomChecked = IsBottomChecked;
					dimSectionSettings.IsLeftChecked = IsLeftChecked;
					dimSectionSettings.IsRightChecked = IsRightChecked;
					dimSectionSettings.SelectedDimTypeName = SelectedDimType?.Name;
					dimSectionSettings.Save();
					CloseAction?.Invoke();
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_InvalidOffsetYValue);
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_InvalidOffsetXValue);
			}
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_SelectAtLeast1DimDir);
		}
	}

	private void bRUHCdujwul(object object_2)
	{
		ResultViews.Clear();
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private bool gTNHCprEqSd(SectionViewItem sectionViewItem_0)
	{
		return sectionViewItem_0.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static bool Padfrbwx62Xm6t7R02dN()
	{
		return EmUF2MwxQx40tljAPJ7l == null;
	}
}
