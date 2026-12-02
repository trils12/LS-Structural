using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairSketchInterpreter
{
	private struct THi0DvJP3L1G1FusApqM
	{
		public double syMJPZ2Tj00;

		public double x9OJPPMUNAp;

		public double LSAJPRE8sQ6;

		public double Ep1JPJJGBpc;

		public bool InUJPDvhocy;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public double k6bJPXZ71Yn;

		public double uL5JP0HkknI;

		public double z9IJP2rvx5F;

		public double tNmJPfmZ6j7;

		public SteelStairDesign FvLJPIMucPr;

		public Func<double[], double> tPjJPybJk8d;

		public Func<double[], double> wuJJPSHVa4j;

		private static _003C_003Ec__DisplayClass1_0 yDLE2B2AhHbD4SeJRPMU;

		internal double KMEJPbcIHdo(double x, double y)
		{
			return x * k6bJPXZ71Yn + y * uL5JP0HkknI;
		}

		internal double juYJPvThjMh(double x, double y)
		{
			return x * z9IJP2rvx5F + y * tNmJPfmZ6j7;
		}

		internal THi0DvJP3L1G1FusApqM BhhJPBq7FVl(StairSketchRun r)
		{
			THi0DvJP3L1G1FusApqM result = default;
			if (r.Footprint.Count < 3)
			{
				double val = KMEJPbcIHdo(r.X0, r.Y0);
				double val2 = KMEJPbcIHdo(r.X1, r.Y1);
				result.syMJPZ2Tj00 = Math.Min(val, val2);
				result.x9OJPPMUNAp = Math.Max(val, val2);
				double num = (juYJPvThjMh(r.X0, r.Y0) + juYJPvThjMh(r.X1, r.Y1)) / 2.0;
				double num2 = ((r.WidthMm <= 0.0) ? FvLJPIMucPr.StairWidthMm : r.WidthMm);
				result.LSAJPRE8sQ6 = num - num2 / 2.0;
				result.Ep1JPJJGBpc = num + num2 / 2.0;
				return result;
			}
			result.syMJPZ2Tj00 = r.Footprint.Min((double[] p) => KMEJPbcIHdo(p[0], p[1]));
			result.x9OJPPMUNAp = r.Footprint.Max((double[] p) => KMEJPbcIHdo(p[0], p[1]));
			result.LSAJPRE8sQ6 = r.Footprint.Min((double[] p) => juYJPvThjMh(p[0], p[1]));
			result.Ep1JPJJGBpc = r.Footprint.Max((double[] p) => juYJPvThjMh(p[0], p[1]));
			result.InUJPDvhocy = true;
			return result;
		}

		internal double o79JPGqLunY(double[] p)
		{
			return KMEJPbcIHdo(p[0], p[1]);
		}

		internal double Mq2JPhBWF7O(double[] p)
		{
			return KMEJPbcIHdo(p[0], p[1]);
		}

		internal double T35JPwms6qj(double[] p)
		{
			return juYJPvThjMh(p[0], p[1]);
		}

		internal double FuvJPQY6KAE(double[] p)
		{
			return juYJPvThjMh(p[0], p[1]);
		}

		internal double P35JP6pQ8QP(double[] p)
		{
			return KMEJPbcIHdo(p[0], p[1]);
		}

		internal double YJNJPrlFxYW(double[] p)
		{
			return KMEJPbcIHdo(p[0], p[1]);
		}

		internal static bool OXDtRX2AwRx865uMrJww()
		{
			return yDLE2B2AhHbD4SeJRPMU == null;
		}
	}

	private static object j5RkesQRTU3IjTcFLq7W;

	public static StairSketchImportResult r3vedhXPnMg(SteelStairStairSketchData steelStairStairSketchData_0, SteelStairDesign steelStairDesign_0)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals26 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals26.FvLJPIMucPr = steelStairDesign_0;
		StairSketchImportResult stairSketchImportResult = new StairSketchImportResult();
		CS_0024_003C_003E8__locals26.FvLJPIMucPr = CS_0024_003C_003E8__locals26.FvLJPIMucPr ?? new SteelStairDesign();
		if (steelStairStairSketchData_0 == null)
		{
			stairSketchImportResult.Error = "Chưa có dữ liệu thang sơ bộ.";
			return stairSketchImportResult;
		}
		stairSketchImportResult.Warnings.AddRange(steelStairStairSketchData_0.Warnings);
		List<StairSketchRun> list = (from r in steelStairStairSketchData_0.Runs
			where Math.Sqrt(SFpedwhcfKj(r.X1 - r.X0) + SFpedwhcfKj(r.Y1 - r.Y0)) > 100.0
			orderby Math.Round(r.BaseZMm), r.Order
			select r).ToList();
		if (list.Count != 0)
		{
			if (list.Any((StairSketchRun r) => !r.IsStraight))
			{
				stairSketchImportResult.Warnings.Add("Có vế cong / gãy - chỉ lấy hướng nối điểm đầu và điểm cuối vế.");
			}
			if (list.Count > 2)
			{
				stairSketchImportResult.Notes.Add("Thang sơ bộ có " + list.Count + " vế - lấy 2 vế đầu làm 1 tầng chữ U (các tầng trên lặp lại).");
			}
			StairSketchRun stairSketchRun2 = list[0];
			double double_ = stairSketchRun2.X1 - stairSketchRun2.X0;
			double double_2 = stairSketchRun2.Y1 - stairSketchRun2.Y0;
			buyed6CZdlP(ref double_, ref double_2);
			StairSketchRun stairSketchRun3 = ((list.Count < 2) ? null : list[1]);
			bool flag;
			if (stairSketchRun3 != null)
			{
				double double_3 = stairSketchRun3.X1 - stairSketchRun3.X0;
				double double_4 = stairSketchRun3.Y1 - stairSketchRun3.Y0;
				buyed6CZdlP(ref double_3, ref double_4);
				double num = double_ * double_3 + double_2 * double_4;
				if (!(num <= -0.95))
				{
					stairSketchImportResult.Warnings.Add("Vế 2 không song song ngược chiều vế 1 (góc " + ieqedrANLKe(Math.Acos(DyUedQM4bXc(num)) * 180.0 / Math.PI) + "°) - thang thép chỉ dựng dạng chữ U, lấy theo hướng vế 1.");
				}
				double num2 = (stairSketchRun3.X0 + stairSketchRun3.X1 - stairSketchRun2.X0 - stairSketchRun2.X1) / 2.0;
				double num3 = (stairSketchRun3.Y0 + stairSketchRun3.Y1 - stairSketchRun2.Y0 - stairSketchRun2.Y1) / 2.0;
				flag = double_ * num3 - double_2 * num2 > 0.0;
			}
			else
			{
				flag = CS_0024_003C_003E8__locals26.FvLJPIMucPr.StartOnLeft;
				stairSketchImportResult.Warnings.Add("Chỉ có 1 vế - giữ khe giữa 2 vế và phía chiếu nghỉ tầng đang dùng.");
			}
			stairSketchImportResult.StartOnLeft = flag;
			CS_0024_003C_003E8__locals26.k6bJPXZ71Yn = ((!flag) ? (0.0 - double_) : double_);
			CS_0024_003C_003E8__locals26.uL5JP0HkknI = ((!flag) ? (0.0 - double_2) : double_2);
			CS_0024_003C_003E8__locals26.z9IJP2rvx5F = 0.0 - CS_0024_003C_003E8__locals26.uL5JP0HkknI;
			CS_0024_003C_003E8__locals26.tNmJPfmZ6j7 = CS_0024_003C_003E8__locals26.k6bJPXZ71Yn;
			THi0DvJP3L1G1FusApqM tHi0DvJP3L1G1FusApqM = CS_0024_003C_003E8__locals26.BhhJPBq7FVl(stairSketchRun2);
			bool flag2 = tHi0DvJP3L1G1FusApqM.InUJPDvhocy || stairSketchRun2.WidthMm > 0.0;
			double num4 = tHi0DvJP3L1G1FusApqM.Ep1JPJJGBpc - tHi0DvJP3L1G1FusApqM.LSAJPRE8sQ6;
			double num5 = tHi0DvJP3L1G1FusApqM.x9OJPPMUNAp - tHi0DvJP3L1G1FusApqM.syMJPZ2Tj00;
			if (flag2)
			{
				stairSketchImportResult.WidthMm = Math.Round(num4);
			}
			stairSketchImportResult.RunMm = Math.Round(num5);
			if (!(steelStairStairSketchData_0.TreadMm <= 0.0) && stairSketchRun2.Treads > 0 && Math.Abs(num5 - (double)stairSketchRun2.Treads * steelStairStairSketchData_0.TreadMm) > 5.0)
			{
				stairSketchImportResult.Notes.Add("Chiều dài vế đo được " + ieqedrANLKe(num5) + " mm, khác " + stairSketchRun2.Treads + " mặt bậc × " + ieqedrANLKe(steelStairStairSketchData_0.TreadMm) + " mm.");
			}
			if (stairSketchRun3 != null)
			{
				THi0DvJP3L1G1FusApqM tHi0DvJP3L1G1FusApqM2 = CS_0024_003C_003E8__locals26.BhhJPBq7FVl(stairSketchRun3);
				double num6 = tHi0DvJP3L1G1FusApqM2.LSAJPRE8sQ6 - tHi0DvJP3L1G1FusApqM.Ep1JPJJGBpc;
				if (!(num6 >= -1.0))
				{
					stairSketchImportResult.Warnings.Add("Hai vế chồng lên nhau " + ieqedrANLKe(0.0 - num6) + " mm theo phương ngang - đặt khe = 0.");
					num6 = 0.0;
				}
				stairSketchImportResult.GapMm = Math.Round(Math.Max(0.0, num6));
				double num7 = tHi0DvJP3L1G1FusApqM2.Ep1JPJJGBpc - tHi0DvJP3L1G1FusApqM2.LSAJPRE8sQ6;
				if (flag2 && Math.Abs(num7 - num4) > 5.0)
				{
					stairSketchImportResult.Warnings.Add("Vế 2 rộng " + ieqedrANLKe(num7) + " mm khác vế 1 (" + ieqedrANLKe(num4) + " mm) - dùng chung bề rộng vế 1.");
				}
				double num8 = Math.Max(Math.Abs(tHi0DvJP3L1G1FusApqM2.syMJPZ2Tj00 - tHi0DvJP3L1G1FusApqM.syMJPZ2Tj00), Math.Abs(tHi0DvJP3L1G1FusApqM2.x9OJPPMUNAp - tHi0DvJP3L1G1FusApqM.x9OJPPMUNAp));
				if (!(num8 <= 20.0))
				{
					stairSketchImportResult.Warnings.Add("Hai vế lệch nhau tới " + ieqedrANLKe(num8) + " mm theo phương dọc - thang thép dùng chung chiều dài vế 1.");
				}
			}
			double? num9 = null;
			foreach (StairSketchLanding item in steelStairStairSketchData_0.Landings.Where((StairSketchLanding l) => l.Footprint.Count >= 3))
			{
				double num10 = item.Footprint.Min((double[] p) => CS_0024_003C_003E8__locals26.KMEJPbcIHdo(p[0], p[1]));
				double num11 = item.Footprint.Max((double[] p) => CS_0024_003C_003E8__locals26.KMEJPbcIHdo(p[0], p[1]));
				double num12 = (flag ? (num11 - Math.Max(num10, tHi0DvJP3L1G1FusApqM.x9OJPPMUNAp)) : (Math.Min(num11, tHi0DvJP3L1G1FusApqM.syMJPZ2Tj00) - num10));
				if ((flag ? (num11 > tHi0DvJP3L1G1FusApqM.x9OJPPMUNAp + 100.0) : (num10 < tHi0DvJP3L1G1FusApqM.syMJPZ2Tj00 - 100.0)) && !(num12 < 300.0) && (!num9.HasValue || num12 > num9.Value))
				{
					num9 = num12;
				}
			}
			if (!num9.HasValue)
			{
				if (steelStairStairSketchData_0.Source == "Stairs")
				{
					stairSketchImportResult.Warnings.Add("Không tìm thấy chiếu nghỉ giữa trong Stairs - giữ sâu chiếu nghỉ đang dùng.");
				}
			}
			else
			{
				stairSketchImportResult.LandingMm = Math.Round(num9.Value);
			}
			double num13 = num9 ?? CS_0024_003C_003E8__locals26.FvLJPIMucPr.LandingDepthMm;
			double num14 = tHi0DvJP3L1G1FusApqM.syMJPZ2Tj00 - num13;
			double lSAJPRE8sQ = tHi0DvJP3L1G1FusApqM.LSAJPRE8sQ6;
			stairSketchImportResult.OriginXMm = CS_0024_003C_003E8__locals26.k6bJPXZ71Yn * num14 + CS_0024_003C_003E8__locals26.z9IJP2rvx5F * lSAJPRE8sQ;
			stairSketchImportResult.OriginYMm = CS_0024_003C_003E8__locals26.uL5JP0HkknI * num14 + CS_0024_003C_003E8__locals26.tNmJPfmZ6j7 * lSAJPRE8sQ;
			stairSketchImportResult.RotationRad = Math.Atan2(CS_0024_003C_003E8__locals26.uL5JP0HkknI, CS_0024_003C_003E8__locals26.k6bJPXZ71Yn);
			if (!(steelStairStairSketchData_0.RiserMm <= 0.0))
			{
				stairSketchImportResult.RiserMm = Math.Round(steelStairStairSketchData_0.RiserMm, 1);
				if (steelStairStairSketchData_0.RiserMm < 100.0 || steelStairStairSketchData_0.RiserMm > 220.0)
				{
					stairSketchImportResult.Warnings.Add("Cổ bậc Revit " + ieqedrANLKe(steelStairStairSketchData_0.RiserMm) + " mm ngoài khoảng 100–220 mm của công cụ.");
				}
			}
			stairSketchImportResult.BaseLevel = steelStairStairSketchData_0.BaseLevel;
			stairSketchImportResult.TopLevel = steelStairStairSketchData_0.TopLevel;
			if (!(Math.Abs(steelStairStairSketchData_0.BaseOffsetMm) <= 1.0) || Math.Abs(steelStairStairSketchData_0.TopOffsetMm) > 1.0)
			{
				stairSketchImportResult.Warnings.Add("Stairs có độ lệch Level (chân " + ieqedrANLKe(steelStairStairSketchData_0.BaseOffsetMm) + ", đỉnh " + ieqedrANLKe(steelStairStairSketchData_0.TopOffsetMm) + " mm) - thang thép dựng đúng cao độ Level.");
			}
			double num15 = stairSketchImportResult.RiserMm ?? CS_0024_003C_003E8__locals26.FvLJPIMucPr.PreferredRiserMm;
			double num16;
			if (steelStairStairSketchData_0.BaseLevel != null && steelStairStairSketchData_0.TopLevel != null)
			{
				num16 = steelStairStairSketchData_0.TopLevel.ElevationMm - steelStairStairSketchData_0.BaseLevel.ElevationMm;
			}
			else
			{
				num16 = ((CS_0024_003C_003E8__locals26.FvLJPIMucPr.Levels != null && CS_0024_003C_003E8__locals26.FvLJPIMucPr.Levels.Count >= 2) ? (CS_0024_003C_003E8__locals26.FvLJPIMucPr.Levels.Max((SteelStairLevel l) => l.ElevationMm) - CS_0024_003C_003E8__locals26.FvLJPIMucPr.Levels.Min((SteelStairLevel l) => l.ElevationMm)) : 0.0);
			}
			if (num16 > 0.0 && num15 > 0.0)
			{
				int num17 = Math.Max(4, (int)Math.Round(num16 / num15));
				int num18 = num17 / 2;
				int num19 = num17 - num18;
				if (stairSketchRun3 != null && stairSketchRun2.Risers > 0 && stairSketchRun3.Risers > 0 && (stairSketchRun2.Risers != num18 || stairSketchRun3.Risers != num19))
				{
					stairSketchImportResult.Warnings.Add("Revit chia " + stairSketchRun2.Risers + " + " + stairSketchRun3.Risers + " cổ bậc, thang thép chia " + num18 + " + " + num19 + ".");
				}
				int num20 = Math.Max(1, num18 - 1);
				double num21 = num5 / (double)num20;
				stairSketchImportResult.Notes.Add("Mỗi tầng " + num17 + " cổ bậc × " + ieqedrANLKe(num16 / (double)num17) + " mm, vế 1: " + num20 + " mặt bậc × " + ieqedrANLKe(num21) + " mm.");
				if (!(num21 >= 220.0) || !(num21 <= 400.0))
				{
					stairSketchImportResult.Warnings.Add("Mặt bậc " + ieqedrANLKe(num21) + " mm ngoài khoảng 220–400 mm - cần chỉnh chiều dài vế hoặc cổ bậc.");
				}
			}
			stairSketchImportResult.Notes.Insert(0, "Hướng vế 1: " + ieqedrANLKe(stairSketchImportResult.RotationRad * 180.0 / Math.PI + ((!flag) ? 180.0 : 0.0)) + "°, vế 2 ở phía " + ((stairSketchRun3 == null) ? "(giữ nguyên)" : ((!flag) ? "phải" : "trái")) + " khi đi lên.");
			return stairSketchImportResult;
		}
		stairSketchImportResult.Error = ((steelStairStairSketchData_0.Source == "Lines") ? "Không có nét thẳng nào dài hơn 100 mm để làm đường tim vế." : "Stairs không có vế thẳng nào đọc được.");
		return stairSketchImportResult;
	}

	private static double SFpedwhcfKj(double double_0)
	{
		return double_0 * double_0;
	}

	private static double DyUedQM4bXc(double double_0)
	{
		return Math.Max(-1.0, Math.Min(1.0, double_0));
	}

	private static void buyed6CZdlP(ref double double_0, ref double double_1)
	{
		double num = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
		if (num >= 1E-09)
		{
			double_0 /= num;
			double_1 /= num;
		}
		else
		{
			double_0 = 1.0;
			double_1 = 0.0;
		}
	}

	private static string ieqedrANLKe(double double_0)
	{
		return Math.Round(double_0, 1).ToString("0.#", CultureInfo.InvariantCulture);
	}

	internal static bool me6k4lQR3QtJLgi7slRH()
	{
		return j5RkesQRTU3IjTcFLq7W == null;
	}
}
