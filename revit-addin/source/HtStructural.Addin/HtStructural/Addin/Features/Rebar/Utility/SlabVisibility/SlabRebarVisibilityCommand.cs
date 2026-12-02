using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Utility.SlabVisibility;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SlabRebarVisibility", Text = "Bật/Tắt thép sàn", Panel = "Rebar", Tooltip = "Bật tắt hiển thị thép sàn dựa trên Comment (Shift+Click để Toggle toàn bộ)")]
public class SlabRebarVisibilityCommand : IExternalCommand
{
	private static object JEu83iwRxe34X6EUppnM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Invalid comparison between Unknown and I4
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document VKJZtzd6o4W = activeUIDocument.Document;
			View B3RZzVMSdBh = VKJZtzd6o4W.ActiveView;
			if (B3RZzVMSdBh == null)
			{
				TaskDialog.Show("Loi", "Khong tim thay view dang mo.");
				return Result.Failed;
			}
			bool flag = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
			List<Rebar> list = new FilteredElementCollector(VKJZtzd6o4W).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
			{
				Element element2 = VKJZtzd6o4W.GetElement(r.GetHostId());
				if (element2 == null)
				{
					return false;
				}
				return element2 is Floor || (element2.Category != null && element2.Category.Id.bqynAg4Pog4() == -2001300);
			})
				.ToList();
			List<string> list2 = (from c in list.Select((Rebar r) =>
				{
					Parameter parameter2 = ((Element)r).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj2;
					if (parameter2 != null)
					{
						obj2 = parameter2.AsString();
						if (obj2 != null)
						{
							goto IL_0021;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "(Khong co Comment)";
					goto IL_0021;
					IL_0021:
					string text2 = (string)obj2;
					return kTrUREFGkTw((!string.IsNullOrWhiteSpace(text2)) ? text2 : "(Khong co Comment)");
				}).Distinct()
				orderby c
				select c).ToList();
			List<Rebar> list3 = new FilteredElementCollector(VKJZtzd6o4W, B3RZzVMSdBh.Id).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
			{
				Element element2 = VKJZtzd6o4W.GetElement(r.GetHostId());
				if (element2 == null)
				{
					return false;
				}
				return element2 is Floor || (element2.Category != null && element2.Category.Id.bqynAg4Pog4() == -2001300);
			})
				.ToList();
			if (list.Count != 0 || list3.Count != 0)
			{
				Dictionary<string, List<ElementId>> dictionary = new Dictionary<string, List<ElementId>>();
				foreach (string item in list2)
				{
					dictionary[item] = new List<ElementId>();
				}
				foreach (Rebar item2 in list)
				{
					Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj;
					if (parameter == null)
					{
						obj = null;
					}
					else
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_00d4;
						}
					}
					obj = "(Khong co Comment)";
					goto IL_00d4;
					IL_00d4:
					string text = (string)obj;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "(Khong co Comment)";
					}
					string key = kTrUREFGkTw(text);
					if (dictionary.ContainsKey(key))
					{
						dictionary[key].Add(item2.Id);
					}
				}
				Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
				foreach (KeyValuePair<string, List<ElementId>> item3 in dictionary)
				{
					bool value = false;
					foreach (ElementId item4 in item3.Value)
					{
						Element element = VKJZtzd6o4W.GetElement(item4);
						if (element != null && !element.IsHidden(B3RZzVMSdBh))
						{
							value = true;
							break;
						}
					}
					dictionary2[item3.Key] = value;
				}
				if (!flag)
				{
					new SlabRebarVisibilityWindow(VKJZtzd6o4W, B3RZzVMSdBh, dictionary, dictionary2).ShowDialog();
					return Result.Succeeded;
				}
				bool flag2 = !dictionary2.Values.Any((bool v) => v);
				using (Transaction transaction = new Transaction(VKJZtzd6o4W, "Quick Toggle Slab Rebar"))
				{
					transaction.Start();
					List<ElementId> list4 = list3.Select((Rebar r) => r.Id).ToList();
					if (flag2)
					{
						if (list4.Any())
						{
							B3RZzVMSdBh.UnhideElements(list4);
						}
					}
					else
					{
						List<ElementId> list5 = list4.Where((ElementId id) => VKJZtzd6o4W.GetElement(id).CanBeHidden(B3RZzVMSdBh)).ToList();
						if (list5.Any())
						{
							B3RZzVMSdBh.HideElements(list5);
						}
					}
					transaction.Commit();
				}
				return Result.Succeeded;
			}
			TaskDialog.Show("Thong bao", "Khong tim thay thep san (host la Floor/Foundation) trong du an.");
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	public static string kTrUREFGkTw(string? rawComment)
	{
		if (string.IsNullOrWhiteSpace(rawComment) || rawComment == "(Khong co Comment)")
		{
			return "(Khong co Comment)";
		}
		string text = rawComment.Trim();
		if (text.Equals("Lớp dưới U", StringComparison.OrdinalIgnoreCase))
		{
			return "Lớp dưới X";
		}
		if (text.Equals("Lớp dưới V", StringComparison.OrdinalIgnoreCase))
		{
			return "Lớp dưới Y";
		}
		if (text.Equals("Lớp trên U", StringComparison.OrdinalIgnoreCase))
		{
			return "Lớp trên X";
		}
		if (text.Equals("Lớp trên V", StringComparison.OrdinalIgnoreCase))
		{
			return "Lớp trên Y";
		}
		if (text.Equals("Mũ U", StringComparison.OrdinalIgnoreCase))
		{
			return "Mũ X";
		}
		if (!text.Equals("Mũ V", StringComparison.OrdinalIgnoreCase))
		{
			if (!text.EndsWith(" U", StringComparison.OrdinalIgnoreCase))
			{
				if (!text.EndsWith(" V", StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
				return text.Substring(0, text.Length - 2) + " Y";
			}
			return text.Substring(0, text.Length - 2) + " X";
		}
		return "Mũ Y";
	}

	internal static bool cn7oaPwRmIEOEimcM1gO()
	{
		return JEu83iwRxe34X6EUppnM == null;
	}
}
