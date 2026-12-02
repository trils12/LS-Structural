using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SplitScheduleViewModel : INotifyPropertyChanged
{
	private readonly Document zsNLeIg4utQ;

	[CompilerGenerated]
	private ObservableCollection<SplitScheduleItem> tIaLey7COxx = new ObservableCollection<SplitScheduleItem>();

	[CompilerGenerated]
	private ObservableCollection<SplitScheduleSheetItem> gmALeSDsZOT = new ObservableCollection<SplitScheduleSheetItem>();

	[CompilerGenerated]
	private ICollectionView J6JLeWGs3JZ;

	[CompilerGenerated]
	private ICollectionView AxaLe8O83YA;

	private string CjQLe5fKcKR = string.Empty;

	private string hWtLeu89drJ = string.Empty;

	private bool xJqLe1FB4Hw = true;

	[CompilerGenerated]
	private XYZ eIGLe7lwkgX;

	[CompilerGenerated]
	private XYZ SBFLeOCQi1K;

	private bool Gb7LeqwjFj7;

	private string z8LLeguqdv9 = "Chưa chọn vùng bố trí";

	private double Ub0LeaZEv7w = 15.0;

	internal static object sImxGKw2jD5MhKYXoAQZ;

	public ObservableCollection<SplitScheduleItem> Schedules
	{
		[CompilerGenerated]
		get
		{
			return tIaLey7COxx;
		}
		[CompilerGenerated]
		set
		{
			tIaLey7COxx = value;
		}
	}

	public ObservableCollection<SplitScheduleSheetItem> Sheets
	{
		[CompilerGenerated]
		get
		{
			return gmALeSDsZOT;
		}
		[CompilerGenerated]
		set
		{
			gmALeSDsZOT = value;
		}
	}

	public ICollectionView FilteredSchedules
	{
		[CompilerGenerated]
		get
		{
			return J6JLeWGs3JZ;
		}
		[CompilerGenerated]
		set
		{
			J6JLeWGs3JZ = value;
		}
	}

	public ICollectionView FilteredSheets
	{
		[CompilerGenerated]
		get
		{
			return AxaLe8O83YA;
		}
		[CompilerGenerated]
		set
		{
			AxaLe8O83YA = value;
		}
	}

	public string SearchScheduleText
	{
		get
		{
			return CjQLe5fKcKR;
		}
		set
		{
			CjQLe5fKcKR = value;
			xTLLe6Wh6uH("SearchScheduleText");
			ICollectionView filteredSchedules = FilteredSchedules;
			if (filteredSchedules != null)
			{
				filteredSchedules.Refresh();
			}
		}
	}

	public string SearchSheetText
	{
		get
		{
			return hWtLeu89drJ;
		}
		set
		{
			hWtLeu89drJ = value;
			xTLLe6Wh6uH("SearchSheetText");
			ICollectionView filteredSheets = FilteredSheets;
			if (filteredSheets != null)
			{
				filteredSheets.Refresh();
			}
		}
	}

	public bool IsOptionA
	{
		get
		{
			return xJqLe1FB4Hw;
		}
		set
		{
			if (xJqLe1FB4Hw != value)
			{
				xJqLe1FB4Hw = value;
				xTLLe6Wh6uH("IsOptionA");
				xTLLe6Wh6uH("IsOptionB");
			}
		}
	}

	public bool IsOptionB
	{
		get
		{
			return !IsOptionA;
		}
		set
		{
			if (value)
			{
				IsOptionA = false;
			}
		}
	}

	public XYZ Pick1
	{
		[CompilerGenerated]
		get
		{
			return eIGLe7lwkgX;
		}
		[CompilerGenerated]
		set
		{
			eIGLe7lwkgX = value;
		}
	}

	public XYZ Pick2
	{
		[CompilerGenerated]
		get
		{
			return SBFLeOCQi1K;
		}
		[CompilerGenerated]
		set
		{
			SBFLeOCQi1K = value;
		}
	}

	public bool HasPickedRegion
	{
		get
		{
			return Gb7LeqwjFj7;
		}
		set
		{
			Gb7LeqwjFj7 = value;
			xTLLe6Wh6uH("HasPickedRegion");
		}
	}

	public string PickStatus
	{
		get
		{
			return z8LLeguqdv9;
		}
		set
		{
			z8LLeguqdv9 = value;
			xTLLe6Wh6uH("PickStatus");
		}
	}

	public double ScheduleSpacing
	{
		get
		{
			return Ub0LeaZEv7w;
		}
		set
		{
			Ub0LeaZEv7w = value;
			xTLLe6Wh6uH("ScheduleSpacing");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void xTLLe6Wh6uH([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public SplitScheduleViewModel(UIApplication uiapplication_0)
	{
		zsNLeIg4utQ = uiapplication_0.ActiveUIDocument.Document;
		m5bLert1RhJ();
		FilteredSchedules = CollectionViewSource.GetDefaultView(Schedules);
		FilteredSchedules.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchScheduleText))
			{
				return true;
			}
			return object_1 is SplitScheduleItem splitScheduleItem2 && splitScheduleItem2.Name.IndexOf(SearchScheduleText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		FilteredSheets = CollectionViewSource.GetDefaultView(Sheets);
		FilteredSheets.Filter = (object object_1) =>
		{
			if (string.IsNullOrWhiteSpace(SearchSheetText))
			{
				return true;
			}
			if (!(object_1 is SplitScheduleSheetItem splitScheduleSheetItem2))
			{
				return false;
			}
			return splitScheduleSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0 || splitScheduleSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
		};
		try
		{
			ViewSchedule BCrPPExWiAe = zsNLeIg4utQ.ActiveView as ViewSchedule;
			if (BCrPPExWiAe != null)
			{
				SplitScheduleItem splitScheduleItem = Schedules.FirstOrDefault((SplitScheduleItem s) => s.Id == BCrPPExWiAe.Id);
				if (splitScheduleItem != null)
				{
					splitScheduleItem.IsSelected = true;
				}
			}
		}
		catch
		{
		}
	}

	private void m5bLert1RhJ()
	{
		foreach (ViewSchedule item in new FilteredElementCollector(zsNLeIg4utQ).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().ToList())
		{
			try
			{
				if (!item.IsTemplate && !item.Name.Contains("<Revision Schedule>"))
				{
					Schedules.Add(new SplitScheduleItem(item));
				}
			}
			catch
			{
			}
		}
		Schedules = new ObservableCollection<SplitScheduleItem>(Schedules.OrderBy((SplitScheduleItem s) => s.Name));
		foreach (ViewSheet item2 in (from ViewSheet s in new FilteredElementCollector(zsNLeIg4utQ).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList())
		{
			Sheets.Add(new SplitScheduleSheetItem(item2));
		}
	}

	public IEnumerable<SplitScheduleItem> OdVLeXSpRIs()
	{
		return Schedules.Where((SplitScheduleItem s) => s.IsSelected);
	}

	public IEnumerable<SplitScheduleSheetItem> RGVLe0ta0Kp()
	{
		return Sheets.Where((SplitScheduleSheetItem s) => s.IsSelected);
	}

	[CompilerGenerated]
	private bool UtYLe2r4BSs(object object_1)
	{
		if (string.IsNullOrWhiteSpace(SearchScheduleText))
		{
			return true;
		}
		if (!(object_1 is SplitScheduleItem splitScheduleItem))
		{
			return false;
		}
		return splitScheduleItem.Name.IndexOf(SearchScheduleText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[CompilerGenerated]
	private bool AEaLefNUIwZ(object object_1)
	{
		if (string.IsNullOrWhiteSpace(SearchSheetText))
		{
			return true;
		}
		if (!(object_1 is SplitScheduleSheetItem splitScheduleSheetItem2))
		{
			return false;
		}
		if (splitScheduleSheetItem2.SheetNumber.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return splitScheduleSheetItem2.SheetName.IndexOf(SearchSheetText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static bool hFSoWSw2NyQMPowjZNbr()
	{
		return sImxGKw2jD5MhKYXoAQZ == null;
	}
}
