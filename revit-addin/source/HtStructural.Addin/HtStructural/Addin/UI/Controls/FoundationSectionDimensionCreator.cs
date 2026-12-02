using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

namespace HtStructural.Addin.UI.Controls;

public class FoundationSectionDimensionCreator : IFoundationDimensionCreator
{
	private class tkdMZWRWuYtwID4BCbDt
	{
		public double GCvRW1ywo5P;

		public double GOFRW70HSxh;

		public object qMKRWO17eSj;

		public object tGMRWqPVYrW;

		private static object DY4Cf82R5ufewcDabrtO;

		internal static bool fZL2iI2RuvvZcBI62RSO()
		{
			return DY4Cf82R5ufewcDabrtO == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public double q3URWkJgeOf;

		public double trHRWAZ4rAp;

		public List<(double, double)> z6SRWF3Ptrl;

		public Document L1XRWY7kHV9;

		public Func<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB, bool> SUrRWdTWmCO;

		public Func<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB, bool> ds4RWp1FEAK;

		internal static _003C_003Ec__DisplayClass5_0 XfDhwa2RE7kyqaKJ7Zro;

		internal bool bfPRWK8BDO7(double u)
		{
			if (!(u >= q3URWkJgeOf - 0.01) || u > trHRWAZ4rAp + 0.01)
			{
				return false;
			}
			if (z6SRWF3Ptrl.Any(((double Start, double End) z) => !(u < z.Start - 0.01) && u <= z.End + 0.01))
			{
				return false;
			}
			return true;
		}

		internal bool gpbRWE8Urtw(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (r.F7oRStVDKJN?.ElementId != null)
			{
				return L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid;
			}
			return false;
		}

		internal bool KC1RW4igDLt(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (!(r.F7oRStVDKJN?.ElementId != null))
			{
				return false;
			}
			return L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid;
		}

		internal bool u1lRWolkDpb(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (!(r.F7oRStVDKJN?.ElementId != null))
			{
				return false;
			}
			return !(L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid);
		}

		internal static bool MT4LwL2R4kveEucgpjmI()
		{
			return XfDhwa2RE7kyqaKJ7Zro == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public double opOR8CdFF4i;

		public double upgR8iDQ2ZI;

		public List<(double, double)> idqR8eQsFWu;

		public Document DZqR8lp9ckY;

		public Func<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB, bool> icOR8Mgi5X5;

		public Func<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB, bool> M4oR89ZAbx2;

		internal static _003C_003Ec__DisplayClass6_0 oRTtB92RtxSUj4QmnD6l;

		internal bool DSJR8sP4m9Q(double u)
		{
			if (!(u >= opOR8CdFF4i - 0.01) || u > upgR8iDQ2ZI + 0.01)
			{
				return false;
			}
			if (idqR8eQsFWu.Any(((double Start, double End) z) => !(u < z.Start - 0.01) && u <= z.End + 0.01))
			{
				return false;
			}
			return true;
		}

		internal bool u6FR8Hfs2LZ(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (r.F7oRStVDKJN?.ElementId != null)
			{
				return DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid;
			}
			return false;
		}

		internal bool P37R8UBesHB(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (r.F7oRStVDKJN?.ElementId != null)
			{
				return DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid;
			}
			return false;
		}

		internal bool KO7R8LvMMex(McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r)
		{
			if (!(r.F7oRStVDKJN?.ElementId != null))
			{
				return false;
			}
			return !(DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid);
		}

		internal static bool rwoEtE2RzsCC6Bp0Nxf5()
		{
			return oRTtB92RtxSUj4QmnD6l == null;
		}
	}

	private static object VMBJHYQHPQMU0Nd2sOaF;

	public void RhThBFILoGD(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, IFoundationRebarClassifier iFoundationRebarClassifier_0, FoundationDimensionSettings foundationDimensionSettings_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		Log($"--- CreateDimensions Started for {list_0.Count} Foundations ---");
		if (foundationDimensionSettings_0.DimensionType != null)
		{
			if (list_1 == null || !list_1.Any())
			{
				return;
			}
			Log($"Using {list_1.Count} Passed Anchor Points.");
			RZuiWelCD9I(document_0, view_0, list_0, out var double_, out var double_2);
			Log($"Chain Extents V: Top={double_:F2}, Bottom={double_2:F2}");
			double num = 0.0;
			if (foundationDimensionSettings_0.DimensionType != null)
			{
				Parameter parameter = foundationDimensionSettings_0.DimensionType.LookupParameter("Dimension Line Snap Distance");
				if (parameter != null && parameter.HasValue)
				{
					num = parameter.AsDouble();
				}
				if (num < 1E-05)
				{
					parameter = foundationDimensionSettings_0.DimensionType.get_Parameter(BuiltInParameter.VIEWPORT_ATTR_LABEL_TAG);
					if (parameter != null && parameter.HasValue)
					{
						num = parameter.AsDouble();
					}
				}
			}
			if (!(num >= 1E-05))
			{
				num = 25.0 / 762.0;
			}
			double num2 = num * (double)view_0.Scale;
			double num3 = double_2 - Math.Abs(foundationDimensionSettings_0.DimLevel2Offset);
			try
			{
				List<Rebar> list = iFoundationRebarClassifier_0.uQahBzFSEPR();
				List<Rebar> list2 = iFoundationRebarClassifier_0.YB8hGnRZGGE().Where((Rebar st) =>
				{
					Parameter parameter2 = st.LookupParameter("@HT_RebarTag");
					if (parameter2 == null || !parameter2.HasValue)
					{
						return false;
					}
					string text = parameter2.AsString() ?? "";
					string text2 = text.ToLower().Replace("đ", "d").Replace("á", "a")
						.Replace("à", "a")
						.Replace("ả", "a")
						.Replace("ã", "a")
						.Replace("ạ", "a")
						.Replace("í", "i")
						.Replace("ì", "i")
						.Replace("ỉ", "i")
						.Replace("ĩ", "i")
						.Replace("ị", "i")
						.Replace("ó", "o")
						.Replace("ò", "o")
						.Replace("ỏ", "o")
						.Replace("õ", "o")
						.Replace("ọ", "o")
						.Replace("ố", "o")
						.Replace("ồ", "o")
						.Replace("ổ", "o")
						.Replace("ỗ", "o")
						.Replace("ộ", "o")
						.Replace("ô", "o")
						.Replace("ơ", "o")
						.Replace("ờ", "o")
						.Replace("ớ", "o")
						.Replace("ở", "o")
						.Replace("ợ", "o")
						.Replace("é", "e")
						.Replace("è", "e")
						.Replace("ẻ", "e")
						.Replace("ẽ", "e")
						.Replace("ẹ", "e")
						.Replace("ế", "e")
						.Replace("ề", "e")
						.Replace("ể", "e")
						.Replace("ễ", "e")
						.Replace("ệ", "e")
						.Replace("ê", "e");
					return text.IndexOf("Đai chính", StringComparison.OrdinalIgnoreCase) >= 0 || text2.Contains("dai chinh") || text2.Contains("daichinh");
				}).ToList();
				Log($"Found {list.Count} Extra Bottom Bars, {list2.Count} Stirrups (filtered).");
				num3 = double_2 - Math.Abs(foundationDimensionSettings_0.DimLevel2Offset);
				if (!foundationDimensionSettings_0.IsAutoStacking)
				{
					if (foundationDimensionSettings_0.MaxBotLayers > 1)
					{
						num3 -= (double)(foundationDimensionSettings_0.MaxBotLayers - 1) * (100.0 / 381.0);
					}
				}
				else
				{
					double num4 = foundationDimensionSettings_0.ModelGapPaper * (double)view_0.Scale / 304.8;
					double num5 = foundationDimensionSettings_0.ModelTextHeightPaper * (double)view_0.Scale / 304.8;
					double num6 = foundationDimensionSettings_0.ModelDimOffsetPaper * (double)view_0.Scale / 304.8;
					num3 = double_2 - num4 - (double)foundationDimensionSettings_0.MaxBotLayers * num5 - num6;
				}
				List<DimensionAnchorPoint> list3 = ((foundationDimensionSettings_0.FoundationAnchors != null && foundationDimensionSettings_0.FoundationAnchors.Any()) ? foundationDimensionSettings_0.FoundationAnchors : list_1);
				Log($"Using {((list3 != foundationDimensionSettings_0.FoundationAnchors) ? "COLUMN" : "FOUNDATION")} anchors for bottom dim ({list3.Count} points).");
				IrNiWMndW94(document_0, view_0, list3, list_0, list2, foundationDimensionSettings_0.DimensionType, num3, double_, double_2);
				Log("Returned from CreateBottomChainDimensions.");
			}
			catch (Exception ex)
			{
				Log("Error in CreateBottomChainDimensions/Total: " + ex.Message);
			}
			try
			{
				List<Rebar> list4 = iFoundationRebarClassifier_0.lwqhBtGZ8W5();
				Log($"Found {list4.Count} Extra Top Bars for Top Chain Dim.");
				double num7 = double_ + Math.Abs(foundationDimensionSettings_0.DimLevel1Offset);
				double placeV = num7 + num2;
				if (!foundationDimensionSettings_0.IsAutoStacking)
				{
					if (foundationDimensionSettings_0.MaxTopLayers > 1)
					{
						double num8 = (double)(foundationDimensionSettings_0.MaxTopLayers - 1) * (100.0 / 381.0);
						num7 += num8;
						placeV = num7 + num2;
					}
				}
				else
				{
					double num9 = foundationDimensionSettings_0.ModelGapPaper * (double)view_0.Scale / 304.8;
					double num10 = foundationDimensionSettings_0.ModelTextHeightPaper * (double)view_0.Scale / 304.8;
					double num11 = foundationDimensionSettings_0.ModelDimGapPaper * (double)view_0.Scale / 304.8;
					double num12 = foundationDimensionSettings_0.ModelDimOffsetPaper * (double)view_0.Scale / 304.8;
					num7 = double_ + num9 + (double)foundationDimensionSettings_0.MaxTopLayers * num10 + num12;
					placeV = num7 + num11;
				}
				WSeiW9DUYPu(document_0, view_0, list_1, list_0, list4, foundationDimensionSettings_0.DimensionType, num7, double_, double_2);
				Log("Returned from CreateTopChainDimensions.");
				try
				{
					List<DimensionAnchorPoint> anchors = ((foundationDimensionSettings_0.FoundationAnchors != null && foundationDimensionSettings_0.FoundationAnchors.Any()) ? foundationDimensionSettings_0.FoundationAnchors : list_1);
					CreateTotalDimension(document_0, view_0, anchors, foundationDimensionSettings_0.DimensionType, placeV);
					Log("Returned from CreateTotalDimension.");
				}
				catch (Exception ex2)
				{
					Log("Error in CreateTotalDimension: " + ex2.Message);
				}
			}
			catch (Exception ex3)
			{
				Log("Error in CreateTopChainDimensions: " + ex3.Message);
			}
			try
			{
				double double_3 = foundationDimensionSettings_0.FoundationHeightDimOffset;
				if (foundationDimensionSettings_0.IsAutoStacking)
				{
					double_3 = 3.0 * (double)view_0.Scale / 304.8;
				}
				AoKiWiiD76I(document_0, view_0, list_0, foundationDimensionSettings_0.DimensionType as DimensionType, double_3);
				Log("Created Foundation Height Dimension.");
				return;
			}
			catch (Exception ex4)
			{
				Log("Error in CreateFoundationHeightDimension: " + ex4.Message);
				return;
			}
		}
		Log("DimensionType is NULL. Aborting.");
	}

	private void AoKiWiiD76I(Document document_0, View view_0, List<FamilyInstance> list_0, DimensionType dimensionType_0, double double_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		FamilyInstance familyInstance = list_0.OrderBy((FamilyInstance b) => ((Element)b).get_BoundingBox(view_0)?.Min.X ?? double.MaxValue).FirstOrDefault();
		if (familyInstance == null)
		{
			return;
		}
		Reference reference = null;
		Reference reference2 = null;
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)familyInstance).get_Geometry(options);
		if (!(geometryElement == null))
		{
			List<PlanarFace> list = new List<PlanarFace>();
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) > 0.5)
					{
						list.Add(planarFace);
					}
				}
			}
			if (list.Any())
			{
				List<PlanarFace> list2 = list.OrderBy((PlanarFace f) => f.Origin.Z).ToList();
				if (list2.Count >= 2)
				{
					reference2 = list2.First().Reference;
					reference = list2.Last().Reference;
					Log($"Found Top/Bot faces by Z-Sorting. MinZ={list2.First().Origin.Z:F2}, MaxZ={list2.Last().Origin.Z:F2}");
				}
			}
			if (reference != null && reference2 != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = McdMongBangSupportDetector.QBWiSPhMCTt(list_0, view_0);
				double num = boundingBoxXYZ?.Min.X ?? ((Element)familyInstance).get_BoundingBox(view_0).Min.X;
				double y = boundingBoxXYZ?.Max.Y ?? 10.0;
				double y2 = boundingBoxXYZ?.Min.Y ?? 0.0;
				double num2 = num - double_0;
				Log($"FoundationHeightDim: ChainMinU={num:F2}, Offset={double_0:F2}, DimX={num2:F2}");
				XYZ endpoint = McdMongBangSupportDetector.s8oiSr3VmJG(view_0, new XYZ(num2, y2, 0.0));
				XYZ endpoint2 = McdMongBangSupportDetector.s8oiSr3VmJG(view_0, new XYZ(num2, y, 0.0));
				Line line = Line.CreateBound(endpoint, endpoint2);
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(reference);
				referenceArray.Append(reference2);
				try
				{
					object obj;
					if (dimensionType_0 != null)
					{
						obj = dimensionType_0.Name;
						if (obj != null)
						{
							goto IL_0397;
						}
					}
					else
					{
						obj = null;
					}
					obj = "NULL";
					goto IL_0397;
					IL_0462:
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					object obj2;
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj2);
					Log(defaultInterpolatedStringHandler.ToStringAndClear());
					return;
					IL_0397:
					Log("CreateFoundationHeightDimension: dimType=" + (string?)obj);
					Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
					if (dimension != null && dimensionType_0 != null)
					{
						dimension.DimensionType = dimensionType_0;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler.AppendLiteral("CreateFoundationHeightDimension: Success. Created DimId=");
					defaultInterpolatedStringHandler.AppendFormatted(dimension?.Id?.Value);
					defaultInterpolatedStringHandler.AppendLiteral(", FinalType=");
					if (dimension != null)
					{
						DimensionType dimensionType = dimension.DimensionType;
						if (dimensionType != null)
						{
							obj2 = dimensionType.Name;
							if (obj2 != null)
							{
								goto IL_0462;
							}
						}
						else
						{
							obj2 = null;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "NULL";
					goto IL_0462;
				}
				catch (Exception ex)
				{
					Log("CreateFoundationHeightDimension Error: " + ex.Message);
					return;
				}
			}
			Log($"CreateFoundationHeightDimension: Could not find Top/Bottom faces. TopFound={reference != null}, BotFound={reference2 != null}");
		}
		else
		{
			Log("CreateFoundationHeightDimension: Geometry is null.");
		}
	}

	private void RZuiWelCD9I(Document document_0, View view_0, List<FamilyInstance> list_0, out double double_0, out double double_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = McdMongBangSupportDetector.QBWiSPhMCTt(list_0, view_0);
		if (boundingBoxXYZ == null)
		{
			double_1 = -1.0;
			double_0 = 1.0;
		}
		else
		{
			double_1 = boundingBoxXYZ.Min.Y;
			double_0 = boundingBoxXYZ.Max.Y;
		}
	}

	private void rrviWlwcCrZ(Document document_0, View view_0, List<DimensionAnchorPoint> list_0, IFoundationRebarClassifier iFoundationRebarClassifier_0, Element element_0, double double_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		int value = Enumerable.Count(list_0, (DimensionAnchorPoint a) => a.Reference != null);
		int value2 = Enumerable.Count(list_0, (DimensionAnchorPoint a) => a.Reference == null);
		Log($"CreateGridDimensions: Anchors Total={list_0.Count}, WithRef={value}, WithoutRef={value2}");
		foreach (DimensionAnchorPoint item in list_0)
		{
			if (item.Reference == null)
			{
				Log($"  Skipped Anchor at U={item.U:F2} - No Reference");
			}
			else
			{
				list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = item.Reference,
					U = item.U
				});
				Log($"  Added Anchor Reference at U={item.U:F2}");
			}
		}
		double double_1 = list_0.Min((DimensionAnchorPoint a) => a.U);
		double double_2 = list_0.Max((DimensionAnchorPoint a) => a.U);
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list2 = McdMongBangSupportDetector.zJPiSXSjq0R(document_0, view_0, double_1, double_2);
		Log($"CreateGridDimensions: Found {list2.Count} Grid References");
		foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item2 in list2)
		{
			list.Add(item2);
			Log($"  Added Grid Reference at U={item2.U:F2}");
		}
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list3 = (from r in list
			group r by Math.Round(r.U, 2) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		Log($"CreateGridDimensions: Unique References Count={list3.Count}");
		if (list3.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item3 in list3)
			{
				referenceArray.Append(item3.F7oRStVDKJN);
			}
			XYZ xYZ = bqOiWTjt9CV(view_0, new XYZ(list3.First().U, double_0, 0.0));
			XYZ xYZ2 = bqOiWTjt9CV(view_0, new XYZ(list3.Last().U, double_0, 0.0));
			Log($"CreateGridDimensions: offsetV={double_0:F2}ft, U1={list3.First().U:F2}, U2={list3.Last().U:F2}");
			Log($"CreateGridDimensions: LinePt1=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2}), LinePt2=({xYZ2.X:F2},{xYZ2.Y:F2},{xYZ2.Z:F2})");
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				Line line = Line.CreateBound(xYZ, xYZ2);
				try
				{
					Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray);
					dimension.DimensionType = element_0 as DimensionType;
					Log($"SUCCESS: Created Grid Dimension with {referenceArray.Size} references, DimId={dimension.Id.Value}");
					return;
				}
				catch (Exception ex)
				{
					Log("Error creating Grid Dim: " + ex.Message);
					return;
				}
			}
			Log($"CreateGridDimensions Aborted: Distance too small ({xYZ.DistanceTo(xYZ2)})");
		}
		else
		{
			Log($"CreateGridDimensions Aborted: uniqueRefs.Count={list3.Count}");
		}
	}

	private void IrNiWMndW94(Document document_0, View view_0, List<DimensionAnchorPoint> list_0, List<FamilyInstance> list_1, List<Rebar> list_2, Element element_0, double double_0, double double_1, double double_2)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals19.L1XRWY7kHV9 = document_0;
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		foreach (DimensionAnchorPoint item in list_0)
		{
			if (item.Reference != null)
			{
				list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = item.Reference,
					U = item.U
				});
			}
		}
		if (list_0.Any())
		{
			double num = list_0.Min((DimensionAnchorPoint a) => a.U);
			double num2 = list_0.Max((DimensionAnchorPoint a) => a.U);
			Log($"[DEBUG] GetGridRefs: uMin={num:F2}, uMax={num2:F2} (anchors count={list_0.Count})");
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list2 = McdMongBangSupportDetector.zJPiSXSjq0R(CS_0024_003C_003E8__locals19.L1XRWY7kHV9, view_0, num, num2);
			Log($"[DEBUG] Got {list2?.Count ?? 0} grid refs");
			if (list2 != null && list2.Any())
			{
				using List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>.Enumerator enumerator2 = list2.GetEnumerator();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				object obj;
				for (; enumerator2.MoveNext(); defaultInterpolatedStringHandler.AppendFormatted((string?)obj), Log(defaultInterpolatedStringHandler.ToStringAndClear()))
				{
					McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB current2 = enumerator2.Current;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
					defaultInterpolatedStringHandler.AppendLiteral("  Grid: U=");
					defaultInterpolatedStringHandler.AppendFormatted(current2.U, "F2");
					defaultInterpolatedStringHandler.AppendLiteral(", Ref=");
					Reference f7oRStVDKJN = current2.F7oRStVDKJN;
					if (f7oRStVDKJN != null)
					{
						ElementId elementId = f7oRStVDKJN.ElementId;
						if ((object)elementId != null)
						{
							obj = elementId.Value.ToString();
							if (obj != null)
							{
								continue;
							}
						}
						else
						{
							obj = null;
						}
					}
					else
					{
						obj = null;
					}
					obj = "NULL";
				}
			}
			list.AddRange(list2);
		}
		CS_0024_003C_003E8__locals19.q3URWkJgeOf = ((!list_0.Any()) ? double.MinValue : list_0.Min((DimensionAnchorPoint a) => a.U));
		CS_0024_003C_003E8__locals19.trHRWAZ4rAp = ((!list_0.Any()) ? double.MaxValue : list_0.Max((DimensionAnchorPoint a) => a.U));
		List<DimensionAnchorPoint> list3 = (from a in list_0
			where a.IsSupport
			orderby a.U
			select a).ToList();
		CS_0024_003C_003E8__locals19.z6SRWF3Ptrl = new List<(double, double)>();
		for (int num3 = 0; num3 < list3.Count - 1; num3++)
		{
			if (!(list3[num3 + 1].U - list3[num3].U >= 2.0))
			{
				CS_0024_003C_003E8__locals19.z6SRWF3Ptrl.Add((list3[num3].U, list3[num3 + 1].U));
			}
		}
		Log("[BarClip] Support zones: " + string.Join(", ", CS_0024_003C_003E8__locals19.z6SRWF3Ptrl.Select(((double Start, double End) z) => $"[{z.Start:F2},{z.End:F2}]")));
		foreach (Rebar item2 in list_2)
		{
			if (item2 == null)
			{
				continue;
			}
			try
			{
				List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list4 = McdMongBangSupportDetector.JOEiSh85StZ(view_0, item2);
				if (list4 != null && list4.Any())
				{
					List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source = list4.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.U).ToList();
					McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB lqhMYQRSpPGCk2uqa7kB = source.First();
					McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB lqhMYQRSpPGCk2uqa7kB2 = source.Last();
					if (!CS_0024_003C_003E8__locals19.bfPRWK8BDO7(lqhMYQRSpPGCk2uqa7kB.U))
					{
						Log($"  [BarClip] Excluded stirrup Start bounds at U={lqhMYQRSpPGCk2uqa7kB.U:F2}");
					}
					else
					{
						list.Add(lqhMYQRSpPGCk2uqa7kB);
					}
					if (!CS_0024_003C_003E8__locals19.bfPRWK8BDO7(lqhMYQRSpPGCk2uqa7kB2.U))
					{
						Log($"  [BarClip] Excluded stirrup End bounds at U={lqhMYQRSpPGCk2uqa7kB2.U:F2}");
					}
					else
					{
						list.Add(lqhMYQRSpPGCk2uqa7kB2);
					}
				}
			}
			catch (Exception ex)
			{
				Log("  [BarClip] Error processing Stirrup References: " + ex.Message);
			}
		}
		Log($"[DEDUP] Before dedup: {list.Count} refs");
		using (IEnumerator<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> enumerator4 = list.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB x) => x.U).GetEnumerator())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
			object obj2;
			for (; enumerator4.MoveNext(); defaultInterpolatedStringHandler2.AppendFormatted((string?)obj2), Log(defaultInterpolatedStringHandler2.ToStringAndClear()))
			{
				McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB current4 = enumerator4.Current;
				bool value = current4.F7oRStVDKJN?.ElementId != null && CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(current4.F7oRStVDKJN.ElementId) is Grid;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(21, 3);
				defaultInterpolatedStringHandler2.AppendLiteral("  U=");
				defaultInterpolatedStringHandler2.AppendFormatted(current4.U, "F3");
				defaultInterpolatedStringHandler2.AppendLiteral(", IsGrid=");
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(", RefId=");
				Reference f7oRStVDKJN2 = current4.F7oRStVDKJN;
				if (f7oRStVDKJN2 != null)
				{
					ElementId elementId2 = f7oRStVDKJN2.ElementId;
					if ((object)elementId2 != null)
					{
						obj2 = elementId2.Value.ToString();
						if (obj2 != null)
						{
							continue;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "NULL";
			}
		}
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list5 = list.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid).ToList();
		Log($"[DEDUP] Total Grid refs: {list5.Count}");
		List<IGrouping<double, McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>> list6 = (from r in list
			group r by Math.Round(r.U, 2)).ToList();
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list7 = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		foreach (IGrouping<double, McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> item3 in list6)
		{
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source2 = item3.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid).ToList();
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source3 = item3.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && !(CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(r.F7oRStVDKJN.ElementId) is Grid)).ToList();
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source4 = item3.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN == null).ToList();
			if (source2.Any())
			{
				list7.Add(source2.First());
				Log($"  [DEDUP] Kept GRID at U={source2.First().U:F3}");
			}
			if (source3.Any())
			{
				McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB KLjR8nFdMU7 = source3.FirstOrDefault((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN != null) ?? source3.First();
				bool flag = list5.Any((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB gr) => Math.Abs(gr.U - KLjR8nFdMU7.U) < 1.0);
				bool flag2 = false;
				if (KLjR8nFdMU7.F7oRStVDKJN != null)
				{
					Element element = CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(KLjR8nFdMU7.F7oRStVDKJN.ElementId);
					if (element is FamilyInstance || element is DetailCurve || element is ModelCurve)
					{
						flag2 = true;
					}
				}
				if (!(!flag | flag2))
				{
					Log($"  [DEDUP] Skipped ANCHOR at U={KLjR8nFdMU7.U:F3} (too close to a Grid)");
				}
				else
				{
					list7.Add(KLjR8nFdMU7);
					Log($"  [DEDUP] Kept ANCHOR at U={KLjR8nFdMU7.U:F3} (exempt={flag2})");
				}
			}
			if (!source2.Any() && !source3.Any() && source4.Any())
			{
				list7.Add(source4.First());
			}
		}
		list7 = list7.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.U).ToList();
		Log($"[DEDUP] After dedup: {list7.Count} refs");
		if (list7.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			int num4 = 0;
			_ = view_0.ViewDirection;
			_ = view_0.UpDirection;
			_ = view_0.RightDirection;
			foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item4 in list7)
			{
				if (item4.F7oRStVDKJN == null)
				{
					try
					{
						double num5 = 0.02;
						double num6 = (double_1 + double_2) / 2.0;
						double num7 = ((!(Math.Abs(item4.V) <= 0.0001) && item4.V >= double_2 && !(item4.V > double_1)) ? item4.V : num6);
						XYZ endpoint = bqOiWTjt9CV(view_0, new XYZ(item4.U, num7 - num5, 0.0));
						XYZ endpoint2 = bqOiWTjt9CV(view_0, new XYZ(item4.U, num7 + num5, 0.0));
						Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
						DetailCurve detailCurve = CS_0024_003C_003E8__locals19.L1XRWY7kHV9.Create.NewDetailCurve(view_0, geometryCurve);
						GraphicsStyle graphicsStyle = new FilteredElementCollector(CS_0024_003C_003E8__locals19.L1XRWY7kHV9).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
						if (graphicsStyle != null)
						{
							detailCurve.LineStyle = graphicsStyle;
						}
						referenceArray.Append(detailCurve.GeometryCurve.Reference);
						num4++;
						Log($"  -> Created Invisible DetailLine at U={item4.U:F2}");
					}
					catch (Exception ex2)
					{
						Log($"  -> Error creating DetailLine at U={item4.U:F2}: {ex2.Message}");
					}
					continue;
				}
				Element element2 = CS_0024_003C_003E8__locals19.L1XRWY7kHV9.GetElement(item4.F7oRStVDKJN.ElementId);
				bool value2 = element2 is Grid;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(38, 4);
				defaultInterpolatedStringHandler3.AppendLiteral("  [ADDREF] U=");
				defaultInterpolatedStringHandler3.AppendFormatted(item4.U, "F3");
				defaultInterpolatedStringHandler3.AppendLiteral(", Type=");
				object obj3;
				if (element2 != null)
				{
					obj3 = element2.GetType().Name;
					if (obj3 != null)
					{
						goto IL_0d2c;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "NULL";
				goto IL_0d2c;
				IL_0d60:
				object obj4;
				defaultInterpolatedStringHandler3.AppendFormatted((string?)obj4);
				defaultInterpolatedStringHandler3.AppendLiteral(", IsGrid=");
				defaultInterpolatedStringHandler3.AppendFormatted(value2);
				Log(defaultInterpolatedStringHandler3.ToStringAndClear());
				referenceArray.Append(item4.F7oRStVDKJN);
				num4++;
				continue;
				IL_0d2c:
				defaultInterpolatedStringHandler3.AppendFormatted((string?)obj3);
				defaultInterpolatedStringHandler3.AppendLiteral(", ElemId=");
				ElementId elementId3 = item4.F7oRStVDKJN.ElementId;
				if ((object)elementId3 != null)
				{
					obj4 = elementId3.Value.ToString();
					if (obj4 != null)
					{
						goto IL_0d60;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "NULL";
				goto IL_0d60;
			}
			Log($"CreateBottomChainDimensions: uniqueRefs={list7.Count}, validRefs={num4}");
			CS_0024_003C_003E8__locals19.L1XRWY7kHV9.Regenerate();
			XYZ xYZ = bqOiWTjt9CV(view_0, new XYZ(list7.First().U, double_0, 0.0));
			XYZ xYZ2 = bqOiWTjt9CV(view_0, new XYZ(list7.Last().U, double_0, 0.0));
			Log($"CreateBottomChainDimensions: Refs={list7.Count}, PlaceV={double_0:F2}, Pt1=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2})");
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				try
				{
					Line line = Line.CreateBound(xYZ, xYZ2);
					Dimension dimension = CS_0024_003C_003E8__locals19.L1XRWY7kHV9.Create.NewDimension(view_0, line, referenceArray);
					dimension.DimensionType = element_0 as DimensionType;
					Log($"SUCCESS: Bottom Chain Dim Created. ID={dimension.Id.Value}");
				}
				catch (Exception ex3)
				{
					Log("Error creating Bottom Chain Dim: " + ex3.Message);
				}
			}
		}
		else
		{
			Log($"CreateBottomChainDimensions Skipped: Not enough references ({list7.Count})");
		}
	}

	private void WSeiW9DUYPu(Document document_0, View view_0, List<DimensionAnchorPoint> list_0, List<FamilyInstance> list_1, List<Rebar> list_2, Element element_0, double double_0, double double_1, double double_2)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals19.DZqR8lp9ckY = document_0;
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		foreach (DimensionAnchorPoint item in list_0)
		{
			if (item.Reference != null)
			{
				Element element = CS_0024_003C_003E8__locals19.DZqR8lp9ckY.GetElement(item.Reference.ElementId);
				if (element is DetailCurve || element is ModelCurve)
				{
					Log($"  Skipped Anchor at U={item.U:F2} (Is DetailLine/Invisible - Top Dim Excluded)");
				}
				else
				{
					list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
					{
						F7oRStVDKJN = item.Reference,
						U = item.U
					});
				}
			}
		}
		if (list_0.Any())
		{
			double double_3 = list_0.Min((DimensionAnchorPoint a) => a.U);
			double double_4 = list_0.Max((DimensionAnchorPoint a) => a.U);
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> collection = McdMongBangSupportDetector.zJPiSXSjq0R(CS_0024_003C_003E8__locals19.DZqR8lp9ckY, view_0, double_3, double_4);
			list.AddRange(collection);
		}
		CS_0024_003C_003E8__locals19.opOR8CdFF4i = ((!list_0.Any()) ? double.MinValue : list_0.Min((DimensionAnchorPoint a) => a.U));
		CS_0024_003C_003E8__locals19.upgR8iDQ2ZI = ((!list_0.Any()) ? double.MaxValue : list_0.Max((DimensionAnchorPoint a) => a.U));
		List<DimensionAnchorPoint> list2 = (from a in list_0
			where a.IsSupport
			orderby a.U
			select a).ToList();
		CS_0024_003C_003E8__locals19.idqR8eQsFWu = new List<(double, double)>();
		for (int num = 0; num < list2.Count - 1; num++)
		{
			if (!(list2[num + 1].U - list2[num].U >= 2.0))
			{
				CS_0024_003C_003E8__locals19.idqR8eQsFWu.Add((list2[num].U, list2[num + 1].U));
			}
		}
		Log("[TopDim BarClip] Support zones: " + string.Join(", ", CS_0024_003C_003E8__locals19.idqR8eQsFWu.Select(((double Start, double End) z) => $"[{z.Start:F2},{z.End:F2}]")));
		Log($"[TopDim] ExtraTopBars count = {list_2.Count}");
		GraphicsStyle graphicsStyle = null;
		try
		{
			graphicsStyle = new FilteredElementCollector(CS_0024_003C_003E8__locals19.DZqR8lp9ckY).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
		}
		catch
		{
		}
		foreach (Rebar item2 in list_2)
		{
			if (item2 == null)
			{
				continue;
			}
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list3 = McdMongBangSupportDetector.Y1YiSJbffK3(view_0, item2);
			Log($"  [TopDim] Bar {item2.Id}: GetBarEndRefs returned {list3?.Count ?? 0} refs");
			if (list3 == null || !list3.Any())
			{
				continue;
			}
			foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item3 in list3)
			{
				if (CS_0024_003C_003E8__locals19.DSJR8sP4m9Q(item3.U))
				{
					try
					{
						double num2 = 0.02;
						double num3 = (double_1 + double_2) / 2.0;
						double num4 = ((!(Math.Abs(item3.V) <= 0.0001) && item3.V >= double_2 && !(item3.V > double_1)) ? item3.V : num3);
						XYZ endpoint = bqOiWTjt9CV(view_0, new XYZ(item3.U, num4 - num2, 0.0));
						XYZ endpoint2 = bqOiWTjt9CV(view_0, new XYZ(item3.U, num4 + num2, 0.0));
						DetailCurve detailCurve = CS_0024_003C_003E8__locals19.DZqR8lp9ckY.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint, endpoint2));
						if (graphicsStyle != null)
						{
							detailCurve.LineStyle = graphicsStyle;
						}
						list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
						{
							F7oRStVDKJN = detailCurve.GeometryCurve.Reference,
							U = item3.U
						});
						Log($"    Created 2D line at U={item3.U:F2} (from bar {item2.Id})");
					}
					catch (Exception ex)
					{
						Log($"    Error creating 2D at U={item3.U:F2}: {ex.Message}");
					}
				}
				else
				{
					Log($"    Excluded U={item3.U:F2} (support zone or out of chain)");
				}
			}
		}
		Log($"[TopDim DEDUP] Before dedup: {list.Count} refs");
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source = list.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && CS_0024_003C_003E8__locals19.DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid).ToList();
		List<IGrouping<double, McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>> list4 = (from r in list
			group r by Math.Round(r.U, 2)).ToList();
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list5 = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		foreach (IGrouping<double, McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> item4 in list4)
		{
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source2 = item4.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && CS_0024_003C_003E8__locals19.DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid).ToList();
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source3 = item4.Where((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN?.ElementId != null && !(CS_0024_003C_003E8__locals19.DZqR8lp9ckY.GetElement(r.F7oRStVDKJN.ElementId) is Grid)).ToList();
			if (source2.Any())
			{
				list5.Add(source2.First());
			}
			if (!source3.Any())
			{
				continue;
			}
			McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB d3tR8NHxDHX = source3.FirstOrDefault((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.F7oRStVDKJN != null) ?? source3.First();
			bool flag = source.Any((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB gr) => Math.Abs(gr.U - d3tR8NHxDHX.U) < 1.0);
			bool flag2 = false;
			if (d3tR8NHxDHX.F7oRStVDKJN != null)
			{
				Element element2 = CS_0024_003C_003E8__locals19.DZqR8lp9ckY.GetElement(d3tR8NHxDHX.F7oRStVDKJN.ElementId);
				if (element2 is FamilyInstance || element2 is DetailCurve || element2 is ModelCurve)
				{
					flag2 = true;
				}
			}
			if (!(!flag | flag2))
			{
				Log($"  [TopDim DEDUP] Skipped ANCHOR at U={d3tR8NHxDHX.U:F3} (too close to Grid)");
			}
			else
			{
				list5.Add(d3tR8NHxDHX);
			}
		}
		list5 = list5.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.U).ToList();
		Log($"[TopDim DEDUP] After dedup: {list5.Count} refs");
		if (list5.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			_ = view_0.ViewDirection;
			_ = view_0.UpDirection;
			_ = view_0.RightDirection;
			foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item5 in list5)
			{
				if (item5.F7oRStVDKJN == null)
				{
					try
					{
						double num5 = 0.02;
						double num6 = ((Math.Abs(item5.V) <= 0.0001) ? double_0 : item5.V);
						XYZ endpoint3 = bqOiWTjt9CV(view_0, new XYZ(item5.U, num6 - num5, 0.0));
						XYZ endpoint4 = bqOiWTjt9CV(view_0, new XYZ(item5.U, num6 + num5, 0.0));
						Line geometryCurve = Line.CreateBound(endpoint3, endpoint4);
						DetailCurve detailCurve2 = CS_0024_003C_003E8__locals19.DZqR8lp9ckY.Create.NewDetailCurve(view_0, geometryCurve);
						GraphicsStyle graphicsStyle2 = new FilteredElementCollector(CS_0024_003C_003E8__locals19.DZqR8lp9ckY).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
						if (graphicsStyle2 != null)
						{
							detailCurve2.LineStyle = graphicsStyle2;
						}
						referenceArray.Append(detailCurve2.GeometryCurve.Reference);
						Log($"  -> Created Invisible DetailLine at U={item5.U:F2} for Top Dim");
					}
					catch (Exception ex2)
					{
						Log($"  -> Error creating DetailLine at U={item5.U:F2}: {ex2.Message}");
					}
				}
				else
				{
					referenceArray.Append(item5.F7oRStVDKJN);
				}
			}
			CS_0024_003C_003E8__locals19.DZqR8lp9ckY.Regenerate();
			XYZ xYZ = bqOiWTjt9CV(view_0, new XYZ(list5.First().U, double_0, 0.0));
			XYZ xYZ2 = bqOiWTjt9CV(view_0, new XYZ(list5.Last().U, double_0, 0.0));
			Log($"CreateTopChainDimensions: Refs={list5.Count}, PlaceV={double_0:F2}, Pt1=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2})");
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				try
				{
					Line line = Line.CreateBound(xYZ, xYZ2);
					Dimension dimension = CS_0024_003C_003E8__locals19.DZqR8lp9ckY.Create.NewDimension(view_0, line, referenceArray);
					dimension.DimensionType = element_0 as DimensionType;
					Log($"SUCCESS: Top Chain Dim Created. ID={dimension.Id.Value}");
				}
				catch (Exception ex3)
				{
					Log("Error creating Top Chain Dim: " + ex3.Message);
				}
			}
		}
		else
		{
			Log($"CreateTopChainDimensions Skipped: Not enough references ({list5.Count})");
		}
	}

	private void gb3iWxVQThq(Document document_0, View view_0, Reference reference_0, Reference reference_1, double double_0, double double_1, double double_2, Element element_0)
	{
		if (reference_0 != null && reference_1 != null)
		{
			XYZ xYZ = bqOiWTjt9CV(view_0, new XYZ(double_0, double_2, 0.0));
			XYZ xYZ2 = bqOiWTjt9CV(view_0, new XYZ(double_1, double_2, 0.0));
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				Line line = Line.CreateBound(xYZ, xYZ2);
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(reference_0);
				referenceArray.Append(reference_1);
				try
				{
					document_0.Create.NewDimension(view_0, line, referenceArray).DimensionType = element_0 as DimensionType;
					Log("CreateLinearDim Success");
					return;
				}
				catch (Exception ex)
				{
					Log("Error creating Linear Dim: " + ex.Message);
					return;
				}
			}
			Log($"CreateLinearDim Skipped: Distance too small ({xYZ.DistanceTo(xYZ2)})");
		}
		else
		{
			Log($"CreateLinearDim Skipped: null reference. Ref1={reference_0 != null}, Ref2={reference_1 != null}");
		}
	}

	private DimensionAnchorPoint RjxiWmX05F9(List<DimensionAnchorPoint> list_0, double double_0)
	{
		if (list_0.Any())
		{
			return list_0.OrderBy((DimensionAnchorPoint a) => Math.Abs(a.U - double_0)).First();
		}
		return null;
	}

	private bool d21iWjNhVTf(View view_0, Rebar rebar_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			double_0 = boundingBoxXYZ.Min.X;
			double_1 = boundingBoxXYZ.Max.X;
			return true;
		}
		return false;
	}

	private double QlwiWNacvFX(View view_0, Rebar rebar_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
		}
		return 0.0;
	}

	private double n4AiWcewMRW(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private XYZ bqOiWTjt9CV(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private void CreateTotalDimension(Document doc, View view, List<DimensionAnchorPoint> anchors, Element dimensionType, double placeV)
	{
		if (anchors == null || anchors.Count < 2)
		{
			return;
		}
		List<DimensionAnchorPoint> source = anchors.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
		DimensionAnchorPoint dimensionAnchorPoint = source.First();
		DimensionAnchorPoint dimensionAnchorPoint2 = source.Last();
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list = new List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB>();
		ReferenceArray referenceArray = new ReferenceArray();
		if (dimensionAnchorPoint.Reference == null)
		{
			try
			{
				double u = dimensionAnchorPoint.U;
				double num = 0.02;
				XYZ endpoint = bqOiWTjt9CV(view, new XYZ(u, placeV - num, 0.0));
				XYZ endpoint2 = bqOiWTjt9CV(view, new XYZ(u, placeV + num, 0.0));
				Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
				DetailCurve detailCurve = doc.Create.NewDetailCurve(view, geometryCurve);
				GraphicsStyle graphicsStyle = new FilteredElementCollector(doc).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
				if (graphicsStyle != null)
				{
					detailCurve.LineStyle = graphicsStyle;
				}
				list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = detailCurve.GeometryCurve.Reference,
					U = u
				});
			}
			catch
			{
			}
		}
		else
		{
			list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
			{
				F7oRStVDKJN = dimensionAnchorPoint.Reference,
				U = dimensionAnchorPoint.U
			});
		}
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list2 = McdMongBangSupportDetector.zJPiSXSjq0R(doc, view, dimensionAnchorPoint.U, dimensionAnchorPoint2.U);
		if (list2 != null && list2.Any())
		{
			Log($"CreateBottomTotalDimension: Found {list2.Count} Grid References to add");
			foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item in list2)
			{
				if (item.U > dimensionAnchorPoint.U + 0.1 && item.U < dimensionAnchorPoint2.U - 0.1)
				{
					list.Add(item);
					Log($"  Added Grid at U={item.U:F2}");
				}
			}
		}
		if (dimensionAnchorPoint2.Reference == null)
		{
			try
			{
				double u2 = dimensionAnchorPoint2.U;
				double num2 = 0.02;
				XYZ endpoint3 = bqOiWTjt9CV(view, new XYZ(u2, placeV - num2, 0.0));
				XYZ endpoint4 = bqOiWTjt9CV(view, new XYZ(u2, placeV + num2, 0.0));
				Line geometryCurve2 = Line.CreateBound(endpoint3, endpoint4);
				DetailCurve detailCurve2 = doc.Create.NewDetailCurve(view, geometryCurve2);
				GraphicsStyle graphicsStyle2 = new FilteredElementCollector(doc).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
				if (graphicsStyle2 != null)
				{
					detailCurve2.LineStyle = graphicsStyle2;
				}
				list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
				{
					F7oRStVDKJN = detailCurve2.GeometryCurve.Reference,
					U = u2
				});
			}
			catch
			{
			}
		}
		else
		{
			list.Add(new McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB
			{
				F7oRStVDKJN = dimensionAnchorPoint2.Reference,
				U = dimensionAnchorPoint2.U
			});
		}
		List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list3 = (from r in list
			where r.F7oRStVDKJN != null
			group r by Math.Round(r.U, 3) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		if (list3.Count < 2)
		{
			return;
		}
		foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item2 in list3)
		{
			referenceArray.Append(item2.F7oRStVDKJN);
		}
		XYZ xYZ = bqOiWTjt9CV(view, new XYZ(list3.First().U, placeV, 0.0));
		XYZ xYZ2 = bqOiWTjt9CV(view, new XYZ(list3.Last().U, placeV, 0.0));
		if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
		{
			return;
		}
		try
		{
			Line line = Line.CreateBound(xYZ, xYZ2);
			Dimension dimension = doc.Create.NewDimension(view, line, referenceArray);
			if (dimension != null && dimensionType != null)
			{
				dimension.DimensionType = dimensionType as DimensionType;
			}
			Log($"SUCCESS: Bottom Total Dim Created with {referenceArray.Size} references (including Grids). ID={((dimension == null) ? "null" : dimension.Id.ToString())}");
		}
		catch (Exception ex)
		{
			Log("Failed to create Bottom Total Dim: " + ex.Message);
		}
	}

	private void Log(string msg)
	{
		try
		{
			string text = "C:\\Temp";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "HtRebarMcdLog.txt"), "[DimensionStrategy] " + msg + "\n");
		}
		catch
		{
		}
	}

	internal static bool EG9Yj4QHRi5KgVR0Lq9C()
	{
		return VMBJHYQHPQMU0Nd2sOaF == null;
	}
}
