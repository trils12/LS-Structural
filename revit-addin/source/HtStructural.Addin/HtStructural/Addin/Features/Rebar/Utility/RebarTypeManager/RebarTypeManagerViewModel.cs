using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager.Models;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarTypeManagerViewModel : INotifyPropertyChanged
{
	private readonly UIApplication Aqqeez9I0ki;

	private readonly RebarTypeManagerHandler VpTelVN4u9H;

	private readonly ExternalEvent O7VelnUolgP;

	private int Yb7elshwvTE;

	private ObservableCollection<RebarBarTypeDefinitionItem> MkgelHh2Ssn = new ObservableCollection<RebarBarTypeDefinitionItem>();

	private ObservableCollection<RebarHookTypeItem> GYKelUmyWZD = new ObservableCollection<RebarHookTypeItem>();

	private RebarPresetType mGZelLT0BEF;

	private RebarActionMode QyLelC5EU1C;

	private string Unueli1u7nV = string.Empty;

	private string lENele7ADNS = string.Empty;

	private bool PemellSmHu5 = true;

	private bool jIOelM4cvUv = true;

	private string dQcel9EZcLi = string.Empty;

	private string shCelxYDj7R = string.Empty;

	private bool V6YelmuJ9yZ;

	private List<RebarBarTypeDefinitionItem> mfYeljSNo2s = new List<RebarBarTypeDefinitionItem>();

	private List<RebarHookTypeItem> o23elNic1hZ = new List<RebarHookTypeItem>();

	private ObservableCollection<RebarBarTypeDefinitionItem> oBBelcJSwkD = new ObservableCollection<RebarBarTypeDefinitionItem>();

	private RebarBarTypeDefinitionItem? mXdelTJuL9q;

	private ObservableCollection<HookLengthItem> nhNel3aKE7W = new ObservableCollection<HookLengthItem>();

	private readonly Dictionary<ElementId, List<HookLengthItem>> wbhelZHLW52 = new Dictionary<ElementId, List<HookLengthItem>>();

	private string zSvelPqKiQB = string.Empty;

	[CompilerGenerated]
	private readonly ICommand YRvelRplEYS;

	[CompilerGenerated]
	private readonly ICommand NAgelJUbA3c;

	[CompilerGenerated]
	private readonly ICommand XuSelD8s53O;

	[CompilerGenerated]
	private readonly ICommand irHelbVlRfu;

	[CompilerGenerated]
	private readonly ICommand I0oelvLTk1B;

	[CompilerGenerated]
	private readonly ICommand CoBelBqXyjQ;

	[CompilerGenerated]
	private readonly ICommand nfJelGyknep;

	[CompilerGenerated]
	private readonly ICommand kBoelhtdDH0;

	[CompilerGenerated]
	private readonly ICommand whMelw2bEuN;

	[CompilerGenerated]
	private readonly ICommand SRbelQxFV65;

	internal static object f0l8HHQ9Mv47vFutpUsD;

	public int SelectedTabIndex
	{
		get
		{
			return Yb7elshwvTE;
		}
		set
		{
			if (Yb7elshwvTE != value)
			{
				Yb7elshwvTE = value;
				bF7ee7qkKG7("SelectedTabIndex");
				if (Yb7elshwvTE == 1 && oBBelcJSwkD.Count == 0)
				{
					eCQeeWUILby();
				}
			}
		}
	}

	public ObservableCollection<RebarBarTypeDefinitionItem> BarTypes
	{
		get
		{
			return MkgelHh2Ssn;
		}
		set
		{
			MkgelHh2Ssn = value;
			bF7ee7qkKG7("BarTypes");
		}
	}

	public ObservableCollection<RebarHookTypeItem> HookTypes
	{
		get
		{
			return GYKelUmyWZD;
		}
		set
		{
			GYKelUmyWZD = value;
			bF7ee7qkKG7("HookTypes");
		}
	}

	public RebarPresetType SelectedPreset
	{
		get
		{
			return mGZelLT0BEF;
		}
		set
		{
			if (mGZelLT0BEF != value)
			{
				mGZelLT0BEF = value;
				bF7ee7qkKG7("SelectedPreset");
				rj3ee2hIgpn();
				EQReey5CfRR();
			}
		}
	}

	public RebarActionMode ActionMode
	{
		get
		{
			return QyLelC5EU1C;
		}
		set
		{
			if (QyLelC5EU1C != value)
			{
				QyLelC5EU1C = value;
				bF7ee7qkKG7("ActionMode");
				bF7ee7qkKG7("IsPrefixMode");
				lPxeef7kcrn();
				EQReey5CfRR();
			}
		}
	}

	public bool IsPrefixMode => QyLelC5EU1C == RebarActionMode.PrefixDuplication;

	public string Prefix
	{
		get
		{
			return Unueli1u7nV;
		}
		set
		{
			if (Unueli1u7nV != value)
			{
				Unueli1u7nV = value;
				bF7ee7qkKG7("Prefix");
				lPxeef7kcrn();
				EQReey5CfRR();
			}
		}
	}

	public string Suffix
	{
		get
		{
			return lENele7ADNS;
		}
		set
		{
			if (lENele7ADNS != value)
			{
				lENele7ADNS = value;
				bF7ee7qkKG7("Suffix");
				lPxeef7kcrn();
				EQReey5CfRR();
			}
		}
	}

	public bool ProcessBarTypes
	{
		get
		{
			return PemellSmHu5;
		}
		set
		{
			if (PemellSmHu5 != value)
			{
				PemellSmHu5 = value;
				bF7ee7qkKG7("ProcessBarTypes");
				EQReey5CfRR();
			}
		}
	}

	public bool ProcessHookTypes
	{
		get
		{
			return jIOelM4cvUv;
		}
		set
		{
			if (jIOelM4cvUv != value)
			{
				jIOelM4cvUv = value;
				bF7ee7qkKG7("ProcessHookTypes");
				EQReey5CfRR();
			}
		}
	}

	public string PreviewSummaryText
	{
		get
		{
			return dQcel9EZcLi;
		}
		set
		{
			dQcel9EZcLi = value;
			bF7ee7qkKG7("PreviewSummaryText");
		}
	}

	public string ExecutionStatusText
	{
		get
		{
			return shCelxYDj7R;
		}
		set
		{
			shCelxYDj7R = value;
			bF7ee7qkKG7("ExecutionStatusText");
		}
	}

	public bool IsExecuting
	{
		get
		{
			return V6YelmuJ9yZ;
		}
		set
		{
			V6YelmuJ9yZ = value;
			bF7ee7qkKG7("IsExecuting");
		}
	}

	public ObservableCollection<RebarBarTypeDefinitionItem> DocBarTypesForHookLengths
	{
		get
		{
			return oBBelcJSwkD;
		}
		set
		{
			oBBelcJSwkD = value;
			bF7ee7qkKG7("DocBarTypesForHookLengths");
		}
	}

	public RebarBarTypeDefinitionItem? SelectedBarTypeForHookLength
	{
		get
		{
			return mXdelTJuL9q;
		}
		set
		{
			if (mXdelTJuL9q != value)
			{
				mXdelTJuL9q = value;
				bF7ee7qkKG7("SelectedBarTypeForHookLength");
				bF7ee7qkKG7("SelectedBarTypeHeader");
				BmVee8lP9PZ();
			}
		}
	}

	public string SelectedBarTypeHeader
	{
		get
		{
			if (mXdelTJuL9q != null)
			{
				return $"Đường kính: {mXdelTJuL9q.Name} ({mXdelTJuL9q.DiameterMm} mm)";
			}
			return "Chưa chọn đường kính";
		}
	}

	public ObservableCollection<HookLengthItem> CurrentHookLengths
	{
		get
		{
			return nhNel3aKE7W;
		}
		set
		{
			nhNel3aKE7W = value;
			bF7ee7qkKG7("CurrentHookLengths");
		}
	}

	public string HookLengthStatusText
	{
		get
		{
			return zSvelPqKiQB;
		}
		set
		{
			zSvelPqKiQB = value;
			bF7ee7qkKG7("HookLengthStatusText");
		}
	}

	public ICommand SelectAllBarTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return YRvelRplEYS;
		}
	}

	public ICommand UnselectAllBarTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return NAgelJUbA3c;
		}
	}

	public ICommand SelectAllHookTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return XuSelD8s53O;
		}
	}

	public ICommand UnselectAllHookTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return irHelbVlRfu;
		}
	}

	public ICommand RefreshFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return I0oelvLTk1B;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return CoBelBqXyjQ;
		}
	}

	public ICommand AutoComputeHookLengthsCommand
	{
		[CompilerGenerated]
		get
		{
			return nfJelGyknep;
		}
	}

	public ICommand ApplyHookLengthsToAllBarTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return kBoelhtdDH0;
		}
	}

	public ICommand SaveHookLengthsCommand
	{
		[CompilerGenerated]
		get
		{
			return whMelw2bEuN;
		}
	}

	public ICommand ResetHookLengthsCommand
	{
		[CompilerGenerated]
		get
		{
			return SRbelQxFV65;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public RebarTypeManagerViewModel(UIApplication uiapplication_1, RebarTypeManagerHandler kfvvsAeevaFY6mn1hpb5_1, ExternalEvent externalEvent_1)
	{
		Aqqeez9I0ki = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		VpTelVN4u9H = kfvvsAeevaFY6mn1hpb5_1 ?? throw new ArgumentNullException("handler");
		O7VelnUolgP = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		YRvelRplEYS = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			J2MeerejRNs(bool_2: true);
		});
		NAgelJUbA3c = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			J2MeerejRNs(bool_2: false);
		});
		XuSelD8s53O = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			lnTeeXwCAO9(bool_2: true);
		});
		irHelbVlRfu = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			lnTeeXwCAO9(bool_2: false);
		});
		I0oelvLTk1B = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			PKLee6fJfOW();
		});
		CoBelBqXyjQ = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			IuLeeSdIfLG();
		}, (object? object_1) => !IsExecuting);
		nfJelGyknep = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			VKGee5wCUEa();
		});
		kBoelhtdDH0 = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			WC9eeuqmDYk();
		});
		whMelw2bEuN = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			DLqee1GHXqk();
		}, (object? object_1) => !IsExecuting);
		SRbelQxFV65 = new RebarTypeManagerRelayCommand((object? object_1) =>
		{
			eCQeeWUILby();
		});
		PKLee6fJfOW();
		zZXee0foY1F();
		rj3ee2hIgpn();
	}

	public void PKLee6fJfOW()
	{
		Document document = Aqqeez9I0ki.ActiveUIDocument?.Document;
		if (document != null)
		{
			mfYeljSNo2s = RebarTypeManagerService.sPXelqVKd4R(document);
			o23elNic1hZ = RebarTypeManagerService.ltJelgqHA9Q(document);
			lPxeef7kcrn();
			EQReey5CfRR();
			if (Yb7elshwvTE == 1)
			{
				eCQeeWUILby();
			}
		}
	}

	private void J2MeerejRNs(bool bool_2)
	{
		foreach (RebarBarTypeDefinitionItem barType in BarTypes)
		{
			barType.IsSelected = bool_2;
		}
		EQReey5CfRR();
	}

	private void lnTeeXwCAO9(bool bool_2)
	{
		foreach (RebarHookTypeItem hookType in HookTypes)
		{
			hookType.IsSelected = bool_2;
		}
		EQReey5CfRR();
	}

	private void zZXee0foY1F()
	{
		HookTypes.Clear();
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Standard - 90 deg.",
			HookAngleDeg = 90.0,
			HookStyle = RebarStyle.Standard,
			ExtensionMultiplier = 12.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Standard - 135 deg.",
			HookAngleDeg = 135.0,
			HookStyle = RebarStyle.Standard,
			ExtensionMultiplier = 8.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Standard - 180 deg.",
			HookAngleDeg = 180.0,
			HookStyle = RebarStyle.Standard,
			ExtensionMultiplier = 4.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Standard Seismic - 135 deg.",
			HookAngleDeg = 135.0,
			HookStyle = RebarStyle.Standard,
			ExtensionMultiplier = 10.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Stirrup/Tie - 90 deg.",
			HookAngleDeg = 90.0,
			HookStyle = RebarStyle.StirrupTie,
			ExtensionMultiplier = 6.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Stirrup/Tie - 135 deg.",
			HookAngleDeg = 135.0,
			HookStyle = RebarStyle.StirrupTie,
			ExtensionMultiplier = 6.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Stirrup/Tie Seismic - 135 deg.",
			HookAngleDeg = 135.0,
			HookStyle = RebarStyle.StirrupTie,
			ExtensionMultiplier = 10.0
		});
		HookTypes.Add(new RebarHookTypeItem
		{
			IsSelected = true,
			Name = "Stirrup/Tie - 180 deg.",
			HookAngleDeg = 180.0,
			HookStyle = RebarStyle.StirrupTie,
			ExtensionMultiplier = 6.0
		});
		foreach (RebarHookTypeItem hookType in HookTypes)
		{
			hookType.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsSelected")
				{
					EQReey5CfRR();
				}
			};
		}
	}

	private void rj3ee2hIgpn()
	{
		BarTypes.Clear();
		List<RebarBarTypeDefinitionItem> list = new List<RebarBarTypeDefinitionItem>();
		switch (mGZelLT0BEF)
		{
		case RebarPresetType.Eurocode2:
			Unueli1u7nV = "";
			lENele7ADNS = "";
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "6",
				DiameterMm = 6.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "8",
				DiameterMm = 8.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "10",
				DiameterMm = 10.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "12",
				DiameterMm = 12.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "16",
				DiameterMm = 16.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "20",
				DiameterMm = 20.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "25",
				DiameterMm = 25.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "32",
				DiameterMm = 32.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "40",
				DiameterMm = 40.0,
				StandardBendMultiplier = 7.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 7.0,
				IsDeformed = true,
				MaterialName = "Thép B500B"
			});
			break;
		case RebarPresetType.TCVN_Standard:
			Unueli1u7nV = "";
			lENele7ADNS = "";
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d6",
				DiameterMm = 6.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép CB240-T"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d8",
				DiameterMm = 8.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép CB240-T"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d10",
				DiameterMm = 10.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d12",
				DiameterMm = 12.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d14",
				DiameterMm = 14.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d16",
				DiameterMm = 16.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d18",
				DiameterMm = 18.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d20",
				DiameterMm = 20.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d22",
				DiameterMm = 22.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d25",
				DiameterMm = 25.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d28",
				DiameterMm = 28.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d32",
				DiameterMm = 32.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d36",
				DiameterMm = 36.0,
				StandardBendMultiplier = 7.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 7.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "d40",
				DiameterMm = 40.0,
				StandardBendMultiplier = 7.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 7.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			break;
		case RebarPresetType.ASTM_Gr60:
			Unueli1u7nV = "";
			lENele7ADNS = "";
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#3",
				DiameterMm = 9.5,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#4",
				DiameterMm = 12.7,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#5",
				DiameterMm = 15.9,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#6",
				DiameterMm = 19.1,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#7",
				DiameterMm = 22.2,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#8",
				DiameterMm = 25.4,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#9",
				DiameterMm = 28.7,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#10",
				DiameterMm = 32.3,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "#11",
				DiameterMm = 35.8,
				StandardBendMultiplier = 7.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 7.0,
				IsDeformed = true,
				MaterialName = "Thép ASTM A615 Gr60"
			});
			break;
		case RebarPresetType.TCVN_CB300_CB500:
			Unueli1u7nV = "";
			lENele7ADNS = "";
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB300_d10",
				DiameterMm = 10.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB300-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB300_d12",
				DiameterMm = 12.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB300-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB300_d14",
				DiameterMm = 14.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB300-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB300_d16",
				DiameterMm = 16.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB300-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d18",
				DiameterMm = 18.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d20",
				DiameterMm = 20.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d22",
				DiameterMm = 22.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d25",
				DiameterMm = 25.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d28",
				DiameterMm = 28.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB500_d32",
				DiameterMm = 32.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB500-V"
			});
			break;
		case RebarPresetType.TCVN_CB240_CB400:
			Unueli1u7nV = "";
			lENele7ADNS = "";
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB240_d6",
				DiameterMm = 6.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép CB240-T"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB240_d8",
				DiameterMm = 8.0,
				StandardBendMultiplier = 2.5,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 2.5,
				IsDeformed = false,
				MaterialName = "Thép CB240-T"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d10",
				DiameterMm = 10.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d12",
				DiameterMm = 12.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 2.5,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d14",
				DiameterMm = 14.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d16",
				DiameterMm = 16.0,
				StandardBendMultiplier = 4.0,
				StirrupBendMultiplier = 3.0,
				HookBendMultiplier = 4.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d18",
				DiameterMm = 18.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d20",
				DiameterMm = 20.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d22",
				DiameterMm = 22.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d25",
				DiameterMm = 25.0,
				StandardBendMultiplier = 5.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 5.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d28",
				DiameterMm = 28.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			list.Add(new RebarBarTypeDefinitionItem
			{
				Name = "CB400_d32",
				DiameterMm = 32.0,
				StandardBendMultiplier = 6.0,
				StirrupBendMultiplier = 4.0,
				HookBendMultiplier = 6.0,
				IsDeformed = true,
				MaterialName = "Thép CB400-V"
			});
			break;
		}
		foreach (RebarBarTypeDefinitionItem item in list)
		{
			item.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsSelected")
				{
					EQReey5CfRR();
				}
			};
			BarTypes.Add(item);
		}
		bF7ee7qkKG7("Prefix");
		bF7ee7qkKG7("Suffix");
		lPxeef7kcrn();
		EQReey5CfRR();
	}

	private void lPxeef7kcrn()
	{
		HashSet<string> hashSet = new HashSet<string>(mfYeljSNo2s.Select((RebarBarTypeDefinitionItem b) => b.Name), StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(o23elNic1hZ.Select((RebarHookTypeItem h) => h.Name), StringComparer.OrdinalIgnoreCase);
		foreach (RebarBarTypeDefinitionItem barType in BarTypes)
		{
			string item = wX6eeIxpgFL(barType.Name);
			if (barType.IsAlreadyInProject = hashSet.Contains(item))
			{
				switch (QyLelC5EU1C)
				{
				case RebarActionMode.RemapAndPurge:
					barType.Status = "Sẽ cập nhật & đồng bộ";
					break;
				case RebarActionMode.SkipExisting:
					barType.Status = "Đã có (Bỏ qua)";
					break;
				case RebarActionMode.PrefixDuplication:
					barType.Status = "Đã có (Bỏ qua)";
					break;
				case RebarActionMode.UpdateExisting:
					barType.Status = "Sẽ cập nhật thông số";
					break;
				}
			}
			else
			{
				barType.Status = "Sẽ tạo mới";
			}
		}
		foreach (RebarHookTypeItem hookType in HookTypes)
		{
			string item2 = wX6eeIxpgFL(hookType.Name);
			if (!(hookType.IsAlreadyInProject = hashSet2.Contains(item2)))
			{
				hookType.Status = "Sẽ tạo mới";
				continue;
			}
			switch (QyLelC5EU1C)
			{
			case RebarActionMode.RemapAndPurge:
				hookType.Status = "Sẽ cập nhật & đồng bộ";
				break;
			case RebarActionMode.SkipExisting:
				hookType.Status = "Đã có (Bỏ qua)";
				break;
			case RebarActionMode.UpdateExisting:
				hookType.Status = "Sẽ cập nhật thông số";
				break;
			case RebarActionMode.PrefixDuplication:
				hookType.Status = "Đã có (Bỏ qua)";
				break;
			}
		}
	}

	private string wX6eeIxpgFL(string string_5)
	{
		if (QyLelC5EU1C != RebarActionMode.PrefixDuplication)
		{
			return string_5.Trim();
		}
		string obj = Unueli1u7nV ?? string.Empty;
		string text = lENele7ADNS ?? string.Empty;
		return (obj + string_5 + text).Trim();
	}

	private void EQReey5CfRR()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (PemellSmHu5)
		{
			foreach (RebarBarTypeDefinitionItem item in BarTypes.Where((RebarBarTypeDefinitionItem x) => x.IsSelected))
			{
				string Q7eRtjZjsGV = wX6eeIxpgFL(item.Name);
				if (!mfYeljSNo2s.Any((RebarBarTypeDefinitionItem x) => x.Name.Equals(Q7eRtjZjsGV, StringComparison.OrdinalIgnoreCase)))
				{
					num++;
				}
				else if (QyLelC5EU1C != RebarActionMode.UpdateExisting && QyLelC5EU1C != RebarActionMode.RemapAndPurge)
				{
					num3++;
				}
				else
				{
					num2++;
				}
			}
		}
		if (jIOelM4cvUv)
		{
			foreach (RebarHookTypeItem item2 in HookTypes.Where((RebarHookTypeItem x) => x.IsSelected))
			{
				string mBZRtcYVMqN = wX6eeIxpgFL(item2.Name);
				if (!o23elNic1hZ.Any((RebarHookTypeItem x) => x.Name.Equals(mBZRtcYVMqN, StringComparison.OrdinalIgnoreCase)))
				{
					num4++;
				}
				else if (QyLelC5EU1C != RebarActionMode.UpdateExisting && QyLelC5EU1C != RebarActionMode.RemapAndPurge)
				{
					num6++;
				}
				else
				{
					num5++;
				}
			}
		}
		List<string> list = new List<string>();
		int num7 = num + num4;
		int num8 = num2 + num5;
		int num9 = num3 + num6;
		if (num7 > 0)
		{
			list.Add($"Tạo mới: {num7}");
		}
		if (num8 > 0)
		{
			list.Add($"Cập nhật: {num8}");
		}
		if (num9 > 0)
		{
			list.Add($"Bỏ qua: {num9}");
		}
		if (QyLelC5EU1C == RebarActionMode.RemapAndPurge)
		{
			list.Add("Remap & Dọn rác: Bật");
		}
		PreviewSummaryText = ((list.Count > 0) ? ("Dự kiến: " + string.Join(" | ", list)) : "Chưa chọn mục nào.");
	}

	private void IuLeeSdIfLG()
	{
		if (IsExecuting)
		{
			return;
		}
		RebarTypeManagerRequest m1hRt3dR2es = new RebarTypeManagerRequest
		{
			SelectedBarTypes = BarTypes.Where((RebarBarTypeDefinitionItem b) => b.IsSelected).ToList(),
			SelectedHookTypes = HookTypes.Where((RebarHookTypeItem h) => h.IsSelected).ToList(),
			ActionMode = QyLelC5EU1C,
			Prefix = Unueli1u7nV,
			Suffix = lENele7ADNS,
			ProcessBarTypes = PemellSmHu5,
			ProcessHookTypes = jIOelM4cvUv
		};
		if (m1hRt3dR2es.SelectedBarTypes.Count == 0 && m1hRt3dR2es.SelectedHookTypes.Count == 0)
		{
			ExecutionStatusText = "Vui lòng chọn ít nhất 1 loại đường kính hoặc móc thép.";
			return;
		}
		IsExecuting = true;
		ExecutionStatusText = "Đang xử lý trong Revit...";
		VpTelVN4u9H.nMJeeGCcvtr((UIApplication app) =>
		{
			try
			{
				Document document = app.ActiveUIDocument?.Document;
				if (document != null)
				{
					RebarTypeManagerResult report = RebarTypeManagerService.n4peloCcU0d(document, m1hRt3dR2es);
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						IsExecuting = false;
						if (report.IsSuccess)
						{
							ExecutionStatusText = "Hoàn tất! " + report.BXheMybTUvZ().Replace("\n", " - ");
							PKLee6fJfOW();
							eCQeeWUILby();
						}
						else
						{
							ExecutionStatusText = "Lỗi: " + report.ErrorMessage;
						}
					}));
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					IsExecuting = false;
					ExecutionStatusText = "Lỗi ngoại lệ: " + ex3.Message;
				}));
			}
		});
		O7VelnUolgP.Raise();
	}

	public void eCQeeWUILby()
	{
		Document document = Aqqeez9I0ki.ActiveUIDocument?.Document;
		if (document == null)
		{
			return;
		}
		mfYeljSNo2s = RebarTypeManagerService.sPXelqVKd4R(document);
		DocBarTypesForHookLengths = new ObservableCollection<RebarBarTypeDefinitionItem>(mfYeljSNo2s);
		wbhelZHLW52.Clear();
		foreach (RebarBarTypeDefinitionItem mfYeljSNo in mfYeljSNo2s)
		{
			if (mfYeljSNo.ExistingTypeId != null)
			{
				List<HookLengthItem> value = RebarTypeManagerService.zgBela64tLF(document, mfYeljSNo.ExistingTypeId);
				wbhelZHLW52[mfYeljSNo.ExistingTypeId] = value;
			}
		}
		if (DocBarTypesForHookLengths.Count <= 0)
		{
			CurrentHookLengths.Clear();
		}
		else
		{
			SelectedBarTypeForHookLength = DocBarTypesForHookLengths[0];
		}
		HookLengthStatusText = $"Đã tải dữ liệu chiều dài móc của {DocBarTypesForHookLengths.Count} đường kính.";
	}

	private void BmVee8lP9PZ()
	{
		if (!(mXdelTJuL9q?.ExistingTypeId == null))
		{
			if (wbhelZHLW52.TryGetValue(mXdelTJuL9q.ExistingTypeId, out var value))
			{
				CurrentHookLengths = new ObservableCollection<HookLengthItem>(value);
				return;
			}
			Document document = Aqqeez9I0ki.ActiveUIDocument?.Document;
			if (document != null)
			{
				List<HookLengthItem> list = RebarTypeManagerService.zgBela64tLF(document, mXdelTJuL9q.ExistingTypeId);
				wbhelZHLW52[mXdelTJuL9q.ExistingTypeId] = list;
				CurrentHookLengths = new ObservableCollection<HookLengthItem>(list);
			}
		}
		else
		{
			CurrentHookLengths.Clear();
		}
	}

	private void VKGee5wCUEa()
	{
		if (mXdelTJuL9q == null)
		{
			return;
		}
		double diameterMm = mXdelTJuL9q.DiameterMm;
		foreach (HookLengthItem currentHookLength in CurrentHookLengths)
		{
			double num;
			if (currentHookLength.Multiplier <= 0.0)
			{
				num = ((currentHookLength.HookStyle == RebarStyle.StirrupTie) ? 6.0 : 12.0);
			}
			else
			{
				num = currentHookLength.Multiplier;
			}
			currentHookLength.HookLengthMm = Math.Round(diameterMm * num, 1);
			currentHookLength.IsAutoCalc = false;
		}
		HookLengthStatusText = "Đã tính toán chiều dài móc theo công thức k*d cho " + mXdelTJuL9q.Name + ".";
	}

	private void WC9eeuqmDYk()
	{
		if (CurrentHookLengths.Count == 0)
		{
			return;
		}
		foreach (RebarBarTypeDefinitionItem docBarTypesForHookLength in DocBarTypesForHookLengths)
		{
			if (docBarTypesForHookLength.ExistingTypeId == null)
			{
				continue;
			}
			double diameterMm = docBarTypesForHookLength.DiameterMm;
			if (!wbhelZHLW52.TryGetValue(docBarTypesForHookLength.ExistingTypeId, out var value))
			{
				continue;
			}
			foreach (HookLengthItem CAJRtvYEN10 in CurrentHookLengths)
			{
				HookLengthItem hookLengthItem = value.FirstOrDefault((HookLengthItem t) => t.HookTypeId == CAJRtvYEN10.HookTypeId || t.HookTypeName.Equals(CAJRtvYEN10.HookTypeName, StringComparison.OrdinalIgnoreCase));
				if (hookLengthItem != null)
				{
					hookLengthItem.IsAutoCalc = CAJRtvYEN10.IsAutoCalc;
					if (!CAJRtvYEN10.IsAutoCalc)
					{
						hookLengthItem.HookLengthMm = Math.Round(diameterMm * CAJRtvYEN10.Multiplier, 1);
					}
					hookLengthItem.OffsetLengthMm = CAJRtvYEN10.OffsetLengthMm;
				}
			}
		}
		HookLengthStatusText = $"Đã áp dụng cấu hình chiều dài móc cho tất cả {DocBarTypesForHookLengths.Count} đường kính.";
	}

	private void DLqee1GHXqk()
	{
		if (IsExecuting)
		{
			return;
		}
		if (mXdelTJuL9q?.ExistingTypeId != null)
		{
			wbhelZHLW52[mXdelTJuL9q.ExistingTypeId] = CurrentHookLengths.ToList();
		}
		IsExecuting = true;
		HookLengthStatusText = "Đang lưu chiều dài móc vào Revit...";
		VpTelVN4u9H.nMJeeGCcvtr((UIApplication uiapplication_1) =>
		{
			try
			{
				Document document = uiapplication_1.ActiveUIDocument?.Document;
				if (document != null)
				{
					bool NVeRtGlwnpt = RebarTypeManagerService.MfyelEDjwRh(document, wbhelZHLW52, out var CaPRth6g8wt);
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						IsExecuting = false;
						if (!NVeRtGlwnpt)
						{
							HookLengthStatusText = "Lỗi khi lưu: " + CaPRth6g8wt;
						}
						else
						{
							HookLengthStatusText = "Đã lưu thành công toàn bộ Chiều dài Móc uốn vào Revit!";
							eCQeeWUILby();
						}
					}));
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					IsExecuting = false;
					HookLengthStatusText = "Lỗi: " + ex3.Message;
				}));
			}
		});
		O7VelnUolgP.Raise();
	}

	protected void bF7ee7qkKG7([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void X61eeO8s5kd(object? object_1)
	{
		J2MeerejRNs(bool_2: true);
	}

	[CompilerGenerated]
	private void Roaeeqb8DOr(object? object_1)
	{
		J2MeerejRNs(bool_2: false);
	}

	[CompilerGenerated]
	private void YhdeegUFbm0(object? object_1)
	{
		lnTeeXwCAO9(bool_2: true);
	}

	[CompilerGenerated]
	private void eJyeeaJxJNb(object? object_1)
	{
		lnTeeXwCAO9(bool_2: false);
	}

	[CompilerGenerated]
	private void npReeKqKJPV(object? object_1)
	{
		PKLee6fJfOW();
	}

	[CompilerGenerated]
	private void OJxeeEEJB7d(object? object_1)
	{
		IuLeeSdIfLG();
	}

	[CompilerGenerated]
	private bool E2qee4jtvq4(object? object_1)
	{
		return !IsExecuting;
	}

	[CompilerGenerated]
	private void JsseeofR0C4(object? object_1)
	{
		VKGee5wCUEa();
	}

	[CompilerGenerated]
	private void UsNeekalLHx(object? object_1)
	{
		WC9eeuqmDYk();
	}

	[CompilerGenerated]
	private void ucLeeA16fOU(object? object_1)
	{
		DLqee1GHXqk();
	}

	[CompilerGenerated]
	private bool Q1NeeFSGCHg(object? object_1)
	{
		return !IsExecuting;
	}

	[CompilerGenerated]
	private void yDYeeYldD82(object? object_1)
	{
		eCQeeWUILby();
	}

	[CompilerGenerated]
	private void KBKeed6q5I0(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			EQReey5CfRR();
		}
	}

	[CompilerGenerated]
	private void v0PeepsL0bT(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			EQReey5CfRR();
		}
	}

	[CompilerGenerated]
	private void YiVeetTGuJf(UIApplication uiapplication_1)
	{
		try
		{
			Document document = uiapplication_1.ActiveUIDocument?.Document;
			if (document == null)
			{
				return;
			}
			bool NVeRtGlwnpt = RebarTypeManagerService.MfyelEDjwRh(document, wbhelZHLW52, out var CaPRth6g8wt);
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				IsExecuting = false;
				if (!NVeRtGlwnpt)
				{
					HookLengthStatusText = "Lỗi khi lưu: " + CaPRth6g8wt;
				}
				else
				{
					HookLengthStatusText = "Đã lưu thành công toàn bộ Chiều dài Móc uốn vào Revit!";
					eCQeeWUILby();
				}
			}));
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				IsExecuting = false;
				HookLengthStatusText = "Lỗi: " + ex3.Message;
			}));
		}
	}

	internal static bool qeciSxQ99G2svoTHw5f4()
	{
		return f0l8HHQ9Mv47vFutpUsD == null;
	}
}
