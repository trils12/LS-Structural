using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.AdvanceSteel.CADAccess;
using Autodesk.AdvanceSteel.ConstructionTypes;
using Autodesk.AdvanceSteel.DocumentManagement;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

public static class SteelWebStiffenerService
{
	public class LMJEPkhmuW5X6koPoYxp : StiffenerProbeResult
	{
		[CompilerGenerated]
		private XYZ QpLhm1OF0Wd = XYZ.BasisY;

		[CompilerGenerated]
		private XYZ jfxhm7OOYIl = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ krQhmO3bWVT = XYZ.BasisZ;

		[CompilerGenerated]
		private double PsUhmqwl81u;

		private static object dvid0Sy6Oxx9qZRtoOuX;

		public XYZ VFlange
		{
			[CompilerGenerated]
			get
			{
				return QpLhm1OF0Wd;
			}
			[CompilerGenerated]
			set
			{
				QpLhm1OF0Wd = value;
			}
		}

		public XYZ VWeb
		{
			[CompilerGenerated]
			get
			{
				return jfxhm7OOYIl;
			}
			[CompilerGenerated]
			set
			{
				jfxhm7OOYIl = value;
			}
		}

		public XYZ VCutNormal
		{
			[CompilerGenerated]
			get
			{
				return krQhmO3bWVT;
			}
			[CompilerGenerated]
			set
			{
				krQhmO3bWVT = value;
			}
		}

		public double LocalSlope
		{
			[CompilerGenerated]
			get
			{
				return PsUhmqwl81u;
			}
			[CompilerGenerated]
			set
			{
				PsUhmqwl81u = value;
			}
		}

		internal static bool sVjAxFy6q3TEfK63UXaG()
		{
			return dvid0Sy6Oxx9qZRtoOuX == null;
		}
	}

	[CompilerGenerated]
	private static string F2HTUdatUd9;

	internal static object kV39XKrepgBOBVoi5lFE;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return F2HTUdatUd9;
		}
		[CompilerGenerated]
		private set
		{
			F2HTUdatUd9 = value;
		}
	}

	public static bool t6JTUqdSSJX(Autodesk.Revit.DB.Document document_0, object object_1, SteelWebStiffenerConfig steelWebStiffenerConfig_0, List<string> list_0, out List<string> list_1)
	{
		list_1 = new List<string>();
		LastErrorMessage = string.Empty;
		if (object_1 == null || steelWebStiffenerConfig_0 == null)
		{
			LastErrorMessage = "Thong tin cau kien hoac cau hinh khong hop le.";
			return false;
		}
		using FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Suon Gia Cuong Bung Dam Cot");
		try
		{
			if (list_0 != null && list_0.Count > 0)
			{
				foreach (string item in list_0)
				{
					try
					{
						if (!string.IsNullOrEmpty(item))
						{
							FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item);
							if (filerObjectByHandle != null)
							{
								filerObjectByHandle.DelFromDb();
								filerObjectByHandle.Dispose();
							}
						}
					}
					catch (Exception ex)
					{
						LogHelper.dJPnYzDI6v1("Loi khi xoa doi tuong cu handle " + item + ": ", ex);
					}
				}
			}
			Reference reference_ = new Reference((Element)object_1);
			FilerObject filerObject = XDiTUF3r5Pq(document_0, reference_);
			List<Solid> list = FXMTU4DwMOn((Element)object_1);
			if (list.Count != 0)
			{
				Transform transform = ((Instance)object_1).GetTransform();
				XYZ xyz_;
				double num4;
				XYZ xyz_2;
				if (!(((Element)object_1).Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
				{
					XYZ xYZ = transform.BasisX.Normalize();
					XYZ xYZ2 = transform.BasisY.Normalize();
					XYZ xYZ3 = transform.BasisZ.Normalize();
					jXRTUKcsDMS(list, transform.Origin, xYZ, xYZ2, xYZ3, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
					double num = double_2 - double_;
					double num2 = double_4 - double_3;
					double num3 = double_6 - double_5;
					if (num < num2 || !(num >= num3))
					{
						if (num2 < num || !(num2 >= num3))
						{
							xyz_ = xYZ3;
							num4 = num3;
							xyz_2 = transform.Origin + xYZ3 * (double_5 / 304.8);
						}
						else
						{
							xyz_ = xYZ2;
							num4 = num2;
							xyz_2 = transform.Origin + xYZ2 * (double_3 / 304.8);
						}
					}
					else
					{
						xyz_ = xYZ;
						num4 = num;
						xyz_2 = transform.Origin + xYZ * (double_ / 304.8);
					}
				}
				else
				{
					Curve curve = locationCurve.Curve;
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					num4 = curve.Length * 304.8;
					xyz_ = (endPoint2 - endPoint).Normalize();
					xyz_2 = endPoint;
				}
				UY8TUgrdPu3(list, xyz_2, xyz_, transform, num4, out var double_7, out var double_8, out var xyz_3, out var xyz_4);
				List<double> list2 = h9ITUkWYoZ9(num4, steelWebStiffenerConfig_0);
				if (list2.Count != 0)
				{
					double thickness = steelWebStiffenerConfig_0.Thickness;
					if (thickness > 1.0)
					{
						foreach (double item2 in list2)
						{
							LMJEPkhmuW5X6koPoYxp lMJEPkhmuW5X6koPoYxp = aBHTUE0dvdI(list, xyz_2, xyz_, transform, item2, num4, steelWebStiffenerConfig_0, double_7, double_8, xyz_3, xyz_4);
							if (!lMJEPkhmuW5X6koPoYxp.IsSolidProbeSuccess)
							{
								continue;
							}
							Point3d centerAxis = lMJEPkhmuW5X6koPoYxp.CenterAxis;
							double stiffenerLength = lMJEPkhmuW5X6koPoYxp.StiffenerLength;
							double stiffenerWidth = lMJEPkhmuW5X6koPoYxp.StiffenerWidth;
							double webThickness = lMJEPkhmuW5X6koPoYxp.WebThickness;
							if (stiffenerLength <= 5.0 || stiffenerWidth <= 5.0)
							{
								continue;
							}
							XYZ vFlange = lMJEPkhmuW5X6koPoYxp.VFlange;
							XYZ vWeb = lMJEPkhmuW5X6koPoYxp.VWeb;
							XYZ vCutNormal = lMJEPkhmuW5X6koPoYxp.VCutNormal;
							Vector3d yvec = new Vector3d(vCutNormal.X, vCutNormal.Y, vCutNormal.Z);
							Vector3d vector3d = new Vector3d(vFlange.X, vFlange.Y, vFlange.Z);
							Vector3d vector3d2 = new Vector3d(vWeb.X, vWeb.Y, vWeb.Z);
							if (steelWebStiffenerConfig_0.SidePlacement == StiffenerSidePlacement.BothSides || steelWebStiffenerConfig_0.SidePlacement == StiffenerSidePlacement.LeftSideOnly)
							{
								Point3d point3d = new Point3d(centerAxis.x + vector3d2.x * (webThickness / 2.0 + stiffenerWidth / 2.0), centerAxis.y + vector3d2.y * (webThickness / 2.0 + stiffenerWidth / 2.0), centerAxis.z + vector3d2.z * (webThickness / 2.0 + stiffenerWidth / 2.0));
								List<Point3d> list3 = QyvTUAHU7ud(point3d, vector3d2, vector3d, stiffenerWidth, stiffenerLength, steelWebStiffenerConfig_0, bool_0: true);
								Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d2, vector3d), list3.ToArray());
								plate.Thickness = thickness;
								plate.Portioning = 0.5;
								plate.WriteToDb();
								if (!string.IsNullOrEmpty(plate.Handle))
								{
									list_1.Add(plate.Handle);
									if (!(steelWebStiffenerConfig_0.WeldThicknessWeb <= 0.0))
									{
										try
										{
											WeldPoint weldPoint = new WeldPoint(new Point3d(centerAxis.x + vector3d2.x * (webThickness / 2.0), centerAxis.y + vector3d2.y * (webThickness / 2.0), centerAxis.z + vector3d2.z * (webThickness / 2.0)), vector3d, yvec);
											weldPoint.Thickness = steelWebStiffenerConfig_0.WeldThicknessWeb;
											weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
											if (!(filerObject != null))
											{
												weldPoint.Connect(new FilerObject[1] { plate }, AtomicElement.eAssemblyLocation.kInShop);
											}
											else
											{
												weldPoint.Connect(new FilerObject[2] { plate, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
											}
											weldPoint.WriteToDb();
											if (!string.IsNullOrEmpty(weldPoint.Handle))
											{
												list_1.Add(weldPoint.Handle);
											}
										}
										catch
										{
										}
									}
									if (steelWebStiffenerConfig_0.WeldThicknessFlange > 0.0)
									{
										try
										{
											double[] array = new double[2]
											{
												stiffenerLength / 2.0,
												0.0 - stiffenerLength / 2.0
											};
											foreach (double num5 in array)
											{
												WeldPoint weldPoint2 = new WeldPoint(new Point3d(point3d.x + vector3d.x * num5, point3d.y + vector3d.y * num5, point3d.z + vector3d.z * num5), vector3d2, yvec);
												weldPoint2.Thickness = steelWebStiffenerConfig_0.WeldThicknessFlange;
												weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
												if (!(filerObject != null))
												{
													weldPoint2.Connect(new FilerObject[1] { plate }, AtomicElement.eAssemblyLocation.kInShop);
												}
												else
												{
													weldPoint2.Connect(new FilerObject[2] { plate, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
												}
												weldPoint2.WriteToDb();
												if (!string.IsNullOrEmpty(weldPoint2.Handle))
												{
													list_1.Add(weldPoint2.Handle);
												}
											}
										}
										catch
										{
										}
									}
								}
							}
							if (steelWebStiffenerConfig_0.SidePlacement != StiffenerSidePlacement.BothSides && steelWebStiffenerConfig_0.SidePlacement != StiffenerSidePlacement.RightSideOnly)
							{
								continue;
							}
							Point3d point3d2 = new Point3d(centerAxis.x - vector3d2.x * (webThickness / 2.0 + stiffenerWidth / 2.0), centerAxis.y - vector3d2.y * (webThickness / 2.0 + stiffenerWidth / 2.0), centerAxis.z - vector3d2.z * (webThickness / 2.0 + stiffenerWidth / 2.0));
							List<Point3d> list4 = QyvTUAHU7ud(point3d2, vector3d2, vector3d, stiffenerWidth, stiffenerLength, steelWebStiffenerConfig_0, bool_0: false);
							Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d2, vector3d), list4.ToArray());
							plate2.Thickness = thickness;
							plate2.Portioning = 0.5;
							plate2.WriteToDb();
							if (string.IsNullOrEmpty(plate2.Handle))
							{
								continue;
							}
							list_1.Add(plate2.Handle);
							if (!(steelWebStiffenerConfig_0.WeldThicknessWeb <= 0.0))
							{
								try
								{
									WeldPoint weldPoint3 = new WeldPoint(new Point3d(centerAxis.x - vector3d2.x * (webThickness / 2.0), centerAxis.y - vector3d2.y * (webThickness / 2.0), centerAxis.z - vector3d2.z * (webThickness / 2.0)), vector3d, yvec);
									weldPoint3.Thickness = steelWebStiffenerConfig_0.WeldThicknessWeb;
									weldPoint3.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
									if (!(filerObject != null))
									{
										weldPoint3.Connect(new FilerObject[1] { plate2 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									else
									{
										weldPoint3.Connect(new FilerObject[2] { plate2, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
									}
									weldPoint3.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint3.Handle))
									{
										list_1.Add(weldPoint3.Handle);
									}
								}
								catch
								{
								}
							}
							if (!(steelWebStiffenerConfig_0.WeldThicknessFlange > 0.0))
							{
								continue;
							}
							try
							{
								double[] array = new double[2]
								{
									stiffenerLength / 2.0,
									0.0 - stiffenerLength / 2.0
								};
								foreach (double num6 in array)
								{
									WeldPoint weldPoint4 = new WeldPoint(new Point3d(point3d2.x + vector3d.x * num6, point3d2.y + vector3d.y * num6, point3d2.z + vector3d.z * num6), vector3d2, yvec);
									weldPoint4.Thickness = steelWebStiffenerConfig_0.WeldThicknessFlange;
									weldPoint4.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
									if (!(filerObject != null))
									{
										weldPoint4.Connect(new FilerObject[1] { plate2 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									else
									{
										weldPoint4.Connect(new FilerObject[2] { plate2, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
									}
									weldPoint4.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint4.Handle))
									{
										list_1.Add(weldPoint4.Handle);
									}
								}
							}
							catch
							{
							}
						}
						fabricationTransaction.Commit();
						return true;
					}
					LastErrorMessage = "Be day tam suon gia cuong khong hop le.";
					return false;
				}
				LastErrorMessage = "Khong co vi tri suon gia cuong nao hop le duoc tao.";
				return false;
			}
			LastErrorMessage = "Khong tim thay Solid 3D cua cau kien.";
			return false;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi khi tao suon gia cuong bung dam cot: ", ex2);
			LastErrorMessage = ex2.Message;
			return false;
		}
	}

	public static void UY8TUgrdPu3(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0, out double double_1, out double double_2, out XYZ xyz_2, out XYZ xyz_3)
	{
		double_1 = 0.0;
		double_2 = 0.0;
		xyz_2 = transform_0.BasisY.Normalize();
		xyz_3 = transform_0.BasisX.Normalize();
		if (list_0 != null && list_0.Count != 0 && double_0 > 50.0)
		{
			XYZ xYZ = transform_0.BasisX.Normalize();
			if (!(Math.Abs(xYZ.DotProduct(xyz_1)) <= 0.8))
			{
				xYZ = transform_0.BasisY.Normalize();
			}
			if (!(Math.Abs(xYZ.DotProduct(xyz_1)) <= 0.8))
			{
				xYZ = transform_0.BasisZ.Normalize();
			}
			XYZ xYZ2 = xyz_1.CrossProduct(xYZ).Normalize();
			xYZ = xYZ2.CrossProduct(xyz_1).Normalize();
			double num = 50.0;
			double num2 = Math.Max(100.0, double_0 - 50.0);
			QKCTUamcHus(list_0, xyz_0, xyz_1, xYZ, xYZ2, num, out var double_3, out var double_4, out var double_5, out var double_6);
			QKCTUamcHus(list_0, xyz_0, xyz_1, xYZ, xYZ2, num2, out var double_7, out var double_8, out var double_9, out var double_10);
			double num3 = Math.Max(double_4 - double_3, double_8 - double_7);
			double num4 = Math.Max(double_6 - double_5, double_10 - double_9);
			double num5;
			double num6;
			double num7;
			double num8;
			if (num3 < num4)
			{
				xyz_2 = xYZ2;
				xyz_3 = xYZ;
				num5 = double_6;
				num6 = double_10;
				num7 = double_5;
				num8 = double_9;
			}
			else
			{
				xyz_2 = xYZ;
				xyz_3 = xYZ2;
				num5 = double_4;
				num6 = double_8;
				num7 = double_3;
				num8 = double_7;
			}
			double num9 = num2 - num;
			if (num9 > 10.0)
			{
				double_1 = (num6 - num5) / num9;
				double_2 = (num8 - num7) / num9;
			}
		}
	}

	private static void QKCTUamcHus(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		double_1 = 999999.0;
		double_2 = -999999.0;
		double_3 = 999999.0;
		double_4 = -999999.0;
		XYZ xYZ = xyz_0 + xyz_1 * (double_0 / 304.8);
		foreach (Solid item in list_0)
		{
			foreach (Edge edge in item.Edges)
			{
				IList<XYZ> list = edge.Tessellate();
				if (list == null || list.Count < 2)
				{
					continue;
				}
				for (int i = 0; i < list.Count - 1; i++)
				{
					XYZ xYZ2 = list[i];
					XYZ xYZ3 = list[i + 1];
					double num = (xYZ2 - xYZ).DotProduct(xyz_1);
					double num2 = (xYZ3 - xYZ).DotProduct(xyz_1);
					if ((!(num > 0.0) && !(num2 < 0.0)) || (!(num < 0.0) && num2 <= 0.0))
					{
						double num3 = num2 - num;
						double num4 = ((Math.Abs(num3) <= 1E-06) ? 0.5 : ((0.0 - num) / num3));
						XYZ xYZ4 = xYZ2 + num4 * (xYZ3 - xYZ2) - xYZ;
						double num5 = xYZ4.DotProduct(xyz_2) * 304.8;
						double num6 = xYZ4.DotProduct(xyz_3) * 304.8;
						if (!(num5 >= double_1))
						{
							double_1 = num5;
						}
						if (!(num5 <= double_2))
						{
							double_2 = num5;
						}
						if (!(num6 >= double_3))
						{
							double_3 = num6;
						}
						if (num6 > double_4)
						{
							double_4 = num6;
						}
					}
				}
			}
		}
	}

	public static void jXRTUKcsDMS(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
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

	public static LMJEPkhmuW5X6koPoYxp aBHTUE0dvdI(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, object object_1, double double_0, double double_1, SteelWebStiffenerConfig steelWebStiffenerConfig_0, double double_2, double double_3, XYZ xyz_2, XYZ xyz_3)
	{
		LMJEPkhmuW5X6koPoYxp lMJEPkhmuW5X6koPoYxp = new LMJEPkhmuW5X6koPoYxp();
		double num = Math.Min(30.0, Math.Max(10.0, double_1 * 0.02));
		double num2 = Math.Max(0.0, double_0 - num);
		double num3 = Math.Min(double_1, double_0 + num);
		double num4 = double_2;
		double num5 = double_3;
		if (!(num3 - num2 <= 5.0))
		{
			QKCTUamcHus(list_0, xyz_0, xyz_1, xyz_2, xyz_3, num2, out var double_4, out var double_5, out var _, out var _);
			QKCTUamcHus(list_0, xyz_0, xyz_1, xyz_2, xyz_3, num3, out var double_8, out var double_9, out var _, out var _);
			if (double_5 > -99999.0 && double_9 > -99999.0 && double_4 < 99999.0 && double_8 < 99999.0)
			{
				num4 = (double_9 - double_5) / (num3 - num2);
				num5 = (double_8 - double_4) / (num3 - num2);
			}
		}
		double num6 = 0.0;
		if (steelWebStiffenerConfig_0 != null)
		{
			if (steelWebStiffenerConfig_0.AlignmentMode != StiffenerAlignmentMode.PerpendicularToTopFlange)
			{
				if (steelWebStiffenerConfig_0.AlignmentMode == StiffenerAlignmentMode.PerpendicularToBottomFlange)
				{
					num6 = num5;
				}
			}
			else
			{
				num6 = num4;
			}
		}
		XYZ xYZ = (xyz_1 + xyz_2 * num6).Normalize();
		XYZ xYZ2 = (-xyz_1 * num6 + xyz_2).Normalize();
		XYZ xYZ3 = xYZ.CrossProduct(xYZ2).Normalize();
		lMJEPkhmuW5X6koPoYxp.VCutNormal = xYZ;
		lMJEPkhmuW5X6koPoYxp.VFlange = xYZ2;
		lMJEPkhmuW5X6koPoYxp.VWeb = xYZ3;
		lMJEPkhmuW5X6koPoYxp.LocalSlope = num6;
		XYZ xYZ4 = xyz_0 + xyz_1 * (double_0 / 304.8);
		List<XYZ> list = new List<XYZ>();
		foreach (Solid item3 in list_0)
		{
			foreach (Edge edge in item3.Edges)
			{
				IList<XYZ> list2 = edge.Tessellate();
				if (list2 == null || list2.Count < 2)
				{
					continue;
				}
				for (int i = 0; i < list2.Count - 1; i++)
				{
					XYZ xYZ5 = list2[i];
					XYZ xYZ6 = list2[i + 1];
					double num7 = (xYZ5 - xYZ4).DotProduct(xYZ);
					double num8 = (xYZ6 - xYZ4).DotProduct(xYZ);
					if ((!(num7 > 0.0) && !(num8 < 0.0)) || (!(num7 < 0.0) && num8 <= 0.0))
					{
						double num9 = num8 - num7;
						double num10 = ((Math.Abs(num9) <= 1E-06) ? 0.5 : ((0.0 - num7) / num9));
						XYZ item = xYZ5 + num10 * (xYZ6 - xYZ5);
						list.Add(item);
					}
				}
			}
		}
		if (list.Count >= 4)
		{
			double num11 = 999999.0;
			double num12 = -999999.0;
			double num13 = 999999.0;
			double num14 = -999999.0;
			foreach (XYZ item4 in list)
			{
				XYZ xYZ7 = item4 - xYZ4;
				double num15 = xYZ7.DotProduct(xYZ2) * 304.8;
				double num16 = xYZ7.DotProduct(xYZ3) * 304.8;
				if (!(num15 >= num11))
				{
					num11 = num15;
				}
				if (!(num15 <= num12))
				{
					num12 = num15;
				}
				if (!(num16 >= num13))
				{
					num13 = num16;
				}
				if (num16 > num14)
				{
					num14 = num16;
				}
			}
			double num17 = num12 - num11;
			double num18 = num14 - num13;
			lMJEPkhmuW5X6koPoYxp.TotalDepth = num17;
			lMJEPkhmuW5X6koPoYxp.FlangeWidth = num18;
			double num19 = (num13 + num14) / 2.0;
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			foreach (XYZ item5 in list)
			{
				XYZ xYZ8 = item5 - xYZ4;
				double item2 = xYZ8.DotProduct(xYZ2) * 304.8;
				double num20 = xYZ8.DotProduct(xYZ3) * 304.8;
				if (Math.Abs(num20 - num19) <= Math.Max(20.0, num18 * 0.3))
				{
					list3.Add(item2);
					list4.Add(Math.Abs(num20 - num19));
				}
			}
			double num21 = num17 - 24.0;
			double num22 = (num11 + num12) / 2.0;
			if (list3.Count >= 2)
			{
				double num23 = list3.Min();
				double num24 = list3.Max();
				double num25 = num24 - num23;
				if (num25 > 20.0 && num25 < 4000.0)
				{
					num21 = num25;
					num22 = (num23 + num24) / 2.0;
				}
			}
			double num26 = ((list4.Count <= 0) ? 8.0 : (list4.Max() * 2.0));
			if (!(num26 >= 4.0) || num26 > 60.0)
			{
				num26 = 8.0;
			}
			lMJEPkhmuW5X6koPoYxp.WebThickness = num26;
			lMJEPkhmuW5X6koPoYxp.StiffenerLength = ((steelWebStiffenerConfig_0 != null && steelWebStiffenerConfig_0.AutoFitDepth) ? num21 : (steelWebStiffenerConfig_0?.CustomLength ?? 240.0));
			lMJEPkhmuW5X6koPoYxp.StiffenerWidth = ((steelWebStiffenerConfig_0 != null && steelWebStiffenerConfig_0.AutoFitWidth) ? ((num18 - num26) / 2.0 - (steelWebStiffenerConfig_0?.FlangeEdgeSetback ?? 0.0)) : (steelWebStiffenerConfig_0?.CustomWidth ?? 100.0));
			XYZ xYZ9 = xYZ4 + xYZ2 * (num22 / 304.8) + xYZ3 * (num19 / 304.8);
			lMJEPkhmuW5X6koPoYxp.CenterAxis = new Point3d(xYZ9.X * 304.8, xYZ9.Y * 304.8, xYZ9.Z * 304.8);
			XYZ xYZ10 = xYZ9 - xyz_0;
			lMJEPkhmuW5X6koPoYxp.CenterLocalX = xYZ10.DotProduct(xyz_1) * 304.8;
			lMJEPkhmuW5X6koPoYxp.CenterLocalY = xYZ10.DotProduct(xyz_3) * 304.8;
			lMJEPkhmuW5X6koPoYxp.CenterLocalZ = xYZ10.DotProduct(xyz_2) * 304.8;
			lMJEPkhmuW5X6koPoYxp.IsSolidProbeSuccess = true;
			return lMJEPkhmuW5X6koPoYxp;
		}
		lMJEPkhmuW5X6koPoYxp.IsSolidProbeSuccess = false;
		return lMJEPkhmuW5X6koPoYxp;
	}

	public static List<Solid> FXMTU4DwMOn(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				rQCTUoXDhXY(geometryElement, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void rQCTUoXDhXY(GeometryElement geometryElement_0, List<Solid> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0001 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						rQCTUoXDhXY(instanceGeometry, list_0);
					}
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	public static List<double> h9ITUkWYoZ9(double double_0, SteelWebStiffenerConfig steelWebStiffenerConfig_0)
	{
		List<double> list = new List<double>();
		if (double_0 > 10.0)
		{
			double num = double_0 / 2.0;
			switch (steelWebStiffenerConfig_0.DistributionMode)
			{
			case StiffenerDistributionMode.SpecificOffsets:
			{
				string[] array = steelWebStiffenerConfig_0.CustomOffsetsText.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				for (int k = 0; k < array.Length; k++)
				{
					if (double.TryParse(array[k].Trim(), out var result) && result > 0.0 && result < double_0)
					{
						list.Add(result);
					}
				}
				list.Sort();
				break;
			}
			case StiffenerDistributionMode.SpacingList:
			{
				List<double> list2 = FKaTUYbX29n(steelWebStiffenerConfig_0.SpacingListText);
				if (list2.Count == 0)
				{
					list2.Add(300.0);
				}
				if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.Start)
				{
					if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.End)
					{
						if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.Center)
						{
							double num8 = 0.0;
							double num9 = double_0;
							foreach (double item in list2)
							{
								num8 += item;
								num9 -= item;
								if (!(num8 >= num - 0.001))
								{
									list.Add(num8);
								}
								if (num9 > num + 0.001)
								{
									list.Add(num9);
								}
							}
							break;
						}
						list.Add(num);
						double num10 = num;
						double num11 = num;
						foreach (double item2 in list2)
						{
							num10 += item2;
							num11 -= item2;
							if (!(num10 >= double_0 - steelWebStiffenerConfig_0.EndOffset))
							{
								list.Add(num10);
							}
							if (num11 > steelWebStiffenerConfig_0.StartOffset)
							{
								list.Add(num11);
							}
						}
						break;
					}
					double num12 = double_0;
					foreach (double item3 in list2)
					{
						num12 -= item3;
						if (num12 > 0.0)
						{
							list.Add(num12);
						}
					}
					list.Reverse();
					break;
				}
				double num13 = 0.0;
				foreach (double item4 in list2)
				{
					num13 += item4;
					if (num13 < double_0)
					{
						list.Add(num13);
					}
				}
				break;
			}
			case StiffenerDistributionMode.UniformStep:
			{
				double num14 = Math.Max(50.0, steelWebStiffenerConfig_0.StepSpacing);
				double num15 = Math.Max(0.0, steelWebStiffenerConfig_0.StartOffset);
				double num16 = double_0 - Math.Max(0.0, steelWebStiffenerConfig_0.EndOffset);
				if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.Start)
				{
					if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.End)
					{
						if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.Center)
						{
							for (double num17 = num15; num17 < num - 0.001; num17 += num14)
							{
								list.Add(num17);
							}
							for (double num18 = num16; num18 > num + 0.001; num18 -= num14)
							{
								list.Add(num18);
							}
							list.Sort();
							break;
						}
						list.Add(num);
						for (double num19 = num + num14; num19 <= num16 + 0.001; num19 += num14)
						{
							list.Add(num19);
						}
						for (double num20 = num - num14; num20 >= num15 - 0.001; num20 -= num14)
						{
							list.Add(num20);
						}
						list.Sort();
					}
					else
					{
						for (double num21 = num16; num21 >= num15 - 0.001; num21 -= num14)
						{
							list.Add(num21);
						}
						list.Reverse();
					}
				}
				else
				{
					for (double num22 = num15; num22 <= num16 + 0.001; num22 += num14)
					{
						list.Add(num22);
					}
				}
				break;
			}
			case StiffenerDistributionMode.EqualCount:
			{
				int num2 = Math.Max(1, steelWebStiffenerConfig_0.NumberOfStiffeners);
				double num3 = Math.Max(0.0, steelWebStiffenerConfig_0.StartOffset);
				double num4 = double_0 - Math.Max(0.0, steelWebStiffenerConfig_0.EndOffset);
				if (num4 <= num3)
				{
					break;
				}
				if (num2 != 1)
				{
					if (steelWebStiffenerConfig_0.OriginReference != StiffenerOriginReference.Center || num2 % 2 != 1)
					{
						double num5 = (num4 - num3) / (double)(num2 - 1);
						for (int i = 0; i < num2; i++)
						{
							list.Add(num3 + (double)i * num5);
						}
						break;
					}
					list.Add(num);
					int num6 = (num2 - 1) / 2;
					double num7 = (num - num3) / (double)num6;
					for (int j = 1; j <= num6; j++)
					{
						list.Add(num + (double)j * num7);
						list.Add(num - (double)j * num7);
					}
				}
				else
				{
					list.Add(num);
				}
				break;
			}
			}
			return (from x in list.Distinct()
				orderby x
				select x).ToList();
		}
		return list;
	}

	private static List<Point3d> QyvTUAHU7ud(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1, SteelWebStiffenerConfig steelWebStiffenerConfig_0, bool bool_0)
	{
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 / 2.0;
		double num2 = double_1 / 2.0;
		double num3 = Math.Min(steelWebStiffenerConfig_0.InnerChamferX, double_0);
		double num4 = Math.Min(steelWebStiffenerConfig_0.InnerChamferY, num2);
		double num5 = Math.Min(steelWebStiffenerConfig_0.OuterChamferX, double_0);
		double num6 = Math.Min(steelWebStiffenerConfig_0.OuterChamferY, num2);
		List<Point> list = new List<Point>();
		if (!bool_0)
		{
			list.Add(new Point(num - num3, 0.0 - num2));
			list.Add(new Point(0.0 - num + num5, 0.0 - num2));
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				list.Add(new Point(0.0 - num, 0.0 - num2 + num6));
				list.Add(new Point(0.0 - num, num2 - num6));
			}
			list.Add(new Point(0.0 - num + num5, num2));
			list.Add(new Point(num - num3, num2));
			if (!(num3 <= 0.0) || num4 > 0.0)
			{
				list.Add(new Point(num, num2 - num4));
				list.Add(new Point(num, 0.0 - num2 + num4));
			}
		}
		else
		{
			list.Add(new Point(0.0 - num + num3, 0.0 - num2));
			list.Add(new Point(num - num5, 0.0 - num2));
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				list.Add(new Point(num, 0.0 - num2 + num6));
			}
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				list.Add(new Point(num, num2 - num6));
			}
			list.Add(new Point(num - num5, num2));
			list.Add(new Point(0.0 - num + num3, num2));
			if (!(num3 <= 0.0) || num4 > 0.0)
			{
				list.Add(new Point(0.0 - num, num2 - num4));
				list.Add(new Point(0.0 - num, 0.0 - num2 + num4));
			}
		}
		List<Point> list2 = new List<Point>();
		Point val;
		foreach (Point item in list)
		{
			Point current = item;
			if (list2.Count != 0)
			{
				double x = current.X;
				val = list2.Last();
				if (!(Math.Abs(x - val.X) > 0.1))
				{
					double y = current.Y;
					val = list2.Last();
					if (!(Math.Abs(y - val.Y) > 0.1))
					{
						continue;
					}
				}
			}
			list2.Add(current);
		}
		if (list2.Count > 1)
		{
			val = list2[0];
			double x2 = val.X;
			val = list2.Last();
			if (Math.Abs(x2 - val.X) <= 0.1)
			{
				val = list2[0];
				double y2 = val.Y;
				val = list2.Last();
				if (Math.Abs(y2 - val.Y) <= 0.1)
				{
					list2.RemoveAt(list2.Count - 1);
				}
			}
		}
		List<Point3d> list3 = new List<Point3d>();
		foreach (Point item2 in list2)
		{
			Point current2 = item2;
			list3.Add(new Point3d(point3d_0.x + vector3d_0.x * current2.X + vector3d_1.x * current2.Y, point3d_0.y + vector3d_0.y * current2.Y + vector3d_1.y * current2.Y, point3d_0.z + vector3d_0.z * current2.X + vector3d_1.z * current2.Y));
		}
		return list3;
	}

	private static FilerObject? XDiTUF3r5Pq(Autodesk.Revit.DB.Document document_0, Reference reference_0)
	{
		try
		{
			Autodesk.AdvanceSteel.DocumentManagement.Document currentDocument = DocumentManager.GetCurrentDocument();
			if (currentDocument != null)
			{
				OpenDatabase currentDatabase = currentDocument.CurrentDatabase;
				if (currentDatabase != null)
				{
					document_0.GetElement(reference_0);
					Guid fabricationUniqueID = SteelElementProperties.GetFabricationUniqueID(document_0, reference_0);
					if (fabricationUniqueID != Guid.Empty)
					{
						string handle = currentDatabase.getUidDictionary().GetHandle(fabricationUniqueID);
						if (!string.IsNullOrEmpty(handle))
						{
							return FilerObject.GetFilerObjectByHandle(handle);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi lay FilerObject tu Reference: ", ex);
		}
		return null;
	}

	public static List<double> FKaTUYbX29n(string string_1)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			string[] array = string_1.Split(new char[3] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains('*'))
				{
					if (double.TryParse(text, out var result))
					{
						list.Add(result);
					}
					continue;
				}
				string[] array2 = text.Split('*');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && double.TryParse(array2[1], out var result3))
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(result3);
					}
				}
			}
			return list;
		}
		return list;
	}

	static SteelWebStiffenerService()
	{
		F2HTUdatUd9 = string.Empty;
	}

	internal static bool u5VND1retVilGXHdqnko()
	{
		return kV39XKrepgBOBVoi5lFE == null;
	}
}
