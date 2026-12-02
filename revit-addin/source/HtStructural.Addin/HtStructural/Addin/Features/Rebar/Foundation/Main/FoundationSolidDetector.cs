using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

internal static class FoundationSolidDetector
{
	private static readonly string[] a8BiNSAyyfD;

	private static readonly string[] bQ1iNWYrugH;

	private static readonly string[] r1xiN8xuy7h;

	private static readonly string[] SQxiN5m1OYN;

	private static readonly string[] eKdiNub1DRm;

	internal static object n5ivCRQVj3PPyo7cetRg;

	public static FoundationSolidDetectionResult VJNiNvlqLiZ(Element element_0)
	{
		FoundationSolidDetectionResult foundationSolidDetectionResult = new FoundationSolidDetectionResult();
		if (element_0 == null)
		{
			return foundationSolidDetectionResult;
		}
		List<Solid> list;
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return foundationSolidDetectionResult;
			}
			list = new List<Solid>();
			iG9iNwMdIg6(geometryElement, list);
		}
		catch
		{
			return foundationSolidDetectionResult;
		}
		if (list.Count == 0)
		{
			return foundationSolidDetectionResult;
		}
		Document document = element_0.Document;
		for (int i = 0; i < list.Count; i++)
		{
			FoundationSolidInfo foundationSolidInfo2 = Xi1iNQfahl9(document, list[i], i);
			if (foundationSolidInfo2 != null)
			{
				foundationSolidDetectionResult.Candidates.Add(foundationSolidInfo2);
			}
		}
		if (foundationSolidDetectionResult.Candidates.Count == 0)
		{
			return foundationSolidDetectionResult;
		}
		if (foundationSolidDetectionResult.Candidates.Count != 1)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (FoundationSolidInfo candidate in foundationSolidDetectionResult.Candidates)
			{
				FoundationSolidRole foundationSolidRole = meXiN2Wj2bc(candidate, out var bool_);
				if (foundationSolidRole != FoundationSolidRole.Other)
				{
					candidate.Role = foundationSolidRole;
					flag = true;
					if (bool_)
					{
						flag2 = true;
					}
				}
			}
			List<FoundationSolidInfo> list2 = foundationSolidDetectionResult.Candidates.Where((FoundationSolidInfo c) => c.Role == FoundationSolidRole.PileCap).ToList();
			if (list2.Count > 0)
			{
				foundationSolidDetectionResult.Selected = list2.OrderByDescending((FoundationSolidInfo c) => c.VolumeFt3).First();
				foundationSolidDetectionResult.Method = (flag2 ? FoundationDetectionMethod.Subcategory : FoundationDetectionMethod.Material);
				return foundationSolidDetectionResult;
			}
			miiiNfBcVvY(foundationSolidDetectionResult.Candidates.Where((FoundationSolidInfo c) => c.Role == FoundationSolidRole.Other).ToList(), foundationSolidDetectionResult.Candidates);
			List<FoundationSolidInfo> list3 = foundationSolidDetectionResult.Candidates.Where((FoundationSolidInfo c) => c.Role == FoundationSolidRole.Other).ToList();
			if (list3.Count == 0)
			{
				list3 = foundationSolidDetectionResult.Candidates.ToList();
			}
			foundationSolidDetectionResult.Selected = list3.OrderByDescending((FoundationSolidInfo c) => c.VolumeFt3).First();
			foundationSolidDetectionResult.Selected.Role = FoundationSolidRole.PileCap;
			foundationSolidDetectionResult.Method = (flag2 ? FoundationDetectionMethod.Subcategory : ((!flag) ? FoundationDetectionMethod.Geometry : FoundationDetectionMethod.Material));
			return foundationSolidDetectionResult;
		}
		foundationSolidDetectionResult.Candidates[0].Role = FoundationSolidRole.PileCap;
		foundationSolidDetectionResult.Selected = foundationSolidDetectionResult.Candidates[0];
		foundationSolidDetectionResult.Method = FoundationDetectionMethod.SingleSolid;
		return foundationSolidDetectionResult;
	}

	public static void Apply(FoundationItemModel model, FoundationSolidInfo info, bool isManual = false)
	{
		if (model != null && info != null)
		{
			model.Length = info.LengthMm;
			model.Width = info.WidthMm;
			model.Thickness = info.ThicknessMm;
			model.BasePoint = new XYZ(info.MinX, info.MinY, info.MinZ);
			model.TopPoint = new XYZ(info.MaxX, info.MaxY, info.MaxZ);
			model.BoundaryVertices = ((info.Outline == null || info.Outline.Count < 3) ? JpCiNhN6FJq(info.LengthMm, info.WidthMm) : new List<(double, double)>(info.Outline));
			model.SelectedSolidIndex = info.Index;
			if (isManual)
			{
				info.Role = FoundationSolidRole.PileCap;
				model.DetectionInfo = string.Format(CultureInfo.InvariantCulture, "Người dùng chọn - Khối #{0} ({1:F0}x{2:F0}x{3:F0} mm).", info.Index + 1, info.LengthMm, info.WidthMm, info.ThicknessMm);
			}
		}
	}

	public static void SoXiNB1R3Ie(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSolidInfo foundationSolidInfo_0, bool bool_0 = false)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || foundationSolidInfo_0 == null || efj1Pjn2Mp6NNsuaeNp6_0.BasePoint == null)
		{
			return;
		}
		double LD0Rb9FkndO = (foundationSolidInfo_0.MinX - efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X).swCnd3aqcXu();
		double O91RbxCMCR7 = (foundationSolidInfo_0.MinY - efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y).swCnd3aqcXu();
		efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices = ((foundationSolidInfo_0.Outline != null) ? foundationSolidInfo_0.Outline.Select(((double X, double Y) p) => (p.X + LD0Rb9FkndO, p.Y + O91RbxCMCR7)).ToList() : new List<(double, double)>());
		efj1Pjn2Mp6NNsuaeNp6_0.CoreBasePoint = new XYZ(foundationSolidInfo_0.MinX, foundationSolidInfo_0.MinY, foundationSolidInfo_0.MinZ);
		efj1Pjn2Mp6NNsuaeNp6_0.CoreTopPoint = new XYZ(foundationSolidInfo_0.MaxX, foundationSolidInfo_0.MaxY, foundationSolidInfo_0.MaxZ);
		efj1Pjn2Mp6NNsuaeNp6_0.SelectedCoreSolidIndex = foundationSolidInfo_0.Index;
		if (efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices.Count >= 3)
		{
			double num = efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices.Average(((double X, double Y) p) => p.X);
			double num2 = efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices.Average(((double X, double Y) p) => p.Y);
			XYZ xYZ = efj1Pjn2Mp6NNsuaeNp6_0.DirectionX ?? XYZ.BasisX;
			XYZ xYZ2 = efj1Pjn2Mp6NNsuaeNp6_0.DirectionY ?? XYZ.BasisY;
			efj1Pjn2Mp6NNsuaeNp6_0.SectionCutU = num * xYZ.X + num2 * xYZ.Y;
			efj1Pjn2Mp6NNsuaeNp6_0.SectionCutV = num * xYZ2.X + num2 * xYZ2.Y;
		}
		string text = (bool_0 ? "Người dùng chọn" : "Tự động nhận diện");
		efj1Pjn2Mp6NNsuaeNp6_0.CoreDetectionInfo = string.Format(CultureInfo.InvariantCulture, "{0} khối lõi #{1} - {2:F0}x{3:F0}x{4:F0} mm, cao hơn mặt đài {5:F0} mm.", text, foundationSolidInfo_0.Index + 1, foundationSolidInfo_0.LengthMm, foundationSolidInfo_0.WidthMm, foundationSolidInfo_0.ThicknessMm, efj1Pjn2Mp6NNsuaeNp6_0.CoreRiseHeightMm);
	}

	public static List<(double, double)> giKiNGtLMWt(List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return list_0;
		}
		List<(double, double)> list = new List<(double, double)> { list_0[0] };
		for (int i = 1; i < list_0.Count; i++)
		{
			(double, double) tuple = list.Last();
			(double, double) item = list_0[i];
			if (!(Math.Sqrt(Math.Pow(item.Item1 - tuple.Item1, 2.0) + Math.Pow(item.Item2 - tuple.Item2, 2.0)) <= 1.0))
			{
				list.Add(item);
			}
		}
		if (list.Count > 2 && Math.Sqrt(Math.Pow(list[0].Item1 - list.Last().Item1, 2.0) + Math.Pow(list[0].Item2 - list.Last().Item2, 2.0)) <= 1.0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			List<(double, double)> list2 = new List<(double, double)>();
			int count = list.Count;
			for (int j = 0; j < count; j++)
			{
				(double, double) tuple2 = list[(j + count - 1) % count];
				(double, double) item2 = list[j];
				(double, double) tuple3 = list[(j + 1) % count];
				double num = item2.Item1 - tuple2.Item1;
				double num2 = item2.Item2 - tuple2.Item2;
				double num3 = tuple3.Item1 - item2.Item1;
				double num4 = tuple3.Item2 - item2.Item2;
				double num5 = Math.Sqrt(num * num + num2 * num2);
				double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (!(num5 >= 0.1) || !(num6 >= 0.1))
				{
					list2.Add(item2);
				}
				else if (Math.Abs(num * num4 - num2 * num3) / (num5 * num6) > 0.01)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count >= 3)
			{
				return list2;
			}
			return list;
		}
		return list;
	}

	public static List<(double, double)> JpCiNhN6FJq(double double_0, double double_1)
	{
		return new List<(double, double)>
		{
			(0.0, 0.0),
			(double_0, 0.0),
			(double_0, double_1),
			(0.0, double_1)
		};
	}

	private static void iG9iNwMdIg6(GeometryElement geometryElement_0, List<Solid> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						iG9iNwMdIg6(instanceGeometry, list_0);
					}
				}
			}
			else if (solid.Volume > 1E-06 && solid.Faces.Size > 0)
			{
				list_0.Add(solid);
			}
		}
	}

	private static FoundationSolidInfo Xi1iNQfahl9(Document document_0, Solid solid_0, int int_0)
	{
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		foreach (Edge edge in solid_0.Edges)
		{
			foreach (XYZ item in edge.Tessellate())
			{
				if (!(item.X >= num))
				{
					num = item.X;
				}
				if (!(item.Y >= num2))
				{
					num2 = item.Y;
				}
				if (!(item.Z >= num3))
				{
					num3 = item.Z;
				}
				if (!(item.X <= num4))
				{
					num4 = item.X;
				}
				if (!(item.Y <= num5))
				{
					num5 = item.Y;
				}
				if (item.Z > num6)
				{
					num6 = item.Z;
				}
			}
		}
		if (!(num <= num4) || num2 > num5 || !(num3 <= num6))
		{
			return null;
		}
		return new FoundationSolidInfo
		{
			Index = int_0,
			MinX = num,
			MinY = num2,
			MinZ = num3,
			MaxX = num4,
			MaxY = num5,
			MaxZ = num6,
			VolumeFt3 = solid_0.Volume,
			IsCircular = gh4iN6Vuknf(solid_0),
			SubcategoryName = GeyiNrSKYr7(document_0, solid_0),
			MaterialName = nJ7iNX0iCqn(document_0, solid_0),
			Outline = he6iN0QX60F(solid_0, num, num2)
		};
	}

	private static bool gh4iN6Vuknf(Solid solid_0)
	{
		try
		{
			foreach (Face face in solid_0.Faces)
			{
				if (face is CylindricalFace cylindricalFace && !(Math.Abs(cylindricalFace.Axis.Z) <= 0.85))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static string GeyiNrSKYr7(Document document_0, GeometryObject geometryObject_0)
	{
		try
		{
			object obj;
			if (!(geometryObject_0.GraphicsStyleId == ElementId.InvalidElementId))
			{
				GraphicsStyle graphicsStyle = document_0.GetElement(geometryObject_0.GraphicsStyleId) as GraphicsStyle;
				if (graphicsStyle != null)
				{
					Category graphicsStyleCategory = graphicsStyle.GraphicsStyleCategory;
					if (graphicsStyleCategory == null)
					{
						obj = null;
					}
					else
					{
						obj = graphicsStyleCategory.Name;
						if (obj != null)
						{
							goto IL_003e;
						}
					}
				}
				else
				{
					obj = null;
				}
				if (graphicsStyle == null)
				{
					obj = null;
				}
				else
				{
					obj = graphicsStyle.Name;
					if (obj != null)
					{
						goto IL_003e;
					}
				}
				obj = "";
				goto IL_003e;
			}
			return "";
			IL_003e:
			return (string)obj;
		}
		catch
		{
			return "";
		}
	}

	private static string nJ7iNX0iCqn(Document document_0, Solid solid_0)
	{
		try
		{
			foreach (Face face in solid_0.Faces)
			{
				if (face.MaterialElementId != null && face.MaterialElementId != ElementId.InvalidElementId && document_0.GetElement(face.MaterialElementId) is Material { Name: var name })
				{
					return name;
				}
			}
			return "";
		}
		catch
		{
			return "";
		}
	}

	private static List<(double, double)> he6iN0QX60F(Solid solid_0, double double_0, double double_1)
	{
		try
		{
			PlanarFace planarFace = null;
			double num = 0.0;
			foreach (Face face in solid_0.Faces)
			{
				if (face is PlanarFace planarFace2 && !(Math.Abs(planarFace2.FaceNormal.Z - 1.0) > 0.01) && planarFace2.Area > num)
				{
					num = planarFace2.Area;
					planarFace = planarFace2;
				}
			}
			if (!(planarFace == null))
			{
				EdgeArrayArray edgeLoops = planarFace.EdgeLoops;
				if (edgeLoops == null || edgeLoops.Size == 0)
				{
					return new List<(double, double)>();
				}
				List<(double, double)> list = new List<(double, double)>();
				foreach (Edge item in edgeLoops.get_Item(0))
				{
					Curve curve = item.AsCurve();
					if (curve == null)
					{
						continue;
					}
					XYZ endPoint = curve.GetEndPoint(0);
					if (!(curve is Line))
					{
						IList<XYZ> list2 = item.Tessellate();
						if (list2 != null && list2.Count > 1)
						{
							for (int i = 0; i < list2.Count - 1; i++)
							{
								list.Add(((list2[i].X - double_0).swCnd3aqcXu(), (list2[i].Y - double_1).swCnd3aqcXu()));
							}
							continue;
						}
					}
					list.Add(((endPoint.X - double_0).swCnd3aqcXu(), (endPoint.Y - double_1).swCnd3aqcXu()));
				}
				return giKiNGtLMWt(list) ?? new List<(double, double)>();
			}
			return new List<(double, double)>();
		}
		catch
		{
			return new List<(double, double)>();
		}
	}

	private static FoundationSolidRole meXiN2Wj2bc(FoundationSolidInfo foundationSolidInfo_0, out bool bool_0)
	{
		bool_0 = false;
		string text = TCmiNyJpW3d(foundationSolidInfo_0.SubcategoryName);
		if (!string.IsNullOrEmpty(text))
		{
			if (yJAiNIn8EnJ(text, r1xiN8xuy7h))
			{
				bool_0 = true;
				return FoundationSolidRole.LeanConcrete;
			}
			if (yJAiNIn8EnJ(text, a8BiNSAyyfD))
			{
				bool_0 = true;
				return FoundationSolidRole.PileCap;
			}
			if (yJAiNIn8EnJ(text, bQ1iNWYrugH))
			{
				bool_0 = true;
				return FoundationSolidRole.Pile;
			}
			if (yJAiNIn8EnJ(text, SQxiN5m1OYN))
			{
				bool_0 = true;
				return FoundationSolidRole.LeanConcrete;
			}
		}
		string text2 = TCmiNyJpW3d(foundationSolidInfo_0.MaterialName);
		if (!string.IsNullOrEmpty(text2) && yJAiNIn8EnJ(text2, eKdiNub1DRm))
		{
			return FoundationSolidRole.LeanConcrete;
		}
		return FoundationSolidRole.Other;
	}

	private static void miiiNfBcVvY(List<FoundationSolidInfo> list_0, List<FoundationSolidInfo> list_1)
	{
		foreach (FoundationSolidInfo s in list_0)
		{
			double thicknessMm = s.ThicknessMm;
			double num = Math.Max(s.LengthMm, s.WidthMm);
			if (num < 1E-06)
			{
				continue;
			}
			if (thicknessMm <= 1.5 * num)
			{
				if (thicknessMm <= 250.0 && thicknessMm < 0.35 * num && list_1.Any((FoundationSolidInfo o) => o != s && o.MinZ >= s.MaxZ - 25.0 / 762.0))
				{
					s.Role = FoundationSolidRole.LeanConcrete;
				}
			}
			else
			{
				s.Role = FoundationSolidRole.Pile;
			}
		}
	}

	private static bool yJAiNIn8EnJ(string string_5, object object_1)
	{
		return ((IEnumerable<string>)object_1).Any((string k) => string_5.IndexOf(k, StringComparison.Ordinal) >= 0);
	}

	private static string TCmiNyJpW3d(string string_5)
	{
		if (string.IsNullOrWhiteSpace(string_5))
		{
			return "";
		}
		string text = string_5.Replace('Đ', 'D').Replace('đ', 'd').Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && (char.IsLetterOrDigit(c) || c == '.'))
			{
				stringBuilder.Append(char.ToUpperInvariant(c));
			}
		}
		return stringBuilder.ToString();
	}

	static FoundationSolidDetector()
	{
		a8BiNSAyyfD = new string[7] { "DAIMONG", "DAICOC", "PILECAP", "MONGCOC", "MONGDON", "DAI", "CAP" };
		bQ1iNWYrugH = new string[5] { "COC", "PILE", "COT", "COLUMN", "BARRETTE" };
		r1xiN8xuy7h = new string[6] { "BETONGLOT", "BTLOT", "LEAN", "BLINDING", "MUDMAT", "SCREED" };
		SQxiN5m1OYN = new string[1] { "LOT" };
		eKdiNub1DRm = new string[8] { "LOT", "LEAN", "BLINDING", "B7.5", "B75", "M100", "MAC100", "POOR" };
	}

	internal static bool fCsjxGQVNW5asXRoMeG5()
	{
		return n5ivCRQVj3PPyo7cetRg == null;
	}
}
