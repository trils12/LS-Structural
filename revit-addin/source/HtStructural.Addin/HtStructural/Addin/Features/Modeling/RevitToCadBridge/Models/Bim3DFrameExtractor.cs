using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public static class Bim3DFrameExtractor
{
	private struct OWOY9CJCyiRAogVFW4c8(double double_0, double double_1, double double_2)
	{
		public double X = double_0;

		public double Y = double_1;

		public double Z = double_2;

		internal static object cCyYrj25fTsAmqAYCex9;

		internal static bool DrhFAZ25ISbdglmKgduB()
		{
			return cCyYrj25fTsAmqAYCex9 == null;
		}
	}

	private struct jXtLgEJCS7jOMEVq94tH(int int_0, int int_1, int int_2) : IEquatable<jXtLgEJCS7jOMEVq94tH>
	{
		public readonly int X = int_0;

		public readonly int Y = int_1;

		public readonly int Z = int_2;

		internal static object cnMPVy25SSYvniqp1V88;

		public bool Equals(jXtLgEJCS7jOMEVq94tH other)
		{
			if (X != other.X || Y != other.Y)
			{
				return false;
			}
			return Z == other.Z;
		}

		public override bool Equals(object obj)
		{
			if (obj is jXtLgEJCS7jOMEVq94tH other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (X * 73856093) ^ (Y * 19349663) ^ (Z * 83492791);
		}

		internal static bool zSGspX25WM4ElBXUFJot()
		{
			return cnMPVy25SSYvniqp1V88 == null;
		}
	}

	private struct NnXsqCJCWDIUrfsMnDoV : IEquatable<NnXsqCJCWDIUrfsMnDoV>
	{
		public readonly int A;

		public readonly int B;

		private static object VtPKg8255vPqPRSNu19V;

		public NnXsqCJCWDIUrfsMnDoV(int int_0, int int_1)
		{
			if (int_0 > int_1)
			{
				A = int_1;
				B = int_0;
			}
			else
			{
				A = int_0;
				B = int_1;
			}
		}

		public bool Equals(NnXsqCJCWDIUrfsMnDoV other)
		{
			if (A != other.A)
			{
				return false;
			}
			return B == other.B;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is NnXsqCJCWDIUrfsMnDoV other))
			{
				return false;
			}
			return Equals(other);
		}

		public override int GetHashCode()
		{
			return (A * 397) ^ B;
		}

		internal static bool ikmkfi25uYGEg8OvM2C2()
		{
			return VtPKg8255vPqPRSNu19V == null;
		}
	}

	private struct d7SNU0JC8DudJllk9CCx(OWOY9CJCyiRAogVFW4c8 owoy9CJCyiRAogVFW4c8_2, OWOY9CJCyiRAogVFW4c8 owoy9CJCyiRAogVFW4c8_3, OWOY9CJCyiRAogVFW4c8 owoy9CJCyiRAogVFW4c8_4)
	{
		public OWOY9CJCyiRAogVFW4c8 eXLJC5Fr5ax = owoy9CJCyiRAogVFW4c8_2;

		public OWOY9CJCyiRAogVFW4c8 P1 = owoy9CJCyiRAogVFW4c8_3;

		public OWOY9CJCyiRAogVFW4c8 QdtJCurISU3 = owoy9CJCyiRAogVFW4c8_4;

		internal static object EQ7qnr257Vm9AiJNwq8f;

		internal static bool WJca4B25ObMuol2kayk4()
		{
			return EQ7qnr257Vm9AiJNwq8f == null;
		}
	}

	private sealed class fw4Qv1JC1l13TEZvBHIJ
	{
		public bool admJC7C5jgf;

		public List<d7SNU0JC8DudJllk9CCx> BNDJCOcLNtL = new List<d7SNU0JC8DudJllk9CCx>();

		private static object jGjpAK25gw7r9yJTUG86;

		internal static bool ViaIZO25a0rtyTxjmPCv()
		{
			return jGjpAK25gw7r9yJTUG86 == null;
		}
	}

	private sealed class RQphs9JCqfnCSKkrJFZU
	{
		public readonly List<OWOY9CJCyiRAogVFW4c8> apPJCKqW9LZ = new List<OWOY9CJCyiRAogVFW4c8>();

		public readonly List<object> QtKJCE5qB78 = new List<object>();

		private readonly Dictionary<jXtLgEJCS7jOMEVq94tH, List<int>> fQOJC4dNb14 = new Dictionary<jXtLgEJCS7jOMEVq94tH, List<int>>();

		public double lprJCoGNvpU = double.MaxValue;

		public double mLSJCkwwK51 = double.MaxValue;

		public double PUlJCAw0iru = double.MaxValue;

		public double lfbJCFiq6Lw = double.MinValue;

		public double N9aJCY0Vwqv = double.MinValue;

		public double LA8JCdXt5He = double.MinValue;

		private static object L8mpEB25Eb9j3UIJ2MK0;

		public int Wy7JCgsm8K1(OWOY9CJCyiRAogVFW4c8 owoy9CJCyiRAogVFW4c8_0)
		{
			int num = (int)Math.Floor(owoy9CJCyiRAogVFW4c8_0.X / 1.0);
			int num2 = (int)Math.Floor(owoy9CJCyiRAogVFW4c8_0.Y / 1.0);
			int num3 = (int)Math.Floor(owoy9CJCyiRAogVFW4c8_0.Z / 1.0);
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						jXtLgEJCS7jOMEVq94tH key = new jXtLgEJCS7jOMEVq94tH(num + i, num2 + j, num3 + k);
						if (!fQOJC4dNb14.TryGetValue(key, out var value))
						{
							continue;
						}
						for (int l = 0; l < value.Count; l++)
						{
							int num4 = value[l];
							OWOY9CJCyiRAogVFW4c8 oWOY9CJCyiRAogVFW4c = apPJCKqW9LZ[num4];
							double num5 = oWOY9CJCyiRAogVFW4c.X - owoy9CJCyiRAogVFW4c8_0.X;
							double num6 = oWOY9CJCyiRAogVFW4c.Y - owoy9CJCyiRAogVFW4c8_0.Y;
							double num7 = oWOY9CJCyiRAogVFW4c.Z - owoy9CJCyiRAogVFW4c8_0.Z;
							if (num5 * num5 + num6 * num6 + num7 * num7 <= 1.0)
							{
								return num4 + 1;
							}
						}
					}
				}
			}
			int count = apPJCKqW9LZ.Count;
			apPJCKqW9LZ.Add(owoy9CJCyiRAogVFW4c8_0);
			if (owoy9CJCyiRAogVFW4c8_0.X < lprJCoGNvpU)
			{
				lprJCoGNvpU = owoy9CJCyiRAogVFW4c8_0.X;
			}
			if (!(owoy9CJCyiRAogVFW4c8_0.Y >= mLSJCkwwK51))
			{
				mLSJCkwwK51 = owoy9CJCyiRAogVFW4c8_0.Y;
			}
			if (!(owoy9CJCyiRAogVFW4c8_0.Z >= PUlJCAw0iru))
			{
				PUlJCAw0iru = owoy9CJCyiRAogVFW4c8_0.Z;
			}
			if (!(owoy9CJCyiRAogVFW4c8_0.X <= lfbJCFiq6Lw))
			{
				lfbJCFiq6Lw = owoy9CJCyiRAogVFW4c8_0.X;
			}
			if (!(owoy9CJCyiRAogVFW4c8_0.Y <= N9aJCY0Vwqv))
			{
				N9aJCY0Vwqv = owoy9CJCyiRAogVFW4c8_0.Y;
			}
			if (!(owoy9CJCyiRAogVFW4c8_0.Z <= LA8JCdXt5He))
			{
				LA8JCdXt5He = owoy9CJCyiRAogVFW4c8_0.Z;
			}
			jXtLgEJCS7jOMEVq94tH key2 = new jXtLgEJCS7jOMEVq94tH(num, num2, num3);
			if (!fQOJC4dNb14.TryGetValue(key2, out var value2))
			{
				value2 = new List<int>(4);
				fQOJC4dNb14[key2] = value2;
			}
			value2.Add(count);
			return count + 1;
		}

		public List<object> sGvJCaeIUB8()
		{
			List<object> list = new List<object>(apPJCKqW9LZ.Count);
			for (int i = 0; i < apPJCKqW9LZ.Count; i++)
			{
				OWOY9CJCyiRAogVFW4c8 oWOY9CJCyiRAogVFW4c = apPJCKqW9LZ[i];
				list.Add(new List<object>(3)
				{
					Math.Round(oWOY9CJCyiRAogVFW4c.X, 1),
					Math.Round(oWOY9CJCyiRAogVFW4c.Y, 1),
					Math.Round(oWOY9CJCyiRAogVFW4c.Z, 1)
				});
			}
			return list;
		}

		internal static bool FMxS5S2545jS4K8tYWYU()
		{
			return L8mpEB25Eb9j3UIJ2MK0 == null;
		}
	}

	internal static object aEI4IWQjAhdLwsvCND1W;

	public static Dictionary<string, object> N7Ze6d0RI9N(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, ISet<long> iset_0, IDictionary<long, MemberDetailRef> idictionary_0, List<string> list_0)
	{
		List<object> list = new List<object>();
		if (bridgeDocumentContext_0 == null || bridgeDocumentContext_0.Doc == null)
		{
			return new Dictionary<string, object>
			{
				["grids"] = new Dictionary<string, object>
				{
					["x"] = new List<object>(),
					["y"] = new List<object>()
				},
				["levels"] = new List<object>(),
				["includeGridsAndTags"] = true,
				["elementCount"] = 0.0,
				["elements"] = list
			};
		}
		if (bridgeExportOptions_0 == null)
		{
			bridgeExportOptions_0 = new BridgeExportOptions();
		}
		if (list_0 == null)
		{
			list_0 = new List<string>();
		}
		if (bridgeExportOptions_0.Scope != BridgeScopeMode.Selection || iset_0 == null || iset_0.Count != 0)
		{
			Document doc = bridgeDocumentContext_0.Doc;
			HashSet<long> hashSet = null;
			if (iset_0 != null)
			{
				hashSet = new HashSet<long>(iset_0);
				foreach (long item in iset_0)
				{
					if (!(doc.GetElement(ElementIdCompat.pgWnAK5KghJ(item)) is FamilyInstance familyInstance))
					{
						continue;
					}
					ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
					if (subComponentIds == null)
					{
						continue;
					}
					foreach (ElementId item2 in subComponentIds)
					{
						if (item2 != null && item2 != ElementId.InvalidElementId)
						{
							hashSet.Add(item2.HRlnAakAwKx());
						}
					}
				}
			}
			HashSet<long> hashSet2 = null;
			List<double> list2 = null;
			if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && bridgeExportOptions_0.SelectedLevelIds != null && bridgeExportOptions_0.SelectedLevelIds.Count > 0)
			{
				hashSet2 = new HashSet<long>(bridgeExportOptions_0.SelectedLevelIds);
				list2 = new List<double>();
				for (int i = 0; i < bridgeDocumentContext_0.SortedLevels.Count; i++)
				{
					Level level = bridgeDocumentContext_0.SortedLevels[i];
					if (level != null && hashSet2.Contains(level.Id.HRlnAakAwKx()))
					{
						list2.Add(bridgeDocumentContext_0.Bh7eGwltOY6(level.Elevation));
					}
				}
			}
			Dictionary<long, long> dictionary = new Dictionary<long, long>();
			IList<Element> list3 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
			for (int j = 0; j < list3.Count; j++)
			{
				if (!(list3[j] is FamilyInstance { IsValidObject: not false } familyInstance2))
				{
					continue;
				}
				long value = familyInstance2.Id.HRlnAakAwKx();
				ICollection<ElementId> subComponentIds2 = familyInstance2.GetSubComponentIds();
				if (subComponentIds2 == null || subComponentIds2.Count <= 0)
				{
					continue;
				}
				foreach (ElementId item3 in subComponentIds2)
				{
					if (item3 != null && item3 != ElementId.InvalidElementId)
					{
						dictionary[item3.HRlnAakAwKx()] = value;
					}
				}
			}
			HashSet<long> hashSet_ = new HashSet<long>();
			using (Options options_ = new Options
			{
				ComputeReferences = false,
				IncludeNonVisibleObjects = false,
				DetailLevel = ViewDetailLevel.Medium
			})
			{
				IList<Element> ilist_ = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
				WSCe6tsFGbP(bridgeDocumentContext_0, ilist_, "COLUMN", options_, hashSet, hashSet2, list2, dictionary, idictionary_0, hashSet_, list, list_0);
				IList<Element> ilist_2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
				WSCe6tsFGbP(bridgeDocumentContext_0, ilist_2, "BEAM", options_, hashSet, hashSet2, list2, dictionary, idictionary_0, hashSet_, list, list_0);
				IList<Element> ilist_3 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor)).ToElements();
				WSCe6tsFGbP(bridgeDocumentContext_0, ilist_3, "SLAB", options_, hashSet, hashSet2, list2, dictionary, idictionary_0, hashSet_, list, list_0);
				IList<Element> ilist_4 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).ToElements();
				WSCe6tsFGbP(bridgeDocumentContext_0, ilist_4, "WALL", options_, hashSet, hashSet2, list2, dictionary, idictionary_0, hashSet_, list, list_0);
				List<Element> list4 = new List<Element>(list3.Count + dictionary.Count);
				list4.AddRange(list3);
				foreach (KeyValuePair<long, long> item4 in dictionary)
				{
					Element element = doc.GetElement(ElementIdCompat.pgWnAK5KghJ(item4.Key));
					if (element != null)
					{
						list4.Add(element);
					}
				}
				WSCe6tsFGbP(bridgeDocumentContext_0, list4, "FOUNDATION", options_, hashSet, hashSet2, list2, dictionary, idictionary_0, hashSet_, list, list_0);
			}
			return l4Ne6pRkF8N(bridgeDocumentContext_0, bridgeExportOptions_0, list);
		}
		return l4Ne6pRkF8N(bridgeDocumentContext_0, bridgeExportOptions_0, list);
	}

	private static Dictionary<string, object> l4Ne6pRkF8N(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, List<object> list_0)
	{
		return new Dictionary<string, object>
		{
			["grids"] = bridgeDocumentContext_0.u4YeG2jm050(),
			["levels"] = bridgeDocumentContext_0.zhCeGfqoBAx(),
			["includeGridsAndTags"] = bridgeExportOptions_0.IncludeBim3DGridsAndTags,
			["elementCount"] = (double)list_0.Count,
			["elements"] = list_0
		};
	}

	private static void WSCe6tsFGbP(BridgeDocumentContext bridgeDocumentContext_0, IList<Element> ilist_0, string string_0, Options options_0, HashSet<long> hashSet_0, HashSet<long> hashSet_1, List<double> list_0, Dictionary<long, long> dictionary_0, IDictionary<long, MemberDetailRef> idictionary_0, HashSet<long> hashSet_2, List<object> list_1, List<string> list_2)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Element element = ilist_0[i];
			if (element == null || !element.IsValidObject || element.ViewSpecific)
			{
				continue;
			}
			long num = element.Id.HRlnAakAwKx();
			if (hashSet_2.Contains(num) || (hashSet_0 != null && !hashSet_0.Contains(num)))
			{
				continue;
			}
			if (string_0 == "WALL")
			{
				if (!(element is Wall wall) || (wall.WallType != null && wall.WallType.Kind == WallKind.Curtain))
				{
					continue;
				}
				bool flag;
				if (!(flag = wall.StructuralUsage != StructuralWallUsage.NonBearing))
				{
					Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
					flag = parameter != null && parameter.AsInteger() == 1;
				}
				if (!flag)
				{
					continue;
				}
			}
			BoundingBoxXYZ boundingBoxXYZ_ = element.get_BoundingBox((View)null);
			if (!lxWe6zRXbnE(bridgeDocumentContext_0, element, boundingBoxXYZ_, num, hashSet_1, list_0, dictionary_0, hashSet_2))
			{
				continue;
			}
			try
			{
				List<fw4Qv1JC1l13TEZvBHIJ> list = iurerHxvEQa(bridgeDocumentContext_0, element, options_0);
				if (list.Count == 0)
				{
					continue;
				}
				hashSet_2.Add(num);
				string text = string_0;
				if (string_0 == "FOUNDATION" && yhiernmJiVV(element, boundingBoxXYZ_, num, dictionary_0))
				{
					text = "PILE";
				}
				MemberDetailRef memberDetailRef2 = RTMerVuEJod(num, idictionary_0, dictionary_0);
				string value = ((memberDetailRef2 != null && !string.IsNullOrWhiteSpace(memberDetailRef2.DetailKind)) ? memberDetailRef2.DetailKind : "NONE");
				string value2 = ((memberDetailRef2 != null && !string.IsNullOrWhiteSpace(memberDetailRef2.MemberId)) ? memberDetailRef2.MemberId : string.Empty);
				string text2 = Bx4erjD5t9r(element);
				string text3;
				if (memberDetailRef2 != null && !string.IsNullOrWhiteSpace(memberDetailRef2.Mark))
				{
					text3 = memberDetailRef2.Mark;
				}
				else
				{
					text3 = (string.IsNullOrWhiteSpace(text2) ? bPHerNdjvwP(element, text) : text2);
				}
				Level level = bridgeDocumentContext_0.TsSeGrC5QYt(element);
				string value3 = ((level == null) ? string.Empty : (level.Name ?? string.Empty));
				scmer95pxPL(element, out var double_, out var double_2);
				string text4 = UPwermhbfQ8(element, text, text3, text2);
				List<RQphs9JCqfnCSKkrJFZU> list2 = LxTeriU34fW(list);
				if (list2.Count == 0)
				{
					continue;
				}
				XeOerxD8cuK(bridgeDocumentContext_0, element, list2[0], out var double_3, out var double_4, out var double_5);
				for (int j = 0; j < list2.Count; j++)
				{
					RQphs9JCqfnCSKkrJFZU rQphs9JCqfnCSKkrJFZU = list2[j];
					if (rQphs9JCqfnCSKkrJFZU.apPJCKqW9LZ.Count >= 3 && rQphs9JCqfnCSKkrJFZU.QtKJCE5qB78.Count != 0)
					{
						list_1.Add(new Dictionary<string, object>
						{
							["revitId"] = num,
							["category"] = text,
							["detailKind"] = value,
							["memberId"] = value2,
							["mark"] = text3,
							["level"] = value3,
							["label"] = ((j != 0) ? string.Empty : text4),
							["labelPos"] = new List<object>(3)
							{
								Math.Round(double_3, 1),
								Math.Round(double_4, 1),
								Math.Round(double_5, 1)
							},
							["dirXY"] = new List<object>(2)
							{
								Math.Round(double_, 4),
								Math.Round(double_2, 4)
							},
							["vertices"] = rQphs9JCqfnCSKkrJFZU.sGvJCaeIUB8(),
							["faces"] = rQphs9JCqfnCSKkrJFZU.QtKJCE5qB78
						});
					}
				}
			}
			catch (Exception ex)
			{
				list_2.Add("Bo qua khoi 3D ID " + num.ToString(CultureInfo.InvariantCulture) + ": " + ex.Message);
			}
		}
	}

	private static bool lxWe6zRXbnE(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, BoundingBoxXYZ boundingBoxXYZ_0, long long_0, HashSet<long> hashSet_0, List<double> list_0, Dictionary<long, long> dictionary_0, HashSet<long> hashSet_1)
	{
		if (hashSet_0 == null || hashSet_0.Count == 0)
		{
			return true;
		}
		if (!dictionary_0.TryGetValue(long_0, out var value) || !hashSet_1.Contains(value))
		{
			Level level = bridgeDocumentContext_0.TsSeGrC5QYt(element_0);
			if (level == null || !hashSet_0.Contains(level.Id.HRlnAakAwKx()))
			{
				if (boundingBoxXYZ_0 != null && list_0 != null && list_0.Count > 0)
				{
					double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ_0.Min.Z);
					double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ_0.Max.Z);
					for (int i = 0; i < list_0.Count; i++)
					{
						double num3 = list_0[i];
						if (!(num2 <= num3 - 400.0) && num < num3 + 600.0)
						{
							return true;
						}
					}
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private static MemberDetailRef RTMerVuEJod(long long_0, IDictionary<long, MemberDetailRef> idictionary_0, Dictionary<long, long> dictionary_0)
	{
		if (idictionary_0 != null)
		{
			if (!idictionary_0.TryGetValue(long_0, out var value) || value == null)
			{
				if (!dictionary_0.TryGetValue(long_0, out var value2) || !idictionary_0.TryGetValue(value2, out var value3))
				{
					return null;
				}
				return value3;
			}
			return value;
		}
		return null;
	}

	private static bool yhiernmJiVV(Element element_0, BoundingBoxXYZ boundingBoxXYZ_0, long long_0, Dictionary<long, long> dictionary_0)
	{
		if (!dictionary_0.ContainsKey(long_0))
		{
			if (!(element_0 is WallFoundation))
			{
				string empty = string.Empty;
				empty = ((element_0 is FamilyInstance { Symbol: not null } familyInstance) ? ((familyInstance.Symbol.FamilyName ?? string.Empty) + " " + (familyInstance.Symbol.Name ?? string.Empty)) : (element_0.Name ?? string.Empty));
				if ((!s1qersiB5Hg(empty, "COC") && !s1qersiB5Hg(empty, "CỌC") && !s1qersiB5Hg(empty, "PILE") && !s1qersiB5Hg(empty, "BORED") && !s1qersiB5Hg(empty, "PHC")) || s1qersiB5Hg(empty, "DAI") || s1qersiB5Hg(empty, "ĐÀI") || s1qersiB5Hg(empty, "CAP"))
				{
					if (boundingBoxXYZ_0 != null)
					{
						double val = Math.Max(0.001, boundingBoxXYZ_0.Max.X - boundingBoxXYZ_0.Min.X);
						double val2 = Math.Max(0.001, boundingBoxXYZ_0.Max.Y - boundingBoxXYZ_0.Min.Y);
						double num = boundingBoxXYZ_0.Max.Z - boundingBoxXYZ_0.Min.Z;
						double num2 = Math.Max(val, val2);
						if (num / num2 >= 2.5 && BridgeDocumentContext.QGVeGvTfyTK(num2) <= 2200.0)
						{
							return true;
						}
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool s1qersiB5Hg(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return string_0.IndexOf(string_1, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private static List<fw4Qv1JC1l13TEZvBHIJ> iurerHxvEQa(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, Options options_0)
	{
		List<fw4Qv1JC1l13TEZvBHIJ> list = new List<fw4Qv1JC1l13TEZvBHIJ>();
		bool bool_ = element_0 is FamilyInstance familyInstance && familyInstance.GetSubComponentIds() != null && familyInstance.GetSubComponentIds().Count > 0;
		using GeometryElement geometryElement = element_0.get_Geometry(options_0);
		if (!(geometryElement == null))
		{
			LGBerUCe888(bridgeDocumentContext_0, geometryElement, list, bool_, bool_1: false);
			return list;
		}
		return list;
	}

	private static void LGBerUCe888(BridgeDocumentContext bridgeDocumentContext_0, GeometryElement geometryElement_0, List<fw4Qv1JC1l13TEZvBHIJ> list_0, bool bool_0, bool bool_1)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			try
			{
				if (!(item is Solid object_))
				{
					if (!(item is GeometryInstance geometryInstance) || bool_0)
					{
						continue;
					}
					using (GeometryElement geometryElement = geometryInstance.GetInstanceGeometry())
					{
						if (geometryElement != null)
						{
							LGBerUCe888(bridgeDocumentContext_0, geometryElement, list_0, bool_0: false, bool_1: true);
						}
					}
					continue;
				}
				weherLOc4pg(bridgeDocumentContext_0, object_, list_0);
			}
			finally
			{
				if (bool_1)
				{
					((IDisposable)item)?.Dispose();
				}
			}
		}
	}

	private static void weherLOc4pg(BridgeDocumentContext bridgeDocumentContext_0, object object_1, List<fw4Qv1JC1l13TEZvBHIJ> list_0)
	{
		if ((GeometryObject)object_1 == null || ((Solid)object_1).Faces == null || ((Solid)object_1).Faces.Size == 0 || !(((Solid)object_1).Volume > 1E-06))
		{
			return;
		}
		foreach (Face face in ((Solid)object_1).Faces)
		{
			if (face == null)
			{
				continue;
			}
			Mesh mesh = null;
			try
			{
				mesh = face.Triangulate();
			}
			catch
			{
			}
			if (mesh == null)
			{
				continue;
			}
			int numTriangles = mesh.NumTriangles;
			if (numTriangles <= 0)
			{
				continue;
			}
			fw4Qv1JC1l13TEZvBHIJ fw4Qv1JC1l13TEZvBHIJ2 = new fw4Qv1JC1l13TEZvBHIJ
			{
				admJC7C5jgf = (face is PlanarFace),
				BNDJCOcLNtL = new List<d7SNU0JC8DudJllk9CCx>(numTriangles)
			};
			for (int i = 0; i < numTriangles; i++)
			{
				MeshTriangle meshTriangle = mesh.get_Triangle(i);
				XYZ xYZ = meshTriangle.get_Vertex(0);
				XYZ xYZ2 = meshTriangle.get_Vertex(1);
				XYZ xYZ3 = meshTriangle.get_Vertex(2);
				if (xYZ != null && xYZ2 != null && xYZ3 != null)
				{
					fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL.Add(new d7SNU0JC8DudJllk9CCx(new OWOY9CJCyiRAogVFW4c8(bridgeDocumentContext_0.nP1eGGjFaLX(xYZ.X), bridgeDocumentContext_0.SdGeGh20NOl(xYZ.Y), bridgeDocumentContext_0.Bh7eGwltOY6(xYZ.Z)), new OWOY9CJCyiRAogVFW4c8(bridgeDocumentContext_0.nP1eGGjFaLX(xYZ2.X), bridgeDocumentContext_0.SdGeGh20NOl(xYZ2.Y), bridgeDocumentContext_0.Bh7eGwltOY6(E5WerCUwaT8(xYZ2.Z))), new OWOY9CJCyiRAogVFW4c8(bridgeDocumentContext_0.nP1eGGjFaLX(xYZ3.X), bridgeDocumentContext_0.SdGeGh20NOl(xYZ3.Y), bridgeDocumentContext_0.Bh7eGwltOY6(xYZ3.Z))));
				}
			}
			if (fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL.Count > 0)
			{
				list_0.Add(fw4Qv1JC1l13TEZvBHIJ2);
			}
		}
	}

	private static double E5WerCUwaT8(double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return 0.0;
		}
		return double_0;
	}

	private static List<RQphs9JCqfnCSKkrJFZU> LxTeriU34fW(List<fw4Qv1JC1l13TEZvBHIJ> list_0)
	{
		List<RQphs9JCqfnCSKkrJFZU> list = new List<RQphs9JCqfnCSKkrJFZU>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		RQphs9JCqfnCSKkrJFZU rQphs9JCqfnCSKkrJFZU = new RQphs9JCqfnCSKkrJFZU();
		list.Add(rQphs9JCqfnCSKkrJFZU);
		List<int[]> list2 = new List<int[]>(64);
		Dictionary<NnXsqCJCWDIUrfsMnDoV, int> dictionary = new Dictionary<NnXsqCJCWDIUrfsMnDoV, int>();
		for (int i = 0; i < list_0.Count; i++)
		{
			fw4Qv1JC1l13TEZvBHIJ fw4Qv1JC1l13TEZvBHIJ2 = list_0[i];
			if (fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL.Count == 0)
			{
				continue;
			}
			int num = fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL.Count * 3;
			if (rQphs9JCqfnCSKkrJFZU.apPJCKqW9LZ.Count > 0 && rQphs9JCqfnCSKkrJFZU.apPJCKqW9LZ.Count + num > 30000)
			{
				rQphs9JCqfnCSKkrJFZU = new RQphs9JCqfnCSKkrJFZU();
				list.Add(rQphs9JCqfnCSKkrJFZU);
			}
			list2.Clear();
			dictionary.Clear();
			for (int j = 0; j < fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL.Count; j++)
			{
				d7SNU0JC8DudJllk9CCx d7SNU0JC8DudJllk9CCx2 = fw4Qv1JC1l13TEZvBHIJ2.BNDJCOcLNtL[j];
				if (rQphs9JCqfnCSKkrJFZU.apPJCKqW9LZ.Count + 3 > 30000)
				{
					U5serlEc5BY(rQphs9JCqfnCSKkrJFZU, list2, fw4Qv1JC1l13TEZvBHIJ2.admJC7C5jgf, dictionary);
					list2.Clear();
					dictionary.Clear();
					rQphs9JCqfnCSKkrJFZU = new RQphs9JCqfnCSKkrJFZU();
					list.Add(rQphs9JCqfnCSKkrJFZU);
				}
				int num2 = rQphs9JCqfnCSKkrJFZU.Wy7JCgsm8K1(d7SNU0JC8DudJllk9CCx2.eXLJC5Fr5ax);
				int num3 = rQphs9JCqfnCSKkrJFZU.Wy7JCgsm8K1(d7SNU0JC8DudJllk9CCx2.P1);
				int num4 = rQphs9JCqfnCSKkrJFZU.Wy7JCgsm8K1(d7SNU0JC8DudJllk9CCx2.QdtJCurISU3);
				if (num2 != num3 && num3 != num4 && num4 != num2)
				{
					list2.Add(new int[3] { num2, num3, num4 });
					if (fw4Qv1JC1l13TEZvBHIJ2.admJC7C5jgf)
					{
						vqmerefytiN(dictionary, new NnXsqCJCWDIUrfsMnDoV(num2, num3));
						vqmerefytiN(dictionary, new NnXsqCJCWDIUrfsMnDoV(num3, num4));
						vqmerefytiN(dictionary, new NnXsqCJCWDIUrfsMnDoV(num4, num2));
					}
				}
			}
			U5serlEc5BY(rQphs9JCqfnCSKkrJFZU, list2, fw4Qv1JC1l13TEZvBHIJ2.admJC7C5jgf, dictionary);
		}
		return list;
	}

	private static void vqmerefytiN(Dictionary<NnXsqCJCWDIUrfsMnDoV, int> dictionary_0, NnXsqCJCWDIUrfsMnDoV nnXsqCJCWDIUrfsMnDoV_0)
	{
		if (!dictionary_0.TryGetValue(nnXsqCJCWDIUrfsMnDoV_0, out var value))
		{
			dictionary_0[nnXsqCJCWDIUrfsMnDoV_0] = 1;
		}
		else
		{
			dictionary_0[nnXsqCJCWDIUrfsMnDoV_0] = value + 1;
		}
	}

	private static void U5serlEc5BY(object object_1, List<int[]> list_0, bool bool_0, Dictionary<NnXsqCJCWDIUrfsMnDoV, int> dictionary_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			int[] array = list_0[i];
			int num = array[0];
			int num2 = array[1];
			int num3 = array[2];
			int num4 = ((bool_0 && RTOerMHrbKt(dictionary_0, num, num2)) ? (-num) : num);
			int num5 = ((bool_0 && RTOerMHrbKt(dictionary_0, num2, num3)) ? (-num2) : num2);
			int num6 = ((bool_0 && RTOerMHrbKt(dictionary_0, num3, num)) ? (-num3) : num3);
			((RQphs9JCqfnCSKkrJFZU)object_1).QtKJCE5qB78.Add(new List<object>(3) { num4, num5, num6 });
		}
	}

	private static bool RTOerMHrbKt(Dictionary<NnXsqCJCWDIUrfsMnDoV, int> dictionary_0, int int_0, int int_1)
	{
		if (!dictionary_0.TryGetValue(new NnXsqCJCWDIUrfsMnDoV(int_0, int_1), out var value))
		{
			return false;
		}
		return value > 1;
	}

	private static void scmer95pxPL(Element element_0, out double double_0, out double double_1)
	{
		double_0 = 1.0;
		double_1 = 0.0;
		if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
		{
			if (element_0 is FamilyInstance familyInstance)
			{
				Transform transform = familyInstance.GetTransform();
				double x = transform.BasisX.X;
				double y = transform.BasisX.Y;
				double num = Math.Sqrt(x * x + y * y);
				if (!(num <= 1E-06))
				{
					double_0 = x / num;
					double_1 = y / num;
				}
			}
		}
		else
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			double num2 = endPoint2.X - endPoint.X;
			double num3 = endPoint2.Y - endPoint.Y;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 > 1E-06)
			{
				double_0 = num2 / num4;
				double_1 = num3 / num4;
			}
		}
		if (!(double_0 >= -1E-06) || (Math.Abs(double_0) <= 1E-06 && double_1 < 0.0))
		{
			double_0 = 0.0 - double_0;
			double_1 = 0.0 - double_1;
		}
	}

	private static void XeOerxD8cuK(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, object object_1, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.5 * (((RQphs9JCqfnCSKkrJFZU)object_1).lprJCoGNvpU + ((RQphs9JCqfnCSKkrJFZU)object_1).lfbJCFiq6Lw);
		double_1 = 0.5 * (((RQphs9JCqfnCSKkrJFZU)object_1).mLSJCkwwK51 + ((RQphs9JCqfnCSKkrJFZU)object_1).N9aJCY0Vwqv);
		double_2 = ((RQphs9JCqfnCSKkrJFZU)object_1).LA8JCdXt5He;
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ xYZ = locationCurve.Curve.Evaluate(0.5, normalized: true);
			if (xYZ != null)
			{
				double_0 = bridgeDocumentContext_0.nP1eGGjFaLX(xYZ.X);
				double_1 = bridgeDocumentContext_0.SdGeGh20NOl(xYZ.Y);
			}
		}
	}

	private static string UPwermhbfQ8(Element element_0, string string_0, string string_1, string string_2)
	{
		switch (string_0)
		{
		case "PILE":
			return string.Empty;
		default:
			return string_1 ?? string.Empty;
		case "BEAM":
		{
			double num = Hsserce1Cw2(element_0, new string[5] { "b", "B", "Width", "Rộng", "Rong" });
			double num2 = Hsserce1Cw2(element_0, new string[4] { "h", "H", "Depth", "Cao" });
			if (num >= 80.0 && num2 >= 100.0 && string_1.IndexOf('(') < 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} ({1:0}x{2:0})", string_1, Math.Round(num), Math.Round(num2));
			}
			goto default;
		}
		case "SLAB":
			if (!string.IsNullOrWhiteSpace(string_2))
			{
				return string_2;
			}
			return string.Empty;
		}
	}

	private static string Bx4erjD5t9r(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Trim();
			}
		}
		return string.Empty;
	}

	private static string bPHerNdjvwP(Element element_0, string string_0)
	{
		ElementId typeId = element_0.GetTypeId();
		if (typeId != null && typeId != ElementId.InvalidElementId)
		{
			Element element = element_0.Document.GetElement(typeId);
			if (element != null)
			{
				Parameter parameter = element.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID);
				if (parameter != null)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text.Trim();
					}
				}
				if (!string.IsNullOrWhiteSpace(element.Name))
				{
					return element.Name.Trim();
				}
			}
		}
		return string_0 switch
		{
			"WALL" => "V", 
			"SLAB" => "S", 
			"PILE" => "P", 
			"BEAM" => "D", 
			"COLUMN" => "C", 
			_ => "M", 
		};
	}

	private static double Hsserce1Cw2(Element element_0, object object_1)
	{
		for (int i = 0; i < 2; i++)
		{
			Element element;
			if (i != 0)
			{
				element = ((!(element_0.GetTypeId() != null) || !(element_0.GetTypeId() != ElementId.InvalidElementId)) ? null : element_0.Document.GetElement(element_0.GetTypeId()));
			}
			else
			{
				element = element_0;
			}
			if (element == null)
			{
				continue;
			}
			for (int j = 0; j < ((Array)object_1).Length; j++)
			{
				Parameter parameter = element.LookupParameter((string)((object[])object_1)[j]);
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					double num = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
					if (num > 10.0)
					{
						return num;
					}
				}
			}
		}
		return 0.0;
	}

	internal static bool N6WVrYQjFIoC2s6AquJN()
	{
		return aEI4IWQjAhdLwsvCND1W == null;
	}
}
