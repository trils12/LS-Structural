using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class McdRebarTagCreator : IMcdRebarTagCreator
{
	private McdTagSettings nKXUKNhhVsN;

	private static object s0oVrSww10XEabYIjBGY;

	public void daZhGsfCIAY(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, McdTagSettings mcdTagSettings_1)
	{
		nKXUKNhhVsN = mcdTagSettings_1;
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		Log($"--- CreateTags Started for {list_0.Count} Beams ---");
		BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double x = boundingBoxXYZ.Min.X;
		double x2 = boundingBoxXYZ.Max.X;
		double y = boundingBoxXYZ.Max.Y;
		double y2 = boundingBoxXYZ.Min.Y;
		Log($"Tight Box Union: uMin={x:F2}, uMax={x2:F2}, TopV={y:F2}, BottomV={y2:F2}");
		if (nKXUKNhhVsN.MainTagType != null)
		{
			List<Tuple<double, double, bool>> list = new List<Tuple<double, double, bool>>();
			if (list_1 != null && list_1.Count >= 2)
			{
				List<SupportAnchorPoint> list2 = list_1.OrderBy((SupportAnchorPoint a) => a.U).ToList();
				Log("Anchors found (from caller, may be filtered): " + string.Join(", ", list2.Select((SupportAnchorPoint a) => $"{a.U:F2}(Sup={a.IsSupport})")));
				HashSet<ElementId> hashSet = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
				for (int num = 0; num < list2.Count - 1; num++)
				{
					SupportAnchorPoint supportAnchorPoint = list2[num];
					SupportAnchorPoint supportAnchorPoint2 = list2[num + 1];
					if (!(supportAnchorPoint.zwYUqxkfXqh != null) || !(supportAnchorPoint2.zwYUqxkfXqh != null) || !(supportAnchorPoint.zwYUqxkfXqh == supportAnchorPoint2.zwYUqxkfXqh) || hashSet.Contains(supportAnchorPoint.zwYUqxkfXqh))
					{
						double u = supportAnchorPoint.U;
						double u2 = supportAnchorPoint2.U;
						bool item = !supportAnchorPoint.IsSupport || !supportAnchorPoint2.IsSupport;
						double a8HP94rlBQX = (u + u2) / 2.0;
						if (nKXUKNhhVsN.ExclusionZones == null || !nKXUKNhhVsN.ExclusionZones.Any((Tuple<double, double> z) => !(a8HP94rlBQX < z.Item1) && a8HP94rlBQX <= z.Item2))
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
							Log($"Skipping Span in EXCLUSION ZONE (Manual Support): [{u:F2}, {u2:F2}] Center={a8HP94rlBQX:F2}");
						}
					}
					else
					{
						Log($"Skipping Support Span (Intra-Element): Host={supportAnchorPoint.zwYUqxkfXqh} [{supportAnchorPoint.U:F2}, {supportAnchorPoint2.U:F2}]");
					}
				}
			}
			if (!list.Any())
			{
				Log("No valid spans found from Anchors. Fallback to Global Bounds.");
				list.Add(Tuple.Create(x, x2, item3: false));
			}
			Log($"Defined {list.Count} Spans for Tagging.");
			List<Rebar> list3 = iMcdRebarAnalyzer_0.cphhBdPiyuy().Concat(iMcdRebarAnalyzer_0.lwqhBtGZ8W5()).ToList();
			List<Rebar> list4 = iMcdRebarAnalyzer_0.G4bhBp61Mmi().Concat(iMcdRebarAnalyzer_0.uQahBzFSEPR()).ToList();
			List<Rebar> list5 = iMcdRebarAnalyzer_0.hMShGVoo0Z5();
			List<Rebar> list_2 = iMcdRebarAnalyzer_0.YB8hGnRZGGE();
			Log($"[CLASSIFICATION] Top bars: {list3.Count}, Bottom bars: {list4.Count}, Side bars: {list5.Count}");
			new HashSet<ElementId>();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				Tuple<double, double, bool> tuple = list[num2];
				double item2 = tuple.Item1;
				double item3 = tuple.Item2;
				double num3 = item3 - item2;
				Log($"--- Processing Span {num2 + 1}: {item2:F2} to {item3:F2} (L={num3:F2}) ---");
				double num4 = 1.0;
				double item4 = item2 + num4;
				double item5 = (item2 + item3) / 2.0;
				double item6 = item3 - num4;
				List<double> list6 = new List<double> { item4, item5, item6 };
				string[] array = new string[3] { "Left", "Mid", "Right" };
				int[] array2;
				if (!tuple.Item3)
				{
					array2 = new int[3] { 0, 1, 2 };
				}
				else
				{
					array2 = new int[1] { 1 };
					Log("Cantilever span detected (one end has no support). Only tagging Mid zone.");
				}
				double double_ = y;
				double double_2 = y2;
				double double_3 = 1.0;
				double double_4 = -1.0;
				int[] array3 = array2;
				foreach (int num6 in array3)
				{
					HashSet<ElementId> hashSet_ = new HashSet<ElementId>();
					crAUKnZ9wFx(document_0, view_0, list3, list6[num6], num3, double_, double_3, bool_0: true, array[num6], hashSet_, iMcdRebarAnalyzer_0, item2, item3);
				}
				array3 = array2;
				foreach (int num7 in array3)
				{
					HashSet<ElementId> hashSet_2 = new HashSet<ElementId>();
					crAUKnZ9wFx(document_0, view_0, list4, list6[num7], num3, double_2, double_4, bool_0: false, array[num7], hashSet_2, iMcdRebarAnalyzer_0, item2, item3);
				}
				if (!list5.Any())
				{
					continue;
				}
				array3 = array2;
				foreach (int num8 in array3)
				{
					if (array[num8] == "Mid")
					{
						HashSet<ElementId> hashSet_3 = new HashSet<ElementId>();
						Gn1UKU1biFc(document_0, view_0, list5, list6[num8], num3, array[num8], hashSet_3, item2, item3);
					}
				}
			}
			if (nKXUKNhhVsN.IsCreateTagStirrup)
			{
				ubdUKCuXHcd(document_0, view_0, list_2, boundingBoxXYZ, new HashSet<ElementId>());
			}
		}
		else
		{
			TaskDialog.Show("Error", Strings.Common_Msg_NotSelectedTagType);
		}
	}

	private void FXFUKVb9k2T(Document document_0, View view_0, params List<Rebar>[] barLists)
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

	private void crAUKnZ9wFx(Document document_0, View view_0, List<Rebar> list_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, string string_0, HashSet<ElementId> hashSet_0, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, double double_4, double double_5)
	{
		FXFUKVb9k2T(document_0, view_0, list_0);
		Log($"--- Section {string_0} (X={double_0:F2}) Analysis ---");
		Log($"Total Candidates: {list_0.Count}");
		List<Rebar> list = new List<Rebar>();
		foreach (Rebar item in list_0)
		{
			if (item != null && thQUK9e6UGD(item, view_0, double_0))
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
				Y = zr7UKxDuOQg(rebar, view_0, double_0)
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
			double value = list3[num5].Average((Rebar rebar_) => zr7UKxDuOQg(rebar_, view_0, double_0));
			Log($"  Layer {num5}: {list3[num5].Count} bars. AvgY={value:F4}");
		}
		if (!bool_0)
		{
			list3.Reverse();
			Log("  [INFO] Reversed Bottom Layers to match Inner->Outer order.");
		}
		int num6 = list3.Count - 1;
		int num7 = list3.Count - 2;
		double LivPxsyDyJR = 0.0;
		if (list3.Count > 0 && list3[num6].Any())
		{
			LivPxsyDyJR = list3[num6].Average((Rebar rebar_) => zr7UKxDuOQg(rebar_, view_0, double_0));
			Log($"BASELINE: Main Layer (Index {num6}) Y = {LivPxsyDyJR:F4}");
		}
		Action<List<Rebar>, bool, double?> action = (List<Rebar> barsToTag, bool isMainGroup, double? offsetOverride) =>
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
							num9 = nKXUKNhhVsN.ExtraBottomOffsetY;
							Log($"  [OFFSET] BOTTOM EXTRA: {num9 * 304.8:F0}mm");
						}
						else
						{
							num9 = nKXUKNhhVsN.MainBottomOffsetY;
							Log($"  [OFFSET] BOTTOM MAIN: {num9 * 304.8:F0}mm");
						}
					}
					else if (!isMainGroup)
					{
						num9 = nKXUKNhhVsN.ExtraTopOffsetY;
						Log($"  [OFFSET] TOP EXTRA: {num9 * 304.8:F0}mm");
					}
					else
					{
						num9 = nKXUKNhhVsN.MainTopOffsetY;
						Log($"  [OFFSET] TOP MAIN: {num9 * 304.8:F0}mm");
					}
				}
				else
				{
					num9 = offsetOverride.Value;
					Log($"  [OFFSET] Using Override: {num9 * 304.8:F0}mm");
				}
				double num10 = num9;
				double num11 = 0.0;
				if (!(string_0 == "Left"))
				{
					if (!(string_0 == "Mid"))
					{
						if (string_0 == "Right")
						{
							num11 = nKXUKNhhVsN.TagOffsetX_Right;
						}
					}
					else
					{
						num11 = nKXUKNhhVsN.TagOffsetX_Mid;
					}
				}
				else
				{
					num11 = nKXUKNhhVsN.TagOffsetX_Left;
				}
				double num12 = barsToTag.Average((Rebar rebar_) => zr7UKxDuOQg(rebar_, view_0, double_0));
				double num13 = ((LivPxsyDyJR == 0.0) ? num12 : LivPxsyDyJR);
				double num14 = num13 + num10 * double_3;
				Log($"  [OFFSET_DEBUG] baseOffset={num9:F4}ft ({num9 * 304.8:F0}mm), effectiveOffset={num10:F4}ft ({num10 * 304.8:F0}mm)");
				Log($"  [OFFSET_DEBUG] anchorForCalc={num13:F4} (baseline={LivPxsyDyJR:F4}), layerCenterY={num12:F4}, offsetSign={double_3:F1}, valY={num14:F4}");
				double num15 = double_0;
				if (!(string_0 == "Left"))
				{
					if (string_0 == "Right")
					{
						num15 = double_5;
					}
				}
				else
				{
					num15 = double_4;
				}
				double num16 = num15 + num11;
				double num17 = nKXUKNhhVsN.TagShoulderLength;
				if (string_0 == "Right")
				{
					num17 = 0.0 - num17;
				}
				double num18 = num16 + num17;
				XYZ headView = new XYZ(num18, num14, 0.0);
				XYZ targetView = new XYZ(num16, num12, 0.0);
				Log($"Tagging Group ({((!isMainGroup) ? "Extra" : "Main")}) (RepBar {rebar.Id}): Head(View={num18:F2},{num14:F2})");
				ElementId tagTypeId = nKXUKNhhVsN.MainTagType?.Id;
				if (string_0 == "Right" && nKXUKNhhVsN.MainTagType_Right != null)
				{
					tagTypeId = nKXUKNhhVsN.MainTagType_Right.Id;
				}
				CreateTag(document_0, view_0, rebar, tagTypeId, headView, targetView, num17);
				foreach (Rebar item3 in barsToTag)
				{
					hashSet_0.Add(item3.Id);
				}
			}
		};
		for (int num8 = 0; num8 < list3.Count; num8++)
		{
			List<Rebar> source = list3[num8];
			if (!source.Any())
			{
				continue;
			}
			List<Rebar> list5 = source.Where((Rebar rebar) => !hashSet_0.Contains(rebar.Id)).ToList();
			if (list5.Any())
			{
				List<Rebar> list6 = new List<Rebar>();
				List<Rebar> list7 = new List<Rebar>();
				foreach (Rebar b in list5)
				{
					if (!((!bool_0) ? iMcdRebarAnalyzer_0.G4bhBp61Mmi().Any((Rebar m) => m.Id == b.Id) : iMcdRebarAnalyzer_0.cphhBdPiyuy().Any((Rebar m) => m.Id == b.Id)))
					{
						list7.Add(b);
					}
					else
					{
						list6.Add(b);
					}
				}
				if (list6.Any() && nKXUKNhhVsN.IsCreateTagMainRebar)
				{
					double? arg = null;
					if (num8 != num6)
					{
						Log($"Layer {num8} [Split-Main]: Main Type but Inner Layer. using Extra Offset.");
						arg = ((!bool_0) ? nKXUKNhhVsN.ExtraBottomOffsetY : nKXUKNhhVsN.ExtraTopOffsetY);
					}
					Log($"Layer {num8} [Split-Main]: {list6.Count} bars");
					action(list6, arg2: true, arg);
				}
				if (!list7.Any() || !nKXUKNhhVsN.IsCreateTagExtraRebar)
				{
					continue;
				}
				string text = "Extra";
				double? arg2 = null;
				if (num8 != num6)
				{
					if (num8 != num7)
					{
						text = "Inner Extra";
						arg2 = ((!bool_0) ? nKXUKNhhVsN.SameLayerExtraBottomOffsetY : nKXUKNhhVsN.SameLayerExtraTopOffsetY);
					}
					else
					{
						text = "Extra (Layer 2)";
					}
				}
				else
				{
					text = "SameLayerExtra (In Main Layer)";
					arg2 = ((!bool_0) ? nKXUKNhhVsN.SameLayerExtraBottomOffsetY : nKXUKNhhVsN.SameLayerExtraTopOffsetY);
				}
				Log($"Layer {num8} [Split-Extra] ({text}): {list7.Count} bars");
				action(list7, arg2: false, arg2);
			}
			else
			{
				Log($"Layer {num8} skipped - All bars already processed.");
			}
		}
	}

	private double yX1UKsbHNRA(Rebar rebar_0, View view_0)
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
					XYZ xYZ = GKtUKmNBCsE(view_0, endPoint);
					XYZ xYZ2 = GKtUKmNBCsE(view_0, endPoint2);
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

	private double sk8UKH9aTog(Rebar rebar_0, View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private void Gn1UKU1biFc(Document document_0, View view_0, List<Rebar> list_0, double double_0, double double_1, string string_0, HashSet<ElementId> hashSet_0, double double_2, double double_3)
	{
		Log($"--- Checking Side Bars at Section {string_0} (X={double_0:F2}) ---");
		Log($"Candidate Side Bars: {list_0.Count}");
		List<Rebar> list = list_0.Where((Rebar b) =>
		{
			bool result;
			if (result = thQUK9e6UGD(b, view_0, double_0))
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
					double num = zr7UKxDuOQg(item, view_0, double_0);
					double num2 = 0.0;
					switch (string_0)
					{
					case "Left":
						num2 = nKXUKNhhVsN.TagOffsetX_Left;
						break;
					case "Mid":
						num2 = nKXUKNhhVsN.TagOffsetX_Mid;
						break;
					case "Right":
						num2 = nKXUKNhhVsN.TagOffsetX_Right;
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
					double num4 = num3 + num2;
					XYZ targetView = new XYZ(num4, num, 0.0);
					double y = num + nKXUKNhhVsN.SideBarTagOffsetY;
					double num5 = nKXUKNhhVsN.TagShoulderLength;
					if (string_0 == "Right")
					{
						num5 = 0.0 - num5;
					}
					XYZ headView = new XYZ(num4 + num5, y, 0.0);
					ElementId id = nKXUKNhhVsN.MainTagType.Id;
					if (string_0 == "Right" && nKXUKNhhVsN.MainTagType_Right != null)
					{
						id = nKXUKNhhVsN.MainTagType_Right.Id;
					}
					CreateTag(document_0, view_0, item, id, headView, targetView, num5);
					hashSet_0.Add(item.Id);
				}
				return;
			}
		}
		Log("No side bars matched at this section.");
	}

	private double mXPUKL4AaVg(Rebar rebar_0, View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
	}

	private void ubdUKCuXHcd(Document document_0, View view_0, List<Rebar> list_0, BoundingBoxXYZ boundingBoxXYZ_0, HashSet<ElementId> hashSet_0)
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
				if (parameter != null && parameter.StorageType == StorageType.String)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrEmpty(text) && (text.Contains("ThepGia_Dai") || text.Contains("DaiCauTao") || text.Contains("DaiTreo") || text.Contains("Dai_Treo") || text.Contains("Hanger") || text.Contains("DaiGiaCuong") || text.Contains("DaiPhu")))
					{
						flag = true;
						Log($"  TagStirrups Filter: Skipped {item.Id} (Tag='{text}') - Excluded/Hanger Stirrup.");
					}
				}
			}
			catch
			{
			}
			try
			{
				double maxSpacing = item.MaxSpacing;
				if (maxSpacing > 0.0001 && maxSpacing <= 0.24606299212598423)
				{
					flag = true;
					Log($"  TagStirrups Filter: Skipped Hanger/Dense Stirrup {item.Id} (Spacing={maxSpacing * 304.8:F0}mm <= 75mm)");
				}
			}
			catch
			{
			}
			if (item.LayoutRule == RebarLayoutRule.NumberWithSpacing && item.Quantity <= 4)
			{
				flag = true;
				Log($"  TagStirrups Filter: Skipped Extra Stirrup {item.Id} (Qty={item.Quantity})");
			}
			if (!flag)
			{
				list.Add(item);
			}
		}
		foreach (Rebar item2 in list)
		{
			try
			{
				if (item2.LayoutRule != RebarLayoutRule.NumberWithSpacing)
				{
					item2.SetPresentationMode(view_0, RebarPresentationMode.FirstLast);
				}
			}
			catch
			{
			}
		}
		list_0 = list;
		var source = (from rebar in list_0
			select new
			{
				Bar = rebar,
				X = sk8UKH9aTog(rebar, view_0)
			} into a
			orderby a.X
			select a).ToList();
		if (source.Any())
		{
			Log("Sorted Stirrup Xs: " + string.Join(", ", source.Select(anon => anon.X.ToString("F2"))));
			_ = boundingBoxXYZ_0.Min.X;
			_ = boundingBoxXYZ_0.Max.X;
			var list2 = source.ToList();
			List<object> list3 = new List<object>();
			double fDIPxZBi2jd = 1.0;
			foreach (var s in list2)
			{
				if (list3.Any((dynamic g) => Math.Abs((double)g.X - s.X) < fDIPxZBi2jd))
				{
					hashSet_0.Add(s.Bar.Id);
				}
				else
				{
					list3.Add(s);
				}
			}
			Log($"Found {list3.Count} distinct stirrup zones. (Original count: {list2.Count})");
			{
				foreach (dynamic item3 in list3)
				{
					if (!(hashSet_0.Contains(item3.Bar.Id) ? true : false))
					{
						double y = boundingBoxXYZ_0.Max.Y + nKXUKNhhVsN.StirrupTagOffsetY;
						XYZ xYZ = new XYZ(item3.X + nKXUKNhhVsN.StirrupTagOffsetX, y, 0.0);
						XYZ xYZ2 = new XYZ(item3.X, boundingBoxXYZ_0.Max.Y, 0);
						double num = 0.0;
						CreateTag(document_0, view_0, item3.Bar, nKXUKNhhVsN.StirrupTagType?.Id, xYZ, xYZ2, num, false);
						hashSet_0.Add(item3.Bar.Id);
					}
				}
				return;
			}
		}
		Log("No stirrups found after sorting (GetStirrupX).");
	}

	private bool nhSUKivo9UJ(Rebar rebar_0, View view_0, double double_0)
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

	private XYZ lN4UKegQcai(double double_0, double double_1, View view_0, bool bool_0)
	{
		double num = ((!bool_0) ? (0.0 - nKXUKNhhVsN.TagOffset) : nKXUKNhhVsN.TagOffset);
		XYZ xyz_ = new XYZ(double_0, double_1 + num, 0.0);
		return RLAUKMvPf4H(view_0, xyz_);
	}

	private bool CreateTag(Document doc, View view, Rebar bar, ElementId tagTypeId, XYZ headView, XYZ targetView, double shoulderX, bool addLeader = true)
	{
		if (!(tagTypeId == null))
		{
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
							if (reference == null)
							{
								continue;
							}
							break;
						}
					}
				}
				if (reference == null)
				{
					reference = new Reference(bar);
				}
				XYZ xYZ = RLAUKMvPf4H(view, headView);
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
					}
				}
				else
				{
					try
					{
						independentTag.HasLeader = true;
						doc.Regenerate();
						XYZ xyz_ = new XYZ(targetView.X, headView.Y, 0.0);
						XYZ pointEnd = RLAUKMvPf4H(view, targetView);
						XYZ elbowPosition = RLAUKMvPf4H(view, xyz_);
						independentTag.TagHeadPosition = xYZ;
						independentTag.LeaderEndCondition = LeaderEndCondition.Free;
						IList<Reference> taggedReferences = independentTag.GetTaggedReferences();
						if (taggedReferences != null && taggedReferences.Count > 0)
						{
							independentTag.SetLeaderEnd(taggedReferences[0], pointEnd);
							independentTag.SetLeaderElbow(taggedReferences[0], elbowPosition);
						}
					}
					catch (Exception ex)
					{
						Log("Leader Error: " + ex.Message);
					}
				}
				Log($"[TAG_DEBUG] ID={independentTag.Id} Head=({headView.X:F4}, {headView.Y:F4}, {headView.Z:F4}) ViewOrigin=({view.Origin.X:F4}, {view.Origin.Y:F4}, {view.Origin.Z:F4}) ViewRight=({view.RightDirection.X:F4})");
			}
			catch (Exception ex2)
			{
				Log("[ERROR] CreateTag Failed: " + ex2.Message + " \n " + ex2.StackTrace);
			}
			return independentTag != null;
		}
		Log("CreateTag Skipped: TagTypeId is null.");
		return false;
	}

	private string YvHUKlxF5xv(Rebar rebar_0, View view_0)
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

	private XYZ RLAUKMvPf4H(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private bool thQUK9e6UGD(Rebar rebar_0, View view_0, double double_0)
	{
		IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		if (centerlineCurves == null || centerlineCurves.Count == 0)
		{
			return false;
		}
		double num = 0.01;
		foreach (Curve item in centerlineCurves)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			XYZ xYZ = GKtUKmNBCsE(view_0, endPoint);
			XYZ xYZ2 = GKtUKmNBCsE(view_0, endPoint2);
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

	private double zr7UKxDuOQg(Rebar rebar_0, View view_0, double double_0)
	{
		IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		if (centerlineCurves != null)
		{
			foreach (Curve item in centerlineCurves)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				XYZ xYZ = GKtUKmNBCsE(view_0, endPoint);
				XYZ xYZ2 = GKtUKmNBCsE(view_0, endPoint2);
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
		return yX1UKsbHNRA(rebar_0, view_0);
	}

	private XYZ GKtUKmNBCsE(View view_0, XYZ xyz_0)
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

	private double X20UKjO0Z1Q(Rebar rebar_0)
	{
		try
		{
			if (rebar_0 == null)
			{
				return 0.0;
			}
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
			if (parameter == null || !parameter.HasValue)
			{
				return 0.0;
			}
			return parameter.AsDouble();
		}
		catch
		{
			return 0.0;
		}
	}

	internal static bool BY2w9Gww753kJThdIs8j()
	{
		return s0oVrSww10XEabYIjBGY == null;
	}
}
