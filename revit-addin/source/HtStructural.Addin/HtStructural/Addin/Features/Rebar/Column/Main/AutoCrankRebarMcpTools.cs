using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoCrankRebarMcpTools
{
	private static object fJrYAhwqoVGQdVdQh119;

	[McpToolAttribute("revit_auto_crank_selected_rebars", "Tu dong nhan thep (Auto Crank) cho cac thanh thep duoc truyen qua element_ids hoac dang duoc chon tren giao dien Revit. Ban can chon ca Thep va San/Dam de cong cu biet duong ranh gioi ha cote.", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId cua Rebar va San/Dam (tuy chon, neu trong se lay Selection)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}}}", RequiresTransaction = true)]
	public static void rkpLtfIJWdM(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		ICollection<ElementId> collection = new List<ElementId>();
		if (!(jobject_0?["element_ids"] is JArray { Count: >0 } jArray))
		{
			if (activeUIDocument?.Selection != null)
			{
				collection = activeUIDocument.Selection.GetElementIds();
			}
		}
		else
		{
			foreach (JToken item2 in jArray)
			{
				collection.Add(ElementIdCompat.KSInAEUoaV8(item2.Value<int>()));
			}
		}
		if (collection.Count != 0)
		{
			List<Rebar> list = new List<Rebar>();
			List<Element> list2 = new List<Element>();
			foreach (ElementId item3 in collection)
			{
				Element element = document_0.GetElement(item3);
				if (!(element is Rebar item))
				{
					if (element is Floor || (element is FamilyInstance && element.Category != null && element.Category.Id.bqynAg4Pog4() == -2001320L))
					{
						list2.Add(element);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				if (list2.Count == 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay San/Dam nao trong danh sach dang chon de lam co so tinh toan ha cote.";
					return;
				}
				int num = 0;
				List<string> list3 = new List<string>();
				View view_ = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0) ?? activeUIDocument?.ActiveView;
				foreach (Rebar item4 in list)
				{
					Tuple<bool, string> tuple = AutoCrankRebarHelper.ExlidMOqZoK(document_0, view_, item4, list2);
					if (!tuple.Item1)
					{
						if (!list3.Contains(tuple.Item2))
						{
							list3.Add(tuple.Item2);
						}
						continue;
					}
					num++;
					if (!string.IsNullOrEmpty(tuple.Item2) && tuple.Item2.Contains("NV:") && !list3.Contains(tuple.Item2))
					{
						list3.Add(tuple.Item2);
					}
				}
				if (num == 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = string.Join("\n", list3);
					return;
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["Message"] = $"Da nhan thep thanh cong {num}/{list.Count} thanh.";
				if (list3.Count > 0)
				{
					mcpToolResult_0.Data["Warnings"] = string.Join("\n", list3);
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong tim thay Rebar nao trong danh sach dang chon.";
			}
		}
		else
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Khong co doi tuong nao duoc chon. Vui long chon cac thanh thep can nhan va cac san/dam lam host.";
		}
	}

	internal static bool K6DijSwqkJNs4KLvB8mR()
	{
		return fJrYAhwqoVGQdVdQh119 == null;
	}
}
