using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCombinationsPreviewViewModel : INotifyPropertyChanged
{
	private readonly object qLmmYsZ0kC9;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCaseInfo> xd9mYHNEG5j;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCombinationPreviewRow> yalmYUb0bAo;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> Ss2mYLyAQqr;

	[CompilerGenerated]
	private bool wUMmYCcvKki;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand goSmYiljHDO;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand eHFmYeDL0Oc;

	private static object ETC6Kc6Qz98KNCknjZEL;

	public ObservableCollection<LoadCaseInfo> LoadCases
	{
		[CompilerGenerated]
		get
		{
			return xd9mYHNEG5j;
		}
	}

	public ObservableCollection<LoadCombinationPreviewRow> Combinations
	{
		[CompilerGenerated]
		get
		{
			return yalmYUb0bAo;
		}
	}

	public IReadOnlyList<string> CaseColumnNames
	{
		[CompilerGenerated]
		get
		{
			return Ss2mYLyAQqr;
		}
	}

	public bool Confirmed
	{
		[CompilerGenerated]
		get
		{
			return wUMmYCcvKki;
		}
		[CompilerGenerated]
		private set
		{
			wUMmYCcvKki = value;
		}
	}

	public LoadCombinationRelayCommand OkCommand
	{
		[CompilerGenerated]
		get
		{
			return goSmYiljHDO;
		}
	}

	public LoadCombinationRelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return eHFmYeDL0Oc;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LoadCombinationsPreviewViewModel(IEnumerable<LoadCaseMapping> ienumerable_0, IEnumerable<LoadCombinationDefinition> ienumerable_1, LoadCombinationsPreviewWindow loadCombinationsPreviewWindow_0)
	{
		qLmmYsZ0kC9 = loadCombinationsPreviewWindow_0;
		xd9mYHNEG5j = new ObservableCollection<LoadCaseInfo>(from m in ienumerable_0
			where !m.IsUnmapped
			select new LoadCaseInfo
			{
				Name = m.Name,
				Nature = m.Nature
			});
		List<LoadCombinationDefinition> source = ienumerable_1.ToList();
		Ss2mYLyAQqr = source.SelectMany((LoadCombinationDefinition m) => m.Components.Select((LoadCombinationComponent c) => c.LoadCaseName)).Distinct().ToList();
		yalmYUb0bAo = new ObservableCollection<LoadCombinationPreviewRow>(source.Select((LoadCombinationDefinition m) => new LoadCombinationPreviewRow(m)));
		goSmYiljHDO = new LoadCombinationRelayCommand((object object_2) =>
		{
			Confirmed = true;
			((Window)qLmmYsZ0kC9).Close();
		});
		eHFmYeDL0Oc = new LoadCombinationRelayCommand((object object_2) =>
		{
			((Window)qLmmYsZ0kC9).Close();
		});
	}

	public List<LoadCombinationDefinition> SnNmFtbn696()
	{
		return Combinations.Select((LoadCombinationPreviewRow r) => r.e59mdgtURqR()).ToList();
	}

	protected void Rh6mFz52COk([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	[CompilerGenerated]
	private void UmsmYVn576N(object object_2)
	{
		Confirmed = true;
		((Window)qLmmYsZ0kC9).Close();
	}

	[CompilerGenerated]
	private void e6DmYnEPsO7(object object_2)
	{
		((Window)qLmmYsZ0kC9).Close();
	}

	internal static bool nqVAgr66VibhQHNIs3tX()
	{
		return ETC6Kc6Qz98KNCknjZEL == null;
	}
}
