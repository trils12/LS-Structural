using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class LiveLoadConfig : ObservableObject
{
	private string YsLjNXrooqe;

	private string W7SjN0fdP52;

	private double cs7jN2LvJRR;

	private double LTkjNfv7oL9;

	internal static object v891RI62HFMpSCeQCYUL;

	public string KhuVuc
	{
		get
		{
			return YsLjNXrooqe;
		}
		set
		{
			YsLjNXrooqe = value;
			OnPropertyChanged("KhuVuc");
		}
	}

	public string TenCongNang
	{
		get
		{
			return W7SjN0fdP52;
		}
		set
		{
			W7SjN0fdP52 = value;
			OnPropertyChanged("TenCongNang");
		}
	}

	public double GiaTriTieuChuan
	{
		get
		{
			return cs7jN2LvJRR;
		}
		set
		{
			cs7jN2LvJRR = value;
			OnPropertyChanged("GiaTriTieuChuan");
		}
	}

	public double HeSoVuotTai
	{
		get
		{
			return LTkjNfv7oL9;
		}
		set
		{
			LTkjNfv7oL9 = value;
			OnPropertyChanged("HeSoVuotTai");
		}
	}

	public static List<LiveLoadConfig> AJvjNrVfdBw()
	{
		return new List<LiveLoadConfig>
		{
			new LiveLoadConfig
			{
				KhuVuc = "A: Khu vực ở",
				TenCongNang = "A1.1 Sàn: Căn hộ nhà ở; phòng ngủ của nhà trẻ, nhà nghỉ, ký túc xá, bệnh viện; bếp và vệ sinh",
				GiaTriTieuChuan = 1.5,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "A: Khu vực ở",
				TenCongNang = "A1.2 Ban công, lô gia: Căn hộ nhà ở; phòng ngủ của nhà trẻ, nhà nghỉ, ký túc xá, bệnh viện; bếp và vệ sinh",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "A: Khu vực ở",
				TenCongNang = "A2 Sảnh, phòng chờ, hành lang, cầu thang",
				GiaTriTieuChuan = 3.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B1.1 Sàn: Phòng làm việc của cơ sở cơ quan, người nghiên cứu khoa học, sinh hoạt (phòng vệ sinh, phòng tắm...)",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B1.2 Ban công, lô gia: Phòng làm việc của cơ sở cơ quan, người nghiên cứu khoa học, sinh hoạt",
				GiaTriTieuChuan = 2.5,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B2.1 Sàn: Phòng thí nghiệm, phòng máy tính, khu bếp nhà công cộng",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B2.2 Ban công, lô gia: Phòng thí nghiệm, phòng máy tính, khu bếp nhà công cộng",
				GiaTriTieuChuan = 2.5,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B3 Tầng kỹ thuật, tầng nửa hầm",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B4 Sảnh, phòng chờ, hành lang, cầu thang",
				GiaTriTieuChuan = 3.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "B: Khu vực làm việc, văn phòng, kỹ thuật",
				TenCongNang = "B5 Các khu vực bảo dưỡng và sửa chữa",
				GiaTriTieuChuan = 1.5,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C1.1 Phòng học của cơ sở giáo dục, lễ tân",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C1.2 Phòng đọc sách",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C1.3 Phòng ăn, ví dụ trong cafe, nhà hàng, nhà ăn",
				GiaTriTieuChuan = 3.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C1.4 Sảnh, phòng chờ, hành lang, cầu thang",
				GiaTriTieuChuan = 3.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C2.1 Rạp chiếu phim, rạp hát, phòng hòa nhạc, nhà thờ, phòng hội trường, phòng họp",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C2.2 Sảnh, phòng chờ, hành lang, cầu thang",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C3 Khu vực công cộng trong nhà thờ, bảo tàng, triển lãm...",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C4 Phòng khiêu vũ, phòng tập thể hình, phòng bida...",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C5.1 Phòng hòa nhạc, phòng tập thể thao, khán đài, sân khấu, sàn thượng",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "C: Khu vực có thể tập trung đông người",
				TenCongNang = "C5.2 Sảnh, phòng chờ, hành lang, cầu thang",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "D: Khu vực thương mại",
				TenCongNang = "D1 Cửa hàng kinh doanh bán lẻ",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "D: Khu vực thương mại",
				TenCongNang = "D2 Bán hàng ở trung tâm thương mại, siêu thị",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "E: Khu vực kho",
				TenCongNang = "E1 Kho thương mại",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "E: Khu vực kho",
				TenCongNang = "E2.1 Sàn và dầm phụ: Phòng kho xưởng và công nghiệp",
				GiaTriTieuChuan = 3.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "E: Khu vực kho",
				TenCongNang = "E2.2 Dầm, cột, móng: Phòng kho xưởng và công nghiệp",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "E: Khu vực kho",
				TenCongNang = "E3 Kho sách, kho lưu trữ",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "F: Khu vực đỗ xe trọng lượng nhỏ",
				TenCongNang = "Khu vực đỗ xe (< 30 kN)",
				GiaTriTieuChuan = 3.5,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "F: Khu vực đỗ xe trọng lượng nhỏ",
				TenCongNang = "Đường dốc và đoạn đường vào của tầng hầm (< 30 kN)",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "G: Khu vực đỗ xe trọng lượng trung bình",
				TenCongNang = "G1.1 Khu vực đỗ xe (30-160 kN)",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "G: Khu vực đỗ xe trọng lượng trung bình",
				TenCongNang = "G1.2 Đường dốc và đoạn đường vào của tầng hầm (30-160 kN)",
				GiaTriTieuChuan = 7.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "G: Khu vực đỗ xe trọng lượng trung bình",
				TenCongNang = "G2 Toàn bộ các phần khu chức năng (> 160 kN)",
				GiaTriTieuChuan = 10.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "G: Khu vực đỗ xe trọng lượng trung bình",
				TenCongNang = "G3 Xe chữa cháy (> 160 kN)",
				GiaTriTieuChuan = 36.0,
				HeSoVuotTai = 1.2
			},
			new LiveLoadConfig
			{
				KhuVuc = "H: Mái không sử dụng",
				TenCongNang = "H1.1 Mái ngói, mái lợp xi măng, mái tôn...",
				GiaTriTieuChuan = 0.3,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "H: Mái không sử dụng",
				TenCongNang = "H1.2 Mái đua của nhà ở và công trình công cộng...",
				GiaTriTieuChuan = 1.4,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "I: Mái có sử dụng",
				TenCongNang = "I1.1 Khu vực tập trung đông người",
				GiaTriTieuChuan = 4.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "I: Mái có sử dụng",
				TenCongNang = "I1.2 Những chỗ nghỉ ngơi",
				GiaTriTieuChuan = 1.5,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "I: Mái có sử dụng",
				TenCongNang = "I1.3 Các phần khu chức năng còn lại",
				GiaTriTieuChuan = 0.7,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "L: Khu vực chăn nuôi",
				TenCongNang = "L1 Gia súc nhỏ",
				GiaTriTieuChuan = 2.0,
				HeSoVuotTai = 1.3
			},
			new LiveLoadConfig
			{
				KhuVuc = "L: Khu vực chăn nuôi",
				TenCongNang = "L2 Gia súc lớn",
				GiaTriTieuChuan = 5.0,
				HeSoVuotTai = 1.3
			}
		};
	}

	internal static bool lTMEjH62U3vWI5ZymIHm()
	{
		return v891RI62HFMpSCeQCYUL == null;
	}
}
