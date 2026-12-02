using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public static class SquarePileValidator
{
	private static object sj4vRpQUgXVb2UXHoHee;

	public static void nP0iOEroWtH(SquarePileDetailModel squarePileDetailModel_0)
	{
		if (squarePileDetailModel_0 != null)
		{
			double lengthMm = squarePileDetailModel_0.LengthMm;
			double num = 200.0;
			double num2 = 1200.0;
			double num3 = ((!squarePileDetailModel_0.IsTipSegment) ? 1200 : 1400);
			double num4 = ((!squarePileDetailModel_0.IsTipSegment) ? 200 : 0);
			if (!(num + num2 + num3 + num4 < lengthMm))
			{
				num = Math.Min(100.0, lengthMm * 0.05);
				num2 = Math.Min(500.0, lengthMm * 0.25);
				num3 = Math.Min(500.0, lengthMm * 0.25);
				num4 = (squarePileDetailModel_0.IsTipSegment ? 0.0 : Math.Min(100.0, lengthMm * 0.05));
			}
			double diameterMm = 6.0;
			if (!(squarePileDetailModel_0.WidthMm < 300.0))
			{
				diameterMm = 8.0;
			}
			squarePileDetailModel_0.StirrupZones.Clear();
			double num5 = 0.0;
			if (!(num <= 0.0))
			{
				squarePileDetailModel_0.StirrupZones.Add(new SquarePileStirrupZone
				{
					Name = "Vùng 1: Mép đầu cọc",
					StartMm = num5,
					EndMm = num5 + num,
					DiameterMm = diameterMm,
					SpacingMm = 50.0
				});
				num5 += num;
			}
			double num6 = num + num2;
			squarePileDetailModel_0.StirrupZones.Add(new SquarePileStirrupZone
			{
				Name = "Vùng 2: Đầu cọc dày",
				StartMm = num5,
				EndMm = num6,
				DiameterMm = diameterMm,
				SpacingMm = 100.0
			});
			num5 = num6;
			double num7 = lengthMm - num3 - num4;
			if (num7 > num5)
			{
				squarePileDetailModel_0.StirrupZones.Add(new SquarePileStirrupZone
				{
					Name = "Vùng 3: Thân giữa thưa",
					StartMm = num5,
					EndMm = num7,
					DiameterMm = diameterMm,
					SpacingMm = 200.0
				});
				num5 = num7;
			}
			double num8 = lengthMm - num4;
			squarePileDetailModel_0.StirrupZones.Add(new SquarePileStirrupZone
			{
				Name = ((!squarePileDetailModel_0.IsTipSegment) ? "Vùng 4: Chân cọc dày" : "Vùng 4: Mũi cọc dày"),
				StartMm = num5,
				EndMm = num8,
				DiameterMm = diameterMm,
				SpacingMm = 100.0
			});
			num5 = num8;
			if (num4 > 0.0)
			{
				squarePileDetailModel_0.StirrupZones.Add(new SquarePileStirrupZone
				{
					Name = "Vùng 5: Mép chân cọc",
					StartMm = num5,
					EndMm = lengthMm,
					DiameterMm = diameterMm,
					SpacingMm = 50.0
				});
			}
		}
	}

	public static IReadOnlyList<SquarePileValidationItem> Validate(SquarePileDetailModel model)
	{
		List<SquarePileValidationItem> list = new List<SquarePileValidationItem>();
		if (model != null)
		{
			if (!(model.WidthMm >= 150.0) || !(model.HeightMm >= 150.0))
			{
				list.Add(new SquarePileValidationItem(bool_1: false, $"Tiết diện cọc quá nhỏ ({model.WidthMm:0}x{model.HeightMm:0}mm). Tiêu chuẩn tối thiểu 150x150mm."));
			}
			else
			{
				list.Add(new SquarePileValidationItem(bool_1: true, $"Tiết diện cọc: {model.WidthMm:0}x{model.HeightMm:0}mm."));
			}
			if (model.LengthMm >= 1000.0)
			{
				list.Add(new SquarePileValidationItem(bool_1: true, $"Chiều dài đoạn cọc: L={model.LengthMm:0}mm ({model.SegmentKindText})."));
			}
			else
			{
				list.Add(new SquarePileValidationItem(bool_1: false, $"Chiều dài cọc L={model.LengthMm:0}mm quá ngắn (tối thiểu 1000mm)."));
			}
			if (!(model.CoverMm >= 10.0) || !(model.CoverMm <= Math.Min(model.WidthMm, model.HeightMm) / 4.0))
			{
				list.Add(new SquarePileValidationItem(bool_1: false, $"Lớp bê tông bảo vệ Cover={model.CoverMm:0}mm không hợp lệ."));
			}
			else
			{
				list.Add(new SquarePileValidationItem(bool_1: true, $"Lớp bê tông bảo vệ: c={model.CoverMm:0}mm."));
			}
			if (model.MainBarDiameterMm >= 10.0)
			{
				list.Add(new SquarePileValidationItem(bool_1: true, $"Thép chủ: {model.TotalMainBarCount} thanh Ø{model.MainBarDiameterMm:0}."));
			}
			else
			{
				list.Add(new SquarePileValidationItem(bool_1: false, $"Đường kính thép chủ Ø{model.MainBarDiameterMm:0} nhỏ hơn tiêu chuẩn tối thiểu Ø10."));
			}
			if (model.StirrupZones.Count != 0)
			{
				double num = 0.0;
				bool flag = true;
				foreach (SquarePileStirrupZone stirrupZone in model.StirrupZones)
				{
					if (!(Math.Abs(stirrupZone.StartMm - num) <= 5.0))
					{
						flag = false;
					}
					num = stirrupZone.EndMm;
				}
				if (!flag || !(Math.Abs(num - model.LengthMm) <= 10.0))
				{
					list.Add(new SquarePileValidationItem(bool_1: false, "Các phân vùng đai chưa liên tục hoặc không phủ kín chiều dài cọc."));
				}
				else
				{
					list.Add(new SquarePileValidationItem(bool_1: true, $"Phân vùng đai: {model.StirrupZones.Count} vùng trải đều toàn cọc."));
				}
			}
			else
			{
				list.Add(new SquarePileValidationItem(bool_1: false, "Chưa thiết lập phân vùng thép đai."));
			}
			if (model.IsTipSegment)
			{
				if (model.TipLengthMm < model.LengthMm * 0.4)
				{
					list.Add(new SquarePileValidationItem(bool_1: true, $"Mũi cọc kim tự tháp: Vát {model.TipLengthMm:0}mm kèm thép mũi Ø{model.CenterTipBarDiameterMm:0}."));
				}
				else
				{
					list.Add(new SquarePileValidationItem(bool_1: false, $"Chiều dài mũi vát ({model.TipLengthMm:0}mm) quá lớn so với chiều dài cọc."));
				}
			}
			if (model.HasLiftingLugs)
			{
				list.Add(new SquarePileValidationItem(bool_1: true, $"2 Móc cẩu cọc: Ø{model.LiftingLugDiameterMm:0} tại x={model.LiftingLugDistanceMm:0}mm (0.207L)."));
			}
			return list;
		}
		list.Add(new SquarePileValidationItem(bool_1: false, "Mô hình cọc rỗng (null)."));
		return list;
	}

	internal static bool hxdSqlQUasIHODFjfE6t()
	{
		return sj4vRpQUgXVb2UXHoHee == null;
	}
}
