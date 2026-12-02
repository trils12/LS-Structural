using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

internal static class BoredPileCageCalculator
{
	internal static object IHUcjowYSxhRsyfkBM67;

	public static IReadOnlyList<BoredPileCageSegment> vjPC72eJ1p1(BoredPileMainBarLayer boredPileMainBarLayer_0, double double_0, double double_1)
	{
		if (boredPileMainBarLayer_0 == null)
		{
			throw new ArgumentNullException("layer");
		}
		double num = Math.Max(0.0, boredPileMainBarLayer_0.StartMm);
		double double_2 = Math.Max(num, boredPileMainBarLayer_0.EndMm);
		return xD4C7fgjlCI(boredPileMainBarLayer_0, num, double_2, double_0, double_1);
	}

	private static IReadOnlyList<BoredPileCageSegment> xD4C7fgjlCI(BoredPileMainBarLayer boredPileMainBarLayer_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = Math.Max(0.0, double_3 * boredPileMainBarLayer_0.DiameterMm);
		if (double_2 > num + 1.0)
		{
			List<BoredPileCageSegment> list = new List<BoredPileCageSegment>();
			double num2 = double_0;
			int num3 = 1;
			while (!(num2 >= double_1 - 0.5))
			{
				double num4 = Math.Min(double_1, num2 + double_2);
				list.Add(new BoredPileCageSegment
				{
					Number = num3,
					LayerId = boredPileMainBarLayer_0.Id,
					LayerName = boredPileMainBarLayer_0.Name,
					StartMm = num2,
					EndMm = num4,
					LapStartMm = ((num3 > 1) ? num2 : num2),
					LapEndMm = ((num3 > 1) ? Math.Min(num2 + num, num4) : num2)
				});
				if (num4 >= double_1 - 0.5)
				{
					break;
				}
				num2 = num4 - num;
				num3++;
				if (num3 > 1000)
				{
					throw new InvalidOperationException("Không thể chia đoạn lồng với dữ liệu hiện tại.");
				}
			}
			return list;
		}
		throw new InvalidOperationException("Chiều dài thanh tối đa phải lớn hơn chiều dài nối.");
	}

	public static IReadOnlyList<BoredPileCageSegment> KrEC7Ij4fn9(BoredPileDetailModel boredPileDetailModel_0)
	{
		if (boredPileDetailModel_0 != null)
		{
			BoredPileMainBarLayer boredPileMainBarLayer = boredPileDetailModel_0.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.IsBase) ?? boredPileDetailModel_0.MainBarLayers.FirstOrDefault();
			if (boredPileMainBarLayer != null)
			{
				return xD4C7fgjlCI(new BoredPileMainBarLayer
				{
					Id = boredPileMainBarLayer.Id,
					Name = boredPileMainBarLayer.Name,
					Kind = boredPileMainBarLayer.Kind,
					Quantity = boredPileMainBarLayer.Quantity,
					DiameterMm = boredPileMainBarLayer.DiameterMm,
					StartMm = 0.0,
					EndMm = Math.Max(0.0, boredPileDetailModel_0.LengthMm),
					AngleOffsetDeg = boredPileMainBarLayer.AngleOffsetDeg,
					Arrangement = boredPileMainBarLayer.Arrangement
				}, 0.0 - Math.Max(0.0, boredPileDetailModel_0.DowelLengthMm), Math.Max(0.0, boredPileDetailModel_0.LengthMm - boredPileDetailModel_0.CageBottomClearanceMm), boredPileDetailModel_0.StockLengthMm, boredPileDetailModel_0.LapMultiplier);
			}
			return Array.Empty<BoredPileCageSegment>();
		}
		throw new ArgumentNullException("model");
	}

	public static void eAXC7y2ipSL(BoredPileDetailModel boredPileDetailModel_0)
	{
		if (boredPileDetailModel_0 == null)
		{
			return;
		}
		double num = Math.Max(0.0, boredPileDetailModel_0.LengthMm - boredPileDetailModel_0.CageBottomClearanceMm);
		if (!(num > 0.0))
		{
			return;
		}
		double num2 = ((boredPileDetailModel_0.SpiralZones.Count <= 0) ? 0.0 : boredPileDetailModel_0.SpiralZones.Max((BoredPileSpiralZone x) => x.EndMm));
		if (boredPileDetailModel_0.SpiralZones.Count != 0 && !(Math.Abs(num2 - num) > 50.0))
		{
			return;
		}
		IReadOnlyList<BoredPileCageSegment> readOnlyList = KrEC7Ij4fn9(boredPileDetailModel_0);
		if (readOnlyList.Count > 0)
		{
			boredPileDetailModel_0.SpiralZones.Clear();
			double a = 0.0;
			for (int num3 = 0; num3 < readOnlyList.Count; num3++)
			{
				double num4 = ((num3 != readOnlyList.Count - 1) ? readOnlyList[num3].EndMm : num);
				double spacingMm = ((num3 >= 2) ? ((num3 < 4) ? 200 : 300) : 150);
				boredPileDetailModel_0.SpiralZones.Add(new BoredPileSpiralZone
				{
					Id = $"D{num3 + 1}",
					Name = $"Đai Đ{num3 + 1}",
					StartMm = Math.Round(a),
					EndMm = Math.Round(num4),
					DiameterMm = 10.0,
					SpacingMm = spacingMm
				});
				a = num4;
			}
		}
	}

	public static IReadOnlyList<BoredPileValidationItem> Validate(BoredPileDetailModel model)
	{
		List<BoredPileValidationItem> list = new List<BoredPileValidationItem>();
		if (model != null)
		{
			list.Add(new BoredPileValidationItem(model.LengthMm > 0.0, "Chiều dài cọc phải lớn hơn 0."));
			list.Add(new BoredPileValidationItem(model.DiameterMm > model.CoverMm * 2.0, "Lớp bảo vệ phải nhỏ hơn bán kính cọc."));
			list.Add(new BoredPileValidationItem(model.StockLengthMm > 1000.0, "Chiều dài thanh tối đa phải hợp lệ."));
			list.Add(new BoredPileValidationItem(model.MainBarLayers.Count > 0, "Cần có ít nhất 1 lớp thép chủ cơ sở."));
			foreach (BoredPileMainBarLayer mainBarLayer in model.MainBarLayers)
			{
				bool bool_ = !(mainBarLayer.StartMm < 0.0) && mainBarLayer.EndMm > mainBarLayer.StartMm && mainBarLayer.EndMm <= model.LengthMm + 10.0;
				list.Add(new BoredPileValidationItem(bool_, mainBarLayer.Name + ": phạm vi nằm trong chiều dài cọc."));
			}
			foreach (BoredPileSpiralZone spiralZone in model.SpiralZones)
			{
				bool bool_2 = !(spiralZone.StartMm < 0.0) && spiralZone.EndMm > spiralZone.StartMm && spiralZone.EndMm <= model.LengthMm + 10.0;
				list.Add(new BoredPileValidationItem(bool_2, spiralZone.Name + ": phạm vi đai hợp lệ."));
			}
			try
			{
				bool bool_3 = KrEC7Ij4fn9(model).All((BoredPileCageSegment x) => x.LengthMm <= model.StockLengthMm + 0.5);
				list.Add(new BoredPileValidationItem(bool_3, "Mọi đoạn thép cơ sở không vượt chiều dài thanh tối đa."));
			}
			catch (Exception ex)
			{
				list.Add(new BoredPileValidationItem(bool_1: false, ex.Message));
			}
			list.Add(new BoredPileValidationItem(bool_1: true, "Nối theo mối ghép lồng, không chia nhóm nối so le."));
			return list;
		}
		list.Add(new BoredPileValidationItem(bool_1: false, "Chưa có dữ liệu cọc."));
		return list;
	}

	internal static bool IPTQVfwYWF1mw22IoMTZ()
	{
		return IHUcjowYSxhRsyfkBM67 == null;
	}
}
