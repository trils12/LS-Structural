using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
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
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SteelCoverPlateSpliceService
{
	public class omfMme3x4ZWNAyP9rgdr
	{
		[CompilerGenerated]
		private bool xax3xoqYRNw;

		[CompilerGenerated]
		private double qDl3xkBdGOD = 300.0;

		[CompilerGenerated]
		private double ux23xAJaVGT = 200.0;

		[CompilerGenerated]
		private double COb3xF7gsrm = 8.0;

		[CompilerGenerated]
		private double IC43xYAK0Ia = 12.0;

		private static object LecDLLrqLuaNT9gxATUg;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return xax3xoqYRNw;
			}
			[CompilerGenerated]
			set
			{
				xax3xoqYRNw = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return qDl3xkBdGOD;
			}
			[CompilerGenerated]
			set
			{
				qDl3xkBdGOD = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return ux23xAJaVGT;
			}
			[CompilerGenerated]
			set
			{
				ux23xAJaVGT = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return COb3xF7gsrm;
			}
			[CompilerGenerated]
			set
			{
				COb3xF7gsrm = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return IC43xYAK0Ia;
			}
			[CompilerGenerated]
			set
			{
				IC43xYAK0Ia = value;
			}
		}

		internal static bool Pg5aU8rqCkpQWKTwWKPa()
		{
			return LecDLLrqLuaNT9gxATUg == null;
		}
	}

	[CompilerGenerated]
	private static string YOIsM2p4S2I;

	internal static object YsEVFqwLySaM0J3W2ffD;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return YOIsM2p4S2I;
		}
		[CompilerGenerated]
		set
		{
			YOIsM2p4S2I = value;
		}
	}

	public static bool cWJsMZAEyZH(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig_0, List<string> list_0, out List<string> list_1)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		try
		{
			kVIsMP6tHbm($"=================== BAT DAU TAO LIEN KET NOI BAN KEP ({DateTime.Now}) ===================");
			kVIsMP6tHbm($"Member1: {element_0.Name} (ID: {element_0.Id.bqynAg4Pog4()}), Member2: {element_1.Name} (ID: {element_1.Id.bqynAg4Pog4()})");
			kVIsMP6tHbm($"Flange Bolt: {steelCoverPlateSpliceConfig_0.FlangeBoltDiameter} {steelCoverPlateSpliceConfig_0.FlangeBoltType} (Inverted={steelCoverPlateSpliceConfig_0.FlangeBoltInverted}, Gauge={steelCoverPlateSpliceConfig_0.FlangeBoltGauge})");
			kVIsMP6tHbm($"Inner Flange Plates Enabled: {steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled} (t={steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness}, w={steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth})");
			LogHelper.Log("SteelCoverPlateSpliceService: Bat dau tao lien ket noi ban kep");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			if (list_0 != null && list_0.Count > 0)
			{
				LogHelper.Log($"SteelCoverPlateSpliceService: Bat dau xoa {list_0.Count} doi tuong cu...");
				List<ElementId> list = new List<ElementId>();
				foreach (string item9 in list_0)
				{
					if (!string.IsNullOrEmpty(item9) && item9.StartsWith("RevitVoid:") && long.TryParse(item9.Substring(10), out var result))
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
						foreach (ElementId item10 in list)
						{
							if (document_0.GetElement(item10) != null)
							{
								document_0.Delete(item10);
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
			List<Solid> list2 = fissMDrp7SO(familyInstance);
			List<Solid> list3 = fissMDrp7SO(familyInstance2);
			bool flag = rNPsMvLXyLN(familyInstance, list2, out var xyz_, out var xyz_2, out var _, out var _);
			bool flag2 = rNPsMvLXyLN(familyInstance2, list3, out var xyz_4, out var xyz_5, out var _, out var _);
			if (!flag || !flag2)
			{
				LastErrorMessage = "Khong the xac dinh truc hinh hoc cua cac cau kien duoc chon.";
				return false;
			}
			XYZ xYZ = QF8sMBQgdg9(xyz_, xyz_2, xyz_4, xyz_5);
			XYZ xYZ2 = ((xyz_.DistanceTo(xYZ) >= xyz_2.DistanceTo(xYZ)) ? xyz_2 : xyz_);
			XYZ xYZ3 = ((xYZ2 != xyz_) ? xyz_ : xyz_2);
			int end = ((xYZ2 != xyz_) ? 1 : 0);
			XYZ xYZ4 = ((xyz_4.DistanceTo(xYZ) >= xyz_5.DistanceTo(xYZ)) ? xyz_5 : xyz_4);
			XYZ xYZ5 = ((xYZ4 != xyz_4) ? xyz_4 : xyz_5);
			int end2 = ((xYZ4 != xyz_4) ? 1 : 0);
			try
			{
				Category category = familyInstance.Category;
				if (category != null && category.Id?.bqynAg4Pog4() == -2001320)
				{
					Category category2 = familyInstance2.Category;
					if (category2 != null && category2.Id?.bqynAg4Pog4() == -2001320 && familyInstance.Location is LocationCurve && familyInstance2.Location is LocationCurve)
					{
						using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "Disallow Join At Ends");
						transaction2.Start();
						StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, end);
						StructuralFramingUtils.DisallowJoinAtEnd(familyInstance2, end2);
						transaction2.Commit();
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.WjZndVAcK3k("Khong the Disallow Join: " + ex2.Message);
			}
			XYZ xYZ6 = (xYZ3 - xYZ2).Normalize();
			XYZ xYZ7 = (xYZ5 - xYZ4).Normalize();
			var (num, num2, num3, num4, _) = itEsM6qePmP(familyInstance, xYZ2, xYZ6, familyInstance.Symbol);
			var (num5, num6, num7, num8, _) = itEsM6qePmP(familyInstance2, xYZ4, xYZ7, familyInstance2.Symbol);
			LogHelper.Log($"SteelCoverPlateSpliceService: Member1: {num:F1}x{num2:F1}x{num3:F1}x{num4:F1}, Member2: {num5:F1}x{num6:F1}x{num7:F1}x{num8:F1}");
			XYZ xYZ8 = -xYZ6;
			if (!(xYZ7.GetLength() <= 0.5))
			{
				XYZ xYZ9 = -xYZ6 + xYZ7;
				if (xYZ9.GetLength() > 0.0001)
				{
					xYZ8 = xYZ9.Normalize();
				}
			}
			XYZ source = UiYsMGvWhCA(familyInstance, xYZ8);
			XYZ xYZ10 = xYZ8.CrossProduct(source).Normalize();
			source = xYZ10.CrossProduct(xYZ8).Normalize();
			NZRsMwhyTST(list2, xYZ, source, xYZ8, num, out var double_3, out var double_4);
			NZRsMwhyTST(list3, xYZ, source, xYZ8, num5, out var double_5, out var double_6);
			double num9 = Math.Min(double_3, double_5);
			double num10 = Math.Max(double_4, double_6);
			double num11 = (num9 + num10) / 2.0;
			mQbsMQd3UB5(list2, xYZ, xYZ10, xYZ8, num4, out var double_7, out var double_8);
			mQbsMQd3UB5(list3, xYZ, xYZ10, xYZ8, num8, out var double_9, out var double_10);
			double num12 = ((double_7 + double_8) / 2.0 + (double_9 + double_10) / 2.0) / 2.0;
			xYZ = xYZ + num11 / 304.8 * source + num12 / 304.8 * xYZ10;
			LogHelper.Log($"SteelCoverPlateSpliceService: Solid Centroid Shift yCenter={num11:F1}mm, zCenter={num12:F1}mm, ySpan={num10 - num9:F1}mm");
			Vector3d vector3d = new Vector3d(xYZ8.X, xYZ8.Y, xYZ8.Z);
			Vector3d vector3d2 = new Vector3d(source.X, source.Y, source.Z);
			Vector3d vector3d3 = new Vector3d(xYZ10.X, xYZ10.Y, xYZ10.Z);
			double num13 = ((num10 - num9 <= 30.0) ? Math.Max(num, num5) : (num10 - num9));
			double num14 = Math.Max(num2, num6);
			double num15 = Math.Max(num3, num7);
			double num16 = Math.Max(num4, num8);
			double num17 = Math.Max(0.0, steelCoverPlateSpliceConfig_0.Clearance / 2.0);
			double num18 = num17 / 304.8;
			using (FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Noi Ban Kep"))
			{
				FilerObject filerObject = x3csM0TAivP(document_0, new Reference(familyInstance));
				FilerObject filerObject2 = x3csM0TAivP(document_0, new Reference(familyInstance2));
				object obj;
				if ((object)filerObject != null)
				{
					obj = filerObject.Handle;
					if (obj != null)
					{
						goto IL_0937;
					}
				}
				else
				{
					obj = null;
				}
				obj = "NULL";
				goto IL_0937;
				IL_0951:
				object obj2;
				kVIsMP6tHbm("member1Filer: " + (string?)obj + ", member2Filer: " + (string?)obj2);
				if (list_0 != null && list_0.Count > 0)
				{
					foreach (string item11 in list_0)
					{
						try
						{
							if (!string.IsNullOrEmpty(item11) && !item11.StartsWith("RevitVoid:"))
							{
								FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item11);
								if (filerObjectByHandle != null)
								{
									filerObjectByHandle.DelFromDb();
									filerObjectByHandle.Dispose();
								}
							}
						}
						catch (Exception ex3)
						{
							LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item11 + ": " + ex3.Message);
						}
					}
				}
				if (steelCoverPlateSpliceConfig_0.IsCutGeometry && num17 > 0.1)
				{
					if (filerObject is AtomicElement atomicElement)
					{
						try
						{
							XYZ xYZ11 = xYZ - xYZ8 * num18;
							Point3d p = new Point3d(xYZ11.X * 304.8, xYZ11.Y * 304.8, xYZ11.Z * 304.8);
							BeamShortening beamShortening = new BeamShortening();
							atomicElement.AddFeature(beamShortening);
							beamShortening.Set(p, vector3d);
							if (!string.IsNullOrEmpty(beamShortening.Handle))
							{
								list_1.Add(beamShortening.Handle);
							}
							kVIsMP6tHbm("Tao Shortening Member 1 thanh cong: Handle=" + beamShortening.Handle);
						}
						catch (Exception ex4)
						{
							LogHelper.WjZndVAcK3k("Khong the tao Shortening cho Member 1: " + ex4.Message);
							kVIsMP6tHbm("Khong the tao Shortening cho Member 1: " + ex4.Message);
						}
					}
					if (filerObject2 is AtomicElement atomicElement2)
					{
						try
						{
							XYZ xYZ12 = xYZ + xYZ8 * num18;
							Point3d p2 = new Point3d(xYZ12.X * 304.8, xYZ12.Y * 304.8, xYZ12.Z * 304.8);
							BeamShortening beamShortening2 = new BeamShortening();
							atomicElement2.AddFeature(beamShortening2);
							beamShortening2.Set(p2, -vector3d);
							if (!string.IsNullOrEmpty(beamShortening2.Handle))
							{
								list_1.Add(beamShortening2.Handle);
							}
							kVIsMP6tHbm("Tao Shortening Member 2 thanh cong: Handle=" + beamShortening2.Handle);
						}
						catch (Exception ex5)
						{
							LogHelper.WjZndVAcK3k("Khong the tao Shortening cho Member 2: " + ex5.Message);
							kVIsMP6tHbm("Khong the tao Shortening cho Member 2: " + ex5.Message);
						}
					}
				}
				Plate plate = null;
				if (steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled)
				{
					double topFlangePlateLength = steelCoverPlateSpliceConfig_0.TopFlangePlateLength;
					double num19 = ((steelCoverPlateSpliceConfig_0.TopFlangePlateWidth <= 10.0) ? num14 : steelCoverPlateSpliceConfig_0.TopFlangePlateWidth);
					double topFlangePlateThickness = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness;
					XYZ xYZ13 = xYZ + (num13 / 2.0 + topFlangePlateThickness / 2.0) / 304.8 * source;
					Point3d point3d = new Point3d(xYZ13.X * 304.8, xYZ13.Y * 304.8, xYZ13.Z * 304.8);
					List<Point3d> list4 = new List<Point3d>
					{
						teEsMJI8WsU(point3d, vector3d, vector3d3, (0.0 - topFlangePlateLength) / 2.0, (0.0 - num19) / 2.0),
						teEsMJI8WsU(point3d, vector3d, vector3d3, topFlangePlateLength / 2.0, (0.0 - num19) / 2.0),
						teEsMJI8WsU(point3d, vector3d, vector3d3, topFlangePlateLength / 2.0, num19 / 2.0),
						teEsMJI8WsU(point3d, vector3d, vector3d3, (0.0 - topFlangePlateLength) / 2.0, num19 / 2.0)
					};
					plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d, vector3d3), list4.ToArray());
					plate.Thickness = topFlangePlateThickness;
					plate.Portioning = 0.5;
					plate.WriteToDb();
					if (!string.IsNullOrEmpty(plate.Handle))
					{
						list_1.Add(plate.Handle);
					}
				}
				Plate plate2 = null;
				if (steelCoverPlateSpliceConfig_0.BottomFlangePlateEnabled)
				{
					double num20 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateLength : steelCoverPlateSpliceConfig_0.TopFlangePlateLength);
					double num21 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateWidth : steelCoverPlateSpliceConfig_0.TopFlangePlateWidth);
					if (!(num21 > 10.0))
					{
						num21 = num14;
					}
					double num22 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateThickness : steelCoverPlateSpliceConfig_0.TopFlangePlateThickness);
					XYZ xYZ14 = xYZ - (num13 / 2.0 + num22 / 2.0) / 304.8 * source;
					Point3d point3d2 = new Point3d(xYZ14.X * 304.8, xYZ14.Y * 304.8, xYZ14.Z * 304.8);
					List<Point3d> list5 = new List<Point3d>
					{
						teEsMJI8WsU(point3d2, vector3d, vector3d3, (0.0 - num20) / 2.0, (0.0 - num21) / 2.0),
						teEsMJI8WsU(point3d2, vector3d, vector3d3, num20 / 2.0, (0.0 - num21) / 2.0),
						teEsMJI8WsU(point3d2, vector3d, vector3d3, num20 / 2.0, num21 / 2.0),
						teEsMJI8WsU(point3d2, vector3d, vector3d3, (0.0 - num20) / 2.0, num21 / 2.0)
					};
					plate2 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d, vector3d3), list5.ToArray());
					plate2.Thickness = num22;
					plate2.Portioning = 0.5;
					plate2.WriteToDb();
					if (!string.IsNullOrEmpty(plate2.Handle))
					{
						list_1.Add(plate2.Handle);
					}
				}
				Plate plate3 = null;
				Plate plate4 = null;
				if (steelCoverPlateSpliceConfig_0.WebPlatesEnabled)
				{
					double webPlateLength = steelCoverPlateSpliceConfig_0.WebPlateLength;
					double num23 = ((steelCoverPlateSpliceConfig_0.WebPlateHeight <= 10.0) ? (num13 - 2.0 * num15 - 20.0) : steelCoverPlateSpliceConfig_0.WebPlateHeight);
					double webPlateThickness = steelCoverPlateSpliceConfig_0.WebPlateThickness;
					if (steelCoverPlateSpliceConfig_0.WebPlateSide == "Both" || steelCoverPlateSpliceConfig_0.WebPlateSide == "Left")
					{
						XYZ xYZ15 = xYZ - (num16 / 2.0 + webPlateThickness / 2.0) / 304.8 * xYZ10 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source;
						Point3d point3d3 = new Point3d(xYZ15.X * 304.8, xYZ15.Y * 304.8, xYZ15.Z * 304.8);
						List<Point3d> list6 = new List<Point3d>
						{
							teEsMJI8WsU(point3d3, vector3d, vector3d2, (0.0 - webPlateLength) / 2.0, (0.0 - num23) / 2.0),
							teEsMJI8WsU(point3d3, vector3d, vector3d2, webPlateLength / 2.0, (0.0 - num23) / 2.0),
							teEsMJI8WsU(point3d3, vector3d, vector3d2, webPlateLength / 2.0, num23 / 2.0),
							teEsMJI8WsU(point3d3, vector3d, vector3d2, (0.0 - webPlateLength) / 2.0, num23 / 2.0)
						};
						plate3 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d3, vector3d, vector3d2), list6.ToArray());
						plate3.Thickness = webPlateThickness;
						plate3.Portioning = 0.5;
						plate3.WriteToDb();
						if (!string.IsNullOrEmpty(plate3.Handle))
						{
							list_1.Add(plate3.Handle);
						}
					}
					if (steelCoverPlateSpliceConfig_0.WebPlateSide == "Both" || steelCoverPlateSpliceConfig_0.WebPlateSide == "Right")
					{
						XYZ xYZ16 = xYZ + (num16 / 2.0 + webPlateThickness / 2.0) / 304.8 * xYZ10 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source;
						Point3d point3d4 = new Point3d(xYZ16.X * 304.8, xYZ16.Y * 304.8, xYZ16.Z * 304.8);
						List<Point3d> list7 = new List<Point3d>
						{
							teEsMJI8WsU(point3d4, vector3d, vector3d2, (0.0 - webPlateLength) / 2.0, (0.0 - num23) / 2.0),
							teEsMJI8WsU(point3d4, vector3d, vector3d2, webPlateLength / 2.0, (0.0 - num23) / 2.0),
							teEsMJI8WsU(point3d4, vector3d, vector3d2, webPlateLength / 2.0, num23 / 2.0),
							teEsMJI8WsU(point3d4, vector3d, vector3d2, (0.0 - webPlateLength) / 2.0, num23 / 2.0)
						};
						plate4 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d4, vector3d, vector3d2), list7.ToArray());
						plate4.Thickness = webPlateThickness;
						plate4.Portioning = 0.5;
						plate4.WriteToDb();
						if (!string.IsNullOrEmpty(plate4.Handle))
						{
							list_1.Add(plate4.Handle);
						}
					}
				}
				Plate plate5 = null;
				Plate plate6 = null;
				Plate plate7 = null;
				Plate plate8 = null;
				if (steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled)
				{
					double innerFlangePlateLength = steelCoverPlateSpliceConfig_0.InnerFlangePlateLength;
					double num24 = ((steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth <= 10.0) ? ((num14 - num16 - 20.0) / 2.0) : steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth);
					double innerFlangePlateThickness = steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness;
					double num25 = num16 / 2.0 + 5.0 + num24 / 2.0;
					double num26 = num13 / 2.0 - num15 - innerFlangePlateThickness / 2.0;
					XYZ xYZ17 = xYZ + num26 / 304.8 * source - num25 / 304.8 * xYZ10;
					Point3d point3d5 = new Point3d(xYZ17.X * 304.8, xYZ17.Y * 304.8, xYZ17.Z * 304.8);
					List<Point3d> list8 = new List<Point3d>
					{
						teEsMJI8WsU(point3d5, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d5, vector3d, vector3d3, innerFlangePlateLength / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d5, vector3d, vector3d3, innerFlangePlateLength / 2.0, num24 / 2.0),
						teEsMJI8WsU(point3d5, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, num24 / 2.0)
					};
					plate5 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d5, vector3d, vector3d3), list8.ToArray())
					{
						Thickness = innerFlangePlateThickness,
						Portioning = 0.5
					};
					plate5.WriteToDb();
					if (!string.IsNullOrEmpty(plate5.Handle))
					{
						list_1.Add(plate5.Handle);
					}
					XYZ xYZ18 = xYZ + num26 / 304.8 * source + num25 / 304.8 * xYZ10;
					Point3d point3d6 = new Point3d(xYZ18.X * 304.8, xYZ18.Y * 304.8, xYZ18.Z * 304.8);
					List<Point3d> list9 = new List<Point3d>
					{
						teEsMJI8WsU(point3d6, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d6, vector3d, vector3d3, innerFlangePlateLength / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d6, vector3d, vector3d3, innerFlangePlateLength / 2.0, num24 / 2.0),
						teEsMJI8WsU(point3d6, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, num24 / 2.0)
					};
					plate6 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d6, vector3d, vector3d3), list9.ToArray())
					{
						Thickness = innerFlangePlateThickness,
						Portioning = 0.5
					};
					plate6.WriteToDb();
					if (!string.IsNullOrEmpty(plate6.Handle))
					{
						list_1.Add(plate6.Handle);
					}
					double num27 = (0.0 - num13) / 2.0 + num15 + innerFlangePlateThickness / 2.0;
					XYZ xYZ19 = xYZ + num27 / 304.8 * source - num25 / 304.8 * xYZ10;
					Point3d point3d7 = new Point3d(xYZ19.X * 304.8, xYZ19.Y * 304.8, xYZ19.Z * 304.8);
					List<Point3d> list10 = new List<Point3d>
					{
						teEsMJI8WsU(point3d7, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d7, vector3d, vector3d3, innerFlangePlateLength / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d7, vector3d, vector3d3, innerFlangePlateLength / 2.0, num24 / 2.0),
						teEsMJI8WsU(point3d7, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, num24 / 2.0)
					};
					plate7 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d7, vector3d, vector3d3), list10.ToArray())
					{
						Thickness = innerFlangePlateThickness,
						Portioning = 0.5
					};
					plate7.WriteToDb();
					if (!string.IsNullOrEmpty(plate7.Handle))
					{
						list_1.Add(plate7.Handle);
					}
					XYZ xYZ20 = xYZ + num27 / 304.8 * source + num25 / 304.8 * xYZ10;
					Point3d point3d8 = new Point3d(xYZ20.X * 304.8, xYZ20.Y * 304.8, xYZ20.Z * 304.8);
					List<Point3d> list11 = new List<Point3d>
					{
						teEsMJI8WsU(point3d8, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d8, vector3d, vector3d3, innerFlangePlateLength / 2.0, (0.0 - num24) / 2.0),
						teEsMJI8WsU(point3d8, vector3d, vector3d3, innerFlangePlateLength / 2.0, num24 / 2.0),
						teEsMJI8WsU(point3d8, vector3d, vector3d3, (0.0 - innerFlangePlateLength) / 2.0, num24 / 2.0)
					};
					plate8 = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d8, vector3d, vector3d3), list11.ToArray())
					{
						Thickness = innerFlangePlateThickness,
						Portioning = 0.5
					};
					plate8.WriteToDb();
					if (!string.IsNullOrEmpty(plate8.Handle))
					{
						list_1.Add(plate8.Handle);
					}
				}
				bool num28 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
				bool flag3 = steelCoverPlateSpliceConfig_0.FlangeConnectionType != "Welded";
				bool flag4 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
				bool flag5 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded";
				bool flag6 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Bolted";
				bool flag7 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Bolted" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
				bool flag8 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
				bool flag9 = steelCoverPlateSpliceConfig_0.WebConnectionType != "Welded";
				bool flag10 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
				bool flag11 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded";
				bool flag12 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Bolted";
				bool flag13 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Bolted" || steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
				if (num28)
				{
					double topFlangePlateLength2 = steelCoverPlateSpliceConfig_0.TopFlangePlateLength;
					if (plate != null)
					{
						if (flag4 && filerObject != null)
						{
							XYZ xYZ21 = xYZ - topFlangePlateLength2 / 4.0 / 304.8 * xYZ8 + num13 / 2.0 / 304.8 * source;
							WeldPoint weldPoint = new WeldPoint(new Point3d(xYZ21.X * 304.8, xYZ21.Y * 304.8, xYZ21.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint.Handle))
							{
								list_1.Add(weldPoint.Handle);
							}
							weldPoint.Connect(new FilerObject[2] { plate, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ22 = xYZ + topFlangePlateLength2 / 4.0 / 304.8 * xYZ8 + num13 / 2.0 / 304.8 * source;
							WeldPoint weldPoint2 = new WeldPoint(new Point3d(xYZ22.X * 304.8, xYZ22.Y * 304.8, xYZ22.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint2.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint2.Handle))
							{
								list_1.Add(weldPoint2.Handle);
							}
							weldPoint2.Connect(new FilerObject[2] { plate, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					if (plate2 != null)
					{
						double num29 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateLength : steelCoverPlateSpliceConfig_0.TopFlangePlateLength);
						if (flag4 && filerObject != null)
						{
							XYZ xYZ23 = xYZ - num29 / 4.0 / 304.8 * xYZ8 - num13 / 2.0 / 304.8 * source;
							WeldPoint weldPoint3 = new WeldPoint(new Point3d(xYZ23.X * 304.8, xYZ23.Y * 304.8, xYZ23.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint3.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint3.Handle))
							{
								list_1.Add(weldPoint3.Handle);
							}
							weldPoint3.Connect(new FilerObject[2] { plate2, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ24 = xYZ + num29 / 4.0 / 304.8 * xYZ8 - num13 / 2.0 / 304.8 * source;
							WeldPoint weldPoint4 = new WeldPoint(new Point3d(xYZ24.X * 304.8, xYZ24.Y * 304.8, xYZ24.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint4.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint4.Handle))
							{
								list_1.Add(weldPoint4.Handle);
							}
							weldPoint4.Connect(new FilerObject[2] { plate2, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					double num30 = ((steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth <= 10.0) ? ((num14 - num16 - 20.0) / 2.0) : steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth);
					double num31 = num16 / 2.0 + 5.0 + num30 / 2.0;
					if (plate5 != null)
					{
						if (flag4 && filerObject != null)
						{
							XYZ xYZ25 = xYZ - steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 + (num13 / 2.0 - num15) / 304.8 * source - num31 / 304.8 * xYZ10;
							WeldPoint weldPoint5 = new WeldPoint(new Point3d(xYZ25.X * 304.8, xYZ25.Y * 304.8, xYZ25.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint5.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint5.Handle))
							{
								list_1.Add(weldPoint5.Handle);
							}
							weldPoint5.Connect(new FilerObject[2] { plate5, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ26 = xYZ + steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 + (num13 / 2.0 - num15) / 304.8 * source - num31 / 304.8 * xYZ10;
							WeldPoint weldPoint6 = new WeldPoint(new Point3d(xYZ26.X * 304.8, xYZ26.Y * 304.8, xYZ26.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint6.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint6.Handle))
							{
								list_1.Add(weldPoint6.Handle);
							}
							weldPoint6.Connect(new FilerObject[2] { plate5, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					if (plate6 != null)
					{
						if (flag4 && filerObject != null)
						{
							XYZ xYZ27 = xYZ - steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 + (num13 / 2.0 - num15) / 304.8 * source + num31 / 304.8 * xYZ10;
							WeldPoint weldPoint7 = new WeldPoint(new Point3d(xYZ27.X * 304.8, xYZ27.Y * 304.8, xYZ27.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint7.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint7.Handle))
							{
								list_1.Add(weldPoint7.Handle);
							}
							weldPoint7.Connect(new FilerObject[2] { plate6, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ28 = xYZ + steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 + (num13 / 2.0 - num15) / 304.8 * source + num31 / 304.8 * xYZ10;
							WeldPoint weldPoint8 = new WeldPoint(new Point3d(xYZ28.X * 304.8, xYZ28.Y * 304.8, xYZ28.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint8.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint8.Handle))
							{
								list_1.Add(weldPoint8.Handle);
							}
							weldPoint8.Connect(new FilerObject[2] { plate6, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					if (plate7 != null)
					{
						if (flag4 && filerObject != null)
						{
							XYZ xYZ29 = xYZ - steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 - (num13 / 2.0 - num15) / 304.8 * source - num31 / 304.8 * xYZ10;
							WeldPoint weldPoint9 = new WeldPoint(new Point3d(xYZ29.X * 304.8, xYZ29.Y * 304.8, xYZ29.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint9.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint9.Handle))
							{
								list_1.Add(weldPoint9.Handle);
							}
							weldPoint9.Connect(new FilerObject[2] { plate7, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ30 = xYZ + steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 - (num13 / 2.0 - num15) / 304.8 * source - num31 / 304.8 * xYZ10;
							WeldPoint weldPoint10 = new WeldPoint(new Point3d(xYZ30.X * 304.8, xYZ30.Y * 304.8, xYZ30.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint10.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint10.Handle))
							{
								list_1.Add(weldPoint10.Handle);
							}
							weldPoint10.Connect(new FilerObject[2] { plate7, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					if (plate8 != null)
					{
						if (flag4 && filerObject != null)
						{
							XYZ xYZ31 = xYZ - steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 - (num13 / 2.0 - num15) / 304.8 * source + num31 / 304.8 * xYZ10;
							WeldPoint weldPoint11 = new WeldPoint(new Point3d(xYZ31.X * 304.8, xYZ31.Y * 304.8, xYZ31.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint11.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint11.Handle))
							{
								list_1.Add(weldPoint11.Handle);
							}
							weldPoint11.Connect(new FilerObject[2] { plate8, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag5 && filerObject2 != null)
						{
							XYZ xYZ32 = xYZ + steelCoverPlateSpliceConfig_0.InnerFlangePlateLength / 4.0 / 304.8 * xYZ8 - (num13 / 2.0 - num15) / 304.8 * source + num31 / 304.8 * xYZ10;
							WeldPoint weldPoint12 = new WeldPoint(new Point3d(xYZ32.X * 304.8, xYZ32.Y * 304.8, xYZ32.Z * 304.8), vector3d, vector3d3)
							{
								Thickness = steelCoverPlateSpliceConfig_0.FlangeWeldSize
							};
							weldPoint12.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint12.Handle))
							{
								list_1.Add(weldPoint12.Handle);
							}
							weldPoint12.Connect(new FilerObject[2] { plate8, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
				}
				(string, string, string) tuple3 = dY9sMRCor81(steelCoverPlateSpliceConfig_0.FlangeBoltType, steelCoverPlateSpliceConfig_0.FlangeBoltGrade, steelCoverPlateSpliceConfig_0.FlangeBoltAssembly);
				string item = tuple3.Item1;
				string item2 = tuple3.Item2;
				string item3 = tuple3.Item3;
				double result2 = 20.0;
				if (steelCoverPlateSpliceConfig_0.FlangeBoltDiameter.StartsWith("M") || steelCoverPlateSpliceConfig_0.FlangeBoltDiameter.StartsWith("m"))
				{
					double.TryParse(steelCoverPlateSpliceConfig_0.FlangeBoltDiameter.Substring(1), out result2);
				}
				if (flag3)
				{
					List<double> list12 = new List<double>();
					double num32 = steelCoverPlateSpliceConfig_0.FlangeBoltCenterGap / 2.0;
					for (int i = 0; i < steelCoverPlateSpliceConfig_0.FlangeBoltColsPerSide; i++)
					{
						double item4 = 0.0 - num32 - (double)i * steelCoverPlateSpliceConfig_0.FlangeBoltSpacingX;
						double item5 = num32 + (double)i * steelCoverPlateSpliceConfig_0.FlangeBoltSpacingX;
						if (flag6)
						{
							list12.Add(item4);
						}
						if (flag7)
						{
							list12.Add(item5);
						}
					}
					list12 = list12.Distinct().ToList();
					List<double> list13 = new List<double>();
					if (steelCoverPlateSpliceConfig_0.FlangeBoltNumRows != 2)
					{
						if (steelCoverPlateSpliceConfig_0.FlangeBoltNumRows != 4)
						{
							list13.Add(0.0);
						}
						else
						{
							double flangeBoltGauge = steelCoverPlateSpliceConfig_0.FlangeBoltGauge;
							double num33 = steelCoverPlateSpliceConfig_0.FlangeBoltGauge + 50.0;
							list13.Add((0.0 - num33) / 2.0);
							list13.Add((0.0 - flangeBoltGauge) / 2.0);
							list13.Add(flangeBoltGauge / 2.0);
							list13.Add(num33 / 2.0);
						}
					}
					else
					{
						list13.Add((0.0 - steelCoverPlateSpliceConfig_0.FlangeBoltGauge) / 2.0);
						list13.Add(steelCoverPlateSpliceConfig_0.FlangeBoltGauge / 2.0);
					}
					if (plate != null)
					{
						double num34 = ((!steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled) ? 0.0 : steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness);
						foreach (double item12 in list12)
						{
							foreach (double item13 in list13)
							{
								FinitRectScrewBoltPattern finitRectScrewBoltPattern;
								if (steelCoverPlateSpliceConfig_0.FlangeBoltInverted)
								{
									XYZ xYZ33 = xYZ + item12 / 304.8 * xYZ8 + (num13 / 2.0 - num15 - num34 - 0.5) / 304.8 * source + item13 / 304.8 * xYZ10;
									Point3d point3d9 = new Point3d(xYZ33.X * 304.8, xYZ33.Y * 304.8, xYZ33.Z * 304.8);
									finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(point3d9, point3d9, vector3d3, vector3d);
								}
								else
								{
									XYZ xYZ33 = xYZ + item12 / 304.8 * xYZ8 + (num13 / 2.0 + steelCoverPlateSpliceConfig_0.TopFlangePlateThickness + 0.5) / 304.8 * source + item13 / 304.8 * xYZ10;
									Point3d point3d10 = new Point3d(xYZ33.X * 304.8, xYZ33.Y * 304.8, xYZ33.Z * 304.8);
									finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(point3d10, point3d10, vector3d, vector3d3);
								}
								finitRectScrewBoltPattern.Nx = 1;
								finitRectScrewBoltPattern.Ny = 1;
								finitRectScrewBoltPattern.Dx = 0.0;
								finitRectScrewBoltPattern.Dy = 0.0;
								finitRectScrewBoltPattern.Standard = item;
								finitRectScrewBoltPattern.Grade = item2;
								finitRectScrewBoltPattern.ScrewDiameter = result2;
								finitRectScrewBoltPattern.BoltAssembly = item3;
								finitRectScrewBoltPattern.IsInverted = false;
								finitRectScrewBoltPattern.WriteToDb();
								if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
								{
									list_1.Add(finitRectScrewBoltPattern.Handle);
								}
								List<FilerObject> list14 = new List<FilerObject> { plate };
								if (item13 < 0.0 && plate5 != null)
								{
									list14.Add(plate5);
								}
								if (item13 > 0.0 && plate6 != null)
								{
									list14.Add(plate6);
								}
								if (!(item12 >= 0.0) && filerObject != null)
								{
									list14.Add(filerObject);
								}
								if (!(item12 <= 0.0) && filerObject2 != null)
								{
									list14.Add(filerObject2);
								}
								finitRectScrewBoltPattern.Connect(list14.ToArray(), AtomicElement.eAssemblyLocation.kInShop);
								kVIsMP6tHbm($"Top Bolt at ({item12:F1}, {item13:F1}) connected {list14.Count} items (Inverted={steelCoverPlateSpliceConfig_0.FlangeBoltInverted}). Handle={finitRectScrewBoltPattern.Handle}");
							}
						}
					}
					if (plate2 != null)
					{
						double num35 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateThickness : steelCoverPlateSpliceConfig_0.TopFlangePlateThickness);
						double num36 = ((!steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled) ? 0.0 : steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness);
						foreach (double item14 in list12)
						{
							foreach (double item15 in list13)
							{
								FinitRectScrewBoltPattern finitRectScrewBoltPattern2;
								if (steelCoverPlateSpliceConfig_0.FlangeBoltInverted)
								{
									XYZ xYZ34 = xYZ + item14 / 304.8 * xYZ8 - (num13 / 2.0 - num15 - num36 - 0.5) / 304.8 * source + item15 / 304.8 * xYZ10;
									Point3d point3d11 = new Point3d(xYZ34.X * 304.8, xYZ34.Y * 304.8, xYZ34.Z * 304.8);
									finitRectScrewBoltPattern2 = new FinitRectScrewBoltPattern(point3d11, point3d11, vector3d, vector3d3);
								}
								else
								{
									XYZ xYZ34 = xYZ + item14 / 304.8 * xYZ8 - (num13 / 2.0 + num35 + 0.5) / 304.8 * source + item15 / 304.8 * xYZ10;
									Point3d point3d12 = new Point3d(xYZ34.X * 304.8, xYZ34.Y * 304.8, xYZ34.Z * 304.8);
									finitRectScrewBoltPattern2 = new FinitRectScrewBoltPattern(point3d12, point3d12, vector3d3, vector3d);
								}
								finitRectScrewBoltPattern2.Nx = 1;
								finitRectScrewBoltPattern2.Ny = 1;
								finitRectScrewBoltPattern2.Dx = 0.0;
								finitRectScrewBoltPattern2.Dy = 0.0;
								finitRectScrewBoltPattern2.Standard = item;
								finitRectScrewBoltPattern2.Grade = item2;
								finitRectScrewBoltPattern2.ScrewDiameter = result2;
								finitRectScrewBoltPattern2.BoltAssembly = item3;
								finitRectScrewBoltPattern2.IsInverted = false;
								finitRectScrewBoltPattern2.WriteToDb();
								if (!string.IsNullOrEmpty(finitRectScrewBoltPattern2.Handle))
								{
									list_1.Add(finitRectScrewBoltPattern2.Handle);
								}
								List<FilerObject> list15 = new List<FilerObject> { plate2 };
								if (item15 < 0.0 && plate7 != null)
								{
									list15.Add(plate7);
								}
								if (item15 > 0.0 && plate8 != null)
								{
									list15.Add(plate8);
								}
								if (!(item14 >= 0.0) && filerObject != null)
								{
									list15.Add(filerObject);
								}
								if (!(item14 <= 0.0) && filerObject2 != null)
								{
									list15.Add(filerObject2);
								}
								finitRectScrewBoltPattern2.Connect(list15.ToArray(), AtomicElement.eAssemblyLocation.kInShop);
								kVIsMP6tHbm($"Bot Bolt at ({item14:F1}, {item15:F1}) connected {list15.Count} items (Inverted={steelCoverPlateSpliceConfig_0.FlangeBoltInverted}). Handle={finitRectScrewBoltPattern2.Handle}");
							}
						}
					}
				}
				if (flag8)
				{
					double webPlateLength2 = steelCoverPlateSpliceConfig_0.WebPlateLength;
					if (plate3 != null)
					{
						if (flag10 && filerObject != null)
						{
							XYZ xYZ35 = xYZ - webPlateLength2 / 4.0 / 304.8 * xYZ8 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source - num16 / 2.0 / 304.8 * xYZ10;
							WeldPoint weldPoint13 = new WeldPoint(new Point3d(xYZ35.X * 304.8, xYZ35.Y * 304.8, xYZ35.Z * 304.8), vector3d, vector3d2)
							{
								Thickness = steelCoverPlateSpliceConfig_0.WebWeldSize
							};
							weldPoint13.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint13.Handle))
							{
								list_1.Add(weldPoint13.Handle);
							}
							weldPoint13.Connect(new FilerObject[2] { plate3, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag11 && filerObject2 != null)
						{
							XYZ xYZ36 = xYZ + webPlateLength2 / 4.0 / 304.8 * xYZ8 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source - num16 / 2.0 / 304.8 * xYZ10;
							WeldPoint weldPoint14 = new WeldPoint(new Point3d(xYZ36.X * 304.8, xYZ36.Y * 304.8, xYZ36.Z * 304.8), vector3d, vector3d2)
							{
								Thickness = steelCoverPlateSpliceConfig_0.WebWeldSize
							};
							weldPoint14.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint14.Handle))
							{
								list_1.Add(weldPoint14.Handle);
							}
							weldPoint14.Connect(new FilerObject[2] { plate3, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
					if (plate4 != null)
					{
						if (flag10 && filerObject != null)
						{
							XYZ xYZ37 = xYZ - webPlateLength2 / 4.0 / 304.8 * xYZ8 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source + num16 / 2.0 / 304.8 * xYZ10;
							WeldPoint weldPoint15 = new WeldPoint(new Point3d(xYZ37.X * 304.8, xYZ37.Y * 304.8, xYZ37.Z * 304.8), vector3d, vector3d2)
							{
								Thickness = steelCoverPlateSpliceConfig_0.WebWeldSize
							};
							weldPoint15.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint15.Handle))
							{
								list_1.Add(weldPoint15.Handle);
							}
							weldPoint15.Connect(new FilerObject[2] { plate4, filerObject }, AtomicElement.eAssemblyLocation.kInShop);
						}
						if (flag11 && filerObject2 != null)
						{
							XYZ xYZ38 = xYZ + webPlateLength2 / 4.0 / 304.8 * xYZ8 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY / 304.8 * source + num16 / 2.0 / 304.8 * xYZ10;
							WeldPoint weldPoint16 = new WeldPoint(new Point3d(xYZ38.X * 304.8, xYZ38.Y * 304.8, xYZ38.Z * 304.8), vector3d, vector3d2)
							{
								Thickness = steelCoverPlateSpliceConfig_0.WebWeldSize
							};
							weldPoint16.WriteToDb();
							if (!string.IsNullOrEmpty(weldPoint16.Handle))
							{
								list_1.Add(weldPoint16.Handle);
							}
							weldPoint16.Connect(new FilerObject[2] { plate4, filerObject2 }, AtomicElement.eAssemblyLocation.kInShop);
						}
					}
				}
				if ((plate3 != null || plate4 != null) & flag9)
				{
					string standard;
					string grade;
					string boltAssembly;
					if (!steelCoverPlateSpliceConfig_0.SyncWebBoltsWithFlange)
					{
						(standard, grade, boltAssembly) = dY9sMRCor81(steelCoverPlateSpliceConfig_0.WebBoltType, steelCoverPlateSpliceConfig_0.WebBoltGrade, steelCoverPlateSpliceConfig_0.WebBoltAssembly);
					}
					else
					{
						string text = item2;
						string text2 = item3;
						boltAssembly = text2;
						grade = text;
						standard = item;
					}
					double result3 = result2;
					if (!steelCoverPlateSpliceConfig_0.SyncWebBoltsWithFlange && (steelCoverPlateSpliceConfig_0.WebBoltDiameter.StartsWith("M") || steelCoverPlateSpliceConfig_0.WebBoltDiameter.StartsWith("m")))
					{
						double.TryParse(steelCoverPlateSpliceConfig_0.WebBoltDiameter.Substring(1), out result3);
					}
					List<double> list16 = new List<double>();
					double num37 = steelCoverPlateSpliceConfig_0.WebBoltCenterGap / 2.0;
					for (int j = 0; j < steelCoverPlateSpliceConfig_0.WebBoltColsPerSide; j++)
					{
						double item6 = 0.0 - num37 - (double)j * steelCoverPlateSpliceConfig_0.WebBoltSpacingX;
						double item7 = num37 + (double)j * steelCoverPlateSpliceConfig_0.WebBoltSpacingX;
						if (flag12)
						{
							list16.Add(item6);
						}
						if (flag13)
						{
							list16.Add(item7);
						}
					}
					list16 = list16.Distinct().ToList();
					list16 = list16.Distinct().ToList();
					List<double> list17 = new List<double>();
					int num38 = Math.Max(1, steelCoverPlateSpliceConfig_0.WebBoltNumRows);
					double num39 = steelCoverPlateSpliceConfig_0.WebBoltSpacingY;
					if (!(num39 > 5.0))
					{
						num39 = (((steelCoverPlateSpliceConfig_0.WebPlateHeight <= 10.0) ? (num13 - 2.0 * num15 - 20.0) : steelCoverPlateSpliceConfig_0.WebPlateHeight) - 2.0 * steelCoverPlateSpliceConfig_0.WebBoltEdgeY) / (double)Math.Max(1, num38 - 1);
					}
					for (int k = 0; k < num38; k++)
					{
						double item8 = (0.0 - (double)(num38 - 1) * num39) / 2.0 + (double)k * num39 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY;
						list17.Add(item8);
					}
					foreach (double item16 in list16)
					{
						foreach (double item17 in list17)
						{
							FinitRectScrewBoltPattern finitRectScrewBoltPattern3;
							if (steelCoverPlateSpliceConfig_0.WebBoltInverted)
							{
								if (!(plate4 != null))
								{
									XYZ xYZ39 = xYZ + item16 / 304.8 * xYZ8 + item17 / 304.8 * source - (num16 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness + 0.5) / 304.8 * xYZ10;
									Point3d point3d13 = new Point3d(xYZ39.X * 304.8, xYZ39.Y * 304.8, xYZ39.Z * 304.8);
									finitRectScrewBoltPattern3 = new FinitRectScrewBoltPattern(point3d13, point3d13, vector3d, vector3d2);
								}
								else
								{
									XYZ xYZ40 = xYZ + item16 / 304.8 * xYZ8 + item17 / 304.8 * source + (num16 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness + 0.5) / 304.8 * xYZ10;
									Point3d point3d14 = new Point3d(xYZ40.X * 304.8, xYZ40.Y * 304.8, xYZ40.Z * 304.8);
									finitRectScrewBoltPattern3 = new FinitRectScrewBoltPattern(point3d14, point3d14, vector3d2, vector3d);
								}
							}
							else if (!(plate3 != null))
							{
								XYZ xYZ41 = xYZ + item16 / 304.8 * xYZ8 + item17 / 304.8 * source + (num16 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness + 0.5) / 304.8 * xYZ10;
								Point3d point3d15 = new Point3d(xYZ41.X * 304.8, xYZ41.Y * 304.8, xYZ41.Z * 304.8);
								finitRectScrewBoltPattern3 = new FinitRectScrewBoltPattern(point3d15, point3d15, vector3d2, vector3d);
							}
							else
							{
								XYZ xYZ42 = xYZ + item16 / 304.8 * xYZ8 + item17 / 304.8 * source - (num16 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness + 0.5) / 304.8 * xYZ10;
								Point3d point3d16 = new Point3d(xYZ42.X * 304.8, xYZ42.Y * 304.8, xYZ42.Z * 304.8);
								finitRectScrewBoltPattern3 = new FinitRectScrewBoltPattern(point3d16, point3d16, vector3d, vector3d2);
							}
							finitRectScrewBoltPattern3.Nx = 1;
							finitRectScrewBoltPattern3.Ny = 1;
							finitRectScrewBoltPattern3.Dx = 0.0;
							finitRectScrewBoltPattern3.Dy = 0.0;
							finitRectScrewBoltPattern3.Standard = standard;
							finitRectScrewBoltPattern3.Grade = grade;
							finitRectScrewBoltPattern3.ScrewDiameter = result3;
							finitRectScrewBoltPattern3.BoltAssembly = boltAssembly;
							finitRectScrewBoltPattern3.IsInverted = false;
							finitRectScrewBoltPattern3.WriteToDb();
							if (!string.IsNullOrEmpty(finitRectScrewBoltPattern3.Handle))
							{
								list_1.Add(finitRectScrewBoltPattern3.Handle);
							}
							List<FilerObject> list18 = new List<FilerObject>();
							if (plate3 != null)
							{
								list18.Add(plate3);
							}
							if (plate4 != null)
							{
								list18.Add(plate4);
							}
							if (!(item16 >= 0.0) && filerObject != null)
							{
								list18.Add(filerObject);
							}
							if (!(item16 <= 0.0) && filerObject2 != null)
							{
								list18.Add(filerObject2);
							}
							finitRectScrewBoltPattern3.Connect(list18.ToArray(), AtomicElement.eAssemblyLocation.kInShop);
							kVIsMP6tHbm($"Web Bolt at ({item16:F1}, {item17:F1}) connected {list18.Count} items. Handle={finitRectScrewBoltPattern3.Handle}");
						}
					}
				}
				fabricationTransaction.Commit();
				kVIsMP6tHbm($"Hoan tat tao lien ket. Tong so doi tuong Advance Steel: {list_1.Count}");
				LogHelper.Log($"SteelCoverPlateSpliceService: Hoan tat tao lien ket. Sinh {list_1.Count} doi tuong Advance Steel.");
				goto end_IL_0901;
				IL_0937:
				if ((object)filerObject2 != null)
				{
					obj2 = filerObject2.Handle;
					if (obj2 != null)
					{
						goto IL_0951;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "NULL";
				goto IL_0951;
				end_IL_0901:;
			}
			steelCoverPlateSpliceConfig_0.CreatedHandles = list_1;
			steelCoverPlateSpliceConfig_0.Beam1Id = familyInstance.Id.bqynAg4Pog4().ToString();
			steelCoverPlateSpliceConfig_0.Beam2Id = familyInstance2.Id.bqynAg4Pog4().ToString();
			SteelCoverPlateSpliceStorage.r2aTHhS6X5o(familyInstance, steelCoverPlateSpliceConfig_0);
			SteelCoverPlateSpliceStorage.lDETHQKFnuZ(steelCoverPlateSpliceConfig_0);
			return true;
		}
		catch (Exception ex6)
		{
			LastErrorMessage = ex6.Message;
			LogHelper.dJPnYzDI6v1("SteelCoverPlateSpliceService: Loi nghiem trong khi tao lien ket: ", ex6);
			return false;
		}
	}

	public static void kVIsMP6tHbm(string string_1)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "SteelCoverPlateSplice.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	public static (string, string, string) dY9sMRCor81(string string_1, string string_2, string string_3)
	{
		string text = string_1 ?? "ASTM A325";
		if (!(text == "DIN 7990"))
		{
			if (!(text == "ISO 4014"))
			{
				if (text.Contains("TCVN") || text.Contains("HSC"))
				{
					text = "4014";
				}
				else if (!text.Contains("A325"))
				{
					if (text.Contains("A490"))
					{
						text = "ASTM A490";
					}
				}
				else
				{
					text = "ASTM A325";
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
		string item = string_2 ?? "10.9";
		switch (text)
		{
		case "ASTM A325":
		case "ASTM A490":
			item = "10.9";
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
			item = text2;
			break;
		}
		case "4014":
			item = ((!(string_2 == "8.8")) ? "10.9" : "8.8");
			break;
		}
		string item2 = "Mu2S";
		if (!string.IsNullOrEmpty(string_3))
		{
			if (string_3.Contains("1"))
			{
				item2 = "MuS";
			}
			else
			{
				item2 = ((!string_3.Contains("Khong") && !string_3.Contains("None")) ? "Mu2S" : "Mu");
			}
		}
		return (text, item, item2);
	}

	public static Point3d teEsMJI8WsU(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	public static List<Solid> fissMDrp7SO(Element element_0)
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
				l6NsMbNQ8iG(geometryElement, Transform.Identity, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void l6NsMbNQ8iG(GeometryElement geometryElement_0, Transform transform_0, List<Solid> list_0)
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
					l6NsMbNQ8iG(instanceGeometry, transform_0, list_0);
				}
				if (list_0.Count == count)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						l6NsMbNQ8iG(symbolGeometry, transform_1, list_0);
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

	public static bool rNPsMvLXyLN(Element element_0, List<Solid> list_0, out XYZ xyz_0, out XYZ xyz_1, out XYZ xyz_2, out double double_0)
	{
		xyz_0 = XYZ.Zero;
		xyz_1 = XYZ.Zero;
		xyz_2 = XYZ.BasisX;
		double_0 = 1000.0;
		if (element_0 != null)
		{
			if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
			{
				if (element_0.Location is LocationPoint { Point: var point })
				{
					BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						xyz_0 = new XYZ(point.X, point.Y, boundingBoxXYZ.Min.Z);
						xyz_1 = new XYZ(point.X, point.Y, boundingBoxXYZ.Max.Z);
						xyz_2 = (xyz_1 - xyz_0).Normalize();
						double_0 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
						return true;
					}
				}
				return false;
			}
			xyz_0 = locationCurve.Curve.GetEndPoint(0);
			xyz_1 = locationCurve.Curve.GetEndPoint(1);
			xyz_2 = (xyz_1 - xyz_0).Normalize();
			double_0 = xyz_0.DistanceTo(xyz_1) * 304.8;
			return true;
		}
		return false;
	}

	public static XYZ QF8sMBQgdg9(XYZ xyz_0, object object_1, XYZ xyz_1, object object_2)
	{
		XYZ[] array = new XYZ[2]
		{
			xyz_0,
			(XYZ)object_1
		};
		XYZ[] array2 = new XYZ[2]
		{
			xyz_1,
			(XYZ)object_2
		};
		double num = double.MaxValue;
		XYZ xYZ = xyz_0;
		XYZ xYZ2 = xyz_1;
		XYZ[] array3 = array;
		foreach (XYZ xYZ3 in array3)
		{
			XYZ[] array4 = array2;
			foreach (XYZ xYZ4 in array4)
			{
				double num2 = xYZ3.DistanceTo(xYZ4);
				if (!(num2 >= num))
				{
					num = num2;
					xYZ = xYZ3;
					xYZ2 = xYZ4;
				}
			}
		}
		return (xYZ + xYZ2) / 2.0;
	}

	public static XYZ UiYsMGvWhCA(Instance instance_0, XYZ xyz_0)
	{
		XYZ xYZ = new XYZ(0.0, 0.0, 1.0);
		if (Math.Abs(xyz_0.Z) <= 0.85)
		{
			XYZ xYZ2 = instance_0.GetTransform().BasisZ;
			if (xYZ2.GetLength() <= 0.5 || !(Math.Abs(xYZ2.DotProduct(xyz_0)) < 0.2))
			{
				XYZ xYZ3 = xYZ - xyz_0 * xYZ.DotProduct(xyz_0);
				if (xYZ3.GetLength() <= 0.0001)
				{
					return new XYZ(0.0, 1.0, 0.0);
				}
				return xYZ3.Normalize();
			}
			if (!(xYZ2.Z >= 0.0))
			{
				xYZ2 = -xYZ2;
			}
			return xYZ2.Normalize();
		}
		XYZ basisY = instance_0.GetTransform().BasisY;
		if (!(basisY.GetLength() <= 0.5))
		{
			XYZ xYZ4 = basisY.Normalize();
			if (Math.Abs(xYZ4.DotProduct(xyz_0)) < 0.2)
			{
				return xYZ4;
			}
		}
		return new XYZ(0.0, 1.0, 0.0);
	}

	public static omfMme3x4ZWNAyP9rgdr iPUsMhNSxS2(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		omfMme3x4ZWNAyP9rgdr omfMme3x4ZWNAyP9rgdr2 = new omfMme3x4ZWNAyP9rgdr();
		if (list_0 == null || list_0.Count == 0)
		{
			return omfMme3x4ZWNAyP9rgdr2;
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
				omfMme3x4ZWNAyP9rgdr2.IsSolidProbeSuccess = false;
				return omfMme3x4ZWNAyP9rgdr2;
			}
			omfMme3x4ZWNAyP9rgdr2.TotalDepth = num13;
			omfMme3x4ZWNAyP9rgdr2.FlangeWidth = num14;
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
			omfMme3x4ZWNAyP9rgdr2.WebThickness = num22;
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
			omfMme3x4ZWNAyP9rgdr2.FlangeThickness = flangeThickness;
			omfMme3x4ZWNAyP9rgdr2.IsSolidProbeSuccess = true;
			return omfMme3x4ZWNAyP9rgdr2;
		}
		omfMme3x4ZWNAyP9rgdr2.IsSolidProbeSuccess = false;
		return omfMme3x4ZWNAyP9rgdr2;
	}

	public static void NZRsMwhyTST(List<Solid>? solids, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, out double double_1, out double double_2)
	{
		double_1 = 999999.0;
		double_2 = -999999.0;
		if (solids != null && solids.Count > 0)
		{
			foreach (Solid solid in solids)
			{
				if (solid == null || solid.Faces == null || solid.Faces.IsEmpty || solid.Volume < 1E-06)
				{
					continue;
				}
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

	public static void mQbsMQd3UB5(List<Solid>? solids, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, out double double_1, out double double_2)
	{
		double_1 = 999999.0;
		double_2 = -999999.0;
		if (solids != null && solids.Count > 0)
		{
			foreach (Solid solid in solids)
			{
				if (solid == null || solid.Faces == null || solid.Faces.IsEmpty || solid.Volume < 1E-06)
				{
					continue;
				}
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
		if (!(double_1 <= double_2) || !(Math.Abs(double_2 - double_1) >= 1.0))
		{
			double_1 = (0.0 - double_0) / 2.0;
			double_2 = double_0 / 2.0;
		}
	}

	public static (double, double, double, double, double) itEsM6qePmP(object? object_1, XYZ? xyz_0 = null, XYZ? xyz_1 = null, FamilySymbol? familySymbol_0 = null)
	{
		double num = 300.0;
		double num2 = 150.0;
		double num3 = 10.0;
		double num4 = 6.0;
		double item = 0.0;
		bool flag = false;
		if (object_1 != null && xyz_0 != null && xyz_1 != null)
		{
			try
			{
				List<Solid> list = fissMDrp7SO((Element)object_1);
				if (list != null && list.Count > 0)
				{
					Transform transform = ((Instance)object_1).GetTransform();
					omfMme3x4ZWNAyP9rgdr omfMme3x4ZWNAyP9rgdr2 = iPUsMhNSxS2(list, xyz_0, xyz_1, transform, 30.0);
					if (omfMme3x4ZWNAyP9rgdr2.IsSolidProbeSuccess)
					{
						num = omfMme3x4ZWNAyP9rgdr2.TotalDepth;
						num2 = omfMme3x4ZWNAyP9rgdr2.FlangeWidth;
						num3 = omfMme3x4ZWNAyP9rgdr2.FlangeThickness;
						num4 = omfMme3x4ZWNAyP9rgdr2.WebThickness;
						flag = true;
						LogHelper.Log($"SteelCoverPlateSpliceService: Pure Solid 3D Probe thanh cong cho element ID {((Element)object_1).Id.bqynAg4Pog4()}: H={num:F1}, B={num2:F1}, tf={num3:F1}, tw={num4:F1}");
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k($"Khong the probe Solid cho element ID {((Element)object_1).Id.bqynAg4Pog4()}: {ex.Message}");
			}
		}
		if (!flag)
		{
			FamilySymbol familySymbol = familySymbol_0 ?? ((FamilyInstance)object_1)?.Symbol;
			if (familySymbol != null)
			{
				try
				{
					if (familySymbol.CanHaveStructuralSection())
					{
						StructuralSection structuralSection = familySymbol.GetStructuralSection();
						if (structuralSection != null)
						{
							if (!(structuralSection is StructuralSectionHotRolled structuralSectionHotRolled))
							{
								if (!(structuralSection is StructuralSectionGeneralI structuralSectionGeneralI))
								{
									if (structuralSection is StructuralSectionRectangular structuralSectionRectangular)
									{
										num = structuralSectionRectangular.Height * 304.8;
										num2 = structuralSectionRectangular.Width * 304.8;
										num3 = 10.0;
										num4 = 6.0;
										flag = true;
									}
								}
								else
								{
									num = structuralSectionGeneralI.Height * 304.8;
									num2 = structuralSectionGeneralI.Width * 304.8;
									num3 = structuralSectionGeneralI.FlangeThickness * 304.8;
									num4 = structuralSectionGeneralI.WebThickness * 304.8;
									item = structuralSectionGeneralI.WebFillet * 304.8;
									flag = true;
								}
							}
							else
							{
								num = structuralSectionHotRolled.Height * 304.8;
								num2 = structuralSectionHotRolled.Width * 304.8;
								num3 = structuralSectionHotRolled.FlangeThickness * 304.8;
								num4 = structuralSectionHotRolled.WebThickness * 304.8;
								item = structuralSectionHotRolled.WebFillet * 304.8;
								flag = true;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					LogHelper.WjZndVAcK3k("Khong the doc StructuralSection qua API: " + ex2.Message);
				}
			}
		}
		if (!flag)
		{
			FamilySymbol familySymbol2 = familySymbol_0 ?? ((FamilyInstance)object_1)?.Symbol;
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
			double? num5 = SrCsMXhqgwv((Element?)object_1, familySymbol2, paramNames);
			double? num6 = SrCsMXhqgwv((Element?)object_1, familySymbol2, paramNames2);
			double? num7 = SrCsMXhqgwv((Element?)object_1, familySymbol2, paramNames3);
			double? num8 = SrCsMXhqgwv((Element?)object_1, familySymbol2, paramNames4);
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
			if (familySymbol2 != null)
			{
				Match match = Regex.Match(familySymbol2.Name, "(\\d+)[xX*](\\d+)[xX*]([\\d.]+)[xX*]([\\d.]+)");
				if (match.Success)
				{
					double.TryParse(match.Groups[1].Value, out var result);
					double.TryParse(match.Groups[2].Value, out var result2);
					double.TryParse(match.Groups[3].Value, out var result3);
					double.TryParse(match.Groups[4].Value, out var result4);
					if (!(result <= 10.0))
					{
						num = result;
					}
					if (!(result2 <= 10.0))
					{
						num2 = result2;
					}
					if (!(result3 <= 1.0))
					{
						num4 = result3;
					}
					if (result4 > 1.0)
					{
						num3 = result4;
					}
				}
			}
		}
		return (num, num2, num3, num4, item);
	}

	public static (double, double, double, double, double) ruUsMrtTVQW(object? object_1, FamilySymbol? familySymbol_0)
	{
		return itEsM6qePmP(object_1, null, null, familySymbol_0);
	}

	private static double? SrCsMXhqgwv(Element? element_0, Element? element_1, string[] paramNames)
	{
		if (element_0 != null)
		{
			string[] array = paramNames;
			foreach (string name in array)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					double num = parameter.AsDouble() * 304.8;
					if (num > 0.001)
					{
						return num;
					}
				}
			}
		}
		if (element_1 != null)
		{
			string[] array = paramNames;
			foreach (string name2 in array)
			{
				Parameter parameter2 = element_1.LookupParameter(name2);
				if (parameter2 != null && parameter2.StorageType == StorageType.Double)
				{
					double num2 = parameter2.AsDouble() * 304.8;
					if (num2 > 0.001)
					{
						return num2;
					}
				}
			}
		}
		return null;
	}

	public static FilerObject? x3csM0TAivP(Autodesk.Revit.DB.Document document_0, Reference reference_0)
	{
		try
		{
			if (reference_0 == null)
			{
				return null;
			}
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
					return FilerObject.GetFilerObjectByHandle(currentDatabase.getUidDictionary().GetHandle(fabricationUniqueID));
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi lay FilerObject: " + ex.Message);
			kVIsMP6tHbm("Loi khi lay FilerObject: " + ex.Message);
		}
		return null;
	}

	static SteelCoverPlateSpliceService()
	{
		YOIsM2p4S2I = "";
	}

	internal static bool fqIb4wwLS6QmjbOoItgB()
	{
		return YsEVFqwLySaM0J3W2ffD == null;
	}
}
