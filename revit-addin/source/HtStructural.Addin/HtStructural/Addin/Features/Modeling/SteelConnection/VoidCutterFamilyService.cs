using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class VoidCutterFamilyService
{
	public class yp8WF7hmgiFIQSwG5BvD : IFamilyLoadOptions
	{
		private static object rTDNj5y64U0FkoNvBJm8;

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

		internal static bool nTs2WVy6oWy9pE3ODu90()
		{
			return rTDNj5y64U0FkoNvBJm8 == null;
		}
	}

	public class rdBU6yhmaCNiRuWlmQpe : IFailuresPreprocessor
	{
		internal static object LEwwTwy6AvJlka0CZ1Mv;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
			if (failureMessages != null && failureMessages.Count != 0)
			{
				foreach (FailureMessageAccessor item in failureMessages)
				{
					if (item.GetSeverity() != FailureSeverity.Warning)
					{
						if (item.GetSeverity() == FailureSeverity.Error)
						{
							if (failuresAccessor_0.IsFailureResolutionPermitted(item))
							{
								failuresAccessor_0.ResolveFailure(item);
							}
							else
							{
								failuresAccessor_0.DeleteWarning(item);
							}
						}
					}
					else
					{
						failuresAccessor_0.DeleteWarning(item);
					}
				}
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool nRSgOFy6FKFyiFmf5YLW()
		{
			return LEwwTwy6AvJlka0CZ1Mv == null;
		}
	}

	internal static object trFt8QrlVpes6xdIiJQH;

	public static FamilySymbol? eNiTUzQYbWB(Document document_0)
	{
		try
		{
			FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_GenericModel).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol s) => s.FamilyName.Equals("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase) || s.Name.Equals("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase));
			if (familySymbol == null)
			{
				EmbeddedFamilyExtractor.J9Gl9oImXOU();
				string targetGenericFolder = EmbeddedFamilyExtractor.TargetGenericFolder;
				Directory.CreateDirectory(targetGenericFolder);
				string text = Path.Combine(targetGenericFolder, "HT_UniversalVoidCutter.rfa");
				if (!File.Exists(text))
				{
					try
					{
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						string name = "HtFamilies.Generic.HT_UniversalVoidCutter.rfa";
						using Stream stream = executingAssembly.GetManifestResourceStream(name);
						if (stream != null)
						{
							using FileStream destination = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None);
							stream.CopyTo(destination);
						}
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Khong the giai nen lai HT_UniversalVoidCutter.rfa: " + ex.Message);
					}
				}
				if (File.Exists(text))
				{
					if (!document_0.IsModifiable)
					{
						using Transaction transaction = new Transaction(document_0, "Load HT_UniversalVoidCutter");
						transaction.Start();
						familySymbol = pExTLVG6sNQ(document_0, text);
						transaction.Commit();
					}
					else
					{
						familySymbol = pExTLVG6sNQ(document_0, text);
					}
				}
				return familySymbol;
			}
			if (!familySymbol.IsActive)
			{
				if (document_0.IsModifiable)
				{
					familySymbol.Activate();
				}
				else
				{
					using Transaction transaction2 = new Transaction(document_0, "Activate HT_UniversalVoidCutter");
					transaction2.Start();
					familySymbol.Activate();
					transaction2.Commit();
				}
			}
			return familySymbol;
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi khi EnsureVoidCutterFamilyLoaded: ", ex2);
			return null;
		}
	}

	private static FamilySymbol? pExTLVG6sNQ(Document document_0, string string_0)
	{
		FamilySymbol familySymbol = null;
		try
		{
			if (document_0.LoadFamily(string_0, new yp8WF7hmgiFIQSwG5BvD(), out var family) && family != null)
			{
				ElementId elementId = family.GetFamilySymbolIds().FirstOrDefault();
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					familySymbol = document_0.GetElement(elementId) as FamilySymbol;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi nap " + string_0 + ": " + ex.Message);
		}
		if (familySymbol == null)
		{
			familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_GenericModel).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol s) => s.FamilyName.Equals("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase) || s.Name.Equals("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase));
		}
		if (familySymbol != null && !familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		return familySymbol;
	}

	public static void I02TLn0xZEx(Application application_0, string string_0)
	{
		string text = GdxTLiDleJF();
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			LogHelper.WjZndVAcK3k("Khong tim thay template Metric Generic Model.rft de sinh HT_UniversalVoidCutter.rfa.");
			return;
		}
		Document document = null;
		try
		{
			document = application_0.NewFamilyDocument(text);
			if (document == null)
			{
				return;
			}
			using (Transaction transaction = new Transaction(document, "Create HT Void Cutter"))
			{
				transaction.Start();
				Family ownerFamily = document.OwnerFamily;
				Parameter parameter = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(1);
					LogHelper.Log($"Da set FAMILY_ALLOW_CUT_WITH_VOIDS = {parameter.AsInteger()}");
				}
				Parameter parameter2 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALWAYS_VERTICAL);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(0);
				}
				Parameter parameter3 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_WORK_PLANE_BASED);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(1);
				}
				FamilyManager familyManager = document.FamilyManager;
				if (familyManager.CurrentType == null)
				{
					familyManager.NewType("Default");
				}
				FamilyParameter familyParameter = familyManager.get_Parameter("CutWidth") ?? familyManager.AddParameter("CutWidth", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				FamilyParameter familyParameter2 = familyManager.get_Parameter("CutHeight") ?? familyManager.AddParameter("CutHeight", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				FamilyParameter familyParameter3 = familyManager.get_Parameter("CutDepth") ?? familyManager.AddParameter("CutDepth", GroupTypeId.Geometry, SpecTypeId.Length, isInstance: true);
				double num = 0.9842519685039369;
				double num2 = 1.4763779527559056;
				double num3 = 0.09842519685039369;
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
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Khong the tao rang buoc ReferencePlane/Dimension cho Void: " + ex.Message);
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
									if (item3.Reference == null)
									{
										continue;
									}
									Line line5 = item3 as Line;
									if (!(line5 != null))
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
					catch (Exception ex2)
					{
						LogHelper.WjZndVAcK3k("Khong the lock Alignment cho sketch curves cua Void: " + ex2.Message);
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
				catch (Exception ex3)
				{
					LogHelper.WjZndVAcK3k("Khong the gan tham so CutDepth cho EXTRUSION_END_PARAM: " + ex3.Message);
				}
				transaction.Commit();
			}
			SaveAsOptions options = new SaveAsOptions
			{
				OverwriteExistingFile = true
			};
			document.SaveAs(string_0, options);
			LogHelper.Log("Da tu dong sinh thanh cong file " + string_0);
		}
		catch (Exception ex4)
		{
			LogHelper.dJPnYzDI6v1("Loi khi tu dong sinh HT_UniversalVoidCutter.rfa: ", ex4);
		}
		finally
		{
			document?.Close(saveModified: false);
		}
	}

	public static bool GlbTLs6SbZH(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, out ElementId elementId_0)
	{
		return SCQTLUHE72M(document_0, element_0, xyz_0, xyz_1, XYZ.BasisX, 4000.0, 4000.0, 3000.0, out elementId_0);
	}

	public static bool cL9TLHXQrPk(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, double double_2, out ElementId elementId_0)
	{
		return SCQTLUHE72M(document_0, element_0, xyz_0, xyz_1, XYZ.BasisX, double_0, double_1, double_2, out elementId_0);
	}

	public static bool SCQTLUHE72M(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, out ElementId elementId_0)
	{
		elementId_0 = ElementId.InvalidElementId;
		try
		{
			FamilySymbol familySymbol = eNiTUzQYbWB(document_0);
			if (familySymbol != null)
			{
				XYZ xYZ = xyz_1.Normalize();
				XYZ xYZ2 = ((xyz_2 != null && !(xyz_2.GetLength() <= 0.0001)) ? xyz_2 : XYZ.BasisX);
				xYZ2 -= xYZ2.DotProduct(xYZ) * xYZ;
				if (!(xYZ2.GetLength() >= 0.001))
				{
					xYZ2 = ((!(Math.Abs(xYZ.Z) >= 0.8)) ? xYZ.CrossProduct(XYZ.BasisZ) : xYZ.CrossProduct(XYZ.BasisX));
				}
				xYZ2 = xYZ2.Normalize();
				FamilyInstance familyInstance = null;
				PlanarFace planarFace = kuRTLLKj4NW(element_0, xYZ);
				if (planarFace != null && planarFace.Reference != null)
				{
					try
					{
						familyInstance = document_0.Create.NewFamilyInstance(planarFace.Reference, xyz_0, xYZ2, familySymbol);
						LogHelper.Log($"Da tao VoidCutter truc tiep tren EndFace cua element {element_0.Id}");
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Khong the tao Void truc tiep tren EndFace: " + ex.Message);
					}
				}
				if (familyInstance == null)
				{
					try
					{
						View view = document_0.ActiveView ?? new FilteredElementCollector(document_0).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && v.ViewType == ViewType.FloorPlan);
						if (view != null)
						{
							XYZ xYZ3 = xYZ.CrossProduct(XYZ.BasisZ);
							if (!(xYZ3.GetLength() >= 0.001))
							{
								xYZ3 = xYZ.CrossProduct(XYZ.BasisY);
							}
							xYZ3 = xYZ3.Normalize();
							XYZ bubbleEnd = xyz_0 - xYZ3 * 10.0;
							XYZ freeEnd = xyz_0 + xYZ3 * 10.0;
							XYZ cutVec = xYZ;
							ReferencePlane referencePlane = document_0.Create.NewReferencePlane(bubbleEnd, freeEnd, cutVec, view);
							if (referencePlane != null)
							{
								Reference reference = referencePlane.GetReference();
								if (reference != null)
								{
									familyInstance = document_0.Create.NewFamilyInstance(reference, xyz_0, xYZ2, familySymbol);
									LogHelper.Log($"Da tao VoidCutter tren ReferencePlane tai pointOnPlane cho element {element_0.Id}");
								}
							}
						}
					}
					catch (Exception ex2)
					{
						LogHelper.WjZndVAcK3k("Khong the tao Void qua ReferencePlane: " + ex2.Message);
					}
				}
				if (familyInstance == null)
				{
					try
					{
						familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol, StructuralType.NonStructural);
						LogHelper.Log($"Da tao VoidCutter unhosted tai pointOnPlane cho element {element_0.Id}");
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("Khong the tao VoidCutter truc tiep: " + ex3.Message);
						return false;
					}
				}
				if (familyInstance == null)
				{
					return false;
				}
				elementId_0 = familyInstance.Id;
				try
				{
					Parameter parameter = familyInstance.LookupParameter("CutWidth");
					if (parameter != null && !parameter.IsReadOnly && !(double_0 <= 0.0))
					{
						parameter.Set(double_0 / 304.8);
					}
					Parameter parameter2 = familyInstance.LookupParameter("CutHeight");
					if (parameter2 != null && !parameter2.IsReadOnly && double_1 > 0.0)
					{
						parameter2.Set(double_1 / 304.8);
					}
					Parameter parameter3 = familyInstance.LookupParameter("CutDepth");
					if (parameter3 != null && !parameter3.IsReadOnly && double_2 > 0.0)
					{
						parameter3.Set(double_2 / 304.8);
					}
					LogHelper.Log($"Da set cac tham so CutWidth={double_0}mm, CutHeight={double_1}mm, CutDepth={double_2}mm cho VoidInstance {familyInstance.Id}");
				}
				catch (Exception ex4)
				{
					LogHelper.WjZndVAcK3k("Khong the set tham so tren void instance: " + ex4.Message);
				}
				try
				{
					InstanceVoidCutUtils.AddInstanceVoidCut(document_0, element_0, familyInstance);
					LogHelper.Log($"Da dung InstanceVoidCutUtils cat thanh cong cau kien {element_0.Id} bang VoidCutter {familyInstance.Id}");
					return true;
				}
				catch (Exception ex5)
				{
					LogHelper.WjZndVAcK3k("Loi khi thuc hien cat voi Void: " + ex5.Message);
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
			}
			LogHelper.WjZndVAcK3k("Khong the lay FamilySymbol HT_VoidCutter.");
			return false;
		}
		catch (Exception ex6)
		{
			LogHelper.dJPnYzDI6v1("Loi khi thuc hien CutElementWithPlane: ", ex6);
			return false;
		}
	}

	private static PlanarFace? kuRTLLKj4NW(Element element_0, XYZ xyz_0)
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
				return null;
			}
			PlanarFace bestFace = null;
			double double_ = 0.5;
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >1E-06, Faces: not null } solid))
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
						if (item2 is Solid { Volume: >1E-06, Faces: not null } solid2)
						{
							iGYTLC73D59(solid2, xyz_0, ref bestFace, ref double_);
						}
					}
				}
				else
				{
					iGYTLC73D59(solid, xyz_0, ref bestFace, ref double_);
				}
			}
			return bestFace;
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi tim EndFace cua targetElement: " + ex.Message);
			return null;
		}
	}

	private static void iGYTLC73D59(Solid solid_0, XYZ xyz_0, ref PlanarFace? bestFace, ref double double_0)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace { Reference: not null } planarFace)
			{
				double num = planarFace.FaceNormal.Normalize().DotProduct(xyz_0);
				if (num > double_0)
				{
					double_0 = num;
					bestFace = planarFace;
				}
			}
		}
	}

	private static string GdxTLiDleJF()
	{
		EmbeddedFamilyExtractor.J9Gl9oImXOU();
		string text = Path.Combine(EmbeddedFamilyExtractor.TargetTemplateFolder, "Metric Generic Model.rft");
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Templates", "Metric Generic Model.rft");
		if (!File.Exists(text2))
		{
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
			return "";
		}
		return text2;
	}

	internal static bool Hmv0R1rlnEnKaWRsuy7v()
	{
		return trFt8QrlVpes6xdIiJQH == null;
	}
}
