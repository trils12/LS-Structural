using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

internal static class FoundationPileDesignImporter
{
	private sealed class NycIHdPt0RtcjUXjjAW2
	{
		[CompilerGenerated]
		private FoundationItemModel BU2Pt2AKU6J;

		[CompilerGenerated]
		private FoundationGroupModel? lH9PtfUXUnB;

		internal static object tFPW6l0aoTiypH2kaSaj;

		public FoundationItemModel Foundation
		{
			[CompilerGenerated]
			get
			{
				return BU2Pt2AKU6J;
			}
			[CompilerGenerated]
			set
			{
				BU2Pt2AKU6J = value;
			}
		}

		public FoundationGroupModel? Group
		{
			[CompilerGenerated]
			get
			{
				return lH9PtfUXUnB;
			}
			[CompilerGenerated]
			set
			{
				lH9PtfUXUnB = value;
			}
		}

		internal static bool j6gj1L0akFQAab8Ld3WN()
		{
			return tFPW6l0aoTiypH2kaSaj == null;
		}
	}

	internal struct FaIdQqPtIaZOEeacFmmL
	{
		public string Diameter;

		public double Spacing;
	}

	private static object flaOZkwKjJqeiIEELH4I;

	internal static bool jPDCmjsWUXb(Document document_0, FoundationSlabModel foundationSlabModel_0, string? htpilePath, ICollection<string>? filterMarks, out JObject jobject_0, out string string_0)
	{
		jobject_0 = new JObject { ["source"] = "htpile" };
		string_0 = string.Empty;
		if (document_0 == null || foundationSlabModel_0 == null)
		{
			string_0 = "Tai lieu Revit hoac mo hinh chi tiet mong khong hop le.";
			return false;
		}
		string text = sn1CmPDSRFo(document_0, htpilePath);
		if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
		{
			string_0 = ((!string.IsNullOrWhiteSpace(htpilePath)) ? ("Khong tim thay tep thiet ke mong coc: " + htpilePath) : "Khong tim thay tep .htpile/.etabspile trong thu muc du an va khong duoc truyen htpile_path.");
			return false;
		}
		PileSessionData iSAuGO9FfmR9ujnAgRp2;
		try
		{
			if (!DesignSettingsDatabase.OYS9YChnLCK(text))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(PileSessionData));
				using StreamReader textReader = new StreamReader(text, Encoding.UTF8);
				iSAuGO9FfmR9ujnAgRp2 = xmlSerializer.Deserialize(textReader) as PileSessionData;
			}
			else
			{
				iSAuGO9FfmR9ujnAgRp2 = DesignSettingsDatabase.d109Yld8Cy5(text);
			}
		}
		catch (Exception ex)
		{
			string_0 = "Loi doc du lieu .htpile/.etabspile: " + ex.Message;
			return false;
		}
		if (iSAuGO9FfmR9ujnAgRp2 == null || iSAuGO9FfmR9ujnAgRp2.ModelFoundations == null || iSAuGO9FfmR9ujnAgRp2.ModelFoundations.Count == 0)
		{
			string_0 = "Tep du lieu mong coc khong co danh sach dai mong da tinh toan (ModelFoundations rong).";
			return false;
		}
		List<NycIHdPt0RtcjUXjjAW2> list = eJYCmZ3JfcP(foundationSlabModel_0, filterMarks);
		if (list.Count != 0)
		{
			JArray jArray = new JArray();
			JArray jArray2 = new JArray();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (NycIHdPt0RtcjUXjjAW2 item in list)
			{
				FoundationItemModel foundation = item.Foundation;
				FoundationCheckResult foundationCheckResult = q2mCmRQ1ThE(foundation, iSAuGO9FfmR9ujnAgRp2.ModelFoundations, out string string_1);
				if (foundationCheckResult != null)
				{
					double double_ = Math.Max(0.3, foundation.Length / 1000.0);
					double double_2 = Math.Max(0.3, foundation.Width / 1000.0);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_ = rhfCmbvEC6Z(foundationCheckResult.RebarX, foundationCheckResult.AsX, double_2, "D14", 150.0, out var bool_);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_2 = rhfCmbvEC6Z(foundationCheckResult.RebarY, foundationCheckResult.AsY, double_, "D14", 150.0, out bool_);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_3 = rhfCmbvEC6Z(foundationCheckResult.RebarTopX, foundationCheckResult.AsTopX, double_2, "D12", 200.0, out var bool_2);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_4 = rhfCmbvEC6Z(foundationCheckResult.RebarTopY, foundationCheckResult.AsTopY, double_, "D12", 200.0, out var bool_3);
					bool flag;
					if (flag = bool_2 | bool_3)
					{
						num2++;
					}
					WC6CmhCuhDX(foundationSlabModel_0, item.Group, foundation, faIdQqPtIaZOEeacFmmL_, faIdQqPtIaZOEeacFmmL_2, faIdQqPtIaZOEeacFmmL_3, faIdQqPtIaZOEeacFmmL_4);
					string text2 = "revit";
					if ((foundation.DetectedPiles == null || foundation.DetectedPiles.Count == 0) && foundationCheckResult.FoundationLayout?.PileCoordinates != null && foundationCheckResult.FoundationLayout.PileCoordinates.Count > 0)
					{
						EAHCmQcbNwx(foundation, foundationCheckResult.FoundationLayout.PileCoordinates, iSAuGO9FfmR9ujnAgRp2.Pile?.Diameter ?? 300.0);
						num3++;
						text2 = "htpile_layout";
					}
					num++;
					jArray.Add(new JObject
					{
						["mark"] = foundation.Mark ?? string.Empty,
						["element_id"] = foundation.ElementId.HRlnAakAwKx(),
						["matched_label"] = foundationCheckResult.Label ?? foundationCheckResult.EtabsLabel ?? string.Empty,
						["match_method"] = string_1,
						["bottom_x"] = $"{faIdQqPtIaZOEeacFmmL_.Diameter}a{faIdQqPtIaZOEeacFmmL_.Spacing:F0}",
						["bottom_y"] = $"{faIdQqPtIaZOEeacFmmL_2.Diameter}a{faIdQqPtIaZOEeacFmmL_2.Spacing:F0}",
						["top_x"] = $"{faIdQqPtIaZOEeacFmmL_3.Diameter}a{faIdQqPtIaZOEeacFmmL_3.Spacing:F0}",
						["top_y"] = $"{faIdQqPtIaZOEeacFmmL_4.Diameter}a{faIdQqPtIaZOEeacFmmL_4.Spacing:F0}",
						["top_rebar_fallback"] = flag,
						["as_bot_x"] = Math.Round(foundationCheckResult.AsX, 2),
						["as_bot_y"] = Math.Round(foundationCheckResult.AsY, 2),
						["as_top_x"] = Math.Round(foundationCheckResult.AsTopX, 2),
						["as_top_y"] = Math.Round(foundationCheckResult.AsTopY, 2),
						["pile_count"] = foundation.DetectedPiles?.Count ?? foundationCheckResult.PileCount,
						["pile_source"] = text2
					});
				}
				else
				{
					jArray2.Add(foundation.Mark ?? foundation.ElementId.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
				}
			}
			jobject_0 = new JObject
			{
				["source"] = "htpile",
				["file_path"] = text,
				["total_targets"] = list.Count,
				["matched_count"] = num,
				["unmatched_count"] = jArray2.Count,
				["top_fallback_count"] = num2,
				["pile_fallback_count"] = num3,
				["items"] = jArray,
				["unmatched_marks"] = jArray2
			};
			if (num != 0)
			{
				return true;
			}
			string_0 = "Khong khop duoc dai mong nao giua Revit va tep " + Path.GetFileName(text) + ".";
			return false;
		}
		string_0 = "Khong tim thay dai mong nao trong FoundationSlabDetailModel phu hop dieu kien loc.";
		return false;
	}

	internal static bool cXNCmNVtLim(object object_1, FoundationSlabModel foundationSlabModel_0, ICollection<string>? filterMarks, out JObject jobject_0, out string string_0)
	{
		jobject_0 = new JObject { ["source"] = "htanalysis" };
		string_0 = string.Empty;
		if (object_1 == null || foundationSlabModel_0 == null)
		{
			string_0 = "Tai lieu Revit hoac mo hinh chi tiet mong khong hop le.";
			return false;
		}
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = HTAnalysisViewModel.ActiveInstance?.FoundationEngine;
		if (tJ0Ku2NvcgRpSI7lxVT2 == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count == 0)
		{
			string_0 = "Chua co du lieu thiet ke dai mong coc trong HT-Analysis (hay chay fem_foundation_auto_layout va fem_foundation_run_analysis truoc).";
			return false;
		}
		if (!tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => !string.IsNullOrWhiteSpace(c.RebarChosenBotX) || !string.IsNullOrWhiteSpace(c.RebarChosenBotY) || c.AsBotX > 0.01 || c.AsBotY > 0.01) && (tJ0Ku2NvcgRpSI7lxVT2.IsSolved || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => !(Math.Abs(c.Mxx) <= 0.01) || Math.Abs(c.Myy) > 0.01)))
		{
			FoundationDesignCalculator.rOPNqQQ7iZj(tJ0Ku2NvcgRpSI7lxVT2);
		}
		List<NycIHdPt0RtcjUXjjAW2> list = eJYCmZ3JfcP(foundationSlabModel_0, filterMarks);
		if (list.Count != 0)
		{
			JArray jArray = new JArray();
			JArray jArray2 = new JArray();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (NycIHdPt0RtcjUXjjAW2 item in list)
			{
				FoundationItemModel foundation = item.Foundation;
				HtPileCapModel htPileCapModel = UguCmJWKW09(foundation, tJ0Ku2NvcgRpSI7lxVT2.PileCaps, out string string_1);
				if (htPileCapModel != null)
				{
					double double_ = ((htPileCapModel.Width <= 0.1) ? Math.Max(0.3, foundation.Length / 1000.0) : htPileCapModel.Width);
					double double_2 = ((htPileCapModel.Length <= 0.1) ? Math.Max(0.3, foundation.Width / 1000.0) : htPileCapModel.Length);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_ = rhfCmbvEC6Z(htPileCapModel.RebarChosenBotX, htPileCapModel.AsBotX, double_, "D14", 150.0, out var bool_);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_2 = rhfCmbvEC6Z(htPileCapModel.RebarChosenBotY, htPileCapModel.AsBotY, double_2, "D14", 150.0, out var bool_2);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_3 = rhfCmbvEC6Z(htPileCapModel.RebarChosenTopX, htPileCapModel.AsTopX, double_, "D12", 200.0, out var bool_3);
					FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_4 = rhfCmbvEC6Z(htPileCapModel.RebarChosenTopY, htPileCapModel.AsTopY, double_2, "D12", 200.0, out var bool_4);
					bool flag;
					if (flag = bool_3 | bool_4)
					{
						num2++;
					}
					WC6CmhCuhDX(foundationSlabModel_0, item.Group, foundation, faIdQqPtIaZOEeacFmmL_, faIdQqPtIaZOEeacFmmL_2, faIdQqPtIaZOEeacFmmL_3, faIdQqPtIaZOEeacFmmL_4);
					string text = "revit";
					if ((foundation.DetectedPiles == null || foundation.DetectedPiles.Count == 0) && htPileCapModel.Piles != null && htPileCapModel.Piles.Count > 0)
					{
						WCxCm6beh7E(foundation, htPileCapModel);
						num3++;
						text = "htanalysis_piles";
					}
					num++;
					jArray.Add(new JObject
					{
						["mark"] = foundation.Mark ?? string.Empty,
						["element_id"] = foundation.ElementId.HRlnAakAwKx(),
						["matched_cap"] = htPileCapModel.Name ?? string.Empty,
						["match_method"] = string_1,
						["bottom_x"] = $"{faIdQqPtIaZOEeacFmmL_.Diameter}a{faIdQqPtIaZOEeacFmmL_.Spacing:F0}",
						["bottom_y"] = $"{faIdQqPtIaZOEeacFmmL_2.Diameter}a{faIdQqPtIaZOEeacFmmL_2.Spacing:F0}",
						["bottom_rebar_fallback"] = bool_ | bool_2,
						["top_x"] = $"{faIdQqPtIaZOEeacFmmL_3.Diameter}a{faIdQqPtIaZOEeacFmmL_3.Spacing:F0}",
						["top_y"] = $"{faIdQqPtIaZOEeacFmmL_4.Diameter}a{faIdQqPtIaZOEeacFmmL_4.Spacing:F0}",
						["top_rebar_fallback"] = flag,
						["top_rebar_note"] = ((!flag) ? string.Empty : "Moment am <= 0 hoac chua co thep lop tren, dung luoi cau tao D12a200."),
						["as_bot_x"] = Math.Round(htPileCapModel.AsBotX, 2),
						["as_bot_y"] = Math.Round(htPileCapModel.AsBotY, 2),
						["as_top_x"] = Math.Round(htPileCapModel.AsTopX, 2),
						["as_top_y"] = Math.Round(htPileCapModel.AsTopY, 2),
						["pile_count"] = foundation.DetectedPiles?.Count ?? htPileCapModel.PileCount,
						["pile_source"] = text
					});
				}
				else
				{
					jArray2.Add(foundation.Mark ?? foundation.ElementId.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
				}
			}
			jobject_0 = new JObject
			{
				["source"] = "htanalysis",
				["is_solved"] = tJ0Ku2NvcgRpSI7lxVT2.IsSolved,
				["total_targets"] = list.Count,
				["matched_count"] = num,
				["unmatched_count"] = jArray2.Count,
				["top_fallback_count"] = num2,
				["pile_fallback_count"] = num3,
				["items"] = jArray,
				["unmatched_marks"] = jArray2
			};
			if (num != 0)
			{
				return true;
			}
			string_0 = "Khong khop duoc dai mong nao giua Revit va mo hinh HT-Analysis.";
			return false;
		}
		string_0 = "Khong tim thay dai mong nao trong FoundationSlabDetailModel phu hop dieu kien loc.";
		return false;
	}

	internal static int jlPCmcFnVH5(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationGroupModel foundationGroupModel_0, string? diameterOverride = null, double double_0 = 150.0, double double_1 = 250.0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || foundationGroupModel_0 == null)
		{
			return 0;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count != 0)
		{
			double num = ((!(double_0 < 50.0)) ? Math.Round(double_0, 0) : 150.0);
			double num2 = ((double_1 < 0.0) ? 250.0 : Math.Round(double_1, 0));
			string text = j7lCm3rfKKH(efj1Pjn2Mp6NNsuaeNp6_0, foundationGroupModel_0, diameterOverride);
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			foreach (FoundationPileInfo detectedPile in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				if (detectedPile != null)
				{
					double num7 = Math.Max(100.0, (detectedPile.WidthXMm <= 0.0) ? 150.0 : (detectedPile.WidthXMm * 0.5));
					double num8 = Math.Max(100.0, (detectedPile.WidthYMm <= 0.0) ? 150.0 : (detectedPile.WidthYMm * 0.5));
					num3 = Math.Min(num3, detectedPile.CenterXMm - num7);
					num4 = Math.Max(num4, detectedPile.CenterXMm + num7);
					num5 = Math.Min(num5, detectedPile.CenterYMm - num8);
					num6 = Math.Max(num6, detectedPile.CenterYMm + num8);
				}
			}
			if (num3 <= num4 && num5 <= num6)
			{
				double num9 = ((efj1Pjn2Mp6NNsuaeNp6_0.Length <= 100.0) ? 2000.0 : efj1Pjn2Mp6NNsuaeNp6_0.Length);
				double num10 = ((efj1Pjn2Mp6NNsuaeNp6_0.Width <= 100.0) ? 2000.0 : efj1Pjn2Mp6NNsuaeNp6_0.Width);
				double num11 = Math.Max(25.0, Math.Min((efj1Pjn2Mp6NNsuaeNp6_0.CoverSide <= 0.0) ? 50.0 : efj1Pjn2Mp6NNsuaeNp6_0.CoverSide, 100.0));
				double num12 = Math.Max(num11, num3 - num2);
				double num13 = Math.Min(num9 - num11, num4 + num2);
				double num14 = Math.Max(num11, num5 - num2);
				double num15 = Math.Min(num10 - num11, num6 + num2);
				double num16 = Math.Max(300.0, Math.Round(num13 - num12, 0));
				double num17 = Math.Max(300.0, Math.Round(num15 - num14, 0));
				string text2 = $"Vung coc ({efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count} coc)";
				AP6CmTLOx2m(foundationGroupModel_0.BottomReinforceList);
				if (efj1Pjn2Mp6NNsuaeNp6_0.BottomReinforceSettings == null)
				{
					efj1Pjn2Mp6NNsuaeNp6_0.BottomReinforceSettings = new List<FoundationReinforceZone>();
				}
				AP6CmTLOx2m(efj1Pjn2Mp6NNsuaeNp6_0.BottomReinforceSettings);
				FoundationReinforceZone foundationReinforceZone2 = new FoundationReinforceZone
				{
					IsEnabled = true,
					ZoneName = text2,
					ZoneLength = num16,
					ZoneWidth = num17,
					IsXEnabled = true,
					DiameterX = text,
					IsYEnabled = true,
					DiameterY = text,
					Spacing = num,
					Extend = num2
				};
				foundationGroupModel_0.BottomReinforceList.Add(foundationReinforceZone2);
				efj1Pjn2Mp6NNsuaeNp6_0.BottomReinforceSettings.Add(foundationReinforceZone2.vMknfdEeM6W());
				efj1Pjn2Mp6NNsuaeNp6_0.HasSettings = true;
				efj1Pjn2Mp6NNsuaeNp6_0.ReinforceInfo = $"{text2}: {text}a{num:F0} ({num16:F0}x{num17:F0})";
				return 1;
			}
			return 0;
		}
		return 0;
	}

	private static void AP6CmTLOx2m(ICollection<FoundationReinforceZone> icollection_0)
	{
		if (icollection_0 == null || icollection_0.Count == 0)
		{
			return;
		}
		foreach (FoundationReinforceZone item in icollection_0.Where((FoundationReinforceZone r) => r != null && !string.IsNullOrWhiteSpace(r.ZoneName) && (r.ZoneName.IndexOf("Vung coc", StringComparison.OrdinalIgnoreCase) >= 0 || r.ZoneName.IndexOf("Gia cuong dai coc", StringComparison.OrdinalIgnoreCase) >= 0)).ToList())
		{
			icollection_0.Remove(item);
		}
	}

	private static string j7lCm3rfKKH(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationGroupModel foundationGroupModel_0, string? diameterOverride)
	{
		if (!string.IsNullOrWhiteSpace(diameterOverride))
		{
			Match match = Regex.Match(diameterOverride, "(\\d+)");
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && result >= 6)
			{
				return $"D{result}";
			}
		}
		int num = 0;
		IEnumerable<FoundationRebarSetting> enumerable;
		if (efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings == null || efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings.Count <= 0)
		{
			IEnumerable<FoundationRebarSetting> bottomRebarList = foundationGroupModel_0.BottomRebarList;
			enumerable = bottomRebarList;
		}
		else
		{
			IEnumerable<FoundationRebarSetting> bottomRebarList = efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings;
			enumerable = bottomRebarList;
		}
		foreach (FoundationRebarSetting item in enumerable)
		{
			if (item != null)
			{
				int num2 = dNGCmGCweiA(item.Diameter, 0);
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		if (num >= 6)
		{
			return $"D{num}";
		}
		return "D16";
	}

	private static List<NycIHdPt0RtcjUXjjAW2> eJYCmZ3JfcP(FoundationSlabModel foundationSlabModel_0, ICollection<string>? filterMarks)
	{
		HashSet<string> hashSet = null;
		if (filterMarks != null && filterMarks.Count > 0)
		{
			hashSet = new HashSet<string>(from m in filterMarks
				where !string.IsNullOrWhiteSpace(m)
				select m.Trim(), StringComparer.OrdinalIgnoreCase);
			if (hashSet.Count == 0)
			{
				hashSet = null;
			}
		}
		List<NycIHdPt0RtcjUXjjAW2> list = new List<NycIHdPt0RtcjUXjjAW2>();
		HashSet<long> hashSet2 = new HashSet<long>();
		if (foundationSlabModel_0.FoundationGroups != null)
		{
			foreach (FoundationGroupModel foundationGroup in foundationSlabModel_0.FoundationGroups)
			{
				if (foundationGroup?.Foundations == null)
				{
					continue;
				}
				foreach (FoundationItemModel foundation in foundationGroup.Foundations)
				{
					if (foundation != null && (hashSet == null || hashSet.Contains((foundation.Mark ?? string.Empty).Trim())))
					{
						long num = foundation.ElementId.HRlnAakAwKx();
						if (num <= 0L || hashSet2.Add(num))
						{
							list.Add(new NycIHdPt0RtcjUXjjAW2
							{
								Foundation = foundation,
								Group = foundationGroup
							});
						}
					}
				}
			}
		}
		if (foundationSlabModel_0.FoundationList != null)
		{
			foreach (FoundationItemModel Q2FPtWfuI73 in foundationSlabModel_0.FoundationList)
			{
				if (Q2FPtWfuI73 == null || (hashSet != null && !hashSet.Contains((Q2FPtWfuI73.Mark ?? string.Empty).Trim())))
				{
					continue;
				}
				long num2 = Q2FPtWfuI73.ElementId.HRlnAakAwKx();
				if (num2 <= 0L || hashSet2.Add(num2))
				{
					FoundationGroupModel foundationGroupModel2 = foundationSlabModel_0.FoundationGroups?.FirstOrDefault((FoundationGroupModel g) => g?.Foundations != null && g.Foundations.Contains(Q2FPtWfuI73));
					list.Add(new NycIHdPt0RtcjUXjjAW2
					{
						Foundation = Q2FPtWfuI73,
						Group = foundationGroupModel2
					});
				}
			}
		}
		return list;
	}

	private static string sn1CmPDSRFo(Document document_0, string? explicitPath)
	{
		if (string.IsNullOrWhiteSpace(explicitPath))
		{
			try
			{
				string pathName = document_0.PathName;
				if (!string.IsNullOrWhiteSpace(pathName))
				{
					string directoryName = Path.GetDirectoryName(pathName);
					if (!string.IsNullOrEmpty(directoryName) && Directory.Exists(directoryName))
					{
						List<string> list = Directory.GetFiles(directoryName, "*.htpile").Concat(Directory.GetFiles(directoryName, "*.etabspile")).OrderByDescending(File.GetLastWriteTimeUtc)
							.ToList();
						if (list.Count > 0)
						{
							return list[0];
						}
					}
				}
			}
			catch
			{
			}
			return string.Empty;
		}
		return explicitPath.Trim();
	}

	private static FoundationCheckResult? q2mCmRQ1ThE(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, IList<FoundationCheckResult> ilist_0, out string string_0)
	{
		string_0 = string.Empty;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return null;
		}
		string bRjPt1jfCPE = (efj1Pjn2Mp6NNsuaeNp6_0.Mark ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(bRjPt1jfCPE))
		{
			FoundationCheckResult foundationCheckResult = ilist_0.FirstOrDefault((FoundationCheckResult c) => string.Equals((c.Label ?? string.Empty).Trim(), bRjPt1jfCPE, StringComparison.OrdinalIgnoreCase));
			if (foundationCheckResult != null)
			{
				string_0 = "mark_label";
				return foundationCheckResult;
			}
			FoundationCheckResult foundationCheckResult2 = ilist_0.FirstOrDefault((FoundationCheckResult c) => string.Equals((c.EtabsLabel ?? string.Empty).Trim(), bRjPt1jfCPE, StringComparison.OrdinalIgnoreCase));
			if (foundationCheckResult2 != null)
			{
				string_0 = "mark_etabs";
				return foundationCheckResult2;
			}
		}
		string N84Pt7o4bqT = efj1Pjn2Mp6NNsuaeNp6_0.DetectedColumns?.FirstOrDefault((FoundationColumnNeck c) => c != null && !c.IsWall && !string.IsNullOrWhiteSpace(c.Mark))?.Mark?.Trim();
		if (!string.IsNullOrEmpty(N84Pt7o4bqT))
		{
			FoundationCheckResult foundationCheckResult3 = ilist_0.FirstOrDefault((FoundationCheckResult c) => string.Equals((c.EtabsLabel ?? string.Empty).Trim(), N84Pt7o4bqT, StringComparison.OrdinalIgnoreCase));
			if (foundationCheckResult3 != null)
			{
				string_0 = "column_mark";
				return foundationCheckResult3;
			}
		}
		if (dy2CmD2eB75(efj1Pjn2Mp6NNsuaeNp6_0, out var double_, out var double_2))
		{
			FoundationCheckResult foundationCheckResult4 = null;
			double num = 0.75;
			foreach (FoundationCheckResult item in ilist_0)
			{
				double num2 = item.X + item.FoundationOffsetX + item.UserOffsetX;
				double num3 = item.Y + item.FoundationOffsetY + item.UserOffsetY;
				double val = Math.Sqrt(Math.Pow(double_ - num2, 2.0) + Math.Pow(double_2 - num3, 2.0));
				double val2 = Math.Sqrt(Math.Pow(double_ - item.X, 2.0) + Math.Pow(double_2 - item.Y, 2.0));
				double num4 = Math.Min(val, val2);
				if (num4 <= num)
				{
					num = num4;
					foundationCheckResult4 = item;
				}
			}
			if (foundationCheckResult4 != null)
			{
				string_0 = $"coord_{num:F2}m";
				return foundationCheckResult4;
			}
		}
		return null;
	}

	private static HtPileCapModel? UguCmJWKW09(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, IList<HtPileCapModel> ilist_0, out string string_0)
	{
		string_0 = string.Empty;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return null;
		}
		string U5WPtgZRgjy = (efj1Pjn2Mp6NNsuaeNp6_0.Mark ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(U5WPtgZRgjy))
		{
			HtPileCapModel htPileCapModel = ilist_0.FirstOrDefault((HtPileCapModel c) => string.Equals((c.Name ?? string.Empty).Trim(), U5WPtgZRgjy, StringComparison.OrdinalIgnoreCase));
			if (htPileCapModel != null)
			{
				string_0 = "mark_name";
				return htPileCapModel;
			}
		}
		string JOFPtavYYAp = efj1Pjn2Mp6NNsuaeNp6_0.DetectedColumns?.FirstOrDefault((FoundationColumnNeck c) => c != null && !c.IsWall && !string.IsNullOrWhiteSpace(c.Mark))?.Mark?.Trim();
		if (!string.IsNullOrEmpty(JOFPtavYYAp))
		{
			HtPileCapModel htPileCapModel2 = ilist_0.FirstOrDefault((HtPileCapModel c) => string.Equals((c.ColumnName ?? string.Empty).Trim(), JOFPtavYYAp, StringComparison.OrdinalIgnoreCase));
			if (htPileCapModel2 != null)
			{
				string_0 = "column_name";
				return htPileCapModel2;
			}
		}
		if (dy2CmD2eB75(efj1Pjn2Mp6NNsuaeNp6_0, out var double_, out var double_2))
		{
			HtPileCapModel htPileCapModel3 = null;
			double num = 0.75;
			foreach (HtPileCapModel item in ilist_0)
			{
				double num2 = Math.Sqrt(Math.Pow(double_ - item.Cx, 2.0) + Math.Pow(double_2 - item.Cy, 2.0));
				if (num2 <= num)
				{
					num = num2;
					htPileCapModel3 = item;
				}
			}
			if (htPileCapModel3 != null)
			{
				string_0 = $"coord_{num:F2}m";
				return htPileCapModel3;
			}
		}
		return null;
	}

	private static bool dy2CmD2eB75(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement != null && efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.IsValidObject)
		{
			BoundingBoxXYZ boundingBoxXYZ = efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double_0 = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5 * 0.3048;
				double_1 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5 * 0.3048;
				return true;
			}
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint != null)
		{
			double_0 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X * 0.3048 + efj1Pjn2Mp6NNsuaeNp6_0.Length * 0.5 / 1000.0;
			double_1 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y * 0.3048 + efj1Pjn2Mp6NNsuaeNp6_0.Width * 0.5 / 1000.0;
			return true;
		}
		return false;
	}

	private static FaIdQqPtIaZOEeacFmmL rhfCmbvEC6Z(string? rebarText, double double_0, double double_1, string string_0, double double_2, out bool bool_0)
	{
		bool_0 = false;
		if (!j8SCmvN8OqW(rebarText, out var faIdQqPtIaZOEeacFmmL_))
		{
			if (double_0 <= 0.01 || !j8SCmvN8OqW(RvQCmBfEli9(double_0 / Math.Max(0.3, double_1)), out var faIdQqPtIaZOEeacFmmL_2))
			{
				bool_0 = true;
				return new FaIdQqPtIaZOEeacFmmL
				{
					Diameter = string_0,
					Spacing = double_2
				};
			}
			return faIdQqPtIaZOEeacFmmL_2;
		}
		return faIdQqPtIaZOEeacFmmL_;
	}

	private static bool j8SCmvN8OqW(string? string_0, out FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_0)
	{
		faIdQqPtIaZOEeacFmmL_0 = default;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Match match = Regex.Match(string_0.Trim(), "(?:d|D|φ|Φ|ø|Ø|phi)\\s*(\\d+)\\s*(?:@|a|A|/)\\s*(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || !double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) || result < 6 || !(result2 >= 50.0))
		{
			return false;
		}
		faIdQqPtIaZOEeacFmmL_0 = new FaIdQqPtIaZOEeacFmmL
		{
			Diameter = $"D{result}",
			Spacing = Math.Round(result2, 0)
		};
		return true;
	}

	private static string RvQCmBfEli9(double double_0)
	{
		if (double_0 > 5.5)
		{
			if (double_0 > 7.8)
			{
				if (double_0 > 10.5)
				{
					if (double_0 > 14.0)
					{
						if (double_0 > 18.0)
						{
							if (double_0 > 23.0)
							{
								return "D25a150";
							}
							return "D22a150";
						}
						return "D20a150";
					}
					return "D18a150";
				}
				return "D16a150";
			}
			return "D14a150";
		}
		return "D12a150";
	}

	private static int dNGCmGCweiA(string? string_0, int int_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return int_0;
		}
		Match match = Regex.Match(string_0, "(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return int_0;
		}
		return result;
	}

	private static void WC6CmhCuhDX(FoundationSlabModel foundationSlabModel_0, FoundationGroupModel? group, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_0, FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_1, FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_2, FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_3)
	{
		double double_ = Math.Max(100.0, Math.Round(efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop - foundationSlabModel_0.CoverBottom, 0));
		if (efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings == null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings = new List<FoundationRebarSetting>();
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.TopRebarSettings == null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.TopRebarSettings = new List<FoundationRebarSetting>();
		}
		HA1CmwwNOto(efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings, FoundationRebarLayer.Bottom, "X", faIdQqPtIaZOEeacFmmL_0, double_);
		HA1CmwwNOto(efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings, FoundationRebarLayer.Bottom, "Y", faIdQqPtIaZOEeacFmmL_1, double_);
		HA1CmwwNOto(efj1Pjn2Mp6NNsuaeNp6_0.TopRebarSettings, FoundationRebarLayer.Top, "X", faIdQqPtIaZOEeacFmmL_2, double_);
		HA1CmwwNOto(efj1Pjn2Mp6NNsuaeNp6_0.TopRebarSettings, FoundationRebarLayer.Top, "Y", faIdQqPtIaZOEeacFmmL_3, double_);
		efj1Pjn2Mp6NNsuaeNp6_0.HasSettings = true;
		efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarInfo = $"X: {faIdQqPtIaZOEeacFmmL_0.Diameter}a{faIdQqPtIaZOEeacFmmL_0.Spacing:F0}\nY: {faIdQqPtIaZOEeacFmmL_1.Diameter}a{faIdQqPtIaZOEeacFmmL_1.Spacing:F0}";
		efj1Pjn2Mp6NNsuaeNp6_0.TopRebarInfo = $"X: {faIdQqPtIaZOEeacFmmL_2.Diameter}a{faIdQqPtIaZOEeacFmmL_2.Spacing:F0}\nY: {faIdQqPtIaZOEeacFmmL_3.Diameter}a{faIdQqPtIaZOEeacFmmL_3.Spacing:F0}";
		if (group != null)
		{
			HA1CmwwNOto(group.BottomRebarList, FoundationRebarLayer.Bottom, "X", faIdQqPtIaZOEeacFmmL_0, double_);
			HA1CmwwNOto(group.BottomRebarList, FoundationRebarLayer.Bottom, "Y", faIdQqPtIaZOEeacFmmL_1, double_);
			HA1CmwwNOto(group.TopRebarList, FoundationRebarLayer.Top, "X", faIdQqPtIaZOEeacFmmL_2, double_);
			HA1CmwwNOto(group.TopRebarList, FoundationRebarLayer.Top, "Y", faIdQqPtIaZOEeacFmmL_3, double_);
		}
		if (foundationSlabModel_0.SelectedFoundation == efj1Pjn2Mp6NNsuaeNp6_0 || foundationSlabModel_0.FoundationGroups == null || foundationSlabModel_0.FoundationGroups.Count <= 1 || (group != null && foundationSlabModel_0.FoundationGroups.IndexOf(group) == 0))
		{
			HA1CmwwNOto(foundationSlabModel_0.BottomRebarList, FoundationRebarLayer.Bottom, "X", faIdQqPtIaZOEeacFmmL_0, double_);
			HA1CmwwNOto(foundationSlabModel_0.BottomRebarList, FoundationRebarLayer.Bottom, "Y", faIdQqPtIaZOEeacFmmL_1, double_);
			HA1CmwwNOto(foundationSlabModel_0.TopRebarList, FoundationRebarLayer.Top, "X", faIdQqPtIaZOEeacFmmL_2, double_);
			HA1CmwwNOto(foundationSlabModel_0.TopRebarList, FoundationRebarLayer.Top, "Y", faIdQqPtIaZOEeacFmmL_3, double_);
		}
	}

	private static void HA1CmwwNOto(ICollection<FoundationRebarSetting> icollection_0, FoundationRebarLayer foundationRebarLayer_0, string string_0, FaIdQqPtIaZOEeacFmmL faIdQqPtIaZOEeacFmmL_0, double double_0)
	{
		if (icollection_0 != null)
		{
			FoundationRebarSetting foundationRebarSetting2 = icollection_0.FirstOrDefault((FoundationRebarSetting x) => x != null && string.Equals(x.Direction, string_0, StringComparison.OrdinalIgnoreCase));
			if (foundationRebarSetting2 == null)
			{
				foundationRebarSetting2 = new FoundationRebarSetting
				{
					Layer = foundationRebarLayer_0,
					Direction = string_0,
					IsEnabled = true,
					BendEnabled = true,
					BendLength = double_0
				};
				icollection_0.Add(foundationRebarSetting2);
			}
			foundationRebarSetting2.Layer = foundationRebarLayer_0;
			foundationRebarSetting2.IsEnabled = true;
			foundationRebarSetting2.Diameter = faIdQqPtIaZOEeacFmmL_0.Diameter;
			foundationRebarSetting2.Spacing = faIdQqPtIaZOEeacFmmL_0.Spacing;
			if (!(foundationRebarSetting2.BendLength > 0.0))
			{
				foundationRebarSetting2.BendEnabled = true;
				foundationRebarSetting2.BendLength = double_0;
			}
		}
	}

	private static void EAHCmQcbNwx(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, IList<(double, double)> pileCoordsM, double double_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles == null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles = new List<FoundationPileInfo>();
		}
		double num;
		if (double_0 <= 20.0)
		{
			num = ((double_0 <= 0.1) ? 300.0 : (double_0 * 1000.0));
		}
		else
		{
			num = double_0;
		}
		double num2 = ((efj1Pjn2Mp6NNsuaeNp6_0.Length <= 0.0) ? 0.0 : (efj1Pjn2Mp6NNsuaeNp6_0.Length * 0.5));
		double num3 = ((efj1Pjn2Mp6NNsuaeNp6_0.Width <= 0.0) ? 0.0 : (efj1Pjn2Mp6NNsuaeNp6_0.Width * 0.5));
		int num4 = 1;
		foreach (var item in pileCoordsM)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Add(new FoundationPileInfo
			{
				Mark = $"P{num4++}",
				CenterXMm = Math.Round(num2 + item.Item1 * 1000.0, 1),
				CenterYMm = Math.Round(num3 + item.Item2 * 1000.0, 1),
				WidthXMm = num,
				WidthYMm = num,
				IsCircular = true
			});
		}
	}

	private static void WCxCm6beh7E(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, HtPileCapModel htPileCapModel_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles == null)
		{
			efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles = new List<FoundationPileInfo>();
		}
		double num = ((efj1Pjn2Mp6NNsuaeNp6_0.BasePoint == null) ? (htPileCapModel_0.Cx * 1000.0 - efj1Pjn2Mp6NNsuaeNp6_0.Length * 0.5) : (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X * 304.8));
		double num2 = ((efj1Pjn2Mp6NNsuaeNp6_0.BasePoint != null) ? (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y * 304.8) : (htPileCapModel_0.Cy * 1000.0 - efj1Pjn2Mp6NNsuaeNp6_0.Width * 0.5));
		int num3 = 1;
		foreach (HtPileModel pile in htPileCapModel_0.Piles)
		{
			if (pile != null)
			{
				double num4;
				if (pile.Diameter <= 10.0)
				{
					num4 = ((pile.Diameter > 0.05) ? (pile.Diameter * 1000.0) : 300.0);
				}
				else
				{
					num4 = pile.Diameter;
				}
				efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Add(new FoundationPileInfo
				{
					Mark = $"P{num3++}",
					CenterXMm = Math.Round(pile.X * 1000.0 - num, 1),
					CenterYMm = Math.Round(pile.Y * 1000.0 - num2, 1),
					WidthXMm = num4,
					WidthYMm = num4,
					IsCircular = string.Equals(htPileCapModel_0.PileShape, "Round", StringComparison.OrdinalIgnoreCase)
				});
			}
		}
	}

	internal static bool RyrdjxwKNsb0E1X2hpJ9()
	{
		return flaOZkwKjJqeiIEELH4I == null;
	}
}
