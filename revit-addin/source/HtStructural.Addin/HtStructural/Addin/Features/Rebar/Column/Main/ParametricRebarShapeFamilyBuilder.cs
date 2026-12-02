using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class ParametricRebarShapeFamilyBuilder
{
	private static object VM5fpZwOMQYYaaLuBok5;

	public static Family gMaLEhAMjOt(Document document_0, RebarShapeFamilySpec rebarShapeFamilySpec_0, out string string_0, out string string_1, out string string_2)
	{
		if (document_0 != null)
		{
			if (rebarShapeFamilySpec_0 == null)
			{
				throw new ArgumentNullException("options");
			}
			string_2 = string.Empty;
			string_1 = string.Empty;
			string_0 = rebarShapeFamilySpec_0.FamilyName;
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = $"HT_Rebar2D_{rebarShapeFamilySpec_0.ShapeCode}_{DateTime.Now:yyyyMMdd_HHmmss}";
			}
			string text = TDsLESqVTBE(document_0.Application, rebarShapeFamilySpec_0.Mode);
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				throw new FileNotFoundException("Khong tim thay file Family Template (.rft) phu hop tren may tinh.");
			}
			Document document = document_0.Application.NewFamilyDocument(text);
			if (document != null)
			{
				try
				{
					using (Transaction transaction = new Transaction(document, "Build Parametric Rebar Shape"))
					{
						transaction.Start();
						View view = dimLEIVrcqK(document);
						if (view == null)
						{
							throw new InvalidOperationException("Khong tim thay View hop le trong Family Document de tao hinh hoc.");
						}
						q9gLEyNlRRH(document);
						fetLEQUT0jy(document, view, rebarShapeFamilySpec_0);
						transaction.Commit();
					}
					string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "RebarFamilies");
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string_1 = Path.Combine(text2, string_0 + ".rfa");
					SaveAsOptions options = new SaveAsOptions
					{
						OverwriteExistingFile = true
					};
					document.SaveAs(string_1, options);
					document.Close(saveModified: false);
					Family family = null;
					using (Transaction transaction2 = new Transaction(document_0, "Load Rebar Shape Family"))
					{
						transaction2.Start();
						document_0.LoadFamily(string_1, new ColumnOverwriteFamilyLoadOptions(), out family);
						if (family == null)
						{
							string asOPG0EZsAS = string_0;
							family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(asOPG0EZsAS, StringComparison.OrdinalIgnoreCase));
						}
						if (family != null)
						{
							foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
							{
								if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
								{
									familySymbol.Activate();
								}
							}
						}
						transaction2.Commit();
					}
					return family;
				}
				catch (Exception ex)
				{
					if (document != null)
					{
						try
						{
							document.Close(saveModified: false);
						}
						catch
						{
						}
					}
					throw ex;
				}
			}
			throw new InvalidOperationException("Khong the khoi tao Family Document tu template: " + text);
		}
		throw new ArgumentNullException("projectDoc");
	}

	public static bool MKGLEwD9eOB(Document document_0, RebarShapeFamilySpec rebarShapeFamilySpec_0, out string string_0)
	{
		if (document_0 != null)
		{
			if (!document_0.IsFamilyDocument)
			{
				throw new InvalidOperationException("Tai lieu hien tai khong phai la Family Document (.rfa / .rft).");
			}
			string_0 = string.Empty;
			using (Transaction transaction = new Transaction(document_0, "Tao Shape Thep 2D Parametric"))
			{
				transaction.Start();
				View view = dimLEIVrcqK(document_0);
				if (view == null)
				{
					throw new InvalidOperationException("Khong tim thay View hop le trong Family Document de tao hinh hoc.");
				}
				q9gLEyNlRRH(document_0);
				fetLEQUT0jy(document_0, view, rebarShapeFamilySpec_0);
				transaction.Commit();
			}
			return true;
		}
		throw new ArgumentNullException("familyDoc");
	}

	private static void fetLEQUT0jy(Document document_0, View view_0, RebarShapeFamilySpec rebarShapeFamilySpec_0)
	{
		string text = rebarShapeFamilySpec_0.ShapeCode ?? "Shape_00";
		FamilyManager familyManager = document_0.FamilyManager;
		bool isInstanceParameter = rebarShapeFamilySpec_0.IsInstanceParameter;
		if (familyManager.CurrentType == null)
		{
			string typeName = (string.IsNullOrWhiteSpace(rebarShapeFamilySpec_0.FamilyName) ? ("Shape_" + text) : rebarShapeFamilySpec_0.FamilyName);
			try
			{
				familyManager.NewType(typeName);
			}
			catch
			{
				if (familyManager.Types.Size > 0)
				{
					{
						IEnumerator enumerator = familyManager.Types.GetEnumerator();
						try
						{
							if (enumerator.MoveNext())
							{
								FamilyType currentType = (FamilyType)enumerator.Current;
								familyManager.CurrentType = currentType;
							}
						}
						finally
						{
							IDisposable disposable = enumerator as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
				}
			}
		}
		double num = (rebarShapeFamilySpec_0.Parameters.TryGetValue("A", out var value) ? Math.Max(value, 50.0) : 500.0);
		double num2 = (rebarShapeFamilySpec_0.Parameters.TryGetValue("B", out var value2) ? Math.Max(value2, 50.0) : 300.0);
		double num3 = (rebarShapeFamilySpec_0.Parameters.TryGetValue("C", out var value3) ? Math.Max(value3, 30.0) : 70.0);
		double num4;
		if (rebarShapeFamilySpec_0.Parameters.TryGetValue("D", out var value4))
		{
			num4 = Math.Max(value4, 6.0);
		}
		else
		{
			num4 = ((!rebarShapeFamilySpec_0.Parameters.TryGetValue("d", out var value5)) ? 10.0 : Math.Max(value5, 6.0));
		}
		double num5;
		if (rebarShapeFamilySpec_0.Parameters.TryGetValue("R", out var value6))
		{
			num5 = Math.Max(value6, 10.0);
		}
		else
		{
			num5 = ((!rebarShapeFamilySpec_0.Parameters.TryGetValue("r", out var value7)) ? 20.0 : Math.Max(value7, 10.0));
		}
		FamilyParameter familyParameter_ = XXQLE0oULpG(familyManager, "d", isInstanceParameter);
		FamilyParameter familyParameter = XXQLE0oULpG(familyManager, "R", isInstanceParameter);
		FamilyParameter familyParameter_2 = XXQLE0oULpG(familyManager, "L_Tong", isInstanceParameter);
		h39LE2eydB4(familyManager, familyParameter_, num4 * 0.0032808398950131233);
		h39LE2eydB4(familyManager, familyParameter, num5 * 0.0032808398950131233);
		if (!text.Equals("Shape_00", StringComparison.OrdinalIgnoreCase))
		{
			if (!text.Equals("Shape_11", StringComparison.OrdinalIgnoreCase))
			{
				if (!text.Equals("Shape_21", StringComparison.OrdinalIgnoreCase))
				{
					FamilyParameter familyParameter2 = XXQLE0oULpG(familyManager, "A", isInstanceParameter);
					FamilyParameter familyParameter3 = XXQLE0oULpG(familyManager, "B", isInstanceParameter);
					FamilyParameter familyParameter4 = XXQLE0oULpG(familyManager, "C", isInstanceParameter);
					h39LE2eydB4(familyManager, familyParameter2, num * 0.0032808398950131233);
					h39LE2eydB4(familyManager, familyParameter3, num2 * 0.0032808398950131233);
					h39LE2eydB4(familyManager, familyParameter4, num3 * 0.0032808398950131233);
					double num6 = num / 2.0 * 0.0032808398950131233;
					double num7 = num2 / 2.0 * 0.0032808398950131233;
					double val = num3 * 0.0032808398950131233;
					List<ReferencePlane> source = new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
					ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) => p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0);
					ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) => p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0);
					if (referencePlane == null)
					{
						referencePlane = source.FirstOrDefault((ReferencePlane p) => p.Pinned && Math.Abs(p.Normal.X) > 0.8);
					}
					if (referencePlane2 == null)
					{
						referencePlane2 = source.FirstOrDefault((ReferencePlane p) => p.Pinned && Math.Abs(p.Normal.Y) > 0.8);
					}
					ReferencePlane referencePlane3 = SNSLE6yCGWQ(document_0, view_0, new XYZ(0.0 - num6, 0.0, 0.0), XYZ.BasisY, "RP_Left");
					ReferencePlane referencePlane4 = SNSLE6yCGWQ(document_0, view_0, new XYZ(num6, 0.0, 0.0), XYZ.BasisY, "RP_Right");
					ReferencePlane referencePlane5 = SNSLE6yCGWQ(document_0, view_0, new XYZ(0.0, 0.0 - num7, 0.0), XYZ.BasisX, "RP_Bottom");
					ReferencePlane referencePlane6 = SNSLE6yCGWQ(document_0, view_0, new XYZ(0.0, num7, 0.0), XYZ.BasisX, "RP_Top");
					document_0.Regenerate();
					if (referencePlane != null)
					{
						try
						{
							ReferenceArray referenceArray = new ReferenceArray();
							referenceArray.Append(referencePlane3.GetReference());
							referenceArray.Append(referencePlane.GetReference());
							referenceArray.Append(referencePlane4.GetReference());
							Line line = Line.CreateBound(new XYZ(0.0 - num6, num7 + 0.35, 0.0), new XYZ(num6, num7 + 0.35, 0.0));
							Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
							if (dimension != null)
							{
								dimension.AreSegmentsEqual = true;
							}
						}
						catch
						{
						}
					}
					try
					{
						ReferenceArray referenceArray2 = new ReferenceArray();
						referenceArray2.Append(referencePlane3.GetReference());
						referenceArray2.Append(referencePlane4.GetReference());
						Line line2 = Line.CreateBound(new XYZ(0.0 - num6, num7 + 0.7, 0.0), new XYZ(num6, num7 + 0.7, 0.0));
						Dimension dimension2 = document_0.FamilyCreate.NewDimension(view_0, line2, referenceArray2);
						if (dimension2 != null && familyParameter2 != null)
						{
							dimension2.FamilyLabel = familyParameter2;
						}
					}
					catch
					{
					}
					if (referencePlane2 != null)
					{
						try
						{
							ReferenceArray referenceArray3 = new ReferenceArray();
							referenceArray3.Append(referencePlane5.GetReference());
							referenceArray3.Append(referencePlane2.GetReference());
							referenceArray3.Append(referencePlane6.GetReference());
							Line line3 = Line.CreateBound(new XYZ(num6 + 0.35, 0.0 - num7, 0.0), new XYZ(num6 + 0.35, num7, 0.0));
							Dimension dimension3 = document_0.FamilyCreate.NewDimension(view_0, line3, referenceArray3);
							if (dimension3 != null)
							{
								dimension3.AreSegmentsEqual = true;
							}
						}
						catch
						{
						}
					}
					try
					{
						ReferenceArray referenceArray4 = new ReferenceArray();
						referenceArray4.Append(referencePlane5.GetReference());
						referenceArray4.Append(referencePlane6.GetReference());
						Line line4 = Line.CreateBound(new XYZ(num6 + 0.7, 0.0 - num7, 0.0), new XYZ(num6 + 0.7, num7, 0.0));
						Dimension dimension4 = document_0.FamilyCreate.NewDimension(view_0, line4, referenceArray4);
						if (dimension4 != null && familyParameter3 != null)
						{
							dimension4.FamilyLabel = familyParameter3;
						}
					}
					catch
					{
					}
					double num8 = num5 * 0.0032808398950131233;
					double num9 = Math.Min(num6, num7) * 0.35;
					if (!(num8 <= num9))
					{
						num8 = num9;
					}
					if (!(num8 >= 0.01))
					{
						num8 = 0.01;
					}
					double num10 = Math.Sin(Math.PI / 4.0);
					double num11 = Math.Cos(Math.PI / 8.0);
					double num12 = Math.Sin(Math.PI / 8.0);
					XYZ xYZ = new XYZ(0.0 - num6 + num8, 0.0 - num7 + num8, 0.0);
					XYZ xYZ2 = new XYZ(0.0 - num6, 0.0 - num7 + num8, 0.0);
					XYZ xYZ3 = new XYZ(0.0 - num6 + num8, 0.0 - num7, 0.0);
					XYZ pointOnArc = xYZ + num8 * new XYZ(0.0 - num10, 0.0 - num10, 0.0);
					DetailCurve detailCurve = null;
					try
					{
						detailCurve = document_0.FamilyCreate.NewDetailCurve(view_0, Arc.Create(xYZ2, xYZ3, pointOnArc));
					}
					catch
					{
					}
					XYZ xYZ4 = new XYZ(num6 - num8, 0.0 - num7 + num8, 0.0);
					XYZ xYZ5 = new XYZ(num6 - num8, 0.0 - num7, 0.0);
					XYZ xYZ6 = new XYZ(num6, 0.0 - num7 + num8, 0.0);
					XYZ pointOnArc2 = xYZ4 + num8 * new XYZ(num10, 0.0 - num10, 0.0);
					try
					{
						document_0.FamilyCreate.NewDetailCurve(view_0, Arc.Create(xYZ5, xYZ6, pointOnArc2));
					}
					catch
					{
					}
					XYZ xYZ7 = new XYZ(0.0 - num6 + num8, num7 - num8, 0.0);
					XYZ xYZ8 = new XYZ(0.0 - num6, num7 - num8, 0.0);
					XYZ xYZ9 = new XYZ(0.0 - num6 + num8, num7, 0.0);
					XYZ pointOnArc3 = xYZ7 + num8 * new XYZ(0.0 - num10, num10, 0.0);
					try
					{
						document_0.FamilyCreate.NewDetailCurve(view_0, Arc.Create(xYZ8, xYZ9, pointOnArc3));
					}
					catch
					{
					}
					XYZ xYZ10 = new XYZ(num6 - num8, num7, 0.0);
					XYZ xYZ11 = new XYZ(num6, num7 - num8, 0.0);
					DetailCurve detailCurve2 = document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ3, xYZ5));
					DetailCurve detailCurve3 = document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ2, xYZ8));
					DetailCurve detailCurve4 = document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ9, xYZ10));
					DetailCurve detailCurve5 = document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ6, xYZ11));
					document_0.Regenerate();
					try
					{
						Reference reference = detailCurve2.GeometryCurve?.Reference;
						if (reference != null)
						{
							document_0.FamilyCreate.NewAlignment(view_0, referencePlane5.GetReference(), reference);
						}
					}
					catch
					{
					}
					try
					{
						Reference reference2 = detailCurve3.GeometryCurve?.Reference;
						if (reference2 != null)
						{
							document_0.FamilyCreate.NewAlignment(view_0, referencePlane3.GetReference(), reference2);
						}
					}
					catch
					{
					}
					try
					{
						Reference reference3 = detailCurve4.GeometryCurve?.Reference;
						if (reference3 != null)
						{
							document_0.FamilyCreate.NewAlignment(view_0, referencePlane6.GetReference(), reference3);
						}
					}
					catch
					{
					}
					try
					{
						Reference reference4 = detailCurve5.GeometryCurve?.Reference;
						if (reference4 != null)
						{
							document_0.FamilyCreate.NewAlignment(view_0, referencePlane4.GetReference(), reference4);
						}
					}
					catch
					{
					}
					XYZ xYZ12 = new XYZ(num6 - num8, num7 - num8, 0.0);
					double num13 = Math.Max(val, 0.08);
					XYZ xYZ13 = xYZ12 + num8 * new XYZ(num10, 0.0 - num10, 0.0);
					XYZ pointOnArc4 = xYZ12 + num8 * new XYZ(num11, num12, 0.0);
					try
					{
						document_0.FamilyCreate.NewDetailCurve(view_0, Arc.Create(xYZ10, xYZ13, pointOnArc4));
					}
					catch
					{
					}
					XYZ xYZ14 = xYZ13 + num13 * new XYZ(0.0 - num10, 0.0 - num10, 0.0);
					DetailCurve detailCurve6 = null;
					try
					{
						detailCurve6 = document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ13, xYZ14));
					}
					catch
					{
					}
					XYZ xYZ15 = xYZ12 + num8 * new XYZ(0.0 - num10, num10, 0.0);
					XYZ pointOnArc5 = xYZ12 + num8 * new XYZ(num12, num11, 0.0);
					try
					{
						document_0.FamilyCreate.NewDetailCurve(view_0, Arc.Create(xYZ11, xYZ15, pointOnArc5));
					}
					catch
					{
					}
					XYZ endpoint = xYZ15 + num13 * new XYZ(0.0 - num10, 0.0 - num10, 0.0);
					try
					{
						document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ15, endpoint));
					}
					catch
					{
					}
					document_0.Regenerate();
					if (detailCurve != null && familyParameter != null)
					{
						try
						{
							Reference reference5 = detailCurve.GeometryCurve?.Reference;
							if (reference5 != null)
							{
								XYZ origin = xYZ + num8 * 1.5 * new XYZ(0.0 - num10, 0.0 - num10, 0.0);
								Dimension dimension5 = document_0.FamilyCreate.NewRadialDimension(view_0, reference5, origin);
								if (dimension5 != null)
								{
									dimension5.FamilyLabel = familyParameter;
								}
							}
						}
						catch
						{
						}
					}
					if (detailCurve6 != null && familyParameter4 != null)
					{
						try
						{
							Reference reference6 = detailCurve6.GeometryCurve?.GetEndPointReference(0);
							Reference reference7 = detailCurve6.GeometryCurve?.GetEndPointReference(1);
							if (reference6 != null && reference7 != null)
							{
								ReferenceArray referenceArray5 = new ReferenceArray();
								referenceArray5.Append(reference6);
								referenceArray5.Append(reference7);
								XYZ xYZ16 = new XYZ(0.0 - num10, num10, 0.0);
								double num14 = 0.12;
								Line line5 = Line.CreateBound(xYZ13 + num14 * xYZ16, xYZ14 + num14 * xYZ16);
								Dimension dimension6 = document_0.FamilyCreate.NewDimension(view_0, line5, referenceArray5);
								if (dimension6 != null)
								{
									dimension6.FamilyLabel = familyParameter4;
								}
							}
						}
						catch
						{
						}
					}
					string text2 = rebarShapeFamilySpec_0.Formula;
					if (string.IsNullOrWhiteSpace(text2))
					{
						text2 = "2 * (A + B) + 2 * C";
					}
					S2WLEf19Brn(familyManager, familyParameter_2, text2);
				}
				else
				{
					FamilyParameter familyParameter5 = XXQLE0oULpG(familyManager, "A", isInstanceParameter);
					FamilyParameter familyParameter6 = XXQLE0oULpG(familyManager, "B", isInstanceParameter);
					FamilyParameter familyParameter_3 = XXQLE0oULpG(familyManager, "C", isInstanceParameter);
					h39LE2eydB4(familyManager, familyParameter5, num * 0.0032808398950131233);
					h39LE2eydB4(familyManager, familyParameter6, num2 * 0.0032808398950131233);
					h39LE2eydB4(familyManager, familyParameter_3, num3 * 0.0032808398950131233);
					ReferencePlane referencePlane_ = SNSLE6yCGWQ(document_0, view_0, XYZ.Zero, XYZ.BasisY, "RP_X0");
					ReferencePlane referencePlane_2 = SNSLE6yCGWQ(document_0, view_0, new XYZ(num2 * 0.0032808398950131233, 0.0, 0.0), XYZ.BasisY, "RP_XB");
					ReferencePlane referencePlane_3 = SNSLE6yCGWQ(document_0, view_0, XYZ.Zero, XYZ.BasisX, "RP_Y0");
					ReferencePlane referencePlane_4 = SNSLE6yCGWQ(document_0, view_0, new XYZ(0.0, num * 0.0032808398950131233, 0.0), XYZ.BasisX, "RP_YA");
					Dimension dimension7 = XdKLEry8fAv(document_0, view_0, referencePlane_, referencePlane_2, -0.3);
					if (dimension7 != null && familyParameter6 != null)
					{
						dimension7.FamilyLabel = familyParameter6;
					}
					Dimension dimension8 = TxgLEX4fOXI(document_0, view_0, referencePlane_3, referencePlane_4, -0.3);
					if (dimension8 != null && familyParameter5 != null)
					{
						dimension8.FamilyLabel = familyParameter5;
					}
					XYZ endpoint2 = new XYZ(0.0, num * 0.0032808398950131233, 0.0);
					XYZ zero = XYZ.Zero;
					XYZ xYZ17 = new XYZ(num2 * 0.0032808398950131233, 0.0, 0.0);
					XYZ endpoint3 = new XYZ(num2 * 0.0032808398950131233, num3 * 0.0032808398950131233, 0.0);
					document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(endpoint2, zero));
					document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(zero, xYZ17));
					document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(xYZ17, endpoint3));
					S2WLEf19Brn(familyManager, familyParameter_2, "A + B + C");
				}
			}
			else
			{
				FamilyParameter familyParameter7 = XXQLE0oULpG(familyManager, "A", isInstanceParameter);
				FamilyParameter familyParameter8 = XXQLE0oULpG(familyManager, "B", isInstanceParameter);
				h39LE2eydB4(familyManager, familyParameter7, num * 0.0032808398950131233);
				h39LE2eydB4(familyManager, familyParameter8, num2 * 0.0032808398950131233);
				ReferencePlane referencePlane_5 = SNSLE6yCGWQ(document_0, view_0, XYZ.Zero, XYZ.BasisY, "RP_X0");
				ReferencePlane referencePlane_6 = SNSLE6yCGWQ(document_0, view_0, new XYZ(num * 0.0032808398950131233, 0.0, 0.0), XYZ.BasisY, "RP_XA");
				ReferencePlane referencePlane_7 = SNSLE6yCGWQ(document_0, view_0, XYZ.Zero, XYZ.BasisX, "RP_Y0");
				ReferencePlane referencePlane_8 = SNSLE6yCGWQ(document_0, view_0, new XYZ(0.0, num2 * 0.0032808398950131233, 0.0), XYZ.BasisX, "RP_YB");
				Dimension dimension9 = XdKLEry8fAv(document_0, view_0, referencePlane_5, referencePlane_6, -0.3);
				if (dimension9 != null && familyParameter7 != null)
				{
					dimension9.FamilyLabel = familyParameter7;
				}
				Dimension dimension10 = TxgLEX4fOXI(document_0, view_0, referencePlane_7, referencePlane_8, -0.3);
				if (dimension10 != null && familyParameter8 != null)
				{
					dimension10.FamilyLabel = familyParameter8;
				}
				XYZ endpoint4 = new XYZ(0.0, num2 * 0.0032808398950131233, 0.0);
				XYZ zero2 = XYZ.Zero;
				XYZ endpoint5 = new XYZ(num * 0.0032808398950131233, 0.0, 0.0);
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(endpoint4, zero2));
				document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(zero2, endpoint5));
				S2WLEf19Brn(familyManager, familyParameter_2, "A + B");
			}
		}
		else
		{
			FamilyParameter familyParameter9 = XXQLE0oULpG(familyManager, "A", isInstanceParameter);
			h39LE2eydB4(familyManager, familyParameter9, num * 0.0032808398950131233);
			ReferencePlane referencePlane_9 = SNSLE6yCGWQ(document_0, view_0, XYZ.Zero, XYZ.BasisY, "RP_Left");
			ReferencePlane referencePlane_10 = SNSLE6yCGWQ(document_0, view_0, new XYZ(num * 0.0032808398950131233, 0.0, 0.0), XYZ.BasisY, "RP_Right");
			Dimension dimension11 = XdKLEry8fAv(document_0, view_0, referencePlane_9, referencePlane_10, -0.3);
			if (dimension11 != null && familyParameter9 != null)
			{
				dimension11.FamilyLabel = familyParameter9;
			}
			XYZ zero3 = XYZ.Zero;
			XYZ endpoint6 = new XYZ(num * 0.0032808398950131233, 0.0, 0.0);
			document_0.FamilyCreate.NewDetailCurve(view_0, Line.CreateBound(zero3, endpoint6));
			S2WLEf19Brn(familyManager, familyParameter_2, "A");
		}
	}

	private static ReferencePlane SNSLE6yCGWQ(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, string string_0)
	{
		XYZ basisZ = XYZ.BasisZ;
		XYZ bubbleEnd = xyz_0 - xyz_1 * 5.0;
		XYZ freeEnd = xyz_0 + xyz_1 * 5.0;
		ReferencePlane referencePlane = document_0.FamilyCreate.NewReferencePlane(bubbleEnd, freeEnd, basisZ, view_0);
		try
		{
			referencePlane.Name = string_0;
		}
		catch
		{
		}
		return referencePlane;
	}

	private static Dimension XdKLEry8fAv(Document document_0, View view_0, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, double double_0)
	{
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(referencePlane_1.GetReference());
			double x = referencePlane_0.FreeEnd.X;
			Line line = Line.CreateBound(endpoint2: new XYZ(referencePlane_1.FreeEnd.X, double_0, 0.0), endpoint1: new XYZ(x, double_0, 0.0));
			return document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
		}
		catch
		{
			return null;
		}
	}

	private static Dimension TxgLEX4fOXI(Document document_0, View view_0, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, double double_0)
	{
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(referencePlane_1.GetReference());
			double y = referencePlane_0.FreeEnd.Y;
			double y2 = referencePlane_1.FreeEnd.Y;
			Line line = Line.CreateBound(new XYZ(double_0, y, 0.0), new XYZ(double_0, y2, 0.0));
			return document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
		}
		catch
		{
			return null;
		}
	}

	private static FamilyParameter XXQLE0oULpG(FamilyManager familyManager_0, string string_0, bool bool_0)
	{
		foreach (FamilyParameter parameter in familyManager_0.Parameters)
		{
			if (parameter.Definition.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				return parameter;
			}
		}
		try
		{
			return familyManager_0.AddParameter(string_0, GroupTypeId.Geometry, SpecTypeId.Length, bool_0);
		}
		catch
		{
			return null;
		}
	}

	private static void h39LE2eydB4(FamilyManager familyManager_0, FamilyParameter familyParameter_0, double double_0)
	{
		if (familyParameter_0 == null || familyManager_0.CurrentType == null)
		{
			return;
		}
		try
		{
			familyManager_0.Set(familyParameter_0, double_0);
		}
		catch
		{
		}
	}

	private static void S2WLEf19Brn(FamilyManager familyManager_0, FamilyParameter familyParameter_0, string string_0)
	{
		if (familyParameter_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			familyManager_0.SetFormula(familyParameter_0, string_0);
		}
		catch
		{
		}
	}

	private static View dimLEIVrcqK(Document document_0)
	{
		if (document_0.ActiveView == null || document_0.ActiveView.IsTemplate)
		{
			List<View> source = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
				where v != null && !v.IsTemplate
				select v).ToList();
			return source.FirstOrDefault((View v) => v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.DraftingView) ?? source.FirstOrDefault();
		}
		return document_0.ActiveView;
	}

	private static void q9gLEyNlRRH(Document document_0)
	{
		foreach (ElementId item in (from e in new FilteredElementCollector(document_0).OfClass(typeof(CurveElement)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item);
			}
			catch
			{
			}
		}
		foreach (ElementId item2 in (from e in new FilteredElementCollector(document_0).OfClass(typeof(Dimension)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item2);
			}
			catch
			{
			}
		}
		foreach (ElementId item3 in (from ReferencePlane rp in new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane))
			where !rp.Pinned && rp.Name.IndexOf("Center", StringComparison.OrdinalIgnoreCase) < 0
			select rp.Id).ToList())
		{
			try
			{
				document_0.Delete(item3);
			}
			catch
			{
			}
		}
	}

	private static string TDsLESqVTBE(Application application_0, string string_0)
	{
		string searchPattern = ((string_0 == "GenericAnnotation") ? "*Generic Annotation*.rft" : "*Detail Item*.rft");
		string familyTemplatePath = application_0.FamilyTemplatePath;
		if (!string.IsNullOrEmpty(familyTemplatePath) && Directory.Exists(familyTemplatePath))
		{
			string[] files = Directory.GetFiles(familyTemplatePath, searchPattern, SearchOption.AllDirectories);
			if (files.Length != 0)
			{
				return files[0];
			}
		}
		string path = "C:\\ProgramData\\Autodesk";
		if (Directory.Exists(path))
		{
			string[] files2 = Directory.GetFiles(path, searchPattern, SearchOption.AllDirectories);
			if (files2.Length != 0)
			{
				return files2[0];
			}
		}
		return null;
	}

	internal static bool QrYnJpwO9jH34a7cQwg2()
	{
		return VM5fpZwOMQYYaaLuBok5 == null;
	}
}
