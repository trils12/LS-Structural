using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

namespace HtStructural.Addin.UI.Controls;

public class FoundationRebarTagCreator : IFoundationRebarTagCreator
{
	private FoundationRebarTagSettings txHi56gtsgV;

	private static object guql0NQHoZhdvqlpybPo;

	public void daZhGsfCIAY(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, IFoundationRebarClassifier iFoundationRebarClassifier_0, FoundationRebarTagSettings foundationRebarTagSettings_1)
	{
		txHi56gtsgV = foundationRebarTagSettings_1;
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		Log($"--- CreateTags Started for {list_0.Count} Foundations ---");
		BoundingBoxXYZ boundingBoxXYZ = McdMongBangSupportDetector.QBWiSPhMCTt(list_0, view_0);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double x = boundingBoxXYZ.Min.X;
		double x2 = boundingBoxXYZ.Max.X;
		double y = boundingBoxXYZ.Max.Y;
		double y2 = boundingBoxXYZ.Min.Y;
		Log($"Tight Box Union: uMin={x:F2}, uMax={x2:F2}, TopV={y:F2}, BottomV={y2:F2}");
		if (txHi56gtsgV.MainTagType != null)
		{
			List<Tuple<double, double, bool>> list = new List<Tuple<double, double, bool>>();
			if (list_1 != null && list_1.Count >= 2)
			{
				List<DimensionAnchorPoint> list2 = list_1.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
				Log("Anchors found (from caller, may be filtered): " + string.Join(", ", list2.Select((DimensionAnchorPoint a) => $"{a.U:F2}(Sup={a.IsSupport})")));
				HashSet<ElementId> hashSet = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
				for (int num = 0; num < list2.Count - 1; num++)
				{
					DimensionAnchorPoint dimensionAnchorPoint = list2[num];
					DimensionAnchorPoint dimensionAnchorPoint2 = list2[num + 1];
					if (!(dimensionAnchorPoint.eE0iS9YmV1u != null) || !(dimensionAnchorPoint2.eE0iS9YmV1u != null) || !(dimensionAnchorPoint.eE0iS9YmV1u == dimensionAnchorPoint2.eE0iS9YmV1u) || hashSet.Contains(dimensionAnchorPoint.eE0iS9YmV1u))
					{
						double u = dimensionAnchorPoint.U;
						double u2 = dimensionAnchorPoint2.U;
						bool item = !dimensionAnchorPoint.IsSupport || !dimensionAnchorPoint2.IsSupport;
						double tWLR5cLyQUQ = (u + u2) / 2.0;
						if (txHi56gtsgV.ExclusionZones == null || !txHi56gtsgV.ExclusionZones.Any((Tuple<double, double> z) => !(tWLR5cLyQUQ < z.Item1) && tWLR5cLyQUQ <= z.Item2))
						{
							if (u2 - u <= 2.0)
							{
								Log($"Skipping Micro-Span: {u:F2} to {u2:F2} (L={u2 - u:F2})");
							}
							else
							{
								list.Add(Tuple.Create(u, u2, item));
							}
						}
						else
						{
							Log($"Skipping Span in EXCLUSION ZONE (Manual Support): [{u:F2}, {u2:F2}] Center={tWLR5cLyQUQ:F2}");
						}
					}
					else
					{
						Log($"Skipping Support Span (Intra-Element): Host={dimensionAnchorPoint.eE0iS9YmV1u} [{dimensionAnchorPoint.U:F2}, {dimensionAnchorPoint2.U:F2}]");
					}
				}
			}
			if (!list.Any())
			{
				Log("No valid spans found from Anchors. Fallback to Global Bounds.");
				list.Add(Tuple.Create(x, x2, item3: false));
			}
			Log($"Defined {list.Count} Spans for Tagging.");
			List<Rebar> list3 = iFoundationRebarClassifier_0.cphhBdPiyuy().Concat(iFoundationRebarClassifier_0.lwqhBtGZ8W5()).ToList();
			List<Rebar> list4 = iFoundationRebarClassifier_0.G4bhBp61Mmi().Concat(iFoundationRebarClassifier_0.uQahBzFSEPR()).ToList();
			List<Rebar> list5 = iFoundationRebarClassifier_0.hMShGVoo0Z5();
			List<Rebar> list_2 = iFoundationRebarClassifier_0.YB8hGnRZGGE();
			Log($"[CLASSIFICATION] Top bars: {list3.Count}, Bottom bars: {list4.Count}, Side bars: {list5.Count}");
			new HashSet<ElementId>();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				Tuple<double, double, bool> tuple = list[num2];
				double v7VR5P0JCSm = tuple.Item1;
				double y2CR5RLNs4l = tuple.Item2;
				double num3 = y2CR5RLNs4l - v7VR5P0JCSm;
				Log($"--- Processing Span {num2 + 1}: {v7VR5P0JCSm:F2} to {y2CR5RLNs4l:F2} (L={num3:F2}) ---");
				double num4 = 1.0;
				double item2 = v7VR5P0JCSm + num4;
				double item3 = (v7VR5P0JCSm + y2CR5RLNs4l) / 2.0;
				double item4 = y2CR5RLNs4l - num4;
				List<double> list6 = new List<double> { item2, item3, item4 };
				string[] array = new string[3] { "Left", "Mid", "Right" };
				bool item5 = tuple.Item3;
				double IEGR5Z6TSEe = (v7VR5P0JCSm + y2CR5RLNs4l) / 2.0;
				bool num5 = txHi56gtsgV.NoTagSpans != null && txHi56gtsgV.NoTagSpans.Any((Tuple<double, double> m) =>
				{
					double num10 = (m.Item1 + m.Item2) / 2.0;
					if (!(Math.Abs(IEGR5Z6TSEe - num10) >= 1.0) || (!(IEGR5Z6TSEe < m.Item1 - 0.5) && IEGR5Z6TSEe <= m.Item2 + 0.5))
					{
						return true;
					}
					return !(Math.Abs(v7VR5P0JCSm - m.Item1) >= 1.5) && Math.Abs(y2CR5RLNs4l - m.Item2) < 1.5;
				});
				bool flag = txHi56gtsgV.OnlyMidSpans != null && txHi56gtsgV.OnlyMidSpans.Any((Tuple<double, double> m) =>
				{
					double num10 = (m.Item1 + m.Item2) / 2.0;
					if (!(Math.Abs(IEGR5Z6TSEe - num10) >= 1.0) || (!(IEGR5Z6TSEe < m.Item1 - 0.5) && IEGR5Z6TSEe <= m.Item2 + 0.5))
					{
						return true;
					}
					return !(Math.Abs(v7VR5P0JCSm - m.Item1) >= 1.5) && Math.Abs(y2CR5RLNs4l - m.Item2) < 1.5;
				});
				int[] array2;
				if (!num5)
				{
					if (!(item5 | flag))
					{
						array2 = new int[3] { 0, 1, 2 };
					}
					else
					{
						array2 = new int[1] { 1 };
						Log($"Span {num2 + 1} [{v7VR5P0JCSm:F2}, {y2CR5RLNs4l:F2}]: Only Mid zone tagging (isCantilever={item5}, isConfiguredOnlyMid={flag}).");
					}
				}
				else
				{
					array2 = new int[0];
					Log($"Span {num2 + 1} [{v7VR5P0JCSm:F2}, {y2CR5RLNs4l:F2}]: SKIPPED TAGGING completely (isConfiguredNoTag=true).");
				}
				double double_ = y;
				double double_2 = y2;
				double double_3 = 1.0;
				double double_4 = -1.0;
				int[] array3 = array2;
				foreach (int num7 in array3)
				{
					HashSet<ElementId> hashSet_ = new HashSet<ElementId>();
					LJei5NVeW3w(document_0, view_0, list3, list6[num7], num3, double_, double_3, bool_0: true, array[num7], hashSet_, iFoundationRebarClassifier_0, v7VR5P0JCSm, y2CR5RLNs4l);
				}
				array3 = array2;
				foreach (int num8 in array3)
				{
					HashSet<ElementId> hashSet_2 = new HashSet<ElementId>();
					LJei5NVeW3w(document_0, view_0, list4, list6[num8], num3, double_2, double_4, bool_0: false, array[num8], hashSet_2, iFoundationRebarClassifier_0, v7VR5P0JCSm, y2CR5RLNs4l);
				}
				if (!list5.Any())
				{
					continue;
				}
				array3 = array2;
				foreach (int num9 in array3)
				{
					if (array[num9] == "Mid")
					{
						HashSet<ElementId> hashSet_3 = new HashSet<ElementId>();
						sr2i53oJRm6(document_0, view_0, list5, list6[num9], num3, array[num9], hashSet_3, v7VR5P0JCSm, y2CR5RLNs4l);
					}
				}
			}
			if (txHi56gtsgV.IsCreateTagStirrup)
			{
				C73i5PQrbnk(document_0, view_0, list_2, boundingBoxXYZ, new HashSet<ElementId>());
			}
		}
		else
		{
			TaskDialog.Show("Error", Strings.Common_Msg_NotSelectedTagType);
		}
	}

	private void oWHi5jy4cN9(Document document_0, View view_0, params List<Rebar>[] barLists)
	{
		try
		{
			bool flag = false;
			for (int i = 0; i < barLists.Length; i++)
			{
				foreach (Rebar item in barLists[i])
				{
					if (item != null && !item.IsUnobscuredInView(view_0))
					{
						item.SetUnobscuredInView(view_0, unobscured: true);
						flag = true;
					}
				}
			}
			if (flag)
			{
				document_0.Regenerate();
			}
		}
		catch (Exception ex)
		{
			Log("Visibility Error: " + ex.Message);
		}
	}

	private void LJei5NVeW3w(Document document_0, View view_0, List<Rebar> list_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, string string_0, HashSet<ElementId> hashSet_0, IFoundationRebarClassifier iFoundationRebarClassifier_0, double double_4, double double_5)
	{
		oWHi5jy4cN9(document_0, view_0, list_0);
		Log($"--- Section {string_0} (X={double_0:F2}) Analysis ---");
		Log($"Total Candidates: {list_0.Count}");
		List<Rebar> list = new List<Rebar>();
		foreach (Rebar item in list_0)
		{
			if (item != null && FfFi5vLG6Qa(item, view_0, double_0))
			{
				list.Add(item);
			}
		}
		Log($"Matched Bars: {list.Count}");
		if (list.Count == 0)
		{
			return;
		}
		Log($"Section {string_0} (X={double_0:F2}): Bars intersecting: {list.Count}");
		if (!list.Any())
		{
			return;
		}
		var list2 = (from rebar in list
			select new
			{
				Bar = rebar,
				Y = J3Li5B1ONJU(rebar, view_0, double_0)
			} into item
			orderby item.Y
			select item).ToList();
		if (!list2.Any())
		{
			return;
		}
		Log("--- Section " + string_0 + " Analysis ---");
		foreach (var item2 in list2)
		{
			Log($"  Bar {item2.Bar.Id}: Y={item2.Y:F4}");
		}
		List<List<Rebar>> list3 = new List<List<Rebar>>();
		double num = 10.0 / 381.0;
		List<Rebar> list4 = new List<Rebar>();
		double num2 = list2[0].Y;
		list4.Add(list2[0].Bar);
		Log($"[CLUSTERING] Start Layer 0 with Bar {list2[0].Bar.Id} (Y={num2:F4})");
		for (int num3 = 1; num3 < list2.Count; num3++)
		{
			double y = list2[num3].Y;
			double num4 = Math.Abs(y - num2);
			if (num4 >= num)
			{
				Log($"  > Bar {list2[num3].Bar.Id} (Y={y:F4}) SPLIT. Delta={num4 * 304.8:F1}mm >= 8mm");
				list3.Add(list4);
				list4 = new List<Rebar> { list2[num3].Bar };
				num2 = y;
			}
			else
			{
				Log($"  > Bar {list2[num3].Bar.Id} (Y={y:F4}) Merged. Delta={num4 * 304.8:F1}mm < 8mm");
				list4.Add(list2[num3].Bar);
			}
		}
		list3.Add(list4);
		Log($"--- Identified {list3.Count} Layers ---");
		for (int num5 = 0; num5 < list3.Count; num5++)
		{
			double value = list3[num5].Average((Rebar rebar_) => J3Li5B1ONJU(rebar_, view_0, double_0));
			Log($"  Layer {num5}: {list3[num5].Count} bars. AvgY={value:F4}");
		}
		if (!bool_0)
		{
			list3.Reverse();
			Log("  [INFO] Reversed Bottom Layers to match Inner->Outer order.");
		}
		int num6 = list3.Count - 1;
		int num7 = list3.Count - 2;
		double c4TR5fDaSXd = 0.0;
		if (list3.Count > 0 && list3[num6].Any())
		{
			c4TR5fDaSXd = list3[num6].Average((Rebar rebar_) => J3Li5B1ONJU(rebar_, view_0, double_0));
			Log($"BASELINE: Main Layer (Index {num6}) Y = {c4TR5fDaSXd:F4}");
		}
		Action<List<Rebar>, bool, double?, int> action = (List<Rebar> barsToTag, bool isMainGroup, double? offsetOverride, int stackLayerIndex) =>
		{
			if (barsToTag.Any())
			{
				Rebar rebar = barsToTag.First();
				double num9 = 0.0;
				if (!offsetOverride.HasValue)
				{
					if (!bool_0)
					{
						if (!isMainGroup)
						{
							num9 = txHi56gtsgV.ExtraBottomOffsetY;
							Log($"  [OFFSET] BOTTOM EXTRA: {num9 * 304.8:F0}mm");
						}
						else
						{
							num9 = txHi56gtsgV.MainBottomOffsetY;
							Log($"  [OFFSET] BOTTOM MAIN: {num9 * 304.8:F0}mm");
						}
					}
					else if (!isMainGroup)
					{
						num9 = txHi56gtsgV.ExtraTopOffsetY;
						Log($"  [OFFSET] TOP EXTRA: {num9 * 304.8:F0}mm");
					}
					else
					{
						num9 = txHi56gtsgV.MainTopOffsetY;
						Log($"  [OFFSET] TOP MAIN: {num9 * 304.8:F0}mm");
					}
				}
				else
				{
					num9 = offsetOverride.Value;
					Log($"  [OFFSET] Using Override: {num9 * 304.8:F0}mm");
				}
				double num10 = num9;
				double num11 = barsToTag.Average((Rebar rebar_) => J3Li5B1ONJU(rebar_, view_0, double_0));
				double num12 = double_0;
				double num13 = txHi56gtsgV.TagShoulderLength;
				double num17;
				if (!txHi56gtsgV.IsAutoStacking)
				{
					double num14 = 0.0;
					if (!(string_0 == "Left"))
					{
						if (!(string_0 == "Mid"))
						{
							if (string_0 == "Right")
							{
								num14 = txHi56gtsgV.TagOffsetX_Right;
							}
						}
						else
						{
							num14 = txHi56gtsgV.TagOffsetX_Mid;
						}
					}
					else
					{
						num14 = txHi56gtsgV.TagOffsetX_Left;
					}
					double num15 = ((c4TR5fDaSXd == 0.0) ? num11 : c4TR5fDaSXd);
					double num16 = num10 + (double)stackLayerIndex * (100.0 / 381.0);
					num17 = num15 + num16 * double_3;
					double num18 = double_0;
					if (!(string_0 == "Left"))
					{
						if (string_0 == "Right")
						{
							num18 = double_5;
						}
					}
					else
					{
						num18 = double_4;
					}
					num12 = num18 + num14;
				}
				else
				{
					double num19 = 0.0032808398950131233;
					double num20 = view_0.Scale;
					double num21 = txHi56gtsgV.ModelGapPaper * num20 * num19;
					double num22 = txHi56gtsgV.ModelTextHeightPaper * num20 * num19;
					num17 = (bool_0 ? (double_2 + num21 + num22 / 2.0 + (double)stackLayerIndex * num22) : (double_2 - num21 - num22 / 2.0 - (double)stackLayerIndex * num22));
					num13 = txHi56gtsgV.TagElbowLengthPaper * num20 * num19;
					double num23 = txHi56gtsgV.SupportTagOffsetRealMM * num19;
					num12 = ((string_0 == "Left") ? (double_4 + num23) : ((string_0 == "Right") ? (double_5 - num23) : double_0));
				}
				if (string_0 == "Right")
				{
					num13 = 0.0 - num13;
				}
				double num24 = num12 + num13;
				XYZ headView = new XYZ(num24, num17, 0.0);
				XYZ targetView = new XYZ(num12, num11, 0.0);
				Log($"Tagging Group ({((!isMainGroup) ? "Extra" : "Main")}) (RepBar {rebar.Id}): Head(View={num24:F2},{num17:F2}), StackLayer={stackLayerIndex}");
				ElementId tagTypeId = txHi56gtsgV.MainTagType?.Id;
				if (string_0 == "Right" && txHi56gtsgV.MainTagType_Right != null)
				{
					tagTypeId = txHi56gtsgV.MainTagType_Right.Id;
				}
				CreateTag(document_0, view_0, rebar, tagTypeId, headView, targetView, num13);
				foreach (Rebar item3 in barsToTag)
				{
					hashSet_0.Add(item3.Id);
				}
			}
		};
		int value2 = 0;
		for (int num8 = list3.Count - 1; num8 >= 0; num8--)
		{
			List<Rebar> source = list3[num8];
			if (source.Any())
			{
				List<Rebar> list5 = source.Where((Rebar rebar) => !hashSet_0.Contains(rebar.Id)).ToList();
				if (list5.Any())
				{
					List<Rebar> list6 = new List<Rebar>();
					List<Rebar> list7 = new List<Rebar>();
					foreach (Rebar b in list5)
					{
						if (!((!bool_0) ? iFoundationRebarClassifier_0.G4bhBp61Mmi().Any((Rebar m) => m.Id == b.Id) : iFoundationRebarClassifier_0.cphhBdPiyuy().Any((Rebar m) => m.Id == b.Id)))
						{
							list7.Add(b);
						}
						else
						{
							list6.Add(b);
						}
					}
					if (list6.Any())
					{
						double? arg = null;
						if (num8 != num6)
						{
							arg = ((!bool_0) ? txHi56gtsgV.ExtraBottomOffsetY : txHi56gtsgV.ExtraTopOffsetY);
						}
						Log($"Layer {num8} [Split-Main]: {list6.Count} bars, stackIndex={value2}");
						action(list6, arg2: true, arg, value2++);
					}
					if (list7.Any())
					{
						double? arg2 = null;
						if (num8 != num6)
						{
							if (num8 != num7)
							{
								arg2 = ((!bool_0) ? txHi56gtsgV.SameLayerExtraBottomOffsetY : txHi56gtsgV.SameLayerExtraTopOffsetY);
							}
						}
						else
						{
							arg2 = ((!bool_0) ? txHi56gtsgV.SameLayerExtraBottomOffsetY : txHi56gtsgV.SameLayerExtraTopOffsetY);
						}
						Log($"Layer {num8} [Split-Extra]: {list7.Count} bars, stackIndex={value2}");
						action(list7, arg2: false, arg2, value2++);
					}
				}
				else
				{
					Log($"Layer {num8} skipped - All bars already processed.");
				}
			}
		}
	}

	private double no4i5clc7Ua(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null)
			{
				double num = 0.0;
				int num2 = 0;
				foreach (Curve item in centerlineCurves)
				{
					XYZ endPoint = item.GetEndPoint(0);
					XYZ endPoint2 = item.GetEndPoint(1);
					XYZ xYZ = q4ci5G5ZYEN(view_0, endPoint);
					XYZ xYZ2 = q4ci5G5ZYEN(view_0, endPoint2);
					if (Math.Abs(xYZ.X - xYZ2.X) > Math.Abs(xYZ.Y - xYZ2.Y))
					{
						num += (xYZ.Y + xYZ2.Y) / 2.0;
						num2++;
					}
				}
				if (num2 > 0)
				{
					return num / (double)num2;
				}
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private double MFji5TZQ7eY(Rebar rebar_0, View view_0)
	{
		try
		{
			List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list = McdMongBangSupportDetector.JOEiSh85StZ(view_0, rebar_0);
			if (list != null && list.Count >= 2)
			{
				List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source = list.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => r.U).ToList();
				return (source.First().U + source.Last().U) / 2.0;
			}
		}
		catch
		{
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			return ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin).DotProduct(view_0.RightDirection);
		}
		return 0.0;
	}

	private void sr2i53oJRm6(Document document_0, View view_0, List<Rebar> list_0, double double_0, double double_1, string string_0, HashSet<ElementId> hashSet_0, double double_2, double double_3)
	{
		Log($"--- Checking Side Bars at Section {string_0} (X={double_0:F2}) ---");
		Log($"Candidate Side Bars: {list_0.Count}");
		List<Rebar> list = list_0.Where((Rebar b) =>
		{
			bool result;
			if (result = FfFi5vLG6Qa(b, view_0, double_0))
			{
				Parameter parameter = b.LookupParameter("@HT_RebarTag");
				if (parameter != null && parameter.StorageType == StorageType.String)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrEmpty(text) && (text.Contains("ThepGia_Dai") || text.Contains("DaiCauTao")))
					{
						Log($"  SideBar Filter: Skipped {b.Id} (Tag='{text}') - Explicit Selection Exclusion.");
						return false;
					}
				}
			}
			return result;
		}).ToList();
		if (list.Any())
		{
			Log($"Section {string_0} (X={double_0:F2}): Side Bars intersecting: {list.Count}");
			{
				foreach (Rebar item in list)
				{
					if (hashSet_0.Contains(item.Id))
					{
						continue;
					}
					double num = J3Li5B1ONJU(item, view_0, double_0);
					double num4;
					double num5;
					if (!txHi56gtsgV.IsAutoStacking)
					{
						double num2 = 0.0;
						switch (string_0)
						{
						case "Left":
							num2 = txHi56gtsgV.TagOffsetX_Left;
							break;
						case "Mid":
							num2 = txHi56gtsgV.TagOffsetX_Mid;
							break;
						case "Right":
							num2 = txHi56gtsgV.TagOffsetX_Right;
							break;
						}
						double num3 = double_0;
						if (!(string_0 == "Left"))
						{
							if (string_0 == "Right")
							{
								num3 = double_3;
							}
						}
						else
						{
							num3 = double_2;
						}
						num4 = num3 + num2;
						num5 = txHi56gtsgV.TagShoulderLength;
					}
					else
					{
						double num6 = 0.0032808398950131233;
						double num7 = view_0.Scale;
						num5 = txHi56gtsgV.TagElbowLengthPaper * num7 * num6;
						double num8 = txHi56gtsgV.SupportTagOffsetRealMM * num6;
						if (string_0 == "Left")
						{
							num4 = double_2 + num8;
						}
						else
						{
							num4 = ((string_0 == "Right") ? (double_3 - num8) : double_0);
						}
					}
					if (string_0 == "Right")
					{
						num5 = 0.0 - num5;
					}
					XYZ targetView = new XYZ(num4, num, 0.0);
					double y = num + txHi56gtsgV.SideBarTagOffsetY;
					XYZ headView = new XYZ(num4 + num5, y, 0.0);
					ElementId tagTypeId = txHi56gtsgV.MainTagType?.Id;
					if (string_0 == "Right" && txHi56gtsgV.MainTagType_Right != null)
					{
						tagTypeId = txHi56gtsgV.MainTagType_Right.Id;
					}
					CreateTag(document_0, view_0, item, tagTypeId, headView, targetView, num5);
					hashSet_0.Add(item.Id);
				}
				return;
			}
		}
		Log("No side bars matched at this section.");
	}

	private double Qawi5ZEU7OL(Rebar rebar_0, View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
	}

	private void C73i5PQrbnk(Document document_0, View view_0, List<Rebar> list_0, BoundingBoxXYZ boundingBoxXYZ_0, HashSet<ElementId> hashSet_0)
	{
		Log($"--- TagStirrups Started. Total Stirrups: {list_0.Count} ---");
		List<Rebar> list = new List<Rebar>();
		foreach (Rebar item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			bool flag = false;
			try
			{
				Parameter parameter = item.LookupParameter("@HT_RebarTag");
				if (parameter == null || parameter.StorageType != StorageType.String || string.IsNullOrEmpty(parameter.AsString()))
				{
					if (!item.IsRebarShapeDriven())
					{
						flag = true;
					}
					else if (document_0.GetElement(item.GetShapeId()) is RebarShape rebarShape)
					{
						string text = rebarShape.Name.ToLowerInvariant();
						if (rebarShape.RebarStyle == RebarStyle.StirrupTie || text.Contains("dai") || text.Contains("tie") || text.Contains("stirrup") || text.Contains("t1") || text.Contains("c1"))
						{
							flag = true;
						}
					}
				}
				else
				{
					string text2 = parameter.AsString();
					string text3 = text2.ToLower().Replace("đ", "d").Replace("á", "a")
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
					if (text3.Contains("dai") || text3.Contains("tie") || text3.Contains("stirrup"))
					{
						if (!text3.Contains("thepgia") && !text3.Contains("dochong") && !text3.Contains("daihong") && !text3.Contains("cautao"))
						{
							flag = true;
						}
					}
					else
					{
						Log($"  TagStirrups Filter: Skipped {item.Id} (Tag='{text2}') - Not 'Dai chinh'.");
					}
				}
			}
			catch
			{
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		foreach (Rebar item2 in list)
		{
			try
			{
				if (item2.LayoutRule != RebarLayoutRule.Single && item2.NumberOfBarPositions > 1)
				{
					item2.SetPresentationMode(view_0, RebarPresentationMode.FirstLast);
				}
			}
			catch
			{
			}
		}
		list_0 = list;
		var list2 = (from rebar in list_0
			select new
			{
				Bar = rebar,
				X = MFji5TZQ7eY(rebar, view_0)
			} into a
			orderby a.X
			select a).ToList();
		if (list2.Any())
		{
			Log("Sorted Stirrup Xs: " + string.Join(", ", list2.Select(anon => anon.X.ToString("F2"))));
			List<object> list3 = new List<object>();
			double ylqR5ECMgcq = 0.15;
			foreach (var s in list2)
			{
				if (list3.Any((dynamic g) => Math.Abs((double)g.X - s.X) < ylqR5ECMgcq))
				{
					hashSet_0.Add(s.Bar.Id);
				}
				else
				{
					list3.Add(s);
				}
			}
			Log($"Found {list3.Count} distinct stirrup zones. (Original count: {list2.Count})");
			double y = boundingBoxXYZ_0.Min.Y;
			double num = 0.0032808398950131233;
			double num2 = view_0.Scale;
			double num3 = txHi56gtsgV.ModelGapPaper * num2 * num;
			double num4 = txHi56gtsgV.ModelTextHeightPaper * num2 * num;
			double num5 = txHi56gtsgV.ModelDimOffsetPaper * num2 * num;
			double num6 = y - Math.Abs(txHi56gtsgV.DimLevel2Offset);
			if (!txHi56gtsgV.IsAutoStacking)
			{
				if (txHi56gtsgV.MaxBotLayers > 1)
				{
					num6 -= (double)(txHi56gtsgV.MaxBotLayers - 1) * (100.0 / 381.0);
				}
			}
			else
			{
				num6 = y - num3 - (double)txHi56gtsgV.MaxBotLayers * num4 - num5;
			}
			double num7 = 1.0 * num2 * num;
			double y2 = num6 - (num4 / 2.0 + num7);
			if (!txHi56gtsgV.IsAutoStacking && txHi56gtsgV.StirrupTagOffsetY > 0.0)
			{
				y2 = y - txHi56gtsgV.StirrupTagOffsetY;
			}
			{
				foreach (dynamic item3 in list3)
				{
					if (!(hashSet_0.Contains(item3.Bar.Id) ? true : false))
					{
						double num8 = CalculateStirrupTagCenteringShift(txHi56gtsgV.StirrupTagType, item3.Bar, num2);
						XYZ xYZ = new XYZ((double)item3.X + num8 + txHi56gtsgV.StirrupTagOffsetX, y2, 0.0);
						XYZ xYZ2 = new XYZ((double)item3.X, y, 0.0);
						double num9 = 0.0;
						CreateTag(document_0, view_0, item3.Bar, txHi56gtsgV.StirrupTagType?.Id, xYZ, xYZ2, num9, false);
						hashSet_0.Add(item3.Bar.Id);
					}
				}
				return;
			}
		}
		Log("No stirrups found after sorting (GetStirrupX).");
	}

	private bool V1Zi5RPw30e(Rebar rebar_0, View view_0, double double_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			if (double_0 < boundingBoxXYZ.Min.X)
			{
				return false;
			}
			return double_0 <= boundingBoxXYZ.Max.X;
		}
		return false;
	}

	private XYZ xvQi5JvKKSD(double double_0, double double_1, View view_0, bool bool_0)
	{
		double num = (bool_0 ? txHi56gtsgV.TagOffset : (0.0 - txHi56gtsgV.TagOffset));
		XYZ xyz_ = new XYZ(double_0, double_1 + num, 0.0);
		return eAci5bZMvJj(view_0, xyz_);
	}

	private bool CreateTag(Document doc, View view, Rebar bar, ElementId tagTypeId, XYZ headView, XYZ targetView, double shoulderX, bool addLeader = true)
	{
		if (tagTypeId == null)
		{
			Log("CreateTag Skipped: TagTypeId is null.");
			return false;
		}
		IndependentTag independentTag = null;
		try
		{
			Reference reference = null;
			try
			{
				IList<Subelement> subelements = bar.GetSubelements();
				if (subelements != null)
				{
					using IEnumerator<Subelement> enumerator = subelements.GetEnumerator();
					if (enumerator.MoveNext())
					{
						reference = enumerator.Current.GetReference();
					}
				}
			}
			catch
			{
			}
			if (reference == null)
			{
				reference = new Reference(bar);
			}
			if (reference == null)
			{
				Options options = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Coarse,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement = ((Element)bar).get_Geometry(options);
				if (geometryElement != null)
				{
					Curve curve = null;
					foreach (GeometryObject item in geometryElement)
					{
						if (item is Curve curve2 && (curve == null || curve2.Length > curve.Length))
						{
							curve = curve2;
						}
					}
					if (curve != null)
					{
						reference = curve.Reference;
					}
				}
			}
			if (reference == null)
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = ((Element)bar).get_Geometry(options2);
				if (geometryElement2 != null)
				{
					foreach (GeometryObject item2 in geometryElement2)
					{
						if (item2 is Solid { Volume: >0.0 } solid)
						{
							foreach (Edge edge in solid.Edges)
							{
								if (edge.Reference != null && !(edge.ApproximateLength <= 0.1))
								{
									reference = edge.Reference;
									break;
								}
							}
						}
						if (reference != null)
						{
							break;
						}
					}
				}
			}
			if (reference == null)
			{
				reference = new Reference(bar);
			}
			XYZ xYZ = eAci5bZMvJj(view, headView);
			bool flag = false;
			try
			{
				independentTag = IndependentTag.Create(doc, tagTypeId, view.Id, reference, addLeader, TagOrientation.Horizontal, xYZ);
				flag = true;
			}
			catch
			{
				try
				{
					reference = new Reference(bar);
					independentTag = IndependentTag.Create(doc, tagTypeId, view.Id, reference, addLeader, TagOrientation.Horizontal, xYZ);
					flag = true;
				}
				catch
				{
				}
			}
			if (!((flag && independentTag != null) & addLeader))
			{
				if (flag && independentTag != null && !addLeader)
				{
					independentTag.HasLeader = false;
					try
					{
						independentTag.TagHeadPosition = xYZ;
						doc.Regenerate();
						string tagText = independentTag.TagText;
						if (!string.IsNullOrEmpty(tagText))
						{
							string[] source = tagText.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
							string text = source.FirstOrDefault((string l) => l.Contains("Ø") || l.Contains("a") || l.Length > 2) ?? source.OrderByDescending((string l) => l.Length).FirstOrDefault();
							if (!string.IsNullOrEmpty(text))
							{
								Element element = doc.GetElement(tagTypeId);
								double num = XHti5QtXlpa(element, text, view.Scale);
								XYZ xyz_ = new XYZ(targetView.X + num + txHi56gtsgV.StirrupTagOffsetX, headView.Y, 0.0);
								XYZ tagHeadPosition = eAci5bZMvJj(view, xyz_);
								independentTag.TagHeadPosition = tagHeadPosition;
								doc.Regenerate();
							}
						}
					}
					catch (Exception ex)
					{
						Log("TagHeadPosition Error: " + ex.Message);
					}
				}
			}
			else
			{
				try
				{
					independentTag.HasLeader = true;
					doc.Regenerate();
					XYZ xyz_2 = new XYZ(targetView.X, headView.Y, 0.0);
					XYZ pointEnd = eAci5bZMvJj(view, targetView);
					XYZ elbowPosition = eAci5bZMvJj(view, xyz_2);
					independentTag.TagHeadPosition = xYZ;
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
					IList<Reference> taggedReferences = independentTag.GetTaggedReferences();
					if (taggedReferences != null && taggedReferences.Count > 0)
					{
						independentTag.SetLeaderEnd(taggedReferences[0], pointEnd);
						independentTag.SetLeaderElbow(taggedReferences[0], elbowPosition);
					}
				}
				catch (Exception ex2)
				{
					Log("Leader Error: " + ex2.Message);
				}
			}
			Log($"[TAG_DEBUG] ID={independentTag.Id} Head=({headView.X:F4}, {headView.Y:F4}, {headView.Z:F4}) ViewOrigin=({view.Origin.X:F4}, {view.Origin.Y:F4}, {view.Origin.Z:F4}) ViewRight=({view.RightDirection.X:F4})");
		}
		catch (Exception ex3)
		{
			Log("[ERROR] CreateTag Failed: " + ex3.Message + " \n " + ex3.StackTrace);
		}
		return independentTag != null;
	}

	private string RBgi5DfNTPE(Rebar rebar_0, View view_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			string value = ((boundingBoxXYZ != null) ? $"[{boundingBoxXYZ.Min.X:F2},{boundingBoxXYZ.Max.X:F2}]" : "[NoBB]");
			return $"Bar {rebar_0.Id} ({rebar_0.Name}) {value}";
		}
		catch
		{
			return $"Bar {rebar_0.Id} (Error)";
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
			File.AppendAllText(Path.Combine(text, "HtRebarMcdLog_DEBUG_CLASSIFY.txt"), "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + msg + Environment.NewLine);
		}
		catch
		{
		}
	}

	private XYZ eAci5bZMvJj(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private bool FfFi5vLG6Qa(Rebar rebar_0, View view_0, double double_0)
	{
		IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		if (centerlineCurves != null && centerlineCurves.Count != 0)
		{
			double num = 0.01;
			foreach (Curve item in centerlineCurves)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				XYZ xYZ = q4ci5G5ZYEN(view_0, endPoint);
				XYZ xYZ2 = q4ci5G5ZYEN(view_0, endPoint2);
				if (!(Math.Abs(xYZ.X - xYZ2.X) <= Math.Abs(xYZ.Y - xYZ2.Y)))
				{
					double num2 = Math.Min(xYZ.X, xYZ2.X);
					double num3 = Math.Max(xYZ.X, xYZ2.X);
					if (double_0 >= num2 - num && !(double_0 > num3 + num))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private double J3Li5B1ONJU(Rebar rebar_0, View view_0, double double_0)
	{
		IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		if (centerlineCurves != null)
		{
			foreach (Curve item in centerlineCurves)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				XYZ xYZ = q4ci5G5ZYEN(view_0, endPoint);
				XYZ xYZ2 = q4ci5G5ZYEN(view_0, endPoint2);
				if (Math.Abs(xYZ.X - xYZ2.X) <= Math.Abs(xYZ.Y - xYZ2.Y))
				{
					continue;
				}
				double num = Math.Min(xYZ.X, xYZ2.X);
				double num2 = Math.Max(xYZ.X, xYZ2.X);
				if (double_0 >= num - 0.01 && !(double_0 > num2 + 0.01))
				{
					if (Math.Abs(xYZ2.X - xYZ.X) >= 0.001)
					{
						double num3 = (double_0 - xYZ.X) / (xYZ2.X - xYZ.X);
						return xYZ.Y + num3 * (xYZ2.Y - xYZ.Y);
					}
					return (xYZ.Y + xYZ2.Y) / 2.0;
				}
			}
		}
		return no4i5clc7Ua(rebar_0, view_0);
	}

	private XYZ q4ci5G5ZYEN(View view_0, XYZ xyz_0)
	{
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ xYZ = xyz_0 - origin;
		double x = xYZ.DotProduct(rightDirection);
		double y = xYZ.DotProduct(upDirection);
		double z = xYZ.DotProduct(viewDirection);
		return new XYZ(x, y, z);
	}

	private double hUji5hdJKPW(Rebar rebar_0)
	{
		try
		{
			if (rebar_0 != null)
			{
				Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
				return 0.0;
			}
			return 0.0;
		}
		catch
		{
			return 0.0;
		}
	}

	private double hZ4i5wyx2MS(string string_0, double double_0 = 2.0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0.0;
		}
		try
		{
			Typeface typeface = new Typeface("Arial");
			double emSize = double_0 * 3.7795275590551185;
			return new System.Windows.Media.FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, emSize, Brushes.Black, 1.0).Width * (127.0 / 480.0);
		}
		catch
		{
			double num = 0.0;
			foreach (char c in string_0)
			{
				if (c == 'Ø' || c == 'O' || c == 'D' || c == 'Q')
				{
					num += 0.75;
					continue;
				}
				if (!char.IsDigit(c))
				{
					switch (c)
					{
					case 'a':
					case 'c':
					case 'e':
					case 'o':
					case 's':
					case 'u':
						break;
					case ' ':
					case '-':
					case '/':
						num += 0.3;
						continue;
					default:
						num += 0.55;
						continue;
					}
				}
				num += 0.55;
			}
			return num * double_0;
		}
	}

	private double XHti5QtXlpa(Element element_0, string string_0, double double_0)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		string text = element_0.Name ?? "";
		bool flag = text.Contains("P_") || text.Contains("DK&KC_MID") || text.Contains("DK&KC");
		bool flag2 = text.Contains("T_");
		if (flag || flag2)
		{
			double double_1 = 2.0;
			double num = hZ4i5wyx2MS(string_0, double_1);
			double num2 = 1.2;
			double num3 = 0.0;
			if (!flag)
			{
				if (flag2)
				{
					num3 = (0.0 - (num + num2)) / 2.0;
				}
			}
			else
			{
				num3 = (num + num2) / 2.0;
			}
			double num4 = 0.0032808398950131233;
			return num3 * double_0 * num4;
		}
		return 0.0;
	}

	private double CalculateStirrupTagCenteringShift(Element tagType, Rebar bar, double scale)
	{
		if (tagType == null)
		{
			return 0.0;
		}
		string text = "";
		try
		{
			if (bar != null)
			{
				Parameter parameter = ((Element)bar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				double value = ((parameter == null) ? 8.0 : (parameter.AsDouble() * 304.8));
				double value2 = bar.MaxSpacing * 304.8;
				text = $"Ø{value:F0}a{value2:F0}";
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "Ø8a100";
		}
		return XHti5QtXlpa(tagType, text, scale);
	}

	internal static bool oDUOQmQHkQikVjegOODD()
	{
		return guql0NQHoZhdvqlpybPo == null;
	}
}
