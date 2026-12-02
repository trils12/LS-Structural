using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public class RobotQuickViewViewModel : RobotQuickViewObservableBase
{
	private string USijFdrTG9X = string.Empty;

	[CompilerGenerated]
	private readonly ICommand FnrjFpfrrys;

	[CompilerGenerated]
	private readonly ICommand XPTjFtDDGBD;

	[CompilerGenerated]
	private readonly ICommand XEbjFzrjEWo;

	[CompilerGenerated]
	private readonly ICommand VvAjYVaMkm9;

	[CompilerGenerated]
	private readonly ICommand fT0jYncOjkD;

	[CompilerGenerated]
	private readonly ICommand YSyjYsaRmAy;

	[CompilerGenerated]
	private readonly ICommand G9KjYHWgxFe;

	[CompilerGenerated]
	private readonly ICommand gxFjYUYxRHK;

	[CompilerGenerated]
	private readonly ICommand uBijYLoPWfe;

	[CompilerGenerated]
	private readonly ICommand yaIjYCTggBW;

	[CompilerGenerated]
	private readonly ICommand mE6jYiH53Dm;

	[CompilerGenerated]
	private readonly ICommand B8wjYeyrcJX;

	[CompilerGenerated]
	private readonly ICommand LFVjYlZPh20;

	[CompilerGenerated]
	private readonly ICommand kC4jYM5KHFK;

	[CompilerGenerated]
	private readonly ICommand z0MjY9bUaVh;

	[CompilerGenerated]
	private readonly ICommand FYAjYxQ0wJ2;

	[CompilerGenerated]
	private readonly ICommand w6OjYmT8HFQ;

	[CompilerGenerated]
	private readonly ICommand GBmjYj71Ylm;

	[CompilerGenerated]
	private readonly ICommand fIMjYNgYNy4;

	[CompilerGenerated]
	private readonly ICommand VHnjYcSKKxo;

	[CompilerGenerated]
	private readonly ICommand ht8jYTVvkSy;

	[CompilerGenerated]
	private readonly ICommand oNdjY34fOH6;

	private bool Bt9jYZa8jND;

	private bool RT8jYPSmJpP;

	private bool DMLjYRCpaDS;

	private bool qAljYJIWO6V;

	private bool X3mjYDjE1UT;

	private bool XNvjYb27Sw3;

	private bool EOijYv8tepa;

	private bool HcTjYB6kFDg;

	private bool pC8jYGA3pW9;

	private bool ulSjYhvCxaB;

	private bool IFajYwlh6Xi;

	private bool Bj3jYQlo0yU;

	private bool JcejY6oC31n;

	private bool MM4jYrCcBNd;

	private bool YlmjYXE5HGZ;

	private bool li4jY0i9r49;

	private bool YVcjY2YZS2U;

	private bool MdOjYfQnoEF;

	private bool QsvjYImHNes;

	private bool ErBjYyeZyCv;

	private bool fetjYSE3Ipu;

	private int WyjjYWVkieW = 30;

	private double JvhjY8cm0HJ = 30.0;

	private int OISjY5PvqRb = 10;

	[CompilerGenerated]
	private readonly ObservableCollection<string> zQSjYuwU4MX = new ObservableCollection<string>();

	private string C7kjY1kseDG = string.Empty;

	private string xqrjY7xsrId = string.Empty;

	[CompilerGenerated]
	private readonly ICommand utRjYOtQTkq;

	[CompilerGenerated]
	private readonly ICommand l9ljYqOMyta;

	[CompilerGenerated]
	private readonly ICommand x1UjYgwPbNg;

	[CompilerGenerated]
	private readonly string[] fePjYaVIQb5 = new string[4] { "kN", "T", "kG", "daN" };

	private string IhejYKdpnmX = "kN";

	private string EAXjYERaqWo = "Chưa kết nối — nhấn một nút bất kỳ để bắt đầu";

	private bool Lc4jY4w61DF;

	private bool aShjYoc2QBu;

	private static object VTrlmb617bQ4HoZg5RoH;

	public string ActiveDiagramName
	{
		get
		{
			return USijFdrTG9X;
		}
		set
		{
			if (YeXjF3oxENc(ref USijFdrTG9X, value, "ActiveDiagramName"))
			{
				OCCjFTNkthk("IsActiveMy");
				OCCjFTNkthk("IsActiveFz");
				OCCjFTNkthk("IsActiveFx");
				OCCjFTNkthk("IsActiveDeformation");
				OCCjFTNkthk("IsActiveFzReaction");
				OCCjFTNkthk("IsActiveMxx");
				OCCjFTNkthk("IsActiveMyy");
				OCCjFTNkthk("IsActiveMxy");
				OCCjFTNkthk("IsActiveNxx");
				OCCjFTNkthk("IsActiveNyy");
				OCCjFTNkthk("IsActiveQxz");
				OCCjFTNkthk("IsActiveQyz");
				OCCjFTNkthk("IsActiveUz");
				OCCjFTNkthk("IsActiveKz");
			}
		}
	}

	public bool IsActiveMy => ActiveDiagramName == "My";

	public bool IsActiveFz => ActiveDiagramName == "Fz";

	public bool IsActiveFx => ActiveDiagramName == "Fx";

	public bool IsActiveDeformation => ActiveDiagramName == "Deformation";

	public bool IsActiveFzReaction => ActiveDiagramName == "FzReaction";

	public bool IsActiveMxx => ActiveDiagramName == "Mxx";

	public bool IsActiveMyy => ActiveDiagramName == "Myy";

	public bool IsActiveMxy => ActiveDiagramName == "Mxy";

	public bool IsActiveNxx => ActiveDiagramName == "Nxx";

	public bool IsActiveNyy => ActiveDiagramName == "Nyy";

	public bool IsActiveQxz => ActiveDiagramName == "Qxz";

	public bool IsActiveQyz => ActiveDiagramName == "Qyz";

	public bool IsActiveUz => ActiveDiagramName == "Uz";

	public bool IsActiveKz => ActiveDiagramName == "Kz";

	public ICommand ShowBarMyCommand
	{
		[CompilerGenerated]
		get
		{
			return FnrjFpfrrys;
		}
	}

	public ICommand ShowBarFzCommand
	{
		[CompilerGenerated]
		get
		{
			return XPTjFtDDGBD;
		}
	}

	public ICommand ShowBarFxCommand
	{
		[CompilerGenerated]
		get
		{
			return XEbjFzrjEWo;
		}
	}

	public ICommand ShowDeformationCommand
	{
		[CompilerGenerated]
		get
		{
			return VvAjYVaMkm9;
		}
	}

	public ICommand ShowReactionFzCommand
	{
		[CompilerGenerated]
		get
		{
			return fT0jYncOjkD;
		}
	}

	public ICommand ShowPanelMxxCommand
	{
		[CompilerGenerated]
		get
		{
			return YSyjYsaRmAy;
		}
	}

	public ICommand ShowPanelMyyCommand
	{
		[CompilerGenerated]
		get
		{
			return G9KjYHWgxFe;
		}
	}

	public ICommand ShowPanelMxyCommand
	{
		[CompilerGenerated]
		get
		{
			return gxFjYUYxRHK;
		}
	}

	public ICommand ShowPanelNxxCommand
	{
		[CompilerGenerated]
		get
		{
			return uBijYLoPWfe;
		}
	}

	public ICommand ShowPanelNyyCommand
	{
		[CompilerGenerated]
		get
		{
			return yaIjYCTggBW;
		}
	}

	public ICommand ShowPanelQxzCommand
	{
		[CompilerGenerated]
		get
		{
			return mE6jYiH53Dm;
		}
	}

	public ICommand ShowPanelQyzCommand
	{
		[CompilerGenerated]
		get
		{
			return B8wjYeyrcJX;
		}
	}

	public ICommand ShowPanelUzCommand
	{
		[CompilerGenerated]
		get
		{
			return LFVjYlZPh20;
		}
	}

	public ICommand ShowPanelKzCommand
	{
		[CompilerGenerated]
		get
		{
			return kC4jYM5KHFK;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return z0MjY9bUaVh;
		}
	}

	public ICommand ScaleUpCommand
	{
		[CompilerGenerated]
		get
		{
			return FYAjYxQ0wJ2;
		}
	}

	public ICommand ScaleDownCommand
	{
		[CompilerGenerated]
		get
		{
			return w6OjYmT8HFQ;
		}
	}

	public ICommand RefreshStateCommand
	{
		[CompilerGenerated]
		get
		{
			return GBmjYj71Ylm;
		}
	}

	public ICommand SaveUserConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return fIMjYNgYNy4;
		}
	}

	public ICommand ApplyUserConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return VHnjYcSKKxo;
		}
	}

	public ICommand ShowAllNumbersCommand
	{
		[CompilerGenerated]
		get
		{
			return ht8jYTVvkSy;
		}
	}

	public ICommand HideAllLabelsCommand
	{
		[CompilerGenerated]
		get
		{
			return oNdjY34fOH6;
		}
	}

	public bool ShowBarNumbers
	{
		get
		{
			return RT8jYPSmJpP;
		}
		set
		{
			if (YeXjF3oxENc(ref RT8jYPSmJpP, value, "ShowBarNumbers"))
			{
				Apply(3, value, "Số hiệu thanh");
			}
		}
	}

	public bool ShowNodeNumbers
	{
		get
		{
			return DMLjYRCpaDS;
		}
		set
		{
			if (YeXjF3oxENc(ref DMLjYRCpaDS, value, "ShowNodeNumbers"))
			{
				Apply(2, value, "Số hiệu nút");
			}
		}
	}

	public bool ShowPanelNumbers
	{
		get
		{
			return qAljYJIWO6V;
		}
		set
		{
			if (YeXjF3oxENc(ref qAljYJIWO6V, value, "ShowPanelNumbers"))
			{
				Apply(36, value, "Số hiệu tấm");
			}
		}
	}

	public bool ShowBarNames
	{
		get
		{
			return X3mjYDjE1UT;
		}
		set
		{
			if (YeXjF3oxENc(ref X3mjYDjE1UT, value, "ShowBarNames"))
			{
				Apply(66, value, "Tên cấu kiện");
			}
		}
	}

	public bool ShowSectionName
	{
		get
		{
			return XNvjYb27Sw3;
		}
		set
		{
			if (YeXjF3oxENc(ref XNvjYb27Sw3, value, "ShowSectionName"))
			{
				Apply(11, value, "Tên tiết diện");
			}
		}
	}

	public bool ShowSectionShape
	{
		get
		{
			return EOijYv8tepa;
		}
		set
		{
			if (YeXjF3oxENc(ref EOijYv8tepa, value, "ShowSectionShape"))
			{
				Apply(14, value, "Hình khối tiết diện");
			}
		}
	}

	public bool ShowSectionColors
	{
		get
		{
			return HcTjYB6kFDg;
		}
		set
		{
			if (YeXjF3oxENc(ref HcTjYB6kFDg, value, "ShowSectionColors"))
			{
				Apply(12, value, "Màu theo tiết diện");
			}
		}
	}

	public bool ShowSectionMaterial
	{
		get
		{
			return pC8jYGA3pW9;
		}
		set
		{
			if (YeXjF3oxENc(ref pC8jYGA3pW9, value, "ShowSectionMaterial"))
			{
				Apply(16, value, "Vật liệu");
			}
		}
	}

	public bool ShowSupports
	{
		get
		{
			return ulSjYhvCxaB;
		}
		set
		{
			if (YeXjF3oxENc(ref ulSjYhvCxaB, value, "ShowSupports"))
			{
				Apply(4, value, "Gối tựa");
			}
		}
	}

	public bool ShowLoadSymbols
	{
		get
		{
			return IFajYwlh6Xi;
		}
		set
		{
			if (YeXjF3oxENc(ref IFajYwlh6Xi, value, "ShowLoadSymbols"))
			{
				Apply(17, value, "Ký hiệu tải");
			}
		}
	}

	public bool ShowLoadValues
	{
		get
		{
			return Bj3jYQlo0yU;
		}
		set
		{
			if (YeXjF3oxENc(ref Bj3jYQlo0yU, value, "ShowLoadValues"))
			{
				Apply(18, value, "Giá trị tải");
			}
		}
	}

	public bool ShowFiniteElements
	{
		get
		{
			return JcejY6oC31n;
		}
		set
		{
			if (YeXjF3oxENc(ref JcejY6oC31n, value, "ShowFiniteElements") && !Bt9jYZa8jND)
			{
				YksjFf3PMdh(() => RobotViewDisplayService.HbDjFsyTWAg(value), "Lưới phần tử (FE)");
				ErBjYyeZyCv = value;
				OCCjFTNkthk("ShowCharacteristicPoints");
			}
		}
	}

	public bool ShowPanelInterior
	{
		get
		{
			return MM4jYrCcBNd;
		}
		set
		{
			if (YeXjF3oxENc(ref MM4jYrCcBNd, value, "ShowPanelInterior") && !Bt9jYZa8jND)
			{
				YksjFf3PMdh(() => RobotViewDisplayService.md6jAYLpsfy(new int[3] { 34, 88, 94 }, value), "Mặt tấm (Fill)");
			}
		}
	}

	public bool ShowPanelThicknessLabel
	{
		get
		{
			return YlmjYXE5HGZ;
		}
		set
		{
			if (YeXjF3oxENc(ref YlmjYXE5HGZ, value, "ShowPanelThicknessLabel"))
			{
				Apply(89, value, "Nhãn độ dày");
			}
		}
	}

	public bool ShowPanelThickness3D
	{
		get
		{
			return li4jY0i9r49;
		}
		set
		{
			if (YeXjF3oxENc(ref li4jY0i9r49, value, "ShowPanelThickness3D"))
			{
				Apply(35, value, "Khối 3D độ dày sàn");
			}
		}
	}

	public bool ShowPanelLocalAxes
	{
		get
		{
			return YVcjY2YZS2U;
		}
		set
		{
			if (YeXjF3oxENc(ref YVcjY2YZS2U, value, "ShowPanelLocalAxes"))
			{
				Apply(64, value, "Trục địa phương tấm");
			}
		}
	}

	public bool ShowCladdingInterior
	{
		get
		{
			return MdOjYfQnoEF;
		}
		set
		{
			if (YeXjF3oxENc(ref MdOjYfQnoEF, value, "ShowCladdingInterior"))
			{
				Apply(87, value, "Tấm truyền tải");
			}
		}
	}

	public bool ShowPanelContours
	{
		get
		{
			return QsvjYImHNes;
		}
		set
		{
			if (YeXjF3oxENc(ref QsvjYImHNes, value, "ShowPanelContours"))
			{
				Apply(33, value, "Đường biên tấm");
			}
		}
	}

	public bool ShowCharacteristicPoints
	{
		get
		{
			return ErBjYyeZyCv;
		}
		set
		{
			if (YeXjF3oxENc(ref ErBjYyeZyCv, value, "ShowCharacteristicPoints") && !Bt9jYZa8jND)
			{
				YksjFf3PMdh(() => RobotViewDisplayService.HbDjFsyTWAg(value), "Chấm đặc trưng");
				JcejY6oC31n = value;
				OCCjFTNkthk("ShowFiniteElements");
			}
		}
	}

	public bool ShowContourComponents
	{
		get
		{
			return fetjYSE3Ipu;
		}
		set
		{
			if (YeXjF3oxENc(ref fetjYSE3Ipu, value, "ShowContourComponents"))
			{
				Apply(39, value, "Nút góc biên");
			}
		}
	}

	public int SymbolSize
	{
		get
		{
			return WyjjYWVkieW;
		}
		set
		{
			if (YeXjF3oxENc(ref WyjjYWVkieW, value, "SymbolSize") && !Bt9jYZa8jND)
			{
				YksjFf3PMdh(() => RobotViewDisplayService.IByjApf4o3h(value), "Cỡ ký hiệu");
			}
		}
	}

	public double DiagramScaleFor1Cm
	{
		get
		{
			return JvhjY8cm0HJ;
		}
		set
		{
			if (YeXjF3oxENc(ref JvhjY8cm0HJ, value, "DiagramScaleFor1Cm") && !Bt9jYZa8jND)
			{
				YksjFf3PMdh(() => RobotViewDisplayService.esOjFLFE0t2(value), "Tỉ lệ 1cm");
			}
		}
	}

	public int ScaleStep
	{
		get
		{
			return OISjY5PvqRb;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			YeXjF3oxENc(ref OISjY5PvqRb, value, "ScaleStep");
		}
	}

	public ObservableCollection<string> SavedConfigNames
	{
		[CompilerGenerated]
		get
		{
			return zQSjYuwU4MX;
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return C7kjY1kseDG;
		}
		set
		{
			if (YeXjF3oxENc(ref C7kjY1kseDG, value, "SelectedConfigName") && !string.IsNullOrWhiteSpace(value))
			{
				NewConfigName = value;
			}
		}
	}

	public string NewConfigName
	{
		get
		{
			return xqrjY7xsrId;
		}
		set
		{
			YeXjF3oxENc(ref xqrjY7xsrId, value, "NewConfigName");
		}
	}

	public ICommand SaveNamedConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return utRjYOtQTkq;
		}
	}

	public ICommand ApplyNamedConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return l9ljYqOMyta;
		}
	}

	public ICommand DeleteNamedConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return x1UjYgwPbNg;
		}
	}

	public string[] ForceUnits
	{
		[CompilerGenerated]
		get
		{
			return fePjYaVIQb5;
		}
	}

	public string ForceUnit
	{
		get
		{
			return IhejYKdpnmX;
		}
		set
		{
			YeXjF3oxENc(ref IhejYKdpnmX, value, "ForceUnit");
		}
	}

	public string StatusText
	{
		get
		{
			return EAXjYERaqWo;
		}
		private set
		{
			YeXjF3oxENc(ref EAXjYERaqWo, value, "StatusText");
		}
	}

	public bool IsError
	{
		get
		{
			return Lc4jY4w61DF;
		}
		private set
		{
			YeXjF3oxENc(ref Lc4jY4w61DF, value, "IsError");
		}
	}

	public bool IsBusy
	{
		get
		{
			return aShjYoc2QBu;
		}
		private set
		{
			if (YeXjF3oxENc(ref aShjYoc2QBu, value, "IsBusy"))
			{
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public RobotQuickViewViewModel()
	{
		FnrjFpfrrys = new RobotQuickViewRelayCommand(() =>
		{
			BF2jFD6rVD3(5, "Mô men My", "My");
		});
		XPTjFtDDGBD = new RobotQuickViewRelayCommand(() =>
		{
			BF2jFD6rVD3(3, "Lực cắt Fz", "Fz");
		});
		XEbjFzrjEWo = new RobotQuickViewRelayCommand(() =>
		{
			BF2jFD6rVD3(1, "Lực dọc Fx", "Fx");
		});
		VvAjYVaMkm9 = new RobotQuickViewRelayCommand(() =>
		{
			BF2jFD6rVD3(7, "Biến dạng", "Deformation");
		});
		fT0jYncOjkD = new RobotQuickViewRelayCommand(() =>
		{
			EnSjFbkQTdC(37, "Phản lực Fz", "FzReaction");
		});
		YSyjYsaRmAy = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(501, "Mxx", "Mxx");
		});
		G9KjYHWgxFe = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(502, "Myy", "Myy");
		});
		gxFjYUYxRHK = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(503, "Mxy", "Mxy");
		});
		uBijYLoPWfe = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(492, "Nxx", "Nxx");
		});
		yaIjYCTggBW = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(493, "Nyy", "Nyy");
		});
		mE6jYiH53Dm = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(519, "Qxz", "Qxz");
		});
		B8wjYeyrcJX = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(520, "Qyz", "Qyz");
		});
		LFVjYlZPh20 = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(531, "Võng Uz", "Uz");
		});
		kC4jYM5KHFK = new RobotQuickViewRelayCommand(() =>
		{
			zXsjFvS2DkY(558, "Áp lực đất Kz", "Kz");
		});
		z0MjY9bUaVh = new RobotQuickViewRelayCommand(() =>
		{
			YksjFf3PMdh(RobotViewDisplayService.mGWjFHTmNfN, "Reset View");
			ActiveDiagramName = string.Empty;
			gFrjFh1I3Gr();
		});
		FYAjYxQ0wJ2 = new RobotQuickViewRelayCommand(() =>
		{
			YksjFf3PMdh(() => RobotViewDisplayService.nM1jFCK3Kfh(ScaleStep), "Phóng to");
		});
		w6OjYmT8HFQ = new RobotQuickViewRelayCommand(() =>
		{
			YksjFf3PMdh(() => RobotViewDisplayService.nM1jFCK3Kfh(-ScaleStep), "Thu nhỏ");
		});
		GBmjYj71Ylm = new RobotQuickViewRelayCommand(gFrjFh1I3Gr);
		fIMjYNgYNy4 = new RobotQuickViewRelayCommand(uwgjF6tgREX);
		VHnjYcSKKxo = new RobotQuickViewRelayCommand(urbjFr7YoRc);
		utRjYOtQTkq = new RobotQuickViewRelayCommand(JnbjFXRR5bV);
		l9ljYqOMyta = new RobotQuickViewRelayCommand(DdwjF0D5NVY);
		x1UjYgwPbNg = new RobotQuickViewRelayCommand(xumjF2mbp30);
		ht8jYTVvkSy = new RobotQuickViewRelayCommand(() =>
		{
			fw5jFBlNk2m(true, 3, 2, 36);
		});
		oNdjY34fOH6 = new RobotQuickViewRelayCommand(Ve1jFGjq50x);
		XlsjFQ3ti6O();
	}

	private void BF2jFD6rVD3(int int_2, string string_6, string string_7)
	{
		if (!string.Equals(ActiveDiagramName, string_7, StringComparison.Ordinal))
		{
			YksjFf3PMdh(() => RobotViewDisplayService.sy2jAziKLZ9(int_2, ForceUnit), string_6);
			ActiveDiagramName = string_7;
		}
		else
		{
			YksjFf3PMdh(RobotViewDisplayService.mGWjFHTmNfN, "Tắt " + string_6);
			ActiveDiagramName = string.Empty;
			gFrjFh1I3Gr();
		}
	}

	private void EnSjFbkQTdC(int int_2, string string_6, string string_7)
	{
		if (string.Equals(ActiveDiagramName, string_7, StringComparison.Ordinal))
		{
			YksjFf3PMdh(RobotViewDisplayService.mGWjFHTmNfN, "Tắt " + string_6);
			ActiveDiagramName = string.Empty;
			gFrjFh1I3Gr();
		}
		else
		{
			YksjFf3PMdh(() => RobotViewDisplayService.YKBjFVqPKZo(int_2, ForceUnit), string_6);
			ActiveDiagramName = string_7;
		}
	}

	private void zXsjFvS2DkY(int int_2, string string_6, string string_7)
	{
		if (string.Equals(ActiveDiagramName, string_7, StringComparison.Ordinal))
		{
			YksjFf3PMdh(RobotViewDisplayService.mGWjFHTmNfN, "Tắt " + string_6);
			ActiveDiagramName = string.Empty;
			gFrjFh1I3Gr();
		}
		else
		{
			YksjFf3PMdh(() => RobotViewDisplayService.bnkjFnn6EJM(int_2, ForceUnit), string_6);
			ActiveDiagramName = string_7;
		}
	}

	private void Apply(int attribute, bool on, string label)
	{
		if (!Bt9jYZa8jND)
		{
			YksjFf3PMdh(() => RobotViewDisplayService.O7tjAFAThUP(attribute, on), label);
		}
	}

	private void fw5jFBlNk2m(bool bool_20, params int[] attributes)
	{
		YksjFf3PMdh(() => RobotViewDisplayService.md6jAYLpsfy(attributes, bool_20), "Số hiệu phần tử");
		gFrjFh1I3Gr();
	}

	private void Ve1jFGjq50x()
	{
		YksjFf3PMdh(() => RobotViewDisplayService.md6jAYLpsfy(new int[9] { 3, 2, 36, 66, 11, 16, 18, 17, 89 }, bool_0: false), "Tắt hết nhãn");
		gFrjFh1I3Gr();
	}

	public void gFrjFh1I3Gr()
	{
		Bt9jYZa8jND = true;
		try
		{
			RT8jYPSmJpP = iM1jFwdcUWh(3, RT8jYPSmJpP);
			DMLjYRCpaDS = iM1jFwdcUWh(2, DMLjYRCpaDS);
			qAljYJIWO6V = iM1jFwdcUWh(36, qAljYJIWO6V);
			X3mjYDjE1UT = iM1jFwdcUWh(66, X3mjYDjE1UT);
			XNvjYb27Sw3 = iM1jFwdcUWh(11, XNvjYb27Sw3);
			EOijYv8tepa = iM1jFwdcUWh(14, EOijYv8tepa);
			HcTjYB6kFDg = iM1jFwdcUWh(12, HcTjYB6kFDg);
			pC8jYGA3pW9 = iM1jFwdcUWh(16, pC8jYGA3pW9);
			ulSjYhvCxaB = iM1jFwdcUWh(4, ulSjYhvCxaB);
			IFajYwlh6Xi = iM1jFwdcUWh(17, IFajYwlh6Xi);
			Bj3jYQlo0yU = iM1jFwdcUWh(18, Bj3jYQlo0yU);
			JcejY6oC31n = iM1jFwdcUWh(42, JcejY6oC31n);
			MM4jYrCcBNd = iM1jFwdcUWh(34, MM4jYrCcBNd);
			YlmjYXE5HGZ = iM1jFwdcUWh(89, YlmjYXE5HGZ);
			li4jY0i9r49 = iM1jFwdcUWh(35, li4jY0i9r49);
			YVcjY2YZS2U = iM1jFwdcUWh(64, YVcjY2YZS2U);
			MdOjYfQnoEF = iM1jFwdcUWh(87, MdOjYfQnoEF);
			QsvjYImHNes = iM1jFwdcUWh(33, QsvjYImHNes);
			ErBjYyeZyCv = iM1jFwdcUWh(94, ErBjYyeZyCv);
			fetjYSE3Ipu = iM1jFwdcUWh(39, fetjYSE3Ipu);
			int? num = RobotViewDisplayService.CdMjAdyIRQB();
			if (num.HasValue && num.Value > 0)
			{
				WyjjYWVkieW = num.Value;
			}
			double? num2 = RobotViewDisplayService.y0sjFU9GuNb();
			if (num2.HasValue && num2.Value > 0.0)
			{
				JvhjY8cm0HJ = num2.Value;
			}
			OCCjFTNkthk("ShowBarNumbers");
			OCCjFTNkthk("ShowNodeNumbers");
			OCCjFTNkthk("ShowPanelNumbers");
			OCCjFTNkthk("ShowBarNames");
			OCCjFTNkthk("ShowSectionName");
			OCCjFTNkthk("ShowSectionShape");
			OCCjFTNkthk("ShowSectionColors");
			OCCjFTNkthk("ShowSectionMaterial");
			OCCjFTNkthk("ShowSupports");
			OCCjFTNkthk("ShowLoadSymbols");
			OCCjFTNkthk("ShowLoadValues");
			OCCjFTNkthk("ShowFiniteElements");
			OCCjFTNkthk("ShowPanelInterior");
			OCCjFTNkthk("ShowPanelThicknessLabel");
			OCCjFTNkthk("ShowPanelThickness3D");
			OCCjFTNkthk("ShowPanelLocalAxes");
			OCCjFTNkthk("ShowCladdingInterior");
			OCCjFTNkthk("ShowPanelContours");
			OCCjFTNkthk("ShowCharacteristicPoints");
			OCCjFTNkthk("ShowContourComponents");
			OCCjFTNkthk("SymbolSize");
			OCCjFTNkthk("DiagramScaleFor1Cm");
		}
		finally
		{
			Bt9jYZa8jND = false;
		}
	}

	private static bool iM1jFwdcUWh(int int_2, bool bool_20)
	{
		return RobotViewDisplayService.xN5jAAE1klm(int_2) ?? bool_20;
	}

	public void XlsjFQ3ti6O(string string_6 = null)
	{
		SavedConfigNames.Clear();
		foreach (string savedConfigName in RobotQuickViewConfig.GetSavedConfigNames())
		{
			SavedConfigNames.Add(savedConfigName);
		}
		if (string.IsNullOrWhiteSpace(string_6) || !SavedConfigNames.Contains(string_6))
		{
			if (SavedConfigNames.Count > 0)
			{
				SelectedConfigName = SavedConfigNames[0];
			}
			else
			{
				SelectedConfigName = string.Empty;
			}
		}
		else
		{
			SelectedConfigName = string_6;
		}
	}

	public void uwgjF6tgREX()
	{
		JnbjFXRR5bV();
	}

	public void urbjFr7YoRc()
	{
		DdwjF0D5NVY();
	}

	public void JnbjFXRR5bV()
	{
		string text = ((!string.IsNullOrWhiteSpace(NewConfigName)) ? NewConfigName : SelectedConfigName);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "Mẫu ưu thích";
		}
		RobotQuickViewConfig robotQuickViewConfig = new RobotQuickViewConfig();
		robotQuickViewConfig.ShowBarNumbers = ShowBarNumbers;
		robotQuickViewConfig.ShowNodeNumbers = ShowNodeNumbers;
		robotQuickViewConfig.ShowPanelNumbers = ShowPanelNumbers;
		robotQuickViewConfig.ShowBarNames = ShowBarNames;
		robotQuickViewConfig.ShowSectionName = ShowSectionName;
		robotQuickViewConfig.ShowSectionShape = ShowSectionShape;
		robotQuickViewConfig.ShowSectionColors = ShowSectionColors;
		robotQuickViewConfig.ShowSectionMaterial = ShowSectionMaterial;
		robotQuickViewConfig.ShowSupports = ShowSupports;
		robotQuickViewConfig.ShowLoadSymbols = ShowLoadSymbols;
		robotQuickViewConfig.ShowLoadValues = ShowLoadValues;
		robotQuickViewConfig.ShowFiniteElements = ShowFiniteElements;
		robotQuickViewConfig.ShowPanelInterior = ShowPanelInterior;
		robotQuickViewConfig.ShowPanelThicknessLabel = ShowPanelThicknessLabel;
		robotQuickViewConfig.ShowPanelThickness3D = ShowPanelThickness3D;
		robotQuickViewConfig.ShowPanelLocalAxes = ShowPanelLocalAxes;
		robotQuickViewConfig.ShowPanelContours = ShowPanelContours;
		robotQuickViewConfig.ShowCharacteristicPoints = ShowCharacteristicPoints;
		robotQuickViewConfig.ShowContourComponents = ShowContourComponents;
		robotQuickViewConfig.ShowCladdingInterior = ShowCladdingInterior;
		robotQuickViewConfig.ForceUnit = ForceUnit;
		robotQuickViewConfig.SymbolSize = SymbolSize;
		robotQuickViewConfig.ScaleStep = ScaleStep;
		robotQuickViewConfig.DiagramScaleFor1Cm = DiagramScaleFor1Cm;
		robotQuickViewConfig.SaveNamed(text);
		XlsjFQ3ti6O(text);
		StatusText = "Đã lưu mẫu cấu hình '" + text + "' thành công!";
		IsError = false;
	}

	public void DdwjF0D5NVY()
	{
		string selectedConfigName = SelectedConfigName;
		if (!string.IsNullOrWhiteSpace(selectedConfigName))
		{
			RobotQuickViewConfig robotQuickViewConfig = RobotQuickViewConfig.LoadNamed(selectedConfigName);
			Bt9jYZa8jND = true;
			try
			{
				ShowBarNumbers = robotQuickViewConfig.ShowBarNumbers;
				ShowNodeNumbers = robotQuickViewConfig.ShowNodeNumbers;
				ShowPanelNumbers = robotQuickViewConfig.ShowPanelNumbers;
				ShowBarNames = robotQuickViewConfig.ShowBarNames;
				ShowSectionName = robotQuickViewConfig.ShowSectionName;
				ShowSectionShape = robotQuickViewConfig.ShowSectionShape;
				ShowSectionColors = robotQuickViewConfig.ShowSectionColors;
				ShowSectionMaterial = robotQuickViewConfig.ShowSectionMaterial;
				ShowSupports = robotQuickViewConfig.ShowSupports;
				ShowLoadSymbols = robotQuickViewConfig.ShowLoadSymbols;
				ShowLoadValues = robotQuickViewConfig.ShowLoadValues;
				ShowFiniteElements = robotQuickViewConfig.ShowFiniteElements;
				ShowPanelInterior = robotQuickViewConfig.ShowPanelInterior;
				ShowPanelThicknessLabel = robotQuickViewConfig.ShowPanelThicknessLabel;
				ShowPanelThickness3D = robotQuickViewConfig.ShowPanelThickness3D;
				ShowPanelLocalAxes = robotQuickViewConfig.ShowPanelLocalAxes;
				ShowPanelContours = robotQuickViewConfig.ShowPanelContours;
				ShowCharacteristicPoints = robotQuickViewConfig.ShowCharacteristicPoints;
				ShowContourComponents = robotQuickViewConfig.ShowContourComponents;
				ShowCladdingInterior = robotQuickViewConfig.ShowCladdingInterior;
				ForceUnit = robotQuickViewConfig.ForceUnit;
				SymbolSize = robotQuickViewConfig.SymbolSize;
				ScaleStep = robotQuickViewConfig.ScaleStep;
				DiagramScaleFor1Cm = robotQuickViewConfig.DiagramScaleFor1Cm;
			}
			finally
			{
				Bt9jYZa8jND = false;
			}
			YksjFf3PMdh(() =>
			{
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 3 }, ShowBarNumbers);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 2 }, ShowNodeNumbers);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 36 }, ShowPanelNumbers);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 66 }, ShowBarNames);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 11 }, ShowSectionName);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 14 }, ShowSectionShape);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 12 }, ShowSectionColors);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 16 }, ShowSectionMaterial);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 4 }, ShowSupports);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 17 }, ShowLoadSymbols);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 18 }, ShowLoadValues);
				RobotViewDisplayService.HbDjFsyTWAg(ShowFiniteElements);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 34 }, ShowPanelInterior);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 89 }, ShowPanelThicknessLabel);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 35 }, ShowPanelThickness3D);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 64 }, ShowPanelLocalAxes);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 33 }, ShowPanelContours);
				RobotViewDisplayService.md6jAYLpsfy(new int[1] { 87 }, ShowCladdingInterior);
				RobotViewDisplayService.IByjApf4o3h(SymbolSize);
				RobotViewDisplayService.esOjFLFE0t2(DiagramScaleFor1Cm);
				return (string)null;
			}, "Áp dụng mẫu '" + selectedConfigName + "'");
		}
		else
		{
			StatusText = "Vui lòng chọn hoặc nhập tên mẫu cấu hình!";
			IsError = true;
		}
	}

	public void xumjF2mbp30()
	{
		string selectedConfigName = SelectedConfigName;
		if (!string.IsNullOrWhiteSpace(selectedConfigName))
		{
			RobotQuickViewConfig.DeleteNamed(selectedConfigName);
			XlsjFQ3ti6O();
			StatusText = "Đã xóa mẫu cấu hình '" + selectedConfigName + "'!";
			IsError = false;
		}
	}

	private void YksjFf3PMdh(Func<string> func_0, string string_6)
	{
		if (aShjYoc2QBu)
		{
			return;
		}
		IsBusy = true;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			string text = func_0();
			stopwatch.Stop();
			if (text != null)
			{
				IsError = true;
				StatusText = string_6 + ": " + text;
				LogHelper.WjZndVAcK3k("[QuickView] " + string_6 + ": " + text);
				return;
			}
			IsError = false;
			StatusText = $"{string_6} — xong ({stopwatch.ElapsedMilliseconds} ms)";
		}
		catch (Exception ex)
		{
			IsError = true;
			StatusText = string_6 + ": " + ex.Message;
			LogHelper.dJPnYzDI6v1("[QuickView] " + string_6 + " that bai", ex);
		}
		finally
		{
			IsBusy = false;
		}
	}

	[CompilerGenerated]
	private void LjrjFI0aeZ1()
	{
		BF2jFD6rVD3(5, "Mô men My", "My");
	}

	[CompilerGenerated]
	private void fSbjFyXT8JG()
	{
		BF2jFD6rVD3(3, "Lực cắt Fz", "Fz");
	}

	[CompilerGenerated]
	private void Y8GjFSAYb1c()
	{
		BF2jFD6rVD3(1, "Lực dọc Fx", "Fx");
	}

	[CompilerGenerated]
	private void bOjjFW0rubr()
	{
		BF2jFD6rVD3(7, "Biến dạng", "Deformation");
	}

	[CompilerGenerated]
	private void XHYjF8O0SUw()
	{
		EnSjFbkQTdC(37, "Phản lực Fz", "FzReaction");
	}

	[CompilerGenerated]
	private void qZyjF53KF9P()
	{
		zXsjFvS2DkY(501, "Mxx", "Mxx");
	}

	[CompilerGenerated]
	private void oLrjFu5GL9W()
	{
		zXsjFvS2DkY(502, "Myy", "Myy");
	}

	[CompilerGenerated]
	private void XCdjF1DdNyl()
	{
		zXsjFvS2DkY(503, "Mxy", "Mxy");
	}

	[CompilerGenerated]
	private void UONjF71xNF2()
	{
		zXsjFvS2DkY(492, "Nxx", "Nxx");
	}

	[CompilerGenerated]
	private void BAhjFOWSThP()
	{
		zXsjFvS2DkY(493, "Nyy", "Nyy");
	}

	[CompilerGenerated]
	private void U0SjFqbEfud()
	{
		zXsjFvS2DkY(519, "Qxz", "Qxz");
	}

	[CompilerGenerated]
	private void KIjjFgFDCay()
	{
		zXsjFvS2DkY(520, "Qyz", "Qyz");
	}

	[CompilerGenerated]
	private void FiQjFasQAt8()
	{
		zXsjFvS2DkY(531, "Võng Uz", "Uz");
	}

	[CompilerGenerated]
	private void fSbjFKB1WAb()
	{
		zXsjFvS2DkY(558, "Áp lực đất Kz", "Kz");
	}

	[CompilerGenerated]
	private void RQDjFEEXpTb()
	{
		YksjFf3PMdh(RobotViewDisplayService.mGWjFHTmNfN, "Reset View");
		ActiveDiagramName = string.Empty;
		gFrjFh1I3Gr();
	}

	[CompilerGenerated]
	private void Hb6jF4wOsjr()
	{
		YksjFf3PMdh(() => RobotViewDisplayService.nM1jFCK3Kfh(ScaleStep), "Phóng to");
	}

	[CompilerGenerated]
	private string FcWjFovKEnX()
	{
		return RobotViewDisplayService.nM1jFCK3Kfh(ScaleStep);
	}

	[CompilerGenerated]
	private void bRWjFkav24P()
	{
		YksjFf3PMdh(() => RobotViewDisplayService.nM1jFCK3Kfh(-ScaleStep), "Thu nhỏ");
	}

	[CompilerGenerated]
	private string v9ZjFAxbexN()
	{
		return RobotViewDisplayService.nM1jFCK3Kfh(-ScaleStep);
	}

	[CompilerGenerated]
	private void pwRjFFVgeCZ()
	{
		fw5jFBlNk2m(true, 3, 2, 36);
	}

	[CompilerGenerated]
	private string usCjFY9CvWx()
	{
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 3 }, ShowBarNumbers);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 2 }, ShowNodeNumbers);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 36 }, ShowPanelNumbers);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 66 }, ShowBarNames);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 11 }, ShowSectionName);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 14 }, ShowSectionShape);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 12 }, ShowSectionColors);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 16 }, ShowSectionMaterial);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 4 }, ShowSupports);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 17 }, ShowLoadSymbols);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 18 }, ShowLoadValues);
		RobotViewDisplayService.HbDjFsyTWAg(ShowFiniteElements);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 34 }, ShowPanelInterior);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 89 }, ShowPanelThicknessLabel);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 35 }, ShowPanelThickness3D);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 64 }, ShowPanelLocalAxes);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 33 }, ShowPanelContours);
		RobotViewDisplayService.md6jAYLpsfy(new int[1] { 87 }, ShowCladdingInterior);
		RobotViewDisplayService.IByjApf4o3h(SymbolSize);
		RobotViewDisplayService.esOjFLFE0t2(DiagramScaleFor1Cm);
		return null;
	}

	internal static bool h66qVn61Oxa94keTq4eT()
	{
		return VTrlmb617bQ4HoZg5RoH == null;
	}
}
