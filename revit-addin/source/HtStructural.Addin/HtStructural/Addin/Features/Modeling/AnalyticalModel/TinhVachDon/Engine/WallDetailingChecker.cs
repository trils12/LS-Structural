using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class WallDetailingChecker
{
	public static List<DetailingCheckItem> WhYNeufPW8C(DiscretizedSection discretizedSection_0, WallDetailingRules wallDetailingRules_0 = null, double? nullable_0 = null, double? nullable_1 = null, double? nullable_2 = null)
	{
		WallDetailingRules wallDetailingRules = wallDetailingRules_0 ?? new WallDetailingRules();
		List<DetailingCheckItem> list = new List<DetailingCheckItem>();
		double num = discretizedSection_0.Rho * 100.0;
		double num2 = wallDetailingRules.toKNeQhcBeH(nullable_1);
		list.Add(new DetailingCheckItem
		{
			Name = "Hàm lượng cốt thép dọc ρ",
			Value = num,
			Limit = num2,
			Unit = "%",
			Ok = (num >= num2 - 1E-09),
			Kind = "min",
			Note = wallDetailingRules.VdqNerpSwtX(nullable_1)
		});
		list.Add(new DetailingCheckItem
		{
			Name = "Hàm lượng cốt thép dọc ρ",
			Value = num,
			Limit = wallDetailingRules.RhoMaxPercent,
			Unit = "%",
			Ok = (num <= wallDetailingRules.RhoMaxPercent + 1E-09),
			Kind = "max"
		});
		if (discretizedSection_0.Sa.Length != 0)
		{
			double[] array = discretizedSection_0.Sa.Select((double sa) => Math.Sqrt(4.0 * sa / Math.PI)).ToArray();
			double num3 = array.Min();
			list.Add(new DetailingCheckItem
			{
				Name = "Đường kính thanh nhỏ nhất",
				Value = num3,
				Limit = wallDetailingRules.DiaMin,
				Unit = "mm",
				Ok = (num3 >= wallDetailingRules.DiaMin - 1E-09),
				Kind = "min"
			});
			WallSectionShapeFactory.QUOwbXBEZD1LXLqha7Iq qUOwbXBEZD1LXLqha7Iq = WallSectionShapeFactory.lpXNCq7Rj9G(discretizedSection_0.Sx.Zip(discretizedSection_0.Sy, (double x, double y) => new { x, y }).Zip(array, (pos, d) => new SectionBar(pos.x, pos.y, d)).ToList(), discretizedSection_0.SpacingEdges, nullable_2);
			double num4 = wallDetailingRules.SpacingMax;
			string note = "";
			if (nullable_0.HasValue)
			{
				double val = wallDetailingRules.SpacingMaxFactorT * nullable_0.Value;
				num4 = Math.Min(num4, val);
				note = $"= min({wallDetailingRules.SpacingMax:F0}; {wallDetailingRules.SpacingMaxFactorT:G}×{nullable_0.Value:F0})";
			}
			list.Add(new DetailingCheckItem
			{
				Name = "Khoảng cách tim-tim lớn nhất",
				Value = qUOwbXBEZD1LXLqha7Iq.MaxCcAdj,
				Limit = num4,
				Unit = "mm",
				Ok = (qUOwbXBEZD1LXLqha7Iq.MaxCcAdj <= num4 + 1E-09),
				Kind = "max",
				Note = note
			});
			list.Add(new DetailingCheckItem
			{
				Name = "Khoảng hở nhỏ nhất giữa hai thanh",
				Value = qUOwbXBEZD1LXLqha7Iq.MinClear,
				Limit = wallDetailingRules.ClearMin,
				Unit = "mm",
				Ok = (qUOwbXBEZD1LXLqha7Iq.MinClear >= wallDetailingRules.ClearMin - 1E-09),
				Kind = "min"
			});
		}
		return list;
	}

	public static bool fGdNe1bYd2G(IEnumerable<DetailingCheckItem> ienumerable_0)
	{
		return ienumerable_0.All((DetailingCheckItem f) => f.Ok);
	}
}
