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

public class SteelShearBeamColumnService
{
	public class ONDFDQ3mMOAG8ZPf0W4Z
	{
		[CompilerGenerated]
		private bool fx43m9ZdCGf;

		[CompilerGenerated]
		private double VZc3mxBeNmj = 300.0;

		[CompilerGenerated]
		private double jpZ3mma7paK = 200.0;

		[CompilerGenerated]
		private double nOB3mjWr47j = 8.0;

		[CompilerGenerated]
		private double XyC3mNUth9Z = 12.0;

		[CompilerGenerated]
		private XYZ lP43mctuq6V = XYZ.BasisY;

		[CompilerGenerated]
		private XYZ vkC3mTMjQ7g = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ W7F3m3jwLZM = XYZ.Zero;

		internal static object Ciml31rqTYvbGmQpoA7H;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return fx43m9ZdCGf;
			}
			[CompilerGenerated]
			set
			{
				fx43m9ZdCGf = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return VZc3mxBeNmj;
			}
			[CompilerGenerated]
			set
			{
				VZc3mxBeNmj = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return jpZ3mma7paK;
			}
			[CompilerGenerated]
			set
			{
				jpZ3mma7paK = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return nOB3mjWr47j;
			}
			[CompilerGenerated]
			set
			{
				nOB3mjWr47j = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return XyC3mNUth9Z;
			}
			[CompilerGenerated]
			set
			{
				XyC3mNUth9Z = value;
			}
		}

		public XYZ VectorH
		{
			[CompilerGenerated]
			get
			{
				return lP43mctuq6V;
			}
			[CompilerGenerated]
			set
			{
				lP43mctuq6V = value;
			}
		}

		public XYZ VectorB
		{
			[CompilerGenerated]
			get
			{
				return vkC3mTMjQ7g;
			}
			[CompilerGenerated]
			set
			{
				vkC3mTMjQ7g = value;
			}
		}

		public XYZ SectionCentroid
		{
			[CompilerGenerated]
			get
			{
				return W7F3m3jwLZM;
			}
			[CompilerGenerated]
			set
			{
				W7F3m3jwLZM = value;
			}
		}

		internal static bool pYvtA0rq3Dd1VwqY4UCj()
		{
			return Ciml31rqTYvbGmQpoA7H == null;
		}
	}

	[CompilerGenerated]
	private static string tWds9e8VckM;

	private static object PqMujYwL1I9E2ieH7Mj1;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return tWds9e8VckM;
		}
		[CompilerGenerated]
		set
		{
			tWds9e8VckM = value;
		}
	}

	public static bool tD2sMF6XUf2(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, SteelShearBeamColumnConfig steelShearBeamColumnConfig_0, List<string> list_0, out List<string> list_1, bool bool_0 = true)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		try
		{
			LogHelper.Log("SteelShearBeamColumnService: Bat dau tao lien ket chiu cat Dam - Cot");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			if (list_0 != null && list_0.Count > 0)
			{
				LogHelper.Log($"SteelShearBeamColumnService: Bat dau xoa {list_0.Count} doi tuong cu...");
				List<ElementId> list = new List<ElementId>();
				foreach (string item10 in list_0)
				{
					if (string.IsNullOrEmpty(item10))
					{
						continue;
					}
					long result2;
					if (!item10.StartsWith("RevitVoid:"))
					{
						if (item10.StartsWith("RevitBolt:") && long.TryParse(item10.Substring("RevitBolt:".Length), out var result))
						{
							list.Add(ElementIdCompat.KSInAEUoaV8((int)result));
						}
					}
					else if (long.TryParse(item10.Substring("RevitVoid:".Length), out result2))
					{
						list.Add(ElementIdCompat.KSInAEUoaV8((int)result2));
					}
				}
				if (list.Count > 0)
				{
					try
					{
						using (Autodesk.Revit.DB.Transaction transaction = new Autodesk.Revit.DB.Transaction(document_0, "Delete Old Shear Void and Bolt Elements"))
						{
							transaction.Start();
							foreach (ElementId item11 in list)
							{
								if (document_0.GetElement(item11) != null)
								{
									document_0.Delete(item11);
								}
							}
							transaction.Commit();
						}
						LogHelper.Log($"SteelShearBeamColumnService: Da xoa {list.Count} Revit Void & Bolt cu.");
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa Revit Void/Bolt cu: " + ex.Message);
					}
				}
			}
			if (familyInstance2.Location is LocationCurve { Curve: var curve })
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ = X7Ps9sMlsOQ(familyInstance);
				XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, (endPoint.Z + endPoint2.Z) / 2.0);
				double num = endPoint.DistanceTo(xYZ2);
				double num2 = endPoint2.DistanceTo(xYZ2);
				XYZ xYZ3 = ((num >= num2) ? endPoint2 : endPoint);
				XYZ xYZ4 = ((num >= num2) ? (endPoint - endPoint2).Normalize() : (endPoint2 - endPoint).Normalize());
				XYZ xyz_ = familyInstance.GetTransform().BasisZ.Normalize();
				var (num3, value, num4, num5, _, xYZ5, xYZ6, xYZ7) = MPIsMdjExQc(familyInstance, xYZ2, xyz_);
				if (xYZ7 != null && xYZ7.DistanceTo(XYZ.Zero) > 0.001)
				{
					xYZ2 = xYZ7;
				}
				LogHelper.Log($"SteelShearBeamColumnService: Kich thuoc Cot doc duoc (Solid Probe): primH={num3:F1}, primB={value:F1}, primTf={num4:F1}, primTw={num5:F1}, VectorH={xYZ5}, VectorB={xYZ6}, Centroid={xYZ2}");
				(double, double, double, double, double, XYZ, XYZ, XYZ) tuple2 = ey9sMY4ZhFu(familyInstance2, xYZ3, xYZ4);
				double item = tuple2.Item1;
				double item2 = tuple2.Item2;
				double item3 = tuple2.Item3;
				double item4 = tuple2.Item4;
				double num6 = item;
				double num7 = item2;
				LogHelper.Log($"SteelShearBeamColumnService: Kich thuoc Dam phu doc duoc (Solid Probe): secH={item:F1}, secB={item2:F1}, secTf={item3:F1}, secTw={item4:F1}");
				FilerObject filerObject = SgVs9nG9hJY(document_0, new Reference(familyInstance));
				FilerObject filerObject2 = SgVs9nG9hJY(document_0, new Reference(familyInstance2));
				if (filerObject == null || filerObject2 == null)
				{
					LogHelper.WjZndVAcK3k("Mot hoac ca hai cau kien la thep to hop / khong co Steel Fabrication FilerObject. He thong se dung Plate, Bolts, Welds doc lap.");
				}
				Transform transform = familyInstance2.GetTransform();
				XYZ xYZ8 = transform.BasisY.Normalize();
				XYZ xYZ9 = transform.BasisZ.Normalize();
				double num8 = Math.Abs(xYZ4.DotProduct(xYZ5));
				double num9 = Math.Abs(xYZ4.DotProduct(xYZ6));
				bool flag = num8 >= num9;
				(PlanarFace?, Reference?, XYZ, XYZ) tuple3 = d24s9CJ17CO(familyInstance, xYZ3, xYZ4, flag);
				PlanarFace item5 = tuple3.Item1;
				Reference item6 = tuple3.Item2;
				XYZ item7 = tuple3.Item3;
				XYZ item8 = tuple3.Item4;
				Reference hostFaceRef = item6;
				PlanarFace hostFace = item5;
				XYZ xYZ10;
				XYZ xYZ12;
				if (!(item5 != null) || !(item7.GetLength() > 0.0001))
				{
					double num10 = 0.0;
					if (!flag)
					{
						xYZ10 = ((xYZ4.DotProduct(xYZ6) < 0.0) ? (-xYZ6) : xYZ6);
						num10 = num5 / 2.0 / 304.8;
					}
					else
					{
						xYZ10 = ((xYZ4.DotProduct(xYZ5) < 0.0) ? (-xYZ5) : xYZ5);
						num10 = num3 / 2.0 / 304.8;
					}
					XYZ xYZ11 = xYZ2 + xYZ10 * num10;
					double num11 = xYZ4.DotProduct(xYZ10);
					if (Math.Abs(num11) <= 0.0001)
					{
						xYZ12 = xYZ3;
					}
					else
					{
						double num12 = (xYZ11 - xYZ3).DotProduct(xYZ10) / num11;
						xYZ12 = xYZ3 + num12 * xYZ4;
					}
				}
				else
				{
					xYZ10 = item7;
					xYZ12 = item8;
					LogHelper.Log($"SteelShearBeamColumnService: Tim thay PlanarFace cot that tu Solid 3D: normal={xYZ10}, point={xYZ12}");
				}
				Point3d point3d = new Point3d(xYZ12.X * 304.8, xYZ12.Y * 304.8, xYZ12.Z * 304.8);
				double num13 = 0.0;
				Parameter parameter = ((Element)familyInstance2).get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
				if (parameter != null && parameter.HasValue)
				{
					ZJustification zJustification = (ZJustification)parameter.AsInteger();
					if (zJustification != ZJustification.Top)
					{
						if (zJustification == ZJustification.Bottom)
						{
							num13 = item / 2.0;
						}
					}
					else
					{
						num13 = (0.0 - item) / 2.0;
					}
				}
				int num14 = 0;
				Parameter parameter2 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
				if (parameter2 != null && parameter2.HasValue)
				{
					num14 = parameter2.AsInteger();
				}
				if (num14 != 1)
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
						num13 += parameter3.AsDouble() * 304.8;
					}
				}
				else if (num >= num2)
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
						num13 += parameter4.AsDouble() * 304.8;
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
						num13 += parameter5.AsDouble() * 304.8;
					}
				}
				Point3d point3d2 = new Point3d(point3d.x + xYZ9.X * num13, point3d.y + xYZ9.Y * num13, point3d.z + xYZ9.Z * num13);
				Vector3d vector3d = new Vector3d(xYZ10.X, xYZ10.Y, xYZ10.Z);
				Vector3d vector3d2 = new Vector3d(xYZ4.X, xYZ4.Y, xYZ4.Z);
				Vector3d vector3d3 = new Vector3d(xYZ8.X, xYZ8.Y, xYZ8.Z);
				Vector3d vector3d4 = new Vector3d((xYZ9.Y == 0.0 && xYZ9.Z == 0.0 && xYZ9.X == 0.0) ? 0.0 : xYZ9.X, xYZ9.Y, xYZ9.Z);
				bool flag2 = false;
				double num15 = 10.0;
				if (steelShearBeamColumnConfig_0.ConnectionType == BeamColumnShearConnectionType.ShearEndPlate)
				{
					num15 = steelShearBeamColumnConfig_0.PlateThickness + 5.0;
				}
				Point3d point3d3 = new Point3d(point3d2.x + vector3d.x * num15, point3d2.y + vector3d.y * num15, point3d2.z + vector3d.z * num15);
				XYZ xyz_2 = new XYZ(point3d3.x / 304.8, point3d3.y / 304.8, point3d3.z / 304.8);
				XYZ xyz_3 = -xYZ10;
				XYZ xyz_4 = xYZ8;
				string text = steelShearBeamColumnConfig_0.BoltStandard;
				if (!(steelShearBeamColumnConfig_0.BoltStandard == "DIN 7990"))
				{
					if (steelShearBeamColumnConfig_0.BoltStandard == "ISO 4014")
					{
						text = "4014";
					}
				}
				else
				{
					text = "7990";
				}
				string grade = steelShearBeamColumnConfig_0.BoltGrade;
				string boltAssembly = "Mu2S";
				if (!(text == "7990"))
				{
					if (!(text == "4014"))
					{
						if (steelShearBeamColumnConfig_0.BoltStandard == "ASTM A325" || steelShearBeamColumnConfig_0.BoltStandard == "ASTM A490")
						{
							grade = "10.9";
							boltAssembly = "Mu2S";
						}
					}
					else
					{
						grade = ((!(steelShearBeamColumnConfig_0.BoltGrade == "8.8")) ? "10.9" : "8.8");
						boltAssembly = "Mu2S";
					}
				}
				else
				{
					grade = ((!(steelShearBeamColumnConfig_0.BoltGrade == "8.8") && !(steelShearBeamColumnConfig_0.BoltGrade == "10.9")) ? "4.6" : "5.6");
					boltAssembly = "MuS";
				}
				double result3 = 20.0;
				if (steelShearBeamColumnConfig_0.BoltDiameter.StartsWith("M"))
				{
					double.TryParse(steelShearBeamColumnConfig_0.BoltDiameter.Substring(1), out result3);
				}
				List<double> list2 = UMKs9LKra05(steelShearBeamColumnConfig_0.BoltRowSpacingsText);
				if (list2.Count == 0)
				{
					list2.Add(60.0);
				}
				List<double> list3 = new List<double>();
				double num16 = steelShearBeamColumnConfig_0.PlateLength / 2.0 - steelShearBeamColumnConfig_0.BoltEdgeTop;
				list3.Add(num16);
				for (int j = 0; j < steelShearBeamColumnConfig_0.BoltRows - 1; j++)
				{
					double num17 = ((j >= list2.Count) ? list2.Last() : list2[j]);
					num16 -= num17;
					list3.Add(num16);
				}
				using (FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Chiu Cat Dam Cot"))
				{
					if (list_0 != null && list_0.Count > 0)
					{
						foreach (string item12 in list_0)
						{
							try
							{
								if (!string.IsNullOrEmpty(item12) && !item12.StartsWith("RevitVoid:") && !item12.StartsWith("RevitBolt:"))
								{
									FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item12);
									if (filerObjectByHandle != null)
									{
										filerObjectByHandle.DelFromDb();
										filerObjectByHandle.Dispose();
									}
								}
							}
							catch (Exception ex2)
							{
								LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item12 + ": " + ex2.Message);
							}
						}
						LogHelper.Log("SteelShearBeamColumnService: Da hoan tat xoa cac doi tuong Advance Steel cu.");
					}
					if (bool_0 || filerObject2 == null)
					{
						flag2 = true;
					}
					else
					{
						AtomicElement atomicElement = filerObject2 as AtomicElement;
						if (!(atomicElement != null))
						{
							flag2 = true;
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
								LogHelper.WjZndVAcK3k("Loi khi tao Shorten dau dam phu: " + ex3.Message);
								flag2 = true;
							}
						}
					}
					if (steelShearBeamColumnConfig_0.ConnectionType != BeamColumnShearConnectionType.FinPlate)
					{
						if (steelShearBeamColumnConfig_0.ConnectionType == BeamColumnShearConnectionType.ShearEndPlate)
						{
							double num18 = (steelShearBeamColumnConfig_0.ExtTop - steelShearBeamColumnConfig_0.ExtBottom) / 2.0;
							Point3d point3d4 = new Point3d(point3d3.x + vector3d4.x * num18, point3d3.y + vector3d4.y * num18, point3d3.z + vector3d4.z * num18);
							Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d4, vector3d3, vector3d4), point3d4, steelShearBeamColumnConfig_0.PlateWidth, steelShearBeamColumnConfig_0.PlateLength);
							plate.Thickness = steelShearBeamColumnConfig_0.PlateThickness;
							plate.Portioning = 0.0;
							plate.WriteToDb();
							if (!string.IsNullOrEmpty(plate.Handle))
							{
								list_1.Add(plate.Handle);
							}
							WeldPoint weldPoint = new WeldPoint(point3d3, vector3d3, vector3d4);
							weldPoint.Thickness = steelShearBeamColumnConfig_0.WeldThicknessWeb;
							weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
							if (!(filerObject2 != null))
							{
								weldPoint.Connect(new FilerObject[1] { plate }, AtomicElement.eAssemblyLocation.kInShop);
							}
							else
							{
								weldPoint.Connect(new FilerObject[2] { plate, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
							}
							weldPoint.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint.Handle))
							{
								list_1.Add(weldPoint.Handle);
							}
							if (!bool_0 && filerObject != null && filerObject2 != null)
							{
								foreach (double item13 in list3)
								{
									Point3d ptRef = Dd8s9UCR4Bj(point3d4, vector3d3, vector3d4, (0.0 - steelShearBeamColumnConfig_0.BoltGauge) / 2.0, item13);
									Point3d ptRef2 = Dd8s9UCR4Bj(point3d4, vector3d3, vector3d4, steelShearBeamColumnConfig_0.BoltGauge / 2.0, item13);
									FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d3, vector3d4);
									finitRectScrewBoltPattern.Nx = 2;
									finitRectScrewBoltPattern.Ny = 1;
									finitRectScrewBoltPattern.Dx = steelShearBeamColumnConfig_0.BoltGauge;
									finitRectScrewBoltPattern.Dy = 0.0;
									finitRectScrewBoltPattern.Standard = text;
									finitRectScrewBoltPattern.Grade = grade;
									finitRectScrewBoltPattern.ScrewDiameter = result3;
									finitRectScrewBoltPattern.BoltAssembly = boltAssembly;
									finitRectScrewBoltPattern.IsInverted = steelShearBeamColumnConfig_0.IsInverted;
									finitRectScrewBoltPattern.WriteToDb();
									if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
									{
										list_1.Add(finitRectScrewBoltPattern.Handle);
									}
									FilerObject[] elems = new FilerObject[2] { plate, filerObject };
									finitRectScrewBoltPattern.Connect(elems, AtomicElement.eAssemblyLocation.kInShop);
								}
							}
						}
					}
					else
					{
						double num19 = (steelShearBeamColumnConfig_0.ExtTop - steelShearBeamColumnConfig_0.ExtBottom) / 2.0;
						Point3d point3d5 = new Point3d(point3d2.x + vector3d2.x * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.x * num19, point3d2.y + vector3d2.y * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.y * num19, point3d2.z + vector3d2.z * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.z * num19);
						double num20 = item4 / 2.0 + steelShearBeamColumnConfig_0.PlateThickness / 2.0;
						point3d5 = new Point3d(point3d5.x + vector3d3.x * num20, point3d5.y + vector3d3.y * num20, point3d5.z + vector3d3.z * num20);
						double num21 = steelShearBeamColumnConfig_0.PlateWidth / 2.0;
						double num22 = steelShearBeamColumnConfig_0.PlateLength / 2.0;
						double plateChamfer = steelShearBeamColumnConfig_0.PlateChamfer;
						List<Point3d> list4 = new List<Point3d>();
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, 0.0 - num21 + plateChamfer, num22));
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, num21, num22));
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, num21, 0.0 - num22));
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, 0.0 - num21 + plateChamfer, 0.0 - num22));
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, 0.0 - num21, 0.0 - num22 + plateChamfer));
						list4.Add(Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, 0.0 - num21, num22 - plateChamfer));
						Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d5, vector3d2, vector3d4), list4.ToArray());
						plate2.Thickness = steelShearBeamColumnConfig_0.PlateThickness;
						plate2.Portioning = 0.5;
						plate2.WriteToDb();
						if (!string.IsNullOrEmpty(plate2.Handle))
						{
							list_1.Add(plate2.Handle);
						}
						WeldPoint weldPoint2 = new WeldPoint(new Point3d(point3d2.x + vector3d4.x * num19, point3d2.y + vector3d4.y * num19, point3d2.z + vector3d4.z * num19), vector3d2, vector3d4);
						weldPoint2.Thickness = steelShearBeamColumnConfig_0.WeldThicknessWeb;
						weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
						if (!(filerObject != null))
						{
							weldPoint2.Connect(new FilerObject[1] { plate2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
						else
						{
							weldPoint2.Connect(new FilerObject[2] { plate2, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						weldPoint2.WriteToDb();
						if (!string.IsNullOrEmpty(weldPoint2.Handle))
						{
							list_1.Add(weldPoint2.Handle);
						}
						List<XYZ> list5 = new List<XYZ>();
						double double_ = steelShearBeamColumnConfig_0.BoltGauge - steelShearBeamColumnConfig_0.PlateWidth / 2.0;
						foreach (double item14 in list3)
						{
							Point3d point3d6 = Dd8s9UCR4Bj(point3d5, vector3d2, vector3d4, double_, item14);
							if (bool_0 || filerObject == null || filerObject2 == null)
							{
								XYZ item9 = new XYZ((point3d6.x + vector3d3.x * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8, (point3d6.y + vector3d3.y * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8, (point3d6.z + vector3d3.z * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8);
								list5.Add(item9);
								continue;
							}
							FinitRectScrewBoltPattern finitRectScrewBoltPattern2 = new FinitRectScrewBoltPattern(point3d6, point3d6, vector3d2, vector3d4);
							finitRectScrewBoltPattern2.Nx = 1;
							finitRectScrewBoltPattern2.Ny = 1;
							finitRectScrewBoltPattern2.Dx = 0.0;
							finitRectScrewBoltPattern2.Dy = 0.0;
							finitRectScrewBoltPattern2.Standard = text;
							finitRectScrewBoltPattern2.Grade = grade;
							finitRectScrewBoltPattern2.ScrewDiameter = result3;
							finitRectScrewBoltPattern2.BoltAssembly = boltAssembly;
							finitRectScrewBoltPattern2.IsInverted = steelShearBeamColumnConfig_0.IsInverted;
							finitRectScrewBoltPattern2.WriteToDb();
							if (!string.IsNullOrEmpty(finitRectScrewBoltPattern2.Handle))
							{
								list_1.Add(finitRectScrewBoltPattern2.Handle);
							}
							FilerObject[] elems2 = new FilerObject[2] { plate2, filerObject2 };
							finitRectScrewBoltPattern2.Connect(elems2, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					fabricationTransaction.Commit();
					LogHelper.Log("SteelShearBeamColumnService: Hoan tat dung hinh Advance Steel cho lien ket chiu cat.");
				}
				if (bool_0 || filerObject == null || filerObject2 == null)
				{
					try
					{
						using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "HT Shear Beam-Column Place Revit Bolts");
						transaction2.Start();
						FamilySymbol familySymbol = RevitBoltFamilyService.p0mTLMj98Mm(document_0, result3);
						if (familySymbol != null)
						{
							if (steelShearBeamColumnConfig_0.ConnectionType != BeamColumnShearConnectionType.FinPlate)
							{
								if (steelShearBeamColumnConfig_0.ConnectionType == BeamColumnShearConnectionType.ShearEndPlate)
								{
									XYZ xyz_5 = new XYZ(vector3d2.x, vector3d2.y, vector3d2.z);
									double num23 = ((!flag) ? num5 : num4);
									double num24 = steelShearBeamColumnConfig_0.PlateThickness + num23;
									double num25 = (steelShearBeamColumnConfig_0.ExtTop - steelShearBeamColumnConfig_0.ExtBottom) / 2.0;
									Point3d point3d_ = new Point3d(point3d3.x + vector3d4.x * num25, point3d3.y + vector3d4.y * num25, point3d3.z + vector3d4.z * num25);
									foreach (double item15 in list3)
									{
										Point3d point3d7 = Dd8s9UCR4Bj(point3d_, vector3d3, vector3d4, (0.0 - steelShearBeamColumnConfig_0.BoltGauge) / 2.0, item15);
										Point3d point3d8 = Dd8s9UCR4Bj(point3d_, vector3d3, vector3d4, steelShearBeamColumnConfig_0.BoltGauge / 2.0, item15);
										XYZ xyz_6 = new XYZ((point3d7.x - vector3d2.x * steelShearBeamColumnConfig_0.PlateThickness) / 304.8, (point3d7.y - vector3d2.y * steelShearBeamColumnConfig_0.PlateThickness) / 304.8, (point3d7.z - vector3d2.z * steelShearBeamColumnConfig_0.PlateThickness) / 304.8);
										XYZ xyz_7 = new XYZ((point3d8.x - vector3d2.x * steelShearBeamColumnConfig_0.PlateThickness) / 304.8, (point3d8.y - vector3d2.y * steelShearBeamColumnConfig_0.PlateThickness) / 304.8, (point3d8.z - vector3d2.z * steelShearBeamColumnConfig_0.PlateThickness) / 304.8);
										ElementId elementId = RevitBoltFamilyService.KP6TL9kvRAf(document_0, familySymbol, xyz_6, xyz_5, num24, steelShearBeamColumnConfig_0.IsInverted, hostFaceRef, hostFace, null, xYZ8);
										ElementId elementId2 = RevitBoltFamilyService.KP6TL9kvRAf(document_0, familySymbol, xyz_7, xyz_5, num24, steelShearBeamColumnConfig_0.IsInverted, hostFaceRef, hostFace, null, xYZ8);
										if (elementId != null && elementId != ElementId.InvalidElementId)
										{
											list_1.Add($"RevitBolt:{elementId.bqynAg4Pog4()}");
										}
										if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
										{
											list_1.Add($"RevitBolt:{elementId2.bqynAg4Pog4()}");
										}
									}
									LogHelper.Log($"SteelShearBeamColumnService: Da dat {list3.Count * 2} Bu-long End Plate Family Revit voi KC_noi = {num24}mm.");
								}
							}
							else
							{
								XYZ xyz_8 = new XYZ(0.0 - vector3d3.x, 0.0 - vector3d3.y, 0.0 - vector3d3.z);
								double num26 = steelShearBeamColumnConfig_0.PlateThickness + item4;
								double num27 = (steelShearBeamColumnConfig_0.ExtTop - steelShearBeamColumnConfig_0.ExtBottom) / 2.0;
								Point3d point3d_2 = new Point3d(point3d2.x + vector3d2.x * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.x * num27, point3d2.y + vector3d2.y * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.y * num27, point3d2.z + vector3d2.z * (steelShearBeamColumnConfig_0.PlateWidth / 2.0) + vector3d4.z * num27);
								double double_2 = steelShearBeamColumnConfig_0.BoltGauge - steelShearBeamColumnConfig_0.PlateWidth / 2.0;
								foreach (double item16 in list3)
								{
									Point3d point3d9 = Dd8s9UCR4Bj(point3d_2, vector3d2, vector3d4, double_2, item16);
									XYZ xyz_9 = new XYZ((point3d9.x + vector3d3.x * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8, (point3d9.y + vector3d3.y * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8, (point3d9.z + vector3d3.z * (steelShearBeamColumnConfig_0.PlateThickness / 2.0)) / 304.8);
									ElementId elementId3 = RevitBoltFamilyService.KP6TL9kvRAf(document_0, familySymbol, xyz_9, xyz_8, num26, steelShearBeamColumnConfig_0.IsInverted, null, null, null, xYZ4);
									if (elementId3 != null && elementId3 != ElementId.InvalidElementId)
									{
										list_1.Add($"RevitBolt:{elementId3.bqynAg4Pog4()}");
									}
								}
								LogHelper.Log($"SteelShearBeamColumnService: Da dat {list3.Count} Bu-long Fin Plate Family Revit voi KC_noi = {num26}mm.");
							}
						}
						transaction2.Commit();
					}
					catch (Exception ex4)
					{
						LogHelper.WjZndVAcK3k("Loi khi dat Family Bu-long Revit: " + ex4.Message);
					}
				}
				if (flag2)
				{
					try
					{
						using Autodesk.Revit.DB.Transaction transaction3 = new Autodesk.Revit.DB.Transaction(document_0, "HT Shear Beam-Column Beam Cut Geometry");
						FailureHandlingOptions failureHandlingOptions = transaction3.GetFailureHandlingOptions();
						failureHandlingOptions.SetClearAfterRollback(bFlag: true);
						failureHandlingOptions.SetFailuresPreprocessor(new VoidCutterFamilyService.rdBU6yhmaCNiRuWlmQpe());
						transaction3.SetFailureHandlingOptions(failureHandlingOptions);
						transaction3.Start();
						double double_3 = num7 + 50.0;
						double double_4 = num6 + 80.0;
						double double_5 = Math.Max(num15 + 50.0, 100.0);
						if (VoidCutterFamilyService.SCQTLUHE72M(document_0, familyInstance2, xyz_2, xyz_3, xyz_4, double_3, double_4, double_5, out var elementId_) && elementId_ != null && elementId_ != ElementId.InvalidElementId)
						{
							list_1.Add($"RevitVoid:{elementId_.bqynAg4Pog4()}");
							LogHelper.Log($"SteelShearBeamColumnService: Da tao Revit Void Cutter thanh cong cho dam ID {familyInstance2.Id.bqynAg4Pog4()}, Void ID {elementId_.bqynAg4Pog4()}");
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
		catch (Exception ex6)
		{
			LogHelper.dJPnYzDI6v1("Loi nghiem trong khi tao lien ket chiu cat Dam Cot: ", ex6);
			LastErrorMessage = ex6.Message;
			return false;
		}
	}

	public static (double, double, double, double, double, XYZ, XYZ, XYZ) ey9sMY4ZhFu(object object_1, XYZ xyz_0, XYZ xyz_1)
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
			List<Solid> list = IRosMprDGnG((Element)object_1);
			if (list != null && list.Count > 0)
			{
				ONDFDQ3mMOAG8ZPf0W4Z oNDFDQ3mMOAG8ZPf0W4Z = qdPsMz4YOjw(list, xyz_0, xyz_1, transform, 30.0);
				if (oNDFDQ3mMOAG8ZPf0W4Z.IsSolidProbeSuccess)
				{
					num = oNDFDQ3mMOAG8ZPf0W4Z.TotalDepth;
					num2 = oNDFDQ3mMOAG8ZPf0W4Z.FlangeWidth;
					num3 = oNDFDQ3mMOAG8ZPf0W4Z.FlangeThickness;
					num4 = oNDFDQ3mMOAG8ZPf0W4Z.WebThickness;
					item2 = oNDFDQ3mMOAG8ZPf0W4Z.VectorH;
					item3 = oNDFDQ3mMOAG8ZPf0W4Z.VectorB;
					item4 = oNDFDQ3mMOAG8ZPf0W4Z.SectionCentroid;
					flag = true;
					LogHelper.Log($"SteelShearBeamColumnService: Pure Solid 3D Probe thanh cong cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = yVVs9VUXr9Q(object_1, ((FamilyInstance)object_1).Symbol);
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

	public static (double, double, double, double, double, XYZ, XYZ, XYZ) MPIsMdjExQc(object object_1, XYZ xyz_0, XYZ xyz_1)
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
			List<Solid> list = IRosMprDGnG((Element)object_1);
			if (list != null && list.Count > 0)
			{
				ONDFDQ3mMOAG8ZPf0W4Z oNDFDQ3mMOAG8ZPf0W4Z = qdPsMz4YOjw(list, xyz_0, xyz_1, transform, 15.0);
				if (oNDFDQ3mMOAG8ZPf0W4Z.IsSolidProbeSuccess)
				{
					num = oNDFDQ3mMOAG8ZPf0W4Z.TotalDepth;
					num2 = oNDFDQ3mMOAG8ZPf0W4Z.FlangeWidth;
					num3 = oNDFDQ3mMOAG8ZPf0W4Z.FlangeThickness;
					num4 = oNDFDQ3mMOAG8ZPf0W4Z.WebThickness;
					xYZ = oNDFDQ3mMOAG8ZPf0W4Z.VectorH;
					xYZ2 = oNDFDQ3mMOAG8ZPf0W4Z.VectorB;
					xYZ3 = oNDFDQ3mMOAG8ZPf0W4Z.SectionCentroid;
					flag = true;
					LogHelper.Log($"SteelShearBeamColumnService: Pure Solid 3D Probe thanh cong cho column ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}, VectorH={xYZ}, VectorB={xYZ2}, Centroid={xYZ3}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho column ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = yVVs9VUXr9Q(object_1, ((FamilyInstance)object_1).Symbol);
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

	public static List<Solid> IRosMprDGnG(Element element_0)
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
				q3CsMthFbox(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void q3CsMthFbox(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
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
					q3CsMthFbox(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						q3CsMthFbox(symbolGeometry, transform_1, list_0);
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

	public static ONDFDQ3mMOAG8ZPf0W4Z qdPsMz4YOjw(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		ONDFDQ3mMOAG8ZPf0W4Z oNDFDQ3mMOAG8ZPf0W4Z = new ONDFDQ3mMOAG8ZPf0W4Z();
		if (list_0 == null || list_0.Count == 0)
		{
			return oNDFDQ3mMOAG8ZPf0W4Z;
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
				oNDFDQ3mMOAG8ZPf0W4Z.IsSolidProbeSuccess = false;
				return oNDFDQ3mMOAG8ZPf0W4Z;
			}
			oNDFDQ3mMOAG8ZPf0W4Z.TotalDepth = num13;
			oNDFDQ3mMOAG8ZPf0W4Z.FlangeWidth = num14;
			double num15 = (num5 + num6) / 2.0 / 304.8;
			double num16 = (num7 + num8) / 2.0 / 304.8;
			oNDFDQ3mMOAG8ZPf0W4Z.SectionCentroid = xYZ + xYZ4 * num15 + xYZ5 * num16;
			bool flag = num11 >= num12;
			oNDFDQ3mMOAG8ZPf0W4Z.VectorH = ((!flag) ? xYZ5 : xYZ4);
			oNDFDQ3mMOAG8ZPf0W4Z.VectorB = ((!flag) ? xYZ4 : xYZ5);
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
			oNDFDQ3mMOAG8ZPf0W4Z.WebThickness = num23;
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
			oNDFDQ3mMOAG8ZPf0W4Z.FlangeThickness = (num26 + num27) / 2.0;
			oNDFDQ3mMOAG8ZPf0W4Z.IsSolidProbeSuccess = true;
			return oNDFDQ3mMOAG8ZPf0W4Z;
		}
		oNDFDQ3mMOAG8ZPf0W4Z.IsSolidProbeSuccess = false;
		return oNDFDQ3mMOAG8ZPf0W4Z;
	}

	private static (double, double, double, double, double) yVVs9VUXr9Q(object object_1, Element element_0)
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
			double? num = gw7s9Hin4ax(element_0, string_);
			double? num2 = gw7s9Hin4ax(element_0, string_2);
			double? num3 = gw7s9Hin4ax(element_0, string_3);
			double? num4 = gw7s9Hin4ax(element_0, string_4);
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

	private static FilerObject? SgVs9nG9hJY(Autodesk.Revit.DB.Document document_0, Reference reference_0)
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

	private static XYZ X7Ps9sMlsOQ(Element element_0)
	{
		if (element_0.Location is LocationPoint locationPoint)
		{
			return locationPoint.Point;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return XYZ.Zero;
		}
		return (boundingBoxXYZ.Max + boundingBoxXYZ.Min) / 2.0;
	}

	private static double? gw7s9Hin4ax(Element element_0, string[] string_1)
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

	private static Point3d Dd8s9UCR4Bj(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	public static List<double> UMKs9LKra05(string string_1)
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

	public static (PlanarFace?, Reference?, XYZ, XYZ) d24s9CJ17CO(Element element_0, XYZ xyz_0, XYZ xyz_1, bool bool_0)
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
			PlanarFace Lst3mDmnWaP = null;
			Reference PeP3mbbMD8X = null;
			double akn3mRpeUyb = 0.5;
			double Hdg3mJptJD0 = double.MaxValue;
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
								wixs9ixnrBN(face, geometryInstance);
							}
						}
					}
					if (!(Lst3mDmnWaP == null))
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
							wixs9ixnrBN(face2, geometryInstance);
						}
					}
					continue;
				}
				foreach (Face face3 in solid.Faces)
				{
					wixs9ixnrBN(face3, null);
				}
			}
			if (Lst3mDmnWaP != null)
			{
				XYZ xYZ = Lst3mDmnWaP.FaceNormal.Normalize();
				double num = xyz_1.DotProduct(xYZ);
				XYZ item = xyz_0;
				if (Math.Abs(num) > 0.0001)
				{
					double num2 = (Lst3mDmnWaP.Origin - xyz_0).DotProduct(xYZ) / num;
					item = xyz_0 + num2 * xyz_1;
				}
				return (Lst3mDmnWaP, PeP3mbbMD8X, xYZ, item);
			}
			void wixs9ixnrBN(object object_1, GeometryInstance? gInst)
			{
				if (object_1 is PlanarFace planarFace)
				{
					XYZ xYZ2 = planarFace.FaceNormal.Normalize();
					if (!(xYZ2.DotProduct(xyz_1) <= akn3mRpeUyb))
					{
						XYZ origin = planarFace.Origin;
						double num3 = Math.Abs((xyz_0 - origin).DotProduct(xYZ2));
						if (num3 < Hdg3mJptJD0)
						{
							Hdg3mJptJD0 = num3;
							Lst3mDmnWaP = planarFace;
							PeP3mbbMD8X = planarFace.Reference;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Khong the tim Column Face tu Solid: " + ex.Message);
		}
		return (null, null, XYZ.Zero, XYZ.Zero);
	}

	static SteelShearBeamColumnService()
	{
		tWds9e8VckM = "";
	}

	internal static bool baXb3JwL7ltN2uCUgL9M()
	{
		return PqMujYwL1I9E2ieH7Mj1 == null;
	}
}
