using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Utility.RebarNumber;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarMcpTools
{
	internal static object jCHeX7wqrZRfv98To5vU;

	[McpToolAttribute("revit_create_rebar_from_curves", "Tao cot thep (Rebar) tu cac doan thang (danh sach Points) va Vector phap tuyen. He toa do Metric.", "{\"type\":\"object\",\"properties\":{\"hostId\":{\"type\":\"integer\"},\"barTypeId\":{\"type\":\"integer\"},\"norm_x\":{\"type\":\"number\"},\"norm_y\":{\"type\":\"number\"},\"norm_z\":{\"type\":\"number\"},\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}}},\"required\":[\"hostId\",\"barTypeId\",\"norm_x\",\"norm_y\",\"norm_z\",\"points\"]}", RequiresTransaction = true)]
	public static void xXGLdt2so45(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["hostId"].Value<int>();
			RebarBarType rebarBarType = null;
			if (jobject_0["barTypeId"] == null || jobject_0["barTypeId"].Value<int>() <= 0)
			{
				if (jobject_0["barTypeName"] != null)
				{
					string string_ = jobject_0["barTypeName"].Value<string>();
					rebarBarType = xq0LpiNUXuN(document_0, string_);
				}
			}
			else
			{
				int int_2 = jobject_0["barTypeId"].Value<int>();
				rebarBarType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as RebarBarType;
			}
			Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
			if (element != null)
			{
				if (rebarBarType != null)
				{
					XYZ xYZ = new XYZ(jobject_0["norm_x"].Value<double>(), jobject_0["norm_y"].Value<double>(), jobject_0["norm_z"].Value<double>());
					if (jobject_0["points"] is JArray { Count: >=2 } jArray)
					{
						bool flag = jobject_0["useSpline"] != null && jobject_0["useSpline"].Value<bool>();
						List<Curve> list = new List<Curve>();
						if (flag)
						{
							List<XYZ> list2 = new List<XYZ>();
							for (int i = 0; i < jArray.Count; i++)
							{
								XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray[i]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[i]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[i]["z"].Value<double>()));
								if (list2.Count <= 0 || !xYZ2.IsAlmostEqualTo(list2[list2.Count - 1]))
								{
									list2.Add(xYZ2);
								}
							}
							if (list2.Count >= 2)
							{
								list.Add(HermiteSpline.Create(list2, periodic: false));
							}
						}
						else
						{
							for (int j = 0; j < jArray.Count - 1; j++)
							{
								XYZ xYZ3 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray[j]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[j]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[j]["z"].Value<double>()));
								XYZ xYZ4 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray[j + 1]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[j + 1]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray[j + 1]["z"].Value<double>()));
								if (!xYZ3.IsAlmostEqualTo(xYZ4))
								{
									list.Add(Line.CreateBound(xYZ3, xYZ4));
								}
							}
						}
						if (list.Count == 0)
						{
							mcpToolResult_0.Error = "Khong tao duoc duong nao vi cac diem trung nhau.";
							return;
						}
						if (!flag && xYZ.IsAlmostEqualTo(XYZ.Zero))
						{
							XYZ xYZ5 = (list[0].GetEndPoint(1) - list[0].GetEndPoint(0)).Normalize();
							xYZ = ((!xYZ5.IsAlmostEqualTo(XYZ.BasisZ) && !xYZ5.IsAlmostEqualTo(-XYZ.BasisZ)) ? xYZ5.CrossProduct(XYZ.BasisZ).Normalize() : XYZ.BasisX);
						}
						RebarStyle style = RebarStyle.Standard;
						RebarHookType rebarHookType = null;
						RebarHookType rebarHookType2 = null;
						if (jobject_0["startHook"] != null)
						{
							string AHBP6cd0fWw = jobject_0["startHook"].Value<string>();
							rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains(AHBP6cd0fWw));
						}
						if (jobject_0["endHook"] != null)
						{
							string YNDP63CSAT8 = jobject_0["endHook"].Value<string>();
							rebarHookType2 = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains(YNDP63CSAT8));
						}
						if (jobject_0["style"] != null && jobject_0["style"].Value<string>() == "StirrupTie")
						{
							style = RebarStyle.StirrupTie;
							RebarHookType rebarHookType3 = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains("135"));
							if (rebarHookType == null)
							{
								rebarHookType = rebarHookType3;
							}
							if (rebarHookType2 == null)
							{
								rebarHookType2 = rebarHookType3;
							}
						}
						HTRebarHookOrientation startHookOrient = ((jobject_0["startHookOrient"] != null && jobject_0["startHookOrient"].Value<string>() == "Right") ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
						HTRebarHookOrientation endHookOrient = ((jobject_0["endHookOrient"] != null && jobject_0["endHookOrient"].Value<string>() == "Right") ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
						Rebar rebar = null;
						rebar = ((!flag) ? RebarApiCompat.CreateFromCurves(document_0, style, rebarBarType, rebarHookType, rebarHookType2, element, xYZ, list, startHookOrient, endHookOrient, useExistingShapeIfPossible: true, createNewShape: true) : RebarApiCompat.CreateFreeForm(document_0, rebarBarType, element, list));
						mcpToolResult_0.Data["id"] = rebar.Id.Value;
						mcpToolResult_0.Success = true;
					}
					else
					{
						mcpToolResult_0.Error = "Phai co it nhat 2 diem de tao Rebar.";
					}
				}
				else
				{
					int elementCount = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).GetElementCount();
					mcpToolResult_0.Error = $"Khong tim thay RebarBarType. (Types count: {elementCount})";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Host.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Rebar: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_rebars_batch", "Tao nhieu cot thep cung luc de toi uu hieu suat.", "{\"type\":\"object\",\"properties\":{\"rebars\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"hostId\":{\"type\":\"integer\"},\"barTypeId\":{\"type\":\"integer\"},\"barTypeName\":{\"type\":\"string\"},\"norm_x\":{\"type\":\"number\"},\"norm_y\":{\"type\":\"number\"},\"norm_z\":{\"type\":\"number\"},\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}},\"style\":{\"type\":\"string\"},\"startHook\":{\"type\":\"string\"},\"endHook\":{\"type\":\"string\"},\"startHookOrient\":{\"type\":\"string\"},\"endHookOrient\":{\"type\":\"string\"}},\"required\":[\"hostId\",\"norm_x\",\"norm_y\",\"norm_z\",\"points\"]}}},\"required\":[\"rebars\"]}", RequiresTransaction = true)]
	public static void bNYLdznsBpT(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(jobject_0["rebars"] is JArray jArray))
			{
				mcpToolResult_0.Error = "Thieu danh sach rebars.";
				return;
			}
			List<long> list = new List<long>();
			List<RebarBarType> list_ = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
			List<RebarHookType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
			RebarHookType rebarHookType = source.FirstOrDefault((RebarHookType h) => h.Name.Contains("135"));
			foreach (JObject item in jArray)
			{
				int int_ = item["hostId"].Value<int>();
				RebarBarType rebarBarType = null;
				if (item["barTypeId"] == null || item["barTypeId"].Value<int>() <= 0)
				{
					if (item["barTypeName"] != null)
					{
						string string_ = item["barTypeName"].Value<string>();
						rebarBarType = xq0LpiNUXuN(document_0, string_, list_);
					}
				}
				else
				{
					int int_2 = item["barTypeId"].Value<int>();
					rebarBarType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as RebarBarType;
				}
				Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
				if (element == null || rebarBarType == null)
				{
					continue;
				}
				XYZ xYZ = new XYZ(item["norm_x"].Value<double>(), item["norm_y"].Value<double>(), item["norm_z"].Value<double>());
				if (!(item["points"] is JArray { Count: >=2 } jArray2))
				{
					continue;
				}
				bool flag = item["useSpline"] != null && item["useSpline"].Value<bool>();
				List<Curve> list2 = new List<Curve>();
				if (flag)
				{
					List<XYZ> list3 = new List<XYZ>();
					for (int num = 0; num < jArray2.Count; num++)
					{
						XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray2[num]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num]["z"].Value<double>()));
						if (list3.Count <= 0 || !xYZ2.IsAlmostEqualTo(list3[list3.Count - 1]))
						{
							list3.Add(xYZ2);
						}
					}
					if (list3.Count >= 2)
					{
						list2.Add(HermiteSpline.Create(list3, periodic: false));
					}
				}
				else
				{
					for (int num2 = 0; num2 < jArray2.Count - 1; num2++)
					{
						XYZ xYZ3 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray2[num2]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num2]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num2]["z"].Value<double>()));
						XYZ xYZ4 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jArray2[num2 + 1]["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num2 + 1]["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jArray2[num2 + 1]["z"].Value<double>()));
						if (!xYZ3.IsAlmostEqualTo(xYZ4))
						{
							list2.Add(Line.CreateBound(xYZ3, xYZ4));
						}
					}
				}
				if (list2.Count == 0)
				{
					continue;
				}
				if (!flag && xYZ.IsAlmostEqualTo(XYZ.Zero))
				{
					XYZ xYZ5 = (list2[0].GetEndPoint(1) - list2[0].GetEndPoint(0)).Normalize();
					xYZ = ((!xYZ5.IsAlmostEqualTo(XYZ.BasisZ) && !xYZ5.IsAlmostEqualTo(-XYZ.BasisZ)) ? xYZ5.CrossProduct(XYZ.BasisZ).Normalize() : XYZ.BasisX);
				}
				RebarStyle style = RebarStyle.Standard;
				RebarHookType rebarHookType2 = null;
				RebarHookType rebarHookType3 = null;
				if (item["startHook"] != null)
				{
					string pemP6By8Jki = item["startHook"].Value<string>();
					rebarHookType2 = source.FirstOrDefault((RebarHookType h) => h.Name.Contains(pemP6By8Jki));
				}
				if (item["endHook"] != null)
				{
					string yKrP6hjDkNP = item["endHook"].Value<string>();
					rebarHookType3 = source.FirstOrDefault((RebarHookType h) => h.Name.Contains(yKrP6hjDkNP));
				}
				if (item["style"] != null && item["style"].Value<string>() == "StirrupTie")
				{
					style = RebarStyle.StirrupTie;
					if (rebarHookType2 == null)
					{
						rebarHookType2 = rebarHookType;
					}
					if (rebarHookType3 == null)
					{
						rebarHookType3 = rebarHookType;
					}
				}
				HTRebarHookOrientation startHookOrient = ((item["startHookOrient"] != null && item["startHookOrient"].Value<string>() == "Right") ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
				HTRebarHookOrientation endHookOrient = ((item["endHookOrient"] != null && item["endHookOrient"].Value<string>() == "Right") ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
				Rebar rebar = null;
				rebar = ((!flag) ? RebarApiCompat.CreateFromCurves(document_0, style, rebarBarType, rebarHookType2, rebarHookType3, element, xYZ, list2, startHookOrient, endHookOrient, useExistingShapeIfPossible: true, createNewShape: true) : RebarApiCompat.CreateFreeForm(document_0, rebarBarType, element, list2));
				if (rebar == null)
				{
					continue;
				}
				list.Add(rebar.Id.Value);
				if (item["layoutRule"] == null)
				{
					continue;
				}
				string text = item["layoutRule"].Value<string>();
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
				if (shapeDrivenAccessor == null)
				{
					continue;
				}
				if (!(text == "FixedNumber"))
				{
					if (text == "MaximumSpacing")
					{
						JToken? jToken = item["layoutSpacing"];
						double spacing = McpUnitHelper.oMPLKCxaIFv((jToken == null) ? 100.0 : jToken.Value<double>());
						double arrayLength = ((item["layoutArrayLength"] == null) ? 1.0 : McpUnitHelper.oMPLKCxaIFv(item["layoutArrayLength"].Value<double>()));
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				else
				{
					JToken? jToken2 = item["layoutNumber"];
					int numberOfBarPositions = ((jToken2 == null) ? 2 : jToken2.Value<int>());
					double arrayLength2 = ((item["layoutArrayLength"] != null) ? McpUnitHelper.oMPLKCxaIFv(item["layoutArrayLength"].Value<double>()) : 1.0);
					shapeDrivenAccessor.SetLayoutAsFixedNumber(numberOfBarPositions, arrayLength2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
			mcpToolResult_0.Data["ids"] = JArray.FromObject(list);
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi batch tao Rebar: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_delete_rebars_by_host", "Xoa tat ca cot thep thuoc danh sach cac Host Id.", "{\"type\":\"object\",\"properties\":{\"hostIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}}},\"required\":[\"hostIds\"]}", RequiresTransaction = true)]
	public static void Y8MLpVm8VCA(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(jobject_0["hostIds"] is JArray { Count: not 0 } jArray))
			{
				return;
			}
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (JToken item in jArray)
			{
				hashSet.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
			}
			List<Rebar> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
				.ToList();
			int num = 0;
			foreach (Rebar item2 in list)
			{
				if (hashSet.Contains(item2.GetHostId()))
				{
					document_0.Delete(item2.Id);
					num++;
				}
			}
			mcpToolResult_0.Data["deletedCount"] = num;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa Rebar: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_rebar_layout_rule", "Thiet lap Layout Rule (FixedNumber, MaximumSpacing) cho Rebar.", "{\"type\":\"object\",\"properties\":{\"rebarId\":{\"type\":\"integer\"},\"layoutRule\":{\"type\":\"string\",\"enum\":[\"Single\",\"FixedNumber\",\"MaximumSpacing\"]},\"number\":{\"type\":\"integer\"},\"spacing\":{\"type\":\"number\"}},\"required\":[\"rebarId\",\"layoutRule\"]}", RequiresTransaction = true)]
	public static void b7hLpnJh00L(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["rebarId"].Value<int>();
			string text = jobject_0["layoutRule"].Value<string>();
			if (document_0.GetElement(new ElementId(num)) is Rebar rebar)
			{
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
				if (shapeDrivenAccessor == null)
				{
					mcpToolResult_0.Error = "Rebar khong phai ShapeDriven.";
					return;
				}
				switch (text)
				{
				case "FixedNumber":
				{
					JToken? jToken2 = jobject_0["number"];
					int numberOfBarPositions = ((jToken2 != null) ? jToken2.Value<int>() : 2);
					double arrayLength2 = ((jobject_0["arrayLength"] == null) ? 1.0 : McpUnitHelper.oMPLKCxaIFv(jobject_0["arrayLength"].Value<double>()));
					shapeDrivenAccessor.SetLayoutAsFixedNumber(numberOfBarPositions, arrayLength2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					break;
				}
				case "MaximumSpacing":
				{
					JToken? jToken = jobject_0["spacing"];
					double spacing = McpUnitHelper.oMPLKCxaIFv((jToken != null) ? jToken.Value<double>() : 100.0);
					double arrayLength = ((jobject_0["arrayLength"] == null) ? 1.0 : McpUnitHelper.oMPLKCxaIFv(jobject_0["arrayLength"].Value<double>()));
					shapeDrivenAccessor.SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					break;
				}
				case "Single":
					shapeDrivenAccessor.SetLayoutAsSingle();
					break;
				}
				mcpToolResult_0.Data["message"] = "Da thiet lap rule " + text;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Rebar.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_constraint_placement_enabled", "Toggle IsRebarConstrainedPlacementEnabled globally.", "{\"type\":\"object\",\"properties\":{\"enabled\":{\"type\":\"boolean\"}},\"required\":[\"enabled\"]}")]
	public static void JIkLpsjwaVr(JObject jobject_0, object object_1, object object_2, McpToolResult mcpToolResult_0)
	{
		try
		{
			bool flag = jobject_0["enabled"].Value<bool>();
			PropertyInfo property = typeof(RebarConstraintsManager).GetProperty("IsRebarConstrainedPlacementEnabled", BindingFlags.Static | BindingFlags.Public);
			if (property != null)
			{
				property.SetValue(null, flag);
				mcpToolResult_0.Data["message"] = $"Da set IsRebarConstrainedPlacementEnabled = {flag}.";
			}
			else
			{
				mcpToolResult_0.Data["message"] = "Khong tim thay IsRebarConstrainedPlacementEnabled (Static).";
			}
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_clear_rebar_constraints", "Clear all constraints from the Rebar to prevent Revit from auto-shifting it.", "{\"type\":\"object\",\"properties\":{\"rebarIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}}},\"required\":[\"rebarIds\"]}", RequiresTransaction = true)]
	public static void O9SLpHI3KxB(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<int>? list = jobject_0["rebarIds"].ToObject<List<int>>();
			int value = 0;
			foreach (int item in list)
			{
				if (document_0.GetElement(new ElementId(item)) is Rebar rebar)
				{
					rebar.GetRebarConstraintsManager();
				}
			}
			mcpToolResult_0.Data["message"] = $"Xử lý {value} rebar.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_rebar_shape", "Thiet lap RebarShape cho Rebar", "{\"type\":\"object\",\"properties\":{\"rebarId\":{\"type\":\"integer\"},\"shapeName\":{\"type\":\"string\"}},\"required\":[\"rebarId\",\"shapeName\"]}", RequiresTransaction = true)]
	public static void uVMLpUDU1jZ(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["rebarId"].Value<int>();
			string x1PP6QhYakH = jobject_0["shapeName"].Value<string>();
			if (document_0.GetElement(new ElementId(num)) is Rebar rebar)
			{
				RebarShape rebarShape = new FilteredElementCollector(document_0).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape s) => s.Name == x1PP6QhYakH || s.Name.Contains(x1PP6QhYakH));
				if (rebarShape == null)
				{
					mcpToolResult_0.Error = "Khong tim thay RebarShape: " + x1PP6QhYakH;
					return;
				}
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
				if (shapeDrivenAccessor == null)
				{
					mcpToolResult_0.Error = "Rebar khong phai ShapeDriven.";
					return;
				}
				shapeDrivenAccessor.SetRebarShapeId(rebarShape.Id);
				mcpToolResult_0.Data["message"] = "Da set shape " + rebarShape.Name;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Rebar.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_rebar_hook", "Thiet lap Hook cho Rebar", "{\"type\":\"object\",\"properties\":{\"rebarId\":{\"type\":\"integer\"},\"startHookAngle\":{\"type\":\"integer\"},\"endHookAngle\":{\"type\":\"integer\"}},\"required\":[\"rebarId\"]}", RequiresTransaction = true)]
	public static void AqELpL66WXr(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["rebarId"].Value<int>();
			if (!(document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is Rebar rebar))
			{
				mcpToolResult_0.Error = "Khong tim thay Rebar.";
				return;
			}
			if (jobject_0["startHookAngle"] != null)
			{
				int ceHP6rx545f = jobject_0["startHookAngle"].Value<int>();
				RebarHookType rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains(ceHP6rx545f.ToString()));
				if (rebarHookType != null)
				{
					rebar.SetHookTypeId(0, rebarHookType.Id);
				}
			}
			if (jobject_0["endHookAngle"] != null)
			{
				int bUAP60vLIBd = jobject_0["endHookAngle"].Value<int>();
				RebarHookType rebarHookType2 = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains(bUAP60vLIBd.ToString()));
				if (rebarHookType2 != null)
				{
					rebar.SetHookTypeId(1, rebarHookType2.Id);
				}
			}
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_apply_rebar_numbers", "Ap dung so hieu thep tu dong dua tren luat mac dinh.", "{\"type\":\"object\",\"properties\":{\"startNumber\":{\"type\":\"integer\"},\"categoryFilter\":{\"type\":\"string\"},\"partitionFilter\":{\"type\":\"string\"}},\"required\":[\"startNumber\"]}", RequiresTransaction = true)]
	public static void B2SLpCNs0OH(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["startNumber"];
			int int_ = ((jToken == null) ? 1 : jToken.Value<int>());
			JToken? jToken2 = jobject_0["categoryFilter"];
			string text = ((jToken2 == null) ? null : jToken2.Value<string>());
			JToken? jToken3 = jobject_0["partitionFilter"];
			string GYVP6f9v6Xk = ((jToken3 == null) ? null : jToken3.Value<string>());
			JArray jArray = jobject_0["rolesPriority"] as JArray;
			List<RebarNumberSortingRule> list = new List<RebarNumberSortingRule>
			{
				new RebarNumberSortingRule
				{
					CategoryName = "Dầm (Beam)",
					RolesPriority = new List<string> { "Thép phình / Thép giá", "Thép chủ lớp trên", "Thép chủ lớp dưới", "Thép gia cường gối", "Thép gia cường bụng", "Thép đai chính", "Thép đai cấu tạo / Đai treo", "Thép đai giằng / Đai C" },
					SortByLength = true,
					SortByDiameter = true
				},
				new RebarNumberSortingRule
				{
					CategoryName = "Cột (Column)",
					RolesPriority = new List<string> { "Thép chờ / Thép chủ", "Thép đai chính", "Thép đai phụ / Đai giằng", "Thép giá cấu tạo" },
					SortByLength = true,
					SortByDiameter = true,
					SortByElevation = true
				},
				new RebarNumberSortingRule
				{
					CategoryName = "Móng (Foundation)",
					RolesPriority = new List<string> { "Thép lớp dưới phương X", "Thép lớp dưới phương Y", "Thép lớp trên phương X", "Thép lớp trên phương Y", "Thép gia cường", "Thép đai móng" },
					SortByLength = true,
					SortByDiameter = true
				},
				new RebarNumberSortingRule
				{
					CategoryName = "Sàn (Slab)",
					RolesPriority = new List<string> { "Thép lớp dưới phương X", "Thép lớp dưới phương Y", "Thép lớp trên phương X", "Thép lớp trên phương Y", "Thép mũ", "Thép giá / Cấu tạo" },
					SortByLength = true,
					SortByDiameter = true
				}
			};
			List<RebarNumberGroup> list2 = new List<RebarNumberGroup>();
			foreach (RebarNumberSortingRule item in list)
			{
				if (!string.IsNullOrEmpty(text) && text != "Tat ca" && text != "Tất cả" && !item.CategoryName.Contains(text))
				{
					continue;
				}
				if (jArray != null && jArray.Count > 0)
				{
					item.RolesPriority = jArray.Select((JToken x) => x.ToString()).ToList();
				}
				RebarNumberingService.rEneLxHrFfs(document_0, item, out var list_);
				if (!string.IsNullOrEmpty(GYVP6f9v6Xk))
				{
					list_ = list_.Where((RebarNumberGroup x) => x.PartitionName != null && x.PartitionName.ToLower().Contains(GYVP6f9v6Xk.ToLower())).ToList();
				}
				if (list_.Count > 0)
				{
					RebarNumberingService.TlqeLmR5Ik3(list_, item, int_);
					list2.AddRange(list_);
				}
			}
			if (list2.Count > 0)
			{
				RebarNumberingService.iD1eLcWJAo6(document_0, list2);
			}
			mcpToolResult_0.Data["message"] = "Ap dung so hieu thanh cong!";
			mcpToolResult_0.Data["processedGroups"] = list2.Count;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi danh so hieu: " + ex.Message;
		}
	}

	private static RebarBarType xq0LpiNUXuN(Document document_0, string string_0, List<RebarBarType> list_0 = null)
	{
		List<RebarBarType> list = list_0 ?? new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		if (list.Count != 0)
		{
			RebarBarType rebarBarType = list.FirstOrDefault((RebarBarType t) => t.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			if (rebarBarType == null)
			{
				if (int.TryParse(new string(string_0.Where(char.IsDigit).ToArray()), out var WU2P68Kggd7))
				{
					rebarBarType = list.FirstOrDefault((RebarBarType t) => int.TryParse(new string(t.Name.Where(char.IsDigit).ToArray()), out var result) && result == WU2P68Kggd7);
					if (rebarBarType != null)
					{
						return rebarBarType;
					}
				}
				return list.FirstOrDefault();
			}
			return rebarBarType;
		}
		return null;
	}

	[McpToolAttribute("revit_create_rebar_bending_detail", "Tao Bending Detail (Hinh uon thep) cho mot Rebar tai vi tri chi dinh.", "{\"type\":\"object\",\"properties\":{\"rebarId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"typeName\":{\"type\":\"string\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"rebarId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void FRrLpepBOcm(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["rebarId"].Value<int>();
			double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>());
			double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>());
			double z = McpUnitHelper.oMPLKCxaIFv(jobject_0["z"].Value<double>());
			JToken? jToken = jobject_0["typeName"];
			string FODP6PFA24I = ((jToken == null) ? null : jToken.Value<string>());
			ElementId id = ElementIdCompat.KSInAEUoaV8(int_);
			if (document_0.GetElement(id) is Rebar rebar)
			{
				View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
				if (view == null)
				{
					mcpToolResult_0.Error = "Khong co View hop le.";
					return;
				}
				Type type = TmDLplso4JA("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
				Type type2 = TmDLplso4JA("Autodesk.Revit.DB.Structure.RebarBendingDetail");
				if (type == null || type2 == null)
				{
					mcpToolResult_0.Error = "RebarBendingDetailType hoac RebarBendingDetail khong duoc ho tro tren phien ban Revit nay.";
					return;
				}
				MethodInfo methodInfo = type2.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6);
				MethodInfo methodInfo2 = type2.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length == 4);
				if (!(methodInfo == null) || !(methodInfo2 == null))
				{
					XYZ xYZ = new XYZ(x, y, z);
					Element element = null;
					Element element2 = null;
					if (!string.IsNullOrEmpty(FODP6PFA24I))
					{
						element2 = new FilteredElementCollector(document_0).OfClass(type).FirstOrDefault((Element t) => t.Name.Equals(FODP6PFA24I, StringComparison.OrdinalIgnoreCase) || t.Name.Contains(FODP6PFA24I));
					}
					if (element2 == null)
					{
						element2 = new FilteredElementCollector(document_0).OfClass(type).FirstOrDefault();
					}
					if (methodInfo != null && element2 != null)
					{
						try
						{
							object[] parameters = new object[7] { document_0, view.Id, rebar.Id, 0, element2, xYZ, 0.0 };
							element = methodInfo.Invoke(null, parameters) as Element;
						}
						catch
						{
							try
							{
								object[] parameters2 = new object[7] { document_0, view.Id, rebar.Id, 1, element2, xYZ, 0.0 };
								element = methodInfo.Invoke(null, parameters2) as Element;
							}
							catch
							{
							}
						}
					}
					if (element == null && methodInfo2 != null)
					{
						try
						{
							object[] parameters3 = new object[4] { document_0, view.Id, rebar.Id, xYZ };
							element = methodInfo2.Invoke(null, parameters3) as Element;
							if (element != null && element2 != null)
							{
								try
								{
									element.ChangeTypeId(element2.Id);
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					if (element == null)
					{
						mcpToolResult_0.Error = "Khong the tao Bending Detail qua Revit API.";
						return;
					}
					mcpToolResult_0.Data["id"] = element.Id.Value;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong tim thay phuong thuc RebarBendingDetail.Create phu hop.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Rebar.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Bending Detail: " + ex.Message;
		}
	}

	private static Type TmDLplso4JA(string string_0)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				string name = assembly.GetName().Name;
				if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string location = assembly.Location;
				if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					Type type = assembly.GetType(string_0);
					if (type != null && type.FullName == string_0 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
					{
						return type;
					}
				}
			}
			catch
			{
			}
		}
		assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly2 in assemblies)
		{
			try
			{
				string name2 = assembly2.GetName().Name;
				if (string.IsNullOrEmpty(name2) || name2.Contains("Proxy") || name2.Contains("TestRunner"))
				{
					continue;
				}
				string location2 = assembly2.Location;
				if (!string.IsNullOrEmpty(location2) && (location2.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) >= 0 || location2.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					continue;
				}
				Type type2 = assembly2.GetType(string_0);
				if (type2 != null && type2.FullName == string_0 && !type2.FullName.Contains("Proxy") && !type2.Namespace.Contains("Proxy"))
				{
					return type2;
				}
				goto IL_0113;
			}
			catch
			{
				goto IL_0113;
			}
			IL_0113:
			try
			{
				Type[] types = assembly2.GetTypes();
				foreach (Type type3 in types)
				{
					if (type3 != null && type3.FullName == string_0 && !type3.FullName.Contains("Proxy") && !type3.Namespace.Contains("Proxy"))
					{
						return type3;
					}
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				if (ex.Types == null)
				{
					continue;
				}
				Type[] types = ex.Types;
				foreach (Type type4 in types)
				{
					if (type4 != null && type4.FullName == string_0 && !type4.FullName.Contains("Proxy") && !type4.Namespace.Contains("Proxy"))
					{
						return type4;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	[McpToolAttribute("revit_get_section_rebar_info", "Lay thong tin va toa do giao diem (Metric) cua tat ca cot thep cat qua view hien tai theo hostId", "{\"type\":\"object\",\"properties\":{\"hostId\":{\"type\":\"integer\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"hostId\"]}", RequiresTransaction = true)]
	public static void uQRLpMIfMw7(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementIdCompat.KSInAEUoaV8(jobject_0["hostId"].Value<int>());
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view != null)
			{
				document_0.Regenerate();
				XYZ viewDirection = view.ViewDirection;
				XYZ gWtP6RsXGoq = view.Origin;
				List<Rebar> list = new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
					.ToList();
				JArray jArray = new JArray();
				foreach (Rebar item2 in list)
				{
					JObject jObject = new JObject();
					jObject["id"] = item2.Id.Value;
					jObject["hostId"] = item2.GetHostId().Value;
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
							goto IL_00fa;
						}
					}
					obj = "";
					goto IL_00fa;
					IL_012a:
					object obj2;
					jObject["rebarNumber"] = (string?)obj2;
					double num = 0.0;
					Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter2 != null)
					{
						num = Math.Round(parameter2.AsDouble() * 304.8, 0);
					}
					jObject["diameter"] = num;
					int quantity = item2.Quantity;
					jObject["quantity"] = quantity;
					double num2 = 0.0;
					if (item2.LayoutRule != RebarLayoutRule.Single)
					{
						num2 = Math.Round(item2.MaxSpacing * 304.8, 0);
					}
					jObject["spacing"] = num2;
					bool flag = false;
					Parameter parameter3 = item2.LookupParameter("@HT_RebarTag");
					if (parameter3 != null && parameter3.HasValue)
					{
						string text = parameter3.AsString();
						if (!string.IsNullOrEmpty(text) && text.IndexOf("Dai", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							flag = true;
						}
					}
					if (!flag && item2.IsRebarShapeDriven() && document_0.GetElement(item2.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
					{
						flag = true;
					}
					if (!flag)
					{
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor = item2.GetShapeDrivenAccessor();
							if (shapeDrivenAccessor == null)
							{
								BoundingBoxXYZ boundingBoxXYZ = ((Element)item2).get_BoundingBox(view);
								if (boundingBoxXYZ != null && (!(Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) <= 0.2) || !(Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) <= 0.2)))
								{
									flag = true;
								}
							}
							else
							{
								double num3 = shapeDrivenAccessor.Normal.AngleTo(viewDirection);
								if (num3 < 0.78 || Math.Abs(num3 - Math.PI) < 0.78)
								{
									flag = true;
								}
							}
						}
						catch
						{
						}
					}
					jObject["isStirrup"] = flag;
					if (!flag)
					{
						jObject["tagText"] = $"{quantity}Ø{num:0}";
					}
					else
					{
						jObject["tagText"] = ((num2 <= 0.0) ? $"Ø{num:0}" : $"Ø{num:0}a{num2:0}");
					}
					string text2 = "";
					JArray jArray2 = new JArray();
					try
					{
						IList<Subelement> subelements = item2.GetSubelements();
						if (subelements != null && subelements.Count > 0)
						{
							int index = 0;
							double num4 = double.MaxValue;
							int numberOfBarPositions = item2.NumberOfBarPositions;
							for (int i = 0; i < Math.Min(subelements.Count, numberOfBarPositions); i++)
							{
								try
								{
									IList<Curve> centerlineCurves = item2.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, i);
									if (centerlineCurves != null && centerlineCurves.Count > 0)
									{
										double num5 = Math.Abs((centerlineCurves[0].GetEndPoint(0) - gWtP6RsXGoq).DotProduct(viewDirection));
										if (num5 < num4)
										{
											num4 = num5;
											index = i;
										}
									}
								}
								catch
								{
								}
							}
							text2 = subelements[index].GetReference().ConvertToStableRepresentation(document_0);
							foreach (Subelement item3 in subelements)
							{
								try
								{
									string text3 = item3.GetReference().ConvertToStableRepresentation(document_0);
									if (!string.IsNullOrEmpty(text3))
									{
										jArray2.Add(text3);
									}
								}
								catch
								{
								}
							}
						}
					}
					catch
					{
					}
					if (jArray2.Count == 0 && !string.IsNullOrEmpty(text2))
					{
						jArray2.Add(text2);
					}
					jObject["stableReference"] = text2;
					jObject["stableReferences"] = jArray2;
					string text4 = "";
					string text5 = "";
					string text6 = "";
					string text7 = "";
					double num6 = -999999.0;
					double num7 = -999999.0;
					double num8 = -999999.0;
					double num9 = -999999.0;
					string text8 = "";
					string text9 = "";
					double num10 = -999999.0;
					double num11 = -999999.0;
					List<string> list2 = new List<string>();
					try
					{
						Options options = new Options
						{
							ComputeReferences = true,
							View = view
						};
						GeometryElement geometryElement = ((Element)item2).get_Geometry(options);
						if (geometryElement == null || !geometryElement.Any())
						{
							options = new Options
							{
								ComputeReferences = true,
								IncludeNonVisibleObjects = true,
								DetailLevel = ViewDetailLevel.Medium
							};
							geometryElement = ((Element)item2).get_Geometry(options);
						}
						if (geometryElement != null)
						{
							foreach (GeometryObject item4 in geometryElement)
							{
								string text10 = item4.GetType().Name;
								if (!(item4 is GeometryInstance geometryInstance))
								{
									if (item4 is Curve curve)
									{
										text10 += $" (hasRef={curve.Reference != null})";
									}
								}
								else
								{
									int num12 = 0;
									int num13 = 0;
									foreach (GeometryObject item5 in geometryInstance.GetInstanceGeometry())
									{
										if (item5 is Curve curve2)
										{
											num12++;
											if (curve2.Reference != null)
											{
												num13++;
											}
										}
									}
									text10 += $" (curves={num12}, refCurves={num13})";
								}
								list2.Add(text10);
							}
						}
						List<Curve> list3 = new List<Curve>();
						TnQLpmTcVIs(geometryElement, list3);
						if (list3.Count == 0)
						{
							try
							{
								int numberOfBarPositions2 = item2.NumberOfBarPositions;
								int num14 = (flag ? 1 : Math.Min(1, numberOfBarPositions2));
								for (int j = 0; j < num14; j++)
								{
									try
									{
										IList<Curve> centerlineCurves2 = item2.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, j);
										if (centerlineCurves2 != null)
										{
											list3.AddRange(centerlineCurves2);
											list2.Add($"GetCenterlineCurves Option1 success (curves={centerlineCurves2.Count})");
										}
									}
									catch (Exception ex)
									{
										list2.Add("GetCenterlineCurves Option1 error: " + ex.Message);
										try
										{
											IList<Curve> centerlineCurves3 = item2.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, j);
											if (centerlineCurves3 != null)
											{
												list3.AddRange(centerlineCurves3);
												list2.Add($"GetCenterlineCurves Option2 success (curves={centerlineCurves3.Count})");
											}
										}
										catch (Exception ex2)
										{
											list2.Add("GetCenterlineCurves Option2 error: " + ex2.Message);
										}
									}
								}
							}
							catch (Exception ex3)
							{
								list2.Add("GetCenterlineCurves outer error: " + ex3.Message);
							}
						}
						if (list3.Count > 0)
						{
							double num15 = double.MaxValue;
							List<double> list4 = new List<double>();
							foreach (Curve item6 in list3)
							{
								double num16 = Math.Abs((item6.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(viewDirection));
								list4.Add(num16);
								if (num16 < num15)
								{
									num15 = num16;
								}
							}
							List<Curve> list5 = new List<Curve>();
							for (int k = 0; k < list3.Count; k++)
							{
								if (list4[k] - num15 < 0.05)
								{
									list5.Add(list3[k]);
								}
							}
							List<Curve> list6 = new List<Curve>();
							List<Curve> list7 = new List<Curve>();
							XYZ upDirection = view.UpDirection;
							XYZ dtIP6DZxTbx = view.RightDirection;
							foreach (Curve item7 in list5)
							{
								if (!(item7 is Line line))
								{
									continue;
								}
								XYZ xYZ = line.Direction.Normalize();
								double num17 = Math.Abs(xYZ.DotProduct(upDirection));
								double num18 = Math.Abs(xYZ.DotProduct(dtIP6DZxTbx));
								if (num17 <= 0.8 || !(line.Length > 0.05))
								{
									if (num18 > 0.8 && line.Length > 0.05)
									{
										list7.Add(line);
									}
								}
								else
								{
									list6.Add(line);
								}
							}
							if (list6.Count > 0)
							{
								List<Curve> source = list6.OrderBy((Curve c) => (c.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx)).ToList();
								Curve curve3 = source.First();
								Curve curve4 = source.Last();
								Curve curve5 = list6.OrderByDescending((Curve c) => c.Length).First();
								if (curve3.Reference != null)
								{
									try
									{
										text4 = curve3.Reference.ConvertToStableRepresentation(document_0);
									}
									catch
									{
									}
								}
								if (curve4.Reference != null)
								{
									try
									{
										text5 = curve4.Reference.ConvertToStableRepresentation(document_0);
									}
									catch
									{
									}
								}
								if (curve5.Reference != null)
								{
									try
									{
										text6 = curve5.Reference.ConvertToStableRepresentation(document_0);
									}
									catch
									{
									}
								}
								num6 = McpUnitHelper.NaILKiM0nmS((curve3.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx));
								num7 = McpUnitHelper.NaILKiM0nmS((curve4.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx));
								num8 = McpUnitHelper.NaILKiM0nmS((curve5.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx));
							}
							if (list7.Count > 0)
							{
								Curve curve6 = list7.OrderByDescending((Curve c) => c.Length).First();
								if (curve6.Reference != null)
								{
									try
									{
										text7 = curve6.Reference.ConvertToStableRepresentation(document_0);
										Reference endPointReference = curve6.GetEndPointReference(0);
										if (endPointReference != null)
										{
											text8 = qdULpjkTQPm(endPointReference.ConvertToStableRepresentation(document_0), item2.UniqueId);
										}
										Reference endPointReference2 = curve6.GetEndPointReference(1);
										if (endPointReference2 != null)
										{
											text9 = qdULpjkTQPm(endPointReference2.ConvertToStableRepresentation(document_0), item2.UniqueId);
										}
									}
									catch
									{
									}
								}
								num9 = McpUnitHelper.NaILKiM0nmS((curve6.Evaluate(0.5, normalized: true) - gWtP6RsXGoq).DotProduct(upDirection));
								try
								{
									XYZ endPoint = curve6.GetEndPoint(0);
									XYZ endPoint2 = curve6.GetEndPoint(1);
									num10 = McpUnitHelper.NaILKiM0nmS((endPoint - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx));
									num11 = McpUnitHelper.NaILKiM0nmS((endPoint2 - gWtP6RsXGoq).DotProduct(dtIP6DZxTbx));
								}
								catch
								{
								}
							}
						}
					}
					catch (Exception ex4)
					{
						list2.Add("OUTER ERROR: " + ex4.Message + " | " + ex4.StackTrace);
					}
					jObject["leftVerticalRef"] = text4;
					jObject["rightVerticalRef"] = text5;
					jObject["mainVerticalRef"] = text6;
					jObject["mainHorizontalRef"] = text7;
					jObject["startPointRef"] = text8;
					jObject["endPointRef"] = text9;
					if (!(num6 <= -999000.0))
					{
						jObject["leftVerticalU"] = num6;
					}
					if (!(num7 <= -999000.0))
					{
						jObject["rightVerticalU"] = num7;
					}
					if (!(num8 <= -999000.0))
					{
						jObject["mainVerticalU"] = num8;
					}
					if (!(num9 <= -999000.0))
					{
						jObject["mainHorizontalV"] = num9;
					}
					if (!(num10 <= -999000.0))
					{
						jObject["startPointU"] = num10;
					}
					if (!(num11 <= -999000.0))
					{
						jObject["endPointU"] = num11;
					}
					jObject["debugGeom"] = JArray.FromObject(list2);
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox(view);
					if (boundingBoxXYZ2 != null)
					{
						XYZ xYZ2 = boundingBoxXYZ2.Transform.OfPoint(boundingBoxXYZ2.Min);
						XYZ xYZ3 = boundingBoxXYZ2.Transform.OfPoint(boundingBoxXYZ2.Max);
						JObject value = new JObject
						{
							["min_x"] = McpUnitHelper.NaILKiM0nmS(xYZ2.X),
							["min_y"] = McpUnitHelper.NaILKiM0nmS(xYZ2.Y),
							["min_z"] = McpUnitHelper.NaILKiM0nmS(xYZ2.Z),
							["max_x"] = McpUnitHelper.NaILKiM0nmS(xYZ3.X),
							["max_y"] = McpUnitHelper.NaILKiM0nmS(xYZ3.Y),
							["max_z"] = McpUnitHelper.NaILKiM0nmS(xYZ3.Z)
						};
						jObject["boundingBox"] = value;
					}
					JArray jArray3 = new JArray();
					int numberOfBarPositions3 = item2.NumberOfBarPositions;
					for (int num19 = 0; num19 < numberOfBarPositions3; num19++)
					{
						try
						{
							IList<Curve> centerlineCurves4 = item2.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num19);
							if (centerlineCurves4 == null)
							{
								continue;
							}
							foreach (Curve item8 in centerlineCurves4)
							{
								if (!(item8 is Line line2))
								{
									continue;
								}
								XYZ endPoint3 = line2.GetEndPoint(0);
								XYZ xYZ4 = (line2.GetEndPoint(1) - endPoint3).Normalize();
								double num20 = xYZ4.DotProduct(viewDirection);
								if (Math.Abs(num20) > 0.01)
								{
									double num21 = (gWtP6RsXGoq - endPoint3).DotProduct(viewDirection) / num20;
									if (num21 >= -0.001 && !(num21 > line2.Length + 0.001))
									{
										XYZ xYZ5 = endPoint3 + num21 * xYZ4;
										JObject item = new JObject
										{
											["x"] = McpUnitHelper.NaILKiM0nmS(xYZ5.X),
											["y"] = McpUnitHelper.NaILKiM0nmS(xYZ5.Y),
											["z"] = McpUnitHelper.NaILKiM0nmS(xYZ5.Z)
										};
										jArray3.Add(item);
										break;
									}
								}
							}
						}
						catch
						{
						}
					}
					jObject["intersections"] = jArray3;
					jArray.Add(jObject);
					continue;
					IL_00fa:
					jObject["comments"] = (string?)obj;
					Parameter parameter4 = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter4 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = parameter4.AsString();
						if (obj2 != null)
						{
							goto IL_012a;
						}
					}
					obj2 = "";
					goto IL_012a;
				}
				mcpToolResult_0.Data["rebars"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex5)
		{
			mcpToolResult_0.Error = "Loi khi lay rebar info: " + ex5.Message;
		}
	}

	[McpToolAttribute("revit_get_multi_rebar_annotation_types", "Lay danh sach tat ca cac kieu Multi-Rebar Annotation (MultiRebarAnnotationType) trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void VHdLp93kaAF(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.MultiReferenceAnnotationType") ?? typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotationType") ?? typeof(Rebar).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotationType");
			JArray jArray = new JArray();
			if (type != null)
			{
				foreach (ElementType item2 in new FilteredElementCollector(document_0).OfClass(type).Cast<ElementType>().ToList())
				{
					JObject item = new JObject
					{
						["name"] = item2.Name,
						["id"] = item2.Id.Value
					};
					jArray.Add(item);
				}
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay multi rebar annotation types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_multi_rebar_annotation", "Tao Multi-Rebar Annotation cho mot hoac nhieu Rebar trong View (mac dinh Active View)", "{\"type\":\"object\",\"properties\":{\"rebarId\":{\"type\":\"integer\"},\"rebarIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mraTypeId\":{\"type\":\"integer\"},\"line_dir_x\":{\"type\":\"number\"},\"line_dir_y\":{\"type\":\"number\"},\"line_dir_z\":{\"type\":\"number\"},\"line_org_x\":{\"type\":\"number\"},\"line_org_y\":{\"type\":\"number\"},\"line_org_z\":{\"type\":\"number\"},\"tag_head_x\":{\"type\":\"number\"},\"tag_head_y\":{\"type\":\"number\"},\"tag_head_z\":{\"type\":\"number\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"mraTypeId\",\"line_dir_x\",\"line_dir_y\",\"line_dir_z\",\"line_org_x\",\"line_org_y\",\"line_org_z\",\"tag_head_x\",\"tag_head_y\",\"tag_head_z\"]}", RequiresTransaction = true)]
	public static void fexLpxkDbNw(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["mraTypeId"].Value<int>());
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
				return;
			}
			List<ElementId> list = new List<ElementId>();
			if (jobject_0["rebarIds"] == null || !(jobject_0["rebarIds"] is JArray jArray))
			{
				if (jobject_0["rebarId"] != null)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(jobject_0["rebarId"].Value<int>()));
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong co Rebar ID nao de tao MultiRebarAnnotation.";
				return;
			}
			XYZ xYZ = new XYZ(jobject_0["line_dir_x"].Value<double>(), jobject_0["line_dir_y"].Value<double>(), jobject_0["line_dir_z"].Value<double>());
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["line_org_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["line_org_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["line_org_z"].Value<double>()));
			XYZ value = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["tag_head_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["tag_head_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["tag_head_z"].Value<double>()));
			Element element = document_0.GetElement(id);
			if (element == null)
			{
				mcpToolResult_0.Error = "Khong tim thay MultiRebarAnnotationType.";
				return;
			}
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.MultiReferenceAnnotationOptions") ?? typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotationOptions") ?? typeof(Rebar).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotationOptions");
			if (type == null)
			{
				mcpToolResult_0.Error = "MultiReferenceAnnotationOptions khong duoc ho tro.";
				return;
			}
			object obj = Activator.CreateInstance(type, element);
			if (obj != null)
			{
				type.GetProperty("TagHasLeader")?.SetValue(obj, true);
				type.GetProperty("TagHeadPosition")?.SetValue(obj, value);
				bool flag = false;
				try
				{
					PropertyInfo property = type.GetProperty("DimensionPlaneNormal");
					PropertyInfo property2 = type.GetProperty("DimensionLineDirection");
					PropertyInfo property3 = type.GetProperty("DimensionLineOrigin");
					if (property != null && property2 != null && property3 != null)
					{
						property.SetValue(obj, view.ViewDirection);
						property2.SetValue(obj, xYZ.Normalize());
						property3.SetValue(obj, xYZ2);
						flag = true;
					}
				}
				catch
				{
				}
				if (!flag)
				{
					Line value2 = Line.CreateBound(xYZ2, xYZ2 + xYZ * 2.0);
					type.GetProperty("DimensionLinePosition")?.SetValue(obj, value2);
				}
				MethodInfo method = type.GetMethod("SetElementsToDimension");
				if (!(method != null))
				{
					PropertyInfo property4 = type.GetProperty("ElementsToTag");
					if (!(property4 != null))
					{
						MethodInfo method2 = type.GetMethod("SetElements");
						if (method2 != null)
						{
							method2.Invoke(obj, new object[1] { list });
						}
					}
					else
					{
						try
						{
							property4.SetValue(obj, list);
						}
						catch
						{
						}
					}
				}
				else
				{
					method.Invoke(obj, new object[1] { list });
				}
				Type type2 = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.MultiReferenceAnnotation") ?? typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotation") ?? typeof(Rebar).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotation");
				if (type2 == null)
				{
					mcpToolResult_0.Error = "MultiReferenceAnnotation class khong duoc ho tro.";
					return;
				}
				Element element2 = null;
				string text = "";
				MethodInfo method3 = type2.GetMethod("Create", new Type[3]
				{
					typeof(Document),
					typeof(ElementId),
					type
				});
				if (method3 != null)
				{
					try
					{
						element2 = method3.Invoke(null, new object[3] { document_0, view.Id, obj }) as Element;
					}
					catch (Exception ex)
					{
						text = ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
						Console.WriteLine("MRA Create 3 fail: " + ((ex.InnerException != null) ? ex.InnerException.ToString() : ex.ToString()));
					}
				}
				if (element2 == null)
				{
					MethodInfo method4 = type2.GetMethod("Create", new Type[4]
					{
						typeof(Document),
						typeof(ElementId),
						typeof(ElementId),
						type
					});
					if (method4 != null && list.Count > 0)
					{
						try
						{
							element2 = method4.Invoke(null, new object[4]
							{
								document_0,
								view.Id,
								list[0],
								obj
							}) as Element;
						}
						catch (Exception ex2)
						{
							string text2 = ((ex2.InnerException == null) ? ex2.Message : ex2.InnerException.Message);
							text = ((!string.IsNullOrEmpty(text)) ? (text + " | " + text2) : text2);
							Console.WriteLine("MRA Create 4 fail: " + ((ex2.InnerException == null) ? ex2.ToString() : ex2.InnerException.ToString()));
						}
					}
				}
				if (element2 == null)
				{
					mcpToolResult_0.Error = "Tao MultiRebarAnnotation that bai: " + ((!string.IsNullOrEmpty(text)) ? text : "Unknown error");
					return;
				}
				mcpToolResult_0.Data["id"] = element2.Id.Value;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong the khoi tao MultiReferenceAnnotationOptions.";
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi khi tao MultiRebarAnnotation: " + ex3.Message;
		}
	}

	private static void TnQLpmTcVIs(object object_1, List<Curve> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Curve curve))
			{
				if (item is GeometryInstance geometryInstance)
				{
					TnQLpmTcVIs(geometryInstance.GetInstanceGeometry(), list_0);
				}
			}
			else if (curve.Reference != null)
			{
				list_0.Add(curve);
			}
		}
	}

	private static string qdULpjkTQPm(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string_0;
		}
		if (string_0.Contains("LINEAR"))
		{
			string[] array = string_0.Split(':');
			if (array.Length >= 4)
			{
				string text = array[1];
				string text2 = array[^1];
				if (text2.EndsWith("/0"))
				{
					return string_1 + ":" + text + ":1200100";
				}
				if (text2.EndsWith("/1"))
				{
					return string_1 + ":" + text + ":1200000";
				}
			}
		}
		return string_0;
	}

	private static void NSPLpNUmuQQ(string string_0, out int int_0, out string string_1, out double double_0)
	{
		int_0 = 2;
		string_1 = "20";
		double_0 = 150.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "^(\\d+)[dDФ](\\d+)");
		if (!match.Success)
		{
			Match match2 = Regex.Match(string_0, "(?:[dDФ](\\d+))?\\s*[aA](\\d+)");
			if (match2.Success)
			{
				if (match2.Groups[1].Success)
				{
					string_1 = match2.Groups[1].Value;
				}
				else
				{
					string_1 = "8";
				}
				double.TryParse(match2.Groups[2].Value, out double_0);
			}
			else
			{
				Match match3 = Regex.Match(string_0, "\\d+");
				if (match3.Success)
				{
					string_1 = match3.Value;
				}
			}
		}
		else
		{
			int.TryParse(match.Groups[1].Value, out int_0);
			string_1 = match.Groups[2].Value;
		}
	}

	[McpToolAttribute("revit_detail_beam_rebar", "Tu dong bo tri thep dam tren Tool Ve Thep Dam V1 chinh thong (ho tro nhieu lop thep chu, gia cuong goi/nhip, dai 3 vung, dai treo DP va tao thep 3D Revit).", "{\"type\":\"object\",\"properties\":{\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"beam_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"level_name\":{\"type\":\"string\"},\"top_bars\":{\"type\":\"string\",\"description\":\"Thep chu tren (1..3 lop), vi du '2T16' hoac '3D20+2D18'\"},\"bot_bars\":{\"type\":\"string\",\"description\":\"Thep chu duoi (1..3 lop), vi du '2T16' hoac '3D20+2D18'\"},\"top_add_bars\":{\"type\":\"string\",\"description\":\"Thep gia cuong goi tren, vi du '2T16' hoac '3D20'\"},\"bot_add_bars\":{\"type\":\"string\",\"description\":\"Thep gia cuong bung duoi, vi du '2T16' hoac '2D18'\"},\"stirrups\":{\"type\":\"string\",\"description\":\"Thep dai, vi du 'D8a100/200' hoac 'D6a100/200'\"},\"cover\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), mac dinh 25\"}}}", RequiresTransaction = false)]
	public static void pM9LpcFOymQ(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		BeamMcpTools.nK4CMMFuG9G(jtoken_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_detail_column_rebar", "Tu dong bo tri thep cot (thep goc, thep canh, dai hop, dai C/long kin, noi chong so le, phan loai nhieu nhom tiet dien/tang) tren Tool Ve Thep Cot V1 chinh thong.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current' | 'same_section' | 'by_section' | 'level' | 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"column_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"column_marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"target_section\":{\"type\":\"string\",\"description\":\"Loc theo tiet dien cot (mm), vi du '200x300' hoac '200x400'\"},\"level_name\":{\"type\":\"string\"},\"prefer_axis\":{\"type\":\"string\",\"description\":\"'long_side' (uu tien bo tri nhieu cay thep tren canh dai), 'short_side', hoac 'exact_bh'\"},\"main_bar_spec\":{\"type\":\"string\",\"description\":\"Quy cach thep chu (vi du '6D16', '8D20', '4D20+4D18')\"},\"corner_bars\":{\"type\":\"string\",\"description\":\"Thep goc, vi du '4D20'\"},\"side_bars\":{\"type\":\"string\",\"description\":\"Thep canh, vi du '4D18'\"},\"nb\":{\"type\":\"integer\"},\"nh\":{\"type\":\"integer\"},\"stirrups\":{\"type\":\"string\",\"description\":\"Thep dai cot, vi du 'D8a100/200'\"},\"auto_section_stirrup\":{\"type\":\"string\",\"description\":\"'none', 'auto_c', 'auto_closed'\"},\"cover\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), mac dinh 30\"},\"column_configs\":{\"type\":\"array\",\"description\":\"Danh sach cau hinh nhieu nhom tiet dien/mark/tang trong 1 lan goi\",\"items\":{\"type\":\"object\"}},\"draw_representative_only\":{\"type\":\"boolean\",\"description\":\"Tuy chon: giu nguyen nut 'Chi ve dai dien' tren UI neu khong truyen\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Mac dinh true (tao thep 3D ngay sau khi duyet); dat false neu chi cap nhat Canvas Preview\"}},\"required\":[]}", RequiresTransaction = false)]
	public static void mbQLpTI2dqL(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		ColumnWindowMcpTools.ieCCxsXyOrA(jtoken_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_detail_foundation_rebar", "Tu dong bo tri thep dai mong coc / mong don / mong be (lop duoi X/Y, lop tren, gia cuong dau coc, dai hong, chan cho, tao 3D va chup Canvas) tren Tool Ve Thep Mong Coc V1 chinh thong.", "{\"type\":\"object\",\"properties\":{\"apply_scope\":{\"type\":\"string\",\"description\":\"'selected_or_current' | 'checked' | 'all'\"},\"apply_to_all\":{\"type\":\"boolean\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"bot_x\":{\"type\":\"string\",\"description\":\"Thep lop duoi X, vi du 'D16a150'\"},\"bot_y\":{\"type\":\"string\",\"description\":\"Thep lop duoi Y, vi du 'D16a150'\"},\"x_bars\":{\"type\":\"string\",\"description\":\"Alias cua bot_x, vi du 'D16a150'\"},\"y_bars\":{\"type\":\"string\",\"description\":\"Alias cua bot_y, vi du 'D16a150'\"},\"top_x\":{\"type\":\"string\",\"description\":\"Thep lop tren X, vi du 'D12a200' hoac 'none'\"},\"top_y\":{\"type\":\"string\",\"description\":\"Thep lop tren Y, vi du 'D12a200'\"},\"reinforce\":{\"type\":\"string\",\"description\":\"Thep gia cuong, vi du 'D16a100'\"},\"auto_pile_reinforce\":{\"type\":\"boolean\"},\"side_h\":{\"type\":\"string\",\"description\":\"Dai bo hong ngang, vi du '3D12'\"},\"side_v\":{\"type\":\"string\",\"description\":\"Thep hong dung, vi du 'D12a200'\"},\"construction\":{\"type\":\"string\",\"description\":\"Thep chan cho, vi du 'D12a1000'\"},\"cover\":{\"type\":\"number\",\"description\":\"Lop be tong bao ve (mm), mac dinh 70\"},\"cover_bottom_mm\":{\"type\":\"number\"},\"cover_top_mm\":{\"type\":\"number\"},\"cover_side_mm\":{\"type\":\"number\"},\"create_3d_rebar\":{\"type\":\"boolean\",\"description\":\"Tao thep 3D Revit (mac dinh true)\"},\"capture_preview\":{\"type\":\"boolean\",\"description\":\"Chup anh PNG Canvas Preview (mac dinh true)\"}}}", RequiresTransaction = false)]
	public static void EN4Lp3A4cGI(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		FoundationWindowMcpTools.mBxCm8lhk5I(jtoken_0, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_detail_slab_rebar", "Tu dong bo tri thep san (lop duoi phuong X va Y)", "{\"type\":\"object\",\"properties\":{\"floor_id\":{\"type\":\"integer\"},\"layer_bottom_x\":{\"type\":\"string\",\"description\":\"Thep lop duoi X, vi du 'D10a150'\"},\"layer_bottom_y\":{\"type\":\"string\",\"description\":\"Thep lop duoi Y, vi du 'D10a150'\"},\"cover\":{\"type\":\"number\",\"description\":\"Lop bao ve (mm), mac dinh 15\"}},\"required\":[\"floor_id\"]}", RequiresTransaction = true)]
	public static void V1qLpZurBWV(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = ((JObject)object_1)["floor_id"];
			int int_ = ((jToken != null) ? jToken.Value<int>() : 0);
			if (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is Floor floor)
			{
				string text = ((JToken)object_1).Value<string>((object)"layer_bottom_x") ?? "D10a150";
				string text2 = ((JToken)object_1).Value<string>((object)"layer_bottom_y") ?? "D10a150";
				double num = (((JToken)object_1).Value<double?>((object)"cover") ?? 15.0) / 304.8;
				NSPLpNUmuQQ(text, out var int_2, out var string_, out var double_);
				NSPLpNUmuQQ(text2, out int_2, out var string_2, out var double_2);
				RebarBarType rebarBarType = xq0LpiNUXuN(document_0, string_);
				RebarBarType rebarBarType2 = xq0LpiNUXuN(document_0, string_2);
				if (rebarBarType == null || rebarBarType2 == null)
				{
					mcpToolResult_0.Error = "Khong tim thay loai thep san phu hop.";
					return;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)floor).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					mcpToolResult_0.Error = "Khong lay duoc BoundingBox cua san.";
					return;
				}
				double num2 = boundingBoxXYZ.Min.Z + num;
				double num3 = boundingBoxXYZ.Min.X + num;
				double num4 = boundingBoxXYZ.Max.X - num;
				double num5 = boundingBoxXYZ.Min.Y + num;
				double num6 = boundingBoxXYZ.Max.Y - num;
				List<int> list = new List<int>();
				XYZ endpoint = new XYZ(num3, num5, num2);
				XYZ endpoint2 = new XYZ(num4, num5, num2);
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType, null, null, floor, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint, endpoint2) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					double num7 = num6 - num5;
					if (num7 > double_2 / 304.8)
					{
						rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(double_2 / 304.8, num7, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					list.Add(rebar.Id.bqynAg4Pog4());
				}
				double num8 = ((!double.TryParse(string_, out var result)) ? 10.0 : result) / 304.8;
				XYZ endpoint3 = new XYZ(num3, num5, num2 + num8);
				XYZ endpoint4 = new XYZ(num3, num6, num2 + num8);
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType2, null, null, floor, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint3, endpoint4) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					double num9 = num4 - num3;
					if (!(num9 <= double_ / 304.8))
					{
						rebar2.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(double_ / 304.8, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					list.Add(rebar2.Id.bqynAg4Pog4());
				}
				mcpToolResult_0.Data["created_count"] = list.Count;
				mcpToolResult_0.Data["rebar_ids"] = JArray.FromObject(list);
				mcpToolResult_0.Data["message"] = $"Da bo tri thep san thanh cong: {text} (X), {text2} (Y). Tao {list.Count} bo thep.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay o San hop le.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi bo tri thep san: " + ex.Message;
		}
	}

	internal static bool Df7FG1wqXwGt1PErBWCP()
	{
		return jCHeX7wqrZRfv98To5vU == null;
	}
}
