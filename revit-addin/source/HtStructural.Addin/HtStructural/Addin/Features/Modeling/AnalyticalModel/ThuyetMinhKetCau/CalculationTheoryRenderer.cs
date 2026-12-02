using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class CalculationTheoryRenderer
{
	private static object Bsbfd46voitBpMpD17sN;

	public static string Render(CalculationTheoryOptions model)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ReportHtmlHelper.H2("PHẦN V", "LÝ THUYẾT TÍNH TOÁN (Tùy chọn)"));
		if (model.LyThuyetCot)
		{
			stringBuilder.AppendLine(D8PmXvAUeME());
		}
		if (model.LyThuyetDam)
		{
			stringBuilder.AppendLine(uk4mXBxTaqH());
		}
		if (model.LyThuyetSan)
		{
			stringBuilder.AppendLine(cwemXGOWRRd());
		}
		if (model.LyThuyetMong)
		{
			stringBuilder.AppendLine(zqSmXhu9wg8());
		}
		if (model.LyThuyetGio)
		{
			stringBuilder.AppendLine(CMWmXwCbygh());
		}
		stringBuilder.AppendLine(MpemXQ20398());
		return stringBuilder.ToString();
	}

	private static string D8PmXvAUeME()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>1/ Lý Thuyết Tính Cột (TCVN 5574:2018)</h3>");
		stringBuilder.AppendLine("<h4>a) Mô hình tính toán</h4>");
		stringBuilder.AppendLine("<p>Cột được tính toán theo sơ đồ chịu nén lệch tâm xiên (uốn nén hai phương). Mô hình tính toán theo phương pháp lặp xét đến độ mảnh và hiệu ứng bậc hai (P-Delta).</p>");
		stringBuilder.AppendLine("<h4>b) Kiểm tra điều kiện ổn định</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">λ = l₀/i ≤ [λ]</div>");
		stringBuilder.AppendLine("<p>Trong đó:</p>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li>l₀ — chiều dài tính toán của cột (mm)</li>");
		stringBuilder.AppendLine("<li>i — bán kính quán tính của tiết diện i = √(I/A) (mm)</li>");
		stringBuilder.AppendLine("<li>[λ] — độ mảnh giới hạn: thông thường ≤ 120 (đối với nhà)</li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("<h4>c) Hệ số uốn dọc η (xét uốn nén)</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">η = 1 / (1 - N/N<sub>cr</sub>)</div>");
		stringBuilder.AppendLine("<div class=\"formula\">N<sub>cr</sub> = π²·D / l₀²</div>");
		stringBuilder.AppendLine("<p class=\"note\">Trong đó D là độ cứng chống uốn của tiết diện bê tông cốt thép ở trạng thái giới hạn (TCVN 5574:2018).</p>");
		stringBuilder.AppendLine("<h4>d) Tính toán cốt thép dọc (uốn nén lệch tâm)</h4>");
		stringBuilder.AppendLine("<p>Moment tính toán có kể hệ số η:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">M<sub>x,tt</sub> = η<sub>x</sub> · M<sub>x</sub> ; M<sub>y,tt</sub> = η<sub>y</sub> · M<sub>y</sub></div>");
		stringBuilder.AppendLine("<p>Xác định diện tích thép yêu cầu qua trạng thái giới hạn bề mặt tương tác (N-M-M).</p>");
		stringBuilder.AppendLine("<h4>e) Kiểm tra hàm lượng cốt thép</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">μ = A<sub>s</sub> / (b·h) × 100%</div>");
		stringBuilder.AppendLine("<div class=\"formula\">μ<sub>min</sub> = 0.4% ≤ μ ≤ μ<sub>max</sub> = 6%</div>");
		return stringBuilder.ToString();
	}

	private static string uk4mXBxTaqH()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>2/ Lý Thuyết Tính Dầm (TCVN 5574:2018)</h3>");
		stringBuilder.AppendLine("<h4>a) Tính cốt thép chịu uốn</h4>");
		stringBuilder.AppendLine("<p>Dầm đặt cốt thép chịu mômen uốn (dựa trên biểu đồ nội lực bao):</p>");
		stringBuilder.AppendLine("<div class=\"formula\">A<sub>s</sub> = M / (R<sub>s</sub> · z)</div>");
		stringBuilder.AppendLine("<div class=\"formula\">z = h₀ · (1 - 0.5 · ξ) ; ξ = A<sub>s</sub>·R<sub>s</sub> / (R<sub>b</sub>·b·h₀)</div>");
		stringBuilder.AppendLine("<p class=\"note\">Điều kiện phá hoại dẻo: ξ ≤ ξ<sub>R</sub> ≈ 0.533 (cốt thép CB400V, Bê tông B25).</p>");
		stringBuilder.AppendLine("<h4>b) Tính cốt thép chịu cắt (cốt đai)</h4>");
		stringBuilder.AppendLine("<p>Khả năng chịu cắt tối thiểu của riêng bê tông:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">Q<sub>b,min</sub> = 0.5 · R<sub>bt</sub> · b · h₀</div>");
		stringBuilder.AppendLine("<p>Nếu Q > Q<sub>b,min</sub>, cốt đai cần chịu phần lực cắt chênh lệch (kiểm tra điều kiện mặt cắt nghiêng):</p>");
		stringBuilder.AppendLine("<div class=\"formula\">q<sub>sw</sub> = R<sub>sw</sub> · A<sub>sw</sub> / s ≥ (Q - Q<sub>b</sub>) / h₀</div>");
		stringBuilder.AppendLine("<h4>c) Tính độ võng</h4>");
		stringBuilder.AppendLine("<p>Kiểm tra độ võng theo TTGH 2 (sử dụng bình thường):</p>");
		stringBuilder.AppendLine("<div class=\"formula\">f = 5·q·L⁴ / (384·B) ≤ [f]</div>");
		stringBuilder.AppendLine("<p>B là độ cứng chống uốn rấy kể đến vết nứt và từ biến của bê tông.</p>");
		stringBuilder.AppendLine("<h4>d) Kiểm tra nứt</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">a<sub>crc</sub> = φ<sub>1</sub> · φ<sub>2</sub> · φ<sub>3</sub> · (σ<sub>s</sub>/E<sub>s</sub>) · l<sub>s</sub></div>");
		stringBuilder.AppendLine("<p class=\"note\">Yêu cầu: a<sub>crc</sub> ≤ [a<sub>crc</sub>] = 0.3mm (bình thường), 0.2mm (ẩm tĩnh).</p>");
		return stringBuilder.ToString();
	}

	private static string cwemXGOWRRd()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>3/ Lý Thuyết Tính Sàn (TCVN 5574:2018)</h3>");
		stringBuilder.AppendLine("<p>Sàn thiết kế dạng bản phẳng có/không có dầm chìm. Nội lực được trích xuất tự động qua lưới phần tử hữu hạn (Mesh) hoặc dải thiết kế (Design Strip).</p>");
		stringBuilder.AppendLine("<h4>a) Phân chia dải Moment</h4>");
		stringBuilder.AppendLine("<ul><li><b>Column strip (Dải trên cột):</b> Chiều rộng bề mặt = min(L₁, L₂)/2 quanh trục nhịp. Cắt dọc lấy 60% M(+) và 75% M(-).</li>");
		stringBuilder.AppendLine("<li><b>Middle strip (Dải giữa nhịp):</b> Phần còn lại giữa khu vực hai dải cột. Cắt dọc lấy 40% M(+) và 25% M(-).</li></ul>");
		stringBuilder.AppendLine("<h4>b) Tính toán cốt thép uốn bản sàn</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">A<sub>s</sub> = M / (R<sub>s</sub> · h₀ · (1 - 0.5·ξ))</div>");
		stringBuilder.AppendLine("<p class=\"note\">Giới hạn hàm lượng cốt thép cấu tạo bản: μ<sub>min</sub> = 0.1% ~ 0.15%.</p>");
		stringBuilder.AppendLine("<h4>c) Kiểm tra chọc thủng sàn (Punching Shear)</h4>");
		stringBuilder.AppendLine("<p>Kiểm tra chọc thủng sàn tại vị trí cột (hoặc vách lõi) truyền tải trọng tập trung cực đại:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">F ≤ F<sub>b,ult</sub> + F<sub>sw,ult</sub></div>");
		stringBuilder.AppendLine("<p>Sức kháng cắt chọc thủng của riêng bê tông:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">F<sub>b,ult</sub> = R<sub>bt</sub> · u · h₀</div>");
		stringBuilder.AppendLine("<ul><li>u — chu vi tiết diện tới hạn (cách mép cột một đoạn h₀/2)</li>");
		stringBuilder.AppendLine("<li>h₀ — chiều cao làm việc của bản sàn tại vị trí xét chọc thủng</li></ul>");
		stringBuilder.AppendLine("<p>Sức kháng cắt chọc thủng cốt ngang (nếu bố trí thép chống chọc thủng):</p>");
		stringBuilder.AppendLine("<div class=\"formula\">F<sub>sw,ult</sub> = 0.8 · q<sub>sw</sub> · u</div>");
		return stringBuilder.ToString();
	}

	private static string zqSmXhu9wg8()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>4/ Lý Thuyết Tính Móng (TCVN 9362:2012 / TCVN 10304:2014)</h3>");
		stringBuilder.AppendLine("<h4>a) Sức chịu tải của Nền đất (Móng Đơn/Băng)</h4>");
		stringBuilder.AppendLine("<p>Kiểm tra áp lực truyền xuống nền đáy móng không vượt quá cường độ tiêu chuẩn của đất nền R:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">p<sub>max,min</sub> = N / (B·L) ± M / W ≤ [p]</div>");
		stringBuilder.AppendLine("<div class=\"formula\">p<sub>max</sub> ≤ 1.2·R &nbsp;;&nbsp; p<sub>tb</sub> ≤ R</div>");
		stringBuilder.AppendLine("<div class=\"formula\">R = (A·b·γ + B·d·γ' + C·c) · m₁ · m₂ / k<sub>tc</sub></div>");
		stringBuilder.AppendLine("<p class=\"note\">A, B, C: Hệ số sức chịu tải tra bảng phụ thuộc góc ma sát trong φ.</p>");
		stringBuilder.AppendLine("<h4>b) Sức chịu tải của Cọc (Móng Cọc)</h4>");
		stringBuilder.AppendLine("<p>Xác định sức chịu tải của cọc theo đất nền bằng phương pháp cơ lý (Hoặc xuyên tiêu chuẩn SPT bổ trợ):</p>");
		stringBuilder.AppendLine("<div class=\"formula\">P<sub>a,nền</sub> = (γ<sub>c</sub> / γ<sub>0</sub>) · [γ<sub>cq</sub>·q<sub>b</sub>·F + u·Σ(γ<sub>cf</sub>·f<sub>i</sub>·l<sub>i</sub>)]</div>");
		stringBuilder.AppendLine("<p>Sức chịu tải cọc theo vật liệu bê tông cốt thép:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">P<sub>a,vl</sub> = φ · (R<sub>b</sub>·A<sub>b</sub> + R<sub>sc</sub>·A<sub>s</sub>)</div>");
		stringBuilder.AppendLine("<h4>c) Kiểm tra Lún</h4>");
		stringBuilder.AppendLine("<p>Tính lún theo phương pháp cộng lún từng lớp phân tố. Điều kiện giới hạn lún:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">S = Σ [ (p₀·h<sub>i</sub>) / E<sub>i</sub> ] · β ≤ [S]</div>");
		stringBuilder.AppendLine("<p class=\"note\">Móng cọc đài thấp xem như móng khối quy ước có góc mở α.</p>");
		return stringBuilder.ToString();
	}

	private static string CMWmXwCbygh()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>5/ Lý Thuyết Tải Gió (TCVN 2737:2023)</h3>");
		stringBuilder.AppendLine("<p>Tải trọng gió tác dụng lên công trình theo TCVN 2737:2023 đã loại bỏ khái niệm phần tĩnh/phần động riêng rẽ, thay vào đó gộp chung thành Áp Lực Gió Tiêu Chuẩn bao gồm luôn hiệu ứng giật thông qua hệ số G<sub>f</sub>.</p>");
		stringBuilder.AppendLine("<h4>a) Áp lực gió tiêu chuẩn</h4>");
		stringBuilder.AppendLine("<div class=\"formula\">W<sub>k</sub> = W<sub>3s,10</sub> · k(z) · c · G<sub>f</sub></div>");
		stringBuilder.AppendLine("<p>Trong đó:</p>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li>W<sub>3s,10</sub> — Áp lực gió cơ sở thời gian 3s chu kỳ lặp 10 năm tra cứu theo Phụ Lục F - TCVN 2737:2023 đối với từng Tỉnh/Huyện tương ứng (kN/m²).</li>");
		stringBuilder.AppendLine("<li>k(z) — Hệ số mức độ rủi ro địa hình theo độ cao tương ứng với các dạng địa hình A, B, C.</li>");
		stringBuilder.AppendLine("<li>c — Hệ số khí động học (c > 0 đối với mặt đón gió, c < 0 đối với mặt khuất gió hoặc hút gió).</li>");
		stringBuilder.AppendLine("<li>G<sub>f</sub> — Hệ số hiệu ứng giật động lực học (Gust effect factor) xét sự nhạy cảm của dao động bản thân hệ kết cấu.</li>");
		stringBuilder.AppendLine("</ul>");
		return stringBuilder.ToString();
	}

	private static string MpemXQ20398()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>6/ Lý Thuyết Động Đất (TCVN 9386:2012)</h3>");
		stringBuilder.AppendLine("<p>Công trình được thiết kế kháng chấn theo tiêu chuẩn TCVN 9386:2012 (tương đương Eurocode 8). Phép phân tích đàn hồi đa phổ phản ứng được áp dụng (Response Spectrum Analysis).</p>");
		stringBuilder.AppendLine("<h4>a) Phổ thiết kế nền (Design Spectrum)</h4>");
		stringBuilder.AppendLine("<p>Đồ thị phổ phản ứng thiết kế được xây dựng theo gia tốc nền thiết kế (a<sub>gR</sub>) phụ thuộc tọa độ, hệ số tầm quan trọng của công trình (γ<sub>I</sub>) và cấp đất nền.</p>");
		stringBuilder.AppendLine("<div class=\"formula\">S<sub>d</sub>(T) = a<sub>g</sub> · S · [ 2.5 / q ]</div>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li>a<sub>g</sub> = γ<sub>I</sub> · a<sub>gR</sub> : Gia tốc thiết kế nền Ground Acceleration</li>");
		stringBuilder.AppendLine("<li>S : Hệ số nền theo loại đất (A, B, C, D)</li>");
		stringBuilder.AppendLine("<li>q : Hệ số ứng xử (Behavior factor) quyết định khả năng tiêu tán năng lượng dạng dẻo dẻo của khung kết cấu. Trị số q thường là ~3.0 đến ~4.0 đối với khung BTCT cốt cứng.</li>");
		stringBuilder.AppendLine("<li>T : Chu kỳ dao động tự nhiên theo Mode.</li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("<h4>b) Khối lượng tham gia dao động (Modal Mass)</h4>");
		stringBuilder.AppendLine("<p>Phương pháp chồng chất phổ yêu cầu số lượng các dạng dao động (Modes) được tính toán thỏa mãn tổng khối lượng hữu hiệu tham gia của các Mode phải đạt tối thiểu <strong>90%</strong> tổng khối lượng công trình nằm trong mô hình dao động.</p>");
		stringBuilder.AppendLine("<div class=\"formula\">Σ M<sub>eff,i</sub> ≥ 90% M<sub>total</sub></div>");
		stringBuilder.AppendLine("<h4>c) Tổ hợp nội lực không gian</h4>");
		stringBuilder.AppendLine("<p>Tác động địa chấn từ 2 phương giao nhau được kết hợp qua quy tắc khai căn bậc hai tổng bình phương (SRSS) hoặc hệ số phương (1.0 : 0.3) tức quy tắc 30%:</p>");
		stringBuilder.AppendLine("<div class=\"formula\">E = E<sub>x</sub> ⊕ 0.3·E<sub>y</sub></div>");
		stringBuilder.AppendLine("<div class=\"formula\">E = 0.3·E<sub>x</sub> ⊕ E<sub>y</sub></div>");
		return stringBuilder.ToString();
	}

	internal static bool a1tMsi6vkmevoTbwKSbk()
	{
		return Bsbfd46voitBpMpD17sN == null;
	}
}
