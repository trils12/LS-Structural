using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public static class FinPlateCalculator
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public FinPlateComboResult cr;

		public FinPlateCombo c;

		public FinPlateInput p;

		public double H34bRWn4Sm8;

		public Func<FinPlateBoltResult, double> O08bR8kJkRF;

		private static _003C_003Ec__DisplayClass6_0 C6dJSBf43JKICypaQoW0;

		internal void vYwbRIH0xRR(string code, string name, double demand, double capacity, string unit, string formula, string clause, string note = "")
		{
			cr.Checks.Add(Check(code, name, demand, capacity, unit, formula, clause, c.Name, note));
		}

		internal void MBIbRy8yb0Q(string code, string name, double h, double t, double fy, double fu, double x, IEnumerable<double> holes, double centerY = 0.0)
		{
			Tuple<double, double, double> tuple = FinPlateBoltCalculator.pOTxvW9BERl(h, t, holes, p.HoleD);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			double item3 = tuple.Item3;
			if (!(item > 0.0) || !(item2 > 0.0))
			{
				cr.Checks.Add(Notice(code, name, "Không đạt", "Tiết diện thực không hợp lệ."));
				return;
			}
			double value = FinPlateBoltCalculator.lFBxvSdLIZP(c, p, x, centerY + item3) * 1000000.0;
			double num = Math.Abs(c.N * 1000.0 / item) + Math.Abs(value) * Math.Max(Math.Abs(h / 2.0 - item3), Math.Abs((0.0 - h) / 2.0 - item3)) / item2;
			double num2 = 1.5 * Math.Abs(c.V) * 1000.0 / item;
			double num3 = fy / p.GammaM * p.GammaC;
			vYwbRIH0xRR(code + "N", name + " kéo/uốn", num, num3, "MPa", "|N|/An + |M|·ymax/In", "§7.1.1; §8.2.1; mô hình đàn hồi", $"An={item:0.##} mm²; In={item2:0.##} mm⁴; x={x:0.##} mm");
			vYwbRIH0xRR(code + "V", name + " cắt", num2, 0.58 * num3, "MPa", "1,5|V|/An ≤ 0,58fydγc", "§8.2.1; bao trên ứng suất cắt");
			vYwbRIH0xRR(code + "VM", name + " tương tác", Math.Sqrt(num * num + 3.0 * num2 * num2), num3, "MPa", "√(σmax²+3τmax²) ≤ fydγc", "§8.2.1; bao đàn hồi bảo thủ", "Dùng bao trên; không tăng giới hạn bằng 1,15.");
			vYwbRIH0xRR(code + "R", name + " đứt tiết diện thực", Math.Max(0.0, c.N) * 1000.0 / item + Math.Abs(value) * Math.Max(Math.Abs(h / 2.0 - item3), Math.Abs((0.0 - h) / 2.0 - item3)) / item2, fu / p.GammaM / 1.3 * p.GammaC, "MPa", "σkéo,max ≤ fudγc/γu; γu=1,3", "§7.1.1; kiểm tra bổ sung tiết diện thực");
			if (code.StartsWith("P"))
			{
				H34bRWn4Sm8 = Math.Max(H34bRWn4Sm8, Math.Max(0.0, (0.0 - c.N) * 1000.0 / item + Math.Abs(value) * Math.Max(Math.Abs(h / 2.0 - item3), Math.Abs((0.0 - h) / 2.0 - item3)) / item2));
			}
		}

		internal double nhSbRS6fL4F(FinPlateBoltResult x)
		{
			return x.Y - p.SecondaryZ;
		}

		internal static bool Qo1Doyf4ZLiLttqLceTq()
		{
			return C6dJSBf43JKICypaQoW0 == null;
		}
	}

	private static object T1HUWF69V51PG6LxDBdT;

	public static FinPlateCheckItem Check(string code, string name, double demand, double capacity, string unit, string formula, string clause, string combo = "Cấu tạo", string note = "")
	{
		bool flag;
		double? num = ((flag = FinPlateBoltCalculator.QrGxvI2omEJ(demand) && FinPlateBoltCalculator.QrGxvI2omEJ(capacity) && capacity > 0.0 && demand >= 0.0) ? new double?(demand / capacity) : ((double?)null));
		return new FinPlateCheckItem
		{
			Code = code,
			Name = name,
			Demand = demand,
			Capacity = capacity,
			Unit = unit,
			Formula = formula,
			Substitution = ((!flag) ? "Không có sức chịu tải hợp lệ" : $"{demand:0.###} / {capacity:0.###} = {num:0.000}"),
			Ratio = num,
			State = ((!flag) ? "Chưa đủ dữ liệu" : ((num <= 1.000000001) ? "Đạt" : "Không đạt")),
			Clause = clause,
			Combo = combo,
			Note = note
		};
	}

	public static FinPlateCheckItem Notice(string code, string name, string state, string note)
	{
		return new FinPlateCheckItem
		{
			Code = code,
			Name = name,
			State = state,
			Note = note,
			Formula = "—",
			Substitution = note,
			Clause = "Phạm vi mô hình",
			Combo = "Chung"
		};
	}

	public static FinPlateDesignResult Calculate(FinPlateInput input, IEnumerable<FinPlateCombo> loads)
	{
		FinPlateInput finPlateInput = input.Copy();
		FinPlateDesignResult finPlateDesignResult2 = new FinPlateDesignResult
		{
			Input = finPlateInput,
			Loads = (from c in loads
				where c.Selected
				select c.Copy()).ToList()
		};
		List<FinPlateCheckItem> zfTbRfGk1JJ = finPlateDesignResult2.Checks;
		foreach (PropertyInfo item2 in from x in typeof(FinPlateInput).GetProperties()
			where x.PropertyType == typeof(double)
			select x)
		{
			if (!FinPlateBoltCalculator.QrGxvI2omEJ((double)item2.GetValue(finPlateInput)))
			{
				zfTbRfGk1JJ.Add(Notice("INPUT", item2.Name, "Chưa đủ dữ liệu", "Giá trị phải hữu hạn."));
			}
		}
		if (zfTbRfGk1JJ.Count <= 0)
		{
			if (new double[33]
			{
				finPlateInput.PrimaryH, finPlateInput.PrimaryB, finPlateInput.PrimaryTw, finPlateInput.PrimaryTf, finPlateInput.PrimaryFu, finPlateInput.SecondaryH, finPlateInput.SecondaryB, finPlateInput.SecondaryTw, finPlateInput.SecondaryTf, finPlateInput.SecondaryFy,
				finPlateInput.SecondaryFu, finPlateInput.SecondaryFcb, finPlateInput.PlateH, finPlateInput.PlateB, finPlateInput.PlateT, finPlateInput.PlateFy, finPlateInput.PlateFu, finPlateInput.PlateFcb, finPlateInput.GammaM, finPlateInput.GammaC,
				finPlateInput.BoltD, finPlateInput.HoleD, finPlateInput.BoltArea, finPlateInput.BoltFv, finPlateInput.GammaB, finPlateInput.WeldK, finPlateInput.WeldL, finPlateInput.BetaF, finPlateInput.BetaZ, finPlateInput.WeldF,
				finPlateInput.GammaW, finPlateInput.Pitch, finPlateInput.Gauge
			}.Any((double v) => v <= 0.0) || finPlateInput.Rows < 1 || finPlateInput.Rows > 12 || finPlateInput.Columns < 1 || finPlateInput.Columns > 4 || finPlateInput.Rows * finPlateInput.Columns < 2 || finPlateInput.PrimaryR < 0.0 || finPlateInput.SecondaryR < 0.0 || finPlateInput.PrimaryNRd < 0.0 || finPlateInput.PrimaryVRd < 0.0 || finPlateInput.PrimaryMRd < 0.0 || !(finPlateInput.StabilityStressRd >= 0.0))
			{
				zfTbRfGk1JJ.Add(Notice("INPUT", "Dữ liệu đầu vào", "Chưa đủ dữ liệu", "Kích thước/cường độ phải dương; 2–48 bu lông, tối đa 12 hàng × 4 cột; sức chịu tải nhập riêng không âm."));
				return finPlateDesignResult2;
			}
			if (!(finPlateInput.GammaB <= 0.9) || finPlateInput.GammaC > 1.0 || finPlateInput.GammaM < 1.0 || finPlateInput.GammaW > 1.0 || finPlateInput.PlateFy > 540.0 || finPlateInput.SecondaryFy > 540.0)
			{
				zfTbRfGk1JJ.Add(Notice("SCOPE", "Phạm vi vật liệu/hệ số", "Ngoài phạm vi", "Bản v1: lỗ B, γb≤0,9; γc,γwf≤1; γm≥1; fy≤540 MPa."));
			}
			if (!string.IsNullOrWhiteSpace(finPlateInput.UnsupportedReason))
			{
				zfTbRfGk1JJ.Add(Notice("SOURCE", "Hình học nguồn", "Ngoài phạm vi", finPlateInput.UnsupportedReason));
			}
			List<FinPlateBoltResult> source = FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput);
			double num = source.Min((FinPlateBoltResult b) => b.X);
			double num2 = source.Max((FinPlateBoltResult b) => b.X);
			double num3 = source.Min((FinPlateBoltResult b) => b.Y);
			double num4 = source.Max((FinPlateBoltResult b) => b.Y);
			double num5 = finPlateInput.PrimaryH - 2.0 * (finPlateInput.PrimaryTf + finPlateInput.PrimaryR);
			double num6 = finPlateInput.SecondaryH - 2.0 * (finPlateInput.SecondaryTf + finPlateInput.SecondaryR);
			WwrxvOOtLaO("PG", "Bản mã lọt bụng dầm chính", finPlateInput.PlateH, num5, "Điều kiện hình học thực");
			WwrxvOOtLaO("SG", "Bản mã lọt bụng dầm phụ", finPlateInput.PlateH + 2.0 * Math.Abs(finPlateInput.SecondaryZ), num6, "Điều kiện hình học thực");
			WwrxvOOtLaO("GAP", "Dầm phụ không va cánh chính", (finPlateInput.PrimaryB - finPlateInput.PrimaryTw) / 2.0 + 10.0, finPlateInput.BeamStart, "Khe lắp dựng 10 mm; không khoét đầu dầm");
			WwrxvOOtLaO("HOLEMIN", "Lỗ B: d0 ≥ d+1", finPlateInput.BoltD + 1.0, finPlateInput.HoleD);
			WwrxvOOtLaO("HOLEMAX", "Lỗ B: d0 ≤ d+3", finPlateInput.HoleD, finPlateInput.BoltD + 3.0);
			double num7 = ((Math.Max(finPlateInput.PlateFy, finPlateInput.SecondaryFy) < 540.0) ? (2.0 * finPlateInput.HoleD) : (2.5 * finPlateInput.HoleD));
			double double_ = Math.Min(4.0 * finPlateInput.HoleD, 8.0 * Math.Min(finPlateInput.PlateT, finPlateInput.SecondaryTw));
			Tuple<string, double>[] array = new Tuple<string, double>[4]
			{
				Tuple.Create("Mép trên bản", finPlateInput.PlateH / 2.0 - num4),
				Tuple.Create("Mép dưới bản", num3 + finPlateInput.PlateH / 2.0),
				Tuple.Create("Mép ngoài bản", finPlateInput.PlateB - num2),
				Tuple.Create("Mép đầu dầm phụ", num - finPlateInput.BeamStart)
			};
			foreach (Tuple<string, double> tuple in array)
			{
				WwrxvOOtLaO("EDGE", tuple.Item1 + " tối thiểu", num7, tuple.Item2);
				WwrxvOOtLaO("EDGEMAX", tuple.Item1 + " tối đa", tuple.Item2, double_);
			}
			WwrxvOOtLaO("WELDCLEAR", "Lỗ gần nhất không cắt chân hàn", finPlateInput.WeldK + finPlateInput.HoleD / 2.0 + 2.0, num, "Hình học bản/lỗ/hàn");
			WwrxvOOtLaO("WEBTOP", "Lỗ trong bụng dầm phụ", Math.Max(Math.Abs(num3 - finPlateInput.SecondaryZ), Math.Abs(num4 - finPlateInput.SecondaryZ)) + finPlateInput.HoleD / 2.0, num6 / 2.0, "Hình học tiết diện thực");
			foreach (Tuple<int, double, string> item3 in new Tuple<int, double, string>[2]
			{
				Tuple.Create(finPlateInput.Rows, finPlateInput.Pitch, "Bước đứng"),
				Tuple.Create(finPlateInput.Columns, finPlateInput.Gauge, "Bước ngang")
			}.Where((Tuple<int, double, string> x) => x.Item1 > 1))
			{
				WwrxvOOtLaO("PITCHMIN", item3.Item3 + " tối thiểu", (num7 / finPlateInput.HoleD + 0.5) * finPlateInput.HoleD, item3.Item2);
				WwrxvOOtLaO("PITCHMAX", item3.Item3 + " tối đa", item3.Item2, Math.Min(8.0 * finPlateInput.HoleD, 12.0 * Math.Min(finPlateInput.PlateT, finPlateInput.SecondaryTw)));
			}
			WwrxvOOtLaO("WL", "Chiều dài đường hàn thực", finPlateInput.WeldL, finPlateInput.PlateH, "Hình học hàn hai phía");
			WwrxvOOtLaO("WKMAX", "Cạnh hàn tối đa", finPlateInput.WeldK, 1.2 * Math.Min(finPlateInput.PlateT, finPlateInput.PrimaryTw), "§14.1.7a");
			double num9 = Math.Max(finPlateInput.PlateT, finPlateInput.PrimaryTw);
			Math.Min(finPlateInput.PlateT, finPlateInput.PrimaryTw);
			double double_2 = ((!(num9 > 5.0)) ? 3 : ((num9 > 10.0) ? ((num9 > 16.0) ? ((num9 > 22.0) ? ((num9 > 32.0) ? 12 : 9) : 7) : 5) : 4));
			WwrxvOOtLaO("WKMIN", "Cạnh hàn tối thiểu", double_2, finPlateInput.WeldK, "TCVN 5575:2024 Bảng 41");
			double num10 = finPlateInput.WeldL - finPlateInput.WeldDeduction;
			WwrxvOOtLaO("WLMIN", "Chiều dài hàn hữu hiệu tối thiểu", Math.Max(4.0 * finPlateInput.WeldK, 40.0), num10, "§14.1.7c");
			WwrxvOOtLaO("WLMAX", "Chiều dài hàn cạnh tối đa", num10, 85.0 * finPlateInput.BetaF * finPlateInput.WeldK, "§14.1.7d");
			if (!(Math.Abs(finPlateInput.WeldDeduction - 10.0) <= 1E-08))
			{
				zfTbRfGk1JJ.Add(Notice("WDEDUCT", "Giảm chiều dài hàn", "Ngoài phạm vi", "§14.1.16: trừ 10 mm mỗi đoạn liên tục."));
			}
			if (!(Math.Abs(finPlateInput.BetaF - 0.7) <= 1E-08) || Math.Abs(finPlateInput.BetaZ - 1.0) > 1E-08)
			{
				zfTbRfGk1JJ.Add(Notice("WTECH", "Công nghệ hàn", "Ngoài phạm vi", "V1 dùng hàn tay: βf=0,7; βs=1 theo Bảng 42."));
			}
			if (!(finPlateInput.BoltArea <= Math.PI * finPlateInput.BoltD * finPlateInput.BoltD / 4.0 * 1.005))
			{
				zfTbRfGk1JJ.Add(Notice("BAREA", "Diện tích bu lông", "Không đạt", "Ab không được lớn hơn tiết diện thân danh nghĩa."));
			}
			if (zfTbRfGk1JJ.Any((FinPlateCheckItem c) => c.State == "Không đạt") || num10 <= 0.0 || num6 <= 0.0 || !(num5 > 0.0))
			{
				return finPlateDesignResult2;
			}
			if (finPlateDesignResult2.Loads.Count != 0)
			{
				foreach (FinPlateCombo load in finPlateDesignResult2.Loads)
				{
					if (!FinPlateBoltCalculator.QrGxvI2omEJ(load.N) || !FinPlateBoltCalculator.QrGxvI2omEJ(load.V) || !FinPlateBoltCalculator.QrGxvI2omEJ(load.M))
					{
						zfTbRfGk1JJ.Add(Notice("LOAD", "Nội lực " + load.Name, "Chưa đủ dữ liệu", "N, V, M phải hữu hạn."));
						continue;
					}
					FinPlateComboResult item = YLvxv1G7mic(finPlateInput, load);
					finPlateDesignResult2.Combos.Add(item);
				}
				List<FinPlateCheckItem> collection = (from ck in finPlateDesignResult2.Combos.SelectMany((FinPlateComboResult c) => c.Checks)
					group ck by ck.Code into g
					select g.OrderByDescending((FinPlateCheckItem ck) =>
					{
						if (ck.State == "Không đạt")
						{
							return 2000.0 + ck.Ratio.GetValueOrDefault();
						}
						return (!(ck.State == "Ngoài phạm vi") && !(ck.State == "Chưa đủ dữ liệu")) ? ck.Ratio.GetValueOrDefault() : 1000.0;
					}).First()).ToList();
				zfTbRfGk1JJ.AddRange(collection);
				double num11 = Math.Max((double)(finPlateInput.Rows - 1) * finPlateInput.Pitch, (double)(finPlateInput.Columns - 1) * finPlateInput.Gauge);
				double num12 = Math.Max(0.75, Math.Min(1.0, 1.0 - 0.005 * (num11 / finPlateInput.BoltD - 16.0)));
				finPlateDesignResult2.SingleBoltNvbKn = finPlateInput.BoltFv * finPlateInput.BoltArea * finPlateInput.GammaB * finPlateInput.GammaC * num12 / 1000.0 / 1.1;
				finPlateDesignResult2.SingleBoltNcbPlateKn = finPlateInput.PlateFcb * finPlateInput.BoltD * finPlateInput.PlateT * finPlateInput.GammaB * finPlateInput.GammaC * num12 / 1000.0 / 1.1;
				finPlateDesignResult2.SingleBoltNcbWebKn = finPlateInput.SecondaryFcb * finPlateInput.BoltD * finPlateInput.SecondaryTw * finPlateInput.GammaB * finPlateInput.GammaC * num12 / 1000.0 / 1.1;
				int num13 = 1;
				foreach (FinPlateCheckItem item4 in zfTbRfGk1JJ)
				{
					item4.Stt = num13++;
				}
				FinPlateComboResult dkHDWExvs0ORECoFNw0H_ = finPlateDesignResult2.Combos.OrderByDescending((FinPlateComboResult c) => c.MaxRatio).FirstOrDefault();
				finPlateDesignResult2.FullExplanationText = PFexvuX75dI(finPlateInput, finPlateDesignResult2, dkHDWExvs0ORECoFNw0H_);
				return finPlateDesignResult2;
			}
			zfTbRfGk1JJ.Add(Notice("LOAD", "Tổ hợp", "Chưa đủ dữ liệu", "Chọn ít nhất một tổ hợp."));
			return finPlateDesignResult2;
		}
		return finPlateDesignResult2;
		void WwrxvOOtLaO(string string_0, string string_1, double val, double capacity, string string_2 = "TCVN 5575:2024 §14.2.2; Bảng 43, tr.106")
		{
			zfTbRfGk1JJ.Add(Check(string_0, string_1, Math.Max(0.0, val), capacity, "mm", "Yêu cầu ≤ giá trị cung cấp", string_2));
		}
	}

	private static string PFexvuX75dI(FinPlateInput finPlateInput_0, FinPlateDesignResult finPlateDesignResult_0, FinPlateComboResult finPlateComboResult_0)
	{
		if (finPlateInput_0 == null || finPlateDesignResult_0 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value;
		if (finPlateInput_0.HostType == FinPlateHostType.ColumnFlange)
		{
			value = "DAM PHU - CANH COT";
		}
		else
		{
			value = ((finPlateInput_0.HostType != FinPlateHostType.ColumnWeb) ? "DAM PHU - DAM CHINH" : "DAM PHU - BUNG COT");
		}
		stringBuilder.AppendLine("=================================================================================================================================");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
		handler.AppendLiteral("              THIET KE LIEN KET ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(" THEO TCVN 5575:2024                  ");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("                                (FIN PLATE / SHEAR TAB CONNECTION)                                               ");
		stringBuilder.AppendLine("=================================================================================================================================");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("A. THONG TIN THIET KE");
		stringBuilder.AppendLine("1. Vat lieu:");
		stringBuilder.AppendLine("   1.1 Bu long:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
		handler.AppendLiteral("       - Cap do ben bu long             : ");
		handler.AppendFormatted(finPlateInput_0.BoltPreset);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("       - Cuong do tinh toan chiu cat    : fvb = ");
		handler.AppendFormatted(finPlateInput_0.BoltFv, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("       - Cuong do tinh toan chiu ep mat : fcb = ");
		handler.AppendFormatted(finPlateInput_0.PlateFcb, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
		handler.AppendLiteral("       - Duong kinh ngoai bu long       : d = ");
		handler.AppendFormatted(finPlateInput_0.BoltD, "F0");
		handler.AppendLiteral(" mm (do = ");
		handler.AppendFormatted(finPlateInput_0.HoleD, "F0");
		handler.AppendLiteral(" mm)");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
		handler.AppendLiteral("       - Dien tich tiet dien nguyen     : Ab = ");
		handler.AppendFormatted(finPlateInput_0.BoltArea, "F0");
		handler.AppendLiteral(" mm2");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("       - He so dieu kien lam viec       : gamma_b = ");
		handler.AppendFormatted(finPlateInput_0.GammaB, "F2");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.2 Ban ma lien ket (Fin Plate):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
		handler.AppendLiteral("       - Loai thep                      : ");
		handler.AppendFormatted(finPlateInput_0.PlateSteelGrade);
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
		handler.AppendLiteral("       - Cuong do tieu chuan cua thep   : fy = ");
		handler.AppendFormatted(finPlateInput_0.PlateFy, "F0");
		handler.AppendLiteral(" MPa, fu = ");
		handler.AppendFormatted(finPlateInput_0.PlateFu, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(65, 2, stringBuilder2);
		handler.AppendLiteral("       - Cuong do tinh toan cua thep    : fyd = ");
		handler.AppendFormatted(finPlateInput_0.PlateFy / finPlateInput_0.GammaM, "F1");
		handler.AppendLiteral(" MPa (gamma_m = ");
		handler.AppendFormatted(finPlateInput_0.GammaM, "F2");
		handler.AppendLiteral(")");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("       - He so dieu kien lam viec       : gamma_c = ");
		handler.AppendFormatted(finPlateInput_0.GammaC, "F2");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("   1.3 Duong han:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
		handler.AppendLiteral("       - Que han                        : ");
		handler.AppendFormatted(finPlateInput_0.WeldRodGrade);
		handler.AppendLiteral(" (fwf = ");
		handler.AppendFormatted(finPlateInput_0.WeldF, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
		handler.AppendLiteral("       - He so duong han                : beta_f = ");
		handler.AppendFormatted(finPlateInput_0.BetaF, "F2");
		handler.AppendLiteral(", beta_s = ");
		handler.AppendFormatted(finPlateInput_0.BetaZ, "F2");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder2);
		handler.AppendLiteral("       - Cuong do tinh toan duong han   : 1.15*(beta.fw)min*gamma_c = ");
		handler.AppendFormatted(1.15 * Math.Min(finPlateInput_0.BetaF * finPlateInput_0.WeldF, finPlateInput_0.BetaZ * (finPlateInput_0.SecondaryFu * 0.45)) * finPlateInput_0.GammaC, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Thong so lien ket:");
		stringBuilder.AppendLine("   2.1 Cau kien:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 6, stringBuilder2);
		handler.AppendLiteral("       - Cau kien do (");
		handler.AppendFormatted(finPlateInput_0.HostType);
		handler.AppendLiteral(") : ");
		handler.AppendFormatted(finPlateInput_0.PrimaryName);
		handler.AppendLiteral(" (h = ");
		handler.AppendFormatted(finPlateInput_0.PrimaryH, "F0");
		handler.AppendLiteral(", b = ");
		handler.AppendFormatted(finPlateInput_0.PrimaryB, "F0");
		handler.AppendLiteral(", tw = ");
		handler.AppendFormatted(finPlateInput_0.PrimaryTw, "F1");
		handler.AppendLiteral(", tf = ");
		handler.AppendFormatted(finPlateInput_0.PrimaryTf, "F1");
		handler.AppendLiteral(" mm)");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(72, 5, stringBuilder2);
		handler.AppendLiteral("       - Dam phu                        : ");
		handler.AppendFormatted(finPlateInput_0.SecondaryName);
		handler.AppendLiteral(" (h = ");
		handler.AppendFormatted(finPlateInput_0.SecondaryH, "F0");
		handler.AppendLiteral(", b = ");
		handler.AppendFormatted(finPlateInput_0.SecondaryB, "F0");
		handler.AppendLiteral(", tw = ");
		handler.AppendFormatted(finPlateInput_0.SecondaryTw, "F1");
		handler.AppendLiteral(", tf = ");
		handler.AppendFormatted(finPlateInput_0.SecondaryTf, "F1");
		handler.AppendLiteral(" mm)");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder.AppendLine("   2.2 Ban ma, bu long:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
		handler.AppendLiteral("       - So cot bu long (song song V)   : m = ");
		handler.AppendFormatted(finPlateInput_0.Columns);
		stringBuilder19.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
		handler.AppendLiteral("       - So hang bu long (vuong goc V)  : n = ");
		handler.AppendFormatted(finPlateInput_0.Rows);
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 2, stringBuilder2);
		handler.AppendLiteral("       - Khoang cach giua 2 bu long     : s = ");
		handler.AppendFormatted(finPlateInput_0.Pitch, "F0");
		handler.AppendLiteral(" mm (buoc ngang g = ");
		handler.AppendFormatted(finPlateInput_0.Gauge, "F0");
		handler.AppendLiteral(" mm)");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 3, stringBuilder2);
		handler.AppendLiteral("       - Khoang cach bu long den mep    : eTop = ");
		handler.AppendFormatted(finPlateInput_0.EdgeTop, "F0");
		handler.AppendLiteral(" mm, eRight = ");
		handler.AppendFormatted(finPlateInput_0.EdgeRight, "F0");
		handler.AppendLiteral(" mm, eBottom = ");
		handler.AppendFormatted(finPlateInput_0.EdgeBottom, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 3, stringBuilder2);
		handler.AppendLiteral("       - Kich thuoc ban ma              : h_bm = ");
		handler.AppendFormatted(finPlateInput_0.PlateH, "F0");
		handler.AppendLiteral(" mm, b_bm = ");
		handler.AppendFormatted(finPlateInput_0.PlateB, "F0");
		handler.AppendLiteral(" mm, t_bm = ");
		handler.AppendFormatted(finPlateInput_0.PlateT, "F1");
		handler.AppendLiteral(" mm");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 3, stringBuilder2);
		handler.AppendLiteral("       - Duong han goc 2 ben            : hw = ");
		handler.AppendFormatted(finPlateInput_0.WeldK, "F1");
		handler.AppendLiteral(" mm, lw = ");
		handler.AppendFormatted(finPlateInput_0.WeldL, "F0");
		handler.AppendLiteral(" mm (hieu dung Le = ");
		handler.AppendFormatted(finPlateInput_0.WeldL - finPlateInput_0.WeldDeduction, "F0");
		handler.AppendLiteral(" mm)");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Noi luc tac dung khong che:");
		if (finPlateComboResult_0 != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("   - To hop chi phoi                : ");
			handler.AppendFormatted(finPlateComboResult_0.Name);
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("   - Luc cat V                      : V = ");
			handler.AppendFormatted(finPlateComboResult_0.V, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("   - Luc doc N                      : N = ");
			handler.AppendFormatted(finPlateComboResult_0.N, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 2, stringBuilder2);
			handler.AppendLiteral("   - Moment lech tam Me             : Me = ");
			handler.AppendFormatted(finPlateComboResult_0.BoltMoment, "F3");
			handler.AppendLiteral(" kNm (tai nhom bu long), Mw = ");
			handler.AppendFormatted(finPlateComboResult_0.WeldMoment, "F3");
			handler.AppendLiteral(" kNm (tai duong han)");
			stringBuilder28.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("B. QUY TRINH TINH TOAN");
		stringBuilder.AppendLine("1. Kiem tra lien ket bu long:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
		handler.AppendLiteral("   - Kha nang chiu cat cua 1 bu long    : Nvb = fvb*Ab*nv*gamma_b*gamma_c*beta_L/1.1 = ");
		handler.AppendFormatted(finPlateDesignResult_0.SingleBoltNvbKn, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder2);
		handler.AppendLiteral("   - Kha nang chiu ep mat cua 1 bu long : Ncb = fcb*d*min(tp, tw)*gamma_b*gamma_c*beta_L/1.1 = ");
		handler.AppendFormatted(Math.Min(finPlateDesignResult_0.SingleBoltNcbPlateKn, finPlateDesignResult_0.SingleBoltNcbWebKn), "F2");
		handler.AppendLiteral(" kN");
		stringBuilder30.AppendLine(ref handler);
		double num = Math.Min(finPlateDesignResult_0.SingleBoltNvbKn, Math.Min(finPlateDesignResult_0.SingleBoltNcbPlateKn, finPlateDesignResult_0.SingleBoltNcbWebKn));
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder2);
		handler.AppendLiteral("   - Kha nang huy dong cua 1 bu long    : Nmin = min(Nvb, Ncb) = ");
		handler.AppendFormatted(num, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder31.AppendLine(ref handler);
		if (finPlateComboResult_0 != null && finPlateComboResult_0.Bolts.Any())
		{
			FinPlateBoltResult finPlateBoltResult2 = finPlateComboResult_0.Bolts.OrderByDescending((FinPlateBoltResult b) => b.Force).First();
			stringBuilder.AppendLine("   1.1 Kiem tra kha nang chiu luc cua mot bu long:");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder2);
			handler.AppendLiteral("       - Luc tac dung do luc cat V      : Nv = V / (m * n) = ");
			handler.AppendFormatted(Math.Abs(finPlateComboResult_0.V) / (double)(finPlateInput_0.Rows * finPlateInput_0.Columns), "F2");
			handler.AppendLiteral(" kN");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder33 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(65, 1, stringBuilder2);
			handler.AppendLiteral("       - Luc tac dung do luc doc N      : N_N = N / (m * n) = ");
			handler.AppendFormatted(Math.Abs(finPlateComboResult_0.N) / (double)(finPlateInput_0.Rows * finPlateInput_0.Columns), "F2");
			handler.AppendLiteral(" kN");
			stringBuilder33.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder34 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
			handler.AppendLiteral("       - Hop luc do V, N, Me tac dung   : N_MV = sqrt(Fx^2 + Fy^2) = ");
			handler.AppendFormatted(finPlateBoltResult2.Force, "F2");
			handler.AppendLiteral(" kN (BL#");
			handler.AppendFormatted(finPlateBoltResult2.Id);
			handler.AppendLiteral(")");
			stringBuilder34.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder35 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(63, 2, stringBuilder2);
			handler.AppendLiteral("       - Ty so huy dong cau kien        : N_MV / Nmin = ");
			handler.AppendFormatted(finPlateBoltResult2.Force / Math.Max(0.001, num), "P1");
			handler.AppendLiteral("  ==>  ");
			handler.AppendFormatted((finPlateBoltResult2.Force > num) ? "NG" : "OK");
			stringBuilder35.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. Kiem tra lien ket han ban ma voi dam (hoac cot):");
		stringBuilder.AppendLine("   - So mat han                         : n = 2 ben");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
		handler.AppendLiteral("   - Chieu cao duong han hw             : ");
		handler.AppendFormatted(finPlateInput_0.WeldK, "F1");
		handler.AppendLiteral(" mm, chieu dai hieu dung Le = ");
		handler.AppendFormatted(finPlateInput_0.WeldL - finPlateInput_0.WeldDeduction, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder36.AppendLine(ref handler);
		double num2 = 2.0 * finPlateInput_0.BetaF * finPlateInput_0.WeldK * (finPlateInput_0.WeldL - finPlateInput_0.WeldDeduction);
		double num3 = 2.0 * finPlateInput_0.BetaF * finPlateInput_0.WeldK * Math.Pow(finPlateInput_0.WeldL - finPlateInput_0.WeldDeduction, 2.0) / 6.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 1, stringBuilder2);
		handler.AppendLiteral("   - Dien tich tiet dien duong han      : Aw = 2 * (beta_f * hw) * Le = ");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral(" mm2");
		stringBuilder37.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder38 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
		handler.AppendLiteral("   - Moment khang uon duong han         : Ww = 2 * (beta_f * hw) * Le^2 / 6 = ");
		handler.AppendFormatted(num3, "F1");
		handler.AppendLiteral(" mm3");
		stringBuilder38.AppendLine(ref handler);
		if (finPlateComboResult_0 != null)
		{
			double num4 = Math.Abs(finPlateComboResult_0.WeldMoment) * 1000000.0 / Math.Max(1.0, num3);
			double num5 = Math.Abs(finPlateComboResult_0.V) * 1000.0 / Math.Max(1.0, num2);
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			double num7 = 1.15 * Math.Min(finPlateInput_0.BetaF * finPlateInput_0.WeldF, finPlateInput_0.BetaZ * (finPlateInput_0.SecondaryFu * 0.45)) * finPlateInput_0.GammaC;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder39 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
			handler.AppendLiteral("   - Ung suat phap duong han            : sigma_w = Mw / Ww = ");
			handler.AppendFormatted(num4, "F1");
			handler.AppendLiteral(" MPa");
			stringBuilder39.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder40 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(63, 1, stringBuilder2);
			handler.AppendLiteral("   - Ung suat tiep duong han            : tau_w = V / Aw = ");
			handler.AppendFormatted(num5, "F1");
			handler.AppendLiteral(" MPa");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder41 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
			handler.AppendLiteral("   - Ung suat tuong duong               : sigma_td = sqrt(sigma_w^2 + tau_w^2) = ");
			handler.AppendFormatted(num6, "F1");
			handler.AppendLiteral(" MPa");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder42 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder2);
			handler.AppendLiteral("   - Ty so huy dong duong han           : sigma_td / [1.15*(beta*fw)min*gamma_c] = ");
			handler.AppendFormatted(num6 / Math.Max(0.001, num7), "P1");
			handler.AppendLiteral("  ==>  ");
			handler.AppendFormatted((num6 > num7) ? "NG" : "OK");
			stringBuilder42.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. Kiem tra ung suat ban thep lien ket (Fin Plate):");
		double value2 = finPlateInput_0.PlateH * finPlateInput_0.PlateT;
		double value3 = finPlateInput_0.PlateT * finPlateInput_0.PlateH * finPlateInput_0.PlateH / 6.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder43 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
		handler.AppendLiteral("   - Dac trung hinh hoc ban thep        : A = ");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" mm2, W = ");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" mm3");
		stringBuilder43.AppendLine(ref handler);
		stringBuilder.AppendLine("   - Kiem tra tiet dien thuc qua lo     : An, In theo TCVN 5575:2024 §7.1.1 & §8.2.1");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. Kiem tra kha nang tiep nhan luc cuc bo cua cau kien do (§8.2.1):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder44 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
		handler.AppendLiteral("   - Ty so huy dong tong hop            : ");
		object obj;
		if (finPlateComboResult_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = finPlateComboResult_0.PrimaryWebRatioText;
			if (obj != null)
			{
				goto IL_049a;
			}
		}
		obj = "-";
		goto IL_049a;
		IL_0517:
		object obj2;
		handler.AppendFormatted((string?)obj2);
		handler.AppendLiteral("  ==>  ");
		object obj3;
		if (finPlateComboResult_0 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = finPlateComboResult_0.BlockShearStateText;
			if (obj3 != null)
			{
				goto IL_0539;
			}
		}
		obj3 = "-";
		goto IL_0539;
		IL_04c0:
		object obj4;
		handler.AppendFormatted((string?)obj4);
		stringBuilder44.AppendLine(ref handler);
		stringBuilder.AppendLine();
		StringBuilder stringBuilder45;
		if (finPlateInput_0.CheckBlockShearAisc)
		{
			stringBuilder.AppendLine("5. Kiem tra an toan bo sung xe khoi Block Shear (AISC 360-16 §J4.3):");
			stringBuilder2 = stringBuilder;
			stringBuilder45 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
			handler.AppendLiteral("   - Ty so xe khoi lon nhat             : ");
			if (finPlateComboResult_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = finPlateComboResult_0.BlockShearRatioText;
				if (obj2 != null)
				{
					goto IL_0517;
				}
			}
			obj2 = "-";
			goto IL_0517;
		}
		stringBuilder.AppendLine("5. Kiem tra xe khoi Block Shear:");
		stringBuilder.AppendLine("   - Theo TCVN 5575:2024, nguy co xe ranh duoc khong che bang quy chuan cau tao khoang cach lo tieu chuan (Bang 44); khong yeu cau tinh rieng nhu AISC.");
		goto IL_0546;
		IL_0546:
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine(string.Format("{0,-4} | {1,-38} | {2,-16} | {3,-18} | {4,-10} | {5,-10} | {6,-16}", "STT", "Hang muc kiem tra", "Tac dung (Sd)", "Suc chiu tai (Rd)", "Ty so (%)", "Danh gia", "Tieu chuan"));
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------------------------------");
		foreach (FinPlateCheckItem check in finPlateDesignResult_0.Checks)
		{
			string text = ((check.Name.Length <= 38) ? check.Name : (check.Name.Substring(0, 35) + "..."));
			string text2 = (check.Ratio.HasValue ? $"{check.Demand:F2} {check.Unit}" : "-");
			string text3 = (check.Ratio.HasValue ? $"{check.Capacity:F2} {check.Unit}" : "-");
			string clause = check.Clause;
			object obj5;
			if (clause == null)
			{
				obj5 = null;
			}
			else
			{
				string? text4 = clause.Split(';').FirstOrDefault();
				if (text4 == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = text4.Trim();
					if (obj5 != null)
					{
						goto IL_065f;
					}
				}
			}
			obj5 = "";
			goto IL_065f;
			IL_065f:
			string text5 = (string)obj5;
			if (text5.Length > 16)
			{
				text5 = text5.Substring(0, 16);
			}
			stringBuilder.AppendLine($"{check.Stt,-4} | {text,-38} | {text2,-16} | {text3,-18} | {check.RatioPercent,-10} | {check.State.ToUpper(),-10} | {text5,-16}");
		}
		stringBuilder.AppendLine("---------------------------------------------------------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("[CHI TIET DIEN GIAI TUNG BUOC THE SO]");
		foreach (FinPlateCheckItem check2 in finPlateDesignResult_0.Checks)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 4, stringBuilder2);
			handler.AppendLiteral("Buoc ");
			handler.AppendFormatted(check2.Stt);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(check2.Name);
			handler.AppendLiteral(" [To hop: ");
			handler.AppendFormatted(check2.Combo);
			handler.AppendLiteral("] (");
			handler.AppendFormatted(check2.Clause);
			handler.AppendLiteral(")");
			stringBuilder46.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder47 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("    Cong thuc : ");
			handler.AppendFormatted(check2.Formula);
			stringBuilder47.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder48 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("    The so    : ");
			handler.AppendFormatted(check2.Substitution);
			stringBuilder48.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder49 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(34, 3, stringBuilder2);
			handler.AppendLiteral("    Ket qua   : ");
			handler.AppendFormatted(check2.Comparison);
			handler.AppendLiteral("  ==>  Ty so: ");
			handler.AppendFormatted(check2.RatioPercent);
			handler.AppendLiteral("  [");
			handler.AppendFormatted(check2.State.ToUpper());
			handler.AppendLiteral("]");
			stringBuilder49.AppendLine(ref handler);
			if (!string.IsNullOrEmpty(check2.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder50 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("    Ghi chu   : ");
				handler.AppendFormatted(check2.Note);
				stringBuilder50.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("=================================================================================================================================");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder51 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
		handler.AppendLiteral("KET LUAN TONG THE: ");
		handler.AppendFormatted((finPlateDesignResult_0.State == "Đạt") ? "DAT YEU CAU AN TOAN TCVN 5575:2024" : "KHONG DAT - CAN DIEU CHINH THONG SO LIEN KET");
		stringBuilder51.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder52 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 4, stringBuilder2);
		handler.AppendLiteral("Ty so ung suat ULS lon nhat: ");
		handler.AppendFormatted(finPlateDesignResult_0.MaxStressRatioPercent);
		handler.AppendLiteral(" (To hop chi phoi: ");
		handler.AppendFormatted(finPlateDesignResult_0.GovCombo);
		handler.AppendLiteral(" - ");
		handler.AppendFormatted(finPlateDesignResult_0.GovCheckTitle);
		handler.AppendLiteral(") | Cau tao: ");
		handler.AppendFormatted(finPlateDesignResult_0.GeometryStateText);
		stringBuilder52.AppendLine(ref handler);
		stringBuilder.AppendLine("=================================================================================================================================");
		return stringBuilder.ToString();
		IL_049a:
		handler.AppendFormatted((string?)obj);
		handler.AppendLiteral("  ==>  ");
		if (finPlateComboResult_0 != null)
		{
			obj4 = finPlateComboResult_0.PrimaryWebStateText;
			if (obj4 != null)
			{
				goto IL_04c0;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "-";
		goto IL_04c0;
		IL_0539:
		handler.AppendFormatted((string?)obj3);
		stringBuilder45.AppendLine(ref handler);
		goto IL_0546;
	}

	private static FinPlateComboResult YLvxv1G7mic(FinPlateInput finPlateInput_0, FinPlateCombo finPlateCombo_0)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals128 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals128.c = finPlateCombo_0;
		CS_0024_003C_003E8__locals128.p = finPlateInput_0;
		CS_0024_003C_003E8__locals128.cr = new FinPlateComboResult
		{
			Name = CS_0024_003C_003E8__locals128.c.Name,
			N = CS_0024_003C_003E8__locals128.c.N,
			V = CS_0024_003C_003E8__locals128.c.V,
			M = CS_0024_003C_003E8__locals128.c.M,
			Bolts = FinPlateBoltCalculator.At4xvy5EJj0(CS_0024_003C_003E8__locals128.p)
		};
		List<FinPlateBoltResult> bolts = CS_0024_003C_003E8__locals128.cr.Bolts;
		double double_ = bolts.Average((FinPlateBoltResult x) => x.X);
		double double_2 = bolts.Average((FinPlateBoltResult x) => x.Y);
		double num = bolts.Sum((FinPlateBoltResult x) => x.Dx * x.Dx + x.Dy * x.Dy);
		CS_0024_003C_003E8__locals128.cr.BoltMoment = FinPlateBoltCalculator.lFBxvSdLIZP(CS_0024_003C_003E8__locals128.c, CS_0024_003C_003E8__locals128.p, double_, double_2);
		CS_0024_003C_003E8__locals128.cr.WeldMoment = FinPlateBoltCalculator.lFBxvSdLIZP(CS_0024_003C_003E8__locals128.c, CS_0024_003C_003E8__locals128.p, 0.0, 0.0);
		double num2 = Math.Max((double)(CS_0024_003C_003E8__locals128.p.Rows - 1) * CS_0024_003C_003E8__locals128.p.Pitch, (double)(CS_0024_003C_003E8__locals128.p.Columns - 1) * CS_0024_003C_003E8__locals128.p.Gauge);
		double num3 = Math.Max(0.75, Math.Min(1.0, 1.0 - 0.005 * (num2 / CS_0024_003C_003E8__locals128.p.BoltD - 16.0)));
		double num4 = CS_0024_003C_003E8__locals128.p.BoltFv * CS_0024_003C_003E8__locals128.p.BoltArea * CS_0024_003C_003E8__locals128.p.GammaB * CS_0024_003C_003E8__locals128.p.GammaC * num3 / 1000.0 / 1.1;
		double num5 = CS_0024_003C_003E8__locals128.p.PlateFcb * CS_0024_003C_003E8__locals128.p.BoltD * CS_0024_003C_003E8__locals128.p.PlateT * CS_0024_003C_003E8__locals128.p.GammaB * CS_0024_003C_003E8__locals128.p.GammaC * num3 / 1000.0 / 1.1;
		double num6 = CS_0024_003C_003E8__locals128.p.SecondaryFcb * CS_0024_003C_003E8__locals128.p.BoltD * CS_0024_003C_003E8__locals128.p.SecondaryTw * CS_0024_003C_003E8__locals128.p.GammaB * CS_0024_003C_003E8__locals128.p.GammaC * num3 / 1000.0 / 1.1;
		foreach (FinPlateBoltResult item in bolts)
		{
			item.Fx = CS_0024_003C_003E8__locals128.c.N / (double)bolts.Count - CS_0024_003C_003E8__locals128.cr.BoltMoment * 1000.0 * item.Dy / num;
			item.Fy = CS_0024_003C_003E8__locals128.c.V / (double)bolts.Count + CS_0024_003C_003E8__locals128.cr.BoltMoment * 1000.0 * item.Dx / num;
			item.Ratio = item.Force / Math.Min(num4, Math.Min(num5, num6));
		}
		double num7 = bolts.Max((FinPlateBoltResult x) => x.Force);
		string note = $"βL={num3:0.###}; giảm sức chịu tải /1,1 theo §14.2.14 bản ghép một bên; nv=1. Fx=N/n−Mb·yi/J; Fy=V/n+Mb·xi/J.";
		CS_0024_003C_003E8__locals128.vYwbRIH0xRR("BOLT", "Cắt bu lông nguy hiểm", num7, num4, "kN", "fvb·Ab·γb·γc·βL/1,1", "TCVN 5575:2024 §14.2.9–12; (186),(187); tr.107–108", note);
		CS_0024_003C_003E8__locals128.vYwbRIH0xRR("BEARP", "Ép mặt bản mã", num7, num5, "kN", "fcb,p·d·tp·γb·γc·βL/1,1", "TCVN 5575:2024 §14.2.9–12; (186),(187); tr.107–108");
		CS_0024_003C_003E8__locals128.vYwbRIH0xRR("BEARW", "Ép mặt bụng dầm phụ", num7, num6, "kN", "fcb,w·d·tw·γb·γc·βL/1,1", "TCVN 5575:2024 §14.2.9–12; (186),(187); tr.107–108");
		CS_0024_003C_003E8__locals128.H34bRWn4Sm8 = 0.0;
		CS_0024_003C_003E8__locals128.MBIbRy8yb0Q("PG", "Bản mã tại mặt hàn", CS_0024_003C_003E8__locals128.p.PlateH, CS_0024_003C_003E8__locals128.p.PlateT, CS_0024_003C_003E8__locals128.p.PlateFy, CS_0024_003C_003E8__locals128.p.PlateFu, 0.0, new double[0]);
		foreach (IGrouping<double, FinPlateBoltResult> item2 in from x in bolts
			group x by x.X)
		{
			CS_0024_003C_003E8__locals128.MBIbRy8yb0Q("PN" + item2.Key, "Bản mã qua lỗ x=" + item2.Key.ToString("0.#"), CS_0024_003C_003E8__locals128.p.PlateH, CS_0024_003C_003E8__locals128.p.PlateT, CS_0024_003C_003E8__locals128.p.PlateFy, CS_0024_003C_003E8__locals128.p.PlateFu, item2.Key, item2.Select((FinPlateBoltResult x) => x.Y));
			CS_0024_003C_003E8__locals128.MBIbRy8yb0Q("WN" + item2.Key, "Bụng phụ qua lỗ x=" + item2.Key.ToString("0.#"), CS_0024_003C_003E8__locals128.p.SecondaryH - 2.0 * CS_0024_003C_003E8__locals128.p.SecondaryTf, CS_0024_003C_003E8__locals128.p.SecondaryTw, CS_0024_003C_003E8__locals128.p.SecondaryFy, CS_0024_003C_003E8__locals128.p.SecondaryFu, item2.Key, item2.Select((FinPlateBoltResult x) => x.Y - CS_0024_003C_003E8__locals128.p.SecondaryZ), CS_0024_003C_003E8__locals128.p.SecondaryZ);
		}
		double num8 = Math.Max(0.0, CS_0024_003C_003E8__locals128.p.WeldL - CS_0024_003C_003E8__locals128.p.WeldDeduction);
		Tuple<string, string, double, double>[] array = new Tuple<string, string, double, double>[2]
		{
			Tuple.Create("WF", "Hàn: kim loại đường hàn", CS_0024_003C_003E8__locals128.p.BetaF, CS_0024_003C_003E8__locals128.p.WeldF),
			Tuple.Create("WZ", "Hàn: kim loại biên nóng chảy", CS_0024_003C_003E8__locals128.p.BetaZ, CS_0024_003C_003E8__locals128.p.SecondaryFu * 0.45)
		};
		foreach (Tuple<string, string, double, double> tuple in array)
		{
			double num10 = 2.0 * tuple.Item3 * CS_0024_003C_003E8__locals128.p.WeldK * num8;
			double num11 = 2.0 * tuple.Item3 * CS_0024_003C_003E8__locals128.p.WeldK * num8 * num8 / 6.0;
			double num12 = Math.Abs(CS_0024_003C_003E8__locals128.c.N) * 1000.0 / num10 + Math.Abs(CS_0024_003C_003E8__locals128.cr.WeldMoment) * 1000000.0 / num11;
			double num13 = Math.Abs(CS_0024_003C_003E8__locals128.c.V) * 1000.0 / num10;
			CS_0024_003C_003E8__locals128.vYwbRIH0xRR(tuple.Item1, tuple.Item2, Math.Sqrt(num12 * num12 + num13 * num13), tuple.Item4 * CS_0024_003C_003E8__locals128.p.GammaC * CS_0024_003C_003E8__locals128.p.GammaW, "MPa", "√((|N|/Aw+|Mw|/Ww)²+(V/Aw)²)", "§14.1.16–19; (176)–(183)", $"Aw={num10:0.##} mm²; Ww={num11:0.##} mm³; Mw={CS_0024_003C_003E8__locals128.cr.WeldMoment:0.###} kNm");
		}
		if (CS_0024_003C_003E8__locals128.p.CheckBlockShearAisc)
		{
			RoIxv7nvWu3(CS_0024_003C_003E8__locals128.p, CS_0024_003C_003E8__locals128.cr);
		}
		if (CS_0024_003C_003E8__locals128.H34bRWn4Sm8 > 1E-08)
		{
			double num14 = CS_0024_003C_003E8__locals128.p.PlateB * Math.Sqrt(12.0) / Math.Max(1.0, CS_0024_003C_003E8__locals128.p.PlateT);
			double num15 = ((num14 > 30.0) ? Math.Max(0.6, 1.0 - 0.005 * (num14 - 30.0)) : 1.0);
			double num16 = ((!(CS_0024_003C_003E8__locals128.p.StabilityStressRd <= 0.0)) ? CS_0024_003C_003E8__locals128.p.StabilityStressRd : (num15 * (CS_0024_003C_003E8__locals128.p.PlateFy / CS_0024_003C_003E8__locals128.p.GammaM) * CS_0024_003C_003E8__locals128.p.GammaC));
			CS_0024_003C_003E8__locals128.vYwbRIH0xRR("STAB", "Ổn định bản mã", CS_0024_003C_003E8__locals128.H34bRWn4Sm8, num16, "MPa", "σnén,max ≤ φ·fyd·γc", "TCVN 5575:2024 §7.3.1 & AISC Part 10", $"b/t={CS_0024_003C_003E8__locals128.p.PlateB / CS_0024_003C_003E8__locals128.p.PlateT:0.1}; λ={num14:0.1}; φ={num15:0.###}; σRd={num16:0.#} MPa");
		}
		double num17 = Math.Abs(CS_0024_003C_003E8__locals128.c.N);
		double num18 = Math.Abs(CS_0024_003C_003E8__locals128.c.V);
		double num19 = Math.Abs(CS_0024_003C_003E8__locals128.cr.WeldMoment);
		string name;
		if (CS_0024_003C_003E8__locals128.p.HostType == FinPlateHostType.ColumnFlange)
		{
			name = "Khả năng chịu lực cánh cột";
		}
		else
		{
			name = ((CS_0024_003C_003E8__locals128.p.HostType != FinPlateHostType.ColumnWeb) ? "Khả năng chịu lực bụng dầm chính" : "Khả năng chịu lực bụng cột");
		}
		double num20 = Math.Max(50.0, CS_0024_003C_003E8__locals128.p.PrimaryH - 2.0 * (CS_0024_003C_003E8__locals128.p.PrimaryTf + CS_0024_003C_003E8__locals128.p.PrimaryR));
		double num21 = ((CS_0024_003C_003E8__locals128.p.HostType == FinPlateHostType.ColumnFlange) ? CS_0024_003C_003E8__locals128.p.PrimaryTf : CS_0024_003C_003E8__locals128.p.PrimaryTw);
		double num22 = num20 * num21;
		double plateFy = CS_0024_003C_003E8__locals128.p.PlateFy;
		double num23 = ((CS_0024_003C_003E8__locals128.p.PrimaryVRd <= 0.0) ? (0.58 * (plateFy / CS_0024_003C_003E8__locals128.p.GammaM) * num22 * CS_0024_003C_003E8__locals128.p.GammaC / 1000.0) : CS_0024_003C_003E8__locals128.p.PrimaryVRd);
		double num24 = ((CS_0024_003C_003E8__locals128.p.PrimaryNRd <= 0.0) ? (plateFy / CS_0024_003C_003E8__locals128.p.GammaM * num22 * CS_0024_003C_003E8__locals128.p.GammaC / 1000.0) : CS_0024_003C_003E8__locals128.p.PrimaryNRd);
		double num25 = num21 * num20 * num20 / 6.0;
		double num26 = ((CS_0024_003C_003E8__locals128.p.PrimaryMRd <= 0.0) ? (plateFy / CS_0024_003C_003E8__locals128.p.GammaM * num25 * CS_0024_003C_003E8__locals128.p.GammaC / 1000000.0) : CS_0024_003C_003E8__locals128.p.PrimaryMRd);
		double num27 = ((num24 <= 0.0) ? 0.0 : (num17 / num24)) + ((num23 <= 0.0) ? 0.0 : (num18 / num23)) + ((num26 <= 0.0) ? 0.0 : (num19 / num26));
		CS_0024_003C_003E8__locals128.vYwbRIH0xRR("PRIMARY", name, num27, 1.0, "—", "|N|/NRd + |V|/VRd + |Mw|/MRd ≤ 1", "TCVN 5575:2024 §8.2.1", $"t={num21:0.#} mm; hw1={num20:0.#} mm; VRd={num23:0.#} kN; NRd={num24:0.#} kN; MRd={num26:0.#} kNm");
		CS_0024_003C_003E8__locals128.cr.BoltShearRatio = ((num4 <= 0.0) ? 0.0 : (num7 / num4));
		CS_0024_003C_003E8__locals128.cr.BoltBearingRatio = ((Math.Min(num5, num6) <= 0.0) ? 0.0 : (num7 / Math.Min(num5, num6)));
		CS_0024_003C_003E8__locals128.cr.PlateRatio = (from x in CS_0024_003C_003E8__locals128.cr.Checks
			where (x.Code.StartsWith("P") || x.Code == "STAB") && x.Ratio.HasValue
			select x.Ratio.Value).DefaultIfEmpty(0.0).Max();
		CS_0024_003C_003E8__locals128.cr.WeldRatio = (from x in CS_0024_003C_003E8__locals128.cr.Checks
			where (x.Code.StartsWith("WF") || x.Code.StartsWith("WZ")) && x.Ratio.HasValue
			select x.Ratio.Value).DefaultIfEmpty(0.0).Max();
		CS_0024_003C_003E8__locals128.cr.BlockShearRatio = (CS_0024_003C_003E8__locals128.p.CheckBlockShearAisc ? new double?((from x in CS_0024_003C_003E8__locals128.cr.Checks
			where x.Code.StartsWith("BLOCK") && x.Ratio.HasValue
			select x.Ratio.Value).DefaultIfEmpty(0.0).Max()) : ((double?)null));
		CS_0024_003C_003E8__locals128.cr.PrimaryWebRatio = num27;
		foreach (FinPlateCheckItem check in CS_0024_003C_003E8__locals128.cr.Checks)
		{
			check.Combo = CS_0024_003C_003E8__locals128.c.Name;
		}
		return CS_0024_003C_003E8__locals128.cr;
	}

	private static void RoIxv7nvWu3(FinPlateInput finPlateInput_0, FinPlateComboResult finPlateComboResult_0)
	{
		bool[] array = new bool[2] { true, false };
		foreach (bool rrUbR5wQxDE in array)
		{
			double num = (rrUbR5wQxDE ? finPlateInput_0.PlateH : (finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf));
			double num2 = ((!rrUbR5wQxDE) ? finPlateInput_0.SecondaryTw : finPlateInput_0.PlateT);
			double num3 = ((!rrUbR5wQxDE) ? finPlateInput_0.SecondaryFy : finPlateInput_0.PlateFy);
			double num4 = (rrUbR5wQxDE ? finPlateInput_0.PlateFu : finPlateInput_0.SecondaryFu);
			double num5 = (rrUbR5wQxDE ? 0.0 : finPlateInput_0.SecondaryZ);
			FinPlateCheckItem d7dayjxbSp0HK1yj4O25 = null;
			bool[] array2 = new bool[2] { true, false };
			foreach (bool top in array2)
			{
				foreach (FinPlateBoltResult LHwbR7j3pF6 in finPlateComboResult_0.Bolts)
				{
					List<FinPlateBoltResult> source = finPlateComboResult_0.Bolts.Where((FinPlateBoltResult b) => ((!rrUbR5wQxDE) ? (b.X <= LHwbR7j3pF6.X + 1E-08) : (b.X >= LHwbR7j3pF6.X - 1E-08)) && (top ? (b.Y >= LHwbR7j3pF6.Y - 1E-08) : (b.Y <= LHwbR7j3pF6.Y + 1E-08))).ToList();
					int num6 = source.Select((FinPlateBoltResult b) => b.Y).Distinct().Count();
					int num7 = source.Select((FinPlateBoltResult b) => b.X).Distinct().Count();
					double num8 = (top ? (num5 + num / 2.0 - LHwbR7j3pF6.Y) : (LHwbR7j3pF6.Y - (num5 - num / 2.0)));
					double num9 = ((!rrUbR5wQxDE) ? (LHwbR7j3pF6.X - finPlateInput_0.BeamStart) : (finPlateInput_0.PlateB - LHwbR7j3pF6.X));
					double num10 = finPlateInput_0.HoleD + 2.0;
					double num11 = num8 * num2;
					double num12 = (num8 - ((double)num6 - 0.5) * num10) * num2;
					double num13 = (num9 - ((double)num7 - 0.5) * num10) * num2;
					double capacity = 0.75 * (0.6 * Math.Min(num4 * num12, num3 * num11) + 0.5 * num4 * num13) / 1000.0;
					double demand = source.Sum((FinPlateBoltResult b) => b.Force);
					FinPlateCheckItem d7dayjxbSp0HK1yj4O26 = Check(rrUbR5wQxDE ? "BLOCKP" : "BLOCKW", (!rrUbR5wQxDE) ? "Xé khối bụng phụ — bổ sung" : "Xé khối bản mã — bổ sung", demand, capacity, "kN", "0,75[min(0,6fuAnv;0,6fyAgv)+0,5fuAnt]", "AISC 360-16 §J4.3 (J4-5), B4.3; KHÔNG phải công thức TCVN", finPlateComboResult_0.Name, $"Đường L {((!top) ? "dưới" : "trên")} qua BL{LHwbR7j3pF6.Id}; Agv={num11:0.#}; Anv={num12:0.#}; Ant={num13:0.#} mm²; nhu cầu=Σ|Fi| của nhóm, bao trên bảo thủ.");
					if (!(num12 > 0.0) || num13 <= 0.0)
					{
						d7dayjxbSp0HK1yj4O26.State = "Không đạt";
						d7dayjxbSp0HK1yj4O26.Note = "Đường phá hoại không còn tiết diện thực dương.";
					}
					if (d7dayjxbSp0HK1yj4O25 == null || d7dayjxbSp0HK1yj4O26.State == "Không đạt" || (d7dayjxbSp0HK1yj4O26.Ratio ?? double.MaxValue) > (d7dayjxbSp0HK1yj4O25.Ratio ?? double.MaxValue))
					{
						d7dayjxbSp0HK1yj4O25 = d7dayjxbSp0HK1yj4O26;
					}
				}
			}
			finPlateComboResult_0.Checks.Add(d7dayjxbSp0HK1yj4O25);
		}
	}

	internal static bool IG94Zp69nbqrd033C6Vn()
	{
		return T1HUWF69V51PG6LxDBdT == null;
	}
}
