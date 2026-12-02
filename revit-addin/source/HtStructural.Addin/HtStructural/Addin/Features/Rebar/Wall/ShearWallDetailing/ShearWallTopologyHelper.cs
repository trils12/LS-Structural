using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class ShearWallTopologyHelper
{
	public static double vPrnOUY3RXZ;

	public static double qj5nOLCg2eE;

	internal static object vlRxDShdpOZ2N5xKaMS6;

	public static List<ShearWallSegment> Jrfn7zvmXJG(List<ShearWallSegment> list_0)
	{
		List<ShearWallSegment> list = new List<ShearWallSegment>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		if (!list_0.Any((ShearWallSegment s) => s.IsSubSegment))
		{
			int num = 1;
			{
				foreach (ShearWallSegment item in list_0)
				{
					string text = ((!string.IsNullOrEmpty(item.Name)) ? item.Name : $"W{num}");
					if (text.StartsWith("W") && int.TryParse(text.Substring(1), out var result))
					{
						num = Math.Max(num, result);
					}
					List<ShearWallOpening> list2 = ((item.Openings == null) ? new List<ShearWallOpening>() : (from op in item.Openings
						where !(op.OffsetZ >= 1500.0) && op.Width > 100.0
						orderby op.OffsetX
						select op).ToList());
					if (list2.Count != 0)
					{
						XYZ startPoint = item.StartPoint;
						XYZ endPoint = item.EndPoint;
						double num2 = item.Length * 304.8;
						XYZ xYZ = (endPoint - startPoint).Normalize();
						double num3 = 0.0;
						int num4 = 0;
						foreach (ShearWallOpening item2 in list2)
						{
							double offsetX = item2.OffsetX;
							double val = item2.OffsetX + item2.Width;
							if (!(offsetX <= num3 + 50.0))
							{
								char value = (char)(97 + num4);
								ShearWallSegment shearWallSegment2 = new ShearWallSegment
								{
									Id = item.Id * 100 + num4,
									ParentWallId = item.Id,
									ParentWallName = text,
									IsSubSegment = true,
									SubSegmentIndex = num4,
									Name = $"{text}{value}",
									StartPoint = startPoint + xYZ * (num3 / 304.8),
									EndPoint = startPoint + xYZ * (offsetX / 304.8),
									Thickness = item.Thickness,
									WallElement = item.WallElement
								};
								if (item.Openings != null)
								{
									foreach (ShearWallOpening opening in item.Openings)
									{
										shearWallSegment2.Openings.Add(opening);
									}
								}
								list.Add(shearWallSegment2);
								num4++;
							}
							num3 = Math.Max(num3, val);
						}
						if (!(num3 >= num2 - 50.0))
						{
							char value2 = (char)(97 + num4);
							ShearWallSegment shearWallSegment3 = new ShearWallSegment
							{
								Id = item.Id * 100 + num4,
								ParentWallId = item.Id,
								ParentWallName = text,
								IsSubSegment = true,
								SubSegmentIndex = num4,
								Name = $"{text}{value2}",
								StartPoint = startPoint + xYZ * (num3 / 304.8),
								EndPoint = endPoint,
								Thickness = item.Thickness,
								WallElement = item.WallElement
							};
							if (item.Openings != null)
							{
								foreach (ShearWallOpening opening2 in item.Openings)
								{
									shearWallSegment3.Openings.Add(opening2);
								}
							}
							list.Add(shearWallSegment3);
						}
						num++;
					}
					else
					{
						item.Name = text;
						list.Add(item);
						num++;
					}
				}
				return list;
			}
		}
		return list_0;
	}

	public static double VS6nOVAw3ix(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = xyz_1.DistanceTo(xyz_2);
		num *= num;
		if (num != 0.0)
		{
			double val = ((xyz_0.X - xyz_1.X) * (xyz_2.X - xyz_1.X) + (xyz_0.Y - xyz_1.Y) * (xyz_2.Y - xyz_1.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			XYZ source = new XYZ(xyz_1.X + val * (xyz_2.X - xyz_1.X), xyz_1.Y + val * (xyz_2.Y - xyz_1.Y), 0.0);
			return new XYZ(xyz_0.X, xyz_0.Y, 0.0).DistanceTo(source);
		}
		return xyz_0.DistanceTo(xyz_1);
	}

	public static XYZ tq6nOnV9st2(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = xyz_1.DistanceTo(xyz_2);
		num *= num;
		if (num != 0.0)
		{
			double val = ((xyz_0.X - xyz_1.X) * (xyz_2.X - xyz_1.X) + (xyz_0.Y - xyz_1.Y) * (xyz_2.Y - xyz_1.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			return new XYZ(xyz_1.X + val * (xyz_2.X - xyz_1.X), xyz_1.Y + val * (xyz_2.Y - xyz_1.Y), 0.0);
		}
		return xyz_1;
	}

	public static List<ShearWallTopologySegment> di6nOsiKRJ6(ShearWallStory shearWallStory_0)
	{
		List<ShearWallTopologySegment> list = new List<ShearWallTopologySegment>();
		if (shearWallStory_0 == null || shearWallStory_0.Segments.Count == 0)
		{
			return list;
		}
		foreach (ShearWallSegment segment in shearWallStory_0.Segments)
		{
			double z = segment.StartPoint.Z;
			double num = shearWallStory_0.Height;
			if (segment.WallElement != null)
			{
				Parameter parameter = segment.WallElement.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					num = parameter.AsDouble();
				}
			}
			double topZ = z + num;
			XYZ xYZ = new XYZ(segment.StartPoint.X, segment.StartPoint.Y, 0.0);
			XYZ xYZ2 = new XYZ(segment.EndPoint.X, segment.EndPoint.Y, 0.0);
			double num2 = xYZ.DistanceTo(xYZ2);
			if (num2 < 10.0 * qj5nOLCg2eE)
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ norm = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0);
			ShearWallTopologySegment shearWallTopologySegment = new ShearWallTopologySegment
			{
				Id = segment.Id
			};
			Element wallElement = segment.WallElement;
			object obj;
			if (wallElement != null)
			{
				obj = wallElement.Id;
				if (obj != null)
				{
					goto IL_00b6;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_00b6;
			IL_00b6:
			shearWallTopologySegment.WallId = (ElementId)obj;
			shearWallTopologySegment.Start = xYZ;
			shearWallTopologySegment.End = xYZ2;
			shearWallTopologySegment.Dir = xYZ3;
			shearWallTopologySegment.Norm = norm;
			shearWallTopologySegment.Thickness = segment.Thickness;
			shearWallTopologySegment.Length = num2;
			shearWallTopologySegment.BotZ = z;
			shearWallTopologySegment.TopZ = topZ;
			shearWallTopologySegment.Segment = segment;
			shearWallTopologySegment.Story = shearWallStory_0;
			list.Add(shearWallTopologySegment);
		}
		for (int i = 0; i < list.Count; i++)
		{
			ShearWallTopologySegment shearWallTopologySegment2 = list[i];
			for (int j = 0; j < list.Count; j++)
			{
				if (i == j)
				{
					continue;
				}
				ShearWallTopologySegment shearWallTopologySegment3 = list[j];
				if (Math.Abs(shearWallTopologySegment2.BotZ - shearWallTopologySegment3.BotZ) > vPrnOUY3RXZ)
				{
					continue;
				}
				if (!(VS6nOVAw3ix(shearWallTopologySegment2.Start, shearWallTopologySegment3.Start, shearWallTopologySegment3.End) >= shearWallTopologySegment3.Thickness / 2.0 + vPrnOUY3RXZ))
				{
					shearWallTopologySegment2.ConnStart = shearWallTopologySegment3;
					XYZ xYZ4 = tq6nOnV9st2(shearWallTopologySegment2.Start, shearWallTopologySegment3.Start, shearWallTopologySegment3.End);
					if (xYZ4.DistanceTo(shearWallTopologySegment3.Start) > vPrnOUY3RXZ && xYZ4.DistanceTo(shearWallTopologySegment3.End) > vPrnOUY3RXZ)
					{
						double distFromStart = shearWallTopologySegment3.Start.DistanceTo(xYZ4);
						shearWallTopologySegment3.MidConns.Add(new ShearWallMidConnection
						{
							Id = shearWallTopologySegment2.Id,
							DistFromStart = distFromStart,
							Thickness = shearWallTopologySegment2.Thickness
						});
					}
				}
				if (VS6nOVAw3ix(shearWallTopologySegment2.End, shearWallTopologySegment3.Start, shearWallTopologySegment3.End) < shearWallTopologySegment3.Thickness / 2.0 + vPrnOUY3RXZ)
				{
					shearWallTopologySegment2.ConnEnd = shearWallTopologySegment3;
					XYZ xYZ5 = tq6nOnV9st2(shearWallTopologySegment2.End, shearWallTopologySegment3.Start, shearWallTopologySegment3.End);
					if (xYZ5.DistanceTo(shearWallTopologySegment3.Start) > vPrnOUY3RXZ && xYZ5.DistanceTo(shearWallTopologySegment3.End) > vPrnOUY3RXZ)
					{
						double distFromStart2 = shearWallTopologySegment3.Start.DistanceTo(xYZ5);
						shearWallTopologySegment3.MidConns.Add(new ShearWallMidConnection
						{
							Id = shearWallTopologySegment2.Id,
							DistFromStart = distFromStart2,
							Thickness = shearWallTopologySegment2.Thickness
						});
					}
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			ShearWallTopologySegment shearWallTopologySegment4 = list[k];
			for (int l = 0; l < list.Count; l++)
			{
				if (k == l)
				{
					continue;
				}
				ShearWallTopologySegment shearWallTopologySegment5 = list[l];
				if (!(shearWallTopologySegment4.Start.DistanceTo(shearWallTopologySegment5.Start) >= vPrnOUY3RXZ) && shearWallTopologySegment4.End.DistanceTo(shearWallTopologySegment5.End) < vPrnOUY3RXZ)
				{
					if (!(shearWallTopologySegment5.BotZ >= shearWallTopologySegment4.BotZ - vPrnOUY3RXZ))
					{
						shearWallTopologySegment4.IsBottom = false;
					}
					if (shearWallTopologySegment5.TopZ > shearWallTopologySegment4.TopZ + vPrnOUY3RXZ)
					{
						shearWallTopologySegment4.IsTop = false;
					}
				}
			}
		}
		foreach (ShearWallTopologySegment item in list)
		{
			double thickness = item.Thickness;
			double length = item.Length;
			double num3 = ((item.ConnStart == null) ? thickness : item.ConnStart.Thickness);
			double num4 = ((item.ConnEnd == null) ? thickness : item.ConnEnd.Thickness);
			item.ExtStart = 0.0;
			if (item.ConnStart != null && Math.Abs(item.Dir.X * item.ConnStart.Dir.X + item.Dir.Y * item.ConnStart.Dir.Y) < 0.5)
			{
				item.ExtStart = num3 / 2.0;
			}
			item.ExtEnd = 0.0;
			if (item.ConnEnd != null && Math.Abs(item.Dir.X * item.ConnEnd.Dir.X + item.Dir.Y * item.ConnEnd.Dir.Y) < 0.5)
			{
				item.ExtEnd = num4 / 2.0;
			}
			item.PhysStart = item.Start - item.Dir * item.ExtStart;
			item.PhysEnd = item.End + item.Dir * item.ExtEnd;
			item.PhysLength = length + item.ExtStart + item.ExtEnd;
			double num5 = ((item.ConnStart == null) ? 0.0 : num3);
			double num6 = ((item.ConnEnd == null) ? 0.0 : num4);
			item.ClearLength = Math.Max(0.1, item.PhysLength - num5 - num6);
			item.LcFixed = Math.Max(2.0 * thickness, item.PhysLength * 0.2);
			item.LcStart = 0.0;
			if (item.Segment.CustomLcStart.HasValue)
			{
				double num7 = item.Segment.CustomLcStart.Value * qj5nOLCg2eE;
				item.LcStart = ((num7 <= 0.01) ? 0.0 : num7);
			}
			item.LcEnd = 0.0;
			if (item.Segment.CustomLcEnd.HasValue)
			{
				double num8 = item.Segment.CustomLcEnd.Value * qj5nOLCg2eE;
				item.LcEnd = ((num8 <= 0.01) ? 0.0 : num8);
			}
			item.LcMidLeft = 0.0;
			if (item.Segment.CustomLcMidLeft.HasValue)
			{
				item.LcMidLeft = item.Segment.CustomLcMidLeft.Value * qj5nOLCg2eE;
			}
			item.LcMidRight = 0.0;
			if (item.Segment.CustomLcMidRight.HasValue)
			{
				item.LcMidRight = item.Segment.CustomLcMidRight.Value * qj5nOLCg2eE;
			}
			item.CustomBdVertCountStart = item.Segment.CustomBdVertCountStart;
			item.CustomBdVertCountEnd = item.Segment.CustomBdVertCountEnd;
			item.CustomBdVertCountMid = item.Segment.CustomBdVertCountMid;
		}
		return list;
	}

	public static void n4hnOH759TM(ShearWallStory shearWallStory_0)
	{
		if (shearWallStory_0 == null || shearWallStory_0.CachedTopology == null || shearWallStory_0.CachedTopology.Count == 0)
		{
			return;
		}
		foreach (ShearWallTopologySegment item in shearWallStory_0.CachedTopology)
		{
			if (item.Segment != null)
			{
				item.LcStart = 0.0;
				if (item.Segment.CustomLcStart.HasValue)
				{
					double num = item.Segment.CustomLcStart.Value * qj5nOLCg2eE;
					item.LcStart = ((num <= 0.01) ? 0.0 : num);
				}
				item.LcEnd = 0.0;
				if (item.Segment.CustomLcEnd.HasValue)
				{
					double num2 = item.Segment.CustomLcEnd.Value * qj5nOLCg2eE;
					item.LcEnd = ((num2 <= 0.01) ? 0.0 : num2);
				}
				item.LcMidLeft = 0.0;
				if (item.Segment.CustomLcMidLeft.HasValue)
				{
					item.LcMidLeft = item.Segment.CustomLcMidLeft.Value * qj5nOLCg2eE;
				}
				item.LcMidRight = 0.0;
				if (item.Segment.CustomLcMidRight.HasValue)
				{
					item.LcMidRight = item.Segment.CustomLcMidRight.Value * qj5nOLCg2eE;
				}
				item.CustomBdVertCountStart = item.Segment.CustomBdVertCountStart;
				item.CustomBdVertCountEnd = item.Segment.CustomBdVertCountEnd;
				item.CustomBdVertCountMid = item.Segment.CustomBdVertCountMid;
			}
		}
	}

	static ShearWallTopologyHelper()
	{
		vPrnOUY3RXZ = 125.0 / 762.0;
		qj5nOLCg2eE = 0.0032808398950131233;
	}

	internal static bool Yu8ehHhdtoR0doaKc3mO()
	{
		return vlRxDShdpOZ2N5xKaMS6 == null;
	}
}
