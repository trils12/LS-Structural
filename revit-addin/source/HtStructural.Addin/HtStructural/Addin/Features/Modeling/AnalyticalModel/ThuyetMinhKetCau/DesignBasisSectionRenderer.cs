using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class DesignBasisSectionRenderer
{
	private static object dW16Ht6vqLYh78FEiEyr;

	public static string Render(DesignBasisData model, EtabsReportConnector etabs, object projectInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ReportHtmlHelper.H2("PHẦN I", "CƠ SỞ THUYẾT MINH TÍNH TOÁN"));
		stringBuilder.AppendLine("<h3>1/ CÁC CĂN CỨ PHÁP LÝ:</h3>");
		if (!string.IsNullOrWhiteSpace(model.CanCuPhapLy))
		{
			string[] array = model.CanCuPhapLy.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text));
					handler.AppendLiteral("</p>");
					stringBuilder3.AppendLine(ref handler);
				}
			}
		}
		stringBuilder.AppendLine("<h3>2/ TIÊU CHUẨN THIẾT KẾ:</h3>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Mã tiêu chuẩn", "Tên tiêu chuẩn"));
		int num = 1;
		foreach (DesignStandardItem item in model.DanhSachTieuChuan)
		{
			if (item.IsSelected)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(49, 3, stringBuilder2);
				handler.AppendLiteral("<tr><td>");
				handler.AppendFormatted(num++);
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.MaTieuChuan));
				handler.AppendLiteral("</td><td class=\"left\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.TenTieuChuan));
				handler.AppendLiteral("</td></tr>");
				stringBuilder4.AppendLine(ref handler);
			}
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h3>3/ VẬT LIỆU SỬ DỤNG TRONG CÔNG TRÌNH:</h3>");
		if (!string.IsNullOrWhiteSpace(model.VatLieuSuDung))
		{
			string[] array = model.VatLieuSuDung.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text2));
					handler.AppendLiteral("</p>");
					stringBuilder5.AppendLine(ref handler);
				}
			}
		}
		stringBuilder.AppendLine("<h3>4/ PHẦN MỀM ỨNG DỤNG:</h3>");
		if (!string.IsNullOrWhiteSpace(model.PhanMemUngDung))
		{
			string[] array = model.PhanMemUngDung.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text3 = array[i].Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text3));
					handler.AppendLiteral("</p>");
					stringBuilder6.AppendLine(ref handler);
				}
			}
		}
		stringBuilder.AppendLine("<h3>5/ TÀI LIỆU THAM KHẢO KHÁC:</h3>");
		if (!string.IsNullOrWhiteSpace(model.TaiLieuThamKhaoKhac))
		{
			string[] array = model.TaiLieuThamKhaoKhac.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text4 = array[i].Trim();
				if (!string.IsNullOrEmpty(text4))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text4));
					handler.AppendLiteral("</p>");
					stringBuilder7.AppendLine(ref handler);
				}
			}
		}
		stringBuilder.AppendLine("<h3>6/ ĐỊA TẦNG, ĐỊA CHẤT KHU VỰC XÂY DỰNG:</h3>");
		if (model.DanhSachDiaChatLayer.Count <= 0)
		{
			stringBuilder.AppendLine("<p>Theo hồ sơ khảo sát địa chất công trình đính kèm.</p>");
		}
		else
		{
			stringBuilder.AppendLine("<p>Số liệu địa chất công trình theo kết quả khảo sát địa chất:</p>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Tên lớp", "Chiều dày (m)", "γ (kN/m³)", "φ (°)", "c (kPa)", "E (MPa)", "SPT (búa)"));
			int num2 = 1;
			foreach (SoilLayerItem item2 in model.DanhSachDiaChatLayer)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(94, 8, stringBuilder2);
				handler.AppendLiteral("<tr><td>");
				handler.AppendFormatted(num2++);
				handler.AppendLiteral("</td><td class=\"left\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item2.TenLop));
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item2.ChieuDay, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item2.Gamma, "F1");
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item2.Phi, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item2.Cohesion, "F1");
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item2.E, "F0");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item2.SPT);
				handler.AppendLiteral("</td></tr>");
				stringBuilder8.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</table>");
		}
		stringBuilder.AppendLine(ReportHtmlHelper.H2("PHẦN II", "TẢI TRỌNG VÀ TÁC ĐỘNG"));
		stringBuilder.AppendLine("<h3>1/ XÁC ĐỊNH TẢI TRỌNG:</h3>");
		stringBuilder.AppendLine("<p>Tải trọng và tác động lên công trình được xác định theo TCVN 2737:2023. Các giá trị chi tiết về tải trọng thường xuyên, tải trọng tạm thời, hệ số độ tin cậy được trình bày chi tiết trong <b>Phụ lục 01</b>.</p>");
		stringBuilder.AppendLine("<h3>2/ TỔ HỢP TẢI TRỌNG:</h3>");
		stringBuilder.AppendLine("<p>Tổ hợp tải trọng được thiết lập phù hợp với phương pháp tính toán trạng thái giới hạn. Chi tiết các trường hợp tải trọng và ma trận hệ số tổ hợp được xuất tự động từ phần mềm và trình bày trong <b>Phụ lục 02</b>.</p>");
		stringBuilder.AppendLine(ReportHtmlHelper.H2("PHẦN III", "GIẢI PHÁP KẾT CẤU"));
		stringBuilder.AppendLine("<h3>1/ CÁC THÔNG SỐ CƠ BẢN KIẾN TRÚC CÔNG TRÌNH:</h3>");
		stringBuilder.AppendLine("<p>Các thông số kích thước, lưới trục và khẩu độ bám sát thiết kế kiến trúc bản vẽ thi công.</p>");
		stringBuilder.AppendLine("<h3>2/ LỰA CHỌN GIẢI PHÁP KẾT CẤU:</h3>");
		if (!string.IsNullOrWhiteSpace(model.GiaiPhapKetCau))
		{
			string[] array = model.GiaiPhapKetCau.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text5 = array[i].Trim();
				if (!string.IsNullOrEmpty(text5))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text5));
					handler.AppendLiteral("</p>");
					stringBuilder9.AppendLine(ref handler);
				}
			}
		}
		else
		{
			stringBuilder.AppendLine("<p>Công trình được thiết kế theo hệ kết cấu khung bê tông cốt thép, sử dụng phần mềm ETABS để phân tích tĩnh lực học và động lực học.</p>");
		}
		stringBuilder.AppendLine("<h3>3/ SƠ ĐỒ KẾT CẤU:</h3>");
		if (!string.IsNullOrWhiteSpace(model.GiaiPhapMong))
		{
			string[] array = model.GiaiPhapMong.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text6 = array[i].Trim();
				if (!string.IsNullOrEmpty(text6))
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
					handler.AppendLiteral("<p>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text6));
					handler.AppendLiteral("</p>");
					stringBuilder10.AppendLine(ref handler);
				}
			}
		}
		else
		{
			stringBuilder.AppendLine("<p>Hệ thống móng và dầm sàn được mô hình toàn khối. Các liên kết cột - dầm được xem xét là ngàm. Sàn làm việc theo sơ đồ tấm cứng (Diaphragm) truyền tải ngang.</p>");
		}
		stringBuilder.AppendLine(ReportHtmlHelper.H2("PHẦN IV", "TÍNH TOÁN THIẾT KẾ"));
		stringBuilder.AppendLine("<p>Quá trình tính toán chi tiết thiết kế các cấu kiện, kiểm tra võng, nứt, phân tích nội lực và xuất kết quả thép được trình bày minh bạch, bám sát các phụ lục phía sau.</p>");
		if (etabs != null && etabs.IsConnected)
		{
			stringBuilder.AppendLine("<h3>THÔNG TIN MÔ HÌNH ETABS TƯƠNG TÁC</h3>");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("<p><b>File model:</b> ");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(etabs.ModelFileName));
			handler.AppendLiteral("</p>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("<p><b>Số tầng:</b> ");
			handler.AppendFormatted(etabs.NumStories);
			handler.AppendLiteral("</p>");
			stringBuilder12.AppendLine(ref handler);
			if (model.DanhSachTietDienFrame.Count > 0)
			{
				stringBuilder.AppendLine("<p><b>Các loại tiết diện dầm/cột sử dụng:</b></p>");
				stringBuilder.AppendLine("<table style=\"width: auto;\">");
				stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Tiết diện frame"));
				int num3 = 1;
				foreach (string item3 in model.DanhSachTietDienFrame)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
					handler.AppendLiteral("<tr><td>");
					handler.AppendFormatted(num3++);
					handler.AppendLiteral("</td><td class=\"left\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item3));
					handler.AppendLiteral("</td></tr>");
					stringBuilder13.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</table>");
			}
			if (model.DanhSachTietDienArea.Count > 0)
			{
				stringBuilder.AppendLine("<p><b>Các loại tiết diện sàn sử dụng:</b></p>");
				stringBuilder.AppendLine("<table style=\"width: auto;\">");
				stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Tiết diện sàn/vách"));
				int num4 = 1;
				foreach (string item4 in model.DanhSachTietDienArea)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
					handler.AppendLiteral("<tr><td>");
					handler.AppendFormatted(num4++);
					handler.AppendLiteral("</td><td class=\"left\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item4));
					handler.AppendLiteral("</td></tr>");
					stringBuilder14.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</table>");
			}
			if (model.DanhSachVatLieu.Count > 0)
			{
				stringBuilder.AppendLine("<p><b>Vật liệu sử dụng:</b></p>");
				stringBuilder.AppendLine("<table style=\"width: auto;\">");
				stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Tên vật liệu"));
				int num5 = 1;
				foreach (string item5 in model.DanhSachVatLieu)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
					handler.AppendLiteral("<tr><td>");
					handler.AppendFormatted(num5++);
					handler.AppendLiteral("</td><td class=\"left\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item5));
					handler.AppendLiteral("</td></tr>");
					stringBuilder15.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</table>");
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool oA1G4p6vguVIjBMruXK6()
	{
		return dW16Ht6vqLYh78FEiEyr == null;
	}
}
