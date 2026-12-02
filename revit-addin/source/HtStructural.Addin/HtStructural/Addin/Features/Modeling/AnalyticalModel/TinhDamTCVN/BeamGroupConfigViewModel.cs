using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamGroupConfigViewModel : INotifyPropertyChanged
{
	private BeamGroupConfig PVTjQSClpsb;

	[CompilerGenerated]
	private ObservableCollection<StoryPrefixMapping> I0gjQW9j4eR = new ObservableCollection<StoryPrefixMapping>();

	[CompilerGenerated]
	private readonly ICommand kmujQ8i6bWa;

	[CompilerGenerated]
	private readonly ICommand acqjQ56qGxG;

	[CompilerGenerated]
	private readonly ICommand ANUjQuKYMTi;

	public Action AqFjQ1CWTOy;

	public Action pXSjQ7NaH0c;

	private static object yOf2ky6WLlrD8L5Kvkuj;

	public BeamGroupConfig Config
	{
		get
		{
			return PVTjQSClpsb;
		}
		set
		{
			PVTjQSClpsb = value;
			OnPropertyChanged("Config");
		}
	}

	public ObservableCollection<StoryPrefixMapping> StoryMappings
	{
		[CompilerGenerated]
		get
		{
			return I0gjQW9j4eR;
		}
		[CompilerGenerated]
		set
		{
			I0gjQW9j4eR = value;
		}
	}

	public ICommand GroupCommand
	{
		[CompilerGenerated]
		get
		{
			return kmujQ8i6bWa;
		}
	}

	public ICommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return acqjQ56qGxG;
		}
	}

	public ICommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return ANUjQuKYMTi;
		}
	}

	public bool IsContinuousIgnoreSection
	{
		get
		{
			return Config.Rule == BeamGroupingRule.ContinuousIgnoreSection;
		}
		set
		{
			if (value)
			{
				Config.Rule = BeamGroupingRule.ContinuousIgnoreSection;
			}
			OnPropertyChanged("IsContinuousIgnoreSection");
		}
	}

	public bool IsContinuousConsiderSection
	{
		get
		{
			return Config.Rule == BeamGroupingRule.ContinuousConsiderSection;
		}
		set
		{
			if (value)
			{
				Config.Rule = BeamGroupingRule.ContinuousConsiderSection;
			}
			OnPropertyChanged("IsContinuousConsiderSection");
		}
	}

	public bool IsSingleBeam
	{
		get
		{
			return Config.Rule == BeamGroupingRule.SingleBeam;
		}
		set
		{
			if (value)
			{
				Config.Rule = BeamGroupingRule.SingleBeam;
			}
			OnPropertyChanged("IsSingleBeam");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamGroupConfigViewModel()
	{
		Config = BeamGroupConfig.qqMjQlPm8UK();
		kmujQ8i6bWa = new RelayCommand((object object_1) =>
		{
			Uh1jQXBhduw();
		});
		acqjQ56qGxG = new RelayCommand((object object_1) =>
		{
			kbGjQ0aVwrL();
		});
		ANUjQuKYMTi = new RelayCommand((object object_1) =>
		{
			S3IjQ2Iyh4S();
		});
	}

	public void vddjQ6DiDNo(IEnumerable<string> ienumerable_0)
	{
		StoryMappings.Clear();
		foreach (string item in from s in ienumerable_0.Distinct()
			orderby s
			select s)
		{
			int num = EtabsNamingConnector.lRqjfO5angh(item);
			StoryMappings.Add(new StoryPrefixMapping
			{
				StoryName = item,
				Prefix = ((num <= 0) ? item : num.ToString())
			});
		}
	}

	public string hJpjQrKBScT(string string_0)
	{
		StoryPrefixMapping storyPrefixMapping = StoryMappings.FirstOrDefault((StoryPrefixMapping s) => s.StoryName == string_0);
		if (storyPrefixMapping == null || string.IsNullOrWhiteSpace(storyPrefixMapping.Prefix))
		{
			return string_0;
		}
		return storyPrefixMapping.Prefix;
	}

	private void Uh1jQXBhduw()
	{
		Config.Save();
		AqFjQ1CWTOy?.Invoke();
	}

	private void kbGjQ0aVwrL()
	{
		Config.Save();
		pXSjQ7NaH0c?.Invoke();
	}

	private void S3IjQ2Iyh4S()
	{
		Config.Save();
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void NDojQff5OeO(object object_1)
	{
		Uh1jQXBhduw();
	}

	[CompilerGenerated]
	private void vDVjQIrBLVe(object object_1)
	{
		kbGjQ0aVwrL();
	}

	[CompilerGenerated]
	private void BX5jQyue3nJ(object object_1)
	{
		S3IjQ2Iyh4S();
	}

	internal static bool wS5rKB6WCt6TXAvATG65()
	{
		return yOf2ky6WLlrD8L5Kvkuj == null;
	}
}
