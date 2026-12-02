using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Rebar.Utility.SlabVisibility;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class RebarLayerFilterMcpTools
{
	internal static object RVCrvRwazfZU6nfpGoc5;

	private static ElementId WOaClevXuZp(long long_0)
	{
		return new ElementId(long_0);
	}

	[McpToolAttribute("revit_filter_view_rebar_layer", "An/hien thep san tren Plan View theo lop (bottom: lop duoi, top: lop tren, hat: thep mu, both: duoi+tren, all: tat ca, none: an het) va phuong (x, y, both). Su dung Comment chuan hoa cua SlabRebarVisibilityCommand ket hop suy luan cao do Z.", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\",\"description\":\"ID Plan View (bo trong = ActiveView)\"},\"layer\":{\"type\":\"string\",\"description\":\"Lop can hien thi: 'bottom' (lop duoi), 'top' (lop tren + mu), 'top_only' (chi lop tren), 'hat' (chi thep mu), 'both' (duoi + tren), 'all' (tat ca), 'none' (an het). Mac dinh 'bottom'\"},\"direction\":{\"type\":\"string\",\"description\":\"Phuong thep can hien: 'x', 'y', hoac 'both' (mac dinh 'both')\"},\"slab_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ID san/mong can loc (bo trong = tat ca san trong view)\"}}}", RequiresTransaction = true)]
	public static void RvTCllYQLbJ(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				object_1 = object_1 ?? new JObject();
				View e2OP4q7DfHZ = F7DClxVQWdO(document_0, ((JObject)object_1)["view_id"]);
				if (e2OP4q7DfHZ != null)
				{
					string text = (((JToken)object_1).Value<string>((object)"layer") ?? "bottom").Trim().ToLowerInvariant();
					string text2 = (((JToken)object_1).Value<string>((object)"direction") ?? "both").Trim().ToLowerInvariant();
					HashSet<long> hashSet_ = kFXClmXYR7E(((JObject)object_1)["slab_ids"]);
					List<Rebar> list = zLtCljHBTZL(document_0, e2OP4q7DfHZ, hashSet_);
					if (list.Count == 0)
					{
						mcpToolResult_0.Data["view_id"] = e2OP4q7DfHZ.Id.bqynAg4Pog4();
						mcpToolResult_0.Data["shown_count"] = 0;
						mcpToolResult_0.Data["hidden_count"] = 0;
						mcpToolResult_0.Data["message"] = "Khong tim thay thep san nao trong view " + e2OP4q7DfHZ.Name + ".";
						mcpToolResult_0.Success = true;
						return;
					}
					List<ElementId> list2 = new List<ElementId>();
					List<ElementId> list3 = new List<ElementId>();
					foreach (Rebar item in list)
					{
						if (!(vDqClc9krfC(fQIClNFt0M7(document_0, item, out var string_), text) & qHJClTVCP6U(string_, text2)))
						{
							list3.Add(item.Id);
						}
						else
						{
							list2.Add(item.Id);
						}
					}
					IList<Element> list4 = new FilteredElementCollector(document_0, e2OP4q7DfHZ.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().ToElements();
					HashSet<string> hashSet = new HashSet<string>(list2.Select((ElementId id) => id.bqynAg4Pog4().ToString()));
					HashSet<string> hashSet2 = new HashSet<string>(list3.Select((ElementId id) => id.bqynAg4Pog4().ToString()));
					foreach (Element item2 in list4)
					{
						Parameter parameter = item2.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						object obj;
						if (parameter != null)
						{
							string text3 = parameter.AsString();
							if (text3 == null)
							{
								obj = null;
							}
							else
							{
								obj = text3.Trim();
								if (obj != null)
								{
									goto IL_0279;
								}
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_0279;
						IL_0279:
						string text4 = (string)obj;
						if (string.IsNullOrEmpty(text4))
						{
							continue;
						}
						if (!hashSet.Contains(text4))
						{
							if (hashSet2.Contains(text4))
							{
								list3.Add(item2.Id);
							}
						}
						else
						{
							list2.Add(item2.Id);
						}
					}
					List<ElementId> list5 = list2.Where((ElementId id) => document_0.GetElement(id)?.IsHidden(e2OP4q7DfHZ) ?? false).ToList();
					List<ElementId> list6 = list3.Where((ElementId id) =>
					{
						Element element = document_0.GetElement(id);
						return element != null && element.CanBeHidden(e2OP4q7DfHZ) && !element.IsHidden(e2OP4q7DfHZ);
					}).ToList();
					if (list5.Count > 0)
					{
						e2OP4q7DfHZ.UnhideElements(list5);
					}
					if (list6.Count > 0)
					{
						e2OP4q7DfHZ.HideElements(list6);
					}
					mcpToolResult_0.Data["view_id"] = e2OP4q7DfHZ.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["view_name"] = e2OP4q7DfHZ.Name;
					mcpToolResult_0.Data["layer"] = text;
					mcpToolResult_0.Data["direction"] = text2;
					mcpToolResult_0.Data["total_slab_rebars"] = list.Count;
					mcpToolResult_0.Data["shown_count"] = list2.Count;
					mcpToolResult_0.Data["hidden_count"] = list3.Count;
					mcpToolResult_0.Data["message"] = $"Da loc thep san tren view '{e2OP4q7DfHZ.Name}' (layer={text}, dir={text2}): hien {list2.Count}, an {list3.Count}.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay View hop le.";
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Document null.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi revit_filter_view_rebar_layer: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_slab_rebar_tag", "Ghi chu (Tag + tuy chon dat Family 2D L1/L2/S1/S2 + che do hien 1 thanh giua Middle Presentation) cho thep san tren Plan View theo lop (bottom, top, hat, both). Goi lai logic TagMultiRebar.", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\",\"description\":\"ID Plan View (bo trong = ActiveView)\"},\"layer\":{\"type\":\"string\",\"description\":\"Lop thep can tag: 'bottom' (lop duoi), 'top' (lop tren + mu), 'top_only', 'hat', 'both' (mac dinh 'both')\"},\"direction\":{\"type\":\"string\",\"description\":\"Phuong thep: 'x', 'y', 'both' (mac dinh 'both')\"},\"rebar_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ID Rebar cu the (tuy chon)\"},\"slab_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ID san host (tuy chon)\"},\"place_2d_family\":{\"type\":\"boolean\",\"description\":\"Dat Family 2D Detail Component bieu dien thep san (mac dinh true neu tim thay family)\"},\"middle_presentation\":{\"type\":\"boolean\",\"description\":\"Chuyen Rebar Set sang che do chi hien 1 thanh o giua (Middle Presentation). Mac dinh true\"},\"hide_other_layers\":{\"type\":\"boolean\",\"description\":\"Tu dong an cac lop thep khong thuoc layer dang tag trong view. Mac dinh false\"},\"tag_type_name\":{\"type\":\"string\",\"description\":\"Ten FamilySymbol cua IndependentTag Rebar (tuy chon)\"},\"bottom_family_name\":{\"type\":\"string\",\"description\":\"Ten Family 2D cho thep lop duoi (tuy chon)\"},\"top_family_name\":{\"type\":\"string\",\"description\":\"Ten Family 2D cho thep lop tren/mu (tuy chon)\"},\"tag_offset_x_mm\":{\"type\":\"number\",\"description\":\"Do dich Tag doc theo thanh thep (mm, mac dinh 0)\"},\"tag_offset_y_mm\":{\"type\":\"number\",\"description\":\"Do dich Tag vuong goc thanh thep (mm, mac dinh 150)\"}}}", RequiresTransaction = true)]
	public static void gWSClMataGr(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				object_1 = object_1 ?? new JObject();
				View kAeP44YSBBS = F7DClxVQWdO(document_0, ((JObject)object_1)["view_id"]);
				if (kAeP44YSBBS != null)
				{
					string string_ = (((JToken)object_1).Value<string>((object)"layer") ?? "both").Trim().ToLowerInvariant();
					string string_2 = (((JToken)object_1).Value<string>((object)"direction") ?? "both").Trim().ToLowerInvariant();
					bool flag = ((JObject)object_1)["place_2d_family"] == null || ((JToken)object_1).Value<bool>((object)"place_2d_family");
					bool flag2 = ((JObject)object_1)["middle_presentation"] == null || ((JToken)object_1).Value<bool>((object)"middle_presentation");
					bool flag3 = ((JObject)object_1)["hide_other_layers"] != null && ((JToken)object_1).Value<bool>((object)"hide_other_layers");
					double double_ = ((((JObject)object_1)["tag_offset_x_mm"] != null) ? ((JToken)object_1).Value<double>((object)"tag_offset_x_mm") : 0.0);
					double double_2 = ((((JObject)object_1)["tag_offset_y_mm"] == null) ? 150.0 : ((JToken)object_1).Value<double>((object)"tag_offset_y_mm"));
					HashSet<long> hashSet = kFXClmXYR7E(((JObject)object_1)["rebar_ids"]);
					HashSet<long> hashSet_ = kFXClmXYR7E(((JObject)object_1)["slab_ids"]);
					List<Rebar> list = ((hashSet.Count > 0) ? (from id in hashSet
						select document_0.GetElement(WOaClevXuZp(id)) as Rebar into r
						where r != null
						select r).ToList() : zLtCljHBTZL(document_0, kAeP44YSBBS, hashSet_));
					List<Rebar> list2 = new List<Rebar>();
					List<Rebar> list3 = new List<Rebar>();
					foreach (Rebar item in list)
					{
						if (hashSet.Count <= 0)
						{
							if (!vDqClc9krfC(fQIClNFt0M7(document_0, item, out var string_3), string_) || !qHJClTVCP6U(string_3, string_2))
							{
								list3.Add(item);
							}
							else
							{
								list2.Add(item);
							}
						}
						else
						{
							list2.Add(item);
						}
					}
					if (flag3)
					{
						List<ElementId> list4 = (from r in list2
							select r.Id into id
							where document_0.GetElement(id).IsHidden(kAeP44YSBBS)
							select id).ToList();
						List<ElementId> list5 = list3.Select((Rebar r) => r.Id).Where((ElementId id) =>
						{
							Element element = document_0.GetElement(id);
							return element != null && element.CanBeHidden(kAeP44YSBBS) && !element.IsHidden(kAeP44YSBBS);
						}).ToList();
						if (list4.Count > 0)
						{
							kAeP44YSBBS.UnhideElements(list4);
						}
						if (list5.Count > 0)
						{
							kAeP44YSBBS.HideElements(list5);
						}
					}
					FamilySymbol element_ = rbsClDb8vfU(document_0, ((JToken)object_1).Value<string>((object)"tag_type_name"));
					FamilySymbol familySymbol = (flag ? JSKClbj0hFD(document_0, ((JToken)object_1).Value<string>((object)"bottom_family_name"), bool_0: true) : null);
					FamilySymbol familySymbol2 = ((!flag) ? null : JSKClbj0hFD(document_0, ((JToken)object_1).Value<string>((object)"top_family_name"), bool_0: false));
					JArray jArray = new JArray();
					JArray jArray2 = new JArray();
					int num = 0;
					int num2 = 0;
					XYZ viewDirection = kAeP44YSBBS.ViewDirection;
					XYZ rightDirection = kAeP44YSBBS.RightDirection;
					XYZ upDirection = kAeP44YSBBS.UpDirection;
					foreach (Rebar item2 in list2)
					{
						try
						{
							if (flag2)
							{
								try
								{
									item2.SetUnobscuredInView(kAeP44YSBBS, unobscured: false);
									item2.SetPresentationMode(kAeP44YSBBS, RebarPresentationMode.Middle);
									num++;
								}
								catch
								{
								}
							}
							jh7Cl3ZY0X8(item2, kAeP44YSBBS, out var xyz_, out var xyz_2, out var double_3, out var double_4);
							FamilySymbol familySymbol3 = ((fQIClNFt0M7(document_0, item2, out var _) == "bottom") ? (familySymbol ?? familySymbol2) : (familySymbol2 ?? familySymbol));
							if (flag && familySymbol3 != null && double_3 > 0.0)
							{
								try
								{
									if (!familySymbol3.IsActive)
									{
										familySymbol3.Activate();
									}
									c65ClP9DjU8(document_0, kAeP44YSBBS, item2.Id);
									FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xyz_, familySymbol3, kAeP44YSBBS);
									Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(item2.Id.bqynAg4Pog4().ToString());
									}
									double num3 = Wa4ClZBZf5U(rightDirection, viewDirection, xyz_2);
									if (Math.Abs(num3) > 0.001)
									{
										Line axis = Line.CreateBound(xyz_, xyz_ + viewDirection);
										ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num3);
									}
									double double_5 = double_3 / 2.0;
									double double_6 = double_4 / 2.0;
									TB5ClR3lSLK(familyInstance, "L1", double_5);
									TB5ClR3lSLK(familyInstance, "L2", double_5);
									TB5ClR3lSLK(familyInstance, "S1", double_6);
									TB5ClR3lSLK(familyInstance, "S2", double_6);
									jArray2.Add(familyInstance.Id.bqynAg4Pog4());
								}
								catch
								{
								}
							}
							ElementId elementId = zsKClJhUlAc(document_0, kAeP44YSBBS, item2, xyz_, xyz_2, viewDirection, rightDirection, upDirection, element_, double_, double_2);
							if (elementId != ElementId.InvalidElementId)
							{
								jArray.Add(elementId.bqynAg4Pog4());
							}
						}
						catch
						{
							num2++;
						}
					}
					mcpToolResult_0.Data["view_id"] = kAeP44YSBBS.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["view_name"] = kAeP44YSBBS.Name;
					mcpToolResult_0.Data["target_rebar_count"] = list2.Count;
					mcpToolResult_0.Data["created_tag_count"] = jArray.Count;
					mcpToolResult_0.Data["created_2d_count"] = jArray2.Count;
					mcpToolResult_0.Data["middle_presentation_count"] = num;
					mcpToolResult_0.Data["failed_count"] = num2;
					mcpToolResult_0.Data["created_tag_ids"] = jArray;
					mcpToolResult_0.Data["created_2d_ids"] = jArray2;
					mcpToolResult_0.Data["message"] = $"Da ghi chu {list2.Count} thanh thep san tren view '{kAeP44YSBBS.Name}': tao {jArray.Count} tag, {jArray2.Count} family 2D.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay Plan View hop le.";
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Document null.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi revit_slab_rebar_tag: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_generate_rebar_shape_images", "Tu dong ve va xuat anh PNG 4x hinh dang cot thep (kem nhan kich thuoc A, B, C...) qua RebarImageService, nap thanh ImageType va gan vao tham so Image (ALL_MODEL_IMAGE) cua Rebar phuc vu bang thong ke thep.", "{\"type\":\"object\",\"properties\":{\"scope\":{\"type\":\"string\",\"description\":\"Pham vi quet thep: 'all' (toan du an, mac dinh), 'active_view' (view hien hanh), 'ids' (danh sach rebar_ids), 'selection'\"},\"rebar_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ID Rebar hoac Host khi scope='ids'\"},\"host_category\":{\"type\":\"string\",\"description\":\"Loc theo loai host: 'all' (mac dinh), 'beam', 'column', 'foundation', 'slab'\"},\"partition\":{\"type\":\"string\",\"description\":\"Loc theo tham so Partition (bo trong = tat ca)\"},\"host_mark\":{\"type\":\"string\",\"description\":\"Loc theo Mark cua host (bo trong = tat ca)\"},\"stroke_width\":{\"type\":\"number\",\"description\":\"Be day net ve thep (mac dinh 2.5)\"},\"font_size\":{\"type\":\"number\",\"description\":\"Co chu kich thuoc (mac dinh 14)\"},\"line_color\":{\"type\":\"string\",\"description\":\"Ma mau net thep HEX (mac dinh '#FF2741')\"},\"text_color\":{\"type\":\"string\",\"description\":\"Ma mau chu HEX (mac dinh '#000000')\"},\"include_hooks\":{\"type\":\"boolean\",\"description\":\"Co ve moc uon (hook) khong (mac dinh true)\"},\"round_factor\":{\"type\":\"number\",\"description\":\"Buoc lam tron chieu dai doan (mm, mac dinh 5)\"},\"image_width\":{\"type\":\"number\",\"description\":\"Chieu rong khung anh co so (px, mac dinh 280)\"},\"image_height\":{\"type\":\"number\",\"description\":\"Chieu cao khung anh co so (px, mac dinh 150)\"},\"image_param_name\":{\"type\":\"string\",\"description\":\"Ten tham so Image phu can gan them ngoai ALL_MODEL_IMAGE (tuy chon)\"},\"cleanup_unused\":{\"type\":\"boolean\",\"description\":\"Xoa cac ImageType HT_Rebar_ mo coi khong con dung (mac dinh true)\"}}}", RequiresTransaction = true)]
	public static void ayFCl9R9egO(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				object_1 = object_1 ?? new JObject();
				string string_ = (((JToken)object_1).Value<string>((object)"scope") ?? "all").Trim().ToLowerInvariant();
				string string_2 = (((JToken)object_1).Value<string>((object)"host_category") ?? "all").Trim().ToLowerInvariant();
				string string_3 = ((JToken)object_1).Value<string>((object)"partition") ?? "";
				string string_4 = ((JToken)object_1).Value<string>((object)"host_mark") ?? "";
				double gLDP4A5DERX = ((((JObject)object_1)["stroke_width"] != null) ? ((JToken)object_1).Value<double>((object)"stroke_width") : 2.5);
				double BaxP4FWyKYg = ((((JObject)object_1)["font_size"] != null) ? ((JToken)object_1).Value<double>((object)"font_size") : 14.0);
				string vsMP4Yev7JA = ((JToken)object_1).Value<string>((object)"line_color") ?? "#FF2741";
				string nv7P4dbpfnQ = ((JToken)object_1).Value<string>((object)"text_color") ?? "#000000";
				bool BZcP4pr4Bcj = ((JObject)object_1)["include_hooks"] == null || ((JToken)object_1).Value<bool>((object)"include_hooks");
				double num = ((((JObject)object_1)["round_factor"] == null) ? 5.0 : ((JToken)object_1).Value<double>((object)"round_factor"));
				double num2 = ((((JObject)object_1)["image_width"] != null) ? ((JToken)object_1).Value<double>((object)"image_width") : 280.0);
				double num3 = ((((JObject)object_1)["image_height"] == null) ? 150.0 : ((JToken)object_1).Value<double>((object)"image_height"));
				string text = ((JToken)object_1).Value<string>((object)"image_param_name") ?? "";
				bool flag = ((JObject)object_1)["cleanup_unused"] == null || ((JToken)object_1).Value<bool>((object)"cleanup_unused");
				List<Rebar> list = WeLClv1TnsV(document_0, uiapplication_0?.ActiveUIDocument, string_, kFXClmXYR7E(((JObject)object_1)["rebar_ids"]), string_2, string_3, string_4);
				if (list.Count != 0)
				{
					List<IGrouping<string, Rebar>> list2 = (from r in list
						group r by RebarImageRebarShapeImageRenderer.T8heVrrnjU2(r, gLDP4A5DERX, BaxP4FWyKYg, vsMP4Yev7JA, nv7P4dbpfnQ, BZcP4pr4Bcj)).ToList();
					string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "RebarImage", "GeneratedImages");
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					Dictionary<string, ElementId> dictionary = new FilteredElementCollector(document_0).OfClass(typeof(ImageType)).Cast<ImageType>().GroupBy((ImageType it) => it.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? it.Name.Substring(0, it.Name.Length - 4) : it.Name, StringComparer.OrdinalIgnoreCase)
						.ToDictionary((IGrouping<string, ImageType> g) => g.Key, (IGrouping<string, ImageType> g) => g.First().Id, StringComparer.OrdinalIgnoreCase);
					Dictionary<string, ElementId> dictionary2 = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					JArray jArray = new JArray();
					foreach (IGrouping<string, Rebar> item in list2)
					{
						Rebar rebar = item.First();
						string key = item.Key;
						string arg = RebarImageRebarShapeImageRenderer.OT2eVwVXDGj($"{key}_{gLDP4A5DERX}_{BaxP4FWyKYg}_{vsMP4Yev7JA}_{nv7P4dbpfnQ}_{BZcP4pr4Bcj}_{num}_{num2}_{num3}");
						string arg2 = ((document_0.GetElement(rebar.GetShapeId()) is RebarShape rebarShape) ? gY1ClBNEN9d(rebarShape.Name) : "UnknownShape");
						string text3 = $"HT_Rebar_{arg2}_{arg}";
						string text4 = Path.Combine(text2, text3 + ".png");
						ElementId elementId = ElementId.InvalidElementId;
						try
						{
							ElementId value2;
							if (dictionary2.TryGetValue(text3, out var value))
							{
								elementId = value;
							}
							else if (!dictionary.TryGetValue(text3, out value2))
							{
								RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(rebar, text4, gLDP4A5DERX, BaxP4FWyKYg, vsMP4Yev7JA, nv7P4dbpfnQ, BZcP4pr4Bcj, num, num2, num3);
								if (File.Exists(text4))
								{
									elementId = RebarImageRebarShapeImageRenderer.JCXeVWYNfyU(document_0, text4);
									if (elementId != ElementId.InvalidElementId)
									{
										dictionary2[text3] = elementId;
										dictionary[text3] = elementId;
										num4++;
									}
								}
							}
							else
							{
								elementId = value2;
								dictionary2[text3] = value2;
								RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(rebar, text4, gLDP4A5DERX, BaxP4FWyKYg, vsMP4Yev7JA, nv7P4dbpfnQ, BZcP4pr4Bcj, num, num2, num3);
								if (document_0.GetElement(value2) is ImageType imageType && File.Exists(text4))
								{
									imageType.ReloadFrom(new ImageTypeOptions(text4, useRelativePath: false, ImageTypeSource.Import));
									num5++;
								}
							}
						}
						catch (Exception ex)
						{
							num7++;
							if (jArray.Count < 10)
							{
								jArray.Add("Loi tao anh " + text3 + ": " + ex.Message);
							}
							continue;
						}
						if (elementId == ElementId.InvalidElementId)
						{
							continue;
						}
						foreach (Rebar item2 in item)
						{
							try
							{
								Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
								if (parameter != null && !parameter.IsReadOnly)
								{
									parameter.Set(elementId);
									num6++;
								}
								if (!string.IsNullOrWhiteSpace(text))
								{
									Parameter parameter2 = item2.LookupParameter(text);
									if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.ElementId)
									{
										parameter2.Set(elementId);
									}
								}
							}
							catch (Exception ex2)
							{
								num7++;
								if (jArray.Count < 10)
								{
									jArray.Add("Loi gan anh Rebar " + item2.Id.bqynAg4Pog4() + ": " + ex2.Message);
								}
							}
						}
					}
					int num8 = 0;
					if (flag)
					{
						try
						{
							num8 = RebarImageRebarShapeImageRenderer.IrUeV56ebwq(document_0);
						}
						catch
						{
						}
					}
					mcpToolResult_0.Data["total_rebars"] = list.Count;
					mcpToolResult_0.Data["group_count"] = list2.Count;
					mcpToolResult_0.Data["created_image_types"] = num4;
					mcpToolResult_0.Data["reloaded_image_types"] = num5;
					mcpToolResult_0.Data["updated_rebar_count"] = num6;
					mcpToolResult_0.Data["cleaned_unused_images"] = num8;
					mcpToolResult_0.Data["save_directory"] = text2;
					mcpToolResult_0.Data["error_count"] = num7;
					if (jArray.Count > 0)
					{
						mcpToolResult_0.Data["errors"] = jArray;
					}
					mcpToolResult_0.Data["message"] = $"Da xu ly {list2.Count} nhom hinh dang thep ({list.Count} thanh): tao moi {num4} anh, cap nhat {num5} anh, gan thanh cong {num6} thanh, don {num8} anh cu.";
					mcpToolResult_0.Success = num6 > 0 || list2.Count == 0;
					if (!mcpToolResult_0.Success && jArray.Count > 0)
					{
						mcpToolResult_0.Error = string.Join("; ", jArray.Select((JToken x) => x.ToString()));
					}
				}
				else
				{
					mcpToolResult_0.Data["total_rebars"] = 0;
					mcpToolResult_0.Data["group_count"] = 0;
					mcpToolResult_0.Data["updated_rebar_count"] = 0;
					mcpToolResult_0.Data["message"] = "Khong tim thay thanh thep nao thoa dieu kien loc.";
					mcpToolResult_0.Success = true;
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Document null.";
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi revit_generate_rebar_shape_images: " + ex3.Message;
		}
	}

	private static View F7DClxVQWdO(Document document_0, object object_1)
	{
		if (object_1 != null && ((JToken)object_1).Type == JTokenType.Integer)
		{
			Element element = document_0.GetElement(new ElementId(((IEnumerable<JToken>)object_1).Value<long>()));
			if (element is View result)
			{
				return result;
			}
			if (element is Viewport viewport)
			{
				return document_0.GetElement(viewport.ViewId) as View;
			}
		}
		return document_0.ActiveView;
	}

	private static HashSet<long> kFXClmXYR7E(object object_1)
	{
		HashSet<long> hashSet = new HashSet<long>();
		if (object_1 is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				if (item.Type != JTokenType.Integer)
				{
					if (long.TryParse(item.ToString(), out var result))
					{
						hashSet.Add(result);
					}
				}
				else
				{
					hashSet.Add(item.Value<long>());
				}
			}
		}
		return hashSet;
	}

	private static List<Rebar> zLtCljHBTZL(Document document_0, object object_1, HashSet<long> hashSet_0)
	{
		try
		{
			Category category = Category.GetCategory(document_0, BuiltInCategory.OST_Rebar);
			if (category != null && ((View)object_1).CanCategoryBeHidden(category.Id) && ((View)object_1).GetCategoryHidden(category.Id))
			{
				((View)object_1).SetCategoryHidden(category.Id, false);
			}
		}
		catch
		{
		}
		HashSet<long> hashSet = new HashSet<long>();
		if (hashSet_0 == null || hashSet_0.Count <= 0)
		{
			try
			{
				foreach (ElementId item2 in new FilteredElementCollector(document_0, ((Element)object_1).Id).OfClass(typeof(Floor)).ToElementIds())
				{
					hashSet.Add(item2.bqynAg4Pog4());
				}
			}
			catch
			{
			}
			ElementId elementId = null;
			try
			{
				elementId = ((View)object_1).GenLevel?.Id;
			}
			catch
			{
			}
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				foreach (Floor item3 in new FilteredElementCollector(document_0).OfClass(typeof(Floor)).Cast<Floor>())
				{
					if (item3.LevelId == elementId)
					{
						hashSet.Add(item3.Id.bqynAg4Pog4());
					}
				}
			}
		}
		else
		{
			foreach (long item4 in hashSet_0)
			{
				hashSet.Add(item4);
			}
		}
		List<Rebar> list = new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
		List<Rebar> list2 = new List<Rebar>();
		foreach (Rebar item5 in list)
		{
			ElementId hostId;
			try
			{
				hostId = item5.GetHostId();
			}
			catch
			{
				continue;
			}
			if (hostId == null || hostId == ElementId.InvalidElementId)
			{
				continue;
			}
			long item = hostId.bqynAg4Pog4();
			if ((hashSet.Count > 0 && !hashSet.Contains(item)) || (hashSet_0 != null && hashSet_0.Count > 0 && !hashSet_0.Contains(item)))
			{
				continue;
			}
			Element element = document_0.GetElement(hostId);
			if (element != null && (element is Floor || (element.Category != null && element.Category.Id.bqynAg4Pog4() == -2000032)))
			{
				try
				{
					item5.SetUnobscuredInView((View)object_1, unobscured: true);
				}
				catch
				{
				}
				list2.Add(item5);
			}
		}
		return list2;
	}

	private static string fQIClNFt0M7(Document document_0, object object_1, out string string_0)
	{
		string_0 = "unknown";
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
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
				goto IL_0025;
			}
		}
		obj = "";
		goto IL_0025;
		IL_0025:
		string text = SlabRebarVisibilityCommand.kTrUREFGkTw((string?)obj).ToLowerInvariant();
		if (text.EndsWith(" x") || text.Contains("phuong x") || text.Contains("phương x") || text.Contains("_x"))
		{
			string_0 = "x";
		}
		else if (text.EndsWith(" y") || text.Contains("phuong y") || text.Contains("phương y") || text.Contains("_y"))
		{
			string_0 = "y";
		}
		string text2 = "unknown";
		if (text.Contains("lớp dưới") || text.Contains("lop duoi") || text.Contains("bottom") || text.Contains("duoi"))
		{
			text2 = "bottom";
		}
		else if (text.Contains("mũ") || text.Contains("mu") || text.Contains("hat") || text.Contains("gối") || text.Contains("goi"))
		{
			text2 = "hat";
		}
		else if (text.Contains("lớp trên") || text.Contains("lop tren") || text.Contains("top") || text.Contains("tren"))
		{
			text2 = "top";
		}
		if (text2 == "unknown" || string_0 == "unknown")
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && text2 == "unknown")
				{
					double num = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
					BoundingBoxXYZ boundingBoxXYZ2 = document_0.GetElement(((Rebar)object_1).GetHostId())?.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						double num2 = (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) * 0.5;
						text2 = ((num > num2) ? "top" : "bottom");
					}
				}
				if (string_0 == "unknown")
				{
					Curve curve = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0)?.OrderByDescending((Curve c) => c.Length).FirstOrDefault();
					if (curve != null)
					{
						XYZ xYZ = curve.GetEndPoint(1) - curve.GetEndPoint(0);
						string_0 = ((Math.Abs(xYZ.X) < Math.Abs(xYZ.Y)) ? "y" : "x");
					}
				}
			}
			catch
			{
			}
		}
		return text2;
	}

	private static bool vDqClc9krfC(string string_0, string string_1)
	{
		switch (string_1)
		{
		default:
			return true;
		case "lop_tren":
		case "top":
		case "tren":
			if (!(string_0 == "top"))
			{
				return string_0 == "hat";
			}
			return true;
		case "all":
		case "both":
			return string_0 != "none";
		case "lop_duoi":
		case "bottom":
		case "duoi":
			return string_0 == "bottom";
		case "top_only":
			return string_0 == "top";
		case "hat":
		case "mu":
			return string_0 == "hat";
		case "none":
			return false;
		}
	}

	private static bool qHJClTVCP6U(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			switch (string_1)
			{
			case "y":
				return string_0 == "y";
			case "both":
			case "all":
				break;
			case "x":
				return string_0 == "x";
			default:
				return true;
			}
		}
		return true;
	}

	private static void jh7Cl3ZY0X8(object object_1, View view_0, out XYZ xyz_0, out XYZ xyz_1, out double double_0, out double double_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox(view_0) ?? ((Element)object_1).get_BoundingBox((View)null);
		xyz_0 = ((boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5) : XYZ.Zero);
		xyz_1 = view_0.RightDirection;
		double_0 = 0.0;
		double_1 = 0.0;
		XYZ viewDirection = view_0.ViewDirection;
		try
		{
			if (!((Rebar)object_1).IsRebarShapeDriven())
			{
				return;
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_1).GetShapeDrivenAccessor();
			double_1 = shapeDrivenAccessor.ArrayLength;
			IList<Curve> list = shapeDrivenAccessor.ComputeDrivingCurves();
			if (list == null || list.Count <= 0)
			{
				return;
			}
			double num = 0.0;
			Curve curve = null;
			double num2 = -1.0;
			foreach (Curve item in list)
			{
				if (!(item.Length <= num2))
				{
					num2 = item.Length;
					curve = item;
				}
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				num += new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0).GetLength();
			}
			double_0 = num;
			if (curve != null)
			{
				XYZ xYZ = curve.GetEndPoint(1) - curve.GetEndPoint(0);
				XYZ xYZ2 = xYZ - xYZ.DotProduct(viewDirection) * viewDirection;
				if (!xYZ2.IsZeroLength())
				{
					xyz_1 = xYZ2.Normalize();
				}
			}
		}
		catch
		{
		}
	}

	private static double Wa4ClZBZf5U(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		if (xyz_2 == null || xyz_2.IsZeroLength())
		{
			return 0.0;
		}
		double num = xyz_0.AngleTo(xyz_2);
		if (xyz_0.CrossProduct(xyz_2).DotProduct(xyz_1) < 0.0)
		{
			num = 0.0 - num;
		}
		if (num <= Math.PI / 2.0)
		{
			if (num <= -Math.PI / 2.0)
			{
				num += Math.PI;
			}
		}
		else
		{
			num -= Math.PI;
		}
		return num;
	}

	private static void c65ClP9DjU8(Document document_0, Element element_0, ElementId elementId_0)
	{
		string text = elementId_0.bqynAg4Pog4().ToString();
		foreach (Element item in new FilteredElementCollector(document_0, element_0.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().ToElements())
		{
			if (item.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString() == text)
			{
				try
				{
					document_0.Delete(item.Id);
				}
				catch
				{
				}
			}
		}
	}

	private static void TB5ClR3lSLK(Element element_0, string string_0, double double_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
		{
			parameter.Set(double_0);
		}
	}

	private static ElementId zsKClJhUlAc(Document document_0, Element element_0, object object_1, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, Element element_1, double double_0, double double_1)
	{
		XYZ xYZ = xyz_1;
		if (xYZ.DotProduct(xyz_3) >= -0.01)
		{
			if (!(Math.Abs(xYZ.DotProduct(xyz_3)) >= 0.01) && xYZ.DotProduct(xyz_4) < -0.01)
			{
				xYZ = -xYZ;
			}
		}
		else
		{
			xYZ = -xYZ;
		}
		XYZ xYZ2 = xYZ.CrossProduct(xyz_2);
		if (!xYZ2.IsZeroLength())
		{
			xYZ2 = xYZ2.Normalize();
		}
		XYZ pnt = xyz_0 + xYZ * (double_0 / 304.8) + xYZ2 * (double_1 / 304.8);
		Reference reference = null;
		if (((Rebar)object_1).LayoutRule != RebarLayoutRule.Single)
		{
			try
			{
				IList<Subelement> subelements = ((Element)object_1).GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					reference = subelements[subelements.Count / 2].GetReference();
				}
			}
			catch
			{
			}
		}
		if (reference == null)
		{
			reference = new Reference((Element)object_1);
		}
		IndependentTag independentTag = IndependentTag.Create(document_0, element_0.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt);
		if (independentTag == null)
		{
			return ElementId.InvalidElementId;
		}
		if (element_1 != null)
		{
			try
			{
				independentTag.ChangeTypeId(element_1.Id);
			}
			catch
			{
			}
		}
		double num = Wa4ClZBZf5U(xyz_3, xyz_2, xyz_1);
		if (Math.Abs(num) > 0.001)
		{
			try
			{
				document_0.Regenerate();
				XYZ tagHeadPosition = independentTag.TagHeadPosition;
				Line axis = Line.CreateBound(tagHeadPosition, tagHeadPosition + xyz_2);
				ElementTransformUtils.RotateElement(document_0, independentTag.Id, axis, num);
			}
			catch
			{
			}
		}
		return independentTag.Id;
	}

	private static FamilySymbol rbsClDb8vfU(Document document_0, string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_RebarTags).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol s) => s.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || (s.FamilyName != null && s.FamilyName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0));
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		return list[0];
	}

	private static FamilySymbol JSKClbj0hFD(Document document_0, string string_0, bool bool_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_DetailComponents).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol s) =>
				{
					if (s.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return s.FamilyName != null && s.FamilyName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0;
				});
				if (familySymbol != null)
				{
					return familySymbol;
				}
			}
			string[] array = ((!bool_0) ? new string[5] { "lop tren", "lớp trên", "top", "thep mu", "thep san tren" } : new string[4] { "lop duoi", "lớp dưới", "bottom", "thep san duoi" });
			int num = 0;
			FamilySymbol familySymbol2;
			while (true)
			{
				if (num >= array.Length)
				{
					return null;
				}
				string HAPP4uCVtVC = array[num];
				familySymbol2 = list.FirstOrDefault((FamilySymbol s) =>
				{
					if (s.Name.IndexOf(HAPP4uCVtVC, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return s.FamilyName != null && s.FamilyName.IndexOf(HAPP4uCVtVC, StringComparison.OrdinalIgnoreCase) >= 0;
				});
				if (familySymbol2 != null)
				{
					break;
				}
				num++;
			}
			return familySymbol2;
		}
		return null;
	}

	private static List<Rebar> WeLClv1TnsV(Document document_0, UIDocument uidocument_0, string string_0, HashSet<long> hashSet_0, string string_1, string string_2, string string_3)
	{
		List<Rebar> list;
		if (!(string_0 == "ids") || hashSet_0.Count <= 0)
		{
			string string_4 = "WholeProject";
			switch (string_0)
			{
			case "active_view":
			case "activeview":
			case "view":
				string_4 = "ActiveView";
				break;
			case "selection":
			case "selected":
				string_4 = "Selection";
				break;
			}
			string string_5 = "Tất cả";
			if (string_1.Contains("beam") || string_1.Contains("dam"))
			{
				string_5 = "Dầm (Beam)";
			}
			else if (string_1.Contains("col") || string_1.Contains("cot"))
			{
				string_5 = "Cột (Column)";
			}
			else if (string_1.Contains("found") || string_1.Contains("mong"))
			{
				string_5 = "Móng (Foundation)";
			}
			else if (string_1.Contains("slab") || string_1.Contains("floor") || string_1.Contains("san"))
			{
				string_5 = "Sàn (Slab)";
			}
			string string_6 = ((!string.IsNullOrWhiteSpace(string_2)) ? string_2 : "Tất cả");
			list = RebarImageRebarShapeImageRenderer.HleeVS9JQN5(document_0, uidocument_0, string_4, string_5, string_6, string_3, "", "");
		}
		else
		{
			list = new List<Rebar>();
			foreach (long item2 in hashSet_0)
			{
				Element element = document_0.GetElement(new ElementId(item2));
				if (!(element is Rebar item))
				{
					if (element == null)
					{
						continue;
					}
					try
					{
						IList<Rebar> list2 = RebarHostData.GetRebarHostData(element)?.GetRebarsInHost();
						if (list2 != null)
						{
							list.AddRange(list2);
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(item);
				}
			}
		}
		return (from r in list
			where r != null
			group r by r.Id.bqynAg4Pog4() into g
			select g.First()).ToList();
	}

	private static string gY1ClBNEN9d(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			StringBuilder stringBuilder = new StringBuilder(string_0.Length);
			foreach (char c in string_0)
			{
				stringBuilder.Append((Array.IndexOf(invalidFileNameChars, c) < 0) ? c : '_');
			}
			return stringBuilder.ToString();
		}
		return "Shape";
	}

	internal static bool kGBd2VwKViYrXMOXLRt1()
	{
		return RVCrvRwazfZU6nfpGoc5 == null;
	}
}
