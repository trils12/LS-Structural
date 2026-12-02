using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

public static class RevitToCadBundleBuilder
{
	private static object rlW8T3Qjd6J1da48UJe9;

	public static BridgeBundleResult HycerZgFxEW(Document document_0, UIDocument uidocument_0, BridgeExportOptions bridgeExportOptions_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("doc");
		}
		if (bridgeExportOptions_0 == null)
		{
			bridgeExportOptions_0 = new BridgeExportOptions();
		}
		List<string> list = new List<string>();
		BridgeDocumentContext bridgeDocumentContext = BridgeDocumentContext.Create(document_0);
		ISet<long> set = null;
		bool flag = false;
		if (bridgeExportOptions_0.Scope == BridgeScopeMode.Selection)
		{
			set = new HashSet<long>();
			if (bridgeExportOptions_0.PreselectedElementIds == null || bridgeExportOptions_0.PreselectedElementIds.Count <= 0)
			{
				if (uidocument_0 != null && uidocument_0.Selection != null)
				{
					ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
					if (elementIds != null)
					{
						foreach (ElementId item in elementIds)
						{
							long num = item.HRlnAakAwKx();
							if (num > 0L)
							{
								set.Add(num);
							}
						}
					}
				}
			}
			else
			{
				for (int i = 0; i < bridgeExportOptions_0.PreselectedElementIds.Count; i++)
				{
					long num2 = bridgeExportOptions_0.PreselectedElementIds[i];
					if (num2 > 0L)
					{
						set.Add(num2);
					}
				}
			}
			if (set.Count == 0)
			{
				list.Add("Chế độ 'Đang chọn' chưa có cấu kiện 3D nào được chọn.");
				flag = true;
			}
		}
		else if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && (bridgeExportOptions_0.SelectedLevelIds == null || bridgeExportOptions_0.SelectedLevelIds.Count == 0))
		{
			list.Add("Chế độ 'Theo tầng' chưa có tầng nào được tích chọn.");
			flag = true;
		}
		bool includeBim3DFrame = bridgeExportOptions_0.IncludeBim3DFrame;
		List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list3 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list4 = null;
		List<Dictionary<string, object>> list5 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list6 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list7 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list8 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list9 = new List<Dictionary<string, object>>();
		List<Dictionary<string, object>> list10 = new List<Dictionary<string, object>>();
		Dictionary<string, object> dictionary = null;
		Dictionary<string, object> dictionary2 = null;
		Dictionary<string, object> dictionary3 = null;
		Dictionary<string, object> dictionary4 = null;
		int num3 = 0;
		if (!flag)
		{
			if (bridgeExportOptions_0.IncludeStructuralPlans | includeBim3DFrame)
			{
				try
				{
					list2 = StructuralPlanExtractor.NnPeGpmOciK(bridgeDocumentContext, bridgeExportOptions_0, set, list) ?? new List<Dictionary<string, object>>();
					if (bridgeExportOptions_0.IncludeStructuralPlans)
					{
						list3 = list2;
					}
					if (includeBim3DFrame)
					{
						list4 = list2;
					}
				}
				catch (Exception ex)
				{
					list.Add("Lỗi trích xuất mặt bằng kết cấu: " + ex.Message);
				}
			}
			if (bridgeExportOptions_0.IncludeBeamDetails | includeBim3DFrame)
			{
				try
				{
					list5 = BeamDetailExtractor.Xrpeh5Cxhha(bridgeDocumentContext, bridgeExportOptions_0, set, list) ?? new List<Dictionary<string, object>>();
					if (bridgeExportOptions_0.IncludeBeamDetails)
					{
						list8 = list5;
					}
				}
				catch (Exception ex2)
				{
					list.Add("Lỗi trích xuất dầm 3D: " + ex2.Message);
				}
			}
			if ((bridgeExportOptions_0.IncludeColumnDetails || bridgeExportOptions_0.IncludeFoundationDetails) | includeBim3DFrame)
			{
				try
				{
					list6 = ColumnDetailExtractor.UWwewgKugrC(bridgeDocumentContext, bridgeExportOptions_0, set, list) ?? new List<Dictionary<string, object>>();
					if (bridgeExportOptions_0.IncludeColumnDetails)
					{
						list9 = list6;
					}
				}
				catch (Exception ex3)
				{
					list.Add("Lỗi trích xuất cột 3D: " + ex3.Message);
				}
			}
			if ((bridgeExportOptions_0.IncludeFoundationDetails || bridgeExportOptions_0.IncludeFoundationPlan) | includeBim3DFrame)
			{
				try
				{
					BridgeExportOptions bridgeExportOptions_1 = s1oerPn04iQ(bridgeExportOptions_0, bridgeExportOptions_0.IncludeFoundationPlan | includeBim3DFrame);
					list7 = FoundationDetailExtractor.mQTeQQnfaKV(bridgeDocumentContext, bridgeExportOptions_1, set, list6, list, out var dictionary_) ?? new List<Dictionary<string, object>>();
					if (bridgeExportOptions_0.IncludeFoundationDetails)
					{
						list10 = list7;
					}
					if (bridgeExportOptions_0.IncludeFoundationPlan)
					{
						dictionary = dictionary_;
					}
					if (includeBim3DFrame)
					{
						dictionary2 = dictionary_;
					}
				}
				catch (Exception ex4)
				{
					list.Add("Lỗi trích xuất móng & cọc 3D: " + ex4.Message);
				}
			}
			if (includeBim3DFrame)
			{
				try
				{
					Dictionary<long, MemberDetailRef> idictionary_ = P0TerR5gKQP(list5, list6, list7);
					dictionary3 = Bim3DFrameExtractor.N7Ze6d0RI9N(bridgeDocumentContext, bridgeExportOptions_0, set, idictionary_, list);
					num3 = O9aerbb5YF0(dictionary3);
					if (num3 == 0 && list4 != null && list4.Count > 0)
					{
						num3 = list4.Count;
					}
					dictionary4 = new Dictionary<string, object>
					{
						["beams"] = list5,
						["columns"] = list6,
						["foundations"] = list7
					};
				}
				catch (Exception ex5)
				{
					list.Add("Lỗi trích xuất mô hình 3D cho cửa sổ HTBIM: " + ex5.Message);
				}
			}
		}
		string value;
		if (string.IsNullOrWhiteSpace(bridgeExportOptions_0.ProjectName))
		{
			value = ((!string.IsNullOrWhiteSpace(document_0.Title)) ? document_0.Title.Trim() : "RevitProject");
		}
		else
		{
			value = bridgeExportOptions_0.ProjectName.Trim();
		}
		double num4 = ((bridgeExportOptions_0.PlanScale <= 1.0) ? 100.0 : bridgeExportOptions_0.PlanScale);
		double num5 = ((bridgeExportOptions_0.ElevationScale <= 1.0) ? 50.0 : bridgeExportOptions_0.ElevationScale);
		double num6 = ((bridgeExportOptions_0.SectionScale <= 1.0) ? 25.0 : bridgeExportOptions_0.SectionScale);
		Dictionary<string, object> value2 = new Dictionary<string, object>
		{
			["paper"] = bridgeExportOptions_0.SheetPaper.ToString(),
			["targetMode"] = "ModelSpace",
			["rebarMode"] = bridgeExportOptions_0.RebarMode.ToString(),
			["planScale"] = num4,
			["elevationScale"] = num5,
			["sectionScale"] = num6,
			["sheetScale"] = num5,
			["concreteGrade"] = ((!string.IsNullOrWhiteSpace(bridgeExportOptions_0.ConcreteGrade)) ? bridgeExportOptions_0.ConcreteGrade.Trim() : "B25"),
			["mainSteelGrade"] = ((!string.IsNullOrWhiteSpace(bridgeExportOptions_0.MainSteelGrade)) ? bridgeExportOptions_0.MainSteelGrade.Trim() : "CB400-V"),
			["stirrupSteelGrade"] = ((!string.IsNullOrWhiteSpace(bridgeExportOptions_0.StirrupSteelGrade)) ? bridgeExportOptions_0.StirrupSteelGrade.Trim() : "CB300-V"),
			["openBimStudio"] = includeBim3DFrame,
			["drawBim3DInModelSpace"] = false,
			["includeBim3DFrame"] = includeBim3DFrame,
			["includeBim3DGridsAndTags"] = bridgeExportOptions_0.IncludeBim3DGridsAndTags,
			["includeStructuralPlans"] = bridgeExportOptions_0.IncludeStructuralPlans,
			["includeFoundationPlan"] = bridgeExportOptions_0.IncludeFoundationPlan,
			["includeBeamDetails"] = bridgeExportOptions_0.IncludeBeamDetails,
			["includeColumnDetails"] = bridgeExportOptions_0.IncludeColumnDetails,
			["includeFoundationDetails"] = bridgeExportOptions_0.IncludeFoundationDetails,
			["includeCombinedSchedule"] = bridgeExportOptions_0.IncludeCombinedSchedule,
			["origin"] = new List<object> { bridgeExportOptions_0.OriginXMm, bridgeExportOptions_0.OriginYMm }
		};
		Dictionary<string, object> bundle = new Dictionary<string, object>
		{
			["format"] = "HtStructural.RevitCadBundle",
			["version"] = 1,
			["projectName"] = value,
			["savedAt"] = DateTime.UtcNow.ToString("o"),
			["options"] = value2,
			["grids"] = bridgeDocumentContext.u4YeG2jm050(),
			["levels"] = bridgeDocumentContext.zhCeGfqoBAx(),
			["structuralPlans"] = list3,
			["foundationPlan"] = dictionary,
			["studioPlans"] = ((!includeBim3DFrame) ? null : list4),
			["studioFoundationPlan"] = ((!includeBim3DFrame) ? null : dictionary2),
			["beams"] = list8,
			["columns"] = list9,
			["foundations"] = list10,
			["bim3d"] = ((!includeBim3DFrame) ? null : dictionary3),
			["bimCatalog"] = (includeBim3DFrame ? dictionary4 : null)
		};
		return new BridgeBundleResult
		{
			Bundle = bundle,
			PlanCount = list3.Count + ((dictionary != null) ? 1 : 0),
			BeamCount = list8.Count,
			ColumnCount = list9.Count,
			FoundationCount = list10.Count,
			Bim3DElementCount = num3,
			Warnings = list
		};
	}

	private static BridgeExportOptions s1oerPn04iQ(BridgeExportOptions bridgeExportOptions_0, bool bool_0)
	{
		return new BridgeExportOptions
		{
			Scope = bridgeExportOptions_0.Scope,
			SelectedLevelIds = ((bridgeExportOptions_0.SelectedLevelIds == null) ? new List<long>() : new List<long>(bridgeExportOptions_0.SelectedLevelIds)),
			PreselectedElementIds = ((bridgeExportOptions_0.PreselectedElementIds == null) ? new List<long>() : new List<long>(bridgeExportOptions_0.PreselectedElementIds)),
			RebarMode = bridgeExportOptions_0.RebarMode,
			IncludeStructuralPlans = bridgeExportOptions_0.IncludeStructuralPlans,
			IncludeFoundationPlan = bool_0,
			IncludeBeamDetails = bridgeExportOptions_0.IncludeBeamDetails,
			IncludeColumnDetails = bridgeExportOptions_0.IncludeColumnDetails,
			IncludeFoundationDetails = bridgeExportOptions_0.IncludeFoundationDetails,
			IncludeCombinedSchedule = bridgeExportOptions_0.IncludeCombinedSchedule,
			IncludeBim3DFrame = bridgeExportOptions_0.IncludeBim3DFrame,
			IncludeBim3DGridsAndTags = bridgeExportOptions_0.IncludeBim3DGridsAndTags,
			SheetPaper = bridgeExportOptions_0.SheetPaper,
			PlanScale = bridgeExportOptions_0.PlanScale,
			ElevationScale = bridgeExportOptions_0.ElevationScale,
			SectionScale = bridgeExportOptions_0.SectionScale,
			ConcreteGrade = bridgeExportOptions_0.ConcreteGrade,
			MainSteelGrade = bridgeExportOptions_0.MainSteelGrade,
			StirrupSteelGrade = bridgeExportOptions_0.StirrupSteelGrade,
			ProjectName = bridgeExportOptions_0.ProjectName,
			OriginXMm = bridgeExportOptions_0.OriginXMm,
			OriginYMm = bridgeExportOptions_0.OriginYMm
		};
	}

	private static Dictionary<long, MemberDetailRef> P0TerR5gKQP(IList<Dictionary<string, object>> ilist_0, IList<Dictionary<string, object>> ilist_1, IList<Dictionary<string, object>> ilist_2)
	{
		Dictionary<long, MemberDetailRef> dictionary = new Dictionary<long, MemberDetailRef>();
		KxcerJyHrFR(dictionary, ilist_0, "BEAM", bool_0: true);
		KxcerJyHrFR(dictionary, ilist_1, "COLUMN", bool_0: true);
		if (ilist_2 != null)
		{
			for (int i = 0; i < ilist_2.Count; i++)
			{
				Dictionary<string, object> dictionary2 = ilist_2[i];
				if (dictionary2 != null && !string.Equals(gu5ervI6nhq(dictionary2, "kind"), "Pile", StringComparison.OrdinalIgnoreCase))
				{
					evEerD1joKZ(dictionary, dictionary2, "FOUNDATION", bool_0: true);
				}
			}
			for (int j = 0; j < ilist_2.Count; j++)
			{
				Dictionary<string, object> dictionary3 = ilist_2[j];
				if (dictionary3 != null && string.Equals(gu5ervI6nhq(dictionary3, "kind"), "Pile", StringComparison.OrdinalIgnoreCase))
				{
					evEerD1joKZ(dictionary, dictionary3, "FOUNDATION", bool_0: false);
				}
			}
		}
		return dictionary;
	}

	private static void KxcerJyHrFR(Dictionary<long, MemberDetailRef> dictionary_0, IList<Dictionary<string, object>> ilist_0, string string_0, bool bool_0)
	{
		if (ilist_0 != null)
		{
			for (int i = 0; i < ilist_0.Count; i++)
			{
				evEerD1joKZ(dictionary_0, ilist_0[i], string_0, bool_0);
			}
		}
	}

	private static void evEerD1joKZ(Dictionary<long, MemberDetailRef> dictionary_0, Dictionary<string, object> dictionary_1, string string_0, bool bool_0)
	{
		if (dictionary_1 == null)
		{
			return;
		}
		string text = gu5ervI6nhq(dictionary_1, "id");
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string text2 = gu5ervI6nhq(dictionary_1, "mark");
		if (!pcverBQADxs(dictionary_1, "sourceRevitIds", out var object_) || object_ == null || !(object_ is IEnumerable enumerable) || object_ is string)
		{
			return;
		}
		MemberDetailRef value = new MemberDetailRef
		{
			DetailKind = string_0,
			MemberId = text,
			Mark = (text2 ?? "")
		};
		foreach (object item in enumerable)
		{
			if (HR8erGO5ImY(item, out var long_) && long_ > 0L && (bool_0 || !dictionary_0.ContainsKey(long_)))
			{
				dictionary_0[long_] = value;
			}
		}
	}

	private static int O9aerbb5YF0(Dictionary<string, object> dictionary_0)
	{
		if (dictionary_0 != null)
		{
			if (!pcverBQADxs(dictionary_0, "elements", out var object_) || !(object_ is ICollection collection))
			{
				if (!pcverBQADxs(dictionary_0, "elementCount", out var object_2) || object_2 == null || !double.TryParse(Convert.ToString(object_2, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return 0;
				}
				return Math.Max(0, (int)Math.Round(result));
			}
			return collection.Count;
		}
		return 0;
	}

	private static string gu5ervI6nhq(Dictionary<string, object> dictionary_0, string string_0)
	{
		if (!pcverBQADxs(dictionary_0, string_0, out var object_) || object_ == null)
		{
			return "";
		}
		return Convert.ToString(object_, CultureInfo.InvariantCulture) ?? "";
	}

	private static bool pcverBQADxs(Dictionary<string, object> dictionary_0, string string_0, out object object_1)
	{
		object_1 = null;
		if (dictionary_0 == null || string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		if (!dictionary_0.TryGetValue(string_0, out object_1))
		{
			foreach (KeyValuePair<string, object> item in dictionary_0)
			{
				if (string.Equals(item.Key, string_0, StringComparison.OrdinalIgnoreCase))
				{
					object_1 = item.Value;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static bool HR8erGO5ImY(object object_1, out long long_0)
	{
		long_0 = 0L;
		if (object_1 != null)
		{
			if (object_1 is long)
			{
				long_0 = (long)object_1;
				return true;
			}
			if (object_1 is int)
			{
				long_0 = (int)object_1;
				return true;
			}
			if (object_1 is double)
			{
				long_0 = (long)Math.Round((double)object_1);
				return true;
			}
			return long.TryParse(Convert.ToString(object_1, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out long_0);
		}
		return false;
	}

	internal static bool YeBcFRQjpxmn6yEISueq()
	{
		return rlW8T3Qjd6J1da48UJe9 == null;
	}
}
