using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class BeamSupportDetector
{
	public class ep7I4DPllvFfIJZcn69R
	{
		public Reference rwwPlMLnT6p;

		public double U;

		public double V;

		private static object lHWlcs0HIOoqrCbop6XP;

		internal static bool vHebgp0HyJkkeGVfcXJ0()
		{
			return lHWlcs0HIOoqrCbop6XP == null;
		}
	}

	public class uAVXEiPl99mKdLoodxYF
	{
		[CompilerGenerated]
		private double J17PlxPMyEG;

		[CompilerGenerated]
		private double FPgPlm8bmxw;

		[CompilerGenerated]
		private XYZ iN3PljUjQC1;

		internal static object AxK53i0HWwQni2u46jks;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return J17PlxPMyEG;
			}
			[CompilerGenerated]
			set
			{
				J17PlxPMyEG = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return FPgPlm8bmxw;
			}
			[CompilerGenerated]
			set
			{
				FPgPlm8bmxw = value;
			}
		}

		public XYZ WorldPoint
		{
			[CompilerGenerated]
			get
			{
				return iN3PljUjQC1;
			}
			[CompilerGenerated]
			set
			{
				iN3PljUjQC1 = value;
			}
		}

		internal static bool knvhyk0H8Gbja3daQlw7()
		{
			return AxK53i0HWwQni2u46jks == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public Action<string> VPoPl3EUdSO;

		public double aBpPlZbXnRG;

		public double N9bPlPQNVM6;

		internal static _003C_003Ec__DisplayClass0_0 zCaQqo0HOeNUyWbXNsQd;

		internal void bjQPlNRBfyi(string msg)
		{
			VPoPl3EUdSO?.Invoke(msg);
		}

		internal bool kL1Plc28bef(SupportAnchorPoint a)
		{
			return Math.Abs(a.U - aBpPlZbXnRG) < 0.1;
		}

		internal bool F7wPlTQSf90(SupportAnchorPoint a)
		{
			return Math.Abs(a.U - N9bPlPQNVM6) < 0.1;
		}

		internal static bool u2uQXV0HqG2Jdm2PhlPP()
		{
			return zCaQqo0HOeNUyWbXNsQd == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Action<string> dbGPlvCw6Uo;

		internal static _003C_003Ec__DisplayClass10_0 rUQIsE0HAPwky8EKlMDZ;

		internal void M6fPlbmwPNL(string msg)
		{
			dbGPlvCw6Uo?.Invoke(msg);
		}

		internal static bool JY3ige0HFsYWrBbX5DOQ()
		{
			return rUQIsE0HAPwky8EKlMDZ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public Action<string> f9aPlGtscpj;

		internal static _003C_003Ec__DisplayClass18_0 aEkbCF0HddrhGUays8hh;

		internal void P4GPlBRBa0g(string msg)
		{
			f9aPlGtscpj?.Invoke(msg);
		}

		internal static bool lOHo6A0HpA4w3qKV4lWh()
		{
			return aEkbCF0HddrhGUays8hh == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Action<string> YISPl0Btygm;

		private static _003C_003Ec__DisplayClass1_0 YwvKDg0ULwDoqTgtDuhS;

		internal void kFyPlXt9uVf(string msg)
		{
			YISPl0Btygm?.Invoke(msg);
		}

		internal static bool t94pMV0UC3vokPHKTFSZ()
		{
			return YwvKDg0ULwDoqTgtDuhS == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public Action<string> rhtPl8UpFOV;

		public double aLqPl5jXPXc;

		public double sjFPlu8mX0R;

		public double SolPl1XLWVr;

		public HashSet<ElementId> Ak0Pl7IJud2;

		internal static _003C_003Ec__DisplayClass25_0 rHlOFp0U9B4Aj0EjLI2M;

		internal void hy9PlIb2M7I(string msg)
		{
			rhtPl8UpFOV?.Invoke(msg);
		}

		internal bool a5UPlyJ0wN0(SupportAnchorPoint a)
		{
			return Math.Abs(a.U - aLqPl5jXPXc) <= sjFPlu8mX0R;
		}

		internal bool uk0PlSievXx(SupportAnchorPoint a)
		{
			return Math.Abs(a.U - SolPl1XLWVr) <= sjFPlu8mX0R;
		}

		internal bool On4PlWSHAf5(Element e)
		{
			return !Ak0Pl7IJud2.Contains(e.Id);
		}

		internal static bool crQ9jT0UxQAKurOIZTcv()
		{
			return rHlOFp0U9B4Aj0EjLI2M == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public Action<string> Y24PlYqtIEH;

		internal static _003C_003Ec__DisplayClass6_0 KoEcHx0UDhWE2Xkc9gMD;

		internal void hsdPlFiDQwu(string msg)
		{
			Y24PlYqtIEH?.Invoke(msg);
		}

		internal static bool omrHfw0UbPBj5FeqTdBH()
		{
			return KoEcHx0UDhWE2Xkc9gMD == null;
		}
	}

	private static object l6qkAfwws5cARlGOwonn;

	public static List<SupportAnchorPoint> kmXUqNUD8IB(Document document_0, object object_1, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals38 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals38.VPoPl3EUdSO = action_0;
		List<SupportAnchorPoint> list = new List<SupportAnchorPoint>();
		CS_0024_003C_003E8__locals38.bjQPlNRBfyi("!!! VERIFICATION: NEW DLL LOADED (Precise Bounds Logic) !!!");
		BoundingBoxXYZ boundingBoxXYZ = tt6UqJ1sEAZ(list_0, object_1);
		CS_0024_003C_003E8__locals38.aBpPlZbXnRG = double.MaxValue;
		CS_0024_003C_003E8__locals38.N9bPlPQNVM6 = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			if (list_0 == null || !list_0.Any())
			{
				return list;
			}
			foreach (FamilyInstance item7 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item7).get_BoundingBox((View)object_1);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= CS_0024_003C_003E8__locals38.aBpPlZbXnRG))
					{
						CS_0024_003C_003E8__locals38.aBpPlZbXnRG = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals38.N9bPlPQNVM6)
					{
						CS_0024_003C_003E8__locals38.N9bPlPQNVM6 = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			CS_0024_003C_003E8__locals38.aBpPlZbXnRG = boundingBoxXYZ.Min.X;
			CS_0024_003C_003E8__locals38.N9bPlPQNVM6 = boundingBoxXYZ.Max.X;
		}
		if (CS_0024_003C_003E8__locals38.aBpPlZbXnRG != double.MaxValue)
		{
			CS_0024_003C_003E8__locals38.bjQPlNRBfyi($"Chain Range (Precise): MinU={CS_0024_003C_003E8__locals38.aBpPlZbXnRG:F2}, MaxU={CS_0024_003C_003E8__locals38.N9bPlPQNVM6:F2}");
			BoundingBoxXYZ boundingBoxXYZ3 = null;
			foreach (FamilyInstance item8 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item8).get_BoundingBox((View)null);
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
				CS_0024_003C_003E8__locals38.bjQPlNRBfyi("UnionBox is null. No Columns searched.");
			}
			else
			{
				CS_0024_003C_003E8__locals38.bjQPlNRBfyi($"Beam Chain UnionBox (Model): {boundingBoxXYZ3.Min} to {boundingBoxXYZ3.Max}");
				BoundingBoxXYZ boundingBoxXYZ5 = null;
				foreach (FamilyInstance item9 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ6 = ((Element)item9).get_BoundingBox((View)null);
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
				new List<Element>();
				if (boundingBoxXYZ5 == null)
				{
					CS_0024_003C_003E8__locals38.bjQPlNRBfyi("World Union Box is null. Cannot search for supports.");
				}
				else
				{
					XYZ xYZ = new XYZ(1.0, 1.0, 3.0);
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ5.Min - xYZ, boundingBoxXYZ5.Max + xYZ));
					LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
					{
						BuiltInCategory.OST_StructuralColumns,
						BuiltInCategory.OST_Columns,
						BuiltInCategory.OST_Walls
					}), filter);
					List<Element> list2 = new FilteredElementCollector(document_0, ((Element)object_1).Id).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
						.ToList();
					double num = CS_0024_003C_003E8__locals38.N9bPlPQNVM6 - CS_0024_003C_003E8__locals38.aBpPlZbXnRG;
					double num2 = 0.0032808398950131233;
					List<Tuple<Element, double, double, double>> list3 = new List<Tuple<Element, double, double, double>>();
					foreach (Element item10 in list2)
					{
						BoundingBoxXYZ boundingBoxXYZ7 = item10.get_BoundingBox((View)null);
						if (boundingBoxXYZ7 != null)
						{
							double num3 = double.MaxValue;
							double num4 = double.MinValue;
							XYZ[] array = new XYZ[8]
							{
								new XYZ(boundingBoxXYZ7.Min.X, boundingBoxXYZ7.Min.Y, boundingBoxXYZ7.Min.Z),
								new XYZ(boundingBoxXYZ7.Max.X, boundingBoxXYZ7.Min.Y, boundingBoxXYZ7.Min.Z),
								new XYZ(boundingBoxXYZ7.Min.X, boundingBoxXYZ7.Max.Y, boundingBoxXYZ7.Min.Z),
								new XYZ(boundingBoxXYZ7.Max.X, boundingBoxXYZ7.Max.Y, boundingBoxXYZ7.Min.Z),
								new XYZ(boundingBoxXYZ7.Min.X, boundingBoxXYZ7.Min.Y, boundingBoxXYZ7.Max.Z),
								new XYZ(boundingBoxXYZ7.Max.X, boundingBoxXYZ7.Min.Y, boundingBoxXYZ7.Max.Z),
								new XYZ(boundingBoxXYZ7.Min.X, boundingBoxXYZ7.Max.Y, boundingBoxXYZ7.Max.Z),
								new XYZ(boundingBoxXYZ7.Max.X, boundingBoxXYZ7.Max.Y, boundingBoxXYZ7.Max.Z)
							};
							for (int i = 0; i < array.Length; i++)
							{
								double num5 = (array[i] - ((View)object_1).Origin).DotProduct(((View)object_1).ViewDirection);
								if (!(num5 >= num3))
								{
									num3 = num5;
								}
								if (!(num5 <= num4))
								{
									num4 = num5;
								}
							}
							if (num3 > 300.0 * num2 || num4 < -300.0 * num2)
							{
								continue;
							}
						}
						hqrUq3LsLDT((View)object_1, item10, out var double_, out var double_2);
						double item = (double_ + double_2) / 2.0;
						if (((View)object_1).CropBoxActive && ((View)object_1).CropBox != null)
						{
							double num6 = ((View)object_1).CropBox.Min.X - 300.0 * num2;
							double num7 = ((View)object_1).CropBox.Max.X + 300.0 * num2;
							if (double_ > num7 || double_2 < num6)
							{
								continue;
							}
						}
						if (double_ > CS_0024_003C_003E8__locals38.N9bPlPQNVM6 + 100.0 * num2 || double_2 < CS_0024_003C_003E8__locals38.aBpPlZbXnRG - 100.0 * num2)
						{
							continue;
						}
						if (item10 is Wall wall)
						{
							if (wall.StructuralUsage == StructuralWallUsage.NonBearing)
							{
								continue;
							}
							if (wall.Location is LocationCurve locationCurve && Math.Abs((locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize().DotProduct(((View)object_1).RightDirection)) > 0.9)
							{
								double num8 = Math.Max(double_, CS_0024_003C_003E8__locals38.aBpPlZbXnRG);
								double num9 = Math.Min(double_2, CS_0024_003C_003E8__locals38.N9bPlPQNVM6) - num8;
								if (num > 0.001 && num9 > 0.8 * num)
								{
									continue;
								}
							}
						}
						list3.Add(new Tuple<Element, double, double, double>(item10, item, double_, double_2));
					}
					CS_0024_003C_003E8__locals38.bjQPlNRBfyi($"Found {list3.Count} candidate Supports (BeamPresentation2D logic).");
					double l9DPlRJ6i5k = 300.0 * num2;
					List<Tuple<double, double, double, Element>> list4 = new List<Tuple<double, double, double, Element>>();
					foreach (Tuple<Element, double, double, double> s in list3.OrderBy((Tuple<Element, double, double, double> x) => x.Item2))
					{
						Tuple<double, double, double, Element> tuple = list4.FirstOrDefault((Tuple<double, double, double, Element> g) => Math.Abs(g.Item1 - s.Item2) < l9DPlRJ6i5k);
						if (tuple != null)
						{
							int index = list4.IndexOf(tuple);
							double item2 = Math.Min(tuple.Item2, s.Item3);
							double item3 = Math.Max(tuple.Item3, s.Item4);
							list4[index] = new Tuple<double, double, double, Element>(tuple.Item1, item2, item3, tuple.Item4);
						}
						else
						{
							list4.Add(new Tuple<double, double, double, Element>(s.Item2, s.Item3, s.Item4, s.Item1));
						}
					}
					foreach (Tuple<double, double, double, Element> item11 in list4.OrderBy((Tuple<double, double, double, Element> g) => g.Item1))
					{
						double item4 = item11.Item2;
						double item5 = item11.Item3;
						Element item6 = item11.Item4;
						Reference reference = pmHUq7OG8tF(item6, (View)object_1, item4);
						Reference reference2 = pmHUq7OG8tF(item6, (View)object_1, item5);
						list.Add(new SupportAnchorPoint
						{
							U = item4,
							Reference = reference,
							fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(item4, 0.0, 0.0)),
							IsSupport = true,
							zwYUqxkfXqh = item6.Id
						});
						list.Add(new SupportAnchorPoint
						{
							U = item5,
							Reference = reference2,
							fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(item5, 0.0, 0.0)),
							IsSupport = true,
							zwYUqxkfXqh = item6.Id
						});
					}
				}
			}
			bool flag = list.Any((SupportAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals38.aBpPlZbXnRG) < 0.1);
			bool flag2 = list.Any((SupportAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals38.N9bPlPQNVM6) < 0.1);
			if (!flag)
			{
				Reference reference3 = P3oUqf11731((View)object_1, list_0, CS_0024_003C_003E8__locals38.aBpPlZbXnRG);
				if (reference3 == null)
				{
					reference3 = ACyUqOSGb0b(document_0, (View)object_1, CS_0024_003C_003E8__locals38.aBpPlZbXnRG, list_0);
				}
				list.Add(new SupportAnchorPoint
				{
					U = CS_0024_003C_003E8__locals38.aBpPlZbXnRG,
					Reference = reference3,
					fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(CS_0024_003C_003E8__locals38.aBpPlZbXnRG, 0.0, 0.0)),
					IsSupport = false
				});
				CS_0024_003C_003E8__locals38.bjQPlNRBfyi($"Added Fallback Anchor at Chain Start: U={CS_0024_003C_003E8__locals38.aBpPlZbXnRG:F2}, HasRef={reference3 != null}");
			}
			if (!flag2)
			{
				Reference reference4 = P3oUqf11731((View)object_1, list_0, CS_0024_003C_003E8__locals38.N9bPlPQNVM6);
				if (reference4 == null)
				{
					reference4 = ACyUqOSGb0b(document_0, (View)object_1, CS_0024_003C_003E8__locals38.N9bPlPQNVM6, list_0);
				}
				list.Add(new SupportAnchorPoint
				{
					U = CS_0024_003C_003E8__locals38.N9bPlPQNVM6,
					Reference = reference4,
					fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(CS_0024_003C_003E8__locals38.N9bPlPQNVM6, 0.0, 0.0)),
					IsSupport = false
				});
				CS_0024_003C_003E8__locals38.bjQPlNRBfyi($"Added Fallback Anchor at Chain End: U={CS_0024_003C_003E8__locals38.N9bPlPQNVM6:F2}, HasRef={reference4 != null}");
			}
			return (from a in list
				group a by Math.Round(a.U, 3) into g
				select g.First() into a
				orderby a.U
				select a).ToList();
		}
		return list;
	}

	public static List<SupportAnchorPoint> v4iUqccU378(Document document_0, object object_1, List<FamilyInstance> list_0, Action<string> action_0 = null, List<ElementId> list_1 = null)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.YISPl0Btygm = action_0;
		List<SupportAnchorPoint> list = new List<SupportAnchorPoint>();
		CS_0024_003C_003E8__locals4.kFyPlXt9uVf("!!! Foundation Anchor Detection Enabled (Enhanced) !!!");
		BoundingBoxXYZ boundingBoxXYZ = tt6UqJ1sEAZ(list_0, object_1);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			if (list_0 == null || !list_0.Any())
			{
				return list;
			}
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)object_1);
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
		if (num != double.MaxValue)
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
				XYZ xYZ = new XYZ(2.0, 2.0, 30.0);
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ3.Min - xYZ, boundingBoxXYZ3.Max + xYZ));
				LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory> { BuiltInCategory.OST_StructuralFoundation }), filter);
				List<Element> list2 = new FilteredElementCollector(document_0, ((Element)object_1).Id).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
					.ToList();
				Dictionary<ElementId, Element> dictionary = new Dictionary<ElementId, Element>();
				foreach (Element item3 in list2)
				{
					dictionary[item3.Id] = item3;
					if (!(item3 is FamilyInstance familyInstance))
					{
						continue;
					}
					ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
					if (subComponentIds != null)
					{
						foreach (ElementId item4 in subComponentIds)
						{
							Element element = document_0.GetElement(item4);
							if (element != null)
							{
								dictionary[element.Id] = element;
							}
						}
					}
					Element superComponent = familyInstance.SuperComponent;
					if (superComponent != null)
					{
						dictionary[superComponent.Id] = superComponent;
					}
				}
				CS_0024_003C_003E8__locals4.kFyPlXt9uVf($"Found {dictionary.Count} foundations (including nested/floors) in search area.");
				double z = boundingBoxXYZ3.Min.Z;
				double z2 = boundingBoxXYZ3.Max.Z;
				List<Element> list3 = new List<Element>();
				foreach (Element value in dictionary.Values)
				{
					BoundingBoxXYZ boundingBoxXYZ5 = value.get_BoundingBox((View)null);
					if (boundingBoxXYZ5 == null)
					{
						continue;
					}
					double z3 = boundingBoxXYZ5.Max.Z;
					double z4 = boundingBoxXYZ5.Min.Z;
					if (list_1 != null && list_1.Count > 0)
					{
						ElementId typeId = value.GetTypeId();
						if (typeId != ElementId.InvalidElementId && !list_1.Contains(typeId))
						{
							continue;
						}
					}
					if (z3 >= z - 2.0 && z4 <= z2 + 2.0)
					{
						list3.Add(value);
					}
				}
				List<SupportAnchorPoint> list4 = new List<SupportAnchorPoint>();
				foreach (Element item5 in list3)
				{
					List<ep7I4DPllvFfIJZcn69R> list5 = AFIUqPRXA7o(item5, (View)object_1, (string msg) =>
					{
						CS_0024_003C_003E8__locals4.YISPl0Btygm?.Invoke(msg);
					});
					if (!list5.Any())
					{
						BoundingBoxXYZ boundingBoxXYZ6 = item5.get_BoundingBox((View)object_1);
						if (boundingBoxXYZ6 != null)
						{
							double num3 = (boundingBoxXYZ6.Min.X + boundingBoxXYZ6.Max.X) / 2.0;
							if (num3 >= num - 2.0 && num3 <= num2 + 2.0 && boundingBoxXYZ6.Max.X - boundingBoxXYZ6.Min.X < 15.0)
							{
								list4.Add(new SupportAnchorPoint
								{
									U = num3,
									Reference = null,
									fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(num3, 0.0, 0.0)),
									IsSupport = true,
									zwYUqxkfXqh = item5.Id
								});
							}
						}
						continue;
					}
					foreach (ep7I4DPllvFfIJZcn69R item6 in list5)
					{
						if (item6.U >= num - 2.0 && item6.U <= num2 + 2.0)
						{
							list4.Add(new SupportAnchorPoint
							{
								U = item6.U,
								Reference = item6.rwwPlMLnT6p,
								fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(item6.U, 0.0, 0.0)),
								IsSupport = true,
								zwYUqxkfXqh = item5.Id
							});
						}
					}
				}
				List<SupportAnchorPoint> collection = (from a in list4
					orderby a.U
					group a by Math.Round(a.U, 1) into g
					select g.First()).ToList();
				list.AddRange(collection);
				return list.OrderBy((SupportAnchorPoint a) => a.U).ToList();
			}
			return list;
		}
		return list;
	}

	public static List<SupportAnchorPoint> Hu1UqT6E99r(Document document_0, object object_1, List<FamilyInstance> list_0)
	{
		List<SupportAnchorPoint> list = new List<SupportAnchorPoint>();
		double NEmPlglEekt = double.MaxValue;
		double QtTPla0Gvgc = double.MinValue;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)object_1);
			if (boundingBoxXYZ != null)
			{
				if (!(boundingBoxXYZ.Min.X >= NEmPlglEekt))
				{
					NEmPlglEekt = boundingBoxXYZ.Min.X;
				}
				if (boundingBoxXYZ.Max.X > QtTPla0Gvgc)
				{
					QtTPla0Gvgc = boundingBoxXYZ.Max.X;
				}
			}
		}
		BoundingBoxXYZ boundingBoxXYZ2 = null;
		foreach (FamilyInstance item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item2).get_BoundingBox((View)null);
			if (boundingBoxXYZ3 != null)
			{
				if (boundingBoxXYZ2 != null)
				{
					XYZ min = new XYZ(Math.Min(boundingBoxXYZ2.Min.X, boundingBoxXYZ3.Min.X), Math.Min(boundingBoxXYZ2.Min.Y, boundingBoxXYZ3.Min.Y), Math.Min(boundingBoxXYZ2.Min.Z, boundingBoxXYZ3.Min.Z));
					XYZ max = new XYZ(Math.Max(boundingBoxXYZ2.Max.X, boundingBoxXYZ3.Max.X), Math.Max(boundingBoxXYZ2.Max.Y, boundingBoxXYZ3.Max.Y), Math.Max(boundingBoxXYZ2.Max.Z, boundingBoxXYZ3.Max.Z));
					boundingBoxXYZ2.Min = min;
					boundingBoxXYZ2.Max = max;
				}
				else
				{
					boundingBoxXYZ2 = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ3.Min,
						Max = boundingBoxXYZ3.Max
					};
				}
			}
		}
		if (boundingBoxXYZ2 != null)
		{
			XYZ xYZ = new XYZ(1.0, 1.0, 20.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ2.Min - xYZ, boundingBoxXYZ2.Max + xYZ));
			LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns
			}), filter);
			foreach (Element QYCPlEZd9d1 in new FilteredElementCollector(document_0, ((Element)object_1).Id).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
				.ToList())
			{
				if (list_0.Any((FamilyInstance b) => b.Id == QYCPlEZd9d1.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ4 = QYCPlEZd9d1.get_BoundingBox((View)null);
				if (boundingBoxXYZ4 != null)
				{
					XYZ xyz_ = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
					double num = BKEUqX76Twd((View)object_1, xyz_);
					BoundingBoxXYZ boundingBoxXYZ5 = QYCPlEZd9d1.get_BoundingBox((View)object_1);
					if ((boundingBoxXYZ5 == null || !(boundingBoxXYZ5.Max.X - boundingBoxXYZ5.Min.X > 15.0)) && num >= NEmPlglEekt - 2.0 && num <= QtTPla0Gvgc + 2.0)
					{
						list.Add(new SupportAnchorPoint
						{
							U = num,
							Reference = null,
							fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(num, 0.0, 0.0))
						});
					}
				}
			}
		}
		bool flag = list.Any((SupportAnchorPoint a) => Math.Abs(a.U - NEmPlglEekt) < 2.0);
		bool flag2 = list.Any((SupportAnchorPoint a) => Math.Abs(a.U - QtTPla0Gvgc) < 2.0);
		if (!flag)
		{
			list.Add(new SupportAnchorPoint
			{
				U = NEmPlglEekt,
				Reference = null,
				fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(NEmPlglEekt, 0.0, 0.0))
			});
		}
		if (!flag2)
		{
			list.Add(new SupportAnchorPoint
			{
				U = QtTPla0Gvgc,
				Reference = null,
				fOJUq99JWaB = E12Uq0tT4pA((View)object_1, new XYZ(QtTPla0Gvgc, 0.0, 0.0))
			});
		}
		return (from a in list
			group a by Math.Round(a.U, 3) into g
			select g.First() into a
			orderby a.U
			select a).ToList();
	}

	public static void hqrUq3LsLDT(View view_0, Element element_0, out double double_0, out double double_1)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				e1eUqZ9ePpb(view_0, geometryElement, ref double_0, ref double_1);
			}
		}
		catch
		{
		}
		if (double_0 == double.MaxValue || double_1 == double.MinValue)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double_0 = boundingBoxXYZ.Min.X;
				double_1 = boundingBoxXYZ.Max.X;
			}
			else
			{
				double_0 = 0.0;
				double_1 = 0.0;
			}
		}
	}

	private static void e1eUqZ9ePpb(View view_0, object object_1, ref double double_0, ref double double_1)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						e1eUqZ9ePpb(view_0, instanceGeometry, ref double_0, ref double_1);
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				foreach (EdgeArray edgeLoop in face.EdgeLoops)
				{
					foreach (Edge item2 in edgeLoop)
					{
						XYZ endPoint = item2.AsCurve().GetEndPoint(0);
						double val = BKEUqX76Twd(view_0, endPoint);
						double_0 = Math.Min(double_0, val);
						double_1 = Math.Max(double_1, val);
					}
				}
			}
		}
	}

	public static List<ep7I4DPllvFfIJZcn69R> AFIUqPRXA7o(Element element_0, View view_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals12.Y24PlYqtIEH = action_0;
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
		try
		{
			CS_0024_003C_003E8__locals12.hsdPlFiDQwu($"[GetVRef] Checking Element {element_0.Id} ({element_0.Category.Name}). Strategy 1: View Geometry.");
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			rl8UqRelerv(element_0.get_Geometry(options), view_0, list, (string msg) =>
			{
				CS_0024_003C_003E8__locals12.Y24PlYqtIEH?.Invoke(msg);
			});
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals12.hsdPlFiDQwu("[GetVRef] Strat 1 Error: " + ex.Message);
		}
		if (list.Count == 0)
		{
			try
			{
				CS_0024_003C_003E8__locals12.hsdPlFiDQwu("[GetVRef] Strat 1 Failed (Count=0). Strategy 2: Model Geometry (Fine).");
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine
				};
				rl8UqRelerv(element_0.get_Geometry(options2), view_0, list, (string msg) =>
				{
					CS_0024_003C_003E8__locals12.Y24PlYqtIEH?.Invoke(msg);
				});
			}
			catch (Exception ex2)
			{
				CS_0024_003C_003E8__locals12.hsdPlFiDQwu("[GetVRef] Strat 2 Error: " + ex2.Message);
			}
		}
		if (list.Count == 0 || list.All((ep7I4DPllvFfIJZcn69R r) => r.rwwPlMLnT6p == null))
		{
			try
			{
				CS_0024_003C_003E8__locals12.hsdPlFiDQwu("[GetVRef] Strat 2 Failed. Strategy 3: Aggressive Search (IncludeNonVisibleObjects).");
				Options options3 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				rl8UqRelerv(element_0.get_Geometry(options3), view_0, list, (string msg) =>
				{
					CS_0024_003C_003E8__locals12.Y24PlYqtIEH?.Invoke(msg);
				});
				CS_0024_003C_003E8__locals12.hsdPlFiDQwu($"[GetVRef] Strat 3 Result: {list.Count} refs found.");
			}
			catch (Exception ex3)
			{
				CS_0024_003C_003E8__locals12.hsdPlFiDQwu("[GetVRef] Strat 3 Error: " + ex3.Message);
			}
		}
		CS_0024_003C_003E8__locals12.hsdPlFiDQwu($"[GetVRef] Final Result: {list.Count} references found.");
		return list;
	}

	private static void rl8UqRelerv(object object_1, View view_0, List<ep7I4DPllvFfIJZcn69R> list_0, Action<string> action_0)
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
						rl8UqRelerv(geometryInstance.GetInstanceGeometry(), view_0, list_0, action_0);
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
								double M0GPlpb8J2j = BKEUqX76Twd(view_0, planarFace.Origin);
								if (!list_0.Any((ep7I4DPllvFfIJZcn69R r) => Math.Abs(r.U - M0GPlpb8J2j) < 0.01))
								{
									list_0.Add(new ep7I4DPllvFfIJZcn69R
									{
										rwwPlMLnT6p = planarFace.Reference,
										U = M0GPlpb8J2j
									});
									action_0?.Invoke($"Added Face Ref at U={M0GPlpb8J2j:F2} (Dot={num:F3})");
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

	public static BoundingBoxXYZ tt6UqJ1sEAZ(List<FamilyInstance> list_0, object object_1)
	{
		double num = double.MinValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		bool flag = false;
		XYZ origin = ((View)object_1).Origin;
		XYZ rightDirection = ((View)object_1).RightDirection;
		XYZ upDirection = ((View)object_1).UpDirection;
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
					Solid solid = (from s in geometryElement.OfType<Solid>()
						orderby s.Volume descending
						select s).FirstOrDefault();
					if (solid != null)
					{
						foreach (Edge edge in solid.Edges)
						{
							foreach (XYZ item2 in edge.AsCurve().Tessellate())
							{
								XYZ xYZ = item2 - origin;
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
						flag2 = true;
					}
				}
			}
			catch
			{
			}
			if (!flag2)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)object_1);
				if (boundingBoxXYZ != null)
				{
					if (!(boundingBoxXYZ.Max.X <= num))
					{
						num = boundingBoxXYZ.Max.X;
					}
					if (!(boundingBoxXYZ.Min.X >= num2))
					{
						num2 = boundingBoxXYZ.Min.X;
					}
					if (!(boundingBoxXYZ.Max.Y <= num3))
					{
						num3 = boundingBoxXYZ.Max.Y;
					}
					if (!(boundingBoxXYZ.Min.Y >= num4))
					{
						num4 = boundingBoxXYZ.Min.Y;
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
			try
			{
				object obj2;
				if (object_1 != null)
				{
					obj2 = ((Element)object_1).Document;
					if (obj2 != null)
					{
						goto IL_0254;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = list_0.FirstOrDefault()?.Document;
				goto IL_0254;
				IL_0254:
				Document document = (Document)obj2;
				if (document != null)
				{
					foreach (FamilyInstance item3 in list_0)
					{
						foreach (ElementId joinedElement in JoinGeometryUtils.GetJoinedElements(document, item3))
						{
							Element element = document.GetElement(joinedElement);
							FamilyInstance tCwPlzdSTg0 = element as FamilyInstance;
							if (tCwPlzdSTg0 == null || tCwPlzdSTg0.Category == null || tCwPlzdSTg0.Category.Id.Value != -2001320L || list_0.Any((FamilyInstance bm) => bm.Id == tCwPlzdSTg0.Id))
							{
								continue;
							}
							Options options2 = new Options
							{
								ComputeReferences = true
							};
							GeometryElement geometryElement2 = ((Element)tCwPlzdSTg0).get_Geometry(options2);
							if (!(geometryElement2 != null))
							{
								continue;
							}
							Solid solid2 = (from s in geometryElement2.OfType<Solid>()
								orderby s.Volume descending
								select s).FirstOrDefault();
							if (!(solid2 != null))
							{
								continue;
							}
							foreach (Edge edge2 in solid2.Edges)
							{
								foreach (XYZ item4 in edge2.AsCurve().Tessellate())
								{
									double num7 = (item4 - origin).DotProduct(rightDirection);
									if (num7 < num2 && Math.Abs(num7 - num2) < 2.5)
									{
										num2 = num7;
									}
									if (num7 > num && Math.Abs(num7 - num) < 2.5)
									{
										num = num7;
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			return new BoundingBoxXYZ
			{
				Min = new XYZ(num2, num4, 0.0),
				Max = new XYZ(num, num3, 0.0)
			};
		}
		return null;
	}

	public static List<ep7I4DPllvFfIJZcn69R> PJHUqDD5ltk(View view_0, Element element_0)
	{
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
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
							list.Add(new ep7I4DPllvFfIJZcn69R
							{
								rwwPlMLnT6p = planarFace.Reference,
								U = BKEUqX76Twd(view_0, planarFace.Origin)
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

	public static List<ep7I4DPllvFfIJZcn69R> iaCUqbaX6Bd(View view_0, object object_1, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals17.dbGPlvCw6Uo = action_0;
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
		try
		{
			try
			{
				if (((Rebar)object_1).IsRebarShapeDriven())
				{
					foreach (Curve item in ((Rebar)object_1).GetShapeDrivenAccessor().ComputeDrivingCurves())
					{
						if (JOuUqvWhgid(item, view_0))
						{
							_ = item.Reference;
						}
					}
				}
			}
			catch (Exception ex)
			{
				CS_0024_003C_003E8__locals17.M6fPlbmwPNL("[GetBarEndRefs] Strat0 (DrivingCurves) Error: " + ex.Message);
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
					oITUqw8GgY3(item2, view_0, list, (string msg) =>
					{
						CS_0024_003C_003E8__locals17.dbGPlvCw6Uo?.Invoke(msg);
					});
				}
			}
			CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy1(View) found {list.Count} refs");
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
						oITUqw8GgY3(item3, view_0, list, (string msg) =>
						{
							CS_0024_003C_003E8__locals17.dbGPlvCw6Uo?.Invoke(msg);
						});
					}
				}
				CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy2(Fine) found {list.Count} refs");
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
								list.Add(new ep7I4DPllvFfIJZcn69R
								{
									rwwPlMLnT6p = planarFace.Reference,
									U = BKEUqX76Twd(view_0, planarFace.Origin)
								});
							}
						}
					}
				}
				CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Strategy3(SolidFaces) found {list.Count} refs");
			}
			if (!list.Any())
			{
				try
				{
					IList<Subelement> subelements = ((Element)object_1).GetSubelements();
					if (subelements != null && subelements.Count > 0)
					{
						CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Has {subelements.Count} subelements (Rebar Set)");
						Subelement subelement = subelements.FirstOrDefault();
						Subelement subelement2 = subelements.LastOrDefault();
						if (subelement != null)
						{
							GeometryObject geometryObject = subelement.GetGeometryObject(view_0);
							if (geometryObject != null)
							{
								oKUUqhaJ3DM(geometryObject, view_0, list, (string msg) =>
								{
									CS_0024_003C_003E8__locals17.dbGPlvCw6Uo?.Invoke(msg);
								});
							}
						}
						if (subelement2 != null && subelements.Count > 1)
						{
							GeometryObject geometryObject2 = subelement2.GetGeometryObject(view_0);
							if (geometryObject2 != null)
							{
								oKUUqhaJ3DM(geometryObject2, view_0, list, (string msg) =>
								{
									CS_0024_003C_003E8__locals17.dbGPlvCw6Uo?.Invoke(msg);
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
									double num = BKEUqX76Twd(view_0, endPoint);
									double u = BKEUqX76Twd(view_0, endPoint2);
									XYZ xyz_ = curve.Evaluate(0.5, normalized: true);
									XYZ xyz_2 = curve2.Evaluate(0.5, normalized: true);
									double num2 = n1gUq5Hh7ru(view_0, xyz_);
									double v = n1gUq5Hh7ru(view_0, xyz_2);
									list.Add(new ep7I4DPllvFfIJZcn69R
									{
										rwwPlMLnT6p = null,
										U = num,
										V = num2
									});
									list.Add(new ep7I4DPllvFfIJZcn69R
									{
										rwwPlMLnT6p = null,
										U = u,
										V = v
									});
									CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Strat4b(BarPos) U={num:F2}, V={num2:F2}");
								}
							}
							catch (Exception ex2)
							{
								CS_0024_003C_003E8__locals17.M6fPlbmwPNL("[GetBarEndRefs] Strat4b Error: " + ex2.Message);
							}
						}
					}
				}
				catch (Exception ex3)
				{
					CS_0024_003C_003E8__locals17.M6fPlbmwPNL("[GetBarEndRefs] Strat4 Error: " + ex3.Message);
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
					List<ep7I4DPllvFfIJZcn69R> list2 = new List<ep7I4DPllvFfIJZcn69R>();
					GeometryElement object_2 = ((Element)object_1).get_Geometry(options4);
					ysZUqBQ2f1X(object_2, view_0, x, list2);
					ysZUqBQ2f1X(object_2, view_0, x2, list2);
					if (!list2.Any())
					{
						XYZ xyz_3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						double num3 = n1gUq5Hh7ru(view_0, xyz_3);
						list.Add(new ep7I4DPllvFfIJZcn69R
						{
							rwwPlMLnT6p = null,
							U = x,
							V = num3
						});
						list.Add(new ep7I4DPllvFfIJZcn69R
						{
							rwwPlMLnT6p = null,
							U = x2,
							V = num3
						});
						CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Strat5 (BBox Fallback) added NULL refs at {x:F2}/{x2:F2}, V={num3:F2}");
					}
					else
					{
						list.AddRange(list2);
						CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Strat5 (BBox Match) found {list2.Count} refs at BBox extremities.");
					}
				}
			}
			list = (from r in list
				group r by Math.Round(r.U, 3) into g
				select g.FirstOrDefault((ep7I4DPllvFfIJZcn69R ep7I4DPllvFfIJZcn69R2) => ep7I4DPllvFfIJZcn69R2.rwwPlMLnT6p != null) ?? g.First()).ToList();
			int value = Enumerable.Count(list, (ep7I4DPllvFfIJZcn69R r) => r.rwwPlMLnT6p != null);
			CS_0024_003C_003E8__locals17.M6fPlbmwPNL($"[GetBarEndRefs] Rebar {((Element)object_1).Id}: Final Total={list.Count}, ValidRefs={value}");
		}
		catch (Exception ex4)
		{
			CS_0024_003C_003E8__locals17.M6fPlbmwPNL("[GetBarEndRefs] Error: " + ex4.Message);
		}
		return list;
	}

	private static bool JOuUqvWhgid(Curve curve_0, View view_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ xYZ = (curve_0.GetEndPoint(1) - endPoint).Normalize();
		if (!(Math.Abs(xYZ.DotProduct(view_0.UpDirection)) <= 0.8))
		{
			return true;
		}
		return Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) > 0.8;
	}

	private static void ysZUqBQ2f1X(object object_1, View view_0, double double_0, List<ep7I4DPllvFfIJZcn69R> list_0)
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
						if (JOuUqvWhgid(curve, view_0) && edge.Reference != null)
						{
							double num = BKEUqX76Twd(view_0, curve.Evaluate(0.5, normalized: true));
							if (Math.Abs(num - double_0) < 0.2)
							{
								list_0.Add(new ep7I4DPllvFfIJZcn69R
								{
									rwwPlMLnT6p = edge.Reference,
									U = num
								});
							}
						}
					}
				}
				else
				{
					ysZUqBQ2f1X(geometryInstance.GetInstanceGeometry(), view_0, double_0, list_0);
				}
			}
			else if (JOuUqvWhgid(line, view_0) && line.Reference != null)
			{
				double num2 = BKEUqX76Twd(view_0, line.Evaluate(0.5, normalized: true));
				if (Math.Abs(num2 - double_0) < 0.2)
				{
					list_0.Add(new ep7I4DPllvFfIJZcn69R
					{
						rwwPlMLnT6p = line.Reference,
						U = num2
					});
				}
			}
		}
	}

	public static List<ep7I4DPllvFfIJZcn69R> u2pUqGUPLyl(View view_0, Element element_0)
	{
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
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
							list.Add(new ep7I4DPllvFfIJZcn69R
							{
								rwwPlMLnT6p = planarFace.Reference,
								U = BKEUqX76Twd(view_0, planarFace.Origin)
							});
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void oKUUqhaJ3DM(object object_1, View view_0, List<ep7I4DPllvFfIJZcn69R> list_0, Action<string> action_0)
	{
		if (!(object_1 is GeometryElement geometryElement))
		{
			oITUqw8GgY3(object_1, view_0, list_0, action_0);
			return;
		}
		foreach (GeometryObject item in geometryElement)
		{
			oITUqw8GgY3(item, view_0, list_0, action_0);
		}
	}

	private static void oITUqw8GgY3(object object_1, View view_0, List<ep7I4DPllvFfIJZcn69R> list_0, Action<string> action_0)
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
						oITUqw8GgY3(item, view_0, list_0, action_0);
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
					double u = BKEUqX76Twd(view_0, xyz_);
					list_0.Add(new ep7I4DPllvFfIJZcn69R
					{
						rwwPlMLnT6p = reference,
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
				double num = BKEUqX76Twd(view_0, endPoint2);
				double num2 = BKEUqX76Twd(view_0, endPoint3);
				double u2 = (num + num2) / 2.0;
				list_0.Add(new ep7I4DPllvFfIJZcn69R
				{
					rwwPlMLnT6p = reference2,
					U = u2
				});
			}
		}
	}

	public static List<ep7I4DPllvFfIJZcn69R> Y1iUqQM8SdH(View view_0, Element element_0)
	{
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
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
					j2UUq6FOGAb(item, view_0, list);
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
						j2UUq6FOGAb(item2, view_0, list);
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
								list.Add(new ep7I4DPllvFfIJZcn69R
								{
									rwwPlMLnT6p = planarFace.Reference,
									U = BKEUqX76Twd(view_0, planarFace.Origin)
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
					list.Add(new ep7I4DPllvFfIJZcn69R
					{
						rwwPlMLnT6p = null,
						U = x
					});
					if (Math.Abs(x2 - x) > 0.1)
					{
						list.Add(new ep7I4DPllvFfIJZcn69R
						{
							rwwPlMLnT6p = null,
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

	private static void j2UUq6FOGAb(object object_1, View view_0, List<ep7I4DPllvFfIJZcn69R> list_0)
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
						j2UUq6FOGAb(item, view_0, list_0);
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
					double u = BKEUqX76Twd(view_0, xyz_);
					list_0.Add(new ep7I4DPllvFfIJZcn69R
					{
						rwwPlMLnT6p = reference,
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
				double u2 = BKEUqX76Twd(view_0, xyz_2);
				list_0.Add(new ep7I4DPllvFfIJZcn69R
				{
					rwwPlMLnT6p = reference2,
					U = u2
				});
			}
		}
	}

	public static List<ep7I4DPllvFfIJZcn69R> mHNUqrlwW1g(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals11.f9aPlGtscpj = action_0;
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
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
			CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars] Beam ZRange: Bot={num2:F2}, Mid={num3:F2}, Top={num:F2}");
			double YtwPlwA7mQs = ((list_1 != null && list_1.Any()) ? list_1.Min((SupportAnchorPoint a) => a.U) : double.MinValue);
			double KtBPlQTb5lW = ((list_1 != null && list_1.Any()) ? list_1.Max((SupportAnchorPoint a) => a.U) : double.MaxValue);
			CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars] Support zone filter: firstAnchorU={YtwPlwA7mQs:F2}, lastAnchorU={KtBPlQTb5lW:F2}, tol={1.5:F2}");
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			foreach (FamilyInstance beam in list_0)
			{
				List<Rebar> list2 = (from Rebar r in new FilteredElementCollector(document_0).OfClass(typeof(Rebar))
					where r.GetHostId() == beam.Id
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
						if (!(xYZ.Z < num3) || !(xYZ.Z >= num2 - 1.0))
						{
							continue;
						}
						num5++;
						XYZ endPoint = curve.GetEndPoint(0);
						XYZ endPoint2 = curve.GetEndPoint(1);
						double num7 = BKEUqX76Twd(view_0, endPoint);
						double num8 = BKEUqX76Twd(view_0, endPoint2);
						double num9 = n1gUq5Hh7ru(view_0, xYZ);
						CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars] Rebar {item2.Id}: 1 curve, Z={xYZ.Z:F2}, StartU={num7:F2}, EndU={num8:F2}, V={num9:F2}");
						List<ep7I4DPllvFfIJZcn69R> list3 = iaCUqbaX6Bd(view_0, item2, (string msg) =>
						{
							CS_0024_003C_003E8__locals11.f9aPlGtscpj?.Invoke(msg);
						});
						bool flag = !(Math.Abs(num7 - YtwPlwA7mQs) > 1.5) || Math.Abs(num7 - KtBPlQTb5lW) <= 1.5;
						bool flag2 = !(Math.Abs(num8 - YtwPlwA7mQs) > 1.5) || Math.Abs(num8 - KtBPlQTb5lW) <= 1.5;
						CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars] Rebar {item2.Id}: startInSupport={flag}, endInSupport={flag2}");
						if (!list3.Any((ep7I4DPllvFfIJZcn69R r) => r.rwwPlMLnT6p != null))
						{
							if (!flag)
							{
								list.Add(new ep7I4DPllvFfIJZcn69R
								{
									rwwPlMLnT6p = null,
									U = num7,
									V = num9
								});
								num6++;
							}
							if (!flag2)
							{
								list.Add(new ep7I4DPllvFfIJZcn69R
								{
									rwwPlMLnT6p = null,
									U = num8,
									V = num9
								});
								num6++;
							}
							CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars]   -> Fallback: AddStart={!flag}, AddEnd={!flag2}, V={num9:F2}");
						}
						else
						{
							List<ep7I4DPllvFfIJZcn69R> list4 = list3.Where((ep7I4DPllvFfIJZcn69R r) => !(Math.Abs(r.U - YtwPlwA7mQs) <= 1.5) && Math.Abs(r.U - KtBPlQTb5lW) > 1.5).ToList();
							list.AddRange(list4);
							num6 += list4.Count;
							CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars]   -> Used {list4.Count}/{list3.Count} Valid References (filtered support zones)");
						}
					}
					catch (Exception ex)
					{
						CS_0024_003C_003E8__locals11.P4GPlBRBa0g("[AdditionalBottomBars] Error processing rebar: " + ex.Message);
					}
				}
			}
			CS_0024_003C_003E8__locals11.P4GPlBRBa0g($"[AdditionalBottomBars] Summary: Total={num4}, InBottomHalf={num5}, WithRefs={num6}, ResultCount={list.Count}");
		}
		catch (Exception ex2)
		{
			CS_0024_003C_003E8__locals11.P4GPlBRBa0g("[AdditionalBottomBars] Error: " + ex2.Message);
		}
		return (from r in list
			group r by Math.Round(r.U, 3) into g
			select g.FirstOrDefault((ep7I4DPllvFfIJZcn69R r) => r.rwwPlMLnT6p != null) ?? g.First() into r
			orderby r.U
			select r).ToList();
	}

	public static double BKEUqX76Twd(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	public static XYZ E12Uq0tT4pA(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	public static List<ep7I4DPllvFfIJZcn69R> wGcUq2VTdxD(Document document_0, object object_1, double double_0, double double_1)
	{
		List<ep7I4DPllvFfIJZcn69R> list = new List<ep7I4DPllvFfIJZcn69R>();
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
				double num = BKEUqX76Twd((View)object_1, xyz_);
				double num2 = 2.0;
				if (num >= double_0 - num2 && num <= double_1 + num2)
				{
					Reference reference = new Reference(item);
					if (reference != null)
					{
						list.Add(new ep7I4DPllvFfIJZcn69R
						{
							rwwPlMLnT6p = reference,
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

	public static Reference P3oUqf11731(View view_0, List<FamilyInstance> list_0, double double_0)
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
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(view_0.RightDirection)) > 0.9 && !(Math.Abs(BKEUqX76Twd(view_0, planarFace.Origin) - double_0) >= 0.1))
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

	public static List<uAVXEiPl99mKdLoodxYF> G0VUqIelFC8(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		List<uAVXEiPl99mKdLoodxYF> list = new List<uAVXEiPl99mKdLoodxYF>();
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				if (!(boundingBoxXYZ.Min.X >= num))
				{
					num = boundingBoxXYZ.Min.X;
				}
				if (boundingBoxXYZ.Max.X > num2)
				{
					num2 = boundingBoxXYZ.Max.X;
				}
			}
		}
		BoundingBoxXYZ boundingBoxXYZ2 = null;
		foreach (FamilyInstance item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item2).get_BoundingBox((View)null);
			if (boundingBoxXYZ3 != null)
			{
				if (boundingBoxXYZ2 != null)
				{
					XYZ min = new XYZ(Math.Min(boundingBoxXYZ2.Min.X, boundingBoxXYZ3.Min.X), Math.Min(boundingBoxXYZ2.Min.Y, boundingBoxXYZ3.Min.Y), Math.Min(boundingBoxXYZ2.Min.Z, boundingBoxXYZ3.Min.Z));
					XYZ max = new XYZ(Math.Max(boundingBoxXYZ2.Max.X, boundingBoxXYZ3.Max.X), Math.Max(boundingBoxXYZ2.Max.Y, boundingBoxXYZ3.Max.Y), Math.Max(boundingBoxXYZ2.Max.Z, boundingBoxXYZ3.Max.Z));
					boundingBoxXYZ2.Min = min;
					boundingBoxXYZ2.Max = max;
				}
				else
				{
					boundingBoxXYZ2 = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ3.Min,
						Max = boundingBoxXYZ3.Max
					};
				}
			}
		}
		if (boundingBoxXYZ2 != null)
		{
			XYZ xYZ = new XYZ(1.0, 1.0, 20.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ2.Min - xYZ, boundingBoxXYZ2.Max + xYZ));
			LogicalAndFilter filter2 = new LogicalAndFilter(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns
			}), filter);
			foreach (Element YKNPlft81Ns in new FilteredElementCollector(document_0).WherePasses(filter2).WhereElementIsNotElementType().ToElements()
				.ToList())
			{
				if (list_0.Any((FamilyInstance b) => b.Id == YKNPlft81Ns.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ4 = YKNPlft81Ns.get_BoundingBox((View)null);
				if (boundingBoxXYZ4 == null)
				{
					continue;
				}
				XYZ xyz_ = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
				double num3 = BKEUqX76Twd(view_0, xyz_);
				BoundingBoxXYZ boundingBoxXYZ5 = YKNPlft81Ns.get_BoundingBox(view_0);
				if ((boundingBoxXYZ5 == null || !(boundingBoxXYZ5.Max.X - boundingBoxXYZ5.Min.X > 2.5)) && num3 >= num - 2.0 && num3 <= num2 + 2.0)
				{
					double width = 1.31;
					if (boundingBoxXYZ5 != null)
					{
						width = boundingBoxXYZ5.Max.X - boundingBoxXYZ5.Min.X;
					}
					list.Add(new uAVXEiPl99mKdLoodxYF
					{
						U = num3,
						Width = width,
						WorldPoint = E12Uq0tT4pA(view_0, new XYZ(num3, 0.0, 0.0))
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

	public static List<SupportAnchorPoint> BrRUqyxOtpT(Document document_0, object object_1, List<FamilyInstance> list_0, Action<string> action_0 = null)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals21 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals21.rhtPl8UpFOV = action_0;
		List<SupportAnchorPoint> list = new List<SupportAnchorPoint>();
		if (list_0 == null || !list_0.Any())
		{
			return list;
		}
		BoundingBoxXYZ boundingBoxXYZ = tt6UqJ1sEAZ(list_0, object_1);
		CS_0024_003C_003E8__locals21.aLqPl5jXPXc = double.MaxValue;
		CS_0024_003C_003E8__locals21.SolPl1XLWVr = double.MinValue;
		if (boundingBoxXYZ == null)
		{
			foreach (FamilyInstance item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)object_1);
				if (boundingBoxXYZ2 != null)
				{
					if (!(boundingBoxXYZ2.Min.X >= CS_0024_003C_003E8__locals21.aLqPl5jXPXc))
					{
						CS_0024_003C_003E8__locals21.aLqPl5jXPXc = boundingBoxXYZ2.Min.X;
					}
					if (boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals21.SolPl1XLWVr)
					{
						CS_0024_003C_003E8__locals21.SolPl1XLWVr = boundingBoxXYZ2.Max.X;
					}
				}
			}
		}
		else
		{
			CS_0024_003C_003E8__locals21.aLqPl5jXPXc = boundingBoxXYZ.Min.X;
			CS_0024_003C_003E8__locals21.SolPl1XLWVr = boundingBoxXYZ.Max.X;
		}
		if (CS_0024_003C_003E8__locals21.aLqPl5jXPXc <= CS_0024_003C_003E8__locals21.SolPl1XLWVr)
		{
			List<SupportAnchorPoint> source = kmXUqNUD8IB(document_0, object_1, list_0);
			CS_0024_003C_003E8__locals21.sjFPlu8mX0R = 0.9842519685039369;
			source.Any((SupportAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals21.aLqPl5jXPXc) <= CS_0024_003C_003E8__locals21.sjFPlu8mX0R);
			source.Any((SupportAnchorPoint a) => Math.Abs(a.U - CS_0024_003C_003E8__locals21.SolPl1XLWVr) <= CS_0024_003C_003E8__locals21.sjFPlu8mX0R);
			CS_0024_003C_003E8__locals21.Ak0Pl7IJud2 = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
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
				List<FamilyInstance> list2 = (from e in new FilteredElementCollector(document_0, ((Element)object_1).Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter).WhereElementIsNotElementType()
					where !CS_0024_003C_003E8__locals21.Ak0Pl7IJud2.Contains(e.Id)
					select e).Cast<FamilyInstance>().ToList();
				CS_0024_003C_003E8__locals21.hy9PlIb2M7I($"Found {list2.Count} candidate support beams.");
				foreach (FamilyInstance item3 in list_0)
				{
					double num = 0.0;
					double num2 = 0.0;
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
						num = parameter.AsDouble();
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
						num2 = parameter2.AsDouble();
					}
					if (!(num >= 0.001) || num2 < 0.001)
					{
						Solid solid = WBvUqueJReO(item3);
						if (solid != null)
						{
							solid.GetBoundingBox();
							num = 0.0;
							num2 = 0.0;
						}
					}
					foreach (FamilyInstance item4 in list2)
					{
						if (!a3qUqSivTWv(item3, item4))
						{
							continue;
						}
						double num3 = 0.0;
						double num4 = 0.0;
						Element element3 = document_0.GetElement(item4.GetTypeId());
						Parameter parameter3 = ((Element)item4).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						if (parameter3 != null && !(parameter3.AsDouble() < 0.001))
						{
							goto IL_048d;
						}
						object obj;
						if (element3 != null)
						{
							obj = element3.LookupParameter("b");
							if (obj != null)
							{
								goto IL_0539;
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
								goto IL_0539;
							}
						}
						else
						{
							obj = null;
						}
						obj = element3?.LookupParameter("B");
						goto IL_0539;
						IL_04c9:
						Parameter parameter4;
						if (parameter4 != null)
						{
							num4 = parameter4.AsDouble();
						}
						bool flag = false;
						if ((!(num >= 0.001) && !(num2 >= 0.001)) || (!(num3 >= 0.001) && num4 < 0.001) || ((!(num <= 0.0) && num3 >= num - 0.01) | (!(num2 <= 0.0) && num4 >= num2 - 0.01)))
						{
							Q4GUqWOMErO((View)object_1, item4, CS_0024_003C_003E8__locals21.aLqPl5jXPXc, CS_0024_003C_003E8__locals21.SolPl1XLWVr, list);
						}
						continue;
						IL_04c7:
						object obj2;
						parameter4 = (Parameter)obj2;
						goto IL_04c9;
						IL_0539:
						parameter3 = (Parameter)obj;
						goto IL_048d;
						IL_048d:
						if (parameter3 != null)
						{
							num3 = parameter3.AsDouble();
						}
						parameter4 = ((Element)item4).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
						if (parameter4 == null || parameter4.AsDouble() < 0.001)
						{
							if (element3 != null)
							{
								obj2 = element3.LookupParameter("h");
								if (obj2 != null)
								{
									goto IL_04c7;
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
									goto IL_04c7;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = element3?.LookupParameter("H");
							goto IL_04c7;
						}
						goto IL_04c9;
					}
				}
				return (from a in list
					group a by Math.Round(a.U, 3) into g
					select g.OrderByDescending((SupportAnchorPoint x) => x.Reference != null).First() into a
					orderby a.U
					select a).ToList();
			}
			return list;
		}
		return list;
	}

	private static bool a3qUqSivTWv(Element element_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
		{
			return false;
		}
		bool num = !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X) && boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X;
		bool flag = !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y) && boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y;
		bool flag2 = !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z) && boundingBoxXYZ.Max.Z >= boundingBoxXYZ2.Min.Z;
		return num & flag & flag2;
	}

	private static void Q4GUqWOMErO(View view_0, Element element_0, double double_0, double double_1, List<SupportAnchorPoint> list_0)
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
					double num = WhCUq8wDMsg(view_0, planarFace2);
					if (num >= double_0 - 1.0 && num <= double_1 + 1.0)
					{
						list_0.Add(new SupportAnchorPoint
						{
							U = num,
							Reference = planarFace2.Reference,
							fOJUq99JWaB = E12Uq0tT4pA(view_0, new XYZ(num, 0.0, 0.0)),
							IsSupport = true,
							zwYUqxkfXqh = element_0.Id
						});
					}
				}
			}
		}
	}

	private static double WhCUq8wDMsg(View view_0, object object_1)
	{
		try
		{
			Mesh mesh = ((Face)object_1).Triangulate();
			if (mesh != null && mesh.Vertices.Count > 0)
			{
				return BKEUqX76Twd(view_0, mesh.Vertices[0]);
			}
		}
		catch
		{
		}
		return BKEUqX76Twd(view_0, ((PlanarFace)object_1).Origin);
	}

	private static double n1gUq5Hh7ru(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.UpDirection);
	}

	private static Solid WBvUqueJReO(Element element_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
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

	public static List<FamilyInstance> oeJUq1BkpOZ(Document document_0, View view_0)
	{
		if (view_0 == null || document_0 == null)
		{
			return new List<FamilyInstance>();
		}
		List<FamilyInstance> list = new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.ToList();
		XYZ rightDirection = view_0.RightDirection;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ origin = view_0.Origin;
		List<(FamilyInstance, double)> list2 = new List<(FamilyInstance, double)>();
		foreach (FamilyInstance item2 in list)
		{
			if (!(item2.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
			{
				continue;
			}
			Line line = locationCurve.Curve as Line;
			if (line == null || Math.Abs(line.Direction.DotProduct(rightDirection)) < 0.98)
			{
				continue;
			}
			double num = 0.0;
			Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter == null || !(parameter.AsDouble() > 0.0))
			{
				Element element = document_0.GetElement(item2.GetTypeId());
				if (element != null)
				{
					parameter = element.LookupParameter("b") ?? element.LookupParameter("Width") ?? element.LookupParameter("Bề rộng");
					if (parameter != null)
					{
						num = parameter.AsDouble();
					}
				}
			}
			else
			{
				num = parameter.AsDouble();
			}
			if (num <= 0.0)
			{
				num = 1.0;
			}
			double num2 = (line.GetEndPoint(0) - origin).DotProduct(viewDirection);
			double num3 = num / 2.0 - 0.049212598425196846;
			double num4 = 0.0;
			double val = Math.Abs(num2 - num3);
			double val2 = Math.Abs(num2 - num4);
			double item = Math.Min(val, val2);
			list2.Add((item2, item));
		}
		if (list2.Count != 0)
		{
			double jsGPlkvMGTq = list2.Min(((FamilyInstance Beam, double Dist) x) => x.Dist);
			return list2.Where(((FamilyInstance Beam, double Dist) x) => Math.Abs(x.Dist - jsGPlkvMGTq) < 0.5).Select(((FamilyInstance Beam, double Dist) x) => x.Beam).ToList()
				.OrderBy((FamilyInstance b) =>
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)b).get_BoundingBox(view_0);
					return (boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0);
				})
				.ToList();
		}
		return new List<FamilyInstance>();
	}

	public static Reference pmHUq7OG8tF(Element element_0, View view_0, double double_0, double double_1 = 1.0)
	{
		if (element_0 == null)
		{
			return null;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			Reference result = null;
			double num = double.MaxValue;
			XYZ rightDirection = view_0.RightDirection;
			{
				foreach (GeometryObject item in geometryElement)
				{
					Solid solid = item as Solid;
					if (solid == null && item is GeometryInstance geometryInstance)
					{
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						solid = (((object)instanceGeometry != null) ? instanceGeometry.OfType<Solid>().FirstOrDefault() : null);
					}
					if (solid == null || solid.Volume <= 0.0)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(rightDirection)) > 0.8)
						{
							double num2 = Math.Abs((planarFace.Origin - view_0.Origin).DotProduct(rightDirection) - double_0);
							if (num2 < double_1 && num2 < num)
							{
								num = num2;
								result = planarFace.Reference;
							}
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	public static Reference ACyUqOSGb0b(Document document_0, View view_0, double double_0, List<FamilyInstance> list_0)
	{
		try
		{
			double num = 0.0;
			BoundingBoxXYZ boundingBoxXYZ = tt6UqJ1sEAZ(list_0, view_0);
			if (boundingBoxXYZ != null)
			{
				num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			}
			double num2 = 125.0 / 762.0;
			XYZ endpoint = E12Uq0tT4pA(view_0, new XYZ(double_0, num - num2, 0.0));
			XYZ endpoint2 = E12Uq0tT4pA(view_0, new XYZ(double_0, num + num2, 0.0));
			Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			return detailCurve.GeometryCurve.Reference;
		}
		catch
		{
			return null;
		}
	}

	internal static bool dTVuEGwwHSkYCWrlWD4G()
	{
		return l6qkAfwws5cARlGOwonn == null;
	}
}
