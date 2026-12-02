using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingExcelExporter
{
	internal static object X6O0BnQz3OLdHOU9rKH4;

	public static void kg39ffrdALk(object object_1, List<RobotPadBatchFootingRow> list_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.Worksheets[1];
				val3.Name = "Tong_Hop";
				int num = 1;
				val3.Cells[num, 1] = "BẢNG TỔNG HỢP KẾT QUẢ TÍNH TOÁN MÓNG ĐƠN";
				dynamic val4 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 10]);
				val4.Merge();
				val4.Font.Bold = true;
				val4.Font.Size = 14;
				num += 2;
				string[] array = new string[27]
				{
					"Tên Móng", "Point", "Lx (m)", "Ly (m)", "bc (m)", "hc (m)", "Hr (m)", "Df (m)", "Combo SLS", "Combo ULS",
					"Nz (ULS)", "Mx (ULS)", "My (ULS)", "Qx (ULS)", "Qy (ULS)", "Rtc (kN/m2)", "Thỏa Đất nền", "X.Thủng", "Trượt", "Lật",
					"Mx", "As Yêu cầu X", "Thép X", "My", "As Yêu cầu Y", "Thép Y", "Đánh giá"
				};
				for (int i = 0; i < array.Length; i++)
				{
					val3.Cells[num, i + 1] = array[i];
				}
				dynamic val5 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
				val5.Font.Bold = true;
				val5.Interior.Color = 14277081;
				val5.Borders.LineStyle = 1;
				num++;
				foreach (RobotPadBatchFootingRow item in list_0)
				{
					val3.Cells[num, 1] = item.TenMong;
					val3.Cells[num, 2] = item.Point;
					val3.Cells[num, 3] = item.Bx_m;
					val3.Cells[num, 4] = item.By_m;
					val3.Cells[num, 5] = item.Cx_m;
					val3.Cells[num, 6] = item.Cy_m;
					val3.Cells[num, 7] = item.Hr_m;
					val3.Cells[num, 8] = item.Df_m;
					val3.Cells[num, 9] = item.ComboSLS;
					val3.Cells[num, 10] = item.ComboULS;
					val3.Cells[num, 11] = Math.Round(item.Nz_ULS, 2);
					val3.Cells[num, 12] = Math.Round(item.Mx_ULS, 2);
					val3.Cells[num, 13] = Math.Round(item.My_ULS, 2);
					val3.Cells[num, 14] = Math.Round(item.Qx_ULS, 2);
					val3.Cells[num, 15] = Math.Round(item.Qy_ULS, 2);
					val3.Cells[num, 16] = Math.Round(item.Rtc, 2);
					val3.Cells[num, 17] = ((!item.KTraDatNen) ? "NOT" : "OK");
					val3.Cells[num, 17].Font.Color = ((!item.KTraDatNen) ? 255 : 32768);
					val3.Cells[num, 18] = ((!item.KTraXThung) ? "NOT" : "OK");
					val3.Cells[num, 18].Font.Color = ((!item.KTraXThung) ? 255 : 32768);
					val3.Cells[num, 19] = ((!item.KTraTruot) ? "NOT" : "OK");
					val3.Cells[num, 19].Font.Color = ((!item.KTraTruot) ? 255 : 32768);
					val3.Cells[num, 20] = ((!item.KTraLat) ? "NOT" : "OK");
					val3.Cells[num, 20].Font.Color = ((!item.KTraLat) ? 255 : 32768);
					val3.Cells[num, 21] = Math.Round(item.Mx, 2);
					val3.Cells[num, 22] = Math.Round(item.As_req_x, 1);
					val3.Cells[num, 23] = $"Φ{item.Dia_x} a{item.Spacing_x}";
					val3.Cells[num, 24] = Math.Round(item.My, 2);
					val3.Cells[num, 25] = Math.Round(item.As_req_y, 1);
					val3.Cells[num, 26] = $"Φ{item.Dia_y} a{item.Spacing_y}";
					val3.Cells[num, 27] = ((!item.IsPass) ? "FAILED" : "OK");
					val3.Cells[num, 27].Font.Bold = true;
					val3.Cells[num, 27].Font.Color = ((!item.IsPass) ? 255 : 32768);
					dynamic val6 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
					val6.Borders.LineStyle = 1;
					num++;
				}
				if (num > 4)
				{
					val3.Range(val3.Cells[4, 3], val3.Cells[num - 1, 8]).NumberFormat = "0.00";
					val3.Range(val3.Cells[4, 11], val3.Cells[num - 1, 16]).NumberFormat = "0.00";
					val3.Range(val3.Cells[4, 21], val3.Cells[num - 1, 22]).NumberFormat = "0.00";
					val3.Range(val3.Cells[4, 24], val3.Cells[num - 1, 25]).NumberFormat = "0.00";
				}
				val3.Columns.AutoFit();
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				hashSet.Add("Tong_Hop");
				foreach (RobotPadBatchFootingRow item2 in list_0)
				{
					if (item2.FullResult != null)
					{
						dynamic val7 = val2.Worksheets.Count;
						dynamic val8 = val2.Worksheets.Add(After: val2.Worksheets[val7]);
						string text = item2.TenMong.Replace(":", "").Replace("/", "").Replace("\\", "")
							.Replace("?", "")
							.Replace("*", "")
							.Replace("[", "")
							.Replace("]", "");
						if (text.Length > 31)
						{
							text = text.Substring(0, 31);
						}
						string text2 = text;
						int num2 = 1;
						while (hashSet.Contains(text))
						{
							string text3 = $"_{num2}";
							text = ((text2.Length + text3.Length > 31) ? (text2.Substring(0, 31 - text3.Length) + text3) : (text2 + text3));
							num2++;
						}
						hashSet.Add(text);
						val8.Name = text;
						PadFootingExcelExporter.ExportDetailedSheet(val8, item2.FullResult, item2.TenMong);
					}
				}
				val2.SaveAs((string)object_1);
				return;
			}
			throw new Exception("Microsoft Excel is not installed on this machine.");
		}
		catch (Exception ex)
		{
			throw new Exception("Lỗi khi xuất Excel: " + ex.Message);
		}
		finally
		{
			if (val2 != null)
			{
				try
				{
					val2.Close(false);
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				try
				{
					val.Quit();
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private static void ExportDetailedSheet(dynamic worksheet, RobotPadFootingResult r, string tenMong)
	{
		int num = 1;
		worksheet.Cells[num, 1] = "THUYẾT MINH TÍNH TOÁN MÓNG ĐƠN: " + tenMong;
		dynamic val = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, 7]);
		val.Merge();
		val.Font.Bold = true;
		val.Font.Size = 14;
		num += 2;
		worksheet.Cells[num, 1] = "1. PHẢN LỰC";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		string[] array = new string[7] { "Loại tổ hợp", "Tên Combo", "Qx (kN)", "Qy (kN)", "Nz (kN)", "Mx (kN.m)", "My (kN.m)" };
		for (int i = 0; i < array.Length; i++)
		{
			worksheet.Cells[num, i + 1] = array[i];
		}
		dynamic val2 = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, array.Length]);
		val2.Font.Bold = true;
		val2.Interior.Color = 14277081;
		val2.Borders.LineStyle = 1;
		num++;
		if (r.UlsForce != null)
		{
			worksheet.Cells[num, 1] = "Tải TT (ULS)";
			worksheet.Cells[num, 2] = r.UlsForce.LoadCase;
			worksheet.Cells[num, 3] = r.UlsForce.Qx;
			worksheet.Cells[num, 4] = r.UlsForce.Qy;
			worksheet.Cells[num, 5] = r.UlsForce.Nz;
			worksheet.Cells[num, 6] = r.UlsForce.Mx;
			worksheet.Cells[num, 7] = r.UlsForce.My;
			worksheet.Range(worksheet.Cells[num, 3], worksheet.Cells[num, 7]).NumberFormat = "0.00";
			worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, array.Length]).Borders.LineStyle = 1;
			num++;
		}
		if (r.SlsForce != null)
		{
			worksheet.Cells[num, 1] = "Tải TC (SLS)";
			worksheet.Cells[num, 2] = r.SlsForce.LoadCase;
			worksheet.Cells[num, 3] = r.SlsForce.Qx;
			worksheet.Cells[num, 4] = r.SlsForce.Qy;
			worksheet.Cells[num, 5] = r.SlsForce.Nz;
			worksheet.Cells[num, 6] = r.SlsForce.Mx;
			worksheet.Cells[num, 7] = r.SlsForce.My;
			worksheet.Range(worksheet.Cells[num, 3], worksheet.Cells[num, 7]).NumberFormat = "0.00";
			worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, array.Length]).Borders.LineStyle = 1;
			num++;
		}
		num++;
		worksheet.Cells[num, 1] = "2. ĐIỀU KIỆN CHUNG";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "- Tiết diện cột bc × hc =";
		worksheet.Cells[num, 2] = $"xc = {r.Config.bc_m:F2} m";
		worksheet.Cells[num, 3] = $"yc = {r.Config.hc_m:F2} m";
		num++;
		worksheet.Cells[num, 1] = "- Kích thước móng Lx × Ly =";
		worksheet.Cells[num, 2] = $"Lx = {r.Config.Lx_m:F2} m";
		worksheet.Cells[num, 3] = $"Ly = {r.Config.Ly_m:F2} m";
		num++;
		worksheet.Cells[num, 1] = "- Độ lệch tâm cột ex × ey =";
		worksheet.Cells[num, 2] = $"ex = {r.Config.ex_m:F2} m";
		worksheet.Cells[num, 3] = $"ey = {r.Config.ey_m:F2} m";
		num++;
		worksheet.Cells[num, 1] = "- Chiều cao móng / Sâu chôn =";
		worksheet.Cells[num, 2] = $"Hf = {r.Config.Hr_m:F2} m";
		worksheet.Cells[num, 3] = $"Df = {r.Config.Df_m:F2} m";
		num++;
		worksheet.Cells[num, 1] = "- Lớp BTBV / Chiều cao h0 =";
		worksheet.Cells[num, 2] = $"a = {r.Config.Cover_mm} mm";
		worksheet.Cells[num, 3] = $"ho = {r.Config.ho_m:F2} m";
		num++;
		worksheet.Cells[num, 1] = "- Diện tích móng Af =";
		worksheet.Cells[num, 2] = $"{r.Config.Af_m2:F3} m2";
		num++;
		worksheet.Cells[num, 1] = "- Mômen chống uốn Wx, Wy =";
		worksheet.Cells[num, 2] = $"Wx = {r.Config.Wx_m3:F3} m3";
		worksheet.Cells[num, 3] = $"Wy = {r.Config.Wy_m3:F3} m3";
		num++;
		worksheet.Cells[num, 1] = "- Tải tôn nền / Hoạt tải nền =";
		worksheet.Cells[num, 2] = $"h_tn = {r.Config.ho_basement_mm:F2} mm";
		num++;
		worksheet.Cells[num, 1] = "* Vật liệu Bê tông:";
		worksheet.Cells[num, 2] = $"Rb = {r.Config.Rb_MPa:F1} MPa";
		worksheet.Cells[num, 3] = $"Rbt = {r.Config.Rbt_MPa:F2} MPa";
		num++;
		worksheet.Cells[num, 1] = "* Vật liệu Cốt thép:";
		worksheet.Cells[num, 2] = $"Rs = {r.Config.Rs_MPa:F0} MPa";
		num++;
		worksheet.Cells[num, 1] = "* Trọng lượng riêng trung bình:";
		worksheet.Cells[num, 2] = $"γ_tb = {r.Config.GammaTB:F1} kN/m³";
		num++;
		worksheet.Cells[num, 1] = "* Áp lực tính toán đất nền (Rtc):";
		worksheet.Cells[num, 2] = $"{r.R_kN_m2:F1} kN/m²";
		worksheet.Cells[num, 2].Font.Bold = true;
		worksheet.Cells[num, 2].Font.Color = 255;
		num += 2;
		worksheet.Cells[num, 1] = "3. KIỂM TRA ỨNG SUẤT DƯỚI ĐÁY MÓNG";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "Kiểm tra với tổ hợp tiêu chuẩn (SLS):";
		worksheet.Cells[num, 1].Font.Italic = true;
		num++;
		worksheet.Cells[num, 1] = "  p_tb = N/Af + γtb×Df";
		worksheet.Cells[num, 3] = $"{r.ptb:F2} kN/m²";
		worksheet.Cells[num, 4] = $"≤ R = {r.R_kN_m2:F2}";
		worksheet.Cells[num, 5] = ((r.ptb > r.R_kN_m2) ? "NOT" : "OK");
		worksheet.Cells[num, 5].Font.Bold = true;
		worksheet.Cells[num, 5].Font.Color = ((r.ptb > r.R_kN_m2) ? 255 : 32768);
		num++;
		worksheet.Cells[num, 1] = "  p_max = N/Af + |Mx|/Wx + |My|/Wy + γtb×Df";
		worksheet.Cells[num, 3] = $"{r.pmax:F2} kN/m²";
		worksheet.Cells[num, 4] = $"≤ 1.2R = {r.R_12_kN_m2:F2}";
		worksheet.Cells[num, 5] = ((r.pmax > r.R_12_kN_m2) ? "NOT" : "OK");
		worksheet.Cells[num, 5].Font.Bold = true;
		worksheet.Cells[num, 5].Font.Color = ((r.pmax > r.R_12_kN_m2) ? 255 : 32768);
		num++;
		worksheet.Cells[num, 1] = "  p_min = N/Af - |Mx|/Wx - |My|/Wy + γtb×Df";
		worksheet.Cells[num, 3] = $"{r.pmin:F2} kN/m²";
		worksheet.Cells[num, 4] = "≥ 0";
		worksheet.Cells[num, 5] = ((r.pmin < 0.0) ? "NOT" : "OK");
		worksheet.Cells[num, 5].Font.Bold = true;
		worksheet.Cells[num, 5].Font.Color = ((r.pmin < 0.0) ? 255 : 32768);
		num++;
		num++;
		worksheet.Cells[num, 1] = "4. KIỂM TRA CHIỀU CAO MÓNG (CHỌC THỦNG)";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "* TH1: Tháp xuyên thủng xung quanh";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Lực gây đâm thủng Nct₁ (kN) =";
		worksheet.Cells[num, 3] = $"{r.Nct_TH1:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Lực kháng thủng Nkt₁ = 0.75×Rbt×um×ho (kN) =";
		worksheet.Cells[num, 3] = $"{r.Nkt_TH1:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Kết quả: Nct₁ ≤ Nkt₁ →";
		worksheet.Cells[num, 3] = ((r.Nct_TH1 > r.Nkt_TH1) ? "NOT" : "OK");
		worksheet.Cells[num, 3].Font.Bold = true;
		worksheet.Cells[num, 3].Font.Color = ((r.Nct_TH1 > r.Nkt_TH1) ? 255 : 32768);
		num++;
		worksheet.Cells[num, 1] = "* TH2: Tháp xuyên thủng 1 mặt bên";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Lực gây đâm thủng Nct₂_max (kN) =";
		worksheet.Cells[num, 3] = $"{r.Nct_TH2_max:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Lực kháng thủng Nkt₂ (kN) =";
		worksheet.Cells[num, 3] = $"{r.Nkt_TH2:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Kết quả: Nct₂ ≤ Nkt₂ →";
		worksheet.Cells[num, 3] = ((r.Nct_TH2_max > r.Nkt_TH2) ? "NOT" : "OK");
		worksheet.Cells[num, 3].Font.Bold = true;
		worksheet.Cells[num, 3].Font.Color = ((r.Nct_TH2_max > r.Nkt_TH2) ? 255 : 32768);
		num++;
		num++;
		worksheet.Cells[num, 1] = "5. KIỂM TRA ỔN ĐỊNH TRƯỢT ĐÁY MÓNG";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  - Góc nội ma sát φ =";
		worksheet.Cells[num, 3] = $"{r.Config.PhiII_deg:F2}°";
		num++;
		worksheet.Cells[num, 1] = "  - Lực dính c =";
		worksheet.Cells[num, 3] = $"{r.Config.cII:F2} kN/m²";
		num++;
		worksheet.Cells[num, 1] = "  Lực chống trượt Hct = N×tan(φ) + c×Af (kN) =";
		worksheet.Cells[num, 3] = $"{r.Hct:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Lực gây trượt Hmax = max(|Qx|,|Qy|) (kN) =";
		worksheet.Cells[num, 3] = $"{r.Hmax:F2}";
		num++;
		worksheet.Cells[num, 1] = "  k = Hct / Hmax =";
		worksheet.Cells[num, 3] = $"{r.k_sliding:F2}";
		worksheet.Cells[num, 3].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Kiểm tra: k ≥ 1.2 →";
		worksheet.Cells[num, 3] = ((r.k_sliding < 1.2) ? "NOT" : "OK");
		worksheet.Cells[num, 3].Font.Bold = true;
		worksheet.Cells[num, 3].Font.Color = ((r.k_sliding < 1.2) ? 255 : 32768);
		num++;
		num++;
		worksheet.Cells[num, 1] = "6. KIỂM TRA LẬT";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "Trục X:";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Momen giữ Mcl_x (kN.m) =";
		worksheet.Cells[num, 3] = $"{r.Mcl_x:F2}";
		num++;
		worksheet.Cells[num, 1] = "  Momen lật M_lật_x (kN.m) =";
		worksheet.Cells[num, 3] = $"{r.M_latt_x:F2}";
		num++;
		bool flag = !(r.M_latt_x > 0.0) || r.ki_x >= 1.5;
		worksheet.Cells[num, 1] = "  k_x = Mcl/Mlật =";
		worksheet.Cells[num, 3] = $"{r.ki_x:F2}";
		worksheet.Cells[num, 4] = (flag ? "OK" : "NOT");
		worksheet.Cells[num, 4].Font.Bold = true;
		worksheet.Cells[num, 4].Font.Color = ((!flag) ? 255 : 32768);
		num++;
		worksheet.Cells[num, 1] = "Trục Y:";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  k_y = Mcl_y / M_lật_y =";
		worksheet.Cells[num, 3] = $"{r.ki_y:F2}";
		bool flag2 = !(r.M_latt_y > 0.0) || r.ki_y >= 1.5;
		worksheet.Cells[num, 4] = (flag2 ? "OK" : "NOT");
		worksheet.Cells[num, 4].Font.Bold = true;
		worksheet.Cells[num, 4].Font.Color = (flag2 ? 32768 : 255);
		num++;
		num++;
		worksheet.Cells[num, 1] = "7. TÍNH TOÁN CỐT THÉP MÓNG";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "* Cốt thép phương X:";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Momen thiết kế My (kN.m) =";
		worksheet.Cells[num, 3] = $"{r.My_design:F2}";
		num++;
		worksheet.Cells[num, 1] = "  As yêu cầu (mm²/m) =";
		worksheet.Cells[num, 3] = $"{r.As_req_x:F1}";
		num++;
		worksheet.Cells[num, 1] = "  → Chọn thép:";
		worksheet.Cells[num, 3] = $"Φ{r.Chosen_x?.Diameter_mm ?? 0} a{r.Chosen_x?.Spacing_mm ?? 0}";
		worksheet.Cells[num, 3].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "* Cốt thép phương Y:";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "  Momen thiết kế Mx (kN.m) =";
		worksheet.Cells[num, 3] = $"{r.Mx_design:F2}";
		num++;
		worksheet.Cells[num, 1] = "  As yêu cầu (mm²/m) =";
		worksheet.Cells[num, 3] = $"{r.As_req_y:F1}";
		num++;
		worksheet.Cells[num, 1] = "  → Chọn thép:";
		worksheet.Cells[num, 3] = $"Φ{r.Chosen_y?.Diameter_mm ?? 0} a{r.Chosen_y?.Spacing_mm ?? 0}";
		worksheet.Cells[num, 3].Font.Bold = true;
		num++;
		num++;
		if (r.SettlementLayers != null && r.SettlementLayers.Count > 0)
		{
			worksheet.Cells[num, 1] = "8. KIỂM TRA LÚN TỪNG LỚP";
			worksheet.Cells[num, 1].Font.Bold = true;
			num++;
			string[] array2 = new string[11]
			{
				"Điểm", "z (m)", "2z/b", "K_0", "γ_i (kN/m³)", "σ_gl (kN/m²)", "σ_bt (kN/m²)", "S_i (cm)", "E (kN/m²)", "0.2σ_bt",
				"Kiểm tra"
			};
			for (int j = 0; j < array2.Length; j++)
			{
				worksheet.Cells[num, j + 1] = array2[j];
			}
			dynamic val3 = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, array2.Length]);
			val3.Font.Bold = true;
			val3.Interior.Color = 14277081;
			val3.Borders.LineStyle = 1;
			num++;
			foreach (RobotPadSettlementLayerRow settlementLayer in r.SettlementLayers)
			{
				worksheet.Cells[num, 1] = settlementLayer.LayerId;
				worksheet.Cells[num, 2] = Math.Round(settlementLayer.z_m, 2);
				worksheet.Cells[num, 3] = Math.Round(settlementLayer.TwoZ_B, 2);
				worksheet.Cells[num, 4] = Math.Round(settlementLayer.K0, 3);
				worksheet.Cells[num, 5] = Math.Round(settlementLayer.Gamma_i_kN_m3, 2);
				worksheet.Cells[num, 6] = Math.Round(settlementLayer.SigmaGl_kN_m2, 2);
				worksheet.Cells[num, 7] = Math.Round(settlementLayer.SigmaBt_kN_m2, 2);
				worksheet.Cells[num, 8] = Math.Round(settlementLayer.S_i_cm, 4);
				worksheet.Cells[num, 9] = Math.Round(settlementLayer.E_i_kN_m2, 0);
				worksheet.Cells[num, 10] = Math.Round(settlementLayer.Limit02SigmaBt, 2);
				worksheet.Cells[num, 11] = settlementLayer.StatusText;
				worksheet.Cells[num, 11].Font.Color = (settlementLayer.IsActiveLimit ? 255 : 32768);
				dynamic val4 = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, array2.Length]);
				val4.Borders.LineStyle = 1;
				num++;
			}
			worksheet.Cells[num, 1] = "Độ lún tổng cộng S_tổng =";
			worksheet.Cells[num, 2] = Math.Round(r.TotalSettlement_cm, 2);
			num += 2;
		}
		worksheet.Cells[num, 1] = "9. BẢNG TỔNG KẾT KIỂM TRA";
		worksheet.Cells[num, 1].Font.Bold = true;
		num++;
		worksheet.Cells[num, 1] = "Hạng mục";
		worksheet.Cells[num, 2] = "Công thức";
		worksheet.Range(worksheet.Cells[num, 2], worksheet.Cells[num, 4]).Merge();
		worksheet.Cells[num, 5] = "Giá trị";
		worksheet.Cells[num, 6] = "So sánh";
		worksheet.Cells[num, 7] = "Giới hạn";
		worksheet.Cells[num, 8] = "Đơn vị";
		worksheet.Cells[num, 9] = "Đánh giá";
		dynamic val5 = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, 9]);
		val5.Font.Bold = true;
		val5.Interior.Color = 14277081;
		val5.Borders.LineStyle = 1;
		num++;
		if (r.AllChecks != null)
		{
			foreach (RobotPadCheckResult allCheck in r.AllChecks)
			{
				worksheet.Cells[num, 1] = allCheck.Label;
				worksheet.Cells[num, 2] = allCheck.Formula;
				worksheet.Range(worksheet.Cells[num, 2], worksheet.Cells[num, 4]).Merge();
				worksheet.Cells[num, 5] = Math.Round(allCheck.Value, 2);
				worksheet.Cells[num, 6] = allCheck.Operator;
				worksheet.Cells[num, 7] = Math.Round(allCheck.Limit, 2);
				worksheet.Cells[num, 8] = allCheck.Unit;
				worksheet.Cells[num, 9] = ((!allCheck.Pass) ? "NOT" : "OK");
				worksheet.Cells[num, 9].Font.Bold = true;
				worksheet.Cells[num, 9].Font.Color = (allCheck.Pass ? 32768 : 255);
				dynamic val6 = worksheet.Range(worksheet.Cells[num, 1], worksheet.Cells[num, 9]);
				val6.Borders.LineStyle = 1;
				num++;
			}
		}
		worksheet.Columns[1].ColumnWidth = 30;
		worksheet.Columns[2].ColumnWidth = 16;
		worksheet.Columns[3].ColumnWidth = 15;
		worksheet.Columns[4].ColumnWidth = 12;
		worksheet.Columns[5].ColumnWidth = 12;
		worksheet.Columns[6].ColumnWidth = 12;
		worksheet.Columns[7].ColumnWidth = 12;
		worksheet.Columns[8].ColumnWidth = 12;
		worksheet.Columns[9].ColumnWidth = 12;
	}

	internal static bool balOfYQzZMGGT6v2MrlV()
	{
		return X6O0BnQz3OLdHOU9rKH4 == null;
	}
}
