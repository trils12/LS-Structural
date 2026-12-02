using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class TrussWindLoadCalculator
{
	public static readonly string[] WindZones;

	public static readonly string[] TerrainTypes;

	internal static object TI4TN6QvSjmcb1jWlNXO;

	public static TrussWindLoadResult p2Ylx5mFkYc(IList<TrussNodeData> ilist_0, TrussWindLoadInput trussWindLoadInput_0)
	{
		TrussWindLoadResult trussWindLoadResult2 = new TrussWindLoadResult();
		if (ilist_0 == null || trussWindLoadInput_0 == null)
		{
			return trussWindLoadResult2;
		}
		List<TrussNodeData> list = (from n in ilist_0.Where((TrussNodeData n) =>
			{
				if (string.IsNullOrEmpty(n.Key))
				{
					return false;
				}
				return n.Role == TrussNodeRole.TopChord || n.Role == TrussNodeRole.TopOverhang;
			})
			orderby n.X
			select n).ToList();
		if (list.Count < 2)
		{
			trussWindLoadResult2.Summary = "Không đủ nút cánh trên để quy tải gió.";
			return trussWindLoadResult2;
		}
		double double_ = (trussWindLoadResult2.ZTopM = trussWindLoadInput_0.BaseElevationM + list.Max((TrussNodeData n) => n.Y) / 1000.0);
		trussWindLoadResult2.W0 = ModelEtabsWindCalculator.pWLmgVN8nfn(trussWindLoadInput_0.WindZone);
		trussWindLoadResult2.Kz = ModelEtabsWindCalculator.w7VmgnTmx5B(double_, trussWindLoadInput_0.TerrainType);
		trussWindLoadResult2.WWindward = trussWindLoadResult2.W0 * trussWindLoadResult2.Kz * trussWindLoadInput_0.Ce1Windward;
		trussWindLoadResult2.WLeeward = trussWindLoadResult2.W0 * trussWindLoadResult2.Kz * trussWindLoadInput_0.Ce2Leeward;
		double x = list.OrderByDescending((TrussNodeData n) => n.Y).First().X;
		double num2 = 0.0;
		Dictionary<string, double[]> dictionary = new Dictionary<string, double[]>(StringComparer.Ordinal);
		for (int num3 = 0; num3 < list.Count - 1; num3++)
		{
			TrussNodeData trussNodeData = list[num3];
			TrussNodeData trussNodeData2 = list[num3 + 1];
			double num4 = (trussNodeData2.X - trussNodeData.X) / 1000.0;
			double num5 = (trussNodeData2.Y - trussNodeData.Y) / 1000.0;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 >= 1E-09)
			{
				double num7 = Math.Abs(Math.Atan2(num5, num4)) * 180.0 / Math.PI;
				if (!(num7 <= num2))
				{
					num2 = num7;
				}
				double num8 = num4 / num6;
				double num9 = 0.0 - num5 / num6;
				double num10 = num8;
				if (!(num10 >= 0.0))
				{
					num9 = 0.0 - num9;
					num10 = 0.0 - num10;
				}
				double num11 = (trussNodeData.X + trussNodeData2.X) / 2.0;
				double num12 = ((!((!trussWindLoadInput_0.BlowingPositiveX) ? (num11 > x) : (num11 < x))) ? trussWindLoadResult2.WLeeward : trussWindLoadResult2.WWindward) * num6 * trussWindLoadInput_0.SpacingM;
				double num13 = num12 * num9;
				double num14 = num12 * num10;
				zeHlxu2Fs2U(dictionary, trussNodeData.Key, num13 / 2.0, num14 / 2.0, num6 / 2.0);
				zeHlxu2Fs2U(dictionary, trussNodeData2.Key, num13 / 2.0, num14 / 2.0, num6 / 2.0);
			}
		}
		trussWindLoadResult2.SlopeDeg = num2;
		foreach (TrussNodeData item in list)
		{
			if (dictionary.TryGetValue(item.Key, out var value))
			{
				trussWindLoadResult2.Nodes.Add(new WindNodalLoad
				{
					NodeKey = item.Key,
					Fx = value[0],
					Fz = value[1],
					TributaryM = value[2]
				});
			}
		}
		double value2 = trussWindLoadResult2.Nodes.Sum((WindNodalLoad windNodalLoad) => windNodalLoad.Fx);
		double value3 = trussWindLoadResult2.Nodes.Sum((WindNodalLoad windNodalLoad) => windNodalLoad.Fz);
		trussWindLoadResult2.Summary = $"W0={trussWindLoadResult2.W0:F2} kN/m² · k(z={trussWindLoadResult2.ZTopM:F1}m)={trussWindLoadResult2.Kz:F3} · dốc mái {trussWindLoadResult2.SlopeDeg:F1}°\nw đón gió={trussWindLoadResult2.WWindward:F3} kN/m² · w khuất gió={trussWindLoadResult2.WLeeward:F3} kN/m²\nTổng lực quy về nút: ΣFx={value2:F2} kN · ΣFz={value3:F2} kN trên {trussWindLoadResult2.Nodes.Count} nút.";
		return trussWindLoadResult2;
	}

	private static void zeHlxu2Fs2U(Dictionary<string, double[]> dictionary_0, string string_0, double double_0, double double_1, double double_2)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!dictionary_0.TryGetValue(string_0, out var value))
			{
				value = (dictionary_0[string_0] = new double[3]);
			}
			value[0] += double_0;
			value[1] += double_1;
			value[2] += double_2;
		}
	}

	static TrussWindLoadCalculator()
	{
		WindZones = new string[10] { "I-A", "I-B", "II-A", "II-B", "III-A", "III-B", "IV-A", "IV-B", "V-A", "V-B" };
		TerrainTypes = new string[4] { "A", "B", "C", "D" };
	}

	internal static bool Al6KjDQvWNbD1DUCoLSb()
	{
		return TI4TN6QvSjmcb1jWlNXO == null;
	}
}
