using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public static class SeismicLocationDatabase
{
	public static readonly List<SeismicProvince> Provinces;

	private static object YS9M2J6Czbs1D5xMvmXG;

	static SeismicLocationDatabase()
	{
		Provinces = new List<SeismicProvince>
		{
			new SeismicProvince
			{
				Name = "Thủ đô Hà Nội",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Quận Ba Đình (P. Cống Vị)",
						AgR = 0.0976
					},
					new SeismicLocation
					{
						Name = "Quận Cầu Giấy (P. Quan Hoa)",
						AgR = 0.1032
					},
					new SeismicLocation
					{
						Name = "Quận Đống Đa (P. Thổ Quan)",
						AgR = 0.0983
					},
					new SeismicLocation
					{
						Name = "Quận Hai Bà Trưng (P. Lê Đại Hành)",
						AgR = 0.0959
					},
					new SeismicLocation
					{
						Name = "Quận Hoàn Kiếm (P. Hàng Trống)",
						AgR = 0.0892
					},
					new SeismicLocation
					{
						Name = "Quận Hoàng Mai (P. Phương Mai)",
						AgR = 0.1001
					},
					new SeismicLocation
					{
						Name = "Quận Long Biên (P. Ngọc Thụy)",
						AgR = 0.0747
					},
					new SeismicLocation
					{
						Name = "Quận Tây Hồ (P. Nhật Tân)",
						AgR = 0.0819
					},
					new SeismicLocation
					{
						Name = "Quận Thanh Xuân (P. Thanh Xuân Bắc)",
						AgR = 0.1097
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Anh (TT. Đông Anh)",
						AgR = 0.0757
					},
					new SeismicLocation
					{
						Name = "Huyện Gia Lâm (TT. Trâu Quỳ)",
						AgR = 0.0769
					},
					new SeismicLocation
					{
						Name = "Huyện Sóc Sơn (TT. Sóc Sơn)",
						AgR = 0.0962
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Trì (TT. Văn Điển)",
						AgR = 0.1047
					},
					new SeismicLocation
					{
						Name = "Huyện Từ Liêm (TT. Cầu Diễn)",
						AgR = 0.1081
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thành phố Hồ Chí Minh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Quận 1 (P. Bến Nghé)",
						AgR = 0.0848
					},
					new SeismicLocation
					{
						Name = "Quận 2 (P. An Phú)",
						AgR = 0.0856
					},
					new SeismicLocation
					{
						Name = "Quận 3 (P. 4)",
						AgR = 0.0843
					},
					new SeismicLocation
					{
						Name = "Quận 4 (P. 12)",
						AgR = 0.0847
					},
					new SeismicLocation
					{
						Name = "Quận 5 (P. 8)",
						AgR = 0.0774
					},
					new SeismicLocation
					{
						Name = "Quận 6 (P. 1)",
						AgR = 0.07
					},
					new SeismicLocation
					{
						Name = "Quận 7 (P. Phú Mỹ)",
						AgR = 0.0846
					},
					new SeismicLocation
					{
						Name = "Quận 8 (P. 11)",
						AgR = 0.0745
					},
					new SeismicLocation
					{
						Name = "Quận 9 (P. Hiệp Phú)",
						AgR = 0.0747
					},
					new SeismicLocation
					{
						Name = "Quận 10 (P. 14)",
						AgR = 0.0777
					},
					new SeismicLocation
					{
						Name = "Quận 11 (P. 10)",
						AgR = 0.0701
					},
					new SeismicLocation
					{
						Name = "Quận 12 (P. Tân Chánh Hiệp)",
						AgR = 0.0813
					},
					new SeismicLocation
					{
						Name = "Quận Bình Thạnh (P. 14)",
						AgR = 0.0853
					},
					new SeismicLocation
					{
						Name = "Quận Gò Vấp (P. 10)",
						AgR = 0.0832
					},
					new SeismicLocation
					{
						Name = "Quận Phú Nhuận (P. 11)",
						AgR = 0.0844
					},
					new SeismicLocation
					{
						Name = "Quận Tân Bình (P.4)",
						AgR = 0.0702
					},
					new SeismicLocation
					{
						Name = "Quận Tân Phú (P.4)",
						AgR = 0.0702
					},
					new SeismicLocation
					{
						Name = "Quận Thủ Đức (P. Bình Thọ)",
						AgR = 0.0727
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Chánh (TT. An Lạc)",
						AgR = 0.0589
					},
					new SeismicLocation
					{
						Name = "Huyện Cần Giờ (TT. Cần Giờ)",
						AgR = 0.0618
					},
					new SeismicLocation
					{
						Name = "Huyện Củ Chi (TT. Củ Chi)",
						AgR = 0.0808
					},
					new SeismicLocation
					{
						Name = "Huyện Hóc Môn (TT. Hóc Môn)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Huyện Nhà Bè (TT. Nhà Bè)",
						AgR = 0.0819
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thành phố Hải Phòng",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Quận Hồng Bàng (P. Hoàng Văn Thụ)",
						AgR = 0.129
					},
					new SeismicLocation
					{
						Name = "Quận Kiến An (P. Trần Thành Ngọ)",
						AgR = 0.1281
					},
					new SeismicLocation
					{
						Name = "Quận Hải An (P. Trần Thành Ngọ)",
						AgR = 0.1291
					},
					new SeismicLocation
					{
						Name = "Quận Lê Chân (P. Cát Dài)",
						AgR = 0.1293
					},
					new SeismicLocation
					{
						Name = "Quận Ngô Quyền (P. Máy Tơ)",
						AgR = 0.1276
					},
					new SeismicLocation
					{
						Name = "Thị xã Đồ Sơn (P. Vạn Sơn)",
						AgR = 0.087
					},
					new SeismicLocation
					{
						Name = "Huyện An Dương (TT. An Dương)",
						AgR = 0.1334
					},
					new SeismicLocation
					{
						Name = "Huyện An Lão (TT. An Lão)",
						AgR = 0.1331
					},
					new SeismicLocation
					{
						Name = "Huyện Bạch Long Vĩ (Bạch Long Vĩ)",
						AgR = 0.0063
					},
					new SeismicLocation
					{
						Name = "Huyện Cát Hải (TT. Cát Bà)",
						AgR = 0.0368
					},
					new SeismicLocation
					{
						Name = "Huyện Hải An (TT. Núi Đôi)",
						AgR = 0.1168
					},
					new SeismicLocation
					{
						Name = "Huyện Kiến Thụy (TT. Núi Đôi)",
						AgR = 0.1168
					},
					new SeismicLocation
					{
						Name = "Huyện Thủy Nguyên (TT. Núi Đèo)",
						AgR = 0.1272
					},
					new SeismicLocation
					{
						Name = "Huyện Tiên Lãng (TT. Tiên Lãng)",
						AgR = 0.1019
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Bảo (TT. Vĩnh Bảo)",
						AgR = 0.0747
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thành phố Đà Nẵng",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Quận Hải Châu (P. Hải Châu)",
						AgR = 0.1006
					},
					new SeismicLocation
					{
						Name = "Quận Liên Chiểu (P. Hoà Khánh)",
						AgR = 0.094
					},
					new SeismicLocation
					{
						Name = "Quận Ngũ Hành Sơn (P. Hoà Hải)",
						AgR = 0.0674
					},
					new SeismicLocation
					{
						Name = "Quận Sơn Trà (P. An Hải Đông)",
						AgR = 0.0918
					},
					new SeismicLocation
					{
						Name = "Quận Thanh Khê (P. Chính Gián)",
						AgR = 0.0967
					},
					new SeismicLocation
					{
						Name = "Huyện Hòa Vang (TT. Hoà Thọ)",
						AgR = 0.073
					},
					new SeismicLocation
					{
						Name = "Huyện Hoàng Sa (Đảo)",
						AgR = 0.0544
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thành phố Cần Thơ",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Quận Bình Thủy",
						AgR = 0.0685
					},
					new SeismicLocation
					{
						Name = "Quận Cái Răng",
						AgR = 0.0515
					},
					new SeismicLocation
					{
						Name = "Quận Ninh Kiều",
						AgR = 0.0662
					},
					new SeismicLocation
					{
						Name = "Quận Ô Môn",
						AgR = 0.0546
					},
					new SeismicLocation
					{
						Name = "Huyện Cờ Đỏ (TT. Cờ Đỏ)",
						AgR = 0.0236
					},
					new SeismicLocation
					{
						Name = "Huyện Phong Điền (TT. Thạch An)",
						AgR = 0.0199
					},
					new SeismicLocation
					{
						Name = "Huyện Thốt Nốt (TT. Thốt Nốt)",
						AgR = 0.0698
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Thanh (TT. Thới Lai)",
						AgR = 0.0331
					}
				}
			},
			new SeismicProvince
			{
				Name = "An Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Long Xuyên (P. Mỹ Bình)",
						AgR = 0.067
					},
					new SeismicLocation
					{
						Name = "Thị xã Châu Đốc (P. Châu Phú A)",
						AgR = 0.0655
					},
					new SeismicLocation
					{
						Name = "Huyện An Phú (TT. An Phú)",
						AgR = 0.0697
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Phú (TT. Cái Dầu)",
						AgR = 0.0607
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. An Châu)",
						AgR = 0.0653
					},
					new SeismicLocation
					{
						Name = "Huyện Chợ Mới (TT. Chợ Mới)",
						AgR = 0.0603
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Tân (TT. Chợ Vàm)",
						AgR = 0.045
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Châu (TT. Tân Châu)",
						AgR = 0.0499
					},
					new SeismicLocation
					{
						Name = "Huyện Thoại Sơn (TT. Núi Sập)",
						AgR = 0.022
					},
					new SeismicLocation
					{
						Name = "Huyện Tri Tôn (TT. Tri Tôn)",
						AgR = 0.0162
					},
					new SeismicLocation
					{
						Name = "Huyện Tịnh Biên (TT. Nhà Bàng)",
						AgR = 0.0312
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bà Rịa - Vũng Tàu",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Vũng Tàu (P. 1)",
						AgR = 0.0612
					},
					new SeismicLocation
					{
						Name = "Thị xã Bà Rịa (P. Phước Hiệp)",
						AgR = 0.033
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Đức (TT. Ngãi Giao)",
						AgR = 0.019
					},
					new SeismicLocation
					{
						Name = "Huyện Côn Đảo (Côn Đảo)",
						AgR = 0.0557
					},
					new SeismicLocation
					{
						Name = "Huyện Đất Đỏ (TT. Đất Đỏ)",
						AgR = 0.0251
					},
					new SeismicLocation
					{
						Name = "Huyện Long Điền (TT. Long Điền)",
						AgR = 0.0295
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Thành (TT. Phú Mỹ)",
						AgR = 0.0442
					},
					new SeismicLocation
					{
						Name = "Huyện Xuyên Mộc (TT. Phước Bửu)",
						AgR = 0.0214
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bạc Liêu",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Bạc Liêu (P.3)",
						AgR = 0.0248
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Hải (TT. Gành Hào)",
						AgR = 0.0273
					},
					new SeismicLocation
					{
						Name = "Huyện Giá Rai (TT. Giá Rai)",
						AgR = 0.0162
					},
					new SeismicLocation
					{
						Name = "Huyện Hồng Dân (TT. Ngan Dừa)",
						AgR = 0.0094
					},
					new SeismicLocation
					{
						Name = "Huyện Phước Long (TT. Phước Long)",
						AgR = 0.0105
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Lợi (TT. Hoà Bình)",
						AgR = 0.0205
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bắc Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Bắc Giang (P. Trần Phú)",
						AgR = 0.1089
					},
					new SeismicLocation
					{
						Name = "Huyện Hiệp Hoà (TT. Thắng)",
						AgR = 0.0941
					},
					new SeismicLocation
					{
						Name = "Huyện Lạng Giang (TT. Vôi)",
						AgR = 0.098
					},
					new SeismicLocation
					{
						Name = "Huyện Lục Nam (TT. Đồi Ngô)",
						AgR = 0.1092
					},
					new SeismicLocation
					{
						Name = "Huyện Lục Ngạn (TT. Chũ)",
						AgR = 0.0636
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Động (TT. An Châu)",
						AgR = 0.0471
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Yên (TT. Cao Thượng)",
						AgR = 0.0719
					},
					new SeismicLocation
					{
						Name = "Huyện Việt Yên (TT. Bích Động)",
						AgR = 0.1122
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Dũng (TT. Neo)",
						AgR = 0.1087
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Thế (TT. Cầu Gồ)",
						AgR = 0.0791
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bắc Kạn",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Bắc Kạn (P. Phùng Chí Kiên)",
						AgR = 0.0596
					},
					new SeismicLocation
					{
						Name = "Huyện Ba Bể (TT. Chợ Rã)",
						AgR = 0.0483
					},
					new SeismicLocation
					{
						Name = "Huyện Bạch Thông (TT. Phủ Thông)",
						AgR = 0.0615
					},
					new SeismicLocation
					{
						Name = "Huyện Chợ Đồn (TT. Bằng Lũng)",
						AgR = 0.0217
					},
					new SeismicLocation
					{
						Name = "Huyện Chợ Mới (TT. Chợ Mới)",
						AgR = 0.0585
					},
					new SeismicLocation
					{
						Name = "Huyện Na Ri (TT. Yên Lạc)",
						AgR = 0.0271
					},
					new SeismicLocation
					{
						Name = "Huyện Ngân Sơn (TT. Ngân Sơn)",
						AgR = 0.0314
					},
					new SeismicLocation
					{
						Name = "Huyện Pắc Nặm (Bộc Bố)",
						AgR = 0.0561
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bắc Ninh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Bắc Ninh (P. Vũ Ninh)",
						AgR = 0.1192
					},
					new SeismicLocation
					{
						Name = "Huyện Gia Bình (TT. Gia Bình)",
						AgR = 0.1297
					},
					new SeismicLocation
					{
						Name = "Huyện Lương Tài (TT. Thứa)",
						AgR = 0.1316
					},
					new SeismicLocation
					{
						Name = "Huyện Quế Võ (TT. Phố Mới)",
						AgR = 0.1226
					},
					new SeismicLocation
					{
						Name = "Huyện Thuận Thành (TT. Hồ)",
						AgR = 0.1108
					},
					new SeismicLocation
					{
						Name = "Huyện Tiên Du (TT. Lim)",
						AgR = 0.1109
					},
					new SeismicLocation
					{
						Name = "Huyện Từ Sơn (TT. Từ Sơn)",
						AgR = 0.0919
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Phong (TT. Chờ)",
						AgR = 0.1039
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bến Tre",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Bến Tre (P.8)",
						AgR = 0.0185
					},
					new SeismicLocation
					{
						Name = "Huyện Ba Tri (TT. Ba Tri)",
						AgR = 0.0275
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Đại (TT. Bình Đại)",
						AgR = 0.0665
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Châu Thành)",
						AgR = 0.0204
					},
					new SeismicLocation
					{
						Name = "Huyện Chợ Lách (TT. Chợ Lách)",
						AgR = 0.0157
					},
					new SeismicLocation
					{
						Name = "Huyện Giồng Chôm (TT. Giồng Trôm)",
						AgR = 0.0237
					},
					new SeismicLocation
					{
						Name = "Huyện Mỏ Cầy (TT. Mỏ Cầy)",
						AgR = 0.0157
					},
					new SeismicLocation
					{
						Name = "Huyện Thạnh Phú (TT. Thạnh Phú)",
						AgR = 0.0209
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bình Dương",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Thủ Dầu Một (P. Hiệp Thành)",
						AgR = 0.0813
					},
					new SeismicLocation
					{
						Name = "Huyện Bến Cát (TT. Mỹ Phước)",
						AgR = 0.0897
					},
					new SeismicLocation
					{
						Name = "Huyện Dầu Tiếng (TT. Dầu Tiếng)",
						AgR = 0.0639
					},
					new SeismicLocation
					{
						Name = "Huyện Dĩ An (TT. Dĩ An)",
						AgR = 0.0663
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Giáo (TT. Phước Vĩnh)",
						AgR = 0.0877
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Uyên (TT. Uyên Hưng)",
						AgR = 0.0433
					},
					new SeismicLocation
					{
						Name = "Huyện Thuận An (TT. Lái Thiêu)",
						AgR = 0.0812
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bình Định",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Quy Nhơn (P. Lê Lợi)",
						AgR = 0.0941
					},
					new SeismicLocation
					{
						Name = "Huyện An Lão (TT. An Lão)",
						AgR = 0.1031
					},
					new SeismicLocation
					{
						Name = "Huyện An Nhơn (TT. Bình Định)",
						AgR = 0.1061
					},
					new SeismicLocation
					{
						Name = "Huyện Hoài Ân (TT. Tăng Bạt Hổ)",
						AgR = 0.1057
					},
					new SeismicLocation
					{
						Name = "Huyện Hoài Nhơn (TT. Bồng Sơn)",
						AgR = 0.1049
					},
					new SeismicLocation
					{
						Name = "Huyện Phù Cát (TT. Ngô Mây)",
						AgR = 0.107
					},
					new SeismicLocation
					{
						Name = "Huyện Phù Mỹ (TT. Phù Mỹ)",
						AgR = 0.1008
					},
					new SeismicLocation
					{
						Name = "Huyện Tây Sơn (TT. Phú Phong)",
						AgR = 0.1097
					},
					new SeismicLocation
					{
						Name = "Huyện Tuy Phước (TT. Tuy Phước)",
						AgR = 0.1067
					},
					new SeismicLocation
					{
						Name = "Huyện Vân Canh (TT. Vân Canh)",
						AgR = 0.1053
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Thạnh (TT. Vĩnh Thạnh)",
						AgR = 0.0985
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bình Phước",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Đồng Xoài (P. Tân Phú)",
						AgR = 0.0678
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Long (TT. An Lộc)",
						AgR = 0.0717
					},
					new SeismicLocation
					{
						Name = "Huyện Bù Đăng (TT. Đức Phong)",
						AgR = 0.0379
					},
					new SeismicLocation
					{
						Name = "Huyện Bù Đốp (TT. Lộc Ninh)",
						AgR = 0.0202
					},
					new SeismicLocation
					{
						Name = "Huyện Chơn Thành (TT. Chơn Thành)",
						AgR = 0.0567
					},
					new SeismicLocation
					{
						Name = "Huyện Đồng Phú (TT. Đồng Phú)",
						AgR = 0.0742
					},
					new SeismicLocation
					{
						Name = "Huyện Lộc Ninh (TT. Lộc Ninh)",
						AgR = 0.0806
					},
					new SeismicLocation
					{
						Name = "Huyện Phước Long (TT. Thác Mơ)",
						AgR = 0.0179
					}
				}
			},
			new SeismicProvince
			{
				Name = "Bình Thuận",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Phan Thiết (P. Đức Thắng)",
						AgR = 0.0246
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Bình (TT. Chợ Lầu)",
						AgR = 0.0222
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Linh (TT. Võ Xu)",
						AgR = 0.0251
					},
					new SeismicLocation
					{
						Name = "Huyện Hàm Tân (TT. La Gi)",
						AgR = 0.0557
					},
					new SeismicLocation
					{
						Name = "Huyện Hàm Thuận Bắc (TT. Ma Lâm)",
						AgR = 0.022
					},
					new SeismicLocation
					{
						Name = "Huyện Hàm Thuận Nam (TT. Thuận Nam)",
						AgR = 0.0302
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Quý (TT. Phú Quý)",
						AgR = 0.054
					},
					new SeismicLocation
					{
						Name = "Huyện Tánh Linh (TT. Lạc Tánh)",
						AgR = 0.0422
					},
					new SeismicLocation
					{
						Name = "Huyện Tuy Phong (TT. Liên Hương)",
						AgR = 0.0373
					}
				}
			},
			new SeismicProvince
			{
				Name = "Cà Mau",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Cà Mau (P.5)",
						AgR = 0.0113
					},
					new SeismicLocation
					{
						Name = "Huyện Cái Nước (TT. Cái Nước)",
						AgR = 0.0154
					},
					new SeismicLocation
					{
						Name = "Huyện Đầm Dơi (TT. Đầm Dơi)",
						AgR = 0.0191
					},
					new SeismicLocation
					{
						Name = "Huyện Năm Căn (TT. Năm Căn)",
						AgR = 0.0256
					},
					new SeismicLocation
					{
						Name = "Huyện Ngọc Hiển (TT. Đầm Dơi)",
						AgR = 0.0133
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Tân (TT. Cái Đôi Vòm)",
						AgR = 0.0131
					},
					new SeismicLocation
					{
						Name = "Huyện Thới Bình (TT. Thới Bình)",
						AgR = 0.0084
					},
					new SeismicLocation
					{
						Name = "Huyện Trần Văn Thời (TT. Trần Văn Thời)",
						AgR = 0.0108
					},
					new SeismicLocation
					{
						Name = "Huyện U Minh (TT. U Minh)",
						AgR = 0.0068
					}
				}
			},
			new SeismicProvince
			{
				Name = "Cao Bằng",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Cao Bằng (P. Hợp Giang)",
						AgR = 0.0814
					},
					new SeismicLocation
					{
						Name = "Huyện Bảo Lâm (TT. Bảo Lâm)",
						AgR = 0.0466
					},
					new SeismicLocation
					{
						Name = "Huyện Bảo Lạc (TT. Bảo Lạc)",
						AgR = 0.0384
					},
					new SeismicLocation
					{
						Name = "Huyện Hà Quảng (TT. Hà Quảng)",
						AgR = 0.0635
					},
					new SeismicLocation
					{
						Name = "Huyện Hạ Lang (TT. Hạ Lang)",
						AgR = 0.0155
					},
					new SeismicLocation
					{
						Name = "Huyện Hòa An (TT. Nước Hai)",
						AgR = 0.0765
					},
					new SeismicLocation
					{
						Name = "Huyện Nguyên Bình (TT. Nguyên Bình)",
						AgR = 0.0315
					},
					new SeismicLocation
					{
						Name = "Huyện Phục Hòa (TT. Tà Lùng)",
						AgR = 0.037
					},
					new SeismicLocation
					{
						Name = "Huyện Quảng Uyên (TT. Quảng Uyên)",
						AgR = 0.0388
					},
					new SeismicLocation
					{
						Name = "Huyện Thạch An (TT. Đông Khê)",
						AgR = 0.0785
					},
					new SeismicLocation
					{
						Name = "Huyện Thông Nông (TT. Thông Nông)",
						AgR = 0.0473
					},
					new SeismicLocation
					{
						Name = "Huyện Trà Lĩnh (TT. Hùng Quốc)",
						AgR = 0.0362
					},
					new SeismicLocation
					{
						Name = "Huyện Trùng Khánh (TT. Trùng Khánh)",
						AgR = 0.0181
					}
				}
			},
			new SeismicProvince
			{
				Name = "Đăk Lăk",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Buôn Ma Thuột (P. Tự An)",
						AgR = 0.0127
					},
					new SeismicLocation
					{
						Name = "Huyện Buôn Đôn (TT. Buôn Đôn)",
						AgR = 0.0084
					},
					new SeismicLocation
					{
						Name = "Huyện C M'gar (TT. Quảng Phú)",
						AgR = 0.0101
					},
					new SeismicLocation
					{
						Name = "Huyện Ea H'leo (TT. Ea Drăng)",
						AgR = 0.0146
					},
					new SeismicLocation
					{
						Name = "Huyện Ea Kar (TT. Ea Kar)",
						AgR = 0.0189
					},
					new SeismicLocation
					{
						Name = "Huyện Ea Súp (TT. Ea Sút)",
						AgR = 0.0075
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Ana (TT. Buôn Trấp)",
						AgR = 0.0215
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Bông (TT. Krông Kmar)",
						AgR = 0.0455
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Búk (TT. Buôn Hồ)",
						AgR = 0.0114
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Năng (TT. Krông Năng)",
						AgR = 0.0129
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Pắk (TT. Phước An)",
						AgR = 0.0188
					},
					new SeismicLocation
					{
						Name = "Huyện Lăk (TT. Liên Sơn)",
						AgR = 0.045
					},
					new SeismicLocation
					{
						Name = "Huyện M'Đrắk (TT. M'Đrắk)",
						AgR = 0.0567
					}
				}
			},
			new SeismicProvince
			{
				Name = "Đăk Nông",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Huyện C Jút (TT. Ea T'Ling)",
						AgR = 0.0123
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Mil (TT. Đăk Mil)",
						AgR = 0.011
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Nông (TT. Gia Nghĩa)",
						AgR = 0.0584
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk RLấp (TT. Kiến Đức)",
						AgR = 0.0339
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Song (TT. Đăk Song)",
						AgR = 0.0164
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Nô (TT. Đắk Mân)",
						AgR = 0.0172
					}
				}
			},
			new SeismicProvince
			{
				Name = "Điện Biên",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Điện Biên Phủ (P. Him Lam)",
						AgR = 0.1281
					},
					new SeismicLocation
					{
						Name = "Thị xã Lai Châu (P. Na Lay)",
						AgR = 0.1486
					},
					new SeismicLocation
					{
						Name = "Huyện Điện Biên (TT. Mường Thanh)",
						AgR = 0.1281
					},
					new SeismicLocation
					{
						Name = "Huyện Điện Biên Đông (TT. Điện Biên Đông)",
						AgR = 0.1183
					},
					new SeismicLocation
					{
						Name = "Huyện Mường Lay (TT. Mường Lay)",
						AgR = 0.1516
					},
					new SeismicLocation
					{
						Name = "Huyện Mường Nhé (TT. Điện Biên Đông)",
						AgR = 0.1141
					},
					new SeismicLocation
					{
						Name = "Huyện Tủa Chùa (TT. Tủa Chùa)",
						AgR = 0.1404
					},
					new SeismicLocation
					{
						Name = "Huyện Tuần Giáo (TT. Tuần Giáo)",
						AgR = 0.1124
					}
				}
			},
			new SeismicProvince
			{
				Name = "Đồng Nai",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Biên Hoà (P. Thanh Bình)",
						AgR = 0.0454
					},
					new SeismicLocation
					{
						Name = "Thị xã Long Khánh (TT. Xuân Lộc)",
						AgR = 0.0301
					},
					new SeismicLocation
					{
						Name = "Huyện Cẩm Mỹ (TT. Trảng Bom)",
						AgR = 0.0207
					},
					new SeismicLocation
					{
						Name = "Huyện Định Quán (TT. Định Quán)",
						AgR = 0.0441
					},
					new SeismicLocation
					{
						Name = "Huyện Long Thành (TT. Long Thành)",
						AgR = 0.0374
					},
					new SeismicLocation
					{
						Name = "Huyện Nhơn Trạch (TT. Nhơn Trạch)",
						AgR = 0.0472
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Phú (TT. Tân Phú)",
						AgR = 0.0236
					},
					new SeismicLocation
					{
						Name = "Huyện Thống Nhất (TT. Định Quán)",
						AgR = 0.0383
					},
					new SeismicLocation
					{
						Name = "Huyện Trảng Bom (TT. Trảng Bom)",
						AgR = 0.0217
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Cửu (TT. Vĩnh An)",
						AgR = 0.0284
					},
					new SeismicLocation
					{
						Name = "Huyện Xuân Lộc (TT. Gia Ray)",
						AgR = 0.0509
					}
				}
			},
			new SeismicProvince
			{
				Name = "Đồng Tháp",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Cao Lãnh (TT. Mỹ Thọ)",
						AgR = 0.0366
					},
					new SeismicLocation
					{
						Name = "Thị xã Sa Đéc (P. 1)",
						AgR = 0.04
					},
					new SeismicLocation
					{
						Name = "Huyện Cao Lãnh (TT. Mỹ Thọ)",
						AgR = 0.0291
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Cái Tàu Hạ)",
						AgR = 0.0298
					},
					new SeismicLocation
					{
						Name = "Huyện Hồng Ngự (TT. Hồng Ngự)",
						AgR = 0.0321
					},
					new SeismicLocation
					{
						Name = "Huyện Lai Vung (TT. Lai Vung)",
						AgR = 0.0607
					},
					new SeismicLocation
					{
						Name = "Huyện Lấp Vò (TT. Lấp Vò)",
						AgR = 0.0734
					},
					new SeismicLocation
					{
						Name = "Huyện Tam Nông (TT. Tràm Chim)",
						AgR = 0.0225
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Hồng (TT. Sa Rài)",
						AgR = 0.0182
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Bình (TT. Thanh Bình)",
						AgR = 0.0436
					},
					new SeismicLocation
					{
						Name = "Huyện Tháp Mười (TT. Mỹ An)",
						AgR = 0.0155
					}
				}
			},
			new SeismicProvince
			{
				Name = "Gia Lai",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Plei Ku (P. Diên Hồng)",
						AgR = 0.0511
					},
					new SeismicLocation
					{
						Name = "Thị xã An Khê (TT. An Khê)",
						AgR = 0.0773
					},
					new SeismicLocation
					{
						Name = "Huyện Ayun Pa (TT. Ayun Pa)",
						AgR = 0.0508
					},
					new SeismicLocation
					{
						Name = "Huyện Chư Păh (TT. Phú Hoà)",
						AgR = 0.0594
					},
					new SeismicLocation
					{
						Name = "Huyện Chư Prông (TT. Chư Prông)",
						AgR = 0.021
					},
					new SeismicLocation
					{
						Name = "Huyện Chư Sê (TT. Chư sê)",
						AgR = 0.0345
					},
					new SeismicLocation
					{
						Name = "Huyện Đăk Đoa (TT. Đak Đoa)",
						AgR = 0.0577
					},
					new SeismicLocation
					{
						Name = "Huyện Đăk Pơ (Đak Pơ)",
						AgR = 0.0731
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Cơ (TT. Ch Ty)",
						AgR = 0.0202
					},
					new SeismicLocation
					{
						Name = "Huyện la Grai (TT. la Kha)",
						AgR = 0.0275
					},
					new SeismicLocation
					{
						Name = "Huyện la Pa (Kim Tân)",
						AgR = 0.0622
					},
					new SeismicLocation
					{
						Name = "Huyện K'Bang (TT. Kbang)",
						AgR = 0.0697
					},
					new SeismicLocation
					{
						Name = "Huyện Kông Chro (TT. Kông Chro)",
						AgR = 0.0717
					},
					new SeismicLocation
					{
						Name = "Huyện Krông Pa (TT. Phú Túc)",
						AgR = 0.0604
					},
					new SeismicLocation
					{
						Name = "Huyện Mang Yang (TT. Kon Dơng)",
						AgR = 0.0405
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hà Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hà Giang (P. Trần Phú)",
						AgR = 0.0682
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Mê (TT. Bắc Mê)",
						AgR = 0.0356
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Quang (TT. Việt Quang)",
						AgR = 0.032
					},
					new SeismicLocation
					{
						Name = "Huyện Đồng Văn (TT. Đồng Văn)",
						AgR = 0.0221
					},
					new SeismicLocation
					{
						Name = "Huyện Hoàng Su Phì (TT. Vinh Quang)",
						AgR = 0.0176
					},
					new SeismicLocation
					{
						Name = "Huyện Mèo Vạc (TT. Mèo Vạc)",
						AgR = 0.0369
					},
					new SeismicLocation
					{
						Name = "Huyện Quang Bình (Yên Bình)",
						AgR = 0.052
					},
					new SeismicLocation
					{
						Name = "Huyện Quản Bạ (TT. Tam Sơn)",
						AgR = 0.0386
					},
					new SeismicLocation
					{
						Name = "Huyện Vị Xuyên (TT. Vị Xuyên)",
						AgR = 0.0385
					},
					new SeismicLocation
					{
						Name = "Huyện Xín Mần (TT. Cốc Pài)",
						AgR = 0.0216
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Minh (TT. Yên Minh)",
						AgR = 0.0568
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hà Nam",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Phủ Lý (P. Quang Trung)",
						AgR = 0.1189
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Lục (TT. Bình Mỹ)",
						AgR = 0.1143
					},
					new SeismicLocation
					{
						Name = "Huyện Duy Tiên (TT. Hòa Mạc)",
						AgR = 0.1118
					},
					new SeismicLocation
					{
						Name = "Huyện Kim Bảng (TT. Quế)",
						AgR = 0.1134
					},
					new SeismicLocation
					{
						Name = "Huyện Lý Nhân (TT. Vĩnh Trụ)",
						AgR = 0.1131
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Liêm (TT. Thanh Liêm)",
						AgR = 0.1149
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hà Tây",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hà Đông (P. Nguyễn Trãi)",
						AgR = 0.1131
					},
					new SeismicLocation
					{
						Name = "Thị xã Sơn Tây (P. Quang Trung)",
						AgR = 0.1145
					},
					new SeismicLocation
					{
						Name = "Huyện Ba Vì (TT. Ba Vì)",
						AgR = 0.1167
					},
					new SeismicLocation
					{
						Name = "Huyện Chương Mỹ (TT. Chúc Sơn)",
						AgR = 0.1141
					},
					new SeismicLocation
					{
						Name = "Huyện Đan Phượng (TT. Phùng)",
						AgR = 0.1155
					},
					new SeismicLocation
					{
						Name = "Huyện Hoài Đức (TT. Trôi)",
						AgR = 0.1123
					},
					new SeismicLocation
					{
						Name = "Huyện Mỹ Đức (TT. Tế Tiêu)",
						AgR = 0.0912
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Xuyên (TT. Phú Xuyên)",
						AgR = 0.1146
					},
					new SeismicLocation
					{
						Name = "Huyện Phúc Thọ (TT. Phúc Thọ)",
						AgR = 0.1141
					},
					new SeismicLocation
					{
						Name = "Huyện Quốc Oai (TT. Quốc Oai)",
						AgR = 0.1161
					},
					new SeismicLocation
					{
						Name = "Huyện Thạch Thất (TT. Liên Quan)",
						AgR = 0.114
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Oai (TT. Kim Bài)",
						AgR = 0.1128
					},
					new SeismicLocation
					{
						Name = "Huyện Thường Tín (TT. Thường Tín)",
						AgR = 0.1104
					},
					new SeismicLocation
					{
						Name = "Huyện Ứng Hòa (TT. Vân Đình)",
						AgR = 0.1117
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hà Tĩnh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hà Tĩnh (P. Bắc Hà)",
						AgR = 0.1168
					},
					new SeismicLocation
					{
						Name = "Thị xã Hồng Lĩnh (P. Nam Hồng)",
						AgR = 0.111
					},
					new SeismicLocation
					{
						Name = "Huyện Can Lộc (TT. Nghèn)",
						AgR = 0.1172
					},
					new SeismicLocation
					{
						Name = "Huyện Cẩm Xuyên (TT. Cẩm Xuyên)",
						AgR = 0.1133
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Thọ (TT. Đức Thọ)",
						AgR = 0.1141
					},
					new SeismicLocation
					{
						Name = "Huyện Hương Khê (TT. Hương Khê)",
						AgR = 0.0498
					},
					new SeismicLocation
					{
						Name = "Huyện Hương Sơn (TT. Phố Châu)",
						AgR = 0.0873
					},
					new SeismicLocation
					{
						Name = "Huyện Kỳ Anh (TT. Kỳ Anh)",
						AgR = 0.1013
					},
					new SeismicLocation
					{
						Name = "Huyện Nghi Xuân (TT. Nghi Xuân)",
						AgR = 0.1083
					},
					new SeismicLocation
					{
						Name = "Huyện Thạch Hà (TT. Cày)",
						AgR = 0.1163
					},
					new SeismicLocation
					{
						Name = "Huyện Vũ Quang (TT. Vũ Quang)",
						AgR = 0.0597
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hải Dương",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Hải Dương (P. Nguyễn Trãi)",
						AgR = 0.1303
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Giang (TT. Kẻ Sặt)",
						AgR = 0.0752
					},
					new SeismicLocation
					{
						Name = "Huyện Cẩm Giàng (TT. Lai Cách)",
						AgR = 0.1223
					},
					new SeismicLocation
					{
						Name = "Huyện Chí Linh (TT. Sao Đỏ)",
						AgR = 0.1189
					},
					new SeismicLocation
					{
						Name = "Huyện Gia Lộc (TT. Gia Lộc)",
						AgR = 0.1001
					},
					new SeismicLocation
					{
						Name = "Huyện Kim Thành (TT. Phú Thái)",
						AgR = 0.1265
					},
					new SeismicLocation
					{
						Name = "Huyện Kinh Môn (TT. An Lu)",
						AgR = 0.1212
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Sách (TT. Nam Sách)",
						AgR = 0.1335
					},
					new SeismicLocation
					{
						Name = "Huyện Ninh Giang (TT. Ninh Giang)",
						AgR = 0.0701
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Hà (TT. Thanh Hà)",
						AgR = 0.136
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Miện (TT. Thanh Miện)",
						AgR = 0.0636
					},
					new SeismicLocation
					{
						Name = "Huyện Tứ Kỳ (TT. Tứ Kỳ)",
						AgR = 0.1136
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hậu Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Vị Thanh (P.5)",
						AgR = 0.012
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Ngã Sáu)",
						AgR = 0.0456
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành A (TT. Tân Thuận)",
						AgR = 0.0247
					},
					new SeismicLocation
					{
						Name = "Huyện Long Mỹ (TT. Long Mỹ)",
						AgR = 0.0118
					},
					new SeismicLocation
					{
						Name = "Huyện Phụng Hiệp (TT. Phụng Hiệp)",
						AgR = 0.0308
					},
					new SeismicLocation
					{
						Name = "Huyện Vị Thủy (TT. Nàng Màu)",
						AgR = 0.0126
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hoà Bình",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hoà Bình (P. Phương Lâm)",
						AgR = 0.0885
					},
					new SeismicLocation
					{
						Name = "Huyện Cao Phong (TT. Cao Phong)",
						AgR = 0.0671
					},
					new SeismicLocation
					{
						Name = "Huyện Đà Bắc (TT. Đà Bắc)",
						AgR = 0.0905
					},
					new SeismicLocation
					{
						Name = "Huyện Kim Bôi (TT. Bo)",
						AgR = 0.0406
					},
					new SeismicLocation
					{
						Name = "Huyện Kỳ Sơn (TT. Kỳ Sơn)",
						AgR = 0.0917
					},
					new SeismicLocation
					{
						Name = "Huyện Lạc Sơn (TT. Vụ Bản)",
						AgR = 0.1177
					},
					new SeismicLocation
					{
						Name = "Huyện Lạc Thủy (TT. Chi Nê)",
						AgR = 0.0642
					},
					new SeismicLocation
					{
						Name = "Huyện Lương Sơn (TT. Lương Sơn)",
						AgR = 0.0698
					},
					new SeismicLocation
					{
						Name = "Huyện Mai Châu (TT. Mai Châu)",
						AgR = 0.1269
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Lạc (TT. Mường Khến)",
						AgR = 0.0848
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Thủy (TT. Hàng Trạm)",
						AgR = 0.0964
					}
				}
			},
			new SeismicProvince
			{
				Name = "Hưng Yên",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hưng Yên (P. Minh Khai)",
						AgR = 0.1127
					},
					new SeismicLocation
					{
						Name = "Huyện Ân Thi (TT. Ân Thi)",
						AgR = 0.0811
					},
					new SeismicLocation
					{
						Name = "Huyện Khoái Châu (TT. Khoái Châu)",
						AgR = 0.1046
					},
					new SeismicLocation
					{
						Name = "Huyện Kim Động (TT. Lương Hội)",
						AgR = 0.1081
					},
					new SeismicLocation
					{
						Name = "Huyện Mỹ Hào (TT. Bền Yên Nhân)",
						AgR = 0.0725
					},
					new SeismicLocation
					{
						Name = "Huyện Phù Cừ (TT. Trần Cao)",
						AgR = 0.0795
					},
					new SeismicLocation
					{
						Name = "Huyện Tiên Lữ (TT. Vương)",
						AgR = 0.1047
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Giang (TT. Văn Giang)",
						AgR = 0.0885
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Lâm (TT. Như Quỳnh)",
						AgR = 0.0748
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Mỹ (TT. Yên Mỹ)",
						AgR = 0.0808
					}
				}
			},
			new SeismicProvince
			{
				Name = "Khánh Hoà",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Nha Trang (P. Tân Lập)",
						AgR = 0.0332
					},
					new SeismicLocation
					{
						Name = "Thị xã Cam Ranh (P. Ba Ngoi)",
						AgR = 0.0215
					},
					new SeismicLocation
					{
						Name = "Huyện Diên Khánh (TT. Diên Khánh)",
						AgR = 0.0299
					},
					new SeismicLocation
					{
						Name = "Huyện Khánh Sơn (TT. Tô Hạp)",
						AgR = 0.045
					},
					new SeismicLocation
					{
						Name = "Huyện Khánh Vĩnh (TT. Khánh Vĩnh)",
						AgR = 0.0201
					},
					new SeismicLocation
					{
						Name = "Huyện Ninh Hòa (TT. Ninh Hoà)",
						AgR = 0.0343
					},
					new SeismicLocation
					{
						Name = "Huyện Trường Sa (Đảo)",
						AgR = 0.0169
					},
					new SeismicLocation
					{
						Name = "Huyện Vạn Ninh (TT. Vạn Giã)",
						AgR = 0.0197
					}
				}
			},
			new SeismicProvince
			{
				Name = "Kiên Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Hà Tiên (P. Đông Hồ)",
						AgR = 0.0057
					},
					new SeismicLocation
					{
						Name = "Thị xã Rạch Giá (P. Vĩnh Thanh Vân)",
						AgR = 0.0094
					},
					new SeismicLocation
					{
						Name = "Huyện An Biên (TT. Thứ Ba)",
						AgR = 0.0074
					},
					new SeismicLocation
					{
						Name = "Huyện An Minh (TT. Thứ Mời Một)",
						AgR = 0.0059
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Minh Lương)",
						AgR = 0.0092
					},
					new SeismicLocation
					{
						Name = "Huyện Giồng Riềng (TT. Giồng Riềng)",
						AgR = 0.0117
					},
					new SeismicLocation
					{
						Name = "Huyện Gò Quao (TT. Gò Quao)",
						AgR = 0.0087
					},
					new SeismicLocation
					{
						Name = "Huyện Hòn Đất (TT. Hòn Đất)",
						AgR = 0.0094
					},
					new SeismicLocation
					{
						Name = "Huyện Kiên Hải (Đảo)",
						AgR = 0.004
					},
					new SeismicLocation
					{
						Name = "Huyện Kiên Lương (TT. Kiên Lương)",
						AgR = 0.0069
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Quốc (TT. Dơng Đông)",
						AgR = 0.004
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Hiệp (TT. Tân Hiệp)",
						AgR = 0.0179
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Thuận (TT. Vĩnh Thuận)",
						AgR = 0.0082
					}
				}
			},
			new SeismicProvince
			{
				Name = "Kon Tum",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Kon Tum (P. Thắng Lợi)",
						AgR = 0.0758
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Glei (TT. Đắk Glei)",
						AgR = 0.0717
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Hà (TT. Đắk Hà)",
						AgR = 0.0505
					},
					new SeismicLocation
					{
						Name = "Huyện Đắk Tô (TT. Đắk Tô)",
						AgR = 0.055
					},
					new SeismicLocation
					{
						Name = "Huyện Kon Plong (Kon Leng)",
						AgR = 0.0762
					},
					new SeismicLocation
					{
						Name = "Huyện Kon Rẫy (TT. Tân Lập)",
						AgR = 0.0796
					},
					new SeismicLocation
					{
						Name = "Huyện Ngọc Hồi (TT. Plei Kần)",
						AgR = 0.0738
					},
					new SeismicLocation
					{
						Name = "Huyện Sa Thầy (TT. Sa Thầy)",
						AgR = 0.0542
					}
				}
			},
			new SeismicProvince
			{
				Name = "Lai Châu",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Lai Châu",
						AgR = 0.07
					},
					new SeismicLocation
					{
						Name = "Huyện Mường Tè (TT. Mường Tè)",
						AgR = 0.1195
					},
					new SeismicLocation
					{
						Name = "Huyện Phong Thổ (TT. Phong Thổ)",
						AgR = 0.0701
					},
					new SeismicLocation
					{
						Name = "Huyện Sìn Hồ (TT. Sìn Hồ)",
						AgR = 0.1297
					},
					new SeismicLocation
					{
						Name = "Huyện Tam Đường (TT. Tam Đường)",
						AgR = 0.0701
					},
					new SeismicLocation
					{
						Name = "Huyện Than Uyên (TT. Than Uyên)",
						AgR = 0.1152
					}
				}
			},
			new SeismicProvince
			{
				Name = "Lạng Sơn",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Lạng Sơn (P. Vĩnh Trại)",
						AgR = 0.0805
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Sơn (TT. Bắc Sơn)",
						AgR = 0.0176
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Gia (TT. Bình Gia)",
						AgR = 0.0205
					},
					new SeismicLocation
					{
						Name = "Huyện Cao Lộc (TT. Cao Lộc)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Huyện Chi Lăng (TT. Đồng Mỏ)",
						AgR = 0.0213
					},
					new SeismicLocation
					{
						Name = "Huyện Đình Lập (TT. Đình Lập)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Huyện Hữu Lũng (TT. Hữu Lũng)",
						AgR = 0.082
					},
					new SeismicLocation
					{
						Name = "Huyện Lộc Bình (TT. Lộc Bình)",
						AgR = 0.0806
					},
					new SeismicLocation
					{
						Name = "Huyện Tràng Định (TT. Thất Khê)",
						AgR = 0.0801
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Lãng (TT. Na Sầm)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Quan (TT. Văn Quan)",
						AgR = 0.0301
					}
				}
			},
			new SeismicProvince
			{
				Name = "Lào Cai",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Lào Cai (P. Cốc Lừu)",
						AgR = 0.1116
					},
					new SeismicLocation
					{
						Name = "Thị xã Cam Đường (P. Pom Hán)",
						AgR = 0.0972
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Hà (TT. Bắc Hà)",
						AgR = 0.0593
					},
					new SeismicLocation
					{
						Name = "Huyện Bảo Thắng (TT. Phố Lu)",
						AgR = 0.1094
					},
					new SeismicLocation
					{
						Name = "Huyện Bảo Yên (TT. Phố Ràng)",
						AgR = 0.1132
					},
					new SeismicLocation
					{
						Name = "Huyện Bát Xát (TT. Bát Sát)",
						AgR = 0.1042
					},
					new SeismicLocation
					{
						Name = "Huyện Mường Khương (TT. Mường Khương)",
						AgR = 0.0384
					},
					new SeismicLocation
					{
						Name = "Huyện Sa Pa (TT. Sa Pa)",
						AgR = 0.0427
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Bản (TT. Khánh Yên)",
						AgR = 0.0567
					},
					new SeismicLocation
					{
						Name = "Huyện Si Ma Cai (Si Ma Cai)",
						AgR = 0.0291
					}
				}
			},
			new SeismicProvince
			{
				Name = "Lâm Đồng",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Đà Lạt (P.3)",
						AgR = 0.0219
					},
					new SeismicLocation
					{
						Name = "Thị xã Bảo Lộc (P. B'Lao)",
						AgR = 0.0154
					},
					new SeismicLocation
					{
						Name = "Huyện Bảo Lâm (TT. Lộc Thắng)",
						AgR = 0.0174
					},
					new SeismicLocation
					{
						Name = "Huyện Cát Tiên (TT. Đồng Nai)",
						AgR = 0.0455
					},
					new SeismicLocation
					{
						Name = "Huyện Di Linh (TT. Di Linh)",
						AgR = 0.0245
					},
					new SeismicLocation
					{
						Name = "Huyện Đa Huoai (TT. Ma Đa Gui)",
						AgR = 0.0154
					},
					new SeismicLocation
					{
						Name = "Huyện Đa Tẻh (TT. Đạ Tẻh)",
						AgR = 0.0228
					},
					new SeismicLocation
					{
						Name = "Huyện Đơn Dương (TT. Thạnh Mỹ)",
						AgR = 0.0457
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Trọng (TT. Liên Nghĩa)",
						AgR = 0.0356
					},
					new SeismicLocation
					{
						Name = "Huyện Lâm Hà (TT. Đinh Văn)",
						AgR = 0.0215
					},
					new SeismicLocation
					{
						Name = "Huyện Lạc Dương (TT. Lạc Dương)",
						AgR = 0.0187
					}
				}
			},
			new SeismicProvince
			{
				Name = "Long An",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Tân An (P.1)",
						AgR = 0.0516
					},
					new SeismicLocation
					{
						Name = "Huyện Bến Lức (TT. Bến Lức)",
						AgR = 0.0647
					},
					new SeismicLocation
					{
						Name = "Huyện Cần Giuộc (TT. Cần Giuộc)",
						AgR = 0.0622
					},
					new SeismicLocation
					{
						Name = "Huyện Cần Đước (TT. Cần Đước)",
						AgR = 0.065
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Tầm Vu)",
						AgR = 0.0485
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Hoà (TT. Hậu Nghĩa)",
						AgR = 0.054
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Huệ (TT. Đông Thành)",
						AgR = 0.0654
					},
					new SeismicLocation
					{
						Name = "Huyện Mộc hóa (TT. Mộc hóa)",
						AgR = 0.0158
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Hưng (TT. Tân Hưng)",
						AgR = 0.013
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Thạnh (TT. Tân Thạnh)",
						AgR = 0.0156
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Trụ (TT. Tân Trụ)",
						AgR = 0.064
					},
					new SeismicLocation
					{
						Name = "Huyện Thạnh Hóa (TT. Thạnh Hóa)",
						AgR = 0.0246
					},
					new SeismicLocation
					{
						Name = "Huyện Thủ Thừa (TT. Thủ Thừa)",
						AgR = 0.0603
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Hưng (TT. Vĩnh Hưng)",
						AgR = 0.0137
					}
				}
			},
			new SeismicProvince
			{
				Name = "Nam Định",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Nam Định (P. Ngô Quyền)",
						AgR = 0.118
					},
					new SeismicLocation
					{
						Name = "Huyện Giao Thủy (TT. Ngô Đồng)",
						AgR = 0.1145
					},
					new SeismicLocation
					{
						Name = "Huyện Hải Hậu (TT. Yên Định)",
						AgR = 0.1139
					},
					new SeismicLocation
					{
						Name = "Huyện Mỹ Lộc (TT. Mỹ Lộc)",
						AgR = 0.1167
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Trực (TT. Nam Trực)",
						AgR = 0.1142
					},
					new SeismicLocation
					{
						Name = "Huyện Nghĩa Hưng (TT. Liễu Đề)",
						AgR = 0.1157
					},
					new SeismicLocation
					{
						Name = "Huyện Trực Ninh (TT. Cổ Lễ)",
						AgR = 0.1155
					},
					new SeismicLocation
					{
						Name = "Huyện Vụ Bản (TT. Gôi)",
						AgR = 0.1163
					},
					new SeismicLocation
					{
						Name = "Huyện Xuân Trường (TT. Xuân Ngọc)",
						AgR = 0.1176
					},
					new SeismicLocation
					{
						Name = "Huyện Ý Yên (TT. Lâm)",
						AgR = 0.1123
					}
				}
			},
			new SeismicProvince
			{
				Name = "Nghệ An",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Vinh (P. Lê Mao)",
						AgR = 0.1041
					},
					new SeismicLocation
					{
						Name = "Thị xã Cửa Lò (P. Nghi Thủy)",
						AgR = 0.1071
					},
					new SeismicLocation
					{
						Name = "Huyện Anh Sơn (TT. Anh Sơn)",
						AgR = 0.1073
					},
					new SeismicLocation
					{
						Name = "Huyện Con Cuông (TT. Con Cuông)",
						AgR = 0.1102
					},
					new SeismicLocation
					{
						Name = "Huyện Diễn Châu (TT. Diễn Châu)",
						AgR = 0.0788
					},
					new SeismicLocation
					{
						Name = "Huyện Đô Lương (TT. Đô Lương)",
						AgR = 0.1092
					},
					new SeismicLocation
					{
						Name = "Huyện Hưng Nguyên (TT. Hưng Nguyên)",
						AgR = 0.1037
					},
					new SeismicLocation
					{
						Name = "Huyện Kỳ Sơn (TT. Mường Xén)",
						AgR = 0.0888
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Đàn (TT. Nam Đàn)",
						AgR = 0.1082
					},
					new SeismicLocation
					{
						Name = "Huyện Nghi Lộc (TT. Quán Hành)",
						AgR = 0.1086
					},
					new SeismicLocation
					{
						Name = "Huyện Nghĩa Đàn (TT. Thái Hòa)",
						AgR = 0.0427
					},
					new SeismicLocation
					{
						Name = "Huyện Quế Phong (TT. Kim Sơn)",
						AgR = 0.0277
					},
					new SeismicLocation
					{
						Name = "Huyện Quỳ Châu (TT. Quỳ Châu)",
						AgR = 0.035
					},
					new SeismicLocation
					{
						Name = "Huyện Quỳ Hợp (TT. Quỳ Hợp)",
						AgR = 0.0374
					},
					new SeismicLocation
					{
						Name = "Huyện Quỳnh Lưu (TT. Cầu Giát)",
						AgR = 0.039
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Kỳ (TT. Tân Kỳ)",
						AgR = 0.0886
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Chương (TT. Thanh Chương)",
						AgR = 0.1071
					},
					new SeismicLocation
					{
						Name = "Huyện Tương Dương (TT. Hoà Bình)",
						AgR = 0.0954
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Thành (TT. Yên Minh)",
						AgR = 0.0924
					}
				}
			},
			new SeismicProvince
			{
				Name = "Ninh Bình",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Ninh Bình (P. Thanh Bình)",
						AgR = 0.0984
					},
					new SeismicLocation
					{
						Name = "Thị xã Tam Điệp (P. Bắc Sơn)",
						AgR = 0.092
					},
					new SeismicLocation
					{
						Name = "Huyện Gia Viễn (TT. Me)",
						AgR = 0.0724
					},
					new SeismicLocation
					{
						Name = "Huyện Hoa Lư (TT. Hoa Lư)",
						AgR = 0.0983
					},
					new SeismicLocation
					{
						Name = "Huyện Kim Sơn (TT. Phát Diệm)",
						AgR = 0.1053
					},
					new SeismicLocation
					{
						Name = "Huyện Nho Quan (TT. Nho Quan)",
						AgR = 0.0825
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Khánh (TT. Yên Ninh)",
						AgR = 0.1067
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Mô (TT. Yên Thịnh)",
						AgR = 0.0923
					}
				}
			},
			new SeismicProvince
			{
				Name = "Ninh Thuận",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Phan Rang - Tháp Chàm (P. Mỹ Hương)",
						AgR = 0.0231
					},
					new SeismicLocation
					{
						Name = "Huyện Bác Ái (TT. Bác Ái)",
						AgR = 0.0325
					},
					new SeismicLocation
					{
						Name = "Huyện Ninh Hải (TT. Khánh Hải)",
						AgR = 0.0245
					},
					new SeismicLocation
					{
						Name = "Huyện Ninh Phước (TT. Phước Dân)",
						AgR = 0.0222
					},
					new SeismicLocation
					{
						Name = "Huyện Ninh Sơn (TT. Tân Sơn)",
						AgR = 0.0369
					}
				}
			},
			new SeismicProvince
			{
				Name = "Phú Thọ",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Việt Trì (P. Thọ Sơn)",
						AgR = 0.1128
					},
					new SeismicLocation
					{
						Name = "Thị xã Phú Thọ (P. Âu Cơ)",
						AgR = 0.116
					},
					new SeismicLocation
					{
						Name = "Huyện Đoan Hùng (TT. Đoan Hùng)",
						AgR = 0.1089
					},
					new SeismicLocation
					{
						Name = "Huyện Hạ Hoà (TT. Hạ Hoà)",
						AgR = 0.1111
					},
					new SeismicLocation
					{
						Name = "Huyện Lâm Thao (TT. Lâm Thao)",
						AgR = 0.1098
					},
					new SeismicLocation
					{
						Name = "Huyện Phù Ninh (TT. Phong Châu)",
						AgR = 0.1132
					},
					new SeismicLocation
					{
						Name = "Huyện Sông Thao (TT. Sông Thao)",
						AgR = 0.1088
					},
					new SeismicLocation
					{
						Name = "Huyện Tam Nông (TT.Hưng hóa)",
						AgR = 0.1097
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Ba (TT. Thanh Ba)",
						AgR = 0.1136
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Sơn (TT. Thanh Sơn)",
						AgR = 0.0689
					},
					new SeismicLocation
					{
						Name = "Huyện Thanh Thủy (TT. Thanh Thủy)",
						AgR = 0.0997
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Lập (TT. Yên Lập)",
						AgR = 0.0617
					}
				}
			},
			new SeismicProvince
			{
				Name = "Phú Yên",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Tuy Hoà (P. 1)",
						AgR = 0.069
					},
					new SeismicLocation
					{
						Name = "Huyện Đồng Xuân (TT. La Hai)",
						AgR = 0.1095
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Hòa (Hoà Mỹ Đông)",
						AgR = 0.0523
					},
					new SeismicLocation
					{
						Name = "Huyện Sông Cầu (TT. Sông Cầu)",
						AgR = 0.1033
					},
					new SeismicLocation
					{
						Name = "Huyện Sông Hinh (TT. Hai Riêng)",
						AgR = 0.0511
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Hoà (TT. Củng Sơn)",
						AgR = 0.0719
					},
					new SeismicLocation
					{
						Name = "Huyện Tuy An (TT. Chí Thạnh)",
						AgR = 0.1061
					},
					new SeismicLocation
					{
						Name = "Huyện Tuy Hoà (TT. Phú Lâm)",
						AgR = 0.0656
					}
				}
			},
			new SeismicProvince
			{
				Name = "Quảng Bình",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Đồng Hới (P. Hải Đình)",
						AgR = 0.095
					},
					new SeismicLocation
					{
						Name = "Huyện Bố Trạch (TT. Hoàn Lão)",
						AgR = 0.0407
					},
					new SeismicLocation
					{
						Name = "Huyện Lệ Thủy (TT. Kiến Giang)",
						AgR = 0.0319
					},
					new SeismicLocation
					{
						Name = "Huyện Minh Hóa (TT. Quy Đạt)",
						AgR = 0.0315
					},
					new SeismicLocation
					{
						Name = "Huyện Quảng Ninh (TT. Quán Hầu)",
						AgR = 0.0266
					},
					new SeismicLocation
					{
						Name = "Huyện Quảng Trạch (TT. Ba Đồn)",
						AgR = 0.044
					},
					new SeismicLocation
					{
						Name = "Huyện Tuyên hóa (TT. Đồng Lê)",
						AgR = 0.0426
					}
				}
			},
			new SeismicProvince
			{
				Name = "Quảng Nam",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Tam Kỳ (P. An Xuân)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Thị xã Hội An (P. Minh An)",
						AgR = 0.0324
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Trà My (TT. Trà My)",
						AgR = 0.0693
					},
					new SeismicLocation
					{
						Name = "Huyện Duy Xuyên (TT. Nam Phước)",
						AgR = 0.0263
					},
					new SeismicLocation
					{
						Name = "Huyện Đại Lộc (TT. Ái Nghĩa)",
						AgR = 0.03
					},
					new SeismicLocation
					{
						Name = "Huyện Điện Bàn (TT. Vĩnh Điện)",
						AgR = 0.0341
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Giang (TT. P Rao)",
						AgR = 0.0547
					},
					new SeismicLocation
					{
						Name = "Huyện Hiệp Đức (TT. Tân An)",
						AgR = 0.086
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Giang (TT. Thạch Mỹ)",
						AgR = 0.0417
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Trà My (Trà Mai)",
						AgR = 0.0627
					},
					new SeismicLocation
					{
						Name = "Huyện Núi Thành (TT. Núi Thành)",
						AgR = 0.058
					},
					new SeismicLocation
					{
						Name = "Huyện Phước Sơn (TT. Khâm Đức)",
						AgR = 0.1017
					},
					new SeismicLocation
					{
						Name = "Huyện Quế Sơn (TT. Đông Phú)",
						AgR = 0.0493
					},
					new SeismicLocation
					{
						Name = "Huyện Tây Giang (Plăng)",
						AgR = 0.0924
					},
					new SeismicLocation
					{
						Name = "Huyện Thăng Bình (TT. Hà Lam)",
						AgR = 0.0301
					},
					new SeismicLocation
					{
						Name = "Huyện Tiên Phước (TT. Tiên Kỳ)",
						AgR = 0.0919
					}
				}
			},
			new SeismicProvince
			{
				Name = "Quảng Ngãi",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Quảng Ngãi (P. Trần Hưng Đạo)",
						AgR = 0.0824
					},
					new SeismicLocation
					{
						Name = "Huyện Ba Tơ (TT. Ba Tơ)",
						AgR = 0.1068
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Sơn (TT. Châu ổ)",
						AgR = 0.0519
					},
					new SeismicLocation
					{
						Name = "Huyện Đức Phổ (TT. Đức Phổ)",
						AgR = 0.106
					},
					new SeismicLocation
					{
						Name = "Huyện Lý Sơn (TT. Lý Sơn)",
						AgR = 0.0802
					},
					new SeismicLocation
					{
						Name = "Huyện Minh Long (TT. Long Hiệp)",
						AgR = 0.035
					},
					new SeismicLocation
					{
						Name = "Huyện Mộ Đức (TT. Mộ Đức)",
						AgR = 0.0493
					},
					new SeismicLocation
					{
						Name = "Huyện Nghĩa Hành (TT. Chợ Chùa)",
						AgR = 0.0542
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Hà (TT. Di Lăng)",
						AgR = 0.0457
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Tây (Sơn Dung)",
						AgR = 0.0306
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Tịnh (TT. Sơn Tịnh)",
						AgR = 0.0912
					},
					new SeismicLocation
					{
						Name = "Huyện Tây Trà (Sơn Dung)",
						AgR = 0.0887
					},
					new SeismicLocation
					{
						Name = "Huyện Trà Bồng (TT. Trà Xuân)",
						AgR = 0.0804
					},
					new SeismicLocation
					{
						Name = "Huyện T Nghĩa (TT. La Hà)",
						AgR = 0.0707
					}
				}
			},
			new SeismicProvince
			{
				Name = "Quảng Ninh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Hạ Long (P. Hồng Gai)",
						AgR = 0.0882
					},
					new SeismicLocation
					{
						Name = "Thị xã Cẩm Phả (P. Cẩm Thành)",
						AgR = 0.0721
					},
					new SeismicLocation
					{
						Name = "Thị xã Móng Cái (P. Trần Phú)",
						AgR = 0.0577
					},
					new SeismicLocation
					{
						Name = "Thị xã Uông Bí (P. Trưng Vương)",
						AgR = 0.1142
					},
					new SeismicLocation
					{
						Name = "Huyện Ba Chẽ (TT. Ba Chẽ)",
						AgR = 0.1034
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Liêu (TT. Bình Liêu)",
						AgR = 0.0455
					},
					new SeismicLocation
					{
						Name = "Huyện Cô Tô (Đảo)",
						AgR = 0.0165
					},
					new SeismicLocation
					{
						Name = "Huyện Đầm Hà (TT. Đầm Hà)",
						AgR = 0.0687
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Triều (TT. Đông Triều)",
						AgR = 0.1118
					},
					new SeismicLocation
					{
						Name = "Huyện Hải Hà (TT. Quảng Hà)",
						AgR = 0.0558
					},
					new SeismicLocation
					{
						Name = "Huyện Hoành Bồ (TT. Trới)",
						AgR = 0.1082
					},
					new SeismicLocation
					{
						Name = "Huyện Tiên Yên (TT. Tiên Yên)",
						AgR = 0.0782
					},
					new SeismicLocation
					{
						Name = "Huyện Vân Đồn (TT. Cái Rồng)",
						AgR = 0.0689
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Hưng (TT. Quảng Yên)",
						AgR = 0.122
					}
				}
			},
			new SeismicProvince
			{
				Name = "Quảng Trị",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Đông Hà (P. 1)",
						AgR = 0.0275
					},
					new SeismicLocation
					{
						Name = "Thị xã Quảng Trị (P. 1)",
						AgR = 0.0301
					},
					new SeismicLocation
					{
						Name = "Huyện Cam Lộ (TT. Cam Lộ)",
						AgR = 0.0281
					},
					new SeismicLocation
					{
						Name = "Huyện Đa Krông (TT. Đa Krông)",
						AgR = 0.0612
					},
					new SeismicLocation
					{
						Name = "Huyện Gio Linh (TT. Gio Linh)",
						AgR = 0.0317
					},
					new SeismicLocation
					{
						Name = "Huyện Hải Lăng (TT. Hải Lăng)",
						AgR = 0.0349
					},
					new SeismicLocation
					{
						Name = "Huyện Hướng hóa (TT. Khe Sanh)",
						AgR = 0.0539
					},
					new SeismicLocation
					{
						Name = "Huyện Triệu Phong (TT. Ái Tử)",
						AgR = 0.0286
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Linh (TT. Hồ Xá)",
						AgR = 0.0373
					}
				}
			},
			new SeismicProvince
			{
				Name = "Sóc Trăng",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Sóc Trăng (P.2)",
						AgR = 0.0258
					},
					new SeismicLocation
					{
						Name = "Huyện Cù Lao Dung (TT. Vĩnh Châu)",
						AgR = 0.0554
					},
					new SeismicLocation
					{
						Name = "Huyện Kế Sách (TT. Kế Sách)",
						AgR = 0.0464
					},
					new SeismicLocation
					{
						Name = "Huyện Long Phú (TT. Long Phú)",
						AgR = 0.0446
					},
					new SeismicLocation
					{
						Name = "Huyện Mỹ Tú (TT. Huỳnh Hữu Nghĩa)",
						AgR = 0.0173
					},
					new SeismicLocation
					{
						Name = "Huyện Mỹ Xuyên (TT. Mỹ Xuyên)",
						AgR = 0.025
					},
					new SeismicLocation
					{
						Name = "Huyện Ngã Năm (TT. Ngã Năm)",
						AgR = 0.0111
					},
					new SeismicLocation
					{
						Name = "Huyện Thạnh Trị (TT. Phú Lộc)",
						AgR = 0.0163
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Châu (TT. Vĩnh Châu)",
						AgR = 0.0396
					}
				}
			},
			new SeismicProvince
			{
				Name = "Sơn La",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Sơn La (P. Chiềng Lề)",
						AgR = 0.1893
					},
					new SeismicLocation
					{
						Name = "Huyện Bắc Yên (TT. Bắc Yên)",
						AgR = 0.0871
					},
					new SeismicLocation
					{
						Name = "Huyện Mai Sơn (TT. Hát Lót)",
						AgR = 0.1111
					},
					new SeismicLocation
					{
						Name = "Huyện Mộc Châu (TT. Mộc Châu)",
						AgR = 0.1197
					},
					new SeismicLocation
					{
						Name = "Huyện Mường La (TT. Mường La)",
						AgR = 0.1005
					},
					new SeismicLocation
					{
						Name = "Huyện Phù Yên (TT. Phù Yên)",
						AgR = 0.0826
					},
					new SeismicLocation
					{
						Name = "Huyện Quỳnh Nhai (TT. Quỳnh Nhai)",
						AgR = 0.0832
					},
					new SeismicLocation
					{
						Name = "Huyện Sông Mã (TT. Sông Mã)",
						AgR = 0.1193
					},
					new SeismicLocation
					{
						Name = "Huyện Sốp Cộp (TT. Sốp Cộp)",
						AgR = 0.1183
					},
					new SeismicLocation
					{
						Name = "Huyện Thuận Châu (TT. Thuận Châu)",
						AgR = 0.1318
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Châu (TT. Yên Châu)",
						AgR = 0.1077
					}
				}
			},
			new SeismicProvince
			{
				Name = "Tây Ninh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Tây Ninh (P.2)",
						AgR = 0.0575
					},
					new SeismicLocation
					{
						Name = "Huyện Bến Cầu (TT. Bến Cầu)",
						AgR = 0.0631
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Châu Thành)",
						AgR = 0.065
					},
					new SeismicLocation
					{
						Name = "Huyện Dương Minh Châu (TT. Dương Minh Châu)",
						AgR = 0.0647
					},
					new SeismicLocation
					{
						Name = "Huyện Gò Dầu (TT. Gò Dầu)",
						AgR = 0.0578
					},
					new SeismicLocation
					{
						Name = "Huyện Hoà Thành (TT. Hoà Thành)",
						AgR = 0.0551
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Biên (TT. Tân Biên)",
						AgR = 0.057
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Châu (TT. Tân Châu)",
						AgR = 0.0647
					},
					new SeismicLocation
					{
						Name = "Huyện Trảng Bàng (TT. Trảng Bàng)",
						AgR = 0.0634
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thái Bình",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Thái Bình (P. Lê Hồng Phong)",
						AgR = 0.1074
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Hưng (TT. Đông Hưng)",
						AgR = 0.0766
					},
					new SeismicLocation
					{
						Name = "Huyện Hưng Hà (TT. Hưng Hà)",
						AgR = 0.1032
					},
					new SeismicLocation
					{
						Name = "Huyện Kiến Xương (TT. Kiến Xương)",
						AgR = 0.1012
					},
					new SeismicLocation
					{
						Name = "Huyện Quỳnh Phụ (TT. Quỳnh Côi)",
						AgR = 0.0617
					},
					new SeismicLocation
					{
						Name = "Huyện Thái Thụy (TT. Diêm Điền)",
						AgR = 0.0523
					},
					new SeismicLocation
					{
						Name = "Huyện Tiền Hải (TT. Tiền Hải)",
						AgR = 0.0777
					},
					new SeismicLocation
					{
						Name = "Huyện Vũ Thư (TT. Vũ Thư)",
						AgR = 0.1126
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thái Nguyên",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Thái Nguyên (P. Trưng Vương)",
						AgR = 0.0928
					},
					new SeismicLocation
					{
						Name = "Thị xã Sông Công (P. Tân Quang)",
						AgR = 0.0856
					},
					new SeismicLocation
					{
						Name = "Huyện Đại Từ (TT. Đại Từ)",
						AgR = 0.1185
					},
					new SeismicLocation
					{
						Name = "Huyện Định Hóa (TT. Chợ Chu)",
						AgR = 0.0468
					},
					new SeismicLocation
					{
						Name = "Huyện Đồng Hỷ (TT. Chùa Hang)",
						AgR = 0.0953
					},
					new SeismicLocation
					{
						Name = "Huyện Phổ Yên (TT. Ba Hàng)",
						AgR = 0.0945
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Bình (TT. Úc Sơn)",
						AgR = 0.0646
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Lương (TT. Đu)",
						AgR = 0.1032
					},
					new SeismicLocation
					{
						Name = "Huyện Võ Nhai (TT. Đình Cả)",
						AgR = 0.0451
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thanh Hóa",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Thanh Hóa (P. Điện Biên)",
						AgR = 0.0918
					},
					new SeismicLocation
					{
						Name = "Thị xã Bỉm Sơn (P. Bắc Sơn)",
						AgR = 0.1205
					},
					new SeismicLocation
					{
						Name = "Thị xã Sầm Sơn (P. Bắc Sơn)",
						AgR = 0.0798
					},
					new SeismicLocation
					{
						Name = "Huyện Bá Thước (TT. Cành Nàng)",
						AgR = 0.1184
					},
					new SeismicLocation
					{
						Name = "Huyện Cẩm Thủy (TT. Cẩm Thủy)",
						AgR = 0.1172
					},
					new SeismicLocation
					{
						Name = "Huyện Đông Sơn (TT. Rừng Thông)",
						AgR = 0.0929
					},
					new SeismicLocation
					{
						Name = "Huyện Hà Trung (TT. Hà Trung)",
						AgR = 0.1439
					},
					new SeismicLocation
					{
						Name = "Huyện Hậu Lộc (TT. Hậu Lộc)",
						AgR = 0.1261
					},
					new SeismicLocation
					{
						Name = "Huyện Hoằng Hóa (TT. Bút Sơn)",
						AgR = 0.1054
					},
					new SeismicLocation
					{
						Name = "Huyện Lang Chánh (TT. Lang Chánh)",
						AgR = 0.1051
					},
					new SeismicLocation
					{
						Name = "Huyện Mường Lát (TT. Mường Lát)",
						AgR = 0.1053
					},
					new SeismicLocation
					{
						Name = "Huyện Nga Sơn (TT. Nga Sơn)",
						AgR = 0.1257
					},
					new SeismicLocation
					{
						Name = "Huyện Ngọc Lặc (TT. Ngọc Lạc)",
						AgR = 0.1002
					},
					new SeismicLocation
					{
						Name = "Huyện Như Thanh (TT. Như Thanh)",
						AgR = 0.0853
					},
					new SeismicLocation
					{
						Name = "Huyện Như Xuân (TT. Yên Cát)",
						AgR = 0.054
					},
					new SeismicLocation
					{
						Name = "Huyện Nông Cống (TT. Nông Cống)",
						AgR = 0.1049
					},
					new SeismicLocation
					{
						Name = "Huyện Quảng Xương (TT. Quảng Xương)",
						AgR = 0.0859
					},
					new SeismicLocation
					{
						Name = "Huyện Quan Hóa (TT. Quan Hóa)",
						AgR = 0.1121
					},
					new SeismicLocation
					{
						Name = "Huyện Quan Sơn (TT. Quan Sơn)",
						AgR = 0.0806
					},
					new SeismicLocation
					{
						Name = "Huyện Thạch Thành (TT. Kim Tân)",
						AgR = 0.1421
					},
					new SeismicLocation
					{
						Name = "Huyện Thọ Xuân (TT. Thọ Xuân)",
						AgR = 0.0997
					},
					new SeismicLocation
					{
						Name = "Huyện Thường Xuân (TT. Thường Xuân)",
						AgR = 0.0953
					},
					new SeismicLocation
					{
						Name = "Huyện Thiệu Hóa (TT. Vạn Hà)",
						AgR = 0.0928
					},
					new SeismicLocation
					{
						Name = "Huyện Tĩnh Gia (TT. Tĩnh Gia)",
						AgR = 0.0986
					},
					new SeismicLocation
					{
						Name = "Huyện Triệu Sơn (TT. Triệu Sơn)",
						AgR = 0.1017
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Lộc (TT. Vĩnh Lộc)",
						AgR = 0.1066
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Định (TT. Quán Lão)",
						AgR = 0.0874
					}
				}
			},
			new SeismicProvince
			{
				Name = "Thừa Thiên - Huế",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Huế (P. Phú Hội)",
						AgR = 0.0538
					},
					new SeismicLocation
					{
						Name = "Huyện A Lưới (TT. A Lưới)",
						AgR = 0.0573
					},
					new SeismicLocation
					{
						Name = "Huyện Hương Thủy (TT. Phú Bài)",
						AgR = 0.0492
					},
					new SeismicLocation
					{
						Name = "Huyện Hương Trà (TT. Tứ Hạ)",
						AgR = 0.0539
					},
					new SeismicLocation
					{
						Name = "Huyện Nam Đông (TT. Khe Tre)",
						AgR = 0.0804
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Lộc (TT. Phú Lộc)",
						AgR = 0.0434
					},
					new SeismicLocation
					{
						Name = "Huyện Phú Vang (TT. Phú Vang)",
						AgR = 0.0535
					},
					new SeismicLocation
					{
						Name = "Huyện Phong Điền (TT. Phong Điền)",
						AgR = 0.0496
					},
					new SeismicLocation
					{
						Name = "Huyện Quảng Điền (TT. Sịa)",
						AgR = 0.0453
					}
				}
			},
			new SeismicProvince
			{
				Name = "Tiền Giang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Mỹ Tho (P.1)",
						AgR = 0.0237
					},
					new SeismicLocation
					{
						Name = "Thị xã Gò Công (P.3)",
						AgR = 0.0817
					},
					new SeismicLocation
					{
						Name = "Huyện Cái Bè (TT. Cái Bè)",
						AgR = 0.0156
					},
					new SeismicLocation
					{
						Name = "Huyện Cai Lậy (TT. Cai Lậy)",
						AgR = 0.0142
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Tân Hiệp)",
						AgR = 0.028
					},
					new SeismicLocation
					{
						Name = "Huyện Chợ Gạo (TT. Chợ Gạo)",
						AgR = 0.0342
					},
					new SeismicLocation
					{
						Name = "Huyện Gò Công Đông (TT. Tân Hoà)",
						AgR = 0.0785
					},
					new SeismicLocation
					{
						Name = "Huyện Gò Công Tây (TT. Vĩnh Bình)",
						AgR = 0.0574
					},
					new SeismicLocation
					{
						Name = "Huyện Tân Phước (TT. Mỹ Phước)",
						AgR = 0.018
					}
				}
			},
			new SeismicProvince
			{
				Name = "Trà Vinh",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Trà Vinh (P.4)",
						AgR = 0.0219
					},
					new SeismicLocation
					{
						Name = "Huyện Càng Long (TT. Càng Long)",
						AgR = 0.0277
					},
					new SeismicLocation
					{
						Name = "Huyện Cầu Kè (TT. Cầu Kè)",
						AgR = 0.066
					},
					new SeismicLocation
					{
						Name = "Huyện Cầu Ngang (TT. Cầu Ngang)",
						AgR = 0.0286
					},
					new SeismicLocation
					{
						Name = "Huyện Châu Thành (TT. Châu Thành)",
						AgR = 0.0272
					},
					new SeismicLocation
					{
						Name = "Huyện Duyên Hải (TT. Duyên Hải)",
						AgR = 0.0491
					},
					new SeismicLocation
					{
						Name = "Huyện Tiểu Cần (TT. Tiểu Cần)",
						AgR = 0.0591
					},
					new SeismicLocation
					{
						Name = "Huyện Trà Cú (TT. Trà Cú)",
						AgR = 0.0673
					}
				}
			},
			new SeismicProvince
			{
				Name = "Tuyên Quang",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Tuyên Quang (P. Minh Xuân)",
						AgR = 0.0595
					},
					new SeismicLocation
					{
						Name = "Huyện Chiêm Hóa (TT. Vĩnh Lộc)",
						AgR = 0.02
					},
					new SeismicLocation
					{
						Name = "Huyện Hàm Yên (TT. Tân Yên)",
						AgR = 0.0486
					},
					new SeismicLocation
					{
						Name = "Huyện Na Hang (TT. Na Hang)",
						AgR = 0.0438
					},
					new SeismicLocation
					{
						Name = "Huyện Sơn Dương (TT. Sơn Dương)",
						AgR = 0.0627
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Sơn (TT. Yên Sơn)",
						AgR = 0.062
					}
				}
			},
			new SeismicProvince
			{
				Name = "Vĩnh Long",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Vĩnh Long (P. 1)",
						AgR = 0.022
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Minh (TT. Cái Vồn)",
						AgR = 0.072
					},
					new SeismicLocation
					{
						Name = "Huyện Long Hồ (TT. Long Hồ)",
						AgR = 0.0245
					},
					new SeismicLocation
					{
						Name = "Huyện Mang Thít (TT. Cái Nhum)",
						AgR = 0.0197
					},
					new SeismicLocation
					{
						Name = "Huyện Tam Bình (TT. Tam Bình)",
						AgR = 0.0468
					},
					new SeismicLocation
					{
						Name = "Huyện Trà Ôn (TT. Trà Ôn)",
						AgR = 0.0642
					},
					new SeismicLocation
					{
						Name = "Huyện Vũng Liêm (TT. Vũng Liêm)",
						AgR = 0.0204
					}
				}
			},
			new SeismicProvince
			{
				Name = "Vĩnh Phúc",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thị xã Phúc Yên (TT. Phúc Yên)",
						AgR = 0.0793
					},
					new SeismicLocation
					{
						Name = "Thị xã Vĩnh Yên (P. Liên Bảo)",
						AgR = 0.0837
					},
					new SeismicLocation
					{
						Name = "Huyện Bình Xuyên (TT. Hương Canh)",
						AgR = 0.0808
					},
					new SeismicLocation
					{
						Name = "Huyện Lập Thạch (TT. Lập Thạch)",
						AgR = 0.0969
					},
					new SeismicLocation
					{
						Name = "Huyện Mê Linh (TT. Phúc Yên)",
						AgR = 0.0793
					},
					new SeismicLocation
					{
						Name = "Huyện Tam Dương (TT. Tam Dương)",
						AgR = 0.0849
					},
					new SeismicLocation
					{
						Name = "Huyện Vĩnh Tường (TT. Vĩnh Tường)",
						AgR = 0.1144
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Lạc (TT. Yên Lạc)",
						AgR = 0.1088
					}
				}
			},
			new SeismicProvince
			{
				Name = "Yên Bái",
				Locations = new List<SeismicLocation>
				{
					new SeismicLocation
					{
						Name = "Thành phố Yên Bái (P. Nguyễn Thái Học)",
						AgR = 0.113
					},
					new SeismicLocation
					{
						Name = "Thị xã Nghĩa Lộ (P. Trung Tâm)",
						AgR = 0.068
					},
					new SeismicLocation
					{
						Name = "Huyện Lục Yên (TT. Yên Thế)",
						AgR = 0.1086
					},
					new SeismicLocation
					{
						Name = "Huyện Mù Căng Chải (TT. Mù Căng Chải)",
						AgR = 0.0561
					},
					new SeismicLocation
					{
						Name = "Huyện Trạm Tấu (TT. Trạm Tấu)",
						AgR = 0.0448
					},
					new SeismicLocation
					{
						Name = "Huyện Trấn Yên (TT. Cổ Phúc)",
						AgR = 0.1102
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Chấn (TTNT. Liên Sơn)",
						AgR = 0.0694
					},
					new SeismicLocation
					{
						Name = "Huyện Văn Yên (TT. Mậu A)",
						AgR = 0.1083
					},
					new SeismicLocation
					{
						Name = "Huyện Yên Bình (TT. Yên Bình)",
						AgR = 0.1128
					}
				}
			}
		};
	}

	internal static bool AU33t56iVFUit9MmFk3V()
	{
		return YS9M2J6Czbs1D5xMvmXG == null;
	}
}
