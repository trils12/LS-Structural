using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class TemplateCasesViewModel : INotifyPropertyChanged
{
	private readonly object lNJmpmVVXk8;

	[CompilerGenerated]
	private readonly ObservableCollection<TemplateCaseItem> SnFmpjNFKPY = new ObservableCollection<TemplateCaseItem>();

	private bool z1LmpNtD7Hj;

	private bool? sxBmpc4Fukh = true;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand nm3mpTBqKI3;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand Tgwmp38vXmu;

	[CompilerGenerated]
	private bool d7cmpZnKDDi;

	internal static object KK1lwS66rkjoEVhlFL9f;

	public ObservableCollection<TemplateCaseItem> TemplateItems
	{
		[CompilerGenerated]
		get
		{
			return SnFmpjNFKPY;
		}
	}

	public bool OverwriteExisting
	{
		get
		{
			return z1LmpNtD7Hj;
		}
		set
		{
			z1LmpNtD7Hj = value;
			GaemplIsN1l("OverwriteExisting");
		}
	}

	public bool? IsAllSelected
	{
		get
		{
			return sxBmpc4Fukh;
		}
		set
		{
			sxBmpc4Fukh = value;
			GaemplIsN1l("IsAllSelected");
			if (!value.HasValue)
			{
				return;
			}
			foreach (TemplateCaseItem templateItem in TemplateItems)
			{
				templateItem.IsSelected = value.Value;
			}
		}
	}

	public string StatusText
	{
		get
		{
			int num = Enumerable.Count(TemplateItems, (TemplateCaseItem x) => x.IsSelected);
			if (num == 0)
			{
				return "Chưa chọn case nào";
			}
			return $"Sẽ thêm {num} case";
		}
	}

	public LoadCombinationRelayCommand AddCommand
	{
		[CompilerGenerated]
		get
		{
			return nm3mpTBqKI3;
		}
	}

	public LoadCombinationRelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return Tgwmp38vXmu;
		}
	}

	public bool Confirmed
	{
		[CompilerGenerated]
		get
		{
			return d7cmpZnKDDi;
		}
		[CompilerGenerated]
		private set
		{
			d7cmpZnKDDi = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TemplateCasesViewModel(TemplateCasesWindow templateCasesWindow_0, IEnumerable<string> ienumerable_0)
	{
		lNJmpmVVXk8 = templateCasesWindow_0;
		nm3mpTBqKI3 = new LoadCombinationRelayCommand(gKKmpi4S9Bi);
		Tgwmp38vXmu = new LoadCombinationRelayCommand((object object_2) =>
		{
			((Window)lNJmpmVVXk8).Close();
		});
		HashSet<string> hashSet = new HashSet<string>(ienumerable_0 ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		(string, string, string)[] array = new (string, string, string)[13]
		{
			("SW", "Dead", "SW: Tải bản thân"),
			("TTG", "Dead", "TTG/TTS: Tường, Hoàn thiện"),
			("TTS", "Dead", "TTG/TTS: Tường, Hoàn thiện"),
			("HT", "Live", "HT_AL: Nhóm A, B, H, I, L"),
			("HT_CD", "Live", "HT_CD: Nhóm C, D"),
			("HT_E", "Live", "HT_E: Nhóm E (Kho)"),
			("HT_F", "Live", "HT_F: Bãi đỗ xe ≤3T"),
			("W_X", "Wind", "W_X: Gió X (+)"),
			("W_Y", "Wind", "W_Y: Gió Y (+)"),
			("W_XX", "Wind", "W_XX: Gió XX (-)"),
			("W_YY", "Wind", "W_YY: Gió YY (-)"),
			("EQ_X", "Seismic", "EQ_X: Động đất X"),
			("EQ_Y", "Seismic", "EQ_Y: Động đất Y")
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string, string, string) tuple = array[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			bool flag = hashSet.Contains(item);
			TemplateItems.Add(new TemplateCaseItem
			{
				Name = item,
				Nature = item2,
				CategoryDisplay = item3,
				AlreadyExists = flag,
				IsSelected = !flag
			});
		}
		foreach (TemplateCaseItem templateItem in TemplateItems)
		{
			templateItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsSelected")
				{
					GaemplIsN1l("StatusText");
				}
			};
		}
	}

	private void gKKmpi4S9Bi(object object_2)
	{
		Confirmed = true;
		((Window)lNJmpmVVXk8).Close();
	}

	public List<TemplateCaseItem> exampeKDjdx()
	{
		return (from templateCaseItem_0 in TemplateItems
			where templateCaseItem_0.IsSelected
			where OverwriteExisting || !templateCaseItem_0.AlreadyExists
			select templateCaseItem_0).ToList();
	}

	protected void GaemplIsN1l([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	[CompilerGenerated]
	private void KcNmpMjwQeD(object object_2)
	{
		((Window)lNJmpmVVXk8).Close();
	}

	[CompilerGenerated]
	private void hGcmp9DC10L(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			GaemplIsN1l("StatusText");
		}
	}

	[CompilerGenerated]
	private bool e62mpxLZKvw(TemplateCaseItem templateCaseItem_0)
	{
		if (OverwriteExisting)
		{
			return true;
		}
		return !templateCaseItem_0.AlreadyExists;
	}

	internal static bool ppfpF766XYTkkD9nfmx6()
	{
		return KK1lwS66rkjoEVhlFL9f == null;
	}
}
