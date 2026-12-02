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

public class SteelShearBeamBeamService
{
	public class ETV1RQ3xd9b6ffyw0OyV
	{
		[CompilerGenerated]
		private bool EWl3xp3QDAN;

		[CompilerGenerated]
		private double Le03xtj6ZMw = 300.0;

		[CompilerGenerated]
		private double WXS3xzALLcX = 200.0;

		[CompilerGenerated]
		private double yGE3mVvqS12 = 8.0;

		[CompilerGenerated]
		private double T153mn2E5Ik = 12.0;

		[CompilerGenerated]
		private XYZ rTm3msEqwg7 = XYZ.BasisZ;

		[CompilerGenerated]
		private XYZ t6U3mHqlqrK = XYZ.BasisY;

		[CompilerGenerated]
		private XYZ KfP3mUSQ0T1 = XYZ.Zero;

		internal static object aT99MWrqeHETYyoMR8xg;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return EWl3xp3QDAN;
			}
			[CompilerGenerated]
			set
			{
				EWl3xp3QDAN = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return Le03xtj6ZMw;
			}
			[CompilerGenerated]
			set
			{
				Le03xtj6ZMw = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return WXS3xzALLcX;
			}
			[CompilerGenerated]
			set
			{
				WXS3xzALLcX = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return yGE3mVvqS12;
			}
			[CompilerGenerated]
			set
			{
				yGE3mVvqS12 = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return T153mn2E5Ik;
			}
			[CompilerGenerated]
			set
			{
				T153mn2E5Ik = value;
			}
		}

		public XYZ VectorH
		{
			[CompilerGenerated]
			get
			{
				return rTm3msEqwg7;
			}
			[CompilerGenerated]
			set
			{
				rTm3msEqwg7 = value;
			}
		}

		public XYZ VectorB
		{
			[CompilerGenerated]
			get
			{
				return t6U3mHqlqrK;
			}
			[CompilerGenerated]
			set
			{
				t6U3mHqlqrK = value;
			}
		}

		public XYZ SectionCentroid
		{
			[CompilerGenerated]
			get
			{
				return KfP3mUSQ0T1;
			}
			[CompilerGenerated]
			set
			{
				KfP3mUSQ0T1 = value;
			}
		}

		internal static bool JDmh2Lrql4RRXHEOdXEs()
		{
			return aT99MWrqeHETYyoMR8xg == null;
		}
	}

	[CompilerGenerated]
	private static string oCKsMoNYh4X;

	internal static object Wj4FlfwL8DVjAJa7kMv4;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return oCKsMoNYh4X;
		}
		[CompilerGenerated]
		set
		{
			oCKsMoNYh4X = value;
		}
	}

	public static bool UPDsMyPE3W8(Autodesk.Revit.DB.Document document_0, object object_1, object object_2, SteelShearBeamBeamConfig steelShearBeamBeamConfig_0, List<string> list_0, out List<string> list_1, bool bool_0 = true)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		try
		{
			LogHelper.Log("SteelShearBeamBeamService: Bat dau tao lien ket chiu cat Dam Dam");
			if (list_0 != null && list_0.Count > 0)
			{
				List<ElementId> list = new List<ElementId>();
				foreach (string item11 in list_0)
				{
					if (string.IsNullOrEmpty(item11))
					{
						continue;
					}
					long result2;
					if (!item11.StartsWith("RevitVoid:"))
					{
						if (item11.StartsWith("RevitBolt:") && long.TryParse(item11.Substring("RevitBolt:".Length), out var result))
						{
							list.Add(ElementIdCompat.KSInAEUoaV8((int)result));
						}
					}
					else if (long.TryParse(item11.Substring("RevitVoid:".Length), out result2))
					{
						list.Add(ElementIdCompat.KSInAEUoaV8((int)result2));
					}
				}
				if (list.Count > 0)
				{
					try
					{
						using (Autodesk.Revit.DB.Transaction transaction = new Autodesk.Revit.DB.Transaction(document_0, "HT Delete Old Shear Beam-Beam Voids and Bolts"))
						{
							transaction.Start();
							foreach (ElementId item12 in list)
							{
								if (document_0.GetElement(item12) != null)
								{
									document_0.Delete(item12);
								}
							}
							transaction.Commit();
						}
						LogHelper.Log($"SteelShearBeamBeamService: Da xoa {list.Count} Revit Void & Bolt cu.");
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa Revit Void/Bolt cu: " + ex.Message);
					}
				}
			}
			if (((Element)object_1).Location is LocationCurve { Curve: var curve })
			{
				if (((Element)object_2).Location is LocationCurve { Curve: var curve2 })
				{
					XYZ xYZ = VrtsM5Maabl(curve, curve2);
					XYZ endPoint = curve2.GetEndPoint(0);
					XYZ endPoint2 = curve2.GetEndPoint(1);
					XYZ xYZ2 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
					XYZ source = new XYZ(xYZ2.X, xYZ2.Y, (endPoint.Z + endPoint2.Z) / 2.0);
					double num = endPoint.DistanceTo(source);
					double num2 = endPoint2.DistanceTo(source);
					XYZ xyz_ = ((num >= num2) ? endPoint2 : endPoint);
					XYZ xYZ3 = ((num >= num2) ? (endPoint - endPoint2).Normalize() : (endPoint2 - endPoint).Normalize());
					Transform transform = ((Instance)object_2).GetTransform();
					XYZ xYZ4 = transform.BasisY.Normalize();
					XYZ xYZ5 = transform.BasisZ.Normalize();
					XYZ xyz_2 = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
					(double, double, double, double, double, XYZ, XYZ, XYZ) tuple = JfUsMOiZFbR(object_1, xYZ, xyz_2);
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					double item3 = tuple.Item3;
					double item4 = tuple.Item4;
					(double, double, double, double, double, XYZ, XYZ, XYZ) tuple2 = JfUsMOiZFbR(object_2, xyz_, xYZ3);
					double item5 = tuple2.Item1;
					double item6 = tuple2.Item2;
					double item7 = tuple2.Item4;
					FilerObject filerObject = OPcsMSQdwpC(document_0, new Reference((Element)object_1));
					FilerObject filerObject2 = OPcsMSQdwpC(document_0, new Reference((Element)object_2));
					if (bool_0 || filerObject == null || filerObject2 == null)
					{
						LogHelper.Log("SteelShearBeamBeamService: Chay o che do Advance Steel doc lap cho dam to hop (surrogate plates & direct geometry).");
					}
					bool flag = false;
					double num3 = item2 / 2.0 + 10.0;
					XYZ zero = XYZ.Zero;
					XYZ basisZ = XYZ.BasisZ;
					XYZ basisX = XYZ.BasisX;
					new HashSet<ElementId>(new FilteredElementCollector(document_0).WhereElementIsNotElementType().ToElementIds());
					Point3d point3d = new Point3d(xYZ.X * 304.8, xYZ.Y * 304.8, xYZ.Z * 304.8);
					double num4 = WKfsM1iIHRb((Element)object_2, curve2, xYZ, item5);
					Point3d point3d2 = new Point3d(point3d.x + xYZ5.X * num4, point3d.y + xYZ5.Y * num4, point3d.z + xYZ5.Z * num4);
					Vector3d vector3d = new Vector3d(xYZ3.X, xYZ3.Y, xYZ3.Z);
					Vector3d vector3d2 = new Vector3d(xYZ4.X, xYZ4.Y, xYZ4.Z);
					Vector3d vector3d3 = new Vector3d(xYZ5.X, xYZ5.Y, xYZ5.Z);
					num3 = item2 / 2.0 + 10.0;
					Point3d point3d3 = new Point3d(point3d2.x + vector3d.x * num3, point3d2.y + vector3d.y * num3, point3d2.z + vector3d.z * num3);
					zero = new XYZ(point3d3.x / 304.8, point3d3.y / 304.8, point3d3.z / 304.8);
					basisZ = -xYZ3;
					basisX = xYZ4;
					string text = steelShearBeamBeamConfig_0.BoltStandard;
					if (!(steelShearBeamBeamConfig_0.BoltStandard == "DIN 7990"))
					{
						if (steelShearBeamBeamConfig_0.BoltStandard == "ISO 4014")
						{
							text = "4014";
						}
					}
					else
					{
						text = "7990";
					}
					string grade = steelShearBeamBeamConfig_0.BoltGrade;
					string boltAssembly = "Mu2S";
					if (!(text == "7990"))
					{
						if (!(text == "4014"))
						{
							if (steelShearBeamBeamConfig_0.BoltStandard == "ASTM A325" || steelShearBeamBeamConfig_0.BoltStandard == "ASTM A490")
							{
								grade = "10.9";
								boltAssembly = "Mu2S";
							}
						}
						else
						{
							grade = ((!(steelShearBeamBeamConfig_0.BoltGrade == "8.8")) ? "10.9" : "8.8");
							boltAssembly = "Mu2S";
						}
					}
					else
					{
						grade = ((!(steelShearBeamBeamConfig_0.BoltGrade == "8.8") && !(steelShearBeamBeamConfig_0.BoltGrade == "10.9")) ? "4.6" : "5.6");
						boltAssembly = "MuS";
					}
					double result3 = 20.0;
					if (steelShearBeamBeamConfig_0.BoltDiameter.StartsWith("M"))
					{
						double.TryParse(steelShearBeamBeamConfig_0.BoltDiameter.Substring(1), out result3);
					}
					List<double> list2 = vn0sM7eMd3M(steelShearBeamBeamConfig_0.BoltRowSpacingsText);
					if (list2.Count == 0)
					{
						list2.Add(60.0);
					}
					List<double> list3 = new List<double>();
					double num5 = steelShearBeamBeamConfig_0.PlateLength / 2.0 - steelShearBeamBeamConfig_0.BoltEdgeTop;
					list3.Add(num5);
					for (int i = 0; i < steelShearBeamBeamConfig_0.BoltRows - 1; i++)
					{
						double num6 = ((i >= list2.Count) ? list2.Last() : list2[i]);
						num5 -= num6;
						list3.Add(num5);
					}
					double num7 = 0.0;
					Transform transform2 = ((Instance)object_1).GetTransform();
					double num8 = transform2.BasisY.Normalize().DotProduct(xYZ3);
					num7 = Ax7sMubrvVo((Element)object_1, item2) * num8;
					double num9 = Ax7sMubrvVo((Element)object_2, item6);
					point3d2 = new Point3d(point3d2.x + vector3d.x * num7, point3d2.y + vector3d.y * num7, point3d2.z + vector3d.z * num7);
					double num10 = WKfsM1iIHRb((Element)object_1, curve, xYZ, item);
					IntersectionResult intersectionResult = curve.Project(xYZ);
					XYZ xYZ6 = ((intersectionResult == null) ? xYZ : intersectionResult.XYZPoint);
					XYZ xYZ7 = transform2.BasisZ.Normalize();
					Point3d point3d4 = new Point3d(xYZ6.X * 304.8, xYZ6.Y * 304.8, xYZ6.Z * 304.8);
					Point3d point3d5 = new Point3d(point3d4.x + xYZ7.X * num10, point3d4.y + xYZ7.Y * num10, point3d4.z + xYZ7.Z * num10);
					double num11 = steelShearBeamBeamConfig_0.PlateWidthInside;
					if (!(num11 > 0.0))
					{
						num11 = (item2 - item4) / 2.0;
					}
					double num12 = num11 + steelShearBeamBeamConfig_0.PlateWidth;
					double num13 = item4 / 2.0 + num12 / 2.0;
					double num14 = (steelShearBeamBeamConfig_0.ExtTop - steelShearBeamBeamConfig_0.ExtBottom) / 2.0;
					Point3d point3d6 = new Point3d(point3d2.x + vector3d.x * num13 + vector3d3.x * num14, point3d2.y + vector3d.y * num13 + vector3d3.z * num14, point3d2.z + vector3d.z * num13 + vector3d3.z * num14);
					double num15 = ((!steelShearBeamBeamConfig_0.IsPlateOnRightSide) ? (-1.0) : 1.0);
					double num16 = num9 + num15 * (item7 / 2.0 + steelShearBeamBeamConfig_0.PlateThickness / 2.0);
					point3d6 = new Point3d(point3d6.x + vector3d2.x * num16, point3d6.y + vector3d2.y * num16, point3d6.z + vector3d2.z * num16);
					double num17 = (0.0 - num12) / 2.0;
					double double_ = item2 / 2.0 - num13;
					double double_2 = num12 / 2.0;
					double num18 = steelShearBeamBeamConfig_0.PlateLength / 2.0;
					double num19 = (0.0 - steelShearBeamBeamConfig_0.PlateLength) / 2.0;
					double num20 = item - 2.0 * item3;
					Vector3d vector3d4 = new Vector3d(point3d5.x - point3d2.x, point3d5.y - point3d2.y, point3d5.z - point3d2.z);
					double num21 = vector3d4.x * vector3d3.x + vector3d4.y * vector3d3.y + vector3d4.z * vector3d3.z - num14;
					double num22 = num21 + num20 / 2.0 - steelShearBeamBeamConfig_0.ClearanceTop;
					double num23 = num21 - num20 / 2.0 + steelShearBeamBeamConfig_0.ClearanceBottom;
					if (!(num18 <= num22))
					{
						num18 = num22;
					}
					if (!(num19 >= num23))
					{
						num19 = num23;
					}
					double plateChamfer = steelShearBeamBeamConfig_0.PlateChamfer;
					List<Point3d> list4 = new List<Point3d>();
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, num17 + plateChamfer, num22));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_, num22));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_, num18));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_2, num18));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_2, num19));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_, num19));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_, num23));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, num17 + plateChamfer, num23));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, num17, num23 + plateChamfer));
					list4.Add(U0QsM8XvTGw(point3d6, vector3d, vector3d3, num17, num22 - plateChamfer));
					Autodesk.AdvanceSteel.Geometry.Plane plane = new Autodesk.AdvanceSteel.Geometry.Plane(point3d6, vector3d, vector3d3);
					using (FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Chiu Cat Dam Dam"))
					{
						if (list_0 != null && list_0.Count > 0)
						{
							foreach (string item13 in list_0)
							{
								try
								{
									if (!string.IsNullOrEmpty(item13) && !item13.StartsWith("RevitVoid:") && !item13.StartsWith("RevitBolt:"))
									{
										FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item13);
										if (filerObjectByHandle != null)
										{
											filerObjectByHandle.DelFromDb();
											filerObjectByHandle.Dispose();
										}
									}
								}
								catch (Exception ex2)
								{
									LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item13 + ": " + ex2.Message);
								}
							}
						}
						AtomicElement atomicElement = filerObject2 as AtomicElement;
						if (!(atomicElement != null) || bool_0)
						{
							flag = true;
						}
						else
						{
							try
							{
								BeamShortening beamShortening = new BeamShortening();
								atomicElement.AddFeature(beamShortening);
								beamShortening.Set(point3d3, -vector3d);
								if (!string.IsNullOrEmpty(beamShortening.Handle))
								{
									list_1.Add(beamShortening.Handle);
								}
							}
							catch (Exception ex3)
							{
								LogHelper.dJPnYzDI6v1("Loi khi tao Shorten dau dam phu: ", ex3);
								flag = true;
							}
						}
						Plate plate = new Plate(plane, list4.ToArray());
						plate.Thickness = steelShearBeamBeamConfig_0.PlateThickness;
						plate.Portioning = 0.5;
						plate.WriteToDb();
						if (!string.IsNullOrEmpty(plate.Handle))
						{
							list_1.Add(plate.Handle);
						}
						WeldPoint weldPoint = new WeldPoint(U0QsM8XvTGw(point3d2, vector3d, vector3d3, item4 / 2.0, num14), vector3d, vector3d3);
						weldPoint.Thickness = steelShearBeamBeamConfig_0.WeldThicknessWeb;
						weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
						FilerObject[] elems = ((filerObject != null) ? new FilerObject[2] { plate, filerObject } : new FilerObject[1] { plate });
						weldPoint.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
						weldPoint.WriteToDb();
						if (!string.IsNullOrEmpty(weldPoint.Handle))
						{
							list_1.Add(weldPoint.Handle);
						}
						Vector3d vector3d_ = new Vector3d(xYZ7.X, xYZ7.Y, xYZ7.Z);
						WeldPoint weldPoint2 = new WeldPoint(U0QsM8XvTGw(point3d5, vector3d, vector3d_, (item2 + item4) / 4.0, num20 / 2.0 - steelShearBeamBeamConfig_0.ClearanceTop), vector3d, vector3d2);
						weldPoint2.Thickness = steelShearBeamBeamConfig_0.WeldThicknessFlange;
						weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
						weldPoint2.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
						weldPoint2.WriteToDb();
						if (!string.IsNullOrEmpty(weldPoint2.Handle))
						{
							list_1.Add(weldPoint2.Handle);
						}
						WeldPoint weldPoint3 = new WeldPoint(U0QsM8XvTGw(point3d5, vector3d, vector3d_, (item2 + item4) / 4.0, (0.0 - num20) / 2.0 + steelShearBeamBeamConfig_0.ClearanceBottom), vector3d, vector3d2);
						weldPoint3.Thickness = steelShearBeamBeamConfig_0.WeldThicknessFlange;
						weldPoint3.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
						weldPoint3.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
						weldPoint3.WriteToDb();
						if (!string.IsNullOrEmpty(weldPoint3.Handle))
						{
							list_1.Add(weldPoint3.Handle);
						}
						List<XYZ> list5 = new List<XYZ>();
						for (int j = 0; j < steelShearBeamBeamConfig_0.BoltColumns; j++)
						{
							double double_3 = num12 / 2.0 - steelShearBeamBeamConfig_0.BoltGauge - (double)j * steelShearBeamBeamConfig_0.BoltColumnSpacing;
							foreach (double item14 in list3)
							{
								Point3d point3d7 = U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_3, item14);
								if (bool_0 || filerObject2 == null)
								{
									XYZ item8 = new XYZ((point3d7.x + vector3d2.x * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d7.y + vector3d2.y * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d7.z + vector3d2.z * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8);
									list5.Add(item8);
									continue;
								}
								FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(point3d7, point3d7, vector3d, vector3d3);
								finitRectScrewBoltPattern.Nx = 1;
								finitRectScrewBoltPattern.Ny = 1;
								finitRectScrewBoltPattern.Dx = 0.0;
								finitRectScrewBoltPattern.Dy = 0.0;
								finitRectScrewBoltPattern.Standard = text;
								finitRectScrewBoltPattern.Grade = grade;
								finitRectScrewBoltPattern.ScrewDiameter = result3;
								finitRectScrewBoltPattern.BoltAssembly = boltAssembly;
								finitRectScrewBoltPattern.IsInverted = steelShearBeamBeamConfig_0.IsInverted;
								finitRectScrewBoltPattern.WriteToDb();
								if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
								{
									list_1.Add(finitRectScrewBoltPattern.Handle);
								}
								FilerObject[] elems2 = new FilerObject[2] { plate, filerObject2 };
								finitRectScrewBoltPattern.Connect(elems2, AtomicElement.eAssemblyLocation.kInShop);
							}
						}
						fabricationTransaction.Commit();
						LogHelper.Log("SteelShearBeamBeamService: Hoan tat dung hinh Advance Steel cho lien ket chiu cat Dam Dam.");
					}
					if (bool_0 || filerObject2 == null)
					{
						try
						{
							using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "HT Shear Beam-Beam Place Revit Bolts");
							transaction2.Start();
							FamilySymbol familySymbol = RevitBoltFamilyService.p0mTLMj98Mm(document_0, result3);
							if (familySymbol != null)
							{
								XYZ xyz_3 = new XYZ(vector3d2.x * num15, vector3d2.y * num15, vector3d2.z * num15);
								XYZ xYZ8 = new XYZ((0.0 - vector3d2.x) * num15, (0.0 - vector3d2.y) * num15, (0.0 - vector3d2.z) * num15);
								double num24 = steelShearBeamBeamConfig_0.PlateThickness + item7;
								XYZ xYZ9 = new XYZ((point3d6.x + vector3d2.x * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d6.y + vector3d2.y * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d6.z + vector3d2.z * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8);
								(PlanarFace?, Reference?) tuple3 = tCUsMEu7vSE(document_0, xYZ9, xyz_3);
								PlanarFace item9 = tuple3.Item1;
								Reference item10 = tuple3.Item2;
								ReferencePlane hostElement = null;
								if (item10 == null)
								{
									try
									{
										XYZ bubbleEnd = xYZ9 - xYZ5 * 5.0;
										XYZ freeEnd = xYZ9 + xYZ5 * 5.0;
										hostElement = document_0.Create.NewReferencePlane(bubbleEnd, freeEnd, xYZ8, document_0.ActiveView);
									}
									catch
									{
									}
								}
								for (int k = 0; k < steelShearBeamBeamConfig_0.BoltColumns; k++)
								{
									double double_4 = num12 / 2.0 - steelShearBeamBeamConfig_0.BoltGauge - (double)k * steelShearBeamBeamConfig_0.BoltColumnSpacing;
									foreach (double item15 in list3)
									{
										Point3d point3d8 = U0QsM8XvTGw(point3d6, vector3d, vector3d3, double_4, item15);
										XYZ xyz_4 = new XYZ((point3d8.x + vector3d2.x * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d8.y + vector3d2.y * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8, (point3d8.z + vector3d2.z * num15 * (steelShearBeamBeamConfig_0.PlateThickness / 2.0)) / 304.8);
										ElementId elementId = RevitBoltFamilyService.KP6TL9kvRAf(document_0, familySymbol, xyz_4, xYZ8, num24, steelShearBeamBeamConfig_0.IsInverted, item10, item9, hostElement, xYZ3);
										if (elementId != null && elementId != ElementId.InvalidElementId)
										{
											list_1.Add($"RevitBolt:{elementId.bqynAg4Pog4()}");
										}
									}
								}
								LogHelper.Log($"SteelShearBeamBeamService: Da dat {steelShearBeamBeamConfig_0.BoltColumns * list3.Count} Bu-long Family Revit thanh cong voi KC_noi = {num24}mm.");
							}
							transaction2.Commit();
						}
						catch (Exception ex4)
						{
							LogHelper.WjZndVAcK3k("Loi khi dat Family Bu-long Revit: " + ex4.Message);
						}
					}
					if (flag)
					{
						try
						{
							using Autodesk.Revit.DB.Transaction transaction3 = new Autodesk.Revit.DB.Transaction(document_0, "HT Shear Beam-Beam Beam Cut Geometry");
							FailureHandlingOptions failureHandlingOptions = transaction3.GetFailureHandlingOptions();
							failureHandlingOptions.SetClearAfterRollback(bFlag: true);
							failureHandlingOptions.SetFailuresPreprocessor(new VoidCutterFamilyService.rdBU6yhmaCNiRuWlmQpe());
							transaction3.SetFailureHandlingOptions(failureHandlingOptions);
							transaction3.Start();
							double double_5 = item6 + 50.0;
							double double_6 = item5 + 80.0;
							double double_7 = Math.Max(num3 + 50.0, 100.0);
							if (VoidCutterFamilyService.SCQTLUHE72M(document_0, (Element)object_2, zero, basisZ, basisX, double_5, double_6, double_7, out var elementId_) && elementId_ != null && elementId_ != ElementId.InvalidElementId)
							{
								list_1.Add($"RevitVoid:{elementId_.bqynAg4Pog4()}");
								LogHelper.Log($"SteelShearBeamBeamService: Da tao Revit Void Cutter thanh cong cho dam ID {((Element)object_2).Id.bqynAg4Pog4()}, Void ID {elementId_.bqynAg4Pog4()}");
							}
							transaction3.Commit();
						}
						catch (Exception ex5)
						{
							LogHelper.WjZndVAcK3k("Loi khi thuc hien Cut Geometry voi Revit Void Cutter: " + ex5.Message);
						}
					}
					return true;
				}
				LastErrorMessage = "Dam phu khong co LocationCurve hop le.";
				return false;
			}
			LastErrorMessage = "Dam chinh khong co LocationCurve hop le.";
			return false;
		}
		catch (Exception ex6)
		{
			LogHelper.dJPnYzDI6v1("Loi nghiem trong khi tao lien ket chiu cat Dam Dam: ", ex6);
			LastErrorMessage = ex6.Message;
			return false;
		}
	}

	private static FilerObject? OPcsMSQdwpC(Autodesk.Revit.DB.Document document_0, Reference reference_0)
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
			LogHelper.WjZndVAcK3k("Loi khi lay FilerObject tu Reference: " + ex.Message);
		}
		return null;
	}

	private static double? zQPsMWcbBUx(Element element_0, string[] string_1)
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

	private static Point3d U0QsM8XvTGw(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	private static XYZ VrtsM5Maabl(Curve curve_0, Curve curve_1)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		XYZ endPoint3 = curve_1.GetEndPoint(0);
		XYZ endPoint4 = curve_1.GetEndPoint(1);
		double x = endPoint.X;
		double y = endPoint.Y;
		double x2 = endPoint2.X;
		double y2 = endPoint2.Y;
		double x3 = endPoint3.X;
		double y3 = endPoint3.Y;
		double x4 = endPoint4.X;
		double y4 = endPoint4.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) <= 1E-06)
		{
			XYZ source = (endPoint + endPoint2) / 2.0;
			XYZ xYZ = ((endPoint3.DistanceTo(source) >= endPoint4.DistanceTo(source)) ? endPoint4 : endPoint3);
			IntersectionResult intersectionResult = curve_0.Project(xYZ);
			if (intersectionResult != null)
			{
				return intersectionResult.XYZPoint;
			}
			return xYZ;
		}
		double num2 = ((x * y2 - y * x2) * (x3 - x4) - (x - x2) * (x3 * y4 - y3 * x4)) / num;
		double num3 = ((x * y2 - y * x2) * (y3 - y4) - (y - y2) * (x3 * y4 - y3 * x4)) / num;
		double num4 = x4 - x3;
		double num5 = y4 - y3;
		double num6 = 0.0;
		num6 = ((Math.Abs(num4) > Math.Abs(num5)) ? ((num2 - x3) / num4) : ((num3 - y3) / num5));
		XYZ xYZ2 = endPoint4 - endPoint3;
		return endPoint3 + num6 * xYZ2;
	}

	private static double Ax7sMubrvVo(Element element_0, double double_0)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				YJustification yJustification = (YJustification)parameter.AsInteger();
				if (yJustification != YJustification.Left)
				{
					if (yJustification == YJustification.Right)
					{
						num = double_0 / 2.0;
					}
				}
				else
				{
					num = (0.0 - double_0) / 2.0;
				}
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.Y_OFFSET_VALUE);
			if (parameter2 == null)
			{
				string[] array = new string[4] { "y Offset Value", "y_OFFSET_VALUE", "y Offset", "Y Offset Value" };
				foreach (string name in array)
				{
					parameter2 = element_0.LookupParameter(name);
					if (parameter2 != null)
					{
						break;
					}
				}
			}
			if (parameter2 != null && parameter2.HasValue)
			{
				num += parameter2.AsDouble() * 304.8;
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi doc horizontal justification/offset: " + ex.Message);
		}
		return num;
	}

	private static double WKfsM1iIHRb(Element element_0, Curve curve_0, XYZ xyz_0, double double_0)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				ZJustification zJustification = (ZJustification)parameter.AsInteger();
				if (zJustification == ZJustification.Top)
				{
					num = (0.0 - double_0) / 2.0;
				}
				else if (zJustification == ZJustification.Bottom)
				{
					num = double_0 / 2.0;
				}
			}
			int num2 = 0;
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
			if (parameter2 != null && parameter2.HasValue)
			{
				num2 = parameter2.AsInteger();
			}
			if (num2 != 1)
			{
				Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.Z_OFFSET_VALUE);
				if (parameter3 == null)
				{
					string[] array = new string[4] { "z Offset Value", "z_OFFSET_VALUE", "z Offset", "Z Offset Value" };
					foreach (string name in array)
					{
						parameter3 = element_0.LookupParameter(name);
						if (parameter3 != null)
						{
							break;
						}
					}
				}
				if (parameter3 != null && parameter3.HasValue)
				{
					num += parameter3.AsDouble() * 304.8;
				}
			}
			else
			{
				XYZ endPoint = curve_0.GetEndPoint(0);
				XYZ endPoint2 = curve_0.GetEndPoint(1);
				double num3 = xyz_0.DistanceTo(endPoint);
				double num4 = xyz_0.DistanceTo(endPoint2);
				if (!(num3 >= num4))
				{
					Parameter parameter4 = element_0.get_Parameter(BuiltInParameter.START_Z_OFFSET_VALUE);
					if (parameter4 == null)
					{
						string[] array = new string[3] { "Start z Offset Value", "Start_z_Offset_Value", "Start Z Offset Value" };
						foreach (string name2 in array)
						{
							parameter4 = element_0.LookupParameter(name2);
							if (parameter4 != null)
							{
								break;
							}
						}
					}
					if (parameter4 != null && parameter4.HasValue)
					{
						num += parameter4.AsDouble() * 304.8;
					}
				}
				else
				{
					Parameter parameter5 = element_0.get_Parameter(BuiltInParameter.END_Z_OFFSET_VALUE);
					if (parameter5 == null)
					{
						string[] array = new string[3] { "End z Offset Value", "End_z_Offset_Value", "End Z Offset Value" };
						foreach (string name3 in array)
						{
							parameter5 = element_0.LookupParameter(name3);
							if (parameter5 != null)
							{
								break;
							}
						}
					}
					if (parameter5 != null && parameter5.HasValue)
					{
						num += parameter5.AsDouble() * 304.8;
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi doc vertical justification/offset: " + ex.Message);
		}
		return num;
	}

	public static List<double> vn0sM7eMd3M(string string_1)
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

	public static (double, double, double, double, double, XYZ, XYZ, XYZ) JfUsMOiZFbR(object object_1, XYZ xyz_0, XYZ xyz_1)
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
			List<Solid> list = rFWsMqaSfYW((Element)object_1);
			if (list != null && list.Count > 0)
			{
				ETV1RQ3xd9b6ffyw0OyV eTV1RQ3xd9b6ffyw0OyV = VZ2sMaO6JRW(list, xyz_0, xyz_1, transform, 30.0);
				if (eTV1RQ3xd9b6ffyw0OyV.IsSolidProbeSuccess)
				{
					num = eTV1RQ3xd9b6ffyw0OyV.TotalDepth;
					num2 = eTV1RQ3xd9b6ffyw0OyV.FlangeWidth;
					num3 = eTV1RQ3xd9b6ffyw0OyV.FlangeThickness;
					num4 = eTV1RQ3xd9b6ffyw0OyV.WebThickness;
					item2 = eTV1RQ3xd9b6ffyw0OyV.VectorH;
					item3 = eTV1RQ3xd9b6ffyw0OyV.VectorB;
					item4 = eTV1RQ3xd9b6ffyw0OyV.SectionCentroid;
					flag = true;
					LogHelper.Log($"SteelShearBeamBeamService: Pure Solid 3D Probe thanh cong cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = PxqsMKysyVX(object_1, ((FamilyInstance)object_1).Symbol);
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

	public static List<Solid> rFWsMqaSfYW(Element element_0)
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
				iSNsMgkvTJp(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void iSNsMgkvTJp(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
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
					iSNsMgkvTJp(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						iSNsMgkvTJp(symbolGeometry, transform_1, list_0);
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

	public static ETV1RQ3xd9b6ffyw0OyV VZ2sMaO6JRW(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		ETV1RQ3xd9b6ffyw0OyV eTV1RQ3xd9b6ffyw0OyV = new ETV1RQ3xd9b6ffyw0OyV();
		if (list_0 == null || list_0.Count == 0)
		{
			return eTV1RQ3xd9b6ffyw0OyV;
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
				eTV1RQ3xd9b6ffyw0OyV.IsSolidProbeSuccess = false;
				return eTV1RQ3xd9b6ffyw0OyV;
			}
			eTV1RQ3xd9b6ffyw0OyV.TotalDepth = num13;
			eTV1RQ3xd9b6ffyw0OyV.FlangeWidth = num14;
			double num15 = (num5 + num6) / 2.0 / 304.8;
			double num16 = (num7 + num8) / 2.0 / 304.8;
			eTV1RQ3xd9b6ffyw0OyV.SectionCentroid = xYZ + xYZ4 * num15 + xYZ5 * num16;
			bool flag = num11 >= num12;
			eTV1RQ3xd9b6ffyw0OyV.VectorH = ((!flag) ? xYZ5 : xYZ4);
			eTV1RQ3xd9b6ffyw0OyV.VectorB = ((!flag) ? xYZ4 : xYZ5);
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
			eTV1RQ3xd9b6ffyw0OyV.WebThickness = num23;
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
			eTV1RQ3xd9b6ffyw0OyV.FlangeThickness = (num26 + num27) / 2.0;
			eTV1RQ3xd9b6ffyw0OyV.IsSolidProbeSuccess = true;
			return eTV1RQ3xd9b6ffyw0OyV;
		}
		eTV1RQ3xd9b6ffyw0OyV.IsSolidProbeSuccess = false;
		return eTV1RQ3xd9b6ffyw0OyV;
	}

	private static (double, double, double, double, double) PxqsMKysyVX(object object_1, Element element_0)
	{
		double item = 300.0;
		double item2 = 150.0;
		double item3 = 10.0;
		double item4 = 6.0;
		double item5 = 0.0;
		if (element_0 != null)
		{
			string[] string_ = new string[7] { "h", "Height", "BeamHeight", "Beam_H", "BeamH", "Depth", "d" };
			string[] string_2 = new string[8] { "b", "Width", "BeamWidth", "Beam_B", "BeamB", "Flange Width", "bf", "b_f" };
			string[] string_3 = new string[7] { "tf", "Flange Thickness", "FlangeThickness", "BeamTf", "Beam_Tf", "tf_f", "tf_w" };
			string[] string_4 = new string[5] { "tw", "Web Thickness", "WebThickness", "BeamTw", "Beam_Tw" };
			double? num = zQPsMWcbBUx(element_0, string_);
			double? num2 = zQPsMWcbBUx(element_0, string_2);
			double? num3 = zQPsMWcbBUx(element_0, string_3);
			double? num4 = zQPsMWcbBUx(element_0, string_4);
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

	private static (PlanarFace?, Reference?) tCUsMEu7vSE(Autodesk.Revit.DB.Document document_0, XYZ xyz_0, XYZ xyz_1)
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
			PlanarFace Hvi3merkpsg = null;
			Reference AOp3mli7Yvm = null;
			double s6U3miYHDs6 = double.MaxValue;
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
								lnhsM4UgLey(object_2);
							}
						}
					}
					else
					{
						lnhsM4UgLey(object_);
					}
				}
			}
			return (Hvi3merkpsg, AOp3mli7Yvm);
			void lnhsM4UgLey(object obj)
			{
				if ((GeometryObject)obj == null || ((Solid)obj).Faces == null || ((Solid)obj).Faces.IsEmpty || !(((Solid)obj).Volume >= 1E-06))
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
							if (num < s6U3miYHDs6 && num < 125.0 / 381.0)
							{
								s6U3miYHDs6 = num;
								Hvi3merkpsg = planarFace;
								AOp3mli7Yvm = planarFace.Reference;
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

	static SteelShearBeamBeamService()
	{
		oCKsMoNYh4X = "";
	}

	internal static bool r5NOfVwL59rPs0ychbxs()
	{
		return Wj4FlfwL8DVjAJa7kMv4 == null;
	}
}
