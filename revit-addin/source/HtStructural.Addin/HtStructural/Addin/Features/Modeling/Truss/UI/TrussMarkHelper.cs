using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class TrussMarkHelper
{
	private struct iRiYf3JvUPChGTlJ9l20
	{
		public double jZPJvL8k4Ve;

		public double taBJvCOT11s;
	}

	internal static object HaIgINQv7JAqIcT3FMvq;

	public static string gYulxE57WLo(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.VerticalWeb => "TD", 
			TrussMemberType.TopChord => "CT", 
			TrussMemberType.BottomChord => "CD", 
			_ => "TX", 
		};
	}

	private static int UXllx44Mr3t(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.VerticalWeb => 2, 
			TrussMemberType.TopChord => 0, 
			TrussMemberType.BottomChord => 1, 
			_ => 3, 
		};
	}

	private static string Bw8lxo16T9Z(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "(chưa gán)";
		}
		return string_0.Normalize(NormalizationForm.FormC).Trim();
	}

	public static List<TrussMemberMark> FqxlxkAxXgN(IReadOnlyList<TrussMemberBody> ireadOnlyList_0, IReadOnlyDictionary<int, TrussMemberData> ireadOnlyDictionary_0, List<TrussMemberData> list_0, List<TrussNodeData> list_1, TrussShopDrawingOptions trussShopDrawingOptions_0, out Dictionary<int, string> dictionary_0)
	{
		dictionary_0 = new Dictionary<int, string>();
		List<TrussMemberMark> list = new List<TrussMemberMark>();
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return list;
		}
		trussShopDrawingOptions_0 = trussShopDrawingOptions_0 ?? new TrussShopDrawingOptions();
		double num = ((trussShopDrawingOptions_0.LengthToleranceMm <= 0.0) ? 1.0 : trussShopDrawingOptions_0.LengthToleranceMm);
		double tkrJvleXaPp = ((trussShopDrawingOptions_0.AngleToleranceDeg <= 0.0) ? 0.5 : trussShopDrawingOptions_0.AngleToleranceDeg);
		Dictionary<int, iRiYf3JvUPChGTlJ9l20> ftBJveA4KiY = gpwlxFylFox(ireadOnlyList_0, list_0, list_1);
		var list2 = (from b in ireadOnlyList_0
			group b by new
			{
				Type = b.Type,
				Profile = Bw8lxo16T9Z(b.ProfileName)
			} into g
			orderby UXllx44Mr3t(g.Key.Type)
			select g).ThenBy(g => g.Key.Profile, StringComparer.Ordinal).ToList();
		List<TrussMemberMark> list3 = new List<TrussMemberMark>();
		foreach (var item in list2)
		{
			List<TrussMemberBody> list4 = item.OrderBy((TrussMemberBody b) => b.CutLengthMm).ToList();
			List<List<TrussMemberBody>> list5 = new List<List<TrussMemberBody>>();
			List<TrussMemberBody> list6 = null;
			double num2 = 0.0;
			foreach (TrussMemberBody item2 in list4)
			{
				if (list6 == null || item2.CutLengthMm - num2 > num)
				{
					list6 = new List<TrussMemberBody>();
					list5.Add(list6);
					num2 = item2.CutLengthMm;
				}
				list6.Add(item2);
			}
			foreach (List<TrussMemberBody> item3 in list5)
			{
				IEnumerable<IGrouping<string, TrussMemberBody>> enumerable = (trussShopDrawingOptions_0.GroupByEndAngle ? item3.GroupBy((TrussMemberBody b) =>
				{
					iRiYf3JvUPChGTlJ9l20 iRiYf3JvUPChGTlJ9l21 = ((!ftBJveA4KiY.ContainsKey(b.MemberId)) ? default(iRiYf3JvUPChGTlJ9l20) : ftBJveA4KiY[b.MemberId]);
					return $"{Snap(iRiYf3JvUPChGTlJ9l21.jZPJvL8k4Ve, tkrJvleXaPp):F1}/{Snap(iRiYf3JvUPChGTlJ9l21.taBJvCOT11s, tkrJvleXaPp):F1}";
				}) : (from _ in item3
					group _ by "*"));
				foreach (IGrouping<string, TrussMemberBody> item4 in enumerable)
				{
					List<TrussMemberBody> list7 = item4.ToList();
					TrussMemberBody trussMemberBody2 = list7[0];
					iRiYf3JvUPChGTlJ9l20 iRiYf3JvUPChGTlJ9l20_ = ((!ftBJveA4KiY.ContainsKey(trussMemberBody2.MemberId)) ? default(iRiYf3JvUPChGTlJ9l20) : ftBJveA4KiY[trussMemberBody2.MemberId]);
					double num3 = list7.Average((TrussMemberBody b) => b.CutLengthMm);
					double num4 = ((ireadOnlyDictionary_0 != null && ireadOnlyDictionary_0.ContainsKey(trussMemberBody2.MemberId) && ireadOnlyDictionary_0[trussMemberBody2.MemberId].Profile != null) ? ireadOnlyDictionary_0[trussMemberBody2.MemberId].Profile.WeightKgM : 0.0);
					double num5 = num3 / 1000.0 * num4;
					double firstAppearXMm = list7.Min((TrussMemberBody b) => Math.Min(b.CenterStart.X, b.CenterEnd.X));
					list3.Add(new TrussMemberMark
					{
						Type = trussMemberBody2.Type,
						ProfileName = Bw8lxo16T9Z(trussMemberBody2.ProfileName),
						CutLengthMm = num3,
						CutLengthMinMm = list7.Min((TrussMemberBody b) => b.CutLengthMm),
						CutLengthMaxMm = list7.Max((TrussMemberBody b) => b.CutLengthMm),
						AngleStartDeg = Snap(iRiYf3JvUPChGTlJ9l20_.jZPJvL8k4Ve, tkrJvleXaPp),
						AngleEndDeg = Snap(iRiYf3JvUPChGTlJ9l20_.taBJvCOT11s, tkrJvleXaPp),
						Quantity = list7.Count,
						UnitWeightKg = num5,
						TotalWeightKg = num5 * (double)list7.Count,
						MemberIds = (from b in list7
							select b.MemberId into i
							orderby i
							select i).ToList(),
						FirstAppearXMm = firstAppearXMm,
						GroupKey = yQmlxA24Xjb(trussMemberBody2.Type, Bw8lxo16T9Z(trussMemberBody2.ProfileName), num3, iRiYf3JvUPChGTlJ9l20_, tkrJvleXaPp)
					});
				}
			}
		}
		List<TrussMemberMark> list8 = (from m in list3
			orderby UXllx44Mr3t(m.Type), Math.Round(m.FirstAppearXMm / 10.0), m.CutLengthMm
			select m).ThenBy((TrussMemberMark m) => m.ProfileName, StringComparer.Ordinal).ThenBy((TrussMemberMark m) => m.AngleStartDeg).ThenBy((TrussMemberMark m) => m.AngleEndDeg)
			.ToList();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (TrussMemberMark item5 in list8)
		{
			string text = gYulxE57WLo(item5.Type);
			item5.Mark = text + (dictionary[text] = ((!dictionary.ContainsKey(text)) ? 1 : (dictionary[text] + 1)));
			foreach (int memberId in item5.MemberIds)
			{
				dictionary_0[memberId] = item5.Mark;
			}
			list.Add(item5);
		}
		return list;
	}

	private static double Snap(double deg, double tol)
	{
		if (tol > 0.0)
		{
			return Math.Round(deg / tol, MidpointRounding.AwayFromZero) * tol;
		}
		return deg;
	}

	private static string yQmlxA24Xjb(TrussMemberType trussMemberType_0, object object_1, double double_0, iRiYf3JvUPChGTlJ9l20 iRiYf3JvUPChGTlJ9l20_0, double double_1)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|L{2:F1}|A{3:F1}|B{4:F1}", trussMemberType_0, object_1, double_0, Snap(iRiYf3JvUPChGTlJ9l20_0.jZPJvL8k4Ve, double_1), Snap(iRiYf3JvUPChGTlJ9l20_0.taBJvCOT11s, double_1));
	}

	private static Dictionary<int, iRiYf3JvUPChGTlJ9l20> gpwlxFylFox(IReadOnlyList<TrussMemberBody> ireadOnlyList_0, List<TrussMemberData> list_0, List<TrussNodeData> list_1)
	{
		Dictionary<int, iRiYf3JvUPChGTlJ9l20> dictionary = new Dictionary<int, iRiYf3JvUPChGTlJ9l20>();
		if (list_0 == null || list_1 == null)
		{
			return dictionary;
		}
		Dictionary<int, TrussNodeData> dictionary2 = new Dictionary<int, TrussNodeData>();
		foreach (TrussNodeData item in list_1)
		{
			dictionary2[item.Id] = item;
		}
		Dictionary<int, TrussMemberData> dictionary3 = new Dictionary<int, TrussMemberData>();
		foreach (TrussMemberData item2 in list_0)
		{
			dictionary3[item2.Id] = item2;
		}
		foreach (TrussMemberBody item3 in ireadOnlyList_0)
		{
			if (dictionary3.TryGetValue(item3.MemberId, out var value) && dictionary2.TryGetValue(value.StartNodeId, out var value2) && dictionary2.TryGetValue(value.EndNodeId, out var value3))
			{
				double val = M0clxYXxcmw(value2, value3, list_0, dictionary2);
				double val2 = M0clxYXxcmw(value3, value2, list_0, dictionary2);
				dictionary[item3.MemberId] = new iRiYf3JvUPChGTlJ9l20
				{
					jZPJvL8k4Ve = Math.Min(val, val2),
					taBJvCOT11s = Math.Max(val, val2)
				};
			}
		}
		return dictionary;
	}

	private static double M0clxYXxcmw(TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, List<TrussMemberData> list_0, Dictionary<int, TrussNodeData> dictionary_0)
	{
		double num = Math.Atan2(trussNodeData_1.Y - trussNodeData_0.Y, trussNodeData_1.X - trussNodeData_0.X) * 180.0 / Math.PI;
		double num2 = kL9lxdbe0S1(trussNodeData_0, list_0, dictionary_0);
		double num3 = Math.Abs(num - num2) % 180.0;
		if (num3 > 90.0)
		{
			num3 = 180.0 - num3;
		}
		return num3;
	}

	private static double kL9lxdbe0S1(TrussNodeData trussNodeData_0, List<TrussMemberData> list_0, Dictionary<int, TrussNodeData> dictionary_0)
	{
		foreach (TrussMemberData item in list_0)
		{
			if ((item.Type == TrussMemberType.TopChord || item.Type == TrussMemberType.BottomChord) && (item.StartNodeId == trussNodeData_0.Id || item.EndNodeId == trussNodeData_0.Id) && dictionary_0.TryGetValue(item.StartNodeId, out var value) && dictionary_0.TryGetValue(item.EndNodeId, out var value2))
			{
				double num = value2.X - value.X;
				double num2 = value2.Y - value.Y;
				if (!(num >= 0.0))
				{
					num = 0.0 - num;
					num2 = 0.0 - num2;
				}
				if (Math.Abs(num) >= 1E-09 || !(Math.Abs(num2) < 1E-09))
				{
					return Math.Atan2(num2, num) * 180.0 / Math.PI;
				}
			}
		}
		return 0.0;
	}

	public static string vMXlxps8n7e(IEnumerable<TrussMemberMark> ienumerable_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Ma    | Loai        | Tiet dien              | Dai cat  | Goc1  | Goc2  | SL | KhoaGop");
		foreach (TrussMemberMark item in ienumerable_0.OrderBy((TrussMemberMark x) => x.Mark, StringComparer.Ordinal))
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-5} | {1,-11} | {2,-22} | {3,8:F1} | {4,5:F1} | {5,5:F1} | {6,2} | {7}", item.Mark, item.TypeText, item.ProfileName, item.CutLengthMm, item.AngleStartDeg, item.AngleEndDeg, item.Quantity, item.GroupKey));
		}
		return stringBuilder.ToString();
	}

	internal static bool Kgij6CQvOm34slU85mIw()
	{
		return HaIgINQv7JAqIcT3FMvq == null;
	}
}
