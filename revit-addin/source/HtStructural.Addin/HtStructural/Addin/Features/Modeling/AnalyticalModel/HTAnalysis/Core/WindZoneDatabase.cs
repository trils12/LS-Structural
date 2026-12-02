using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class WindZoneDatabase
{
	public static readonly List<WindProvince> Provinces;

	internal static object KTJt9K6Evuyi6UGeLab5;

	static WindZoneDatabase()
	{
		Provinces = new List<WindProvince>
		{
			new WindProvince
			{
				Name = "1. Thành phố Hà Nội",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các quận, thị xã, huyện (không bao gồm các huyện Mỹ Đức, Phú Xuyên, Thường Tín và Ứng Hòa)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Mỹ Đức (xã Đại Hưng, xã Hùng Tiến, xã Hương Sơn, xã Vạn Kim)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Mỹ Đức (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Xuyên (xã Phú Túc, xã Hồng Minh, xã Tri Trung)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Xuyên (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Thường Tín (xã Minh Cường, xã Thống Nhất, xã Tô Hiệu, xã Vạn Điểm, xã Văn Tự)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Thường Tín (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Ứng Hoà (thị trấn Vân Đình, xã Quảng Phú Cầu, xã Liên Bạt, xã Đồng Tiến, xã Sơn Công, xã Hoa Sơn, xã Trường Thịnh, xã Viên Nội, xã Viên An, xã Cao Thành, xã Hoà Xá)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Ứng Hoà (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "2. Thành phố Hồ Chí Minh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, quận, huyện (bao gồm cả thành phố Thủ Đức, không bao gồm huyện Củ Chi)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Củ Chi",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "3. Thành phố Hải Phòng",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các quận, huyện (không bao gồm các huyện Bạch Long Vĩ và Thủy Nguyên)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 55
					},
					new WindLocationInfo
					{
						Name = "Huyện Bạch Long Vĩ",
						Zone = "V",
						Wo = 185,
						V3s50 = 61
					},
					new WindLocationInfo
					{
						Name = "Huyện Thủy Nguyên",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "4. Thành phố Đà Nẵng",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các quận, huyện (không bao gồm các huyện Hòa Vang và Hoàng Sa)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hòa Vang (xã Hòa Ninh, xã Hòa Phú, xã Hòa Khương)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hòa Vang (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoàng Sa (tất cả các đảo thuộc quần đảo Hoàng Sa)",
						Zone = "V",
						Wo = 185,
						V3s50 = 61
					}
				}
			},
			new WindProvince
			{
				Name = "5. Thành phố Cần Thơ",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các quận, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "6. An Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Thoại Sơn, Tri Tôn)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thoại Sơn (thị trấn Phú Hòa, xã Định Mỹ, xã Định Thành, xã Phú Thuận, xã Tây Phú, xã Vĩnh Chánh, xã Vĩnh Phú, xã Vĩnh Trạch)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thoại Sơn (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tri Tôn (thị trấn Ba Chúc, thị trấn Tri Tôn, xã Châu Lăng, xã Lạc Quới, xã Lê Trì, xã Núi Tô, xã Tà Đảnh)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Tri Tôn (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "7. Bà Rịa - Vũng Tàu",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện Côn Đảo)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Côn Đảo",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "8. Bạc Liêu",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "9. Bắc Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện Sơn Động)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Động (thị trấn Tây Yên Tử, xã Dương Hưu, xã Long Sơn, xã Thanh Luận)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Động (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "10. Bắc Kạn",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các huyện (không bao gồm thành phố Bắc Kạn và huyện Ngân Sơn)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Thành phố Bắc Kạn",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Ngân Sơn",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "11. Bắc Ninh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện Lương Tài)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lương Tài (xã Lai Hạ, xã Minh Tân, xã Trung Chính, xã Trung Kênh, xã Trừng Xá)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Lương Tài (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "12. Bến Tre",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "13. Bình Dương",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "14. Bình Định",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện An Lão, Hoài Ân, Tây Sơn, Vân Canh và Vĩnh Thạnh)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện An Lão (xã An Toàn, xã An Vinh, xã An Nghĩa)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện An Lão (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoài Ân (xã Dak Mang, xã Bok Tới, xã Ân Nghĩa, xã Ân Sơn)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoài Ân (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tây Sơn (xã Bình Thuận, xã Tây An, xã Tây Vinh)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tây Sơn (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Vân Canh (thị trấn Vân Canh, xã Canh Liên, xã Canh Thuận, xã Canh Hòa)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Vân Canh (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Vĩnh Thạnh",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "15. Bình Phước",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "16. Bình Thuận",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Phan Thiết",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Bình (xã Bình An, xã Bình Tân, xã Hải Ninh, xã Phan Điền, xã Phan Lâm, xã Phan Sơn, xã Phan Thanh, xã Phan Tiến, xã Sông Bình, xã Sông Lũy)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Bình (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đức Linh",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Tân",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Thuận Bắc (thị trấn Phú Long, xã Hồng Sơn, xã Hàm Liêm, xã Hàm Đức, xã Hàm Hiệp, xã Hàm Thắng)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Thuận Bắc (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Thuận Nam (xã Hàm Cần, xã Hàm Thạnh, xã Mương Mán, xã Mỹ Thạnh)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Thuận Nam (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Quý",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tánh Linh",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Tuy Phong",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thị xã La Gi",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "17. Cà Mau",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "18. Cao Bằng",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "19. Đắk Lắk",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện M'Đrắk)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện M'Đrắk (thị trấn M'Đrắk, xã Cư M'ta, xã Ea Pil, xã Krông Á, xã Krông Jing)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện M'Đrắk (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "20. Đắk Nông",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "21. Điện Biên",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "22. Đồng Nai",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Biên Hòa",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thành phố Long Khánh",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Cẩm Mỹ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Định Quán",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Long Thành",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nhơn Trạch",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tân Phú",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thống Nhất",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Trảng Bom",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Vĩnh Cửu",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Xuân Lộc",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "23. Đồng Tháp",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Châu Thành và Lai Vung)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Châu Thành",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lai Vung (xã Phong Hòa, xã Long Thắng, xã Tân Hòa, xã Định Hòa)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lai Vung (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "24. Gia Lai",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "25. Hà Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Hà Giang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Mê",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Quang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đồng Văn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoàng Su Phì",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Mèo Vạc",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quang Bình",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Quản Bạ",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Vị Xuyên",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Xín Mần",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Minh",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "26. Hà Nam",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện Bình Lục)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Bình Lục",
						Zone = "IV",
						Wo = 155,
						V3s50 = 55
					}
				}
			},
			new WindProvince
			{
				Name = "27. Hà Tĩnh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Hà Tĩnh",
						Zone = "IV",
						Wo = 155,
						V3s50 = 55
					},
					new WindLocationInfo
					{
						Name = "Thị xã Hồng Lĩnh",
						Zone = "IV",
						Wo = 155,
						V3s50 = 55
					},
					new WindLocationInfo
					{
						Name = "Thị xã Kỳ Anh",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Can Lộc",
						Zone = "IV",
						Wo = 155,
						V3s50 = 55
					},
					new WindLocationInfo
					{
						Name = "Huyện Cẩm Xuyên (thị trấn Thiên Cầm, xã Cẩm Dương, xã Yên Hòa, xã Cẩm Lĩnh, xã Cẩm Lộc, xã Cẩm Nhượng, xã Cẩm Trung)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Cẩm Xuyên (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Đức Thọ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hương Khê (xã Hương Lâm, xã Hương Liên, xã Hương Trà, xã Hương Vĩnh, xã Hương Xuân, xã Phú Gia, xã Phú Phong)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hương Khê (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hương Sơn (thị trấn Tây Sơn, xã Quang Diệm, xã Sơn Hàm, xã Sơn Hồng, xã Sơn Kim 1, xã Sơn Kim 2, xã Sơn Lĩnh, xã Sơn Tây)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hương Sơn (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Kỳ Anh",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Nghi Xuân",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Thạch Hà",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Vũ Quang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lộc Hà",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "28. Hải Dương",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm huyện Tứ Kỳ)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tứ Kỳ",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "29. Hậu Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "30. Hòa Bình",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, huyện (không bao gồm các huyện Đà Bắc, Lạc Thủy, Mai Châu và Yên Thủy)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đà Bắc (thị trấn Đà Bắc, xã Tân Minh, xã Vầy Nưa, xã Cao Sơn, xã Tú Lý, xã Hiền Lương, xã Toàn Sơn)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đà Bắc (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Lạc Thủy (thị trấn Ba Hàng Đồi, xã Hưng Thi, xã Phú Thành, xã Thống Nhất, xã Phú Lão,)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lạc Thủy (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Mai Châu (thị trấn Mai Châu, xã Mai Hạ, xã Mai Hịch, xã Nà Phòn, xã Sơn Thủy, xã Tân Thành, xã Đồng Tân, xã Thành Sơn, xã Vạn Mai)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Mai Châu (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Thủy (xã Lạc Lương, xã Lạc Thịnh, xã Lạc Sĩ, xã Đa Phúc)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Thủy (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "31. Hưng Yên",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Văn Giang và Văn Lâm)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Giang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Lâm",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "32. Khánh Hòa",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Khánh Sơn, Khánh Vĩnh và Trường Sa)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Khánh Sơn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Khánh Vĩnh",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Trường Sa (tất cả các đảo thuộc quần đảo Trường Sa)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "33. Kiên Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Kiên Hải và thành phố Phú Quốc)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thành phố Phú Quốc (bao gồm đảo Phú Quốc và các đảo khác thuộc thành phố Phú Quốc), Huyện Kiên Hải",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "34. Kon Tum",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "35. Lai Châu",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "36. Lạng Sơn",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, huyện (không bao gồm các huyện Đình Lập và Hữu Lũng)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Đình Lập (xã Bắc Lãng, xã Châu Sơn, xã Đồng Thắng, xã Lâm Ca)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đình Lập (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hữu Lũng (xã Đồng Tiến, xã Hoà Thắng, xã Minh Hòa, xã Minh Sơn, xã Thanh Sơn, xã Vân Nham)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hữu Lũng (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "37. Lào Cai",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, huyện (không bao gồm thị xã Sa Pa và các huyện Bát Xát và Văn Bàn)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Thị xã Sa Pa",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bát Xát (Thị trấn Bát Xát, xã Quang Kim, xã Tòng Sành)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Bát Xát (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Bàn (xã Dần Thàng, xã Dương Qùy, xã Hòa Mạc, xã Khánh Yên Hạ, xã Khánh Yên Trung, xã Minh Lương, xã Nậm Chầy, xã Nậm Mả, xã Nậm Xây, xã Nậm Xé, xã Thẩm Dương)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Bàn (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "38. Lâm Đồng",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "39. Long An",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Tân An",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bến Lức",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Cần Giuộc",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Cần Đước",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Châu Thành",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đức Hoà",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Đức Huệ",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Mộc Hoá",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Tân Hưng",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Tân Thạnh",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Tân Trụ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Thạnh Hoá",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thủ Thừa",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Vĩnh Hưng",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Thị xã Kiến Tường",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "40. Nam Định",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "41. Nghệ An",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Vinh",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Thị xã Cửa Lò",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thị xã Hoàng Mai",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thị xã Thái Hoà",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Con Cuông",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Diễn Châu",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Đô Lương",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hưng Nguyên",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Kỳ Sơn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Nam Đàn",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nghi Lộc (xã Nghi Thiết, xã Khánh Hợp, xã Nghi Quang, xã Nghi Tiến)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Nghi Lộc (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Nghĩa Đàn (xã Nghĩa An, xã Nghĩa Đức, xã Nghĩa Hiếu, xã Nghĩa Hồng, xã Nghĩa Hưng, xã Nghĩa Khánh, xã Nghĩa Thành, xã Nghĩa Mai, xã Nghĩa Minh, xã Nghĩa Thịnh, xã Nghĩa Yên)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nghĩa Đàn (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quế Phong",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quỳ Châu (xã Châu Bính, xã Châu Hạnh, xã Châu Hội, xã Châu Nga)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Quỳ Châu (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quỳ Hợp",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Quỳnh Lưu (xã An Hoà, xã Quỳnh Nghĩa, xã Quỳnh Bảng, xã Quỳnh Đôi, xã Quỳnh Long, xã Quỳnh Lương, xã Quỳnh Minh, xã Quỳnh Thanh, xã Quỳnh Thuận, xã Quỳnh Yên, xã Tiến Thủy)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Quỳnh Lưu (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tân Kỳ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Thanh Chương",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tương Dương",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Thành (xã Đô Thành, xã Đức Thành, xã Hậu Thành, xã Hoa Thành, xã Hồng Thành, xã Hợp Thành, xã Lăng Thành, xã Mã Thành, xã Nhân Thành, xã Phú Thành, xã Phúc Thành, xã Sơn Thành, xã Tân Thành, xã Thọ Thành, xã Tiến Thành, xã Văn Thành, xã Viên Thành, xã Vĩnh Thành)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Thành (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "42. Ninh Bình",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Ninh Bình",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thành phố Tam Điệp",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Gia Viễn",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoa Lư",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Kim Sơn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Nho Quan",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Khánh",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Mô",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "43. Ninh Thuận",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Phan Rang - Tháp Chàm",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Bác Ái",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Ninh Hải",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Ninh Phước",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Ninh Sơn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thuận Bắc",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Thuận Nam",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "44. Phú Thọ",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "45. Phú Yên",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Đồng Xuân, Sông Hinh, Sơn Hoà và Tây Hòa)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Đồng Xuân (xã Phú Mỡ, xã Xuân Phước, xã Xuân Quang 1, xã Xuân Quang 2, xã Xuân Quang 3)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đồng Xuân (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Sông Hinh",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Hoà",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tây Hòa (xã Hòa Mỹ Đông, xã Hòa Mỹ Tây, xã Hoà Phong, xã Hòa Phú, xã Sơn Thành Đông, xã Sơn Thành Tây)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tây Hòa (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "46. Quảng Bình",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Đồng Hới",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Thị xã Ba Đồn",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Bố Trạch (xã Bắc Trạch, xã Đại Trạch, xã Đồng Trạch, xã Đức Trạch, xã Hải Phú, xã Lý Trạch, xã Nhân Trạch, xã Thanh Trạch, xã Trung Trạch)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Bố Trạch (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lệ Thủy (xã Ngư Thủy Bắc, xã Ngư Thủy, xã Sen Thủy)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Lệ Thủy (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Minh Hoá",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quảng Ninh",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quảng Trạch",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tuyên Hoá",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "47. Quảng Nam",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Tam Kỳ",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Thành phố Hội An",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Thị xã Điện Bàn",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Trà My (xã Trà Bui, xã Trà Đốc, xã Trà Sơn, xã Trà Tân)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Bắc Trà My (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Duy Xuyên (xã Duy Sơn, xã Duy Phú, xã Duy Hòa, xã Duy Trinh, xã Duy Châu, xã Duy Thu, xã Duy Tân)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Duy Xuyên (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Đại Lộc",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đông Giang",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Hiệp Đức",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nam Giang",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Nam Trà My",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Nông Sơn",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Núi Thành",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Phước Sơn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quế Sơn (thị trấn Hương An, xã Quế Mỹ, xã Quế Phú, xã Quế Xuân 1, xã Quế Xuân 2)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quế Sơn (các địa danh hành chính còn lại)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Tây Giang",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thăng Bình",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Tiên Phước",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Ninh (Thị trấn Phú Thịnh, xã Tam Lãnh, xã Tam Lộc, xã Tam Dân, xã Tam Vinh, xã Tam Phước, xã Tam Thái)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Ninh (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "48. Quảng Ngãi",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, huyện (không bao gồm các huyện Ba Tơ, Minh Long, Sơn Hà, Sơn Tây và Trà Bồng)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Ba Tơ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Minh Long",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Hà",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Tây (xã Sơn Lập, xã Sơn Tân, xã Sơn Màu, xã Sơn Tinh)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Tây (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Trà Bồng",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "49. Quảng Ninh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm thị xã Quảng Yên, các huyện Bình Liêu, Cô Tô và Vân Đồn)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Bình Liêu",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Cô Tô",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thị xã Quảng Yên",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Vân Đồn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "50. Quảng Trị",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Gio Linh, Hướng Hóa, Triệu Phong, Vĩnh Linh và Cồn Cỏ)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Gio Linh",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hướng Hoá",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Triệu Phong",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Vĩnh Linh",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Cồn Cỏ",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "51. Sóc Trăng",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "52. Sơn La",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "53. Tây Ninh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "54. Thái Bình",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					}
				}
			},
			new WindProvince
			{
				Name = "55. Thái Nguyên",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả các thành phố, thị xã, huyện (không bao gồm các huyện Đồng Hỷ, Phú Lương và Võ Nhai)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đồng Hỷ (thị trấn Trại Cau, xã Hợp Tiến, xã Nam Hoà, xã Tân Lợi)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đồng Hỷ (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Lương",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Võ Nhai",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					}
				}
			},
			new WindProvince
			{
				Name = "56. Thanh Hóa",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Thanh Hóa",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thành phố Sầm Sơn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thị xã Bỉm Sơn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Thị xã Nghi Sơn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Bá Thước",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Cẩm Thủy",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Đông Sơn",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hà Trung (xã Hà Hải, xã Lĩnh Toại, xã Hà Vinh)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Hà Trung (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Hậu Lộc",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Hoằng Hoá",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Lang Chánh",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Mường Lát",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Nga Sơn",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Ngọc Lặc",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Như Thanh",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Như Xuân",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nông Cống",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quảng Xương (thị trấn Tân Phong, xã Quảng Hòa, xã Quảng Hợp, xã Quảng Long, xã Quảng Ngọc, xã Quảng Phúc, xã Quảng Trạch, xã Quảng Văn, xã Quảng Yên)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quảng Xương (các địa danh hành chính còn lại)",
						Zone = "IV",
						Wo = 155,
						V3s50 = 56
					},
					new WindLocationInfo
					{
						Name = "Huyện Quan Hoá",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Quan Sơn",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Thạch Thành",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Thọ Xuân (thị trấn Lam Sơn, Thị trấn Sao Vàng, xã Quảng Phú, xã Thọ Diên, xã Thọ Hải, xã Thọ Lâm, xã Thọ Lập, xã Thuận Minh, xã Thọ Xương, xã Xuân Bái, xã Xuân Hòa, xã Xuân Hưng, xã Xuân Phú, xã",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Thọ Xuân (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Thường Xuân",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Thiệu Hóa",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Triệu Sơn",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Vĩnh Lộc",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Định",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "57. Thừa Thiên Huế",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Huế",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thị xã Hương Thủy",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thị xã Hương Trà",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện A Lưới",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Nam Đông (xã Thượng Lộ, xã Hương Phú, xã Hương Lộc)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Nam Đông (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Lộc (thị trấn Phú Lộc, xã Lộc Điền, xã Lộc Trì, xã Xuân Lộc, xã Lộc Hoà, xã Lộc Bổn, xã Lộc An, xã Lộc Sơn, xã Vinh Hưng)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Lộc (các địa danh hành chính còn lại)",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Phú Vang",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Phong Điền",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					},
					new WindLocationInfo
					{
						Name = "Huyện Quảng Điền",
						Zone = "III",
						Wo = 125,
						V3s50 = 50
					}
				}
			},
			new WindProvince
			{
				Name = "58. Tiền Giang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "59. Trà Vinh",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, quận, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "60. Tuyên Quang",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Tuyên Quang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Chiêm Hoá",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Hàm Yên",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Na Hang",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Sơn Dương",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Sơn",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lâm Bình",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "61. Vĩnh Long",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "62. Vĩnh Phúc",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Tất cả thành phố, thị xã, huyện",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			},
			new WindProvince
			{
				Name = "63. Yên Bái",
				Locations = new List<WindLocationInfo>
				{
					new WindLocationInfo
					{
						Name = "Thành phố Yên Bái",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Thị xã Nghĩa Lộ",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Lục Yên",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Mù Căng Chải",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Trạm Tấu",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Trấn Yên",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Chấn (thị trấn Nông trường Liên Sơn, xã Cát Thịnh, xã Gia Hội, xã Nậm Búng, xã Nậm Lành, xã Nghĩa Sơn, xã Sơn Lương, xã Sơn Thịnh, xã Tú Lệ)",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Chấn (các địa danh hành chính còn lại)",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Văn Yên",
						Zone = "I",
						Wo = 65,
						V3s50 = 36
					},
					new WindLocationInfo
					{
						Name = "Huyện Yên Bình",
						Zone = "II",
						Wo = 95,
						V3s50 = 44
					}
				}
			}
		};
	}

	internal static bool BNGcs86EBvdU05Legbvv()
	{
		return KTJt9K6Evuyi6UGeLab5 == null;
	}
}
