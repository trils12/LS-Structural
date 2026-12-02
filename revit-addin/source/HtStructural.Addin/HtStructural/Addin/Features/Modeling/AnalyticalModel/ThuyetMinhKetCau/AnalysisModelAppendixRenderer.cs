using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class AnalysisModelAppendixRenderer
{
	internal static object SugefO6BVtGaAVS4tpjH;

	public static string b8qmX1ASWaT(EtabsCaptureViewModel etabsCaptureViewModel_0, object object_1, object object_2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 03", "MÔ HÌNH PHÂN TÍCH KẾT CẤU – NỘI LỰC"));
		stringBuilder.AppendLine("<h3>1/ Sơ Đồ Khung Không Gian và Mặt Bằng Kết Cấu</h3>");
		if (etabsCaptureViewModel_0.DanhSachAnhDaChup.Count == 0)
		{
			stringBuilder.AppendLine("<div class=\"note\" style=\"border: 1px dashed #ccc; padding: 10px; background: #fffdf5;\">");
			stringBuilder.AppendLine("<p><strong>[P4] Chưa có bản vẽ nào:</strong> Kỹ sư có thể dùng chức năng [Bật Khung Chụp Màn Hình] ở Tab Nhập Liệu để tự do lấy những bức ảnh đẹp nhất từ cửa sổ ETABS và trích xuất tự động vào phần này.</p>");
			stringBuilder.AppendLine("<p>Xin vui lòng chụp khung nhìn từ ETABS và dán thủ công vào nội dung Thuyết minh này.</p>");
			stringBuilder.AppendLine("</div>");
			return stringBuilder.ToString();
		}
		int num = 0;
		foreach (CapturedImageItem item in etabsCaptureViewModel_0.DanhSachAnhDaChup)
		{
			if (File.Exists(item.ImagePath))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<h4>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.TenHienThi));
				handler.AppendLiteral("</h4>");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(173, 1, stringBuilder2);
				handler.AppendLiteral("<img class=\"report-img\" src=\"file:///");
				handler.AppendFormatted(item.ImagePath.Replace('\\', '/'));
				handler.AppendLiteral("\" style=\"max-width: 100%; object-fit: contain; margin-bottom: 20px; border: 1px solid #ccc; box-shadow: 2px 2px 7px rgba(0,0,0,0.1);\" />");
				stringBuilder4.AppendLine(ref handler);
				num++;
			}
		}
		if (num == 0)
		{
			stringBuilder.AppendLine("<p class=\"note\">Có lỗi khi tham chiếu đường dẫn ảnh. Xin thử chụp lại.</p>");
		}
		return stringBuilder.ToString();
	}

	internal static bool vXvhG06BnDLBbix6D0pG()
	{
		return SugefO6BVtGaAVS4tpjH == null;
	}
}
