using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public static class SeismicReferenceData
{
	public static readonly SeismicGroundType[] GroundTypesType1;

	public static readonly SeismicGroundType[] GroundTypesType2;

	public static readonly (int, double, double, double, double)[] WpVxMVKgXty;

	public static readonly ImportanceClassOption[] ImportanceClasses;

	public static readonly BehaviorFactorOption[] BehaviorPresets;

	public static readonly (string, double)[] ClexMnoPaU5;

	public static readonly (string, double, double, double)[] dyKxMsLDSkW;

	public static readonly (string, string[], int)[] VtSxMHGeAHp;

	private static object xTHvhn6CdsJAbw2RHnaS;

	public static SeismicGroundType[] GroundTypes => GroundTypesType1;

	public static List<SeismicProvince> Provinces => SeismicLocationDatabase.Provinces;

	public static SeismicGroundType[] b0Ixlde6Opi(int int_0)
	{
		if (int_0 == 2)
		{
			return GroundTypesType2;
		}
		return GroundTypesType1;
	}

	public static int rQaxlplQ79f(string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 1;
		}
		string nfnbU7U7NZk = HxtxlzEpm48(string_0);
		(string, string[], int)[] vtSxMHGeAHp = VtSxMHGeAHp;
		int num = 0;
		int result;
		while (true)
		{
			if (num >= vtSxMHGeAHp.Length)
			{
				return 1;
			}
			string string_1;
			string[] source;
			(string_1, source, result) = vtSxMHGeAHp[num];
			if (HxtxlzEpm48(string_1) == nfnbU7U7NZk)
			{
				break;
			}
			if (source.Any((string o) => HxtxlzEpm48(o) == nfnbU7U7NZk))
			{
				return result;
			}
			num++;
		}
		return result;
	}

	public static string? fEuxltwoLHr(string? string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string bo5bUgioxRq = HxtxlzEpm48(string_0);
			(string, string[], int)[] vtSxMHGeAHp = VtSxMHGeAHp;
			int num = 0;
			string text;
			while (true)
			{
				if (num >= vtSxMHGeAHp.Length)
				{
					return null;
				}
				string[] source;
				(text, source, _) = vtSxMHGeAHp[num];
				if (HxtxlzEpm48(text) == bo5bUgioxRq || source.Any((string o) => HxtxlzEpm48(o) == bo5bUgioxRq))
				{
					break;
				}
				num++;
			}
			return text;
		}
		return null;
	}

	private static string HxtxlzEpm48(string string_0)
	{
		string text = string_0.Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				if (c == 'đ' || c == 'Đ')
				{
					stringBuilder.Append('d');
				}
				else if (char.IsLetter(c))
				{
					stringBuilder.Append(char.ToLowerInvariant(c));
				}
			}
		}
		string text3 = stringBuilder.ToString();
		string[] array = new string[3] { "thanhpho", "thudo", "tinh" };
		foreach (string text4 in array)
		{
			if (text3.StartsWith(text4))
			{
				text3 = text3.Substring(text4.Length);
				break;
			}
		}
		return text3;
	}

	static SeismicReferenceData()
	{
		GroundTypesType1 = new SeismicGroundType[5]
		{
			new SeismicGroundType
			{
				Name = "A",
				Description = "Đá hoặc kiến tạo tựa đá (vs,30 > 800 m/s)",
				S = 1.0,
				TB = 0.15,
				TC = 0.4,
				TD = 2.0
			},
			new SeismicGroundType
			{
				Name = "B",
				Description = "Cát/sỏi rất chặt, sét rất cứng (360–800 m/s)",
				S = 1.2,
				TB = 0.15,
				TC = 0.5,
				TD = 2.0
			},
			new SeismicGroundType
			{
				Name = "C",
				Description = "Cát/sỏi chặt–chặt vừa, sét cứng (180–360 m/s)",
				S = 1.15,
				TB = 0.2,
				TC = 0.6,
				TD = 2.0
			},
			new SeismicGroundType
			{
				Name = "D",
				Description = "Đất rời xốp–chặt vừa, đất dính mềm (< 180 m/s)",
				S = 1.35,
				TB = 0.2,
				TC = 0.8,
				TD = 2.0
			},
			new SeismicGroundType
			{
				Name = "E",
				Description = "Lớp 5–20 m loại C/D trên nền cứng vs > 800 m/s",
				S = 1.4,
				TB = 0.15,
				TC = 0.5,
				TD = 2.0
			}
		};
		GroundTypesType2 = new SeismicGroundType[5]
		{
			new SeismicGroundType
			{
				Name = "A",
				Description = "Đá hoặc kiến tạo tựa đá (vs,30 > 800 m/s)",
				S = 1.0,
				TB = 0.05,
				TC = 0.25,
				TD = 1.2
			},
			new SeismicGroundType
			{
				Name = "B",
				Description = "Cát/sỏi rất chặt, sét rất cứng (360–800 m/s)",
				S = 1.35,
				TB = 0.05,
				TC = 0.25,
				TD = 1.2
			},
			new SeismicGroundType
			{
				Name = "C",
				Description = "Cát/sỏi chặt–chặt vừa, sét cứng (180–360 m/s)",
				S = 1.5,
				TB = 0.1,
				TC = 0.25,
				TD = 1.2
			},
			new SeismicGroundType
			{
				Name = "D",
				Description = "Đất rời xốp–chặt vừa, đất dính mềm (< 180 m/s)",
				S = 1.8,
				TB = 0.1,
				TC = 0.3,
				TD = 1.2
			},
			new SeismicGroundType
			{
				Name = "E",
				Description = "Lớp 5–20 m loại C/D trên nền cứng vs > 800 m/s",
				S = 1.6,
				TB = 0.05,
				TC = 0.25,
				TD = 1.2
			}
		};
		WpVxMVKgXty = new (int, double, double, double, double)[2]
		{
			(1, 0.9, 0.05, 0.15, 1.0),
			(2, 0.45, 0.05, 0.15, 1.0)
		};
		ImportanceClasses = new ImportanceClassOption[4]
		{
			new ImportanceClassOption
			{
				Name = "C1",
				Description = "Công trình nhà có vai trò quan trọng thứ yếu đến an toàn công cộng",
				GammaI = 0.8
			},
			new ImportanceClassOption
			{
				Name = "C2",
				Description = "Công trình nhà thông thường, không thuộc các cấp hậu quả khác",
				GammaI = 1.0
			},
			new ImportanceClassOption
			{
				Name = "C3-a",
				Description = "Khả năng chịu động đất quan trọng trên quan điểm hậu quả khi sụp đổ",
				GammaI = 1.2
			},
			new ImportanceClassOption
			{
				Name = "C3-b",
				Description = "Vai trò sống còn cho bảo vệ con người khi xảy ra động đất",
				GammaI = 1.4
			}
		};
		BehaviorPresets = new BehaviorFactorOption[17]
		{
			new BehaviorFactorOption
			{
				Ductility = "DCL",
				System = "Mọi hệ BTCT (cấp dẻo thấp)",
				Q0 = 1.5,
				Ct = 0.075
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Khung BTCT nhiều tầng nhiều nhịp (3,0×1,3)",
				Q0 = 3.9000000000000004,
				Ct = 0.075
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Khung BTCT nhiều tầng một nhịp (3,0×1,2)",
				Q0 = 3.5999999999999996,
				Ct = 0.075
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Hệ hỗn hợp khung-vách (3,0×1,3)",
				Q0 = 3.9000000000000004,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Hệ tường kép / vách có lỗ (3,0×1,2)",
				Q0 = 3.5999999999999996,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Hệ tường không thuộc hệ tường kép (3,0)",
				Q0 = 3.0,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Hệ dễ xoắn (2,0)",
				Q0 = 2.0,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Hệ con lắc ngược (1,5)",
				Q0 = 1.5,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Khung BTCT nhiều tầng nhiều nhịp (4,5×1,3)",
				Q0 = 5.8500000000000005,
				Ct = 0.075
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Hệ tường kép / vách có lỗ (4,5×1,2)",
				Q0 = 5.3999999999999995,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Hệ tường không thuộc hệ tường kép (4,0×1,1)",
				Q0 = 4.4,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Hệ dễ xoắn (3,0)",
				Q0 = 3.0,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Hệ con lắc ngược (2,0)",
				Q0 = 2.0,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Khung thép chịu mô men (q = 4)",
				Q0 = 4.0,
				Ct = 0.085
			},
			new BehaviorFactorOption
			{
				Ductility = "DCH",
				System = "Khung thép chịu mô men nhiều tầng (5×1,3)",
				Q0 = 6.5,
				Ct = 0.085
			},
			new BehaviorFactorOption
			{
				Ductility = "DCM",
				System = "Khung thép giằng đúng tâm (q = 4)",
				Q0 = 4.0,
				Ct = 0.05
			},
			new BehaviorFactorOption
			{
				Ductility = "DCL",
				System = "Kết cấu thép cấp dẻo thấp (q = 1,5)",
				Q0 = 1.5,
				Ct = 0.05
			}
		};
		ClexMnoPaU5 = new (string, double)[3]
		{
			("0,085 — Khung thép không gian chịu mô men", 0.085),
			("0,075 — Khung BTCT chịu mô men / khung thép giằng lệch tâm", 0.075),
			("0,050 — Các kết cấu khác (vách, lõi...)", 0.05)
		};
		dyKxMsLDSkW = new (string, double, double, double)[8]
		{
			("Loại A–C (ở, văn phòng, tập trung đông người) — tầng mái", 1.0, 0.3, 0.3),
			("Loại A–B — các tầng sử dụng đồng thời", 0.8, 0.3, 0.24),
			("Loại A–B — các tầng sử dụng độc lập", 0.5, 0.3, 0.15),
			("Loại C (tập trung đông người) — sử dụng đồng thời", 0.8, 0.6, 0.48),
			("Loại C (tập trung đông người) — sử dụng độc lập", 0.5, 0.6, 0.3),
			("Loại D (thương mại) — tất cả tầng", 1.0, 0.6, 0.6),
			("Loại E (kho lưu trữ) — tất cả tầng", 1.0, 0.8, 0.8),
			("Loại F (gara xe ≤ 30 kN) — tất cả tầng", 1.0, 0.6, 0.6)
		};
		VtSxMHGeAHp = new (string, string[], int)[34]
		{
			("Thành phố Hà Nội", new string[2] { "Hà Nội", "Hà Tây" }, 1),
			("Thành phố Hồ Chí Minh", new string[3] { "Hồ Chí Minh", "Bà Rịa - Vũng Tàu", "Bình Dương" }, 2),
			("Thành phố Hải Phòng", new string[2] { "Hải Phòng", "Hải Dương" }, 1),
			("Thành phố Đà Nẵng", new string[2] { "Đà Nẵng", "Quảng Nam" }, 1),
			("Thành phố Cần Thơ", new string[3] { "Cần Thơ", "Hậu Giang", "Sóc Trăng" }, 2),
			("Thành phố Huế", new string[1] { "Thừa Thiên Huế" }, 1),
			("An Giang", new string[2] { "An Giang", "Kiên Giang" }, 2),
			("Bắc Ninh", new string[2] { "Bắc Ninh", "Bắc Giang" }, 1),
			("Cà Mau", new string[2] { "Cà Mau", "Bạc Liêu" }, 2),
			("Cao Bằng", new string[1] { "Cao Bằng" }, 1),
			("Đắk Lắk", new string[2] { "Đắk Lắk", "Phú Yên" }, 1),
			("Điện Biên", new string[1] { "Điện Biên" }, 1),
			("Đồng Nai", new string[2] { "Đồng Nai", "Bình Phước" }, 2),
			("Đồng Tháp", new string[2] { "Đồng Tháp", "Tiền Giang" }, 2),
			("Gia Lai", new string[2] { "Gia Lai", "Bình Định" }, 1),
			("Hà Tĩnh", new string[1] { "Hà Tĩnh" }, 1),
			("Hưng Yên", new string[2] { "Hưng Yên", "Thái Bình" }, 1),
			("Khánh Hòa", new string[2] { "Khánh Hòa", "Ninh Thuận" }, 2),
			("Lai Châu", new string[1] { "Lai Châu" }, 1),
			("Lạng Sơn", new string[1] { "Lạng Sơn" }, 1),
			("Lào Cai", new string[2] { "Lào Cai", "Yên Bái" }, 1),
			("Lâm Đồng", new string[3] { "Lâm Đồng", "Đắk Nông", "Bình Thuận" }, 2),
			("Nghệ An", new string[1] { "Nghệ An" }, 1),
			("Ninh Bình", new string[3] { "Ninh Bình", "Hà Nam", "Nam Định" }, 1),
			("Quảng Ngãi", new string[2] { "Quảng Ngãi", "Kon Tum" }, 1),
			("Quảng Ninh", new string[1] { "Quảng Ninh" }, 1),
			("Quảng Trị", new string[2] { "Quảng Trị", "Quảng Bình" }, 1),
			("Phú Thọ", new string[3] { "Phú Thọ", "Vĩnh Phúc", "Hòa Bình" }, 1),
			("Sơn La", new string[1] { "Sơn La" }, 1),
			("Tây Ninh", new string[2] { "Tây Ninh", "Long An" }, 2),
			("Thái Nguyên", new string[2] { "Thái Nguyên", "Bắc Kạn" }, 1),
			("Thanh Hóa", new string[1] { "Thanh Hóa" }, 1),
			("Tuyên Quang", new string[2] { "Tuyên Quang", "Hà Giang" }, 1),
			("Vĩnh Long", new string[3] { "Vĩnh Long", "Bến Tre", "Trà Vinh" }, 2)
		};
	}

	internal static bool rkwbTo6CpiSbB8heDQMm()
	{
		return xTHvhn6CdsJAbw2RHnaS == null;
	}
}
