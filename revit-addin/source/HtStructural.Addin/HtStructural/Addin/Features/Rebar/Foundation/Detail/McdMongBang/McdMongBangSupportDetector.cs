using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.UI.Controls;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class McdMongBangSupportDetector
{
	public class lqhMYQRSpPGCk2uqa7kB
	{
		public Reference F7oRStVDKJN;

		public double U;

		public double V;

		private static object R7sJDG2PK2O5yO3CatoQ;

		internal static bool uDGFcK2PEFu1jd2NiPGP()
		{
			return R7sJDG2PK2O5yO3CatoQ == null;
		}
	}

	public class gW2Y6tRSzdrqYAPg1LWT
	{
		[CompilerGenerated]
		private double Fm6RWVfHA0d;

		[CompilerGenerated]
		private double nKHRWnTouo0;

		[CompilerGenerated]
		private XYZ x5GRWsyHiPA;

		private static object mius262PoSBYdNmkN36P;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return Fm6RWVfHA0d;
			}
			[CompilerGenerated]
			set
			{
				Fm6RWVfHA0d = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return nKHRWnTouo0;
			}
			[CompilerGenerated]
			set
			{
				nKHRWnTouo0 = value;
			}
		}

		public XYZ WorldPoint
		{
			[CompilerGenerated]
			get
			{
				return x5GRWsyHiPA;
			}
			[CompilerGenerated]
			set
			{
				x5GRWsyHiPA = value;
			}
		}

		internal static bool UQo0By2PkydO0NlVITP0()
		{
			return mius262PoSBYdNmkN36P == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public Action<string> WgtRWCJqKnt;

		public double Q7SRWiNLIKE;

		public double i52RWeKWCZW;

		private static _003C_003Ec__DisplayClass0_0 BY53bk2PpYOV4uBxOym8;

		internal void k7nRWHxELhE(string msg)
		{
			WgtRWCJqKnt?.Invoke(msg);
		}

		internal bool TjtRWUiLtnA(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - Q7SRWiNLIKE) < 2.0;
		}

		internal bool SfKRWLyGURu(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - i52RWeKWCZW) < 2.0;
		}

		internal static bool iM3ZB92PtwEdV8IP17Ey()
		{
			return BY53bk2PpYOV4uBxOym8 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public Action<string> RaSRWxAEW5H;

		internal static _003C_003Ec__DisplayClass17_0 VKvbuC2RHigXJUvM3Sa2;

		internal void QjPRW9BRO42(string msg)
		{
			RaSRWxAEW5H?.Invoke(msg);
		}

		internal static bool S01PHr2RUDLiTkWQ5GDn()
		{
			return VKvbuC2RHigXJUvM3Sa2 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Action<string> TN9RWTXtKuT;

		public double xc5RW3n9cWh;

		public double a6cRWZEb7xu;

		internal static _003C_003Ec__DisplayClass1_0 IQk45Y2RlGyUJ7VHRRVd;

		internal void U5CRWjrrITF(string msg)
		{
			TN9RWTXtKuT?.Invoke(msg);
		}

		internal bool rRVRWNFIReV(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - xc5RW3n9cWh) < 2.0;
		}

		internal bool kVhRWc563HG(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - a6cRWZEb7xu) < 2.0;
		}

		internal static bool v63iCm2RMsZRSExGRKhP()
		{
			return IQk45Y2RlGyUJ7VHRRVd == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public Action<string> H32RWbkrv6E;

		public HashSet<ElementId> pOqRWv3T6Qd;

		internal static _003C_003Ec__DisplayClass24_0 FHMAIh2RNSWQQvDwTwpD;

		internal void rjGRWJpXKPn(string msg)
		{
			H32RWbkrv6E?.Invoke(msg);
		}

		internal bool R88RWDIXcml(Element e)
		{
			return !pOqRWv3T6Qd.Contains(e.Id);
		}

		internal static bool WgUa452Rcqy8UXiNW69l()
		{
			return FHMAIh2RNSWQQvDwTwpD == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public Action<string> bvMRWwXZtFg;

		public double FJ1RWQmbkET;

		public double BvdRW65QnaV;

		private static _003C_003Ec__DisplayClass2_0 fO4eNV2R3HKyGP7Kh1ox;

		internal void vBGRWBfLj7f(string msg)
		{
			bvMRWwXZtFg?.Invoke(msg);
		}

		internal bool oIrRWG4r40x(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - FJ1RWQmbkET) < 2.0;
		}

		internal bool qkRRWhvs3NZ(DimensionAnchorPoint a)
		{
			return Math.Abs(a.U - BvdRW65QnaV) < 2.0;
		}

		internal static bool M6wpID2RZhpoxSL027oH()
		{
			return fO4eNV2R3HKyGP7Kh1ox == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public Action<string> Ic7RWIEAKwB;

		private static _003C_003Ec__DisplayClass4_0 bCKyuC2RGvbjOdABRrMV;

		internal void AbORWf7Jwcy(string msg)
		{
			Ic7RWIEAKwB?.Invoke(msg);
		}

		internal static bool EUZXaj2RhDLwV6PixkLx()
		{
			return bCKyuC2RGvbjOdABRrMV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action<string> lh7RW8R2akK;

		internal static _003C_003Ec__DisplayClass9_0 WcLPax2RXwrncw96GlX7;

		internal void Sl3RWWpsZg8(string msg)
		{
			lh7RW8R2akK?.Invoke(msg);
		}

		internal static bool sOvMgV2R0MY6Xpr4k3aw()
		{
			return WcLPax2RXwrncw96GlX7 == null;
		}
	}

	private static object l33hhPQH9JOekMMtEFa8;

	public static List<DimensionAnchorPoint> X5biSj8tN1C(Document document_0, View view_0, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals37 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals37.WgtRWCJqKnt = action_0;
		List<DimensionAnchorPoint> list = new List<DimensionAnchorPoint>();
		CS_0024_003C_003E8__locals37.k7nRWHxELhE("!!! VERIFICATION: NEW DLL LOADED (Precise Bounds Logic) !!!");
		BoundingBoxXYZ boundingBoxXYZ = QBWiSPhMCTt(list_0, view_0);
		CS_0024_003C_003E8__locals37.Q7SRWiNLIKE = double.MaxValue;
		CS_0024_003C_003E8__locals37.i52RWeKWCZW = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			if (list_0 == null || !list_0.Any())
			{
				return list;
			}
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= CS_0024_003C_003E8__locals37.Q7SRWiNLIKE))
					{
						CS_0024_003C_003E8__locals37.Q7SRWiNLIKE = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals37.i52RWeKWCZW)
					{
						CS_0024_003C_003E8__locals37.i52RWeKWCZW = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			CS_0024_003C_003E8__locals37.Q7SRWiNLIKE = boundingBoxXYZ.Min.X;
			CS_0024_003C_003E8__locals37.i52RWeKWCZW = boundingBoxXYZ.Max.X;
		}
		if (CS_0024_003C_003E8__locals37.Q7SRWiNLIKE != double.MaxValue)
		{
			CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Chain Range (Precise): MinU={CS_0024_003C_003E8__locals37.Q7SRWiNLIKE:F2}, MaxU={CS_0024_003C_003E8__locals37.i52RWeKWCZW:F2}");
			BoundingBoxXYZ boundingBoxXYZ3 = null;
			foreach (FamilyInstance item2 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item2).get_BoundingBox((View)null);
				if (boundingBoxXYZ4 != null)
				{
					if (boundingBoxXYZ3 != null)
					{
						boundingBoxXYZ3.Min = new XYZ(Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ4.Min.X), Math.Min(boundingBoxXYZ3.Min.Y, boundingBoxXYZ4.Min.Y), Math.Min(boundingBoxXYZ3.Min.Z, boundingBoxXYZ4.Min.Z));
						boundingBoxXYZ3.Max = new XYZ(Math.Max(boundingBoxXYZ3.Max.X, boundingBoxXYZ4.Max.X), Math.Max(boundingBoxXYZ3.Max.Y, boundingBoxXYZ4.Max.Y), Math.Max(boundingBoxXYZ3.Max.Z, boundingBoxXYZ4.Max.Z));
					}
					else
					{
						boundingBoxXYZ3 = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ4.Min,
							Max = boundingBoxXYZ4.Max
						};
					}
				}
			}
			if (boundingBoxXYZ3 == null)
			{
				CS_0024_003C_003E8__locals37.k7nRWHxELhE("UnionBox is null. No Columns searched.");
			}
			else
			{
				CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Foundation Chain UnionBox (Model): {boundingBoxXYZ3.Min} to {boundingBoxXYZ3.Max}");
				BoundingBoxXYZ boundingBoxXYZ5 = null;
				foreach (FamilyInstance item3 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ6 = ((Element)item3).get_BoundingBox((View)null);
					if (boundingBoxXYZ6 != null)
					{
						if (boundingBoxXYZ5 != null)
						{
							XYZ min = new XYZ(Math.Min(boundingBoxXYZ5.Min.X, boundingBoxXYZ6.Min.X), Math.Min(boundingBoxXYZ5.Min.Y, boundingBoxXYZ6.Min.Y), Math.Min(boundingBoxXYZ5.Min.Z, boundingBoxXYZ6.Min.Z));
							XYZ max = new XYZ(Math.Max(boundingBoxXYZ5.Max.X, boundingBoxXYZ6.Max.X), Math.Max(boundingBoxXYZ5.Max.Y, boundingBoxXYZ6.Max.Y), Math.Max(boundingBoxXYZ5.Max.Z, boundingBoxXYZ6.Max.Z));
							boundingBoxXYZ5.Min = min;
							boundingBoxXYZ5.Max = max;
						}
						else
						{
							boundingBoxXYZ5 = new BoundingBoxXYZ
							{
								Min = boundingBoxXYZ6.Min,
								Max = boundingBoxXYZ6.Max
							};
						}
					}
				}
				List<Element> list2 = new List<Element>();
				if (boundingBoxXYZ5 == null)
				{
					CS_0024_003C_003E8__locals37.k7nRWHxELhE("World Union Box is null. Cannot search for supports.");
				}
				else
				{
					XYZ xYZ = new XYZ(1.0, 1.0, 20.0);
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ5.Min - xYZ, boundingBoxXYZ5.Max + xYZ));
					LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
					{
						BuiltInCategory.OST_StructuralColumns,
						BuiltInCategory.OST_Columns
					}), filter);
					list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
						.ToList();
					CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Found {list2.Count} candidate Supports (Model-Based) intersecting World Box.");
				}
				double z = boundingBoxXYZ5.Min.Z;
				double z2 = boundingBoxXYZ5.Max.Z;
				List<Tuple<double, Element>> list3 = new List<Tuple<double, Element>>();
				foreach (Element DueRWMvjIq1 in list2)
				{
					if (list_0.Any((FamilyInstance b) => b.Id == DueRWMvjIq1.Id))
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ7 = DueRWMvjIq1.get_BoundingBox((View)null);
					if (boundingBoxXYZ7 != null)
					{
						XYZ xyz_ = (boundingBoxXYZ7.Min + boundingBoxXYZ7.Max) / 2.0;
						double num = W9CiS6khfB7(view_0, xyz_);
						if (num >= CS_0024_003C_003E8__locals37.Q7SRWiNLIKE - 2.0 && num <= CS_0024_003C_003E8__locals37.i52RWeKWCZW + 2.0)
						{
							list3.Add(new Tuple<double, Element>(num, DueRWMvjIq1));
						}
					}
				}
				List<List<Tuple<double, Element>>> list4 = new List<List<Tuple<double, Element>>>();
				foreach (Tuple<double, Element> item4 in list3.OrderBy((Tuple<double, Element> x) => x.Item1))
				{
					if (list4.Count != 0)
					{
						List<Tuple<double, Element>> list5 = list4.Last();
						if (item4.Item1 - list5.Average((Tuple<double, Element> x) => x.Item1) >= 1.5)
						{
							list4.Add(new List<Tuple<double, Element>> { item4 });
						}
						else
						{
							list5.Add(item4);
						}
					}
					else
					{
						list4.Add(new List<Tuple<double, Element>> { item4 });
					}
				}
				foreach (List<Tuple<double, Element>> item5 in list4)
				{
					List<Element> list6 = item5.Select((Tuple<double, Element> x) => x.Item2).ToList();
					Element element = null;
					double num2 = double.MaxValue;
					double num3 = z2 + 0.33;
					foreach (Element item6 in list6)
					{
						BoundingBoxXYZ boundingBoxXYZ8 = item6.get_BoundingBox((View)null);
						if (boundingBoxXYZ8 == null)
						{
							continue;
						}
						double z3 = boundingBoxXYZ8.Max.Z;
						double z4 = boundingBoxXYZ8.Min.Z;
						if (!(z3 < z - 0.5) && !(z4 > z2 + 0.5))
						{
							double num4 = Math.Abs(z3 - num3);
							if (num4 < num2)
							{
								num2 = num4;
								element = item6;
							}
						}
					}
					if (element == null)
					{
						CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Support Loc U={item5.First().Item1:F1}: No valid supporting column found in group of {list6.Count}.");
						continue;
					}
					CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Support Loc U={item5.First().Item1:F1}: Selected Best Col {element.Id} (Score={num2:F3}).");
					BoundingBoxXYZ boundingBoxXYZ9 = element.get_BoundingBox((View)null);
					XYZ xyz_2 = (boundingBoxXYZ9.Min + boundingBoxXYZ9.Max) / 2.0;
					double num5 = W9CiS6khfB7(view_0, xyz_2);
					List<lqhMYQRSpPGCk2uqa7kB> list7 = vLeiST60vWX(element, view_0, (string msg) =>
					{
						CS_0024_003C_003E8__locals37.WgtRWCJqKnt?.Invoke(msg);
					});
					if (!list7.Any())
					{
						list.Add(new DimensionAnchorPoint
						{
							U = num5,
							Reference = null,
							rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(num5, 0.0, 0.0)),
							IsSupport = true,
							eE0iS9YmV1u = element.Id
						});
						CS_0024_003C_003E8__locals37.k7nRWHxELhE("  -> No refs. Added Center Fallback.");
						continue;
					}
					int num6 = 0;
					foreach (lqhMYQRSpPGCk2uqa7kB item7 in list7)
					{
						list.Add(new DimensionAnchorPoint
						{
							U = item7.U,
							Reference = item7.F7oRStVDKJN,
							rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(item7.U, 0.0, 0.0)),
							IsSupport = true,
							eE0iS9YmV1u = element.Id
						});
						num6++;
					}
					CS_0024_003C_003E8__locals37.k7nRWHxELhE($"  -> Added {num6} edge refs.");
				}
			}
			bool flag = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals37.Q7SRWiNLIKE) < 2.0);
			bool flag2 = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals37.i52RWeKWCZW) < 2.0);
			if (!flag)
			{
				Reference reference = A0ZiS0n2XkH(view_0, list_0, CS_0024_003C_003E8__locals37.Q7SRWiNLIKE);
				list.Add(new DimensionAnchorPoint
				{
					U = CS_0024_003C_003E8__locals37.Q7SRWiNLIKE,
					Reference = reference,
					rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals37.Q7SRWiNLIKE, 0.0, 0.0)),
					IsSupport = false
				});
				CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Added Fallback Anchor at Chain Start: U={CS_0024_003C_003E8__locals37.Q7SRWiNLIKE:F2}, HasRef={reference != null}");
			}
			if (!flag2)
			{
				Reference reference2 = A0ZiS0n2XkH(view_0, list_0, CS_0024_003C_003E8__locals37.i52RWeKWCZW);
				list.Add(new DimensionAnchorPoint
				{
					U = CS_0024_003C_003E8__locals37.i52RWeKWCZW,
					Reference = reference2,
					rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals37.i52RWeKWCZW, 0.0, 0.0)),
					IsSupport = false
				});
				CS_0024_003C_003E8__locals37.k7nRWHxELhE($"Added Fallback Anchor at Chain End: U={CS_0024_003C_003E8__locals37.i52RWeKWCZW:F2}, HasRef={reference2 != null}");
			}
			return (from a in list
				group a by Math.Round(a.U, 3) into g
				select g.First() into a
				orderby a.U
				select a).ToList();
		}
		return list;
	}

	public static List<DimensionAnchorPoint> SetiSNgv5Au(Document document_0, View view_0, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals24.TN9RWTXtKuT = action_0;
		List<DimensionAnchorPoint> list = new List<DimensionAnchorPoint>();
		CS_0024_003C_003E8__locals24.U5CRWjrrITF("!!! Foundation Anchor Detection Enabled !!!");
		BoundingBoxXYZ boundingBoxXYZ = QBWiSPhMCTt(list_0, view_0);
		CS_0024_003C_003E8__locals24.xc5RW3n9cWh = double.MaxValue;
		CS_0024_003C_003E8__locals24.a6cRWZEb7xu = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			if (list_0 == null || !list_0.Any())
			{
				return list;
			}
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= CS_0024_003C_003E8__locals24.xc5RW3n9cWh))
					{
						CS_0024_003C_003E8__locals24.xc5RW3n9cWh = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals24.a6cRWZEb7xu)
					{
						CS_0024_003C_003E8__locals24.a6cRWZEb7xu = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			CS_0024_003C_003E8__locals24.xc5RW3n9cWh = boundingBoxXYZ.Min.X;
			CS_0024_003C_003E8__locals24.a6cRWZEb7xu = boundingBoxXYZ.Max.X;
		}
		if (CS_0024_003C_003E8__locals24.xc5RW3n9cWh != double.MaxValue)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = null;
			foreach (FamilyInstance item2 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item2).get_BoundingBox((View)null);
				if (boundingBoxXYZ4 != null)
				{
					if (boundingBoxXYZ3 != null)
					{
						XYZ min = new XYZ(Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ4.Min.X), Math.Min(boundingBoxXYZ3.Min.Y, boundingBoxXYZ4.Min.Y), Math.Min(boundingBoxXYZ3.Min.Z, boundingBoxXYZ4.Min.Z));
						XYZ max = new XYZ(Math.Max(boundingBoxXYZ3.Max.X, boundingBoxXYZ4.Max.X), Math.Max(boundingBoxXYZ3.Max.Y, boundingBoxXYZ4.Max.Y), Math.Max(boundingBoxXYZ3.Max.Z, boundingBoxXYZ4.Max.Z));
						boundingBoxXYZ3.Min = min;
						boundingBoxXYZ3.Max = max;
					}
					else
					{
						boundingBoxXYZ3 = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ4.Min,
							Max = boundingBoxXYZ4.Max
						};
					}
				}
			}
			if (boundingBoxXYZ3 != null)
			{
				XYZ xYZ = new XYZ(1.0, 1.0, 30.0);
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ3.Min - xYZ, boundingBoxXYZ3.Max + xYZ));
				LogicalOrFilter filter2 = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming));
				IList<Element> list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
					.ToElements();
				CS_0024_003C_003E8__locals24.U5CRWjrrITF($"Found {list2.Count} foundations in search area.");
				double z = boundingBoxXYZ3.Min.Z;
				_ = boundingBoxXYZ3.Max.Z;
				List<Tuple<double, Element>> list3 = new List<Tuple<double, Element>>();
				foreach (Element item3 in list2)
				{
					BoundingBoxXYZ boundingBoxXYZ5 = item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ5 != null)
					{
						XYZ xyz_ = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
						double num = W9CiS6khfB7(view_0, xyz_);
						if (num >= CS_0024_003C_003E8__locals24.xc5RW3n9cWh - 2.0 && num <= CS_0024_003C_003E8__locals24.a6cRWZEb7xu + 2.0)
						{
							list3.Add(new Tuple<double, Element>(num, item3));
						}
					}
				}
				List<List<Tuple<double, Element>>> list4 = new List<List<Tuple<double, Element>>>();
				foreach (Tuple<double, Element> item4 in list3.OrderBy((Tuple<double, Element> x) => x.Item1))
				{
					if (list4.Count != 0)
					{
						List<Tuple<double, Element>> list5 = list4.Last();
						if (item4.Item1 - list5.Average((Tuple<double, Element> x) => x.Item1) >= 1.5)
						{
							list4.Add(new List<Tuple<double, Element>> { item4 });
						}
						else
						{
							list5.Add(item4);
						}
					}
					else
					{
						list4.Add(new List<Tuple<double, Element>> { item4 });
					}
				}
				foreach (List<Tuple<double, Element>> item5 in list4)
				{
					List<Element> list6 = item5.Select((Tuple<double, Element> x) => x.Item2).ToList();
					Element element = null;
					double num2 = double.MinValue;
					foreach (Element item6 in list6)
					{
						BoundingBoxXYZ boundingBoxXYZ6 = item6.get_BoundingBox((View)null);
						if (boundingBoxXYZ6 != null)
						{
							double z2 = boundingBoxXYZ6.Max.Z;
							if (z2 <= z + 1.0 && z2 > num2)
							{
								num2 = z2;
								element = item6;
							}
						}
					}
					if (element == null)
					{
						continue;
					}
					CS_0024_003C_003E8__locals24.U5CRWjrrITF($"Foundation Loc U={item5.First().Item1:F1}: Selected {element.Id}");
					BoundingBoxXYZ boundingBoxXYZ7 = element.get_BoundingBox((View)null);
					XYZ xyz_2 = (boundingBoxXYZ7.Min + boundingBoxXYZ7.Max) / 2.0;
					double num3 = W9CiS6khfB7(view_0, xyz_2);
					List<lqhMYQRSpPGCk2uqa7kB> list7 = vLeiST60vWX(element, view_0, (string msg) =>
					{
						CS_0024_003C_003E8__locals24.TN9RWTXtKuT?.Invoke(msg);
					});
					if (!list7.Any())
					{
						list.Add(new DimensionAnchorPoint
						{
							U = num3,
							Reference = null,
							rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(num3, 0.0, 0.0)),
							IsSupport = true,
							eE0iS9YmV1u = element.Id
						});
						continue;
					}
					foreach (lqhMYQRSpPGCk2uqa7kB item7 in list7)
					{
						list.Add(new DimensionAnchorPoint
						{
							U = item7.U,
							Reference = item7.F7oRStVDKJN,
							rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(item7.U, 0.0, 0.0)),
							IsSupport = true,
							eE0iS9YmV1u = element.Id
						});
					}
				}
				bool flag = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals24.xc5RW3n9cWh) < 2.0);
				bool flag2 = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals24.a6cRWZEb7xu) < 2.0);
				if (!flag)
				{
					Reference reference = A0ZiS0n2XkH(view_0, list_0, CS_0024_003C_003E8__locals24.xc5RW3n9cWh);
					list.Add(new DimensionAnchorPoint
					{
						U = CS_0024_003C_003E8__locals24.xc5RW3n9cWh,
						Reference = reference,
						rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals24.xc5RW3n9cWh, 0.0, 0.0)),
						IsSupport = false
					});
				}
				if (!flag2)
				{
					Reference reference2 = A0ZiS0n2XkH(view_0, list_0, CS_0024_003C_003E8__locals24.a6cRWZEb7xu);
					list.Add(new DimensionAnchorPoint
					{
						U = CS_0024_003C_003E8__locals24.a6cRWZEb7xu,
						Reference = reference2,
						rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals24.a6cRWZEb7xu, 0.0, 0.0)),
						IsSupport = false
					});
				}
				return (from a in list
					group a by Math.Round(a.U, 3) into g
					select g.First() into a
					orderby a.U
					select a).ToList();
			}
			return list;
		}
		return list;
	}

	public static List<DimensionAnchorPoint> YFiiScMYwHw(Document document_0, View view_0, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals26 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals26.bvMRWwXZtFg = action_0;
		List<DimensionAnchorPoint> list = new List<DimensionAnchorPoint>();
		BoundingBoxXYZ boundingBoxXYZ = QBWiSPhMCTt(list_0, view_0);
		CS_0024_003C_003E8__locals26.FJ1RWQmbkET = double.MaxValue;
		CS_0024_003C_003E8__locals26.BvdRW65QnaV = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= CS_0024_003C_003E8__locals26.FJ1RWQmbkET))
					{
						CS_0024_003C_003E8__locals26.FJ1RWQmbkET = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals26.BvdRW65QnaV)
					{
						CS_0024_003C_003E8__locals26.BvdRW65QnaV = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			CS_0024_003C_003E8__locals26.FJ1RWQmbkET = boundingBoxXYZ.Min.X;
			CS_0024_003C_003E8__locals26.BvdRW65QnaV = boundingBoxXYZ.Max.X;
		}
		BoundingBoxXYZ boundingBoxXYZ3 = null;
		foreach (FamilyInstance item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item2).get_BoundingBox((View)null);
			if (boundingBoxXYZ4 != null)
			{
				if (boundingBoxXYZ3 != null)
				{
					XYZ min = new XYZ(Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ4.Min.X), Math.Min(boundingBoxXYZ3.Min.Y, boundingBoxXYZ4.Min.Y), Math.Min(boundingBoxXYZ3.Min.Z, boundingBoxXYZ4.Min.Z));
					XYZ max = new XYZ(Math.Max(boundingBoxXYZ3.Max.X, boundingBoxXYZ4.Max.X), Math.Max(boundingBoxXYZ3.Max.Y, boundingBoxXYZ4.Max.Y), Math.Max(boundingBoxXYZ3.Max.Z, boundingBoxXYZ4.Max.Z));
					boundingBoxXYZ3.Min = min;
					boundingBoxXYZ3.Max = max;
				}
				else
				{
					boundingBoxXYZ3 = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ4.Min,
						Max = boundingBoxXYZ4.Max
					};
				}
			}
		}
		if (boundingBoxXYZ3 != null)
		{
			XYZ xYZ = new XYZ(5.0, 5.0, 20.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ3.Min - xYZ, boundingBoxXYZ3.Max + xYZ));
			LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns
			}), filter);
			List<Element> list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
				.ToList();
			CS_0024_003C_003E8__locals26.vBGRWBfLj7f($"[GetCenterAnchors] Candidates found: {list2.Count}, chainMinU={CS_0024_003C_003E8__locals26.FJ1RWQmbkET:F2}, chainMaxU={CS_0024_003C_003E8__locals26.BvdRW65QnaV:F2}");
			foreach (Element rQFRWXpjDTE in list2)
			{
				if (list_0.Any((FamilyInstance b) => b.Id == rQFRWXpjDTE.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ5 = rQFRWXpjDTE.get_BoundingBox((View)null);
				double num;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				object obj2;
				if (boundingBoxXYZ5 != null)
				{
					XYZ xyz_ = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
					num = W9CiS6khfB7(view_0, xyz_);
					BoundingBoxXYZ boundingBoxXYZ6 = rQFRWXpjDTE.get_BoundingBox(view_0);
					double num2 = ((boundingBoxXYZ6 == null) ? 0.0 : (boundingBoxXYZ6.Max.X - boundingBoxXYZ6.Min.X));
					if (boundingBoxXYZ6 == null || !(num2 > 15.0))
					{
						if (num < CS_0024_003C_003E8__locals26.FJ1RWQmbkET - 5.0 || !(num <= CS_0024_003C_003E8__locals26.BvdRW65QnaV + 5.0))
						{
							CS_0024_003C_003E8__locals26.vBGRWBfLj7f($"  SKIP Id={rQFRWXpjDTE.Id}: centerU={num:F2} out of range [{CS_0024_003C_003E8__locals26.FJ1RWQmbkET - 5.0:F2}, {CS_0024_003C_003E8__locals26.BvdRW65QnaV + 5.0:F2}]");
							continue;
						}
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 4);
						defaultInterpolatedStringHandler.AppendLiteral("  ADD Id=");
						defaultInterpolatedStringHandler.AppendFormatted(rQFRWXpjDTE.Id);
						defaultInterpolatedStringHandler.AppendLiteral(" (Cat=");
						defaultInterpolatedStringHandler.AppendFormatted(rQFRWXpjDTE.Category?.Name);
						defaultInterpolatedStringHandler.AppendLiteral(", Name=");
						FamilyInstance obj = rQFRWXpjDTE as FamilyInstance;
						if (obj != null)
						{
							FamilySymbol symbol = obj.Symbol;
							if (symbol != null)
							{
								obj2 = symbol.Name;
								if (obj2 != null)
								{
									goto IL_06bd;
								}
							}
							else
							{
								obj2 = null;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = rQFRWXpjDTE.Name;
						goto IL_06bd;
					}
					CS_0024_003C_003E8__locals26.vBGRWBfLj7f($"  SKIP Id={rQFRWXpjDTE.Id} (Cat={rQFRWXpjDTE.Category?.Name}): viewWidth={num2:F2}ft > 15ft (parallel wall)");
					continue;
				}
				CS_0024_003C_003E8__locals26.vBGRWBfLj7f($"  SKIP Id={rQFRWXpjDTE.Id}: bbWorld null");
				continue;
				IL_06bd:
				defaultInterpolatedStringHandler.AppendFormatted((string?)obj2);
				defaultInterpolatedStringHandler.AppendLiteral("): centerU=");
				defaultInterpolatedStringHandler.AppendFormatted(num, "F2");
				CS_0024_003C_003E8__locals26.vBGRWBfLj7f(defaultInterpolatedStringHandler.ToStringAndClear());
				list.Add(new DimensionAnchorPoint
				{
					U = num,
					Reference = null,
					rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(num, 0.0, 0.0)),
					IsSupport = true,
					eE0iS9YmV1u = rQFRWXpjDTE.Id
				});
			}
		}
		bool flag = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals26.FJ1RWQmbkET) < 2.0);
		bool flag2 = list.Any((DimensionAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals26.BvdRW65QnaV) < 2.0);
		if (!flag)
		{
			list.Add(new DimensionAnchorPoint
			{
				U = CS_0024_003C_003E8__locals26.FJ1RWQmbkET,
				Reference = null,
				rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals26.FJ1RWQmbkET, 0.0, 0.0)),
				IsSupport = true
			});
		}
		if (!flag2)
		{
			list.Add(new DimensionAnchorPoint
			{
				U = CS_0024_003C_003E8__locals26.BvdRW65QnaV,
				Reference = null,
				rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(CS_0024_003C_003E8__locals26.BvdRW65QnaV, 0.0, 0.0)),
				IsSupport = true
			});
		}
		return (from a in list
			group a by Math.Round(a.U, 3) into g
			select g.First() into a
			orderby a.U
			select a).ToList();
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> vLeiST60vWX(Element element_0, View view_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals12.Ic7RWIEAKwB = action_0;
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		try
		{
			CS_0024_003C_003E8__locals12.AbORWf7Jwcy($"[GetVRef] Checking Element {element_0.Id} ({element_0.Category.Name}). Strategy 1: View Geometry.");
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			rlYiS3wH616(element_0.get_Geometry(options), view_0, list, (string msg) =>
			{
				CS_0024_003C_003E8__locals12.Ic7RWIEAKwB?.Invoke(msg);
			});
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals12.AbORWf7Jwcy("[GetVRef] Strat 1 Error: " + ex.Message);
		}
		if (list.Count == 0)
		{
			try
			{
				CS_0024_003C_003E8__locals12.AbORWf7Jwcy("[GetVRef] Strat 1 Failed (Count=0). Strategy 2: Model Geometry (Fine).");
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine
				};
				rlYiS3wH616(element_0.get_Geometry(options2), view_0, list, (string msg) =>
				{
					CS_0024_003C_003E8__locals12.Ic7RWIEAKwB?.Invoke(msg);
				});
			}
			catch (Exception ex2)
			{
				CS_0024_003C_003E8__locals12.AbORWf7Jwcy("[GetVRef] Strat 2 Error: " + ex2.Message);
			}
		}
		if (list.Count == 0 || list.All((lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN == null))
		{
			try
			{
				CS_0024_003C_003E8__locals12.AbORWf7Jwcy("[GetVRef] Strat 2 Failed. Strategy 3: Aggressive Search (IncludeNonVisibleObjects).");
				Options options3 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				rlYiS3wH616(element_0.get_Geometry(options3), view_0, list, (string msg) =>
				{
					CS_0024_003C_003E8__locals12.Ic7RWIEAKwB?.Invoke(msg);
				});
				CS_0024_003C_003E8__locals12.AbORWf7Jwcy($"[GetVRef] Strat 3 Result: {list.Count} refs found.");
			}
			catch (Exception ex3)
			{
				CS_0024_003C_003E8__locals12.AbORWf7Jwcy("[GetVRef] Strat 3 Error: " + ex3.Message);
			}
		}
		CS_0024_003C_003E8__locals12.AbORWf7Jwcy($"[GetVRef] Final Result: {list.Count} references found.");
		return list;
	}

	private static void rlYiS3wH616(object object_1, View view_0, List<lqhMYQRSpPGCk2uqa7kB> list_0, Action<string> action_0)
	{
		if (!((GeometryObject)object_1 == null))
		{
			foreach (GeometryObject item in (GeometryElement)object_1)
			{
				if (!(item is Solid solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						action_0?.Invoke($"Entering GeometryInstance {geometryInstance.Id}");
						rlYiS3wH616(geometryInstance.GetInstanceGeometry(), view_0, list_0, action_0);
					}
				}
				else if (!solid.Faces.IsEmpty)
				{
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace)
						{
							double num = Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection));
							if (num > 0.5)
							{
								double ujpRWS511TV = W9CiS6khfB7(view_0, planarFace.Origin);
								if (!list_0.Any((lqhMYQRSpPGCk2uqa7kB r) => Math.Abs(r.U - ujpRWS511TV) < 0.01))
								{
									list_0.Add(new lqhMYQRSpPGCk2uqa7kB
									{
										F7oRStVDKJN = planarFace.Reference,
										U = ujpRWS511TV
									});
									action_0?.Invoke($"Added Face Ref at U={ujpRWS511TV:F2} (Dot={num:F3})");
								}
							}
						}
					}
				}
			}
			return;
		}
		action_0?.Invoke("ExtractFaces: GeometryElement is null.");
	}

	private static void VBniSZC0mAR(object object_1, List<Solid> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					VBniSZC0mAR(geometryInstance.GetInstanceGeometry(), list_0);
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	public static BoundingBoxXYZ QBWiSPhMCTt(List<FamilyInstance> list_0, View view_0)
	{
		double num = double.MinValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		bool flag = false;
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		foreach (FamilyInstance item in list_0)
		{
			bool flag2 = false;
			try
			{
				Options options = new Options
				{
					ComputeReferences = true
				};
				GeometryElement geometryElement = ((Element)item).get_Geometry(options);
				if (geometryElement != null)
				{
					List<Solid> list = new List<Solid>();
					VBniSZC0mAR(geometryElement, list);
					if (list.Any())
					{
						foreach (Solid item2 in list)
						{
							foreach (Edge edge in item2.Edges)
							{
								foreach (XYZ item3 in edge.AsCurve().Tessellate())
								{
									XYZ xYZ = item3 - origin;
									double num5 = xYZ.DotProduct(rightDirection);
									double num6 = xYZ.DotProduct(upDirection);
									if (!(num5 <= num))
									{
										num = num5;
									}
									if (!(num5 >= num2))
									{
										num2 = num5;
									}
									if (!(num6 <= num3))
									{
										num3 = num6;
									}
									if (num6 < num4)
									{
										num4 = num6;
									}
								}
							}
						}
						flag2 = true;
					}
				}
			}
			catch
			{
			}
			if (!flag2)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					XYZ[] array = new XYZ[8]
					{
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
					};
					for (int i = 0; i < array.Length; i++)
					{
						XYZ xYZ2 = array[i] - origin;
						double num7 = xYZ2.DotProduct(rightDirection);
						double num8 = xYZ2.DotProduct(upDirection);
						if (!(num7 <= num))
						{
							num = num7;
						}
						if (!(num7 >= num2))
						{
							num2 = num7;
						}
						if (!(num8 <= num3))
						{
							num3 = num8;
						}
						if (!(num8 >= num4))
						{
							num4 = num8;
						}
					}
					flag2 = true;
				}
			}
			if (flag2)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return new BoundingBoxXYZ
			{
				Min = new XYZ(num2, num4, 0.0),
				Max = new XYZ(num, num3, 0.0)
			};
		}
		return null;
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> dr4iSRKb3Ro(View view_0, Element element_0)
	{
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Solid solid) || solid.Faces.Size <= 0)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.8)
						{
							list.Add(new lqhMYQRSpPGCk2uqa7kB
							{
								F7oRStVDKJN = planarFace.Reference,
								U = W9CiS6khfB7(view_0, planarFace.Origin)
							});
						}
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> Y1YiSJbffK3(View view_0, object object_1, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals17.lh7RW8R2akK = action_0;
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		try
		{
			try
			{
				if (((Rebar)object_1).IsRebarShapeDriven())
				{
					foreach (Curve item in ((Rebar)object_1).GetShapeDrivenAccessor().ComputeDrivingCurves())
					{
						if (SS2iSDxELgi(item, view_0))
						{
							_ = item.Reference;
						}
					}
				}
			}
			catch (Exception ex)
			{
				CS_0024_003C_003E8__locals17.Sl3RWWpsZg8("[GetBarEndRefs] Strat0 (DrivingCurves) Error: " + ex.Message);
			}
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			GeometryElement geometryElement = ((Element)object_1).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item2 in geometryElement)
				{
					HPxiSG6gPAN(item2, view_0, list, (string msg) =>
					{
						CS_0024_003C_003E8__locals17.lh7RW8R2akK?.Invoke(msg);
					});
				}
			}
			CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy1(View) found {list.Count} refs");
			if (!list.Any())
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = ((Element)object_1).get_Geometry(options2);
				if (geometryElement2 != null)
				{
					foreach (GeometryObject item3 in geometryElement2)
					{
						HPxiSG6gPAN(item3, view_0, list, (string msg) =>
						{
							CS_0024_003C_003E8__locals17.lh7RW8R2akK?.Invoke(msg);
						});
					}
				}
				CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy2(Fine) found {list.Count} refs");
			}
			if (!list.Any())
			{
				Options options3 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement3 = ((Element)object_1).get_Geometry(options3);
				if (geometryElement3 != null)
				{
					foreach (GeometryObject item4 in geometryElement3)
					{
						if (!(item4 is Solid solid) || solid.Faces.Size <= 0)
						{
							continue;
						}
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.7)
							{
								list.Add(new lqhMYQRSpPGCk2uqa7kB
								{
									F7oRStVDKJN = planarFace.Reference,
									U = W9CiS6khfB7(view_0, planarFace.Origin)
								});
							}
						}
					}
				}
				CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy3(SolidFaces) found {list.Count} refs");
			}
			if (!list.Any())
			{
				try
				{
					IList<Subelement> subelements = ((Element)object_1).GetSubelements();
					if (subelements != null && subelements.Count > 0)
					{
						CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Has {subelements.Count} subelements (Rebar Set)");
						Subelement subelement = subelements.FirstOrDefault();
						Subelement subelement2 = subelements.LastOrDefault();
						if (subelement != null)
						{
							GeometryObject geometryObject = subelement.GetGeometryObject(view_0);
							if (geometryObject != null)
							{
								qcoiSBdOqBT(geometryObject, view_0, list, (string msg) =>
								{
									CS_0024_003C_003E8__locals17.lh7RW8R2akK?.Invoke(msg);
								});
							}
						}
						if (subelement2 != null && subelements.Count > 1)
						{
							GeometryObject geometryObject2 = subelement2.GetGeometryObject(view_0);
							if (geometryObject2 != null)
							{
								qcoiSBdOqBT(geometryObject2, view_0, list, (string msg) =>
								{
									CS_0024_003C_003E8__locals17.lh7RW8R2akK?.Invoke(msg);
								});
							}
						}
						if (!list.Any())
						{
							try
							{
								IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
								int barPositionIndex = ((Rebar)object_1).NumberOfBarPositions - 1;
								IList<Curve> centerlineCurves2 = ((Rebar)object_1).GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, barPositionIndex);
								if (centerlineCurves.Count > 0 && centerlineCurves2.Count > 0)
								{
									Curve curve = centerlineCurves.OrderByDescending((Curve c) => c.Length).First();
									Curve curve2 = centerlineCurves2.OrderByDescending((Curve c) => c.Length).First();
									XYZ endPoint = curve.GetEndPoint(0);
									XYZ endPoint2 = curve2.GetEndPoint(1);
									double num = W9CiS6khfB7(view_0, endPoint);
									double u = W9CiS6khfB7(view_0, endPoint2);
									XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
									XYZ xyz_2 = curve2.Evaluate(0.5, normalized: true);
									double num2 = hFLiSWS4CLH(view_0, xyz_);
									double v = hFLiSWS4CLH(view_0, xyz_2);
									list.Add(new lqhMYQRSpPGCk2uqa7kB
									{
										F7oRStVDKJN = null,
										U = num,
										V = num2
									});
									list.Add(new lqhMYQRSpPGCk2uqa7kB
									{
										F7oRStVDKJN = null,
										U = u,
										V = v
									});
									CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Strat4b(BarPos) U={num:F2}, V={num2:F2}");
								}
							}
							catch (Exception ex2)
							{
								CS_0024_003C_003E8__locals17.Sl3RWWpsZg8("[GetBarEndRefs] Strat4b Error: " + ex2.Message);
							}
						}
					}
				}
				catch (Exception ex3)
				{
					CS_0024_003C_003E8__locals17.Sl3RWWpsZg8("[GetBarEndRefs] Strat4 Error: " + ex3.Message);
				}
			}
			if (!list.Any())
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					double x = boundingBoxXYZ.Min.X;
					double x2 = boundingBoxXYZ.Max.X;
					Options options4 = new Options
					{
						ComputeReferences = true,
						DetailLevel = ViewDetailLevel.Fine,
						IncludeNonVisibleObjects = true
					};
					List<lqhMYQRSpPGCk2uqa7kB> list2 = new List<lqhMYQRSpPGCk2uqa7kB>();
					GeometryElement object_2 = ((Element)object_1).get_Geometry(options4);
					zmqiSbQBm94(object_2, view_0, x, list2);
					zmqiSbQBm94(object_2, view_0, x2, list2);
					if (!list2.Any())
					{
						XYZ xyz_3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						double num3 = hFLiSWS4CLH(view_0, xyz_3);
						list.Add(new lqhMYQRSpPGCk2uqa7kB
						{
							F7oRStVDKJN = null,
							U = x,
							V = num3
						});
						list.Add(new lqhMYQRSpPGCk2uqa7kB
						{
							F7oRStVDKJN = null,
							U = x2,
							V = num3
						});
						CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Strat5 (BBox Fallback) added NULL refs at {x:F2}/{x2:F2}, V={num3:F2}");
					}
					else
					{
						list.AddRange(list2);
						CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Strat5 (BBox Match) found {list2.Count} refs at BBox extremities.");
					}
				}
			}
			list = (from r in list
				group r by Math.Round(r.U, 3) into g
				select g.FirstOrDefault((lqhMYQRSpPGCk2uqa7kB lqhMYQRSpPGCk2uqa7kB2) => lqhMYQRSpPGCk2uqa7kB2.F7oRStVDKJN != null) ?? g.First()).ToList();
			int value = Enumerable.Count(list, (lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN != null);
			CS_0024_003C_003E8__locals17.Sl3RWWpsZg8($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Final Total={list.Count}, ValidRefs={value}");
		}
		catch (Exception ex4)
		{
			CS_0024_003C_003E8__locals17.Sl3RWWpsZg8("[GetBarEndRefs] Error: " + ex4.Message);
		}
		return list;
	}

	private static bool SS2iSDxELgi(Curve curve_0, View view_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ xYZ = (curve_0.GetEndPoint(1) - endPoint).Normalize();
		if (!(Math.Abs(xYZ.DotProduct(view_0.UpDirection)) <= 0.8))
		{
			return true;
		}
		return Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) > 0.8;
	}

	private static void zmqiSbQBm94(object object_1, View view_0, double double_0, List<lqhMYQRSpPGCk2uqa7kB> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Line line))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					if (!(item is Solid solid))
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						Curve curve = edge.AsCurve();
						if (SS2iSDxELgi(curve, view_0) && edge.Reference != null)
						{
							double num = W9CiS6khfB7(view_0, curve.Evaluate(0.5, normalized: true));
							if (Math.Abs(num - double_0) < 0.2)
							{
								list_0.Add(new lqhMYQRSpPGCk2uqa7kB
								{
									F7oRStVDKJN = edge.Reference,
									U = num
								});
							}
						}
					}
				}
				else
				{
					zmqiSbQBm94(geometryInstance.GetInstanceGeometry(), view_0, double_0, list_0);
				}
			}
			else if (SS2iSDxELgi(line, view_0) && line.Reference != null)
			{
				double num2 = W9CiS6khfB7(view_0, line.Evaluate(0.5, normalized: true));
				if (Math.Abs(num2 - double_0) < 0.2)
				{
					list_0.Add(new lqhMYQRSpPGCk2uqa7kB
					{
						F7oRStVDKJN = line.Reference,
						U = num2
					});
				}
			}
		}
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> mTfiSvdEWnN(View view_0, Element element_0)
	{
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Solid solid)
				{
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.8)
						{
							list.Add(new lqhMYQRSpPGCk2uqa7kB
							{
								F7oRStVDKJN = planarFace.Reference,
								U = W9CiS6khfB7(view_0, planarFace.Origin)
							});
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void qcoiSBdOqBT(object object_1, View view_0, List<lqhMYQRSpPGCk2uqa7kB> list_0, Action<string> action_0)
	{
		if (!(object_1 is GeometryElement geometryElement))
		{
			HPxiSG6gPAN(object_1, view_0, list_0, action_0);
			return;
		}
		foreach (GeometryObject item in geometryElement)
		{
			HPxiSG6gPAN(item, view_0, list_0, action_0);
		}
	}

	private static void HPxiSG6gPAN(object object_1, View view_0, List<lqhMYQRSpPGCk2uqa7kB> list_0, Action<string> action_0)
	{
		if (!(object_1 is Line line))
		{
			if (!(object_1 is Curve curve) || object_1 is Arc)
			{
				if (!(object_1 is GeometryInstance geometryInstance))
				{
					return;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (!(instanceGeometry != null))
				{
					return;
				}
				{
					foreach (GeometryObject item in instanceGeometry)
					{
						HPxiSG6gPAN(item, view_0, list_0, action_0);
					}
					return;
				}
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
			if (!(Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) <= 0.8) || Math.Abs(xYZ.DotProduct(view_0.UpDirection)) > 0.8)
			{
				Reference reference = curve.Reference;
				if (reference != null)
				{
					XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
					double u = W9CiS6khfB7(view_0, xyz_);
					list_0.Add(new lqhMYQRSpPGCk2uqa7kB
					{
						F7oRStVDKJN = reference,
						U = u
					});
				}
			}
			return;
		}
		XYZ xYZ2 = line.Direction.Normalize();
		if (!(Math.Abs(xYZ2.DotProduct(XYZ.BasisZ)) <= 0.8) || Math.Abs(xYZ2.DotProduct(view_0.UpDirection)) > 0.8)
		{
			Reference reference2 = line.Reference;
			if (reference2 != null)
			{
				XYZ endPoint2 = line.GetEndPoint(0);
				XYZ endPoint3 = line.GetEndPoint(1);
				double num = W9CiS6khfB7(view_0, endPoint2);
				double num2 = W9CiS6khfB7(view_0, endPoint3);
				double u2 = (num + num2) / 2.0;
				list_0.Add(new lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = reference2,
					U = u2
				});
			}
		}
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> JOEiSh85StZ(View view_0, Element element_0)
	{
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					At5iSwF8Wxk(item, view_0, list);
				}
			}
			if (!list.Any())
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = element_0.get_Geometry(options2);
				if (geometryElement2 != null)
				{
					foreach (GeometryObject item2 in geometryElement2)
					{
						At5iSwF8Wxk(item2, view_0, list);
					}
				}
			}
			if (!list.Any())
			{
				Options options3 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement3 = element_0.get_Geometry(options3);
				if (geometryElement3 != null)
				{
					foreach (GeometryObject item3 in geometryElement3)
					{
						if (!(item3 is Solid solid) || solid.Faces.Size <= 0)
						{
							continue;
						}
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.8)
							{
								list.Add(new lqhMYQRSpPGCk2uqa7kB
								{
									F7oRStVDKJN = planarFace.Reference,
									U = W9CiS6khfB7(view_0, planarFace.Origin)
								});
							}
						}
					}
				}
			}
			if (!list.Any())
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					double x = boundingBoxXYZ.Min.X;
					double x2 = boundingBoxXYZ.Max.X;
					list.Add(new lqhMYQRSpPGCk2uqa7kB
					{
						F7oRStVDKJN = null,
						U = x
					});
					if (Math.Abs(x2 - x) > 0.1)
					{
						list.Add(new lqhMYQRSpPGCk2uqa7kB
						{
							F7oRStVDKJN = null,
							U = x2
						});
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static void At5iSwF8Wxk(object object_1, View view_0, List<lqhMYQRSpPGCk2uqa7kB> list_0)
	{
		if (!(object_1 is Line line))
		{
			if (!(object_1 is Curve curve))
			{
				if (!(object_1 is GeometryInstance geometryInstance))
				{
					return;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (!(instanceGeometry != null))
				{
					return;
				}
				{
					foreach (GeometryObject item in instanceGeometry)
					{
						At5iSwF8Wxk(item, view_0, list_0);
					}
					return;
				}
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
			if (!(Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) <= 0.8) || Math.Abs(xYZ.DotProduct(view_0.UpDirection)) > 0.8)
			{
				Reference reference = curve.Reference;
				if (reference != null)
				{
					XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
					double u = W9CiS6khfB7(view_0, xyz_);
					list_0.Add(new lqhMYQRSpPGCk2uqa7kB
					{
						F7oRStVDKJN = reference,
						U = u
					});
				}
			}
			return;
		}
		XYZ xYZ2 = line.Direction.Normalize();
		if (!(Math.Abs(xYZ2.DotProduct(XYZ.BasisZ)) <= 0.8) || Math.Abs(xYZ2.DotProduct(view_0.UpDirection)) > 0.8)
		{
			Reference reference2 = line.Reference;
			if (reference2 != null)
			{
				XYZ xyz_2 = line.Evaluate(0.5, normalized: true);
				double u2 = W9CiS6khfB7(view_0, xyz_2);
				list_0.Add(new lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = reference2,
					U = u2
				});
			}
		}
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> L0liSQDpbZP(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals9.RaSRWxAEW5H = action_0;
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		try
		{
			double num = double.MinValue;
			double num2 = double.MaxValue;
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					if (!(boundingBoxXYZ.Max.Z <= num))
					{
						num = boundingBoxXYZ.Max.Z;
					}
					if (boundingBoxXYZ.Min.Z < num2)
					{
						num2 = boundingBoxXYZ.Min.Z;
					}
				}
			}
			double num3 = (num + num2) / 2.0;
			CS_0024_003C_003E8__locals9.QjPRW9BRO42($"[AdditionalBottomBars] Foundation ZRange: Bot={num2:F2}, Mid={num3:F2}, Top={num:F2}");
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			foreach (FamilyInstance foundation in list_0)
			{
				List<Rebar> list2 = (from Rebar r in new FilteredElementCollector(document_0).OfClass(typeof(Rebar))
					where r.GetHostId() == foundation.Id
					select r).ToList();
				num4 += list2.Count;
				foreach (Rebar item2 in list2)
				{
					try
					{
						if (document_0.GetElement(item2.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
						{
							continue;
						}
						IList<Curve> centerlineCurves = item2.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves.Count != 1)
						{
							continue;
						}
						Curve curve = centerlineCurves.First();
						XYZ xYZ = curve.Evaluate(0.5, normalized: true);
						if (xYZ.Z < num3 && xYZ.Z >= num2 - 1.0)
						{
							num5++;
							XYZ endPoint = curve.GetEndPoint(0);
							XYZ endPoint2 = curve.GetEndPoint(1);
							double num7 = W9CiS6khfB7(view_0, endPoint);
							double num8 = W9CiS6khfB7(view_0, endPoint2);
							double num9 = hFLiSWS4CLH(view_0, xYZ);
							CS_0024_003C_003E8__locals9.QjPRW9BRO42($"[AdditionalBottomBars] Rebar {item2.Id}: 1 curve, Z={xYZ.Z:F2}, StartU={num7:F2}, EndU={num8:F2}, V={num9:F2}");
							List<lqhMYQRSpPGCk2uqa7kB> list3 = Y1YiSJbffK3(view_0, item2, (string msg) =>
							{
								CS_0024_003C_003E8__locals9.RaSRWxAEW5H?.Invoke(msg);
							});
							if (!list3.Any((lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN != null))
							{
								list.Add(new lqhMYQRSpPGCk2uqa7kB
								{
									F7oRStVDKJN = null,
									U = num7,
									V = num9
								});
								list.Add(new lqhMYQRSpPGCk2uqa7kB
								{
									F7oRStVDKJN = null,
									U = num8,
									V = num9
								});
								num6 += 2;
								CS_0024_003C_003E8__locals9.QjPRW9BRO42($"[AdditionalBottomBars]   -> Added 2 Precise Fallback U-Coords at V={num9:F2} for 2D Lines.");
							}
							else
							{
								list.AddRange(list3);
								num6 += list3.Count;
								CS_0024_003C_003E8__locals9.QjPRW9BRO42($"[AdditionalBottomBars]   -> Used {list3.Count} Valid References found by GetBarEndRefs");
							}
						}
					}
					catch (Exception ex)
					{
						CS_0024_003C_003E8__locals9.QjPRW9BRO42("[AdditionalBottomBars] Error processing rebar: " + ex.Message);
					}
				}
			}
			CS_0024_003C_003E8__locals9.QjPRW9BRO42($"[AdditionalBottomBars] Summary: Total={num4}, InBottomHalf={num5}, WithRefs={num6}, ResultCount={list.Count}");
		}
		catch (Exception ex2)
		{
			CS_0024_003C_003E8__locals9.QjPRW9BRO42("[AdditionalBottomBars] Error: " + ex2.Message);
		}
		return (from r in list
			group r by Math.Round(r.U, 3) into g
			select g.FirstOrDefault((lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN != null) ?? g.First() into r
			orderby r.U
			select r).ToList();
	}

	public static double W9CiS6khfB7(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	public static XYZ s8oiSr3VmJG(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	public static List<lqhMYQRSpPGCk2uqa7kB> zJPiSXSjq0R(Document document_0, object object_1, double double_0, double double_1)
	{
		List<lqhMYQRSpPGCk2uqa7kB> list = new List<lqhMYQRSpPGCk2uqa7kB>();
		foreach (Grid item in new FilteredElementCollector(document_0, ((Element)object_1).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList())
		{
			try
			{
				Curve curve = item.Curve;
				if (curve == null)
				{
					continue;
				}
				XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
				double num = W9CiS6khfB7((View)object_1, xyz_);
				double num2 = 2.0;
				if (num >= double_0 - num2 && num <= double_1 + num2)
				{
					Reference reference = new Reference(item);
					if (reference != null)
					{
						list.Add(new lqhMYQRSpPGCk2uqa7kB
						{
							F7oRStVDKJN = reference,
							U = num
						});
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static Reference A0ZiS0n2XkH(View view_0, List<FamilyInstance> list_0, double double_0)
	{
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			foreach (FamilyInstance item in list_0)
			{
				GeometryElement geometryElement = ((Element)item).get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid solid) || solid.Faces.Size <= 0)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.9 && !(Math.Abs(W9CiS6khfB7(view_0, planarFace.Origin) - double_0) >= 0.1))
						{
							return planarFace.Reference;
						}
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static List<gW2Y6tRSzdrqYAPg1LWT> dH1iS2hRHkZ(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		List<gW2Y6tRSzdrqYAPg1LWT> list = new List<gW2Y6tRSzdrqYAPg1LWT>();
		BoundingBoxXYZ boundingBoxXYZ = QBWiSPhMCTt(list_0, view_0);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= num))
					{
						num = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > num2)
					{
						num2 = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			num = boundingBoxXYZ.Min.X;
			num2 = boundingBoxXYZ.Max.X;
		}
		BoundingBoxXYZ boundingBoxXYZ3 = null;
		foreach (FamilyInstance item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item2).get_BoundingBox((View)null);
			if (boundingBoxXYZ4 != null)
			{
				if (boundingBoxXYZ3 != null)
				{
					XYZ min = new XYZ(Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ4.Min.X), Math.Min(boundingBoxXYZ3.Min.Y, boundingBoxXYZ4.Min.Y), Math.Min(boundingBoxXYZ3.Min.Z, boundingBoxXYZ4.Min.Z));
					XYZ max = new XYZ(Math.Max(boundingBoxXYZ3.Max.X, boundingBoxXYZ4.Max.X), Math.Max(boundingBoxXYZ3.Max.Y, boundingBoxXYZ4.Max.Y), Math.Max(boundingBoxXYZ3.Max.Z, boundingBoxXYZ4.Max.Z));
					boundingBoxXYZ3.Min = min;
					boundingBoxXYZ3.Max = max;
				}
				else
				{
					boundingBoxXYZ3 = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ4.Min,
						Max = boundingBoxXYZ4.Max
					};
				}
			}
		}
		if (boundingBoxXYZ3 != null)
		{
			XYZ xYZ = new XYZ(1.0, 1.0, 20.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ3.Min - xYZ, boundingBoxXYZ3.Max + xYZ));
			LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns
			}), filter);
			foreach (Element txsRWR7ZB7L in new FilteredElementCollector(document_0).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
				.ToList())
			{
				if (list_0.Any((FamilyInstance b) => b.Id == txsRWR7ZB7L.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ5 = txsRWR7ZB7L.get_BoundingBox((View)null);
				if (boundingBoxXYZ5 == null)
				{
					continue;
				}
				XYZ xyz_ = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
				double num3 = W9CiS6khfB7(view_0, xyz_);
				BoundingBoxXYZ boundingBoxXYZ6 = txsRWR7ZB7L.get_BoundingBox(view_0);
				if ((boundingBoxXYZ6 == null || !(boundingBoxXYZ6.Max.X - boundingBoxXYZ6.Min.X > 2.5)) && num3 >= num - 2.0 && num3 <= num2 + 2.0)
				{
					double width = 1.31;
					if (boundingBoxXYZ6 != null)
					{
						width = boundingBoxXYZ6.Max.X - boundingBoxXYZ6.Min.X;
					}
					list.Add(new gW2Y6tRSzdrqYAPg1LWT
					{
						U = num3,
						Width = width,
						WorldPoint = s8oiSr3VmJG(view_0, new XYZ(num3, 0.0, 0.0))
					});
				}
			}
		}
		return (from a in list
			group a by Math.Round(a.U, 3) into g
			select g.First() into a
			orderby a.U
			select a).ToList();
	}

	public static List<DimensionAnchorPoint> es5iSfuNRXC(Document document_0, View view_0, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass24_0();
		CS_0024_003C_003E8__locals4.H32RWbkrv6E = action_0;
		List<DimensionAnchorPoint> list = new List<DimensionAnchorPoint>();
		if (list_0 == null || !list_0.Any())
		{
			return list;
		}
		BoundingBoxXYZ boundingBoxXYZ = QBWiSPhMCTt(list_0, view_0);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= num))
					{
						num = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > num2)
					{
						num2 = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			num = boundingBoxXYZ.Min.X;
			num2 = boundingBoxXYZ.Max.X;
		}
		if (num <= num2)
		{
			CS_0024_003C_003E8__locals4.pOqRWv3T6Qd = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
			BoundingBoxXYZ boundingBoxXYZ3 = null;
			foreach (FamilyInstance item2 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item2).get_BoundingBox((View)null);
				if (boundingBoxXYZ4 != null)
				{
					if (boundingBoxXYZ3 != null)
					{
						boundingBoxXYZ3.Min = new XYZ(Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ4.Min.X), Math.Min(boundingBoxXYZ3.Min.Y, boundingBoxXYZ4.Min.Y), Math.Min(boundingBoxXYZ3.Min.Z, boundingBoxXYZ4.Min.Z));
						boundingBoxXYZ3.Max = new XYZ(Math.Max(boundingBoxXYZ3.Max.X, boundingBoxXYZ4.Max.X), Math.Max(boundingBoxXYZ3.Max.Y, boundingBoxXYZ4.Max.Y), Math.Max(boundingBoxXYZ3.Max.Z, boundingBoxXYZ4.Max.Z));
					}
					else
					{
						boundingBoxXYZ3 = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ4.Min,
							Max = boundingBoxXYZ4.Max
						};
					}
				}
			}
			if (boundingBoxXYZ3 != null)
			{
				XYZ xYZ = new XYZ(1.0, 1.0, 2.0);
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ3.Min - xYZ, boundingBoxXYZ3.Max + xYZ));
				List<FamilyInstance> list2 = (from e in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter).WhereElementIsNotElementType()
					where !CS_0024_003C_003E8__locals4.pOqRWv3T6Qd.Contains(e.Id)
					select e).Cast<FamilyInstance>().ToList();
				CS_0024_003C_003E8__locals4.rjGRWJpXKPn($"Found {list2.Count} candidate support foundations.");
				foreach (FamilyInstance item3 in list_0)
				{
					double num3 = 0.0;
					double num4 = 0.0;
					Parameter parameter = ((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
					if (parameter == null || parameter.AsDouble() < 0.001)
					{
						Element element = document_0.GetElement(item3.GetTypeId());
						if (element != null)
						{
							parameter = element.LookupParameter("b") ?? element.LookupParameter("Width") ?? element.LookupParameter("B");
							if (parameter == null)
							{
								element.Name.Contains("x");
							}
						}
					}
					if (parameter != null)
					{
						num3 = parameter.AsDouble();
					}
					Parameter parameter2 = ((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
					if (parameter2 == null || parameter2.AsDouble() < 0.001)
					{
						Element element2 = document_0.GetElement(item3.GetTypeId());
						if (element2 != null)
						{
							parameter2 = element2.LookupParameter("h") ?? element2.LookupParameter("Height") ?? element2.LookupParameter("H");
						}
					}
					if (parameter2 != null)
					{
						num4 = parameter2.AsDouble();
					}
					if (!(num3 >= 0.001) || num4 < 0.001)
					{
						Solid solid = jcWiS8FRtS4(item3);
						if (solid != null)
						{
							solid.GetBoundingBox();
							num3 = 0.0;
							num4 = 0.0;
						}
					}
					foreach (FamilyInstance item4 in list2)
					{
						if (!u4wiSIOLMuI(item3, item4))
						{
							continue;
						}
						double num5 = 0.0;
						double num6 = 0.0;
						Element element3 = document_0.GetElement(item4.GetTypeId());
						Parameter parameter3 = ((Element)item4).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						object obj;
						if (parameter3 == null || parameter3.AsDouble() < 0.001)
						{
							if (element3 != null)
							{
								obj = element3.LookupParameter("b");
								if (obj != null)
								{
									goto IL_0420;
								}
							}
							else
							{
								obj = null;
							}
							if (element3 != null)
							{
								obj = element3.LookupParameter("Width");
								if (obj != null)
								{
									goto IL_0420;
								}
							}
							else
							{
								obj = null;
							}
							obj = element3?.LookupParameter("B");
							goto IL_0420;
						}
						goto IL_0422;
						IL_045e:
						Parameter parameter4;
						if (parameter4 != null)
						{
							num6 = parameter4.AsDouble();
						}
						if ((num3 <= 0.0 || !(num5 > 0.0) || !(num5 < num3 - 0.01)) && (num4 <= 0.0 || !(num6 > 0.0) || !(num6 < num4 - 0.01)))
						{
							X4uiSygG12W(view_0, item4, num, num2, list);
						}
						continue;
						IL_045c:
						object obj2;
						parameter4 = (Parameter)obj2;
						goto IL_045e;
						IL_0420:
						parameter3 = (Parameter)obj;
						goto IL_0422;
						IL_0422:
						if (parameter3 != null)
						{
							num5 = parameter3.AsDouble();
						}
						parameter4 = ((Element)item4).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
						if (parameter4 == null || parameter4.AsDouble() < 0.001)
						{
							if (element3 != null)
							{
								obj2 = element3.LookupParameter("h");
								if (obj2 != null)
								{
									goto IL_045c;
								}
							}
							else
							{
								obj2 = null;
							}
							if (element3 != null)
							{
								obj2 = element3.LookupParameter("Height");
								if (obj2 != null)
								{
									goto IL_045c;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = element3?.LookupParameter("H");
							goto IL_045c;
						}
						goto IL_045e;
					}
				}
				return (from a in list
					group a by Math.Round(a.U, 3) into g
					select g.OrderByDescending((DimensionAnchorPoint x) => x.Reference != null).First() into a
					orderby a.U
					select a).ToList();
			}
			return list;
		}
		return list;
	}

	private static bool u4wiSIOLMuI(Element element_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
		{
			bool num = !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X) && boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X;
			bool flag = !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y) && boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y;
			bool flag2 = !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z) && boundingBoxXYZ.Max.Z >= boundingBoxXYZ2.Min.Z;
			return num & flag & flag2;
		}
		return false;
	}

	private static void X4uiSygG12W(View view_0, Element element_0, double double_0, double double_1, List<DimensionAnchorPoint> list_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetSymbolGeometry())
				{
					if (!(item2 is Solid { Volume: >0.0 } solid2))
					{
						continue;
					}
					foreach (Face face in solid2.Faces)
					{
						if (face is PlanarFace planarFace)
						{
							Math.Abs(planarFace.FaceNormal.DotProduct(rightDirection));
						}
					}
				}
				continue;
			}
			foreach (Face face2 in solid.Faces)
			{
				if (face2 is PlanarFace planarFace2 && Math.Abs(planarFace2.FaceNormal.DotProduct(rightDirection)) > 0.5)
				{
					double num = BT9iSSyXsYT(view_0, planarFace2);
					if (num >= double_0 - 1.0 && num <= double_1 + 1.0)
					{
						list_0.Add(new DimensionAnchorPoint
						{
							U = num,
							Reference = planarFace2.Reference,
							rWniSMhIWx5 = s8oiSr3VmJG(view_0, new XYZ(num, 0.0, 0.0)),
							IsSupport = true,
							eE0iS9YmV1u = element_0.Id
						});
					}
				}
			}
		}
	}

	private static double BT9iSSyXsYT(View view_0, object object_1)
	{
		try
		{
			Mesh mesh = ((Face)object_1).Triangulate();
			if (mesh != null && mesh.Vertices.Count > 0)
			{
				return W9CiS6khfB7(view_0, mesh.Vertices[0]);
			}
		}
		catch
		{
		}
		return W9CiS6khfB7(view_0, ((PlanarFace)object_1).Origin);
	}

	private static double hFLiSWS4CLH(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.UpDirection);
	}

	private static Solid jcWiS8FRtS4(Element element_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetSymbolGeometry())
					{
						if (item2 is Solid { Volume: not (<=0.0) } solid2)
						{
							return solid2;
						}
					}
					continue;
				}
				return solid;
			}
			return null;
		}
		return null;
	}

	public static double iimiS5SAEnV(object object_1, View view_0)
	{
		if (object_1 == null || view_0 == null)
		{
			return 0.0;
		}
		try
		{
			IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count > 0)
			{
				double num = 0.0;
				int num2 = 0;
				foreach (Curve item in centerlineCurves)
				{
					XYZ endPoint = item.GetEndPoint(0);
					XYZ endPoint2 = item.GetEndPoint(1);
					double num3 = (endPoint - view_0.Origin).DotProduct(view_0.RightDirection);
					double num4 = (endPoint - view_0.Origin).DotProduct(view_0.UpDirection);
					double num5 = (endPoint2 - view_0.Origin).DotProduct(view_0.RightDirection);
					double num6 = (endPoint2 - view_0.Origin).DotProduct(view_0.UpDirection);
					if (Math.Abs(num3 - num5) > Math.Abs(num4 - num6))
					{
						num += (num4 + num6) / 2.0;
						num2++;
					}
				}
				if (num2 <= 0)
				{
					return (centerlineCurves[0].Evaluate(0.5, normalized: true) - view_0.Origin).DotProduct(view_0.UpDirection);
				}
				return num / (double)num2;
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin).DotProduct(view_0.UpDirection);
			}
		}
		catch
		{
		}
		return 0.0;
	}

	public static int z1SiSuuBIgy(View view_0, List<Rebar> list_0, List<Rebar> list_1)
	{
		object obj;
		if (list_0 != null)
		{
			obj = list_0.Where((Rebar b) => b?.IsValidObject ?? false).ToList();
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<Rebar>();
		goto IL_002f;
		IL_0052:
		object obj2;
		List<Rebar> list = (List<Rebar>)obj2;
		List<Rebar> list2;
		if (list2.Any() || list.Any())
		{
			int val = 1;
			if (list2.Any() && list.Any())
			{
				val = 2;
			}
			try
			{
				List<double> list3 = (from b in list2.Concat(list).ToList()
					select iimiS5SAEnV(b, view_0) into v
					orderby v
					select v).ToList();
				if (list3.Any())
				{
					int num = 1;
					double num2 = list3[0];
					double num3 = 0.049212598425196846;
					for (int num4 = 1; num4 < list3.Count; num4++)
					{
						if (!(Math.Abs(list3[num4] - num2) <= num3))
						{
							num++;
							num2 = list3[num4];
						}
					}
					val = Math.Max(val, num);
				}
			}
			catch
			{
			}
			return Math.Max(1, Math.Min(val, 3));
		}
		return 1;
		IL_002f:
		list2 = (List<Rebar>)obj;
		if (list_1 != null)
		{
			obj2 = list_1.Where((Rebar b) => b?.IsValidObject ?? false).ToList();
			if (obj2 != null)
			{
				goto IL_0052;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<Rebar>();
		goto IL_0052;
	}

	internal static bool oeGOSeQHxbn1OOTBxwMt()
	{
		return l33hhPQH9JOekMMtEFa8 == null;
	}
}
