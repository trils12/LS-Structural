using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Creation;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class BeamDropCutService
{
	private class oYyDV6JGbKoB2mDSv4IX : IFamilyLoadOptions
	{
		private static object KH5eUIfsO5evqKTIeC1e;

		public bool OnFamilyFound(bool bool_0, out bool bool_1)
		{
			bool_1 = true;
			return true;
		}

		public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
		{
			familySource_0 = FamilySource.Family;
			bool_1 = true;
			return true;
		}

		internal static bool WCNhlafsq7Gh7B81hnGv()
		{
			return KH5eUIfsO5evqKTIeC1e == null;
		}
	}

	private static object mFTvyJQQ1yPWZhJPKl49;

	public static List<BeamCutCandidate> POHlwJU5abm(object object_1, IList<FamilyInstance> ilist_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<BeamCutCandidate> list = new List<BeamCutCandidate>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		double double_ = Math.Min(xyz_0.X, xyz_1.X);
		double double_2 = Math.Max(xyz_0.X, xyz_1.X);
		double double_3 = Math.Min(xyz_0.Y, xyz_1.Y);
		double double_4 = Math.Max(xyz_0.Y, xyz_1.Y);
		foreach (FamilyInstance item2 in ilist_0)
		{
			try
			{
				if (!(item2.Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				if (!(xYZ.GetLength() >= 0.0001))
				{
					xYZ = XYZ.BasisX;
				}
				cP6lwXZHFHh(item2, out var double_5, out var double_6);
				qYRlw0CsudR(item2, endPoint, xYZ, double_6, out var double_7, out var xyz_2);
				XYZ xYZ2 = endPoint + xyz_2;
				XYZ xYZ3 = endPoint2 + xyz_2;
				if (pAulw2QQcf4(xYZ2.X, xYZ2.Y, xYZ3.X, xYZ3.Y, double_, double_2, double_3, double_4, out var double_8, out var double_9) || pAulw2QQcf4(endPoint.X, endPoint.Y, endPoint2.X, endPoint2.Y, double_, double_2, double_3, double_4, out double_8, out double_9))
				{
					double length = curve.Length;
					double num = (double_9 - double_8) * length;
					if (num * 304.8 >= 10.0)
					{
						XYZ startPoint = curve.Evaluate(double_8, normalized: true) + xyz_2;
						XYZ endPoint3 = curve.Evaluate(double_9, normalized: true) + xyz_2;
						BeamCutCandidate item = new BeamCutCandidate
						{
							Beam = item2,
							StartPoint = startPoint,
							EndPoint = endPoint3,
							T0 = double_8,
							T1 = double_9,
							CutLengthMm = num * 304.8,
							BeamWidthMm = double_5,
							BeamHeightMm = double_6,
							TopZ = double_7,
							Direction = xYZ
						};
						list.Add(item);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k($"Loi khi phan tich dam {item2.Id}: {ex.Message}");
			}
		}
		return list;
	}

	public static List<BeamCutCandidate> MImlwD2xJQH(Autodesk.Revit.DB.Document document_0, object object_1, XYZ xyz_0, XYZ xyz_1)
	{
		List<FamilyInstance> list = (from FamilyInstance b in new FilteredElementCollector(document_0, ((Element)object_1).Id).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming)
			where b.Location is LocationCurve locationCurve && locationCurve.Curve is Line
			select b).ToList();
		if (list.Count == 0)
		{
			Level jGwJGwueupF = ((View)object_1).GenLevel;
			if (jGwJGwueupF != null)
			{
				list = (from FamilyInstance b in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming)
					where b.LevelId == jGwJGwueupF.Id && b.Location is LocationCurve locationCurve && locationCurve.Curve is Line
					select b).ToList();
			}
		}
		return POHlwJU5abm(document_0, list, xyz_0, xyz_1);
	}

	public static BeamCutResult iH7lwbc1SEq(Autodesk.Revit.DB.Document document_0, IList<BeamCutCandidate> ilist_0, DucDamHaCoteSettings ducDamHaCoteSettings_0)
	{
		BeamCutResult beamCutResult = new BeamCutResult();
		beamCutResult.TotalBeamsProcessed = ilist_0.Count;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return beamCutResult;
		}
		string string_ = string.Empty;
		if (ducDamHaCoteSettings_0.Mode == DucDamMode.Void)
		{
			string_ = mCRlwBeaCiP(document_0);
		}
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Duc Dam Ha Cote WC");
		transactionGroup.Start();
		if (ducDamHaCoteSettings_0.Mode != DucDamMode.Void)
		{
			using Transaction transaction = new Transaction(document_0, "Tao Opening duc dam");
			transaction.Start();
			foreach (BeamCutCandidate item in ilist_0)
			{
				try
				{
					if (!(item.Beam.Location is LocationCurve { Curve: Line curve }))
					{
						continue;
					}
					double num = Math.Max(0.003, item.T0);
					double num2 = Math.Min(0.997, item.T1);
					if (!(num2 - num >= 0.005))
					{
						continue;
					}
					XYZ xyz_ = curve.Evaluate(num, normalized: true);
					XYZ xyz_2 = curve.Evaluate(num2, normalized: true);
					double num3 = ducDamHaCoteSettings_0.ChieuSauMm * 0.0032808398950131233;
					double topZ = item.TopZ;
					double z = topZ - num3;
					XYZ xyz_3 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) * 0.5;
					XYZ xYZ = item.Direction.CrossProduct(XYZ.BasisZ).Normalize();
					if (!(xYZ.GetLength() >= 0.0001))
					{
						xYZ = XYZ.BasisY;
					}
					XYZ xYZ2 = dbXlwfPqiOA(xyz_, xyz_3, xYZ);
					XYZ xYZ3 = dbXlwfPqiOA(xyz_2, xyz_3, xYZ);
					XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, z);
					XYZ xYZ5 = new XYZ(xYZ3.X, xYZ3.Y, z);
					XYZ xYZ6 = new XYZ(xYZ3.X, xYZ3.Y, topZ);
					XYZ xYZ7 = new XYZ(xYZ2.X, xYZ2.Y, topZ);
					CurveArray curveArray = new CurveArray();
					curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
					curveArray.Append(Line.CreateBound(xYZ5, xYZ6));
					curveArray.Append(Line.CreateBound(xYZ6, xYZ7));
					curveArray.Append(Line.CreateBound(xYZ7, xYZ4));
					Opening opening = document_0.Create.NewOpening(item.Beam, curveArray, eRefFace.CenterY);
					if (opening == null)
					{
						beamCutResult.Errors.Add($"Khong the tao Opening cho dam {item.BeamId}");
						continue;
					}
					beamCutResult.SuccessCount++;
					beamCutResult.CreatedOpeningIds.Add(opening.Id);
					Parameter parameter = ((Element)opening).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(ducDamHaCoteSettings_0.Comments);
					}
				}
				catch (Exception ex)
				{
					beamCutResult.Errors.Add($"Dam {item.BeamId} (By Face): {ex.Message}");
				}
			}
			transaction.Commit();
		}
		else
		{
			using Transaction transaction2 = new Transaction(document_0, "Tao khoi Void cat dam");
			transaction2.Start();
			FamilySymbol familySymbol = s6ZlwGVsM4T(document_0, string_);
			if (familySymbol == null)
			{
				beamCutResult.Errors.Add("Khong the nap Family HT_BeamVoidCutter (Structural Framing) de thuc hien cat.");
				transaction2.RollBack();
				transactionGroup.RollBack();
				return beamCutResult;
			}
			foreach (BeamCutCandidate item2 in ilist_0)
			{
				try
				{
					if (!uDklw6RqVe7(document_0, familySymbol, item2, ducDamHaCoteSettings_0, out var elementId_, out var string_2) || !(elementId_ != ElementId.InvalidElementId))
					{
						string value = ((!string.IsNullOrEmpty(string_2)) ? (" (" + string_2 + ")") : "");
						beamCutResult.Errors.Add($"Khong the cat dam {item2.BeamId} bang khoi Void{value}");
					}
					else
					{
						beamCutResult.SuccessCount++;
						beamCutResult.CreatedVoidIds.Add(elementId_);
					}
				}
				catch (Exception ex2)
				{
					beamCutResult.Errors.Add($"Loi khi cat dam {item2.BeamId}: {ex2.Message}");
				}
			}
			transaction2.Commit();
		}
		transactionGroup.Assimilate();
		return beamCutResult;
	}

	private static FamilySymbol? SIYlwvihIDx(Autodesk.Revit.DB.Document document_0)
	{
		FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol s) => s.FamilyName.Equals("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase) || s.Name.Equals("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase));
		if (familySymbol == null)
		{
			familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol s) => s.FamilyName.Equals("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase));
		}
		if (familySymbol != null && familySymbol.Family != null)
		{
			Parameter parameter = ((Element)familySymbol.Family).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
			if (parameter != null && parameter.AsInteger() != 1)
			{
				if (!document_0.IsModifiable || parameter.IsReadOnly)
				{
					return null;
				}
				try
				{
					parameter.Set(1);
				}
				catch
				{
				}
			}
		}
		return familySymbol;
	}

	private static string mCRlwBeaCiP(Autodesk.Revit.DB.Document document_0)
	{
		try
		{
			EmbeddedFamilyExtractor.J9Gl9oImXOU();
			string targetGenericFolder = EmbeddedFamilyExtractor.TargetGenericFolder;
			Directory.CreateDirectory(targetGenericFolder);
			Autodesk.Revit.ApplicationServices.Application application = document_0.Application;
			object obj;
			if (application == null)
			{
				obj = null;
			}
			else
			{
				obj = application.VersionNumber;
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			obj = "2024";
			goto IL_0025;
			IL_0025:
			string text = (string)obj;
			string text2 = Path.Combine(targetGenericFolder, "HT_BeamVoidCutter_" + text + ".rfa");
			if (SIYlwvihIDx(document_0) == null || !File.Exists(text2))
			{
				if (!File.Exists(text2) && document_0.Application != null)
				{
					miTlwwqvBaW(document_0.Application, text2);
				}
				return text2;
			}
			return text2;
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi chuan bi tep HT_BeamVoidCutter: " + ex.Message);
			return string.Empty;
		}
	}

	private static FamilySymbol? s6ZlwGVsM4T(Autodesk.Revit.DB.Document document_0, string string_0)
	{
		try
		{
			FamilySymbol familySymbol = SIYlwvihIDx(document_0);
			if (familySymbol != null)
			{
				QE3lwhAL1A6(document_0, familySymbol.Family);
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				return familySymbol;
			}
			if (!string.IsNullOrEmpty(string_0) && File.Exists(string_0))
			{
				try
				{
					if (document_0.LoadFamily(string_0, new oYyDV6JGbKoB2mDSv4IX(), out var family) && family != null)
					{
						QE3lwhAL1A6(document_0, family);
						ElementId elementId = family.GetFamilySymbolIds().FirstOrDefault();
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							familySymbol = document_0.GetElement(elementId) as FamilySymbol;
						}
					}
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k("Loi khi LoadFamily " + string_0 + ": " + ex.Message);
				}
			}
			if (familySymbol == null)
			{
				familySymbol = SIYlwvihIDx(document_0);
			}
			if (familySymbol != null)
			{
				QE3lwhAL1A6(document_0, familySymbol.Family);
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
			}
			return familySymbol;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi trong EnsureBeamVoidCutterFamilyLoadedInTransaction: ", ex2);
			return null;
		}
	}

	private static void QE3lwhAL1A6(Autodesk.Revit.DB.Document document_0, Family? family)
	{
		if (family == null)
		{
			return;
		}
		try
		{
			Parameter parameter = ((Element)family).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
			if (parameter != null && !parameter.IsReadOnly && parameter.AsInteger() != 1)
			{
				parameter.Set(1);
				document_0.Regenerate();
			}
		}
		catch
		{
		}
	}

	public static void miTlwwqvBaW(Autodesk.Revit.ApplicationServices.Application application_0, string string_0)
	{
		string text = OfwlwQ8gOtj();
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			LogHelper.WjZndVAcK3k("Khong tim thay template Metric Generic Model.rft de tao HT_BeamVoidCutter.rfa.");
			return;
		}
		Autodesk.Revit.DB.Document document = null;
		try
		{
			document = application_0.NewFamilyDocument(text);
			if (document == null)
			{
				return;
			}
			using (Transaction transaction = new Transaction(document, "Create HT Beam Void Cutter"))
			{
				transaction.Start();
				Family ownerFamily = document.OwnerFamily;
				try
				{
					Category category = document.Settings.Categories.get_Item(BuiltInCategory.OST_StructuralFraming);
					if (category != null)
					{
						ownerFamily.FamilyCategory = category;
						document.Regenerate();
					}
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k("Khong the doi FamilyCategory sang Structural Framing: " + ex.Message);
				}
				Parameter parameter = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(1);
				}
				Parameter parameter2 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALWAYS_VERTICAL);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(1);
				}
				Parameter parameter3 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_WORK_PLANE_BASED);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(0);
				}
				FamilyManager familyManager = document.FamilyManager;
				if (familyManager.CurrentType == null)
				{
					familyManager.NewType("HT_BeamVoidCutter");
				}
				FamilyParameter familyParameter = familyManager.get_Parameter("CutWidth") ?? familyManager.AddParameter("CutWidth", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				FamilyParameter familyParameter2 = familyManager.get_Parameter("CutHeight") ?? familyManager.AddParameter("CutHeight", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				FamilyParameter familyParameter3 = familyManager.get_Parameter("CutDepth") ?? familyManager.AddParameter("CutDepth", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				double num = 1.1482939632545932;
				double num2 = 3.2808398950131235;
				double num3 = 125.0 / 381.0;
				if (familyParameter != null)
				{
					familyManager.Set(familyParameter, num);
				}
				if (familyParameter2 != null)
				{
					familyManager.Set(familyParameter2, num2);
				}
				if (familyParameter3 != null)
				{
					familyManager.Set(familyParameter3, num3);
				}
				ViewPlan viewPlan = new FilteredElementCollector(document).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate);
				ReferencePlane referencePlane = null;
				ReferencePlane referencePlane2 = null;
				foreach (ReferencePlane item in new FilteredElementCollector(document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList())
				{
					XYZ xYZ = item.Normal.Normalize();
					if (Math.Abs(xYZ.X) <= 0.8)
					{
						if (Math.Abs(xYZ.Y) > 0.8)
						{
							referencePlane2 = item;
						}
					}
					else
					{
						referencePlane = item;
					}
				}
				ReferencePlane referencePlane3 = null;
				ReferencePlane referencePlane4 = null;
				ReferencePlane referencePlane5 = null;
				ReferencePlane referencePlane6 = null;
				if (viewPlan != null && referencePlane != null && referencePlane2 != null)
				{
					try
					{
						referencePlane3 = document.FamilyCreate.NewReferencePlane(new XYZ((0.0 - num) / 2.0, -10.0, 0.0), new XYZ((0.0 - num) / 2.0, 10.0, 0.0), XYZ.BasisZ, viewPlan);
						referencePlane4 = document.FamilyCreate.NewReferencePlane(new XYZ(num / 2.0, -10.0, 0.0), new XYZ(num / 2.0, 10.0, 0.0), XYZ.BasisZ, viewPlan);
						referencePlane5 = document.FamilyCreate.NewReferencePlane(new XYZ(-10.0, (0.0 - num2) / 2.0, 0.0), new XYZ(10.0, (0.0 - num2) / 2.0, 0.0), XYZ.BasisZ, viewPlan);
						referencePlane6 = document.FamilyCreate.NewReferencePlane(new XYZ(-10.0, num2 / 2.0, 0.0), new XYZ(10.0, num2 / 2.0, 0.0), XYZ.BasisZ, viewPlan);
						document.Regenerate();
						ReferenceArray referenceArray = new ReferenceArray();
						referenceArray.Append(referencePlane3.GetReference());
						referenceArray.Append(referencePlane.GetReference());
						referenceArray.Append(referencePlane4.GetReference());
						Line line = Line.CreateBound(new XYZ((0.0 - num) / 2.0, 2.0, 0.0), new XYZ(num / 2.0, 2.0, 0.0));
						Dimension dimension = document.FamilyCreate.NewDimension(viewPlan, line, referenceArray);
						if (dimension != null)
						{
							dimension.AreSegmentsEqual = true;
						}
						ReferenceArray referenceArray2 = new ReferenceArray();
						referenceArray2.Append(referencePlane3.GetReference());
						referenceArray2.Append(referencePlane4.GetReference());
						Line line2 = Line.CreateBound(new XYZ((0.0 - num) / 2.0, 3.0, 0.0), new XYZ(num / 2.0, 3.0, 0.0));
						Dimension dimension2 = document.FamilyCreate.NewDimension(viewPlan, line2, referenceArray2);
						if (dimension2 != null && familyParameter != null)
						{
							dimension2.FamilyLabel = familyParameter;
						}
						ReferenceArray referenceArray3 = new ReferenceArray();
						referenceArray3.Append(referencePlane5.GetReference());
						referenceArray3.Append(referencePlane2.GetReference());
						referenceArray3.Append(referencePlane6.GetReference());
						Line line3 = Line.CreateBound(new XYZ(2.0, (0.0 - num2) / 2.0, 0.0), new XYZ(2.0, num2 / 2.0, 0.0));
						Dimension dimension3 = document.FamilyCreate.NewDimension(viewPlan, line3, referenceArray3);
						if (dimension3 != null)
						{
							dimension3.AreSegmentsEqual = true;
						}
						ReferenceArray referenceArray4 = new ReferenceArray();
						referenceArray4.Append(referencePlane5.GetReference());
						referenceArray4.Append(referencePlane6.GetReference());
						Line line4 = Line.CreateBound(new XYZ(3.0, (0.0 - num2) / 2.0, 0.0), new XYZ(3.0, num2 / 2.0, 0.0));
						Dimension dimension4 = document.FamilyCreate.NewDimension(viewPlan, line4, referenceArray4);
						if (dimension4 != null && familyParameter2 != null)
						{
							dimension4.FamilyLabel = familyParameter2;
						}
					}
					catch (Exception ex2)
					{
						LogHelper.WjZndVAcK3k("Khong the tao Dimension rang buoc cho HT_BeamVoidCutter: " + ex2.Message);
					}
				}
				CurveArrArray curveArrArray = new CurveArrArray();
				CurveArray curveArray = new CurveArray();
				XYZ xYZ2 = new XYZ((0.0 - num) / 2.0, (0.0 - num2) / 2.0, 0.0);
				XYZ xYZ3 = new XYZ(num / 2.0, (0.0 - num2) / 2.0, 0.0);
				XYZ xYZ4 = new XYZ(num / 2.0, num2 / 2.0, 0.0);
				XYZ xYZ5 = new XYZ((0.0 - num) / 2.0, num2 / 2.0, 0.0);
				curveArray.Append(Line.CreateBound(xYZ2, xYZ3));
				curveArray.Append(Line.CreateBound(xYZ3, xYZ4));
				curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
				curveArray.Append(Line.CreateBound(xYZ5, xYZ2));
				curveArrArray.Append(curveArray);
				Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.Zero);
				SketchPlane sketchPlane = SketchPlane.Create(document, plane);
				Extrusion extrusion = document.FamilyCreate.NewExtrusion(isSolid: false, curveArrArray, sketchPlane, num3);
				if (viewPlan != null && referencePlane3 != null && referencePlane4 != null && referencePlane5 != null && referencePlane6 != null)
				{
					try
					{
						document.Regenerate();
						if (extrusion.Sketch != null)
						{
							foreach (CurveArray item2 in extrusion.Sketch.Profile)
							{
								foreach (Curve item3 in item2)
								{
									if (item3.Reference == null || !(item3 is Line line5))
									{
										continue;
									}
									XYZ xYZ6 = (line5.GetEndPoint(0) + line5.GetEndPoint(1)) / 2.0;
									if (Math.Abs(xYZ6.X - (0.0 - num) / 2.0) >= 0.05)
									{
										if (Math.Abs(xYZ6.X - num / 2.0) >= 0.05)
										{
											if (Math.Abs(xYZ6.Y - (0.0 - num2) / 2.0) >= 0.05)
											{
												if (Math.Abs(xYZ6.Y - num2 / 2.0) < 0.05)
												{
													document.FamilyCreate.NewAlignment(viewPlan, referencePlane6.GetReference(), item3.Reference);
												}
											}
											else
											{
												document.FamilyCreate.NewAlignment(viewPlan, referencePlane5.GetReference(), item3.Reference);
											}
										}
										else
										{
											document.FamilyCreate.NewAlignment(viewPlan, referencePlane4.GetReference(), item3.Reference);
										}
									}
									else
									{
										document.FamilyCreate.NewAlignment(viewPlan, referencePlane3.GetReference(), item3.Reference);
									}
								}
							}
						}
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("Khong the lock Alignment cho HT_BeamVoidCutter: " + ex3.Message);
					}
				}
				try
				{
					Parameter parameter4 = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_END_PARAM);
					if (parameter4 != null && familyParameter3 != null)
					{
						familyManager.AssociateElementParameterToFamilyParameter(parameter4, familyParameter3);
					}
				}
				catch (Exception ex4)
				{
					LogHelper.WjZndVAcK3k("Khong the gan CutDepth cho EXTRUSION_END_PARAM: " + ex4.Message);
				}
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(1);
				}
				transaction.Commit();
			}
			SaveAsOptions options = new SaveAsOptions
			{
				OverwriteExistingFile = true
			};
			document.SaveAs(string_0, options);
		}
		catch (Exception ex5)
		{
			LogHelper.dJPnYzDI6v1("Loi khi tao HT_BeamVoidCutter.rfa: ", ex5);
		}
		finally
		{
			document?.Close(saveModified: false);
		}
	}

	private static string OfwlwQ8gOtj()
	{
		EmbeddedFamilyExtractor.J9Gl9oImXOU();
		string text = Path.Combine(EmbeddedFamilyExtractor.TargetTemplateFolder, "Metric Generic Model.rft");
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Templates", "Metric Generic Model.rft");
		if (File.Exists(text2))
		{
			return text2;
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk");
		if (Directory.Exists(path))
		{
			try
			{
				string[] files = Directory.GetFiles(path, "Metric Generic Model.rft", SearchOption.AllDirectories);
				if (files.Length != 0)
				{
					return files[0];
				}
			}
			catch
			{
			}
		}
		return string.Empty;
	}

	private static bool uDklw6RqVe7(Autodesk.Revit.DB.Document document_0, FamilySymbol familySymbol_0, BeamCutCandidate beamCutCandidate_0, DucDamHaCoteSettings ducDamHaCoteSettings_0, out ElementId elementId_0, out string string_0)
	{
		elementId_0 = ElementId.InvalidElementId;
		string_0 = string.Empty;
		try
		{
			if (!familySymbol_0.IsActive)
			{
				familySymbol_0.Activate();
			}
			QE3lwhAL1A6(document_0, familySymbol_0.Family);
			double num = Math.Round(beamCutCandidate_0.CutLengthMm, 1) + 2.0 * ducDamHaCoteSettings_0.MoRongBienMm;
			if (!(num >= 10.0))
			{
				num = 10.0;
			}
			double beamWidthMm = beamCutCandidate_0.BeamWidthMm;
			double chieuSauMm = ducDamHaCoteSettings_0.ChieuSauMm;
			double num2 = chieuSauMm;
			double z = beamCutCandidate_0.TopZ - chieuSauMm * 0.0032808398950131233;
			XYZ xYZ = new XYZ(beamCutCandidate_0.MidPoint.X, beamCutCandidate_0.MidPoint.Y, z);
			FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol_0, StructuralType.NonStructural);
			if (familyInstance != null)
			{
				elementId_0 = familyInstance.Id;
				XYZ xYZ2 = new XYZ(beamCutCandidate_0.Direction.X, beamCutCandidate_0.Direction.Y, 0.0).Normalize();
				if (!(xYZ2.GetLength() <= 0.0001))
				{
					double num3 = XYZ.BasisY.AngleOnPlaneTo(xYZ2, XYZ.BasisZ);
					if (Math.Abs(num3) > 0.0001 && Math.Abs(num3 - Math.PI * 2.0) > 0.0001)
					{
						Line axis = Line.CreateBound(xYZ, xYZ + XYZ.BasisZ);
						ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num3);
					}
				}
				Parameter parameter = familyInstance.LookupParameter("CutWidth");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(beamWidthMm * 0.0032808398950131233);
				}
				Parameter parameter2 = familyInstance.LookupParameter("CutHeight");
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(num * 0.0032808398950131233);
				}
				Parameter parameter3 = familyInstance.LookupParameter("CutDepth");
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(num2 * 0.0032808398950131233);
				}
				Parameter parameter4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter4 != null && !parameter4.IsReadOnly)
				{
					parameter4.Set(ducDamHaCoteSettings_0.Comments);
				}
				document_0.Regenerate();
				bool flag = false;
				string text = string.Empty;
				try
				{
					if (!InstanceVoidCutUtils.InstanceVoidCutExists(beamCutCandidate_0.Beam, familyInstance))
					{
						InstanceVoidCutUtils.AddInstanceVoidCut(document_0, beamCutCandidate_0.Beam, familyInstance);
					}
					flag = InstanceVoidCutUtils.InstanceVoidCutExists(beamCutCandidate_0.Beam, familyInstance);
				}
				catch (Exception ex)
				{
					text = ex.Message;
				}
				try
				{
					if (!JoinGeometryUtils.AreElementsJoined(document_0, beamCutCandidate_0.Beam, familyInstance))
					{
						JoinGeometryUtils.JoinGeometry(document_0, beamCutCandidate_0.Beam, familyInstance);
					}
					if (JoinGeometryUtils.AreElementsJoined(document_0, beamCutCandidate_0.Beam, familyInstance))
					{
						flag = true;
					}
				}
				catch (Exception ex2)
				{
					if (string.IsNullOrEmpty(text))
					{
						text = ex2.Message;
					}
				}
				if (!flag)
				{
					try
					{
						if (!InstanceVoidCutUtils.InstanceVoidCutExists(beamCutCandidate_0.Beam, familyInstance))
						{
							InstanceVoidCutUtils.AddInstanceVoidCut(document_0, beamCutCandidate_0.Beam, familyInstance);
						}
						flag = InstanceVoidCutUtils.InstanceVoidCutExists(beamCutCandidate_0.Beam, familyInstance);
					}
					catch (Exception ex3)
					{
						text = ex3.Message;
					}
				}
				if (!flag)
				{
					string_0 = text;
					try
					{
						document_0.Delete(familyInstance.Id);
					}
					catch
					{
					}
					elementId_0 = ElementId.InvalidElementId;
					return false;
				}
				return true;
			}
			string_0 = "NewFamilyInstance tra ve null";
			return false;
		}
		catch (Exception ex4)
		{
			string_0 = ex4.Message;
			LogHelper.dJPnYzDI6v1($"Loi khi CutBeamWithVoid cho dam {beamCutCandidate_0.BeamId}: ", ex4);
			return false;
		}
	}

	public static int SE5lwrHt70U(Autodesk.Revit.DB.Document document_0, IList<FamilyInstance> ilist_0)
	{
		int num = 0;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return 0;
		}
		using Transaction transaction = new Transaction(document_0, "Khoi phuc dam ha cote");
		transaction.Start();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (FamilyInstance item in ilist_0)
		{
			try
			{
				if (InstanceVoidCutUtils.CanBeCutWithVoid(item))
				{
					foreach (ElementId cuttingVoidInstance in InstanceVoidCutUtils.GetCuttingVoidInstances(item))
					{
						Element element = document_0.GetElement(cuttingVoidInstance);
						if (element == null)
						{
							continue;
						}
						string text = element.Name ?? "";
						Parameter parameter = element.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						object obj;
						if (parameter != null)
						{
							obj = parameter.AsString();
							if (obj != null)
							{
								goto IL_00e2;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_00e2;
						IL_00e2:
						string text2 = (string)obj;
						if (text.IndexOf("Void", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("HaCote", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							hashSet.Add(cuttingVoidInstance);
						}
					}
				}
				foreach (ElementId dependentElement in item.GetDependentElements(new ElementClassFilter(typeof(Opening))))
				{
					hashSet.Add(dependentElement);
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k($"Loi khi quet khoi phuc dam {item.Id}: {ex.Message}");
			}
		}
		foreach (FamilyInstance item2 in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>().Where((FamilyInstance fi) =>
		{
			FamilySymbol symbol = fi.Symbol;
			object obj3;
			if (symbol != null)
			{
				obj3 = symbol.FamilyName;
				if (obj3 != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = fi.Name ?? "";
			goto IL_001b;
			IL_001b:
			Parameter parameter2 = ((Element)fi).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj4;
			if (parameter2 != null)
			{
				obj4 = parameter2.AsString();
				if (obj4 != null)
				{
					goto IL_003b;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "";
			goto IL_003b;
			IL_003b:
			string text3 = (string)obj4;
			if (((string)obj3).Equals("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return text3.IndexOf("HT_HaCote_WC", StringComparison.OrdinalIgnoreCase) >= 0;
		})
			.ToList())
		{
			hashSet.Add(item2.Id);
		}
		foreach (ElementId item3 in hashSet)
		{
			try
			{
				document_0.Delete(item3);
				num++;
			}
			catch
			{
			}
		}
		transaction.Commit();
		return num;
	}

	private static void cP6lwXZHFHh(FamilyInstance familyInstance_0, out double double_0, out double double_1)
	{
		double_0 = 200.0;
		double_1 = 350.0;
		try
		{
			FamilySymbol symbol = familyInstance_0.Symbol;
			if (symbol != null)
			{
				Parameter parameter = symbol.LookupParameter("b") ?? symbol.LookupParameter("B") ?? symbol.LookupParameter("Width") ?? symbol.LookupParameter("ChieuRong") ?? symbol.LookupParameter("Rộng");
				if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.0)
				{
					double_0 = parameter.AsDouble() * 304.8;
				}
				Parameter parameter2 = symbol.LookupParameter("h") ?? symbol.LookupParameter("H") ?? symbol.LookupParameter("Height") ?? symbol.LookupParameter("ChieuCao") ?? symbol.LookupParameter("Cao");
				if (parameter2 != null && parameter2.HasValue && parameter2.AsDouble() > 0.0)
				{
					double_1 = parameter2.AsDouble() * 304.8;
				}
			}
		}
		catch
		{
		}
	}

	private static void qYRlw0CsudR(Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, out double double_1, out XYZ xyz_2)
	{
		double_1 = xyz_0.Z;
		xyz_2 = XYZ.Zero;
		XYZ xYZ = new XYZ(xyz_1.X, xyz_1.Y, 0.0);
		xYZ = ((!(xYZ.GetLength() <= 0.0001)) ? xYZ.Normalize() : XYZ.BasisX);
		XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
		try
		{
			using Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				double qvxJGv9xOWy = double.MinValue;
				double QerJGG0Au2M = 0.0;
				XYZ MX3JGBvoER7 = XYZ.Zero;
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Solid object_)
					{
						lYQlwId2VQt(object_);
					}
					else
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							continue;
						}
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (!(instanceGeometry != null))
						{
							continue;
						}
						foreach (GeometryObject item2 in instanceGeometry)
						{
							if (item2 is Solid object_2)
							{
								lYQlwId2VQt(object_2);
							}
						}
					}
					void lYQlwId2VQt(object obj2)
					{
						if ((GeometryObject)obj2 == null || !(((Solid)obj2).Volume > 1E-06))
						{
							return;
						}
						using (BoundingBoxXYZ boundingBoxXYZ4 = ((Solid)obj2).GetBoundingBox())
						{
							if (boundingBoxXYZ4 != null)
							{
								Transform transform = boundingBoxXYZ4.Transform ?? Transform.Identity;
								XYZ min = boundingBoxXYZ4.Min;
								XYZ max = boundingBoxXYZ4.Max;
								for (int i = 0; i < 2; i++)
								{
									double x = ((i == 0) ? min.X : max.X);
									for (int j = 0; j < 2; j++)
									{
										double y = ((j == 0) ? min.Y : max.Y);
										for (int k = 0; k < 2; k++)
										{
											double z = ((k == 0) ? min.Z : max.Z);
											XYZ xYZ3 = transform.OfPoint(new XYZ(x, y, z));
											if (!(xYZ3.Z <= qvxJGv9xOWy))
											{
												qvxJGv9xOWy = xYZ3.Z;
											}
										}
									}
								}
							}
						}
						try
						{
							XYZ xYZ4 = ((Solid)obj2).ComputeCentroid();
							double volume = ((Solid)obj2).Volume;
							MX3JGBvoER7 += xYZ4 * volume;
							QerJGG0Au2M += volume;
						}
						catch
						{
						}
					}
				}
				if (qvxJGv9xOWy <= double.MinValue)
				{
					BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double_1 = boundingBoxXYZ.Max.Z;
					}
				}
				else
				{
					double_1 = qvxJGv9xOWy;
				}
				if (QerJGG0Au2M <= 1E-06)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						double num = ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5 - xyz_0).DotProduct(xYZ2);
						if (Math.Abs(num) > 0.0001)
						{
							xyz_2 = xYZ2 * num;
						}
					}
				}
				else
				{
					double num2 = (MX3JGBvoER7 / QerJGG0Au2M - xyz_0).DotProduct(xYZ2);
					if (Math.Abs(num2) > 0.0001)
					{
						xyz_2 = xYZ2 * num2;
					}
				}
				return;
			}
		}
		catch
		{
		}
		BoundingBoxXYZ boundingBoxXYZ3 = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ3 == null)
		{
			double_1 = xyz_0.Z + double_0 * 0.5 * 0.0032808398950131233;
			return;
		}
		double_1 = boundingBoxXYZ3.Max.Z;
		double num3 = ((boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) * 0.5 - xyz_0).DotProduct(xYZ2);
		if (Math.Abs(num3) > 0.0001)
		{
			xyz_2 = xYZ2 * num3;
		}
	}

	private static bool pAulw2QQcf4(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8, out double double_9)
	{
		double_8 = 0.0;
		double_9 = 1.0;
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double[] array = new double[4]
		{
			0.0 - num,
			num,
			0.0 - num2,
			num2
		};
		double[] array2 = new double[4]
		{
			double_0 - double_4,
			double_5 - double_0,
			double_1 - double_6,
			double_7 - double_1
		};
		int num3 = 0;
		while (true)
		{
			if (num3 < 4)
			{
				if (Math.Abs(array[num3]) >= 1E-09)
				{
					double num4 = array2[num3] / array[num3];
					if (array[num3] >= 0.0)
					{
						if (!(num4 >= double_8))
						{
							return false;
						}
						if (!(num4 >= double_9))
						{
							double_9 = num4;
						}
					}
					else
					{
						if (num4 > double_9)
						{
							break;
						}
						if (num4 > double_8)
						{
							double_8 = num4;
						}
					}
				}
				else if (array2[num3] < 0.0)
				{
					return false;
				}
				num3++;
				continue;
			}
			return double_8 <= double_9;
		}
		return false;
	}

	private static XYZ dbXlwfPqiOA(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return xyz_0 - xyz_2 * num;
	}

	internal static bool ww5jE5QQ7ZM6UQj4ZKSL()
	{
		return mFTvyJQQ1yPWZhJPKl49 == null;
	}
}
