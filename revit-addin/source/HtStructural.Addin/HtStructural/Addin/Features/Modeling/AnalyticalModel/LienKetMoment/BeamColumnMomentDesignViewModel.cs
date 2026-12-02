using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentDesignViewModel : INotifyPropertyChanged, IDisposable
{
	private bool XVAx6q7IhTW;

	private string atUx6gKJT7L = "San sang tinh toan.";

	private BeamColumnMomentConnectionItem WRKx6aEvBkT;

	private bool k4Px6KakSVH = true;

	[CompilerGenerated]
	private ObservableCollection<BeamColumnMomentConnectionItem> xVkx6E3iBsu = new ObservableCollection<BeamColumnMomentConnectionItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamColumnMomentEtabsComboItem> dMVx64q8STo = new ObservableCollection<BeamColumnMomentEtabsComboItem>();

	[CompilerGenerated]
	private Action Wt7x6op2ojN;

	[CompilerGenerated]
	private readonly List<BeamColumnMomentSectionPreset> tNBx6k8axox = new List<BeamColumnMomentSectionPreset>
	{
		new BeamColumnMomentSectionPreset
		{
			Name = "I 500x200x6x10",
			DisplayText = "I 500x200x6x10 (Mau CT1)",
			HeightMm = 500.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 6.0,
			FlangeThicknessMm = 10.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 600x200x8x12",
			DisplayText = "I 600x200x8x12",
			HeightMm = 600.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 8.0,
			FlangeThicknessMm = 12.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 450x200x8x12",
			DisplayText = "I 450x200x8x12",
			HeightMm = 450.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 8.0,
			FlangeThicknessMm = 12.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 400x200x8x13",
			DisplayText = "I 400x200x8x13",
			HeightMm = 400.0,
			FlangeWidthMm = 200.0,
			WebThicknessMm = 8.0,
			FlangeThicknessMm = 13.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 350x175x7x11",
			DisplayText = "I 350x175x7x11",
			HeightMm = 350.0,
			FlangeWidthMm = 175.0,
			WebThicknessMm = 7.0,
			FlangeThicknessMm = 11.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 300x150x6.5x9",
			DisplayText = "I 300x150x6.5x9",
			HeightMm = 300.0,
			FlangeWidthMm = 150.0,
			WebThicknessMm = 6.5,
			FlangeThicknessMm = 9.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "I 700x250x10x16",
			DisplayText = "I 700x250x10x16",
			HeightMm = 700.0,
			FlangeWidthMm = 250.0,
			WebThicknessMm = 10.0,
			FlangeThicknessMm = 16.0
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentSectionPreset> eg0x6AucZI4 = new List<BeamColumnMomentSectionPreset>
	{
		new BeamColumnMomentSectionPreset
		{
			Name = "H 400x400x12x20",
			DisplayText = "H 400x400x12x20 (Cot mau)",
			HeightMm = 400.0,
			FlangeWidthMm = 400.0,
			WebThicknessMm = 12.0,
			FlangeThicknessMm = 20.0,
			RootRadiusMm = 16.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "H 350x350x12x19",
			DisplayText = "H 350x350x12x19",
			HeightMm = 350.0,
			FlangeWidthMm = 350.0,
			WebThicknessMm = 12.0,
			FlangeThicknessMm = 19.0,
			RootRadiusMm = 14.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "H 300x300x10x15",
			DisplayText = "H 300x300x10x15",
			HeightMm = 300.0,
			FlangeWidthMm = 300.0,
			WebThicknessMm = 10.0,
			FlangeThicknessMm = 15.0,
			RootRadiusMm = 13.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "H 450x300x10x16",
			DisplayText = "H 450x300x10x16",
			HeightMm = 450.0,
			FlangeWidthMm = 300.0,
			WebThicknessMm = 10.0,
			FlangeThicknessMm = 16.0,
			RootRadiusMm = 15.0
		},
		new BeamColumnMomentSectionPreset
		{
			Name = "H 500x300x11x18",
			DisplayText = "H 500x300x11x18",
			HeightMm = 500.0,
			FlangeWidthMm = 300.0,
			WebThicknessMm = 11.0,
			FlangeThicknessMm = 18.0,
			RootRadiusMm = 16.0
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentSteelPreset> iAax6FlRO9C = new List<BeamColumnMomentSteelPreset>
	{
		new BeamColumnMomentSteelPreset
		{
			Name = "CCT38",
			DisplayText = "CCT38 (fy=240, fu=380)",
			FyMpa = 240.0,
			FuMpa = 380.0,
			GammaM = 1.05
		},
		new BeamColumnMomentSteelPreset
		{
			Name = "SS400",
			DisplayText = "SS400 (fy=235, fu=400)",
			FyMpa = 235.0,
			FuMpa = 400.0,
			GammaM = 1.05
		},
		new BeamColumnMomentSteelPreset
		{
			Name = "Q235B",
			DisplayText = "Q235B (fy=235, fu=375)",
			FyMpa = 235.0,
			FuMpa = 375.0,
			GammaM = 1.05
		},
		new BeamColumnMomentSteelPreset
		{
			Name = "Q345B",
			DisplayText = "Q345B (fy=345, fu=470)",
			FyMpa = 345.0,
			FuMpa = 470.0,
			GammaM = 1.05
		},
		new BeamColumnMomentSteelPreset
		{
			Name = "S275",
			DisplayText = "S275 (fy=275, fu=410)",
			FyMpa = 275.0,
			FuMpa = 410.0,
			GammaM = 1.05
		},
		new BeamColumnMomentSteelPreset
		{
			Name = "S355",
			DisplayText = "S355 (fy=355, fu=470)",
			FyMpa = 355.0,
			FuMpa = 470.0,
			GammaM = 1.05
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentBoltGradePreset> d3ex6Y9MFTu = new List<BeamColumnMomentBoltGradePreset>
	{
		new BeamColumnMomentBoltGradePreset
		{
			GradeName = "8.8",
			DisplayText = "Cấp bền 8.8 (fvb=332, ftb=448 MPa)",
			FubMpa = 830.0,
			FybMpa = 660.0,
			FvbMpa = 332.0,
			FtbMpa = 448.0
		},
		new BeamColumnMomentBoltGradePreset
		{
			GradeName = "10.9",
			DisplayText = "Cấp bền 10.9 (fvb=416, ftb=728 MPa)",
			FubMpa = 1040.0,
			FybMpa = 940.0,
			FvbMpa = 416.0,
			FtbMpa = 728.0
		},
		new BeamColumnMomentBoltGradePreset
		{
			GradeName = "12.9",
			DisplayText = "Cấp bền 12.9 (fvb=427, ftb=854 MPa)",
			FubMpa = 1220.0,
			FybMpa = 1100.0,
			FvbMpa = 427.0,
			FtbMpa = 854.0
		},
		new BeamColumnMomentBoltGradePreset
		{
			GradeName = "5.6",
			DisplayText = "Cấp bền 5.6 (fvb=210, ftb=225 MPa)",
			FubMpa = 500.0,
			FybMpa = 300.0,
			FvbMpa = 210.0,
			FtbMpa = 225.0
		},
		new BeamColumnMomentBoltGradePreset
		{
			GradeName = "5.8",
			DisplayText = "Cấp bền 5.8 (fvb=210, ftb=210 MPa)",
			FubMpa = 500.0,
			FybMpa = 400.0,
			FvbMpa = 210.0,
			FtbMpa = 210.0
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentBoltSizePreset> BM8x6duul4n = new List<BeamColumnMomentBoltSizePreset>
	{
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M16",
			DiameterMm = 16.0,
			GrossAreaMm2 = 201.0,
			NetAreaMm2 = 157.0,
			DefaultFMm = 50.0,
			DefaultBMm = 50.0,
			DefaultCMm = 60.0,
			DefaultPMm = 120.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M20",
			DiameterMm = 20.0,
			GrossAreaMm2 = 314.0,
			NetAreaMm2 = 245.0,
			DefaultFMm = 50.0,
			DefaultBMm = 50.0,
			DefaultCMm = 60.0,
			DefaultPMm = 120.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M22",
			DiameterMm = 22.0,
			GrossAreaMm2 = 380.0,
			NetAreaMm2 = 303.0,
			DefaultFMm = 55.0,
			DefaultBMm = 60.0,
			DefaultCMm = 70.0,
			DefaultPMm = 130.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M24",
			DiameterMm = 24.0,
			GrossAreaMm2 = 452.0,
			NetAreaMm2 = 353.0,
			DefaultFMm = 60.0,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPMm = 150.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M27",
			DiameterMm = 27.0,
			GrossAreaMm2 = 572.0,
			NetAreaMm2 = 459.0,
			DefaultFMm = 60.0,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPMm = 160.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M30",
			DiameterMm = 30.0,
			GrossAreaMm2 = 706.0,
			NetAreaMm2 = 561.0,
			DefaultFMm = 60.0,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPMm = 200.0
		},
		new BeamColumnMomentBoltSizePreset
		{
			SizeName = "M36",
			DiameterMm = 36.0,
			GrossAreaMm2 = 1017.0,
			NetAreaMm2 = 816.0,
			DefaultFMm = 60.0,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPMm = 200.0
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentOptionItem<MomentEndPlatePattern>> fuhx6psUfSx = new List<BeamColumnMomentOptionItem<MomentEndPlatePattern>>
	{
		new BeamColumnMomentOptionItem<MomentEndPlatePattern>
		{
			Value = MomentEndPlatePattern.ExtendedOneSide,
			DisplayName = "Nhô 1 phía (cánh trên)"
		},
		new BeamColumnMomentOptionItem<MomentEndPlatePattern>
		{
			Value = MomentEndPlatePattern.ExtendedBothSides,
			DisplayName = "Nhô 2 phía đối xứng"
		},
		new BeamColumnMomentOptionItem<MomentEndPlatePattern>
		{
			Value = MomentEndPlatePattern.Flush,
			DisplayName = "Mặt bích phẳng (bằng mép cánh)"
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentOptionItem<MomentStiffenerPattern>> KHNx6tI4STa = new List<BeamColumnMomentOptionItem<MomentStiffenerPattern>>
	{
		new BeamColumnMomentOptionItem<MomentStiffenerPattern>
		{
			Value = MomentStiffenerPattern.None,
			DisplayName = "Không sườn"
		},
		new BeamColumnMomentOptionItem<MomentStiffenerPattern>
		{
			Value = MomentStiffenerPattern.TopFlange,
			DisplayName = "Sườn cánh trên"
		},
		new BeamColumnMomentOptionItem<MomentStiffenerPattern>
		{
			Value = MomentStiffenerPattern.BothFlanges,
			DisplayName = "Sườn cả 2 cánh"
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentOptionItem<MomentWeldMethod>> jEyx6zIr7VR = new List<BeamColumnMomentOptionItem<MomentWeldMethod>>
	{
		new BeamColumnMomentOptionItem<MomentWeldMethod>
		{
			Value = MomentWeldMethod.Manual,
			DisplayName = "Hàn tay (βf=0.7, βs=1.0)"
		},
		new BeamColumnMomentOptionItem<MomentWeldMethod>
		{
			Value = MomentWeldMethod.AutoSmallWire,
			DisplayName = "Hàn bán tự động d=1.4-2mm (βf=0.8, βs=1.0)"
		},
		new BeamColumnMomentOptionItem<MomentWeldMethod>
		{
			Value = MomentWeldMethod.AutoLargeWire,
			DisplayName = "Hàn tự động d=3-5mm (βf=0.9, βs=1.05)"
		}
	};

	[CompilerGenerated]
	private readonly List<BeamColumnMomentBoltLayoutPreset> XuGxrVWRY3Y = new List<BeamColumnMomentBoltLayoutPreset>
	{
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Ext_8",
			DisplayText = "8 bu lông (4 hàng: 1 ngoài, 3 trong - Chuẩn)",
			RowCount = 4,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 2*110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Ext_4",
			DisplayText = "4 bu lông (2 hàng: 1 ngoài, 1 trong)",
			RowCount = 2,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Ext_6",
			DisplayText = "6 bu lông (3 hàng: 1 ngoài, 2 trong)",
			RowCount = 3,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Ext_10",
			DisplayText = "10 bu lông (5 hàng: 1 ngoài, 4 trong)",
			RowCount = 5,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 3*110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Ext_12",
			DisplayText = "12 bu lông (6 hàng: 1 ngoài, 5 trong)",
			RowCount = 6,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 4*110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Flush_4",
			DisplayText = "4 bu lông bằng cánh (Flush: 2 hàng trong)",
			RowCount = 2,
			Pattern = MomentEndPlatePattern.Flush,
			DefaultBMm = 0.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 35.0,
			TopLayers = "80 110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Flush_6",
			DisplayText = "6 bu lông bằng cánh (Flush: 3 hàng trong)",
			RowCount = 3,
			Pattern = MomentEndPlatePattern.Flush,
			DefaultBMm = 0.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 35.0,
			TopLayers = "80 2*110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Flush_8",
			DisplayText = "8 bu lông bằng cánh (Flush: 4 hàng trong)",
			RowCount = 4,
			Pattern = MomentEndPlatePattern.Flush,
			DefaultBMm = 0.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 35.0,
			TopLayers = "80 3*110",
			BottomLayers = ""
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Both_8",
			DisplayText = "8 bu lông nhô 2 phía (1 ngoài trên, 2 trong, 1 ngoài dưới)",
			RowCount = 4,
			Pattern = MomentEndPlatePattern.ExtendedBothSides,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 110",
			BottomLayers = "-70"
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Both_10",
			DisplayText = "10 bu lông nhô 2 phía (1 ngoài trên, 3 trong, 1 ngoài dưới)",
			RowCount = 5,
			Pattern = MomentEndPlatePattern.ExtendedBothSides,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 2*110",
			BottomLayers = "-70"
		},
		new BeamColumnMomentBoltLayoutPreset
		{
			Key = "Custom",
			DisplayText = "Tùy biến tự do (Custom)",
			RowCount = 4,
			Pattern = MomentEndPlatePattern.ExtendedOneSide,
			DefaultBMm = 70.0,
			DefaultCMm = 80.0,
			DefaultPitchMm = 110.0,
			DefaultFMm = 50.0,
			TopLayers = "-70 80 2*110",
			BottomLayers = ""
		}
	};

	internal static object GugGE36xW2n4l002POte;

	public ObservableCollection<BeamColumnMomentConnectionItem> Items
	{
		[CompilerGenerated]
		get
		{
			return xVkx6E3iBsu;
		}
		[CompilerGenerated]
		set
		{
			xVkx6E3iBsu = value;
		}
	}

	public ObservableCollection<BeamColumnMomentEtabsComboItem> EtabsCombos
	{
		[CompilerGenerated]
		get
		{
			return dMVx64q8STo;
		}
	}

	public BeamColumnMomentConnectionItem SelectedItem
	{
		get
		{
			return WRKx6aEvBkT;
		}
		set
		{
			if (WRKx6aEvBkT != value)
			{
				if (WRKx6aEvBkT != null)
				{
					yMSx6rsEk4Z(WRKx6aEvBkT);
				}
				WRKx6aEvBkT = value;
				if (WRKx6aEvBkT != null)
				{
					AL4x66ZIdVM(WRKx6aEvBkT);
				}
				w5Px6OtAmAF("SelectedItem");
				w5Px6OtAmAF("Input");
				w5Px6OtAmAF("Result");
				w5Px6OtAmAF("Output");
				PreviewChanged?.Invoke();
			}
		}
	}

	public BeamColumnMomentDesignInput Input => SelectedItem?.Input;

	public BeamColumnMomentDesignResult Result => SelectedItem?.Result;

	public BeamColumnMomentDesignResult Output => SelectedItem?.Result;

	public bool AutoSyncSettings
	{
		get
		{
			return k4Px6KakSVH;
		}
		set
		{
			if (k4Px6KakSVH != value)
			{
				k4Px6KakSVH = value;
				w5Px6OtAmAF("AutoSyncSettings");
			}
		}
	}

	public string Status
	{
		get
		{
			return atUx6gKJT7L;
		}
		set
		{
			if (atUx6gKJT7L != value)
			{
				atUx6gKJT7L = value;
				w5Px6OtAmAF("Status");
			}
		}
	}

	public Action PreviewChanged
	{
		[CompilerGenerated]
		get
		{
			return Wt7x6op2ojN;
		}
		[CompilerGenerated]
		set
		{
			Wt7x6op2ojN = value;
		}
	}

	public List<BeamColumnMomentSectionPreset> BeamPresets
	{
		[CompilerGenerated]
		get
		{
			return tNBx6k8axox;
		}
	}

	public List<BeamColumnMomentSectionPreset> ColumnPresets
	{
		[CompilerGenerated]
		get
		{
			return eg0x6AucZI4;
		}
	}

	public List<BeamColumnMomentSteelPreset> SteelPresets
	{
		[CompilerGenerated]
		get
		{
			return iAax6FlRO9C;
		}
	}

	public List<BeamColumnMomentBoltGradePreset> BoltGradePresets
	{
		[CompilerGenerated]
		get
		{
			return d3ex6Y9MFTu;
		}
	}

	public List<BeamColumnMomentBoltSizePreset> BoltSizePresets
	{
		[CompilerGenerated]
		get
		{
			return BM8x6duul4n;
		}
	}

	public List<BeamColumnMomentOptionItem<MomentEndPlatePattern>> EndPlatePatterns
	{
		[CompilerGenerated]
		get
		{
			return fuhx6psUfSx;
		}
	}

	public List<BeamColumnMomentOptionItem<MomentStiffenerPattern>> StiffenerPatterns
	{
		[CompilerGenerated]
		get
		{
			return KHNx6tI4STa;
		}
	}

	public List<BeamColumnMomentOptionItem<MomentWeldMethod>> WeldMethods
	{
		[CompilerGenerated]
		get
		{
			return jEyx6zIr7VR;
		}
	}

	public List<BeamColumnMomentBoltLayoutPreset> BoltLayoutPresets
	{
		[CompilerGenerated]
		get
		{
			return XuGxrVWRY3Y;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void kNpx6heRAR8(string string_1)
	{
		if (Input == null || string.IsNullOrEmpty(string_1))
		{
			return;
		}
		BeamColumnMomentBoltLayoutPreset beamColumnMomentBoltLayoutPreset = BoltLayoutPresets.FirstOrDefault((BeamColumnMomentBoltLayoutPreset p) => p.Key == string_1);
		if (beamColumnMomentBoltLayoutPreset != null)
		{
			Input.ApplyBoltPreset(beamColumnMomentBoltLayoutPreset);
			if (AutoSyncSettings)
			{
				DKyx6fRlJu3(Input, bool_2: false);
			}
			nqLx6IdkKpE();
		}
	}

	public void aaGx6wlMAsY()
	{
		if (Input != null)
		{
			Input.PlateHeightMm = Input.AutoFitPlateHeight();
			if (AutoSyncSettings)
			{
				DKyx6fRlJu3(Input, bool_2: false);
			}
			nqLx6IdkKpE();
		}
	}

	public void q89x6QrMWg7()
	{
		if (Input != null)
		{
			Input.PlateWidthMm = Input.AutoFitPlateWidth();
			if (AutoSyncSettings)
			{
				DKyx6fRlJu3(Input, bool_2: false);
			}
			nqLx6IdkKpE();
		}
	}

	public BeamColumnMomentDesignViewModel()
	{
		BeamColumnMomentConnectionItem beamColumnMomentConnectionItem = UOrx628AAWH();
		Items.Add(beamColumnMomentConnectionItem);
		SelectedItem = beamColumnMomentConnectionItem;
		nqLx6IdkKpE();
	}

	private void AL4x66ZIdVM(BeamColumnMomentConnectionItem beamColumnMomentConnectionItem_1)
	{
		if (beamColumnMomentConnectionItem_1?.Input?.Combos == null)
		{
			return;
		}
		beamColumnMomentConnectionItem_1.Input.Combos.CollectionChanged += Av9x6XinsVq;
		foreach (MomentForceCombo combo in beamColumnMomentConnectionItem_1.Input.Combos)
		{
			combo.PropertyChanged += Ykpx60nNoVT;
		}
	}

	private void yMSx6rsEk4Z(BeamColumnMomentConnectionItem beamColumnMomentConnectionItem_1)
	{
		if (beamColumnMomentConnectionItem_1?.Input?.Combos == null)
		{
			return;
		}
		beamColumnMomentConnectionItem_1.Input.Combos.CollectionChanged -= Av9x6XinsVq;
		foreach (MomentForceCombo combo in beamColumnMomentConnectionItem_1.Input.Combos)
		{
			combo.PropertyChanged -= Ykpx60nNoVT;
		}
	}

	private void Av9x6XinsVq(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (MomentForceCombo newItem in e.NewItems)
			{
				newItem.PropertyChanged += Ykpx60nNoVT;
			}
		}
		if (e.OldItems != null)
		{
			foreach (MomentForceCombo oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= Ykpx60nNoVT;
			}
		}
		nqLx6IdkKpE();
	}

	private void Ykpx60nNoVT(object sender, PropertyChangedEventArgs e)
	{
		nqLx6IdkKpE();
	}

	public BeamColumnMomentConnectionItem UOrx628AAWH()
	{
		BeamColumnMomentDesignInput beamColumnMomentDesignInput = new BeamColumnMomentDesignInput
		{
			ConnectionId = "CT1",
			BeamName = "B_500x200x6x10",
			ColumnName = "C_400x400x12x20",
			Story = "Story 1",
			Location = "(X=0, Y=0)",
			BeamHeightMm = 500.0,
			BeamFlangeWidthMm = 200.0,
			BeamWebThicknessMm = 6.0,
			BeamFlangeThicknessMm = 10.0,
			ColHeightMm = 400.0,
			ColFlangeWidthMm = 400.0,
			ColWebThicknessMm = 12.0,
			ColFlangeThicknessMm = 20.0,
			ColRootRadiusMm = 16.0,
			EndPlatePattern = MomentEndPlatePattern.ExtendedOneSide,
			PlateHeightMm = 760.0,
			PlateWidthMm = 200.0,
			PlateThicknessMm = 25.0,
			SteelGrade = "CCT38",
			SteelFyMpa = 240.0,
			SteelFuMpa = 380.0,
			GammaM = 1.05,
			GammaC = 0.9,
			GammaB = 0.9,
			BoltGrade = "8.8",
			BoltDiameterMm = 24.0,
			BoltGrossAreaMm2 = 452.0,
			BoltNetAreaMm2 = 353.0,
			BoltFvbMpa = 332.0,
			BoltFtbMpa = 448.0,
			BoltFcbMpa = 500.0,
			BoltRowCount = 4,
			BoltGaugeGMm = 100.0,
			DistFMm = 60.0,
			DistBMm = 70.0,
			DistCMm = 80.0,
			DistPMm = 150.0,
			StiffenerPattern = MomentStiffenerPattern.TopFlange,
			StiffenerThicknessMm = 10.0,
			StiffenerLengthMm = 150.0,
			StiffenerHeightMm = 90.0,
			WeldMethod = MomentWeldMethod.Manual,
			WeldElectrode = "N46",
			WeldFwunMpa = 450.0,
			WeldFwfMpa = 200.0,
			WeldFwsMpa = 171.0,
			WeldBetaF = 0.7,
			WeldBetaS = 1.0,
			WeldFlangeLegHwfMm = 8.0,
			WeldWebLegHwwMm = 6.0,
			HasColumnStiffeners = true,
			ColumnStiffenerThicknessMm = 12.0,
			ColumnStiffenerWidthMm = 190.0,
			ColumnStiffenerWeldMm = 6.0
		};
		beamColumnMomentDesignInput.Combos.Add(new MomentForceCombo
		{
			Name = "1_ULS_Envelope",
			MomentKnm = 776.5,
			AxialKn = -29.5,
			ShearKn = 1011.3,
			IsSelected = true
		});
		beamColumnMomentDesignInput.Combos.Add(new MomentForceCombo
		{
			Name = "2_ULS_WindLeft",
			MomentKnm = 620.0,
			AxialKn = 15.0,
			ShearKn = 750.0,
			IsSelected = true
		});
		beamColumnMomentDesignInput.Combos.Add(new MomentForceCombo
		{
			Name = "3_ULS_WindRight",
			MomentKnm = -580.0,
			AxialKn = -40.0,
			ShearKn = 690.0,
			IsSelected = true
		});
		return new BeamColumnMomentConnectionItem
		{
			Input = beamColumnMomentDesignInput
		};
	}

	public void DKyx6fRlJu3(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0 = null, bool bool_2 = true)
	{
		if (XVAx6q7IhTW)
		{
			return;
		}
		beamColumnMomentDesignInput_0 = beamColumnMomentDesignInput_0 ?? SelectedItem?.Input;
		if (beamColumnMomentDesignInput_0 == null || Items.Count <= 1)
		{
			return;
		}
		XVAx6q7IhTW = true;
		try
		{
			foreach (BeamColumnMomentConnectionItem item in Items)
			{
				if (item.Input != beamColumnMomentDesignInput_0)
				{
					item.Input.ApplyConnectionSettingsFrom(beamColumnMomentDesignInput_0);
					item.Result = null;
				}
			}
		}
		finally
		{
			XVAx6q7IhTW = false;
		}
		if (bool_2)
		{
			Status = $"Đã đồng bộ thiết lập liên kết cho tất cả {Items.Count} nút khung.";
		}
		w5Px6OtAmAF("Result");
		w5Px6OtAmAF("Output");
		PreviewChanged?.Invoke();
	}

	public void nqLx6IdkKpE()
	{
		if (SelectedItem?.Input != null)
		{
			try
			{
				SelectedItem.Result = BeamColumnMomentCalculator.Calculate(SelectedItem.Input);
				Status = $"Đã kiểm toán {SelectedItem.ConnectionId}: {((SelectedItem.Result.OverallState != MomentCheckState.Pass) ? "KHÔNG ĐẠT" : "ĐẠT")} (Max FS = {SelectedItem.Result.MaxRatio * 100.0:F1}%).";
			}
			catch (Exception ex)
			{
				Status = "Lỗi tính toán: " + ex.Message;
			}
			w5Px6OtAmAF("Result");
			w5Px6OtAmAF("Output");
			PreviewChanged?.Invoke();
		}
	}

	public void p9Ax6ydJNpg()
	{
		if (Items.Count == 0)
		{
			return;
		}
		if (AutoSyncSettings && SelectedItem?.Input != null)
		{
			DKyx6fRlJu3(SelectedItem.Input, bool_2: false);
		}
		int num = 0;
		foreach (BeamColumnMomentConnectionItem item in Items)
		{
			if (item.Input != null)
			{
				item.Result = BeamColumnMomentCalculator.Calculate(item.Input);
				if (item.Result.OverallState == MomentCheckState.Pass)
				{
					num++;
				}
			}
		}
		Status = $"Hoàn tất tính toán {Items.Count} nút: {num} ĐẠT, {Items.Count - num} KHÔNG ĐẠT.";
		w5Px6OtAmAF("Result");
		w5Px6OtAmAF("Output");
		PreviewChanged?.Invoke();
	}

	public void Calculate(bool all = false)
	{
		if (!all)
		{
			nqLx6IdkKpE();
		}
		else
		{
			p9Ax6ydJNpg();
		}
	}

	public void Kp6x6SKKA0x()
	{
		DKyx6fRlJu3();
	}

	public void Qagx6WcS99K()
	{
		QpCx61fgpbB();
	}

	public void BQIx68BOZu0()
	{
		nyxx67L2IbK();
	}

	public void GBex65qGYTS()
	{
		if (Input != null)
		{
			int n = 1;
			while (Input.Combos.Any((MomentForceCombo f) => f.Name == $"TH{n}"))
			{
				n++;
			}
			Input.Combos.Add(new MomentForceCombo
			{
				Name = $"TH{n}",
				MomentKnm = 500.0,
				AxialKn = 0.0,
				ShearKn = 400.0,
				IsSelected = true
			});
			nqLx6IdkKpE();
		}
	}

	public void O8dx6uHGqWR(MomentForceCombo momentForceCombo_0)
	{
		if (Input != null && Input.Combos.Count > 1 && momentForceCombo_0 != null)
		{
			Input.Combos.Remove(momentForceCombo_0);
			nqLx6IdkKpE();
		}
	}

	public void QpCx61fgpbB()
	{
		int value = Items.Count + 1;
		BeamColumnMomentConnectionItem beamColumnMomentConnectionItem = new BeamColumnMomentConnectionItem
		{
			Input = ((SelectedItem?.Input == null) ? UOrx628AAWH().Input : SelectedItem.Input.Clone())
		};
		beamColumnMomentConnectionItem.Input.ConnectionId = $"CT{value}";
		beamColumnMomentConnectionItem.Result = null;
		Items.Add(beamColumnMomentConnectionItem);
		SelectedItem = beamColumnMomentConnectionItem;
		Status = "Đã thêm liên kết " + beamColumnMomentConnectionItem.ConnectionId + ".";
	}

	public void nyxx67L2IbK()
	{
		if (SelectedItem == null || Items.Count <= 1)
		{
			MessageBox.Show("Phải giữ lại ít nhất 1 nút liên kết trong danh sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		string connectionId = SelectedItem.ConnectionId;
		int num = Items.IndexOf(SelectedItem);
		Items.Remove(SelectedItem);
		SelectedItem = ((num < Items.Count) ? Items[num] : Items.LastOrDefault());
		Status = "Đã xóa liên kết " + connectionId + ".";
	}

	public void Dispose()
	{
	}

	public void w5Px6OtAmAF([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool SX37986x8Bl9VYSLUXmr()
	{
		return GugGE36xW2n4l002POte == null;
	}
}
