using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class McnMongCocMcpTools
{
	internal static object RgNSF6waAPtEVNZL4G0G;

	[McpToolAttribute("revit_foundation_mcn_detail", "Tao va ghi chu MCN (mat cat ngang) Mong coc: Dim chieu cao/canh duoi, cao do, tag thep, net ngat, coc 2D. Dau vao: view_ids (Section/Sheet co san) HOAC foundation_ids/marks (tool tu tao Section qua tam mong). Goi lai McnMongCocService.Run co san. CANH BAO: cleanup mac dinh xoa tag/dim/detail line/detail item cu trong view. Tra ve view_ids.", "{\"type\":\"object\",\"properties\":{\"view_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Section view hoac Sheet (lay cac section tren sheet) da co\"},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Id mong can tao MCN moi\"},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Mark mong (ALL_MODEL_MARK) can tao MCN moi\"},\"direction\":{\"type\":\"string\",\"enum\":[\"auto\",\"x\",\"y\",\"both\"],\"description\":\"Huong cat khi tao section moi. x = mat cat the hien be rong theo X; y = theo Y; auto = giong tool goc\"},\"section_type_name\":{\"type\":\"string\",\"description\":\"Ten ViewFamilyType Section/Detail (mac dinh: Section dau tien)\"},\"view_template_id\":{\"type\":\"integer\"},\"view_template_name\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le view, VD 25\"},\"offset_mm\":{\"type\":\"number\",\"description\":\"Mo rong crop quanh mong (mac dinh 300)\"},\"bottom_extra_mm\":{\"type\":\"number\",\"description\":\"Mo rong them phia duoi de thay coc (mac dinh 1000)\"},\"name_template\":{\"type\":\"string\",\"description\":\"Mau ten view, {mark} {dir} (mac dinh 'MCN {mark}{dir}')\"},\"config_name\":{\"type\":\"string\",\"description\":\"Ten config da luu cua tool MCN Mong coc (VD Default)\"},\"foundation_type_name\":{\"type\":\"string\"},\"dim_height\":{\"type\":\"boolean\"},\"dim_bottom\":{\"type\":\"boolean\"},\"spot_elevation\":{\"type\":\"boolean\"},\"tag_mode\":{\"type\":\"integer\",\"description\":\"0: gom phai, 1: tren & duoi\"},\"tag_top\":{\"type\":\"boolean\"},\"tag_bottom\":{\"type\":\"boolean\"},\"tag_side\":{\"type\":\"boolean\"},\"tag_vertical\":{\"type\":\"boolean\"},\"break_line\":{\"type\":\"boolean\"},\"place_2d_pile\":{\"type\":\"boolean\"},\"cleanup\":{\"type\":\"boolean\"},\"settings\":{\"type\":\"object\",\"description\":\"Override truc tiep thuoc tinh McnMongCocSettings (VD {\\\"DimOffsetHeight\\\":300})\"}}}", RequiresTransaction = false)]
	public static void qn2CeJJb5N0(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object_1 = object_1 ?? new JObject();
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument != null && document_0 != null)
			{
				JArray jArray = new JArray();
				McnMongCocSettings gF9P4lVISTq = jP8Ce6KpWJE<McnMongCocSettings>("McnMongCoc", ((JToken)object_1).Value<string>((object)"config_name"), ((JObject)object_1)["settings"] as JObject, jArray);
				NVPCeQh0LiP((JToken)object_1, "dim_height", (bool v) =>
				{
					gF9P4lVISTq.IsCreateDimHeight = v;
				});
				NVPCeQh0LiP((JToken)object_1, "dim_bottom", (bool v) =>
				{
					gF9P4lVISTq.IsCreateDimBottom = v;
				});
				NVPCeQh0LiP((JToken)object_1, "spot_elevation", (bool v) =>
				{
					gF9P4lVISTq.IsCreateSpotElevation = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_top", (bool v) =>
				{
					gF9P4lVISTq.IsTagTopRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_bottom", (bool v) =>
				{
					gF9P4lVISTq.IsTagBottomRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_side", (bool v) =>
				{
					gF9P4lVISTq.IsTagSideRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_vertical", (bool v) =>
				{
					gF9P4lVISTq.IsTagVerticalRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "break_line", (bool v) =>
				{
					gF9P4lVISTq.IsCreateBreakLine = v;
				});
				NVPCeQh0LiP((JToken)object_1, "place_2d_pile", (bool v) =>
				{
					gF9P4lVISTq.IsPlace2DPile = v;
				});
				NVPCeQh0LiP((JToken)object_1, "cleanup", (bool v) =>
				{
					gF9P4lVISTq.CleanupTags = v;
					gF9P4lVISTq.CleanupDimensions = v;
					gF9P4lVISTq.CleanupDetailLines = v;
					gF9P4lVISTq.CleanupDetailComponents = v;
				});
				int? num = ((JToken)object_1).Value<int?>((object)"tag_mode");
				if (num.HasValue)
				{
					gF9P4lVISTq.TagOptionMode = ((num.Value == 1) ? 1 : 0);
				}
				string text = ((JToken)object_1).Value<string>((object)"foundation_type_name");
				if (!string.IsNullOrWhiteSpace(text))
				{
					gF9P4lVISTq.SelectedFoundationTypeName = text;
				}
				MsNCeBCvhKm(document_0, gF9P4lVISTq);
				string selectedFoundationTypeName = gF9P4lVISTq.SelectedFoundationTypeName;
				List<KeyValuePair<ViewSection, string>> list = new List<KeyValuePair<ViewSection, string>>();
				JArray jArray2 = new JArray();
				foreach (long item in yUYCew9H1S7((JObject)object_1, "view_ids"))
				{
					Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item));
					if (element is ViewSheet viewSheet)
					{
						int num2 = 0;
						foreach (ElementId allViewport in viewSheet.GetAllViewports())
						{
							if (document_0.GetElement(allViewport) is Viewport viewport && document_0.GetElement(viewport.ViewId) is ViewSection { IsTemplate: false } viewSection)
							{
								list.Add(new KeyValuePair<ViewSection, string>(viewSection, null));
								num2++;
							}
						}
						if (num2 == 0)
						{
							jArray.Add("Sheet " + item + " khong co Section view.");
						}
					}
					else if (element is ViewSection { IsTemplate: false } viewSection2)
					{
						list.Add(new KeyValuePair<ViewSection, string>(viewSection2, null));
					}
					else
					{
						jArray.Add("view_id " + item + " khong phai Section/Sheet.");
					}
				}
				List<Element> list2 = uhvCefihtuH(document_0, (JObject)object_1, jArray);
				using TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP: MCN Mong coc");
				transactionGroup.Start();
				if (list2.Count > 0)
				{
					ViewFamilyType viewFamilyType = xcuCeIoHAxn(document_0, ((JToken)object_1).Value<string>((object)"section_type_name"));
					if (viewFamilyType != null)
					{
						View view = ux4CeykT8xC(document_0, (JToken)object_1);
						int? num3 = ((JToken)object_1).Value<int?>((object)"scale");
						double double_ = (((JToken)object_1).Value<double?>((object)"offset_mm") ?? 300.0) / 304.8;
						double double_2 = (((JToken)object_1).Value<double?>((object)"bottom_extra_mm") ?? 1000.0) / 304.8;
						string text2 = (((JToken)object_1).Value<string>((object)"direction") ?? "auto").Trim().ToLowerInvariant();
						string text3 = ((JToken)object_1).Value<string>((object)"name_template");
						if (string.IsNullOrWhiteSpace(text3))
						{
							text3 = "MCN {mark}{dir}";
						}
						using Transaction transaction = new Transaction(document_0, "MCP: Tao Section MCN Mong");
						transaction.Start();
						foreach (Element item2 in list2)
						{
							try
							{
								string newValue = zi0Ce0djhQY(item2);
								string value = w6PCe2VE72n(document_0, item2);
								List<XYZ> list3 = LroCeSLKlr5(document_0, item2, text2);
								for (int num4 = 0; num4 < list3.Count; num4++)
								{
									XYZ xyz_ = list3[num4];
									string newValue2;
									if (text2 == "both")
									{
										newValue2 = ((num4 == 0) ? "-X" : "-Y");
									}
									else
									{
										newValue2 = "";
									}
									ViewSection viewSection3 = k7cCe1WrTmA(document_0, item2, viewFamilyType, xyz_, double_, double_2);
									if (viewSection3 == null)
									{
										jArray.Add("Khong tao duoc section cho mong " + item2.Id.bqynAg4Pog4());
										continue;
									}
									if (view != null)
									{
										try
										{
											viewSection3.ViewTemplateId = view.Id;
										}
										catch
										{
										}
									}
									if (num3.HasValue && num3.Value > 0)
									{
										try
										{
											viewSection3.Scale = num3.Value;
										}
										catch
										{
										}
									}
									lAfCeaUSfoj(viewSection3, text3.Replace("{mark}", newValue).Replace("{dir}", newValue2));
									jArray2.Add(viewSection3.Id.bqynAg4Pog4());
									list.Add(new KeyValuePair<ViewSection, string>(viewSection3, value));
								}
							}
							catch (Exception ex)
							{
								jArray.Add("Mong " + item2.Id.bqynAg4Pog4() + ": " + ex.Message);
							}
						}
						transaction.Commit();
					}
					else
					{
						jArray.Add("Khong tim thay ViewFamilyType Section -> bo qua tao view moi.");
					}
				}
				if (list.Count == 0)
				{
					transactionGroup.RollBack();
					mcpToolResult_0.Data["warnings"] = jArray;
					mcpToolResult_0.Error = "Khong co view MCN nao de xu ly (can view_ids hoac foundation_ids/marks hop le).";
					return;
				}
				McnMongCocAnnotator ptwLISiGKCofAy6EX3t3 = new McnMongCocAnnotator(uIDocument, gF9P4lVISTq);
				JArray jArray3 = new JArray();
				JArray jArray4 = new JArray();
				HashSet<long> hashSet = new HashSet<long>();
				foreach (KeyValuePair<ViewSection, string> item3 in list)
				{
					ViewSection key = item3.Key;
					long num5 = key.Id.bqynAg4Pog4();
					if (!hashSet.Add(num5))
					{
						continue;
					}
					try
					{
						if (!RmKCeKHDTTv(document_0, key))
						{
							jArray4.Add(new JObject
							{
								["view_id"] = num5,
								["error"] = "Khong thay mong trong view"
							});
							continue;
						}
						McnMongCocSettings mcnMongCocSettings = gF9P4lVISTq;
						string selectedFoundationTypeName2;
						if (string.IsNullOrWhiteSpace(text))
						{
							selectedFoundationTypeName2 = ((!string.IsNullOrWhiteSpace(item3.Value)) ? item3.Value : selectedFoundationTypeName);
						}
						else
						{
							selectedFoundationTypeName2 = text;
						}
						mcnMongCocSettings.SelectedFoundationTypeName = selectedFoundationTypeName2;
						int num6 = uN9CeEmYiGG(document_0, key);
						ptwLISiGKCofAy6EX3t3.I1jiG4QAMWi(key);
						int num7 = uN9CeEmYiGG(document_0, key);
						JObject jObject = new JObject
						{
							["view_id"] = num5,
							["view_name"] = key.Name,
							["annotations_before"] = num6,
							["annotations_after"] = num7
						};
						if (num7 <= 0)
						{
							jObject["error"] = "Khong tao duoc ghi chu (xem %AppData%\\HtStructural\\McnMongCoc\\McnMongCoc.log)";
							jArray4.Add(jObject);
						}
						else
						{
							jArray3.Add(jObject);
						}
					}
					catch (Exception ex2)
					{
						jArray4.Add(new JObject
						{
							["view_id"] = num5,
							["error"] = ex2.Message
						});
					}
				}
				transactionGroup.Assimilate();
				object[] content = jArray3.Select((JToken d) => d["view_id"]).ToArray();
				JArray value2 = new JArray(content);
				mcpToolResult_0.Data["view_ids"] = value2;
				mcpToolResult_0.Data["created_view_ids"] = jArray2;
				mcpToolResult_0.Data["done"] = jArray3;
				mcpToolResult_0.Data["failed"] = jArray4;
				mcpToolResult_0.Data["warnings"] = jArray;
				mcpToolResult_0.Data["message"] = "MCN Mong: thanh cong " + jArray3.Count + " view, loi " + jArray4.Count + ", tao moi " + jArray2.Count + " view.";
				mcpToolResult_0.Success = jArray3.Count > 0 || jArray2.Count > 0;
				if (!mcpToolResult_0.Success)
				{
					mcpToolResult_0.Error = "Khong ghi chu duoc view MCN nao.";
				}
				return;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi MCN Mong coc: " + ex3.Message;
		}
	}

	[McpToolAttribute("revit_foundation_plan_detail", "Chay MBCT Mong coc (mat bang chi tiet) tren Plan/Callout view: Dim mep mong-luoi truc, dim coc, dim bao, tag thep 4 lop (TopX/TopY/BotX/BotY), Bending Detail, net ngat dam/san. Ho tro loc theo marks/foundation_ids va auto_create_callout de tu dong tao Callout/Cropped Plan View rieng cho tung mong. Goi lai MbCtMongCocService.Run co san. CANH BAO: cleanup mac dinh xoa tag/dim/detail cu trong view.", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\",\"description\":\"Plan/Callout/Section view hoac Sheet. Bo trong = active view\"},\"view_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"foundation_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Id cac mong muc tieu (lay loai mong hoac tao callout cho tung mong khi auto_create_callout=true)\"},\"marks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Mark mong (ALL_MODEL_MARK) muc tieu\"},\"auto_create_callout\":{\"type\":\"boolean\",\"description\":\"Tu dong tao cropped Plan/Callout view cho tung mong trong foundation_ids/marks va gan TargetFoundationElementId\"},\"plan_type_name\":{\"type\":\"string\",\"description\":\"Ten ViewFamilyType Plan khi auto_create_callout\"},\"view_template_id\":{\"type\":\"integer\"},\"view_template_name\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le view khi auto_create_callout\"},\"offset_mm\":{\"type\":\"number\",\"description\":\"Mo rong crop quanh mong khi auto_create_callout (mac dinh 1200)\"},\"name_template\":{\"type\":\"string\",\"description\":\"Mau ten view khi auto_create_callout, {mark} (mac dinh 'MBCT {mark}')\"},\"foundation_type_name\":{\"type\":\"string\"},\"config_name\":{\"type\":\"string\",\"description\":\"Ten config da luu cua tool MBCT Mong coc\"},\"grid_dim\":{\"type\":\"boolean\"},\"pile_dim\":{\"type\":\"boolean\"},\"outer_dim\":{\"type\":\"boolean\"},\"grid_dim_top_right\":{\"type\":\"boolean\"},\"auto_rotate_dim\":{\"type\":\"boolean\"},\"tag_bottom_x\":{\"type\":\"boolean\"},\"tag_bottom_y\":{\"type\":\"boolean\"},\"tag_top_x\":{\"type\":\"boolean\"},\"tag_top_y\":{\"type\":\"boolean\"},\"bending_detail\":{\"type\":\"boolean\"},\"break_line\":{\"type\":\"boolean\"},\"cleanup\":{\"type\":\"boolean\"},\"settings\":{\"type\":\"object\",\"description\":\"Override truc tiep thuoc tinh MbCtMongCocSettings\"}}}", RequiresTransaction = false)]
	public static void a8VCeDxVCMG(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object_1 = object_1 ?? new JObject();
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument != null && document_0 != null)
			{
				JArray jArray = new JArray();
				MbCtMongCocSettings QlPP4JVwn6p = jP8Ce6KpWJE<MbCtMongCocSettings>("MbCtMongCoc", ((JToken)object_1).Value<string>((object)"config_name"), ((JObject)object_1)["settings"] as JObject, jArray);
				NVPCeQh0LiP((JToken)object_1, "grid_dim", (bool v) =>
				{
					QlPP4JVwn6p.IsCreateGridDim = v;
				});
				NVPCeQh0LiP((JToken)object_1, "pile_dim", (bool v) =>
				{
					QlPP4JVwn6p.IsCreatePileDim = v;
				});
				NVPCeQh0LiP((JToken)object_1, "outer_dim", (bool v) =>
				{
					QlPP4JVwn6p.IsCreateOuterDim = v;
				});
				NVPCeQh0LiP((JToken)object_1, "grid_dim_top_right", (bool v) =>
				{
					QlPP4JVwn6p.IsCreateGridDimTopRight = v;
				});
				NVPCeQh0LiP((JToken)object_1, "auto_rotate_dim", (bool v) =>
				{
					QlPP4JVwn6p.IsAutoRotateDim = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_bottom_x", (bool v) =>
				{
					QlPP4JVwn6p.IsTagBottomXRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_bottom_y", (bool v) =>
				{
					QlPP4JVwn6p.IsTagBottomYRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_top_x", (bool v) =>
				{
					QlPP4JVwn6p.IsTagTopXRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "tag_top_y", (bool v) =>
				{
					QlPP4JVwn6p.IsTagTopYRebar = v;
				});
				NVPCeQh0LiP((JToken)object_1, "bending_detail", (bool v) =>
				{
					QlPP4JVwn6p.IsCreateBendingDetail = v;
				});
				NVPCeQh0LiP((JToken)object_1, "break_line", (bool v) =>
				{
					QlPP4JVwn6p.IsCreateBreakLine = v;
				});
				NVPCeQh0LiP((JToken)object_1, "cleanup", (bool v) =>
				{
					QlPP4JVwn6p.CleanupTags = v;
					QlPP4JVwn6p.CleanupDimensions = v;
					QlPP4JVwn6p.CleanupDetailLines = v;
					QlPP4JVwn6p.CleanupDetailComponents = v;
				});
				bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"auto_create_callout") == true;
				List<Element> list = uhvCefihtuH(document_0, (JObject)object_1, jArray);
				string text = ((JToken)object_1).Value<string>((object)"foundation_type_name");
				string text2 = text;
				if (string.IsNullOrWhiteSpace(text2) && list.Count > 0)
				{
					text2 = w6PCe2VE72n(document_0, list[0]);
					if (!valueOrDefault && list.Count > 1)
					{
						jArray.Add("MBCT chi xu ly 1 mong lon nhat moi view; dung loai mong cua mong dau tien hoac bat auto_create_callout=true.");
					}
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					QlPP4JVwn6p.SelectedFoundationTypeName = text2;
				}
				Bb4CeGEciBB(document_0, QlPP4JVwn6p);
				string selectedFoundationTypeName = QlPP4JVwn6p.SelectedFoundationTypeName;
				List<long> list2 = yUYCew9H1S7((JObject)object_1, "view_ids");
				long? num = ((JToken)object_1).Value<long?>((object)"view_id");
				if (num.HasValue && num.Value > 0L)
				{
					list2.Insert(0, num.Value);
				}
				JArray jArray2 = new JArray();
				List<KeyValuePair<View, Element>> list3 = new List<KeyValuePair<View, Element>>();
				using TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP: MBCT Mong coc");
				transactionGroup.Start();
				if (valueOrDefault)
				{
					if (list.Count == 0)
					{
						transactionGroup.RollBack();
						mcpToolResult_0.Data["warnings"] = jArray;
						mcpToolResult_0.Error = "Can truyen foundation_ids hoac marks hop le khi auto_create_callout=true.";
						return;
					}
					ViewPlan viewPlan = null;
					foreach (long item in list2)
					{
						if (document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item)) is ViewPlan { IsTemplate: false } viewPlan2)
						{
							viewPlan = viewPlan2;
							break;
						}
					}
					if (viewPlan == null && document_0.ActiveView is ViewPlan { IsTemplate: false } viewPlan3)
					{
						viewPlan = viewPlan3;
					}
					View view = ux4CeykT8xC(document_0, (JToken)object_1);
					int? num2 = ((JToken)object_1).Value<int?>((object)"scale");
					double double_ = (((JToken)object_1).Value<double?>((object)"offset_mm") ?? 1200.0) / 304.8;
					string string_ = ((JToken)object_1).Value<string>((object)"plan_type_name");
					string text3 = ((JToken)object_1).Value<string>((object)"name_template");
					if (string.IsNullOrWhiteSpace(text3))
					{
						text3 = "MBCT {mark}";
					}
					using Transaction transaction = new Transaction(document_0, "MCP: Tao Callout/Plan MBCT Mong");
					transaction.Start();
					foreach (Element item2 in list)
					{
						try
						{
							ViewPlan viewPlan4 = IS4CeqRG224(document_0, item2, viewPlan, string_, double_);
							if (viewPlan4 != null)
							{
								if (view != null)
								{
									try
									{
										viewPlan4.ViewTemplateId = view.Id;
									}
									catch
									{
									}
								}
								if (num2.HasValue && num2.Value > 0)
								{
									try
									{
										viewPlan4.Scale = num2.Value;
									}
									catch
									{
									}
								}
								lAfCeaUSfoj(viewPlan4, text3.Replace("{mark}", zi0Ce0djhQY(item2)));
								jArray2.Add(viewPlan4.Id.bqynAg4Pog4());
								list3.Add(new KeyValuePair<View, Element>(viewPlan4, item2));
							}
							else
							{
								jArray.Add("Khong tao duoc Callout/Plan view cho mong " + item2.Id.bqynAg4Pog4());
							}
						}
						catch (Exception ex)
						{
							jArray.Add("Tao Callout mong " + item2.Id.bqynAg4Pog4() + ": " + ex.Message);
						}
					}
					transaction.Commit();
				}
				else
				{
					List<View> list4 = new List<View>();
					if (list2.Count == 0)
					{
						n1pCe416cZj(document_0, document_0.ActiveView, QlPP4JVwn6p.SelectedFoundationTypeName, list4, jArray);
					}
					foreach (long item3 in list2)
					{
						n1pCe416cZj(document_0, document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item3)) as View, QlPP4JVwn6p.SelectedFoundationTypeName, list4, jArray);
					}
					list4 = (from v in list4
						group v by v.Id.bqynAg4Pog4() into g
						select g.First()).ToList();
					Element value = ((list.Count != 1) ? null : list[0]);
					foreach (View item4 in list4)
					{
						list3.Add(new KeyValuePair<View, Element>(item4, value));
					}
				}
				if (list3.Count != 0)
				{
					JArray jArray3 = new JArray();
					JArray jArray4 = new JArray();
					HashSet<long> hashSet = new HashSet<long>();
					MbCtMongCocAnnotator mbCtMongCocAnnotator2 = new MbCtMongCocAnnotator(uIDocument, QlPP4JVwn6p);
					foreach (KeyValuePair<View, Element> item5 in list3)
					{
						View key = item5.Key;
						Element value2 = item5.Value;
						long num3 = key.Id.bqynAg4Pog4();
						if (!hashSet.Add(num3))
						{
							continue;
						}
						try
						{
							if (!RmKCeKHDTTv(document_0, key))
							{
								jArray4.Add(new JObject
								{
									["view_id"] = num3,
									["error"] = "Khong thay mong trong view"
								});
								continue;
							}
							mbCtMongCocAnnotator2.TargetFoundationElementId = ((value2 == null) ? ElementId.InvalidElementId : value2.Id);
							if (value2 == null || !string.IsNullOrWhiteSpace(text))
							{
								QlPP4JVwn6p.SelectedFoundationTypeName = selectedFoundationTypeName;
							}
							else
							{
								QlPP4JVwn6p.SelectedFoundationTypeName = w6PCe2VE72n(document_0, value2);
							}
							int num4 = uN9CeEmYiGG(document_0, key);
							mbCtMongCocAnnotator2.XOxiu239SWK(key);
							int num5 = uN9CeEmYiGG(document_0, key);
							JObject jObject = new JObject
							{
								["view_id"] = num3,
								["view_name"] = key.Name,
								["target_foundation_id"] = value2?.Id.HRlnAakAwKx() ?? (-1L),
								["annotations_before"] = num4,
								["annotations_after"] = num5
							};
							if (num5 <= 0)
							{
								jObject["error"] = "Khong tao duoc ghi chu";
								jArray4.Add(jObject);
							}
							else
							{
								jArray3.Add(jObject);
							}
						}
						catch (Exception ex2)
						{
							jArray4.Add(new JObject
							{
								["view_id"] = num3,
								["error"] = ex2.Message
							});
						}
						finally
						{
							mbCtMongCocAnnotator2.TargetFoundationElementId = ElementId.InvalidElementId;
						}
					}
					transactionGroup.Assimilate();
					JObject data = mcpToolResult_0.Data;
					object[] content = jArray3.Select((JToken d) => d["view_id"]).ToArray();
					data["view_ids"] = new JArray(content);
					mcpToolResult_0.Data["created_view_ids"] = jArray2;
					mcpToolResult_0.Data["done"] = jArray3;
					mcpToolResult_0.Data["failed"] = jArray4;
					mcpToolResult_0.Data["warnings"] = jArray;
					mcpToolResult_0.Data["foundation_type_name"] = QlPP4JVwn6p.SelectedFoundationTypeName ?? "";
					mcpToolResult_0.Data["message"] = "MBCT Mong: thanh cong " + jArray3.Count + " view, loi " + jArray4.Count + ", tao moi " + jArray2.Count + " view.";
					mcpToolResult_0.Success = jArray3.Count > 0 || jArray2.Count > 0;
					if (!mcpToolResult_0.Success)
					{
						mcpToolResult_0.Error = "Khong chay duoc MBCT tren view nao.";
					}
				}
				else
				{
					transactionGroup.RollBack();
					mcpToolResult_0.Data["warnings"] = jArray;
					mcpToolResult_0.Error = "Khong co Plan/Callout/Section view hop le de chay MBCT.";
				}
				return;
			}
			mcpToolResult_0.Error = "Khong co tai lieu Revit dang mo.";
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi MBCT Mong coc: " + ex3.Message;
		}
	}

	private static string wgpCebWDELp(Document document_0, string string_0)
	{
		List<DimensionType> list = (from DimensionType d in new FilteredElementCollector(document_0).OfClass(typeof(DimensionType))
			where d.StyleType == DimensionStyleType.Linear || d.StyleType == DimensionStyleType.LinearFixed
			select d).ToList();
		if (list.Count == 0)
		{
			return string_0;
		}
		if (!string.IsNullOrWhiteSpace(string_0) && list.Any((DimensionType d) => d.Name == string_0))
		{
			return string_0;
		}
		return (list.FirstOrDefault((DimensionType d) => d.Name.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.FirstOrDefault((DimensionType d) => d.Name.IndexOf("Linear", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.First()).Name;
	}

	private static string gSsCevsjWPD(Document document_0, string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_RebarTags).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			if (string.IsNullOrWhiteSpace(string_0) || !list.Any((FamilySymbol t) => t.Name == string_0 || t.FamilyName + ": " + t.Name == string_0 || t.FamilyName + ":" + t.Name == string_0))
			{
				return list[0].Name;
			}
			return string_0;
		}
		return string_0;
	}

	private static void MsNCeBCvhKm(Document document_0, McnMongCocSettings mcnMongCocSettings_0)
	{
		if (mcnMongCocSettings_0 != null && document_0 != null)
		{
			mcnMongCocSettings_0.SelectedDimTypeName = wgpCebWDELp(document_0, mcnMongCocSettings_0.SelectedDimTypeName);
			mcnMongCocSettings_0.SelectedMainTagTypeName = gSsCevsjWPD(document_0, mcnMongCocSettings_0.SelectedMainTagTypeName);
			mcnMongCocSettings_0.SelectedLeftTagTypeName = gSsCevsjWPD(document_0, mcnMongCocSettings_0.SelectedLeftTagTypeName);
			mcnMongCocSettings_0.SelectedRightTagTypeName = gSsCevsjWPD(document_0, mcnMongCocSettings_0.SelectedRightTagTypeName);
			mcnMongCocSettings_0.SelectedSideTagTypeName = gSsCevsjWPD(document_0, mcnMongCocSettings_0.SelectedSideTagTypeName);
			mcnMongCocSettings_0.SelectedVerticalTagTypeName = gSsCevsjWPD(document_0, mcnMongCocSettings_0.SelectedVerticalTagTypeName);
		}
	}

	private static void Bb4CeGEciBB(Document document_0, MbCtMongCocSettings mbCtMongCocSettings_0)
	{
		if (mbCtMongCocSettings_0 != null && document_0 != null)
		{
			mbCtMongCocSettings_0.SelectedDimTypeName = wgpCebWDELp(document_0, mbCtMongCocSettings_0.SelectedDimTypeName);
			mbCtMongCocSettings_0.SelectedMainTagTypeName = gSsCevsjWPD(document_0, mbCtMongCocSettings_0.SelectedMainTagTypeName);
			mbCtMongCocSettings_0.SelectedSecondaryTagTypeName = gSsCevsjWPD(document_0, mbCtMongCocSettings_0.SelectedSecondaryTagTypeName);
		}
	}

	private static List<long> yUYCew9H1S7(JObject jobject_0, string string_0)
	{
		List<long> list = new List<long>();
		if (jobject_0?[string_0] is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				try
				{
					long num = item.Value<long>();
					if (num > 0L)
					{
						list.Add(num);
					}
				}
				catch
				{
				}
			}
		}
		return list;
	}

	private static void NVPCeQh0LiP(JToken jtoken_0, object object_1, Action<bool> action_0)
	{
		bool? flag = jtoken_0?.Value<bool?>(object_1);
		if (flag.HasValue)
		{
			action_0(flag.Value);
		}
	}

	private static T jP8Ce6KpWJE<T>(string string_0, string string_1, JToken jtoken_0, JArray jarray_0) where T : class, new()
	{
		T val = null;
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			try
			{
				string path = Path.Combine(VDHCeXHoXJ4(string_0), string_1.Trim() + ".json");
				if (!File.Exists(path))
				{
					jarray_0.Add("Khong tim thay config '" + string_1 + "' -> dung mac dinh.");
				}
				else
				{
					val = JsonConvert.DeserializeObject<T>(File.ReadAllText(path, Encoding.UTF8));
				}
			}
			catch (Exception ex)
			{
				jarray_0.Add("Loi doc config: " + ex.Message);
			}
		}
		if (val == null)
		{
			val = new T();
		}
		if (jtoken_0 != null && jtoken_0.HasValues)
		{
			try
			{
				JsonConvert.PopulateObject(jtoken_0.ToString(), val);
			}
			catch (Exception ex2)
			{
				jarray_0.Add("Loi override settings: " + ex2.Message);
			}
		}
		return val;
	}

	private static string VDHCeXHoXJ4(string string_0)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", string_0);
		try
		{
			string path = Path.Combine(text, "machine.json");
			if (File.Exists(path))
			{
				string text2 = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)).Value<string>("ConfigFolderPath");
				if (!string.IsNullOrEmpty(text2) && Directory.Exists(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return text;
	}

	private static string zi0Ce0djhQY(Element element_0)
	{
		string text = null;
		try
		{
			text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return "ID_" + element_0.Id.bqynAg4Pog4();
		}
		return text.Trim();
	}

	private static string w6PCe2VE72n(Document document_0, Element element_0)
	{
		string text = null;
		try
		{
			text = document_0.GetElement(element_0.GetTypeId())?.Name;
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			return element_0.Name;
		}
		return text;
	}

	private static List<Element> uhvCefihtuH(Document document_0, JObject jobject_0, JArray jarray_0)
	{
		List<Element> list = new List<Element>();
		HashSet<long> hashSet = new HashSet<long>();
		foreach (long item in yUYCew9H1S7(jobject_0, "foundation_ids"))
		{
			Element element = document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(item));
			if (element == null || element.Category == null || element.Category.Id.bqynAg4Pog4() != -2001300L)
			{
				jarray_0.Add("foundation_id " + item + " khong phai Structural Foundation.");
			}
			else if (hashSet.Add(item))
			{
				list.Add(element);
			}
		}
		if (jobject_0?["marks"] is JArray { Count: >0 } jArray)
		{
			HashSet<string> hashSet2 = new HashSet<string>(from m in jArray.Select((JToken m) =>
				{
					object obj2;
					if (m != null)
					{
						obj2 = m.ToString();
						if (obj2 != null)
						{
							goto IL_0017;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
					goto IL_0017;
					IL_0017:
					return ((string)obj2).Trim();
				})
				where m.Length > 0
				select m, StringComparer.OrdinalIgnoreCase);
			HashSet<string> w20PE0x1UDj = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (Element item2 in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
			{
				string text = null;
				try
				{
					text = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				}
				catch
				{
				}
				if (!string.IsNullOrWhiteSpace(text) && hashSet2.Contains(text.Trim()))
				{
					w20PE0x1UDj.Add(text.Trim());
					if (hashSet.Add(item2.Id.bqynAg4Pog4()))
					{
						list.Add(item2);
					}
				}
			}
			foreach (string item3 in hashSet2.Where((string w) => !w20PE0x1UDj.Contains(w)))
			{
				jarray_0.Add("Khong tim thay mong co Mark '" + item3 + "'.");
			}
		}
		return list;
	}

	private static ViewFamilyType xcuCeIoHAxn(Document document_0, string string_0)
	{
		List<ViewFamilyType> source = (from ViewFamilyType t in new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType))
			where t.ViewFamily == ViewFamily.Section || t.ViewFamily == ViewFamily.Detail
			select t).ToList();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			ViewFamilyType viewFamilyType = source.FirstOrDefault((ViewFamilyType t) => string.Equals(t.Name, string_0.Trim(), StringComparison.OrdinalIgnoreCase));
			if (viewFamilyType != null)
			{
				return viewFamilyType;
			}
		}
		return source.FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.Section) ?? source.FirstOrDefault();
	}

	private static View ux4CeykT8xC(Document document_0, JToken jtoken_0)
	{
		long? num = jtoken_0.Value<long?>("view_template_id");
		if (!num.HasValue || num.Value <= 0L || !(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(num.Value)) is View { IsTemplate: not false } view))
		{
			string rY7PESUBMjM = jtoken_0.Value<string>("view_template_name");
			if (string.IsNullOrWhiteSpace(rY7PESUBMjM))
			{
				return null;
			}
			return new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.IsTemplate && string.Equals(v.Name, rY7PESUBMjM.Trim(), StringComparison.OrdinalIgnoreCase));
		}
		return view;
	}

	private static List<XYZ> LroCeSLKlr5(object object_1, Element element_0, string string_0)
	{
		KwTCeWNFUjB(element_0, out var PsFPE1aG6bA, out var XMfPE7L67af);
		List<XYZ> list = new List<XYZ>();
		switch (string_0)
		{
		default:
		{
			List<XYZ> list2 = V4qCeuPEya7(element_0);
			if (list2.Count <= 0)
			{
				list.Add(XMfPE7L67af);
				break;
			}
			double num = list2.Max((XYZ pt) => pt.DotProduct(PsFPE1aG6bA)) - list2.Min((XYZ pt) => pt.DotProduct(PsFPE1aG6bA));
			double num2 = list2.Max((XYZ pt) => pt.DotProduct(XMfPE7L67af)) - list2.Min((XYZ pt) => pt.DotProduct(XMfPE7L67af));
			if (num >= num2)
			{
				list.Add(XMfPE7L67af);
			}
			else
			{
				list.Add(PsFPE1aG6bA);
			}
			break;
		}
		case "x":
			list.Add(XMfPE7L67af);
			break;
		case "y":
			list.Add(PsFPE1aG6bA);
			break;
		case "both":
			list.Add(XMfPE7L67af);
			list.Add(PsFPE1aG6bA);
			break;
		}
		return list;
	}

	private static void KwTCeWNFUjB(Element element_0, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = XYZ.BasisX;
		xyz_1 = XYZ.BasisY;
		if (element_0 == null)
		{
			return;
		}
		if (element_0 is FamilyInstance familyInstance)
		{
			try
			{
				Transform transform = familyInstance.GetTransform();
				XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
				if (!(xYZ.GetLength() <= 0.0001))
				{
					xYZ = xYZ.Normalize();
					if (((Math.Abs(Math.Abs(xYZ.X) - 1.0) >= 0.0001 || Math.Abs(xYZ.Y) >= 0.0001) && (!(Math.Abs(xYZ.X) < 0.0001) || !(Math.Abs(Math.Abs(xYZ.Y) - 1.0) < 0.0001))) || Math.Abs(xYZ.Y) > 0.0001)
					{
						xyz_0 = xYZ;
						xyz_1 = XYZ.BasisZ.CrossProduct(xyz_0).Normalize();
						return;
					}
				}
			}
			catch
			{
			}
		}
		try
		{
			Solid solid = g5nCe8GlYGl(element_0);
			if (!(solid != null))
			{
				return;
			}
			PlanarFace planarFace = (from pf in solid.Faces.OfType<PlanarFace>()
				where pf.FaceNormal.Z > 0.7
				orderby pf.Area descending
				select pf).FirstOrDefault();
			if (!(planarFace != null))
			{
				return;
			}
			XYZ xYZ2 = null;
			double num = 0.1;
			foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
			{
				foreach (Edge item in edgeLoop)
				{
					if (item.AsCurve() is Line line)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						XYZ xYZ3 = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
						double length = xYZ3.GetLength();
						if (length > num)
						{
							num = length;
							xYZ2 = xYZ3.Normalize();
						}
					}
				}
			}
			if (xYZ2 != null)
			{
				double num2 = xYZ2.X;
				double num3 = xYZ2.Y;
				if (num2 < -0.0001 || (Math.Abs(num2) <= 0.0001 && num3 < -0.0001))
				{
					num2 = 0.0 - num2;
					num3 = 0.0 - num3;
				}
				if (Math.Abs(num2) > 0.001 && Math.Abs(num3) > 0.001)
				{
					xyz_0 = new XYZ(num2, num3, 0.0).Normalize();
					xyz_1 = XYZ.BasisZ.CrossProduct(xyz_0).Normalize();
				}
			}
		}
		catch
		{
		}
	}

	private static Solid g5nCe8GlYGl(Element element_0)
	{
		if (element_0 != null)
		{
			Solid result = null;
			double num = 0.0;
			try
			{
				Options options = new Options
				{
					ComputeReferences = false,
					DetailLevel = ViewDetailLevel.Coarse
				};
				GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement == null)
				{
					return null;
				}
				List<Solid> list = new List<Solid>();
				dwrCe5Lx18v(geometryElement, list);
				foreach (Solid item in list)
				{
					if (item == null || item.Volume <= 1E-06)
					{
						continue;
					}
					BoundingBoxXYZ boundingBox = item.GetBoundingBox();
					if (boundingBox != null && !((boundingBox.Max.Z - boundingBox.Min.Z) * 304.8 < 140.0))
					{
						double num2 = boundingBox.Max.X - boundingBox.Min.X;
						double num3 = boundingBox.Max.Y - boundingBox.Min.Y;
						double num4 = num2 * num3;
						if (num4 > num)
						{
							num = num4;
							result = item;
						}
					}
				}
			}
			catch
			{
			}
			return result;
		}
		return null;
	}

	private static void dwrCe5Lx18v(object object_1, List<Solid> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					dwrCe5Lx18v(geometryInstance.GetInstanceGeometry(), list_0);
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	private static List<XYZ> V4qCeuPEya7(Element element_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (element_0 != null)
		{
			try
			{
				Solid solid = g5nCe8GlYGl(element_0);
				if (solid != null)
				{
					foreach (Edge edge in solid.Edges)
					{
						IList<XYZ> list2 = edge.Tessellate();
						if (list2 != null && list2.Count > 0)
						{
							list.AddRange(list2);
						}
					}
					if (list.Count >= 3)
					{
						return list;
					}
				}
			}
			catch
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z));
				list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z));
				list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z));
				list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z));
				list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z));
				list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z));
				list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z));
				list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z));
			}
			return list;
		}
		return list;
	}

	private static ViewSection k7cCe1WrTmA(Document document_0, Element element_0, object object_1, XYZ xyz_0, double double_0, double double_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		XYZ basisZ = XYZ.BasisZ;
		XYZ PqfPEKjMhSu = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		if (!(PqfPEKjMhSu.GetLength() < 1E-06))
		{
			PqfPEKjMhSu = PqfPEKjMhSu.Normalize();
		}
		else
		{
			PqfPEKjMhSu = XYZ.BasisY;
		}
		XYZ right = basisZ.CrossProduct(PqfPEKjMhSu).Normalize();
		List<XYZ> list = V4qCeuPEya7(element_0);
		double num;
		double num2;
		double num3;
		double num4;
		if (list.Count > 0)
		{
			num = list.Min((XYZ pt) => pt.DotProduct(right));
			num2 = list.Max((XYZ pt) => pt.DotProduct(right));
			num3 = list.Min((XYZ pt) => pt.DotProduct(PqfPEKjMhSu));
			num4 = list.Max((XYZ pt) => pt.DotProduct(PqfPEKjMhSu));
		}
		else
		{
			XYZ min = boundingBoxXYZ.Min;
			XYZ max = boundingBoxXYZ.Max;
			double num5 = max.X - min.X;
			double num6 = max.Y - min.Y;
			XYZ xYZ = (min + max) * 0.5;
			double num7 = xYZ.DotProduct(right);
			double num8 = xYZ.DotProduct(PqfPEKjMhSu);
			double num9 = Math.Abs(right.X) * num5 + Math.Abs(right.Y) * num6;
			double num10 = Math.Abs(PqfPEKjMhSu.X) * num5 + Math.Abs(PqfPEKjMhSu.Y) * num6;
			num = num7 - num9 * 0.5;
			num2 = num7 + num9 * 0.5;
			num3 = num8 - num10 * 0.5;
			num4 = num8 + num10 * 0.5;
		}
		double num11 = Math.Max(num2 - num, 0.1);
		double num12 = Math.Max(num4 - num3, 0.1);
		double num13 = Math.Max(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z, 0.1);
		double num14 = 0.5 * (num + num2);
		double num15 = 0.5 * (num3 + num4);
		double num16 = 0.5 * (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z);
		XYZ origin = right * num14 + PqfPEKjMhSu * num15 + basisZ * num16;
		Transform identity = Transform.Identity;
		identity.Origin = origin;
		identity.BasisX = right;
		identity.BasisY = basisZ;
		identity.BasisZ = PqfPEKjMhSu;
		double num17 = num12 * 0.5 + double_0;
		BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
		{
			Transform = identity,
			Min = new XYZ((0.0 - num11) / 2.0 - double_0, (0.0 - num13) / 2.0 - double_0 - double_1, 0.0),
			Max = new XYZ(num11 / 2.0 + double_0, num13 / 2.0 + double_0, num17)
		};
		ViewSection viewSection = ((((ViewFamilyType)object_1).ViewFamily != ViewFamily.Section) ? ViewSection.CreateDetail(document_0, ((Element)object_1).Id, sectionBox) : ViewSection.CreateSection(document_0, ((Element)object_1).Id, sectionBox));
		if (viewSection != null)
		{
			try
			{
				Parameter parameter = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(num17);
				}
			}
			catch
			{
			}
		}
		return viewSection;
	}

	private static ViewFamilyType yCtCe7icynG(Document document_0, string string_0, Element element_0)
	{
		List<ViewFamilyType> source = (from ViewFamilyType t in new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType))
			where t.ViewFamily == ViewFamily.StructuralPlan || t.ViewFamily == ViewFamily.FloorPlan
			select t).ToList();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			ViewFamilyType viewFamilyType = source.FirstOrDefault((ViewFamilyType t) => string.Equals(t.Name, string_0.Trim(), StringComparison.OrdinalIgnoreCase));
			if (viewFamilyType != null)
			{
				return viewFamilyType;
			}
		}
		if (element_0 == null || !(document_0.GetElement(element_0.GetTypeId()) is ViewFamilyType viewFamilyType2) || (viewFamilyType2.ViewFamily != ViewFamily.StructuralPlan && viewFamilyType2.ViewFamily != ViewFamily.FloorPlan))
		{
			return source.FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.StructuralPlan) ?? source.FirstOrDefault();
		}
		return viewFamilyType2;
	}

	private static ElementId SaVCeOLigZN(Document document_0, Element element_0, View view_0)
	{
		if (element_0 == null || !(element_0.LevelId != null) || !(element_0.LevelId != ElementId.InvalidElementId) || !(document_0.GetElement(element_0.LevelId) is Level))
		{
			if (view_0?.GenLevel == null)
			{
				List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				if (list.Count != 0)
				{
					BoundingBoxXYZ DC5PEkJityZ = element_0?.get_BoundingBox((View)null);
					if (DC5PEkJityZ != null)
					{
						return list.OrderBy((Level l) => Math.Abs(l.Elevation - DC5PEkJityZ.Max.Z)).First().Id;
					}
					return list[0].Id;
				}
				return ElementId.InvalidElementId;
			}
			return view_0.GenLevel.Id;
		}
		return element_0.LevelId;
	}

	private static ViewPlan IS4CeqRG224(Document document_0, Element element_0, View view_0, string string_0, double double_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0?.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			ElementId d0NPEFvaCax = SaVCeOLigZN(document_0, element_0, view_0);
			ViewPlan viewPlan = (ViewPlan)((view_0 != null && !view_0.IsTemplate && view_0.GenLevel?.Id == d0NPEFvaCax) ? view_0 : new FilteredElementCollector(document_0).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan vp) =>
			{
				if (vp.IsTemplate || vp.GenLevel == null || !(vp.GenLevel.Id == d0NPEFvaCax))
				{
					return false;
				}
				return vp.ViewType == ViewType.EngineeringPlan || vp.ViewType == ViewType.FloorPlan;
			}));
			ViewFamilyType viewFamilyType = yCtCe7icynG(document_0, string_0, viewPlan);
			if (viewFamilyType != null)
			{
				ViewPlan viewPlan2 = null;
				if (viewPlan != null && viewPlan.CanBePrinted)
				{
					try
					{
						XYZ point = new XYZ(boundingBoxXYZ.Min.X - double_0, boundingBoxXYZ.Min.Y - double_0, 0.0);
						XYZ point2 = new XYZ(boundingBoxXYZ.Max.X + double_0, boundingBoxXYZ.Max.Y + double_0, 0.0);
						viewPlan2 = ViewSection.CreateCallout(document_0, viewPlan.Id, viewFamilyType.Id, point, point2) as ViewPlan;
					}
					catch
					{
						viewPlan2 = null;
					}
				}
				if (viewPlan2 == null && d0NPEFvaCax != ElementId.InvalidElementId)
				{
					try
					{
						viewPlan2 = ViewPlan.Create(document_0, viewFamilyType.Id, d0NPEFvaCax);
					}
					catch
					{
						viewPlan2 = null;
					}
				}
				if (viewPlan2 != null)
				{
					try
					{
						viewPlan2.CropBoxActive = true;
						viewPlan2.CropBoxVisible = false;
						BoundingBoxXYZ cropBox = viewPlan2.CropBox;
						viewPlan2.CropBox = new BoundingBoxXYZ
						{
							Min = new XYZ(boundingBoxXYZ.Min.X - double_0, boundingBoxXYZ.Min.Y - double_0, cropBox?.Min.Z ?? (boundingBoxXYZ.Min.Z - 5.0)),
							Max = new XYZ(boundingBoxXYZ.Max.X + double_0, boundingBoxXYZ.Max.Y + double_0, cropBox?.Max.Z ?? (boundingBoxXYZ.Max.Z + 5.0))
						};
						Parameter parameter = ((Element)viewPlan2).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(0);
						}
					}
					catch
					{
					}
					CgfCegkbrsa(document_0, viewPlan2, boundingBoxXYZ);
				}
				return viewPlan2;
			}
			return null;
		}
		return null;
	}

	private static void CgfCegkbrsa(Document document_0, object object_1, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (object_1 == null || boundingBoxXYZ_0 == null)
		{
			return;
		}
		try
		{
			object obj = ((View)object_1).GenLevel;
			object obj2;
			if (obj == null)
			{
				Level genLevel = ((View)object_1).GenLevel;
				if (genLevel != null)
				{
					obj2 = genLevel.Id;
					if (obj2 != null)
					{
						goto IL_0032;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_0032;
			}
			goto IL_003c;
			IL_0032:
			obj = document_0.GetElement((ElementId)obj2) as Level;
			goto IL_003c;
			IL_003c:
			Level level = (Level)obj;
			if (level != null)
			{
				double elevation = level.Elevation;
				double num = boundingBoxXYZ_0.Max.Z - elevation;
				double num2 = boundingBoxXYZ_0.Min.Z - elevation;
				double num3 = Math.Max(num + 1.0, 0.5);
				double num4 = Math.Max(num3 + 2.0, num + 3.0);
				double num5 = Math.Min(num2 - 3.0, num3 - 1.5);
				double offset = Math.Min(num2 - 6.0, num5 - 1.0);
				PlanViewRange viewRange = ((ViewPlan)object_1).GetViewRange();
				viewRange.SetLevelId(PlanViewPlane.TopClipPlane, level.Id);
				viewRange.SetLevelId(PlanViewPlane.CutPlane, level.Id);
				viewRange.SetLevelId(PlanViewPlane.BottomClipPlane, level.Id);
				viewRange.SetLevelId(PlanViewPlane.ViewDepthPlane, level.Id);
				if (num4 <= viewRange.GetOffset(PlanViewPlane.TopClipPlane))
				{
					viewRange.SetOffset(PlanViewPlane.ViewDepthPlane, offset);
					viewRange.SetOffset(PlanViewPlane.BottomClipPlane, num5);
					viewRange.SetOffset(PlanViewPlane.CutPlane, num3);
					viewRange.SetOffset(PlanViewPlane.TopClipPlane, num4);
				}
				else
				{
					viewRange.SetOffset(PlanViewPlane.TopClipPlane, num4);
					viewRange.SetOffset(PlanViewPlane.CutPlane, num3);
					viewRange.SetOffset(PlanViewPlane.BottomClipPlane, num5);
					viewRange.SetOffset(PlanViewPlane.ViewDepthPlane, offset);
				}
				((ViewPlan)object_1).SetViewRange(viewRange);
			}
		}
		catch
		{
		}
	}

	private static void lAfCeaUSfoj(Element element_0, string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string text = string_0.Trim();
		for (int i = 1; i <= 50; i++)
		{
			string name = ((i != 1) ? (text + " (" + i + ")") : text);
			try
			{
				element_0.Name = name;
				break;
			}
			catch
			{
			}
		}
	}

	private static bool RmKCeKHDTTv(Document document_0, Element element_0)
	{
		try
		{
			return new FilteredElementCollector(document_0, element_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().GetElementCount() > 0;
		}
		catch
		{
			return false;
		}
	}

	private static int uN9CeEmYiGG(Document document_0, Element element_0)
	{
		int num = 0;
		try
		{
			num += new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(Dimension)).GetElementCount();
		}
		catch
		{
		}
		try
		{
			num += new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(IndependentTag)).GetElementCount();
		}
		catch
		{
		}
		try
		{
			num += new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_DetailComponents).GetElementCount();
		}
		catch
		{
		}
		return num;
	}

	private static void n1pCe416cZj(Document document_0, object object_1, string string_0, List<View> list_0, JArray jarray_0)
	{
		if (object_1 != null)
		{
			if (!((View)object_1).IsTemplate)
			{
				if (object_1 is ViewPlan || object_1 is ViewDrafting || object_1 is ViewSection)
				{
					list_0.Add((View)object_1);
					return;
				}
				if (!(object_1 is ViewSheet viewSheet))
				{
					jarray_0.Add("View " + ((Element)object_1).Id.bqynAg4Pog4() + " (" + ((View)object_1).ViewType.ToString() + ") khong ho tro MBCT.");
					return;
				}
				int num = 0;
				foreach (ElementId allViewport in viewSheet.GetAllViewports())
				{
					View view = ((!(document_0.GetElement(allViewport) is Viewport viewport)) ? null : (document_0.GetElement(viewport.ViewId) as View));
					if (view != null && (view is ViewPlan || view is ViewSection) && (string.IsNullOrEmpty(string_0) || new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
						.Any((Element e) => e.Name == string_0 || w6PCe2VE72n(document_0, e) == string_0)))
					{
						list_0.Add(view);
						num++;
					}
				}
				if (num == 0)
				{
					jarray_0.Add("Sheet " + ((Element)object_1).Id.bqynAg4Pog4() + " khong co Plan/Section view phu hop.");
				}
			}
			else
			{
				jarray_0.Add("View " + ((Element)object_1).Id.bqynAg4Pog4() + " la template.");
			}
		}
		else
		{
			jarray_0.Add("View khong ton tai.");
		}
	}

	internal static bool dQwYHdwaF8GitWrlXRlf()
	{
		return RgNSF6waAPtEVNZL4G0G == null;
	}
}
