using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.AdvanceSteel.CADAccess;
using Autodesk.AdvanceSteel.ConstructionTypes;
using Autodesk.AdvanceSteel.DocumentManagement;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.SteelConnectionsDB;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SteelColumnTopRafterService
{
	public class VegFxI3mv8Yt9eurt4RA
	{
		[CompilerGenerated]
		private double ySb3mB9pJO5;

		[CompilerGenerated]
		private double EWw3mGXNP29;

		[CompilerGenerated]
		private double x9O3mhG5bKS;

		[CompilerGenerated]
		private double H9g3mwaH6o3;

		[CompilerGenerated]
		private bool UNw3mQDtp1m;

		private static object bDOR9RrqBf7sva1Adxdh;

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return ySb3mB9pJO5;
			}
			[CompilerGenerated]
			set
			{
				ySb3mB9pJO5 = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return EWw3mGXNP29;
			}
			[CompilerGenerated]
			set
			{
				EWw3mGXNP29 = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return x9O3mhG5bKS;
			}
			[CompilerGenerated]
			set
			{
				x9O3mhG5bKS = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return H9g3mwaH6o3;
			}
			[CompilerGenerated]
			set
			{
				H9g3mwaH6o3 = value;
			}
		}

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return UNw3mQDtp1m;
			}
			[CompilerGenerated]
			set
			{
				UNw3mQDtp1m = value;
			}
		}

		internal static bool XQmSiIrqG8ltRIc8BIAW()
		{
			return bDOR9RrqBf7sva1Adxdh == null;
		}
	}

	[CompilerGenerated]
	private static string UQYs96bw1UJ;

	private static object RV0w0EwLqEinE9csxq1h;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return UQYs96bw1UJ;
		}
		[CompilerGenerated]
		set
		{
			UQYs96bw1UJ = value;
		}
	}

	public static bool B1as99AUWvg(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, FamilyInstance? rafter2Input, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0, out List<string> list_1)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		using FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Nut Dinh Cot Keo");
		try
		{
			LogHelper.Log("SteelColumnTopRafterService: Bat dau tao lien ket nut dinh cot - keo");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			FamilyInstance familyInstance3 = ((rafter2Input == null) ? null : ((document_0.GetElement(rafter2Input.Id) as FamilyInstance) ?? rafter2Input));
			if (list_0 != null && list_0.Count > 0)
			{
				LogHelper.Log($"SteelColumnTopRafterService: Bat dau xoa {list_0.Count} doi tuong cu...");
				foreach (string item9 in list_0)
				{
					try
					{
						if (!string.IsNullOrEmpty(item9))
						{
							FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item9);
							if (filerObjectByHandle != null)
							{
								filerObjectByHandle.DelFromDb();
								filerObjectByHandle.Dispose();
							}
						}
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item9 + ": " + ex.Message);
					}
				}
			}
			bool bool_ = (steelColumnTopRafterConfig_0.IsConcreteColumn = HgEs9hQktxg(document_0, familyInstance));
			List<Solid> list_2 = lw7s9vjjCyh(familyInstance);
			List<Solid> list_3 = lw7s9vjjCyh(familyInstance2);
			List<Solid> list = ((familyInstance3 == null) ? null : lw7s9vjjCyh(familyInstance3));
			Transform totalTransform = familyInstance.GetTotalTransform();
			XYZ origin = totalTransform.Origin;
			XYZ xYZ = totalTransform.BasisZ.Normalize();
			XYZ xYZ2 = totalTransform.BasisX.Normalize();
			XYZ xYZ3 = totalTransform.BasisY.Normalize();
			familyInstance2.GetTotalTransform();
			XYZ xYZ4 = XYZ.BasisX;
			XYZ xYZ5 = XYZ.BasisX;
			if (familyInstance2.Location is LocationCurve { Curve: var curve })
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				xYZ4 = (endPoint2 - endPoint).Normalize();
				xYZ5 = ((!(endPoint.DistanceTo(origin) <= endPoint2.DistanceTo(origin))) ? (-xYZ4) : xYZ4);
			}
			ea2s9Gur683(list_2, origin, xYZ2, xYZ3, xYZ, out var _, out var _, out var _, out var _, out var _, out var double_6);
			XYZ xYZ6 = origin + xYZ * (double_6 / 304.8);
			Point3d point3d_ = new Point3d(xYZ6.X * 304.8, xYZ6.Y * 304.8, xYZ6.Z * 304.8);
			(double, double, double, double) tuple = j8gs9D72vyX(familyInstance, list_2, xYZ6, xYZ);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			double item3 = tuple.Item3;
			double item4 = tuple.Item4;
			(double, double, double, double) tuple2 = j8gs9D72vyX(familyInstance2, list_3, xYZ6, xYZ4);
			double item5 = tuple2.Item1;
			double item6 = tuple2.Item2;
			double item7 = tuple2.Item3;
			double item8 = tuple2.Item4;
			double double_7 = item5;
			double double_8 = item6;
			double double_9 = item7;
			double double_10 = item8;
			if (familyInstance3 != null && list != null)
			{
				(double_7, double_8, double_9, double_10) = j8gs9D72vyX(familyInstance3, list, xYZ6, xYZ4);
			}
			LogHelper.Log($"SteelColumnTopRafter: Col H={item:F1} B={item2:F1} tf={item3:F1} tw={item4:F1}; Raf1 H={item5:F1} B={item6:F1} tf={item7:F1} tw={item8:F1}");
			double num = Math.Abs(Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ4.Z))));
			double value = num * 180.0 / Math.PI;
			LogHelper.Log($"SteelColumnTopRafterService: Goc doc keo = {value:F2} do");
			Vector3d vector3d_ = new Vector3d(xYZ2.X, xYZ2.Y, xYZ2.Z);
			Vector3d vector3d_2 = new Vector3d(xYZ3.X, xYZ3.Y, xYZ3.Z);
			Vector3d vector3d_3 = new Vector3d(xYZ.X, xYZ.Y, xYZ.Z);
			Vector3d vector3d_4 = new Vector3d(xYZ5.X, xYZ5.Y, xYZ5.Z);
			FilerObject filerObject = tFls9J1ddI6(document_0, new Reference(familyInstance));
			FilerObject filerObject2 = tFls9J1ddI6(document_0, new Reference(familyInstance2));
			FilerObject filerObject_ = ((familyInstance3 == null) ? null : tFls9J1ddI6(document_0, new Reference(familyInstance3)));
			if (filerObject == null || filerObject2 == null)
			{
				LastErrorMessage = "Khong the khoi tao doi tuong Advance Steel FilerObject cho Cot hoac Keo.";
				LogHelper.dJPnYzDI6v1(UQYs96bw1UJ);
				fabricationTransaction.CancelTransaction();
				return false;
			}
			switch (steelColumnTopRafterConfig_0.JointType)
			{
			case ColumnTopRafterJointType.HorizontalClampedSeat:
				y2As9ZYb0uw(filerObject, filerObject2, point3d_, vector3d_, vector3d_2, vector3d_3, vector3d_4, item, item2, item6, num, steelColumnTopRafterConfig_0, list_1);
				break;
			case ColumnTopRafterJointType.EaveSlopedEndPlate:
				o5ps9c5ZRdE(document_0, filerObject, filerObject2, point3d_, vector3d_, vector3d_2, vector3d_3, vector3d_4, item, item2, item3, item4, item5, item6, item7, item8, num, steelColumnTopRafterConfig_0, list_1);
				break;
			case ColumnTopRafterJointType.ColumnCapFlat:
				D1Gs9N5Jqvi(document_0, filerObject, filerObject2, point3d_, vector3d_, vector3d_2, vector3d_3, vector3d_4, item, item2, item3, item4, item5, item6, item7, item8, num, bool_, steelColumnTopRafterConfig_0, list_1);
				break;
			case ColumnTopRafterJointType.RidgeMiddleColumn:
				nH7s93OCp9H(document_0, filerObject, filerObject2, filerObject_, point3d_, vector3d_, vector3d_2, vector3d_3, item, item2, item3, item4, item5, item6, item7, item8, double_7, double_8, double_9, double_10, num, bool_, steelColumnTopRafterConfig_0, list_1);
				break;
			}
			fabricationTransaction.Commit();
			LogHelper.Log($"SteelColumnTopRafterService: Tao thanh cong {list_1.Count} doi tuong Advance Steel.");
			return true;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi nghiem trong trong SteelColumnTopRafterService: ", ex2);
			LastErrorMessage = ex2.Message;
			fabricationTransaction.CancelTransaction();
			return false;
		}
	}

	private static Point3d uoss9x6wXYt(Point3d point3d_0, Vector3d vector3d_0, double double_0)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0, point3d_0.y + vector3d_0.y * double_0, point3d_0.z + vector3d_0.z * double_0);
	}

	private static Point3d KQas9mb8Rsq(Point3d point3d_0, Vector3d vector3d_0, double double_0, Vector3d vector3d_1, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	private static double Dot(Vector3d v1, Vector3d v2)
	{
		return v1.x * v2.x + v1.y * v2.y + v1.z * v2.z;
	}

	private static Vector3d Cross(Vector3d v1, Vector3d v2)
	{
		return new Vector3d(v1.y * v2.z - v1.z * v2.y, v1.z * v2.x - v1.x * v2.z, v1.x * v2.y - v1.y * v2.x);
	}

	private static Plate aETs9jWY7yw(Point3d point3d_0, object object_1, object object_2, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, List<string> list_0)
	{
		Point3d[] arrVerticesWCS = new Point3d[3]
		{
			point3d_0,
			(Point3d)object_1,
			(Point3d)object_2
		};
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_0, vector3d_1), arrVerticesWCS);
		plate.Thickness = double_0;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static void D1Gs9N5Jqvi(object object_1, object object_2, object object_3, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_0, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0)
	{
		LogHelper.Log("CreateColumnCapFlat: Bat dau tao Khoi Dau Cot Keo 01a gom 4 tam ban ma (1, 2, 3, 4)");
		Vector3d vector3d = vector3d_0.Normalize();
		Vector3d vector3d2 = vector3d_1.Normalize();
		double num = Math.Abs(Dot(vector3d_3, vector3d));
		bool flag = Math.Abs(Dot(vector3d_3, vector3d2)) >= num;
		Vector3d vector3d3 = ((!flag) ? vector3d : vector3d2);
		Vector3d vector3d4 = ((!flag) ? vector3d2 : vector3d);
		if (!(Dot(vector3d_3, vector3d3) >= 0.0))
		{
			vector3d3 = -vector3d3;
		}
		if (Dot(Cross(vector3d4, vector3d3), vector3d_2) >= 0.0)
		{
			if (flag)
			{
				goto IL_0086;
			}
		}
		else
		{
			vector3d4 = -vector3d4;
			if (flag)
			{
				goto IL_0086;
			}
		}
		double num2 = double_1;
		goto IL_0088;
		IL_0086:
		num2 = double_0;
		goto IL_0088;
		IL_0088:
		double num3 = num2;
		double val = ((!flag) ? double_0 : double_1);
		double num4 = ((steelColumnTopRafterConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.CapPlateThickness);
		double num5 = ((steelColumnTopRafterConfig_0.PlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.PlateThickness);
		double num6 = Math.Max(0.0, steelColumnTopRafterConfig_0.Clearance);
		double num7 = 80.0;
		double num8 = 60.0;
		double dWidth = ((steelColumnTopRafterConfig_0.CapPlateLength <= 0.0) ? (num3 + num7 + num8) : steelColumnTopRafterConfig_0.CapPlateLength);
		double num9 = ((steelColumnTopRafterConfig_0.CapPlateWidth <= 0.0) ? (Math.Max(val, double_5) + 40.0) : steelColumnTopRafterConfig_0.CapPlateWidth);
		double double_9 = (num8 - num7) / 2.0;
		double num10 = Math.Cos(double_8);
		double num11 = Math.Sin(double_8);
		double num12 = double_4 / num10;
		double num13 = (double_4 - num3 * num11) / num10;
		if (!(num13 >= 80.0))
		{
			num13 = 80.0;
		}
		double num14 = ((steelColumnTopRafterConfig_0.PlateThickness <= 0.0) ? 16.0 : Math.Min(steelColumnTopRafterConfig_0.PlateThickness, 20.0));
		double thickness = ((double_7 <= 0.0) ? 10.0 : double_7);
		double num15 = ((double_6 <= 0.0) ? 12.0 : double_6);
		if (!(steelColumnTopRafterConfig_0.ProjectionTop <= 0.0))
		{
			_ = steelColumnTopRafterConfig_0.ProjectionTop;
		}
		if (!bool_0)
		{
			try
			{
				if (object_2 is AtomicElement atomicElement)
				{
					BeamShortening beamShortening = new BeamShortening();
					atomicElement.AddFeature(beamShortening);
					Point3d p = uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num4);
					beamShortening.Set(p, vector3d_2);
					beamShortening.WriteToDb();
					if (!string.IsNullOrEmpty(beamShortening.Handle))
					{
						list_0.Add(beamShortening.Handle);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Loi khi cat dinh cot: " + ex.Message);
			}
		}
		try
		{
			if (object_3 is AtomicElement atomicElement2)
			{
				BeamShortening beamShortening2 = new BeamShortening();
				atomicElement2.AddFeature(beamShortening2);
				Point3d p2 = uoss9x6wXYt(point3d_0, vector3d3, num3 / 2.0);
				beamShortening2.Set(p2, -vector3d3);
				beamShortening2.WriteToDb();
				if (!string.IsNullOrEmpty(beamShortening2.Handle))
				{
					list_0.Add(beamShortening2.Handle);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.WjZndVAcK3k("Loi khi cat dau keo tai mep trong cot: " + ex2.Message);
		}
		Point3d point3d = KQas9mb8Rsq(point3d_0, vector3d3, double_9, vector3d_2, (0.0 - num4) / 2.0);
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d4, vector3d3), point3d, num9, dWidth);
		plate.Thickness = num4;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		Point3d point3d2 = KQas9mb8Rsq(point3d_0, vector3d3, double_9, vector3d_2, num6 + num5 / 2.0);
		Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d4, vector3d3), point3d2, num9, dWidth);
		plate2.Thickness = num5;
		plate2.Portioning = 0.5;
		plate2.WriteToDb();
		if (!string.IsNullOrEmpty(plate2.Handle))
		{
			list_0.Add(plate2.Handle);
		}
		VUFs9R6eGru(plate, object_2, uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num4), vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessFlange, "dinh cot - ban nap", list_0);
		double num16 = num6 + num5;
		Point3d point3d3 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 - num14 / 2.0, vector3d_2, num16 + num13 / 2.0);
		Plate plate3 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d3, vector3d4, vector3d_2), point3d3, double_5, num13);
		plate3.Thickness = num14;
		plate3.Portioning = 0.5;
		plate3.WriteToDb();
		if (!string.IsNullOrEmpty(plate3.Handle))
		{
			list_0.Add(plate3.Handle);
		}
		VUFs9R6eGru(plate3, plate2, point3d3, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessFlange, "canh ngoai - ban de", list_0);
		Point3d point3d4 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0 - num14 / 2.0, vector3d_2, num16 + num12 / 2.0);
		Plate plate4 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d4, vector3d4, vector3d_2), point3d4, double_5, num12);
		plate4.Thickness = num14;
		plate4.Portioning = 0.5;
		plate4.WriteToDb();
		if (!string.IsNullOrEmpty(plate4.Handle))
		{
			list_0.Add(plate4.Handle);
		}
		VUFs9R6eGru(plate4, plate2, point3d4, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessFlange, "canh trong - ban de", list_0);
		VUFs9R6eGru(plate4, object_3, point3d4, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessFlange, "canh trong - keo", list_0);
		Point3d point3d5 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 - num14, vector3d_2, num16);
		Point3d point3d6 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0 - num14, vector3d_2, num16);
		Point3d point3d7 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0 - num14, vector3d_2, num16 + num12 - num15 / num10);
		Point3d point3d8 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 - num14, vector3d_2, num16 + num13 - num15 / num10);
		Plate plate5 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d5, vector3d3, vector3d_2), new Point3d[4] { point3d5, point3d6, point3d7, point3d8 });
		plate5.Thickness = thickness;
		plate5.Portioning = 0.5;
		plate5.WriteToDb();
		if (!string.IsNullOrEmpty(plate5.Handle))
		{
			list_0.Add(plate5.Handle);
		}
		VUFs9R6eGru(plate5, plate2, point3d5, vector3d3, vector3d4, steelColumnTopRafterConfig_0.WeldThicknessWeb, "ban bung - ban de", list_0);
		VUFs9R6eGru(plate5, plate3, point3d5, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessWeb, "ban bung - canh ngoai", list_0);
		VUFs9R6eGru(plate5, plate4, point3d6, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessWeb, "ban bung - canh trong", list_0);
		double dWidth2 = num3 / num10;
		Vector3d vector3d5 = new Vector3d(vector3d3.x * num10 + vector3d_2.x * num11, vector3d3.y * num10 + vector3d_2.y * num11, vector3d3.z * num10 + vector3d_2.z * num11);
		Vector3d vector3d_4 = new Vector3d((0.0 - vector3d3.x) * num11 + vector3d_2.x * num10, (0.0 - vector3d3.y) * num11 + vector3d_2.y * num10, (0.0 - vector3d3.z) * num11 + vector3d_2.z * num10);
		Point3d point3d9 = uoss9x6wXYt(point3d_0, vector3d_2, num16 + (num13 + num12) / 2.0 - num15 / 2.0 * num10);
		Plate plate6 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d9, vector3d4, vector3d5), point3d9, double_5, dWidth2);
		plate6.Thickness = num15;
		plate6.Portioning = 0.5;
		plate6.WriteToDb();
		if (!string.IsNullOrEmpty(plate6.Handle))
		{
			list_0.Add(plate6.Handle);
		}
		VUFs9R6eGru(plate6, plate3, point3d9, vector3d4, vector3d5, steelColumnTopRafterConfig_0.WeldThicknessFlange, "nap tren - canh ngoai", list_0);
		VUFs9R6eGru(plate6, plate4, point3d9, vector3d4, vector3d5, steelColumnTopRafterConfig_0.WeldThicknessFlange, "nap tren - canh trong", list_0);
		VUFs9R6eGru(plate6, plate5, point3d9, vector3d5, vector3d_4, steelColumnTopRafterConfig_0.WeldThicknessWeb, "nap tren - ban bung", list_0);
		if (steelColumnTopRafterConfig_0.HasTriangularStiffeners)
		{
			try
			{
				double double_10 = ((steelColumnTopRafterConfig_0.TriangularStiffenerThickness <= 0.0) ? 12.0 : steelColumnTopRafterConfig_0.TriangularStiffenerThickness);
				double num17 = num7 * 0.8;
				double num18 = num13 * 0.75;
				Point3d point3d_1 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, num16);
				Point3d object_4 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 + num17, vector3d_2, num16);
				Point3d object_5 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, num16 + num18);
				Plate object_6 = aETs9jWY7yw(point3d_1, object_4, object_5, -vector3d3, vector3d_2, double_10, list_0);
				VUFs9R6eGru(object_6, plate2, point3d_1, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon tren - ban de", list_0);
				VUFs9R6eGru(object_6, plate3, point3d_1, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon tren - canh ngoai", list_0);
				Point3d point3d_2 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, 0.0 - num4);
				Point3d object_7 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 + num17, vector3d_2, 0.0 - num4);
				Point3d object_8 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, 0.0 - num4 - num18);
				Plate object_9 = aETs9jWY7yw(point3d_2, object_7, object_8, -vector3d3, -vector3d_2, double_10, list_0);
				VUFs9R6eGru(object_9, plate, point3d_2, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi ngoai - ban nap", list_0);
				VUFs9R6eGru(object_9, object_2, point3d_2, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi ngoai - cot", list_0);
				Point3d point3d_3 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0, vector3d_2, 0.0 - num4);
				Point3d object_10 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0 + num8 * 0.8, vector3d_2, 0.0 - num4);
				Point3d object_11 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0, vector3d_2, 0.0 - num4 - num18);
				Plate object_12 = aETs9jWY7yw(point3d_3, object_10, object_11, vector3d3, -vector3d_2, double_10, list_0);
				VUFs9R6eGru(object_12, plate, point3d_3, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi trong - ban nap", list_0);
				VUFs9R6eGru(object_12, object_2, point3d_3, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi trong - cot", list_0);
			}
			catch (Exception ex3)
			{
				LogHelper.WjZndVAcK3k("Loi khi tao suon tam giac: " + ex3.Message);
			}
		}
		try
		{
			double item = ((steelColumnTopRafterConfig_0.BoltGauge <= 0.0) ? (double_5 + 40.0) : steelColumnTopRafterConfig_0.BoltGauge);
			double item2 = num9 - 50.0;
			double item3 = (0.0 - num3) / 2.0 - num7 * 0.55;
			double item4 = (0.0 - num3) * 0.25;
			double item5 = num3 * 0.25;
			double item6 = num3 / 2.0 + num8 * 0.55;
			foreach (var item7 in new List<(double, double)>
			{
				(item, item3),
				(item2, item4),
				(item2, item5),
				(item2, item6)
			})
			{
				Point3d ptRef = KQas9mb8Rsq(point3d_0, -vector3d4, item7.Item1 / 2.0, vector3d3, item7.Item2);
				Point3d ptRef2 = KQas9mb8Rsq(point3d_0, vector3d4, item7.Item1 / 2.0, vector3d3, item7.Item2);
				FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d4, vector3d3);
				finitRectScrewBoltPattern.Nx = 2;
				finitRectScrewBoltPattern.Ny = 1;
				finitRectScrewBoltPattern.Dx = item7.Item1;
				finitRectScrewBoltPattern.Dy = 0.0;
				finitRectScrewBoltPattern.Standard = steelColumnTopRafterConfig_0.BoltStandard;
				finitRectScrewBoltPattern.Grade = steelColumnTopRafterConfig_0.BoltGrade;
				finitRectScrewBoltPattern.ScrewDiameter = TV6s9QjtODZ(steelColumnTopRafterConfig_0.BoltDiameter);
				finitRectScrewBoltPattern.IsInverted = steelColumnTopRafterConfig_0.IsInverted;
				finitRectScrewBoltPattern.WriteToDb();
				if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
				{
					list_0.Add(finitRectScrewBoltPattern.Handle);
				}
				finitRectScrewBoltPattern.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kOnSite);
			}
		}
		catch (Exception ex4)
		{
			LogHelper.WjZndVAcK3k("Loi khi tao mang bu long Keo 01a: " + ex4.Message);
		}
	}

	private static void o5ps9c5ZRdE(object object_1, object object_2, object object_3, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0)
	{
		LogHelper.Log("CreateEaveSlopedEndPlate: Bat dau tao lien ket Cot - Keo 01 chuan thuc te 3D ben trai");
		Vector3d vector3d = vector3d_0.Normalize();
		Vector3d vector3d2 = vector3d_1.Normalize();
		double num = Math.Abs(Dot(vector3d_3, vector3d));
		bool flag = Math.Abs(Dot(vector3d_3, vector3d2)) >= num;
		Vector3d vector3d3 = ((!flag) ? vector3d : vector3d2);
		Vector3d vector3d4 = ((!flag) ? vector3d2 : vector3d);
		if (!(Dot(vector3d_3, vector3d3) >= 0.0))
		{
			vector3d3 = -vector3d3;
		}
		if (Dot(Cross(vector3d4, vector3d3), vector3d_2) >= 0.0)
		{
			if (flag)
			{
				goto IL_0086;
			}
		}
		else
		{
			vector3d4 = -vector3d4;
			if (flag)
			{
				goto IL_0086;
			}
		}
		double num2 = double_1;
		goto IL_0088;
		IL_0086:
		num2 = double_0;
		goto IL_0088;
		IL_0088:
		double num3 = num2;
		double val = ((!flag) ? double_0 : double_1);
		double num4 = ((steelColumnTopRafterConfig_0.PlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.PlateThickness);
		double num5 = ((steelColumnTopRafterConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.CapPlateThickness);
		double num6 = 80.0;
		double num7 = 60.0;
		double dWidth = ((steelColumnTopRafterConfig_0.PlateHeight <= 0.0) ? (num3 + num6 + num7) : steelColumnTopRafterConfig_0.PlateHeight);
		double dLength = ((steelColumnTopRafterConfig_0.PlateWidth <= 0.0) ? (Math.Max(val, double_5) + 40.0) : steelColumnTopRafterConfig_0.PlateWidth);
		double double_9 = (num7 - num6) / 2.0;
		double num8 = Math.Max(0.0, steelColumnTopRafterConfig_0.Clearance);
		try
		{
			if (object_2 is AtomicElement atomicElement)
			{
				BeamShortening beamShortening = new BeamShortening();
				atomicElement.AddFeature(beamShortening);
				Point3d p = uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num5);
				beamShortening.Set(p, vector3d_2);
				beamShortening.WriteToDb();
				if (!string.IsNullOrEmpty(beamShortening.Handle))
				{
					list_0.Add(beamShortening.Handle);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi cat dinh cot: " + ex.Message);
		}
		try
		{
			if (object_3 is AtomicElement atomicElement2)
			{
				BeamShortening beamShortening2 = new BeamShortening();
				atomicElement2.AddFeature(beamShortening2);
				Point3d p2 = uoss9x6wXYt(point3d_0, -vector3d3, num3 / 2.0);
				beamShortening2.Set(p2, -vector3d3);
				beamShortening2.WriteToDb();
				if (!string.IsNullOrEmpty(beamShortening2.Handle))
				{
					list_0.Add(beamShortening2.Handle);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.WjZndVAcK3k("Loi khi cat dau keo: " + ex2.Message);
		}
		Point3d point3d = KQas9mb8Rsq(point3d_0, vector3d3, double_9, vector3d_2, (0.0 - num5) / 2.0);
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d4, vector3d3), point3d, dLength, dWidth);
		plate.Thickness = num5;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		Point3d point3d2 = KQas9mb8Rsq(point3d_0, vector3d3, double_9, vector3d_2, num8 + num4 / 2.0);
		Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d4, vector3d3), point3d2, dLength, dWidth);
		plate2.Thickness = num4;
		plate2.Portioning = 0.5;
		plate2.WriteToDb();
		if (!string.IsNullOrEmpty(plate2.Handle))
		{
			list_0.Add(plate2.Handle);
		}
		VUFs9R6eGru(plate, object_2, uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num5), vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessFlange, "dinh cot - ban nap", list_0);
		VUFs9R6eGru(plate2, object_3, uoss9x6wXYt(point3d_0, vector3d_2, num8 + num4), vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessFlange, "day keo - ban de", list_0);
		if (steelColumnTopRafterConfig_0.HasTriangularStiffeners)
		{
			try
			{
				double double_10 = ((steelColumnTopRafterConfig_0.TriangularStiffenerThickness <= 0.0) ? 12.0 : steelColumnTopRafterConfig_0.TriangularStiffenerThickness);
				double num9 = ((steelColumnTopRafterConfig_0.TriangularStiffenerLength <= 0.0) ? 150.0 : steelColumnTopRafterConfig_0.TriangularStiffenerLength);
				double num10 = num8 + num4;
				Point3d point3d_1 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, num10);
				Point3d object_4 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 + num9, vector3d_2, num10);
				Point3d object_5 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, num10 + double_4);
				Plate object_6 = aETs9jWY7yw(point3d_1, object_4, object_5, -vector3d3, vector3d_2, double_10, list_0);
				VUFs9R6eGru(object_6, plate2, point3d_1, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon to - ban de", list_0);
				VUFs9R6eGru(object_6, object_3, point3d_1, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon to - keo", list_0);
				Point3d point3d_2 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, 0.0 - num5);
				Point3d object_7 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0 + num6 * 0.8, vector3d_2, 0.0 - num5);
				Point3d object_8 = KQas9mb8Rsq(point3d_0, -vector3d3, num3 / 2.0, vector3d_2, 0.0 - num5 - 120.0);
				Plate object_9 = aETs9jWY7yw(point3d_2, object_7, object_8, -vector3d3, -vector3d_2, double_10, list_0);
				VUFs9R6eGru(object_9, plate, point3d_2, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi - ban nap", list_0);
				VUFs9R6eGru(object_9, object_2, point3d_2, vector3d4, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon duoi - cot", list_0);
				Point3d point3d_3 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0, vector3d_2, num10);
				Point3d object_10 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0 + 80.0, vector3d_2, num10);
				Point3d object_11 = KQas9mb8Rsq(point3d_0, vector3d3, num3 / 2.0, vector3d_2, num10 + 80.0);
				VUFs9R6eGru(aETs9jWY7yw(point3d_3, object_10, object_11, vector3d3, vector3d_2, double_10, list_0), plate2, point3d_3, vector3d4, vector3d3, steelColumnTopRafterConfig_0.WeldThicknessStiffener, "suon trong - ban de", list_0);
			}
			catch (Exception ex3)
			{
				LogHelper.WjZndVAcK3k("Loi khi tao suon tam giac Keo 01: " + ex3.Message);
			}
		}
		try
		{
			double num11 = ((steelColumnTopRafterConfig_0.BoltGauge <= 0.0) ? (double_5 + 50.0) : steelColumnTopRafterConfig_0.BoltGauge);
			double num12 = (0.0 - num3) / 2.0 + 40.0;
			double num13 = num3 / 2.0 - 40.0;
			double[] array = new double[2] { num12, num13 };
			foreach (double double_11 in array)
			{
				Point3d ptRef = KQas9mb8Rsq(point3d_0, -vector3d4, num11 / 2.0, vector3d3, double_11);
				Point3d ptRef2 = KQas9mb8Rsq(point3d_0, vector3d4, num11 / 2.0, vector3d3, double_11);
				FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d4, vector3d3);
				finitRectScrewBoltPattern.Nx = 2;
				finitRectScrewBoltPattern.Ny = 1;
				finitRectScrewBoltPattern.Dx = num11;
				finitRectScrewBoltPattern.Dy = 0.0;
				finitRectScrewBoltPattern.Standard = steelColumnTopRafterConfig_0.BoltStandard;
				finitRectScrewBoltPattern.Grade = steelColumnTopRafterConfig_0.BoltGrade;
				finitRectScrewBoltPattern.ScrewDiameter = TV6s9QjtODZ(steelColumnTopRafterConfig_0.BoltDiameter);
				finitRectScrewBoltPattern.IsInverted = steelColumnTopRafterConfig_0.IsInverted;
				finitRectScrewBoltPattern.WriteToDb();
				if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
				{
					list_0.Add(finitRectScrewBoltPattern.Handle);
				}
				finitRectScrewBoltPattern.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kOnSite);
			}
		}
		catch (Exception ex4)
		{
			LogHelper.WjZndVAcK3k("Loi khi tao mang bu long Keo 01: " + ex4.Message);
		}
	}

	private static Plate XkAs9Tovs45(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1, double double_2, List<string> list_0)
	{
		double num = 15.0;
		List<Point3d> list = new List<Point3d>
		{
			KQas9mb8Rsq(point3d_0, vector3d_1, num, vector3d_0, 0.0),
			KQas9mb8Rsq(point3d_0, vector3d_1, double_1, vector3d_0, 0.0),
			KQas9mb8Rsq(point3d_0, vector3d_1, double_1, vector3d_0, double_0),
			KQas9mb8Rsq(point3d_0, vector3d_1, 0.0, vector3d_0, double_0),
			KQas9mb8Rsq(point3d_0, vector3d_1, 0.0, vector3d_0, num)
		};
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_1, vector3d_0), list.ToArray());
		plate.Thickness = double_2;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static void nH7s93OCp9H(object object_1, object object_2, object object_3, FilerObject? filerObject_0, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, bool bool_0, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0)
	{
		LogHelper.Log("CreateRidgeMiddleColumn: Bat dau tao lien ket Keo 01b");
		double num = ((steelColumnTopRafterConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.CapPlateThickness);
		double dLength = ((steelColumnTopRafterConfig_0.CapPlateWidth <= 0.0) ? (Math.Max(double_1, Math.Max(double_5, double_9)) + 40.0) : steelColumnTopRafterConfig_0.CapPlateWidth);
		double dWidth = ((steelColumnTopRafterConfig_0.CapPlateLength <= 0.0) ? (double_0 + 120.0) : steelColumnTopRafterConfig_0.CapPlateLength);
		if (!bool_0)
		{
			try
			{
				if (object_2 is AtomicElement atomicElement)
				{
					BeamShortening beamShortening = new BeamShortening();
					atomicElement.AddFeature(beamShortening);
					Point3d p = uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num);
					beamShortening.Set(p, vector3d_2);
					beamShortening.WriteToDb();
					if (!string.IsNullOrEmpty(beamShortening.Handle))
					{
						list_0.Add(beamShortening.Handle);
					}
				}
			}
			catch
			{
			}
		}
		Point3d point3d = uoss9x6wXYt(point3d_0, vector3d_2, (0.0 - num) / 2.0);
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d_0, vector3d_1), point3d, dLength, dWidth);
		plate.Thickness = num;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		VUFs9R6eGru(plate, object_2, uoss9x6wXYt(point3d_0, vector3d_2, 0.0 - num), vector3d_0, vector3d_1, steelColumnTopRafterConfig_0.WeldThicknessFlange, "dinh cot - ban nap", list_0);
		double num2 = ((steelColumnTopRafterConfig_0.BoltGauge <= 0.0) ? 120.0 : steelColumnTopRafterConfig_0.BoltGauge);
		List<double> list = steelColumnTopRafterConfig_0.ParseSpacings(steelColumnTopRafterConfig_0.SpacingsX);
		if (list.Count == 0)
		{
			list = new List<double> { 70.0, 90.0, 90.0, 70.0 };
		}
		double num3 = (0.0 - list.Sum()) / 2.0;
		foreach (double item in list)
		{
			num3 += item;
			Point3d ptRef = KQas9mb8Rsq(point3d_0, vector3d_0, (0.0 - num2) / 2.0, vector3d_1, num3);
			Point3d ptRef2 = KQas9mb8Rsq(point3d_0, vector3d_0, num2 / 2.0, vector3d_1, num3);
			FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d_0, vector3d_1);
			finitRectScrewBoltPattern.Nx = 2;
			finitRectScrewBoltPattern.Ny = 1;
			finitRectScrewBoltPattern.Dx = num2;
			finitRectScrewBoltPattern.Dy = 0.0;
			finitRectScrewBoltPattern.Standard = steelColumnTopRafterConfig_0.BoltStandard;
			finitRectScrewBoltPattern.Grade = steelColumnTopRafterConfig_0.BoltGrade;
			finitRectScrewBoltPattern.ScrewDiameter = TV6s9QjtODZ(steelColumnTopRafterConfig_0.BoltDiameter);
			finitRectScrewBoltPattern.WriteToDb();
			if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
			{
				list_0.Add(finitRectScrewBoltPattern.Handle);
			}
			finitRectScrewBoltPattern.Connect(new FilerObject[2]
			{
				plate,
				(FilerObject)object_3
			}, AtomicElement.eAssemblyLocation.kOnSite);
		}
	}

	private static void y2As9ZYb0uw(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, double double_3, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0)
	{
		LogHelper.Log("CreateHorizontalClampedSeat: Bat dau tao Keo 01c");
		double num = ((steelColumnTopRafterConfig_0.PlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.PlateThickness);
		double num2 = ((steelColumnTopRafterConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelColumnTopRafterConfig_0.CapPlateThickness);
		double num3 = ((steelColumnTopRafterConfig_0.CapPlateWidth <= 0.0) ? Math.Max(double_1 + 40.0, double_2 + 40.0) : steelColumnTopRafterConfig_0.CapPlateWidth);
		double dWidth = ((steelColumnTopRafterConfig_0.CapPlateLength <= 0.0) ? (double_0 + 120.0) : steelColumnTopRafterConfig_0.CapPlateLength);
		double num4 = Math.Max(0.0, steelColumnTopRafterConfig_0.Clearance);
		double num5 = ((steelColumnTopRafterConfig_0.BoltGauge <= 0.0) ? 120.0 : steelColumnTopRafterConfig_0.BoltGauge);
		double num6;
		if (steelColumnTopRafterConfig_0.HasFlangeStopPlates)
		{
			num6 = ((steelColumnTopRafterConfig_0.StopPlateThickness <= 0.0) ? 12.0 : steelColumnTopRafterConfig_0.StopPlateThickness);
		}
		else
		{
			num6 = 0.0;
		}
		if (num3 > num5 + 50.0)
		{
			Point3d point3d = uoss9x6wXYt(point3d_0, vector3d_2, num2 / 2.0);
			Point3d point3d2 = uoss9x6wXYt(point3d_0, vector3d_2, num2 + num4 + num / 2.0);
			Autodesk.AdvanceSteel.Geometry.Plane plane = new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d_0, vector3d_1);
			Autodesk.AdvanceSteel.Geometry.Plane plane2 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d_0, vector3d_1);
			Plate plate = new Plate(plane, point3d, num3, dWidth);
			plate.Thickness = num2;
			plate.Portioning = 0.5;
			plate.WriteToDb();
			if (!string.IsNullOrEmpty(plate.Handle))
			{
				list_0.Add(plate.Handle);
			}
			Plate plate2 = new Plate(plane2, point3d2, num3, dWidth);
			plate2.Thickness = num;
			plate2.Portioning = 0.5;
			plate2.WriteToDb();
			if (!string.IsNullOrEmpty(plate2.Handle))
			{
				list_0.Add(plate2.Handle);
			}
			double num7 = num2 + num4 + num;
			double num8 = vector3d_3.x * vector3d_1.x + vector3d_3.y * vector3d_1.y + vector3d_3.z * vector3d_1.z;
			num8 = ((num8 < 0.0) ? (-1.0) : 1.0);
			Point3d point3d3 = uoss9x6wXYt(uoss9x6wXYt(point3d_0, vector3d_1, num8 * (double_0 / 2.0 + num6)), vector3d_2, num7);
			if (object_2 is AtomicElement atomicElement)
			{
				Vector3d zWCS = ((vector3d_3.x * vector3d_2.x + vector3d_3.y * vector3d_2.y + vector3d_3.z * vector3d_2.z < 0.0) ? vector3d_2 : (-vector3d_2));
				BeamShortening beamShortening = new BeamShortening();
				atomicElement.AddFeature(beamShortening);
				beamShortening.Set(point3d3, zWCS);
				beamShortening.WriteToDb();
				if (!string.IsNullOrEmpty(beamShortening.Handle))
				{
					list_0.Add(beamShortening.Handle);
				}
			}
			List<double> list = steelColumnTopRafterConfig_0.ParseSpacings(steelColumnTopRafterConfig_0.SpacingsX);
			if (list.Count == 0)
			{
				list = new List<double> { 70.0, 90.0, 90.0, 90.0, 70.0 };
			}
			double num9 = list.Sum();
			List<double> list2 = new List<double> { (0.0 - num9) / 2.0 };
			foreach (double item in list)
			{
				list2.Add(list2[list2.Count - 1] + item);
			}
			foreach (double item2 in list2)
			{
				Point3d ptRef = KQas9mb8Rsq(point3d_0, vector3d_0, (0.0 - num5) / 2.0, vector3d_1, item2);
				Point3d ptRef2 = KQas9mb8Rsq(point3d_0, vector3d_0, num5 / 2.0, vector3d_1, item2);
				FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d_0, vector3d_1);
				finitRectScrewBoltPattern.Nx = 2;
				finitRectScrewBoltPattern.Ny = 1;
				finitRectScrewBoltPattern.Dx = num5;
				finitRectScrewBoltPattern.Dy = 0.0;
				finitRectScrewBoltPattern.Standard = steelColumnTopRafterConfig_0.BoltStandard;
				finitRectScrewBoltPattern.Grade = steelColumnTopRafterConfig_0.BoltGrade;
				finitRectScrewBoltPattern.ScrewDiameter = TV6s9QjtODZ(steelColumnTopRafterConfig_0.BoltDiameter);
				finitRectScrewBoltPattern.IsInverted = steelColumnTopRafterConfig_0.IsInverted;
				finitRectScrewBoltPattern.WriteToDb();
				if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
				{
					list_0.Add(finitRectScrewBoltPattern.Handle);
				}
				finitRectScrewBoltPattern.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kInShop);
			}
			VUFs9R6eGru(plate2, object_2, point3d3, vector3d_0, vector3d_1, steelColumnTopRafterConfig_0.WeldThicknessFlange, "canh keo", list_0);
			VUFs9R6eGru(plate2, object_2, uoss9x6wXYt(point3d3, vector3d_3, 20.0), vector3d_0, vector3d_2, steelColumnTopRafterConfig_0.WeldThicknessWeb, "bung keo", list_0);
			if (steelColumnTopRafterConfig_0.HasFlangeStopPlates)
			{
				eSEs9Pknnvk(-1.0, object_1, plate, plate2, point3d_0, vector3d_0, vector3d_1, vector3d_2, double_0, double_1, num7, steelColumnTopRafterConfig_0, list_0);
				eSEs9Pknnvk(1.0, object_1, plate, plate2, point3d_0, vector3d_0, vector3d_1, vector3d_2, double_0, double_1, num7, steelColumnTopRafterConfig_0, list_0);
			}
			return;
		}
		throw new InvalidOperationException("Be rong ban kep khong du khoang cach mep cho gauge bu long.");
	}

	private static void eSEs9Pknnvk(double double_0, object object_1, object object_2, object object_3, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, double double_1, double double_2, double double_3, SteelColumnTopRafterConfig steelColumnTopRafterConfig_0, List<string> list_0)
	{
		double num = ((steelColumnTopRafterConfig_0.StopPlateThickness <= 0.0) ? 12.0 : steelColumnTopRafterConfig_0.StopPlateThickness);
		double num2 = ((steelColumnTopRafterConfig_0.StopPlateHeight <= 0.0) ? 200.0 : steelColumnTopRafterConfig_0.StopPlateHeight);
		double num3 = Math.Max(0.0, steelColumnTopRafterConfig_0.StopPlateProjectionBelow);
		double num4 = Math.Max(double_2, steelColumnTopRafterConfig_0.CapPlateWidth) - 2.0 * Math.Max(0.0, steelColumnTopRafterConfig_0.StopPlateClearance);
		if (num4 > 20.0)
		{
			double dWidth = num3 + double_3 + num2;
			double double_4 = (double_3 + num2 - num3) / 2.0;
			double double_5 = double_0 * (double_1 / 2.0 + num / 2.0);
			Point3d point3d = KQas9mb8Rsq(point3d_0, vector3d_1, double_5, vector3d_2, double_4);
			Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d_0, vector3d_2), point3d, num4, dWidth);
			plate.Thickness = num;
			plate.Portioning = 0.5;
			plate.WriteToDb();
			if (!string.IsNullOrEmpty(plate.Handle))
			{
				list_0.Add(plate.Handle);
			}
			WeldPoint weldPoint = new WeldPoint(KQas9mb8Rsq(point3d_0, vector3d_1, double_0 * (double_1 / 2.0), vector3d_2, 0.0), vector3d_0, vector3d_2);
			weldPoint.Thickness = ((steelColumnTopRafterConfig_0.WeldThicknessStiffener <= 0.0) ? 6.0 : steelColumnTopRafterConfig_0.WeldThicknessStiffener);
			weldPoint.WriteToDb();
			if (!string.IsNullOrEmpty(weldPoint.Handle))
			{
				list_0.Add(weldPoint.Handle);
			}
			weldPoint.Connect(new FilerObject[4]
			{
				plate,
				(FilerObject)object_1,
				(FilerObject)object_2,
				(FilerObject)object_3
			}, AtomicElement.eAssemblyLocation.kInShop);
		}
	}

	private static void VUFs9R6eGru(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, string string_1, List<string> list_0)
	{
		try
		{
			WeldPoint weldPoint = new WeldPoint(point3d_0, vector3d_0, vector3d_1);
			weldPoint.Thickness = ((double_0 <= 0.0) ? 6.0 : double_0);
			weldPoint.WriteToDb();
			if (!string.IsNullOrEmpty(weldPoint.Handle))
			{
				list_0.Add(weldPoint.Handle);
			}
			weldPoint.Connect(new FilerObject[2]
			{
				(FilerObject)object_1,
				(FilerObject)object_2
			}, AtomicElement.eAssemblyLocation.kInShop);
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi tao duong han '" + string_1 + "': " + ex.Message);
		}
	}

	public static FilerObject? tFls9J1ddI6(Autodesk.Revit.DB.Document document_0, Reference reference_0)
	{
		try
		{
			Autodesk.AdvanceSteel.DocumentManagement.Document currentDocument = DocumentManager.GetCurrentDocument();
			if (currentDocument != null)
			{
				OpenDatabase currentDatabase = currentDocument.CurrentDatabase;
				if (currentDatabase != null)
				{
					Element element = document_0.GetElement(reference_0);
					if (SteelElementProperties.GetSteelElementProperties(element) == null)
					{
						List<ElementId> elementIds = new List<ElementId> { element.Id };
						SteelElementProperties.AddFabricationInformationForRevitElements(document_0, elementIds);
					}
					Guid fabricationUniqueID = SteelElementProperties.GetFabricationUniqueID(document_0, reference_0);
					string handle = currentDatabase.getUidDictionary().GetHandle(fabricationUniqueID);
					if (!string.IsNullOrEmpty(handle))
					{
						return FilerObject.GetFilerObjectByHandle(handle);
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi lay FilerObject Advance Steel: ", ex);
		}
		return null;
	}

	public static (double, double, double, double) j8gs9D72vyX(object object_1, List<Solid> list_0, XYZ? probePoint = null, XYZ? probeDir = null)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		if (list_0 != null && list_0.Count > 0)
		{
			try
			{
				Transform totalTransform = ((Instance)object_1).GetTotalTransform();
				XYZ xyz_ = probeDir ?? totalTransform.BasisZ.Normalize();
				XYZ xyz_2 = probePoint ?? totalTransform.Origin;
				VegFxI3mv8Yt9eurt4RA vegFxI3mv8Yt9eurt4RA = IGbs9bFxEWx(list_0, xyz_2, xyz_, totalTransform, 0.0);
				if (vegFxI3mv8Yt9eurt4RA.IsSolidProbeSuccess && vegFxI3mv8Yt9eurt4RA.TotalDepth > 20.0 && vegFxI3mv8Yt9eurt4RA.FlangeWidth > 10.0)
				{
					return (vegFxI3mv8Yt9eurt4RA.TotalDepth, vegFxI3mv8Yt9eurt4RA.FlangeWidth, vegFxI3mv8Yt9eurt4RA.FlangeThickness, vegFxI3mv8Yt9eurt4RA.WebThickness);
				}
			}
			catch
			{
			}
		}
		if (((FamilyInstance)object_1).Symbol != null)
		{
			FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
			double? num5 = Xnbs9wEftgS(symbol, new string[7] { "H", "h", "Height", "d", "Depth", "Chiều cao", "Chieu cao" });
			double? num6 = Xnbs9wEftgS(symbol, new string[6] { "B", "b", "Width", "bf", "Chiều rộng", "Chieu rong" });
			double? num7 = Xnbs9wEftgS(symbol, new string[5] { "tf", "Tf", "Flange Thickness", "Chiều dày cánh", "Chieu day canh" });
			double? num8 = Xnbs9wEftgS(symbol, new string[5] { "tw", "Tw", "Web Thickness", "Chiều dày bụng", "Chieu day bung" });
			if (num5.HasValue && num5.Value > 10.0)
			{
				num = num5.Value;
			}
			if (num6.HasValue && num6.Value > 10.0)
			{
				num2 = num6.Value;
			}
			if (num7.HasValue && num7.Value > 1.0)
			{
				num3 = num7.Value;
			}
			if (num8.HasValue && num8.Value > 1.0)
			{
				num4 = num8.Value;
			}
		}
		if (num <= 10.0 || !(num2 > 10.0) || !(num3 > 1.0) || !(num4 > 1.0))
		{
			if (list_0 != null && list_0.Count > 0)
			{
				Transform totalTransform2 = ((Instance)object_1).GetTotalTransform();
				ea2s9Gur683(list_0, totalTransform2.Origin, totalTransform2.BasisX.Normalize(), totalTransform2.BasisY.Normalize(), totalTransform2.BasisZ.Normalize(), out var double_, out var double_2, out var double_3, out var double_4, out var _, out var _);
				double val = double_2 - double_;
				double val2 = double_4 - double_3;
				if (!(num > 10.0))
				{
					num = Math.Max(val, val2);
				}
				if (!(num2 > 10.0))
				{
					num2 = Math.Min(val, val2);
				}
				if (!(num3 > 1.0))
				{
					num3 = Math.Max(8.0, num2 * 0.06);
				}
				if (num4 <= 1.0)
				{
					num4 = Math.Max(6.0, num * 0.025);
				}
			}
			if (!(num > 10.0))
			{
				num = 350.0;
			}
			if (!(num2 > 10.0))
			{
				num2 = 250.0;
			}
			if (!(num3 > 1.0))
			{
				num3 = 12.0;
			}
			if (!(num4 > 1.0))
			{
				num4 = 8.0;
			}
			return (num, num2, num3, num4);
		}
		return (num, num2, num3, num4);
	}

	public static VegFxI3mv8Yt9eurt4RA IGbs9bFxEWx(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		VegFxI3mv8Yt9eurt4RA vegFxI3mv8Yt9eurt4RA = new VegFxI3mv8Yt9eurt4RA();
		if (list_0 == null || list_0.Count == 0)
		{
			return vegFxI3mv8Yt9eurt4RA;
		}
		XYZ xYZ = xyz_0 + xyz_1 * (double_0 / 304.8);
		List<XYZ> list = new List<XYZ>();
		foreach (Solid item2 in list_0)
		{
			if (item2 == null || item2.Faces == null || item2.Faces.IsEmpty || item2.Volume < 1E-06)
			{
				continue;
			}
			foreach (Edge edge in item2.Edges)
			{
				IList<XYZ> list2 = edge.Tessellate();
				if (list2 == null || list2.Count < 2)
				{
					continue;
				}
				for (int i = 0; i < list2.Count - 1; i++)
				{
					XYZ xYZ2 = list2[i];
					XYZ xYZ3 = list2[i + 1];
					double num = (xYZ2 - xYZ).DotProduct(xyz_1);
					double num2 = (xYZ3 - xYZ).DotProduct(xyz_1);
					if ((!(num > 0.0) && !(num2 < 0.0)) || (!(num < 0.0) && num2 <= 0.0))
					{
						double num3 = num2 - num;
						double num4 = ((Math.Abs(num3) <= 1E-06) ? 0.5 : ((0.0 - num) / num3));
						XYZ item = xYZ2 + num4 * (xYZ3 - xYZ2);
						list.Add(item);
					}
				}
			}
		}
		if (list.Count >= 4)
		{
			XYZ xYZ4 = transform_0.BasisX.Normalize();
			if (!(Math.Abs(xYZ4.DotProduct(xyz_1)) <= 0.8))
			{
				xYZ4 = transform_0.BasisY.Normalize();
			}
			if (!(Math.Abs(xYZ4.DotProduct(xyz_1)) <= 0.8))
			{
				xYZ4 = transform_0.BasisZ.Normalize();
			}
			XYZ xYZ5 = xyz_1.CrossProduct(xYZ4).Normalize();
			xYZ4 = xYZ5.CrossProduct(xyz_1).Normalize();
			double num5 = 999999.0;
			double num6 = -999999.0;
			double num7 = 999999.0;
			double num8 = -999999.0;
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			foreach (XYZ item3 in list)
			{
				XYZ xYZ6 = item3 - xYZ;
				double num9 = xYZ6.DotProduct(xYZ4) * 304.8;
				double num10 = xYZ6.DotProduct(xYZ5) * 304.8;
				list3.Add(num9);
				list4.Add(num10);
				if (!(num9 >= num5))
				{
					num5 = num9;
				}
				if (!(num9 <= num6))
				{
					num6 = num9;
				}
				if (!(num10 >= num7))
				{
					num7 = num10;
				}
				if (num10 > num8)
				{
					num8 = num10;
				}
			}
			double num11 = num6 - num5;
			double num12 = num8 - num7;
			double num13 = Math.Max(num11, num12);
			double num14 = Math.Min(num11, num12);
			if (!(num13 >= 50.0) || !(num14 >= 20.0))
			{
				vegFxI3mv8Yt9eurt4RA.IsSolidProbeSuccess = false;
				return vegFxI3mv8Yt9eurt4RA;
			}
			vegFxI3mv8Yt9eurt4RA.TotalDepth = num13;
			vegFxI3mv8Yt9eurt4RA.FlangeWidth = num14;
			bool flag = num11 >= num12;
			List<double> list5 = ((!flag) ? list4 : list3);
			List<double> list6 = ((!flag) ? list3 : list4);
			double num15 = ((!flag) ? num7 : num5);
			double num16 = ((!flag) ? num8 : num6);
			double num17 = ((!flag) ? num5 : num7);
			double num18 = ((!flag) ? num6 : num8);
			double num19 = (num17 + num18) / 2.0;
			List<double> list7 = new List<double>();
			double num20 = num15 + num13 * 0.3;
			double num21 = num15 + num13 * 0.7;
			for (int j = 0; j < list5.Count; j++)
			{
				if (!(list5[j] < num20) && list5[j] <= num21)
				{
					list7.Add(list6[j]);
				}
			}
			double num22 = 8.0;
			if (list7.Count < 2)
			{
				num22 = Math.Max(6.0, num14 * 0.05);
			}
			else
			{
				double num23 = list7.Max() - list7.Min();
				num22 = ((!(num23 < 2.0) && num23 <= num14 * 0.7) ? num23 : Math.Max(6.0, num14 * 0.05));
			}
			vegFxI3mv8Yt9eurt4RA.WebThickness = num22;
			double num24 = num22 / 2.0 + 5.0;
			List<double> list8 = new List<double>();
			List<double> list9 = new List<double>();
			for (int k = 0; k < list5.Count; k++)
			{
				if (Math.Abs(list6[k] - num19) < num24)
				{
					continue;
				}
				if (list5[k] < num16 - num13 * 0.35)
				{
					if (list5[k] <= num15 + num13 * 0.35)
					{
						list9.Add(list5[k]);
					}
				}
				else
				{
					list8.Add(list5[k]);
				}
			}
			double flangeThickness = 10.0;
			if (list8.Count <= 0)
			{
				if (list9.Count <= 0)
				{
					flangeThickness = Math.Max(8.0, num13 * 0.02);
				}
				else
				{
					double num25 = list9.Max() - num15;
					if (num25 >= 3.0 && num25 <= num13 * 0.3)
					{
						flangeThickness = num25;
					}
				}
			}
			else
			{
				double num26 = list8.Min();
				double num27 = num16 - num26;
				if (num27 >= 3.0 && num27 <= num13 * 0.3)
				{
					flangeThickness = num27;
				}
			}
			vegFxI3mv8Yt9eurt4RA.FlangeThickness = flangeThickness;
			vegFxI3mv8Yt9eurt4RA.IsSolidProbeSuccess = true;
			return vegFxI3mv8Yt9eurt4RA;
		}
		vegFxI3mv8Yt9eurt4RA.IsSolidProbeSuccess = false;
		return vegFxI3mv8Yt9eurt4RA;
	}

	public static List<Solid> lw7s9vjjCyh(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				qFks9BmWKdV(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void qFks9BmWKdV(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-05, Faces: not null } solid) || solid.Faces.Size <= 0)
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				int count = list_0.Count;
				if (instanceGeometry != null)
				{
					qFks9BmWKdV(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						qFks9BmWKdV(symbolGeometry, transform_1, list_0);
					}
				}
			}
			else if (!transform_0.IsIdentity)
			{
				try
				{
					Solid solid2 = SolidUtils.CreateTransformed(solid, transform_0);
					if (solid2 != null && solid2.Volume > 1E-05)
					{
						list_0.Add(solid2);
					}
				}
				catch
				{
					list_0.Add(solid);
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	public static void ea2s9Gur683(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double_0 = 999999.0;
		double_1 = -999999.0;
		double_2 = 999999.0;
		double_3 = -999999.0;
		double_4 = 999999.0;
		double_5 = -999999.0;
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (Solid item in list_0)
		{
			foreach (Edge edge in item.Edges)
			{
				IList<XYZ> list = edge.Tessellate();
				if (list == null)
				{
					continue;
				}
				foreach (XYZ item2 in list)
				{
					XYZ xYZ = item2 - xyz_0;
					double num = xYZ.DotProduct(xyz_1) * 304.8;
					double num2 = xYZ.DotProduct(xyz_2) * 304.8;
					double num3 = xYZ.DotProduct(xyz_3) * 304.8;
					if (!(num >= double_0))
					{
						double_0 = num;
					}
					if (!(num <= double_1))
					{
						double_1 = num;
					}
					if (!(num2 >= double_2))
					{
						double_2 = num2;
					}
					if (!(num2 <= double_3))
					{
						double_3 = num2;
					}
					if (!(num3 >= double_4))
					{
						double_4 = num3;
					}
					if (num3 > double_5)
					{
						double_5 = num3;
					}
				}
			}
		}
	}

	public static bool HgEs9hQktxg(Autodesk.Revit.DB.Document document_0, Element element_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_TYPE);
			if (parameter != null && parameter.HasValue && parameter.AsInteger() == 1)
			{
				return true;
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
			if (parameter2 != null && parameter2.HasValue && document_0.GetElement(parameter2.AsElementId()) is Material { MaterialClass: not null } material && material.MaterialClass.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static double? Xnbs9wEftgS(Element element_0, string[] string_1)
	{
		foreach (string name in string_1)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		return null;
	}

	private static double TV6s9QjtODZ(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return 20.0;
		}
		if (!double.TryParse(string_1.Replace("M", "").Replace("m", "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return 20.0;
		}
		return result;
	}

	static SteelColumnTopRafterService()
	{
		UQYs96bw1UJ = "";
	}

	internal static bool nsIktdwLgKx2JDwRvPCA()
	{
		return RV0w0EwLqEinE9csxq1h == null;
	}
}
