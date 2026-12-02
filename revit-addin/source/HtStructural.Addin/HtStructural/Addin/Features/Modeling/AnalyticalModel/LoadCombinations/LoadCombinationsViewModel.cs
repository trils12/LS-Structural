using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCombinationsViewModel : INotifyPropertyChanged
{
	private Document JBrmdnJ39GM;

	private object BwkmdsZRLS6;

	private HTAnalysisViewModel U9pmdHhYtpg;

	private HtFemEngine BhXmdUIiCj2;

	[CompilerGenerated]
	private readonly ObservableCollection<ILoadCombinationStandard> cyamdL7AdGf = new ObservableCollection<ILoadCombinationStandard>(LoadCombinationStandardRegistry.GetAll());

	private ILoadCombinationStandard tXbmdCGT0HC;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCategoryDefinition> veNmdi9qmye = new ObservableCollection<LoadCategoryDefinition>();

	[CompilerGenerated]
	private readonly ObservableCollection<ConsequenceClass> ik9mdeLDVtQ = new ObservableCollection<ConsequenceClass>();

	private ConsequenceClass M24mdlbNS0Z;

	[CompilerGenerated]
	private readonly ObservableCollection<ComboGroupItem> GMImdMj24GL = new ObservableCollection<ComboGroupItem>();

	private DataSource Wv6md9SpB6W;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCaseMapping> wnKmdxUKomY = new ObservableCollection<LoadCaseMapping>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadCombinationPreviewRow> RsymdmXmZaJ = new ObservableCollection<LoadCombinationPreviewRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> TwYmdjKDUk6 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ICollectionView fbQmdNxvlut;

	private string IiomdcnJeiV = "ALL";

	[CompilerGenerated]
	private Action Wl8mdT49dqo;

	private int Omamd3JAhTs;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand eITmdZxkEyD;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand CatmdPpkYLt;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand hc0mdRsdfZb;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand fw5mdJG2ZV3;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand miKmdDCd8mQ;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand h3Zmdb0USKH;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand wXcmdvDf1gx;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand RE2mdBXdOwC;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand f7XmdGRfCwa;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand cABmdhtsOGh;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand yj4mdwFL06E;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand pohmdQl6Sr6;

	[CompilerGenerated]
	private readonly LoadCombinationRelayCommand BWKmd6tpkip;

	internal static object NEoiFF6698OTilJfDaUc;

	public ObservableCollection<ILoadCombinationStandard> AvailableStandards
	{
		[CompilerGenerated]
		get
		{
			return cyamdL7AdGf;
		}
	}

	public ILoadCombinationStandard SelectedStandard
	{
		get
		{
			return tXbmdCGT0HC;
		}
		set
		{
			if (tXbmdCGT0HC != value)
			{
				tXbmdCGT0HC = value;
				OnPropertyChanged("SelectedStandard");
				VdkmYGsKYCI();
			}
		}
	}

	public ObservableCollection<LoadCategoryDefinition> AvailableCategories
	{
		[CompilerGenerated]
		get
		{
			return veNmdi9qmye;
		}
	}

	public ObservableCollection<ConsequenceClass> ConsequenceClasses
	{
		[CompilerGenerated]
		get
		{
			return ik9mdeLDVtQ;
		}
	}

	public ConsequenceClass SelectedConsequenceClass
	{
		get
		{
			return M24mdlbNS0Z;
		}
		set
		{
			M24mdlbNS0Z = value;
			OnPropertyChanged("SelectedConsequenceClass");
			OnPropertyChanged("ConsequenceClassDescription");
			QEmmY0Egqgi();
		}
	}

	public string ConsequenceClassDescription
	{
		get
		{
			ConsequenceClass m24mdlbNS0Z = M24mdlbNS0Z;
			object obj;
			if (m24mdlbNS0Z != null)
			{
				obj = m24mdlbNS0Z.Description;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001d;
			IL_001d:
			return (string)obj;
		}
	}

	public ObservableCollection<ComboGroupItem> ComboGroupItems
	{
		[CompilerGenerated]
		get
		{
			return GMImdMj24GL;
		}
	}

	public DataSource SelectedSource
	{
		get
		{
			return Wv6md9SpB6W;
		}
		set
		{
			Wv6md9SpB6W = value;
			OnPropertyChanged("SelectedSource");
			OnPropertyChanged("IsRevitSource");
			OnPropertyChanged("IsFem3dSource");
			OnPropertyChanged("IsEtabsSource");
			OnPropertyChanged("IsSafeSource");
			OnPropertyChanged("IsRobotSource");
			OnPropertyChanged("IsCsiSource");
			OnPropertyChanged("FirstColumnHeader");
			OnPropertyChanged("SelectedSourceTabIndex");
			OnPropertyChanged("TargetCreateButtonText");
			OnPropertyChanged("GenerateButtonText");
			OnPropertyChanged("ConnectionStatusText");
			oFAmYQqdEGj();
		}
	}

	public int SelectedSourceTabIndex
	{
		get
		{
			return SelectedSource switch
			{
				DataSource.Fem3D => 4, 
				DataSource.Revit => 0, 
				DataSource.Etabs => 1, 
				DataSource.Safe => 2, 
				DataSource.Robot => 3, 
				_ => 0, 
			};
		}
		set
		{
			switch (value)
			{
			case 4:
				SelectedSource = DataSource.Fem3D;
				break;
			case 2:
				SelectedSource = DataSource.Safe;
				break;
			case 1:
				SelectedSource = DataSource.Etabs;
				break;
			case 3:
				SelectedSource = DataSource.Robot;
				break;
			case 0:
				SelectedSource = DataSource.Revit;
				break;
			}
		}
	}

	public string TargetCreateButtonText => SelectedSource switch
	{
		DataSource.Safe => "Tạo Load Patterns vào SAFE", 
		DataSource.Revit => "Tạo Load Cases vào Revit", 
		DataSource.Etabs => "Tạo Load Patterns vào ETABS", 
		DataSource.Robot => "Tạo Load Cases vào Robot", 
		_ => "Tạo Load Cases", 
	};

	public string GenerateButtonText => SelectedSource switch
	{
		DataSource.Fem3D => "TẠO TỔ HỢP VÀO FEM 3D", 
		DataSource.Revit => "TẠO TỔ HỢP VÀO REVIT 2024", 
		DataSource.Etabs => "TẠO TỔ HỢP VÀO ETABS", 
		DataSource.Safe => "TẠO TỔ HỢP VÀO SAFE", 
		DataSource.Robot => "TẠO TỔ HỢP VÀO ROBOT", 
		_ => "TẠO TỔ HỢP", 
	};

	public string ConnectionStatusText => SelectedSource switch
	{
		DataSource.Fem3D => "Bộ giải FEM 3D tích hợp", 
		DataSource.Revit => "Revit Active Document", 
		DataSource.Etabs => "ETABS Running Instance", 
		DataSource.Safe => "SAFE Running Instance", 
		DataSource.Robot => "Robot Structural Analysis", 
		_ => "", 
	};

	public bool IsFem3dSource
	{
		get
		{
			return Wv6md9SpB6W == DataSource.Fem3D;
		}
		set
		{
			if (value)
			{
				SelectedSource = DataSource.Fem3D;
			}
			OnPropertyChanged("IsFem3dSource");
		}
	}

	public bool IsRevitSource
	{
		get
		{
			return Wv6md9SpB6W == DataSource.Revit;
		}
		set
		{
			if (value)
			{
				SelectedSource = DataSource.Revit;
			}
			OnPropertyChanged("IsRevitSource");
		}
	}

	public bool IsEtabsSource
	{
		get
		{
			return Wv6md9SpB6W == DataSource.Etabs;
		}
		set
		{
			if (value)
			{
				SelectedSource = DataSource.Etabs;
			}
			OnPropertyChanged("IsEtabsSource");
		}
	}

	public bool IsSafeSource
	{
		get
		{
			return Wv6md9SpB6W == DataSource.Safe;
		}
		set
		{
			if (value)
			{
				SelectedSource = DataSource.Safe;
			}
			OnPropertyChanged("IsSafeSource");
		}
	}

	public bool IsRobotSource
	{
		get
		{
			return Wv6md9SpB6W == DataSource.Robot;
		}
		set
		{
			if (value)
			{
				SelectedSource = DataSource.Robot;
			}
			OnPropertyChanged("IsRobotSource");
		}
	}

	public bool IsCsiSource
	{
		get
		{
			if (Wv6md9SpB6W == DataSource.Etabs)
			{
				return true;
			}
			return Wv6md9SpB6W == DataSource.Safe;
		}
	}

	public ObservableCollection<LoadCaseMapping> LoadCaseMappings
	{
		[CompilerGenerated]
		get
		{
			return wnKmdxUKomY;
		}
	}

	public bool HasUnmappedCases => LoadCaseMappings.Any((LoadCaseMapping m) => m.IsUnmapped);

	public int UnmappedCount => Enumerable.Count(LoadCaseMappings, (LoadCaseMapping m) => m.IsUnmapped);

	public string UnmappedWarningText => $"⚠  {UnmappedCount} load case chưa được phân loại (sẽ bị bỏ qua khi tạo tổ hợp)";

	public ObservableCollection<LoadCombinationPreviewRow> PreviewCombinations
	{
		[CompilerGenerated]
		get
		{
			return RsymdmXmZaJ;
		}
	}

	public ObservableCollection<string> CaseColumnNames
	{
		[CompilerGenerated]
		get
		{
			return TwYmdjKDUk6;
		}
	}

	public ICollectionView FilteredPreviewCombinations
	{
		[CompilerGenerated]
		get
		{
			return fbQmdNxvlut;
		}
	}

	public string CurrentFilter
	{
		get
		{
			return IiomdcnJeiV;
		}
		set
		{
			IiomdcnJeiV = value;
			OnPropertyChanged("CurrentFilter");
			ICollectionView filteredPreviewCombinations = FilteredPreviewCombinations;
			if (filteredPreviewCombinations != null)
			{
				filteredPreviewCombinations.Refresh();
			}
		}
	}

	public int PreviewUlsCount => Enumerable.Count(PreviewCombinations, (LoadCombinationPreviewRow c) => c.State == LoadCombinationState.Ultimate);

	public int PreviewSlsCount => Enumerable.Count(PreviewCombinations, (LoadCombinationPreviewRow c) => c.State == LoadCombinationState.Serviceability);

	public string PreviewStatsBadgeText => $"{PreviewComboCount} combos";

	public string PreviewStatsDetailText => $"Tổng số: {PreviewComboCount} tổ hợp ({PreviewUlsCount} ULS, {PreviewSlsCount} SLS)";

	public int PreviewComboCount
	{
		get
		{
			return Omamd3JAhTs;
		}
		private set
		{
			Omamd3JAhTs = value;
			OnPropertyChanged("PreviewComboCount");
			OnPropertyChanged("PreviewStatusText");
			OnPropertyChanged("PreviewStatsBadgeText");
			OnPropertyChanged("PreviewStatsDetailText");
		}
	}

	public string PreviewStatusText
	{
		get
		{
			if (Omamd3JAhTs != 0)
			{
				return $"Sẽ tạo  {Omamd3JAhTs}  tổ hợp tải trọng";
			}
			return "Chưa có tổ hợp nào được chọn";
		}
	}

	public LoadCombinationRelayCommand GenerateCommand
	{
		[CompilerGenerated]
		get
		{
			return eITmdZxkEyD;
		}
	}

	public LoadCombinationRelayCommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return CatmdPpkYLt;
		}
	}

	public LoadCombinationRelayCommand DeleteOldCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return hc0mdRsdfZb;
		}
	}

	public LoadCombinationRelayCommand CreateEnvelopeCommand
	{
		[CompilerGenerated]
		get
		{
			return fw5mdJG2ZV3;
		}
	}

	public LoadCombinationRelayCommand ShowDatabaseCommand
	{
		[CompilerGenerated]
		get
		{
			return miKmdDCd8mQ;
		}
	}

	public LoadCombinationRelayCommand ReloadSourceCommand
	{
		[CompilerGenerated]
		get
		{
			return h3Zmdb0USKH;
		}
	}

	public LoadCombinationRelayCommand AddNewCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return wXcmdvDf1gx;
		}
	}

	public LoadCombinationRelayCommand RemoveCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return RE2mdBXdOwC;
		}
	}

	public LoadCombinationRelayCommand CreateEtabsLoadPatternsCommand
	{
		[CompilerGenerated]
		get
		{
			return f7XmdGRfCwa;
		}
	}

	public LoadCombinationRelayCommand DeleteEtabsLoadPatternsCommand
	{
		[CompilerGenerated]
		get
		{
			return cABmdhtsOGh;
		}
	}

	public LoadCombinationRelayCommand CreateRevitLoadCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return yj4mdwFL06E;
		}
	}

	public LoadCombinationRelayCommand DeleteRevitLoadCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return pohmdQl6Sr6;
		}
	}

	public LoadCombinationRelayCommand SetFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return BWKmd6tpkip;
		}
	}

	public string FirstColumnHeader
	{
		get
		{
			if (SelectedSource != DataSource.Etabs)
			{
				if (SelectedSource != DataSource.Safe)
				{
					if (SelectedSource != DataSource.Robot)
					{
						return "Load Case (Revit)";
					}
					return "Load Case (Robot)";
				}
				return "Load Pattern (SAFE)";
			}
			return "Load Pattern (ETABS)";
		}
	}

	public event Action ColumnsNeedRebuild
	{
		[CompilerGenerated]
		add
		{
			Action action = Wl8mdT49dqo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Wl8mdT49dqo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Wl8mdT49dqo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Wl8mdT49dqo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void zWumYvhhxbC()
	{
		OnPropertyChanged("HasUnmappedCases");
		OnPropertyChanged("UnmappedCount");
		OnPropertyChanged("UnmappedWarningText");
	}

	private bool exOmYBZBoaU(object object_2)
	{
		if (object_2 is LoadCombinationPreviewRow loadCombinationPreviewRow2)
		{
			if (CurrentFilter == "ULS")
			{
				return loadCombinationPreviewRow2.State == LoadCombinationState.Ultimate;
			}
			if (CurrentFilter == "SLS")
			{
				return loadCombinationPreviewRow2.State == LoadCombinationState.Serviceability;
			}
			return true;
		}
		return false;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	public LoadCombinationsViewModel(Document document_1, LoadCombinationsWindow loadCombinationsWindow_0, HTAnalysisViewModel hTAnalysisViewModel_1 = null)
	{
		JBrmdnJ39GM = document_1;
		BwkmdsZRLS6 = loadCombinationsWindow_0;
		U9pmdHhYtpg = hTAnalysisViewModel_1;
		BhXmdUIiCj2 = hTAnalysisViewModel_1?.Engine;
		fbQmdNxvlut = CollectionViewSource.GetDefaultView(PreviewCombinations);
		FilteredPreviewCombinations.Filter = exOmYBZBoaU;
		eITmdZxkEyD = new LoadCombinationRelayCommand(PEgmYfcemhE);
		CatmdPpkYLt = new LoadCombinationRelayCommand((object object_2) =>
		{
			((Window)BwkmdsZRLS6).Close();
		});
		hc0mdRsdfZb = new LoadCombinationRelayCommand(T2umY5bx1OC);
		fw5mdJG2ZV3 = new LoadCombinationRelayCommand(eYLmYuNDMwO);
		miKmdDCd8mQ = new LoadCombinationRelayCommand(xsBmYEix2Qg);
		h3Zmdb0USKH = new LoadCombinationRelayCommand((object object_2) =>
		{
			oFAmYQqdEGj();
		});
		wXcmdvDf1gx = new LoadCombinationRelayCommand(fNVmY4fcF0Z);
		RE2mdBXdOwC = new LoadCombinationRelayCommand(IEgmYokDnUq);
		f7XmdGRfCwa = new LoadCombinationRelayCommand(XbtmY1SLTsr);
		cABmdhtsOGh = new LoadCombinationRelayCommand(iHGmY7c1WF0);
		yj4mdwFL06E = new LoadCombinationRelayCommand(tVpmYa5YQHo);
		pohmdQl6Sr6 = new LoadCombinationRelayCommand(KMJmYKRKTGA);
		BWKmd6tpkip = new LoadCombinationRelayCommand((object object_2) =>
		{
			object obj;
			if (object_2 != null)
			{
				obj = object_2.ToString();
				if (obj != null)
				{
					goto IL_0019;
				}
			}
			else
			{
				obj = null;
			}
			obj = "ALL";
			goto IL_0019;
			IL_0019:
			CurrentFilter = (string)obj;
		});
		if (U9pmdHhYtpg != null || BhXmdUIiCj2 != null)
		{
			Wv6md9SpB6W = DataSource.Fem3D;
		}
		SelectedStandard = AvailableStandards.FirstOrDefault();
	}

	private void VdkmYGsKYCI()
	{
		if (tXbmdCGT0HC == null)
		{
			return;
		}
		AvailableCategories.Clear();
		foreach (LoadCategoryDefinition category in tXbmdCGT0HC.Categories)
		{
			AvailableCategories.Add(category);
		}
		ConsequenceClasses.Clear();
		foreach (ConsequenceClass consequenceClass in tXbmdCGT0HC.ConsequenceClasses)
		{
			ConsequenceClasses.Add(consequenceClass);
		}
		M24mdlbNS0Z = ((ConsequenceClasses.Count > 1) ? ConsequenceClasses[1] : ConsequenceClasses.FirstOrDefault());
		OnPropertyChanged("SelectedConsequenceClass");
		OnPropertyChanged("ConsequenceClassDescription");
		psJmYhW1r6k();
		oFAmYQqdEGj();
	}

	private void psJmYhW1r6k()
	{
		foreach (ComboGroupItem comboGroupItem in ComboGroupItems)
		{
			comboGroupItem.PropertyChanged -= XhfmYwYKjUp;
		}
		ComboGroupItems.Clear();
		foreach (ComboGroupDefinition comboGroup in tXbmdCGT0HC.ComboGroups)
		{
			ComboGroupItem comboGroupItem = new ComboGroupItem
			{
				Key = comboGroup.Key,
				DisplayName = comboGroup.DisplayName,
				Description = comboGroup.Description,
				IsEnabled = comboGroup.EnabledByDefault
			};
			comboGroupItem.PropertyChanged += XhfmYwYKjUp;
			ComboGroupItems.Add(comboGroupItem);
		}
	}

	private void XhfmYwYKjUp(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsEnabled")
		{
			QEmmY0Egqgi();
		}
	}

	private void oFAmYQqdEGj()
	{
		foreach (LoadCaseMapping loadCaseMapping in LoadCaseMappings)
		{
			loadCaseMapping.PropertyChanged -= RMlmYXh3dYq;
		}
		LoadCaseMappings.Clear();
		if (tXbmdCGT0HC == null)
		{
			return;
		}
		LoadCategoryDefinition xHWT6Kmp5vknTiaAVPnT_ = tXbmdCGT0HC.Categories[0];
		object obj;
		if (SelectedSource == DataSource.Revit)
		{
			List<LoadCase> list = new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
			if (list.Count == 0 && MessageBox.Show("Không tìm thấy Load Case nào trong Revit.\n\nBạn có muốn sử dụng bộ mẫu Load Case tiêu chuẩn không?", "Revit", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				ygmmYrOaoJW(xHWT6Kmp5vknTiaAVPnT_);
			}
			foreach (LoadCase item in list)
			{
				string string_ = "Unknown";
				if (JBrmdnJ39GM.GetElement(item.NatureId) is LoadNature loadNature)
				{
					string_ = loadNature.Name;
				}
				B5kmY6knOHu(item.Name, string_, xHWT6Kmp5vknTiaAVPnT_);
			}
		}
		else if (SelectedSource != DataSource.Etabs)
		{
			if (SelectedSource != DataSource.Safe)
			{
				if (SelectedSource != DataSource.Robot)
				{
					if (SelectedSource == DataSource.Fem3D)
					{
						HtFemEngine bhXmdUIiCj = BhXmdUIiCj2;
						if (bhXmdUIiCj != null)
						{
							obj = bhXmdUIiCj.RevitLoadCases;
							if (obj != null)
							{
								goto IL_00b1;
							}
						}
						else
						{
							obj = null;
						}
						obj = new List<HtRevitLoadCase>();
						goto IL_00b1;
					}
				}
				else
				{
					List<(string, string)> list2 = AwSmYYPrXg9();
					if (list2.Count == 0 && MessageBox.Show("Không tìm thấy Load Cases trong Robot (hoặc chưa mở Robot Structural Analysis).\n\nBạn có muốn sử dụng bộ mẫu Load Case tiêu chuẩn không?", "Robot", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
					{
						ygmmYrOaoJW(xHWT6Kmp5vknTiaAVPnT_);
					}
					foreach (var item2 in list2)
					{
						B5kmY6knOHu(item2.Item1, item2.Item2, xHWT6Kmp5vknTiaAVPnT_);
					}
				}
			}
			else
			{
				List<string> list3 = NW7mYAQV6rW();
				if (list3.Count == 0 && MessageBox.Show("Không tìm thấy Load Patterns trong SAFE.\nVui lòng đảm bảo SAFE đang mở và có mô hình.\n\nBạn có muốn sử dụng bộ mẫu Load Case tiêu chuẩn không?", "SAFE", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					ygmmYrOaoJW(xHWT6Kmp5vknTiaAVPnT_);
				}
				foreach (string item3 in list3)
				{
					B5kmY6knOHu(item3, "SAFE Pattern", xHWT6Kmp5vknTiaAVPnT_);
				}
			}
		}
		else
		{
			List<string> list4 = zg4mYkIGt4O();
			if (list4.Count == 0 && MessageBox.Show("Không tìm thấy Load Patterns trong ETABS.\nVui lòng đảm bảo ETABS đang mở và có mô hình.\n\nBạn có muốn sử dụng bộ mẫu Load Case tiêu chuẩn không?", "ETABS", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				ygmmYrOaoJW(xHWT6Kmp5vknTiaAVPnT_);
			}
			foreach (string item4 in list4)
			{
				B5kmY6knOHu(item4, "ETABS Pattern", xHWT6Kmp5vknTiaAVPnT_);
			}
		}
		goto IL_0359;
		IL_0359:
		zWumYvhhxbC();
		QEmmY0Egqgi();
		return;
		IL_00b1:
		if (((List<HtRevitLoadCase>)obj).Count == 0 && MessageBox.Show("Không tìm thấy Load Cases trong mô hình FEM 3D.\n\nBạn có muốn sử dụng bộ mẫu Load Case tiêu chuẩn không?", "FEM 3D", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ygmmYrOaoJW(xHWT6Kmp5vknTiaAVPnT_);
		}
		foreach (HtRevitLoadCase item5 in (List<HtRevitLoadCase>)obj)
		{
			B5kmY6knOHu(item5.Name, item5.Nature, xHWT6Kmp5vknTiaAVPnT_);
		}
		goto IL_0359;
	}

	private void B5kmY6knOHu(string string_0, string string_1, LoadCategoryDefinition loadCategoryDefinition_0)
	{
		string gY8vA0TiaQF = tXbmdCGT0HC.TvThhuZ2Us5(string_0, string_1);
		LoadCategoryDefinition categoryDef = tXbmdCGT0HC.Categories.FirstOrDefault((LoadCategoryDefinition c) => c.Key == gY8vA0TiaQF) ?? loadCategoryDefinition_0;
		LoadCaseMapping loadCaseMapping = new LoadCaseMapping
		{
			Name = string_0,
			Nature = string_1,
			CategoryDef = categoryDef
		};
		loadCaseMapping.PropertyChanged += RMlmYXh3dYq;
		LoadCaseMappings.Add(loadCaseMapping);
	}

	private void ygmmYrOaoJW(LoadCategoryDefinition loadCategoryDefinition_0)
	{
		(string, string)[] array = new (string, string)[10]
		{
			("SW", "Dead"),
			("TTG", "Dead"),
			("TTS", "Dead"),
			("HT", "Live"),
			("HT_CD", "Live"),
			("W_X", "Wind"),
			("W_Y", "Wind"),
			("W_XX", "Wind"),
			("W_YY", "Wind"),
			("EQ_X", "Seismic")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			B5kmY6knOHu(tuple.Item1, tuple.Item2, loadCategoryDefinition_0);
		}
	}

	private void RMlmYXh3dYq(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CategoryDef" || e.PropertyName == "IsUnmapped")
		{
			zWumYvhhxbC();
			QEmmY0Egqgi();
		}
	}

	private void QEmmY0Egqgi()
	{
		if (tXbmdCGT0HC != null && M24mdlbNS0Z != null)
		{
			try
			{
				ComboGroupSelection options = SCemY2Bbtbo();
				List<LoadCombinationDefinition> list = tXbmdCGT0HC.Generate(LoadCaseMappings, M24mdlbNS0Z.Key, options).ToList();
				PreviewCombinations.Clear();
				foreach (LoadCombinationDefinition item in list)
				{
					PreviewCombinations.Add(new LoadCombinationPreviewRow(item));
				}
				PreviewComboCount = PreviewCombinations.Count;
				OnPropertyChanged("PreviewUlsCount");
				OnPropertyChanged("PreviewSlsCount");
				CaseColumnNames.Clear();
				foreach (string item2 in (from m in LoadCaseMappings
					where !m.IsUnmapped
					select m.Name).Distinct().ToList())
				{
					CaseColumnNames.Add(item2);
				}
				ICollectionView filteredPreviewCombinations = FilteredPreviewCombinations;
				if (filteredPreviewCombinations != null)
				{
					filteredPreviewCombinations.Refresh();
				}
				Wl8mdT49dqo?.Invoke();
				return;
			}
			catch
			{
				PreviewCombinations.Clear();
				CaseColumnNames.Clear();
				PreviewComboCount = 0;
				OnPropertyChanged("PreviewUlsCount");
				OnPropertyChanged("PreviewSlsCount");
				Wl8mdT49dqo?.Invoke();
				return;
			}
		}
		PreviewCombinations.Clear();
		CaseColumnNames.Clear();
		PreviewComboCount = 0;
		OnPropertyChanged("PreviewUlsCount");
		OnPropertyChanged("PreviewSlsCount");
		Wl8mdT49dqo?.Invoke();
	}

	private ComboGroupSelection SCemY2Bbtbo()
	{
		ComboGroupSelection comboGroupSelection = new ComboGroupSelection();
		foreach (ComboGroupItem item in ComboGroupItems.Where((ComboGroupItem x) => x.IsEnabled))
		{
			comboGroupSelection.EnabledGroups.Add(item.Key);
		}
		return comboGroupSelection;
	}

	private void PEgmYfcemhE(object object_2)
	{
		if (tXbmdCGT0HC == null)
		{
			return;
		}
		try
		{
			List<LoadCombinationDefinition> list = PreviewCombinations.Select((LoadCombinationPreviewRow p) => p.e59mdgtURqR()).ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Không có tổ hợp nào được tạo.\nKiểm tra lại phân loại load case và nhóm tổ hợp được chọn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (SelectedSource != DataSource.Revit)
			{
				if (SelectedSource == DataSource.Etabs)
				{
					B4AmYSZUI9L(list);
				}
				else if (SelectedSource != DataSource.Safe)
				{
					if (SelectedSource != DataSource.Robot)
					{
						if (SelectedSource == DataSource.Fem3D)
						{
							CP6mYIfRQWs(list);
						}
					}
					else
					{
						c9imY8hKwPh(list);
					}
				}
				else
				{
					M1nmYWVqmxF(list);
				}
			}
			else
			{
				Q0AmYyAXcNQ(list);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi sinh tổ hợp:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void CP6mYIfRQWs(List<LoadCombinationDefinition> list_0)
	{
		if (BhXmdUIiCj2 != null || U9pmdHhYtpg != null)
		{
			List<HtRevitLoadCombination> list = new List<HtRevitLoadCombination>();
			int num = 1;
			foreach (LoadCombinationDefinition item in list_0)
			{
				if (item.Components.Count == 0)
				{
					continue;
				}
				HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = num++,
					Name = item.Name,
					Type = ((item.Type != LoadCombinationType.Envelope) ? "Combination" : "Envelope")
				};
				foreach (LoadCombinationComponent component in item.Components)
				{
					if (!htRevitLoadCombination.Components.ContainsKey(component.LoadCaseName))
					{
						htRevitLoadCombination.Components[component.LoadCaseName] = component.Factor;
					}
					else
					{
						htRevitLoadCombination.Components[component.LoadCaseName] += component.Factor;
					}
				}
				list.Add(htRevitLoadCombination);
			}
			bool flag = list.Any((HtRevitLoadCombination c) => c.Name.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase));
			bool flag2 = list.Any((HtRevitLoadCombination c) => c.Name.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase));
			List<HtRevitLoadCombination> list2 = list.Where((HtRevitLoadCombination c) => (c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("ULS", StringComparison.OrdinalIgnoreCase)) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			List<HtRevitLoadCombination> list3 = list.Where((HtRevitLoadCombination c) => (c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("SLS", StringComparison.OrdinalIgnoreCase)) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			if (!flag && list2.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_ULS",
					Type = "Envelope"
				};
				foreach (HtRevitLoadCombination item2 in list2)
				{
					htRevitLoadCombination2.Components[item2.Name] = 1.0;
				}
				list.Add(htRevitLoadCombination2);
			}
			if (!flag2 && list3.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination3 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_SLS",
					Type = "Envelope"
				};
				foreach (HtRevitLoadCombination item3 in list3)
				{
					htRevitLoadCombination3.Components[item3.Name] = 1.0;
				}
				list.Add(htRevitLoadCombination3);
			}
			if (BhXmdUIiCj2 != null)
			{
				BhXmdUIiCj2.RevitCombinations.Clear();
				BhXmdUIiCj2.RevitCombinations.AddRange(list);
				if (BhXmdUIiCj2.FemModel != null)
				{
					BhXmdUIiCj2.FemModel.Combinations.Clear();
					foreach (HtRevitLoadCombination item4 in list)
					{
						BhXmdUIiCj2.FemModel.Combinations[item4.Name] = item4;
					}
				}
			}
			if (U9pmdHhYtpg != null)
			{
				U9pmdHhYtpg.DisplayLoadCombos.Clear();
				foreach (HtRevitLoadCombination item5 in list)
				{
					U9pmdHhYtpg.DisplayLoadCombos.Add(item5);
				}
				U9pmdHhYtpg.CaseType = "combo";
				U9pmdHhYtpg.mlVhwXq74Hw();
				if (U9pmdHhYtpg.AvailableCaseItems.Count > 0)
				{
					string activeCase = U9pmdHhYtpg.AvailableCaseItems.FirstOrDefault((string x) => x == "UCOMBO2") ?? U9pmdHhYtpg.AvailableCaseItems.FirstOrDefault((string x) => x == "UCOMBO1") ?? U9pmdHhYtpg.AvailableCaseItems[0];
					U9pmdHhYtpg.ActiveCase = activeCase;
				}
				U9pmdHhYtpg.nOsNYrFtduZ();
				U9pmdHhYtpg.StatusMessage = $"Da tao {list.Count} to hop tu Tool To Hop vao FEM 3D thanh cong.";
				U9pmdHhYtpg.zfYNFI1M0Ok();
			}
			MessageBox.Show($"Da tao thanh cong {list.Count} to hop tai trong vao bo giai FEM 3D.", "Hoan thanh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			((Window)BwkmdsZRLS6)?.Close();
		}
		else
		{
			MessageBox.Show("Khong tim thay bo giai FEM 3D de ghi to hop.", "Loi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Q0AmYyAXcNQ(List<LoadCombinationDefinition> list_0)
	{
		using TransactionGroup transactionGroup = new TransactionGroup(JBrmdnJ39GM, "Tạo tổ hợp " + tXbmdCGT0HC.Code);
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(JBrmdnJ39GM, "Xóa tổ hợp cũ"))
		{
			transaction.Start();
			string[] OsBvAfDpnSP = new string[10] { "UCOMBO", "SCOMBO", "ENV", "TTTX", "ULS", "SLS", "ACC", "LRFD", "ASD", "EQ_COMBO" };
			(from LoadCombination c in new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCombination))
				where c.Name != null && OsBvAfDpnSP.Any((string p) => c.Name.ToUpperInvariant().StartsWith(p))
				select c).ToList().ForEach((LoadCombination loadCombination_0) =>
			{
				try
				{
					JBrmdnJ39GM.Delete(loadCombination_0.Id);
				}
				catch
				{
				}
			});
			transaction.Commit();
		}
		using (Transaction transaction2 = new Transaction(JBrmdnJ39GM, "Tạo tổ hợp mới"))
		{
			transaction2.Start();
			HashSet<string> hashSet = new HashSet<string>(from x in new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList()
				select x.Name into name
				where !string.IsNullOrEmpty(name)
				select name, StringComparer.OrdinalIgnoreCase);
			foreach (LoadCaseMapping loadCaseMapping in LoadCaseMappings)
			{
				if (!string.IsNullOrWhiteSpace(loadCaseMapping.Name) && !hashSet.Contains(loadCaseMapping.Name) && UApmYgS6tfo(loadCaseMapping.Name, loadCaseMapping.Nature))
				{
					hashSet.Add(loadCaseMapping.Name);
				}
			}
			List<LoadCase> KJBvASbS7fW = new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
			int num = 0;
			foreach (LoadCombinationDefinition item in list_0)
			{
				if (item.Components.Count == 0)
				{
					continue;
				}
				List<LoadComponent> list = (from c in item.Components
					select new
					{
						Case = KJBvASbS7fW.FirstOrDefault((LoadCase x) => x.Name == c.LoadCaseName),
						Factor = c.Factor
					} into x
					where x.Case != null
					select new LoadComponent(x.Case.Id, x.Factor)).ToList();
				if (list.Count != 0)
				{
					LoadCombination.Create(JBrmdnJ39GM, item.Name, item.Type, item.State).SetComponents(list);
					num++;
				}
			}
			transaction2.Commit();
			MessageBox.Show($"Đã tạo thành công {num} tổ hợp tải trọng theo {tXbmdCGT0HC.DisplayName} trên Revit.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			((Window)BwkmdsZRLS6).Close();
		}
		transactionGroup.Assimilate();
	}

	private void B4AmYSZUI9L(List<LoadCombinationDefinition> list_0)
	{
		cOAPI cOAPI2 = GetActiveComObject("CSI.ETABS.API.ETABSObject") as cOAPI;
		if (cOAPI2?.SapModel != null)
		{
			int NumberNames = 0;
			string[] MyName = null;
			cOAPI2.SapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] source = new string[10] { "UCOMBO", "SCOMBO", "ENV", "TTTX", "ULS", "SLS", "ACC", "LRFD", "ASD", "EQ_COMBO" };
				string[] array = MyName;
				foreach (string n in array)
				{
					if (source.Any((string p) => n.ToUpperInvariant().StartsWith(p)))
					{
						cOAPI2.SapModel.RespCombo.Delete(n);
					}
				}
			}
			int num = 0;
			foreach (LoadCombinationDefinition item in list_0)
			{
				if (item.Components.Count == 0)
				{
					continue;
				}
				int comboType = ((item.Type == LoadCombinationType.Envelope) ? 1 : 0);
				cOAPI2.SapModel.RespCombo.Add(item.Name, comboType);
				foreach (LoadCombinationComponent component in item.Components)
				{
					eCNameType CNameType = eCNameType.LoadCase;
					cOAPI2.SapModel.RespCombo.SetCaseList(item.Name, ref CNameType, component.LoadCaseName, component.Factor);
				}
				num++;
			}
			MessageBox.Show($"Đã tạo thành công {num} tổ hợp tải trọng theo {tXbmdCGT0HC.DisplayName} trên ETABS.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			((Window)BwkmdsZRLS6).Close();
			return;
		}
		throw new Exception("Không thể kết nối ETABS. Vui lòng mở ETABS và load model.");
	}

	private void M1nmYWVqmxF(List<LoadCombinationDefinition> list_0)
	{
		cOAPI cOAPI2 = GetActiveComObject("CSI.SAFE.API.ETABSObject") as cOAPI;
		if (cOAPI2?.SapModel != null)
		{
			int NumberNames = 0;
			string[] MyName = null;
			cOAPI2.SapModel.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] source = new string[10] { "UCOMBO", "SCOMBO", "ENV", "TTTX", "ULS", "SLS", "ACC", "LRFD", "ASD", "EQ_COMBO" };
				string[] array = MyName;
				foreach (string n in array)
				{
					if (source.Any((string p) => n.ToUpperInvariant().StartsWith(p)))
					{
						cOAPI2.SapModel.RespCombo.Delete(n);
					}
				}
			}
			int num = 0;
			foreach (LoadCombinationDefinition item in list_0)
			{
				if (item.Components.Count == 0)
				{
					continue;
				}
				int comboType = ((item.Type == LoadCombinationType.Envelope) ? 1 : 0);
				cOAPI2.SapModel.RespCombo.Add(item.Name, comboType);
				foreach (LoadCombinationComponent component in item.Components)
				{
					eCNameType CNameType = eCNameType.LoadCase;
					cOAPI2.SapModel.RespCombo.SetCaseList(item.Name, ref CNameType, component.LoadCaseName, component.Factor);
				}
				num++;
			}
			MessageBox.Show($"Đã tạo thành công {num} tổ hợp tải trọng theo {tXbmdCGT0HC.DisplayName} trên SAFE.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			((Window)BwkmdsZRLS6).Close();
			return;
		}
		throw new Exception("Không thể kết nối SAFE. Vui lòng mở SAFE và load model.");
	}

	private void c9imY8hKwPh(List<LoadCombinationDefinition> list_0)
	{
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (!(typeFromProgID == null))
			{
				object object_ = Activator.CreateInstance(typeFromProgID);
				object object_2 = A6GmYFdpJv1(object_, "Project");
				object object_3 = A6GmYFdpJv1(object_2, "Structure");
				object object_4 = A6GmYFdpJv1(object_3, "Cases");
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				object object_5 = A6GmYFdpJv1(object_4, "GetAll");
				int num = Convert.ToInt32(A6GmYFdpJv1(object_5, "Count"));
				for (int i = 1; i <= num; i++)
				{
					object obj = A6GmYFdpJv1(object_5, "Get", i);
					if (obj != null)
					{
						string key = (string)A6GmYFdpJv1(obj, "Name");
						int value = Convert.ToInt32(A6GmYFdpJv1(obj, "Number"));
						dictionary[key] = value;
					}
				}
				string[] source = new string[10] { "UCOMBO", "SCOMBO", "ENV", "TTTX", "ULS", "SLS", "ACC", "LRFD", "ASD", "EQ_COMBO" };
				for (int num2 = num; num2 >= 1; num2--)
				{
					object obj2 = A6GmYFdpJv1(object_5, "Get", num2);
					if (obj2 != null)
					{
						string n = (string)A6GmYFdpJv1(obj2, "Name");
						if (source.Any((string p) => n.ToUpperInvariant().StartsWith(p)))
						{
							int num3 = Convert.ToInt32(A6GmYFdpJv1(obj2, "Number"));
							A6GmYFdpJv1(object_4, "Delete", num3);
						}
					}
				}
				int num4 = 0;
				foreach (LoadCombinationDefinition item in list_0)
				{
					if (item.Components.Count == 0)
					{
						continue;
					}
					int num5 = Convert.ToInt32(A6GmYFdpJv1(object_4, "FreeNumber"));
					int num6 = ((item.State != LoadCombinationState.Ultimate) ? 1 : 0);
					object object_6 = A6GmYFdpJv1(object_4, "CreateCombination", num5, item.Name, num6, 4, 0);
					object object_7 = A6GmYFdpJv1(object_6, "CaseFactors");
					foreach (LoadCombinationComponent component in item.Components)
					{
						if (dictionary.TryGetValue(component.LoadCaseName, out var value2))
						{
							A6GmYFdpJv1(object_7, "New", value2, component.Factor);
						}
					}
					num4++;
				}
				MessageBox.Show($"Đã tạo thành công {num4} tổ hợp tải trọng trên Robot.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				((Window)BwkmdsZRLS6).Close();
				return;
			}
			throw new Exception("Không tìm thấy Robot Structural Analysis trên máy.");
		}
		catch (Exception ex)
		{
			throw new Exception("Lỗi kết nối RobotOM: " + ex.Message);
		}
	}

	private void T2umY5bx1OC(object object_2)
	{
		try
		{
			DeleteCombosWindow deleteCombosWindow2 = new DeleteCombosWindow(JBrmdnJ39GM, SelectedSource);
			deleteCombosWindow2.Owner = (Window)BwkmdsZRLS6;
			deleteCombosWindow2.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void eYLmYuNDMwO(object object_2)
	{
		if (SelectedSource != DataSource.Robot)
		{
			try
			{
				CreateEnvelopeWindow createEnvelopeWindow2 = new CreateEnvelopeWindow(JBrmdnJ39GM, SelectedSource, U9pmdHhYtpg);
				createEnvelopeWindow2.Owner = (Window)BwkmdsZRLS6;
				createEnvelopeWindow2.ShowDialog();
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Robot Structural Analysis đã tự động quản lý Tổ hợp bao (Envelope) trong các tính toán hoặc sử dụng Auto Combinations. Tool không cần tạo thủ công.", "Robot Envelope", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void XbtmY1SLTsr(object object_2)
	{
		try
		{
			string progId = ((SelectedSource != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject");
			string value = ((SelectedSource != DataSource.Safe) ? "ETABS" : "SAFE");
			cOAPI cOAPI2 = GetActiveComObject(progId) as cOAPI;
			if (cOAPI2?.SapModel != null)
			{
				int num = 0;
				foreach (LoadCaseMapping loadCaseMapping in LoadCaseMappings)
				{
					eLoadPatternType myType = eLoadPatternType.Other;
					string nature = loadCaseMapping.Nature;
					object obj;
					if (nature != null)
					{
						obj = nature.ToLowerInvariant();
						if (obj != null)
						{
							goto IL_0083;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0083;
					IL_0083:
					string text = (string)obj;
					if (text.Contains("dead") || text.Contains("sw") || text.Contains("ttg") || text.Contains("tts"))
					{
						myType = eLoadPatternType.Dead;
					}
					else if (text.Contains("live") || text.Contains("ht"))
					{
						myType = eLoadPatternType.Live;
					}
					else if (text.Contains("wind") || text.Contains("gio"))
					{
						myType = eLoadPatternType.Wind;
					}
					else if (text.Contains("seismic") || text.Contains("eq") || text.Contains("dong dat"))
					{
						myType = eLoadPatternType.Quake;
					}
					if (cOAPI2.SapModel.LoadPatterns.Add(loadCaseMapping.Name, myType) == 0)
					{
						num++;
					}
				}
				if (num <= 0)
				{
					MessageBox.Show("Không có Load Pattern nào được tạo thêm. (Có thể đã tồn tại)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				MessageBox.Show($"Đã tạo thành công {num} Load Patterns vào {value}.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				oFAmYQqdEGj();
			}
			else
			{
				MessageBox.Show($"Không thể kết nối {value}. Vui lòng mở {value} và load model.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex)
		{
			string text2 = ((SelectedSource != DataSource.Safe) ? "ETABS" : "SAFE");
			MessageBox.Show("Lỗi tạo Load Patterns " + text2 + ":\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void iHGmY7c1WF0(object object_2)
	{
		IList obj = object_2 as IList;
		List<LoadCaseMapping> list = ((obj == null) ? null : obj.Cast<LoadCaseMapping>().ToList());
		if (list != null && list.Count != 0)
		{
			string text = ((SelectedSource != DataSource.Safe) ? "ETABS" : "SAFE");
			if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {list.Count} Load Patterns đã chọn khỏi {text} không?", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				cOAPI cOAPI2 = GetActiveComObject((SelectedSource != DataSource.Safe) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject") as cOAPI;
				if (cOAPI2?.SapModel == null)
				{
					MessageBox.Show($"Không thể kết nối {text}. Vui lòng mở {text} và load model.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
				List<string> tfbvAOXkllG = ((SelectedSource != DataSource.Safe) ? zg4mYkIGt4O() : NW7mYAQV6rW());
				List<LoadCaseMapping> list2 = list.Where((LoadCaseMapping x) => tfbvAOXkllG.Contains(x.Name, StringComparer.OrdinalIgnoreCase)).ToList();
				int num = list.Count - list2.Count;
				if (list2.Count != 0)
				{
					if (num > 0 && MessageBox.Show($"Trong {list.Count} items bạn chọn, có {num} items CHƯA TỒN TẠI trong {text} nên sẽ bị bỏ qua.\n\nBạn có muốn tiếp tục xóa {list2.Count} Load Patterns hợp lệ khỏi {text} không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
					{
						return;
					}
					if (cOAPI2.SapModel.GetModelIsLocked())
					{
						if (MessageBox.Show("Mô hình " + text + " đang bị khóa (đã chạy phân tích). Bạn có muốn tự động Unlock mô hình để thực hiện xóa Load Patterns không?\n\nLưu ý: Thao tác này sẽ xóa toàn bộ kết quả phân tích nội lực hiện có.", text + " đang khóa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
						{
							return;
						}
						cOAPI2.SapModel.SetModelIsLocked(Lockit: false);
					}
					int num2 = 0;
					int value = 0;
					foreach (LoadCaseMapping item in list2)
					{
						cOAPI2.SapModel.LoadCases.Delete(item.Name);
						int num3 = cOAPI2.SapModel.LoadPatterns.Delete(item.Name);
						if (num3 == 0)
						{
							num2++;
						}
						else
						{
							value = num3;
						}
					}
					if (num2 > 0)
					{
						MessageBox.Show($"Đã xóa thành công {num2} Load Patterns (và Load Cases tương ứng nếu có) khỏi {text}.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						oFAmYQqdEGj();
					}
					else
					{
						MessageBox.Show($"Không có Load Pattern nào được xóa. (Mã lỗi {text}: {value}).\n\nCác nguyên nhân phổ biến:\n1. {text} bắt buộc phải giữ lại ít nhất 1 Load Pattern cuối cùng trong mô hình.\n2. Load Pattern này đang được sử dụng trong Mass Source, Auto-Seismic hoặc Auto-Wind.\n3. Load Pattern đang được gộp trong tổ hợp tải trọng (Load Combinations). Vui lòng xóa tổ hợp chứa nó trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
				}
				else
				{
					MessageBox.Show("Tất cả các Load Patterns bạn chọn đều CHƯA TỒN TẠI trong " + text + " (chưa được tạo).\n\nKhông có gì để xóa khỏi phần mềm.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xóa Load Patterns " + text + ":\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui lòng chọn (bôi đen) các Load Patterns cần xóa trong bảng.", "Xóa Load Patterns", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private LoadCaseCategory IJnmYOdQZbG(string string_0, string string_1)
	{
		string text = (string_0 ?? "").ToUpperInvariant();
		string text2 = (string_1 ?? "").ToUpperInvariant();
		if (text.Contains("WIND") || text.Contains("GIÓ") || text.Contains("GIO") || text2.StartsWith("W") || text2.Contains("WIND"))
		{
			return LoadCaseCategory.Wind;
		}
		if (text.Contains("SEISMIC") || text.Contains("ĐỘNG ĐẤT") || text.Contains("DONG DAT") || text2.StartsWith("EQ") || text2.Contains("QUAKE"))
		{
			return LoadCaseCategory.Seismic;
		}
		if (text.Contains("LIVE") || text.Contains("HOẠT") || text.Contains("HOAT") || text2.StartsWith("HT") || text2.Contains("LIVE"))
		{
			return LoadCaseCategory.Live;
		}
		if (text.Contains("SNOW") || text.Contains("TUYẾT") || text.Contains("TUYET"))
		{
			return LoadCaseCategory.Snow;
		}
		if (text.Contains("TEMPERATURE") || text.Contains("NHIỆT") || text.Contains("NHIET"))
		{
			return LoadCaseCategory.Temperature;
		}
		if (text.Contains("ACCIDENTAL") || text.Contains("SỰ CỐ") || text.Contains("SU CO") || text2.Contains("ACC"))
		{
			return LoadCaseCategory.Accidental;
		}
		return LoadCaseCategory.Dead;
	}

	private LoadNature p4MmYq9rC5L(string string_0)
	{
		List<LoadNature> source = new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadNature)).Cast<LoadNature>().ToList();
		string n1TvAKYJs4K = "Dead";
		string text = (string_0 ?? "").ToUpperInvariant();
		if (text.Contains("LIVE") || text.Contains("HOẠT") || text.Contains("HOAT"))
		{
			n1TvAKYJs4K = "Live";
		}
		else if (!text.Contains("WIND") && !text.Contains("GIÓ") && !text.Contains("GIO"))
		{
			if (!text.Contains("SEISMIC") && !text.Contains("ĐỘNG ĐẤT") && !text.Contains("DONG DAT") && !text.Contains("QUAKE"))
			{
				if (text.Contains("SNOW") || text.Contains("TUYẾT") || text.Contains("TUYET"))
				{
					n1TvAKYJs4K = "Snow";
				}
				else if (!text.Contains("TEMPERATURE") && !text.Contains("NHIỆT") && !text.Contains("NHIET"))
				{
					if (text.Contains("ACCIDENTAL") || text.Contains("SỰ CỐ") || text.Contains("SU CO"))
					{
						n1TvAKYJs4K = "Accidental";
					}
				}
				else
				{
					n1TvAKYJs4K = "Temperature";
				}
			}
			else
			{
				n1TvAKYJs4K = "Seismic";
			}
		}
		else
		{
			n1TvAKYJs4K = "Wind";
		}
		LoadNature loadNature = source.FirstOrDefault((LoadNature n) => n.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (loadNature != null)
		{
			return loadNature;
		}
		loadNature = source.FirstOrDefault((LoadNature n) => n.Name.Equals(n1TvAKYJs4K, StringComparison.OrdinalIgnoreCase));
		if (loadNature == null)
		{
			try
			{
				return LoadNature.Create(JBrmdnJ39GM, n1TvAKYJs4K);
			}
			catch
			{
				return source.FirstOrDefault();
			}
		}
		return loadNature;
	}

	private bool UApmYgS6tfo(string string_0, string string_1)
	{
		try
		{
			LoadNature loadNature = p4MmYq9rC5L(string_1);
			if (loadNature == null)
			{
				return false;
			}
			LoadCaseCategory loadCaseCategory = IJnmYOdQZbG(string_1, string_0);
			try
			{
				LoadCase.Create(JBrmdnJ39GM, string_0, loadNature.Id, loadCaseCategory);
				return true;
			}
			catch
			{
				LoadCase loadCase = new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().FirstOrDefault((LoadCase c) => c.SubcategoryId != ElementId.InvalidElementId);
				if (loadCase != null)
				{
					LoadCase.Create(JBrmdnJ39GM, string_0, loadNature.Id, loadCase.SubcategoryId);
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void tVpmYa5YQHo(object object_2)
	{
		try
		{
			HashSet<string> hashSet = new HashSet<string>(from x in new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList()
				select x.Name into name
				where !string.IsNullOrEmpty(name)
				select name, StringComparer.OrdinalIgnoreCase);
			int num = 0;
			using (Transaction transaction = new Transaction(JBrmdnJ39GM, "Tao Revit Load Cases"))
			{
				transaction.Start();
				foreach (LoadCaseMapping loadCaseMapping in LoadCaseMappings)
				{
					if (!string.IsNullOrWhiteSpace(loadCaseMapping.Name) && !hashSet.Contains(loadCaseMapping.Name) && UApmYgS6tfo(loadCaseMapping.Name, loadCaseMapping.Nature))
					{
						hashSet.Add(loadCaseMapping.Name);
						num++;
					}
				}
				transaction.Commit();
			}
			if (num > 0)
			{
				MessageBox.Show($"Đã tạo thành công {num} Load Cases vào mô hình Revit.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				oFAmYQqdEGj();
			}
			else
			{
				MessageBox.Show("Tất cả các Load Cases trong danh sách đều đã tồn tại trong Revit.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tạo Load Cases trong Revit:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void KMJmYKRKTGA(object object_2)
	{
		IList obj = object_2 as IList;
		List<LoadCaseMapping> list = ((obj == null) ? null : obj.Cast<LoadCaseMapping>().ToList());
		if (list == null || list.Count == 0)
		{
			MessageBox.Show("Vui lòng chọn (bôi đen) các Load Cases cần xóa trong bảng.", "Xóa Load Cases Revit", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {list.Count} Load Cases đã chọn khỏi Revit không?\n\nLưu ý: Các tải trọng thuộc Load Case này trên mô hình cũng sẽ bị xóa.", "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				Dictionary<string, ElementId> dictionary = (from c in new FilteredElementCollector(JBrmdnJ39GM).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList()
					where !string.IsNullOrEmpty(c.Name)
					select c).GroupBy((LoadCase c) => c.Name, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, LoadCase> g) => g.Key, (IGrouping<string, LoadCase> g) => g.First().Id, StringComparer.OrdinalIgnoreCase);
				int num = 0;
				using (Transaction transaction = new Transaction(JBrmdnJ39GM, "Xoa Revit Load Cases"))
				{
					transaction.Start();
					foreach (LoadCaseMapping item in list)
					{
						if (dictionary.TryGetValue(item.Name, out var value))
						{
							try
							{
								JBrmdnJ39GM.Delete(value);
								num++;
							}
							catch
							{
							}
						}
					}
					transaction.Commit();
				}
				MessageBox.Show($"Đã xóa thành công {num} Load Cases khỏi Revit.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				oFAmYQqdEGj();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xóa Load Cases Revit:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void xsBmYEix2Qg(object object_2)
	{
		if (!(tXbmdCGT0HC?.Code == "TCVN2737:2023"))
		{
			MessageBox.Show("Tài liệu tham khảo cho tiêu chuẩn  " + tXbmdCGT0HC?.DisplayName + "  chưa được tích hợp trong phiên bản này.", "Tra cứu tiêu chuẩn", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		TCVNDataBaseWindow tCVNDataBaseWindow2 = new TCVNDataBaseWindow();
		tCVNDataBaseWindow2.Owner = (Window)BwkmdsZRLS6;
		tCVNDataBaseWindow2.ShowDialog();
	}

	private void fNVmY4fcF0Z(object object_2)
	{
		if (tXbmdCGT0HC == null)
		{
			return;
		}
		LoadCategoryDefinition xHWT6Kmp5vknTiaAVPnT_ = tXbmdCGT0HC.Categories[0];
		TemplateCasesWindow templateCasesWindow = new TemplateCasesWindow(LoadCaseMappings.Select((LoadCaseMapping x) => x.Name))
		{
			Owner = (Window)BwkmdsZRLS6
		};
		templateCasesWindow.ShowDialog();
		if (!templateCasesWindow.Confirmed)
		{
			return;
		}
		List<TemplateCaseItem> list = templateCasesWindow.KhympJ3KGSZ();
		if (list.Count == 0)
		{
			return;
		}
		if (templateCasesWindow.OverwriteExisting)
		{
			HashSet<string> qVAvA4CJkmx = new HashSet<string>(from x in list
				where x.AlreadyExists
				select x.Name, StringComparer.OrdinalIgnoreCase);
			foreach (LoadCaseMapping item in LoadCaseMappings.Where((LoadCaseMapping x) => qVAvA4CJkmx.Contains(x.Name)).ToList())
			{
				item.PropertyChanged -= RMlmYXh3dYq;
				LoadCaseMappings.Remove(item);
			}
		}
		foreach (TemplateCaseItem item2 in list)
		{
			B5kmY6knOHu(item2.Name, item2.Nature, xHWT6Kmp5vknTiaAVPnT_);
		}
		zWumYvhhxbC();
		QEmmY0Egqgi();
	}

	private void IEgmYokDnUq(object object_2)
	{
		IList obj = object_2 as IList;
		List<LoadCaseMapping> list = ((obj != null) ? obj.Cast<LoadCaseMapping>().ToList() : null);
		if (list == null || list.Count == 0)
		{
			MessageBox.Show("Vui lòng chọn (bôi đen) các case cần xóa trong bảng.", "Xóa Case", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			if (MessageBox.Show($"Xóa {list.Count} case đã chọn khỏi bảng mapping?", "Xóa Case", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			foreach (LoadCaseMapping item in list)
			{
				item.PropertyChanged -= RMlmYXh3dYq;
				LoadCaseMappings.Remove(item);
			}
			zWumYvhhxbC();
			QEmmY0Egqgi();
		}
	}

	private List<string> zg4mYkIGt4O()
	{
		List<string> list = new List<string>();
		try
		{
			cOAPI cOAPI2 = GetActiveComObject("CSI.ETABS.API.ETABSObject") as cOAPI;
			if (cOAPI2?.SapModel != null)
			{
				int NumberNames = 0;
				string[] MyName = null;
				cOAPI2.SapModel.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private List<string> NW7mYAQV6rW()
	{
		List<string> list = new List<string>();
		try
		{
			cOAPI cOAPI2 = GetActiveComObject("CSI.SAFE.API.ETABSObject") as cOAPI;
			if (cOAPI2?.SapModel != null)
			{
				int NumberNames = 0;
				string[] MyName = null;
				cOAPI2.SapModel.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private object A6GmYFdpJv1(object object_2, string string_0, params object[] args)
	{
		if (object_2 != null)
		{
			object obj = object_2;
			string[] array = string_0.Split('.');
			int num = 0;
			while (true)
			{
				if (num >= array.Length)
				{
					return obj;
				}
				if (obj == null)
				{
					break;
				}
				bool flag;
				BindingFlags invokeAttr = (((flag = num == array.Length - 1) && args.Length != 0) ? BindingFlags.InvokeMethod : (BindingFlags.InvokeMethod | BindingFlags.GetProperty));
				try
				{
					obj = obj.GetType().InvokeMember(array[num], invokeAttr, null, obj, (flag && args.Length != 0) ? args : null);
				}
				catch (Exception ex)
				{
					string value = ((ex.InnerException != null) ? ex.InnerException.Message : "");
					throw new Exception($"[{array[num]}] không tồn tại trong đối tượng COM này. {ex.Message}. {value}");
				}
				num++;
			}
			return null;
		}
		return null;
	}

	private List<(string, string)> AwSmYYPrXg9()
	{
		List<(string, string)> list = new List<(string, string)>();
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (typeFromProgID != null)
			{
				object object_ = Activator.CreateInstance(typeFromProgID);
				object obj = A6GmYFdpJv1(object_, "Project.IsActive");
				if (obj != null && Convert.ToInt32(obj) != 0)
				{
					object object_2 = A6GmYFdpJv1(object_, "Project.Structure");
					object object_3 = A6GmYFdpJv1(object_2, "Cases");
					object object_4 = A6GmYFdpJv1(object_3, "GetAll");
					int num = Convert.ToInt32(A6GmYFdpJv1(object_4, "Count"));
					for (int i = 1; i <= num; i++)
					{
						object obj2 = A6GmYFdpJv1(object_4, "Get", i);
						if (obj2 != null && Convert.ToInt32(A6GmYFdpJv1(obj2, "Type")) == 0)
						{
							string item = (string)A6GmYFdpJv1(obj2, "Name");
							int num2 = Convert.ToInt32(A6GmYFdpJv1(obj2, "Nature"));
							string item2;
							if (num2 == 4)
							{
								item2 = "Exploitation";
							}
							else if (num2 == 1)
							{
								item2 = "Permanent";
							}
							else
							{
								item2 = ((num2 != 7) ? "Other" : "Wind");
							}
							list.Add((item, item2));
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static object GetActiveComObject(string progId)
	{
		if (wyvmYdPHe0P(progId, out var guid_) >= 0)
		{
			if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) >= 0)
			{
				return ppunk;
			}
			return null;
		}
		return null;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int wyvmYdPHe0P([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[CompilerGenerated]
	private void mFjmYpQJ6Oa(object object_2)
	{
		((Window)BwkmdsZRLS6).Close();
	}

	[CompilerGenerated]
	private void keomYt60uek(object object_2)
	{
		oFAmYQqdEGj();
	}

	[CompilerGenerated]
	private void WdYmYzmOCK8(object object_2)
	{
		object obj;
		if (object_2 != null)
		{
			obj = object_2.ToString();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = "ALL";
		goto IL_0019;
		IL_0019:
		CurrentFilter = (string)obj;
	}

	[CompilerGenerated]
	private void XOEmdVBpKkC(LoadCombination loadCombination_0)
	{
		try
		{
			JBrmdnJ39GM.Delete(loadCombination_0.Id);
		}
		catch
		{
		}
	}

	internal static bool MjXLZb66x2MBAdeoY5sQ()
	{
		return NEoiFF6698OTilJfDaUc == null;
	}
}
