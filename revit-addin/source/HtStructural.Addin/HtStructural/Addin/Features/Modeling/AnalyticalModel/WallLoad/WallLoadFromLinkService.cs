#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

using Parameter = Autodesk.Revit.DB.Parameter;

using Wall = Autodesk.Revit.DB.Wall;

internal class WallLoadFromLinkService
{
	private class EPBcNuDNItuo4Q9qypSA
	{
		[CompilerGenerated]
		private XYZ mkqDNy38ZXi;

		[CompilerGenerated]
		private XYZ PhFDNSuwthj;

		[CompilerGenerated]
		private double sSWDNWIOOZT;

		[CompilerGenerated]
		private ElementId RJlDN8u7UqR;

		[CompilerGenerated]
		private double n6uDN5TojDx;

		[CompilerGenerated]
		private double hkyDNuEggRj;

		[CompilerGenerated]
		private double j47DN1ayjcK;

		[CompilerGenerated]
		private XYZ GMADN7AZyAb;

		internal static object yxYgxofSqFq6bWdVN2bs;

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return mkqDNy38ZXi;
			}
			[CompilerGenerated]
			set
			{
				mkqDNy38ZXi = value;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return PhFDNSuwthj;
			}
			[CompilerGenerated]
			set
			{
				PhFDNSuwthj = value;
			}
		}

		public double LoadInternal
		{
			[CompilerGenerated]
			get
			{
				return sSWDNWIOOZT;
			}
			[CompilerGenerated]
			set
			{
				sSWDNWIOOZT = value;
			}
		}

		public ElementId HostId
		{
			[CompilerGenerated]
			get
			{
				return RJlDN8u7UqR;
			}
			[CompilerGenerated]
			set
			{
				RJlDN8u7UqR = value;
			}
		}

		public double A
		{
			[CompilerGenerated]
			get
			{
				return n6uDN5TojDx;
			}
			[CompilerGenerated]
			set
			{
				n6uDN5TojDx = value;
			}
		}

		public double B
		{
			[CompilerGenerated]
			get
			{
				return hkyDNuEggRj;
			}
			[CompilerGenerated]
			set
			{
				hkyDNuEggRj = value;
			}
		}

		public double C
		{
			[CompilerGenerated]
			get
			{
				return j47DN1ayjcK;
			}
			[CompilerGenerated]
			set
			{
				j47DN1ayjcK = value;
			}
		}

		public XYZ Dir
		{
			[CompilerGenerated]
			get
			{
				return GMADN7AZyAb;
			}
			[CompilerGenerated]
			set
			{
				GMADN7AZyAb = value;
			}
		}

		internal static bool gOY4UVfSgEQRqWhq3XZy()
		{
			return yxYgxofSqFq6bWdVN2bs == null;
		}
	}

	private class HEmNUpDNOMfVmVIsLKph : IComparable<HEmNUpDNOMfVmVIsLKph>
	{
		[CompilerGenerated]
		private double HewDNqkRaSe;

		[CompilerGenerated]
		private double MLeDNgqwMx7;

		[CompilerGenerated]
		private bool rcsDNaBhZSc;

		[CompilerGenerated]
		private int dIJDNKl0vhp;

		[CompilerGenerated]
		private bool VJdDNEKx3JE;

		private static object UyNUDHfSKbAx3IgE7EvJ;

		public double T
		{
			[CompilerGenerated]
			get
			{
				return HewDNqkRaSe;
			}
			[CompilerGenerated]
			set
			{
				HewDNqkRaSe = value;
			}
		}

		public double LoadInternal
		{
			[CompilerGenerated]
			get
			{
				return MLeDNgqwMx7;
			}
			[CompilerGenerated]
			set
			{
				MLeDNgqwMx7 = value;
			}
		}

		public bool IsStart
		{
			[CompilerGenerated]
			get
			{
				return rcsDNaBhZSc;
			}
			[CompilerGenerated]
			set
			{
				rcsDNaBhZSc = value;
			}
		}

		public int SegmentId
		{
			[CompilerGenerated]
			get
			{
				return dIJDNKl0vhp;
			}
			[CompilerGenerated]
			set
			{
				dIJDNKl0vhp = value;
			}
		}

		public bool IsFakeEvent
		{
			[CompilerGenerated]
			get
			{
				return VJdDNEKx3JE;
			}
			[CompilerGenerated]
			set
			{
				VJdDNEKx3JE = value;
			}
		}

		public int CompareTo(HEmNUpDNOMfVmVIsLKph other)
		{
			int num = T.CompareTo(other.T);
			if (num == 0)
			{
				if (IsStart || !other.IsStart)
				{
					if (!IsStart || other.IsStart)
					{
						return 0;
					}
					return 1;
				}
				return -1;
			}
			return num;
		}

		internal static bool ALYXZtfSEVFNgibhxOw5()
		{
			return UyNUDHfSKbAx3IgE7EvJ == null;
		}
	}

	private readonly Document KcX9bAlt7Cj;

	private static object QBmmMpQd3tCnQSC0gvnO;

	public WallLoadFromLinkService(Document document_1)
	{
		KcX9bAlt7Cj = document_1;
	}

	public static double tQg9bfPCYXb(Document document_1)
	{
		return ProjectElevationHelper.Oq0nth7DVaj(document_1);
	}

	public List<WallTypeLoadConfig> DIR9bIqh9mj(RevitLinkInstance revitLinkInstance_0, List<ElementId> list_0)
	{
		List<WallTypeLoadConfig> list = new List<WallTypeLoadConfig>();
		Document linkDocument = revitLinkInstance_0.GetLinkDocument();
		if (linkDocument != null)
		{
			Transform totalTransform = revitLinkInstance_0.GetTotalTransform();
			double num = ProjectElevationHelper.Oq0nth7DVaj(KcX9bAlt7Cj);
			List<double> list2 = new List<double>();
			if (list_0 != null)
			{
				foreach (ElementId item in list_0)
				{
					if (KcX9bAlt7Cj.GetElement(item) is Level level)
					{
						list2.Add(level.Elevation);
					}
				}
			}
			int elementCount = new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(Level)).GetElementCount();
			bool flag = list_0 == null || list_0.Count == 0 || list_0.Count >= elementCount;
			List<Wall> list3 = new FilteredElementCollector(linkDocument).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
				.Cast<Wall>()
				.ToList();
			List<Wall> list4 = new List<Wall>();
			double RRsDNk33fNc = UnitUtils.ConvertToInternalUnits(600.0, UnitTypeId.Millimeters);
			foreach (Wall item2 in list3)
			{
				if (item2.WallType.Kind != WallKind.Basic)
				{
					continue;
				}
				if (!flag)
				{
					double W1fDNFt1KI4 = 0.0;
					if (!(item2.Location is LocationCurve locationCurve))
					{
						double num2 = hUb9bOa1a6j(item2, linkDocument);
						W1fDNFt1KI4 = num2 + totalTransform.Origin.Z - num;
					}
					else
					{
						XYZ xYZ = totalTransform.OfPoint(locationCurve.Curve.GetEndPoint(0));
						XYZ xYZ2 = totalTransform.OfPoint(locationCurve.Curve.GetEndPoint(1));
						W1fDNFt1KI4 = (xYZ.Z + xYZ2.Z) / 2.0 - num;
					}
					if (list2.Any((double hostElev) => Math.Abs(W1fDNFt1KI4 - hostElev) < RRsDNk33fNc))
					{
						list4.Add(item2);
					}
				}
				else
				{
					list4.Add(item2);
				}
			}
			{
				foreach (IGrouping<string, Wall> item3 in from w in list4
					group w by w.WallType.Name into g
					orderby g.Key
					select g)
				{
					double num3 = UnitUtils.ConvertFromInternalUnits(I8G9bkWCcmR(item3.First().WallType), UnitTypeId.Millimeters);
					if (num3 < 50.0)
					{
						continue;
					}
					double num4 = 0.0;
					foreach (Wall item4 in item3)
					{
						Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
						if (parameter != null)
						{
							num4 += UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
						}
					}
					if (item3.Count() > 0)
					{
						num4 /= (double)item3.Count();
					}
					list.Add(new WallTypeLoadConfig
					{
						WallTypeName = item3.Key,
						Thickness = Math.Round(num3, 0),
						DefaultHeight = Math.Round(num4, 0),
						Count = item3.Count()
					});
				}
				return list;
			}
		}
		return list;
	}

	public List<WallOnBeamItem> sg79bygtW0A(RevitLinkInstance revitLinkInstance_0, List<ElementId> list_0, List<WallTypeLoadConfig> list_1, bool bool_0, double double_0, double double_1, double double_2)
	{
		List<WallOnBeamItem> list = new List<WallOnBeamItem>();
		Document linkDocument = revitLinkInstance_0.GetLinkDocument();
		if (linkDocument != null)
		{
			Transform totalTransform = revitLinkInstance_0.GetTotalTransform();
			double num = ProjectElevationHelper.Oq0nth7DVaj(KcX9bAlt7Cj);
			List<double> list2 = new List<double>();
			foreach (ElementId item5 in list_0)
			{
				if (KcX9bAlt7Cj.GetElement(item5) is Level level)
				{
					list2.Add(level.Elevation);
				}
			}
			List<Level> list3 = (from Level l in new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			List<Wall> list4 = new FilteredElementCollector(linkDocument).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
				.Cast<Wall>()
				.ToList();
			List<FamilyInstance> list5 = new FilteredElementCollector(linkDocument).WhereElementIsNotElementType().WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_Doors), new ElementCategoryFilter(BuiltInCategory.OST_Windows))).OfClass(typeof(FamilyInstance))
				.Cast<FamilyInstance>()
				.ToList();
			List<Wall> list6 = (from Wall w in new FilteredElementCollector(linkDocument).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
				where w.WallType.Kind == WallKind.Curtain
				select w).ToList();
			UnitUtils.ConvertToInternalUnits(500.0, UnitTypeId.Millimeters);
			Dictionary<string, WallTypeLoadConfig> dictionary = list_1.Where((WallTypeLoadConfig c) => c.IsChecked).ToDictionary((WallTypeLoadConfig c) => c.WallTypeName, (WallTypeLoadConfig c) => c);
			{
				foreach (Wall item6 in list4)
				{
					if (item6.WallType.Kind != WallKind.Basic)
					{
						continue;
					}
					string name = item6.WallType.Name;
					if (!dictionary.ContainsKey(name))
					{
						continue;
					}
					WallTypeLoadConfig iCLZ2Z9vBhPGQpeMINk7 = dictionary[name];
					if (!(item6.Location is LocationCurve { Curve: var curve }))
					{
						continue;
					}
					XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
					xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
					XYZ xYZ2 = totalTransform.OfPoint(curve.GetEndPoint(0));
					XYZ xYZ3 = totalTransform.OfPoint(curve.GetEndPoint(1));
					XYZ xYZ4 = (xYZ3 - xYZ2).Normalize();
					xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, 0.0).Normalize();
					double num2 = xYZ2.Z - num;
					double num3 = num2;
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item6).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						double num4 = ((Element)item6).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
						num3 = num2 + num4;
					}
					else
					{
						XYZ xYZ5 = totalTransform.OfPoint(boundingBoxXYZ.Min);
						XYZ xYZ6 = totalTransform.OfPoint(boundingBoxXYZ.Max);
						num3 = Math.Max(xYZ5.Z, xYZ6.Z) - num;
					}
					List<Tuple<XYZ, XYZ>> list7 = new List<Tuple<XYZ, XYZ>>();
					double num5 = UnitUtils.ConvertToInternalUnits(500.0, UnitTypeId.Millimeters);
					foreach (FamilyInstance item7 in list5)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item7).get_BoundingBox((View)null);
						double z = 0.0;
						if (boundingBoxXYZ2 == null)
						{
							if (item7.Location is LocationPoint locationPoint)
							{
								z = locationPoint.Point.Z;
							}
						}
						else
						{
							z = boundingBoxXYZ2.Min.Z;
						}
						double num6 = totalTransform.OfPoint(new XYZ(0.0, 0.0, z)).Z - num;
						if (num6 > num3 + num5 || num6 < num2 - num5 || !(item7.Location is LocationPoint { Point: var point }))
						{
							continue;
						}
						XYZ xYZ7 = totalTransform.OfPoint(point);
						XYZ xYZ8 = xYZ7 - xYZ2;
						if (!(Math.Abs(xYZ8.X * (0.0 - xYZ4.Y) + xYZ8.Y * xYZ4.X) > num5))
						{
							double num7 = xYZ8.DotProduct(xYZ4);
							double num8 = xYZ2.DistanceTo(xYZ3);
							if (!(num7 < 0.0 - num5) && !(num7 > num8 + num5))
							{
								double num9 = GAe9bKNoUPX(item7) ?? 3.2808398950131235;
								double num10 = V139bER6c0l(item7) ?? 7.217847769028871;
								double num11 = num9 / 2.0;
								XYZ xYZ9 = xYZ7 - xYZ4 * num11;
								XYZ xYZ10 = xYZ7 + xYZ4 * num11;
								double num12 = num6;
								double num13 = num6 + num10;
								double num14 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
								XYZ item = new XYZ(Math.Min(xYZ9.X, xYZ10.X) - num14, Math.Min(xYZ9.Y, xYZ10.Y) - num14, num12 - num14);
								XYZ item2 = new XYZ(Math.Max(xYZ9.X, xYZ10.X) + num14, Math.Max(xYZ9.Y, xYZ10.Y) + num14, num13 + num14);
								list7.Add(new Tuple<XYZ, XYZ>(item, item2));
							}
						}
					}
					foreach (Wall item8 in list6)
					{
						if (!(item8.Location is LocationCurve locationCurve2))
						{
							continue;
						}
						XYZ endPoint = locationCurve2.Curve.GetEndPoint(0);
						XYZ endPoint2 = locationCurve2.Curve.GetEndPoint(1);
						XYZ xYZ11 = totalTransform.OfPoint(endPoint);
						XYZ xYZ12 = totalTransform.OfPoint(endPoint2);
						BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item8).get_BoundingBox((View)null);
						double num15 = 0.0;
						double num16 = 0.0;
						if (boundingBoxXYZ3 == null)
						{
							num15 = endPoint.Z;
							double num17 = ((Element)item8).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? UnitUtils.ConvertToInternalUnits(2000.0, UnitTypeId.Millimeters);
							num16 = num15 + num17;
						}
						else
						{
							num15 = boundingBoxXYZ3.Min.Z;
							num16 = boundingBoxXYZ3.Max.Z;
						}
						double num18 = totalTransform.OfPoint(new XYZ(0.0, 0.0, num15)).Z - num;
						double num19 = totalTransform.OfPoint(new XYZ(0.0, 0.0, num16)).Z - num;
						if (num18 > num3 + num5 || num19 < num2 - num5)
						{
							continue;
						}
						XYZ xYZ13 = (xYZ11 + xYZ12) / 2.0 - xYZ2;
						if (!(Math.Abs(xYZ13.X * (0.0 - xYZ4.Y) + xYZ13.Y * xYZ4.X) > num5))
						{
							double num20 = xYZ13.DotProduct(xYZ4);
							double num21 = xYZ2.DistanceTo(xYZ3);
							if (!(num20 < 0.0 - num5) && !(num20 > num21 + num5))
							{
								double num22 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
								XYZ item3 = new XYZ(Math.Min(xYZ11.X, xYZ12.X) - num22, Math.Min(xYZ11.Y, xYZ12.Y) - num22, num18 - num22);
								XYZ item4 = new XYZ(Math.Max(xYZ11.X, xYZ12.X) + num22, Math.Max(xYZ11.Y, xYZ12.Y) + num22, num19 + num22);
								list7.Add(new Tuple<XYZ, XYZ>(item3, item4));
							}
						}
					}
					double num23 = xYZ2.DistanceTo(xYZ3);
					double width = item6.WallType.Width;
					Parameter parameter = ((Element)item6).get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
					if (parameter != null && parameter.AsDouble() > 0.0 && num23 > 0.0 && width > 0.0)
					{
						_ = parameter.AsDouble() / (num23 * width);
					}
					double num24 = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
					foreach (Level item9 in list3)
					{
						if (!(Math.Abs(num2 - item9.Elevation) > num24))
						{
							num2 = item9.Elevation;
							break;
						}
					}
					foreach (Level item10 in list3)
					{
						if (!(Math.Abs(num3 - item10.Elevation) > num24))
						{
							num3 = item10.Elevation;
							break;
						}
					}
					double value = UnitUtils.ConvertFromInternalUnits(xYZ2.DistanceTo(xYZ3), UnitTypeId.Millimeters);
					for (int num25 = 0; num25 < list3.Count; num25++)
					{
						Level level2 = list3[num25];
						double elevation = level2.Elevation;
						if (bool_0 && !(elevation > UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters)))
						{
							continue;
						}
						if (list2.Count > 0)
						{
							bool flag = false;
							foreach (double item11 in list2)
							{
								if (!(Math.Abs(item11 - elevation) >= 0.001))
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								continue;
							}
						}
						double num26 = double.MaxValue;
						for (int num27 = num25 + 1; num27 < list3.Count; num27++)
						{
							if (!(list3[num27].Elevation <= elevation + UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters)))
							{
								num26 = list3[num27].Elevation;
								break;
							}
						}
						double num28 = Math.Max(num2, elevation);
						double num29 = Math.Min(num3, num26);
						double num30 = UnitUtils.ConvertFromInternalUnits(num29 - num28, UnitTypeId.Millimeters);
						double num31 = UnitUtils.ConvertFromInternalUnits(num26 - elevation, UnitTypeId.Millimeters);
						double num32 = num30;
						if (!(Math.Abs(num30 - num31) >= 150.0))
						{
							num32 = Math.Max(0.0, num30 - double_1);
						}
						List<Tuple<XYZ, XYZ>> list8 = new List<Tuple<XYZ, XYZ>>();
						foreach (Tuple<XYZ, XYZ> item12 in list7)
						{
							if (!(item12.Item2.Z < num28) && !(item12.Item1.Z > num29))
							{
								list8.Add(item12);
							}
						}
						if (num32 > 300.0)
						{
							double num33 = Math.Round(iCLZ2Z9vBhPGQpeMINk7.MappedAreaLoad * (num32 / 1000.0), 2);
							double num34 = ((list8.Count <= 0) ? 1.0 : double_2);
							double lineLoad = Math.Round(num33 * num34, 2);
							list.Add(new WallOnBeamItem
							{
								WallIdInLink = item6.Id,
								WallTypeName = name,
								WallLength = Math.Round(value, 0),
								WallHeight = Math.Round(num32, 0),
								Thickness = Math.Round(iCLZ2Z9vBhPGQpeMINk7.Thickness, 0),
								LevelName = level2.Name,
								LevelElevationFeet = elevation,
								StartPoint = xYZ2,
								EndPoint = xYZ3,
								AreaLoad = iCLZ2Z9vBhPGQpeMINk7.MappedAreaLoad,
								BaseLineLoad = num33,
								DoorCoefficient = num34,
								OpeningsBBox = list8,
								LineLoad = lineLoad
							});
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	public void H389bSqtkgB(List<WallOnBeamItem> list_0, double double_0, double double_1, ElementId elementId_0, out int int_0, out int int_1)
	{
		int_0 = 0;
		int_1 = 0;
		double num = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		LineLoadType lineLoadType_ = new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(LineLoadType)).Cast<LineLoadType>().FirstOrDefault();
		List<AnalyticalMember> list = new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
		List<AnalyticalPanel> list2 = new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
		double num2 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
		using TransactionGroup transactionGroup = new TransactionGroup(KcX9bAlt7Cj, "Gan tai tuong tu Link");
		transactionGroup.Start();
		List<Line> list3 = new List<Line>();
		foreach (WallOnBeamItem item6 in list_0)
		{
			if (item6.StartPoint.DistanceTo(item6.EndPoint) > 0.01)
			{
				list3.Add(Line.CreateBound(item6.StartPoint, item6.EndPoint));
			}
		}
		double num3 = ProjectElevationHelper.Oq0nth7DVaj(KcX9bAlt7Cj);
		foreach (IGrouping<double, WallOnBeamItem> item7 in (from i in list_0
			group i by i.LevelElevationFeet).ToList())
		{
			double yKXDNzZb2jN = item7.Key + num3;
			using (Transaction transaction = new Transaction(KcX9bAlt7Cj, $"Clean Old Loads at {yKXDNzZb2jN}"))
			{
				transaction.Start();
				List<ElementId> list4 = (from ll in new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(LineLoad)).Cast<LineLoad>().Where((LineLoad ll) =>
					{
						Parameter parameter = ((Element)ll).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
						if (parameter == null || parameter.AsElementId() != elementId_0)
						{
							return false;
						}
						try
						{
							Curve curve4 = ll.GetCurve();
							if (curve4 != null)
							{
								double z3 = curve4.GetEndPoint(0).Z;
								double z4 = curve4.GetEndPoint(1).Z;
								return Math.Abs((z3 + z4) / 2.0 - yKXDNzZb2jN) < 4.9;
							}
						}
						catch
						{
						}
						return false;
					})
					select ll.Id).ToList();
				if (list4.Count > 0)
				{
					try
					{
						KcX9bAlt7Cj.Delete(list4);
					}
					catch
					{
					}
				}
				List<ElementId> list5 = (from am in new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().Where((AnalyticalMember am) =>
					{
						Parameter parameter = ((Element)am).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter == null || parameter.AsString() != "HT_NoneBeam")
						{
							return false;
						}
						try
						{
							Curve curve4 = am.GetCurve();
							if (curve4 != null)
							{
								double z3 = curve4.GetEndPoint(0).Z;
								double z4 = curve4.GetEndPoint(1).Z;
								return Math.Abs((z3 + z4) / 2.0 - yKXDNzZb2jN) < 4.9;
							}
						}
						catch
						{
						}
						return false;
					})
					select am.Id).ToList();
				if (list5.Count > 0)
				{
					try
					{
						KcX9bAlt7Cj.Delete(list5);
					}
					catch
					{
					}
				}
				transaction.Commit();
			}
			List<EPBcNuDNItuo4Q9qypSA> list6 = new List<EPBcNuDNItuo4Q9qypSA>();
			List<AnalyticalMember> list7 = new List<AnalyticalMember>();
			List<AnalyticalPanel> list8 = new List<AnalyticalPanel>();
			foreach (AnalyticalMember item8 in list)
			{
				try
				{
					if (item8.StructuralRole != AnalyticalStructuralRole.StructuralRoleBeam)
					{
						continue;
					}
					Curve curve = item8.GetCurve();
					if (!(curve == null))
					{
						double z = curve.GetEndPoint(0).Z;
						double z2 = curve.GetEndPoint(1).Z;
						if (Math.Abs(z - z2) <= UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters) && !(Math.Abs((z + z2) / 2.0 - yKXDNzZb2jN) > UnitUtils.ConvertToInternalUnits(300.0, UnitTypeId.Millimeters)))
						{
							list7.Add(item8);
						}
					}
				}
				catch
				{
				}
			}
			foreach (AnalyticalPanel item9 in list2)
			{
				try
				{
					if (item9.StructuralRole != AnalyticalStructuralRole.StructuralRoleFloor)
					{
						continue;
					}
					CurveLoop outerContour = item9.GetOuterContour();
					if (outerContour != null)
					{
						IEnumerator<Curve> enumerator5 = outerContour.GetEnumerator();
						if (enumerator5.MoveNext() && Math.Abs(enumerator5.Current.GetEndPoint(0).Z - yKXDNzZb2jN) <= num2)
						{
							list8.Add(item9);
						}
					}
				}
				catch
				{
				}
			}
			foreach (WallOnBeamItem item10 in item7)
			{
				if (item10.LineLoad <= 0.0 || item10.StartPoint == null || item10.EndPoint == null)
				{
					continue;
				}
				XYZ xYZ = new XYZ(item10.StartPoint.X, item10.StartPoint.Y, yKXDNzZb2jN);
				XYZ xYZ2 = new XYZ(item10.EndPoint.X, item10.EndPoint.Y, yKXDNzZb2jN);
				double num4 = xYZ.DistanceTo(xYZ2);
				if (!(num4 >= UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters)))
				{
					continue;
				}
				XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
				double num5 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
				XYZ xYZ4 = MlM9buXSxBY(xYZ, xYZ3 * -1.0, list7, list3, num5);
				if (xYZ4 != null)
				{
					xYZ = xYZ4;
				}
				XYZ xYZ5 = MlM9buXSxBY(xYZ2, xYZ3, list7, list3, num5);
				if (xYZ5 != null)
				{
					xYZ2 = xYZ5;
				}
				num4 = xYZ.DistanceTo(xYZ2);
				new XYZ((xYZ.X + xYZ2.X) / 2.0, (xYZ.Y + xYZ2.Y) / 2.0, yKXDNzZb2jN);
				Line.CreateBound(xYZ, xYZ2);
				double num6 = UnitUtils.ConvertToInternalUnits(200.0, UnitTypeId.Millimeters);
				int num7 = (int)Math.Max(1.0, Math.Ceiling(num4 / num6));
				double num8 = num4 / (double)num7;
				XYZ xYZ6 = (xYZ2 - xYZ).Normalize();
				List<Tuple<XYZ, XYZ, AnalyticalMember, double>> list9 = new List<Tuple<XYZ, XYZ, AnalyticalMember, double>>();
				AnalyticalMember analyticalMember = null;
				for (int num9 = 0; num9 < num7; num9++)
				{
					XYZ xYZ7 = xYZ + xYZ6 * ((double)num9 * num8);
					XYZ xYZ8 = xYZ + xYZ6 * ((double)(num9 + 1) * num8);
					XYZ xYZ9 = (xYZ7 + xYZ8) / 2.0;
					AnalyticalMember analyticalMember2 = null;
					double num10 = double.MaxValue;
					double num11 = double.MaxValue;
					foreach (AnalyticalMember item11 in list7)
					{
						try
						{
							Curve curve2 = item11.GetCurve();
							if (curve2 == null)
							{
								continue;
							}
							XYZ endPoint = curve2.GetEndPoint(0);
							XYZ endPoint2 = curve2.GetEndPoint(1);
							if (endPoint.DistanceTo(endPoint2) <= 0.01 || !(Math.Abs((endPoint2 - endPoint).Normalize().DotProduct(xYZ6)) < 0.5))
							{
								double num12 = dUE9b56x9wq(xYZ9, endPoint, endPoint2);
								double num13 = (endPoint.Z + endPoint2.Z) / 2.0;
								double num14 = Math.Abs(xYZ9.Z - num13);
								double num15 = num12 + num14 * 2.0;
								if (analyticalMember != null && item11.Id == analyticalMember.Id)
								{
									num15 -= UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters);
								}
								if (!(num15 >= num10))
								{
									num10 = num15;
									num11 = num12;
									analyticalMember2 = item11;
								}
							}
						}
						catch
						{
						}
					}
					if (!(num11 <= num))
					{
						analyticalMember2 = null;
					}
					analyticalMember = analyticalMember2;
					list9.Add(new Tuple<XYZ, XYZ, AnalyticalMember, double>(xYZ7, xYZ8, analyticalMember2, num11));
				}
				List<Tuple<XYZ, XYZ, AnalyticalMember, double>> list10 = new List<Tuple<XYZ, XYZ, AnalyticalMember, double>>();
				Tuple<XYZ, XYZ, AnalyticalMember, double> tuple = null;
				foreach (Tuple<XYZ, XYZ, AnalyticalMember, double> item12 in list9)
				{
					object obj6;
					if (tuple != null)
					{
						AnalyticalMember item = tuple.Item3;
						if (item != null)
						{
							obj6 = item.Id;
							if (obj6 != null)
							{
								goto IL_0823;
							}
						}
						else
						{
							obj6 = null;
						}
						obj6 = ElementId.InvalidElementId;
						goto IL_0823;
					}
					tuple = item12;
					continue;
					IL_0835:
					object obj7;
					ElementId elementId = (ElementId)obj7;
					if (!((ElementId)obj6 == elementId))
					{
						list10.Add(tuple);
						tuple = item12;
					}
					else
					{
						tuple = new Tuple<XYZ, XYZ, AnalyticalMember, double>(tuple.Item1, item12.Item2, tuple.Item3, Math.Min(tuple.Item4, item12.Item4));
					}
					continue;
					IL_0823:
					AnalyticalMember item2 = item12.Item3;
					if (item2 != null)
					{
						obj7 = item2.Id;
						if (obj7 != null)
						{
							goto IL_0835;
						}
					}
					else
					{
						obj7 = null;
					}
					obj7 = ElementId.InvalidElementId;
					goto IL_0835;
				}
				if (tuple != null)
				{
					list10.Add(tuple);
				}
				item10.RealBeamName = "";
				item10.DistanceToRealBeam = 0.0;
				int num16 = 0;
				int num17 = 0;
				List<string> list11 = new List<string>();
				_ = XYZ.Zero;
				foreach (Tuple<XYZ, XYZ, AnalyticalMember, double> item13 in list10)
				{
					try
					{
						if (!(item13.Item1.DistanceTo(item13.Item2) >= 0.01))
						{
							continue;
						}
						(item13.Item2 - item13.Item1).Normalize();
						item13.Item1.DistanceTo(item13.Item2);
						bool flag = false;
						foreach (Tuple<XYZ, XYZ> item14 in item10.OpeningsBBox)
						{
							XYZ item3 = item14.Item1;
							XYZ item4 = item14.Item2;
							if (wsf9b4qGaU3(item13.Item1, item13.Item2, item3, item4))
							{
								flag = true;
								break;
							}
						}
						double num18 = item10.BaseLineLoad;
						if (flag)
						{
							num18 = Math.Round(item10.BaseLineLoad * item10.DoorCoefficient, 2);
						}
						double num19 = UnitUtils.ConvertToInternalUnits(0.0 - num18, UnitTypeId.KilonewtonsPerMeter);
						new XYZ(0.0, 0.0, num19);
						Line line = Line.CreateBound(item13.Item1, item13.Item2);
						XYZ xyz_ = (item13.Item1 + item13.Item2) / 2.0;
						AnalyticalMember item5 = item13.Item3;
						if (item5 == null)
						{
							double double_2 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
							XYZ xYZ10 = MlM9buXSxBY(line.GetEndPoint(0), line.Direction * -1.0, list7, list3, double_2);
							XYZ xYZ11 = MlM9buXSxBY(line.GetEndPoint(1), line.Direction, list7, list3, double_2);
							if (xYZ10 == null)
							{
								xYZ10 = line.GetEndPoint(0);
							}
							XYZ xYZ12 = xYZ10;
							XYZ xYZ13 = xYZ11 ?? line.GetEndPoint(1);
							if (!(xYZ12.DistanceTo(xYZ13) <= 0.01))
							{
								line = Line.CreateBound(xYZ12, xYZ13);
							}
							AnalyticalPanel analyticalPanel = mLQ9baCXrtR(xyz_, line, list8, out var line_);
							if (analyticalPanel == null)
							{
								list6.Add(new EPBcNuDNItuo4Q9qypSA
								{
									Start = line.GetEndPoint(0),
									End = line.GetEndPoint(1),
									LoadInternal = num19,
									HostId = ElementId.InvalidElementId
								});
								list11.Add("(None)");
								num17++;
							}
							else
							{
								list6.Add(new EPBcNuDNItuo4Q9qypSA
								{
									Start = line_.GetEndPoint(0),
									End = line_.GetEndPoint(1),
									LoadInternal = num19,
									HostId = analyticalPanel.Id
								});
								list11.Add("[Sàn] " + (analyticalPanel.Name ?? "NoName"));
								item10.NoneBeamAnalyticalId = analyticalPanel.Id;
								num17++;
							}
							continue;
						}
						bool flag2 = false;
						Curve curve3 = item5.GetCurve();
						if (curve3 != null)
						{
							IntersectionResult intersectionResult = curve3.Project(line.GetEndPoint(0));
							IntersectionResult intersectionResult2 = curve3.Project(line.GetEndPoint(1));
							if (intersectionResult != null && intersectionResult2 != null)
							{
								XYZ endPoint3 = curve3.GetEndPoint(0);
								XYZ endPoint4 = curve3.GetEndPoint(1);
								double num20 = endPoint3.DistanceTo(endPoint4);
								if (num20 > 0.01)
								{
									XYZ xYZ14 = (endPoint4 - endPoint3).Normalize();
									double num21 = (line.GetEndPoint(0) - endPoint3).DotProduct(xYZ14);
									double num22 = (line.GetEndPoint(1) - endPoint3).DotProduct(xYZ14);
									double num23 = Math.Min(num21, num22);
									double num24 = Math.Max(num21, num22);
									double num25 = num5 + UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
									if (!(num23 <= 0.0) && num23 <= num25)
									{
										num23 = 0.0;
									}
									if (!(num24 >= num20) && num20 - num24 <= num25)
									{
										num24 = num20;
									}
									num23 = Math.Max(0.0, Math.Min(num20, num23));
									num24 = Math.Max(0.0, Math.Min(num20, num24));
									if (num24 - num23 > 0.01)
									{
										XYZ xYZ15 = endPoint3 + xYZ14 * num23;
										XYZ xYZ16 = endPoint3 + xYZ14 * num24;
										XYZ xYZ17 = ((num21 > num22) ? xYZ16 : xYZ15);
										XYZ xYZ18 = ((num21 > num22) ? xYZ15 : xYZ16);
										Line.CreateBound(xYZ17, xYZ18);
										list6.Add(new EPBcNuDNItuo4Q9qypSA
										{
											Start = xYZ17,
											End = xYZ18,
											LoadInternal = num19,
											HostId = item5.Id
										});
										flag2 = true;
									}
								}
							}
						}
						if (!flag2)
						{
							list6.Add(new EPBcNuDNItuo4Q9qypSA
							{
								Start = line.GetEndPoint(0),
								End = line.GetEndPoint(1),
								LoadInternal = num19,
								HostId = item5.Id
							});
						}
						list11.Add(item5.Name ?? item5.Id.ToString());
						num16++;
					}
					catch (Exception ex)
					{
						Trace.WriteLine("[WallLoadFromLink] Collect Load failed: " + ex.Message);
					}
				}
				item10.RealBeamName = string.Join(" + ", list11.Distinct());
				item10.IsRemapped = num16 > 0;
				if (list10.Count > 0)
				{
					item10.DistanceToRealBeam = Math.Round(UnitUtils.ConvertFromInternalUnits(list10.Min((Tuple<XYZ, XYZ, AnalyticalMember, double> c) => c.Item4), UnitTypeId.Millimeters), 0);
				}
				if (num16 > 0)
				{
					int_1++;
				}
				if (num17 > 0)
				{
					int_0++;
				}
			}
			using Transaction transaction2 = new Transaction(KcX9bAlt7Cj, $"WallLoad: Merging Level {yKXDNzZb2jN}");
			transaction2.Start();
			FailureHandlingOptions failureHandlingOptions = transaction2.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new WallLoadFailuresPreprocessor());
			transaction2.SetFailureHandlingOptions(failureHandlingOptions);
			xPB9boijFff(list6, yKXDNzZb2jN, lineLoadType_, elementId_0, list7);
			transaction2.Commit();
		}
		transactionGroup.Assimilate();
	}

	public List<AnalyticalMember> V5u9bWd7jDL(double double_0)
	{
		double mAWDcU654V1 = UnitUtils.ConvertToInternalUnits(300.0, UnitTypeId.Millimeters);
		double SQ4DcHHVD9M = ProjectElevationHelper.Oq0nth7DVaj(KcX9bAlt7Cj);
		return new FilteredElementCollector(KcX9bAlt7Cj).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().Where((AnalyticalMember am) =>
		{
			try
			{
				if (am.StructuralRole != AnalyticalStructuralRole.StructuralRoleBeam)
				{
					return false;
				}
				Curve curve = am.GetCurve();
				if (curve == null)
				{
					return false;
				}
				double z = curve.GetEndPoint(0).Z;
				double z2 = curve.GetEndPoint(1).Z;
				if (!(Math.Abs(z - z2) > UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters)))
				{
					double num = (z + z2) / 2.0;
					return !(Math.Abs(num - (double_0 + SQ4DcHHVD9M)) > mAWDcU654V1) || Math.Abs(num - double_0) <= mAWDcU654V1;
				}
				return false;
			}
			catch
			{
				return false;
			}
		})
			.ToList();
	}

	public XYZ mZL9b8VrMbY(XYZ xyz_0, XYZ xyz_1, List<AnalyticalMember> list_0, List<Line> list_1, double double_0)
	{
		return MlM9buXSxBY(xyz_0, xyz_1, list_0, list_1, double_0);
	}

	private double dUE9b56x9wq(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = Math.Pow(xyz_1.X - xyz_2.X, 2.0) + Math.Pow(xyz_1.Y - xyz_2.Y, 2.0);
		if (num != 0.0)
		{
			double val = ((xyz_0.X - xyz_1.X) * (xyz_2.X - xyz_1.X) + (xyz_0.Y - xyz_1.Y) * (xyz_2.Y - xyz_1.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num2 = xyz_1.X + val * (xyz_2.X - xyz_1.X);
			double num3 = xyz_1.Y + val * (xyz_2.Y - xyz_1.Y);
			return Math.Sqrt(Math.Pow(xyz_0.X - num2, 2.0) + Math.Pow(xyz_0.Y - num3, 2.0));
		}
		return Math.Sqrt(Math.Pow(xyz_0.X - xyz_1.X, 2.0) + Math.Pow(xyz_0.Y - xyz_1.Y, 2.0));
	}

	private XYZ MlM9buXSxBY(XYZ xyz_0, XYZ xyz_1, List<AnalyticalMember> list_0, List<Line> list_1, double double_0)
	{
		XYZ xyz_2 = xyz_0 + xyz_1 * double_0;
		XYZ result = null;
		double num = double_0;
		foreach (AnalyticalMember item in list_0)
		{
			Curve curve = item.GetCurve();
			if (curve == null)
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ = yxG9b1LU59n(xyz_0, xyz_2, endPoint, endPoint2);
			if (xYZ != null)
			{
				double num2 = xyz_0.DistanceTo(xYZ);
				if ((xYZ - xyz_0).DotProduct(xyz_1) > 0.0 && num2 < num)
				{
					num = num2;
					result = new XYZ(xYZ.X, xYZ.Y, xyz_0.Z);
				}
			}
		}
		if (list_1 != null)
		{
			foreach (Line item2 in list_1)
			{
				XYZ xYZ2 = yxG9b1LU59n(xyz_0, xyz_2, item2.GetEndPoint(0), item2.GetEndPoint(1));
				if (xYZ2 != null)
				{
					double num3 = xyz_0.DistanceTo(xYZ2);
					if ((xYZ2 - xyz_0).DotProduct(xyz_1) > 0.0 && num3 < num && num3 > 0.001)
					{
						num = num3;
						result = new XYZ(xYZ2.X, xYZ2.Y, xyz_0.Z);
					}
				}
			}
		}
		return result;
	}

	private XYZ yxG9b1LU59n(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double x = xyz_0.X;
		double y = xyz_0.Y;
		double x2 = xyz_1.X;
		double y2 = xyz_1.Y;
		double x3 = xyz_2.X;
		double y3 = xyz_2.Y;
		double x4 = xyz_3.X;
		double y4 = xyz_3.Y;
		double num = (y4 - y3) * (x2 - x) - (x4 - x3) * (y2 - y);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((x4 - x3) * (y - y3) - (y4 - y3) * (x - x3)) / num;
			double num3 = ((x2 - x) * (y - y3) - (y2 - y) * (x - x3)) / num;
			if (num2 < -1E-05 || !(num2 <= 1.00005) || !(num3 >= -1E-05) || !(num3 <= 1.00005))
			{
				return null;
			}
			return new XYZ(x + num2 * (x2 - x), y + num2 * (y2 - y), 0.0);
		}
		return null;
	}

	private XYZ fc29b73jpBB(double double_0, double double_1, double double_2, XYZ xyz_0, XYZ xyz_1)
	{
		double num = double_0 * xyz_0.X + double_1 * xyz_0.Y + double_2;
		double num2 = double_0 * xyz_1.X + double_1 * xyz_1.Y + double_2;
		if ((num <= 1E-05 || !(num2 > 1E-05)) && (num >= -1E-05 || !(num2 < -1E-05)))
		{
			if (Math.Abs(num - num2) >= 1E-06)
			{
				double num3 = num / (num - num2);
				return xyz_0 + (xyz_1 - xyz_0) * num3;
			}
			return null;
		}
		return null;
	}

	private double hUb9bOa1a6j(Wall wall_0, Document document_1)
	{
		double num = 0.0;
		Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
		if (parameter != null && document_1.GetElement(parameter.AsElementId()) is Level level)
		{
			num = level.Elevation;
		}
		Parameter parameter2 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	public static void WqJ9bqmjw2x(List<WallTypeLoadConfig> list_0, IEnumerable<AnalyticalWallLoadConfig> ienumerable_0)
	{
		List<AnalyticalWallLoadConfig> list = ((ienumerable_0 == null) ? new List<AnalyticalWallLoadConfig>() : ienumerable_0.ToList());
		foreach (WallTypeLoadConfig item in list_0)
		{
			AnalyticalWallLoadConfig analyticalWallLoadConfig = null;
			double num = double.MaxValue;
			string text = HkK9bgDjOq4(item.WallTypeName.ToLower());
			bool num2 = text.Contains("lan can") || text.Contains("railing") || text.Contains("balcony") || text.Contains("handrail");
			bool flag = text.Contains("vach kinh") || text.Contains("glazing") || text.Contains("glass") || text.Contains("curtain") || text.Contains("window wall");
			if (!num2)
			{
				if (flag)
				{
					analyticalWallLoadConfig = list.FirstOrDefault((AnalyticalWallLoadConfig c) => c.LoaiCauTao == "VachKinh") ?? list.FirstOrDefault((AnalyticalWallLoadConfig c) => HkK9bgDjOq4(c.TenCauTao.ToLower()).Contains("vach kinh") || HkK9bgDjOq4(c.TenCauTao.ToLower()).Contains("glass"));
				}
			}
			else
			{
				analyticalWallLoadConfig = list.FirstOrDefault((AnalyticalWallLoadConfig c) => c.LoaiCauTao == "LanCan") ?? list.FirstOrDefault((AnalyticalWallLoadConfig c) => HkK9bgDjOq4(c.TenCauTao.ToLower()).Contains("lan can"));
			}
			if (analyticalWallLoadConfig == null)
			{
				List<AnalyticalWallLoadConfig> list2 = list.Where((AnalyticalWallLoadConfig c) => c.LoaiCauTao != "LanCan" && c.LoaiCauTao != "VachKinh").ToList();
				if (list2.Count == 0)
				{
					list2 = list;
				}
				foreach (AnalyticalWallLoadConfig item2 in list2)
				{
					double num3 = Math.Abs(item2.DayGachMem + item2.DayVuaTrat - item.Thickness);
					if (num3 < num)
					{
						num = num3;
						analyticalWallLoadConfig = item2;
					}
				}
				if (analyticalWallLoadConfig == null)
				{
					if (item.Thickness < 180.0)
					{
						item.MatchedConfigName = "Tuong 100 trat 2 mat";
						item.MappedAreaLoad = 1.94;
					}
					else
					{
						item.MatchedConfigName = "Tuong 200 trat 2 mat";
						item.MappedAreaLoad = 3.34;
					}
				}
				else
				{
					item.MatchedConfigName = analyticalWallLoadConfig.TenCauTao;
					item.MappedAreaLoad = analyticalWallLoadConfig.GetAreaLoadTC();
				}
			}
			else
			{
				item.MatchedConfigName = analyticalWallLoadConfig.TenCauTao;
				item.MappedAreaLoad = analyticalWallLoadConfig.GetAreaLoadTC();
			}
		}
	}

	private static string HkK9bgDjOq4(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = new string[15]
			{
				"aAeEoOuUiIdDyY", "áàạảãâấầậẩẫăắằặẳẵ", "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ", "éèẹẻẽêếềệểễ", "ÉÈẸẺẼÊẾỀỆỂỄ", "óòọỏõôốồộổỗơớờợởỡ", "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ", "úùụủũưứừựửữ", "ÚÙỤỦŨƯỨỪỰỬỮ", "íìịỉĩ",
				"ÍÌỊỈĨ", "đ", "Đ", "ýỳỵỷỹ", "ÝỲỴỶỸ"
			};
			for (int i = 1; i < array.Length; i++)
			{
				for (int j = 0; j < array[i].Length; j++)
				{
					string_0 = string_0.Replace(array[i][j], array[0][i - 1]);
				}
			}
			return string_0;
		}
		return "";
	}

	public AnalyticalPanel mLQ9baCXrtR(XYZ xyz_0, Line line_0, List<AnalyticalPanel> list_0, out Line line_1)
	{
		line_1 = line_0;
		AnalyticalPanel result = null;
		double num = double.MaxValue;
		double length = line_0.Length;
		XYZ direction = line_0.Direction;
		double num2 = UnitUtils.ConvertToInternalUnits(500.0, UnitTypeId.Millimeters);
		double num3 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
		double num4 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
		bool flag = false;
		foreach (AnalyticalPanel item in list_0)
		{
			CurveLoop outerContour = item.GetOuterContour();
			if (outerContour == null)
			{
				continue;
			}
			IEnumerator<Curve> enumerator2 = outerContour.GetEnumerator();
			if (enumerator2.MoveNext() && enumerator2.Current != null && Math.Abs(enumerator2.Current.GetEndPoint(0).Z - xyz_0.Z) > num4)
			{
				continue;
			}
			double num5 = double.MaxValue;
			Line line = null;
			foreach (Curve item2 in outerContour)
			{
				if (item2 is Line line2)
				{
					XYZ endPoint = line2.GetEndPoint(0);
					XYZ endPoint2 = line2.GetEndPoint(1);
					double num6 = dUE9b56x9wq(xyz_0, endPoint, endPoint2);
					if (!(num6 >= num5))
					{
						num5 = num6;
					}
					if (Math.Abs(line2.Length - length) <= num2 && Math.Abs(direction.DotProduct(line2.Direction)) >= 0.98 && num6 < num3 && num6 < num)
					{
						num = num6;
						result = item;
						line = line2;
						flag = true;
					}
				}
			}
			if (!((line != null) & flag))
			{
				if (!flag && num5 < num)
				{
					num = num5;
					result = item;
				}
				continue;
			}
			IntersectionResult intersectionResult = line.Project(line_0.GetEndPoint(0));
			IntersectionResult intersectionResult2 = line.Project(line_0.GetEndPoint(1));
			if (intersectionResult != null && intersectionResult2 != null)
			{
				XYZ xYZ = new XYZ(intersectionResult.XYZPoint.X, intersectionResult.XYZPoint.Y, line_0.GetEndPoint(0).Z);
				XYZ xYZ2 = new XYZ(intersectionResult2.XYZPoint.X, intersectionResult2.XYZPoint.Y, line_0.GetEndPoint(1).Z);
				if (xYZ.DistanceTo(xYZ2) > 0.01)
				{
					line_1 = Line.CreateBound(xYZ, xYZ2);
				}
			}
		}
		if (flag || !(num > UnitUtils.ConvertToInternalUnits(5000.0, UnitTypeId.Millimeters)))
		{
			return result;
		}
		return null;
	}

	private double? GAe9bKNoUPX(FamilyInstance familyInstance_0)
	{
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? familyInstance_0.LookupParameter("Width") ?? familyInstance_0.LookupParameter("Rộng") ?? familyInstance_0.LookupParameter("Chiều rộng") ?? familyInstance_0.LookupParameter("Rough Width");
		if (parameter == null && familyInstance_0.Symbol != null)
		{
			parameter = ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? familyInstance_0.Symbol.LookupParameter("Width") ?? familyInstance_0.Symbol.LookupParameter("Rộng") ?? familyInstance_0.Symbol.LookupParameter("Chiều rộng") ?? familyInstance_0.Symbol.LookupParameter("Rough Width");
		}
		if (parameter == null || parameter.StorageType != StorageType.Double)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
			double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
			return Math.Max(val, val2);
		}
		return parameter.AsDouble();
	}

	private double? V139bER6c0l(FamilyInstance familyInstance_0)
	{
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? familyInstance_0.LookupParameter("Height") ?? familyInstance_0.LookupParameter("Chiều cao") ?? familyInstance_0.LookupParameter("Cao") ?? familyInstance_0.LookupParameter("Unconnected Height");
		if (parameter == null && familyInstance_0.Symbol != null)
		{
			parameter = ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? familyInstance_0.Symbol.LookupParameter("Height") ?? familyInstance_0.Symbol.LookupParameter("Chiều cao") ?? familyInstance_0.Symbol.LookupParameter("Cao") ?? familyInstance_0.Symbol.LookupParameter("Unconnected Height");
		}
		if (parameter == null || parameter.StorageType != StorageType.Double)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			return boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
		}
		return parameter.AsDouble();
	}

	private bool wsf9b4qGaU3(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		if (xyz_0.X < xyz_2.X || !(xyz_0.X <= xyz_3.X) || !(xyz_0.Y >= xyz_2.Y) || !(xyz_0.Y <= xyz_3.Y))
		{
			if (xyz_1.X < xyz_2.X || !(xyz_1.X <= xyz_3.X) || !(xyz_1.Y >= xyz_2.Y) || !(xyz_1.Y <= xyz_3.Y))
			{
				double num = Math.Min(xyz_0.X, xyz_1.X);
				double num2 = Math.Max(xyz_0.X, xyz_1.X);
				double num3 = Math.Min(xyz_0.Y, xyz_1.Y);
				double num4 = Math.Max(xyz_0.Y, xyz_1.Y);
				if (!(num2 >= xyz_2.X) || num > xyz_3.X)
				{
					return false;
				}
				if (num4 < xyz_2.Y || num3 > xyz_3.Y)
				{
					return false;
				}
				double num5 = xyz_1.Y - xyz_0.Y;
				double num6 = xyz_0.X - xyz_1.X;
				double num7 = xyz_1.X * xyz_0.Y - xyz_0.X * xyz_1.Y;
				double num8 = num5 * xyz_2.X + num6 * xyz_2.Y + num7;
				double num9 = num5 * xyz_3.X + num6 * xyz_2.Y + num7;
				double num10 = num5 * xyz_2.X + num6 * xyz_3.Y + num7;
				double num11 = num5 * xyz_3.X + num6 * xyz_3.Y + num7;
				if (!(num8 <= 0.0) && num9 > 0.0 && num10 > 0.0 && num11 > 0.0)
				{
					return false;
				}
				if (num8 >= 0.0 || !(num9 < 0.0) || !(num10 < 0.0) || !(num11 < 0.0))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private void xPB9boijFff(List<EPBcNuDNItuo4Q9qypSA> list_0, double double_0, LineLoadType lineLoadType_0, ElementId elementId_0, List<AnalyticalMember> list_1 = null)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		foreach (EPBcNuDNItuo4Q9qypSA item in list_0)
		{
			XYZ start = item.Start;
			XYZ xYZ = (item.End - start).Normalize();
			if (!(xYZ.X >= -1E-05) || (Math.Abs(xYZ.X) <= 1E-05 && xYZ.Y < -1E-05))
			{
				xYZ *= -1.0;
			}
			double y = xYZ.Y;
			double num = 0.0 - xYZ.X;
			double c = 0.0 - (y * start.X + num * start.Y);
			item.Dir = xYZ;
			item.A = y;
			item.B = num;
			item.C = c;
		}
		List<List<EPBcNuDNItuo4Q9qypSA>> list = new List<List<EPBcNuDNItuo4Q9qypSA>>();
		foreach (EPBcNuDNItuo4Q9qypSA item2 in list_0)
		{
			bool flag = false;
			foreach (List<EPBcNuDNItuo4Q9qypSA> item3 in list)
			{
				EPBcNuDNItuo4Q9qypSA ePBcNuDNItuo4Q9qypSA = item3[0];
				if (ePBcNuDNItuo4Q9qypSA.HostId == item2.HostId && Math.Abs(ePBcNuDNItuo4Q9qypSA.Dir.X * item2.Dir.Y - ePBcNuDNItuo4Q9qypSA.Dir.Y * item2.Dir.X) < 0.001 && !(Math.Abs(ePBcNuDNItuo4Q9qypSA.A * item2.Start.X + ePBcNuDNItuo4Q9qypSA.B * item2.Start.Y + ePBcNuDNItuo4Q9qypSA.C) >= UnitUtils.ConvertToInternalUnits(20.0, UnitTypeId.Millimeters)))
				{
					item3.Add(item2);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new List<EPBcNuDNItuo4Q9qypSA> { item2 });
			}
		}
		foreach (List<EPBcNuDNItuo4Q9qypSA> item4 in list)
		{
			XYZ start2 = item4[0].Start;
			XYZ dir = item4[0].Dir;
			ElementId CtfDNojgRH2 = item4[0].HostId;
			List<HEmNUpDNOMfVmVIsLKph> list2 = new List<HEmNUpDNOMfVmVIsLKph>();
			for (int i = 0; i < item4.Count; i++)
			{
				EPBcNuDNItuo4Q9qypSA ePBcNuDNItuo4Q9qypSA2 = item4[i];
				double num2 = (ePBcNuDNItuo4Q9qypSA2.Start - start2).DotProduct(dir);
				double num3 = (ePBcNuDNItuo4Q9qypSA2.End - start2).DotProduct(dir);
				if (!(num2 <= num3))
				{
					double num4 = num2;
					num2 = num3;
					num3 = num4;
				}
				if (num3 - num2 >= 0.01)
				{
					list2.Add(new HEmNUpDNOMfVmVIsLKph
					{
						T = num2,
						LoadInternal = ePBcNuDNItuo4Q9qypSA2.LoadInternal,
						IsStart = true,
						SegmentId = i
					});
					list2.Add(new HEmNUpDNOMfVmVIsLKph
					{
						T = num3,
						LoadInternal = ePBcNuDNItuo4Q9qypSA2.LoadInternal,
						IsStart = false,
						SegmentId = i
					});
				}
			}
			if ((list_1 == null || !list_1.Any((AnalyticalMember b) => b.Id == CtfDNojgRH2)) && list_1 != null)
			{
				foreach (AnalyticalMember item5 in list_1)
				{
					Curve curve = item5.GetCurve();
					if (!(curve != null))
					{
						continue;
					}
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					XYZ xYZ2 = fc29b73jpBB(item4[0].A, item4[0].B, item4[0].C, endPoint, endPoint2);
					if (xYZ2 == null)
					{
						continue;
					}
					double num5 = (xYZ2 - start2).DotProduct(dir);
					bool flag2 = false;
					for (int num6 = 0; num6 < item4.Count; num6++)
					{
						double num7 = (item4[num6].Start - start2).DotProduct(dir);
						double num8 = (item4[num6].End - start2).DotProduct(dir);
						if (!(num7 <= num8))
						{
							double num9 = num7;
							num7 = num8;
							num8 = num9;
						}
						if (!(num5 < num7 - 0.001) && num5 <= num8 + 0.001)
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						list2.Add(new HEmNUpDNOMfVmVIsLKph
						{
							T = num5,
							LoadInternal = 0.0,
							IsFakeEvent = true
						});
					}
				}
			}
			list2.Sort();
			HashSet<int> hashSet = new HashSet<int>();
			double num10 = ((list2.Count <= 0) ? 0.0 : list2[0].T);
			foreach (HEmNUpDNOMfVmVIsLKph item6 in list2)
			{
				double t = item6.T;
				if (t - num10 > 0.01 && hashSet.Count > 0)
				{
					double num11 = double.MaxValue;
					foreach (int item7 in hashSet)
					{
						double loadInternal = item4[item7].LoadInternal;
						if (loadInternal < num11)
						{
							num11 = loadInternal;
						}
					}
					XYZ endpoint = start2 + dir * num10;
					XYZ endpoint2 = start2 + dir * t;
					Line line_ = Line.CreateBound(endpoint, endpoint2);
					try
					{
						ElementId elementId = CtfDNojgRH2;
						if (CtfDNojgRH2 == ElementId.InvalidElementId)
						{
							AnalyticalMember analyticalMember = AnalyticalMemberHelper.tFS9vnTU3rX(KcX9bAlt7Cj, ref line_, out var bool_);
							if (!((analyticalMember != null) & bool_))
							{
								if (analyticalMember != null)
								{
									elementId = analyticalMember.Id;
									Parameter parameter = ((Element)analyticalMember).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set("HT_NoneBeam");
									}
								}
							}
							else
							{
								elementId = analyticalMember.Id;
							}
						}
						if (elementId != ElementId.InvalidElementId)
						{
							LineLoad lineLoad = LineLoad.Create(KcX9bAlt7Cj, elementId, line_, new XYZ(0.0, 0.0, num11), XYZ.Zero, lineLoadType_0);
							if (lineLoad != null && elementId_0 != ElementId.InvalidElementId)
							{
								Parameter parameter2 = ((Element)lineLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(elementId_0);
								}
							}
						}
					}
					catch (Exception ex)
					{
						Trace.WriteLine("Sweep Line Create failed: " + ex.Message);
					}
				}
				if (!item6.IsStart || item6.IsFakeEvent)
				{
					if (!item6.IsStart && !item6.IsFakeEvent)
					{
						hashSet.Remove(item6.SegmentId);
					}
				}
				else
				{
					hashSet.Add(item6.SegmentId);
				}
				num10 = t;
			}
		}
	}

	public static double I8G9bkWCcmR(object object_1)
	{
		if (object_1 != null)
		{
			CompoundStructure compoundStructure = ((HostObjAttributes)object_1).GetCompoundStructure();
			if (compoundStructure != null)
			{
				double num = 0.0;
				foreach (CompoundStructureLayer layer in compoundStructure.GetLayers())
				{
					if (layer.Function == MaterialFunctionAssignment.Structure)
					{
						num += layer.Width;
					}
				}
				if (num > 0.0)
				{
					return num;
				}
			}
			return ((WallType)object_1).Width;
		}
		return 0.0;
	}

	internal static bool a4DohbQdZmFETLQDD6xO()
	{
		return QBmmMpQd3tCnQSC0gvnO == null;
	}
}
