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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public class SteelITrussDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument zGaM4HjoSoM;

	private SteelITrussItem Qr0M4Ul3Mvc;

	private string k5jM4LYskQq = "Sẵn sàng";

	private SteelITrussSectionPreset zT6M4CXapGk;

	private SteelITrussMaterialPreset jeMM4iF4ci2;

	[CompilerGenerated]
	private ObservableCollection<SteelITrussItem> BN0M4eDQB8S;

	[CompilerGenerated]
	private ObservableCollection<SteelITrussComboItem> VeFM4lLgOgi;

	[CompilerGenerated]
	private List<SteelITrussSectionPreset> N1NM4MY2Wq1;

	[CompilerGenerated]
	private List<SteelITrussMaterialPreset> RUAM49L7Lqs;

	[CompilerGenerated]
	private readonly ICommand OpjM4x2Ob4u;

	[CompilerGenerated]
	private readonly ICommand MRdM4mLX7K8;

	[CompilerGenerated]
	private readonly ICommand q59M4jwDwgI;

	[CompilerGenerated]
	private readonly ICommand uxEM4NmTsfI;

	[CompilerGenerated]
	private readonly ICommand qyYM4cFZwQ2;

	[CompilerGenerated]
	private readonly ICommand xlMM4TqYbD0;

	[CompilerGenerated]
	private readonly ICommand ucXM435SlS8;

	[CompilerGenerated]
	private readonly ICommand baJM4ZUJRut;

	[CompilerGenerated]
	private readonly ICommand d6SM4PDeH9G;

	[CompilerGenerated]
	private readonly ICommand Hl8M4RAtAp8;

	[CompilerGenerated]
	private readonly ICommand GpgM4JvmYPc;

	[CompilerGenerated]
	private readonly ICommand K6ZM4DJMFbG;

	[CompilerGenerated]
	private readonly ICommand SpdM4bnXcx5;

	[CompilerGenerated]
	private readonly ICommand jBMM4vsIqe5;

	[CompilerGenerated]
	private readonly ICommand hLHM4BxmRcg;

	[CompilerGenerated]
	private readonly ICommand zr2M4GOGkgG;

	[CompilerGenerated]
	private readonly ICommand Ry4M4hJROof;

	internal static object WfFmgxQKdK2FBHaxpxJG;

	public ObservableCollection<SteelITrussItem> Items
	{
		[CompilerGenerated]
		get
		{
			return BN0M4eDQB8S;
		}
		[CompilerGenerated]
		set
		{
			BN0M4eDQB8S = value;
		}
	}

	public ObservableCollection<SteelITrussComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return VeFM4lLgOgi;
		}
		[CompilerGenerated]
		set
		{
			VeFM4lLgOgi = value;
		}
	}

	public List<SteelITrussSectionPreset> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return N1NM4MY2Wq1;
		}
		[CompilerGenerated]
		set
		{
			N1NM4MY2Wq1 = value;
		}
	}

	public List<SteelITrussMaterialPreset> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return RUAM49L7Lqs;
		}
		[CompilerGenerated]
		set
		{
			RUAM49L7Lqs = value;
		}
	}

	public SteelITrussItem SelectedItem
	{
		get
		{
			return Qr0M4Ul3Mvc;
		}
		set
		{
			if (Qr0M4Ul3Mvc != null && Qr0M4Ul3Mvc.Input != null)
			{
				Qr0M4Ul3Mvc.Input.PropertyChanged -= BywMEQkCSvK;
			}
			Qr0M4Ul3Mvc = value;
			if (Qr0M4Ul3Mvc != null && Qr0M4Ul3Mvc.Input != null)
			{
				Qr0M4Ul3Mvc.Input.PropertyChanged += BywMEQkCSvK;
			}
			AXJMEqSgbd6("SelectedItem");
			AXJMEqSgbd6("SelectedHtmlReport");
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
			return SteelITrussReportExporter.RjYM48kkgmr(SelectedItem);
		}
	}

	public string StatusText
	{
		get
		{
			return k5jM4LYskQq;
		}
		set
		{
			k5jM4LYskQq = value;
			AXJMEqSgbd6("StatusText");
		}
	}

	public SteelITrussSectionPreset SelectedSectionPreset
	{
		get
		{
			return zT6M4CXapGk;
		}
		set
		{
			zT6M4CXapGk = value;
			AXJMEqSgbd6("SelectedSectionPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionName = value.Name;
				SelectedItem.Input.HeightHMm = value.HeightHMm;
				SelectedItem.Input.FlangeWidthBMm = value.FlangeWidthBMm;
				SelectedItem.Input.WebThicknessTwMm = value.WebThicknessTwMm;
				SelectedItem.Input.FlangeThicknessTfMm = value.FlangeThicknessTfMm;
				vJ0ME65IZZj();
			}
		}
	}

	public SteelITrussMaterialPreset SelectedMaterialPreset
	{
		get
		{
			return jeMM4iF4ci2;
		}
		set
		{
			jeMM4iF4ci2 = value;
			AXJMEqSgbd6("SelectedMaterialPreset");
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.FuMpa = value.FuMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				vJ0ME65IZZj();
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
			return OpjM4x2Ob4u;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return MRdM4mLX7K8;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return q59M4jwDwgI;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return uxEM4NmTsfI;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return qyYM4cFZwQ2;
		}
	}

	public ICommand PickRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return xlMM4TqYbD0;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return ucXM435SlS8;
		}
	}

	public ICommand DeleteMemberCommand
	{
		[CompilerGenerated]
		get
		{
			return baJM4ZUJRut;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return d6SM4PDeH9G;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Hl8M4RAtAp8;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return GpgM4JvmYPc;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return K6ZM4DJMFbG;
		}
	}

	public ICommand ExportBatchHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return SpdM4bnXcx5;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return jBMM4vsIqe5;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return hLHM4BxmRcg;
		}
	}

	public ICommand ApplyMaterialToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return zr2M4GOGkgG;
		}
	}

	public ICommand ApplyFactorsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Ry4M4hJROof;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelITrussDesignViewModel(UIDocument uidocument_1)
	{
		zGaM4HjoSoM = uidocument_1;
		Items = new ObservableCollection<SteelITrussItem>();
		AvailableCombosList = new ObservableCollection<SteelITrussComboItem>();
		HwNMEhQxOo4();
		OpjM4x2Ob4u = new SteelITrussRelayCommand((object object_1) =>
		{
			vD8MEIMAnJ8();
		});
		MRdM4mLX7K8 = new SteelITrussRelayCommand((object object_1) =>
		{
			yjoME0nhNOf();
		});
		q59M4jwDwgI = new SteelITrussRelayCommand((object object_1) =>
		{
			mokME21fujd(bool_0: true);
		});
		uxEM4NmTsfI = new SteelITrussRelayCommand((object object_1) =>
		{
			mokME21fujd(bool_0: false);
		});
		qyYM4cFZwQ2 = new SteelITrussRelayCommand((object object_1) =>
		{
			UdXMEfkxkQS();
		});
		xlMM4TqYbD0 = new SteelITrussRelayCommand((object object_1) =>
		{
			DLgMEyXGr2a();
		});
		ucXM435SlS8 = new SteelITrussRelayCommand((object object_1) =>
		{
			fcpMESUO9yQ();
		});
		baJM4ZUJRut = new SteelITrussRelayCommand((object object_1) =>
		{
			EfOMEWEbm8U();
		});
		d6SM4PDeH9G = new SteelITrussRelayCommand((object object_1) =>
		{
			f2LME8LsOaW();
		});
		Hl8M4RAtAp8 = new SteelITrussRelayCommand((object object_1) =>
		{
			vJ0ME65IZZj();
		});
		GpgM4JvmYPc = new SteelITrussRelayCommand((object object_1) =>
		{
			DeDMEr30AkI();
		});
		K6ZM4DJMFbG = new SteelITrussRelayCommand((object object_1) =>
		{
			letME1DDRll();
		});
		SpdM4bnXcx5 = new SteelITrussRelayCommand((object object_1) =>
		{
			SAAME77wQdL();
		});
		jBMM4vsIqe5 = new SteelITrussRelayCommand((object object_1) =>
		{
			pFNMEOKOlbb();
		});
		hLHM4BxmRcg = new SteelITrussRelayCommand((object object_1) =>
		{
			TEpMEX5ydn4();
		});
		zr2M4GOGkgG = new SteelITrussRelayCommand((object object_1) =>
		{
			lQ9ME5u4V6w();
		});
		Ry4M4hJROof = new SteelITrussRelayCommand((object object_1) =>
		{
			jqlMEuVvJct();
		});
		UBhMEwfYLWT();
	}

	private void HwNMEhQxOo4()
	{
		SectionPresets = new List<SteelITrussSectionPreset>
		{
			new SteelITrussSectionPreset
			{
				Name = "Welded I 268x212x5x10",
				HeightHMm = 268.0,
				FlangeWidthBMm = 212.0,
				WebThicknessTwMm = 5.0,
				FlangeThicknessTfMm = 10.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 150x75x5x7",
				HeightHMm = 150.0,
				FlangeWidthBMm = 75.0,
				WebThicknessTwMm = 5.0,
				FlangeThicknessTfMm = 7.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 200x100x5.5x8",
				HeightHMm = 200.0,
				FlangeWidthBMm = 100.0,
				WebThicknessTwMm = 5.5,
				FlangeThicknessTfMm = 8.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 250x125x6x9",
				HeightHMm = 250.0,
				FlangeWidthBMm = 125.0,
				WebThicknessTwMm = 6.0,
				FlangeThicknessTfMm = 9.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 300x150x6.5x9",
				HeightHMm = 300.0,
				FlangeWidthBMm = 150.0,
				WebThicknessTwMm = 6.5,
				FlangeThicknessTfMm = 9.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 350x175x7x11",
				HeightHMm = 350.0,
				FlangeWidthBMm = 175.0,
				WebThicknessTwMm = 7.0,
				FlangeThicknessTfMm = 11.0
			},
			new SteelITrussSectionPreset
			{
				Name = "I 400x200x8x13",
				HeightHMm = 400.0,
				FlangeWidthBMm = 200.0,
				WebThicknessTwMm = 8.0,
				FlangeThicknessTfMm = 13.0
			},
			new SteelITrussSectionPreset
			{
				Name = "H 100x100x6x8",
				HeightHMm = 100.0,
				FlangeWidthBMm = 100.0,
				WebThicknessTwMm = 6.0,
				FlangeThicknessTfMm = 8.0
			},
			new SteelITrussSectionPreset
			{
				Name = "H 150x150x7x10",
				HeightHMm = 150.0,
				FlangeWidthBMm = 150.0,
				WebThicknessTwMm = 7.0,
				FlangeThicknessTfMm = 10.0
			},
			new SteelITrussSectionPreset
			{
				Name = "H 200x200x8x12",
				HeightHMm = 200.0,
				FlangeWidthBMm = 200.0,
				WebThicknessTwMm = 8.0,
				FlangeThicknessTfMm = 12.0
			},
			new SteelITrussSectionPreset
			{
				Name = "H 250x250x9x14",
				HeightHMm = 250.0,
				FlangeWidthBMm = 250.0,
				WebThicknessTwMm = 9.0,
				FlangeThicknessTfMm = 14.0
			},
			new SteelITrussSectionPreset
			{
				Name = "H 300x300x10x15",
				HeightHMm = 300.0,
				FlangeWidthBMm = 300.0,
				WebThicknessTwMm = 10.0,
				FlangeThicknessTfMm = 15.0
			}
		};
		MaterialPresets = new List<SteelITrussMaterialPreset>
		{
			new SteelITrussMaterialPreset
			{
				Name = "SS400",
				DisplayText = "SS400 (fy=245, fu=400)",
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelITrussMaterialPreset
			{
				Name = "CCT38",
				DisplayText = "CCT38 (fy=240, fu=380)",
				FyMpa = 240.0,
				FuMpa = 380.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelITrussMaterialPreset
			{
				Name = "Q235",
				DisplayText = "Q235 (fy=235, fu=370)",
				FyMpa = 235.0,
				FuMpa = 370.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelITrussMaterialPreset
			{
				Name = "Q345",
				DisplayText = "Q345 (fy=345, fu=510)",
				FyMpa = 345.0,
				FuMpa = 510.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelITrussMaterialPreset
			{
				Name = "S275",
				DisplayText = "S275 (fy=275, fu=430)",
				FyMpa = 275.0,
				FuMpa = 430.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			},
			new SteelITrussMaterialPreset
			{
				Name = "S355",
				DisplayText = "S355 (fy=355, fu=510)",
				FyMpa = 355.0,
				FuMpa = 510.0,
				GammaM = 1.05,
				GammaC = 0.9,
				ElasticModulusMpa = 206000.0
			}
		};
		jeMM4iF4ci2 = MaterialPresets[0];
		zT6M4CXapGk = SectionPresets[0];
	}

	private void UBhMEwfYLWT()
	{
		SteelITrussItem steelITrussItem2 = new SteelITrussItem();
		steelITrussItem2.Input.MemberLabel = "101";
		steelITrussItem2.Input.SectionName = "Welded I 268x212x5x10";
		steelITrussItem2.Input.StationM = 0.0;
		steelITrussItem2.Input.LengthM = 5.72;
		steelITrussItem2.Input.HeightHMm = 268.0;
		steelITrussItem2.Input.FlangeWidthBMm = 212.0;
		steelITrussItem2.Input.WebThicknessTwMm = 5.0;
		steelITrussItem2.Input.FlangeThicknessTfMm = 10.0;
		steelITrussItem2.Input.ComboName = "ULS_MAX";
		steelITrussItem2.Input.AxialForceNKn = -114.0;
		steelITrussItem2.Input.MuX = 0.9;
		steelITrussItem2.Input.MuY = 0.9;
		steelITrussItem2.Input.FyMpa = 245.0;
		steelITrussItem2.Input.FuMpa = 400.0;
		steelITrussItem2.Input.GammaM = 1.05;
		steelITrussItem2.Input.GammaC = 0.9;
		steelITrussItem2.Input.LamLimitComp = 200.0;
		steelITrussItem2.Input.LamLimitTens = 400.0;
		Items.Add(steelITrussItem2);
		SteelITrussItem steelITrussItem3 = new SteelITrussItem();
		steelITrussItem3.Input.MemberLabel = "102";
		steelITrussItem3.Input.SectionName = "I 250x125x6x9";
		steelITrussItem3.Input.StationM = 0.0;
		steelITrussItem3.Input.LengthM = 4.5;
		steelITrussItem3.Input.HeightHMm = 250.0;
		steelITrussItem3.Input.FlangeWidthBMm = 125.0;
		steelITrussItem3.Input.WebThicknessTwMm = 6.0;
		steelITrussItem3.Input.FlangeThicknessTfMm = 9.0;
		steelITrussItem3.Input.ComboName = "ULS_COMP";
		steelITrussItem3.Input.AxialForceNKn = -180.0;
		steelITrussItem3.Input.MuX = 0.9;
		steelITrussItem3.Input.MuY = 0.9;
		steelITrussItem3.Input.FyMpa = 245.0;
		steelITrussItem3.Input.FuMpa = 400.0;
		steelITrussItem3.Input.GammaM = 1.05;
		steelITrussItem3.Input.GammaC = 0.9;
		steelITrussItem3.Input.LamLimitComp = 200.0;
		steelITrussItem3.Input.LamLimitTens = 400.0;
		Items.Add(steelITrussItem3);
		SteelITrussItem steelITrussItem4 = new SteelITrussItem();
		steelITrussItem4.Input.MemberLabel = "103";
		steelITrussItem4.Input.SectionName = "H 200x200x8x12";
		steelITrussItem4.Input.StationM = 0.0;
		steelITrussItem4.Input.LengthM = 6.0;
		steelITrussItem4.Input.HeightHMm = 200.0;
		steelITrussItem4.Input.FlangeWidthBMm = 200.0;
		steelITrussItem4.Input.WebThicknessTwMm = 8.0;
		steelITrussItem4.Input.FlangeThicknessTfMm = 12.0;
		steelITrussItem4.Input.ComboName = "ULS_TENS";
		steelITrussItem4.Input.AxialForceNKn = 250.0;
		steelITrussItem4.Input.MuX = 1.0;
		steelITrussItem4.Input.MuY = 1.0;
		steelITrussItem4.Input.FyMpa = 245.0;
		steelITrussItem4.Input.FuMpa = 400.0;
		steelITrussItem4.Input.GammaM = 1.05;
		steelITrussItem4.Input.GammaC = 0.9;
		steelITrussItem4.Input.LamLimitComp = 200.0;
		steelITrussItem4.Input.LamLimitTens = 400.0;
		Items.Add(steelITrussItem4);
		DeDMEr30AkI();
		SelectedItem = Items[0];
	}

	private void BywMEQkCSvK(object sender, PropertyChangedEventArgs e)
	{
		if (SelectedItem != null)
		{
			vJ0ME65IZZj();
		}
	}

	public void vJ0ME65IZZj()
	{
		if (SelectedItem?.Input != null)
		{
			SelectedItem.Result = SteelITrussCalculator.Calculate(SelectedItem.Input);
			SelectedItem.HisMETNoacP();
			AXJMEqSgbd6("SelectedItem");
			AXJMEqSgbd6("SelectedHtmlReport");
			StatusText = $"Đã tính xong thanh #{SelectedItem.ElementLabel} ({SelectedItem.Name}): {SelectedItem.Result.OverallText}";
		}
	}

	public void DeDMEr30AkI()
	{
		if (Items == null || Items.Count == 0)
		{
			return;
		}
		foreach (SteelITrussItem item in Items)
		{
			item.Result = SteelITrussCalculator.Calculate(item.Input);
			item.HisMETNoacP();
		}
		if (SelectedItem != null)
		{
			AXJMEqSgbd6("SelectedItem");
			AXJMEqSgbd6("SelectedHtmlReport");
		}
		StatusText = $"Đã kiểm toán toàn bộ {Items.Count} cấu kiện thép chữ I theo TCVN 5575:2024.";
	}

	private void TEpMEX5ydn4()
	{
		if (SelectedItem?.Result?.FullExplanationText != null)
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationText);
				StatusText = "Đã sao chép toàn bộ thuyết minh cấu kiện vào Clipboard!";
			}
			catch (Exception ex)
			{
				StatusText = "Không thể sao chép Clipboard: " + ex.Message;
			}
		}
	}

	private void yjoME0nhNOf()
	{
		List<string> list = SteelITrussEtabsReader.jq5M42c8X29(out var string_);
		AvailableCombosList.Clear();
		foreach (string item in list)
		{
			AvailableCombosList.Add(new SteelITrussComboItem
			{
				Name = item,
				IsSelected = true
			});
		}
		StatusText = string_;
		AXJMEqSgbd6("SelectedCombosSummary");
	}

	private void mokME21fujd(bool bool_0)
	{
		foreach (SteelITrussComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = bool_0;
		}
		AXJMEqSgbd6("SelectedCombosSummary");
	}

	private void UdXMEfkxkQS()
	{
		foreach (SteelITrussComboItem availableCombos in AvailableCombosList)
		{
			string text = availableCombos.Name.ToUpperInvariant();
			availableCombos.IsSelected = text.Contains("ULS") || text.Contains("TTGH1") || text.Contains("COMBO") || text.Contains("BAO");
		}
		AXJMEqSgbd6("SelectedCombosSummary");
	}

	private void vD8MEIMAnJ8()
	{
		List<SteelITrussItem> list = SteelITrussEtabsReader.sJ4M4fwtYWx((from c in AvailableCombosList
			where c.IsSelected
			select c.Name).ToList(), out var string_);
		if (list != null && list.Count > 0)
		{
			Items.Clear();
			foreach (SteelITrussItem item in list)
			{
				Items.Add(item);
			}
			DeDMEr30AkI();
			SelectedItem = Items.FirstOrDefault();
		}
		StatusText = string_;
	}

	private void DLgMEyXGr2a()
	{
		if (zGaM4HjoSoM == null)
		{
			StatusText = "Không có kết nối Revit Document.";
			return;
		}
		List<SteelITrussItem> list = SteelITrussRevitReader.Fe1M47K9H8N(zGaM4HjoSoM);
		if (list == null || list.Count <= 0)
		{
			StatusText = "Chưa chọn thanh Structural Framing hoặc Column chữ I nào trong Revit.";
			return;
		}
		foreach (SteelITrussItem item in list)
		{
			Items.Add(item);
		}
		DeDMEr30AkI();
		SelectedItem = list.LastOrDefault();
		StatusText = $"Đã đọc {list.Count} cấu kiện thép chữ I từ mô hình Revit.";
	}

	private void fcpMESUO9yQ()
	{
		SteelITrussItem steelITrussItem2 = new SteelITrussItem();
		steelITrussItem2.Input.MemberLabel = (Items.Count + 101).ToString();
		steelITrussItem2.Input.SectionName = ((SelectedSectionPreset != null) ? SelectedSectionPreset.Name : "Welded I 268x212x5x10");
		steelITrussItem2.Input.HeightHMm = ((SelectedSectionPreset == null) ? 268.0 : SelectedSectionPreset.HeightHMm);
		steelITrussItem2.Input.FlangeWidthBMm = ((SelectedSectionPreset != null) ? SelectedSectionPreset.FlangeWidthBMm : 212.0);
		steelITrussItem2.Input.WebThicknessTwMm = ((SelectedSectionPreset != null) ? SelectedSectionPreset.WebThicknessTwMm : 5.0);
		steelITrussItem2.Input.FlangeThicknessTfMm = ((SelectedSectionPreset == null) ? 10.0 : SelectedSectionPreset.FlangeThicknessTfMm);
		steelITrussItem2.Input.LengthM = 5.72;
		steelITrussItem2.Input.AxialForceNKn = -114.0;
		steelITrussItem2.Input.ComboName = "ULS_COMP";
		steelITrussItem2.Input.MuX = 0.9;
		steelITrussItem2.Input.MuY = 0.9;
		steelITrussItem2.Input.FyMpa = ((SelectedMaterialPreset == null) ? 245.0 : SelectedMaterialPreset.FyMpa);
		steelITrussItem2.Input.FuMpa = ((SelectedMaterialPreset == null) ? 400.0 : SelectedMaterialPreset.FuMpa);
		steelITrussItem2.Input.GammaM = ((SelectedMaterialPreset == null) ? 1.05 : SelectedMaterialPreset.GammaM);
		steelITrussItem2.Input.GammaC = ((SelectedMaterialPreset != null) ? SelectedMaterialPreset.GammaC : 0.9);
		steelITrussItem2.Result = SteelITrussCalculator.Calculate(steelITrussItem2.Input);
		Items.Add(steelITrussItem2);
		SelectedItem = steelITrussItem2;
		StatusText = "Đã thêm thanh #" + steelITrussItem2.ElementLabel + " vào danh sách.";
	}

	private void EfOMEWEbm8U()
	{
		if (SelectedItem != null)
		{
			int val = Items.IndexOf(SelectedItem);
			Items.Remove(SelectedItem);
			if (Items.Count <= 0)
			{
				SelectedItem = null;
			}
			else
			{
				SelectedItem = Items[Math.Min(val, Items.Count - 1)];
			}
			StatusText = "Đã xóa phần tử đã chọn.";
		}
	}

	private void f2LME8LsOaW()
	{
		Items.Clear();
		SelectedItem = null;
		StatusText = "Đã xóa toàn bộ danh sách cấu kiện.";
	}

	private void lQ9ME5u4V6w()
	{
		if (SelectedMaterialPreset == null || Items.Count == 0)
		{
			return;
		}
		foreach (SteelITrussItem item in Items)
		{
			item.Input.FyMpa = SelectedMaterialPreset.FyMpa;
			item.Input.FuMpa = SelectedMaterialPreset.FuMpa;
			item.Input.ElasticModulusMpa = SelectedMaterialPreset.ElasticModulusMpa;
			item.Input.GammaM = SelectedMaterialPreset.GammaM;
			item.Input.GammaC = SelectedMaterialPreset.GammaC;
		}
		DeDMEr30AkI();
		StatusText = $"Đã áp dụng mác thép {SelectedMaterialPreset.Name} cho toàn bộ {Items.Count} cấu kiện.";
	}

	private void jqlMEuVvJct()
	{
		if (SelectedItem == null || Items.Count == 0)
		{
			return;
		}
		double muX = SelectedItem.Input.MuX;
		double muY = SelectedItem.Input.MuY;
		double gammaC = SelectedItem.Input.GammaC;
		foreach (SteelITrussItem item in Items)
		{
			item.Input.MuX = muX;
			item.Input.MuY = muY;
			item.Input.GammaC = gammaC;
		}
		DeDMEr30AkI();
		StatusText = $"Đã áp dụng hệ số μx={muX}, μy={muY}, γc={gammaC} cho toàn bộ cấu kiện.";
	}

	private void letME1DDRll()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				SteelITrussReportExporter.NvaM4WK2g8b(SelectedItem);
				StatusText = "Đã xuất thuyết minh thanh '" + SelectedItem.Name + "'.";
				return;
			}
			catch (Exception ex)
			{
				StatusText = "Lỗi khi xuất HTML: " + ex.Message;
				return;
			}
		}
		StatusText = "Vui lòng chọn hoặc tính toán cấu kiện trước khi xuất thuyết minh.";
	}

	private void SAAME77wQdL()
	{
		if (Items.Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "HTML Files (*.html)|*.html",
				FileName = $"ThietKeThepChuI_HangLoat_{DateTime.Now:yyyyMMdd_HHmm}.html"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				try
				{
					SteelITrussReportExporter.jKMM45pUvt6(saveFileDialog.FileName, Items.ToList());
					StatusText = "Đã xuất báo cáo HTML thành công: " + Path.GetFileName(saveFileDialog.FileName);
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

	private void pFNMEOKOlbb()
	{
		if (Items.Count == 0)
		{
			StatusText = "Danh sách cấu kiện đang trống.";
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "CSV Files (*.csv)|*.csv",
			FileName = $"ThietKeThepChuI_{DateTime.Now:yyyyMMdd_HHmm}.csv"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Ten,PhanTu,ViTri_m,ChieuDai_m,H_mm,B_mm,tw_mm,tf_mm,A_cm2,ToHop,N_kN,L0x_m,L0y_m,ix_cm,iy_cm,LamX,LamY,LamMax,LamLimit,PhiMin,FS_Percent,TrangThai");
			foreach (SteelITrussItem item in Items)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(22, 22, stringBuilder2);
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.StationM);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LengthM);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.HeightHMm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.FlangeWidthBMm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.WebThicknessTwMm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.FlangeThicknessTfMm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.AreaCm2);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.ComboName);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.AxialForceNKn);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LengthXM);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LengthYM);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.RadiusIxCm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.RadiusIyCm);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LamX);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LamY);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LamMax);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.LamLimit);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.PhiMin);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.FsRatio * 100.0, "F1");
				handler.AppendLiteral("%,");
				handler.AppendFormatted(item.CheckStatusText);
				stringBuilder2.AppendLine(ref handler);
			}
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), Encoding.UTF8);
			StatusText = "Đã xuất file CSV thành công: " + Path.GetFileName(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi xuất CSV: " + ex.Message;
		}
	}

	protected void AXJMEqSgbd6([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private void RX8MEg63VQQ(object object_1)
	{
		vD8MEIMAnJ8();
	}

	[CompilerGenerated]
	private void vJZMEaL6jcq(object object_1)
	{
		yjoME0nhNOf();
	}

	[CompilerGenerated]
	private void iLuMEKwTD6p(object object_1)
	{
		mokME21fujd(bool_0: true);
	}

	[CompilerGenerated]
	private void Y93MEE2Rf9e(object object_1)
	{
		mokME21fujd(bool_0: false);
	}

	[CompilerGenerated]
	private void UlVME4jWskt(object object_1)
	{
		UdXMEfkxkQS();
	}

	[CompilerGenerated]
	private void hRNMEoYqLtw(object object_1)
	{
		DLgMEyXGr2a();
	}

	[CompilerGenerated]
	private void DPYMEk2T0Qt(object object_1)
	{
		fcpMESUO9yQ();
	}

	[CompilerGenerated]
	private void dZgMEAMNeXI(object object_1)
	{
		EfOMEWEbm8U();
	}

	[CompilerGenerated]
	private void B89MEFLWsnr(object object_1)
	{
		f2LME8LsOaW();
	}

	[CompilerGenerated]
	private void xsCMEYrplNT(object object_1)
	{
		vJ0ME65IZZj();
	}

	[CompilerGenerated]
	private void T7CMEdR79mB(object object_1)
	{
		DeDMEr30AkI();
	}

	[CompilerGenerated]
	private void nRYMEpaHZRE(object object_1)
	{
		letME1DDRll();
	}

	[CompilerGenerated]
	private void SDkMEtx07dh(object object_1)
	{
		SAAME77wQdL();
	}

	[CompilerGenerated]
	private void G7hMEz6rZrM(object object_1)
	{
		pFNMEOKOlbb();
	}

	[CompilerGenerated]
	private void IMXM4VJ0U9x(object object_1)
	{
		TEpMEX5ydn4();
	}

	[CompilerGenerated]
	private void frxM4n1r49u(object object_1)
	{
		lQ9ME5u4V6w();
	}

	[CompilerGenerated]
	private void c9GM4s3B2pg(object object_1)
	{
		jqlMEuVvJct();
	}

	internal static bool bq9b7NQKpW1gxEtI2UBt()
	{
		return WfFmgxQKdK2FBHaxpxJG == null;
	}
}
