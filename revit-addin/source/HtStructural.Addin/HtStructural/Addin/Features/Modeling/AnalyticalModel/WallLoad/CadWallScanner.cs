using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

internal class CadWallScanner
{
	private readonly Document sTn9b6negNy;

	internal static object lN5kMgQdxcvUuIeAaPvK;

	public CadWallScanner(Document document_1)
	{
		sTn9b6negNy = document_1;
	}

	public List<WallTypeLoadConfig> Sgf9bc2AtKp(ImportInstance importInstance_0)
	{
		List<WallTypeLoadConfig> list = new List<WallTypeLoadConfig>();
		if (importInstance_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = false,
				IncludeNonVisibleObjects = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = ((Element)importInstance_0).get_Geometry(options);
			if (!(geometryElement == null))
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
				Df59bTIZ0t1(geometryElement, sTn9b6negNy, dictionary);
				foreach (KeyValuePair<string, int> item in dictionary)
				{
					if (item.Value > 0)
					{
						list.Add(new WallTypeLoadConfig
						{
							WallTypeName = item.Key,
							Thickness = 200.0,
							DefaultHeight = 3300.0,
							Count = item.Value
						});
					}
				}
				return list.OrderBy((WallTypeLoadConfig c) => c.WallTypeName).ToList();
			}
			return list;
		}
		return list;
	}

	private void Df59bTIZ0t1(GeometryElement geometryElement_0, Document document_1, IDictionary<string, int> idictionary_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if ((object)item != null)
				{
					GeometryObject geometryObject_ = item;
					string text = Kcq9b3bQyMe(document_1, geometryObject_);
					if (!string.IsNullOrWhiteSpace(text) && (item is Line || item is Arc || item is PolyLine || item is Solid || item is Face))
					{
						idictionary_0.TryGetValue(text, out var value);
						idictionary_0[text] = value + 1;
					}
				}
			}
			else
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					Df59bTIZ0t1(instanceGeometry, document_1, idictionary_0);
				}
			}
		}
	}

	private string? Kcq9b3bQyMe(Document document_1, GeometryObject geometryObject_0)
	{
		ElementId graphicsStyleId = geometryObject_0.GraphicsStyleId;
		if (!(graphicsStyleId == ElementId.InvalidElementId))
		{
			if (document_1.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle)
			{
				return graphicsStyle.GraphicsStyleCategory.Name;
			}
			return null;
		}
		return null;
	}

	public List<WallOnBeamItem> YZ19bZOQTVl(ImportInstance importInstance_0, List<ElementId> list_0, string string_0, string? targetDoorLayer, string? targetWindowLayer, string? targetColumnLayer, bool bool_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<WallOnBeamItem> list = new List<WallOnBeamItem>();
		if (importInstance_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return list;
		}
		importInstance_0.GetTransform();
		List<Level> list2 = new List<Level>();
		foreach (ElementId item2 in list_0)
		{
			if (sTn9b6negNy.GetElement(item2) is Level item)
			{
				list2.Add(item);
			}
		}
		Dictionary<string, List<Line>> dictionary = HR59bPw48lG(importInstance_0);
		if (dictionary.TryGetValue(string_0, out var value))
		{
			List<Tuple<XYZ, XYZ>> list3 = new List<Tuple<XYZ, XYZ>>();
			if (!string.IsNullOrWhiteSpace(targetColumnLayer) && dictionary.TryGetValue(targetColumnLayer, out var value2) && value2.Count > 0)
			{
				List<List<Line>> list4 = new List<List<Line>>();
				foreach (Line item3 in value2)
				{
					bool flag = false;
					foreach (List<Line> item4 in list4)
					{
						bool flag2 = false;
						foreach (Line item5 in item4)
						{
							if (!(ygB9bQVnw2A(item3, item5) >= 1.0))
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							item4.Add(item3);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list4.Add(new List<Line> { item3 });
					}
				}
				foreach (List<Line> item6 in list4)
				{
					double num = double.MaxValue;
					double num2 = double.MaxValue;
					double num3 = double.MinValue;
					double num4 = double.MinValue;
					foreach (Line item7 in item6)
					{
						for (int i = 0; i < 2; i++)
						{
							XYZ endPoint = item7.GetEndPoint(i);
							if (!(endPoint.X >= num))
							{
								num = endPoint.X;
							}
							if (!(endPoint.X <= num3))
							{
								num3 = endPoint.X;
							}
							if (!(endPoint.Y >= num2))
							{
								num2 = endPoint.Y;
							}
							if (!(endPoint.Y <= num4))
							{
								num4 = endPoint.Y;
							}
						}
					}
					if (num3 - num < 1.5 && num4 - num2 < 1.5)
					{
						double num5 = 0.16;
						list3.Add(Tuple.Create(new XYZ(num - num5, num2 - num5, 0.0), new XYZ(num3 + num5, num4 + num5, 0.0)));
					}
				}
			}
			List<Line> list5 = new List<Line>();
			foreach (Line item8 in value)
			{
				XYZ endPoint2 = item8.GetEndPoint(0);
				XYZ endPoint3 = item8.GetEndPoint(1);
				bool flag3 = false;
				foreach (Tuple<XYZ, XYZ> item9 in list3)
				{
					if (endPoint2.X >= item9.Item1.X && endPoint2.X <= item9.Item2.X && endPoint2.Y >= item9.Item1.Y && endPoint2.Y <= item9.Item2.Y && endPoint3.X >= item9.Item1.X && endPoint3.X <= item9.Item2.X && endPoint3.Y >= item9.Item1.Y && !(endPoint3.Y > item9.Item2.Y))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					list5.Add(item8);
				}
			}
			value = list5;
			double double_4 = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
			double double_5 = UnitUtils.ConvertToInternalUnits(400.0, UnitTypeId.Millimeters);
			List<Tuple<Line, double>> list6 = (bool_0 ? ctm9bJInhC8(value, double_0) : uRM9bDJ3wVt(value, double_4, double_5));
			List<Line> list7 = new List<Line>();
			if (!string.IsNullOrWhiteSpace(targetDoorLayer) && !string.Equals(targetDoorLayer, string_0, StringComparison.OrdinalIgnoreCase) && !targetDoorLayer.StartsWith("<") && dictionary.TryGetValue(targetDoorLayer, out var value3))
			{
				list7.AddRange(value3);
			}
			List<Tuple<Line, double>> list8 = new List<Tuple<Line, double>>();
			if (list7.Count > 0)
			{
				list8 = (bool_0 ? ctm9bJInhC8(list7, double_0) : uRM9bDJ3wVt(list7, double_4, double_5));
			}
			List<Line> list9 = new List<Line>();
			if (!string.IsNullOrWhiteSpace(targetWindowLayer) && !string.Equals(targetWindowLayer, string_0, StringComparison.OrdinalIgnoreCase) && !targetWindowLayer.StartsWith("<") && dictionary.TryGetValue(targetWindowLayer, out var value4))
			{
				list9.AddRange(value4);
			}
			List<Tuple<Line, double>> list10 = new List<Tuple<Line, double>>();
			if (list9.Count > 0)
			{
				list10 = (bool_0 ? ctm9bJInhC8(list9, double_0) : uRM9bDJ3wVt(list9, double_4, double_5));
			}
			if (list8.Count > 0)
			{
				list6 = xqG9bwaQIjv(list6, list8);
			}
			if (list10.Count > 0)
			{
				list6 = xqG9bwaQIjv(list6, list10);
			}
			List<Level> list11 = (from Level l in new FilteredElementCollector(sTn9b6negNy).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			{
				foreach (Level NOYDNfDOnF5 in list2)
				{
					double elevation = NOYDNfDOnF5.Elevation;
					string name = NOYDNfDOnF5.Name;
					double num6 = 3300.0;
					int num7 = list11.FindIndex((Level l) => l.Id == NOYDNfDOnF5.Id);
					if (num7 < 0 || num7 >= list11.Count - 1)
					{
						if (num7 > 0)
						{
							num6 = UnitUtils.ConvertFromInternalUnits(NOYDNfDOnF5.Elevation - list11[num7 - 1].Elevation, UnitTypeId.Millimeters);
						}
					}
					else
					{
						num6 = UnitUtils.ConvertFromInternalUnits(list11[num7 + 1].Elevation - NOYDNfDOnF5.Elevation, UnitTypeId.Millimeters);
					}
					double num8 = num6 - double_1;
					if (!(num8 >= 0.0))
					{
						num8 = 0.0;
					}
					foreach (Tuple<Line, double> item10 in list6)
					{
						XYZ xYZ = new XYZ(item10.Item1.GetEndPoint(0).X, item10.Item1.GetEndPoint(0).Y, elevation);
						XYZ xYZ2 = new XYZ(item10.Item1.GetEndPoint(1).X, item10.Item1.GetEndPoint(1).Y, elevation);
						double num9 = xYZ.DistanceTo(xYZ2);
						if (!(num9 < UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters)))
						{
							double num10 = Math.Round(UnitUtils.ConvertFromInternalUnits(item10.Item2, UnitTypeId.Millimeters), 0);
							list.Add(new WallOnBeamItem
							{
								WallIdInLink = ElementId.InvalidElementId,
								LevelName = name,
								WallTypeName = $"Tuong CAD (C:{num10}mm)",
								WallLength = Math.Round(UnitUtils.ConvertFromInternalUnits(num9, UnitTypeId.Millimeters), 0),
								WallHeight = Math.Round(num8, 0),
								Thickness = num10,
								LevelElevationFeet = elevation,
								StartPoint = xYZ,
								EndPoint = xYZ2,
								AreaLoad = 0.0,
								BaseLineLoad = 0.0,
								DoorCoefficient = 1.0,
								LineLoad = 0.0,
								IsRemapped = false,
								RealBeamName = "(Chưa quét)",
								DistanceToRealBeam = 0.0,
								RealBeamAnalyticalId = ElementId.InvalidElementId,
								UniqueId = Guid.NewGuid().ToString()
							});
						}
					}
					foreach (Tuple<Line, double> item11 in list8)
					{
						XYZ xYZ3 = new XYZ(item11.Item1.GetEndPoint(0).X, item11.Item1.GetEndPoint(0).Y, elevation);
						XYZ xYZ4 = new XYZ(item11.Item1.GetEndPoint(1).X, item11.Item1.GetEndPoint(1).Y, elevation);
						double num11 = xYZ3.DistanceTo(xYZ4);
						if (!(num11 < UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters)))
						{
							double num12 = Math.Round(UnitUtils.ConvertFromInternalUnits(item11.Item2, UnitTypeId.Millimeters), 0);
							list.Add(new WallOnBeamItem
							{
								WallIdInLink = ElementId.InvalidElementId,
								LevelName = name,
								WallTypeName = $"CAD Cua di (C:{num12}mm)",
								WallLength = Math.Round(UnitUtils.ConvertFromInternalUnits(num11, UnitTypeId.Millimeters), 0),
								WallHeight = 0.0,
								Thickness = num12,
								LevelElevationFeet = elevation,
								StartPoint = xYZ3,
								EndPoint = xYZ4,
								AreaLoad = 0.0,
								BaseLineLoad = 0.0,
								DoorCoefficient = 0.0,
								LineLoad = 0.0,
								IsRemapped = false,
								RealBeamName = "(Chưa quét)",
								DistanceToRealBeam = 0.0,
								RealBeamAnalyticalId = ElementId.InvalidElementId,
								UniqueId = Guid.NewGuid().ToString()
							});
						}
					}
					foreach (Tuple<Line, double> item12 in list10)
					{
						XYZ xYZ5 = new XYZ(item12.Item1.GetEndPoint(0).X, item12.Item1.GetEndPoint(0).Y, elevation);
						XYZ xYZ6 = new XYZ(item12.Item1.GetEndPoint(1).X, item12.Item1.GetEndPoint(1).Y, elevation);
						double num13 = xYZ5.DistanceTo(xYZ6);
						if (!(num13 < UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters)))
						{
							double num14 = Math.Round(UnitUtils.ConvertFromInternalUnits(item12.Item2, UnitTypeId.Millimeters), 0);
							list.Add(new WallOnBeamItem
							{
								WallIdInLink = ElementId.InvalidElementId,
								LevelName = name,
								WallTypeName = $"CAD Cua so (C:{num14}mm)",
								WallLength = Math.Round(UnitUtils.ConvertFromInternalUnits(num13, UnitTypeId.Millimeters), 0),
								WallHeight = 900.0,
								Thickness = num14,
								LevelElevationFeet = elevation,
								StartPoint = xYZ5,
								EndPoint = xYZ6,
								AreaLoad = 0.0,
								BaseLineLoad = 0.0,
								DoorCoefficient = 1.0,
								LineLoad = 0.0,
								IsRemapped = false,
								RealBeamName = "(Chưa quét)",
								DistanceToRealBeam = 0.0,
								RealBeamAnalyticalId = ElementId.InvalidElementId,
								UniqueId = Guid.NewGuid().ToString()
							});
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private Dictionary<string, List<Line>> HR59bPw48lG(ImportInstance importInstance_0)
	{
		Dictionary<string, List<Line>> dictionary = new Dictionary<string, List<Line>>(StringComparer.OrdinalIgnoreCase);
		Options options = new Options
		{
			ComputeReferences = false,
			IncludeNonVisibleObjects = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)importInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			b599bRetDE4(geometryElement, sTn9b6negNy, Transform.Identity, dictionary);
			return dictionary;
		}
		return dictionary;
	}

	private void b599bRetDE4(GeometryElement geometryElement_0, Document document_1, Transform transform_0, Dictionary<string, List<Line>> dictionary_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if ((object)item == null)
				{
					continue;
				}
				GeometryObject geometryObject_ = item;
				string text = Kcq9b3bQyMe(document_1, geometryObject_);
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				if (!dictionary_0.ContainsKey(text))
				{
					dictionary_0[text] = new List<Line>();
				}
				if (!(item is Curve curve))
				{
					if (!(item is PolyLine polyLine))
					{
						continue;
					}
					IList<XYZ> coordinates = polyLine.GetCoordinates();
					for (int i = 0; i < coordinates.Count - 1; i++)
					{
						XYZ xYZ = transform_0.OfPoint(coordinates[i]);
						XYZ xYZ2 = transform_0.OfPoint(coordinates[i + 1]);
						if (!(xYZ.DistanceTo(xYZ2) <= 0.01))
						{
							dictionary_0[text].Add(Line.CreateBound(xYZ, xYZ2));
						}
					}
				}
				else if (curve.IsBound)
				{
					XYZ xYZ3 = transform_0.OfPoint(curve.GetEndPoint(0));
					XYZ xYZ4 = transform_0.OfPoint(curve.GetEndPoint(1));
					if (xYZ3.DistanceTo(xYZ4) > 0.01)
					{
						dictionary_0[text].Add(Line.CreateBound(xYZ3, xYZ4));
					}
				}
			}
			else
			{
				Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				if (symbolGeometry != null)
				{
					b599bRetDE4(symbolGeometry, document_1, transform_1, dictionary_0);
				}
			}
		}
	}

	private List<Tuple<Line, double>> ctm9bJInhC8(List<Line> list_0, double double_0)
	{
		List<Tuple<Line, double>> list = new List<Tuple<Line, double>>();
		double item = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		foreach (Line item2 in list_0)
		{
			if (item2.Length > UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters))
			{
				list.Add(Tuple.Create(item2, item));
			}
		}
		return list;
	}

	private List<Tuple<Line, double>> uRM9bDJ3wVt(List<Line> list_0, double double_0, double double_1)
	{
		List<Tuple<Line, double>> list = new List<Tuple<Line, double>>();
		List<Line> list2 = list_0.Where((Line l) => l.Length > UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters)).ToList();
		HashSet<int> hashSet = new HashSet<int>();
		double d = Math.PI / 60.0;
		for (int num = 0; num < list2.Count; num++)
		{
			if (hashSet.Contains(num))
			{
				continue;
			}
			Line line = list2[num];
			hashSet.Add(num);
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			double length = line.Length;
			int num2 = -1;
			double num3 = double.MaxValue;
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				if (hashSet.Contains(num4))
				{
					continue;
				}
				Line line2 = list2[num4];
				XYZ endPoint3 = line2.GetEndPoint(0);
				XYZ endPoint4 = line2.GetEndPoint(1);
				XYZ source = (endPoint4 - endPoint3).Normalize();
				if (Math.Abs(xYZ.DotProduct(source)) < Math.Cos(d))
				{
					continue;
				}
				double num5 = urH9bbt3NFL(endPoint, xYZ, endPoint3, endPoint4);
				if (!(num5 < double_0) && !(num5 > double_1))
				{
					double num6 = caN9bvAfj7B(endPoint, endPoint2, endPoint3, endPoint4, xYZ);
					double num7 = Math.Min(length, line2.Length);
					double num8 = ((num7 <= 0.0) ? 0.0 : (num6 / num7));
					if (!(num6 < UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters)) && !(num8 < 0.2) && (num7 >= UnitUtils.ConvertToInternalUnits(500.0, UnitTypeId.Millimeters) || !(num8 < 0.5)) && num5 < num3)
					{
						num3 = num5;
						num2 = num4;
					}
				}
			}
			if (num2 < 0)
			{
				continue;
			}
			hashSet.Add(num2);
			Line line3 = list2[num2];
			XYZ xYZ2 = (endPoint + endPoint2) / 2.0;
			XYZ xYZ3 = (line3.GetEndPoint(0) + line3.GetEndPoint(1)) / 2.0;
			XYZ xyz_ = (xYZ2 + xYZ3) / 2.0;
			List<XYZ> list3 = new List<XYZ>
			{
				KfS9bGU1ge3(endPoint, xyz_, xYZ),
				KfS9bGU1ge3(endPoint2, xyz_, xYZ),
				KfS9bGU1ge3(line3.GetEndPoint(0), xyz_, xYZ),
				KfS9bGU1ge3(line3.GetEndPoint(1), xyz_, xYZ)
			};
			double num9 = 0.0;
			XYZ endpoint = list3[0];
			XYZ endpoint2 = list3[1];
			for (int num10 = 0; num10 < list3.Count; num10++)
			{
				for (int num11 = num10 + 1; num11 < list3.Count; num11++)
				{
					double num12 = list3[num10].DistanceTo(list3[num11]);
					if (!(num12 <= num9))
					{
						num9 = num12;
						endpoint = list3[num10];
						endpoint2 = list3[num11];
					}
				}
			}
			if (num9 > UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters))
			{
				list.Add(Tuple.Create(Line.CreateBound(endpoint, endpoint2), num3));
			}
		}
		return list;
	}

	private double urH9bbt3NFL(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		XYZ source = new XYZ(0.0 - xyz_1.Y, xyz_1.X, 0.0).Normalize();
		double val = Math.Abs((xyz_2 - xyz_0).DotProduct(source));
		double val2 = Math.Abs((xyz_3 - xyz_0).DotProduct(source));
		return Math.Min(Math.Abs(((xyz_2 + xyz_3) / 2.0 - xyz_0).DotProduct(source)), Math.Min(val, val2));
	}

	private double caN9bvAfj7B(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4)
	{
		double val = (xyz_0 - xyz_0).DotProduct(xyz_4);
		double val2 = (xyz_1 - xyz_0).DotProduct(xyz_4);
		double val3 = (xyz_2 - xyz_0).DotProduct(xyz_4);
		double val4 = (xyz_3 - xyz_0).DotProduct(xyz_4);
		double val5 = Math.Min(val, val2);
		double val6 = Math.Max(val, val2);
		double val7 = Math.Min(val3, val4);
		double val8 = Math.Max(val3, val4);
		double num = Math.Max(val5, val7);
		double num2 = Math.Min(val6, val8);
		return Math.Max(0.0, num2 - num);
	}

	private double xva9bBmaARW(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		return (xyz_0 - xyz_1).CrossProduct(xyz_2).GetLength();
	}

	private XYZ KfS9bGU1ge3(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return xyz_1 + xyz_2 * num;
	}

	private bool PJu9bhAbdZn(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4)
	{
		return caN9bvAfj7B(xyz_0, xyz_1, xyz_2, xyz_3, xyz_4) > UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
	}

	private List<Tuple<Line, double>> xqG9bwaQIjv(List<Tuple<Line, double>> list_0, List<Tuple<Line, double>> list_1)
	{
		if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list_0;
		}
		double num = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
		List<Tuple<Line, double>> list = new List<Tuple<Line, double>>();
		foreach (Tuple<Line, double> item in list_0)
		{
			XYZ endPoint = item.Item1.GetEndPoint(0);
			XYZ endPoint2 = item.Item1.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			double num3 = endPoint.DistanceTo(endPoint2);
			List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
			foreach (Tuple<Line, double> item2 in list_1)
			{
				XYZ endPoint3 = item2.Item1.GetEndPoint(0);
				XYZ endPoint4 = item2.Item1.GetEndPoint(1);
				XYZ source = (endPoint4 - endPoint3).Normalize();
				if (!(Math.Abs(xYZ.DotProduct(source)) < 0.99) && !(xva9bBmaARW(endPoint3, endPoint, xYZ) > num))
				{
					double val = (endPoint3 - endPoint).DotProduct(xYZ);
					double val2 = (endPoint4 - endPoint).DotProduct(xYZ);
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					double num4 = Math.Max(0.0, val3);
					double num5 = Math.Min(num3, val4);
					if (num5 - num4 > num2)
					{
						list2.Add(Tuple.Create(num4, num5));
					}
				}
			}
			if (list2.Count != 0)
			{
				list2 = list2.OrderBy((Tuple<double, double> x) => x.Item1).ToList();
				List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
				list3.Add(list2[0]);
				for (int num6 = 1; num6 < list2.Count; num6++)
				{
					Tuple<double, double> tuple = list3[list3.Count - 1];
					Tuple<double, double> tuple2 = list2[num6];
					if (tuple2.Item1 > tuple.Item2 + 0.0001)
					{
						list3.Add(tuple2);
					}
					else
					{
						list3[list3.Count - 1] = Tuple.Create(tuple.Item1, Math.Max(tuple.Item2, tuple2.Item2));
					}
				}
				double num7 = 0.0;
				foreach (Tuple<double, double> item3 in list3)
				{
					if (!(item3.Item1 - num7 <= num2))
					{
						XYZ endpoint = endPoint + xYZ * num7;
						XYZ endpoint2 = endPoint + xYZ * item3.Item1;
						list.Add(Tuple.Create(Line.CreateBound(endpoint, endpoint2), item.Item2));
					}
					num7 = Math.Max(num7, item3.Item2);
				}
				if (num3 - num7 > num2)
				{
					XYZ endpoint3 = endPoint + xYZ * num7;
					XYZ endpoint4 = endPoint + xYZ * num3;
					list.Add(Tuple.Create(Line.CreateBound(endpoint3, endpoint4), item.Item2));
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private double ygB9bQVnw2A(Line line_0, Line line_1)
	{
		double val = line_0.GetEndPoint(0).DistanceTo(line_1.GetEndPoint(0));
		double val2 = line_0.GetEndPoint(0).DistanceTo(line_1.GetEndPoint(1));
		double val3 = line_0.GetEndPoint(1).DistanceTo(line_1.GetEndPoint(0));
		return Math.Min(val2: Math.Min(val3, line_0.GetEndPoint(1).DistanceTo(line_1.GetEndPoint(1))), val1: Math.Min(val, val2));
	}

	internal static bool PxJSl9QdmpR68RUrMFpW()
	{
		return lN5kMgQdxcvUuIeAaPvK == null;
	}
}
