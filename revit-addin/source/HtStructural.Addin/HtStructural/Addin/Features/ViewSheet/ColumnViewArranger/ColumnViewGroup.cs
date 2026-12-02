using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ColumnViewGroup : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string hmhUpANlYln;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnViewItem> g1FUpFQlar9 = new ObservableCollection<ColumnViewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnMcnViewItem> myPUpYQWZKu = new ObservableCollection<ColumnMcnViewItem>();

	internal static object QPtj2swr9VXqItkyp8fK;

	public string CoreName
	{
		[CompilerGenerated]
		get
		{
			return hmhUpANlYln;
		}
		[CompilerGenerated]
		set
		{
			hmhUpANlYln = value;
		}
	}

	public ObservableCollection<ColumnViewItem> McdViews
	{
		[CompilerGenerated]
		get
		{
			return g1FUpFQlar9;
		}
	}

	public ObservableCollection<ColumnMcnViewItem> McnViews
	{
		[CompilerGenerated]
		get
		{
			return myPUpYQWZKu;
		}
	}

	public string DisplayName
	{
		get
		{
			if (McdViews.Count != 1)
			{
				return $"{CoreName} ({McdViews.Count} MCD)";
			}
			return McdViews[0].Name;
		}
	}

	public string Summary => $"{McnViews.Count} MCN";

	public bool IsSelected
	{
		get
		{
			if (McdViews.Count > 0)
			{
				return McdViews.All((ColumnViewItem x) => x.IsSelected);
			}
			return false;
		}
		set
		{
			foreach (ColumnViewItem mcdView in McdViews)
			{
				mcdView.IsSelected = value;
			}
			uYgUpkwAv3F("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void q7CUpoyZrIJ()
	{
		uYgUpkwAv3F("DisplayName");
		uYgUpkwAv3F("Summary");
		uYgUpkwAv3F("IsSelected");
	}

	protected void uYgUpkwAv3F([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool s94eGuwrxRsJ4Kqh4umL()
	{
		return QPtj2swr9VXqItkyp8fK == null;
	}
}
