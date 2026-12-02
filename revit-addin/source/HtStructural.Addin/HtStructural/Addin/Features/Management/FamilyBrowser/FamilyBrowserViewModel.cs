using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class FamilyBrowserViewModel : INotifyPropertyChanged
{
	private readonly FamilyLibraryScanner usALv4QjiU0;

	private ObservableCollection<FamilyCategoryNode> Ep1LvogowB7;

	private FamilyCategoryNode kW2LvkUpPDj;

	private FamilyFileItem DuiLvAGsvaK;

	private string BfPLvFZ8fJt;

	private bool VhrLvYeSOCZ;

	private ObservableCollection<FamilyFileItem> lOeLvdhs98m;

	private string Xx5Lvpka4Zu;

	[CompilerGenerated]
	private readonly ICommand ql8LvtsRo7H;

	[CompilerGenerated]
	private readonly ICommand eqoLvzNtvK8;

	[CompilerGenerated]
	private readonly ICommand GeoLBVh1tpr;

	[CompilerGenerated]
	private EventHandler<FamilyFileItem> Ki4LBnDM4ir;

	private FamilyBrowserRelayCommand b8NLBstAhMC;

	internal static object HBXmpuwSGdN8eureOWrt;

	public ObservableCollection<FamilyCategoryNode> Categories
	{
		get
		{
			return Ep1LvogowB7;
		}
		set
		{
			Ep1LvogowB7 = value;
			BUcLvqErNoI("Categories");
		}
	}

	public FamilyCategoryNode SelectedCategory
	{
		get
		{
			return kW2LvkUpPDj;
		}
		set
		{
			if (kW2LvkUpPDj != value)
			{
				kW2LvkUpPDj = value;
				BUcLvqErNoI("SelectedCategory");
				if (kW2LvkUpPDj != null)
				{
					I0tLv77yWdh();
					mg1Lv1M1V2a(kW2LvkUpPDj);
				}
			}
		}
	}

	public FamilyFileItem SelectedFamily
	{
		get
		{
			return DuiLvAGsvaK;
		}
		set
		{
			DuiLvAGsvaK = value;
			BUcLvqErNoI("SelectedFamily");
		}
	}

	public ObservableCollection<FamilyFileItem> FilteredFamilies
	{
		get
		{
			return lOeLvdhs98m;
		}
		set
		{
			lOeLvdhs98m = value;
			BUcLvqErNoI("FilteredFamilies");
		}
	}

	public string SearchText
	{
		get
		{
			return BfPLvFZ8fJt;
		}
		set
		{
			if (BfPLvFZ8fJt != value)
			{
				BfPLvFZ8fJt = value;
				BUcLvqErNoI("SearchText");
				I0tLv77yWdh();
			}
		}
	}

	public bool IsLoading
	{
		get
		{
			return VhrLvYeSOCZ;
		}
		set
		{
			VhrLvYeSOCZ = value;
			BUcLvqErNoI("IsLoading");
		}
	}

	public string RootPath
	{
		get
		{
			return Xx5Lvpka4Zu;
		}
		set
		{
			Xx5Lvpka4Zu = value;
			BUcLvqErNoI("RootPath");
		}
	}

	public ICommand LoadCategoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return ql8LvtsRo7H;
		}
	}

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return eqoLvzNtvK8;
		}
	}

	public ICommand OpenFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return GeoLBVh1tpr;
		}
	}

	public ICommand LoadFamilyCommand => b8NLBstAhMC ?? (b8NLBstAhMC = new FamilyBrowserRelayCommand((object object_1) =>
	{
		if (!(object_1 is FamilyFileItem e))
		{
			if (SelectedFamily != null)
			{
				Ki4LBnDM4ir?.Invoke(this, SelectedFamily);
			}
		}
		else
		{
			Ki4LBnDM4ir?.Invoke(this, e);
		}
	}));

	public event EventHandler<FamilyFileItem> RequestLoadFamily
	{
		[CompilerGenerated]
		add
		{
			EventHandler<FamilyFileItem> eventHandler = Ki4LBnDM4ir;
			EventHandler<FamilyFileItem> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<FamilyFileItem> value2 = (EventHandler<FamilyFileItem>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Ki4LBnDM4ir, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<FamilyFileItem> eventHandler = Ki4LBnDM4ir;
			EventHandler<FamilyFileItem> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<FamilyFileItem> value2 = (EventHandler<FamilyFileItem>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Ki4LBnDM4ir, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public FamilyBrowserViewModel()
	{
		usALv4QjiU0 = new FamilyLibraryScanner();
		Categories = new ObservableCollection<FamilyCategoryNode>();
		RootPath = string.Join(" | ", from p in usALv4QjiU0.XODLBWfOyDc()
			where Directory.Exists(p)
			select p);
		ql8LvtsRo7H = new FamilyBrowserRelayCommand(async (object object_1) =>
		{
			await vYLLvut1G3L();
		});
		eqoLvzNtvK8 = new FamilyBrowserRelayCommand(async (object object_1) =>
		{
			await vYLLvut1G3L();
		});
		GeoLBVh1tpr = new FamilyBrowserRelayCommand((object object_1) =>
		{
			try
			{
				if (!string.IsNullOrEmpty(RootPath))
				{
					if (!Directory.Exists(RootPath))
					{
						Directory.CreateDirectory(RootPath);
					}
					Process.Start(RootPath);
				}
			}
			catch
			{
			}
		});
		vYLLvut1G3L();
	}

	private async Task vYLLvut1G3L()
	{
		IsLoading = true;
		try
		{
			ObservableCollection<FamilyCategoryNode> zCMPDSJkuw8 = await usALv4QjiU0.YqyLB82nJgV();
			LOfLvOjiWl4(() =>
			{
				Categories = zCMPDSJkuw8;
				if (Categories.Any())
				{
					SelectedCategory = Categories.First();
				}
			});
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task mg1Lv1M1V2a(FamilyCategoryNode hxkOsyLB4K4jWXWLsfr7_1)
	{
		if (hxkOsyLB4K4jWXWLsfr7_1 == null)
		{
			return;
		}
		await Task.Run(() =>
		{
			foreach (FamilyFileItem wfOPD1qNCkJ in hxkOsyLB4K4jWXWLsfr7_1.Families)
			{
				if (wfOPD1qNCkJ.Thumbnail == null)
				{
					BitmapSource EPdPD75Q0Qd = FamilyThumbnailReader.kZ4LGVDILe3(wfOPD1qNCkJ.FilePath);
					if (EPdPD75Q0Qd != null)
					{
						LOfLvOjiWl4(() =>
						{
							wfOPD1qNCkJ.Thumbnail = EPdPD75Q0Qd;
						});
					}
				}
			}
		});
	}

	private void I0tLv77yWdh()
	{
		if (SelectedCategory == null)
		{
			FilteredFamilies = new ObservableCollection<FamilyFileItem>();
			return;
		}
		ObservableCollection<FamilyFileItem> families = SelectedCategory.Families;
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			string YgGPDqXtmcA = SearchText.ToLowerInvariant();
			IEnumerable<FamilyFileItem> collection = families.Where((FamilyFileItem f) => f.Name.ToLowerInvariant().Contains(YgGPDqXtmcA) || f.FileName.ToLowerInvariant().Contains(YgGPDqXtmcA));
			FilteredFamilies = new ObservableCollection<FamilyFileItem>(collection);
		}
		else
		{
			FilteredFamilies = new ObservableCollection<FamilyFileItem>(families);
		}
	}

	private void LOfLvOjiWl4(Action action_0)
	{
		Application current = Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) == null)
		{
			action_0();
		}
		else
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke(action_0);
		}
	}

	protected void BUcLvqErNoI([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private void BeTLvgH0VvK(object object_1)
	{
		if (!(object_1 is FamilyFileItem e))
		{
			if (SelectedFamily != null)
			{
				Ki4LBnDM4ir?.Invoke(this, SelectedFamily);
			}
		}
		else
		{
			Ki4LBnDM4ir?.Invoke(this, e);
		}
	}

	[CompilerGenerated]
	private async void e6xLvab0LxG(object object_1)
	{
		await vYLLvut1G3L();
	}

	[CompilerGenerated]
	private async void DdfLvKw23p5(object object_1)
	{
		await vYLLvut1G3L();
	}

	[CompilerGenerated]
	private void gchLvErZIaT(object object_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(RootPath))
			{
				if (!Directory.Exists(RootPath))
				{
					Directory.CreateDirectory(RootPath);
				}
				Process.Start(RootPath);
			}
		}
		catch
		{
		}
	}

	internal static bool myILFqwShZahCRKiMa9m()
	{
		return HBXmpuwSGdN8eureOWrt == null;
	}
}
