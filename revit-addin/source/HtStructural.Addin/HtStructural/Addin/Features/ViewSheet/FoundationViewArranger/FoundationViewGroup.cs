using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class FoundationViewGroup : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string Q3fUFTajRxQ;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationViewAssignment> lBTUF369PQw = new ObservableCollection<FoundationViewAssignment>();

	private static object Rc8uR4w6Z3cUxoAvaf1d;

	public string CoreName
	{
		[CompilerGenerated]
		get
		{
			return Q3fUFTajRxQ;
		}
		[CompilerGenerated]
		set
		{
			Q3fUFTajRxQ = value;
		}
	}

	public ObservableCollection<FoundationViewAssignment> Views
	{
		[CompilerGenerated]
		get
		{
			return lBTUF369PQw;
		}
	}

	public string DisplayName => "Móng " + CoreName;

	public string Summary => $"{Views.Count} View";

	public bool IsSelected
	{
		get
		{
			if (Views.Count <= 0)
			{
				return false;
			}
			return Views.All((FoundationViewAssignment x) => x.ViewItem != null && x.ViewItem.IsSelected);
		}
		set
		{
			foreach (FoundationViewAssignment view in Views)
			{
				if (view.ViewItem != null)
				{
					view.ViewItem.IsSelected = value;
				}
			}
			dwBUFcY4eIo("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Sb6UFNSDwfK()
	{
		dwBUFcY4eIo("DisplayName");
		dwBUFcY4eIo("Summary");
		dwBUFcY4eIo("IsSelected");
	}

	protected void dwBUFcY4eIo([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Rxmn5Bw6PKuMDHIPvMGR()
	{
		return Rc8uR4w6Z3cUxoAvaf1d == null;
	}
}
