using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class AutoCrankRebarHelper
{
	private class fqABAtRofGfgdbKr1j27
	{
		[CompilerGenerated]
		private ElementId ijdRoIfo8J2;

		[CompilerGenerated]
		private XYZ a9ORoyUXY43;

		[CompilerGenerated]
		private TagOrientation oUvRoS0SkcB;

		[CompilerGenerated]
		private bool CLkRoWjXNrP;

		[CompilerGenerated]
		private XYZ lHiRo84NsBP;

		private static object BtDATW26iixinF47pRuT;

		public ElementId TypeId
		{
			[CompilerGenerated]
			get
			{
				return ijdRoIfo8J2;
			}
			[CompilerGenerated]
			set
			{
				ijdRoIfo8J2 = value;
			}
		}

		public XYZ HeadPosition
		{
			[CompilerGenerated]
			get
			{
				return a9ORoyUXY43;
			}
			[CompilerGenerated]
			set
			{
				a9ORoyUXY43 = value;
			}
		}

		public TagOrientation Orientation
		{
			[CompilerGenerated]
			get
			{
				return oUvRoS0SkcB;
			}
			[CompilerGenerated]
			set
			{
				oUvRoS0SkcB = value;
			}
		}

		public bool HasLeader
		{
			[CompilerGenerated]
			get
			{
				return CLkRoWjXNrP;
			}
			[CompilerGenerated]
			set
			{
				CLkRoWjXNrP = value;
			}
		}

		public XYZ LeaderEnd
		{
			[CompilerGenerated]
			get
			{
				return lHiRo84NsBP;
			}
			[CompilerGenerated]
			set
			{
				lHiRo84NsBP = value;
			}
		}

		internal static bool nHeLRl26eV6ZQeWWFAoK()
		{
			return BtDATW26iixinF47pRuT == null;
		}
	}

	private class YMVgLXRo5EhetBI0GeC5
	{
		[CompilerGenerated]
		private double G1VRousgxxp;

		[CompilerGenerated]
		private double WfIRo1tcAje;

		[CompilerGenerated]
		private double XdERo7aoOjA;

		[CompilerGenerated]
		private XYZ QTKRoOy95Eo;

		internal static object BsRpey26MRkHUIpIl6Tv;

		public double Parameter
		{
			[CompilerGenerated]
			get
			{
				return G1VRousgxxp;
			}
			[CompilerGenerated]
			set
			{
				G1VRousgxxp = value;
			}
		}

		public double Z
		{
			[CompilerGenerated]
			get
			{
				return WfIRo1tcAje;
			}
			[CompilerGenerated]
			set
			{
				WfIRo1tcAje = value;
			}
		}

		public double BottomZ
		{
			[CompilerGenerated]
			get
			{
				return XdERo7aoOjA;
			}
			[CompilerGenerated]
			set
			{
				XdERo7aoOjA = value;
			}
		}

		public XYZ Position
		{
			[CompilerGenerated]
			get
			{
				return QTKRoOy95Eo;
			}
			[CompilerGenerated]
			set
			{
				QTKRoOy95Eo = value;
			}
		}

		internal static bool kh6knQ269o75h8GfinFP()
		{
			return BsRpey26MRkHUIpIl6Tv == null;
		}
	}

	private class qkyZSKRoqIs2vDjJkWYs
	{
		[CompilerGenerated]
		private double RUNRog4bR8L;

		[CompilerGenerated]
		private double KgbRoaDykd3;

		[CompilerGenerated]
		private double Xu2RoKa9DWW;

		[CompilerGenerated]
		private bool nRmRoExVMGo;

		private static object Frhvs526mDOxC1HXGcvF;

		public double StartParam
		{
			[CompilerGenerated]
			get
			{
				return RUNRog4bR8L;
			}
			[CompilerGenerated]
			set
			{
				RUNRog4bR8L = value;
			}
		}

		public double StartZ
		{
			[CompilerGenerated]
			get
			{
				return KgbRoaDykd3;
			}
			[CompilerGenerated]
			set
			{
				KgbRoaDykd3 = value;
			}
		}

		public double EndZ
		{
			[CompilerGenerated]
			get
			{
				return Xu2RoKa9DWW;
			}
			[CompilerGenerated]
			set
			{
				Xu2RoKa9DWW = value;
			}
		}

		public bool IsDropDown
		{
			[CompilerGenerated]
			get
			{
				return nRmRoExVMGo;
			}
			[CompilerGenerated]
			set
			{
				nRmRoExVMGo = value;
			}
		}

		internal static bool Uyce5W26jq7gSyLeLup2()
		{
			return Frhvs526mDOxC1HXGcvF == null;
		}
	}

	internal static object qUZMHOQifJEfh64sif4M;

	public static Tuple<bool, string> ExlidMOqZoK(Document document_0, View view_0, object object_1, List<Element> list_0)
	{
		try
		{
			if (list_0 == null || list_0.Count == 0)
			{
				return new Tuple<bool, string>(item1: false, "Lỗi: Không có Sàn/Dầm nào được chọn làm cơ sở.");
			}
			List<Solid> list = NKridmKlfxZ(list_0);
			if (list.Count != 0)
			{
				IList<Curve> list2 = ((Rebar)object_1).GetShapeDrivenAccessor().ComputeDrivingCurves();
				if (list2 == null || list2.Count == 0)
				{
					return new Tuple<bool, string>(item1: false, "Lỗi: Không thể lấy đường Line của thanh thép (ComputeDrivingCurves failed).");
				}
				Line line = null;
				double num = 0.0;
				foreach (Curve item in list2)
				{
					if (item is Line line2 && line2.Length > num)
					{
						num = line2.Length;
						line = line2;
					}
				}
				if (!(line == null))
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ source = (endPoint2 - endPoint).Normalize();
					endPoint.DistanceTo(endPoint2);
					XYZ basisZ = XYZ.BasisZ;
					double num2 = 0.0;
					try
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_1).GetShapeDrivenAccessor();
						basisZ = shapeDrivenAccessor.Normal;
						num2 = shapeDrivenAccessor.ArrayLength;
					}
					catch
					{
						basisZ = XYZ.BasisZ.CrossProduct(source).Normalize();
					}
					if (!(num2 >= 0.001))
					{
						num2 = 0.001;
					}
					Element element = document_0.GetElement(((Rebar)object_1).GetHostId());
					RebarBarType barType = document_0.GetElement(((Element)object_1).GetTypeId()) as RebarBarType;
					List<fqABAtRofGfgdbKr1j27> list_1 = frgidcTRkm0(document_0, ((Element)object_1).Id);
					List<YMVgLXRo5EhetBI0GeC5> list3 = Kemid9AOBRH(endPoint, endPoint2, list);
					if (list3.Count >= 2)
					{
						List<Curve> list4 = n1QidxjObK7(endPoint, endPoint2, list3);
						if (list4.Count != 1)
						{
							List<Curve> list5 = new List<Curve>();
							double z = list4.First().GetEndPoint(0).Z - endPoint.Z;
							double z2 = list4.Last().GetEndPoint(1).Z - endPoint2.Z;
							foreach (Curve item2 in list2)
							{
								if (Math.Abs(item2.Length - line.Length) >= 1E-06)
								{
									XYZ endPoint3 = item2.GetEndPoint(0);
									XYZ endPoint4 = item2.GetEndPoint(1);
									double num3 = Math.Min(endPoint3.DistanceTo(endPoint), endPoint4.DistanceTo(endPoint));
									double num4 = Math.Min(endPoint3.DistanceTo(endPoint2), endPoint4.DistanceTo(endPoint2));
									XYZ xYZ = ((num3 >= num4) ? new XYZ(0.0, 0.0, z2) : new XYZ(0.0, 0.0, z));
									if (xYZ.IsZeroLength())
									{
										list5.Add(item2);
										continue;
									}
									Transform transform = Transform.CreateTranslation(xYZ);
									list5.Add(item2.CreateTransformed(transform));
								}
								else
								{
									list5.AddRange(list4);
								}
							}
							RebarHookType startHook = clVidjFn3Ev(document_0, (Rebar)object_1, 0);
							RebarHookType endHook = clVidjFn3Ev(document_0, (Rebar)object_1, 1);
							HTRebarHookOrientation startHookOrient = HTRebarHookOrientation.Right;
							HTRebarHookOrientation endHookOrient = HTRebarHookOrientation.Right;
							RebarStyle style = RebarStyle.Standard;
							RebarLayoutRule layoutRule = ((Rebar)object_1).LayoutRule;
							double spacing = 0.0;
							int numberOfBarPositions = 0;
							bool flag = true;
							if (!(Math.Abs(basisZ.Z) <= 0.5))
							{
								basisZ = (endPoint2 - endPoint).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
								if (basisZ.IsZeroLength())
								{
									basisZ = XYZ.BasisX;
								}
							}
							if (layoutRule == RebarLayoutRule.MaximumSpacing || layoutRule == RebarLayoutRule.FixedNumber || layoutRule == RebarLayoutRule.NumberWithSpacing)
							{
								try
								{
									spacing = ((Rebar)object_1).MaxSpacing;
								}
								catch
								{
								}
								try
								{
									numberOfBarPositions = ((Rebar)object_1).Quantity;
								}
								catch
								{
								}
							}
							bool flag2 = true;
							bool flag3 = true;
							string text = "";
							try
							{
								flag2 = ((Rebar)object_1).IncludeFirstBar;
								flag3 = ((Rebar)object_1).IncludeLastBar;
							}
							catch
							{
							}
							BoundingBoxXYZ boundingBoxXYZ = null;
							try
							{
								boundingBoxXYZ = ((Element)object_1).get_BoundingBox(view_0);
							}
							catch
							{
							}
							document_0.Delete(((Element)object_1).Id);
							Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, style, barType, startHook, endHook, element, basisZ, list5, startHookOrient, endHookOrient, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar == null)
							{
								string text2 = "";
								foreach (Curve item3 in list5)
								{
									XYZ endPoint5 = item3.GetEndPoint(0);
									XYZ endPoint6 = item3.GetEndPoint(1);
									text2 += $"({endPoint5.X:F3}, {endPoint5.Y:F3}, {endPoint5.Z:F3}) -> ({endPoint6.X:F3}, {endPoint6.Y:F3}, {endPoint6.Z:F3})\n";
								}
								return new Tuple<bool, string>(item1: false, "Lỗi: API tạo thép mới thất bại.\nChi tiết curves:\n" + text2);
							}
							RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
							XYZ normal = shapeDrivenAccessor2.Normal;
							if (boundingBoxXYZ != null)
							{
								XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
								XYZ endPoint7 = list2.First().GetEndPoint(0);
								flag = (xYZ2 - endPoint7).DotProduct(normal) > 0.0;
							}
							text = $"NV:({normal.X:F2},{normal.Y:F2},{normal.Z:F2}) NS:{flag} F:{flag2} L:{flag3}";
							switch (layoutRule)
							{
							case RebarLayoutRule.MaximumSpacing:
								shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(spacing, num2, flag, flag2, flag3);
								break;
							case RebarLayoutRule.FixedNumber:
								shapeDrivenAccessor2.SetLayoutAsFixedNumber(numberOfBarPositions, num2, flag, flag2, flag3);
								break;
							case RebarLayoutRule.NumberWithSpacing:
								shapeDrivenAccessor2.SetLayoutAsNumberWithSpacing(numberOfBarPositions, spacing, flag, flag2, flag3);
								break;
							}
							vUTidTP4RhB(document_0, view_0, rebar.Id, list_1);
							return new Tuple<bool, string>(item1: true, "SUCCESS - " + text);
						}
						return new Tuple<bool, string>(item1: false, "Lỗi: Không phát hiện chênh lệch cao độ sàn (Dz > 5mm) trên đường rải thép.");
					}
					return new Tuple<bool, string>(item1: false, $"Lỗi: Raycast thất bại. Chỉ tìm thấy {list3.Count} điểm trên mặt sàn.");
				}
				return new Tuple<bool, string>(item1: false, "Lỗi: Không tìm thấy đoạn thẳng chính của thép.");
			}
			return new Tuple<bool, string>(item1: false, "Lỗi: Không tìm thấy khối hình học (Solid) hợp lệ từ các Sàn/Dầm đã chọn.");
		}
		catch (Exception ex)
		{
			string text3 = ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
			return new Tuple<bool, string>(item1: false, "Lỗi Exception: " + text3);
		}
	}

	private static List<YMVgLXRo5EhetBI0GeC5> Kemid9AOBRH(XYZ xyz_0, XYZ xyz_1, List<Solid> list_0)
	{
		List<YMVgLXRo5EhetBI0GeC5> list = new List<YMVgLXRo5EhetBI0GeC5>();
		double num = xyz_0.DistanceTo(xyz_1);
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		int num2 = (int)(num / (125.0 / 762.0));
		if (num2 < 2)
		{
			num2 = 2;
		}
		for (int i = 0; i <= num2; i++)
		{
			double num3 = (double)i / (double)num2;
			XYZ xYZ2 = xyz_0 + xYZ * num * num3;
			XYZ endpoint = new XYZ(xYZ2.X, xYZ2.Y, xyz_0.Z + 10.0);
			XYZ endpoint2 = new XYZ(xYZ2.X, xYZ2.Y, xyz_0.Z - 10.0);
			Line curve = Line.CreateBound(endpoint, endpoint2);
			double num4 = double.MinValue;
			double num5 = double.MaxValue;
			bool flag = false;
			foreach (Solid item in list_0)
			{
				SolidCurveIntersection solidCurveIntersection = item.IntersectWithCurve(curve, new SolidCurveIntersectionOptions());
				if (solidCurveIntersection.SegmentCount > 0)
				{
					for (int j = 0; j < solidCurveIntersection.SegmentCount; j++)
					{
						Curve curveSegment = solidCurveIntersection.GetCurveSegment(j);
						double z = curveSegment.GetEndPoint(0).Z;
						double z2 = curveSegment.GetEndPoint(1).Z;
						num4 = Math.Max(num4, Math.Max(z, z2));
						num5 = Math.Min(num5, Math.Min(z, z2));
						flag = true;
					}
				}
			}
			if (flag)
			{
				list.Add(new YMVgLXRo5EhetBI0GeC5
				{
					Parameter = num * num3,
					Z = num4,
					BottomZ = num5,
					Position = new XYZ(xYZ2.X, xYZ2.Y, num4)
				});
			}
		}
		return list;
	}

	private static List<Curve> n1QidxjObK7(XYZ xyz_0, XYZ xyz_1, List<YMVgLXRo5EhetBI0GeC5> list_0)
	{
		List<Curve> list = new List<Curve>();
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		double iIvRooi8E4E = xyz_0.Z;
		double num = 0.016404199475065617;
		List<qkyZSKRoqIs2vDjJkWYs> list2 = new List<qkyZSKRoqIs2vDjJkWYs>();
		double num2 = list_0.OrderBy((YMVgLXRo5EhetBI0GeC5 p) => Math.Abs(p.Z - iIvRooi8E4E)).First().Z - iIvRooi8E4E;
		double num3 = list_0[0].Z - num2;
		for (int num4 = 1; num4 < list_0.Count; num4++)
		{
			double num5 = list_0[num4].Z - num2;
			if (!(Math.Abs(num3 - num5) <= num))
			{
				list2.Add(new qkyZSKRoqIs2vDjJkWYs
				{
					StartParam = list_0[num4 - 1].Parameter,
					StartZ = num3,
					EndZ = num5
				});
				num3 = num5;
			}
		}
		if (list2.Count != 0)
		{
			double num6 = 6.0;
			XYZ xYZ2 = new XYZ(xyz_0.X, xyz_0.Y, list_0[0].Z - num2);
			double num7 = xyz_0.DistanceTo(xyz_1);
			foreach (qkyZSKRoqIs2vDjJkWYs item in list2)
			{
				double num8 = Math.Abs(item.StartZ - item.EndZ) * num6;
				bool flag = item.EndZ < item.StartZ;
				double num9 = 125.0 / 762.0;
				double startParam = item.StartParam;
				startParam = (flag ? (item.StartParam - num8) : (item.StartParam + num9));
				double val = xYZ2.DistanceTo(new XYZ(xyz_0.X, xyz_0.Y, xYZ2.Z));
				startParam = Math.Max(startParam, val);
				if (!(startParam + num8 > num7))
				{
					XYZ xYZ3 = xyz_0 + xYZ * startParam;
					xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, xYZ2.Z);
					if (xYZ2.DistanceTo(xYZ3) <= 0.003)
					{
						xYZ3 = xYZ2;
					}
					else if ((xYZ3 - xYZ2).DotProduct(xYZ) <= 0.001)
					{
						xYZ3 = xYZ2;
					}
					else
					{
						list.Add(Line.CreateBound(xYZ2, xYZ3));
					}
					double num10 = startParam + num8;
					XYZ xYZ4 = xyz_0 + xYZ * num10;
					xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, item.EndZ);
					if (xYZ3.DistanceTo(xYZ4) > 0.003)
					{
						list.Add(Line.CreateBound(xYZ3, xYZ4));
						xYZ2 = xYZ4;
					}
				}
			}
			XYZ xYZ5 = new XYZ(xyz_1.X, xyz_1.Y, xYZ2.Z);
			if (xYZ2.DistanceTo(xYZ5) <= 0.003)
			{
				if (list.Count > 0)
				{
					Curve curve = list.Last();
					list.RemoveAt(list.Count - 1);
					XYZ endPoint = curve.GetEndPoint(0);
					if (endPoint.DistanceTo(xYZ5) > 0.003)
					{
						list.Add(Line.CreateBound(endPoint, xYZ5));
					}
				}
			}
			else if ((xYZ5 - xYZ2).DotProduct(xYZ) > 0.001)
			{
				list.Add(Line.CreateBound(xYZ2, xYZ5));
			}
			return list;
		}
		list.Add(Line.CreateBound(xyz_0, xyz_1));
		return list;
	}

	private static List<Solid> NKridmKlfxZ(List<Element> list_0)
	{
		List<Solid> list = new List<Solid>();
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		foreach (Element item in list_0)
		{
			GeometryElement geometryElement = item.get_Geometry(options);
			if (!(geometryElement != null))
			{
				continue;
			}
			foreach (GeometryObject item2 in geometryElement)
			{
				if (!(item2 is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 0.0))
				{
					if (!(item2 is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item3 in geometryInstance.GetInstanceGeometry())
					{
						if (item3 is Solid solid2 && solid2.Faces.Size > 0 && solid2.Volume > 0.0)
						{
							list.Add(solid2);
						}
					}
				}
				else
				{
					list.Add(solid);
				}
			}
		}
		return list;
	}

	private static RebarHookType clVidjFn3Ev(Document document_0, Rebar rebar_0, int int_0)
	{
		ElementId hookTypeId = rebar_0.GetHookTypeId(int_0);
		if (hookTypeId == ElementId.InvalidElementId)
		{
			return null;
		}
		return document_0.GetElement(hookTypeId) as RebarHookType;
	}

	private static List<fqABAtRofGfgdbKr1j27> frgidcTRkm0(Document document_0, object object_1)
	{
		List<fqABAtRofGfgdbKr1j27> list = new List<fqABAtRofGfgdbKr1j27>();
		foreach (IndependentTag item in new FilteredElementCollector(document_0).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
		{
			if (item.GetTaggedLocalElementIds().Contains((ElementId)object_1))
			{
				list.Add(new fqABAtRofGfgdbKr1j27
				{
					TypeId = item.GetTypeId(),
					HeadPosition = item.TagHeadPosition,
					Orientation = item.TagOrientation,
					HasLeader = item.HasLeader,
					LeaderEnd = ((!item.HasLeader) ? XYZ.Zero : item.GetLeaderEnd(item.GetTaggedReferences().First()))
				});
			}
		}
		return list;
	}

	private static void vUTidTP4RhB(Document document_0, Element element_0, ElementId elementId_0, List<fqABAtRofGfgdbKr1j27> list_0)
	{
		if (!(document_0.GetElement(elementId_0) is Rebar element))
		{
			return;
		}
		Reference reference = new Reference(element);
		foreach (fqABAtRofGfgdbKr1j27 item in list_0)
		{
			try
			{
				IndependentTag independentTag = IndependentTag.Create(document_0, item.TypeId, element_0.Id, reference, item.HasLeader, item.Orientation, item.HeadPosition);
				if (item.HasLeader)
				{
					independentTag.SetLeaderEnd(reference, item.LeaderEnd);
				}
			}
			catch
			{
			}
		}
	}

	internal static bool Ncnrh1QiIX6o2I9VoDLa()
	{
		return qUZMHOQifJEfh64sif4M == null;
	}
}
