using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public sealed class FloorRebarHostContext
{
	[CompilerGenerated]
	private Element TWuit2JPeqZ;

	[CompilerGenerated]
	private FloorRebarHostMode na9itfiscLf;

	[CompilerGenerated]
	private XYZ MFkitISvHO9;

	[CompilerGenerated]
	private XYZ zS6ity6EQjU;

	[CompilerGenerated]
	private XYZ cTeitSERak3;

	[CompilerGenerated]
	private XYZ TeoitWxcjxK;

	[CompilerGenerated]
	private XYZ iMcit8vMvVK;

	[CompilerGenerated]
	private double TBmit5W5dKc;

	internal static object qsT23jQitOgpWBRvUI5m;

	public Element Host
	{
		[CompilerGenerated]
		get
		{
			return TWuit2JPeqZ;
		}
		[CompilerGenerated]
		private set
		{
			TWuit2JPeqZ = value;
		}
	}

	public FloorRebarHostMode HostMode
	{
		[CompilerGenerated]
		get
		{
			return na9itfiscLf;
		}
		[CompilerGenerated]
		private set
		{
			na9itfiscLf = value;
		}
	}

	public XYZ SurfaceOrigin
	{
		[CompilerGenerated]
		get
		{
			return MFkitISvHO9;
		}
		[CompilerGenerated]
		private set
		{
			MFkitISvHO9 = value;
		}
	}

	public XYZ CenterOrigin
	{
		[CompilerGenerated]
		get
		{
			return zS6ity6EQjU;
		}
		[CompilerGenerated]
		private set
		{
			zS6ity6EQjU = value;
		}
	}

	public XYZ AxisU
	{
		[CompilerGenerated]
		get
		{
			return cTeitSERak3;
		}
		[CompilerGenerated]
		private set
		{
			cTeitSERak3 = value;
		}
	}

	public XYZ AxisV
	{
		[CompilerGenerated]
		get
		{
			return TeoitWxcjxK;
		}
		[CompilerGenerated]
		private set
		{
			TeoitWxcjxK = value;
		}
	}

	public XYZ Normal
	{
		[CompilerGenerated]
		get
		{
			return iMcit8vMvVK;
		}
		[CompilerGenerated]
		private set
		{
			iMcit8vMvVK = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return TBmit5W5dKc;
		}
		[CompilerGenerated]
		private set
		{
			TBmit5W5dKc = value;
		}
	}

	public bool IsWall => HostMode == FloorRebarHostMode.VerticalWall;

	public bool SupportsPlanDetail => HostMode == FloorRebarHostMode.HorizontalSlab;

	public XYZ uM8itJlT0vk(XYZ xyz_4)
	{
		return KOditXKQgtb(xyz_4, CenterOrigin, Normal);
	}

	public XYZ hTsitDixLes(int int_0, double double_1)
	{
		if (IsWall)
		{
			double num = Math.Max(0.0, Thickness / 2.0 - double_1);
			if (int_0 == 0)
			{
				return CenterOrigin - Normal * num;
			}
			return CenterOrigin + Normal * num;
		}
		double num2 = ((int_0 == 0) ? (Thickness - double_1) : double_1);
		return SurfaceOrigin - Normal * num2;
	}

	public XYZ NRwitbTTtSY(int int_0)
	{
		if (!IsWall)
		{
			if (int_0 == 0)
			{
				return Normal;
			}
			return -Normal;
		}
		if (int_0 != 0)
		{
			return -Normal;
		}
		return Normal;
	}

	public static FloorRebarHostContext b2jitv2Dqat(Element element_1, FloorRebarHostMode floorRebarHostMode_1)
	{
		if (element_1 != null)
		{
			return floorRebarHostMode_1 switch
			{
				FloorRebarHostMode.VerticalWall => yKHitGIdJad(element_1), 
				FloorRebarHostMode.SlopedSlab => fYTithm2hQ3(element_1, bool_0: true), 
				_ => fYTithm2hQ3(element_1, bool_0: false), 
			};
		}
		throw new ArgumentNullException("host");
	}

	public XYZ EOBitB66pR6(XYZ xyz_4, bool bool_0, XYZ xyz_5, XYZ xyz_6)
	{
		XYZ xYZ = Sapit0IwsuI(xyz_4, Normal);
		if (xYZ.IsZeroLength())
		{
			throw new InvalidOperationException("Hai điểm xác định thanh thép quá gần nhau.");
		}
		xYZ = xYZ.Normalize();
		XYZ xYZ2 = AxisU;
		XYZ xYZ3 = AxisV;
		if ((HostMode == FloorRebarHostMode.HorizontalSlab) & bool_0)
		{
			xYZ2 = Sapit0IwsuI(xyz_5, Normal).Normalize();
			xYZ3 = Sapit0IwsuI(xyz_6, Normal).Normalize();
		}
		XYZ xYZ4 = ((Math.Abs(xYZ.DotProduct(xYZ2)) < Math.Abs(xYZ.DotProduct(xYZ3))) ? xYZ3 : xYZ2);
		if (!(xYZ.DotProduct(xYZ4) < 0.0))
		{
			return xYZ4;
		}
		return -xYZ4;
	}

	private static FloorRebarHostContext yKHitGIdJad(Element element_1)
	{
		if (element_1 is Wall wall)
		{
			Line obj = (wall.Location as LocationCurve)?.Curve as Line;
			if (!(obj == null))
			{
				XYZ xYZ = obj.Direction.Normalize();
				XYZ xYZ2 = wall.Orientation.Normalize();
				XYZ xYZ3 = xYZ2.CrossProduct(xYZ);
				if (xYZ3.IsZeroLength())
				{
					throw new InvalidOperationException("Không xác định được mặt phẳng vách.");
				}
				xYZ3 = xYZ3.Normalize();
				if (xYZ3.DotProduct(XYZ.BasisZ) < 0.0)
				{
					xYZ3 = -xYZ3;
				}
				XYZ endPoint = obj.GetEndPoint(0);
				return new FloorRebarHostContext
				{
					Host = element_1,
					HostMode = FloorRebarHostMode.VerticalWall,
					SurfaceOrigin = endPoint + xYZ2 * (wall.Width / 2.0),
					CenterOrigin = endPoint,
					AxisU = xYZ,
					AxisV = xYZ3,
					Normal = xYZ2,
					Thickness = wall.Width
				};
			}
			throw new InvalidOperationException("Phiên bản đầu chỉ hỗ trợ vách thẳng.");
		}
		throw new InvalidOperationException("Tab Vách đứng chỉ nhận đối tượng Wall.");
	}

	private static FloorRebarHostContext fYTithm2hQ3(Element element_1, bool bool_0)
	{
		Floor obj = element_1 as Floor;
		bool flag = element_1.Category != null && element_1.Category.Id.bqynAg4Pog4() == -2001300;
		if (obj == null && (bool_0 || !flag))
		{
			throw new InvalidOperationException((!bool_0) ? "Tab Sàn ngang chỉ nhận Floor hoặc Structural Foundation." : "Tab Sàn nghiêng chỉ nhận đối tượng Floor.");
		}
		PlanarFace planarFace = lL5itw7aT7S(element_1);
		if (!(planarFace == null))
		{
			XYZ xYZ = planarFace.FaceNormal.Normalize();
			if (xYZ.Z < 0.0)
			{
				xYZ = -xYZ;
			}
			bool flag2 = Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) < 0.9999;
			if (!bool_0 || flag2)
			{
				if (!(!bool_0 & flag2))
				{
					double num = JZ4it6ls6Ih(element_1, xYZ, planarFace);
					if (num >= 1.0.UkxndTOb2wG())
					{
						XYZ xYZ2;
						if (flag2)
						{
							xYZ2 = Sapit0IwsuI(XYZ.BasisZ, xYZ);
							if (xYZ2.IsZeroLength())
							{
								xYZ2 = Sapit0IwsuI(XYZ.BasisX, xYZ);
							}
							xYZ2 = xYZ2.Normalize();
						}
						else
						{
							xYZ2 = XYZ.BasisX;
						}
						XYZ axisV = xYZ.CrossProduct(xYZ2).Normalize();
						XYZ origin = planarFace.Origin;
						return new FloorRebarHostContext
						{
							Host = element_1,
							HostMode = (bool_0 ? FloorRebarHostMode.SlopedSlab : FloorRebarHostMode.HorizontalSlab),
							SurfaceOrigin = origin,
							CenterOrigin = origin - xYZ * (num / 2.0),
							AxisU = xYZ2,
							AxisV = axisV,
							Normal = xYZ,
							Thickness = num
						};
					}
					throw new InvalidOperationException("Không xác định được chiều dày sàn.");
				}
				throw new InvalidOperationException("Sàn đã chọn là sàn nghiêng. Hãy dùng tab Sàn nghiêng.");
			}
			throw new InvalidOperationException("Sàn đã chọn không có độ dốc. Hãy dùng tab Sàn ngang.");
		}
		throw new InvalidOperationException("Không tìm thấy mặt trên phẳng của sàn.");
	}

	private static PlanarFace lL5itw7aT7S(Element element_1)
	{
		if (element_1 is HostObject hostObject)
		{
			try
			{
				IList<Reference> topFaces = HostObjectUtils.GetTopFaces(hostObject);
				if (topFaces != null && topFaces.Count > 0)
				{
					foreach (Reference item in topFaces)
					{
						if (element_1.GetGeometryObjectFromReference(item) is PlanarFace result)
						{
							return result;
						}
					}
				}
			}
			catch
			{
			}
		}
		return sHqitQi4QhJ(element_1);
	}

	private static PlanarFace sHqitQi4QhJ(Element element_1)
	{
		PlanarFace planarFace = null;
		double num = -1.0;
		foreach (Solid item in SlabGeometryHelper.V9KnF9ORWXd(element_1))
		{
			if (item == null || item.Volume < 1E-09)
			{
				continue;
			}
			foreach (Face face3 in item.Faces)
			{
				PlanarFace planarFace2 = face3 as PlanarFace;
				if (!(planarFace2 == null) && !(planarFace2.FaceNormal.Z <= 0.01) && !(face3.Area <= num))
				{
					planarFace = planarFace2;
					num = face3.Area;
				}
			}
		}
		if (planarFace == null)
		{
			foreach (Solid item2 in SlabGeometryHelper.V9KnF9ORWXd(element_1))
			{
				if (item2 == null || item2.Volume < 1E-09)
				{
					continue;
				}
				foreach (Face face4 in item2.Faces)
				{
					if (face4 is PlanarFace planarFace3 && face4.Area > num)
					{
						planarFace = planarFace3;
						num = face4.Area;
					}
				}
			}
		}
		return planarFace;
	}

	private static double JZ4it6ls6Ih(Element element_1, XYZ xyz_4, object object_1)
	{
		if (element_1 != null)
		{
			Document document = element_1.Document;
			if (element_1 is Floor floor)
			{
				FloorType floorType = floor.FloorType ?? (document.GetElement(floor.GetTypeId()) as FloorType);
				if (floorType != null)
				{
					try
					{
						CompoundStructure compoundStructure = floorType.GetCompoundStructure();
						if (compoundStructure != null)
						{
							double width = compoundStructure.GetWidth();
							if (!(width <= 0.001))
							{
								return width;
							}
						}
					}
					catch
					{
					}
				}
			}
			BuiltInParameter[] array = new BuiltInParameter[4]
			{
				BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM,
				BuiltInParameter.STRUCTURAL_FOUNDATION_THICKNESS,
				BuiltInParameter.FAMILY_THICKNESS_PARAM,
				BuiltInParameter.FAMILY_THICKNESS_PARAM
			};
			BuiltInParameter[] array2 = array;
			foreach (BuiltInParameter parameterId in array2)
			{
				try
				{
					Parameter parameter = element_1.get_Parameter(parameterId);
					if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
					{
						double num = parameter.AsDouble();
						if (num > 0.001)
						{
							return num;
						}
					}
				}
				catch
				{
				}
			}
			ElementId typeId = element_1.GetTypeId();
			if (typeId != ElementId.InvalidElementId)
			{
				Element element = document.GetElement(typeId);
				if (element != null)
				{
					array2 = array;
					foreach (BuiltInParameter parameterId2 in array2)
					{
						try
						{
							Parameter parameter2 = element.get_Parameter(parameterId2);
							if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
							{
								double num2 = parameter2.AsDouble();
								if (num2 > 0.001)
								{
									return num2;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			if (element_1 is HostObject hostObject && (GeometryObject)object_1 != null)
			{
				try
				{
					IList<Reference> bottomFaces = HostObjectUtils.GetBottomFaces(hostObject);
					if (bottomFaces != null && bottomFaces.Count > 0)
					{
						foreach (Reference item in bottomFaces)
						{
							if (element_1.GetGeometryObjectFromReference(item) is PlanarFace planarFace)
							{
								double num3 = Math.Abs((((PlanarFace)object_1).Origin - planarFace.Origin).DotProduct(xyz_4));
								if (!(num3 <= 0.001))
								{
									return num3;
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			if ((GeometryObject)object_1 != null)
			{
				try
				{
					double num4 = -1.0;
					PlanarFace planarFace2 = null;
					foreach (Solid item2 in SlabGeometryHelper.V9KnF9ORWXd(element_1))
					{
						if (item2 == null || item2.Volume < 1E-09)
						{
							continue;
						}
						foreach (Face face in item2.Faces)
						{
							if (face is PlanarFace planarFace3 && planarFace3.FaceNormal.DotProduct(xyz_4) < -0.7 && planarFace3.Area > num4)
							{
								planarFace2 = planarFace3;
								num4 = planarFace3.Area;
							}
						}
					}
					if (planarFace2 != null)
					{
						double num5 = Math.Abs((((PlanarFace)object_1).Origin - planarFace2.Origin).DotProduct(xyz_4));
						if (!(num5 <= 0.001))
						{
							return num5;
						}
					}
				}
				catch
				{
				}
			}
			string[] array3 = new string[10] { "Thickness", "Chiều dày", "Độ dày", "Chieu day", "Do day", "Thickness (h)", "h", "H", "T", "t" };
			string[] array4 = array3;
			foreach (string name in array4)
			{
				try
				{
					Parameter parameter3 = element_1.LookupParameter(name);
					if (parameter3 != null && parameter3.HasValue && parameter3.StorageType == StorageType.Double)
					{
						double num6 = parameter3.AsDouble();
						if (num6 > 0.001)
						{
							return num6;
						}
					}
				}
				catch
				{
				}
			}
			if (typeId != ElementId.InvalidElementId)
			{
				Element element2 = document.GetElement(typeId);
				if (element2 != null)
				{
					array4 = array3;
					foreach (string name2 in array4)
					{
						try
						{
							Parameter parameter4 = element2.LookupParameter(name2);
							if (parameter4 != null && parameter4.HasValue && parameter4.StorageType == StorageType.Double)
							{
								double num7 = parameter4.AsDouble();
								if (num7 > 0.001)
								{
									return num7;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			double num8 = zGNitrTvAI5(element_1, xyz_4);
			if (num8 <= 0.001)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double num9 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
						if (!(num9 <= 0.001))
						{
							return num9;
						}
					}
				}
				catch
				{
				}
				return 0.0;
			}
			return num8;
		}
		return 0.0;
	}

	private static double zGNitrTvAI5(Element element_1, XYZ xyz_4)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Solid item2 in SlabGeometryHelper.V9KnF9ORWXd(element_1))
		{
			if (item2 == null || item2.Volume < 1E-09)
			{
				continue;
			}
			foreach (Edge edge in item2.Edges)
			{
				Curve curve = edge.AsCurve();
				for (int i = 0; i < 2; i++)
				{
					XYZ endPoint = curve.GetEndPoint(i);
					string item = Math.Round(endPoint.X, 8) + ":" + Math.Round(endPoint.Y, 8) + ":" + Math.Round(endPoint.Z, 8);
					if (hashSet.Add(item))
					{
						double val = endPoint.DotProduct(xyz_4);
						num = Math.Min(num, val);
						num2 = Math.Max(num2, val);
					}
				}
			}
		}
		if (!(num > num2))
		{
			return num2 - num;
		}
		return 0.0;
	}

	private static XYZ KOditXKQgtb(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		return xyz_4 - xyz_6 * (xyz_4 - xyz_5).DotProduct(xyz_6);
	}

	private static XYZ Sapit0IwsuI(XYZ xyz_4, XYZ xyz_5)
	{
		return xyz_4 - xyz_5 * xyz_4.DotProduct(xyz_5);
	}

	internal static bool hNq8JYQizaljBJDdRgjY()
	{
		return qsT23jQitOgpWBRvUI5m == null;
	}
}
