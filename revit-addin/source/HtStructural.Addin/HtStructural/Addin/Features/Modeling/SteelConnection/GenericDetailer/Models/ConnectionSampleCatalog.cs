using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class ConnectionSampleCatalog
{
	private static List<ConnectionSample>? gOSTJnXwabd;

	internal static object B3wXRqrxx8OES5SKCCNn;

	public static IReadOnlyList<ConnectionSample> Catalog => gOSTJnXwabd ?? (gOSTJnXwabd = aWBTPXmvviV());

	private static List<ConnectionSample> aWBTPXmvviV()
	{
		return new List<ConnectionSample>
		{
			new ConnectionSample("01", "Dầm - Cột Momen", "Dầm–Cột: Bản bích mở rộng 8BL + 4 sườn cột", xLJTPWkUZEw),
			new ConnectionSample("02", "Dầm - Cột Momen", "Dầm–Cột: Bản bích mở rộng + 2 sườn tam giác", wOKTP8Qubm4),
			new ConnectionSample("03", "Dầm - Cột Momen", "Dầm–Cột: Bản bích bằng mặt cánh (Flush 6BL)", dP7TP5lgIpQ),
			new ConnectionSample("04", "Dầm - Cột Momen", "Dầm 2 phía giao Cột giữa (Đối xứng 2 bản bích)", XFYTPuDqBNw),
			new ConnectionSample("05", "Dầm - Cột Momen", "Dầm–Cột: Bản ghép cánh trên/dưới + Bản ghép bụng", XtaTP1Efut0),
			new ConnectionSample("06", "Dầm-Cột & Dầm phụ-chính", "Dầm–Cột: Bản cờ chịu cắt (Fin Plate 4BL) cánh cột", qXfTP7xcDhe),
			new ConnectionSample("07", "Dầm-Cột & Dầm phụ-chính", "Dầm–Cột: Bản cờ bắt vào bụng cột (Trục yếu)", m2OTPO5rMZ0),
			new ConnectionSample("08", "Dầm-Cột & Dầm phụ-chính", "Dầm–Cột: Gối đỡ công-xôn ngắn (Seated Connection)", NeyTPgv4tQm),
			new ConnectionSample("09", "Dầm-Cột & Dầm phụ-chính", "Dầm phụ – Dầm chính: Bản cờ chịu cắt 3BL", t8lTPqtSuxx),
			new ConnectionSample("10", "Dầm-Cột & Dầm phụ-chính", "Dầm phụ – Dầm chính: Bằng mặt cánh trên + Bản cờ 4BL", zEiTPawiJOI),
			new ConnectionSample("11", "Dầm-Cột & Dầm phụ-chính", "Dầm phụ 2 phía đối xứng giao bụng Dầm chính", g5DTPK7FQhl),
			new ConnectionSample("12", "Dầm-Cột & Dầm phụ-chính", "Dầm phụ – Dầm chính: 2 Bản góc kẹp bụng (Double Cleat)", zAeTPE7uNHg),
			new ConnectionSample("13", "Dầm-Cột & Dầm phụ-chính", "Dầm phụ gác lên đỉnh Dầm chính + Sườn đứng", AgmTP4tfRy5),
			new ConnectionSample("14", "Nối Dầm / Cột / Kèo", "Đỉnh kèo mái (Apex): Mặt bích đứng + sườn (Vát khít)", g2NTPYGuhpE),
			new ConnectionSample("15", "Nối Dầm / Cột / Kèo", "Nối dầm: Mặt bích đối đầu 8BL + 4 sườn tăng cứng", byLTPoHxfxL),
			new ConnectionSample("16", "Nối Dầm / Cột / Kèo", "Nối dầm: 4 Bản ốp cánh & bụng bắt bu lông", bHsTPkQLI73),
			new ConnectionSample("17", "Nối Dầm / Cột / Kèo", "Nối cột I300: 4 Bản ốp cánh & bụng bắt bu lông", WcmTPA9DEok),
			new ConnectionSample("18", "Nối Dầm / Cột / Kèo", "Nối cột: Mặt bích ngang + 8 sườn tăng cứng", RPcTPFp9uXB),
			new ConnectionSample("19", "Chân Cột / Bản Đế", "Chân cột khớp: Bản đế phẳng + 4 BL neo M24 chữ L", D8MTPd8TWpA),
			new ConnectionSample("20", "Chân Cột / Bản Đế", "Chân cột khớp có 2 sườn kẹp bụng + 4 BL neo M24", sPkTPp2XtQM),
			new ConnectionSample("21", "Chân Cột / Bản Đế", "Chân cột ngàm: Bản đế + 6 sườn đứng + 8 BL neo M24", IfwTPtqgJWx),
			new ConnectionSample("22", "Chân Cột / Bản Đế", "Chân cột ngàm hộp bản thành (Boot Plate) + 6 BL neo M27", wUDTPzEvhvX),
			new ConnectionSample("23", "Chân Cột / Bản Đế", "Chân cột hộp vuông □250: Bản đế + 8 sườn + 8 BL neo", ANpTRVKSAJJ),
			new ConnectionSample("24", "Giằng & Nút Dàn", "Bản mã giằng chéo tại nút Cột – Dầm", YjgTRnaIMdl),
			new ConnectionSample("25", "Giằng & Nút Dàn", "Bản mã giằng chữ X trung tâm (Thép góc L)", WgZTRs2Oux7),
			new ConnectionSample("26", "Giằng & Nút Dàn", "Nút dàn thép: Bản mã kép + Cánh dưới & Thanh bụng", tJbTRHsk1VV),
			new ConnectionSample("27", "Khung Kèo PEB & Cầu Trục", "Nách khung kèo mái (Knee Haunch): Vát nách + Bản bích 10BL", VY4TRUkAmBH),
			new ConnectionSample("28", "Khung Kèo PEB & Cầu Trục", "Đỉnh cột đỡ Kèo mái gác lên đầu cột + 8BL", CJgTRLvSum5),
			new ConnectionSample("29", "Khung Kèo PEB & Cầu Trục", "Vai cột đỡ Dầm cầu trục (Crane Bracket) + Sườn gân đôi", oZoTRCPJndc),
			new ConnectionSample("30", "Khung Kèo PEB & Cầu Trục", "Dầm hộp □300×200 liên kết Bản bích 8BL vào Cột H350", UHQTRiDsnf5),
			new ConnectionSample("31", "Liên kết Dầm & Xà gồ đặc thù", "Dầm–Cột: Bản ghép bụng chữ T (WT-Stub Shear Tab) 6BL", PIfTReQ64TT),
			new ConnectionSample("32", "Liên kết Dầm & Xà gồ đặc thù", "Dầm phụ giao xiên 45° vào bụng Dầm chính (Skewed Fin Plate)", qERTRlEHfe7),
			new ConnectionSample("33", "Liên kết Dầm & Xà gồ đặc thù", "Nối chồng Xà gồ C200 trên lưng Kèo mái + Con bọ (Cleat)", uVETRMcBuJj),
			new ConnectionSample("34", "Liên kết Dầm & Xà gồ đặc thù", "Dầm–Cột: Bản bích đầu dầm bắt vào Bụng cột + Sườn hộp", KedTR9QBpVE),
			new ConnectionSample("35", "Chân Cột Đặc Thù", "Chân cột ống tròn Ø325: Bản đế + 8 Sườn hoa khế + 8 BL neo", zDGTRxR7FBT),
			new ConnectionSample("36", "Chân Cột Đặc Thù", "Chân cột có Chốt chống cắt chữ I (Shear Key) dưới đáy Bản đế", ORsTRm5nPao),
			new ConnectionSample("37", "Chân Cột Đặc Thù", "Chân cột nặng có Ghế bản mã (Anchor Chair) + 8 BL neo M30", kGdTRjPCr9q),
			new ConnectionSample("38", "Giằng Chevron & Dàn Hộp", "Giằng chữ V ngược (Chevron Bracing) giao bụng dưới Dầm chính", EBaTRNM8sEs),
			new ConnectionSample("39", "Giằng Chevron & Dàn Hộp", "Giằng ống tròn Ø140 xẻ rãnh ngậm Bản mã (Slotted Pipe) 6BL", Tx4TRcj0qa2),
			new ConnectionSample("40", "Giằng Chevron & Dàn Hộp", "Nút Dàn Thép Hộp (RHS Warren Truss) + 2 Bản mã ốp sườn", S1bTRTpWsSA),
			new ConnectionSample("41", "Chân Cột / Bản Đế", "Chân cột khớp 2 BL neo nằm trong lòng bụng cột", D5UTR3ARdaq),
			new ConnectionSample("42", "Chân Cột / Bản Đế", "Chân cột biên lệch tâm: Mở rộng 1 phía + 6 BL neo M24", eKBTRZUKX4f),
			new ConnectionSample("43", "Chân Cột / Bản Đế", "Chân cột góc nhà: Mở rộng 2 phương X-Y + 6 BL neo M24", ln2TRPt1Psb),
			new ConnectionSample("44", "Chân Cột / Bản Đế", "Chân cột nặng 12 BL neo M30 + Hệ sườn ô cờ (Cellular Base)", CHwTRRmCHwu),
			new ConnectionSample("45", "Chân Cột / Bản Đế", "Chân cột tổ hợp 2 chữ C ghép hộp (2C250) + 4 sườn + 4 BL neo", DsQTRJ42WUR),
			new ConnectionSample("46", "Dầm–Cột Chịu Momen", "Dầm–Cột: Nút khung không gian 4 hướng (4-Way Spatial Node)", ahjTRDkt5Ul),
			new ConnectionSample("47", "Dầm–Cột Chịu Momen", "Dầm–Cột: Đoạn dầm mồi hàn sẵn vào Cột (Stub) + Nối bản ốp", LwfTRbwHPZv),
			new ConnectionSample("48", "Dầm–Cột Chịu Momen", "Dầm–Cột: Bản bích mở rộng cả 2 đầu Trên & Dưới (12BL)", XEwTRvwHvmk),
			new ConnectionSample("49", "Dầm–Cột Chịu Cắt", "Dầm–Cột: Gối đỡ có sườn (Stiffened Seat) + Bản kẹp cánh trên", nwVTRBufEjO),
			new ConnectionSample("50", "Dầm–Cột Chịu Momen", "Dầm I giao Cột Hộp Vuông □350: Vành sườn ngang bao ngoài", jYETRGV62Ib),
			new ConnectionSample("51", "Nối Dầm & Nối Cột", "Nối Dầm–Dầm khác chiều cao (I450 nối I350): Mặt bích + Sườn", NlwTRhtKPjX),
			new ConnectionSample("52", "Nối Dầm & Nối Cột", "Nối Dầm–Dầm: Bản bích mở rộng đáy + 2 Sườn tam giác (10BL)", rtjTRwHH3tx),
			new ConnectionSample("53", "Nối Dầm & Nối Cột", "Nối Dầm–Dầm gãy khúc (Cranked Knee Splice) Dầm chiếu nghỉ/Mái", X3cTRQJH5Fa),
			new ConnectionSample("54", "Nối Dầm & Nối Cột", "Nối Dầm–Dầm khớp (Pinned Web Splice): 2 Bản ốp bụng kép 12BL", EDqTR6eXRuV),
			new ConnectionSample("55", "Nối Dầm & Nối Cột", "Nối Dầm Hộp – Dầm Hộp (□300×200): 4 Bản ốp ngoài 4 mặt", v8TTRrP4f84),
			new ConnectionSample("56", "Dầm–Dầm Phụ (Chịu Cắt)", "Dầm phụ 2 phía liên tục qua Dầm chính: Bản kéo cánh trên băng ngang", eiiTRXhsFOf),
			new ConnectionSample("57", "Dầm–Dầm Phụ (Chịu Cắt)", "Dầm phụ – Dầm chính: Bản cờ kéo dài ra ngoài cánh Dầm chính", wSOTR0l3ucj),
			new ConnectionSample("58", "Dầm–Dầm Phụ (Chịu Cắt)", "Dầm phụ kê trên Gối đỡ nằm trong lòng bụng Dầm chính", HQVTR2Gl2GO),
			new ConnectionSample("59", "Dầm–Dầm Phụ (Chịu Cắt)", "Dầm phụ treo dưới đáy Dầm chính (Underslung Hanger)", IthTRfqGSqM),
			new ConnectionSample("60", "Dầm–Dầm Phụ (Chịu Cắt)", "Dầm phụ chữ C250 giao bụng Dầm chính I400 bằng Bản cờ 4BL", sUgTRIPQmwh),
			new ConnectionSample("61", "Xà Gồ, Ty Giằng & Chống Vặn", "Xà gồ đơn C200 trên Kèo mái + Con bọ có sườn tăng cứng (Stiffened Cleat)", iMnTRy7fyjA),
			new ConnectionSample("62", "Xà Gồ, Ty Giằng & Chống Vặn", "Nối chồng Xà gồ C200 + Con bọ thép góc đôi 2 bên (Double L-Cleat Lap)", AUfTRSP9odj),
			new ConnectionSample("63", "Xà Gồ, Ty Giằng & Chống Vặn", "Nối dọc Xà gồ C200 ngoài nhịp bằng Măng sông chữ C (Sleeve Splice)", tmJTRWsSbuh),
			new ConnectionSample("64", "Xà Gồ, Ty Giằng & Chống Vặn", "Cụm 2 Xà gồ đỉnh mái (Ridge Purlin) + Thanh giằng ngang khóa đỉnh", sryTR8sESNf),
			new ConnectionSample("65", "Xà Gồ, Ty Giằng & Chống Vặn", "Xà gồ vách (Wall Girt C200) bắt vào Cột biên H300 + Con bọ có sườn", Gd6TR5kWbjL),
			new ConnectionSample("66", "Xà Gồ, Ty Giằng & Chống Vặn", "Dầm dọc đầu cột / Xà gồ máng xối (Eave Strut □200×100) tại đỉnh Cột", DswTRur0MSc),
			new ConnectionSample("67", "Xà Gồ, Ty Giằng & Chống Vặn", "Ty giằng xà gồ đôi (Double Sag Rods Ø16) xuyên bụng 2 Xà gồ C200", lxqTR1dYTUa),
			new ConnectionSample("68", "Xà Gồ, Ty Giằng & Chống Vặn", "Hệ Ty giằng chéo Ø16 + Thanh chống cứng thép góc L63 giữa 2 Xà gồ", GRtTR79wdd2),
			new ConnectionSample("69", "Xà Gồ, Ty Giằng & Chống Vặn", "Thanh chống xà gồ đơn (Fly Brace L63) giữ ổn định cánh dưới Kèo mái", NQ2TROopbZo),
			new ConnectionSample("70", "Xà Gồ, Ty Giằng & Chống Vặn", "Thanh chống xà gồ kép chữ V (Double Fly Brace) xuống cánh dưới Kèo", LPvTRq9mW7e),
			new ConnectionSample("71", "Xà Gồ, Ty Giằng & Chống Vặn", "Thanh chống xà gồ vách (Wall Girt Brace L63) giữ cánh trong Cột biên", xphTRgaKIjg),
			new ConnectionSample("72", "Xà Gồ, Ty Giằng & Chống Vặn", "Nút Giằng Mái / Cột bằng Thép tròn Ø20 + Ống Tăng đơ (Turnbuckle)", gUITRaG2onB),
			new ConnectionSample("73", "Khung Kèo PEB & Cầu Trục", "Nối 2 nhịp Dầm cầu trục trên Vai cột + Sườn đầu dầm & Bản nối", RtBTRK0yx3m),
			new ConnectionSample("74", "Khung Kèo PEB & Cầu Trục", "Bản giằng hãm ngang (Surge Plate) từ cánh trên Dầm cầu trục vào Cột", gFdTRE57JSL),
			new ConnectionSample("75", "Khung Kèo PEB & Cầu Trục", "Ụ chặn cuối đường ray Dầm cầu trục (Crane Bumper Stop) có sườn hộp", TOfTR4MyWb4),
			new ConnectionSample("76", "Nối Dầm & Nối Cột", "Nối Cột thay đổi tiết diện đồng tâm (H400 dưới nối H300 trên)", tPiTRoFY1cD),
			new ConnectionSample("77", "Nối Dầm & Nối Cột", "Nối Cột thu tiết diện lệch 1 biên phẳng vách (H400 nối H300)", mwUTRkG7mwE),
			new ConnectionSample("78", "Nối Dầm & Nối Cột", "Nối Cột Hộp Vuông (□300 nối □300) bằng Mặt bích 12BL quanh 4 mặt", rERTRAugRMM),
			new ConnectionSample("79", "Giằng & Nút Dàn", "Gối đỡ Dàn thép (Truss Support) trên đỉnh Cột H350", K75TRFIFdWu),
			new ConnectionSample("80", "Khung Kèo PEB & Cầu Trục", "Đỉnh Cột đầu hồi (Gable Wind Column) liên kết khớp trượt vào Kèo mái", hNYTRYovoDL),
			new ConnectionSample("81", "Bản Cấy BTCT, Cầu Thang & Tai Cẩu", "Bản mã cấy sẵn trong Vách/Cột BTCT (Embedded Plate + Neo) đỡ Dầm thép", JlWTRdyyM47),
			new ConnectionSample("82", "Bản Cấy BTCT, Cầu Thang & Tai Cẩu", "Dầm thép bắt Bản bích + 8 Bu lông hóa chất vào Vách BTCT + Gối đỡ", hFlTRp3Ju6U),
			new ConnectionSample("83", "Bản Cấy BTCT, Cầu Thang & Tai Cẩu", "Chân Cốn thang thép (Stair Stringer C250) liên kết vào Bản đế sàn", cDoTRtjc1d7),
			new ConnectionSample("84", "Bản Cấy BTCT, Cầu Thang & Tai Cẩu", "Nút gãy khúc Cốn thang thép giao Dầm chiếu nghỉ (Stair Landing Knee)", OaaTRzNeiv1),
			new ConnectionSample("85", "Bản Cấy BTCT, Cầu Thang & Tai Cẩu", "Tai cẩu lắp dựng (Lifting Lug / Padeye có má tăng cứng) trên lưng Dầm", FUFTJVff570)
		};
	}

	private static PlatePart vPuTP0HddhC(string string_0, PartPlane partPlane_0, double double_0, double double_1, ThicknessSide thicknessSide_0, double double_2, double double_3, double double_4, double double_5)
	{
		double x = Math.Min(double_2, double_4);
		double x2 = Math.Max(double_2, double_4);
		double y = Math.Min(double_3, double_5);
		double y2 = Math.Max(double_3, double_5);
		return new PlatePart
		{
			Name = string_0,
			Plane = partPlane_0,
			Depth = double_0,
			Thickness = double_1,
			Side = thicknessSide_0,
			Outline = new List<V2>
			{
				new V2(x, y),
				new V2(x2, y),
				new V2(x2, y2),
				new V2(x, y2)
			}
		};
	}

	private static PlatePart LFFTP2iAnxA(string string_0, PartPlane partPlane_0, double double_0, double double_1, ThicknessSide thicknessSide_0, params (double, double)[] pts)
	{
		List<V2> list = new List<V2>(pts.Length);
		for (int i = 0; i < pts.Length; i++)
		{
			(double, double) tuple = pts[i];
			list.Add(new V2(tuple.Item1, tuple.Item2));
		}
		return new PlatePart
		{
			Name = string_0,
			Plane = partPlane_0,
			Depth = double_0,
			Thickness = double_1,
			Side = thicknessSide_0,
			Outline = Polygon2DUtils.P6FTJmIlNxC(list)
		};
	}

	private static BoltGroup JwmTPfChS1G(string string_0, PartPlane partPlane_0, double double_0, double double_1, ThicknessSide thicknessSide_0, double double_2, double double_3, string string_1, string string_2)
	{
		BoltGroup boltGroup = new BoltGroup();
		boltGroup.Name = string_0;
		boltGroup.Plane = partPlane_0;
		boltGroup.Depth = double_0;
		boltGroup.Diameter = double_1;
		boltGroup.Grade = "8.8";
		boltGroup.HeadSide = thicknessSide_0;
		boltGroup.OriginU = double_2;
		boltGroup.OriginV = double_3;
		boltGroup.DistUSpec = string_1;
		boltGroup.DistVSpec = string_2;
		boltGroup.RebuildGridPoints();
		return boltGroup;
	}

	private static BoltGroup cGjTPINBncU(string string_0, double double_0, double double_1, double double_2, double double_3, string string_1, string string_2, double double_4 = 220.0, double double_5 = 80.0)
	{
		BoltGroup boltGroup = JwmTPfChS1G(string_0, PartPlane.XY, double_0 * 0.5, double_1, ThicknessSide.Positive, double_2, double_3, string_1, string_2);
		boltGroup.IsAnchorBolt = true;
		boltGroup.AnchorEmbedLength = double_4;
		boltGroup.AnchorHookLength = double_5;
		return boltGroup;
	}

	private static void RfBTPyuI7oA(ConnectionModel connectionModel_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5 = 8.0)
	{
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5;
		double num4 = Math.Max(20.0, num - double_3 - 10.0);
		connectionModel_0.Welds.Add(new WeldPart
		{
			Name = connectionModel_0.NextName("W"),
			Size = double_5,
			Start = new V3(0.0 - num, 0.0 - num2, double_4),
			End = new V3(0.0 - num, num2, double_4),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitX
		});
		connectionModel_0.Welds.Add(new WeldPart
		{
			Name = connectionModel_0.NextName("W"),
			Size = double_5,
			Start = new V3(num, 0.0 - num2, double_4),
			End = new V3(num, num2, double_4),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitX
		});
		connectionModel_0.Welds.Add(new WeldPart
		{
			Name = connectionModel_0.NextName("W"),
			Size = Math.Max(6.0, double_5 - 2.0),
			Start = new V3(0.0 - num4, 0.0 - num3, double_4),
			End = new V3(num4, 0.0 - num3, double_4),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitY
		});
		connectionModel_0.Welds.Add(new WeldPart
		{
			Name = connectionModel_0.NextName("W"),
			Size = Math.Max(6.0, double_5 - 2.0),
			Start = new V3(0.0 - num4, num3, double_4),
			End = new V3(num4, num3, double_4),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
	}

	private static void mZITPSwaalh(ConnectionModel connectionModel_0, double double_0, double double_1 = 12.0)
	{
		connectionModel_0.Plates.Add(LFFTP2iAnxA(connectionModel_0.NextName("PL"), PartPlane.XY, double_0, double_1, ThicknessSide.Center, (-120.0, 5.0), (120.0, 5.0), (135.0, 20.0), (135.0, 150.0), (-135.0, 150.0), (-135.0, 20.0)));
		connectionModel_0.Plates.Add(LFFTP2iAnxA(connectionModel_0.NextName("PL"), PartPlane.XY, double_0, double_1, ThicknessSide.Center, (-135.0, -150.0), (135.0, -150.0), (135.0, -20.0), (120.0, -5.0), (-120.0, -5.0), (-135.0, -20.0)));
	}

	public static ConnectionModel xLJTPWkUZEw()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-01-BAN-BICH-8BL",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -800.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 800.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 170.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1400.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 20.0, ThicknessSide.Positive, -100.0, -270.0, 100.0, 270.0) }
		};
		mZITPSwaalh(connectionModel, 193.5);
		mZITPSwaalh(connectionModel, -193.5);
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "120", "95 280 95"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(170.0, 4.0, -187.0),
			End = new V3(170.0, 4.0, 187.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 6.0,
			Start = new V3(170.0, -4.0, -187.0),
			End = new V3(170.0, -4.0, 187.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel wOKTP8Qubm4()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-02-BICH-SUON-TG"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 850.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = 170.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1400.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 20.0, ThicknessSide.Positive, -100.0, -330.0, 100.0, 330.0));
		mZITPSwaalh(connectionModel, 193.5);
		mZITPSwaalh(connectionModel, -193.5);
		connectionModel.Plates.Add(LFFTP2iAnxA("PL6", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (170.0, 200.0), (290.0, 200.0), (170.0, 320.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL7", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (170.0, -200.0), (170.0, -320.0), (290.0, -200.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "120", "110 280 110"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(170.0, 4.0, -187.0),
			End = new V3(170.0, 4.0, 187.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 6.0,
			Start = new V3(170.0, -4.0, -187.0),
			End = new V3(170.0, -4.0, 187.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel dP7TP5lgIpQ()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-03-BICH-BANG-6BL",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -750.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 750.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = 166.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1350.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 16.0, ThicknessSide.Positive, -90.0, -175.0, 90.0, 175.0) }
		};
		mZITPSwaalh(connectionModel, 169.5, 10.0);
		mZITPSwaalh(connectionModel, -169.5, 10.0);
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "100", "2*100"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(166.0, 3.5, -164.0),
			End = new V3(166.0, 3.5, 164.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel XFYTPuDqBNw()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-04-DAM-2-PHIA",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -850.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 850.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 170.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1350.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "D2",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -170.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -1350.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 20.0, ThicknessSide.Positive, -100.0, -270.0, 100.0, 270.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, -150.0, 20.0, ThicknessSide.Negative, -100.0, -270.0, 100.0, 270.0)
			}
		};
		mZITPSwaalh(connectionModel, 193.5);
		mZITPSwaalh(connectionModel, -193.5);
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "120", "95 280 95"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.YZ, -155.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "120", "95 280 95"));
		return connectionModel;
	}

	public static ConnectionModel XtaTP1Efut0()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-05-BAN-GHEP-CANH",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -800.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 800.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 165.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1400.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, 200.0, 14.0, ThicknessSide.Positive, 150.0, -95.0, 430.0, 95.0),
				vPuTP0HddhC("PL2", PartPlane.XY, -200.0, 14.0, ThicknessSide.Negative, 150.0, -95.0, 430.0, 95.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 4.0, 10.0, ThicknessSide.Positive, 150.0, -140.0, 275.0, 140.0)
			}
		};
		mZITPSwaalh(connectionModel, 193.5, 14.0);
		mZITPSwaalh(connectionModel, -193.5, 14.0);
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 200.0, 20.0, ThicknessSide.Positive, 300.0, 0.0, "2*85", "100"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, -200.0, 20.0, ThicknessSide.Negative, 300.0, 0.0, "2*85", "100"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XZ, 5.0, 20.0, ThicknessSide.Positive, 220.0, 0.0, "0", "2*90"));
		return connectionModel;
	}

	public static ConnectionModel qXfTP7xcDhe()
	{
		return new ConnectionModel
		{
			Name = "LK-06-BAN-CO-CANH-COT",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -750.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 750.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 165.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1350.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.XZ, 4.0, 10.0, ThicknessSide.Positive, 150.0, -150.0, 265.0, 150.0) },
			Bolts = { JwmTPfChS1G("B1", PartPlane.XZ, 5.0, 20.0, ThicknessSide.Positive, 215.0, 0.0, "0", "3*75") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 6.0,
					Start = new V3(150.0, 14.0, -150.0),
					End = new V3(150.0, 14.0, 150.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				},
				new WeldPart
				{
					Name = "W2",
					Size = 6.0,
					Start = new V3(150.0, 4.0, -150.0),
					End = new V3(150.0, 4.0, 150.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = -V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel m2OTPO5rMZ0()
	{
		return new ConnectionModel
		{
			Name = "LK-07-BAN-CO-BUNG-COT",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -750.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 750.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = 0.0,
					StartY = 160.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 1350.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 3.5, 10.0, ThicknessSide.Positive, 5.0, -135.0, 260.0, 135.0),
				vPuTP0HddhC("PL2", PartPlane.XY, 140.0, 10.0, ThicknessSide.Center, -135.0, 5.0, 135.0, 150.0),
				vPuTP0HddhC("PL3", PartPlane.XY, -140.0, 10.0, ThicknessSide.Center, -135.0, 5.0, 135.0, 150.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.YZ, 4.0, 20.0, ThicknessSide.Positive, 210.0, 0.0, "0", "2*85") }
		};
	}

	public static ConnectionModel t8lTPqtSuxx()
	{
		return new ConnectionModel
		{
			Name = "LK-08-DAM-PHU-DAM-CHINH",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = 0.0,
					StartY = -700.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 700.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 6.5,
					Tf = 9.0,
					StartX = 110.0,
					StartY = 0.0,
					StartZ = 75.0,
					EndX = 1250.0,
					EndY = 0.0,
					EndZ = 75.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.XZ, 3.25, 10.0, ThicknessSide.Positive, 4.5, -45.0, 195.0, 195.0) },
			Bolts = { JwmTPfChS1G("B1", PartPlane.XZ, 4.0, 20.0, ThicknessSide.Positive, 150.0, 75.0, "0", "2*75") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 6.0,
					Start = new V3(4.5, 13.25, -45.0),
					End = new V3(4.5, 13.25, 195.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel NeyTPgv4tQm()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-09-GOI-DO-CONG-XON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -750.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 750.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 165.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1350.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, -175.0, 16.0, ThicknessSide.Negative, 150.0, -100.0, 310.0, 100.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (150.0, -191.0), (300.0, -191.0), (150.0, -350.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XY, 175.0, 10.0, ThicknessSide.Positive, 150.0, -75.0, 255.0, 75.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -175.0, 20.0, ThicknessSide.Negative, 235.0, 0.0, "0", "90"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 175.0, 16.0, ThicknessSide.Positive, 210.0, 0.0, "0", "90"));
		return connectionModel;
	}

	public static ConnectionModel zEiTPawiJOI()
	{
		return new ConnectionModel
		{
			Name = "LK-10-DAM-PHU-BANG-MAT",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 500.0,
					B = 200.0,
					Tw = 10.0,
					Tf = 16.0,
					StartX = 0.0,
					StartY = -750.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 750.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = 110.0,
					StartY = 0.0,
					StartZ = 55.0,
					EndX = 1300.0,
					EndY = 0.0,
					EndZ = 55.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, 3.5, 10.0, ThicknessSide.Positive, 5.0, -90.0, 210.0, 200.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, -100.0, -234.0, -5.0, 234.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.XZ, 4.0, 20.0, ThicknessSide.Positive, 160.0, 55.0, "0", "3*75") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 6.0,
					Start = new V3(5.0, 13.5, -90.0),
					End = new V3(5.0, 13.5, 200.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel g5DTPK7FQhl()
	{
		return new ConnectionModel
		{
			Name = "LK-11-DAM-PHU-2-PHIA",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = 0.0,
					StartY = -750.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 750.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 6.5,
					Tf = 9.0,
					StartX = 110.0,
					StartY = 0.0,
					StartZ = 60.0,
					EndX = 1250.0,
					EndY = 0.0,
					EndZ = 60.0
				},
				new MemberPart
				{
					Name = "DP2",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 6.5,
					Tf = 9.0,
					StartX = -110.0,
					StartY = 0.0,
					StartZ = 60.0,
					EndX = -1250.0,
					EndY = 0.0,
					EndZ = 60.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, 3.25, 10.0, ThicknessSide.Positive, 4.5, -60.0, 195.0, 180.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 3.25, 10.0, ThicknessSide.Positive, -195.0, -60.0, -4.5, 180.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XZ, 4.0, 20.0, ThicknessSide.Positive, 150.0, 60.0, "0", "2*75"),
				JwmTPfChS1G("B2", PartPlane.XZ, 4.0, 20.0, ThicknessSide.Positive, -150.0, 60.0, "0", "2*75")
			}
		};
	}

	public static ConnectionModel zAeTPE7uNHg()
	{
		return new ConnectionModel
		{
			Name = "LK-12-DAM-PHU-KEP-GOC",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = 0.0,
					StartY = -750.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 750.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = 15.0,
					StartY = 0.0,
					StartZ = 40.0,
					EndX = 1250.0,
					EndY = 0.0,
					EndZ = 40.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, 3.5, 10.0, ThicknessSide.Positive, 14.5, -90.0, 115.0, 170.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, -3.5, 10.0, ThicknessSide.Negative, 14.5, -90.0, 115.0, 170.0),
				vPuTP0HddhC("PL3", PartPlane.YZ, 4.5, 10.0, ThicknessSide.Positive, 3.5, -90.0, 105.0, 170.0),
				vPuTP0HddhC("PL4", PartPlane.YZ, 4.5, 10.0, ThicknessSide.Positive, -105.0, -90.0, -3.5, 170.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 65.0, 40.0, "0", "2*80"),
				JwmTPfChS1G("B2", PartPlane.YZ, 5.0, 20.0, ThicknessSide.Positive, 0.0, 40.0, "120", "2*80")
			}
		};
	}

	public static ConnectionModel AgmTP4tfRy5()
	{
		return new ConnectionModel
		{
			Name = "LK-13-DAM-PHU-GAC-DINH",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 0.0,
					StartY = -750.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 750.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 250.0,
					B = 150.0,
					Tw = 6.0,
					Tf = 9.0,
					StartX = -750.0,
					StartY = 0.0,
					StartZ = 325.0,
					EndX = 750.0,
					EndY = 0.0,
					EndZ = 325.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, 4.0, -187.0, 98.0, 187.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, -98.0, -187.0, -4.0, 187.0),
				vPuTP0HddhC("PL3", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, 3.0, 209.0, 73.0, 441.0),
				vPuTP0HddhC("PL4", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, -73.0, 209.0, -3.0, 441.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.XY, 200.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "100", "90") }
		};
	}

	public static ConnectionModel byLTPoHxfxL()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-10-NOI-DAM-MAT-BICH"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = -1100.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = -20.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D2",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = 20.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1100.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Negative, -100.0, -290.0, 100.0, 290.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Positive, -100.0, -290.0, 100.0, 290.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (-20.0, 200.0), (-20.0, 285.0), (-120.0, 200.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (20.0, 200.0), (120.0, 200.0), (20.0, 285.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (-20.0, -200.0), (-120.0, -200.0), (-20.0, -285.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL6", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (20.0, -200.0), (20.0, -285.0), (120.0, -200.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "120", "95 280 95"));
		return connectionModel;
	}

	public static ConnectionModel bHsTPkQLI73()
	{
		return new ConnectionModel
		{
			Name = "LK-11-NOI-DAM-BAN-OP",
			Members = 
			{
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -1100.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -5.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "D2",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 5.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1100.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, 200.0, 12.0, ThicknessSide.Positive, -250.0, -95.0, 250.0, 95.0),
				vPuTP0HddhC("PL2", PartPlane.XY, -200.0, 12.0, ThicknessSide.Negative, -250.0, -95.0, 250.0, 95.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 4.0, 8.0, ThicknessSide.Positive, -180.0, -140.0, 180.0, 140.0),
				vPuTP0HddhC("PL4", PartPlane.XZ, -4.0, 8.0, ThicknessSide.Negative, -180.0, -140.0, 180.0, 140.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XY, 200.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "75 75 100 75 75", "100"),
				JwmTPfChS1G("B2", PartPlane.XY, -200.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "75 75 100 75 75", "100"),
				JwmTPfChS1G("B3", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "70 90 70", "2*90")
			}
		};
	}

	public static ConnectionModel WcmTPA9DEok()
	{
		return new ConnectionModel
		{
			Name = "LK-12-NOI-COT-BAN-OP",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -1000.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = -5.0
				},
				new MemberPart
				{
					Name = "C2",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = 5.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 1000.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 14.0, ThicknessSide.Positive, -140.0, -250.0, 140.0, 250.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, -150.0, 14.0, ThicknessSide.Negative, -140.0, -250.0, 140.0, 250.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 5.0, 10.0, ThicknessSide.Positive, -95.0, -180.0, 95.0, 180.0),
				vPuTP0HddhC("PL4", PartPlane.XZ, -5.0, 10.0, ThicknessSide.Negative, -95.0, -180.0, 95.0, 180.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, 150.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "140", "75 75 100 75 75"),
				JwmTPfChS1G("B2", PartPlane.YZ, -150.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "140", "75 75 100 75 75"),
				JwmTPfChS1G("B3", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "90", "70 90 70")
			}
		};
	}

	public static ConnectionModel RPcTPFp9uXB()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-13-NOI-COT-MAT-BICH"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -1000.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = -20.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C2",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 20.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1000.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Negative, -220.0, -220.0, 220.0, 220.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -220.0, -220.0, 220.0, 220.0));
		double[] array = new double[2] { -100.0, 100.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (150.0, 20.0), (215.0, 20.0), (150.0, 140.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (-150.0, 20.0), (-150.0, 140.0), (-215.0, 20.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (150.0, -20.0), (150.0, -140.0), (215.0, -20.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (-150.0, -20.0), (-215.0, -20.0), (-150.0, -140.0)));
		}
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 0.0, 22.0, ThicknessSide.Positive, 0.0, 0.0, "360", "2*100"));
		return connectionModel;
	}

	public static ConnectionModel g2NTPYGuhpE()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-14-DINH-KEO-MAI"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "K1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = -1100.0,
			StartY = 0.0,
			StartZ = -180.0,
			EndX = -18.0,
			EndY = 0.0,
			EndZ = 0.0,
			EndCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "K2",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 18.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1100.0,
			EndY = 0.0,
			EndZ = -180.0,
			StartCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 0.0, 18.0, ThicknessSide.Negative, -90.0, -305.0, 90.0, 180.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 18.0, ThicknessSide.Positive, -90.0, -305.0, 90.0, 180.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (-18.0, -177.4), (-18.0, -305.0), (-180.0, -204.4)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (18.0, -177.4), (180.0, -204.4), (18.0, -305.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Negative, 0.0, -60.0, "100", "90 190 90"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(-18.0, 3.5, -160.0),
			End = new V3(-18.0, 3.5, 160.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 6.0,
			Start = new V3(18.0, 3.5, -160.0),
			End = new V3(18.0, 3.5, 160.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel D8MTPd8TWpA()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-19-CHAN-COT-KHOP",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = 25.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 1000.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -220.0, -220.0, 220.0, 220.0) },
			Bolts = { cGjTPINBncU("B1", 25.0, 24.0, 0.0, 0.0, "150", "320") }
		};
		RfBTPyuI7oA(connectionModel, 300.0, 300.0, 10.0, 15.0, 25.0);
		return connectionModel;
	}

	public static ConnectionModel sPkTPp2XtQM()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-20-CHAN-COT-SUON-BUNG"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 250.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1000.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -210.0, -200.0, 210.0, 200.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (4.5, 25.0), (185.0, 25.0), (185.0, 80.0), (4.5, 220.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (-4.5, 25.0), (-4.5, 220.0), (-185.0, 80.0), (-185.0, 25.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 25.0, 24.0, 0.0, 0.0, "150", "240"));
		RfBTPyuI7oA(connectionModel, 300.0, 250.0, 9.0, 14.0, 25.0);
		return connectionModel;
	}

	public static ConnectionModel IfwTPtqgJWx()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-21-CHAN-COT-NGAM"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 30.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1100.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 30.0, ThicknessSide.Positive, -290.0, -250.0, 290.0, 250.0));
		double[] array = new double[2] { -110.0, 110.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, (175.0, 30.0), (280.0, 30.0), (280.0, 90.0), (175.0, 250.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, (-175.0, 30.0), (-175.0, 250.0), (-280.0, 90.0), (-280.0, 30.0)));
		}
		connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (5.0, 30.0), (240.0, 30.0), (240.0, 90.0), (5.0, 250.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (-5.0, 30.0), (-5.0, 250.0), (-240.0, 90.0), (-240.0, 30.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 30.0, 24.0, 0.0, 0.0, "460", "110 140 110", 240.0, 85.0));
		RfBTPyuI7oA(connectionModel, 350.0, 300.0, 10.0, 16.0, 30.0);
		return connectionModel;
	}

	public static ConnectionModel wUDTPzEvhvX()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-22-CHAN-COT-HOP-SUON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 30.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1150.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 30.0, ThicknessSide.Positive, -300.0, -240.0, 300.0, 240.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 280.0, 14.0, ThicknessSide.Negative, -160.0, 30.0, 160.0, 290.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, -280.0, 14.0, ThicknessSide.Positive, -160.0, 30.0, 160.0, 290.0));
		double[] array = new double[2] { -140.0, 140.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, 175.0, 30.0, 266.0, 290.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, -266.0, 30.0, -175.0, 290.0));
		}
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 30.0, 27.0, 0.0, 0.0, "440", "2*110", 260.0, 90.0));
		RfBTPyuI7oA(connectionModel, 350.0, 300.0, 10.0, 16.0, 30.0);
		return connectionModel;
	}

	public static ConnectionModel ANpTRVKSAJJ()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-23-CHAN-COT-HOP"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.Box,
			H = 250.0,
			B = 250.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1000.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -240.0, -240.0, 240.0, 240.0));
		double[] array = new double[2] { -75.0, 75.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (125.0, 25.0), (230.0, 25.0), (125.0, 200.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 10.0, ThicknessSide.Center, (-125.0, 25.0), (-125.0, 200.0), (-230.0, 25.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, double_, 10.0, ThicknessSide.Center, (125.0, 25.0), (230.0, 25.0), (125.0, 200.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, double_, 10.0, ThicknessSide.Center, (-125.0, 25.0), (-125.0, 200.0), (-230.0, 25.0)));
		}
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 25.0, 24.0, 0.0, 0.0, "360", "2*150"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-125.0, -125.0, 25.0),
			End = new V3(-125.0, 125.0, 25.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitX
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(125.0, -125.0, 25.0),
			End = new V3(125.0, 125.0, 25.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitX
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W3",
			Size = 8.0,
			Start = new V3(-125.0, -125.0, 25.0),
			End = new V3(125.0, -125.0, 25.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W4",
			Size = 8.0,
			Start = new V3(-125.0, 125.0, 25.0),
			End = new V3(125.0, 125.0, 25.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel YjgTRnaIMdl()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-18-BAN-MA-GIANG"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -600.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 950.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 166.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1300.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G1",
			Profile = ProfileKind.Channel,
			H = 180.0,
			B = 70.0,
			Tw = 7.0,
			Tf = 10.0,
			StartX = 290.0,
			StartY = 6.0,
			StartZ = 270.0,
			EndX = 1100.0,
			EndY = 6.0,
			EndZ = 880.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 16.0, ThicknessSide.Positive, -90.0, -175.0, 90.0, 175.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (150.0, 175.0), (500.0, 175.0), (500.0, 320.0), (310.0, 460.0), (150.0, 460.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "100", "2*100"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 360.0, 320.0, "90", "70"));
		return connectionModel;
	}

	public static ConnectionModel WgZTRs2Oux7()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-19-GIANG-CHU-X"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G1",
			Profile = ProfileKind.Angle,
			H = 100.0,
			B = 100.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = -750.0,
			StartY = 6.0,
			StartZ = -500.0,
			EndX = 750.0,
			EndY = 6.0,
			EndZ = 500.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G2",
			Profile = ProfileKind.Angle,
			H = 100.0,
			B = 100.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = -750.0,
			StartY = 6.0,
			StartZ = 500.0,
			EndX = -120.0,
			EndY = 6.0,
			EndZ = 80.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G3",
			Profile = ProfileKind.Angle,
			H = 100.0,
			B = 100.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = 120.0,
			StartY = 6.0,
			StartZ = -80.0,
			EndX = 750.0,
			EndY = 6.0,
			EndZ = -500.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-280.0, -120.0), (-140.0, -220.0), (280.0, -220.0), (280.0, 120.0), (140.0, 220.0), (-280.0, 220.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "140", "90"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, -190.0, 130.0, "70", "50"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 190.0, -130.0, "70", "50"));
		return connectionModel;
	}

	public static ConnectionModel tJbTRHsk1VV()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-20-NUT-DAN-THEP"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.Box,
			H = 150.0,
			B = 150.0,
			Tw = 8.0,
			Tf = 8.0,
			StartX = -850.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 850.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TD1",
			Profile = ProfileKind.Box,
			H = 100.0,
			B = 100.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 110.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 800.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TX1",
			Profile = ProfileKind.Box,
			H = 100.0,
			B = 100.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = -140.0,
			StartY = 0.0,
			StartZ = 140.0,
			EndX = -720.0,
			EndY = 0.0,
			EndZ = 720.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TX2",
			Profile = ProfileKind.Box,
			H = 100.0,
			B = 100.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 140.0,
			StartY = 0.0,
			StartZ = 140.0,
			EndX = 720.0,
			EndY = 0.0,
			EndZ = 720.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 75.0, 12.0, ThicknessSide.Positive, (-360.0, -60.0), (360.0, -60.0), (360.0, 80.0), (200.0, 320.0), (-200.0, 320.0), (-360.0, 80.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, -75.0, 12.0, ThicknessSide.Negative, (-360.0, -60.0), (360.0, -60.0), (360.0, 80.0), (200.0, 320.0), (-200.0, 320.0), (-360.0, 80.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 75.0, 20.0, ThicknessSide.Positive, 0.0, 210.0, "0", "80"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 75.0, 20.0, ThicknessSide.Positive, -200.0, 200.0, "70", "70"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XZ, 75.0, 20.0, ThicknessSide.Positive, 200.0, 200.0, "70", "70"));
		return connectionModel;
	}

	public static ConnectionModel VY4TRUkAmBH()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-27-NACH-KEO-HAUNCH"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 250.0,
			Tw = 8.0,
			Tf = 14.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -900.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 320.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "K1",
			Profile = ProfileKind.I,
			H = 360.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 195.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1350.0,
			EndY = 0.0,
			EndZ = 200.0,
			StartCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 175.0, 20.0, ThicknessSide.Positive, -110.0, -440.0, 110.0, 260.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 8.0, ThicknessSide.Center, (195.0, -180.0), (680.0, -100.0), (195.0, -410.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (195.0, -410.0), (680.0, -100.0), (680.0, -114.0), (195.0, -424.0)));
		double[] array = new double[3] { 180.0, -180.0, -410.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, -161.0, -115.0, 161.0, -4.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, -161.0, 4.0, 161.0, 115.0));
		}
		connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, 320.0, 14.0, ThicknessSide.Positive, -175.0, -125.0, 175.0, 125.0));
		connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, 50.0, 10.0, ThicknessSide.Positive, (-161.0, -180.0), (-145.0, -180.0), (161.0, 180.0), (145.0, 180.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 180.0, 22.0, ThicknessSide.Positive, 0.0, -90.0, "110", "120 140 140 120"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(195.0, -100.0, 180.0),
			End = new V3(195.0, 100.0, 180.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(195.0, -100.0, -410.0),
			End = new V3(195.0, 100.0, -410.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel CJgTRLvSum5()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-28-KEO-GAC-DINH-COT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 250.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "K1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = -220.0,
			StartY = 0.0,
			StartZ = 215.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 215.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -210.0, -135.0, 210.0, 135.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 20.0, 20.0, ThicknessSide.Positive, -210.0, -135.0, 210.0, 135.0));
		double[] array = new double[2] { -144.0, 144.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.YZ, double_, 10.0, ThicknessSide.Center, -96.0, 52.0, -4.0, 378.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.YZ, double_, 10.0, ThicknessSide.Center, 4.0, 52.0, 96.0, 378.0));
		}
		connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (150.0, 0.0), (210.0, 0.0), (150.0, -150.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, (-150.0, 0.0), (-150.0, -150.0), (-210.0, 0.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 20.0, 22.0, ThicknessSide.Positive, 0.0, 0.0, "100 180 100", "170"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-150.0, -125.0, 0.0),
			End = new V3(-150.0, 125.0, 0.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitX
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(150.0, -125.0, 0.0),
			End = new V3(150.0, 125.0, 0.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitX
		});
		return connectionModel;
	}

	public static ConnectionModel oZoTRCPJndc()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-29-VAI-COT-CAU-TRUC"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -800.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 800.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 180.0, 20.0, ThicknessSide.Positive, 200.0, -140.0, 560.0, 140.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (200.0, -220.0), (200.0, 180.0), (540.0, 180.0), (540.0, 60.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 540.0, 14.0, ThicknessSide.Positive, -110.0, 60.0, 110.0, 180.0));
		double[] array = new double[2] { 190.0, -220.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 14.0, ThicknessSide.Center, -184.0, -140.0, 184.0, -5.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 14.0, ThicknessSide.Center, -184.0, 5.0, 184.0, 140.0));
		}
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 190.0, 24.0, ThicknessSide.Positive, 390.0, 0.0, "0", "160"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(200.0, -140.0, 180.0),
			End = new V3(200.0, 140.0, 180.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(200.0, 0.0, -220.0),
			End = new V3(200.0, 0.0, 180.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel UHQTRiDsnf5()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-30-DAM-HOP-COT-H"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -750.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 750.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.Box,
			H = 300.0,
			B = 200.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = 195.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1200.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 175.0, 20.0, ThicknessSide.Positive, -120.0, -240.0, 120.0, 240.0));
		double[] array = new double[2] { -145.0, 145.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, -159.0, -140.0, 159.0, -5.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, -159.0, 5.0, 159.0, 140.0));
		}
		connectionModel.Plates.Add(LFFTP2iAnxA("PL6", PartPlane.XZ, -95.0, 10.0, ThicknessSide.Center, (195.0, 150.0), (315.0, 150.0), (195.0, 230.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL7", PartPlane.XZ, 95.0, 10.0, ThicknessSide.Center, (195.0, 150.0), (315.0, 150.0), (195.0, 230.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL8", PartPlane.XZ, -95.0, 10.0, ThicknessSide.Center, (195.0, -150.0), (195.0, -230.0), (315.0, -150.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL9", PartPlane.XZ, 95.0, 10.0, ThicknessSide.Center, (195.0, -150.0), (195.0, -230.0), (315.0, -150.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 180.0, 22.0, ThicknessSide.Positive, 0.0, 0.0, "130", "95 190 95"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(195.0, -100.0, 150.0),
			End = new V3(195.0, 100.0, 150.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(195.0, -100.0, -150.0),
			End = new V3(195.0, 100.0, -150.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel PIfTReQ64TT()
	{
		return new ConnectionModel
		{
			Name = "LK-31-BAN-CHU-T-6BL",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 300.0,
					Tw = 10.0,
					Tf = 15.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -700.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 700.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 180.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1200.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 150.0, 14.0, ThicknessSide.Positive, -90.0, -150.0, 90.0, 150.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 4.0, 10.0, ThicknessSide.Positive, 164.0, -150.0, 265.0, 150.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "110", "2*90"),
				JwmTPfChS1G("B2", PartPlane.XZ, 4.0, 20.0, ThicknessSide.Positive, 215.0, 0.0, "0", "2*90")
			},
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(164.0, 4.0, -150.0),
					End = new V3(164.0, 4.0, 150.0),
					Leg1Dir = -V3.UnitX,
					Leg2Dir = V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel qERTRlEHfe7()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-32-DAM-PHU-XIEN-45"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DC1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = 0.0,
			StartY = -650.0,
			StartZ = 0.0,
			EndX = 0.0,
			EndY = 650.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DP1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 150.0,
			Tw = 6.5,
			Tf = 9.0,
			StartX = 110.0,
			StartY = 110.0,
			StartZ = 60.0,
			EndX = 850.0,
			EndY = 850.0,
			EndZ = 60.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XY, -90.0, 12.0, ThicknessSide.Negative, (4.5, -60.0), (200.0, -60.0), (240.0, 240.0), (4.5, 240.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 4.5, 12.0, ThicknessSide.Positive, -90.0, -180.0, 240.0, 180.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -90.0, 20.0, ThicknessSide.Negative, 140.0, 140.0, "60", "60"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(4.5, -90.0, -180.0),
			End = new V3(4.5, -90.0, 180.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(4.5, 240.0, -180.0),
			End = new V3(4.5, 240.0, 180.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel uVETRMcBuJj()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-33-XA-GO-CON-BO"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "K1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 180.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = -650.0,
			StartY = 0.0,
			StartZ = -175.0,
			EndX = 650.0,
			EndY = 0.0,
			EndZ = -175.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 70.0,
			Tw = 2.5,
			Tf = 2.5,
			StartX = 0.0,
			StartY = -650.0,
			StartZ = 105.0,
			EndX = 0.0,
			EndY = 260.0,
			EndZ = 105.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG2",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 70.0,
			Tw = 2.5,
			Tf = 2.5,
			StartX = 6.0,
			StartY = -260.0,
			StartZ = 105.0,
			EndX = 6.0,
			EndY = 650.0,
			EndZ = 105.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -35.0, 8.0, ThicknessSide.Negative, -80.0, 0.0, 80.0, 185.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 6.0, ThicknessSide.Center, (-43.0, 0.0), (-115.0, 0.0), (-43.0, 140.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, -35.0, 16.0, ThicknessSide.Positive, 0.0, 105.0, "90", "90"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(-35.0, -80.0, 0.0),
			End = new V3(-35.0, 80.0, 0.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel KedTR9QBpVE()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-34-BAN-BICH-BUNG-COT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 16.0,
			Roll = 90.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -750.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 750.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 21.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 5.0, 16.0, ThicknessSide.Positive, -100.0, -230.0, 100.0, 230.0));
		double[] array = new double[2] { -169.0, 169.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, 5.0, -159.0, 150.0, 159.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XY, double_, 12.0, ThicknessSide.Center, -150.0, -159.0, -5.0, 159.0));
		}
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 5.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "100", "90 150 90"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(21.0, -87.0, 175.0),
			End = new V3(21.0, 87.0, 175.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(21.0, -87.0, -175.0),
			End = new V3(21.0, 87.0, -175.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel zDGTRxR7FBT()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-35-CHAN-COT-ONG-TRON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.Pipe,
			H = 325.0,
			B = 325.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1050.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -260.0, -260.0, 260.0, 260.0));
		double[] array = new double[2] { -55.0, 55.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, (152.0, 25.0), (245.0, 25.0), (152.0, 220.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.XZ, double_, 12.0, ThicknessSide.Center, (-152.0, 25.0), (-152.0, 220.0), (-245.0, 25.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, double_, 12.0, ThicknessSide.Center, (152.0, 25.0), (245.0, 25.0), (152.0, 220.0)));
			connectionModel.Plates.Add(LFFTP2iAnxA(connectionModel.NextName("PL"), PartPlane.YZ, double_, 12.0, ThicknessSide.Center, (-152.0, 25.0), (-152.0, 220.0), (-245.0, 25.0)));
		}
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 25.0, 24.0, 0.0, 0.0, "400", "2*170", 230.0, 85.0));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-162.0, 0.0, 25.0),
			End = new V3(162.0, 0.0, 25.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel ORsTRm5nPao()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-36-CHAN-COT-CHOT-CAT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 250.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 950.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "SK1",
			Profile = ProfileKind.I,
			H = 160.0,
			B = 120.0,
			Tw = 8.0,
			Tf = 10.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -180.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -230.0, -190.0, 230.0, 190.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (150.0, 25.0), (220.0, 25.0), (150.0, 180.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-150.0, 25.0), (-150.0, 180.0), (-220.0, 25.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 25.0, 24.0, 0.0, 0.0, "340", "260", 240.0, 85.0));
		RfBTPyuI7oA(connectionModel, 300.0, 250.0, 8.0, 12.0, 25.0);
		return connectionModel;
	}

	public static ConnectionModel kGdTRjPCr9q()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-37-CHAN-COT-GHE-NEO"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 18.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 32.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1100.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 32.0, ThicknessSide.Positive, -320.0, -240.0, 320.0, 240.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 220.0, 24.0, ThicknessSide.Positive, 200.0, -180.0, 310.0, 180.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XY, 220.0, 24.0, ThicknessSide.Positive, -310.0, -180.0, -200.0, 180.0));
		double[] array = new double[3] { -160.0, 0.0, 160.0 };
		foreach (double double_ in array)
		{
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XZ, double_, 14.0, ThicknessSide.Center, 200.0, 32.0, 310.0, 220.0));
			connectionModel.Plates.Add(vPuTP0HddhC(connectionModel.NextName("PL"), PartPlane.XZ, double_, 14.0, ThicknessSide.Center, -310.0, 32.0, -200.0, 220.0));
		}
		connectionModel.Bolts.Add(cGjTPINBncU("B1", 244.0, 30.0, 0.0, 0.0, "510", "3*95", 450.0, 100.0));
		RfBTPyuI7oA(connectionModel, 400.0, 300.0, 12.0, 18.0, 32.0, 10.0);
		return connectionModel;
	}

	public static ConnectionModel EBaTRNM8sEs()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-38-GIANG-CHEVRON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = -900.0,
			StartY = 0.0,
			StartZ = 200.0,
			EndX = 900.0,
			EndY = 0.0,
			EndZ = 200.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G1",
			Profile = ProfileKind.Box,
			H = 140.0,
			B = 140.0,
			Tw = 8.0,
			Tf = 8.0,
			StartX = -130.0,
			StartY = 0.0,
			StartZ = -110.0,
			EndX = -780.0,
			EndY = 0.0,
			EndZ = -760.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G2",
			Profile = ProfileKind.Box,
			H = 140.0,
			B = 140.0,
			Tw = 8.0,
			Tf = 8.0,
			StartX = 130.0,
			StartY = 0.0,
			StartZ = -110.0,
			EndX = 780.0,
			EndY = 0.0,
			EndZ = -760.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (-340.0, 0.0), (340.0, 0.0), (340.0, -140.0), (160.0, -320.0), (-160.0, -320.0), (-340.0, -140.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, -96.0, 13.0, -4.0, 387.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, 4.0, 13.0, 96.0, 387.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, -200.0, -180.0, "70", "70"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 0.0, 20.0, ThicknessSide.Positive, 200.0, -180.0, "70", "70"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-340.0, 0.0, 0.0),
			End = new V3(340.0, 0.0, 0.0),
			Leg1Dir = -V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel Tx4TRcj0qa2()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-39-GIANG-ONG-TRON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -550.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 950.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "G1",
			Profile = ProfileKind.Pipe,
			H = 140.0,
			B = 140.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 340.0,
			StartY = 0.0,
			StartZ = 220.0,
			EndX = 1100.0,
			EndY = 0.0,
			EndZ = 750.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (150.0, -40.0), (420.0, -40.0), (420.0, 180.0), (260.0, 320.0), (150.0, 320.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XZ, 14.0, 14.0, ThicknessSide.Positive, 230.0, 80.0, 480.0, 260.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 14.0, 20.0, ThicknessSide.Positive, 315.0, 165.0, "2*65", "75"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(150.0, 0.0, -40.0),
			End = new V3(150.0, 0.0, 320.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel S1bTRTpWsSA()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-40-NUT-DAN-HOP-RHS"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.Box,
			H = 160.0,
			B = 160.0,
			Tw = 8.0,
			Tf = 8.0,
			StartX = -850.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 850.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TX1",
			Profile = ProfileKind.Box,
			H = 120.0,
			B = 120.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = -90.0,
			StartY = 0.0,
			StartZ = 80.0,
			EndX = -680.0,
			EndY = 0.0,
			EndZ = 670.0,
			StartCut = MemberEndCut.HorizontalXY
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TX2",
			Profile = ProfileKind.Box,
			H = 120.0,
			B = 120.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 90.0,
			StartY = 0.0,
			StartZ = 80.0,
			EndX = 680.0,
			EndY = 0.0,
			EndZ = 670.0,
			StartCut = MemberEndCut.HorizontalXY
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 80.0, 10.0, ThicknessSide.Positive, (-280.0, -50.0), (280.0, -50.0), (320.0, 160.0), (-320.0, 160.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, -80.0, 10.0, ThicknessSide.Negative, (-280.0, -50.0), (280.0, -50.0), (320.0, 160.0), (-320.0, 160.0)));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(-280.0, 80.0, -50.0),
			End = new V3(280.0, 80.0, -50.0),
			Leg1Dir = V3.UnitY,
			Leg2Dir = -V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 6.0,
			Start = new V3(-280.0, -80.0, -50.0),
			End = new V3(280.0, -80.0, -50.0),
			Leg1Dir = -V3.UnitY,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel D5UTR3ARdaq()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-41-CHAN-COT-KHOP-2BL-TRONG",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 250.0,
					B = 250.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = 20.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 1000.0
				}
			},
			Plates = { vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -150.0, -150.0, 150.0, 150.0) },
			Bolts = { cGjTPINBncU("AB1", 20.0, 20.0, 0.0, 0.0, "0", "120", 220.0, 75.0) }
		};
		RfBTPyuI7oA(connectionModel, 250.0, 250.0, 9.0, 14.0, 20.0);
		return connectionModel;
	}

	public static ConnectionModel eKBTRZUKX4f()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-42-CHAN-COT-BIEN-LECH-TAM"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1050.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -170.0, -240.0, 350.0, 240.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, -110.0, 14.0, ThicknessSide.Center, (150.0, 25.0), (330.0, 25.0), (330.0, 80.0), (150.0, 260.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 110.0, 14.0, ThicknessSide.Center, (150.0, 25.0), (330.0, 25.0), (330.0, 80.0), (150.0, 260.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, -220.0, 25.0, -5.0, 220.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, 5.0, 25.0, 220.0, 220.0));
		connectionModel.Bolts.Add(cGjTPINBncU("AB1", 25.0, 24.0, 90.0, 0.0, "180 180", "340", 260.0, 85.0));
		RfBTPyuI7oA(connectionModel, 300.0, 300.0, 10.0, 15.0, 25.0);
		return connectionModel;
	}

	public static ConnectionModel ln2TRPt1Psb()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-43-CHAN-COT-GOC-2-PHUONG"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 25.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1050.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 25.0, ThicknessSide.Positive, -170.0, -170.0, 330.0, 330.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, -90.0, 14.0, ThicknessSide.Center, (150.0, 25.0), (310.0, 25.0), (150.0, 240.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 90.0, 14.0, ThicknessSide.Center, (150.0, 25.0), (310.0, 25.0), (150.0, 240.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.YZ, 0.0, 14.0, ThicknessSide.Center, (5.0, 25.0), (310.0, 25.0), (150.0, 240.0), (5.0, 240.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("AB1", 25.0, 24.0, 150.0, 80.0, "180", "170 170", 260.0, 85.0));
		RfBTPyuI7oA(connectionModel, 300.0, 300.0, 10.0, 15.0, 25.0);
		return connectionModel;
	}

	public static ConnectionModel CHwTRRmCHwu()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-44-CHAN-COT-NANG-12BL-O-CO"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 400.0,
			Tw = 14.0,
			Tf = 22.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 36.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 1200.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 36.0, ThicknessSide.Positive, -380.0, -380.0, 380.0, 380.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, -200.0, 16.0, ThicknessSide.Negative, -360.0, 36.0, 360.0, 320.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 200.0, 16.0, ThicknessSide.Positive, -360.0, 36.0, 360.0, 320.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, -140.0, 16.0, ThicknessSide.Center, (216.0, 36.0), (360.0, 36.0), (360.0, 120.0), (216.0, 320.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.XZ, 140.0, 16.0, ThicknessSide.Center, (216.0, 36.0), (360.0, 36.0), (360.0, 120.0), (216.0, 320.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL6", PartPlane.XZ, -140.0, 16.0, ThicknessSide.Center, (-360.0, 36.0), (-216.0, 36.0), (-216.0, 320.0), (-360.0, 120.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL7", PartPlane.XZ, 140.0, 16.0, ThicknessSide.Center, (-360.0, 36.0), (-216.0, 36.0), (-216.0, 320.0), (-360.0, 120.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL8", PartPlane.YZ, 0.0, 16.0, ThicknessSide.Center, (7.0, 36.0), (360.0, 36.0), (200.0, 320.0), (7.0, 320.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL9", PartPlane.YZ, 0.0, 16.0, ThicknessSide.Center, (-360.0, 36.0), (-7.0, 36.0), (-7.0, 320.0), (-200.0, 320.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("AB1", 36.0, 30.0, 0.0, 0.0, "580", "180 220 180", 340.0, 100.0));
		connectionModel.Bolts.Add(cGjTPINBncU("AB2", 36.0, 30.0, 0.0, 0.0, "180", "580", 340.0, 100.0));
		RfBTPyuI7oA(connectionModel, 400.0, 400.0, 14.0, 22.0, 36.0, 12.0);
		return connectionModel;
	}

	public static ConnectionModel DsQTRJ42WUR()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-45-CHAN-COT-2C-GHEP-HOP"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1A",
			Profile = ProfileKind.Channel,
			H = 250.0,
			B = 90.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = -50.0,
			StartZ = 22.0,
			EndX = 0.0,
			EndY = -50.0,
			EndZ = 1000.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1B",
			Profile = ProfileKind.Channel,
			H = 250.0,
			B = 90.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 50.0,
			StartZ = 22.0,
			EndX = 0.0,
			EndY = 50.0,
			EndZ = 1000.0,
			Roll = 180.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 22.0, ThicknessSide.Positive, -210.0, -190.0, 210.0, 190.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (125.0, 22.0), (195.0, 22.0), (125.0, 190.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-195.0, 22.0), (-125.0, 22.0), (-125.0, 190.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (95.0, 22.0), (175.0, 22.0), (95.0, 190.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (-175.0, 22.0), (-95.0, 22.0), (-95.0, 190.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("AB1", 22.0, 22.0, 0.0, 0.0, "300", "260", 240.0));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-125.0, -95.0, 22.0),
			End = new V3(125.0, -95.0, 22.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(-125.0, 95.0, 22.0),
			End = new V3(125.0, 95.0, 22.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel ahjTRDkt5Ul()
	{
		return new ConnectionModel
		{
			Name = "LK-46-NUT-KHUNG-4-HUONG",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 350.0,
					Tw = 12.0,
					Tf = 19.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -900.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 900.0
				},
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 195.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1250.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DC2",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -195.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -1250.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = 90.0,
					StartZ = 50.0,
					EndX = 0.0,
					EndY = 1150.0,
					EndZ = 50.0
				},
				new MemberPart
				{
					Name = "DP2",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = -90.0,
					StartZ = 50.0,
					EndX = 0.0,
					EndY = -1150.0,
					EndZ = 50.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 175.0, 20.0, ThicknessSide.Positive, -100.0, -260.0, 100.0, 260.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, -175.0, 20.0, ThicknessSide.Negative, -100.0, -260.0, 100.0, 260.0),
				vPuTP0HddhC("PL3", PartPlane.XY, 193.5, 14.0, ThicknessSide.Center, -156.0, 6.0, 156.0, 175.0),
				vPuTP0HddhC("PL4", PartPlane.XY, 193.5, 14.0, ThicknessSide.Center, -156.0, -175.0, 156.0, -6.0),
				vPuTP0HddhC("PL5", PartPlane.XY, -193.5, 14.0, ThicknessSide.Center, -156.0, 6.0, 156.0, 175.0),
				vPuTP0HddhC("PL6", PartPlane.XY, -193.5, 14.0, ThicknessSide.Center, -156.0, -175.0, 156.0, -6.0),
				vPuTP0HddhC("PL7", PartPlane.YZ, 4.0, 10.0, ThicknessSide.Positive, 6.0, -60.0, 200.0, 160.0),
				vPuTP0HddhC("PL8", PartPlane.YZ, 4.0, 10.0, ThicknessSide.Positive, -200.0, -60.0, -6.0, 160.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, 180.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "120", "90 270 90"),
				JwmTPfChS1G("B2", PartPlane.YZ, -180.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "120", "90 270 90"),
				JwmTPfChS1G("B3", PartPlane.YZ, 6.0, 20.0, ThicknessSide.Positive, 140.0, 50.0, "0", "2*70"),
				JwmTPfChS1G("B4", PartPlane.YZ, 6.0, 20.0, ThicknessSide.Positive, -140.0, 50.0, "0", "2*70")
			},
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(195.0, -100.0, 200.0),
					End = new V3(195.0, 100.0, 200.0),
					Leg1Dir = -V3.UnitX,
					Leg2Dir = V3.UnitZ
				},
				new WeldPart
				{
					Name = "W2",
					Size = 8.0,
					Start = new V3(-195.0, -100.0, 200.0),
					End = new V3(-195.0, 100.0, 200.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitZ
				}
			}
		};
	}

	public static ConnectionModel LwfTRbwHPZv()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-47-COT-CO-VAI-DAM-MOI-STUB",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 350.0,
					Tw = 12.0,
					Tf = 19.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -850.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 850.0
				},
				new MemberPart
				{
					Name = "DM1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 175.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 695.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 705.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1550.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			}
		};
		mZITPSwaalh(connectionModel, 193.5, 14.0);
		mZITPSwaalh(connectionModel, -193.5, 14.0);
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.XY, 200.0, 14.0, ThicknessSide.Positive, 460.0, -100.0, 940.0, 100.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL6", PartPlane.XY, -200.0, 14.0, ThicknessSide.Negative, 460.0, -100.0, 940.0, 100.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL7", PartPlane.XZ, 4.0, 10.0, ThicknessSide.Positive, 540.0, -140.0, 860.0, 140.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL8", PartPlane.XZ, -4.0, 10.0, ThicknessSide.Negative, 540.0, -140.0, 860.0, 140.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 205.0, 20.0, ThicknessSide.Positive, 700.0, 0.0, "80 90 80 90 80", "110"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, -205.0, 20.0, ThicknessSide.Negative, 700.0, 0.0, "80 90 80 90 80", "110"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XZ, 10.0, 20.0, ThicknessSide.Positive, 700.0, 0.0, "75 90 75", "2*90"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(175.0, -100.0, 200.0),
			End = new V3(175.0, 100.0, 200.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 10.0,
			Start = new V3(175.0, -100.0, -200.0),
			End = new V3(175.0, 100.0, -200.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel XEwTRvwHvmk()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-48-BICH-MO-RONG-2-DAU-12BL"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 19.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -900.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 900.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = 199.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1400.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 175.0, 24.0, ThicknessSide.Positive, -110.0, -355.0, 110.0, 355.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (199.0, 225.0), (320.0, 225.0), (199.0, 345.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (199.0, -225.0), (199.0, -345.0), (320.0, -225.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.XY, 218.0, 14.0, ThicknessSide.Center, -156.0, 6.0, 156.0, 150.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.XY, 218.0, 14.0, ThicknessSide.Center, -156.0, -150.0, 156.0, -6.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL6", PartPlane.XY, -218.0, 14.0, ThicknessSide.Center, -156.0, 6.0, 156.0, 150.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL7", PartPlane.XY, -218.0, 14.0, ThicknessSide.Center, -156.0, -150.0, 156.0, -6.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 180.0, 22.0, ThicknessSide.Positive, 0.0, 0.0, "120", "110 95 160 95 110"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(199.0, 4.5, -211.0),
			End = new V3(199.0, 4.5, 211.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(199.0, -4.5, -211.0),
			End = new V3(199.0, -4.5, 211.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel nwVTRBufEjO()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-49-GOI-DO-CO-SUON-DAM-COT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 300.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 850.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 165.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1350.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, -175.0, 16.0, ThicknessSide.Negative, 150.0, -100.0, 330.0, 100.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (150.0, -191.0), (320.0, -191.0), (320.0, -230.0), (150.0, -390.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XY, 175.0, 10.0, ThicknessSide.Positive, 150.0, -70.0, 310.0, 70.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -175.0, 20.0, ThicknessSide.Positive, 245.0, 0.0, "0", "90"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 180.0, 18.0, ThicknessSide.Positive, 245.0, 0.0, "0", "80"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(150.0, -100.0, -175.0),
			End = new V3(150.0, 100.0, -175.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(150.0, 4.0, -390.0),
			End = new V3(150.0, 4.0, -191.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel jYETRGV62Ib()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-50-DAM-I-COT-HOP-VANH-SUON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.Box,
			H = 350.0,
			B = 350.0,
			Tw = 12.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 850.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = 320.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1450.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XY, 193.5, 14.0, ThicknessSide.Center, (-230.0, -230.0), (185.0, -230.0), (310.0, -110.0), (310.0, 110.0), (185.0, 230.0), (-230.0, 230.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XY, -193.5, 14.0, ThicknessSide.Center, (-230.0, -230.0), (185.0, -230.0), (310.0, -110.0), (310.0, 110.0), (185.0, 230.0), (-230.0, 230.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XZ, 4.0, 12.0, ThicknessSide.Positive, 175.0, -140.0, 430.0, 140.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 8.0, 20.0, ThicknessSide.Positive, 375.0, 0.0, "0", "3*75"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(175.0, -175.0, 200.0),
			End = new V3(175.0, 175.0, 200.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(175.0, -175.0, -200.0),
			End = new V3(175.0, 175.0, -200.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel NlwTRhtKPjX()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-51-NOI-DAM-KHAC-CHIEU-CAO"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = -1150.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = -20.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D2",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 20.0,
			StartY = 0.0,
			StartZ = 50.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 50.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -20.0, 20.0, ThicknessSide.Positive, -100.0, -250.0, 100.0, 270.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Positive, -100.0, -250.0, 100.0, 270.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XY, -125.0, 12.0, ThicknessSide.Center, -220.0, 5.0, -20.0, 95.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.XY, -125.0, 12.0, ThicknessSide.Center, -220.0, -95.0, -20.0, -5.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (20.0, -125.0), (20.0, -240.0), (160.0, -125.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 15.0, 20.0, ThicknessSide.Positive, 0.0, 10.0, "110", "100 180 120"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-20.0, 4.5, -211.0),
			End = new V3(-20.0, 4.5, 211.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(20.0, 3.5, -114.0),
			End = new V3(20.0, 3.5, 214.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel rtjTRwHH3tx()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-52-NOI-DAM-BICH-MO-RONG-DAY"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = -1150.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = -20.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D2",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = 20.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -20.0, 20.0, ThicknessSide.Positive, -100.0, -330.0, 100.0, 205.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Positive, -100.0, -330.0, 100.0, 205.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-20.0, -200.0), (-150.0, -200.0), (-20.0, -320.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (20.0, -200.0), (20.0, -320.0), (150.0, -200.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 15.0, 20.0, ThicknessSide.Positive, 0.0, -65.0, "115", "95 110 110 95"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-20.0, 4.0, -187.0),
			End = new V3(-20.0, 4.0, 187.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(20.0, 4.0, -187.0),
			End = new V3(20.0, 4.0, 187.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel X3cTRQJH5Fa()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-53-NOI-DAM-GAY-KHUC-KNEE"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = -1100.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = -18.0,
			EndY = 0.0,
			EndZ = 0.0,
			EndCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D2",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 18.0,
			StartY = 0.0,
			StartZ = 5.0,
			EndX = 1050.0,
			EndY = 0.0,
			EndZ = 480.0,
			StartCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -18.0, 18.0, ThicknessSide.Positive, -95.0, -280.0, 95.0, 220.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 18.0, ThicknessSide.Positive, -95.0, -280.0, 95.0, 220.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-18.0, -175.0), (-140.0, -175.0), (-18.0, -275.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (18.0, -170.0), (18.0, -275.0), (140.0, -115.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 14.0, 20.0, ThicknessSide.Positive, 0.0, -30.0, "105", "95 130 95"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-18.0, 3.5, -164.0),
			End = new V3(-18.0, 3.5, 164.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(18.0, 3.5, -160.0),
			End = new V3(18.0, 3.5, 170.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel EDqTR6eXRuV()
	{
		return new ConnectionModel
		{
			Name = "LK-54-NOI-DAM-KHOP-OP-BUNG",
			Members = 
			{
				new MemberPart
				{
					Name = "D1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -1100.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -8.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "D2",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = 8.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1100.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, 4.0, 10.0, ThicknessSide.Positive, -175.0, -145.0, 175.0, 145.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, -4.0, 10.0, ThicknessSide.Negative, -175.0, -145.0, 175.0, 145.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.XZ, 10.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "65 90 65", "2*95") }
		};
	}

	public static ConnectionModel v8TTRrP4f84()
	{
		return new ConnectionModel
		{
			Name = "LK-55-NOI-DAM-HOP-4-BAN-OP",
			Members = 
			{
				new MemberPart
				{
					Name = "DH1",
					Profile = ProfileKind.Box,
					H = 300.0,
					B = 200.0,
					Tw = 10.0,
					Tf = 10.0,
					StartX = -1100.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -6.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DH2",
					Profile = ProfileKind.Box,
					H = 300.0,
					B = 200.0,
					Tw = 10.0,
					Tf = 10.0,
					StartX = 6.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 1100.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, 150.0, 12.0, ThicknessSide.Positive, -210.0, -85.0, 210.0, 85.0),
				vPuTP0HddhC("PL2", PartPlane.XY, -150.0, 12.0, ThicknessSide.Negative, -210.0, -85.0, 210.0, 85.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 100.0, 10.0, ThicknessSide.Positive, -190.0, -115.0, 190.0, 115.0),
				vPuTP0HddhC("PL4", PartPlane.XZ, -100.0, 10.0, ThicknessSide.Negative, -190.0, -115.0, 190.0, 115.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XY, 155.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "75 90 75", "95"),
				JwmTPfChS1G("B2", PartPlane.XY, -155.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "75 90 75", "95"),
				JwmTPfChS1G("B3", PartPlane.XZ, 105.0, 20.0, ThicknessSide.Positive, 0.0, 0.0, "70 90 70", "110"),
				JwmTPfChS1G("B4", PartPlane.XZ, -105.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "70 90 70", "110")
			}
		};
	}

	public static ConnectionModel eiiTRXhsFOf()
	{
		return new ConnectionModel
		{
			Name = "LK-56-DAM-PHU-LIEN-TUC-BAN-KEO",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = -750.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 750.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = 110.0,
					StartZ = 75.0,
					EndX = 0.0,
					EndY = 1150.0,
					EndZ = 75.0
				},
				new MemberPart
				{
					Name = "DP2",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = -110.0,
					StartZ = 75.0,
					EndX = 0.0,
					EndY = -1150.0,
					EndZ = 75.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, 225.0, 14.0, ThicknessSide.Positive, -65.0, -360.0, 65.0, 360.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, 3.5, 10.0, ThicknessSide.Positive, 5.0, -45.0, 220.0, 185.0),
				vPuTP0HddhC("PL3", PartPlane.YZ, 3.5, 10.0, ThicknessSide.Positive, -220.0, -45.0, -5.0, 185.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XY, 232.0, 20.0, ThicknessSide.Positive, 0.0, 235.0, "75", "80"),
				JwmTPfChS1G("B2", PartPlane.XY, 232.0, 20.0, ThicknessSide.Positive, 0.0, -235.0, "75", "80"),
				JwmTPfChS1G("B3", PartPlane.YZ, 6.0, 20.0, ThicknessSide.Positive, 155.0, 70.0, "0", "2*75"),
				JwmTPfChS1G("B4", PartPlane.YZ, 6.0, 20.0, ThicknessSide.Positive, -155.0, 70.0, "0", "2*75")
			},
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(3.5, 5.0, -45.0),
					End = new V3(3.5, 5.0, 185.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				},
				new WeldPart
				{
					Name = "W2",
					Size = 8.0,
					Start = new V3(3.5, -5.0, -45.0),
					End = new V3(3.5, -5.0, 185.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = -V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel wSOTR0l3ucj()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-57-DAM-PHU-BAN-CO-KEO-DAI"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DC1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = -700.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 700.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DP1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 150.0,
			Tw = 7.0,
			Tf = 10.0,
			StartX = 0.0,
			StartY = 115.0,
			StartZ = 50.0,
			EndX = 0.0,
			EndY = 1150.0,
			EndZ = 50.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.YZ, 3.5, 12.0, ThicknessSide.Positive, (4.5, -211.0), (100.0, -211.0), (100.0, -65.0), (270.0, -65.0), (270.0, 175.0), (4.5, 211.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 8.0, 20.0, ThicknessSide.Positive, 195.0, 55.0, "60", "2*75"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(3.5, 4.5, -211.0),
			End = new V3(3.5, 4.5, 211.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel HQVTR2Gl2GO()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-58-DAM-PHU-KE-GOI-BUNG-DAM-CHINH"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DC1",
			Profile = ProfileKind.I,
			H = 500.0,
			B = 200.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = -700.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 700.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DP1",
			Profile = ProfileKind.I,
			H = 250.0,
			B = 125.0,
			Tw = 6.0,
			Tf = 9.0,
			StartX = 0.0,
			StartY = 20.0,
			StartZ = 80.0,
			EndX = 0.0,
			EndY = 1100.0,
			EndZ = 80.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, -45.0, 14.0, ThicknessSide.Negative, -80.0, 5.0, 80.0, 155.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (5.0, -234.0), (95.0, -234.0), (150.0, -59.0), (5.0, -59.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 3.0, 10.0, ThicknessSide.Positive, 5.0, 0.0, 110.0, 170.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -45.0, 18.0, ThicknessSide.Positive, 0.0, 95.0, "70", "0"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.YZ, 6.0, 18.0, ThicknessSide.Positive, 65.0, 85.0, "0", "70"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-80.0, 5.0, -45.0),
			End = new V3(80.0, 5.0, -45.0),
			Leg1Dir = V3.UnitY,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel IthTRfqGSqM()
	{
		return new ConnectionModel
		{
			Name = "LK-59-DAM-PHU-TREO-DUOI-DAM-CHINH",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = -700.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 700.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.I,
					H = 250.0,
					B = 125.0,
					Tw = 6.0,
					Tf = 9.0,
					StartX = 0.0,
					StartY = -650.0,
					StartZ = -320.0,
					EndX = 0.0,
					EndY = 650.0,
					EndZ = -320.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, -175.0, 18.0, ThicknessSide.Negative, -100.0, -100.0, 100.0, 100.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, 3.5, -164.0, 85.0, 164.0),
				vPuTP0HddhC("PL3", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, -85.0, -164.0, -3.5, 164.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.XY, -180.0, 20.0, ThicknessSide.Negative, 0.0, 0.0, "110", "110") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(-62.0, -100.0, -193.0),
					End = new V3(-62.0, 100.0, -193.0),
					Leg1Dir = -V3.UnitX,
					Leg2Dir = V3.UnitZ
				},
				new WeldPart
				{
					Name = "W2",
					Size = 8.0,
					Start = new V3(62.0, -100.0, -193.0),
					End = new V3(62.0, 100.0, -193.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitZ
				}
			}
		};
	}

	public static ConnectionModel sUgTRIPQmwh()
	{
		return new ConnectionModel
		{
			Name = "LK-60-DAM-PHU-CHU-C-GIAO-DAM-CHINH",
			Members = 
			{
				new MemberPart
				{
					Name = "DC1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -700.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 700.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "DP1",
					Profile = ProfileKind.Channel,
					H = 250.0,
					B = 90.0,
					Tw = 8.0,
					Tf = 12.0,
					StartX = 0.0,
					StartY = 110.0,
					StartZ = 50.0,
					EndX = 0.0,
					EndY = 1100.0,
					EndZ = 50.0,
					Roll = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 4.0, 10.0, ThicknessSide.Positive, 4.0, -50.0, 210.0, 150.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, -95.0, -187.0, -4.0, 187.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.YZ, 8.0, 20.0, ThicknessSide.Positive, 160.0, 50.0, "0", "3*50") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(4.0, 4.0, -50.0),
					End = new V3(4.0, 4.0, 150.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel iMnTRy7fyjA()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-61-XA-GO-DON-CON-BO-SUON"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = -550.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 550.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 8.0,
			StartY = -650.0,
			StartZ = 278.0,
			EndX = 8.0,
			EndY = 650.0,
			EndZ = 278.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 5.0, 8.0, ThicknessSide.Negative, -80.0, 175.0, 80.0, 355.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 8.0, ThicknessSide.Center, (-3.0, 175.0), (-110.0, 175.0), (-3.0, 330.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 0.0, 8.0, ThicknessSide.Center, 3.5, -164.0, 85.0, 164.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.YZ, 0.0, 8.0, ThicknessSide.Center, -85.0, -164.0, -3.5, 164.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 6.0, 16.0, ThicknessSide.Positive, 0.0, 275.0, "90", "85"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(-3.0, -80.0, 175.0),
			End = new V3(-3.0, 80.0, 175.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel AUfTRSP9odj()
	{
		return new ConnectionModel
		{
			Name = "LK-62-XA-GO-CON-BO-THEP-GOC-DOI",
			Members = 
			{
				new MemberPart
				{
					Name = "KM1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 175.0,
					Tw = 7.0,
					Tf = 11.0,
					StartX = -550.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 550.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "XG1",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = 2.0,
					StartY = -750.0,
					StartZ = 278.0,
					EndX = 2.0,
					EndY = 300.0,
					EndZ = 278.0
				},
				new MemberPart
				{
					Name = "XG2",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = 6.0,
					StartY = -300.0,
					StartZ = 278.0,
					EndX = 6.0,
					EndY = 750.0,
					EndZ = 278.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 0.0, 8.0, ThicknessSide.Negative, -80.0, 175.0, 80.0, 355.0),
				vPuTP0HddhC("PL2", PartPlane.XY, 175.0, 8.0, ThicknessSide.Positive, -95.0, -80.0, 0.0, 80.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, 4.0, 16.0, ThicknessSide.Positive, 0.0, 275.0, "90", "85"),
				JwmTPfChS1G("B2", PartPlane.XY, 178.0, 16.0, ThicknessSide.Positive, -50.0, 0.0, "0", "90"),
				JwmTPfChS1G("B3", PartPlane.YZ, 6.0, 14.0, ThicknessSide.Positive, -240.0, 275.0, "0", "90"),
				JwmTPfChS1G("B4", PartPlane.YZ, 6.0, 14.0, ThicknessSide.Positive, 240.0, 275.0, "0", "90")
			}
		};
	}

	public static ConnectionModel tmJTRWsSbuh()
	{
		return new ConnectionModel
		{
			Name = "LK-63-NOI-XA-GO-MANG-SONG",
			Members = 
			{
				new MemberPart
				{
					Name = "XG1",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = -850.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = -5.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "XG2",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = 5.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 850.0,
					EndY = 0.0,
					EndZ = 0.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XZ, -38.0, 4.0, ThicknessSide.Negative, -250.0, -104.0, 250.0, 104.0),
				vPuTP0HddhC("PL2", PartPlane.XY, 104.0, 4.0, ThicknessSide.Positive, -250.0, -42.0, 250.0, 42.0),
				vPuTP0HddhC("PL3", PartPlane.XY, -104.0, 4.0, ThicknessSide.Negative, -250.0, -42.0, 250.0, 42.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XZ, -38.0, 16.0, ThicknessSide.Negative, 0.0, 0.0, "80 120 80", "110"),
				JwmTPfChS1G("B2", PartPlane.XY, 106.0, 14.0, ThicknessSide.Positive, 0.0, 0.0, "140 120 140", "0")
			}
		};
	}

	public static ConnectionModel sryTR8sESNf()
	{
		ConnectionModel connectionModel = new ConnectionModel();
		connectionModel.Name = "LK-64-XA-GO-DINH-MAI-RIDGE";
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = -850.0,
			StartY = 0.0,
			StartZ = -90.0,
			EndX = -16.0,
			EndY = 0.0,
			EndZ = 0.0,
			EndCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM2",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 16.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 850.0,
			EndY = 0.0,
			EndZ = -90.0,
			StartCut = MemberEndCut.VerticalYZ
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -16.0, 16.0, ThicknessSide.Positive, -90.0, -220.0, 90.0, 185.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 16.0, ThicknessSide.Positive, -90.0, -220.0, 90.0, 185.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 12.0, 20.0, ThicknessSide.Positive, 0.0, -20.0, "100", "90 120 90"));
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = -260.0,
			StartY = -600.0,
			StartZ = 250.0,
			EndX = -260.0,
			EndY = 600.0,
			EndZ = 250.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG2",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 260.0,
			StartY = -600.0,
			StartZ = 250.0,
			EndX = 260.0,
			EndY = 600.0,
			EndZ = 250.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, -264.0, 8.0, ThicknessSide.Negative, -75.0, 148.0, 75.0, 325.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.YZ, 264.0, 8.0, ThicknessSide.Positive, -75.0, 148.0, 75.0, 325.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.XZ, 0.0, 8.0, ThicknessSide.Center, -264.0, 290.0, 264.0, 340.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.YZ, -260.0, 16.0, ThicknessSide.Positive, 0.0, 250.0, "80", "80"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.YZ, 260.0, 16.0, ThicknessSide.Positive, 0.0, 250.0, "80", "80"));
		return connectionModel;
	}

	public static ConnectionModel Gd6TR5kWbjL()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-65-XA-GO-VACH-COT-BIEN"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -650.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 650.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XGV1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 255.0,
			StartY = -650.0,
			StartZ = 0.0,
			EndX = 255.0,
			EndY = 650.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, -100.0, 10.0, ThicknessSide.Negative, 150.0, -85.0, 335.0, 85.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 0.0, 8.0, ThicknessSide.Center, (150.0, -110.0), (320.0, -110.0), (150.0, -250.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 150.0, 10.0, ThicknessSide.Positive, -85.0, -100.0, 85.0, 110.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -100.0, 16.0, ThicknessSide.Positive, 255.0, 0.0, "75", "95"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(150.0, -85.0, -100.0),
			End = new V3(150.0, 85.0, -100.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel DswTRur0MSc()
	{
		return new ConnectionModel
		{
			Name = "LK-66-DAM-DOC-DAU-COT-EAVE-STRUT",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 250.0,
					Tw = 9.0,
					Tf = 14.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -750.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 220.0
				},
				new MemberPart
				{
					Name = "ES1",
					Profile = ProfileKind.Box,
					H = 200.0,
					B = 100.0,
					Tw = 6.0,
					Tf = 6.0,
					StartX = -125.0,
					StartY = 140.0,
					StartZ = 100.0,
					EndX = -125.0,
					EndY = 950.0,
					EndZ = 100.0
				},
				new MemberPart
				{
					Name = "ES2",
					Profile = ProfileKind.Box,
					H = 200.0,
					B = 100.0,
					Tw = 6.0,
					Tf = 6.0,
					StartX = -125.0,
					StartY = -140.0,
					StartZ = 100.0,
					EndX = -125.0,
					EndY = -950.0,
					EndZ = 100.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, 220.0, 16.0, ThicknessSide.Positive, -195.0, -140.0, 195.0, 140.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 125.0, 14.0, ThicknessSide.Positive, -195.0, -20.0, -55.0, 220.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, -125.0, 14.0, ThicknessSide.Negative, -195.0, -20.0, -55.0, 220.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XZ, 135.0, 20.0, ThicknessSide.Positive, -125.0, 100.0, "75", "110"),
				JwmTPfChS1G("B2", PartPlane.XZ, -135.0, 20.0, ThicknessSide.Negative, -125.0, 100.0, "75", "110")
			},
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(-175.0, -125.0, 220.0),
					End = new V3(175.0, -125.0, 220.0),
					Leg1Dir = V3.UnitZ,
					Leg2Dir = -V3.UnitY
				}
			}
		};
	}

	public static ConnectionModel lxqTR1dYTUa()
	{
		return new ConnectionModel
		{
			Name = "LK-67-TY-GIANG-XA-GO-SAG-ROD",
			Members = 
			{
				new MemberPart
				{
					Name = "XG1",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = -350.0,
					StartY = -550.0,
					StartZ = 0.0,
					EndX = -350.0,
					EndY = 550.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "XG2",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = 350.0,
					StartY = -550.0,
					StartZ = 0.0,
					EndX = 350.0,
					EndY = 550.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "TG1",
					Profile = ProfileKind.Pipe,
					H = 16.0,
					B = 16.0,
					Tw = 8.0,
					Tf = 8.0,
					StartX = -430.0,
					StartY = -90.0,
					StartZ = 35.0,
					EndX = 430.0,
					EndY = -90.0,
					EndZ = 35.0
				},
				new MemberPart
				{
					Name = "TG2",
					Profile = ProfileKind.Pipe,
					H = 16.0,
					B = 16.0,
					Tw = 8.0,
					Tf = 8.0,
					StartX = -430.0,
					StartY = 90.0,
					StartZ = -35.0,
					EndX = 430.0,
					EndY = 90.0,
					EndZ = -35.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, -350.0, 6.0, ThicknessSide.Center, -130.0, -75.0, 130.0, 75.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, 350.0, 6.0, ThicknessSide.Center, -130.0, -75.0, 130.0, 75.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, -350.0, 16.0, ThicknessSide.Positive, -90.0, 35.0, "0", "0"),
				JwmTPfChS1G("B2", PartPlane.YZ, -350.0, 16.0, ThicknessSide.Positive, 90.0, -35.0, "0", "0"),
				JwmTPfChS1G("B3", PartPlane.YZ, 350.0, 16.0, ThicknessSide.Positive, -90.0, 35.0, "0", "0"),
				JwmTPfChS1G("B4", PartPlane.YZ, 350.0, 16.0, ThicknessSide.Positive, 90.0, -35.0, "0", "0")
			}
		};
	}

	public static ConnectionModel GRtTR79wdd2()
	{
		return new ConnectionModel
		{
			Name = "LK-68-TY-GIANG-CHEO-THANH-CHONG",
			Members = 
			{
				new MemberPart
				{
					Name = "XG1",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = -380.0,
					StartY = -650.0,
					StartZ = 0.0,
					EndX = -380.0,
					EndY = 650.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "XG2",
					Profile = ProfileKind.Channel,
					H = 200.0,
					B = 75.0,
					Tw = 3.0,
					Tf = 3.0,
					StartX = 380.0,
					StartY = -650.0,
					StartZ = 0.0,
					EndX = 380.0,
					EndY = 650.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "TC1",
					Profile = ProfileKind.Angle,
					H = 63.0,
					B = 63.0,
					Tw = 6.0,
					Tf = 6.0,
					StartX = -375.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 375.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "TG1",
					Profile = ProfileKind.Pipe,
					H = 16.0,
					B = 16.0,
					Tw = 8.0,
					Tf = 8.0,
					StartX = -375.0,
					StartY = 25.0,
					StartZ = 25.0,
					EndX = 375.0,
					EndY = 480.0,
					EndZ = 25.0
				},
				new MemberPart
				{
					Name = "TG2",
					Profile = ProfileKind.Pipe,
					H = 16.0,
					B = 16.0,
					Tw = 8.0,
					Tf = 8.0,
					StartX = -375.0,
					StartY = -25.0,
					StartZ = -25.0,
					EndX = 375.0,
					EndY = -480.0,
					EndZ = -25.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, -377.0, 8.0, ThicknessSide.Positive, -90.0, -70.0, 90.0, 70.0),
				vPuTP0HddhC("PL2", PartPlane.YZ, 377.0, 8.0, ThicknessSide.Negative, -90.0, -70.0, 90.0, 70.0),
				vPuTP0HddhC("PL3", PartPlane.YZ, 377.0, 8.0, ThicknessSide.Negative, 420.0, -60.0, 530.0, 60.0),
				vPuTP0HddhC("PL4", PartPlane.YZ, 377.0, 8.0, ThicknessSide.Negative, -530.0, -60.0, -420.0, 60.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.YZ, -377.0, 16.0, ThicknessSide.Positive, 0.0, 0.0, "100", "80"),
				JwmTPfChS1G("B2", PartPlane.YZ, 377.0, 16.0, ThicknessSide.Positive, 0.0, 0.0, "100", "80")
			}
		};
	}

	public static ConnectionModel NQ2TROopbZo()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-69-CHONG-XA-GO-DON-FLY-BRACE"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = -650.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 650.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 420.0,
			StartY = -550.0,
			StartZ = 328.0,
			EndX = 420.0,
			EndY = 550.0,
			EndZ = 328.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "FB1",
			Profile = ProfileKind.Angle,
			H = 63.0,
			B = 63.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 15.0,
			StartY = 12.0,
			StartZ = -175.0,
			EndX = 410.0,
			EndY = 12.0,
			EndZ = 300.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 416.0, 8.0, ThicknessSide.Negative, -80.0, 225.0, 80.0, 410.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 6.0, 10.0, ThicknessSide.Positive, (-40.0, -213.0), (95.0, -213.0), (95.0, -120.0), (0.0, 213.0), (-40.0, 213.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 418.0, 16.0, ThicknessSide.Positive, 0.0, 325.0, "85", "85"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 10.0, 16.0, ThicknessSide.Positive, 45.0, -165.0, "0", "0"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XZ, 10.0, 16.0, ThicknessSide.Positive, 405.0, 295.0, "0", "0"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 6.0,
			Start = new V3(0.0, 6.0, -213.0),
			End = new V3(0.0, 6.0, 213.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel LPvTRq9mW7e()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-70-CHONG-XA-GO-KEP-CHU-V"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = -650.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 650.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XG1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 6.0,
			StartY = -650.0,
			StartZ = 328.0,
			EndX = 6.0,
			EndY = 650.0,
			EndZ = 328.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "FB1",
			Profile = ProfileKind.Angle,
			H = 63.0,
			B = 63.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 10.0,
			StartY = -45.0,
			StartZ = -180.0,
			EndX = 10.0,
			EndY = -420.0,
			EndZ = 290.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "FB2",
			Profile = ProfileKind.Angle,
			H = 63.0,
			B = 63.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 10.0,
			StartY = 45.0,
			StartZ = -180.0,
			EndX = 10.0,
			EndY = 420.0,
			EndZ = 290.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 2.0, 8.0, ThicknessSide.Negative, -80.0, 225.0, 80.0, 410.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.YZ, 4.0, 10.0, ThicknessSide.Positive, (-100.0, -213.0), (100.0, -213.0), (120.0, -130.0), (85.0, 213.0), (-85.0, 213.0), (-120.0, -130.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 6.0, 16.0, ThicknessSide.Positive, 0.0, 325.0, "85", "85"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.YZ, 8.0, 16.0, ThicknessSide.Positive, 0.0, -170.0, "110", "0"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.YZ, 8.0, 16.0, ThicknessSide.Positive, -415.0, 285.0, "0", "0"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B4", PartPlane.YZ, 8.0, 16.0, ThicknessSide.Positive, 415.0, 285.0, "0", "0"));
		return connectionModel;
	}

	public static ConnectionModel xphTRgaKIjg()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-71-CHONG-XA-GO-VACH-COT-BIEN"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -650.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 650.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "XGV1",
			Profile = ProfileKind.Channel,
			H = 200.0,
			B = 75.0,
			Tw = 3.0,
			Tf = 3.0,
			StartX = 280.0,
			StartY = -650.0,
			StartZ = 0.0,
			EndX = 280.0,
			EndY = 650.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "FB1",
			Profile = ProfileKind.Angle,
			H = 63.0,
			B = 63.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = -145.0,
			StartY = -35.0,
			StartZ = -85.0,
			EndX = 255.0,
			EndY = -380.0,
			EndZ = -85.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "FB2",
			Profile = ProfileKind.Angle,
			H = 63.0,
			B = 63.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = -145.0,
			StartY = 35.0,
			StartZ = -85.0,
			EndX = 255.0,
			EndY = 380.0,
			EndZ = -85.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, -100.0, 10.0, ThicknessSide.Negative, 175.0, -80.0, 355.0, 80.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XY, -92.0, 10.0, ThicknessSide.Center, (-175.0, -90.0), (-110.0, -110.0), (-110.0, 110.0), (-175.0, 90.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, -100.0, 16.0, ThicknessSide.Positive, 275.0, 0.0, "70", "90"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, -90.0, 16.0, ThicknessSide.Positive, -140.0, 0.0, "0", "90"));
		return connectionModel;
	}

	public static ConnectionModel gUITRaG2onB()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-72-GIANG-TRON-TANG-DO-TURNBUCKLE"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "KM1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = -650.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 650.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "GT1A",
			Profile = ProfileKind.Pipe,
			H = 22.0,
			B = 22.0,
			Tw = 11.0,
			Tf = 11.0,
			StartX = 0.0,
			StartY = 120.0,
			StartZ = 0.0,
			EndX = 0.0,
			EndY = 360.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TD1",
			Profile = ProfileKind.Box,
			H = 48.0,
			B = 48.0,
			Tw = 10.0,
			Tf = 10.0,
			StartX = 0.0,
			StartY = 360.0,
			StartZ = 0.0,
			EndX = 0.0,
			EndY = 580.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "GT1B",
			Profile = ProfileKind.Pipe,
			H = 22.0,
			B = 22.0,
			Tw = 11.0,
			Tf = 11.0,
			StartX = 0.0,
			StartY = 580.0,
			StartZ = 0.0,
			EndX = 0.0,
			EndY = 980.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "GT2",
			Profile = ProfileKind.Pipe,
			H = 22.0,
			B = 22.0,
			Tw = 11.0,
			Tf = 11.0,
			StartX = 160.0,
			StartY = 120.0,
			StartZ = 0.0,
			EndX = 780.0,
			EndY = 740.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XY, 0.0, 14.0, ThicknessSide.Center, (-80.0, 4.0), (240.0, 4.0), (260.0, 175.0), (80.0, 210.0), (-80.0, 175.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, 4.0, -164.0, 85.0, 164.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 5.0, 24.0, ThicknessSide.Positive, 0.0, 130.0, "0", "0"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 5.0, 24.0, ThicknessSide.Positive, 170.0, 130.0, "0", "0"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-80.0, 4.0, 0.0),
			End = new V3(240.0, 4.0, 0.0),
			Leg1Dir = V3.UnitY,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel RtBTRK0yx3m()
	{
		return new ConnectionModel
		{
			Name = "LK-73-HAI-DAM-CAU-TRUC-TREN-VAI",
			Members = 
			{
				new MemberPart
				{
					Name = "C1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 300.0,
					Tw = 12.0,
					Tf = 18.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -900.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = 900.0
				},
				new MemberPart
				{
					Name = "VC1",
					Profile = ProfileKind.I,
					H = 350.0,
					B = 250.0,
					Tw = 12.0,
					Tf = 18.0,
					StartX = 200.0,
					StartY = 0.0,
					StartZ = -200.0,
					EndX = 620.0,
					EndY = 0.0,
					EndZ = -200.0
				},
				new MemberPart
				{
					Name = "DCT1",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 10.0,
					Tf = 16.0,
					StartX = 430.0,
					StartY = -950.0,
					StartZ = 200.0,
					EndX = 430.0,
					EndY = -10.0,
					EndZ = 200.0
				},
				new MemberPart
				{
					Name = "DCT2",
					Profile = ProfileKind.I,
					H = 450.0,
					B = 200.0,
					Tw = 10.0,
					Tf = 16.0,
					StartX = 430.0,
					StartY = 10.0,
					StartZ = 200.0,
					EndX = 430.0,
					EndY = 950.0,
					EndZ = 200.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, -25.0, 20.0, ThicknessSide.Positive, 200.0, -160.0, 610.0, 160.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, -15.0, 14.0, ThicknessSide.Negative, 330.0, -25.0, 530.0, 425.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 15.0, 14.0, ThicknessSide.Positive, 330.0, -25.0, 530.0, 425.0),
				vPuTP0HddhC("PL4", PartPlane.XY, 425.0, 14.0, ThicknessSide.Positive, 200.0, -140.0, 530.0, 140.0)
			},
			Bolts = 
			{
				JwmTPfChS1G("B1", PartPlane.XY, -15.0, 22.0, ThicknessSide.Positive, 430.0, 0.0, "130", "140"),
				JwmTPfChS1G("B2", PartPlane.XY, 432.0, 20.0, ThicknessSide.Positive, 430.0, 0.0, "110", "120")
			},
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 10.0,
					Start = new V3(200.0, -125.0, -25.0),
					End = new V3(200.0, 125.0, -25.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitZ
				}
			}
		};
	}

	public static ConnectionModel gFdTRE57JSL()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-74-BAN-GIANG-HAM-CAU-TRUC"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 18.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -650.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 650.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DCT1",
			Profile = ProfileKind.I,
			H = 500.0,
			B = 220.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 450.0,
			StartY = -750.0,
			StartZ = -250.0,
			EndX = 450.0,
			EndY = 750.0,
			EndZ = -250.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "RAY1",
			Profile = ProfileKind.RectBar,
			H = 60.0,
			B = 60.0,
			Tw = 60.0,
			Tf = 60.0,
			StartX = 450.0,
			StartY = -750.0,
			StartZ = 30.0,
			EndX = 450.0,
			EndY = 750.0,
			EndZ = 30.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XY, 0.0, 14.0, ThicknessSide.Positive, (200.0, -180.0), (410.0, -240.0), (410.0, 240.0), (200.0, 180.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 14.0, 12.0, ThicknessSide.Positive, 200.0, -140.0, 340.0, 140.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.XY, 0.0, 14.0, ThicknessSide.Center, -182.0, 6.0, 182.0, 150.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.XY, 0.0, 14.0, ThicknessSide.Center, -182.0, -150.0, 182.0, -6.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 18.0, 20.0, ThicknessSide.Positive, 380.0, 0.0, "0", "3*110"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 20.0, 20.0, ThicknessSide.Positive, 250.0, 0.0, "0", "2*100"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(200.0, -150.0, 14.0),
			End = new V3(200.0, 150.0, 14.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel TOfTR4MyWb4()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-75-U-CHAN-RAY-CAU-TRUC-BUMPER"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "DCT1",
			Profile = ProfileKind.I,
			H = 500.0,
			B = 220.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = -750.0,
			StartY = 0.0,
			StartZ = -250.0,
			EndX = 350.0,
			EndY = 0.0,
			EndZ = -250.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "RAY1",
			Profile = ProfileKind.RectBar,
			H = 60.0,
			B = 60.0,
			Tw = 60.0,
			Tf = 60.0,
			StartX = -750.0,
			StartY = 0.0,
			StartZ = 30.0,
			EndX = -80.0,
			EndY = 0.0,
			EndZ = 30.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -60.0, -110.0, 320.0, 110.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.YZ, -40.0, 20.0, ThicknessSide.Positive, -100.0, 20.0, 100.0, 320.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, -75.0, 16.0, ThicknessSide.Center, (-20.0, 20.0), (300.0, 20.0), (300.0, 90.0), (-20.0, 310.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 75.0, 16.0, ThicknessSide.Center, (-20.0, 20.0), (300.0, 20.0), (300.0, 90.0), (-20.0, 310.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.YZ, -60.0, 30.0, ThicknessSide.Negative, -70.0, 120.0, 70.0, 260.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL6", PartPlane.YZ, -40.0, 12.0, ThicknessSide.Center, 5.0, -484.0, 105.0, -16.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL7", PartPlane.YZ, -40.0, 12.0, ThicknessSide.Center, -105.0, -484.0, -5.0, -16.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 15.0, 22.0, ThicknessSide.Positive, 140.0, 0.0, "3*80", "140"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(-20.0, -100.0, 20.0),
			End = new V3(-20.0, 100.0, 20.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel tPiTRoFY1cD()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-76-NOI-COT-THU-TIET-DIEN-DONG-TAM"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 18.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = -14.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CT1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 250.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 14.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 850.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 28.0, ThicknessSide.Negative, -240.0, -180.0, 240.0, 180.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 0.0, 28.0, ThicknessSide.Positive, -240.0, -180.0, 240.0, 180.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, -150.0, 14.0, ThicknessSide.Center, 6.0, -240.0, 145.0, -28.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.YZ, -150.0, 14.0, ThicknessSide.Center, -145.0, -240.0, -6.0, -28.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL5", PartPlane.YZ, 150.0, 14.0, ThicknessSide.Center, 6.0, -240.0, 145.0, -28.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL6", PartPlane.YZ, 150.0, 14.0, ThicknessSide.Center, -145.0, -240.0, -6.0, -28.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL7", PartPlane.XZ, -90.0, 12.0, ThicknessSide.Center, (150.0, 28.0), (225.0, 28.0), (150.0, 180.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL8", PartPlane.XZ, 90.0, 12.0, ThicknessSide.Center, (150.0, 28.0), (225.0, 28.0), (150.0, 180.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL9", PartPlane.XZ, -90.0, 12.0, ThicknessSide.Center, (-225.0, 28.0), (-150.0, 28.0), (-150.0, 180.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL10", PartPlane.XZ, 90.0, 12.0, ThicknessSide.Center, (-225.0, 28.0), (-150.0, 28.0), (-150.0, 180.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 20.0, 24.0, ThicknessSide.Positive, 0.0, 0.0, "120 140 120", "180"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(-150.0, -125.0, 28.0),
			End = new V3(-150.0, 125.0, 28.0),
			Leg1Dir = -V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 10.0,
			Start = new V3(150.0, -125.0, 28.0),
			End = new V3(150.0, 125.0, 28.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel mwUTRkG7mwE()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-77-NOI-COT-LECH-BIEN-PHANG-VACH"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 250.0,
			Tw = 12.0,
			Tf = 18.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = -12.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CT1",
			Profile = ProfileKind.I,
			H = 300.0,
			B = 250.0,
			Tw = 10.0,
			Tf = 15.0,
			StartX = -50.0,
			StartY = 0.0,
			StartZ = 12.0,
			EndX = -50.0,
			EndY = 0.0,
			EndZ = 850.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, -200.0, 14.0, ThicknessSide.Negative, -125.0, -280.0, 125.0, 280.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 0.0, 24.0, ThicknessSide.Center, -200.0, -155.0, 230.0, 155.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL3", PartPlane.YZ, 100.0, 14.0, ThicknessSide.Center, 6.0, -240.0, 120.0, -12.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.YZ, 100.0, 14.0, ThicknessSide.Center, -120.0, -240.0, -6.0, -12.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (100.0, 12.0), (215.0, 12.0), (100.0, 220.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, -205.0, 22.0, ThicknessSide.Negative, 0.0, 0.0, "140", "90 120 90"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 14.0, 22.0, ThicknessSide.Positive, 160.0, 0.0, "0", "160"));
		return connectionModel;
	}

	public static ConnectionModel rERTRAugRMM()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-78-NOI-COT-HOP-MAT-BICH-12BL"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.Box,
			H = 300.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -800.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = -22.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CT1",
			Profile = ProfileKind.Box,
			H = 300.0,
			B = 300.0,
			Tw = 12.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 22.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 800.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 22.0, ThicknessSide.Negative, -240.0, -240.0, 240.0, 240.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 0.0, 22.0, ThicknessSide.Positive, -240.0, -240.0, 240.0, 240.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (150.0, 22.0), (230.0, 22.0), (150.0, 160.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (-230.0, 22.0), (-150.0, 22.0), (-150.0, 160.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (150.0, 22.0), (230.0, 22.0), (150.0, 160.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL6", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (-230.0, 22.0), (-150.0, 22.0), (-150.0, 160.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 18.0, 24.0, ThicknessSide.Positive, 0.0, 0.0, "390", "130 130"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XY, 18.0, 24.0, ThicknessSide.Positive, 0.0, 0.0, "130 130", "390"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(-150.0, -150.0, 22.0),
			End = new V3(150.0, -150.0, 22.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 10.0,
			Start = new V3(-150.0, 150.0, 22.0),
			End = new V3(150.0, 150.0, 22.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel K75TRFIFdWu()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-79-GOI-DO-DAN-TREN-DINH-COT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "C1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 250.0,
			Tw = 10.0,
			Tf = 16.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = -850.0,
			EndX = 0.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CD1",
			Profile = ProfileKind.Box,
			H = 150.0,
			B = 150.0,
			Tw = 8.0,
			Tf = 8.0,
			StartX = -40.0,
			StartY = 0.0,
			StartZ = 115.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 115.0
		});
		connectionModel.Members.Add(new MemberPart
		{
			Name = "TX1",
			Profile = ProfileKind.Box,
			H = 120.0,
			B = 120.0,
			Tw = 6.0,
			Tf = 6.0,
			StartX = 80.0,
			StartY = 0.0,
			StartZ = 200.0,
			EndX = 950.0,
			EndY = 0.0,
			EndZ = 820.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -200.0, -140.0, 200.0, 140.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, 20.0, 20.0, ThicknessSide.Positive, -160.0, -130.0, 180.0, 130.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 75.0, 12.0, ThicknessSide.Positive, (-110.0, 40.0), (260.0, 40.0), (320.0, 320.0), (-60.0, 240.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.XZ, -75.0, 12.0, ThicknessSide.Negative, (-110.0, 40.0), (260.0, 40.0), (320.0, 320.0), (-60.0, 240.0)));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XY, 35.0, 22.0, ThicknessSide.Positive, 0.0, 0.0, "240", "170"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-110.0, 75.0, 40.0),
			End = new V3(260.0, 75.0, 40.0),
			Leg1Dir = V3.UnitY,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	public static ConnectionModel hNYTRYovoDL()
	{
		return new ConnectionModel
		{
			Name = "LK-80-DINH-COT-DAU-HOI-KHOP-TRUOT",
			Members = 
			{
				new MemberPart
				{
					Name = "KM1",
					Profile = ProfileKind.I,
					H = 400.0,
					B = 200.0,
					Tw = 8.0,
					Tf = 13.0,
					StartX = -700.0,
					StartY = 0.0,
					StartZ = 0.0,
					EndX = 700.0,
					EndY = 0.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "CDH1",
					Profile = ProfileKind.I,
					H = 250.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = 0.0,
					StartZ = -950.0,
					EndX = 0.0,
					EndY = 0.0,
					EndZ = -245.0
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.XY, -245.0, 14.0, ThicknessSide.Positive, -135.0, -85.0, 135.0, 85.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, -90.0, -231.0, 90.0, -95.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 6.0, 10.0, ThicknessSide.Positive, -100.0, -200.0, 100.0, -80.0),
				vPuTP0HddhC("PL4", PartPlane.XZ, -6.0, 10.0, ThicknessSide.Negative, -100.0, -200.0, 100.0, -80.0),
				vPuTP0HddhC("PL5", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, 4.0, -187.0, 95.0, 187.0),
				vPuTP0HddhC("PL6", PartPlane.YZ, 0.0, 10.0, ThicknessSide.Center, -95.0, -187.0, -4.0, 187.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.XZ, 12.0, 20.0, ThicknessSide.Positive, 0.0, -155.0, "95", "0") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(-100.0, 6.0, -200.0),
					End = new V3(100.0, 6.0, -200.0),
					Leg1Dir = V3.UnitY,
					Leg2Dir = -V3.UnitZ
				}
			}
		};
	}

	public static ConnectionModel JlWTRdyyM47()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-81-BAN-MA-CAY-BTCT-DO-DAM"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 350.0,
			B = 175.0,
			Tw = 7.0,
			Tf = 11.0,
			StartX = 25.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1150.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 0.0, 16.0, ThicknessSide.Negative, -160.0, -230.0, 160.0, 230.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XZ, 3.5, 12.0, ThicknessSide.Positive, 0.0, -135.0, 165.0, 135.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, (0.0, -175.0), (120.0, -175.0), (0.0, -225.0)));
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				connectionModel.Members.Add(new MemberPart
				{
					Name = connectionModel.NextName("NEO"),
					Profile = ProfileKind.Pipe,
					H = 18.0,
					B = 18.0,
					Tw = 9.0,
					Tf = 9.0,
					StartX = -16.0,
					StartY = j * 105,
					StartZ = i * 150,
					EndX = -220.0,
					EndY = j * 105,
					EndZ = i * 150
				});
			}
		}
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.XZ, 8.0, 20.0, ThicknessSide.Positive, 105.0, 0.0, "0", "3*70"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(0.0, 3.5, -135.0),
			End = new V3(0.0, 3.5, 135.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel hFlTRp3Ju6U()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-82-VAI-DO-BU-LONG-HOA-CHAT-BTCT"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 400.0,
			B = 200.0,
			Tw = 8.0,
			Tf = 13.0,
			StartX = 35.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 1200.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.YZ, 0.0, 20.0, ThicknessSide.Positive, -180.0, -340.0, 180.0, 240.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL2", PartPlane.XY, -200.0, 16.0, ThicknessSide.Negative, 20.0, -110.0, 210.0, 110.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 0.0, 14.0, ThicknessSide.Center, (20.0, -216.0), (200.0, -216.0), (20.0, -330.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL4", PartPlane.XZ, 4.0, 12.0, ThicknessSide.Positive, 20.0, -140.0, 185.0, 140.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("B1", PartPlane.YZ, 15.0, 20.0, ThicknessSide.Positive, 0.0, -50.0, "240", "150 150 150"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B2", PartPlane.XZ, 8.0, 20.0, ThicknessSide.Positive, 125.0, 0.0, "0", "3*75"));
		connectionModel.Bolts.Add(JwmTPfChS1G("B3", PartPlane.XY, -200.0, 18.0, ThicknessSide.Positive, 125.0, 0.0, "0", "110"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(20.0, -110.0, -200.0),
			End = new V3(20.0, 110.0, -200.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = -V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(20.0, 4.0, -140.0),
			End = new V3(20.0, 4.0, 140.0),
			Leg1Dir = V3.UnitX,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel cDoTRtjc1d7()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-83-CHAN-CON-THANG-THEP-STRINGER"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "CT1",
			Profile = ProfileKind.Channel,
			H = 250.0,
			B = 90.0,
			Tw = 8.0,
			Tf = 12.0,
			StartX = 0.0,
			StartY = 0.0,
			StartZ = 20.0,
			EndX = 850.0,
			EndY = 0.0,
			EndZ = 550.0,
			StartCut = MemberEndCut.HorizontalXY,
			Roll = 90.0
		});
		connectionModel.Plates.Add(vPuTP0HddhC("PL1", PartPlane.XY, 0.0, 20.0, ThicknessSide.Positive, -140.0, -120.0, 280.0, 120.0));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, -45.0, 10.0, ThicknessSide.Center, (-120.0, 20.0), (-15.0, 20.0), (-15.0, 140.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, 45.0, 10.0, ThicknessSide.Center, (145.0, 20.0), (255.0, 20.0), (145.0, 130.0)));
		connectionModel.Bolts.Add(cGjTPINBncU("AB1", 20.0, 20.0, 70.0, 0.0, "300", "150", 180.0, 65.0));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 8.0,
			Start = new V3(-30.0, -45.0, 20.0),
			End = new V3(160.0, -45.0, 20.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = -V3.UnitY
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 8.0,
			Start = new V3(-30.0, 45.0, 20.0),
			End = new V3(160.0, 45.0, 20.0),
			Leg1Dir = V3.UnitZ,
			Leg2Dir = V3.UnitY
		});
		return connectionModel;
	}

	public static ConnectionModel OaaTRzNeiv1()
	{
		return new ConnectionModel
		{
			Name = "LK-84-CON-THANG-DAM-CHIEU-NGHI",
			Members = 
			{
				new MemberPart
				{
					Name = "DCN1",
					Profile = ProfileKind.I,
					H = 300.0,
					B = 150.0,
					Tw = 7.0,
					Tf = 10.0,
					StartX = 0.0,
					StartY = -650.0,
					StartZ = 0.0,
					EndX = 0.0,
					EndY = 650.0,
					EndZ = 0.0
				},
				new MemberPart
				{
					Name = "CT1",
					Profile = ProfileKind.I,
					H = 250.0,
					B = 125.0,
					Tw = 6.0,
					Tf = 9.0,
					StartX = 95.0,
					StartY = 0.0,
					StartZ = -25.0,
					EndX = 950.0,
					EndY = 0.0,
					EndZ = -560.0,
					StartCut = MemberEndCut.VerticalYZ
				}
			},
			Plates = 
			{
				vPuTP0HddhC("PL1", PartPlane.YZ, 75.0, 16.0, ThicknessSide.Positive, -75.0, -195.0, 75.0, 145.0),
				vPuTP0HddhC("PL2", PartPlane.XZ, 0.0, 12.0, ThicknessSide.Center, 3.5, -140.0, 75.0, 140.0),
				vPuTP0HddhC("PL3", PartPlane.XZ, 0.0, 10.0, ThicknessSide.Center, -75.0, -140.0, -3.5, 140.0)
			},
			Bolts = { JwmTPfChS1G("B1", PartPlane.YZ, 85.0, 20.0, ThicknessSide.Positive, 0.0, -25.0, "90", "110 110") },
			Welds = 
			{
				new WeldPart
				{
					Name = "W1",
					Size = 8.0,
					Start = new V3(75.0, -62.0, 110.0),
					End = new V3(75.0, 62.0, 110.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitZ
				},
				new WeldPart
				{
					Name = "W2",
					Size = 8.0,
					Start = new V3(75.0, -62.0, -165.0),
					End = new V3(75.0, 62.0, -165.0),
					Leg1Dir = V3.UnitX,
					Leg2Dir = -V3.UnitZ
				}
			}
		};
	}

	public static ConnectionModel FUFTJVff570()
	{
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = "LK-85-TAI-CAU-LAP-DUNG-PADEYE"
		};
		connectionModel.Members.Add(new MemberPart
		{
			Name = "D1",
			Profile = ProfileKind.I,
			H = 450.0,
			B = 200.0,
			Tw = 9.0,
			Tf = 14.0,
			StartX = -650.0,
			StartY = 0.0,
			StartZ = 0.0,
			EndX = 650.0,
			EndY = 0.0,
			EndZ = 0.0
		});
		connectionModel.Plates.Add(LFFTP2iAnxA("PL1", PartPlane.XZ, 0.0, 24.0, ThicknessSide.Center, (-160.0, 225.0), (160.0, 225.0), (110.0, 410.0), (45.0, 455.0), (-45.0, 455.0), (-110.0, 410.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL2", PartPlane.XZ, 12.0, 12.0, ThicknessSide.Positive, (-70.0, 305.0), (70.0, 305.0), (70.0, 425.0), (-70.0, 425.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL3", PartPlane.XZ, -12.0, 12.0, ThicknessSide.Negative, (-70.0, 305.0), (70.0, 305.0), (70.0, 425.0), (-70.0, 425.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL4", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (12.0, 225.0), (90.0, 225.0), (12.0, 340.0)));
		connectionModel.Plates.Add(LFFTP2iAnxA("PL5", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, (-90.0, 225.0), (-12.0, 225.0), (-12.0, 340.0)));
		connectionModel.Plates.Add(vPuTP0HddhC("PL6", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, 4.5, -211.0, 95.0, 211.0));
		connectionModel.Plates.Add(vPuTP0HddhC("PL7", PartPlane.YZ, 0.0, 12.0, ThicknessSide.Center, -95.0, -211.0, -4.5, 211.0));
		connectionModel.Bolts.Add(JwmTPfChS1G("PIN1", PartPlane.XZ, 0.0, 36.0, ThicknessSide.Positive, 0.0, 365.0, "0", "0"));
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W1",
			Size = 10.0,
			Start = new V3(-160.0, 12.0, 225.0),
			End = new V3(160.0, 12.0, 225.0),
			Leg1Dir = V3.UnitY,
			Leg2Dir = V3.UnitZ
		});
		connectionModel.Welds.Add(new WeldPart
		{
			Name = "W2",
			Size = 10.0,
			Start = new V3(-160.0, -12.0, 225.0),
			End = new V3(160.0, -12.0, 225.0),
			Leg1Dir = -V3.UnitY,
			Leg2Dir = V3.UnitZ
		});
		return connectionModel;
	}

	internal static bool VDFwu0rxmDw524f0PnGa()
	{
		return B3wXRqrxx8OES5SKCCNn == null;
	}
}
