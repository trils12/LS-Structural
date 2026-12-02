using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Autodesk.AdvanceSteel.CADAccess;
using Autodesk.AdvanceSteel.ConstructionTypes;
using Autodesk.AdvanceSteel.DocumentManagement;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class SteelBeamOverColumnService
{
	[CompilerGenerated]
	private static string QLHsxsBxHse;

	private static object G4Awu8wLKZoEo7gwgG8U;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return QLHsxsBxHse;
		}
		[CompilerGenerated]
		set
		{
			QLHsxsBxHse = value;
		}
	}

	public static bool Thes90lgJb8(Autodesk.Revit.DB.Document document_0, Element element_0, Element element_1, FamilyInstance? familyInstance_0, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0, out List<string> list_1)
	{
		LastErrorMessage = "";
		list_1 = new List<string>();
		using FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Dam Gac Dinh Cot");
		try
		{
			LogHelper.Log("SteelBeamOverColumnService: Bat dau tao lien ket dam gac dinh cot");
			FamilyInstance familyInstance = (FamilyInstance)((document_0.GetElement(element_0.Id) as FamilyInstance) ?? element_0);
			FamilyInstance familyInstance2 = (FamilyInstance)((document_0.GetElement(element_1.Id) as FamilyInstance) ?? element_1);
			FamilyInstance familyInstance3 = ((familyInstance_0 != null) ? ((document_0.GetElement(familyInstance_0.Id) as FamilyInstance) ?? familyInstance_0) : null);
			if (familyInstance3 == null || familyInstance3.Id.bqynAg4Pog4() != familyInstance2.Id.bqynAg4Pog4())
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
						catch
						{
						}
					}
				}
				bool flag = (steelBeamOverColumnConfig_0.IsConcreteColumn = SteelColumnTopRafterService.HgEs9hQktxg(document_0, familyInstance));
				if (!flag)
				{
					List<Solid> list = SteelColumnTopRafterService.lw7s9vjjCyh(familyInstance);
					List<Solid> list2 = SteelColumnTopRafterService.lw7s9vjjCyh(familyInstance2);
					List<Solid> solids = ((familyInstance3 != null) ? SteelColumnTopRafterService.lw7s9vjjCyh(familyInstance3) : new List<Solid>());
					var (num, num2, num3, num4) = SteelColumnTopRafterService.j8gs9D72vyX(familyInstance, list);
					var (num5, num6, num7, num8) = lMKs9ykd6oF(familyInstance2, list2);
					double num9;
					double num10;
					double double_;
					double double_2;
					double double_3;
					double double_4;
					if (familyInstance3 != null)
					{
						(num9, num10, double_, double_2) = lMKs9ykd6oF(familyInstance3, solids);
					}
					else
					{
						double num11 = num6;
						double_3 = num7;
						double_4 = num8;
						double_2 = double_4;
						double_ = double_3;
						num10 = num11;
						num9 = num5;
					}
					LogHelper.Log($"BeamOverColumn section: col H={num:F1} B={num2:F1}; beam1 H={num5:F1} B={num6:F1}; beam2 H={num9:F1} B={num10:F1}");
					FilerObject filerObject = QaEsxn0IupP(document_0, new Reference(familyInstance));
					FilerObject filerObject2 = QaEsxn0IupP(document_0, new Reference(familyInstance2));
					FilerObject filerObject3 = ((familyInstance3 != null) ? QaEsxn0IupP(document_0, new Reference(familyInstance3)) : null);
					if (filerObject == null || filerObject2 == null)
					{
						LastErrorMessage = "Khong the khoi tao doi tuong Advance Steel FilerObject cho Cot hoac Dam.";
						LogHelper.dJPnYzDI6v1(QLHsxsBxHse);
						fabricationTransaction.CancelTransaction();
						return false;
					}
					if (steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted || !(filerObject3 == null))
					{
						Transform totalTransform = familyInstance.GetTotalTransform();
						XYZ origin = totalTransform.Origin;
						XYZ xYZ = totalTransform.BasisZ.Normalize();
						XYZ xYZ2 = totalTransform.BasisX.Normalize();
						XYZ xYZ3 = totalTransform.BasisY.Normalize();
						familyInstance2.GetTotalTransform();
						XYZ xYZ4 = XYZ.BasisX;
						if (familyInstance2.Location is LocationCurve locationCurve)
						{
							xYZ4 = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
						}
						double num12 = (steelBeamOverColumnConfig_0.SlopeAngleDeg = Math.Abs(Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ4.Z)))) * 180.0 / Math.PI);
						steelBeamOverColumnConfig_0.IsSlopedCap = steelBeamOverColumnConfig_0.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted && num12 > 0.05;
						Vector3d vector3d_ = new Vector3d(xYZ2.X, xYZ2.Y, xYZ2.Z);
						Vector3d vector3d = new Vector3d(xYZ3.X, xYZ3.Y, xYZ3.Z);
						Vector3d vector3d2 = new Vector3d(xYZ.X, xYZ.Y, xYZ.Z);
						SteelColumnTopRafterService.ea2s9Gur683(list, origin, xYZ2, xYZ3, xYZ, out var double_5, out var double_6, out var double_7, out var double_8, out double_4, out var double_9);
						XYZ xyz_ = origin + xYZ * (double_9 / 304.8);
						XYZ xyz_2 = xYZ2;
						XYZ xyz_3 = xYZ3;
						XYZ xyz_4 = xYZ;
						double double_10 = (0.0 - num) / 2.0;
						double double_11 = num / 2.0;
						XYZ xyz_5 = xYZ2;
						XYZ xyz_6 = xYZ3;
						XYZ xyz_7 = xyz_;
						XYZ xyz_8 = XYZ.Zero;
						XYZ xyz_9 = XYZ.Zero;
						XYZ xyz_10 = XYZ.Zero;
						XYZ xyz_11 = XYZ.Zero;
						if (steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted || familyInstance3 == null)
						{
							if (steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo02aSlopedFlangeBolted)
							{
								if (steelBeamOverColumnConfig_0.JointMode == BeamOverColumnJointMode.Keo03WebPlate || steelBeamOverColumnConfig_0.JointMode == BeamOverColumnJointMode.Keo03aWebPlateOnCap || steelBeamOverColumnConfig_0.JointMode == BeamOverColumnJointMode.Keo03bDirectWebSeat)
								{
									XYZ xyz_12 = origin + xYZ2 * ((double_5 + double_6) / 2.0 / 304.8) + xYZ3 * ((double_7 + double_8) / 2.0 / 304.8);
									if (!acns9IxJ7MO(familyInstance2, list2, list, xyz_12, xYZ, num5, 0.0, out xyz_7, out xyz_5, out xyz_6, out var _, out double_4, out double_3))
									{
										throw new InvalidOperationException("Khong xac dinh duoc mat duoi dam tai tim cot cho Keo 03/03a/03b.");
									}
									double value = ((steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo03WebPlate && steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo03bDirectWebSeat) ? (Math.Max(40.0, steelBeamOverColumnConfig_0.FinPlateHeight) + Math.Max(8.0, steelBeamOverColumnConfig_0.CapPlateThickness)) : Math.Max(5.0, steelBeamOverColumnConfig_0.ClearanceGap));
									xyz_ = xyz_7 - xYZ * UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
									LogHelper.Log($"Keo03 anchor: mode={(int)steelBeamOverColumnConfig_0.JointMode}, beamBottomZ={xyz_7.Z * 304.8:F1}, columnCutZ={xyz_.Z * 304.8:F1}, cutDown={value:F1}");
								}
							}
							else
							{
								XYZ xyz_14 = origin + xYZ2 * ((double_5 + double_6) / 2.0 / 304.8) + xYZ3 * ((double_7 + double_8) / 2.0 / 304.8);
								if (!acns9IxJ7MO(familyInstance2, list2, list, xyz_14, xYZ, num5, steelBeamOverColumnConfig_0.CapPlateThickness, out xyz_, out xyz_2, out xyz_3, out xyz_4, out double_10, out double_11))
								{
									throw new InvalidOperationException("Khong xac dinh duoc mat canh duoi cua dam Keo 02a tai tim cot.");
								}
								num12 = (steelBeamOverColumnConfig_0.SlopeAngleDeg = Math.Abs(Math.Asin(Math.Max(-1.0, Math.Min(1.0, xyz_3.Z)))) * 180.0 / Math.PI);
								steelBeamOverColumnConfig_0.IsSlopedCap = num12 > 0.05;
							}
						}
						else
						{
							XYZ xYZ5 = origin + xYZ2 * ((double_5 + double_6) / 2.0 / 304.8) + xYZ3 * ((double_7 + double_8) / 2.0 / 304.8);
							double double_12 = ((!(num <= 0.0)) ? num : ((steelBeamOverColumnConfig_0.FinPlateWidth <= 0.0) ? 220.0 : steelBeamOverColumnConfig_0.FinPlateWidth)) / 2.0;
							if (!ikos9fWkW4u(familyInstance2, list2, xYZ5, xYZ, num5, double_12, out xyz_8, out xyz_10, out var xyz_15) || !ikos9fWkW4u(familyInstance3, solids, xYZ5, xYZ, num9, double_12, out xyz_9, out xyz_11, out var xyz_16))
							{
								throw new InvalidOperationException("Khong xac dinh duoc giao diem hai nhanh keo voi truc cot.");
							}
							if (!(xyz_8.Normalize().DotProduct(xyz_9.Normalize()) <= -0.5))
							{
								throw new InvalidOperationException("Hai nhanh Keo 02 phai di ra hai phia doi dien cua cot.");
							}
							double num15 = Math.Min((xyz_15 - xYZ5).DotProduct(xYZ), (xyz_16 - xYZ5).DotProduct(xYZ));
							double num16 = UnitUtils.ConvertToInternalUnits(2.0 * steelBeamOverColumnConfig_0.CapPlateThickness, UnitTypeId.Millimeters);
							xyz_ = xYZ5 + xYZ * (num15 - num16);
							LogHelper.Log($"Keo02 column solid center: dx={(double_5 + double_6) / 2.0:F1}, dy={(double_7 + double_8) / 2.0:F1}; Keo02 anchor: beam1BottomZ={xyz_15.Z * 304.8:F1}, beam2BottomZ={xyz_16.Z * 304.8:F1}, colCutZ={xyz_.Z * 304.8:F1}");
						}
						Point3d point3d = new Point3d(xyz_.X * 304.8, xyz_.Y * 304.8, xyz_.Z * 304.8);
						try
						{
							if (filerObject is AtomicElement atomicElement)
							{
								BeamShortening beamShortening = new BeamShortening();
								atomicElement.AddFeature(beamShortening);
								Vector3d zWCS = ((steelBeamOverColumnConfig_0.JointMode != BeamOverColumnJointMode.Keo02aSlopedFlangeBolted) ? vector3d2 : e2ws9WedoIx(xyz_4));
								beamShortening.Set(point3d, zWCS);
								if (!string.IsNullOrEmpty(beamShortening.Handle))
								{
									list_1.Add(beamShortening.Handle);
								}
							}
						}
						catch
						{
						}
						switch (steelBeamOverColumnConfig_0.JointMode)
						{
						case BeamOverColumnJointMode.Keo03aWebPlateOnCap:
							YPhs9dUny4W(filerObject, filerObject2, point3d, vector3d_, vector3d, vector3d2, uLWs98auCZD(xyz_7), e2ws9WedoIx(xyz_5), e2ws9WedoIx(xyz_6), num, num2, num4, steelBeamOverColumnConfig_0, list_1);
							goto IL_07b8;
						default:
							throw new InvalidOperationException($"Dang lien ket khong duoc ho tro: {(int)steelBeamOverColumnConfig_0.JointMode}");
						case BeamOverColumnJointMode.Keo02aSlopedFlangeBolted:
							sQIs9AcV79m(filerObject, filerObject2, point3d, e2ws9WedoIx(xyz_2), e2ws9WedoIx(xyz_3), e2ws9WedoIx(xyz_4), vector3d2, num, num2, num3, num4, num5, num6, num7, num8, double_10, double_11, steelBeamOverColumnConfig_0, list_1);
							goto IL_07b8;
						case BeamOverColumnJointMode.Keo02RidgeFlangeBolted:
							eNss924EEfy(filerObject, filerObject2, filerObject3, point3d, vector3d_, vector3d, vector3d2, xyz_8, xyz_9, xyz_10, xyz_11, num, num2, num3, num4, flag, num5, num6, num7, num8, num9, num10, double_, double_2, steelBeamOverColumnConfig_0, list_1);
							goto IL_07b8;
						case BeamOverColumnJointMode.Keo03WebPlate:
							V3bs9Y9duOf(filerObject, filerObject2, point3d, vector3d_, vector3d, vector3d2, uLWs98auCZD(xyz_7), e2ws9WedoIx(xyz_5), e2ws9WedoIx(xyz_6), num, num3, num4, steelBeamOverColumnConfig_0, list_1);
							goto IL_07b8;
						case BeamOverColumnJointMode.Keo03bDirectWebSeat:
							{
								BKUs9t0jqX0(filerObject, filerObject2, point3d, vector3d_, vector3d, vector3d2, uLWs98auCZD(xyz_7), e2ws9WedoIx(xyz_6), num, num3, num4, steelBeamOverColumnConfig_0, list_1);
								goto IL_07b8;
							}
							IL_07b8:
							fabricationTransaction.Commit();
							LogHelper.Log($"SteelBeamOverColumnService: Tao thanh cong {list_1.Count} doi tuong Advance Steel.");
							return true;
						}
					}
					LastErrorMessage = "Keo 02 can hai nhanh keo Advance Steel tai dinh noc.";
					fabricationTransaction.CancelTransaction();
					return false;
				}
				LastErrorMessage = "Cac mau Keo 02 den Keo 03b chi ap dung cho cot thep.";
				fabricationTransaction.CancelTransaction();
				return false;
			}
			LastErrorMessage = "Hai nhanh keo cua Keo 02 phai la hai cau kien khac nhau.";
			fabricationTransaction.CancelTransaction();
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi trong SteelBeamOverColumnService: ", ex);
			LastErrorMessage = ex.Message;
			fabricationTransaction.CancelTransaction();
			return false;
		}
	}

	private static void eNss924EEfy(object object_1, object object_2, object object_3, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, XYZ xyz_0, object object_4, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, bool bool_0, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = ((steelBeamOverColumnConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelBeamOverColumnConfig_0.CapPlateThickness);
		double num2 = ((steelBeamOverColumnConfig_0.FinPlateThickness <= 0.0) ? 12.0 : steelBeamOverColumnConfig_0.FinPlateThickness);
		double num3 = ((steelBeamOverColumnConfig_0.CapPlateWidth <= 0.0) ? Math.Max(double_1 + 40.0, Math.Max(double_5, double_9) + 20.0) : steelBeamOverColumnConfig_0.CapPlateWidth);
		double double_12 = ((steelBeamOverColumnConfig_0.CapPlateLength <= 0.0) ? (Math.Max(double_0, double_1) + 80.0) : steelBeamOverColumnConfig_0.CapPlateLength);
		double num4 = Math.Max(1.0, Math.Min(double_4, double_8) - num);
		Vector3d a = e2ws9WedoIx(xyz_0.Normalize());
		Vector3d vector3d = vector3d_0.Normalize();
		Vector3d vector3d2 = vector3d_1.Normalize();
		double num5 = Math.Abs(Dot(a, vector3d));
		bool flag;
		Vector3d vector3d3 = ((!(flag = Math.Abs(Dot(a, vector3d2)) >= num5)) ? vector3d : vector3d2);
		Vector3d vector3d4 = ((!flag) ? vector3d2 : vector3d);
		if (!(Dot(a, vector3d3) >= 0.0))
		{
			vector3d3 = -vector3d3;
		}
		if (!(Dot(Cross(vector3d4, vector3d3), vector3d_2) >= 0.0))
		{
			vector3d4 = -vector3d4;
		}
		double num6 = ((!flag) ? double_1 : double_0);
		double num7 = ((!flag) ? double_0 : double_1);
		if (!(num6 > 0.0))
		{
			num6 = ((steelBeamOverColumnConfig_0.FinPlateWidth <= 0.0) ? 220.0 : steelBeamOverColumnConfig_0.FinPlateWidth);
		}
		if (!(num7 > 0.0))
		{
			num7 = Math.Max(double_5, double_9);
		}
		JKPs9oFPDf4(object_2, xyz_1, -vector3d3, list_0);
		JKPs9oFPDf4(object_3, xyz_2, vector3d3, list_0);
		Point3d point3d = Add(point3d_0, vector3d_2, num);
		Autodesk.AdvanceSteel.Geometry.Plane plane_ = new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d4, vector3d3);
		Autodesk.AdvanceSteel.Geometry.Plane plane_2 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d4, vector3d3);
		Plate plate = KnHs9gT3Pq6(plane_, point3d_0, num3, double_12, num, list_0);
		Plate plate2 = KnHs9gT3Pq6(plane_2, point3d, num3, double_12, num, list_0);
		if (!bool_0 && steelBeamOverColumnConfig_0.HasColumnWebStiffeners)
		{
			double num8 = ((steelBeamOverColumnConfig_0.ColumnWebStiffenerThickness <= 0.0) ? 12.0 : steelBeamOverColumnConfig_0.ColumnWebStiffenerThickness);
			double num9 = Math.Max(40.0, double_0 - 2.0 * double_2);
			double num10 = Math.Max(20.0, (double_1 - double_3) / 2.0 - 5.0);
			double num11 = ((!steelBeamOverColumnConfig_0.AutoColumnWebStiffenerSize) ? Math.Max(40.0, steelBeamOverColumnConfig_0.ColumnWebStiffenerHeight) : num9);
			double num12 = ((!steelBeamOverColumnConfig_0.AutoColumnWebStiffenerSize) ? Math.Max(20.0, steelBeamOverColumnConfig_0.ColumnWebStiffenerWidth) : num10);
			Point3d point3d2 = Add(point3d_0, vector3d4, double_3 / 2.0);
			Point3d point3d3 = Add(point3d_0, vector3d4, (0.0 - double_3) / 2.0);
			Plate object_5 = FENs9K6LNaM(point3d2, vector3d4, vector3d_2, num12, num11, num8, steelBeamOverColumnConfig_0, list_0);
			Plate object_6 = FENs9K6LNaM(point3d3, -vector3d4, vector3d_2, num12, num11, num8, steelBeamOverColumnConfig_0, list_0);
			Point3d point3d_1 = S7ss9qo8HmY(point3d2, vector3d4, num12 / 2.0, vector3d_2, (0.0 - num11) / 2.0);
			Point3d point3d_2 = S7ss9qo8HmY(point3d3, vector3d4, (0.0 - num12) / 2.0, vector3d_2, (0.0 - num11) / 2.0);
			Point3d point3d_3 = Add(point3d2, vector3d4, num12 / 2.0);
			Point3d point3d_4 = Add(point3d3, vector3d4, (0.0 - num12) / 2.0);
			Kjvs9k9NO26(object_5, object_1, point3d_1, vector3d_2, vector3d4, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
			Kjvs9k9NO26(object_6, object_1, point3d_2, vector3d_2, vector3d4, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
			Kjvs9k9NO26(object_5, plate, point3d_3, vector3d4, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
			Kjvs9k9NO26(object_6, plate, point3d_4, vector3d4, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
			LogHelper.Log($"Keo02 column web stiffener: auto={steelBeamOverColumnConfig_0.AutoColumnWebStiffenerSize}, W={num12:F1}, H={num11:F1}, T={num8:F1}, inner={steelBeamOverColumnConfig_0.ColumnWebStiffenerInnerChamferX:F1}x{steelBeamOverColumnConfig_0.ColumnWebStiffenerInnerChamferY:F1}, outer={steelBeamOverColumnConfig_0.ColumnWebStiffenerOuterChamferX:F1}x{steelBeamOverColumnConfig_0.ColumnWebStiffenerOuterChamferY:F1}");
		}
		double num13 = 2.0 * num;
		double num14 = num13 + num4 / 2.0;
		Point3d point3d4 = Add(point3d_0, vector3d_2, num14);
		Point3d point3d5 = Add(point3d4, vector3d4, (0.0 - num2) / 2.0);
		Plate plate3 = KnHs9gT3Pq6(new Autodesk.AdvanceSteel.Geometry.Plane(point3d5, vector3d3, vector3d_2), point3d5, num6, num4, num2, list_0);
		Point3d point3d6 = S7ss9qo8HmY(point3d_0, vector3d3, num6 / 2.0, vector3d_2, num14);
		Point3d point3d7 = S7ss9qo8HmY(point3d_0, vector3d3, (0.0 - num6) / 2.0, vector3d_2, num14);
		Autodesk.AdvanceSteel.Geometry.Plane plane_3 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d6, vector3d4, vector3d_2);
		Autodesk.AdvanceSteel.Geometry.Plane plane_4 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d7, -vector3d4, vector3d_2);
		Plate plate4 = KnHs9gT3Pq6(plane_3, point3d6, num7, num4, num2, list_0);
		Plate plate5 = KnHs9gT3Pq6(plane_4, point3d7, num7, num4, num2, list_0);
		Point3d point3d8 = Add(point3d_0, vector3d_2, num13 + num4);
		Plate object_7 = KnHs9gT3Pq6(new Autodesk.AdvanceSteel.Geometry.Plane(point3d8, vector3d4, vector3d3), point3d8, num7, num6, num, list_0);
		double num15 = ((steelBeamOverColumnConfig_0.BoltGauge <= 0.0) ? 120.0 : steelBeamOverColumnConfig_0.BoltGauge);
		double num16 = ((steelBeamOverColumnConfig_0.BoltPitch <= 0.0) ? 70.0 : steelBeamOverColumnConfig_0.BoltPitch);
		int num17 = Math.Max(1, steelBeamOverColumnConfig_0.NumBoltRows);
		for (int i = 0; i < num17; i++)
		{
			double double_13 = ((double)i - (double)(num17 - 1) / 2.0) * num16;
			Point3d ptRef = S7ss9qo8HmY(point3d_0, vector3d4, (0.0 - num15) / 2.0, vector3d3, double_13);
			Point3d ptRef2 = S7ss9qo8HmY(point3d_0, vector3d4, num15 / 2.0, vector3d3, double_13);
			FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d4, vector3d3);
			finitRectScrewBoltPattern.Nx = 2;
			finitRectScrewBoltPattern.Ny = 1;
			finitRectScrewBoltPattern.Dx = num15;
			finitRectScrewBoltPattern.Dy = 0.0;
			finitRectScrewBoltPattern.Standard = iIcsxVucWdO(steelBeamOverColumnConfig_0.BoltStandard);
			finitRectScrewBoltPattern.Grade = steelBeamOverColumnConfig_0.BoltGrade;
			finitRectScrewBoltPattern.ScrewDiameter = kmEs9zfEC5j(steelBeamOverColumnConfig_0.BoltDiameter);
			finitRectScrewBoltPattern.WriteToDb();
			if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
			{
				list_0.Add(finitRectScrewBoltPattern.Handle);
			}
			finitRectScrewBoltPattern.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kOnSite);
		}
		Kjvs9k9NO26(plate, object_1, point3d_0, vector3d4, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
		Kjvs9k9NO26(plate2, plate3, point3d4, vector3d3, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate2, plate4, point3d6, vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate2, plate5, point3d7, vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(object_7, plate3, point3d8, vector3d3, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(object_7, plate4, point3d6, vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(object_7, plate5, point3d7, vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate3, plate4, point3d6, vector3d_2, vector3d4, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate3, plate5, point3d7, vector3d_2, vector3d4, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate4, object_2, uLWs98auCZD(xyz_1), vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate5, object_3, uLWs98auCZD(xyz_2), vector3d4, vector3d_2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(object_7, object_2, uLWs98auCZD(xyz_1), vector3d4, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
		Kjvs9k9NO26(object_7, object_3, uLWs98auCZD(xyz_2), vector3d4, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
		LogHelper.Log($"Keo02 RidgeBox: assembly={num7:F1}x{num6:F1}x{num4:F1}, bottomWidth={num3:F1}, horizontalT={num:F1}, wallT={num2:F1}, bolts={num17 * 2}, faceReferenced=True");
	}

	private static bool ikos9fWkW4u(Element element_0, List<Solid>? solids, XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, out XYZ xyz_2, out XYZ xyz_3, out XYZ xyz_4)
	{
		xyz_2 = XYZ.Zero;
		xyz_3 = XYZ.Zero;
		xyz_4 = XYZ.Zero;
		if (element_0.Location is LocationCurve locationCurve)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			XYZ xYZ2 = cCys9SM3yp2(xYZ, xyz_1);
			if (xYZ2.GetLength() >= 1E-06)
			{
				xYZ2 = xYZ2.Normalize();
				double num = cCys9SM3yp2(xyz_0 - endPoint, xyz_1).DotProduct(xYZ2);
				double num2 = xYZ.DotProduct(xYZ2);
				if (Math.Abs(num2) >= 1E-06)
				{
					XYZ xYZ3 = endPoint + xYZ * (num / num2);
					double length = cCys9SM3yp2(endPoint - xyz_0, xyz_1).GetLength();
					double length2 = cCys9SM3yp2(endPoint2 - xyz_0, xyz_1).GetLength();
					xyz_2 = ((length2 < length) ? (-xYZ) : xYZ);
					double length3 = cCys9SM3yp2(xyz_2, xyz_1).GetLength();
					double num3 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
					xyz_3 = xYZ3 + xyz_2 * (num3 / length3);
					XYZ xYZ4 = cCys9SM3yp2(xyz_1, xyz_2).Normalize();
					if (!(xYZ4.DotProduct(xyz_1) >= 0.0))
					{
						xYZ4 = -xYZ4;
					}
					double num4 = (0.0 - double_0) / 2.0;
					double num5 = double_0 / 2.0;
					if (solids != null && solids.Count > 0)
					{
						XYZ xyz_5 = xyz_2.CrossProduct(xYZ4).Normalize();
						SteelColumnTopRafterService.ea2s9Gur683(solids, endPoint, xYZ4, xyz_5, xyz_2, out var double_2, out var double_3, out var _, out var _, out var _, out var _);
						if (double_2 > -3000.0 && double_2 < 3000.0 && double_3 > double_2)
						{
							num4 = double_2;
							num5 = double_3;
						}
					}
					double num6 = UnitUtils.ConvertToInternalUnits(num4, UnitTypeId.Millimeters);
					xyz_4 = xyz_3 + xYZ4 * num6;
					LogHelper.Log($"Keo02 beam offsets: bottom={num4:F1}, top={num5:F1}, height={num5 - num4:F1}");
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool acns9IxJ7MO(Element element_0, List<Solid>? beamSolids, List<Solid>? columnSolids, XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, out XYZ xyz_2, out XYZ xyz_3, out XYZ xyz_4, out XYZ xyz_5, out double double_2, out double double_3)
	{
		xyz_2 = XYZ.Zero;
		xyz_3 = XYZ.Zero;
		xyz_4 = XYZ.Zero;
		xyz_5 = XYZ.Zero;
		double_2 = 0.0;
		double_3 = 0.0;
		if (!(element_0.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
		{
			return false;
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ xYZ = locationCurve.Curve.GetEndPoint(1) - endPoint;
		if (xYZ.GetLength() >= 1E-09)
		{
			xyz_4 = xYZ.Normalize();
			xyz_5 = cCys9SM3yp2(xyz_1, xyz_4);
			if (xyz_5.GetLength() >= 1E-06)
			{
				xyz_5 = xyz_5.Normalize();
				if (!(xyz_5.DotProduct(xyz_1) >= 0.0))
				{
					xyz_5 = -xyz_5;
				}
				xyz_3 = xyz_4.CrossProduct(xyz_5);
				if (xyz_3.GetLength() >= 1E-06)
				{
					xyz_3 = xyz_3.Normalize();
					XYZ xYZ2 = cCys9SM3yp2(xyz_4, xyz_1);
					double length = xYZ2.GetLength();
					if (length >= 1E-06)
					{
						xYZ2 = xYZ2.Normalize();
						double num = cCys9SM3yp2(xyz_0 - endPoint, xyz_1).DotProduct(xYZ2) / length;
						XYZ xYZ3 = endPoint + xyz_4 * num;
						double value = (0.0 - double_0) / 2.0;
						double double_6;
						double double_7;
						double double_8;
						double double_9;
						if (beamSolids != null && beamSolids.Count > 0)
						{
							SteelColumnTopRafterService.ea2s9Gur683(beamSolids, endPoint, xyz_5, xyz_3, xyz_4, out var double_4, out var double_5, out double_6, out double_7, out double_8, out double_9);
							if (double_4 > -3000.0 && double_4 < 3000.0 && double_5 > double_4)
							{
								value = double_4;
							}
						}
						XYZ xYZ4 = xYZ3 + xyz_5 * UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
						xyz_2 = xYZ4 - xyz_5 * UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
						double num2 = 120.0;
						double_2 = -120.0;
						double_3 = num2;
						if (columnSolids != null && columnSolids.Count > 0)
						{
							SteelColumnTopRafterService.ea2s9Gur683(columnSolids, xyz_2, xyz_3, xYZ2, xyz_1, out double_9, out double_8, out var double_10, out var double_11, out double_7, out double_6);
							if (double_10 > -3000.0 && double_11 < 3000.0 && double_11 - double_10 > 20.0)
							{
								double_2 = double_10 / length;
								double_3 = double_11 / length;
							}
						}
						LogHelper.Log($"Keo02a bearing: bottomOffset={value:F1}, capBottomZ={xyz_2.Z * 304.8:F1}, slope={Math.Asin(Math.Max(-1.0, Math.Min(1.0, xyz_4.Z))) * 180.0 / Math.PI:F2}, stations={double_2:F1}/{double_3:F1}");
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static (double, double, double, double) lMKs9ykd6oF(object object_1, List<Solid>? solids)
	{
		(double, double, double, double) tuple = SteelColumnTopRafterService.j8gs9D72vyX(object_1, solids);
		if (solids == null || solids.Count == 0 || !(((Element)object_1).Location is LocationCurve locationCurve))
		{
			return tuple;
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ xYZ = locationCurve.Curve.GetEndPoint(1) - endPoint;
		if (xYZ.GetLength() >= 1E-09)
		{
			xYZ = xYZ.Normalize();
			Transform totalTransform = ((Instance)object_1).GetTotalTransform();
			XYZ xYZ2 = cCys9SM3yp2(totalTransform.BasisZ, xYZ);
			if (!(xYZ2.GetLength() >= 1E-06))
			{
				xYZ2 = cCys9SM3yp2(XYZ.BasisZ, xYZ);
			}
			if (xYZ2.GetLength() >= 1E-06)
			{
				xYZ2 = xYZ2.Normalize();
				XYZ xYZ3 = xYZ.CrossProduct(xYZ2);
				if (xYZ3.GetLength() >= 1E-06)
				{
					xYZ3 = xYZ3.Normalize();
					SteelColumnTopRafterService.ea2s9Gur683(solids, totalTransform.Origin, xYZ3, xYZ2, xYZ, out var double_, out var double_2, out var double_3, out var double_4, out var _, out var _);
					double num = Math.Abs(double_4 - double_3);
					double num2 = Math.Abs(double_2 - double_);
					double item;
					if (num <= 50.0 || num >= 3000.0)
					{
						(item, _, _, _) = tuple;
					}
					else
					{
						item = num;
					}
					double item2 = ((!(num2 <= 30.0) && !(num2 >= 2000.0)) ? num2 : tuple.Item2);
					return (item, item2, tuple.Item3, tuple.Item4);
				}
				return tuple;
			}
			return tuple;
		}
		return tuple;
	}

	private static XYZ cCys9SM3yp2(XYZ xyz_0, XYZ xyz_1)
	{
		XYZ xYZ = xyz_1.Normalize();
		return xyz_0 - xYZ * xyz_0.DotProduct(xYZ);
	}

	private static Vector3d e2ws9WedoIx(XYZ xyz_0)
	{
		return new Vector3d(xyz_0.X, xyz_0.Y, xyz_0.Z);
	}

	private static Point3d uLWs98auCZD(XYZ xyz_0)
	{
		return new Point3d(UnitUtils.ConvertFromInternalUnits(xyz_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Y, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Z, UnitTypeId.Millimeters));
	}

	private static Vector3d Cross(Vector3d a, Vector3d b)
	{
		return new Vector3d(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
	}

	private static double Dot(Vector3d a, Vector3d b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	private static Vector3d aODs95aor2l(Point3d point3d_0, Point3d point3d_1)
	{
		return new Vector3d(point3d_0.x - point3d_1.x, point3d_0.y - point3d_1.y, point3d_0.z - point3d_1.z);
	}

	private static Vector3d Scale(Vector3d vector, double factor)
	{
		return new Vector3d(vector.x * factor, vector.y * factor, vector.z * factor);
	}

	private static Vector3d Y2Ls9u9mOkq(Vector3d vector3d_0, object object_1)
	{
		double num = Math.Sqrt(Dot(vector3d_0, vector3d_0));
		if (!(num <= 1E-09))
		{
			return Scale(vector3d_0, 1.0 / num);
		}
		return (Vector3d)object_1;
	}

	private static Vector3d G4Ms91RFqNb(Vector3d vector3d_0, Vector3d vector3d_1, object object_1)
	{
		return Y2Ls9u9mOkq(new Vector3d(vector3d_0.x - vector3d_1.x * Dot(vector3d_0, vector3d_1), vector3d_0.y - vector3d_1.y * Dot(vector3d_0, vector3d_1), vector3d_0.z - vector3d_1.z * Dot(vector3d_0, vector3d_1)), object_1);
	}

	private static double zXss97TAVEl(Vector3d vector3d_0, Vector3d vector3d_1)
	{
		double num = Dot(vector3d_0, vector3d_1);
		Vector3d vector3d = new Vector3d(vector3d_0.x - vector3d_1.x * num, vector3d_0.y - vector3d_1.y * num, vector3d_0.z - vector3d_1.z * num);
		double num2 = Math.Sqrt(Dot(vector3d, vector3d));
		if (!(num2 <= 1E-09))
		{
			return num / num2;
		}
		return 0.0;
	}

	private static bool cc3s9O87pi6(Vector3d vector3d_0, Vector3d vector3d_1)
	{
		return Dot(vector3d_0, vector3d_1) >= 0.0;
	}

	private static Point3d Add(Point3d point, Vector3d axis, double distance)
	{
		return new Point3d(point.x + axis.x * distance, point.y + axis.y * distance, point.z + axis.z * distance);
	}

	private static Point3d S7ss9qo8HmY(Point3d point3d_0, Vector3d vector3d_0, double double_0, Vector3d vector3d_1, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	private static Plate KnHs9gT3Pq6(Autodesk.AdvanceSteel.Geometry.Plane plane_0, Point3d point3d_0, double double_0, double double_1, double double_2, List<string> list_0)
	{
		Plate plate = new Plate(plane_0, point3d_0, double_0, double_1);
		plate.Thickness = double_2;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static Plate U75s9a0DY1Y(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1, double double_2, double double_3, List<string> list_0)
	{
		double num = double_0 / 2.0;
		Point3d point3d = S7ss9qo8HmY(point3d_0, vector3d_0, 0.0 - num, vector3d_1, 0.0 - double_1);
		Point3d point3d2 = S7ss9qo8HmY(point3d_0, vector3d_0, num, vector3d_1, 0.0 - double_1);
		Point3d point3d3 = S7ss9qo8HmY(point3d_0, vector3d_0, num, vector3d_1, double_2 * num);
		Point3d point3d4 = S7ss9qo8HmY(point3d_0, vector3d_0, 0.0 - num, vector3d_1, (0.0 - double_2) * num);
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_0, vector3d_1), new Point3d[4] { point3d, point3d2, point3d3, point3d4 });
		plate.Thickness = double_3;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static Plate FENs9K6LNaM(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1, double double_2, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		Vector3d vector3d = -vector3d_1;
		double num = LQ3s94xYCr0(steelBeamOverColumnConfig_0.ColumnWebStiffenerInnerChamferX, double_1);
		double num2 = LQ3s94xYCr0(steelBeamOverColumnConfig_0.ColumnWebStiffenerInnerChamferY, double_0);
		double num3 = LQ3s94xYCr0(steelBeamOverColumnConfig_0.ColumnWebStiffenerOuterChamferX, double_1);
		double num4 = LQ3s94xYCr0(steelBeamOverColumnConfig_0.ColumnWebStiffenerOuterChamferY, double_0);
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(Tuple.Create(0.0, 0.0));
		}
		else
		{
			list.Add(Tuple.Create(0.0, num2));
			list.Add(Tuple.Create(num, 0.0));
		}
		list.Add(Tuple.Create(double_1, 0.0));
		if (num3 <= 0.1 || !(num4 > 0.1))
		{
			list.Add(Tuple.Create(double_1, double_0));
		}
		else
		{
			list.Add(Tuple.Create(double_1, double_0 - num4));
			list.Add(Tuple.Create(double_1 - num3, double_0));
		}
		list.Add(Tuple.Create(0.0, double_0));
		List<Point3d> list2 = new List<Point3d>();
		foreach (Tuple<double, double> item in list)
		{
			list2.Add(S7ss9qo8HmY(point3d_0, vector3d, item.Item1, vector3d_0, item.Item2));
		}
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d, vector3d_0), list2.ToArray());
		plate.Thickness = double_2;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static Plate qURs9EEjjYn(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1, double double_2, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = LQ3s94xYCr0(steelBeamOverColumnConfig_0.BeamWebStiffenerInnerChamferX, double_1);
		double num2 = LQ3s94xYCr0(steelBeamOverColumnConfig_0.BeamWebStiffenerInnerChamferY, double_0);
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(Tuple.Create(0.0, 0.0));
		}
		else
		{
			list.Add(Tuple.Create(num, 0.0));
			list.Add(Tuple.Create(0.0, num2));
		}
		list.Add(Tuple.Create(0.0, double_0));
		list.Add(Tuple.Create(double_1, double_0));
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(Tuple.Create(double_1, 0.0));
		}
		else
		{
			list.Add(Tuple.Create(double_1, num2));
			list.Add(Tuple.Create(double_1 - num, 0.0));
		}
		List<Point3d> list2 = new List<Point3d>();
		foreach (Tuple<double, double> item in list)
		{
			list2.Add(S7ss9qo8HmY(point3d_0, vector3d_1, item.Item1, vector3d_0, item.Item2));
		}
		Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_1, vector3d_0), list2.ToArray());
		plate.Thickness = double_2;
		plate.Portioning = 0.5;
		plate.WriteToDb();
		if (!string.IsNullOrEmpty(plate.Handle))
		{
			list_0.Add(plate.Handle);
		}
		return plate;
	}

	private static double LQ3s94xYCr0(double double_0, double double_1)
	{
		return Math.Max(0.0, Math.Min(double_0, Math.Max(0.0, double_1 - 1.0)));
	}

	private static void JKPs9oFPDf4(object object_1, XYZ xyz_0, Vector3d vector3d_0, List<string> list_0)
	{
		AtomicElement obj = (object_1 as AtomicElement) ?? throw new InvalidOperationException("Cau kien keo khong ho tro BeamShortening.");
		Point3d p = new Point3d(UnitUtils.ConvertFromInternalUnits(xyz_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Y, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Z, UnitTypeId.Millimeters));
		BeamShortening beamShortening = new BeamShortening();
		obj.AddFeature(beamShortening);
		beamShortening.Set(p, vector3d_0);
		beamShortening.WriteToDb();
		if (!string.IsNullOrEmpty(beamShortening.Handle))
		{
			list_0.Add(beamShortening.Handle);
		}
	}

	private static void Kjvs9k9NO26(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, List<string> list_0)
	{
		if (double_0 > 0.0)
		{
			WeldPoint weldPoint = new WeldPoint(point3d_0, vector3d_0, vector3d_1);
			weldPoint.Thickness = double_0;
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
	}

	private static void sQIs9AcV79m(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = ((steelBeamOverColumnConfig_0.CapPlateThickness <= 0.0) ? 20.0 : steelBeamOverColumnConfig_0.CapPlateThickness);
		double num2 = ((steelBeamOverColumnConfig_0.CapPlateWidth <= 0.0) ? (double_5 + 40.0) : steelBeamOverColumnConfig_0.CapPlateWidth);
		double num3 = ((steelBeamOverColumnConfig_0.CapPlateLength <= 0.0) ? (double_0 + 60.0) : steelBeamOverColumnConfig_0.CapPlateLength);
		vector3d_0 = vector3d_0.Normalize();
		vector3d_1 = vector3d_1.Normalize();
		vector3d_2 = vector3d_2.Normalize();
		Plate plate = KnHs9gT3Pq6(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_0, vector3d_1), point3d_0, num2, num3, num, list_0);
		double num4 = ((steelBeamOverColumnConfig_0.BoltGauge <= 0.0) ? 120.0 : steelBeamOverColumnConfig_0.BoltGauge);
		int num5 = 2;
		double num6 = ((steelBeamOverColumnConfig_0.BoltPitch <= 0.0) ? 120.0 : steelBeamOverColumnConfig_0.BoltPitch);
		for (int i = 0; i < num5; i++)
		{
			double double_10 = ((double)i - 0.5) * num6;
			Point3d ptRef = S7ss9qo8HmY(point3d_0, vector3d_0, (0.0 - num4) / 2.0, vector3d_1, double_10);
			Point3d ptRef2 = S7ss9qo8HmY(point3d_0, vector3d_0, num4 / 2.0, vector3d_1, double_10);
			FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d_0, vector3d_1);
			finitRectScrewBoltPattern.Nx = 2;
			finitRectScrewBoltPattern.Ny = 1;
			finitRectScrewBoltPattern.Dx = num4;
			finitRectScrewBoltPattern.Dy = 0.0;
			finitRectScrewBoltPattern.Standard = iIcsxVucWdO(steelBeamOverColumnConfig_0.BoltStandard);
			finitRectScrewBoltPattern.Grade = steelBeamOverColumnConfig_0.BoltGrade;
			finitRectScrewBoltPattern.ScrewDiameter = kmEs9zfEC5j(steelBeamOverColumnConfig_0.BoltDiameter);
			finitRectScrewBoltPattern.WriteToDb();
			if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
			{
				list_0.Add(finitRectScrewBoltPattern.Handle);
			}
			finitRectScrewBoltPattern.Connect(new FilerObject[2]
			{
				plate,
				(FilerObject)object_2
			}, AtomicElement.eAssemblyLocation.kOnSite);
		}
		if (steelBeamOverColumnConfig_0.HasBeamWebStiffeners)
		{
			feRs9FpfaCf(object_2, point3d_0, vector3d_0, vector3d_1, vector3d_2, vector3d_3, double_4, double_5, double_6, double_7, num, double_8, double_9, steelBeamOverColumnConfig_0, list_0);
		}
		Kjvs9k9NO26(plate, object_1, point3d_0, vector3d_0, vector3d_1, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
		LogHelper.Log($"Keo02a continuous beam: sloped={steelBeamOverColumnConfig_0.IsSlopedCap}, slope={steelBeamOverColumnConfig_0.SlopeAngleDeg:F2}, cap={num2:F1}x{num3:F1}x{num:F1}, bolts=4, stiffStations={double_8:F1}/{double_9:F1}, solidReferenced=True");
	}

	private static void feRs9FpfaCf(object object_1, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = ((steelBeamOverColumnConfig_0.BeamWebStiffenerThickness <= 0.0) ? 10.0 : steelBeamOverColumnConfig_0.BeamWebStiffenerThickness);
		double num2 = Math.Max(20.0, double_0 - 2.0 * double_2);
		double num3 = Math.Abs(Dot(vector3d_2.Normalize(), vector3d_3.Normalize()));
		bool flag;
		Vector3d vector3d = ((!(flag = steelBeamOverColumnConfig_0.KeepBeamWebStiffenersVertical && num3 > 1E-06 && Math.Abs(Dot(vector3d_1.Normalize(), vector3d_3.Normalize())) > 0.0009)) ? vector3d_2.Normalize() : vector3d_3.Normalize());
		double num4 = ((!flag) ? num2 : (num2 / num3));
		double num5 = Math.Max(20.0, (double_1 - double_3) / 2.0);
		double num6 = ((!steelBeamOverColumnConfig_0.AutoBeamWebStiffenerSize) ? Math.Max(20.0, Math.Min(steelBeamOverColumnConfig_0.BeamWebStiffenerHeight, num4)) : num4);
		double num7 = ((!steelBeamOverColumnConfig_0.AutoBeamWebStiffenerSize) ? Math.Max(20.0, Math.Min(steelBeamOverColumnConfig_0.BeamWebStiffenerWidth, num5)) : num5);
		double num8 = (num4 - num6) / 2.0;
		double[] array = new double[2] { double_5, double_6 };
		foreach (double distance in array)
		{
			Point3d point = Add(point3d_0, vector3d_1, distance);
			Point3d point2 = ((!flag) ? Add(point, vector3d, double_4 + double_2 + num8) : Add(point, vector3d, (double_4 + double_2) / num3 + num8));
			for (int j = -1; j <= 1; j += 2)
			{
				Vector3d vector3d_4 = ((j <= 0) ? (-vector3d_0) : vector3d_0);
				Point3d point3d_1 = Add(point2, vector3d_0, (double)j * double_3 / 2.0);
				Plate object_2 = qURs9EEjjYn(point3d_1, vector3d_4, vector3d, num7, num6, num, steelBeamOverColumnConfig_0, list_0);
				Point3d point3d_2 = S7ss9qo8HmY(point3d_1, vector3d_4, num7 / 2.0, vector3d, num6 / 2.0);
				Kjvs9k9NO26(object_2, object_1, point3d_2, vector3d_4, vector3d, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
			}
		}
		LogHelper.Log($"Keo02a beam stiffeners: stations=2, plates=4, vertical={flag}, auto={steelBeamOverColumnConfig_0.AutoBeamWebStiffenerSize}, W={num7:F1}, H={num6:F1}, T={num:F1}");
	}

	private static void V3bs9Y9duOf(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, object object_3, Vector3d vector3d_1, Point3d point3d_1, Vector3d vector3d_2, Vector3d vector3d_3, double double_0, double double_1, double double_2, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = Math.Max(6.0, steelBeamOverColumnConfig_0.FinPlateThickness);
		double val = Math.Max(60.0, double_0 - 2.0 * double_1 - 10.0);
		double num2 = Math.Max(60.0, Math.Min(steelBeamOverColumnConfig_0.FinPlateWidth, val));
		double num3 = Math.Max(60.0, steelBeamOverColumnConfig_0.FinPlateHeight);
		double num4 = Math.Max(5.0, Dot(aODs95aor2l(point3d_1, point3d_0), vector3d_1));
		double num5 = num3 - num4;
		if (num5 >= 40.0)
		{
			Vector3d vector3d = G4Ms91RFqNb(vector3d_3, vector3d_1, object_3);
			Vector3d vector3d2 = ((!cc3s9O87pi6(vector3d_2, vector3d_0)) ? Scale(vector3d_0, -1.0) : vector3d_0);
			double distance = double_2 / 2.0 + num / 2.0;
			Point3d point3d_2 = Add(point3d_1, vector3d2, distance);
			double num6 = zXss97TAVEl(vector3d_3, vector3d_1);
			Plate plate = U75s9a0DY1Y(point3d_2, vector3d, vector3d_1, num2, num3, num6, num, list_0);
			Kjvs9k9NO26(plate, object_2, point3d_2, vector3d, vector3d2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
			double num7 = Math.Max(25.0, Math.Min(num5 / 2.0, num5 - 20.0));
			WZbs9pX3jmO(S7ss9qo8HmY(point3d_0, vector3d2, num / 2.0, vector3d_1, 0.0 - num7), vector3d2, vector3d, vector3d_1, num + double_2 + 30.0, num2, steelBeamOverColumnConfig_0, new FilerObject[2]
			{
				plate,
				(FilerObject)object_1
			}, list_0);
			LogHelper.Log($"Keo03 fin-to-column-web: W={num2:F1}, H={num3:F1}, t={num:F1}, gap={num4:F1}, overlap={num5:F1}, slope={num6:F4}");
			return;
		}
		throw new InvalidOperationException("Chieu cao ban ma Keo 03 phai lon hon khe ho cot-dam it nhat 40 mm.");
	}

	private static void YPhs9dUny4W(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Point3d point3d_1, Vector3d vector3d_3, Vector3d vector3d_4, double double_0, double double_1, double double_2, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = Math.Max(8.0, steelBeamOverColumnConfig_0.CapPlateThickness);
		double num2 = ((steelBeamOverColumnConfig_0.CapPlateWidth <= 0.0) ? (double_1 + 20.0) : steelBeamOverColumnConfig_0.CapPlateWidth);
		double num3 = ((steelBeamOverColumnConfig_0.CapPlateLength <= 0.0) ? (double_0 + 20.0) : steelBeamOverColumnConfig_0.CapPlateLength);
		Plate plate = KnHs9gT3Pq6(new Autodesk.AdvanceSteel.Geometry.Plane(point3d_0, vector3d_0, vector3d_1), point3d_0, num2, num3, num, list_0);
		Kjvs9k9NO26(plate, object_1, point3d_0, vector3d_0, vector3d_1, steelBeamOverColumnConfig_0.WeldThicknessCap, list_0);
		Vector3d vector3d = G4Ms91RFqNb(vector3d_4, vector3d_2, vector3d_1);
		Vector3d vector3d2 = ((!cc3s9O87pi6(vector3d_3, vector3d_0)) ? Scale(vector3d_0, -1.0) : vector3d_0);
		double num4 = zXss97TAVEl(vector3d_4, vector3d_2);
		Point3d point3d = Add(point3d_0, vector3d_2, num);
		double num5 = Math.Max(40.0, Dot(aODs95aor2l(point3d_1, point3d), vector3d_2));
		double num6 = Math.Max(60.0, steelBeamOverColumnConfig_0.FinPlateWidth);
		double num7 = Math.Max(6.0, steelBeamOverColumnConfig_0.FinPlateThickness);
		double num8 = Math.Max(40.0, Math.Min(num5, Math.Max(80.0, num5 * 0.72)));
		double num9 = 2.0 * num8 - num5;
		if (num9 < 35.0)
		{
			throw new InvalidOperationException("Hai ban dung Keo 03a phai chong mi toi thieu 35 mm.");
		}
		Point3d point3d2 = S7ss9qo8HmY(point3d, vector3d2, num7 / 2.0, vector3d_2, num8 / 2.0);
		Plate plate2 = KnHs9gT3Pq6(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d, vector3d_2), point3d2, num6, num8, num7, list_0);
		Point3d point3d_2 = Add(point3d_1, vector3d2, (0.0 - num7) / 2.0);
		Plate plate3 = U75s9a0DY1Y(point3d_2, vector3d, vector3d_2, num6, num8, num4, num7, list_0);
		Kjvs9k9NO26(plate2, plate, point3d, vector3d, vector3d2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		Kjvs9k9NO26(plate3, object_2, point3d_2, vector3d, vector3d2, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
		WZbs9pX3jmO(Add(point3d, vector3d_2, num5 / 2.0), vector3d2, vector3d, vector3d_2, num7 * 2.0 + 30.0, num6, steelBeamOverColumnConfig_0, new FilerObject[2] { plate2, plate3 }, list_0);
		LogHelper.Log($"Keo03a lap: W={num6:F1}, H={num5:F1}, partH={num8:F1}, overlap={num9:F1}, slope={num4:F4}, cap={num2:F1}x{num3:F1}x{num:F1}");
	}

	private static void WZbs9pX3jmO(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, double double_0, double double_1, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, FilerObject[] filerObject_0, List<string> list_0)
	{
		int num = Math.Max(1, steelBeamOverColumnConfig_0.NumBoltRows);
		double num2 = ((steelBeamOverColumnConfig_0.BoltPitch <= 0.0) ? 70.0 : steelBeamOverColumnConfig_0.BoltPitch);
		if (num > 1)
		{
			num2 = Math.Min(num2, Math.Max(35.0, (double_1 - 40.0) / (double)(num - 1)));
		}
		for (int i = 0; i < num; i++)
		{
			double distance = ((double)i - (double)(num - 1) / 2.0) * num2;
			Point3d point = Add(point3d_0, vector3d_1, distance);
			Point3d ptRef = Add(point, vector3d_0, (0.0 - double_0) / 2.0);
			Point3d ptRef2 = Add(point, vector3d_0, double_0 / 2.0);
			FinitRectScrewBoltPattern finitRectScrewBoltPattern = new FinitRectScrewBoltPattern(ptRef, ptRef2, vector3d_1, vector3d_2)
			{
				Nx = 1,
				Ny = 1,
				Dx = 0.0,
				Dy = 0.0,
				Standard = iIcsxVucWdO(steelBeamOverColumnConfig_0.BoltStandard),
				Grade = steelBeamOverColumnConfig_0.BoltGrade,
				ScrewDiameter = kmEs9zfEC5j(steelBeamOverColumnConfig_0.BoltDiameter)
			};
			finitRectScrewBoltPattern.WriteToDb();
			if (!string.IsNullOrEmpty(finitRectScrewBoltPattern.Handle))
			{
				list_0.Add(finitRectScrewBoltPattern.Handle);
			}
			finitRectScrewBoltPattern.Connect(filerObject_0, AtomicElement.eAssemblyLocation.kOnSite);
		}
	}

	private static void BKUs9t0jqX0(object object_1, object object_2, Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, Vector3d vector3d_2, Point3d point3d_1, Vector3d vector3d_3, double double_0, double double_1, double double_2, SteelBeamOverColumnConfig steelBeamOverColumnConfig_0, List<string> list_0)
	{
		double num = Math.Max(6.0, steelBeamOverColumnConfig_0.FinPlateThickness);
		double val = Math.Max(60.0, double_0 - 2.0 * double_1 - 10.0);
		double num2 = Math.Max(60.0, Math.Min(steelBeamOverColumnConfig_0.FinPlateWidth, val));
		double num3 = Math.Max(60.0, steelBeamOverColumnConfig_0.FinPlateHeight);
		double num4 = Math.Max(5.0, Dot(aODs95aor2l(point3d_1, point3d_0), vector3d_2));
		double num5 = num3 - num4;
		if (num5 >= 40.0)
		{
			Vector3d vector3d = Y2Ls9u9mOkq(vector3d_1, vector3d_1);
			Vector3d vector3d2 = G4Ms91RFqNb(vector3d_3, vector3d_2, vector3d_0);
			Vector3d vector3d3 = ((!cc3s9O87pi6(vector3d2, vector3d_0)) ? Scale(vector3d_0, -1.0) : vector3d_0);
			double distance = double_2 / 2.0 + num / 2.0;
			Point3d point3d_2 = Add(point3d_1, vector3d3, distance);
			Plate plate = U75s9a0DY1Y(point3d_2, vector3d, vector3d_2, num2, num3, 0.0, num, list_0);
			Kjvs9k9NO26(plate, object_2, point3d_2, vector3d, vector3d3, steelBeamOverColumnConfig_0.WeldThicknessFin, list_0);
			double num6 = Math.Max(25.0, Math.Min(num5 / 2.0, num5 - 20.0));
			WZbs9pX3jmO(S7ss9qo8HmY(point3d_0, vector3d3, num / 2.0, vector3d_2, 0.0 - num6), vector3d3, vector3d, vector3d_2, num + double_2 + 30.0, num2, steelBeamOverColumnConfig_0, new FilerObject[2]
			{
				plate,
				(FilerObject)object_1
			}, list_0);
			LogHelper.Log($"Keo03b rotated fin-to-column-web: W={num2:F1}, H={num3:F1}, t={num:F1}, gap={num4:F1}, overlap={num5:F1}, beamDotColX={Dot(vector3d2, vector3d_0):F4}");
			return;
		}
		throw new InvalidOperationException("Chieu cao ban ma Keo 03b phai lon hon khe ho cot-dam it nhat 40 mm.");
	}

	private static double kmEs9zfEC5j(string string_1)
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

	private static string iIcsxVucWdO(string string_1)
	{
		if (string.Equals(string_1, "DIN 7990", StringComparison.OrdinalIgnoreCase))
		{
			return "7990";
		}
		if (string.Equals(string_1, "ISO 4014", StringComparison.OrdinalIgnoreCase))
		{
			return "4014";
		}
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			return string_1;
		}
		return "ASTM A325";
	}

	private static FilerObject? QaEsxn0IupP(Autodesk.Revit.DB.Document document_0, Reference reference_0)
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

	static SteelBeamOverColumnService()
	{
		QLHsxsBxHse = "";
	}

	internal static bool MkF63ywLEgVmjAyMMV3y()
	{
		return G4Awu8wLKZoEo7gwgG8U == null;
	}
}
