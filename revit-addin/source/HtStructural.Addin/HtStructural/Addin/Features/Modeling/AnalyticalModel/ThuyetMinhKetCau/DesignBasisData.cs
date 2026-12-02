using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class DesignBasisData : INotifyPropertyChanged
{
	private string oRamrgcqtHY = "";

	private string YikmraZ8pkn = "";

	private string Qq4mrKPAdcs = "Căn cứ Quyết định đầu tư số: ......... ngày: ... tháng ... năm ...\ncủa .................................................... phê duyệt quy mô và tổng mức đầu tư dự án.\nCăn cứ Phương án kiến trúc được chủ đầu tư lựa chọn.";

	private string zpvmrEV57iR = "Bê tông:\nVật liệu bê tông được sử dụng trong công trình là Bê tông nặng có khối lượng riêng trung bình từ 2200 kG/m³ đến 2500 kG/m³.\nCác tính chất cơ bản khi cần xác định các chỉ tiêu cơ lý là: Cấp độ bền chịu nén (Mác bê tông) ký hiệu B và cấp độ bền chịu kéo ký hiệu Bt.\n\nCốt thép:\n- Cốt thép vằn gai nhóm CB300-V, CB400-V, CB500-V.\n- Cốt thép trơn nhóm CB240-T.\n- Thép hình lõi mềm, thép bản mã CCT-34s hoặc tương đương.\n\nCác kết cấu khác:\n- Cổ móng xây gạch đặc vữa XM mác 75. Tường bao ngoài và tường ngăn xây gạch vữa XM mác 75.";

	private string Cotmr4yGQlg = "Tư vấn sử dụng các phần mềm chuyên ngành hỗ trợ phân tích kết cấu gồm:\n- Xây dựng mô hình 3D, phân tích kết cấu và xuất kết quả nội lực bằng CSi ETABS.\n- Tính toán thiết kế diện tích cốt thép dầm, cột, vách theo TCVN 5574-2018 bằng ứng dụng HT Structural Addin cho Revit.\n- Tính toán chi tiết hệ cốt thép sàn bằng CSi SAFE.\n- Và một số bảng tính bổ trợ thiết kế trên Microsoft Excel và Word.";

	private string W8emroT7guJ = "Tiêu chuẩn ACI, UBC, EUROCODE, BS, ...";

	[CompilerGenerated]
	private readonly ObservableCollection<DesignStandardItem> loimrkkEEGQ = new ObservableCollection<DesignStandardItem>
	{
		new DesignStandardItem
		{
			IsSelected = true,
			MaTieuChuan = "TCVN 2737:2023",
			TenTieuChuan = "Tải trọng và tác động - Tiêu chuẩn thiết kế"
		},
		new DesignStandardItem
		{
			IsSelected = true,
			MaTieuChuan = "TCVN 5574:2018",
			TenTieuChuan = "Kết cấu bê tông và bê tông cốt thép - Tiêu chuẩn thiết kế"
		},
		new DesignStandardItem
		{
			IsSelected = true,
			MaTieuChuan = "TCVN 9386:2012",
			TenTieuChuan = "Thiết kế công trình chịu động đất"
		},
		new DesignStandardItem
		{
			IsSelected = true,
			MaTieuChuan = "TCXD 229:1999",
			TenTieuChuan = "Chỉ dẫn tính toán thành phần động của tải trọng gió"
		},
		new DesignStandardItem
		{
			IsSelected = true,
			MaTieuChuan = "TCVN 1651:2018",
			TenTieuChuan = "Thép cốt bê tông"
		},
		new DesignStandardItem
		{
			IsSelected = false,
			MaTieuChuan = "TCVN 9362:2012",
			TenTieuChuan = "Tiêu chuẩn thiết kế nền nhà và công trình"
		},
		new DesignStandardItem
		{
			IsSelected = false,
			MaTieuChuan = "TCVN 10304:2014",
			TenTieuChuan = "Móng cọc - Tiêu chuẩn thiết kế"
		},
		new DesignStandardItem
		{
			IsSelected = false,
			MaTieuChuan = "TCVN 4453:1995",
			TenTieuChuan = "Kết cấu bê tông và bê tông cốt thép - Quy phạm thi công"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<SoilLayerItem> zNdmrA8ipLw = new ObservableCollection<SoilLayerItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> abymrFRjuLB = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> UOKmrY7XuuH = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> rbwmrdfIA3w = new ObservableCollection<string>();

	private static object dTsxlJ6vyPj4yMIbABW6;

	public string CanCuPhapLy
	{
		get
		{
			return Qq4mrKPAdcs;
		}
		set
		{
			Qq4mrKPAdcs = value ?? "";
			O0lmrq9Wh75("CanCuPhapLy");
		}
	}

	public string VatLieuSuDung
	{
		get
		{
			return zpvmrEV57iR;
		}
		set
		{
			zpvmrEV57iR = value ?? "";
			O0lmrq9Wh75("VatLieuSuDung");
		}
	}

	public string PhanMemUngDung
	{
		get
		{
			return Cotmr4yGQlg;
		}
		set
		{
			Cotmr4yGQlg = value ?? "";
			O0lmrq9Wh75("PhanMemUngDung");
		}
	}

	public string TaiLieuThamKhaoKhac
	{
		get
		{
			return W8emroT7guJ;
		}
		set
		{
			W8emroT7guJ = value ?? "";
			O0lmrq9Wh75("TaiLieuThamKhaoKhac");
		}
	}

	public ObservableCollection<DesignStandardItem> DanhSachTieuChuan
	{
		[CompilerGenerated]
		get
		{
			return loimrkkEEGQ;
		}
	}

	public ObservableCollection<SoilLayerItem> DanhSachDiaChatLayer
	{
		[CompilerGenerated]
		get
		{
			return zNdmrA8ipLw;
		}
	}

	public string GiaiPhapKetCau
	{
		get
		{
			return oRamrgcqtHY;
		}
		set
		{
			oRamrgcqtHY = value ?? "";
			O0lmrq9Wh75("GiaiPhapKetCau");
		}
	}

	public string GiaiPhapMong
	{
		get
		{
			return YikmraZ8pkn;
		}
		set
		{
			YikmraZ8pkn = value ?? "";
			O0lmrq9Wh75("GiaiPhapMong");
		}
	}

	public ObservableCollection<string> DanhSachTietDienFrame
	{
		[CompilerGenerated]
		get
		{
			return abymrFRjuLB;
		}
	}

	public ObservableCollection<string> DanhSachTietDienArea
	{
		[CompilerGenerated]
		get
		{
			return UOKmrY7XuuH;
		}
	}

	public ObservableCollection<string> DanhSachVatLieu
	{
		[CompilerGenerated]
		get
		{
			return rbwmrdfIA3w;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void ySjmrOr1GtN(EtabsReportConnector etabsReportConnector_0)
	{
		if (etabsReportConnector_0 == null || !etabsReportConnector_0.IsConnected)
		{
			return;
		}
		DanhSachTietDienFrame.Clear();
		foreach (string item in etabsReportConnector_0.DgAm61De19X())
		{
			DanhSachTietDienFrame.Add(item);
		}
		DanhSachTietDienArea.Clear();
		foreach (string item2 in etabsReportConnector_0.MNMm67jGSZN())
		{
			DanhSachTietDienArea.Add(item2);
		}
		DanhSachVatLieu.Clear();
		foreach (string item3 in etabsReportConnector_0.W6Mm6Okm8Pl())
		{
			DanhSachVatLieu.Add(item3);
		}
	}

	protected void O0lmrq9Wh75([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool x0F1ys6vSZckLbgjlHMV()
	{
		return dTsxlJ6vyPj4yMIbABW6 == null;
	}
}
