using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairCodeChecker
{
	public static readonly object WliepJva8Bk;

	private static object DsR2AvQRynKgT8ZsFhTv;

	public static List<StairCodeCheckItem> NARepPsighD(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0)
	{
		List<StairCodeCheckItem> list = new List<StairCodeCheckItem>();
		if (steelStairDesign_0 == null || steelStairGeometry_0 == null)
		{
			return list;
		}
		SteelStairConstructionSettings steelStairConstructionSettings = steelStairDesign_0.Construction ?? new SteelStairConstructionSettings();
		int num = Math.Max(0, Math.Min(((Array)WliepJva8Bk).Length - 1, steelStairConstructionSettings.CodeWidthCase));
		double num2 = ((steelStairDesign_0.StringerProfile != null && !(steelStairDesign_0.StringerProfile.SectionWidthMm <= 1.0)) ? steelStairDesign_0.StringerProfile.SectionWidthMm : 75.0);
		double num3 = steelStairDesign_0.StairWidthMm - 2.0 * steelStairDesign_0.StringerInsetMm - num2;
		list.Add(new StairCodeCheckItem
		{
			Item = "Chiều rộng bản thang (thông thủy giữa xương)",
			Value = jT1epRmUgev(num3),
			Limit = "≥ " + jT1epRmUgev((((double, string)[])WliepJva8Bk)[num].Item1) + " (" + (((double, string)[])WliepJva8Bk)[num].Item2 + ")",
			Clause = "3.4.1",
			Ok = (num3 >= (((double, string)[])WliepJva8Bk)[num].Item1 - 0.5)
		});
		double num4 = 0.0;
		double num5 = double.MaxValue;
		double num6 = double.MaxValue;
		double num7 = 0.0;
		foreach (StairFlightGeometry flight in steelStairGeometry_0.Flights)
		{
			if (!(flight.ActualTreadMm <= 0.0))
			{
				num4 = Math.Max(num4, Math.Atan2(flight.ActualRiserMm, flight.ActualTreadMm) * 180.0 / Math.PI);
				num5 = Math.Min(num5, flight.ActualTreadMm);
				num6 = Math.Min(num6, flight.ActualRiserMm);
				num7 = Math.Max(num7, flight.ActualRiserMm);
			}
		}
		if (steelStairGeometry_0.Flights.Count > 0)
		{
			list.Add(new StairCodeCheckItem
			{
				Item = "Độ dốc thang",
				Value = num4.ToString("0.0", CultureInfo.InvariantCulture) + "°",
				Limit = "≤ 45° (1:1)",
				Clause = "3.4.2",
				Ok = (num4 <= 45.000001)
			});
			list.Add(new StairCodeCheckItem
			{
				Item = "Chiều rộng mặt bậc",
				Value = jT1epRmUgev(num5),
				Limit = "≥ 250 mm",
				Clause = "3.4.2",
				Ok = (num5 >= 249.5)
			});
			list.Add(new StairCodeCheckItem
			{
				Item = "Chiều cao bậc",
				Value = jT1epRmUgev(num6) + ((Math.Abs(num7 - num6) <= 0.5) ? string.Empty : (" – " + jT1epRmUgev(num7))),
				Limit = "50 – 220 mm",
				Clause = "3.4.2",
				Ok = (!(num6 < 50.0) && num7 <= 220.5)
			});
		}
		list.Add(new StairCodeCheckItem
		{
			Item = "Chiều rộng chiếu thang",
			Value = jT1epRmUgev(steelStairDesign_0.LandingDepthMm),
			Limit = "≥ chiều rộng vế " + jT1epRmUgev(steelStairDesign_0.StairWidthMm),
			Clause = "3.4.3",
			Ok = (steelStairDesign_0.LandingDepthMm >= steelStairDesign_0.StairWidthMm - 0.5)
		});
		list.Add(new StairCodeCheckItem
		{
			Item = "Lan can tay vịn (chênh cao > 45 cm)",
			Value = ((!steelStairDesign_0.CreateRailing) ? "Không" : "Có"),
			Limit = "Bắt buộc",
			Clause = "3.3.7",
			Ok = (steelStairDesign_0.CreateRailing || steelStairGeometry_0.TotalHeightMm <= 450.0)
		});
		list.Add(new StairCodeCheckItem
		{
			Item = "Chiều cao lan can thang hở ngoài nhà (thang bộ loại 3)",
			Value = ((!steelStairDesign_0.CreateRailing) ? "-" : jT1epRmUgev(steelStairDesign_0.RailingHeightMm)),
			Limit = "1,2 m",
			Clause = "3.4.2",
			Ok = (steelStairDesign_0.CreateRailing && steelStairDesign_0.RailingHeightMm >= 1199.5)
		});
		list.Add(new StairCodeCheckItem
		{
			Item = "Vật liệu thang bộ loại 3",
			Value = "Thép (không cháy)",
			Limit = "Vật liệu không cháy",
			Clause = "3.4.2",
			Ok = true
		});
		return list;
	}

	public static string Format(IEnumerable<StairCodeCheckItem> items)
	{
		return string.Join(Environment.NewLine, items.Select((StairCodeCheckItem i) => ((!i.Ok) ? "✗ " : "✓ ") + i.Item + ": " + i.Value + " (" + i.Limit + ", mục " + i.Clause + ")"));
	}

	private static string jT1epRmUgev(double double_0)
	{
		return double_0.ToString("0", CultureInfo.InvariantCulture) + " mm";
	}

	static StairCodeChecker()
	{
		WliepJva8Bk = new (double, string)[4]
		{
			(900.0, "0,9 m - trường hợp thông thường"),
			(1200.0, "1,2 m - tầng bất kỳ (trừ tầng 1) > 200 người"),
			(1350.0, "1,35 m - nhà nhóm F1.1"),
			(700.0, "0,7 m - dẫn đến chỗ làm việc đơn lẻ")
		};
	}

	internal static bool sql1sAQRSRdk5VHXITlv()
	{
		return DsR2AvQRynKgT8ZsFhTv == null;
	}
}
