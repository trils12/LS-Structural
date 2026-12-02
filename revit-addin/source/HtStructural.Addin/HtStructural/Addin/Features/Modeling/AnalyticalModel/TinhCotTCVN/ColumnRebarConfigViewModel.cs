using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ColumnRebarConfigViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly ObservableCollection<FilterOptionItem> VDBN6RONkFP;

	[CompilerGenerated]
	private readonly ObservableCollection<EdgeBarLimit> gRvN6JmE2FL;

	[CompilerGenerated]
	private ObservableCollection<FilterOptionItem> t1cN6Do4eZg = new ObservableCollection<FilterOptionItem>();

	[CompilerGenerated]
	private ObservableCollection<StirrupSpacingOption> OMcN6bSiPPp = new ObservableCollection<StirrupSpacingOption>();

	[CompilerGenerated]
	private readonly ICommand qKmN6vifyY8;

	[CompilerGenerated]
	private readonly ICommand btDN6BcaS5Z;

	[CompilerGenerated]
	private readonly ICommand CQxN6GL86Px;

	[CompilerGenerated]
	private double jCqN6hx45uQ = 30.0;

	[CompilerGenerated]
	private double zXYN6wA1wGx = 0.4;

	[CompilerGenerated]
	private double jtyN6QYKA6R = 4.0;

	[CompilerGenerated]
	private double eTYN66gGlXo = 1.0;

	[CompilerGenerated]
	private double IqlN6rMWmRZ = 0.85;

	[CompilerGenerated]
	private double rnPN6XKNKSD = 1.0;

	internal static object zSDxK66kOlERIrtuyeG4;

	public ObservableCollection<FilterOptionItem> DiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return VDBN6RONkFP;
		}
	}

	public ObservableCollection<EdgeBarLimit> EdgeBarLimits
	{
		[CompilerGenerated]
		get
		{
			return gRvN6JmE2FL;
		}
	}

	public ObservableCollection<FilterOptionItem> StirrupDiameterFilters
	{
		[CompilerGenerated]
		get
		{
			return t1cN6Do4eZg;
		}
		[CompilerGenerated]
		set
		{
			t1cN6Do4eZg = value;
		}
	}

	public ObservableCollection<StirrupSpacingOption> StirrupSpacingConfigs
	{
		[CompilerGenerated]
		get
		{
			return OMcN6bSiPPp;
		}
		[CompilerGenerated]
		set
		{
			OMcN6bSiPPp = value;
		}
	}

	public ICommand AddStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return qKmN6vifyY8;
		}
	}

	public ICommand DeleteStirrupSpacingCommand
	{
		[CompilerGenerated]
		get
		{
			return btDN6BcaS5Z;
		}
	}

	public ICommand ResetStirrupConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return CQxN6GL86Px;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return jCqN6hx45uQ;
		}
		[CompilerGenerated]
		set
		{
			jCqN6hx45uQ = value;
		}
	}

	public double MinSteelRatio
	{
		[CompilerGenerated]
		get
		{
			return zXYN6wA1wGx;
		}
		[CompilerGenerated]
		set
		{
			zXYN6wA1wGx = value;
		}
	}

	public double MaxSteelRatio
	{
		[CompilerGenerated]
		get
		{
			return jtyN6QYKA6R;
		}
		[CompilerGenerated]
		set
		{
			jtyN6QYKA6R = value;
		}
	}

	public double FsThreshold
	{
		[CompilerGenerated]
		get
		{
			return eTYN66gGlXo;
		}
		[CompilerGenerated]
		set
		{
			eTYN66gGlXo = value;
		}
	}

	public double GammaB
	{
		[CompilerGenerated]
		get
		{
			return IqlN6rMWmRZ;
		}
		[CompilerGenerated]
		set
		{
			IqlN6rMWmRZ = value;
		}
	}

	public double BeamGammaB
	{
		[CompilerGenerated]
		get
		{
			return rnPN6XKNKSD;
		}
		[CompilerGenerated]
		set
		{
			rnPN6XKNKSD = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public ColumnRebarConfigViewModel()
	{
		VDBN6RONkFP = new ObservableCollection<FilterOptionItem>
		{
			new FilterOptionItem
			{
				Name = "d14",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d16",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d18",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d20",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d22",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d25",
				IsSelected = true
			},
			new FilterOptionItem
			{
				Name = "d28",
				IsSelected = false
			},
			new FilterOptionItem
			{
				Name = "d32",
				IsSelected = false
			}
		};
		gRvN6JmE2FL = new ObservableCollection<EdgeBarLimit>
		{
			new EdgeBarLimit
			{
				EdgeLimit = 150.0,
				MaxBars = 2
			},
			new EdgeBarLimit
			{
				EdgeLimit = 240.0,
				MaxBars = 2
			},
			new EdgeBarLimit
			{
				EdgeLimit = 290.0,
				MaxBars = 2
			},
			new EdgeBarLimit
			{
				EdgeLimit = 340.0,
				MaxBars = 3
			},
			new EdgeBarLimit
			{
				EdgeLimit = 390.0,
				MaxBars = 3
			},
			new EdgeBarLimit
			{
				EdgeLimit = 440.0,
				MaxBars = 3
			},
			new EdgeBarLimit
			{
				EdgeLimit = 490.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 540.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 590.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 640.0,
				MaxBars = 5
			},
			new EdgeBarLimit
			{
				EdgeLimit = 690.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 740.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 790.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 840.0,
				MaxBars = 7
			},
			new EdgeBarLimit
			{
				EdgeLimit = 890.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 940.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 990.0,
				MaxBars = 9
			},
			new EdgeBarLimit
			{
				EdgeLimit = 1040.0,
				MaxBars = 9
			}
		};
		qKmN6vifyY8 = new RelayCommand((object object_1) =>
		{
			StirrupSpacingConfigs.Add(new StirrupSpacingOption
			{
				IsSelected = true,
				StepSupport = 100,
				StepSpan = 200
			});
		});
		btDN6BcaS5Z = new RelayCommand((object object_1) =>
		{
			if (!(object_1 is StirrupSpacingOption item) || !StirrupSpacingConfigs.Contains(item))
			{
				if (StirrupSpacingConfigs.Count > 0)
				{
					StirrupSpacingConfigs.RemoveAt(StirrupSpacingConfigs.Count - 1);
				}
			}
			else
			{
				StirrupSpacingConfigs.Remove(item);
			}
		});
		CQxN6GL86Px = new RelayCommand((object object_1) =>
		{
			BpDN6mgwNrr();
		});
		BpDN6mgwNrr();
	}

	public void BpDN6mgwNrr()
	{
		StirrupDiameterFilters.Clear();
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d6",
			IsSelected = false
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d8",
			IsSelected = true
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d10",
			IsSelected = true
		});
		StirrupDiameterFilters.Add(new FilterOptionItem
		{
			Name = "d12",
			IsSelected = false
		});
		StirrupSpacingConfigs.Clear();
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 150
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 120,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 150,
			StepSpan = 200
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 100
		});
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 150,
			StepSpan = 150
		});
	}

	public int[] tobN6jmIV4g()
	{
		int[] array = (from f in StirrupDiameterFilters
			where f.IsSelected
			select int.TryParse(f.Name.Replace("d", ""), out var result) ? result : 0 into d
			where d > 0
			orderby d
			select d).ToArray();
		if (array.Length != 0)
		{
			return array;
		}
		return new int[2] { 8, 10 };
	}

	public int[] RQIN6NlOotF()
	{
		int[] array = (from f in DiameterFilters
			where f.IsSelected
			select int.TryParse(f.Name.Replace("d", ""), out var result) ? result : 0 into d
			where d > 0
			orderby d
			select d).ToArray();
		if (array.Length == 0)
		{
			return new int[5] { 16, 18, 20, 22, 25 };
		}
		return array;
	}

	public int GE9N6cGHGGE(double double_6)
	{
		foreach (EdgeBarLimit item in EdgeBarLimits.OrderBy((EdgeBarLimit x) => x.EdgeLimit).ToList())
		{
			if (!(double_6 > item.EdgeLimit))
			{
				return item.MaxBars;
			}
		}
		return 99;
	}

	protected void mw9N6TSp1ZQ([CallerMemberName] string? propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void K1kN63ilSVH(object object_1)
	{
		StirrupSpacingConfigs.Add(new StirrupSpacingOption
		{
			IsSelected = true,
			StepSupport = 100,
			StepSpan = 200
		});
	}

	[CompilerGenerated]
	private void s3wN6ZtxSko(object object_1)
	{
		if (!(object_1 is StirrupSpacingOption item) || !StirrupSpacingConfigs.Contains(item))
		{
			if (StirrupSpacingConfigs.Count > 0)
			{
				StirrupSpacingConfigs.RemoveAt(StirrupSpacingConfigs.Count - 1);
			}
		}
		else
		{
			StirrupSpacingConfigs.Remove(item);
		}
	}

	[CompilerGenerated]
	private void nx3N6P0bf42(object object_1)
	{
		BpDN6mgwNrr();
	}

	internal static bool BNRZEk6kqwfyo8csT9pZ()
	{
		return zSDxK66kOlERIrtuyeG4 == null;
	}
}
