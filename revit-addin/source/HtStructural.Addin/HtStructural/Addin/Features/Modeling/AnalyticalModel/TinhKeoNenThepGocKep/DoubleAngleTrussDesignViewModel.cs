using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public class DoubleAngleTrussDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument N4jMdtHvAOT;

	private DoubleAngleTrussItem DtZMdzY5Nbr;

	private string PVKMpVVSdgy = "Sẵn sàng";

	private DoubleAngleSectionPreset eu8MpnUvZPr;

	private DoubleAngleMaterialPreset rwlMpsdkHKP;

	[CompilerGenerated]
	private ObservableCollection<DoubleAngleTrussItem> MTNMpHkgw7G;

	[CompilerGenerated]
	private ObservableCollection<DoubleAngleComboItem> LS3MpU4N2Zu;

	[CompilerGenerated]
	private List<DoubleAngleSectionPreset> vKqMpLBgWLm;

	[CompilerGenerated]
	private List<DoubleAngleMaterialPreset> hJxMpCSYJQS;

	[CompilerGenerated]
	private readonly ICommand tS1Mpi7vZDo;

	[CompilerGenerated]
	private readonly ICommand KnmMpeGg3GQ;

	[CompilerGenerated]
	private readonly ICommand IepMpljqoq2;

	[CompilerGenerated]
	private readonly ICommand REkMpMEvB7Z;

	[CompilerGenerated]
	private readonly ICommand HWvMp9ZDqKe;

	[CompilerGenerated]
	private readonly ICommand Ol7MpxqfZtx;

	[CompilerGenerated]
	private readonly ICommand yFbMpmmG7AO;

	[CompilerGenerated]
	private readonly ICommand OcqMpjG7AP6;

	[CompilerGenerated]
	private readonly ICommand FeSMpN72dPd;

	[CompilerGenerated]
	private readonly ICommand OCkMpcWxxph;

	[CompilerGenerated]
	private readonly ICommand nQXMpTVR18C;

	[CompilerGenerated]
	private readonly ICommand KgWMp3pcyHm;

	[CompilerGenerated]
	private readonly ICommand eKfMpZvBo7I;

	[CompilerGenerated]
	private readonly ICommand UXLMpPDWXcY;

	[CompilerGenerated]
	private readonly ICommand fQZMpRDsNAr;

	[CompilerGenerated]
	private readonly ICommand iwRMpJ7TSNI;

	[CompilerGenerated]
	private readonly ICommand bHqMpDSQ8KK;

	internal static object Csb8TyQ4gYq83DsHxV4c;

	public ObservableCollection<DoubleAngleTrussItem> Items
	{
		[CompilerGenerated]
		get
		{
			return MTNMpHkgw7G;
		}
		[CompilerGenerated]
		set
		{
			MTNMpHkgw7G = value;
		}
	}

	public ObservableCollection<DoubleAngleComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return LS3MpU4N2Zu;
		}
		[CompilerGenerated]
		set
		{
			LS3MpU4N2Zu = value;
		}
	}

	public List<DoubleAngleSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return vKqMpLBgWLm;
		}
		[CompilerGenerated]
		set
		{
			vKqMpLBgWLm = value;
		}
	}

	public List<DoubleAngleMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return hJxMpCSYJQS;
		}
		[CompilerGenerated]
		set
		{
			hJxMpCSYJQS = value;
		}
	}

	public DoubleAngleTrussItem SelectedItem
	{
		get
		{
			return DtZMdzY5Nbr;
		}
		set
		{
			if (DtZMdzY5Nbr != null && DtZMdzY5Nbr.Input != null)
			{
				DtZMdzY5Nbr.Input.PropertyChanged -= VjiMdvTqEFN;
			}
			DtZMdzY5Nbr = value;
			if (DtZMdzY5Nbr != null && DtZMdzY5Nbr.Input != null)
			{
				DtZMdzY5Nbr.Input.PropertyChanged += VjiMdvTqEFN;
			}
			D1SMd54MIGO("SelectedItem");
			D1SMd54MIGO("SelectedHtmlReport");
		}
	}

	public string SelectedHtmlReport
	{
		get
		{
			if (SelectedItem == null)
			{
				return string.Empty;
			}
			return DoubleAngleTrussReportExporter.flTMpfXjPt2(SelectedItem);
		}
	}

	public string StatusText
	{
		get
		{
			return PVKMpVVSdgy;
		}
		set
		{
			PVKMpVVSdgy = value;
			D1SMd54MIGO("StatusText");
		}
	}

	public DoubleAngleSectionPreset SelectedSectionPreset
	{
		get
		{
			return eu8MpnUvZPr;
		}
		set
		{
			eu8MpnUvZPr = value;
			D1SMd54MIGO("SelectedSectionPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionName = value.Name;
				SelectedItem.Input.LegBMm = value.LegBMm;
				SelectedItem.Input.LegHMm = value.LegHMm;
				SelectedItem.Input.ThicknessTMm = value.ThicknessTMm;
				SelectedItem.Input.GussetDeltaMm = value.GussetDeltaMm;
				kx7MdBcK8D1();
			}
		}
	}

	public DoubleAngleMaterialPreset SelectedMaterialPreset
	{
		get
		{
			return rwlMpsdkHKP;
		}
		set
		{
			rwlMpsdkHKP = value;
			D1SMd54MIGO("SelectedMaterialPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.FuMpa = value.FuMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				kx7MdBcK8D1();
			}
		}
	}

	public string SelectedCombosSummary
	{
		get
		{
			List<string> list = (from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList();
			if (list.Count == 0)
			{
				return "Chưa chọn tổ hợp (sẽ lấy tất cả)";
			}
			return $"Đã chọn {list.Count}/{AvailableCombosList.Count} tổ hợp";
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return tS1Mpi7vZDo;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return KnmMpeGg3GQ;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return IepMpljqoq2;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return REkMpMEvB7Z;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return HWvMp9ZDqKe;
		}
	}

	public ICommand PickRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return Ol7MpxqfZtx;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return yFbMpmmG7AO;
		}
	}

	public ICommand DeleteMemberCommand
	{
		[CompilerGenerated]
		get
		{
			return OcqMpjG7AP6;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return FeSMpN72dPd;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return OCkMpcWxxph;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return nQXMpTVR18C;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return KgWMp3pcyHm;
		}
	}

	public ICommand ExportBatchHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return eKfMpZvBo7I;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return UXLMpPDWXcY;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return fQZMpRDsNAr;
		}
	}

	public ICommand ApplyMaterialToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return iwRMpJ7TSNI;
		}
	}

	public ICommand ApplyFactorsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return bHqMpDSQ8KK;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DoubleAngleTrussDesignViewModel(UIDocument uidocument_1)
	{
		N4jMdtHvAOT = uidocument_1;
		Items = new ObservableCollection<DoubleAngleTrussItem>();
		AvailableCombosList = new ObservableCollection<DoubleAngleComboItem>();
		L1IMdDpG3YD();
		tS1Mpi7vZDo = new DoubleAngleRelayCommand((object object_1) =>
		{
			A23Md2Us7Lx();
		});
		KnmMpeGg3GQ = new DoubleAngleRelayCommand((object object_1) =>
		{
			T9fMdrIpi41();
		});
		IepMpljqoq2 = new DoubleAngleRelayCommand((object object_1) =>
		{
			xFeMdXU5FPc(bool_0: true);
		});
		REkMpMEvB7Z = new DoubleAngleRelayCommand((object object_1) =>
		{
			xFeMdXU5FPc(bool_0: false);
		});
		HWvMp9ZDqKe = new DoubleAngleRelayCommand((object object_1) =>
		{
			TBEMd0vxNPZ();
		});
		Ol7MpxqfZtx = new DoubleAngleRelayCommand((object object_1) =>
		{
			o2PMd6cF3D3();
		});
		yFbMpmmG7AO = new DoubleAngleRelayCommand((object object_1) =>
		{
			lkbMdh56yok();
		});
		OcqMpjG7AP6 = new DoubleAngleRelayCommand((object object_1) =>
		{
			mxrMdwJil5t();
		});
		FeSMpN72dPd = new DoubleAngleRelayCommand((object object_1) =>
		{
			laDMdQMAaBY();
		});
		OCkMpcWxxph = new DoubleAngleRelayCommand((object object_1) =>
		{
			kx7MdBcK8D1();
		});
		nQXMpTVR18C = new DoubleAngleRelayCommand((object object_1) =>
		{
			lB7MdGbh2OF();
		});
		KgWMp3pcyHm = new DoubleAngleRelayCommand((object object_1) =>
		{
			bEVMdy3fhWt();
		});
		eKfMpZvBo7I = new DoubleAngleRelayCommand((object object_1) =>
		{
			xAAMdS9wUgJ();
		});
		UXLMpPDWXcY = new DoubleAngleRelayCommand((object object_1) =>
		{
			oEMMdW1UfOj();
		});
		fQZMpRDsNAr = new DoubleAngleRelayCommand((object object_1) =>
		{
			nyXMd8UoSJM();
		});
		iwRMpJ7TSNI = new DoubleAngleRelayCommand((object object_1) =>
		{
			U9lMdfow8Q7();
		});
		bHqMpDSQ8KK = new DoubleAngleRelayCommand((object object_1) =>
		{
			IMMMdIiwqrS();
		});
		zEdMdbvlGRJ();
	}

	private void L1IMdDpG3YD()
	{
		SectionPresets = new List<DoubleAngleSectionPreset>
		{
			new DoubleAngleSectionPreset
			{
				Name = "2L 50x5",
				LegBMm = 50.0,
				LegHMm = 50.0,
				ThicknessTMm = 5.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 60x6",
				LegBMm = 60.0,
				LegHMm = 60.0,
				ThicknessTMm = 6.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 75x6",
				LegBMm = 75.0,
				LegHMm = 75.0,
				ThicknessTMm = 6.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 75x8",
				LegBMm = 75.0,
				LegHMm = 75.0,
				ThicknessTMm = 8.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 90x8",
				LegBMm = 90.0,
				LegHMm = 90.0,
				ThicknessTMm = 8.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 100x8",
				LegBMm = 100.0,
				LegHMm = 100.0,
				ThicknessTMm = 8.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 100x10",
				LegBMm = 100.0,
				LegHMm = 100.0,
				ThicknessTMm = 10.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 120x80x8x10",
				LegBMm = 120.0,
				LegHMm = 80.0,
				ThicknessTMm = 8.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 125x80x8x10",
				LegBMm = 125.0,
				LegHMm = 80.0,
				ThicknessTMm = 8.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 150x90x10x10",
				LegBMm = 150.0,
				LegHMm = 90.0,
				ThicknessTMm = 10.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 150x10",
				LegBMm = 150.0,
				LegHMm = 150.0,
				ThicknessTMm = 10.0,
				GussetDeltaMm = 10.0
			},
			new DoubleAngleSectionPreset
			{
				Name = "2L 200x125x12x12",
				LegBMm = 200.0,
				LegHMm = 125.0,
				ThicknessTMm = 12.0,
				GussetDeltaMm = 12.0
			}
		};
		MaterialPresets = new List<DoubleAngleMaterialPreset>
		{
			new DoubleAngleMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new DoubleAngleMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new DoubleAngleMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy=235, fu=370)",
				FyMpa = 235.0,
				FuMpa = 370.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new DoubleAngleMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy=345, fu=470)",
				FyMpa = 345.0,
				FuMpa = 470.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new DoubleAngleMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=410)",
				FyMpa = 275.0,
				FuMpa = 410.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new DoubleAngleMaterialPreset
			{
				Name = "S355",
				DisplayText = "S355 (fy=355, fu=490)",
				FyMpa = 355.0,
				FuMpa = 490.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			}
		};
		rwlMpsdkHKP = MaterialPresets[0];
		eu8MpnUvZPr = SectionPresets[7];
	}

	private void zEdMdbvlGRJ()
	{
		DoubleAngleTrussItem doubleAngleTrussItem2 = new DoubleAngleTrussItem();
		doubleAngleTrussItem2.Input.MemberLabel = "201";
		doubleAngleTrussItem2.Input.SectionName = "2L 120x80x8x10";
		doubleAngleTrussItem2.Input.StationM = 0.0;
		doubleAngleTrussItem2.Input.LengthM = 2.2;
		doubleAngleTrussItem2.Input.LegBMm = 120.0;
		doubleAngleTrussItem2.Input.LegHMm = 80.0;
		doubleAngleTrussItem2.Input.ThicknessTMm = 8.0;
		doubleAngleTrussItem2.Input.GussetDeltaMm = 10.0;
		doubleAngleTrussItem2.Input.ComboName = "ULS_COMP";
		doubleAngleTrussItem2.Input.AxialForceNKn = -41.0;
		doubleAngleTrussItem2.Input.MuX = 1.0;
		doubleAngleTrussItem2.Input.MuY = 0.8636;
		doubleAngleTrussItem2.Input.FyMpa = 240.0;
		doubleAngleTrussItem2.Input.FuMpa = 380.0;
		doubleAngleTrussItem2.Input.GammaM = 1.05;
		doubleAngleTrussItem2.Input.GammaC = 0.9;
		doubleAngleTrussItem2.Input.LamLimitComp = 200.0;
		doubleAngleTrussItem2.Input.LamLimitTens = 400.0;
		Items.Add(doubleAngleTrussItem2);
		DoubleAngleTrussItem doubleAngleTrussItem3 = new DoubleAngleTrussItem();
		doubleAngleTrussItem3.Input.MemberLabel = "202";
		doubleAngleTrussItem3.Input.SectionName = "2L 100x8";
		doubleAngleTrussItem3.Input.StationM = 0.0;
		doubleAngleTrussItem3.Input.LengthM = 3.5;
		doubleAngleTrussItem3.Input.LegBMm = 100.0;
		doubleAngleTrussItem3.Input.LegHMm = 100.0;
		doubleAngleTrussItem3.Input.ThicknessTMm = 8.0;
		doubleAngleTrussItem3.Input.GussetDeltaMm = 10.0;
		doubleAngleTrussItem3.Input.ComboName = "ULS_TENS";
		doubleAngleTrussItem3.Input.AxialForceNKn = 150.0;
		doubleAngleTrussItem3.Input.MuX = 1.0;
		doubleAngleTrussItem3.Input.MuY = 1.0;
		doubleAngleTrussItem3.Input.FyMpa = 240.0;
		doubleAngleTrussItem3.Input.FuMpa = 380.0;
		doubleAngleTrussItem3.Input.GammaM = 1.05;
		doubleAngleTrussItem3.Input.GammaC = 0.9;
		doubleAngleTrussItem3.Input.LamLimitComp = 200.0;
		doubleAngleTrussItem3.Input.LamLimitTens = 400.0;
		Items.Add(doubleAngleTrussItem3);
		lB7MdGbh2OF();
		SelectedItem = Items[0];
	}

	private void VjiMdvTqEFN(object sender, PropertyChangedEventArgs e)
	{
		if (SelectedItem != null)
		{
			kx7MdBcK8D1();
		}
	}

	public void kx7MdBcK8D1()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = DoubleAngleTrussCalculator.Calculate(SelectedItem.Input);
			D1SMd54MIGO("SelectedHtmlReport");
			StatusText = $"Đã kiểm toán thanh #{SelectedItem.Input.MemberLabel}: {SelectedItem.Result.OverallText} (Max Ratio = {SelectedItem.Result.MaxRatio:F2})";
		}
	}

	public void lB7MdGbh2OF()
	{
		if (Items == null || Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (DoubleAngleTrussItem item in Items)
		{
			item.Result = DoubleAngleTrussCalculator.Calculate(item.Input);
			if (item.Result.OverallState != DoubleAngleTrussCheckState.Pass)
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		D1SMd54MIGO("SelectedHtmlReport");
		StatusText = $"Đã tính toán toàn bộ {Items.Count} thanh: {num} ĐẠT, {num2} KHÔNG ĐẠT";
	}

	private void lkbMdh56yok()
	{
		DoubleAngleTrussItem doubleAngleTrussItem2 = new DoubleAngleTrussItem();
		int num = Items.Count + 1;
		doubleAngleTrussItem2.Input.MemberLabel = num.ToString();
		DoubleAngleTrussInput input = doubleAngleTrussItem2.Input;
		DoubleAngleSectionPreset selectedSectionPreset = SelectedSectionPreset;
		object obj;
		if (selectedSectionPreset == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedSectionPreset.Name;
			if (obj != null)
			{
				goto IL_0041;
			}
		}
		obj = "2L 120x80x8x10";
		goto IL_0041;
		IL_0041:
		input.SectionName = (string)obj;
		doubleAngleTrussItem2.Input.LegBMm = SelectedSectionPreset?.LegBMm ?? 120.0;
		doubleAngleTrussItem2.Input.LegHMm = SelectedSectionPreset?.LegHMm ?? 80.0;
		doubleAngleTrussItem2.Input.ThicknessTMm = SelectedSectionPreset?.ThicknessTMm ?? 8.0;
		doubleAngleTrussItem2.Input.GussetDeltaMm = SelectedSectionPreset?.GussetDeltaMm ?? 10.0;
		doubleAngleTrussItem2.Input.LengthM = 2.5;
		doubleAngleTrussItem2.Input.ComboName = "ULS01";
		doubleAngleTrussItem2.Input.AxialForceNKn = -50.0;
		doubleAngleTrussItem2.Input.MuX = 1.0;
		doubleAngleTrussItem2.Input.MuY = 1.0;
		doubleAngleTrussItem2.Input.FyMpa = SelectedMaterialPreset?.FyMpa ?? 240.0;
		doubleAngleTrussItem2.Input.FuMpa = SelectedMaterialPreset?.FuMpa ?? 380.0;
		doubleAngleTrussItem2.Input.GammaM = SelectedMaterialPreset?.GammaM ?? 1.05;
		doubleAngleTrussItem2.Input.GammaC = SelectedMaterialPreset?.GammaC ?? 0.9;
		doubleAngleTrussItem2.Input.LamLimitComp = 200.0;
		doubleAngleTrussItem2.Input.LamLimitTens = 400.0;
		doubleAngleTrussItem2.Result = DoubleAngleTrussCalculator.Calculate(doubleAngleTrussItem2.Input);
		Items.Add(doubleAngleTrussItem2);
		SelectedItem = doubleAngleTrussItem2;
		StatusText = "Đã thêm thanh mới #" + doubleAngleTrussItem2.Input.MemberLabel;
	}

	private void mxrMdwJil5t()
	{
		if (SelectedItem != null)
		{
			DoubleAngleTrussItem selectedItem = SelectedItem;
			int val = Items.IndexOf(selectedItem);
			Items.Remove(selectedItem);
			if (Items.Count > 0)
			{
				SelectedItem = Items[Math.Min(val, Items.Count - 1)];
			}
			else
			{
				SelectedItem = null;
			}
			StatusText = "Đã xóa thanh khỏi danh sách";
		}
	}

	private void laDMdQMAaBY()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ danh sách cấu kiện?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Items.Clear();
			SelectedItem = null;
			StatusText = "Đã làm trống danh sách thanh";
		}
	}

	private void o2PMd6cF3D3()
	{
		try
		{
			List<DoubleAngleTrussItem> list = DoubleAngleTrussRevitReader.EFZMpWtVr5W(N4jMdtHvAOT);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn các thanh giàn thép góc kép (Framing/Column) trong Revit trước khi nhấn nút.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (DoubleAngleTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = DoubleAngleTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			if (Items.Count > 0)
			{
				SelectedItem = Items[Items.Count - 1];
			}
			StatusText = $"Đã nạp {list.Count} thanh từ Revit thành công!";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi đọc phần tử Revit: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void T9fMdrIpi41()
	{
		try
		{
			List<string> list = DoubleAngleTrussEtabsReader.XIOMpQlcANq(out var string_);
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				AvailableCombosList.Add(new DoubleAngleComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			D1SMd54MIGO("SelectedCombosSummary");
			StatusText = string_;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void xFeMdXU5FPc(bool bool_0)
	{
		foreach (DoubleAngleComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = bool_0;
		}
		D1SMd54MIGO("SelectedCombosSummary");
	}

	private void TBEMd0vxNPZ()
	{
		foreach (DoubleAngleComboItem availableCombos in AvailableCombosList)
		{
			string text = availableCombos.Name.ToUpperInvariant();
			availableCombos.IsSelected = text.Contains("ULS") || text.Contains("BAO") || text.Contains("ENV") || text.Contains("TH");
		}
		D1SMd54MIGO("SelectedCombosSummary");
	}

	private void A23Md2Us7Lx()
	{
		try
		{
			List<DoubleAngleTrussItem> list = DoubleAngleTrussEtabsReader.N94Mp6aSZ7k((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show(string_, "Thông báo ETABS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (DoubleAngleTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = DoubleAngleTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			if (Items.Count > 0)
			{
				SelectedItem = Items[Items.Count - 1];
			}
			StatusText = string_;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi lấy nội lực ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void U9lMdfow8Q7()
	{
		if (SelectedMaterialPreset == null || Items.Count == 0)
		{
			return;
		}
		foreach (DoubleAngleTrussItem item in Items)
		{
			item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			item.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
			item.Input.GammaM = SelectedMaterialPreset.GammaM;
			item.Input.GammaC = SelectedMaterialPreset.GammaC;
		}
		lB7MdGbh2OF();
		StatusText = $"Đã gán mác thép {SelectedMaterialPreset.Name} cho toàn bộ {Items.Count} thanh.";
	}

	private void IMMMdIiwqrS()
	{
		if (SelectedItem?.Input == null || Items.Count == 0)
		{
			return;
		}
		double muX = SelectedItem.Input.MuX;
		double muY = SelectedItem.Input.MuY;
		double gussetDeltaMm = SelectedItem.Input.GussetDeltaMm;
		double lamLimitComp = SelectedItem.Input.LamLimitComp;
		double lamLimitTens = SelectedItem.Input.LamLimitTens;
		foreach (DoubleAngleTrussItem item in Items)
		{
			item.Input.MuX = muX;
			item.Input.MuY = muY;
			item.Input.GussetDeltaMm = gussetDeltaMm;
			item.Input.LamLimitComp = lamLimitComp;
			item.Input.LamLimitTens = lamLimitTens;
		}
		lB7MdGbh2OF();
		StatusText = $"Đã đồng bộ hệ số tính toán (μx={muX}, μy={muY}, Δ={gussetDeltaMm}mm) cho toàn bộ {Items.Count} thanh.";
	}

	private void bEVMdy3fhWt()
	{
		if (SelectedItem == null)
		{
			MessageBox.Show("Vui lòng chọn cấu kiện để xuất thuyết minh!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			DoubleAngleTrussReportExporter.fvuMp2pfoB4(SelectedItem);
			StatusText = "Đã mở thuyết minh HTML cho cấu kiện: " + SelectedItem.Name;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất file HTML: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void xAAMdS9wUgJ()
	{
		if (Items.Count == 0)
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HTML Files (*.html)|*.html",
			FileName = "ThuyetMinh_KeoNen_ThepGocKep_TCVN5575.html"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			try
			{
				DoubleAngleTrussReportExporter.mwkMpIpqHdh(saveFileDialog.FileName, Items.ToList());
				StatusText = "Đã xuất báo cáo HTML: " + Path.GetFileName(saveFileDialog.FileName);
				MessageBox.Show("Xuất file báo cáo HTML thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xuất file HTML: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void oEMMdW1UfOj()
	{
		if (Items.Count == 0)
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel CSV (*.csv)|*.csv",
			FileName = "BangTinh_KeoNen_ThepGocKep.csv"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Tên;Phần tử;Vị trí (m);L (m);B (mm);H (mm);t (mm);Δ (mm);A (cm²);Combo;N (kN);μx;Lx (m);μy;Ly (m);ix (cm);iy (cm);λx;λy;λmax;λu;φ;FS;Kết luận");
			foreach (DoubleAngleTrussItem item in Items)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 24, stringBuilder2);
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.StationM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LengthM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LegBMm, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LegHMm, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ThicknessTMm, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.GussetDeltaMm, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.AreaCm2, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ComboName);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.AxialForceNKn, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.MuX, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LengthXM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.MuY, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LengthYM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.RadiusIxCm, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.RadiusIyCm, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamX, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamY, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamMax, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LamLimit, "F0");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.Phi, "F3");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.FsRatio, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.CheckStatusText);
				stringBuilder2.AppendLine(ref handler);
			}
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);
			StatusText = "Đã xuất bảng tính CSV: " + Path.GetFileName(saveFileDialog.FileName);
			MessageBox.Show("Xuất file bảng tính CSV thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất CSV: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void nyXMd8UoSJM()
	{
		if (SelectedItem?.Result == null || string.IsNullOrWhiteSpace(SelectedItem.Result.FullExplanationText))
		{
			MessageBox.Show("Chưa có nội dung thuyết minh để sao chép. Vui lòng bấm 'Kiểm toán thanh' trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			Clipboard.SetText(SelectedItem.Result.FullExplanationText);
			StatusText = $"Đã sao chép thuyết minh thanh '{SelectedItem.Name}' (Phần tử {SelectedItem.ElementLabel}) vào Clipboard.";
			MessageBox.Show("Đã sao chép toàn bộ thuyết minh chi tiết vào Clipboard!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không thể truy cập Clipboard: " + ex.Message, "Lỗi Clipboard", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	protected void D1SMd54MIGO([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private void tQ3MduwPs0B(object object_1)
	{
		A23Md2Us7Lx();
	}

	[CompilerGenerated]
	private void xJbMd11MP6a(object object_1)
	{
		T9fMdrIpi41();
	}

	[CompilerGenerated]
	private void HIvMd7Cg978(object object_1)
	{
		xFeMdXU5FPc(bool_0: true);
	}

	[CompilerGenerated]
	private void QOZMdOX3lDG(object object_1)
	{
		xFeMdXU5FPc(bool_0: false);
	}

	[CompilerGenerated]
	private void xcjMdqhVWqn(object object_1)
	{
		TBEMd0vxNPZ();
	}

	[CompilerGenerated]
	private void GkUMdg8ss5d(object object_1)
	{
		o2PMd6cF3D3();
	}

	[CompilerGenerated]
	private void SogMdaAOw5g(object object_1)
	{
		lkbMdh56yok();
	}

	[CompilerGenerated]
	private void tL0MdK5ssDp(object object_1)
	{
		mxrMdwJil5t();
	}

	[CompilerGenerated]
	private void wR2MdEMw2CB(object object_1)
	{
		laDMdQMAaBY();
	}

	[CompilerGenerated]
	private void ToUMd454qtF(object object_1)
	{
		kx7MdBcK8D1();
	}

	[CompilerGenerated]
	private void waTMdoU9yDI(object object_1)
	{
		lB7MdGbh2OF();
	}

	[CompilerGenerated]
	private void AIOMdkw77rw(object object_1)
	{
		bEVMdy3fhWt();
	}

	[CompilerGenerated]
	private void TQyMdA1hWMG(object object_1)
	{
		xAAMdS9wUgJ();
	}

	[CompilerGenerated]
	private void kTKMdFB9oWQ(object object_1)
	{
		oEMMdW1UfOj();
	}

	[CompilerGenerated]
	private void lIfMdYuNHX4(object object_1)
	{
		nyXMd8UoSJM();
	}

	[CompilerGenerated]
	private void YO5MddcH2JM(object object_1)
	{
		U9lMdfow8Q7();
	}

	[CompilerGenerated]
	private void jRDMdpGqTHM(object object_1)
	{
		IMMMdIiwqrS();
	}

	internal static bool bmQf70Q4aJKCJ4ZtvpJA()
	{
		return Csb8TyQ4gYq83DsHxV4c == null;
	}
}
