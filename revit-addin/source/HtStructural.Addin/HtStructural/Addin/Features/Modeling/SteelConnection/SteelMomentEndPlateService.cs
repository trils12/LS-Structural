using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.AdvanceSteel.CADAccess;
using Autodesk.AdvanceSteel.ConstructionTypes;
using Autodesk.AdvanceSteel.DocumentManagement;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.Revit.DB.Structure;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SteelMomentEndPlateService
{
	public class QqHRX83xBvT0t7ohCoIK
	{
		[CompilerGenerated]
		private bool BgQ3xGKroXL;

		[CompilerGenerated]
		private double jQd3xheEWdg = 300.0;

		[CompilerGenerated]
		private double mVH3xwMB00s = 200.0;

		[CompilerGenerated]
		private double Bp23xQSG6AW = 8.0;

		[CompilerGenerated]
		private double Nio3x6eFKLg = 12.0;

		[CompilerGenerated]
		private XYZ HNr3xrOiTPG = XYZ.BasisY;

		[CompilerGenerated]
		private XYZ IMG3xXjAYnq = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ WR33x0SOYeV = XYZ.Zero;

		private static object PEIYwXrOa6R6yD11Zarf;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return BgQ3xGKroXL;
			}
			[CompilerGenerated]
			set
			{
				BgQ3xGKroXL = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return jQd3xheEWdg;
			}
			[CompilerGenerated]
			set
			{
				jQd3xheEWdg = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return mVH3xwMB00s;
			}
			[CompilerGenerated]
			set
			{
				mVH3xwMB00s = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return Bp23xQSG6AW;
			}
			[CompilerGenerated]
			set
			{
				Bp23xQSG6AW = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return Nio3x6eFKLg;
			}
			[CompilerGenerated]
			set
			{
				Nio3x6eFKLg = value;
			}
		}

		public XYZ VectorH
		{
			[CompilerGenerated]
			get
			{
				return HNr3xrOiTPG;
			}
			[CompilerGenerated]
			set
			{
				HNr3xrOiTPG = value;
			}
		}

		public XYZ VectorB
		{
			[CompilerGenerated]
			get
			{
				return IMG3xXjAYnq;
			}
			[CompilerGenerated]
			set
			{
				IMG3xXjAYnq = value;
			}
		}

		public XYZ SectionCentroid
		{
			[CompilerGenerated]
			get
			{
				return WR33x0SOYeV;
			}
			[CompilerGenerated]
			set
			{
				WR33x0SOYeV = value;
			}
		}

		internal static bool zTWDkmrOK4rVJ2a6ulBK()
		{
			return PEIYwXrOa6R6yD11Zarf == null;
		}
	}

	[CompilerGenerated]
	private static string OEAslklMlLC;

	private static object EIasB0wLrEDcbebT3MYc;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return OEAslklMlLC;
		}
		[CompilerGenerated]
		set
		{
			OEAslklMlLC = value;
		}
	}

	public static bool tXQslyLZbAb(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, double double_0, double double_1, double double_2, double double_3, double double_4, string string_1, string string_2, double double_5, double double_6, List<double> list_0, List<double> list_1, List<double> list_2, List<double> list_3, double double_7, double double_8, bool bool_0, double double_9, double double_10, double double_11, List<double> list_4, bool bool_1, double double_12, double double_13, bool bool_2, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, List<double> list_5, bool bool_3, List<string> list_6, out List<string> list_7, bool bool_4 = true)
	{
		LastErrorMessage = "";
		list_7 = new List<string>();
		try
		{
			LogHelper.Log("SteelMomentEndPlateService: Bat dau thuc hien tao lien ket");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			if (list_6 != null && list_6.Count > 0)
			{
				LogHelper.Log($"SteelMomentEndPlateService: Bat dau xoa {list_6.Count} doi tuong cu...");
				List<ElementId> list = new List<ElementId>();
				foreach (string item9 in list_6)
				{
					if (string.IsNullOrEmpty(item9))
					{
						continue;
					}
					long result2;
					if (!item9.StartsWith("RevitVoid:"))
					{
						if (item9.StartsWith("RevitBolt:") && long.TryParse(item9.Substring("RevitBolt:".Length), out var result))
						{
							list.Add(ElementIdCompat.KSInAEUoaV8((int)result));
						}
					}
					else if (long.TryParse(item9.Substring("RevitVoid:".Length), out result2))
					{
						list.Add(ElementIdCompat.KSInAEUoaV8((int)result2));
					}
				}
				if (list.Count > 0)
				{
					try
					{
						using (Autodesk.Revit.DB.Transaction transaction = new Autodesk.Revit.DB.Transaction(document_0, "Delete Old Moment End Plate Void and Bolt Elements"))
						{
							transaction.Start();
							foreach (ElementId item10 in list)
							{
								if (document_0.GetElement(item10) != null)
								{
									document_0.Delete(item10);
								}
							}
							transaction.Commit();
						}
						LogHelper.Log($"SteelMomentEndPlateService: Da xoa {list.Count} Revit Void & Bolt cu.");
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa Revit Void/Bolt cu: " + ex.Message);
					}
				}
			}
			bool flag = false;
			XYZ zero = XYZ.Zero;
			XYZ basisZ = XYZ.BasisZ;
			XYZ basisX = XYZ.BasisX;
			double num = 300.0;
			double num2 = 150.0;
			new HashSet<ElementId>(new FilteredElementCollector(document_0).WhereElementIsNotElementType().ToElementIds());
			if (familyInstance2.Location is LocationCurve { Curve: var curve })
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ = fyDslWLKcfX(familyInstance);
				XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, (endPoint.Z + endPoint2.Z) / 2.0);
				double num3 = endPoint.DistanceTo(xYZ2);
				double num4 = endPoint2.DistanceTo(xYZ2);
				XYZ xYZ3 = ((num3 >= num4) ? endPoint2 : endPoint);
				XYZ xYZ4 = ((num3 >= num4) ? (endPoint - endPoint2).Normalize() : (endPoint2 - endPoint).Normalize());
				XYZ xYZ5 = familyInstance.GetTransform().BasisZ.Normalize();
				var (num5, num6, num7, num8, _, xYZ6, xYZ7, xYZ8) = qJYsl7mNOPc(familyInstance, xYZ2, xYZ5);
				if (xYZ8 != null && xYZ8.DistanceTo(XYZ.Zero) > 0.001)
				{
					xYZ2 = xYZ8;
				}
				LogHelper.Log($"SteelMomentEndPlateService: Kich thuoc Cot doc duoc (Solid Probe): colH={num5}, colB={num6}, colTf={num7}, colTw={num8}, VectorH={xYZ6}, VectorB={xYZ7}, Centroid={xYZ2}");
				(double, double, double, double, double, XYZ, XYZ, XYZ) tuple2 = Nc0sl1TDBhK(familyInstance2, xYZ3, xYZ4);
				double item = tuple2.Item1;
				double item2 = tuple2.Item2;
				double item3 = tuple2.Item3;
				double item4 = tuple2.Item4;
				num = item;
				num2 = item2;
				LogHelper.Log($"SteelMomentEndPlateService: Kich thuoc Dam doc duoc (Solid Probe): beamH={item}, beamB={item2}, beamTf={item3}, beamTw={item4}");
				FilerObject filerObject = p8GslSx4wWy(document_0, new Reference(familyInstance));
				FilerObject filerObject2 = p8GslSx4wWy(document_0, new Reference(familyInstance2));
				if (filerObject == null || filerObject2 == null)
				{
					LogHelper.WjZndVAcK3k("Mot hoac ca hai cau kien la thep to hop / khong co Steel Fabrication FilerObject. He thong se dung Plate, Bolts, Welds, Stiffeners doc lap.");
				}
				double x = xYZ.X * 304.8;
				double y = xYZ.Y * 304.8;
				double z = xYZ.Z * 304.8;
				new Point3d(x, y, z);
				Transform transform = familyInstance2.GetTransform();
				XYZ xYZ9 = transform.BasisY.Normalize();
				XYZ xYZ10 = transform.BasisZ.Normalize();
				(PlanarFace?, Reference?, XYZ, XYZ) tuple3 = DXQslKvU6op(familyInstance, xYZ3, xYZ4);
				var (planarFace, _, _, _) = tuple3;
				_ = tuple3.Item2;
				XYZ item5 = tuple3.Item3;
				XYZ item6 = tuple3.Item4;
				XYZ xYZ11;
				XYZ xYZ13;
				if (!(planarFace != null) || !(item5.GetLength() > 0.0001))
				{
					xYZ11 = ((xYZ4.DotProduct(xYZ6) < 0.0) ? (-xYZ6) : xYZ6);
					XYZ xYZ12 = xYZ2 + xYZ11 * (num5 / 2.0 / 304.8);
					double num9 = xYZ4.DotProduct(xYZ11);
					if (Math.Abs(num9) <= 0.0001)
					{
						xYZ13 = xYZ3;
					}
					else
					{
						double num10 = (xYZ12 - xYZ3).DotProduct(xYZ11) / num9;
						xYZ13 = xYZ3 + num10 * xYZ4;
					}
				}
				else
				{
					xYZ11 = item5;
					xYZ13 = item6;
					LogHelper.Log($"SteelMomentEndPlateService: Tim thay PlanarFace canh cot that tu Solid 3D: normal={xYZ11}, intersectPoint={xYZ13}");
				}
				XYZ xYZ14 = xYZ11.CrossProduct(xYZ5).Normalize();
				if (!(xYZ14.GetLength() >= 0.001))
				{
					xYZ14 = xYZ7;
				}
				Vector3d vector3d = new Vector3d(xYZ11.X, xYZ11.Y, xYZ11.Z);
				Vector3d vector3d2 = new Vector3d(xYZ14.X, xYZ14.Y, xYZ14.Z);
				Vector3d vector3d3 = new Vector3d(xYZ5.X, xYZ5.Y, xYZ5.Z);
				Point3d point3d = new Point3d(xYZ13.X * 304.8, xYZ13.Y * 304.8, xYZ13.Z * 304.8);
				double num11 = 0.0;
				Parameter parameter = ((Element)familyInstance2).get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
				if (parameter != null && parameter.HasValue)
				{
					ZJustification zJustification = (ZJustification)parameter.AsInteger();
					if (zJustification != ZJustification.Top)
					{
						if (zJustification == ZJustification.Bottom)
						{
							num11 = item / 2.0;
						}
					}
					else
					{
						num11 = (0.0 - item) / 2.0;
					}
				}
				int num12 = 0;
				Parameter parameter2 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
				if (parameter2 != null && parameter2.HasValue)
				{
					num12 = parameter2.AsInteger();
				}
				if (num12 != 1)
				{
					Parameter parameter3 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE);
					if (parameter3 == null)
					{
						string[] array = new string[4] { "z Offset Value", "z_OFFSET_VALUE", "z Offset", "Z Offset Value" };
						foreach (string name in array)
						{
							parameter3 = familyInstance2.LookupParameter(name);
							if (parameter3 != null)
							{
								break;
							}
						}
					}
					if (parameter3 != null && parameter3.HasValue)
					{
						num11 += parameter3.AsDouble() * 304.8;
					}
				}
				else if (num3 >= num4)
				{
					Parameter parameter4 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.END_Z_OFFSET_VALUE);
					if (parameter4 == null)
					{
						string[] array = new string[3] { "End z Offset Value", "End_z_Offset_Value", "End Z Offset Value" };
						foreach (string name2 in array)
						{
							parameter4 = familyInstance2.LookupParameter(name2);
							if (parameter4 != null)
							{
								break;
							}
						}
					}
					if (parameter4 != null && parameter4.HasValue)
					{
						num11 += parameter4.AsDouble() * 304.8;
					}
				}
				else
				{
					Parameter parameter5 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.START_Z_OFFSET_VALUE);
					if (parameter5 == null)
					{
						string[] array = new string[3] { "Start z Offset Value", "Start_z_Offset_Value", "Start Z Offset Value" };
						foreach (string name3 in array)
						{
							parameter5 = familyInstance2.LookupParameter(name3);
							if (parameter5 != null)
							{
								break;
							}
						}
					}
					if (parameter5 != null && parameter5.HasValue)
					{
						num11 += parameter5.AsDouble() * 304.8;
					}
				}
				Point3d point3d2 = new Point3d(point3d.x + xYZ10.X * num11, point3d.y + xYZ10.Y * num11, point3d.z + xYZ10.Z * num11);
				LogHelper.Log($"SteelMomentEndPlateService: Da tinh offsetZ = {num11}mm de can bang cao do dac dam");
				Vector3d vector3d4 = new Vector3d(xYZ11.X, xYZ11.Y, xYZ11.Z);
				Vector3d vector3d5 = new Vector3d(xYZ4.X, xYZ4.Y, xYZ4.Z);
				Vector3d vector3d6 = new Vector3d(xYZ9.X, xYZ9.Y, xYZ9.Z);
				Vector3d vector3d7 = new Vector3d(xYZ10.X, xYZ10.Y, xYZ10.Z);
				Point3d point3d3 = new Point3d(point3d2.x + vector3d4.x * double_0, point3d2.y + vector3d4.y * double_0, point3d2.z + vector3d4.z * double_0);
				zero = new XYZ(point3d3.x / 304.8, point3d3.y / 304.8, point3d3.z / 304.8);
				basisZ = -xYZ11;
				basisX = xYZ9;
				double num13 = (double_3 - double_4) / 2.0;
				Point3d point3d4 = new Point3d(point3d3.x + vector3d7.x * num13, point3d3.y + vector3d7.y * num13, point3d3.z + vector3d7.z * num13);
				Autodesk.AdvanceSteel.Geometry.Plane plane = new Autodesk.AdvanceSteel.Geometry.Plane(point3d4, vector3d6, vector3d7);
				List<double> list2 = new List<double>();
				double num14 = item / 2.0;
				double num15 = 0.0;
				foreach (double item11 in list_0)
				{
					num15 += item11;
					list2.Add(num14 + num15);
				}
				List<double> list3 = new List<double>();
				num15 = 0.0;
				foreach (double item12 in list_1)
				{
					num15 += item12;
					list3.Add(num14 - num15);
				}
				List<double> list4 = new List<double>();
				num14 = (0.0 - item) / 2.0;
				num15 = 0.0;
				foreach (double item13 in list_2)
				{
					num15 += item13;
					list4.Add(num14 + num15);
				}
				List<double> list5 = new List<double>();
				num15 = 0.0;
				foreach (double item14 in list_3)
				{
					num15 += item14;
					list5.Add(num14 - num15);
				}
				string text = string_1;
				if (!(string_1 == "DIN 7990"))
				{
					switch (string_1)
					{
					case "ISO 4014":
						text = "4014";
						break;
					case "Anchor":
						text = "US Hooked Anchors";
						break;
					case "AnchorM":
						text = "Anchors L - PN";
						break;
					}
				}
				else
				{
					text = "7990";
				}
				string string_3 = string_2;
				string string_4 = "Mu2S";
				switch (text)
				{
				case "ASTM A325":
				case "ASTM A490":
					string_3 = "10.9";
					string_4 = "Mu2S";
					break;
				case "7990":
				{
					string text2;
					switch (string_2)
					{
					case "8.8":
					case "10.9":
					case "10.9S":
						text2 = "5.6";
						break;
					default:
						text2 = "4.6";
						break;
					}
					string_3 = text2;
					string_4 = "MuS";
					break;
				}
				case "4014":
					string_3 = ((!(string_2 == "8.8")) ? "10.9" : "8.8");
					string_4 = "Mu2S";
					break;
				}
				List<XYZ> list6 = new List<XYZ>();
				using (FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Mat Bich Mo-men"))
				{
					if (list_6 != null && list_6.Count > 0)
					{
						foreach (string item15 in list_6)
						{
							try
							{
								if (!string.IsNullOrEmpty(item15) && !item15.StartsWith("RevitVoid:") && !item15.StartsWith("RevitBolt:"))
								{
									FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item15);
									if (filerObjectByHandle != null)
									{
										filerObjectByHandle.DelFromDb();
										filerObjectByHandle.Dispose();
									}
								}
							}
							catch (Exception ex2)
							{
								LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item15 + ": " + ex2.Message);
							}
						}
						LogHelper.Log("SteelMomentEndPlateService: Da hoan tat xoa cac doi tuong Advance Steel cu.");
					}
					if (bool_4 || filerObject2 == null)
					{
						flag = true;
					}
					else
					{
						AtomicElement atomicElement = filerObject2 as AtomicElement;
						if (!(atomicElement != null))
						{
							flag = true;
						}
						else
						{
							try
							{
								BeamShortening beamShortening = new BeamShortening();
								atomicElement.AddFeature(beamShortening);
								beamShortening.Set(point3d3, -vector3d4);
								LogHelper.Log($"SteelMomentEndPlateService: Da Saw cut - Flange dau dam lui {double_0}mm theo mat phang canh cot");
								if (!string.IsNullOrEmpty(beamShortening.Handle))
								{
									list_7.Add(beamShortening.Handle);
								}
							}
							catch (Exception ex3)
							{
								LogHelper.WjZndVAcK3k("Loi khi tao Saw cut - Flange dau dam: " + ex3.Message);
								flag = true;
							}
						}
					}
					Plate plate = new Plate(plane, point3d4, double_1, double_2);
					plate.Thickness = double_0;
					plate.Portioning = 1.0;
					plate.WriteToDb();
					LogHelper.Log("SteelMomentEndPlateService: Da dung xong End Plate");
					if (!string.IsNullOrEmpty(plate.Handle))
					{
						list_7.Add(plate.Handle);
					}
					FilerObject filerObject3 = filerObject;
					if (bool_4 || !(filerObject3 != null))
					{
						List<double> list7 = new List<double>();
						list7.AddRange(list2);
						list7.AddRange(list3);
						list7.AddRange(list4);
						list7.AddRange(list5);
						foreach (double item16 in list7.Distinct().ToList())
						{
							Point3d point3d5 = new Point3d(point3d3.x - vector3d2.x * (double_6 / 2.0) + vector3d3.x * item16, point3d3.y - vector3d2.y * (double_6 / 2.0) + vector3d3.y * item16, point3d3.z - vector3d2.z * (double_6 / 2.0) + vector3d3.z * item16);
							Point3d point3d6 = new Point3d(point3d3.x + vector3d2.x * (double_6 / 2.0) + vector3d3.x * item16, point3d3.y + vector3d2.y * (double_6 / 2.0) + vector3d3.y * item16, point3d3.z + vector3d2.z * (double_6 / 2.0) + vector3d3.z * item16);
							list6.Add(new XYZ(point3d5.x / 304.8, point3d5.y / 304.8, point3d5.z / 304.8));
							list6.Add(new XYZ(point3d6.x / 304.8, point3d6.y / 304.8, point3d6.z / 304.8));
						}
					}
					else
					{
						GRAslutKI5a(plate, filerObject3, list2, bool_0: true, double_6, vector3d2, vector3d3, point3d3, text, string_3, double_5, string_4, bool_3, list_7);
						GRAslutKI5a(plate, filerObject3, list3, bool_0: false, double_6, vector3d2, vector3d3, point3d3, text, string_3, double_5, string_4, bool_3, list_7);
						GRAslutKI5a(plate, filerObject3, list4, bool_0: true, double_6, vector3d2, vector3d3, point3d3, text, string_3, double_5, string_4, bool_3, list_7);
						GRAslutKI5a(plate, filerObject3, list5, bool_0: false, double_6, vector3d2, vector3d3, point3d3, text, string_3, double_5, string_4, bool_3, list_7);
						LogHelper.Log("SteelMomentEndPlateService: Da tao xong va ket noi toan bo bu long Advance Steel");
					}
					LogHelper.Log("SteelMomentEndPlateService: Da tao xong va ket noi toan bo bu long");
					WeldPoint weldPoint = new WeldPoint(new Point3d(point3d3.x + vector3d7.x * (item / 2.0), point3d3.y + vector3d7.y * (item / 2.0), point3d3.z + vector3d7.z * (item / 2.0)), vector3d6, vector3d7);
					weldPoint.Thickness = double_7;
					weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
					FilerObject[] elems = ((filerObject2 != null) ? new FilerObject[2] { plate, filerObject2 } : new FilerObject[1] { plate });
					weldPoint.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
					weldPoint.WriteToDb();
					if (!string.IsNullOrEmpty(weldPoint.Handle))
					{
						list_7.Add(weldPoint.Handle);
					}
					WeldPoint weldPoint2 = new WeldPoint(new Point3d(point3d3.x - vector3d7.x * (item / 2.0), point3d3.y - vector3d7.y * (item / 2.0), point3d3.z - vector3d7.z * (item / 2.0)), vector3d6, vector3d7);
					weldPoint2.Thickness = double_7;
					weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
					FilerObject[] elems2 = ((filerObject2 != null) ? new FilerObject[2] { plate, filerObject2 } : new FilerObject[1] { plate });
					weldPoint2.Connect(elems2, AtomicElement.eAssemblyLocation.kInShop);
					weldPoint2.WriteToDb();
					if (!string.IsNullOrEmpty(weldPoint2.Handle))
					{
						list_7.Add(weldPoint2.Handle);
					}
					WeldPoint weldPoint3 = new WeldPoint(point3d3, vector3d6, vector3d7);
					weldPoint3.Thickness = double_8;
					weldPoint3.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
					FilerObject[] elems3 = ((filerObject2 != null) ? new FilerObject[2] { plate, filerObject2 } : new FilerObject[1] { plate });
					weldPoint3.Connect(elems3, AtomicElement.eAssemblyLocation.kInShop);
					weldPoint3.WriteToDb();
					if (!string.IsNullOrEmpty(weldPoint3.Handle))
					{
						list_7.Add(weldPoint3.Handle);
					}
					if (bool_0 && double_9 > 0.0 && double_10 > 0.0 && double_11 > 0.0)
					{
						try
						{
							foreach (double item17 in list_4)
							{
								Point3d point3d7 = new Point3d(point3d3.x + vector3d7.x * (item / 2.0) + vector3d6.x * item17, point3d3.y + vector3d7.y * (item / 2.0) + vector3d6.y * item17, point3d3.z + vector3d7.z * (item / 2.0) + vector3d6.z * item17);
								Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d7, vector3d5, vector3d7), new List<Point3d>
								{
									point3d7,
									BMIsl5pZXxW(point3d7, vector3d5, vector3d7, double_10, 0.0),
									BMIsl5pZXxW(point3d7, vector3d5, vector3d7, 0.0, double_11)
								}.ToArray());
								plate2.Thickness = double_9;
								plate2.Portioning = 0.5;
								plate2.WriteToDb();
								if (!string.IsNullOrEmpty(plate2.Handle))
								{
									list_7.Add(plate2.Handle);
								}
								WeldPoint weldPoint4 = new WeldPoint(point3d7, vector3d5, vector3d7);
								weldPoint4.Thickness = double_8;
								if (!(filerObject2 != null))
								{
									weldPoint4.Connect(new FilerObject[1] { plate2 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								else
								{
									weldPoint4.Connect(new FilerObject[2] { filerObject2, plate2 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								weldPoint4.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint4.Handle))
								{
									list_7.Add(weldPoint4.Handle);
								}
								WeldPoint weldPoint5 = new WeldPoint(point3d7, vector3d5, vector3d7);
								weldPoint5.Thickness = double_8;
								weldPoint5.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint5.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint5.Handle))
								{
									list_7.Add(weldPoint5.Handle);
								}
								Point3d point3d8 = new Point3d(point3d3.x - vector3d7.x * (item / 2.0) + vector3d6.x * item17, point3d3.y - vector3d7.y * (item / 2.0) + vector3d6.y * item17, point3d3.z - vector3d7.z * (item / 2.0) + vector3d6.z * item17);
								Vector3d vector3d8 = new Vector3d(0.0 - vector3d7.x, 0.0 - vector3d7.y, 0.0 - vector3d7.z);
								Plate plate3 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d8, vector3d5, vector3d8), new List<Point3d>
								{
									point3d8,
									BMIsl5pZXxW(point3d8, vector3d5, vector3d8, double_10, 0.0),
									BMIsl5pZXxW(point3d8, vector3d5, vector3d8, 0.0, double_11)
								}.ToArray());
								plate3.Thickness = double_9;
								plate3.Portioning = 0.5;
								plate3.WriteToDb();
								if (!string.IsNullOrEmpty(plate3.Handle))
								{
									list_7.Add(plate3.Handle);
								}
								WeldPoint weldPoint6 = new WeldPoint(point3d8, vector3d5, vector3d8);
								weldPoint6.Thickness = double_8;
								if (!(filerObject2 != null))
								{
									weldPoint6.Connect(new FilerObject[1] { plate3 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								else
								{
									weldPoint6.Connect(new FilerObject[2] { filerObject2, plate3 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								weldPoint6.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint6.Handle))
								{
									list_7.Add(weldPoint6.Handle);
								}
								WeldPoint weldPoint7 = new WeldPoint(point3d8, vector3d5, vector3d8);
								weldPoint7.Thickness = double_8;
								weldPoint7.Connect(new FilerObject[2] { plate, plate3 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint7.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint7.Handle))
								{
									list_7.Add(weldPoint7.Handle);
								}
							}
							LogHelper.Log("SteelMomentEndPlateService: Da tao xong suon gia cuong dau dam (End Plate Stiffeners)");
						}
						catch (Exception ex4)
						{
							LogHelper.dJPnYzDI6v1("Loi khi tao suon gia cuong dau dam: ", ex4);
						}
					}
					if (bool_2 && double_14 > 0.0)
					{
						try
						{
							double num16 = ((double_18 <= 0.0) ? 150.0 : double_18);
							double num17 = ((double_19 <= 0.0) ? ((item2 - item4) / 2.0 - 5.0) : double_19);
							double num18 = Math.Max(0.0, Math.Min(double_15, Math.Min(num16, num17) - 5.0));
							double num19 = Math.Max(0.0, Math.Min(double_16, num16));
							double num20 = Math.Max(0.0, Math.Min(double_17, num17));
							if (!(num19 >= 1.0) || num20 < 1.0)
							{
								num19 = 0.0;
								num20 = 0.0;
							}
							if (num17 > 5.0 && num16 > 5.0)
							{
								List<Tuple<double, double>> list8 = new List<Tuple<double, double>>();
								if (num18 <= 0.0)
								{
									list8.Add(Tuple.Create(0.0, 0.0));
								}
								else
								{
									list8.Add(Tuple.Create(0.0, num18));
									list8.Add(Tuple.Create(num18, 0.0));
								}
								list8.Add(Tuple.Create(num16, 0.0));
								if (num19 <= 0.0 || !(num20 > 0.0))
								{
									list8.Add(Tuple.Create(num16, num17));
								}
								else
								{
									if (!(num17 - num20 <= 0.1))
									{
										list8.Add(Tuple.Create(num16, num17 - num20));
									}
									if (num16 - num19 > 0.1)
									{
										list8.Add(Tuple.Create(num16 - num19, num17));
									}
								}
								list8.Add(Tuple.Create(0.0, num17));
								List<Tuple<double, double>> list9 = new List<Tuple<double, double>>();
								foreach (Tuple<double, double> item18 in list8)
								{
									if (list9.Count == 0 || Math.Abs(item18.Item1 - list9[list9.Count - 1].Item1) > 0.1 || Math.Abs(item18.Item2 - list9[list9.Count - 1].Item2) > 0.1)
									{
										list9.Add(item18);
									}
								}
								if (list9.Count > 2)
								{
									Tuple<double, double> tuple5 = list9[0];
									Tuple<double, double> tuple6 = list9[list9.Count - 1];
									if (Math.Abs(tuple5.Item1 - tuple6.Item1) <= 0.1 && Math.Abs(tuple5.Item2 - tuple6.Item2) <= 0.1)
									{
										list9.RemoveAt(list9.Count - 1);
									}
								}
								foreach (double item19 in list_5)
								{
									Point3d point3d9 = new Point3d(point3d3.x + vector3d6.x * (item4 / 2.0) + vector3d7.x * item19, point3d3.y + vector3d6.y * (item4 / 2.0) + vector3d7.x * item19, point3d3.z + vector3d6.z * (item4 / 2.0) + vector3d7.z * item19);
									Autodesk.AdvanceSteel.Geometry.Plane plane2 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d9, vector3d5, vector3d6);
									List<Point3d> list10 = new List<Point3d>();
									foreach (Tuple<double, double> item20 in list9)
									{
										list10.Add(BMIsl5pZXxW(point3d9, vector3d5, vector3d6, item20.Item1, item20.Item2));
									}
									Plate plate4 = new Plate(plane2, list10.ToArray());
									plate4.Thickness = double_14;
									plate4.Portioning = 0.5;
									plate4.WriteToDb();
									if (!string.IsNullOrEmpty(plate4.Handle))
									{
										list_7.Add(plate4.Handle);
									}
									WeldPoint weldPoint8 = new WeldPoint(point3d9, vector3d5, vector3d6);
									weldPoint8.Thickness = double_8;
									if (!(filerObject2 != null))
									{
										weldPoint8.Connect(new FilerObject[1] { plate4 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									else
									{
										weldPoint8.Connect(new FilerObject[2] { filerObject2, plate4 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									weldPoint8.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint8.Handle))
									{
										list_7.Add(weldPoint8.Handle);
									}
									WeldPoint weldPoint9 = new WeldPoint(point3d9, vector3d5, vector3d6);
									weldPoint9.Thickness = double_8;
									weldPoint9.Connect(new FilerObject[2] { plate, plate4 }, AtomicElement.eAssemblyLocation.kInShop);
									weldPoint9.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint9.Handle))
									{
										list_7.Add(weldPoint9.Handle);
									}
									Point3d point3d10 = new Point3d(point3d3.x - vector3d6.x * (item4 / 2.0) + vector3d7.x * item19, point3d3.y - vector3d6.y * (item4 / 2.0) + vector3d7.x * item19, point3d3.z - vector3d6.z * (item4 / 2.0) + vector3d7.z * item19);
									Autodesk.AdvanceSteel.Geometry.Plane plane3 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d10, vector3d5, -vector3d6);
									List<Point3d> list11 = new List<Point3d>();
									foreach (Tuple<double, double> item21 in list9)
									{
										list11.Add(BMIsl5pZXxW(point3d10, vector3d5, -vector3d6, item21.Item1, item21.Item2));
									}
									Plate plate5 = new Plate(plane3, list11.ToArray());
									plate5.Thickness = double_14;
									plate5.Portioning = 0.5;
									plate5.WriteToDb();
									if (!string.IsNullOrEmpty(plate5.Handle))
									{
										list_7.Add(plate5.Handle);
									}
									WeldPoint weldPoint10 = new WeldPoint(point3d10, vector3d5, -vector3d6);
									weldPoint10.Thickness = double_8;
									if (!(filerObject2 != null))
									{
										weldPoint10.Connect(new FilerObject[1] { plate5 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									else
									{
										weldPoint10.Connect(new FilerObject[2] { filerObject2, plate5 }, AtomicElement.eAssemblyLocation.kInShop);
									}
									weldPoint10.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint10.Handle))
									{
										list_7.Add(weldPoint10.Handle);
									}
									WeldPoint weldPoint11 = new WeldPoint(point3d10, vector3d5, -vector3d6);
									weldPoint11.Thickness = double_8;
									weldPoint11.Connect(new FilerObject[2] { plate, plate5 }, AtomicElement.eAssemblyLocation.kInShop);
									weldPoint11.WriteToDb();
									if (!string.IsNullOrEmpty(weldPoint11.Handle))
									{
										list_7.Add(weldPoint11.Handle);
									}
								}
								LogHelper.Log("SteelMomentEndPlateService: Da tao xong suon gia cuong bung dam (Beam Web Stiffeners) nam ngang");
							}
						}
						catch (Exception ex5)
						{
							LogHelper.dJPnYzDI6v1("Loi khi tao suon gia cuong bung dam: ", ex5);
						}
					}
					if (bool_1 && double_12 > 0.0)
					{
						try
						{
							double num21 = item / 2.0 - double_12 / 2.0;
							double num22 = (0.0 - item) / 2.0 + double_12 / 2.0;
							double[] array2 = new double[2] { num21, num22 };
							Point3d point3d11 = new Point3d(xYZ2.X * 304.8, xYZ2.Y * 304.8, point3d2.z);
							double num23 = num5 - 2.0 * num7;
							double num24 = ((double_13 >= 1.0) ? double_13 : 0.0);
							double[] array3 = array2;
							foreach (double num25 in array3)
							{
								Point3d point3d12 = new Point3d(point3d11.x + vector3d7.x * num25, point3d11.y + vector3d7.y * num25, point3d11.z + vector3d7.z * num25);
								Autodesk.AdvanceSteel.Geometry.Plane plane4 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d12, vector3d, vector3d2);
								List<Point3d> list12 = new List<Point3d>();
								double num26 = num8 / 2.0;
								double double_20 = num6 / 2.0;
								double num27 = num23 / 2.0;
								if (num24 <= 0.0)
								{
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, num26));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, double_20));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, double_20));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, num26));
								}
								else
								{
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27 + num24, num26));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, num26 + num24));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, double_20));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, double_20));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, num26 + num24));
									list12.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27 - num24, num26));
								}
								Plate plate6 = new Plate(plane4, list12.ToArray());
								plate6.Thickness = double_12;
								plate6.Portioning = 0.5;
								plate6.WriteToDb();
								if (!string.IsNullOrEmpty(plate6.Handle))
								{
									list_7.Add(plate6.Handle);
								}
								WeldPoint weldPoint12 = new WeldPoint(point3d12, vector3d, vector3d2);
								weldPoint12.Thickness = double_8;
								if (!(filerObject3 != null))
								{
									weldPoint12.Connect(new FilerObject[1] { plate6 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								else
								{
									weldPoint12.Connect(new FilerObject[2] { filerObject3, plate6 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								weldPoint12.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint12.Handle))
								{
									list_7.Add(weldPoint12.Handle);
								}
								List<Point3d> list13 = new List<Point3d>();
								double num28 = (0.0 - num8) / 2.0;
								double double_21 = (0.0 - num6) / 2.0;
								if (num24 <= 0.0)
								{
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, num28));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, double_21));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, double_21));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, num28));
								}
								else
								{
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27 + num24, num28));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, num28 - num24));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, 0.0 - num27, double_21));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, double_21));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27, num28 - num24));
									list13.Add(BMIsl5pZXxW(point3d12, vector3d, vector3d2, num27 - num24, num28));
								}
								Plate plate7 = new Plate(plane4, list13.ToArray());
								plate7.Thickness = double_12;
								plate7.Portioning = 0.5;
								plate7.WriteToDb();
								if (!string.IsNullOrEmpty(plate7.Handle))
								{
									list_7.Add(plate7.Handle);
								}
								WeldPoint weldPoint13 = new WeldPoint(point3d12, vector3d, vector3d2);
								weldPoint13.Thickness = double_8;
								if (!(filerObject3 != null))
								{
									weldPoint13.Connect(new FilerObject[1] { plate7 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								else
								{
									weldPoint13.Connect(new FilerObject[2] { filerObject3, plate7 }, AtomicElement.eAssemblyLocation.kInShop);
								}
								weldPoint13.WriteToDb();
								if (!string.IsNullOrEmpty(weldPoint13.Handle))
								{
									list_7.Add(weldPoint13.Handle);
								}
							}
							LogHelper.Log("SteelMomentEndPlateService: Da tao xong cac tam stiffeners bung cot (Continuity Plates) dong phang chuan xac");
						}
						catch (Exception ex6)
						{
							LogHelper.dJPnYzDI6v1("Loi khi tao stiffeners bung cot: ", ex6);
						}
					}
					fabricationTransaction.Commit();
					LogHelper.Log("SteelMomentEndPlateService: Hoan tat dung hinh lien ket mat bich chiu mo-men tren Advance Steel.");
				}
				if (bool_4 || filerObject == null || filerObject2 == null)
				{
					try
					{
						using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "HT Moment End Plate Place Revit Bolts");
						FailureHandlingOptions failureHandlingOptions = transaction2.GetFailureHandlingOptions();
						failureHandlingOptions.SetClearAfterRollback(bFlag: true);
						failureHandlingOptions.SetFailuresPreprocessor(new VoidCutterFamilyService.rdBU6yhmaCNiRuWlmQpe());
						transaction2.SetFailureHandlingOptions(failureHandlingOptions);
						transaction2.Start();
						FamilySymbol familySymbol = RevitBoltFamilyService.p0mTLMj98Mm(document_0, double_5);
						if (familySymbol != null)
						{
							XYZ xYZ15 = new XYZ(0.0 - vector3d4.x, 0.0 - vector3d4.y, 0.0 - vector3d4.z);
							double num29 = double_0 + num7;
							XYZ xYZ16 = new XYZ(point3d3.x / 304.8, point3d3.y / 304.8, point3d3.z / 304.8);
							(PlanarFace?, Reference?) tuple7 = UDZslEsPgPF(document_0, xYZ16, xYZ15);
							PlanarFace item7 = tuple7.Item1;
							Reference item8 = tuple7.Item2;
							ReferencePlane referencePlane = null;
							if (item8 == null)
							{
								try
								{
									View activeView = document_0.ActiveView;
									XYZ bubbleEnd = xYZ16 - xYZ10 * 5.0;
									XYZ freeEnd = xYZ16 + xYZ10 * 5.0;
									referencePlane = document_0.Create.NewReferencePlane(bubbleEnd, freeEnd, xYZ15, activeView);
								}
								catch
								{
								}
							}
							if (item8 == null)
							{
								referencePlane?.GetReference();
							}
							foreach (XYZ item22 in list6)
							{
								ElementId elementId = RevitBoltFamilyService.KP6TL9kvRAf(document_0, familySymbol, item22, xYZ15, num29, bool_3, item8, item7, referencePlane, xYZ9);
								if (elementId != null && elementId != ElementId.InvalidElementId)
								{
									list_7.Add($"RevitBolt:{elementId.bqynAg4Pog4()}");
								}
							}
							LogHelper.Log($"SteelMomentEndPlateService: Da dat {list6.Count} Bu-long tren Mat Ngoai Ban Ma (End Plate) voi KC_noi = {num29}mm.");
						}
						transaction2.Commit();
					}
					catch (Exception ex7)
					{
						LogHelper.WjZndVAcK3k("Loi khi dat Family Bu-long Revit: " + ex7.Message);
					}
				}
				if (flag)
				{
					try
					{
						using Autodesk.Revit.DB.Transaction transaction3 = new Autodesk.Revit.DB.Transaction(document_0, "HT Moment End Plate Beam Cut Geometry");
						FailureHandlingOptions failureHandlingOptions2 = transaction3.GetFailureHandlingOptions();
						failureHandlingOptions2.SetClearAfterRollback(bFlag: true);
						failureHandlingOptions2.SetFailuresPreprocessor(new VoidCutterFamilyService.rdBU6yhmaCNiRuWlmQpe());
						transaction3.SetFailureHandlingOptions(failureHandlingOptions2);
						transaction3.Start();
						double double_22 = num2 + 50.0;
						double double_23 = num + 80.0;
						double double_24 = Math.Max(double_0 + 50.0, 100.0);
						if (VoidCutterFamilyService.SCQTLUHE72M(document_0, familyInstance2, zero, basisZ, basisX, double_22, double_23, double_24, out var elementId_) && elementId_ != null && elementId_ != ElementId.InvalidElementId)
						{
							list_7.Add($"RevitVoid:{elementId_.bqynAg4Pog4()}");
							LogHelper.Log($"SteelMomentEndPlateService: Da tao Revit Void Cutter thanh cong cho dam ID {familyInstance2.Id.bqynAg4Pog4()}, Void ID {elementId_.bqynAg4Pog4()}");
						}
						transaction3.Commit();
					}
					catch (Exception ex8)
					{
						LogHelper.WjZndVAcK3k("Loi khi thuc hien Cut Geometry voi Revit Void Cutter: " + ex8.Message);
					}
				}
				return true;
			}
			LastErrorMessage = "Dam duoc chon khong co LocationCurve hop le.";
			return false;
		}
		catch (Exception ex9)
		{
			LogHelper.dJPnYzDI6v1("Loi nghiem trong khi tao lien ket mat bich mo-men: ", ex9);
			LastErrorMessage = ex9.Message;
			return false;
		}
	}

	private static FilerObject? p8GslSx4wWy(Autodesk.Revit.DB.Document document_0, Reference reference_0)
	{
		try
		{
			Autodesk.AdvanceSteel.DocumentManagement.Document currentDocument = DocumentManager.GetCurrentDocument();
			if (currentDocument != null)
			{
				OpenDatabase currentDatabase = currentDocument.CurrentDatabase;
				if (currentDatabase != null && SteelElementProperties.GetSteelElementProperties(document_0.GetElement(reference_0)) != null)
				{
					Guid fabricationUniqueID = SteelElementProperties.GetFabricationUniqueID(document_0, reference_0);
					return FilerObject.GetFilerObjectByHandle(currentDatabase.getUidDictionary().GetHandle(fabricationUniqueID));
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi lay FilerObject: " + ex.Message);
		}
		return null;
	}

	private static XYZ fyDslWLKcfX(Element element_0)
	{
		if (!(element_0.Location is LocationPoint locationPoint))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return XYZ.Zero;
			}
			return (boundingBoxXYZ.Max + boundingBoxXYZ.Min) / 2.0;
		}
		return locationPoint.Point;
	}

	private static double? lF0sl8tM9RH(Element element_0, string[] string_1)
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

	private static Point3d BMIsl5pZXxW(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	private static void GRAslutKI5a(object object_1, FilerObject? colFiler, List<double> list_0, bool bool_0, double double_0, Vector3d vector3d_0, Vector3d vector3d_1, Point3d point3d_0, string string_1, string string_2, double double_1, string string_3, bool bool_1, List<string> list_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<double> list = list_0.Distinct().ToList();
		if (list.Count == 0)
		{
			return;
		}
		list.Sort();
		foreach (double item in list)
		{
			Point3d ptRef = new Point3d(point3d_0.x - vector3d_0.x * (double_0 / 2.0) + vector3d_1.x * item, point3d_0.y - vector3d_0.y * (double_0 / 2.0) + vector3d_1.y * item, point3d_0.z - vector3d_0.z * (double_0 / 2.0) + vector3d_1.z * item);
			Point3d ptRef2 = new Point3d(point3d_0.x + vector3d_0.x * (double_0 / 2.0) + vector3d_1.x * item, point3d_0.y + vector3d_0.y * (double_0 / 2.0) + vector3d_1.y * item, point3d_0.z + vector3d_0.z * (double_0 / 2.0) + vector3d_1.z * item);
			ScrewBoltPattern screwBoltPattern = ((!(string_1 == "US Hooked Anchors") && !(string_1 == "Anchors L - PN")) ? ((ScrewBoltPattern)new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d_0, vector3d_1)
			{
				Nx = 2,
				Ny = 1,
				Dx = double_0,
				Dy = 0.0
			}) : ((ScrewBoltPattern)new AnchorPattern(ptRef, ptRef2, vector3d_0, vector3d_1)
			{
				Nx = 2,
				Ny = 1,
				Dx = double_0,
				Dy = 0.0
			}));
			screwBoltPattern.Standard = string_1;
			screwBoltPattern.Grade = string_2;
			screwBoltPattern.ScrewDiameter = double_1;
			screwBoltPattern.BoltAssembly = string_3;
			screwBoltPattern.IsInverted = bool_1;
			screwBoltPattern.WriteToDb();
			if (list_1 != null && !string.IsNullOrEmpty(screwBoltPattern.Handle))
			{
				list_1.Add(screwBoltPattern.Handle);
			}
			FilerObject[] elems = ((colFiler != null) ? new FilerObject[2]
			{
				(FilerObject)object_1,
				colFiler
			} : new FilerObject[1] { (FilerObject)object_1 });
			screwBoltPattern.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
		}
	}

	public static (double, double, double, double, double, XYZ, XYZ, XYZ) Nc0sl1TDBhK(object object_1, XYZ xyz_0, XYZ xyz_1)
	{
		double num = 300.0;
		double num2 = 150.0;
		double num3 = 10.0;
		double num4 = 6.0;
		double item = 0.0;
		Transform transform = ((Instance)object_1).GetTransform();
		XYZ item2 = transform.BasisZ.Normalize();
		XYZ item3 = transform.BasisY.Normalize();
		XYZ item4 = xyz_0;
		bool flag = false;
		try
		{
			List<Solid> list = yOGslOBNSDk((Element)object_1);
			if (list != null && list.Count > 0)
			{
				QqHRX83xBvT0t7ohCoIK qqHRX83xBvT0t7ohCoIK = LSvslgLhVdW(list, xyz_0, xyz_1, transform, 30.0);
				if (qqHRX83xBvT0t7ohCoIK.IsSolidProbeSuccess)
				{
					num = qqHRX83xBvT0t7ohCoIK.TotalDepth;
					num2 = qqHRX83xBvT0t7ohCoIK.FlangeWidth;
					num3 = qqHRX83xBvT0t7ohCoIK.FlangeThickness;
					num4 = qqHRX83xBvT0t7ohCoIK.WebThickness;
					item2 = qqHRX83xBvT0t7ohCoIK.VectorH;
					item3 = qqHRX83xBvT0t7ohCoIK.VectorB;
					item4 = qqHRX83xBvT0t7ohCoIK.SectionCentroid;
					flag = true;
					LogHelper.Log($"SteelMomentEndPlateService: Pure Solid 3D Probe thanh cong cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = Ok2sla6588d(object_1, ((FamilyInstance)object_1).Symbol);
			double item5 = tuple.Item1;
			double item6 = tuple.Item2;
			double item7 = tuple.Item3;
			double item8 = tuple.Item4;
			double item9 = tuple.Item5;
			num = item5;
			num2 = item6;
			num3 = item7;
			num4 = item8;
			item = item9;
		}
		return (num, num2, num3, num4, item, item2, item3, item4);
	}

	public static (double, double, double, double, double, XYZ, XYZ, XYZ) qJYsl7mNOPc(object object_1, XYZ xyz_0, XYZ xyz_1)
	{
		double num = 300.0;
		double num2 = 300.0;
		double num3 = 15.0;
		double num4 = 10.0;
		double item = 0.0;
		Transform transform = ((Instance)object_1).GetTransform();
		XYZ xYZ = transform.BasisY.Normalize();
		XYZ xYZ2 = transform.BasisX.Normalize();
		XYZ xYZ3 = xyz_0;
		bool flag = false;
		try
		{
			List<Solid> list = yOGslOBNSDk((Element)object_1);
			if (list != null && list.Count > 0)
			{
				QqHRX83xBvT0t7ohCoIK qqHRX83xBvT0t7ohCoIK = LSvslgLhVdW(list, xyz_0, xyz_1, transform, 15.0);
				if (qqHRX83xBvT0t7ohCoIK.IsSolidProbeSuccess)
				{
					num = qqHRX83xBvT0t7ohCoIK.TotalDepth;
					num2 = qqHRX83xBvT0t7ohCoIK.FlangeWidth;
					num3 = qqHRX83xBvT0t7ohCoIK.FlangeThickness;
					num4 = qqHRX83xBvT0t7ohCoIK.WebThickness;
					xYZ = qqHRX83xBvT0t7ohCoIK.VectorH;
					xYZ2 = qqHRX83xBvT0t7ohCoIK.VectorB;
					xYZ3 = qqHRX83xBvT0t7ohCoIK.SectionCentroid;
					flag = true;
					LogHelper.Log($"SteelMomentEndPlateService: Pure Solid 3D Probe thanh cong cho column ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}, VectorH={xYZ}, VectorB={xYZ2}, Centroid={xYZ3}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho column ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = Ok2sla6588d(object_1, ((FamilyInstance)object_1).Symbol);
			double item2 = tuple.Item1;
			double item3 = tuple.Item2;
			double item4 = tuple.Item3;
			double item5 = tuple.Item4;
			double item6 = tuple.Item5;
			num = item2;
			num2 = item3;
			num3 = item4;
			num4 = item5;
			item = item6;
		}
		return (num, num2, num3, num4, item, xYZ, xYZ2, xYZ3);
	}

	public static List<Solid> yOGslOBNSDk(Element element_0)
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
				ikmslqoh4R5(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void ikmslqoh4R5(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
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
					ikmslqoh4R5(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						ikmslqoh4R5(symbolGeometry, transform_1, list_0);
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

	public static QqHRX83xBvT0t7ohCoIK LSvslgLhVdW(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		QqHRX83xBvT0t7ohCoIK qqHRX83xBvT0t7ohCoIK = new QqHRX83xBvT0t7ohCoIK();
		if (list_0 == null || list_0.Count == 0)
		{
			return qqHRX83xBvT0t7ohCoIK;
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
				qqHRX83xBvT0t7ohCoIK.IsSolidProbeSuccess = false;
				return qqHRX83xBvT0t7ohCoIK;
			}
			qqHRX83xBvT0t7ohCoIK.TotalDepth = num13;
			qqHRX83xBvT0t7ohCoIK.FlangeWidth = num14;
			double num15 = (num5 + num6) / 2.0 / 304.8;
			double num16 = (num7 + num8) / 2.0 / 304.8;
			qqHRX83xBvT0t7ohCoIK.SectionCentroid = xYZ + xYZ4 * num15 + xYZ5 * num16;
			bool flag = num11 >= num12;
			qqHRX83xBvT0t7ohCoIK.VectorH = ((!flag) ? xYZ5 : xYZ4);
			qqHRX83xBvT0t7ohCoIK.VectorB = ((!flag) ? xYZ4 : xYZ5);
			List<double> list5 = ((!flag) ? list4 : list3);
			List<double> list6 = ((!flag) ? list3 : list4);
			double num17 = ((!flag) ? num7 : num5);
			double num18 = ((!flag) ? num5 : num7);
			double num19 = ((!flag) ? num6 : num8);
			double num20 = (num18 + num19) / 2.0;
			List<double> list7 = new List<double>();
			double num21 = num17 + num13 * 0.3;
			double num22 = num17 + num13 * 0.7;
			for (int j = 0; j < list5.Count; j++)
			{
				if (!(list5[j] < num21) && list5[j] <= num22)
				{
					list7.Add(list6[j]);
				}
			}
			double num23 = 8.0;
			if (list7.Count < 2)
			{
				num23 = Math.Max(6.0, num14 * 0.05);
			}
			else
			{
				double num24 = list7.Max() - list7.Min();
				num23 = ((!(num24 < 2.0) && num24 <= num14 * 0.7) ? num24 : Math.Max(6.0, num14 * 0.05));
			}
			qqHRX83xBvT0t7ohCoIK.WebThickness = num23;
			double num25 = num23 / 2.0 + 5.0;
			List<double> list8 = new List<double>();
			List<double> list9 = new List<double>();
			for (int k = 0; k < list5.Count; k++)
			{
				if (Math.Abs(list6[k] - num20) < num25)
				{
					continue;
				}
				if (list5[k] <= num22)
				{
					if (list5[k] < num21)
					{
						list9.Add(list5[k]);
					}
				}
				else
				{
					list8.Add(list5[k]);
				}
			}
			double num26 = 10.0;
			double num27 = 10.0;
			if (list8.Count >= 2)
			{
				double num28 = list8.Max() - list8.Min();
				if (num28 >= 3.0 && num28 <= num13 * 0.4)
				{
					num26 = num28;
				}
			}
			if (list9.Count >= 2)
			{
				double num29 = list9.Max() - list9.Min();
				if (num29 >= 3.0 && num29 <= num13 * 0.4)
				{
					num27 = num29;
				}
			}
			qqHRX83xBvT0t7ohCoIK.FlangeThickness = (num26 + num27) / 2.0;
			qqHRX83xBvT0t7ohCoIK.IsSolidProbeSuccess = true;
			return qqHRX83xBvT0t7ohCoIK;
		}
		qqHRX83xBvT0t7ohCoIK.IsSolidProbeSuccess = false;
		return qqHRX83xBvT0t7ohCoIK;
	}

	private static (double, double, double, double, double) Ok2sla6588d(object object_1, Element element_0)
	{
		double item = 300.0;
		double item2 = 150.0;
		double item3 = 10.0;
		double item4 = 6.0;
		double item5 = 0.0;
		if (element_0 != null)
		{
			string[] string_ = new string[10] { "h", "Height", "BeamHeight", "Beam_H", "BeamH", "ColHeight", "Col_H", "ColH", "Depth", "d" };
			string[] string_2 = new string[11]
			{
				"b", "Width", "BeamWidth", "Beam_B", "BeamB", "ColWidth", "Col_B", "ColB", "Flange Width", "bf",
				"b_f"
			};
			string[] string_3 = new string[9] { "tf", "Flange Thickness", "FlangeThickness", "BeamTf", "Beam_Tf", "ColTf", "Col_Tf", "tf_f", "tf_w" };
			string[] string_4 = new string[7] { "tw", "Web Thickness", "WebThickness", "BeamTw", "Beam_Tw", "ColTw", "Col_Tw" };
			double? num = lF0sl8tM9RH(element_0, string_);
			double? num2 = lF0sl8tM9RH(element_0, string_2);
			double? num3 = lF0sl8tM9RH(element_0, string_3);
			double? num4 = lF0sl8tM9RH(element_0, string_4);
			if (num.HasValue)
			{
				item = num.Value;
			}
			if (num2.HasValue)
			{
				item2 = num2.Value;
			}
			if (num3.HasValue)
			{
				item3 = num3.Value;
			}
			if (num4.HasValue)
			{
				item4 = num4.Value;
			}
		}
		return (item, item2, item3, item4, item5);
	}

	public static (PlanarFace?, Reference?, XYZ, XYZ) DXQslKvU6op(Element element_0, XYZ xyz_0, XYZ xyz_1)
	{
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return (null, null, XYZ.Zero, XYZ.Zero);
			}
			PlanarFace fUe3xSl1bVI = null;
			Reference Ptm3xWlK81l = null;
			double dAp3xIjsD5h = 0.5;
			double Uax3xykUJUf = double.MaxValue;
			foreach (GeometryObject item2 in geometryElement)
			{
				if (!(item2 is Solid { Volume: >1E-06, Faces: not null } solid))
				{
					if (!(item2 is GeometryInstance geometryInstance))
					{
						continue;
					}
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						foreach (GeometryObject item3 in instanceGeometry)
						{
							if (!(item3 is Solid { Volume: >1E-06, Faces: not null } solid2))
							{
								continue;
							}
							foreach (Face face in solid2.Faces)
							{
								dEDsl4J8bU0(face, geometryInstance);
							}
						}
					}
					if (!(fUe3xSl1bVI == null))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item4 in symbolGeometry)
					{
						if (!(item4 is Solid { Volume: >1E-06, Faces: not null } solid3))
						{
							continue;
						}
						foreach (Face face2 in solid3.Faces)
						{
							dEDsl4J8bU0(face2, geometryInstance);
						}
					}
					continue;
				}
				foreach (Face face3 in solid.Faces)
				{
					dEDsl4J8bU0(face3, null);
				}
			}
			if (fUe3xSl1bVI != null)
			{
				XYZ xYZ = fUe3xSl1bVI.FaceNormal.Normalize();
				double num = xyz_1.DotProduct(xYZ);
				XYZ item = xyz_0;
				if (Math.Abs(num) > 0.0001)
				{
					double num2 = (fUe3xSl1bVI.Origin - xyz_0).DotProduct(xYZ) / num;
					item = xyz_0 + num2 * xyz_1;
				}
				return (fUe3xSl1bVI, Ptm3xWlK81l, xYZ, item);
			}
			void dEDsl4J8bU0(object object_1, GeometryInstance? gInst)
			{
				if (object_1 is PlanarFace planarFace)
				{
					XYZ xYZ2 = planarFace.FaceNormal.Normalize();
					if (xYZ2.DotProduct(xyz_1) > dAp3xIjsD5h)
					{
						XYZ origin = planarFace.Origin;
						double num3 = Math.Abs((xyz_0 - origin).DotProduct(xYZ2));
						if (num3 < Uax3xykUJUf)
						{
							Uax3xykUJUf = num3;
							fUe3xSl1bVI = planarFace;
							Ptm3xWlK81l = planarFace.Reference;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Khong the tim Column Flange Face tu Solid: " + ex.Message);
		}
		return (null, null, XYZ.Zero, XYZ.Zero);
	}

	public static (PlanarFace?, Reference?) UDZslEsPgPF(Autodesk.Revit.DB.Document document_0, XYZ xyz_0, XYZ xyz_1)
	{
		try
		{
			XYZ minimumPoint = xyz_0 - new XYZ(2.0, 2.0, 2.0);
			XYZ maximumPoint = xyz_0 + new XYZ(2.0, 2.0, 2.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType();
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			PlanarFace RaF3x1uFVfR = null;
			Reference dox3x7WeaNp = null;
			double xmn3xuBPKob = double.MaxValue;
			foreach (Element item in filteredElementCollector)
			{
				GeometryElement geometryElement = item.get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid object_))
					{
						if (!(item2 is GeometryInstance geometryInstance))
						{
							continue;
						}
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (!(instanceGeometry != null))
						{
							continue;
						}
						foreach (GeometryObject item3 in instanceGeometry)
						{
							if (item3 is Solid object_2)
							{
								Ap8sloLtnsw(object_2);
							}
						}
					}
					else
					{
						Ap8sloLtnsw(object_);
					}
				}
			}
			return (RaF3x1uFVfR, dox3x7WeaNp);
			void Ap8sloLtnsw(object obj)
			{
				if ((GeometryObject)obj == null || ((Solid)obj).Faces == null || ((Solid)obj).Faces.IsEmpty || ((Solid)obj).Volume < 1E-06)
				{
					return;
				}
				foreach (Face face in ((Solid)obj).Faces)
				{
					if (face is PlanarFace planarFace)
					{
						XYZ xYZ = planarFace.FaceNormal.Normalize();
						if (xYZ.DotProduct(xyz_1) > 0.8)
						{
							double num = Math.Abs((planarFace.Origin - xyz_0).DotProduct(xYZ));
							if (num < xmn3xuBPKob && num < 125.0 / 762.0)
							{
								xmn3xuBPKob = num;
								RaF3x1uFVfR = planarFace;
								dox3x7WeaNp = planarFace.Reference;
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Khong the tim Plate Outer Face: " + ex.Message);
			return (null, null);
		}
	}

	static SteelMomentEndPlateService()
	{
		OEAslklMlLC = "";
	}

	internal static bool rVcTx3wLXMB0iIYMSNhS()
	{
		return EIasB0wLrEDcbebT3MYc == null;
	}
}
