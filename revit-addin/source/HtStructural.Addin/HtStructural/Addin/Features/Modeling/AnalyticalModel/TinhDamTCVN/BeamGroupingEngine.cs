using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal class BeamGroupingEngine
{
	private static object OdNC3Z6SAx5VHMtMoOZq;

	public void fv2jQsxoq2f(List<BeamGroupingSegment> list_0, BeamGroupConfig beamGroupConfig_0, string string_0 = "")
	{
		if (beamGroupConfig_0.Rule != BeamGroupingRule.SingleBeam)
		{
			List<BeamGroupingSegment> list = list_0.Where((BeamGroupingSegment b) => b.dFwjwFy755W(beamGroupConfig_0.XAxisDeviation)).ToList();
			List<BeamGroupingSegment> list_1 = list_0.Except(list).ToList();
			YT9jQLdhSrL(list, beamGroupConfig_0.GroupNameX, beamGroupConfig_0.StartNumberX, beamGroupConfig_0, bool_0: true, string_0);
			YT9jQLdhSrL(list_1, beamGroupConfig_0.GroupNameY, beamGroupConfig_0.StartNumberY, beamGroupConfig_0, bool_0: false, string_0);
		}
		else
		{
			VvZjQHh3uDy(list_0, beamGroupConfig_0, string_0);
		}
	}

	private void VvZjQHh3uDy(List<BeamGroupingSegment> list_0, BeamGroupConfig beamGroupConfig_0, string string_0)
	{
		int num = beamGroupConfig_0.StartNumberX;
		int num2 = beamGroupConfig_0.StartNumberY;
		string text = ((!string.IsNullOrWhiteSpace(beamGroupConfig_0.NameFormat)) ? beamGroupConfig_0.NameFormat : "{P}{N}");
		List<BeamGroupingSegment> list = new List<BeamGroupingSegment>();
		List<BeamGroupingSegment> list2 = new List<BeamGroupingSegment>();
		foreach (BeamGroupingSegment item in list_0)
		{
			if (!item.dFwjwFy755W(beamGroupConfig_0.XAxisDeviation))
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (BeamGroupingSegment item2 in list)
		{
			string text2 = text.Replace("{T}", string_0).Replace("{P}", beamGroupConfig_0.GroupNameX).Replace("{N}", num.ToString())
				.Replace("{S}", "")
				.TrimEnd('.');
			item2.Item.GroupName = text2;
			if (!beamGroupConfig_0.IncludeSequenceNumber || !text.Contains("{S}"))
			{
				item2.Item.GroupDetailName = text2;
			}
			else
			{
				item2.Item.GroupDetailName = text.Replace("{T}", string_0).Replace("{P}", beamGroupConfig_0.GroupNameX).Replace("{N}", num.ToString())
					.Replace("{S}", "1");
			}
			num++;
		}
		foreach (BeamGroupingSegment item3 in list2)
		{
			string text3 = text.Replace("{T}", string_0).Replace("{P}", beamGroupConfig_0.GroupNameY).Replace("{N}", num2.ToString())
				.Replace("{S}", "")
				.TrimEnd('.');
			item3.Item.GroupName = text3;
			if (!beamGroupConfig_0.IncludeSequenceNumber || !text.Contains("{S}"))
			{
				item3.Item.GroupDetailName = text3;
			}
			else
			{
				item3.Item.GroupDetailName = text.Replace("{T}", string_0).Replace("{P}", beamGroupConfig_0.GroupNameY).Replace("{N}", num2.ToString())
					.Replace("{S}", "1");
			}
			num2++;
		}
	}

	private void CZqjQUKcBrU(BeamGroupingSegment beamGroupingSegment_0, bool bool_0, out double[] double_0, out double[] double_1)
	{
		int num = ((!bool_0) ? 1 : 0);
		if (beamGroupingSegment_0.PointI[num] > beamGroupingSegment_0.PointJ[num])
		{
			double_0 = beamGroupingSegment_0.PointJ;
			double_1 = beamGroupingSegment_0.PointI;
		}
		else
		{
			double_0 = beamGroupingSegment_0.PointI;
			double_1 = beamGroupingSegment_0.PointJ;
		}
	}

	private void YT9jQLdhSrL(List<BeamGroupingSegment> list_0, string string_0, int int_0, BeamGroupConfig beamGroupConfig_0, bool bool_0, string string_1 = "")
	{
		var source = list_0.Select((BeamGroupingSegment b) =>
		{
			CZqjQUKcBrU(b, bool_0, out var double_8, out var _);
			return new
			{
				Beam = b,
				MinPt = double_8
			};
		}).ToList();
		source = (bool_0 ? (from x in source
			orderby Math.Round(x.MinPt[1], 3), Math.Round(x.MinPt[0], 3)
			select x).ToList() : (from x in source
			orderby Math.Round(x.MinPt[0], 3), Math.Round(x.MinPt[1], 3)
			select x).ToList());
		List<BeamGroupingSegment> list = source.Select(x => x.Beam).ToList();
		int num = int_0;
		int num2 = ((!bool_0) ? 1 : 0);
		int num3 = (bool_0 ? 1 : 0);
		double num4 = beamGroupConfig_0.MaxGap / 1000.0;
		double maxSupportWidth = beamGroupConfig_0.MaxSupportWidth;
		string text = ((!string.IsNullOrWhiteSpace(beamGroupConfig_0.NameFormat)) ? beamGroupConfig_0.NameFormat : "{P}{N}");
		while (list.Count > 0)
		{
			BeamGroupingSegment beamGroupingSegment2 = list.First();
			string text2 = text.Replace("{T}", string_1).Replace("{P}", string_0).Replace("{N}", num.ToString());
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = $"{string_0}{num}";
			}
			beamGroupingSegment2.Item.GroupName = text2;
			list.Remove(beamGroupingSegment2);
			List<BeamGroupingSegment> list2 = new List<BeamGroupingSegment> { beamGroupingSegment2 };
			bool flag = true;
			while (flag)
			{
				flag = false;
				double num5 = double.MinValue;
				BeamGroupingSegment beamGroupingSegment3 = null;
				double[] double_;
				foreach (BeamGroupingSegment item in list2)
				{
					CZqjQUKcBrU(item, bool_0, out double_, out var double_2);
					if (double_2[num2] > num5)
					{
						num5 = double_2[num2];
						beamGroupingSegment3 = item;
					}
				}
				CZqjQUKcBrU(beamGroupingSegment3, bool_0, out double_, out var double_3);
				BeamGroupingSegment beamGroupingSegment4 = null;
				double num6 = double.MaxValue;
				foreach (BeamGroupingSegment item2 in list)
				{
					if (TsrjQCjC6xR(item2, beamGroupingSegment3, beamGroupConfig_0))
					{
						CZqjQUKcBrU(item2, bool_0, out var double_4, out double_);
						double num7 = double_4[num2] - double_3[num2];
						double num8 = Math.Abs(double_4[num3] - double_3[num3]);
						if (num7 >= 0.0 - num4 && num7 <= maxSupportWidth + num4 && num8 <= num4 && num7 < num6)
						{
							num6 = num7;
							beamGroupingSegment4 = item2;
						}
					}
				}
				if (beamGroupingSegment4 != null)
				{
					beamGroupingSegment4.Item.GroupName = text2;
					list2.Add(beamGroupingSegment4);
					list.Remove(beamGroupingSegment4);
					flag = true;
				}
				double num9 = double.MaxValue;
				BeamGroupingSegment beamGroupingSegment5 = null;
				foreach (BeamGroupingSegment item3 in list2)
				{
					CZqjQUKcBrU(item3, bool_0, out var double_5, out double_);
					if (double_5[num2] < num9)
					{
						num9 = double_5[num2];
						beamGroupingSegment5 = item3;
					}
				}
				CZqjQUKcBrU(beamGroupingSegment5, bool_0, out var double_6, out double_);
				BeamGroupingSegment beamGroupingSegment6 = null;
				double num10 = double.MaxValue;
				foreach (BeamGroupingSegment item4 in list)
				{
					if (TsrjQCjC6xR(item4, beamGroupingSegment5, beamGroupConfig_0))
					{
						CZqjQUKcBrU(item4, bool_0, out double_, out var double_7);
						double num11 = double_6[num2] - double_7[num2];
						double num12 = Math.Abs(double_7[num3] - double_6[num3]);
						if (num11 >= 0.0 - num4 && num11 <= maxSupportWidth + num4 && num12 <= num4 && num11 < num10)
						{
							num10 = num11;
							beamGroupingSegment6 = item4;
						}
					}
				}
				if (beamGroupingSegment6 != null)
				{
					beamGroupingSegment6.Item.GroupName = text2;
					list2.Add(beamGroupingSegment6);
					list.Remove(beamGroupingSegment6);
					flag = true;
				}
			}
			string text3 = text.Replace("{T}", string_1).Replace("{P}", string_0).Replace("{N}", num.ToString())
				.Replace("{S}", "")
				.TrimEnd('.');
			if (!beamGroupConfig_0.IncludeSequenceNumber || !text.Contains("{S}"))
			{
				foreach (BeamGroupingSegment item5 in list2)
				{
					item5.Item.GroupName = text3;
					item5.Item.GroupDetailName = text3;
				}
			}
			else
			{
				int num13 = 1;
				foreach (BeamGroupingSegment item6 in (!bool_0) ? list2.OrderBy((BeamGroupingSegment b) =>
				{
					CZqjQUKcBrU(b, bool_0: false, out var double_8, out var _);
					return Math.Round(double_8[1], 3);
				}).ToList() : list2.OrderBy((BeamGroupingSegment b) =>
				{
					CZqjQUKcBrU(b, bool_0: true, out var double_8, out var _);
					return Math.Round(double_8[0], 3);
				}).ToList())
				{
					item6.Item.GroupName = text3;
					item6.Item.GroupDetailName = text.Replace("{T}", string_1).Replace("{P}", string_0).Replace("{N}", num.ToString())
						.Replace("{S}", num13.ToString());
					num13++;
				}
			}
			num++;
		}
	}

	private bool TsrjQCjC6xR(BeamGroupingSegment beamGroupingSegment_0, BeamGroupingSegment beamGroupingSegment_1, BeamGroupConfig beamGroupConfig_0)
	{
		double num = Math.Abs(beamGroupingSegment_0.AngleNormalized - beamGroupingSegment_1.AngleNormalized);
		if (!(num <= 90.0))
		{
			num = 180.0 - num;
		}
		if (num <= beamGroupConfig_0.MaxAngleBreak)
		{
			if (beamGroupConfig_0.Rule != BeamGroupingRule.ContinuousConsiderSection || (!(Math.Abs(beamGroupingSegment_0.Item.b - beamGroupingSegment_1.Item.b) > 0.001) && !(Math.Abs(beamGroupingSegment_0.Item.h - beamGroupingSegment_1.Item.h) > 0.001)))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	internal static bool jZa3FX6SFLQ6sgNFGUPO()
	{
		return OdNC3Z6SAx5VHMtMoOZq == null;
	}
}
