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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public class SteelBoxTrussDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument dLF9Hz1ibIr;

	private SteelBoxTrussItem r829UVo2VOj;

	private string BLn9UnktV59 = "Sẵn sàng";

	private SteelBoxTrussSectionPreset EDd9Us6SlBg;

	private SteelBoxTrussMaterialPreset lp39UHAV39O;

	[CompilerGenerated]
	private ObservableCollection<SteelBoxTrussItem> aeN9UU9kTRn;

	[CompilerGenerated]
	private ObservableCollection<SteelBoxTrussComboItem> yyu9ULhMb5r;

	[CompilerGenerated]
	private List<SteelBoxTrussSectionPreset> K7Z9UCU3PHY;

	[CompilerGenerated]
	private List<SteelBoxTrussMaterialPreset> KRZ9UiCwR64;

	[CompilerGenerated]
	private readonly ICommand VXM9UeAGXOF;

	[CompilerGenerated]
	private readonly ICommand vkZ9UlAikST;

	[CompilerGenerated]
	private readonly ICommand khb9UM4gY4N;

	[CompilerGenerated]
	private readonly ICommand DGG9U9PGX1g;

	[CompilerGenerated]
	private readonly ICommand VBf9UxbVHFm;

	[CompilerGenerated]
	private readonly ICommand S1n9Umu3g0J;

	[CompilerGenerated]
	private readonly ICommand eGP9UjSDoPT;

	[CompilerGenerated]
	private readonly ICommand rVk9UNpFA5n;

	[CompilerGenerated]
	private readonly ICommand WYQ9UcZ21FD;

	[CompilerGenerated]
	private readonly ICommand Sj09UTC55dB;

	[CompilerGenerated]
	private readonly ICommand ESi9U3CuYlB;

	[CompilerGenerated]
	private readonly ICommand hTT9UZ5OQpJ;

	[CompilerGenerated]
	private readonly ICommand rhh9UP2ZXBV;

	[CompilerGenerated]
	private readonly ICommand y4o9URoHwXI;

	[CompilerGenerated]
	private readonly ICommand XQj9UJdlvxW;

	[CompilerGenerated]
	private readonly ICommand MWW9UDpmmwe;

	[CompilerGenerated]
	private readonly ICommand bTq9UbqATPj;

	private static object fgoGZAQky0mkoIy6fPdR;

	public ObservableCollection<SteelBoxTrussItem> Items
	{
		[CompilerGenerated]
		get
		{
			return aeN9UU9kTRn;
		}
		[CompilerGenerated]
		set
		{
			aeN9UU9kTRn = value;
		}
	}

	public ObservableCollection<SteelBoxTrussComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return yyu9ULhMb5r;
		}
		[CompilerGenerated]
		set
		{
			yyu9ULhMb5r = value;
		}
	}

	public List<SteelBoxTrussSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return K7Z9UCU3PHY;
		}
		[CompilerGenerated]
		set
		{
			K7Z9UCU3PHY = value;
		}
	}

	public List<SteelBoxTrussMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return KRZ9UiCwR64;
		}
		[CompilerGenerated]
		set
		{
			KRZ9UiCwR64 = value;
		}
	}

	public SteelBoxTrussItem SelectedItem
	{
		get
		{
			return r829UVo2VOj;
		}
		set
		{
			if (r829UVo2VOj != null && r829UVo2VOj.Input != null)
			{
				r829UVo2VOj.Input.PropertyChanged -= jQ69HBTcgkR;
			}
			r829UVo2VOj = value;
			if (r829UVo2VOj != null && r829UVo2VOj.Input != null)
			{
				r829UVo2VOj.Input.PropertyChanged += jQ69HBTcgkR;
			}
			aFK9Hu5sNEX("SelectedItem");
			aFK9Hu5sNEX("SelectedHtmlReport");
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
			return SteelBoxTrussReportExporter.fQR9U229hm1(SelectedItem);
		}
	}

	public string StatusText
	{
		get
		{
			return BLn9UnktV59;
		}
		set
		{
			BLn9UnktV59 = value;
			aFK9Hu5sNEX("StatusText");
		}
	}

	public SteelBoxTrussSectionPreset SelectedSectionPreset
	{
		get
		{
			return EDd9Us6SlBg;
		}
		set
		{
			EDd9Us6SlBg = value;
			aFK9Hu5sNEX("SelectedSectionPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionName = value.Name;
				SelectedItem.Input.WidthBMm = value.WidthBMm;
				SelectedItem.Input.HeightHMm = value.HeightHMm;
				SelectedItem.Input.ThicknessTMm = value.ThicknessTMm;
				XtV9HG5DYbe();
			}
		}
	}

	public SteelBoxTrussMaterialPreset SelectedMaterialPreset
	{
		get
		{
			return lp39UHAV39O;
		}
		set
		{
			lp39UHAV39O = value;
			aFK9Hu5sNEX("SelectedMaterialPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.FuMpa = value.FuMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				XtV9HG5DYbe();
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
			return VXM9UeAGXOF;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return vkZ9UlAikST;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return khb9UM4gY4N;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return DGG9U9PGX1g;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return VBf9UxbVHFm;
		}
	}

	public ICommand PickRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return S1n9Umu3g0J;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return eGP9UjSDoPT;
		}
	}

	public ICommand DeleteMemberCommand
	{
		[CompilerGenerated]
		get
		{
			return rVk9UNpFA5n;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return WYQ9UcZ21FD;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Sj09UTC55dB;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return ESi9U3CuYlB;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return hTT9UZ5OQpJ;
		}
	}

	public ICommand ExportBatchHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return rhh9UP2ZXBV;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return y4o9URoHwXI;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return XQj9UJdlvxW;
		}
	}

	public ICommand ApplyMaterialToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return MWW9UDpmmwe;
		}
	}

	public ICommand ApplyFactorsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return bTq9UbqATPj;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxTrussDesignViewModel(UIDocument uidocument_1)
	{
		dLF9Hz1ibIr = uidocument_1;
		Items = new ObservableCollection<SteelBoxTrussItem>();
		AvailableCombosList = new ObservableCollection<SteelBoxTrussComboItem>();
		utT9HbjMsSC();
		VXM9UeAGXOF = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			DKL9HwUX4KM();
		});
		vkZ9UlAikST = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			O269HQhxPZa();
		});
		khb9UM4gY4N = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			uc09H6meroJ(bool_0: true);
		});
		DGG9U9PGX1g = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			uc09H6meroJ(bool_0: false);
		});
		VBf9UxbVHFm = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			YGk9Hrb0Spu();
		});
		S1n9Umu3g0J = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			yAG9HX8ufpt();
		});
		eGP9UjSDoPT = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			bi39H0LEX1i();
		});
		rVk9UNpFA5n = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			wZK9H2wmCL8();
		});
		WYQ9UcZ21FD = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			pj49Hf4UDI7();
		});
		Sj09UTC55dB = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			XtV9HG5DYbe();
		});
		ESi9U3CuYlB = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			DqT9HhZBJuQ();
		});
		hTT9UZ5OQpJ = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			z5m9HSIex2j();
		});
		rhh9UP2ZXBV = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			CDr9HW708yo();
		});
		y4o9URoHwXI = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			IBk9H81PxgV();
		});
		XQj9UJdlvxW = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			rIj9H5mocCv();
		});
		MWW9UDpmmwe = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			uZc9HI1gAOw();
		});
		bTq9UbqATPj = new SteelBoxTrussRelayCommand((object object_1) =>
		{
			svS9HymmPAx();
		});
		Do09HvknRcB();
	}

	private void utT9HbjMsSC()
	{
		SectionPresets = new List<SteelBoxTrussSectionPreset>
		{
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 40x1.8",
				WidthBMm = 40.0,
				HeightHMm = 40.0,
				ThicknessTMm = 1.8
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 50x1.8",
				WidthBMm = 50.0,
				HeightHMm = 50.0,
				ThicknessTMm = 1.8
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 50x2.0",
				WidthBMm = 50.0,
				HeightHMm = 50.0,
				ThicknessTMm = 2.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 60x2.0",
				WidthBMm = 60.0,
				HeightHMm = 60.0,
				ThicknessTMm = 2.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 80x3.0",
				WidthBMm = 80.0,
				HeightHMm = 80.0,
				ThicknessTMm = 3.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 90x3.0",
				WidthBMm = 90.0,
				HeightHMm = 90.0,
				ThicknessTMm = 3.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 100x3.2",
				WidthBMm = 100.0,
				HeightHMm = 100.0,
				ThicknessTMm = 3.2
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 120x4.0",
				WidthBMm = 120.0,
				HeightHMm = 120.0,
				ThicknessTMm = 4.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "SHS 150x150x6",
				WidthBMm = 150.0,
				HeightHMm = 150.0,
				ThicknessTMm = 6.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "RHS 100x50x3.2",
				WidthBMm = 50.0,
				HeightHMm = 100.0,
				ThicknessTMm = 3.2
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "RHS 120x60x4.0",
				WidthBMm = 60.0,
				HeightHMm = 120.0,
				ThicknessTMm = 4.0
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "RHS 150x100x4.5",
				WidthBMm = 100.0,
				HeightHMm = 150.0,
				ThicknessTMm = 4.5
			},
			new SteelBoxTrussSectionPreset
			{
				Name = "RHS 200x100x5.0",
				WidthBMm = 100.0,
				HeightHMm = 200.0,
				ThicknessTMm = 5.0
			}
		};
		MaterialPresets = new List<SteelBoxTrussMaterialPreset>
		{
			new SteelBoxTrussMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelBoxTrussMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelBoxTrussMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy=235, fu=370)",
				FyMpa = 235.0,
				FuMpa = 370.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelBoxTrussMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy=345, fu=470)",
				FyMpa = 345.0,
				FuMpa = 470.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelBoxTrussMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=410)",
				FyMpa = 275.0,
				FuMpa = 410.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelBoxTrussMaterialPreset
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
		lp39UHAV39O = MaterialPresets[0];
		EDd9Us6SlBg = SectionPresets[0];
	}

	private void Do09HvknRcB()
	{
		SteelBoxTrussItem steelBoxTrussItem2 = new SteelBoxTrussItem();
		steelBoxTrussItem2.Input.MemberLabel = "273";
		steelBoxTrussItem2.Input.SectionName = "SHS 50x1.8";
		steelBoxTrussItem2.Input.StationM = 0.0;
		steelBoxTrussItem2.Input.LengthM = 0.46;
		steelBoxTrussItem2.Input.WidthBMm = 40.0;
		steelBoxTrussItem2.Input.HeightHMm = 40.0;
		steelBoxTrussItem2.Input.ThicknessTMm = 1.8;
		steelBoxTrussItem2.Input.ComboName = "ULS02";
		steelBoxTrussItem2.Input.AxialForceNKn = -0.6;
		steelBoxTrussItem2.Input.MuX = 0.8;
		steelBoxTrussItem2.Input.MuY = 0.9;
		steelBoxTrussItem2.Input.FyMpa = 240.0;
		steelBoxTrussItem2.Input.FuMpa = 380.0;
		steelBoxTrussItem2.Input.GammaM = 1.05;
		steelBoxTrussItem2.Input.GammaC = 0.9;
		steelBoxTrussItem2.Input.LamLimitComp = 200.0;
		steelBoxTrussItem2.Input.LamLimitTens = 400.0;
		Items.Add(steelBoxTrussItem2);
		SteelBoxTrussItem steelBoxTrussItem3 = new SteelBoxTrussItem();
		steelBoxTrussItem3.Input.MemberLabel = "274";
		steelBoxTrussItem3.Input.SectionName = "SHS 150x150x6";
		steelBoxTrussItem3.Input.StationM = 0.0;
		steelBoxTrussItem3.Input.LengthM = 6.0;
		steelBoxTrussItem3.Input.WidthBMm = 150.0;
		steelBoxTrussItem3.Input.HeightHMm = 150.0;
		steelBoxTrussItem3.Input.ThicknessTMm = 6.0;
		steelBoxTrussItem3.Input.ComboName = "ULS_MAX_TENSION";
		steelBoxTrussItem3.Input.AxialForceNKn = 650.0;
		steelBoxTrussItem3.Input.MuX = 1.0;
		steelBoxTrussItem3.Input.MuY = 1.0;
		steelBoxTrussItem3.Input.FyMpa = 240.0;
		steelBoxTrussItem3.Input.FuMpa = 380.0;
		steelBoxTrussItem3.Input.GammaM = 1.05;
		steelBoxTrussItem3.Input.GammaC = 0.95;
		steelBoxTrussItem3.Input.LamLimitComp = 200.0;
		steelBoxTrussItem3.Input.LamLimitTens = 300.0;
		Items.Add(steelBoxTrussItem3);
		SteelBoxTrussItem steelBoxTrussItem4 = new SteelBoxTrussItem();
		steelBoxTrussItem4.Input.MemberLabel = "275";
		steelBoxTrussItem4.Input.SectionName = "SHS 150x150x6";
		steelBoxTrussItem4.Input.StationM = 0.0;
		steelBoxTrussItem4.Input.LengthM = 3.5;
		steelBoxTrussItem4.Input.WidthBMm = 150.0;
		steelBoxTrussItem4.Input.HeightHMm = 150.0;
		steelBoxTrussItem4.Input.ThicknessTMm = 6.0;
		steelBoxTrussItem4.Input.ComboName = "ULS_MAX_COMP";
		steelBoxTrussItem4.Input.AxialForceNKn = -420.0;
		steelBoxTrussItem4.Input.MuX = 1.0;
		steelBoxTrussItem4.Input.MuY = 1.0;
		steelBoxTrussItem4.Input.FyMpa = 240.0;
		steelBoxTrussItem4.Input.FuMpa = 380.0;
		steelBoxTrussItem4.Input.GammaM = 1.05;
		steelBoxTrussItem4.Input.GammaC = 0.95;
		steelBoxTrussItem4.Input.LamLimitComp = 120.0;
		steelBoxTrussItem4.Input.LamLimitTens = 400.0;
		Items.Add(steelBoxTrussItem4);
		DqT9HhZBJuQ();
		SelectedItem = Items.FirstOrDefault();
		StatusText = $"Sẵn sàng. Đã nạp {Items.Count} cấu kiện mẫu.";
	}

	private void jQ69HBTcgkR(object sender, PropertyChangedEventArgs e)
	{
		XtV9HG5DYbe();
	}

	public void XtV9HG5DYbe()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = SteelBoxTrussCalculator.Calculate(SelectedItem.Input);
			aFK9Hu5sNEX("SelectedHtmlReport");
		}
	}

	public void DqT9HhZBJuQ()
	{
		foreach (SteelBoxTrussItem item in Items)
		{
			item.Result = SteelBoxTrussCalculator.Calculate(item.Input);
		}
		aFK9Hu5sNEX("SelectedHtmlReport");
		StatusText = $"Đã kiểm toán {Items.Count} cấu kiện thép hộp.";
	}

	private void DKL9HwUX4KM()
	{
		try
		{
			StatusText = "Đang kết nối ETABS...";
			List<SteelBoxTrussItem> list = SteelBoxTrussEtabsReader.g5Y9UwLpNAl((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list == null || list.Count == 0)
			{
				StatusText = string_;
				MessageBox.Show(string_, "Kết nối ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			Items.Clear();
			foreach (SteelBoxTrussItem item in list)
			{
				item.Result = SteelBoxTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			SelectedItem = Items.FirstOrDefault();
			StatusText = string_;
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi kết nối ETABS: " + ex.Message;
			MessageBox.Show(ex.Message, "Lỗi ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void O269HQhxPZa()
	{
		try
		{
			List<string> list = SteelBoxTrussEtabsReader.B8p9UGLaqni(out var string_);
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				AvailableCombosList.Add(new SteelBoxTrussComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			aFK9Hu5sNEX("SelectedCombosSummary");
			StatusText = string_;
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi nạp tổ hợp ETABS: " + ex.Message;
		}
	}

	private void uc09H6meroJ(bool bool_0)
	{
		foreach (SteelBoxTrussComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = bool_0;
		}
		aFK9Hu5sNEX("SelectedCombosSummary");
	}

	private void YGk9Hrb0Spu()
	{
		foreach (SteelBoxTrussComboItem availableCombos in AvailableCombosList)
		{
			string text = availableCombos.Name.ToUpperInvariant();
			availableCombos.IsSelected = text.Contains("ULS") || text.Contains("TTGH1") || text.Contains("COMB");
		}
		aFK9Hu5sNEX("SelectedCombosSummary");
	}

	private void yAG9HX8ufpt()
	{
		if (dLF9Hz1ibIr == null)
		{
			MessageBox.Show("Vui lòng mở tài liệu Revit trước khi chọn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		try
		{
			List<SteelBoxTrussItem> list = SteelBoxTrussRevitReader.ztT9USRAJp7(dLF9Hz1ibIr);
			if (list.Count == 0)
			{
				MessageBox.Show("Hãy quét chọn thanh giàn hoặc cột thép hộp trên màn hình Revit.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			foreach (SteelBoxTrussItem item in list)
			{
				item.Result = SteelBoxTrussCalculator.Calculate(item.Input);
				Items.Add(item);
			}
			SelectedItem = list.LastOrDefault();
			StatusText = $"Đã nhận {list.Count} cấu kiện từ Revit.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi đọc Revit: " + ex.Message;
			MessageBox.Show(ex.Message, "Lỗi Revit", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void bi39H0LEX1i()
	{
		SteelBoxTrussItem steelBoxTrussItem2 = new SteelBoxTrussItem();
		steelBoxTrussItem2.Input.MemberLabel = (Items.Count + 1).ToString();
		SteelBoxTrussInput input = steelBoxTrussItem2.Input;
		SteelBoxTrussSectionPreset selectedSectionPreset = SelectedSectionPreset;
		object obj;
		if (selectedSectionPreset != null)
		{
			obj = selectedSectionPreset.Name;
			if (obj != null)
			{
				goto IL_0043;
			}
		}
		else
		{
			obj = null;
		}
		obj = "SHS 50x1.8";
		goto IL_0043;
		IL_0043:
		input.SectionName = (string)obj;
		steelBoxTrussItem2.Input.WidthBMm = SelectedSectionPreset?.WidthBMm ?? 50.0;
		steelBoxTrussItem2.Input.HeightHMm = SelectedSectionPreset?.HeightHMm ?? 50.0;
		steelBoxTrussItem2.Input.ThicknessTMm = SelectedSectionPreset?.ThicknessTMm ?? 1.8;
		steelBoxTrussItem2.Input.LengthM = 1.0;
		steelBoxTrussItem2.Input.AxialForceNKn = -10.0;
		steelBoxTrussItem2.Input.ComboName = "COMBO1";
		steelBoxTrussItem2.Input.MuX = 0.8;
		steelBoxTrussItem2.Input.MuY = 0.9;
		if (SelectedMaterialPreset != null)
		{
			steelBoxTrussItem2.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			steelBoxTrussItem2.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			steelBoxTrussItem2.Input.GammaM = SelectedMaterialPreset.GammaM;
			steelBoxTrussItem2.Input.GammaC = SelectedMaterialPreset.GammaC;
			steelBoxTrussItem2.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
		}
		steelBoxTrussItem2.Result = SteelBoxTrussCalculator.Calculate(steelBoxTrussItem2.Input);
		Items.Add(steelBoxTrussItem2);
		SelectedItem = steelBoxTrussItem2;
		StatusText = "Đã thêm 1 thanh mới.";
	}

	private void wZK9H2wmCL8()
	{
		if (SelectedItem != null)
		{
			Items.Remove(SelectedItem);
			SelectedItem = Items.LastOrDefault();
			StatusText = "Đã xóa thanh khỏi danh sách.";
		}
	}

	private void pj49Hf4UDI7()
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ danh sách cấu kiện?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Items.Clear();
			SelectedItem = null;
			StatusText = "Đã xóa toàn bộ bảng tính.";
		}
	}

	private void uZc9HI1gAOw()
	{
		if (SelectedMaterialPreset == null || Items.Count == 0)
		{
			return;
		}
		foreach (SteelBoxTrussItem item in Items)
		{
			item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			item.Input.GammaM = SelectedMaterialPreset.GammaM;
			item.Input.GammaC = SelectedMaterialPreset.GammaC;
			item.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
		}
		DqT9HhZBJuQ();
		StatusText = "Đã áp dụng mác thép " + SelectedMaterialPreset.Name + " cho tất cả các thanh.";
	}

	private void svS9HymmPAx()
	{
		if (SelectedItem?.Input == null || Items.Count == 0)
		{
			return;
		}
		double muX = SelectedItem.Input.MuX;
		double muY = SelectedItem.Input.MuY;
		foreach (SteelBoxTrussItem item in Items)
		{
			item.Input.MuX = muX;
			item.Input.MuY = muY;
		}
		DqT9HhZBJuQ();
		StatusText = $"Đã áp dụng hệ số chiều dài (μx={muX}, μy={muY}) cho tất cả các thanh.";
	}

	private void z5m9HSIex2j()
	{
		if (SelectedItem?.Result == null)
		{
			StatusText = "Vui lòng chọn hoặc tính toán cấu kiện trước khi xuất thuyết minh.";
			return;
		}
		try
		{
			SteelBoxTrussReportExporter.bNq9U0EHM0d(SelectedItem);
			StatusText = "Đã xuất thuyết minh thanh '" + SelectedItem.Name + "'.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xuất HTML: " + ex.Message;
		}
	}

	private void CDr9HW708yo()
	{
		if (Items.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu báo cáo thuyết minh HTML hàng loạt",
				Filter = "HTML Files (*.html)|*.html|All Files (*.*)|*.*",
				FileName = $"ThuyetMinh_KeoNen_ThepHop_HangLoat_{DateTime.Now:yyyyMMdd_HHmmss}.html"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				try
				{
					SteelBoxTrussReportExporter.GaQ9Ufr07CM(saveFileDialog.FileName, Items.ToList());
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

	private void IBk9H81PxgV()
	{
		if (Items.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu bảng tính ra CSV (Excel)",
				Filter = "CSV UTF-8 (*.csv)|*.csv|All Files (*.*)|*.*",
				FileName = $"BangTinh_KeoNen_ThepHop_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Tên,Phần tử,Vị trí (m),L (m),B (mm),H (mm),t (mm),A (cm²),Combo,N (kN),μx,Lx (m),μy,Ly (m),ix (cm),iy (cm),λx,λy,λmax,λu,φ,FS,Kiểm tra");
				foreach (SteelBoxTrussItem item in Items)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(30, 23, stringBuilder2);
					handler.AppendLiteral("\"");
					handler.AppendFormatted(item.Name);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item.ElementLabel);
					handler.AppendLiteral("\",");
					handler.AppendFormatted(item.StationM, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LengthM, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.WidthBMm, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.HeightHMm, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.ThicknessTMm, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.AreaCm2, "F2");
					handler.AppendLiteral(",\"");
					handler.AppendFormatted(item.ComboName);
					handler.AppendLiteral("\",");
					handler.AppendFormatted(item.AxialForceNKn, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.MuX, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LengthXM, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.MuY, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LengthYM, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.RadiusIxCm, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.RadiusIyCm, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LamX, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LamY, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LamMax, "F1");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.LamLimit, "F0");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.Phi, "F3");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item.FsRatio, "F2");
					handler.AppendLiteral(",\"");
					handler.AppendFormatted(item.CheckStatusText);
					handler.AppendLiteral("\"");
					stringBuilder2.AppendLine(ref handler);
				}
				File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);
				StatusText = "Đã xuất file CSV: " + Path.GetFileName(saveFileDialog.FileName);
				MessageBox.Show("Xuất file CSV thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Bảng tính không có dữ liệu để xuất.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void rIj9H5mocCv()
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

	protected void aFK9Hu5sNEX([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private void GcT9H1C4QJ3(object object_1)
	{
		DKL9HwUX4KM();
	}

	[CompilerGenerated]
	private void GuV9H7xP1p8(object object_1)
	{
		O269HQhxPZa();
	}

	[CompilerGenerated]
	private void K7I9HOBMPIG(object object_1)
	{
		uc09H6meroJ(bool_0: true);
	}

	[CompilerGenerated]
	private void p7G9HqiC5iS(object object_1)
	{
		uc09H6meroJ(bool_0: false);
	}

	[CompilerGenerated]
	private void BXA9Hgg899K(object object_1)
	{
		YGk9Hrb0Spu();
	}

	[CompilerGenerated]
	private void AeA9HaF4nFH(object object_1)
	{
		yAG9HX8ufpt();
	}

	[CompilerGenerated]
	private void NBx9HKZBQaB(object object_1)
	{
		bi39H0LEX1i();
	}

	[CompilerGenerated]
	private void wGK9HExn3r2(object object_1)
	{
		wZK9H2wmCL8();
	}

	[CompilerGenerated]
	private void r429H4WUV3q(object object_1)
	{
		pj49Hf4UDI7();
	}

	[CompilerGenerated]
	private void Xk79HomtSWk(object object_1)
	{
		XtV9HG5DYbe();
	}

	[CompilerGenerated]
	private void JCh9HkNkCrt(object object_1)
	{
		DqT9HhZBJuQ();
	}

	[CompilerGenerated]
	private void a279HAmedku(object object_1)
	{
		z5m9HSIex2j();
	}

	[CompilerGenerated]
	private void DgC9HFFHmbF(object object_1)
	{
		CDr9HW708yo();
	}

	[CompilerGenerated]
	private void g0m9HYB1AMG(object object_1)
	{
		IBk9H81PxgV();
	}

	[CompilerGenerated]
	private void fIc9Hdx2fgO(object object_1)
	{
		rIj9H5mocCv();
	}

	[CompilerGenerated]
	private void neB9Hp0SDV9(object object_1)
	{
		uZc9HI1gAOw();
	}

	[CompilerGenerated]
	private void QuD9HtjuITD(object object_1)
	{
		svS9HymmPAx();
	}

	internal static bool KVISAgQkSZnKR6TEORWy()
	{
		return fgoGZAQky0mkoIy6fPdR == null;
	}
}
