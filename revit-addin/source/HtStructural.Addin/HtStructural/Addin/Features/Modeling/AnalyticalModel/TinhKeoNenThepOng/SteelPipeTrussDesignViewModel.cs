using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public class SteelPipeTrussDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument sr19VbV6njf;

	private SteelPipeTrussItem KKW9VvCrj7D;

	private string OsF9VBayZFV = "Sẵn sàng";

	private SteelPipeTrussSectionPreset dpI9VGEhbnX;

	private SteelPipeTrussMaterialPreset jCa9VhFDVy2;

	[CompilerGenerated]
	private ObservableCollection<SteelPipeTrussItem> DNM9Vw9fTXG;

	[CompilerGenerated]
	private ObservableCollection<SteelPipeTrussComboItem> rTq9VQugB8m;

	[CompilerGenerated]
	private List<SteelPipeTrussSectionPreset> hpk9V6hDrPl;

	[CompilerGenerated]
	private List<SteelPipeTrussMaterialPreset> NqI9VraiaD7;

	[CompilerGenerated]
	private readonly ICommand Mvr9VXbsF6M;

	[CompilerGenerated]
	private readonly ICommand Btl9V0dYxLi;

	[CompilerGenerated]
	private readonly ICommand Uco9V2mjX8Z;

	[CompilerGenerated]
	private readonly ICommand Tj99VfdRYf3;

	[CompilerGenerated]
	private readonly ICommand r6N9VIb11is;

	[CompilerGenerated]
	private readonly ICommand F7s9VyIGENf;

	[CompilerGenerated]
	private readonly ICommand N089VS26MFh;

	[CompilerGenerated]
	private readonly ICommand bTH9VWgQPxt;

	[CompilerGenerated]
	private readonly ICommand mXb9V8vvkJZ;

	[CompilerGenerated]
	private readonly ICommand WnG9V5DY5BO;

	[CompilerGenerated]
	private readonly ICommand ouX9Vu35wtS;

	[CompilerGenerated]
	private readonly ICommand FX89V1OeOqF;

	[CompilerGenerated]
	private readonly ICommand KQ69V7AMIsX;

	[CompilerGenerated]
	private readonly ICommand hd59VOsnhxW;

	[CompilerGenerated]
	private readonly ICommand rom9Vqvy1cu;

	[CompilerGenerated]
	private readonly ICommand vFy9Vg7Sy8t;

	[CompilerGenerated]
	private readonly ICommand BBg9VaJ33Wg;

	private static object Ti6yMOQouV4uBPnCqlgr;

	public ObservableCollection<SteelPipeTrussItem> Items
	{
		[CompilerGenerated]
		get
		{
			return DNM9Vw9fTXG;
		}
		[CompilerGenerated]
		set
		{
			DNM9Vw9fTXG = value;
		}
	}

	public ObservableCollection<SteelPipeTrussComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return rTq9VQugB8m;
		}
		[CompilerGenerated]
		set
		{
			rTq9VQugB8m = value;
		}
	}

	public List<SteelPipeTrussSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return hpk9V6hDrPl;
		}
		[CompilerGenerated]
		set
		{
			hpk9V6hDrPl = value;
		}
	}

	public List<SteelPipeTrussMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return NqI9VraiaD7;
		}
		[CompilerGenerated]
		set
		{
			NqI9VraiaD7 = value;
		}
	}

	public SteelPipeTrussItem SelectedItem
	{
		get
		{
			return KKW9VvCrj7D;
		}
		set
		{
			if (KKW9VvCrj7D != null && KKW9VvCrj7D.Input != null)
			{
				KKW9VvCrj7D.Input.PropertyChanged -= uT9MzEa2iVO;
			}
			KKW9VvCrj7D = value;
			if (KKW9VvCrj7D != null && KKW9VvCrj7D.Input != null)
			{
				KKW9VvCrj7D.Input.PropertyChanged += uT9MzEa2iVO;
			}
			q2g9VCECMQy("SelectedItem");
			q2g9VCECMQy("SelectedHtmlReport");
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
			return SteelPipeTrussReportExporter.G069nVRl2SL(SelectedItem);
		}
	}

	public string StatusText
	{
		get
		{
			return OsF9VBayZFV;
		}
		set
		{
			OsF9VBayZFV = value;
			q2g9VCECMQy("StatusText");
		}
	}

	public SteelPipeTrussSectionPreset SelectedSectionPreset
	{
		get
		{
			return dpI9VGEhbnX;
		}
		set
		{
			dpI9VGEhbnX = value;
			q2g9VCECMQy("SelectedSectionPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionName = value.Name;
				SelectedItem.Input.OuterDiameterDMm = value.OuterDiameterDMm;
				SelectedItem.Input.ThicknessTMm = value.ThicknessTMm;
				DdsMz4oxZLt();
			}
		}
	}

	public SteelPipeTrussMaterialPreset SelectedMaterialPreset
	{
		get
		{
			return jCa9VhFDVy2;
		}
		set
		{
			jCa9VhFDVy2 = value;
			q2g9VCECMQy("SelectedMaterialPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.FuMpa = value.FuMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				DdsMz4oxZLt();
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
			if (list.Count != 0)
			{
				return $"Đã chọn {list.Count}/{AvailableCombosList.Count} tổ hợp";
			}
			return "Chưa chọn tổ hợp (sẽ lấy tất cả)";
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return Mvr9VXbsF6M;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return Btl9V0dYxLi;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return Uco9V2mjX8Z;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return Tj99VfdRYf3;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return r6N9VIb11is;
		}
	}

	public ICommand PickRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return F7s9VyIGENf;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return N089VS26MFh;
		}
	}

	public ICommand DeleteMemberCommand
	{
		[CompilerGenerated]
		get
		{
			return bTH9VWgQPxt;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return mXb9V8vvkJZ;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return WnG9V5DY5BO;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return ouX9Vu35wtS;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return FX89V1OeOqF;
		}
	}

	public ICommand ExportBatchHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return KQ69V7AMIsX;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return hd59VOsnhxW;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return rom9Vqvy1cu;
		}
	}

	public ICommand ApplyMaterialToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return vFy9Vg7Sy8t;
		}
	}

	public ICommand ApplyFactorsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return BBg9VaJ33Wg;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelPipeTrussDesignViewModel(UIDocument uidocument_1)
	{
		sr19VbV6njf = uidocument_1;
		Items = new ObservableCollection<SteelPipeTrussItem>();
		AvailableCombosList = new ObservableCollection<SteelPipeTrussComboItem>();
		QRgMzaJ5cf1();
		Mvr9VXbsF6M = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			smgMzzf08vX();
		});
		Btl9V0dYxLi = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			KibMzdKXgCG();
		});
		Uco9V2mjX8Z = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			O0CMzpaXspe(bool_0: true);
		});
		Tj99VfdRYf3 = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			O0CMzpaXspe(bool_0: false);
		});
		r6N9VIb11is = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			bJVMztNuhTN();
		});
		F7s9VyIGENf = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			YskMzYGZyN5();
		});
		N089VS26MFh = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			EcvMzkT2h8a();
		});
		bTH9VWgQPxt = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			p5QMzAr7BTU();
		});
		mXb9V8vvkJZ = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			GHtMzFbOJL5();
		});
		WnG9V5DY5BO = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			DdsMz4oxZLt();
		});
		ouX9Vu35wtS = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			H4xMzovqw9B();
		});
		FX89V1OeOqF = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			N9R9VsuNlse();
		});
		KQ69V7AMIsX = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			O9Z9VHk7f78();
		});
		hd59VOsnhxW = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			fRl9VUSyfYJ();
		});
		rom9Vqvy1cu = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			WWn9VLnkdXG();
		});
		vFy9Vg7Sy8t = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			dI79VVGml9u();
		});
		BBg9VaJ33Wg = new SteelPipeTrussRelayCommand((object object_1) =>
		{
			hWZ9VnuDOBc();
		});
		b9HMzKbA4gj();
	}

	private void QRgMzaJ5cf1()
	{
		SectionPresets = new List<SteelPipeTrussSectionPreset>
		{
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 48x3.0",
				OuterDiameterDMm = 48.0,
				ThicknessTMm = 3.0
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 60x3.0",
				OuterDiameterDMm = 60.0,
				ThicknessTMm = 3.0
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 76x3.2",
				OuterDiameterDMm = 76.0,
				ThicknessTMm = 3.2
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 90x3.2",
				OuterDiameterDMm = 90.0,
				ThicknessTMm = 3.2
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 114x4.0",
				OuterDiameterDMm = 114.0,
				ThicknessTMm = 4.0
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 140x4.5",
				OuterDiameterDMm = 140.0,
				ThicknessTMm = 4.5
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "Pipe 168x5.0",
				OuterDiameterDMm = 168.0,
				ThicknessTMm = 5.0
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "CHS Ø219x6.0",
				OuterDiameterDMm = 219.0,
				ThicknessTMm = 6.0
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "CHS Ø273x6.35",
				OuterDiameterDMm = 273.0,
				ThicknessTMm = 6.35
			},
			new SteelPipeTrussSectionPreset
			{
				Name = "CHS Ø325x8.0",
				OuterDiameterDMm = 325.0,
				ThicknessTMm = 8.0
			}
		};
		MaterialPresets = new List<SteelPipeTrussMaterialPreset>
		{
			new SteelPipeTrussMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelPipeTrussMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.95,
				ElasticModulusMpa = 206000.0
			},
			new SteelPipeTrussMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy=235, fu=370)",
				FyMpa = 235.0,
				FuMpa = 370.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelPipeTrussMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy=345, fu=470)",
				FyMpa = 345.0,
				FuMpa = 470.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelPipeTrussMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=410)",
				FyMpa = 275.0,
				FuMpa = 410.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelPipeTrussMaterialPreset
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
		jCa9VhFDVy2 = MaterialPresets[1];
		dpI9VGEhbnX = SectionPresets[7];
	}

	private void b9HMzKbA4gj()
	{
		SteelPipeTrussItem steelPipeTrussItem = new SteelPipeTrussItem();
		steelPipeTrussItem.Input.MemberLabel = "32";
		steelPipeTrussItem.Input.SectionName = "Pipe 60x3";
		steelPipeTrussItem.Input.StationM = 0.0;
		steelPipeTrussItem.Input.LengthM = 1.88;
		steelPipeTrussItem.Input.OuterDiameterDMm = 48.0;
		steelPipeTrussItem.Input.ThicknessTMm = 3.0;
		steelPipeTrussItem.Input.ComboName = "ULSV2";
		steelPipeTrussItem.Input.AxialForceNKn = 10.0;
		steelPipeTrussItem.Input.MuX = 0.8;
		steelPipeTrussItem.Input.MuY = 0.9;
		steelPipeTrussItem.Input.FyMpa = 240.0;
		steelPipeTrussItem.Input.FuMpa = 380.0;
		steelPipeTrussItem.Input.GammaM = 1.05;
		steelPipeTrussItem.Input.GammaC = 0.9;
		steelPipeTrussItem.Input.LamLimitComp = 200.0;
		steelPipeTrussItem.Input.LamLimitTens = 400.0;
		Items.Add(steelPipeTrussItem);
		SteelPipeTrussItem steelPipeTrussItem2 = new SteelPipeTrussItem();
		steelPipeTrussItem2.Input.MemberLabel = "33";
		steelPipeTrussItem2.Input.SectionName = "CHS Ø219x6.0";
		steelPipeTrussItem2.Input.StationM = 0.0;
		steelPipeTrussItem2.Input.LengthM = 6.5;
		steelPipeTrussItem2.Input.OuterDiameterDMm = 219.0;
		steelPipeTrussItem2.Input.ThicknessTMm = 6.0;
		steelPipeTrussItem2.Input.ComboName = "ULS_TENSION";
		steelPipeTrussItem2.Input.AxialForceNKn = 720.0;
		steelPipeTrussItem2.Input.MuX = 1.0;
		steelPipeTrussItem2.Input.MuY = 1.0;
		steelPipeTrussItem2.Input.FyMpa = 245.0;
		steelPipeTrussItem2.Input.FuMpa = 400.0;
		steelPipeTrussItem2.Input.GammaM = 1.05;
		steelPipeTrussItem2.Input.GammaC = 0.95;
		steelPipeTrussItem2.Input.LamLimitComp = 120.0;
		steelPipeTrussItem2.Input.LamLimitTens = 300.0;
		Items.Add(steelPipeTrussItem2);
		SteelPipeTrussItem steelPipeTrussItem3 = new SteelPipeTrussItem();
		steelPipeTrussItem3.Input.MemberLabel = "34";
		steelPipeTrussItem3.Input.SectionName = "CHS Ø219x6.0";
		steelPipeTrussItem3.Input.StationM = 0.0;
		steelPipeTrussItem3.Input.LengthM = 4.5;
		steelPipeTrussItem3.Input.OuterDiameterDMm = 219.0;
		steelPipeTrussItem3.Input.ThicknessTMm = 6.0;
		steelPipeTrussItem3.Input.ComboName = "ULS_COMPRESSION";
		steelPipeTrussItem3.Input.AxialForceNKn = -450.0;
		steelPipeTrussItem3.Input.MuX = 1.0;
		steelPipeTrussItem3.Input.MuY = 1.0;
		steelPipeTrussItem3.Input.FyMpa = 245.0;
		steelPipeTrussItem3.Input.FuMpa = 400.0;
		steelPipeTrussItem3.Input.GammaM = 1.05;
		steelPipeTrussItem3.Input.GammaC = 0.95;
		steelPipeTrussItem3.Input.LamLimitComp = 120.0;
		steelPipeTrussItem3.Input.LamLimitTens = 300.0;
		Items.Add(steelPipeTrussItem3);
		H4xMzovqw9B();
		SelectedItem = Items[1];
	}

	private void uT9MzEa2iVO(object sender, PropertyChangedEventArgs e)
	{
		if (SelectedItem != null)
		{
			DdsMz4oxZLt();
		}
	}

	public void DdsMz4oxZLt()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = SteelPipeTrussCalculator.Calculate(SelectedItem.Input);
			q2g9VCECMQy("SelectedHtmlReport");
			StatusText = $"Đã kiểm toán thanh #{SelectedItem.Input.MemberLabel}: {SelectedItem.Result.OverallText} (Max Ratio = {SelectedItem.Result.MaxRatio:F2})";
		}
	}

	public void H4xMzovqw9B()
	{
		if (Items == null || Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelPipeTrussItem item in Items)
		{
			item.Result = SteelPipeTrussCalculator.Calculate(item.Input);
			if (item.Result.OverallState == SteelPipeTrussCheckState.Pass)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		q2g9VCECMQy("SelectedHtmlReport");
		StatusText = $"Đã tính toán toàn bộ {Items.Count} thanh: {num} ĐẠT, {num2} KHÔNG ĐẠT";
	}

	private void EcvMzkT2h8a()
	{
		SteelPipeTrussItem steelPipeTrussItem = new SteelPipeTrussItem();
		int num = Items.Count + 1;
		steelPipeTrussItem.Input.MemberLabel = num.ToString();
		SteelPipeTrussInput input = steelPipeTrussItem.Input;
		SteelPipeTrussSectionPreset selectedSectionPreset = SelectedSectionPreset;
		object obj;
		if (selectedSectionPreset != null)
		{
			obj = selectedSectionPreset.Name;
			if (obj != null)
			{
				goto IL_0047;
			}
		}
		else
		{
			obj = null;
		}
		obj = "CHS Ø219x6.0";
		goto IL_0047;
		IL_0047:
		input.SectionName = (string)obj;
		steelPipeTrussItem.Input.OuterDiameterDMm = SelectedSectionPreset?.OuterDiameterDMm ?? 219.0;
		steelPipeTrussItem.Input.ThicknessTMm = SelectedSectionPreset?.ThicknessTMm ?? 6.0;
		steelPipeTrussItem.Input.LengthM = 2.0;
		steelPipeTrussItem.Input.ComboName = "ULS01";
		steelPipeTrussItem.Input.AxialForceNKn = -100.0;
		steelPipeTrussItem.Input.MuX = 1.0;
		steelPipeTrussItem.Input.MuY = 1.0;
		steelPipeTrussItem.Input.FyMpa = SelectedMaterialPreset?.FyMpa ?? 245.0;
		steelPipeTrussItem.Input.FuMpa = SelectedMaterialPreset?.FuMpa ?? 400.0;
		steelPipeTrussItem.Input.GammaM = SelectedMaterialPreset?.GammaM ?? 1.05;
		steelPipeTrussItem.Input.GammaC = SelectedMaterialPreset?.GammaC ?? 0.95;
		steelPipeTrussItem.Result = SteelPipeTrussCalculator.Calculate(steelPipeTrussItem.Input);
		Items.Add(steelPipeTrussItem);
		SelectedItem = steelPipeTrussItem;
		StatusText = "Đã thêm thanh mới #" + steelPipeTrussItem.Input.MemberLabel;
	}

	private void p5QMzAr7BTU()
	{
		if (SelectedItem != null)
		{
			SteelPipeTrussItem selectedItem = SelectedItem;
			int val = Items.IndexOf(selectedItem);
			Items.Remove(selectedItem);
			if (Items.Count <= 0)
			{
				SelectedItem = null;
			}
			else
			{
				SelectedItem = Items[Math.Min(val, Items.Count - 1)];
			}
			StatusText = "Đã xóa thanh khỏi danh sách";
		}
	}

	private void GHtMzFbOJL5()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ danh sách cấu kiện?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Items.Clear();
			SelectedItem = null;
			StatusText = "Đã làm trống danh sách thanh";
		}
	}

	private void YskMzYGZyN5()
	{
		try
		{
			List<SteelPipeTrussItem> list = SteelPipeTrussRevitReader.EP19nUTaS95(sr19VbV6njf);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn các thanh giàn ống tròn (Framing/Column) trong Revit trước khi nhấn nút.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (SteelPipeTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = SteelPipeTrussCalculator.Calculate(item.Input);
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

	private void KibMzdKXgCG()
	{
		try
		{
			List<string> list = SteelPipeTrussEtabsReader.qbQ9VkMMrUO(out var string_);
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				AvailableCombosList.Add(new SteelPipeTrussComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			q2g9VCECMQy("SelectedCombosSummary");
			StatusText = string_;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void O0CMzpaXspe(bool bool_0)
	{
		foreach (SteelPipeTrussComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = bool_0;
		}
		q2g9VCECMQy("SelectedCombosSummary");
	}

	private void bJVMztNuhTN()
	{
		foreach (SteelPipeTrussComboItem availableCombos in AvailableCombosList)
		{
			string text = availableCombos.Name.ToUpperInvariant();
			availableCombos.IsSelected = text.Contains("ULS") || text.Contains("BAO") || text.Contains("ENV") || text.Contains("TH");
		}
		q2g9VCECMQy("SelectedCombosSummary");
	}

	private void smgMzzf08vX()
	{
		try
		{
			List<SteelPipeTrussItem> list = SteelPipeTrussEtabsReader.d1S9VADoHVL((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list == null || list.Count == 0)
			{
				MessageBox.Show(string_, "Thông báo ETABS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (SteelPipeTrussItem item in list)
			{
				if (SelectedMaterialPreset != null)
				{
					item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
					item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
					item.Input.GammaM = SelectedMaterialPreset.GammaM;
					item.Input.GammaC = SelectedMaterialPreset.GammaC;
				}
				item.Result = SteelPipeTrussCalculator.Calculate(item.Input);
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

	private void dI79VVGml9u()
	{
		if (SelectedMaterialPreset == null || Items.Count == 0)
		{
			return;
		}
		foreach (SteelPipeTrussItem item in Items)
		{
			item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			item.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
			item.Input.GammaM = SelectedMaterialPreset.GammaM;
			item.Input.GammaC = SelectedMaterialPreset.GammaC;
		}
		H4xMzovqw9B();
		StatusText = $"Đã gán mác thép {SelectedMaterialPreset.Name} cho toàn bộ {Items.Count} thanh.";
	}

	private void hWZ9VnuDOBc()
	{
		if (SelectedItem?.Input == null || Items.Count == 0)
		{
			return;
		}
		double muX = SelectedItem.Input.MuX;
		double muY = SelectedItem.Input.MuY;
		double lamLimitComp = SelectedItem.Input.LamLimitComp;
		double lamLimitTens = SelectedItem.Input.LamLimitTens;
		char stabilityCurve = SelectedItem.Input.StabilityCurve;
		double gammaCt = SelectedItem.Input.GammaCt;
		foreach (SteelPipeTrussItem item in Items)
		{
			item.Input.MuX = muX;
			item.Input.MuY = muY;
			item.Input.LamLimitComp = lamLimitComp;
			item.Input.LamLimitTens = lamLimitTens;
			item.Input.StabilityCurve = stabilityCurve;
			item.Input.GammaCt = gammaCt;
		}
		H4xMzovqw9B();
		StatusText = $"Đã đồng bộ hệ số tính toán (μx={muX}, μy={muY}, γct={gammaCt}) cho toàn bộ {Items.Count} thanh.";
	}

	private void N9R9VsuNlse()
	{
		if (SelectedItem?.Result == null)
		{
			StatusText = "Vui lòng chọn hoặc tính toán cấu kiện trước khi xuất thuyết minh.";
			return;
		}
		try
		{
			SteelPipeTrussReportExporter.Oup9VzVmYm3(SelectedItem);
			StatusText = "Đã xuất thuyết minh thanh '" + SelectedItem.Name + "'.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xuất HTML: " + ex.Message;
		}
	}

	private void O9Z9VHk7f78()
	{
		if (Items.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu báo cáo thuyết minh HTML hàng loạt",
				Filter = "HTML Files (*.html)|*.html",
				FileName = $"ThuyetMinh_KeoNen_ThepOngTron_HangLoat_{DateTime.Now:yyyyMMdd_HHmmss}.html"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				try
				{
					SteelPipeTrussReportExporter.nQs9nn09UvR(saveFileDialog.FileName, Items.ToList());
					StatusText = "Đã xuất báo cáo HTML: " + Path.GetFileName(saveFileDialog.FileName);
					Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
					{
						UseShellExecute = true
					});
				}
				catch (Exception ex)
				{
					StatusText = "Lỗi khi xuất HTML: " + ex.Message;
				}
			}
		}
		else
		{
			StatusText = "Danh sách cấu kiện đang trống.";
		}
	}

	private void fRl9VUSyfYJ()
	{
		if (Items.Count == 0)
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel CSV (*.csv)|*.csv",
			FileName = "BangTinh_KeoNen_ThepOngTron.csv"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Tên;Phần tử;Vị trí (m);L (m);D (mm);t (mm);A (cm²);Combo;N (kN);μx;Lx (m);μy;Ly (m);i (cm);λx;λy;λmax;λu;φ;FS;Kết luận");
			foreach (SteelPipeTrussItem item in Items)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(20, 21, stringBuilder2);
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.StationM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.LengthM, "F2");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.OuterDiameterDMm, "F1");
				handler.AppendLiteral(";");
				handler.AppendFormatted(item.ThicknessTMm, "F1");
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
				handler.AppendFormatted(item.RadiusICm, "F2");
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

	private void WWn9VLnkdXG()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationText ?? string.Empty);
				StatusText = "Đã sao chép nội dung thuyết minh vào Clipboard.";
			}
			catch (Exception ex)
			{
				StatusText = "Không thể sao chép vào Clipboard: " + ex.Message;
			}
		}
	}

	protected void q2g9VCECMQy([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private void coA9VijKhyx(object object_1)
	{
		smgMzzf08vX();
	}

	[CompilerGenerated]
	private void mKf9VeMXDxj(object object_1)
	{
		KibMzdKXgCG();
	}

	[CompilerGenerated]
	private void LxW9Vl059d5(object object_1)
	{
		O0CMzpaXspe(bool_0: true);
	}

	[CompilerGenerated]
	private void z4H9VMR0dCE(object object_1)
	{
		O0CMzpaXspe(bool_0: false);
	}

	[CompilerGenerated]
	private void XDj9V98uAkv(object object_1)
	{
		bJVMztNuhTN();
	}

	[CompilerGenerated]
	private void Rvj9VxDYNoT(object object_1)
	{
		YskMzYGZyN5();
	}

	[CompilerGenerated]
	private void UpI9VmPDm1J(object object_1)
	{
		EcvMzkT2h8a();
	}

	[CompilerGenerated]
	private void p1M9VjK4H8I(object object_1)
	{
		p5QMzAr7BTU();
	}

	[CompilerGenerated]
	private void rlA9VNIEPSO(object object_1)
	{
		GHtMzFbOJL5();
	}

	[CompilerGenerated]
	private void ScR9Vcdj3eA(object object_1)
	{
		DdsMz4oxZLt();
	}

	[CompilerGenerated]
	private void YMx9VTvcGEC(object object_1)
	{
		H4xMzovqw9B();
	}

	[CompilerGenerated]
	private void MTd9V3WtI3S(object object_1)
	{
		N9R9VsuNlse();
	}

	[CompilerGenerated]
	private void t6L9VZ1Yk3q(object object_1)
	{
		O9Z9VHk7f78();
	}

	[CompilerGenerated]
	private void AyJ9VPgaNhf(object object_1)
	{
		fRl9VUSyfYJ();
	}

	[CompilerGenerated]
	private void Biv9VRPlD9Q(object object_1)
	{
		WWn9VLnkdXG();
	}

	[CompilerGenerated]
	private void pJ29VJSpryi(object object_1)
	{
		dI79VVGml9u();
	}

	[CompilerGenerated]
	private void t5X9VDsdysL(object object_1)
	{
		hWZ9VnuDOBc();
	}

	internal static bool EpnnleQo1I45syoKWHpq()
	{
		return Ti6yMOQouV4uBPnCqlgr == null;
	}
}
