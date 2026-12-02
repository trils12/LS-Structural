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
using Autodesk.Revit.DB.Structure.StructuralSections;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SteelFrontPlateSpliceService
{
	public class CVHdo03xO2g7ZnWPRN0N
	{
		[CompilerGenerated]
		private bool bs63xqkU4x6;

		[CompilerGenerated]
		private double gEc3xgpp64c = 300.0;

		[CompilerGenerated]
		private double EUe3xa9KNmU = 200.0;

		[CompilerGenerated]
		private double FDx3xKZyZuW = 8.0;

		[CompilerGenerated]
		private double ByY3xElr9mc = 12.0;

		internal static object c5x19grqs8eEFbQfVlDs;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return bs63xqkU4x6;
			}
			[CompilerGenerated]
			set
			{
				bs63xqkU4x6 = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return gEc3xgpp64c;
			}
			[CompilerGenerated]
			set
			{
				gEc3xgpp64c = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return EUe3xa9KNmU;
			}
			[CompilerGenerated]
			set
			{
				EUe3xa9KNmU = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return FDx3xKZyZuW;
			}
			[CompilerGenerated]
			set
			{
				FDx3xKZyZuW = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return ByY3xElr9mc;
			}
			[CompilerGenerated]
			set
			{
				ByY3xElr9mc = value;
			}
		}

		internal static bool htaZGHrqH81JHnhZhxrV()
		{
			return c5x19grqs8eEFbQfVlDs == null;
		}
	}

	[CompilerGenerated]
	private static string GqxsMctaLx8;

	private static object B4eSiiwL2Bdq3WeH1XZD;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return GqxsMctaLx8;
		}
		[CompilerGenerated]
		set
		{
			GqxsMctaLx8 = value;
		}
	}

	public static bool PpbslYqgRwT(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0, List<string> list_0, out List<string> list_1)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		try
		{
			LogHelper.Log("SteelFrontPlateSpliceService: Bat dau tao lien ket");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			if (list_0 != null && list_0.Count > 0)
			{
				LogHelper.Log($"SteelFrontPlateSpliceService: Bat dau xoa {list_0.Count} doi tuong cu...");
				List<ElementId> list = new List<ElementId>();
				foreach (string item3 in list_0)
				{
					if (!string.IsNullOrEmpty(item3) && item3.StartsWith("RevitVoid:") && long.TryParse(item3.Substring(10), out var result))
					{
						list.Add(ElementIdCompat.KSInAEUoaV8((int)result));
					}
				}
				if (list.Count > 0)
				{
					try
					{
						using Autodesk.Revit.DB.Transaction transaction = new Autodesk.Revit.DB.Transaction(document_0, "Delete Old Splice Void Cutters");
						transaction.Start();
						foreach (ElementId item4 in list)
						{
							if (document_0.GetElement(item4) != null)
							{
								document_0.Delete(item4);
							}
						}
						transaction.Commit();
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa Revit Void cu: " + ex.Message);
					}
				}
			}
			List<Solid> solids = LqPsMxU1lgo(familyInstance);
			List<Solid> solids2 = LqPsMxU1lgo(familyInstance2);
			bool flag = Xp0sMCEX95t(familyInstance, solids, out var xyz_, out var xyz_2, out var _, out var _);
			bool flag2 = Xp0sMCEX95t(familyInstance2, solids2, out var xyz_4, out var xyz_5, out var _, out var _);
			if (!flag || !flag2)
			{
				LastErrorMessage = "Khong the xac dinh truc hinh hoc cua cac dam duoc chon.";
				return false;
			}
			XYZ xYZ = iinsMHZqLEM(xyz_, xyz_2, xyz_4, xyz_5);
			XYZ xYZ2 = ((xyz_.DistanceTo(xYZ) >= xyz_2.DistanceTo(xYZ)) ? xyz_2 : xyz_);
			XYZ xYZ3 = ((xYZ2 != xyz_) ? xyz_ : xyz_2);
			int end = ((xYZ2 != xyz_) ? 1 : 0);
			XYZ xYZ4 = ((xyz_4.DistanceTo(xYZ) >= xyz_5.DistanceTo(xYZ)) ? xyz_5 : xyz_4);
			XYZ xYZ5 = ((xYZ4 != xyz_4) ? xyz_4 : xyz_5);
			int end2 = ((xYZ4 != xyz_4) ? 1 : 0);
			try
			{
				if (familyInstance.Location is LocationCurve && familyInstance2.Location is LocationCurve)
				{
					using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "Disallow Join At Ends");
					transaction2.Start();
					StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, end);
					StructuralFramingUtils.DisallowJoinAtEnd(familyInstance2, end2);
					transaction2.Commit();
				}
			}
			catch (Exception ex2)
			{
				LogHelper.WjZndVAcK3k("Khong the Disallow Join: " + ex2.Message);
			}
			XYZ xYZ6 = (xYZ3 - xYZ2).Normalize();
			XYZ xYZ7 = (xYZ5 - xYZ4).Normalize();
			var (num, num2, value, num3, _) = dq2sM9lwAH5(familyInstance, xYZ2, xYZ6);
			var (num4, num5, value2, num6, _) = dq2sM9lwAH5(familyInstance2, xYZ4, xYZ7);
			LogHelper.Log($"SteelFrontPlateSpliceService: Beam1: {num}x{num2}x{value}x{num3}, Beam2: {num4}x{num5}x{value2}x{num6}");
			FilerObject filerObject = iv1sldFCKEo(document_0, new Reference(familyInstance));
			FilerObject filerObject2 = iv1sldFCKEo(document_0, new Reference(familyInstance2));
			if (filerObject == null || filerObject2 == null)
			{
				LogHelper.WjZndVAcK3k("Mot hoac ca hai dam la dam to hop / khong co Steel Fabrication FilerObject. He thong se dung Plate, Bolts, Welds, Stiffeners va Void Cutter doc lap.");
			}
			XYZ xYZ8 = -xYZ6;
			if (!(steelFrontPlateSpliceConfig_0.Orientation == "perpendicular"))
			{
				if (!(steelFrontPlateSpliceConfig_0.Orientation == "perpendicular to beam 2"))
				{
					if (!(steelFrontPlateSpliceConfig_0.Orientation == "bisector"))
					{
						if (steelFrontPlateSpliceConfig_0.Orientation == "vertical")
						{
							XYZ xYZ9 = -xYZ6 + xYZ7;
							XYZ xYZ10 = new XYZ(xYZ9.X, xYZ9.Y, 0.0);
							xYZ8 = ((!(xYZ10.GetLength() <= 1E-05)) ? xYZ10.Normalize() : (-xYZ6));
						}
					}
					else
					{
						XYZ xYZ11 = -xYZ6 + xYZ7;
						xYZ8 = ((!(xYZ11.GetLength() <= 1E-05)) ? xYZ11.Normalize() : (-xYZ6));
					}
				}
				else
				{
					xYZ8 = xYZ7;
				}
			}
			else
			{
				xYZ8 = -xYZ6;
			}
			if (!(Math.Abs(steelFrontPlateSpliceConfig_0.CorrectionAngle) <= 0.001))
			{
				double angle = steelFrontPlateSpliceConfig_0.CorrectionAngle * Math.PI / 180.0;
				xYZ8 = Transform.CreateRotation(XYZ.BasisZ, angle).OfVector(xYZ8).Normalize();
			}
			XYZ xYZ12 = new XYZ(0.0, 0.0, 1.0);
			if (!(Math.Abs(xYZ8.Z) <= 0.999))
			{
				xYZ12 = new XYZ(0.0, 1.0, 0.0);
			}
			XYZ xYZ13 = xYZ12.CrossProduct(xYZ8).Normalize();
			XYZ xYZ14 = xYZ8.CrossProduct(xYZ13).Normalize();
			if (Math.Abs(xYZ14.Z) <= 1E-05)
			{
				if (!(xYZ14.Y >= 0.0))
				{
					xYZ14 = -xYZ14;
					xYZ13 = -xYZ13;
				}
			}
			else if (xYZ14.Z < 0.0)
			{
				xYZ14 = -xYZ14;
				xYZ13 = -xYZ13;
			}
			UyisMns2XYS(solids, xYZ, xYZ14, xYZ8, num, out var double_3, out var double_4);
			UyisMns2XYS(solids2, xYZ, xYZ14, xYZ8, num4, out var double_5, out var double_6);
			double num7 = Math.Max(double_4, double_6);
			double num8 = Math.Min(double_3, double_5);
			double num9 = num7 - num8;
			if (!(num9 >= 50.0))
			{
				num9 = Math.Max(num, num4);
			}
			LogHelper.Log($"SteelFrontPlateSpliceService: zMin1={double_3:F1}, zMax1={double_4:F1}, zMin2={double_5:F1}, zMax2={double_6:F1}, zTop={num7:F1}, zBot={num8:F1}, h_cut={num9:F1}");
			Vector3d vector3d = new Vector3d(xYZ13.X, xYZ13.Y, xYZ13.Z);
			Vector3d vector3d2 = new Vector3d(xYZ14.X, xYZ14.Y, xYZ14.Z);
			Curve curve = (familyInstance.Location as LocationCurve)?.Curve;
			Curve curve2 = (familyInstance2.Location as LocationCurve)?.Curve;
			cQ9sMeWQY7T(familyInstance, curve, xYZ, num);
			cQ9sMeWQY7T(familyInstance2, curve2, xYZ, num4);
			double num10 = SwgsMiouAJE(familyInstance, num2);
			double num11 = SwgsMiouAJE(familyInstance2, num5);
			double num12 = (num10 + num11) / 2.0;
			xYZ += num12 / 304.8 * xYZ13;
			Vector3d vector3d3 = new Vector3d(xYZ8.X, xYZ8.Y, xYZ8.Z);
			double num13 = steelFrontPlateSpliceConfig_0.PlateWidth;
			double num14 = steelFrontPlateSpliceConfig_0.PlateWidth;
			double num15 = steelFrontPlateSpliceConfig_0.PlateHeight;
			double num16 = steelFrontPlateSpliceConfig_0.PlateHeight;
			double num17 = (num7 + num8) / 2.0;
			if (!(steelFrontPlateSpliceConfig_0.PlateDimensionsType == "Projection"))
			{
				if (steelFrontPlateSpliceConfig_0.AlignmentMode == "TopFlange")
				{
					num17 = num7 - num15 / 2.0;
				}
				else
				{
					num17 = ((steelFrontPlateSpliceConfig_0.AlignmentMode == "BottomFlange") ? (num8 + num15 / 2.0) : ((num7 + num8) / 2.0));
				}
			}
			else
			{
				num13 = Math.Max(num2, num5) + steelFrontPlateSpliceConfig_0.ProjectionLeft + steelFrontPlateSpliceConfig_0.ProjectionRight;
				num14 = num13;
				num15 = num9 + steelFrontPlateSpliceConfig_0.ProjectionTop + steelFrontPlateSpliceConfig_0.ProjectionBottom;
				num16 = num15;
				num17 = (num7 + num8) / 2.0 + (steelFrontPlateSpliceConfig_0.ProjectionTop - steelFrontPlateSpliceConfig_0.ProjectionBottom) / 2.0;
			}
			double num18 = steelFrontPlateSpliceConfig_0.Clearance / 2.0;
			double num19 = num18 + steelFrontPlateSpliceConfig_0.PlateThickness;
			double num20 = num19 / 304.8;
			XYZ xYZ15 = xYZ - xYZ8 * num20;
			XYZ xYZ16 = xYZ + xYZ8 * num20;
			using (FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Mat Bich Doi Dau Dam"))
			{
				if (list_0 != null && list_0.Count > 0)
				{
					foreach (string item5 in list_0)
					{
						try
						{
							if (!string.IsNullOrEmpty(item5) && !item5.StartsWith("RevitVoid:"))
							{
								FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item5);
								if (filerObjectByHandle != null)
								{
									filerObjectByHandle.DelFromDb();
									filerObjectByHandle.Dispose();
								}
							}
						}
						catch (Exception ex3)
						{
							LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item5 + ": " + ex3.Message);
						}
					}
				}
				Point3d p = new Point3d(xYZ15.X * 304.8, xYZ15.Y * 304.8, xYZ15.Z * 304.8);
				AtomicElement atomicElement = filerObject as AtomicElement;
				if (atomicElement != null)
				{
					BeamShortening beamShortening = new BeamShortening();
					atomicElement.AddFeature(beamShortening);
					beamShortening.Set(p, vector3d3);
					if (!string.IsNullOrEmpty(beamShortening.Handle))
					{
						list_1.Add(beamShortening.Handle);
					}
				}
				Point3d p2 = new Point3d(xYZ16.X * 304.8, xYZ16.Y * 304.8, xYZ16.Z * 304.8);
				AtomicElement atomicElement2 = filerObject2 as AtomicElement;
				if (atomicElement2 != null)
				{
					BeamShortening beamShortening2 = new BeamShortening();
					atomicElement2.AddFeature(beamShortening2);
					beamShortening2.Set(p2, -vector3d3);
					if (!string.IsNullOrEmpty(beamShortening2.Handle))
					{
						list_1.Add(beamShortening2.Handle);
					}
				}
				double plateThickness = steelFrontPlateSpliceConfig_0.PlateThickness;
				double num21 = (num18 + plateThickness / 2.0) / 304.8;
				XYZ xYZ17 = xYZ - xYZ8 * num21 + num17 / 304.8 * xYZ14;
				Point3d point3d_ = new Point3d(xYZ17.X * 304.8, xYZ17.Y * 304.8, xYZ17.Z * 304.8);
				double double_7 = 0.0;
				if (steelFrontPlateSpliceConfig_0.PlateDimensionsType == "Projection")
				{
					double_7 = (steelFrontPlateSpliceConfig_0.ProjectionRight - steelFrontPlateSpliceConfig_0.ProjectionLeft) / 2.0;
				}
				point3d_ = uLDslzfjtFy(point3d_, vector3d, vector3d2, double_7, 0.0);
				List<Point3d> list2 = new List<Point3d>
				{
					uLDslzfjtFy(point3d_, vector3d, vector3d2, (0.0 - num13) / 2.0, num15 / 2.0),
					uLDslzfjtFy(point3d_, vector3d, vector3d2, num13 / 2.0, num15 / 2.0),
					uLDslzfjtFy(point3d_, vector3d, vector3d2, num13 / 2.0, (0.0 - num15) / 2.0),
					uLDslzfjtFy(point3d_, vector3d, vector3d2, (0.0 - num13) / 2.0, (0.0 - num15) / 2.0)
				};
				Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_, vector3d, vector3d2), list2.ToArray());
				plate.Thickness = plateThickness;
				plate.Portioning = 0.5;
				plate.WriteToDb();
				if (!string.IsNullOrEmpty(plate.Handle))
				{
					list_1.Add(plate.Handle);
				}
				XYZ xYZ18 = xYZ + xYZ8 * num21 + num17 / 304.8 * xYZ14;
				Point3d point3d_2 = new Point3d(xYZ18.X * 304.8, xYZ18.Y * 304.8, xYZ18.Z * 304.8);
				double double_8 = 0.0;
				if (steelFrontPlateSpliceConfig_0.PlateDimensionsType == "Projection")
				{
					double_8 = (steelFrontPlateSpliceConfig_0.ProjectionRight - steelFrontPlateSpliceConfig_0.ProjectionLeft) / 2.0;
				}
				point3d_2 = uLDslzfjtFy(point3d_2, vector3d, vector3d2, double_8, 0.0);
				List<Point3d> list3 = new List<Point3d>
				{
					uLDslzfjtFy(point3d_2, vector3d, vector3d2, (0.0 - num14) / 2.0, num16 / 2.0),
					uLDslzfjtFy(point3d_2, vector3d, vector3d2, num14 / 2.0, num16 / 2.0),
					uLDslzfjtFy(point3d_2, vector3d, vector3d2, num14 / 2.0, (0.0 - num16) / 2.0),
					uLDslzfjtFy(point3d_2, vector3d, vector3d2, (0.0 - num14) / 2.0, (0.0 - num16) / 2.0)
				};
				Plate plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_2, vector3d, vector3d2), list3.ToArray());
				plate2.Thickness = plateThickness;
				plate2.Portioning = 0.5;
				plate2.WriteToDb();
				if (!string.IsNullOrEmpty(plate2.Handle))
				{
					list_1.Add(plate2.Handle);
				}
				string text = steelFrontPlateSpliceConfig_0.BoltType;
				if (!(steelFrontPlateSpliceConfig_0.BoltType == "DIN 7990"))
				{
					if (!(steelFrontPlateSpliceConfig_0.BoltType == "ISO 4014"))
					{
						if (!(steelFrontPlateSpliceConfig_0.BoltType == "Anchor"))
						{
							if (steelFrontPlateSpliceConfig_0.BoltType == "AnchorM")
							{
								text = "Anchors L - PN";
							}
						}
						else
						{
							text = "US Hooked Anchors";
						}
					}
					else
					{
						text = "4014";
					}
				}
				else
				{
					text = "7990";
				}
				string grade = steelFrontPlateSpliceConfig_0.BoltGrade;
				string boltAssembly = steelFrontPlateSpliceConfig_0.BoltAssembly;
				switch (text)
				{
				case "ASTM A325":
				case "ASTM A490":
					grade = "10.9";
					boltAssembly = "Mu2S";
					break;
				case "7990":
					grade = ((!(steelFrontPlateSpliceConfig_0.BoltGrade == "8.8") && !(steelFrontPlateSpliceConfig_0.BoltGrade == "10.9") && !(steelFrontPlateSpliceConfig_0.BoltGrade == "10.9S")) ? "4.6" : "5.6");
					boltAssembly = "MuS";
					break;
				case "4014":
					grade = ((!(steelFrontPlateSpliceConfig_0.BoltGrade == "8.8") && !(steelFrontPlateSpliceConfig_0.BoltGrade == "10.9") && !(steelFrontPlateSpliceConfig_0.BoltGrade == "10.9S")) ? "4.6" : "8.8");
					boltAssembly = "MuS";
					break;
				}
				double result2 = 20.0;
				if (!steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("3/4"))
				{
					if (!steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("5/8"))
					{
						if (!steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("7/8"))
						{
							if (steelFrontPlateSpliceConfig_0.BoltDiameter.StartsWith("M") || steelFrontPlateSpliceConfig_0.BoltDiameter.StartsWith("m"))
							{
								double.TryParse(steelFrontPlateSpliceConfig_0.BoltDiameter.Substring(1), out result2);
							}
						}
						else
						{
							result2 = 22.225;
						}
					}
					else
					{
						result2 = 15.875;
					}
				}
				else
				{
					result2 = 19.05;
				}
				List<double> list4 = NlYsMsEFCZA(num7, num8, steelFrontPlateSpliceConfig_0);
				List<double> list5 = new List<double>();
				double boltGauge = steelFrontPlateSpliceConfig_0.BoltGauge;
				double boltIntermediate = steelFrontPlateSpliceConfig_0.BoltIntermediate;
				for (int i = 0; i < steelFrontPlateSpliceConfig_0.BoltNumPerSide; i++)
				{
					double item = boltGauge / 2.0 + (double)i * boltIntermediate;
					double item2 = (0.0 - boltGauge) / 2.0 - (double)i * boltIntermediate;
					list5.Add(item);
					list5.Add(item2);
				}
				list5 = list5.Distinct().ToList();
				foreach (double item6 in list5)
				{
					foreach (double item7 in list4)
					{
						XYZ xYZ19 = xYZ + item6 / 304.8 * xYZ13 + item7 / 304.8 * xYZ14;
						Point3d point3d = new Point3d(xYZ19.X * 304.8, xYZ19.Y * 304.8, xYZ19.Z * 304.8);
						FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(point3d, point3d, vector3d, vector3d2);
						finitRectScrewBoltPattern.Nx = 1;
						finitRectScrewBoltPattern.Ny = 1;
						finitRectScrewBoltPattern.Dx = 0.0;
						finitRectScrewBoltPattern.Dy = 0.0;
						finitRectScrewBoltPattern.Standard = text;
						finitRectScrewBoltPattern.Grade = grade;
						finitRectScrewBoltPattern.ScrewDiameter = result2;
						finitRectScrewBoltPattern.BoltAssembly = boltAssembly;
						finitRectScrewBoltPattern.IsInverted = steelFrontPlateSpliceConfig_0.IsInverted;
						finitRectScrewBoltPattern.WriteToDb();
						if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
						{
							list_1.Add(finitRectScrewBoltPattern.Handle);
						}
						finitRectScrewBoltPattern.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kInShop);
					}
				}
				WeldPoint weldPoint = new WeldPoint(new Point3d(point3d_.x, point3d_.y, point3d_.z), vector3d, vector3d2);
				weldPoint.Thickness = steelFrontPlateSpliceConfig_0.WeldThicknessWeb;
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
				WeldPoint weldPoint2 = new WeldPoint(new Point3d(point3d_2.x, point3d_2.y, point3d_2.z), vector3d, vector3d2);
				weldPoint2.Thickness = steelFrontPlateSpliceConfig_0.WeldThicknessWeb;
				weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
				if (!(filerObject2 != null))
				{
					weldPoint2.Connect(new FilerObject[1] { plate2 }, AtomicElement.eAssemblyLocation.kInShop);
				}
				else
				{
					weldPoint2.Connect(new FilerObject[2] { plate2, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
				}
				weldPoint2.WriteToDb();
				if (!string.IsNullOrEmpty(weldPoint2.Handle))
				{
					list_1.Add(weldPoint2.Handle);
				}
				XYZ xYZ20 = eD8sMNrfa2j(solids, xYZ6, xYZ13, xYZ14, bool_0: true);
				XYZ xYZ21 = eD8sMNrfa2j(solids, xYZ6, xYZ13, xYZ14, bool_0: false);
				XYZ xYZ22 = eD8sMNrfa2j(solids2, xYZ7, xYZ13, xYZ14, bool_0: true);
				XYZ xYZ23 = eD8sMNrfa2j(solids2, xYZ7, xYZ13, xYZ14, bool_0: false);
				Vector3d vector3d_ = new Vector3d(xYZ20.X, xYZ20.Y, xYZ20.Z);
				Vector3d vector3d_2 = new Vector3d(xYZ21.X, xYZ21.Y, xYZ21.Z);
				Vector3d vector3d_3 = new Vector3d(xYZ22.X, xYZ22.Y, xYZ22.Z);
				Vector3d vector3d_4 = new Vector3d(xYZ23.X, xYZ23.Y, xYZ23.Z);
				if (steelFrontPlateSpliceConfig_0.StiffenerTopEnabled)
				{
					double stiffenerTopHeight = steelFrontPlateSpliceConfig_0.StiffenerTopHeight;
					double stiffenerTopLength = steelFrontPlateSpliceConfig_0.StiffenerTopLength;
					double stiffenerTopThickness = steelFrontPlateSpliceConfig_0.StiffenerTopThickness;
					double weldThicknessFlange = steelFrontPlateSpliceConfig_0.WeldThicknessFlange;
					try
					{
						XYZ xYZ24 = xYZ15 + double_4 / 304.8 * xYZ14;
						Point3d point3d2 = new Point3d(xYZ24.X * 304.8, xYZ24.Y * 304.8, xYZ24.Z * 304.8);
						Point3d point3d3 = uLDslzfjtFy(point3d2, vector3d, vector3d2, 0.0, stiffenerTopHeight);
						Point3d point3d4 = uLDslzfjtFy(point3d2, vector3d, vector3d_, 0.0, stiffenerTopLength);
						Autodesk.AdvanceSteel.Geometry.Plane plane = new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, -vector3d3, vector3d2);
						Plate plate3;
						Point3d point3d_3;
						Point3d point3d_4;
						if (steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer <= 0.0)
						{
							plate3 = new Plate(plane, new Point3d[3] { point3d2, point3d3, point3d4 });
							point3d_3 = new Point3d((point3d2.x + point3d3.x) / 2.0, (point3d2.y + point3d3.y) / 2.0, (point3d2.z + point3d3.z) / 2.0);
							point3d_4 = new Point3d((point3d2.x + point3d4.x) / 2.0, (point3d2.y + point3d4.y) / 2.0, (point3d2.z + point3d4.z) / 2.0);
						}
						else
						{
							Point3d point3d5 = uLDslzfjtFy(point3d2, vector3d, vector3d2, 0.0, steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer);
							Point3d point3d6 = uLDslzfjtFy(point3d2, vector3d, vector3d_, 0.0, steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer);
							plate3 = new Plate(plane, new Point3d[4] { point3d5, point3d3, point3d4, point3d6 });
							point3d_3 = new Point3d((point3d5.x + point3d3.x) / 2.0, (point3d5.y + point3d3.y) / 2.0, (point3d5.z + point3d3.z) / 2.0);
							point3d_4 = new Point3d((point3d6.x + point3d4.x) / 2.0, (point3d6.y + point3d4.y) / 2.0, (point3d6.z + point3d4.z) / 2.0);
						}
						plate3.Thickness = stiffenerTopThickness;
						plate3.Portioning = 0.5;
						plate3.WriteToDb();
						if (!string.IsNullOrEmpty(plate3.Handle))
						{
							list_1.Add(plate3.Handle);
							n5BsMMZ0ON1(point3d_3, vector3d, vector3d2, weldThicknessFlange, plate3, plate, list_1);
							n5BsMMZ0ON1(point3d_4, vector3d, vector3d_, weldThicknessFlange, plate3, filerObject, list_1);
						}
					}
					catch (Exception ex4)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao top stiffener cho Beam 1: ", ex4);
					}
					try
					{
						XYZ xYZ25 = xYZ16 + double_6 / 304.8 * xYZ14;
						Point3d point3d7 = new Point3d(xYZ25.X * 304.8, xYZ25.Y * 304.8, xYZ25.Z * 304.8);
						Point3d point3d8 = uLDslzfjtFy(point3d7, vector3d, vector3d2, 0.0, stiffenerTopHeight);
						Point3d point3d9 = uLDslzfjtFy(point3d7, vector3d, vector3d_3, 0.0, stiffenerTopLength);
						Autodesk.AdvanceSteel.Geometry.Plane plane2 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d7, vector3d3, vector3d2);
						Plate plate4;
						Point3d point3d_5;
						Point3d point3d_6;
						if (steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer <= 0.0)
						{
							plate4 = new Plate(plane2, new Point3d[3] { point3d7, point3d8, point3d9 });
							point3d_5 = new Point3d((point3d7.x + point3d8.x) / 2.0, (point3d7.y + point3d8.y) / 2.0, (point3d7.z + point3d8.z) / 2.0);
							point3d_6 = new Point3d((point3d7.x + point3d9.x) / 2.0, (point3d7.y + point3d9.y) / 2.0, (point3d7.z + point3d9.z) / 2.0);
						}
						else
						{
							Point3d point3d10 = uLDslzfjtFy(point3d7, vector3d, vector3d2, 0.0, steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer);
							Point3d point3d11 = uLDslzfjtFy(point3d7, vector3d, vector3d_3, 0.0, steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer);
							plate4 = new Plate(plane2, new Point3d[4] { point3d10, point3d8, point3d9, point3d11 });
							point3d_5 = new Point3d((point3d10.x + point3d8.x) / 2.0, (point3d10.y + point3d8.y) / 2.0, (point3d10.z + point3d8.z) / 2.0);
							point3d_6 = new Point3d((point3d11.x + point3d9.x) / 2.0, (point3d11.y + point3d9.y) / 2.0, (point3d11.z + point3d9.z) / 2.0);
						}
						plate4.Thickness = stiffenerTopThickness;
						plate4.Portioning = 0.5;
						plate4.WriteToDb();
						if (!string.IsNullOrEmpty(plate4.Handle))
						{
							list_1.Add(plate4.Handle);
							n5BsMMZ0ON1(point3d_5, vector3d, vector3d2, weldThicknessFlange, plate4, plate2, list_1);
							n5BsMMZ0ON1(point3d_6, vector3d, vector3d_3, weldThicknessFlange, plate4, filerObject2, list_1);
						}
					}
					catch (Exception ex5)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao top stiffener cho Beam 2: ", ex5);
					}
				}
				if (steelFrontPlateSpliceConfig_0.StiffenerBottomEnabled)
				{
					double stiffenerBottomHeight = steelFrontPlateSpliceConfig_0.StiffenerBottomHeight;
					double stiffenerBottomLength = steelFrontPlateSpliceConfig_0.StiffenerBottomLength;
					double stiffenerBottomThickness = steelFrontPlateSpliceConfig_0.StiffenerBottomThickness;
					double weldThicknessFlange2 = steelFrontPlateSpliceConfig_0.WeldThicknessFlange;
					try
					{
						XYZ xYZ26 = xYZ15 + double_3 / 304.8 * xYZ14;
						Point3d point3d12 = new Point3d(xYZ26.X * 304.8, xYZ26.Y * 304.8, xYZ26.Z * 304.8);
						Point3d point3d13 = uLDslzfjtFy(point3d12, vector3d, vector3d2, 0.0, 0.0 - stiffenerBottomHeight);
						Point3d point3d14 = uLDslzfjtFy(point3d12, vector3d, vector3d_2, 0.0, stiffenerBottomLength);
						Autodesk.AdvanceSteel.Geometry.Plane plane3 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d12, -vector3d3, vector3d2);
						Plate plate5;
						Point3d point3d_7;
						Point3d point3d_8;
						if (steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer <= 0.0)
						{
							plate5 = new Plate(plane3, new Point3d[3] { point3d12, point3d13, point3d14 });
							point3d_7 = new Point3d((point3d12.x + point3d13.x) / 2.0, (point3d12.y + point3d13.y) / 2.0, (point3d12.z + point3d13.z) / 2.0);
							point3d_8 = new Point3d((point3d12.x + point3d14.x) / 2.0, (point3d12.y + point3d14.y) / 2.0, (point3d12.z + point3d14.z) / 2.0);
						}
						else
						{
							Point3d point3d15 = uLDslzfjtFy(point3d12, vector3d, vector3d2, 0.0, 0.0 - steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer);
							Point3d point3d16 = uLDslzfjtFy(point3d12, vector3d, vector3d_2, 0.0, steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer);
							plate5 = new Plate(plane3, new Point3d[4] { point3d15, point3d13, point3d14, point3d16 });
							point3d_7 = new Point3d((point3d15.x + point3d13.x) / 2.0, (point3d15.y + point3d13.y) / 2.0, (point3d15.z + point3d13.z) / 2.0);
							point3d_8 = new Point3d((point3d16.x + point3d14.x) / 2.0, (point3d16.y + point3d14.y) / 2.0, (point3d16.z + point3d14.z) / 2.0);
						}
						plate5.Thickness = stiffenerBottomThickness;
						plate5.Portioning = 0.5;
						plate5.WriteToDb();
						if (!string.IsNullOrEmpty(plate5.Handle))
						{
							list_1.Add(plate5.Handle);
							n5BsMMZ0ON1(point3d_7, vector3d, vector3d2, weldThicknessFlange2, plate5, plate, list_1);
							n5BsMMZ0ON1(point3d_8, vector3d, vector3d_2, weldThicknessFlange2, plate5, filerObject, list_1);
						}
					}
					catch (Exception ex6)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao bottom stiffener cho Beam 1: ", ex6);
					}
					try
					{
						XYZ xYZ27 = xYZ16 + double_5 / 304.8 * xYZ14;
						Point3d point3d17 = new Point3d(xYZ27.X * 304.8, xYZ27.Y * 304.8, xYZ27.Z * 304.8);
						Point3d point3d18 = uLDslzfjtFy(point3d17, vector3d, vector3d2, 0.0, 0.0 - stiffenerBottomHeight);
						Point3d point3d19 = uLDslzfjtFy(point3d17, vector3d, vector3d_4, 0.0, stiffenerBottomLength);
						Autodesk.AdvanceSteel.Geometry.Plane plane4 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d17, vector3d3, vector3d2);
						Plate plate6;
						Point3d point3d_9;
						Point3d point3d_10;
						if (steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer <= 0.0)
						{
							plate6 = new Plate(plane4, new Point3d[3] { point3d17, point3d18, point3d19 });
							point3d_9 = new Point3d((point3d17.x + point3d18.x) / 2.0, (point3d17.y + point3d18.y) / 2.0, (point3d17.z + point3d18.z) / 2.0);
							point3d_10 = new Point3d((point3d17.x + point3d19.x) / 2.0, (point3d17.y + point3d19.y) / 2.0, (point3d17.z + point3d19.z) / 2.0);
						}
						else
						{
							Point3d point3d20 = uLDslzfjtFy(point3d17, vector3d, vector3d2, 0.0, 0.0 - steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer);
							Point3d point3d21 = uLDslzfjtFy(point3d17, vector3d, vector3d_4, 0.0, steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer);
							plate6 = new Plate(plane4, new Point3d[4] { point3d20, point3d18, point3d19, point3d21 });
							point3d_9 = new Point3d((point3d20.x + point3d18.x) / 2.0, (point3d20.y + point3d18.y) / 2.0, (point3d20.z + point3d18.z) / 2.0);
							point3d_10 = new Point3d((point3d21.x + point3d19.x) / 2.0, (point3d21.y + point3d19.y) / 2.0, (point3d21.z + point3d19.z) / 2.0);
						}
						plate6.Thickness = stiffenerBottomThickness;
						plate6.Portioning = 0.5;
						plate6.WriteToDb();
						if (!string.IsNullOrEmpty(plate6.Handle))
						{
							list_1.Add(plate6.Handle);
							n5BsMMZ0ON1(point3d_9, vector3d, vector3d2, weldThicknessFlange2, plate6, plate2, list_1);
							n5BsMMZ0ON1(point3d_10, vector3d, vector3d_4, weldThicknessFlange2, plate6, filerObject2, list_1);
						}
					}
					catch (Exception ex7)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao bottom stiffener cho Beam 2: ", ex7);
					}
				}
				if (steelFrontPlateSpliceConfig_0.StiffenerWebEnabled)
				{
					double stiffenerWebLength = steelFrontPlateSpliceConfig_0.StiffenerWebLength;
					double stiffenerWebThickness = steelFrontPlateSpliceConfig_0.StiffenerWebThickness;
					double weldThicknessWeb = steelFrontPlateSpliceConfig_0.WeldThicknessWeb;
					double stiffenerWebInnerChamfer = steelFrontPlateSpliceConfig_0.StiffenerWebInnerChamfer;
					double stiffenerWebOuterChamfer = steelFrontPlateSpliceConfig_0.StiffenerWebOuterChamfer;
					double stiffenerWebWidth = steelFrontPlateSpliceConfig_0.StiffenerWebWidth;
					try
					{
						XYZ xYZ28 = xYZ15 + (double_4 + double_3) / 2.0 / 304.8 * xYZ14;
						Point3d point3d22 = new Point3d(xYZ28.X * 304.8, xYZ28.Y * 304.8, xYZ28.Z * 304.8);
						Autodesk.AdvanceSteel.Geometry.Plane plane5 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d22, vector3d, -vector3d3);
						double num22 = (0.0 - num3) / 2.0;
						double num23 = (0.0 - num3) / 2.0 - stiffenerWebWidth;
						List<Point3d> list6 = new List<Point3d>();
						if (stiffenerWebInnerChamfer <= 0.0)
						{
							list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num22, 0.0));
						}
						else
						{
							list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num22 - stiffenerWebInnerChamfer, 0.0));
							list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num22, stiffenerWebInnerChamfer));
						}
						list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num22, stiffenerWebLength));
						if (stiffenerWebOuterChamfer < Math.Min(stiffenerWebLength, stiffenerWebWidth) - 0.001)
						{
							if (stiffenerWebOuterChamfer <= 0.0)
							{
								list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num23, stiffenerWebLength));
							}
							else
							{
								list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num23 + stiffenerWebOuterChamfer, stiffenerWebLength));
								list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num23, stiffenerWebLength - stiffenerWebOuterChamfer));
							}
							list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num23, 0.0));
						}
						else
						{
							list6.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num23, 0.0));
						}
						Plate plate7 = new Plate(plane5, list6.ToArray());
						plate7.Thickness = stiffenerWebThickness;
						plate7.Portioning = 0.5;
						plate7.WriteToDb();
						if (!string.IsNullOrEmpty(plate7.Handle))
						{
							list_1.Add(plate7.Handle);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d22, vector3d, -vector3d3, (num23 + num22) / 2.0, 0.0), vector3d, vector3d2, weldThicknessWeb, plate7, plate, list_1);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num22, stiffenerWebLength / 2.0), vector3d, -vector3d3, weldThicknessWeb, plate7, filerObject, list_1);
						}
						double num24 = num3 / 2.0;
						double num25 = num3 / 2.0 + stiffenerWebWidth;
						List<Point3d> list7 = new List<Point3d>();
						if (stiffenerWebInnerChamfer <= 0.0)
						{
							list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num24, 0.0));
						}
						else
						{
							list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num24 + stiffenerWebInnerChamfer, 0.0));
							list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num24, stiffenerWebInnerChamfer));
						}
						list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num24, stiffenerWebLength));
						if (stiffenerWebOuterChamfer < Math.Min(stiffenerWebLength, stiffenerWebWidth) - 0.001)
						{
							if (stiffenerWebOuterChamfer <= 0.0)
							{
								list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num25, stiffenerWebLength));
							}
							else
							{
								list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num25 - stiffenerWebOuterChamfer, stiffenerWebLength));
								list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num25, stiffenerWebLength - stiffenerWebOuterChamfer));
							}
							list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num25, 0.0));
						}
						else
						{
							list7.Add(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num25, 0.0));
						}
						Plate plate8 = new Plate(plane5, list7.ToArray());
						plate8.Thickness = stiffenerWebThickness;
						plate8.Portioning = 0.5;
						plate8.WriteToDb();
						if (!string.IsNullOrEmpty(plate8.Handle))
						{
							list_1.Add(plate8.Handle);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d22, vector3d, -vector3d3, (num25 + num24) / 2.0, 0.0), vector3d, vector3d2, weldThicknessWeb, plate8, plate, list_1);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d22, vector3d, -vector3d3, num24, stiffenerWebLength / 2.0), vector3d, -vector3d3, weldThicknessWeb, plate8, filerObject, list_1);
						}
					}
					catch (Exception ex8)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao web stiffeners cho Beam 1: ", ex8);
					}
					try
					{
						XYZ xYZ29 = xYZ16 + (double_6 + double_5) / 2.0 / 304.8 * xYZ14;
						Point3d point3d23 = new Point3d(xYZ29.X * 304.8, xYZ29.Y * 304.8, xYZ29.Z * 304.8);
						Autodesk.AdvanceSteel.Geometry.Plane plane6 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d23, vector3d, vector3d3);
						double num26 = (0.0 - num6) / 2.0;
						double num27 = (0.0 - num6) / 2.0 - stiffenerWebWidth;
						List<Point3d> list8 = new List<Point3d>();
						if (stiffenerWebInnerChamfer <= 0.0)
						{
							list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num26, 0.0));
						}
						else
						{
							list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num26 - stiffenerWebInnerChamfer, 0.0));
							list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num26, stiffenerWebInnerChamfer));
						}
						list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num26, stiffenerWebLength));
						if (stiffenerWebOuterChamfer < Math.Min(stiffenerWebLength, stiffenerWebWidth) - 0.001)
						{
							if (stiffenerWebOuterChamfer <= 0.0)
							{
								list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num27, stiffenerWebLength));
							}
							else
							{
								list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num27 + stiffenerWebOuterChamfer, stiffenerWebLength));
								list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num27, stiffenerWebLength - stiffenerWebOuterChamfer));
							}
							list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num27, 0.0));
						}
						else
						{
							list8.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num27, 0.0));
						}
						Plate plate9 = new Plate(plane6, list8.ToArray());
						plate9.Thickness = stiffenerWebThickness;
						plate9.Portioning = 0.5;
						plate9.WriteToDb();
						if (!string.IsNullOrEmpty(plate9.Handle))
						{
							list_1.Add(plate9.Handle);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d23, vector3d, vector3d3, (num27 + num26) / 2.0, 0.0), vector3d, vector3d2, weldThicknessWeb, plate9, plate2, list_1);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d23, vector3d, vector3d3, num26, stiffenerWebLength / 2.0), vector3d, vector3d3, weldThicknessWeb, plate9, filerObject2, list_1);
						}
						double num28 = num6 / 2.0;
						double num29 = num6 / 2.0 + stiffenerWebWidth;
						List<Point3d> list9 = new List<Point3d>();
						if (stiffenerWebInnerChamfer <= 0.0)
						{
							list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num28, 0.0));
						}
						else
						{
							list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num28 + stiffenerWebInnerChamfer, 0.0));
							list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num28, stiffenerWebInnerChamfer));
						}
						list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num28, stiffenerWebLength));
						if (stiffenerWebOuterChamfer < Math.Min(stiffenerWebLength, stiffenerWebWidth) - 0.001)
						{
							if (stiffenerWebOuterChamfer <= 0.0)
							{
								list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num29, stiffenerWebLength));
							}
							else
							{
								list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num29 - stiffenerWebOuterChamfer, stiffenerWebLength));
								list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num29, stiffenerWebLength - stiffenerWebOuterChamfer));
							}
							list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num29, 0.0));
						}
						else
						{
							list9.Add(uLDslzfjtFy(point3d23, vector3d, vector3d3, num29, 0.0));
						}
						Plate plate10 = new Plate(plane6, list9.ToArray());
						plate10.Thickness = stiffenerWebThickness;
						plate10.Portioning = 0.5;
						plate10.WriteToDb();
						if (!string.IsNullOrEmpty(plate10.Handle))
						{
							list_1.Add(plate10.Handle);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d23, vector3d, vector3d3, (num29 + num28) / 2.0, 0.0), vector3d, vector3d2, weldThicknessWeb, plate10, plate2, list_1);
							n5BsMMZ0ON1(uLDslzfjtFy(point3d23, vector3d, vector3d3, num28, stiffenerWebLength / 2.0), vector3d, vector3d3, weldThicknessWeb, plate10, filerObject2, list_1);
						}
					}
					catch (Exception ex9)
					{
						LogHelper.dJPnYzDI6v1("Loi khi tao web stiffeners cho Beam 2: ", ex9);
					}
				}
				fabricationTransaction.Commit();
			}
			if (steelFrontPlateSpliceConfig_0.IsCutGeometry)
			{
				try
				{
					using Autodesk.Revit.DB.Transaction transaction3 = new Autodesk.Revit.DB.Transaction(document_0, "HT Splice Beam Cut Geometry");
					FailureHandlingOptions failureHandlingOptions = transaction3.GetFailureHandlingOptions();
					failureHandlingOptions.SetClearAfterRollback(bFlag: true);
					failureHandlingOptions.SetFailuresPreprocessor(new VoidCutterFamilyService.rdBU6yhmaCNiRuWlmQpe());
					transaction3.SetFailureHandlingOptions(failureHandlingOptions);
					transaction3.Start();
					double double_9 = Math.Max(num2, num5) + 40.0;
					double double_10 = Math.Max(num, num4) + 60.0;
					double double_11 = Math.Max(num19, 5.0);
					double num30 = (num7 + num8) / 2.0;
					XYZ xyz_7 = xYZ15 + num30 / 304.8 * xYZ14;
					XYZ xyz_8 = xYZ16 + num30 / 304.8 * xYZ14;
					if (VoidCutterFamilyService.SCQTLUHE72M(document_0, familyInstance, xyz_7, xYZ8, xYZ13, double_9, double_10, double_11, out var elementId_) && elementId_ != null && elementId_ != ElementId.InvalidElementId)
					{
						list_1.Add($"RevitVoid:{elementId_.bqynAg4Pog4()}");
					}
					if (VoidCutterFamilyService.SCQTLUHE72M(document_0, familyInstance2, xyz_8, -xYZ8, xYZ13, double_9, double_10, double_11, out var elementId_2) && elementId_2 != null && elementId_2 != ElementId.InvalidElementId)
					{
						list_1.Add($"RevitVoid:{elementId_2.bqynAg4Pog4()}");
					}
					transaction3.Commit();
				}
				catch (Exception ex10)
				{
					LogHelper.WjZndVAcK3k("Loi khi thuc hien Cut Geometry voi Revit Void Cutter: " + ex10.Message);
				}
			}
			return true;
		}
		catch (Exception ex11)
		{
			LogHelper.dJPnYzDI6v1("Loi nghiem trong khi tao lien ket mat bich doi dau: ", ex11);
			LastErrorMessage = ex11.Message;
			return false;
		}
	}

	private static FilerObject? iv1sldFCKEo(Autodesk.Revit.DB.Document document_0, Reference reference_0)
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
			LogHelper.dJPnYzDI6v1("Loi khi lay FilerObject tu Reference: ", ex);
		}
		return null;
	}

	public static (double, double, double, double, double) suYslptO2rS(Element? element_0, FamilySymbol? familySymbol_0)
	{
		double item = 300.0;
		double item2 = 150.0;
		double item3 = 10.0;
		double item4 = 6.0;
		double item5 = 0.0;
		bool flag = false;
		if (familySymbol_0 != null)
		{
			try
			{
				if (familySymbol_0.CanHaveStructuralSection())
				{
					StructuralSection structuralSection = familySymbol_0.GetStructuralSection();
					if (structuralSection != null)
					{
						if (!(structuralSection is StructuralSectionHotRolled structuralSectionHotRolled))
						{
							if (!(structuralSection is StructuralSectionGeneralI structuralSectionGeneralI))
							{
								if (structuralSection is StructuralSectionRectangular structuralSectionRectangular)
								{
									item = structuralSectionRectangular.Height * 304.8;
									item2 = structuralSectionRectangular.Width * 304.8;
									item3 = 10.0;
									item4 = 6.0;
									flag = true;
								}
							}
							else
							{
								item = structuralSectionGeneralI.Height * 304.8;
								item2 = structuralSectionGeneralI.Width * 304.8;
								item3 = structuralSectionGeneralI.FlangeThickness * 304.8;
								item4 = structuralSectionGeneralI.WebThickness * 304.8;
								item5 = structuralSectionGeneralI.WebFillet * 304.8;
								flag = true;
							}
						}
						else
						{
							item = structuralSectionHotRolled.Height * 304.8;
							item2 = structuralSectionHotRolled.Width * 304.8;
							item3 = structuralSectionHotRolled.FlangeThickness * 304.8;
							item4 = structuralSectionHotRolled.WebThickness * 304.8;
							item5 = structuralSectionHotRolled.WebFillet * 304.8;
							flag = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Khong the doc StructuralSection qua API: " + ex.Message);
			}
		}
		if (!flag)
		{
			string[] paramNames = new string[15]
			{
				"h", "Depth", "d", "BeamHeight", "Height", "H", "H1", "H_dau", "H_dinh", "H_cuoi",
				"H_min", "H_max", "ChieuCao", "ColHeight", "Col_H"
			};
			string[] paramNames2 = new string[12]
			{
				"b", "bf", "Flange Width", "BeamWidth", "Width", "B", "B_canh", "B_canh_tren", "B_canh_duoi", "b_sec",
				"ColWidth", "Col_B"
			};
			string[] paramNames3 = new string[9] { "tf", "Flange Thickness", "FlangeThickness", "Tf", "t_canh", "t_canh_tren", "t_canh_duoi", "tf_sec", "ColTf" };
			string[] paramNames4 = new string[7] { "tw", "Web Thickness", "WebThickness", "Tw", "t_bung", "tw_sec", "ColTw" };
			double? num = dDpsltIVoNP(element_0, familySymbol_0, paramNames);
			double? num2 = dDpsltIVoNP(element_0, familySymbol_0, paramNames2);
			double? num3 = dDpsltIVoNP(element_0, familySymbol_0, paramNames3);
			double? num4 = dDpsltIVoNP(element_0, familySymbol_0, paramNames4);
			if (num.HasValue && num.Value > 0.0)
			{
				item = num.Value;
			}
			if (num2.HasValue && num2.Value > 0.0)
			{
				item2 = num2.Value;
			}
			if (num3.HasValue && num3.Value > 0.0)
			{
				item3 = num3.Value;
			}
			if (num4.HasValue && num4.Value > 0.0)
			{
				item4 = num4.Value;
			}
		}
		return (item, item2, item3, item4, item5);
	}

	private static double? dDpsltIVoNP(Element? element_0, Element? element_1, string[] paramNames)
	{
		if (element_0 != null)
		{
			string[] array = paramNames;
			foreach (string name in array)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble() * 304.8;
				}
			}
		}
		if (element_1 != null)
		{
			string[] array = paramNames;
			foreach (string name2 in array)
			{
				Parameter parameter2 = element_1.LookupParameter(name2);
				if (parameter2 != null && parameter2.HasValue)
				{
					return parameter2.AsDouble() * 304.8;
				}
			}
		}
		return null;
	}

	private static Point3d uLDslzfjtFy(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	private static Point3d K1isMV4nRh4(XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, double double_2, double double_3, XYZ xyz_5, double double_4, double double_5, double double_6)
	{
		XYZ xYZ = xyz_0 + double_5 / 304.8 * xyz_1 + (double_6 + double_3 * double_2) / 304.8 * xyz_4;
		double num = (xyz_0 + double_0 / 304.8 * xyz_1 + double_1 / 304.8 * xyz_2 - xyz_5 * double_4 - xYZ).DotProduct(xyz_5);
		double num2 = xyz_3.DotProduct(xyz_5);
		double num3 = 0.0;
		if (Math.Abs(num2) > 1E-06)
		{
			num3 = num / num2;
		}
		XYZ xYZ2 = xYZ + num3 * xyz_3;
		return new Point3d(xYZ2.X * 304.8, xYZ2.Y * 304.8, xYZ2.Z * 304.8);
	}

	public static void UyisMns2XYS(List<Solid>? solids, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, out double double_1, out double double_2)
	{
		double_1 = 999999.0;
		double_2 = -999999.0;
		if (solids != null && solids.Count > 0)
		{
			foreach (Solid solid in solids)
			{
				foreach (Edge edge in solid.Edges)
				{
					IList<XYZ> list = edge.Tessellate();
					if (list == null)
					{
						continue;
					}
					foreach (XYZ item in list)
					{
						XYZ xYZ = item - xyz_0;
						if (Math.Abs(xYZ.DotProduct(xyz_2)) * 304.8 < 350.0)
						{
							double num = xYZ.DotProduct(xyz_1) * 304.8;
							if (!(num >= double_1))
							{
								double_1 = num;
							}
							if (num > double_2)
							{
								double_2 = num;
							}
						}
					}
				}
			}
		}
		if (!(double_1 <= double_2) || !(Math.Abs(double_2 - double_1) >= 30.0))
		{
			double_1 = (0.0 - double_0) / 2.0;
			double_2 = double_0 / 2.0;
		}
	}

	public static List<double> NlYsMsEFCZA(double double_0, double double_1, SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		List<double> list = new List<double>();
		List<double> list2 = mT9sMlT26ZX(steelFrontPlateSpliceConfig_0.BoltSpacingsTop);
		double num = double_0;
		foreach (double item in list2)
		{
			num += item;
			list.Add(num);
		}
		List<double> list3 = mT9sMlT26ZX(steelFrontPlateSpliceConfig_0.BoltSpacingsInside);
		double num2 = double_0;
		foreach (double item2 in list3)
		{
			num2 -= item2;
			list.Add(num2);
		}
		List<double> list4 = mT9sMlT26ZX(steelFrontPlateSpliceConfig_0.BoltSpacingsBottom);
		double num3 = double_1;
		foreach (double item3 in list4)
		{
			num3 -= item3;
			list.Add(num3);
		}
		return list;
	}

	public static XYZ iinsMHZqLEM(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_0.DistanceTo(xyz_2);
		double num2 = xyz_0.DistanceTo(xyz_3);
		double num3 = xyz_1.DistanceTo(xyz_2);
		double val = xyz_1.DistanceTo(xyz_3);
		double num4 = Math.Min(Math.Min(num, num2), Math.Min(num3, val));
		if (num4 >= 10.0)
		{
			XYZ xYZ = (xyz_1 - xyz_0).Normalize();
			XYZ xYZ2 = (xyz_3 - xyz_2).Normalize();
			XYZ source = xyz_0 - xyz_2;
			double num5 = xYZ.DotProduct(xYZ);
			double num6 = xYZ.DotProduct(xYZ2);
			double num7 = xYZ2.DotProduct(xYZ2);
			double num8 = xYZ.DotProduct(source);
			double num9 = xYZ2.DotProduct(source);
			double num10 = num5 * num7 - num6 * num6;
			if (Math.Abs(num10) <= 0.0001)
			{
				if (Math.Abs(num4 - num) >= 1E-05)
				{
					if (Math.Abs(num4 - num2) >= 1E-05)
					{
						if (Math.Abs(num4 - num3) >= 1E-05)
						{
							return (xyz_1 + xyz_3) / 2.0;
						}
						return (xyz_1 + xyz_2) / 2.0;
					}
					return (xyz_0 + xyz_3) / 2.0;
				}
				return (xyz_0 + xyz_2) / 2.0;
			}
			double num11 = (num6 * num9 - num7 * num8) / num10;
			double num12 = (num5 * num9 - num6 * num8) / num10;
			XYZ xYZ3 = xyz_0 + num11 * xYZ;
			XYZ xYZ4 = xyz_2 + num12 * xYZ2;
			return (xYZ3 + xYZ4) / 2.0;
		}
		if (!(Math.Abs(num4 - num) < 0.0001))
		{
			if (Math.Abs(num4 - num2) >= 0.0001)
			{
				if (Math.Abs(num4 - num3) >= 0.0001)
				{
					return (xyz_1 + xyz_3) / 2.0;
				}
				return (xyz_1 + xyz_2) / 2.0;
			}
			return (xyz_0 + xyz_3) / 2.0;
		}
		return (xyz_0 + xyz_2) / 2.0;
	}

	public static XYZ rLesMU87pEK(object object_1, object object_2)
	{
		if (!((GeometryObject)object_1 == null) || !((GeometryObject)object_2 == null))
		{
			if (!((GeometryObject)object_1 == null))
			{
				if (!((GeometryObject)object_2 == null))
				{
					return iinsMHZqLEM(((Curve)object_1).GetEndPoint(0), ((Curve)object_1).GetEndPoint(1), ((Curve)object_2).GetEndPoint(0), ((Curve)object_2).GetEndPoint(1));
				}
				return (((Curve)object_1).GetEndPoint(0) + ((Curve)object_1).GetEndPoint(1)) / 2.0;
			}
			return (((Curve)object_2).GetEndPoint(0) + ((Curve)object_2).GetEndPoint(1)) / 2.0;
		}
		return XYZ.Zero;
	}

	public static void GEUsMLfPjZR(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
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

	public static bool Xp0sMCEX95t(object object_1, List<Solid>? solids, out XYZ xyz_0, out XYZ xyz_1, out XYZ xyz_2, out double double_0)
	{
		xyz_0 = XYZ.Zero;
		xyz_1 = XYZ.Zero;
		xyz_2 = XYZ.BasisX;
		double_0 = 0.0;
		if (object_1 != null)
		{
			if (((Element)object_1).Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				Curve curve = locationCurve.Curve;
				xyz_0 = curve.GetEndPoint(0);
				xyz_1 = curve.GetEndPoint(1);
				XYZ xYZ = xyz_1 - xyz_0;
				double length = xYZ.GetLength();
				if (length > 1E-05)
				{
					xyz_2 = xYZ.Normalize();
					double_0 = length * 304.8;
					return true;
				}
			}
			Transform transform = ((Instance)object_1).GetTransform();
			if (solids == null || solids.Count == 0)
			{
				solids = LqPsMxU1lgo((Element)object_1);
			}
			if (solids != null && solids.Count > 0)
			{
				XYZ xYZ2 = transform.BasisX.Normalize();
				XYZ xYZ3 = transform.BasisY.Normalize();
				XYZ xYZ4 = transform.BasisZ.Normalize();
				GEUsMLfPjZR(solids, transform.Origin, xYZ2, xYZ3, xYZ4, out var double_1, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
				double num = double_2 - double_1;
				double num2 = double_4 - double_3;
				double num3 = double_6 - double_5;
				if (!(num < num2) && num >= num3 && num > 1.0)
				{
					xyz_2 = xYZ2;
					double_0 = num;
					double num4 = (double_3 + double_4) / 2.0 / 304.8;
					double num5 = (double_5 + double_6) / 2.0 / 304.8;
					xyz_0 = transform.Origin + xYZ2 * (double_1 / 304.8) + xYZ3 * num4 + xYZ4 * num5;
					xyz_1 = transform.Origin + xYZ2 * (double_2 / 304.8) + xYZ3 * num4 + xYZ4 * num5;
					return true;
				}
				if (!(num2 < num) && num2 >= num3 && num2 > 1.0)
				{
					xyz_2 = xYZ3;
					double_0 = num2;
					double num6 = (double_1 + double_2) / 2.0 / 304.8;
					double num7 = (double_5 + double_6) / 2.0 / 304.8;
					xyz_0 = transform.Origin + xYZ3 * (double_3 / 304.8) + xYZ2 * num6 + xYZ4 * num7;
					xyz_1 = transform.Origin + xYZ3 * (double_4 / 304.8) + xYZ2 * num6 + xYZ4 * num7;
					return true;
				}
				if (num3 > 1.0)
				{
					xyz_2 = xYZ4;
					double_0 = num3;
					double num8 = (double_1 + double_2) / 2.0 / 304.8;
					double num9 = (double_3 + double_4) / 2.0 / 304.8;
					xyz_0 = transform.Origin + xYZ4 * (double_5 / 304.8) + xYZ2 * num8 + xYZ3 * num9;
					xyz_1 = transform.Origin + xYZ4 * (double_6 / 304.8) + xYZ2 * num8 + xYZ3 * num9;
					return true;
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return false;
			}
			XYZ min = boundingBoxXYZ.Min;
			XYZ max = boundingBoxXYZ.Max;
			double num10 = Math.Abs(max.X - min.X);
			double num11 = Math.Abs(max.Y - min.Y);
			double num12 = Math.Abs(max.Z - min.Z);
			if (num10 < num11 || !(num10 >= num12))
			{
				if (num11 < num10 || !(num11 >= num12))
				{
					xyz_2 = XYZ.BasisZ;
					double_0 = num12 * 304.8;
					xyz_0 = new XYZ((min.X + max.X) / 2.0, (min.Y + max.Y) / 2.0, min.Z);
					xyz_1 = new XYZ((min.X + max.X) / 2.0, (min.Y + max.Y) / 2.0, max.Z);
					return true;
				}
				xyz_2 = XYZ.BasisY;
				double_0 = num11 * 304.8;
				xyz_0 = new XYZ((min.X + max.X) / 2.0, min.Y, (min.Z + max.Z) / 2.0);
				xyz_1 = new XYZ((min.X + max.X) / 2.0, max.Y, (min.Z + max.Z) / 2.0);
				return true;
			}
			xyz_2 = XYZ.BasisX;
			double_0 = num10 * 304.8;
			xyz_0 = new XYZ(min.X, (min.Y + max.Y) / 2.0, (min.Z + max.Z) / 2.0);
			xyz_1 = new XYZ(max.X, (min.Y + max.Y) / 2.0, (min.Z + max.Z) / 2.0);
			return true;
		}
		return false;
	}

	private static double SwgsMiouAJE(Element element_0, double double_0)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				YJustification yJustification = (YJustification)parameter.AsInteger();
				if (yJustification == YJustification.Left)
				{
					num = (0.0 - double_0) / 2.0;
				}
				else if (yJustification == YJustification.Right)
				{
					num = double_0 / 2.0;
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
			LogHelper.WjZndVAcK3k("Loi khi doc horizontal justification: " + ex.Message);
		}
		return num;
	}

	private static double cQ9sMeWQY7T(Element element_0, Curve? curve, XYZ xyz_0, double double_0)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				ZJustification zJustification = (ZJustification)parameter.AsInteger();
				if (zJustification != ZJustification.Top)
				{
					if (zJustification == ZJustification.Bottom)
					{
						num = double_0 / 2.0;
					}
				}
				else
				{
					num = (0.0 - double_0) / 2.0;
				}
			}
			double num2 = 0.0;
			int num3 = 0;
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.YZ_JUSTIFICATION);
			if (parameter2 != null && parameter2.HasValue)
			{
				num3 = parameter2.AsInteger();
			}
			if (num3 != 1 || !(curve != null))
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
					num2 = parameter3.AsDouble() * 304.8;
				}
			}
			else
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				double num4 = xyz_0.DistanceTo(endPoint);
				double num5 = xyz_0.DistanceTo(endPoint2);
				if (!(num4 < num5))
				{
					Parameter parameter4 = element_0.get_Parameter(BuiltInParameter.END_Z_OFFSET_VALUE);
					if (parameter4 == null)
					{
						string[] array = new string[3] { "End z Offset Value", "End_z_Offset_Value", "End Z Offset Value" };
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
						num2 = parameter4.AsDouble() * 304.8;
					}
				}
				else
				{
					Parameter parameter5 = element_0.get_Parameter(BuiltInParameter.START_Z_OFFSET_VALUE);
					if (parameter5 == null)
					{
						string[] array = new string[3] { "Start z Offset Value", "Start_z_Offset_Value", "Start Z Offset Value" };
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
						num2 = parameter5.AsDouble() * 304.8;
					}
				}
			}
			num += num2;
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi doc vertical justification: " + ex.Message);
		}
		return num;
	}

	public static List<double> mT9sMlT26ZX(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[4] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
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

	private static void n5BsMMZ0ON1(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, FilerObject filerObject_0, FilerObject? obj2, List<string> list_0)
	{
		try
		{
			if (!(filerObject_0 == null) || !(obj2 == null))
			{
				WeldPoint weldPoint = new WeldPoint(point3d_0, vector3d_0, vector3d_1);
				weldPoint.Thickness = double_0;
				weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
				List<FilerObject> list = new List<FilerObject>();
				if (filerObject_0 != null)
				{
					list.Add(filerObject_0);
				}
				if (obj2 != null)
				{
					list.Add(obj2);
				}
				weldPoint.Connect(list.ToArray(), AtomicElement.eAssemblyLocation.kInShop);
				weldPoint.WriteToDb();
				if (!string.IsNullOrEmpty(weldPoint.Handle))
				{
					list_0.Add(weldPoint.Handle);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi tao duong han stiffener: " + ex.Message);
		}
	}

	public static (double, double, double, double, double) dq2sM9lwAH5(object object_1, XYZ xyz_0, XYZ xyz_1)
	{
		double num = 300.0;
		double num2 = 200.0;
		double num3 = 10.0;
		double num4 = 8.0;
		double item = 0.0;
		bool flag = false;
		try
		{
			List<Solid> list = LqPsMxU1lgo((Element)object_1);
			if (list != null && list.Count > 0)
			{
				Transform transform = ((Instance)object_1).GetTransform();
				CVHdo03xO2g7ZnWPRN0N cVHdo03xO2g7ZnWPRN0N = lSisMjh7wqy(list, xyz_0, xyz_1, transform, 30.0);
				if (cVHdo03xO2g7ZnWPRN0N.IsSolidProbeSuccess)
				{
					num = cVHdo03xO2g7ZnWPRN0N.TotalDepth;
					num2 = cVHdo03xO2g7ZnWPRN0N.FlangeWidth;
					num3 = cVHdo03xO2g7ZnWPRN0N.FlangeThickness;
					num4 = cVHdo03xO2g7ZnWPRN0N.WebThickness;
					flag = true;
					LogHelper.Log($"SteelFrontPlateSpliceService: Pure Solid 3D Probe thanh cong cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the probe Solid cho beam ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
		}
		if (!flag)
		{
			(double, double, double, double, double) tuple = suYslptO2rS((Element?)object_1, ((FamilyInstance)object_1).Symbol);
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
		return (num, num2, num3, num4, item);
	}

	public static List<Solid> LqPsMxU1lgo(Element element_0)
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
				cwKsMmRxWCC(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void cwKsMmRxWCC(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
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
					cwKsMmRxWCC(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						cwKsMmRxWCC(symbolGeometry, transform_1, list_0);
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

	public static CVHdo03xO2g7ZnWPRN0N lSisMjh7wqy(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		CVHdo03xO2g7ZnWPRN0N cVHdo03xO2g7ZnWPRN0N = new CVHdo03xO2g7ZnWPRN0N();
		if (list_0 == null || list_0.Count == 0)
		{
			return cVHdo03xO2g7ZnWPRN0N;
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
				cVHdo03xO2g7ZnWPRN0N.IsSolidProbeSuccess = false;
				return cVHdo03xO2g7ZnWPRN0N;
			}
			cVHdo03xO2g7ZnWPRN0N.TotalDepth = num13;
			cVHdo03xO2g7ZnWPRN0N.FlangeWidth = num14;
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
			cVHdo03xO2g7ZnWPRN0N.WebThickness = num22;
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
			cVHdo03xO2g7ZnWPRN0N.FlangeThickness = flangeThickness;
			cVHdo03xO2g7ZnWPRN0N.IsSolidProbeSuccess = true;
			return cVHdo03xO2g7ZnWPRN0N;
		}
		cVHdo03xO2g7ZnWPRN0N.IsSolidProbeSuccess = false;
		return cVHdo03xO2g7ZnWPRN0N;
	}

	public static XYZ eD8sMNrfa2j(List<Solid>? solids, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, bool bool_0)
	{
		if (solids != null && solids.Count > 0)
		{
			PlanarFace planarFace = null;
			double num = 0.0;
			foreach (Solid solid in solids)
			{
				if (solid == null || solid.Volume < 1E-06)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (!(face is PlanarFace planarFace2))
					{
						continue;
					}
					XYZ xYZ = planarFace2.FaceNormal.Normalize();
					if (Math.Abs(xYZ.DotProduct(xyz_1)) > 0.2 || Math.Abs(xYZ.DotProduct(xyz_0)) > 0.35)
					{
						continue;
					}
					double num2 = xYZ.DotProduct(xyz_2);
					if (!bool_0 || !(num2 > 0.3))
					{
						if (!bool_0 && num2 < -0.3 && planarFace2.Area > num)
						{
							num = planarFace2.Area;
							planarFace = planarFace2;
						}
					}
					else if (planarFace2.Area > num)
					{
						num = planarFace2.Area;
						planarFace = planarFace2;
					}
				}
			}
			if (planarFace != null)
			{
				XYZ source = planarFace.FaceNormal.Normalize();
				XYZ xYZ2 = xyz_1.CrossProduct(source).Normalize();
				if (!(xYZ2.DotProduct(xyz_0) >= 0.0))
				{
					xYZ2 = -xYZ2;
				}
				if (xYZ2.GetLength() > 0.9)
				{
					return xYZ2;
				}
			}
		}
		return xyz_0.Normalize();
	}

	static SteelFrontPlateSpliceService()
	{
		GqxsMctaLx8 = "";
	}

	internal static bool ROc7W9wLfTF6hexJCJXY()
	{
		return B4eSiiwL2Bdq3WeH1XZD == null;
	}
}
