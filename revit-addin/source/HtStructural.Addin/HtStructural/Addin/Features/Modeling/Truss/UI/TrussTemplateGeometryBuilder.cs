using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussTemplateGeometryBuilder
{
	[CompilerGenerated]
	private List<TrussNodeData> dAyl9lJvqSu = new List<TrussNodeData>();

	[CompilerGenerated]
	private List<TrussMemberData> k2kl9MVjEin = new List<TrussMemberData>();

	private int h6bl99oillb;

	internal static object VA8RJAQvx9tePFucw2Hb;

	public List<TrussNodeData> Nodes
	{
		[CompilerGenerated]
		get
		{
			return dAyl9lJvqSu;
		}
		[CompilerGenerated]
		private set
		{
			dAyl9lJvqSu = value;
		}
	}

	public List<TrussMemberData> Members
	{
		[CompilerGenerated]
		get
		{
			return k2kl9MVjEin;
		}
		[CompilerGenerated]
		private set
		{
			k2kl9MVjEin = value;
		}
	}

	private static TrussNodeData Stamp(TrussNodeData n, string key, TrussNodeRole role, int chordIndex = -1)
	{
		if (n == null)
		{
			return null;
		}
		n.Key = key;
		n.Role = role;
		n.ChordIndex = chordIndex;
		return n;
	}

	public void Hq3lMdrOFhL(TrussTemplateType trussTemplateType_0, double double_0, double double_1, double double_2, double double_3, int int_1, double double_4, double double_5, TrussProfileSet trussProfileSet_0, double double_6 = 0.0, double double_7 = 0.0, double double_8 = 0.0, bool bool_0 = false, bool bool_1 = false, TrussWebPattern trussWebPattern_0 = TrussWebPattern.Auto, bool bool_2 = true, IEnumerable<CustomWebLink> ienumerable_0 = null)
	{
		Nodes.Clear();
		Members.Clear();
		h6bl99oillb = 0;
		if (int_1 < 2)
		{
			int_1 = 2;
		}
		if (!(double_0 >= 1000.0))
		{
			double_0 = 1000.0;
		}
		double num = double_0 / (double)int_1;
		int int_2 = 1;
		int int_3 = 1;
		List<TrussNodeData> list = new List<TrussNodeData>();
		for (int i = 0; i <= int_1; i++)
		{
			double num2 = (double)i * num;
			double double_9 = uD5l9HajwWh(trussTemplateType_0, num2, double_0, double_1, double_2);
			TrussNodeData trussNodeData = Stamp(new TrussNodeData(int_2++, num2, double_9), "B" + i, TrussNodeRole.BottomChord, i);
			if (i == 0 || i == int_1)
			{
				trussNodeData.IsSupport = true;
			}
			list.Add(trussNodeData);
			Nodes.Add(trussNodeData);
		}
		TrussNodeData trussNodeData2 = null;
		TrussNodeData trussNodeData3 = null;
		if (!(double_4 <= 0.0))
		{
			trussNodeData2 = Stamp(new TrussNodeData(int_2++, 0.0 - double_4, 0.0), "BOL", TrussNodeRole.BottomOverhang);
			Nodes.Add(trussNodeData2);
		}
		if (!(double_5 <= 0.0))
		{
			trussNodeData3 = Stamp(new TrussNodeData(int_2++, double_0 + double_5, 0.0), "BOR", TrussNodeRole.BottomOverhang);
			Nodes.Add(trussNodeData3);
		}
		List<TrussNodeData> list2 = new List<TrussNodeData>();
		for (int j = 0; j <= int_1; j++)
		{
			double num3 = (double)j * num;
			double double_10 = uH0l9UwmFSF(trussTemplateType_0, num3, double_0, double_1, double_2, double_3);
			TrussNodeData item = Stamp(new TrussNodeData(int_2++, num3, double_10), "T" + j, TrussNodeRole.TopChord, j);
			list2.Add(item);
			Nodes.Add(item);
		}
		TrussNodeData trussNodeData4 = null;
		TrussNodeData trussNodeData5 = null;
		if (!(double_7 <= 0.0) && list2.Count >= 2)
		{
			trussNodeData4 = Stamp(AkHl9V2kgmU(ref int_2, list2[0], list2[1], double_7), "TOL", TrussNodeRole.TopOverhang);
			Nodes.Add(trussNodeData4);
		}
		if (!(double_8 <= 0.0) && list2.Count >= 2)
		{
			int num4 = list2.Count - 1;
			trussNodeData5 = Stamp(AkHl9V2kgmU(ref int_2, list2[num4], list2[num4 - 1], double_8), "TOR", TrussNodeRole.TopOverhang);
			Nodes.Add(trussNodeData5);
		}
		List<TrussNodeData> list3 = new List<TrussNodeData>();
		if (trussNodeData2 != null)
		{
			list3.Add(trussNodeData2);
		}
		list3.AddRange(list);
		if (trussNodeData3 != null)
		{
			list3.Add(trussNodeData3);
		}
		aypl9nrPBLI(list3, TrussMemberType.BottomChord, trussProfileSet_0.BottomChordProfile, bool_1, ref int_3, double_6);
		List<TrussNodeData> list4 = new List<TrussNodeData>();
		if (trussNodeData4 != null)
		{
			list4.Add(trussNodeData4);
		}
		list4.AddRange(list2);
		if (trussNodeData5 != null)
		{
			list4.Add(trussNodeData5);
		}
		aypl9nrPBLI(list4, TrussMemberType.TopChord, trussProfileSet_0.TopChordProfile, bool_0, ref int_3, double_6);
		PtQl9LoKyng(trussTemplateType_0, list, list2, ref int_3, trussProfileSet_0, double_6, trussWebPattern_0, bool_2);
		uuUlMph5JTy(ienumerable_0, ref int_3, trussProfileSet_0, double_6);
	}

	private void uuUlMph5JTy(IEnumerable<CustomWebLink> ienumerable_0, ref int int_1, TrussProfileSet trussProfileSet_0, double double_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		Dictionary<int, TrussNodeData> dictionary = new Dictionary<int, TrussNodeData>();
		foreach (TrussNodeData node in Nodes)
		{
			dictionary[node.Id] = node;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (TrussMemberData member in Members)
		{
			hashSet.Add((member.StartNodeId >= member.EndNodeId) ? $"{member.EndNodeId}-{member.StartNodeId}" : $"{member.StartNodeId}-{member.EndNodeId}");
		}
		int int_2 = 1;
		foreach (TrussNodeData node2 in Nodes)
		{
			if (node2.Id >= int_2)
			{
				int_2 = node2.Id + 1;
			}
		}
		foreach (CustomWebLink item2 in ienumerable_0)
		{
			if (item2 == null || !dictionary.TryGetValue(item2.NodeAId, out var value))
			{
				continue;
			}
			TrussNodeData value2;
			if (item2.Kind != CustomWebLinkKind.NodeToMemberPerpendicular)
			{
				if (item2.NodeAId == item2.NodeBId || !dictionary.TryGetValue(item2.NodeBId, out value2))
				{
					continue;
				}
			}
			else
			{
				value2 = w3llMtvUAmI(value, item2, ref int_2, dictionary);
				if (value2 == null)
				{
					continue;
				}
			}
			string item = ((value.Id >= value2.Id) ? $"{value2.Id}-{value.Id}" : $"{value.Id}-{value2.Id}");
			if (hashSet.Add(item))
			{
				bool flag = Math.Abs(value.X - value2.X) < 1.0;
				TrussMemberType trussMemberType_ = ((!flag) ? TrussMemberType.DiagonalWeb : TrussMemberType.VerticalWeb);
				SteelProfile xrQ3Qgl3YVo1VrSAZkRG_ = ((!flag) ? trussProfileSet_0.DiagonalWebProfile : trussProfileSet_0.VerticalWebProfile);
				Members.Add(cg3l9eCnAvi(ref int_1, value, value2, trussMemberType_, xrQ3Qgl3YVo1VrSAZkRG_, double_0));
			}
		}
	}

	private TrussNodeData w3llMtvUAmI(TrussNodeData trussNodeData_0, CustomWebLink customWebLink_0, ref int int_1, Dictionary<int, TrussNodeData> dictionary_0)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (TrussNodeData node in Nodes)
		{
			if (!(node.X >= num))
			{
				num = node.X;
			}
			if (!(node.X <= num2))
			{
				num2 = node.X;
			}
			if (!(node.Y >= num3))
			{
				num3 = node.Y;
			}
			if (node.Y > num4)
			{
				num4 = node.Y;
			}
		}
		double double_ = num + (num2 - num) * customWebLink_0.TargetHintXRatio;
		double double_2 = num3 + (num4 - num3) * customWebLink_0.TargetHintYRatio;
		TrussNodeData trussNodeData = null;
		TrussNodeData trussNodeData2 = null;
		double num5 = double.MaxValue;
		foreach (TrussMemberData member in Members)
		{
			if (member.Type == customWebLink_0.TargetMemberType && member.StartNodeId != trussNodeData_0.Id && member.EndNodeId != trussNodeData_0.Id && dictionary_0.TryGetValue(member.StartNodeId, out var value) && dictionary_0.TryGetValue(member.EndNodeId, out var value2))
			{
				double num6 = oXWlMzgpKYR(double_, double_2, value, value2);
				if (num6 < num5)
				{
					num5 = num6;
					trussNodeData = value;
					trussNodeData2 = value2;
				}
			}
		}
		if (trussNodeData == null || trussNodeData2 == null)
		{
			return null;
		}
		double num7 = trussNodeData2.X - trussNodeData.X;
		double num8 = trussNodeData2.Y - trussNodeData.Y;
		double num9 = num7 * num7 + num8 * num8;
		if (num9 >= 1.0)
		{
			double num10 = ((trussNodeData_0.X - trussNodeData.X) * num7 + (trussNodeData_0.Y - trussNodeData.Y) * num8) / num9;
			if (!(num10 > 0.001) || !(num10 < 0.999))
			{
				return null;
			}
			double num11 = trussNodeData.X + num7 * num10;
			double num12 = trussNodeData.Y + num8 * num10;
			if (Math.Sqrt((num11 - trussNodeData_0.X) * (num11 - trussNodeData_0.X) + (num12 - trussNodeData_0.Y) * (num12 - trussNodeData_0.Y)) >= 10.0)
			{
				foreach (TrussNodeData node2 in Nodes)
				{
					if (Math.Abs(node2.X - num11) < 1.0 && !(Math.Abs(node2.Y - num12) >= 1.0))
					{
						return node2;
					}
				}
				TrussNodeData trussNodeData3 = Stamp(new TrussNodeData(int_1++, num11, num12), "P" + ++h6bl99oillb, TrussNodeRole.Custom);
				Nodes.Add(trussNodeData3);
				dictionary_0[trussNodeData3.Id] = trussNodeData3;
				return trussNodeData3;
			}
			return null;
		}
		return null;
	}

	private static double oXWlMzgpKYR(double double_0, double double_1, TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1)
	{
		double num = trussNodeData_1.X - trussNodeData_0.X;
		double num2 = trussNodeData_1.Y - trussNodeData_0.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = ((double_0 - trussNodeData_0.X) * num + (double_1 - trussNodeData_0.Y) * num2) / num3;
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (!(num4 <= 1.0))
			{
				num4 = 1.0;
			}
			double num5 = trussNodeData_0.X + num * num4;
			double num6 = trussNodeData_0.Y + num2 * num4;
			return Math.Sqrt((double_0 - num5) * (double_0 - num5) + (double_1 - num6) * (double_1 - num6));
		}
		return Math.Sqrt((double_0 - trussNodeData_0.X) * (double_0 - trussNodeData_0.X) + (double_1 - trussNodeData_0.Y) * (double_1 - trussNodeData_0.Y));
	}

	private TrussNodeData AkHl9V2kgmU(ref int int_1, TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, double double_0)
	{
		double num = trussNodeData_0.X - trussNodeData_1.X;
		double num2 = trussNodeData_0.Y - trussNodeData_1.Y;
		double num3 = ((num < 0.0) ? (-1.0) : 1.0);
		double num4 = ((Math.Abs(num) <= 1E-06) ? 0.0 : (num2 / num));
		double double_1 = trussNodeData_0.X + num3 * double_0;
		double double_2 = trussNodeData_0.Y + num4 * (num3 * double_0);
		return new TrussNodeData(int_1++, double_1, double_2);
	}

	private void aypl9nrPBLI(List<TrussNodeData> list_2, TrussMemberType trussMemberType_0, SteelProfile steelProfile_0, bool bool_0, ref int int_1, double double_0)
	{
		if (list_2 == null || list_2.Count < 2)
		{
			return;
		}
		if (bool_0)
		{
			int index = 0;
			for (int i = 1; i < list_2.Count - 1; i++)
			{
				if (!qUwl9s2AXEh(list_2[index], list_2[i], list_2[i + 1]))
				{
					Members.Add(cg3l9eCnAvi(ref int_1, list_2[index], list_2[i], trussMemberType_0, steelProfile_0, double_0));
					index = i;
				}
			}
			Members.Add(cg3l9eCnAvi(ref int_1, list_2[index], list_2[list_2.Count - 1], trussMemberType_0, steelProfile_0, double_0));
		}
		else
		{
			for (int j = 0; j < list_2.Count - 1; j++)
			{
				Members.Add(cg3l9eCnAvi(ref int_1, list_2[j], list_2[j + 1], trussMemberType_0, steelProfile_0, double_0));
			}
		}
	}

	private bool qUwl9s2AXEh(TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, TrussNodeData trussNodeData_2)
	{
		double num = trussNodeData_1.X - trussNodeData_0.X;
		double num2 = trussNodeData_1.Y - trussNodeData_0.Y;
		double num3 = trussNodeData_2.X - trussNodeData_0.X;
		double num4 = trussNodeData_2.Y - trussNodeData_0.Y;
		double value = num * num4 - num2 * num3;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (num5 >= 1E-06)
		{
			return Math.Abs(value) / num5 < 1.0;
		}
		return true;
	}

	private double uD5l9HajwWh(TrussTemplateType trussTemplateType_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = double_1 / 2.0;
		if (trussTemplateType_0 != TrussTemplateType.Scissors)
		{
			return 0.0;
		}
		double num2 = Math.Min(double_3 * 0.5, 1200.0);
		if (!(double_0 <= num))
		{
			return num2 * ((double_1 - double_0) / num);
		}
		return num2 * (double_0 / num);
	}

	private double uH0l9UwmFSF(TrussTemplateType trussTemplateType_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = double_1 / 2.0;
		switch (trussTemplateType_0)
		{
		default:
			if (double_0 > num)
			{
				return double_3 - (double_3 - double_4) * ((double_0 - num) / num);
			}
			return double_2 + (double_3 - double_2) * (double_0 / num);
		case TrussTemplateType.ParallelChords:
			if (!(double_3 <= 0.0))
			{
				return double_3;
			}
			if (!(double_2 <= 0.0))
			{
				return double_2;
			}
			return 1500.0;
		case TrussTemplateType.Trapezoidal:
		{
			double num3 = double_1 * 0.4;
			double num4 = (double_1 - num3) / 2.0;
			if (!(double_0 <= num4))
			{
				if (double_0 < double_1 - num4)
				{
					return double_3;
				}
				return double_3 - (double_3 - double_4) * ((double_0 - (double_1 - num4)) / num4);
			}
			return double_2 + (double_3 - double_2) * (double_0 / num4);
		}
		case TrussTemplateType.MonoPitchPratt:
			return double_2 + (double_4 - double_2) * (double_0 / double_1);
		case TrussTemplateType.BowstringParabol:
		{
			double num2 = double_0 / double_1;
			return double_2 + 4.0 * (double_3 - double_2) * num2 * (1.0 - num2);
		}
		}
	}

	private void PtQl9LoKyng(TrussTemplateType trussTemplateType_0, List<TrussNodeData> list_2, List<TrussNodeData> list_3, ref int int_1, TrussProfileSet trussProfileSet_0, double double_0, TrussWebPattern trussWebPattern_0, bool bool_0)
	{
		int num = list_2.Count - 1;
		if (num < 1)
		{
			return;
		}
		if (trussWebPattern_0 == TrussWebPattern.Auto)
		{
			trussWebPattern_0 = YC9l9ikPIEu(trussTemplateType_0);
		}
		if (bool_0)
		{
			for (int i = 0; i <= num; i++)
			{
				if (Math.Abs(list_3[i].Y - list_2[i].Y) > 10.0)
				{
					Members.Add(cg3l9eCnAvi(ref int_1, list_2[i], list_3[i], TrussMemberType.VerticalWeb, trussProfileSet_0.VerticalWebProfile, double_0));
				}
			}
		}
		if (trussWebPattern_0 == TrussWebPattern.VerticalsOnly)
		{
			return;
		}
		double num2 = (list_2[0].X + list_2[num].X) / 2.0;
		for (int j = 0; j < num; j++)
		{
			TrussNodeData trussNodeData = list_2[j];
			TrussNodeData trussNodeData2 = list_2[j + 1];
			TrussNodeData nk3k1JlZTymryBNLAAcA_ = list_3[j];
			TrussNodeData trussNodeData_2 = list_3[j + 1];
			bool flag = (trussNodeData.X + trussNodeData2.X) / 2.0 < num2;
			switch (trussWebPattern_0)
			{
			case TrussWebPattern.CrossBracing:
				a8Wl9CYJZSH(ref int_1, trussNodeData, trussNodeData_2, trussProfileSet_0, double_0);
				a8Wl9CYJZSH(ref int_1, trussNodeData2, nk3k1JlZTymryBNLAAcA_, trussProfileSet_0, double_0);
				break;
			case TrussWebPattern.Zigzag:
				if (j % 2 != 0)
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData2, nk3k1JlZTymryBNLAAcA_, trussProfileSet_0, double_0);
				}
				else
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData, trussNodeData_2, trussProfileSet_0, double_0);
				}
				break;
			case TrussWebPattern.TowardApex:
				if (!flag)
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData, trussNodeData_2, trussProfileSet_0, double_0);
				}
				else
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData2, nk3k1JlZTymryBNLAAcA_, trussProfileSet_0, double_0);
				}
				break;
			default:
				if (!flag)
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData2, nk3k1JlZTymryBNLAAcA_, trussProfileSet_0, double_0);
				}
				else
				{
					a8Wl9CYJZSH(ref int_1, trussNodeData, trussNodeData_2, trussProfileSet_0, double_0);
				}
				break;
			}
		}
	}

	private void a8Wl9CYJZSH(ref int int_1, TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, TrussProfileSet trussProfileSet_0, double double_0)
	{
		double num = trussNodeData_1.X - trussNodeData_0.X;
		double num2 = trussNodeData_1.Y - trussNodeData_0.Y;
		if (Math.Sqrt(num * num + num2 * num2) >= 10.0)
		{
			Members.Add(cg3l9eCnAvi(ref int_1, trussNodeData_0, trussNodeData_1, TrussMemberType.DiagonalWeb, trussProfileSet_0.DiagonalWebProfile, double_0));
		}
	}

	private TrussWebPattern YC9l9ikPIEu(TrussTemplateType trussTemplateType_0)
	{
		return trussTemplateType_0 switch
		{
			TrussTemplateType.TriangularHowe => TrussWebPattern.TowardApex, 
			TrussTemplateType.TriangularWarren => TrussWebPattern.Zigzag, 
			_ => TrussWebPattern.TowardSupport, 
		};
	}

	private TrussMemberData cg3l9eCnAvi(ref int int_1, TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, TrussMemberType trussMemberType_0, SteelProfile steelProfile_0, double double_0 = 0.0)
	{
		double num = trussNodeData_1.X - trussNodeData_0.X;
		double num2 = trussNodeData_1.Y - trussNodeData_0.Y;
		double lengthMm = Math.Sqrt(num * num + num2 * num2) + double_0;
		return new TrussMemberData(int_1++, trussNodeData_0.Id, trussNodeData_1.Id, trussMemberType_0, steelProfile_0)
		{
			LengthMm = lengthMm
		};
	}

	internal static bool O4yaNYQvmYHPnL3uq09V()
	{
		return VA8RJAQvx9tePFucw2Hb == null;
	}
}
