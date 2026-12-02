using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Setup.HtAI.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemDesignCombosToolHandler
{
	private static object W9usUlwqsSpWiJ2YimaR;

	private static void Fail(McpToolResult result, string message)
	{
		result.Success = false;
		result.Error = message;
	}

	private static T RogLFZDVPQW<T>(Func<T> func_0)
	{
		Application current = Application.Current;
		Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
		if (val == null || val.CheckAccess())
		{
			return func_0();
		}
		return val.Invoke<T>(func_0);
	}

	private static void Ts8LFRcq4lR(Action action_0)
	{
		Application current = Application.Current;
		Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
		if (val != null && !val.CheckAccess())
		{
			val.Invoke(action_0);
		}
		else
		{
			action_0();
		}
	}

	[McpToolAttribute("fem_configure_design_combos", "Kiem tra hoac tu dong chon danh sach to hop thiet ke ULS/SLS chuan TCVN 2737:2023 & 5574:2018 cho 7 nhom cau kien (Cot/Vach, Dam, San, Mong don, Dai coc, Ban mong bang, Dam mong), hoac tuy chinh danh sach tick combo.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"mode\": {\n                        \"type\": \"string\",\n                        \"enum\": [\"inspect\", \"auto_tcvn\", \"custom\"],\n                        \"description\": \"Che do thao tac: 'inspect' (doc danh sach combo dang chon), 'auto_tcvn' (tu dong tick chuan TCVN, bo BAO cho cot/mong, giu TTTX_TTTT + TTTX_TTDH), 'custom' (chi dinh danh sach combo ULS/SLS cu the). Mac dinh 'inspect'.\"\n                    },\n                    \"target\": {\n                        \"type\": \"string\",\n                        \"enum\": [\"ALL\", \"COLUMN_WALL\", \"BEAM\", \"SLAB\", \"SINGLE_FOOTING\", \"PILE_CAP\", \"STRIP_FOOTING\", \"FOUNDATION_BEAM\"],\n                        \"description\": \"Loai cau kien muc tieu can xem hoac cau hinh. Mac dinh 'ALL'.\"\n                    },\n                    \"ulsCombosJson\": {\n                        \"type\": \"string\",\n                        \"description\": \"Chi dung khi mode='custom': chuoi JSON mang ten to hop ULS can tick, vi du '[\\\"UCOMBO1\\\",\\\"UCOMBO2\\\"]'.\"\n                    },\n                    \"slsCombosJson\": {\n                        \"type\": \"string\",\n                        \"description\": \"Chi dung khi mode='custom': chuoi JSON mang ten to hop SLS can tick, vi du '[\\\"TTTX_TTTT\\\",\\\"TTTX_TTDH\\\"]'.\"\n                    }\n                },\n                \"required\": [\"mode\"]\n            }", RequiresTransaction = false)]
	public void dsiLFJZtIiT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("mode");
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			obj = "inspect";
			goto IL_0022;
			IL_0063:
			object obj2;
			string text = ((string)obj2).Trim();
			bool fx7Pwr9qnSq = string.Equals(text, "ALL", StringComparison.OrdinalIgnoreCase);
			string HNVPwXiNpnX = (fx7Pwr9qnSq ? "ALL" : LoadCombinationHelper.dCmNgHSfeHN(text));
			HtFemEngine rnbPwQKSVky = HtAnalysisSession.IowN12jq6hx();
			string Fo8Pw6Td20y;
			if (Fo8Pw6Td20y != "inspect" && HTAnalysisViewModel.ActiveInstance == null)
			{
				Ts8LFRcq4lR(() =>
				{
					HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
				});
			}
			HTAnalysisViewModel U5qPwwjc7We = HTAnalysisViewModel.ActiveInstance;
			object obj3;
			if (U5qPwwjc7We != null && U5qPwwjc7We.Engine == rnbPwQKSVky)
			{
				if (jobject_0 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jobject_0["ulsCombosJson"];
					if (obj3 != null)
					{
						goto IL_0104;
					}
				}
				obj3 = jobject_0?["uls_combos_json"];
				goto IL_0104;
			}
			List<JObject> content = rnbPwQKSVky.RevitCombinations.Select((HtRevitLoadCombination c) => new JObject
			{
				["name"] = c.Name,
				["type"] = c.Type,
				["state"] = c.State,
				["is_envelope"] = LoadCombinationHelper.YhDNqdawkxU(c.Name, c),
				["sls_role"] = ((!string.Equals(c.State, "SLS", StringComparison.OrdinalIgnoreCase)) ? "ULS" : LoadCombinationHelper.YiVNqpT8lkb(c.Name, c)),
				["formula"] = c.FormulaDisplay
			}).ToList();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"HT-Analysis UI chua mo; Engine hien co {rnbPwQKSVky.RevitCombinations.Count} to hop tai trong.",
				["mode"] = Fo8Pw6Td20y,
				["target"] = HNVPwXiNpnX,
				["ui_window_open"] = false,
				["engine_combinations"] = new JArray(content),
				["hint"] = "Mo HT-Analysis hoac goi mode='auto_tcvn' de khoi tao danh sach tick to hop cho tung cau kien."
			};
			return;
			IL_0104:
			HashSet<string> ggyPw0UKPGJ = j62LFGDZBth((JToken?)obj3);
			object obj4;
			if (jobject_0 != null)
			{
				obj4 = jobject_0["slsCombosJson"];
				if (obj4 != null)
				{
					goto IL_0127;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = jobject_0?["sls_combos_json"];
			goto IL_0127;
			IL_0127:
			HashSet<string> asqPw2jLhbr = j62LFGDZBth((JToken?)obj4);
			JObject data = RogLFZDVPQW(() =>
			{
				if (U5qPwwjc7We.ColumnDesignCombos.Count == 0 && U5qPwwjc7We.BeamDesignCombos.Count == 0 && U5qPwwjc7We.SlabDesignCombos.Count == 0 && U5qPwwjc7We.FoundationDesignCombos.Count == 0 && rnbPwQKSVky.RevitCombinations.Count > 0)
				{
					U5qPwwjc7We.LuQNp6Z308o();
				}
				List<(string, string, IList<LoadComboItem>, IList<LoadComboItem>)> list = KgALFvSf3rS(U5qPwwjc7We);
				if (Fo8Pw6Td20y == "auto_tcvn")
				{
					if (!fx7Pwr9qnSq)
					{
						(string, string, IList<LoadComboItem>, IList<LoadComboItem>) tuple = list.FirstOrDefault(((string Target, string Label, IList<LoadComboItem> UlsList, IList<LoadComboItem> SlsList) p) => p.Target == HNVPwXiNpnX);
						if (tuple.Item1 != null)
						{
							LoadCombinationHelper.MLiNgVWUq4y(tuple.Item1, tuple.Item3, tuple.Item4, rnbPwQKSVky.RevitCombinations);
						}
					}
					else
					{
						LoadCombinationHelper.L2RNgneymhi(U5qPwwjc7We);
					}
				}
				else if (Fo8Pw6Td20y == "custom")
				{
					foreach (var item in (!fx7Pwr9qnSq) ? list.Where(((string Target, string Label, IList<LoadComboItem> UlsList, IList<LoadComboItem> SlsList) p) => p.Target == HNVPwXiNpnX).ToList() : list)
					{
						YeKLFBVA6O3(item.Item1, item.Item3, item.Item4, rnbPwQKSVky.RevitCombinations, ggyPw0UKPGJ, asqPw2jLhbr);
					}
				}
				List<(string, string, IList<LoadComboItem>, IList<LoadComboItem>)> obj5 = ((!fx7Pwr9qnSq) ? list.Where(((string Target, string Label, IList<LoadComboItem> UlsList, IList<LoadComboItem> SlsList) p) => p.Target == HNVPwXiNpnX).ToList() : list);
				JArray jArray = new JArray();
				foreach (var item2 in obj5)
				{
					JArray jArray2 = new JArray();
					JArray jArray3 = new JArray();
					bool flag = false;
					foreach (LoadComboItem item3 in item2.Item3)
					{
						if (item3 != null && item3.IsSelected)
						{
							if (LoadCombinationHelper.YhDNqdawkxU(item3.Name) && (item2.Item1 == "COLUMN_WALL" || item2.Item1 == "SINGLE_FOOTING" || item2.Item1 == "PILE_CAP" || item2.Item1 == "STRIP_FOOTING" || item2.Item1 == "FOUNDATION_BEAM"))
							{
								flag = true;
							}
							jArray2.Add(item3.Name);
						}
					}
					foreach (LoadComboItem item4 in item2.Item4)
					{
						if (item4 != null && item4.IsSelected)
						{
							jArray3.Add(new JObject
							{
								["name"] = item4.Name,
								["sls_role"] = ((!string.IsNullOrWhiteSpace(item4.SlsRole)) ? item4.SlsRole : LoadCombinationHelper.YiVNqpT8lkb(item4.Name)),
								["target_checks"] = item4.TargetChecks
							});
						}
					}
					jArray.Add(new JObject
					{
						["target"] = item2.Item1,
						["label"] = item2.Item2,
						["uls_selected_count"] = jArray2.Count,
						["uls_total_count"] = item2.Item3.Count,
						["uls_selected"] = jArray2,
						["sls_selected_count"] = jArray3.Count,
						["sls_total_count"] = item2.Item4.Count,
						["sls_selected"] = jArray3,
						["envelope_warning"] = flag
					});
				}
				return new JObject
				{
					["message"] = ((Fo8Pw6Td20y == "inspect") ? ("Da doc trang thai chon to hop thiet ke (" + HNVPwXiNpnX + ").") : $"Da cap nhat to hop thiet ke che do '{Fo8Pw6Td20y}' cho '{HNVPwXiNpnX}' theo chuan TCVN."),
					["mode"] = Fo8Pw6Td20y,
					["target"] = HNVPwXiNpnX,
					["ui_window_open"] = true,
					["targets"] = jArray,
					["live_prompt_summary"] = LoadCombinationHelper.i3lNgsqIFi2(U5qPwwjc7We)
				};
			});
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = data;
			return;
			IL_0022:
			Fo8Pw6Td20y = ((string)obj).Trim().ToLowerInvariant();
			if (!(Fo8Pw6Td20y != "inspect") || !(Fo8Pw6Td20y != "auto_tcvn") || !(Fo8Pw6Td20y != "custom"))
			{
				if (jobject_0 != null)
				{
					obj2 = jobject_0.Value<string>("target");
					if (obj2 != null)
					{
						goto IL_0063;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "ALL";
				goto IL_0063;
			}
			Fail(mcpToolResult_0, "Che do mode='" + Fo8Pw6Td20y + "' khong hop le. Dung 'inspect', 'auto_tcvn' hoac 'custom'.");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, "Loi cau hinh to hop thiet ke: " + ex.Message);
		}
	}

	[McpToolAttribute("fem_analyze_arch_plan_context", "Tra cuu bang tai trong phong TCVN 2737:2023, bang trong luong tuong xay VN, quy tac chon tiet dien so bo, mau JSON Blueprint va tuy chon trich xuat/cat anh do phan giai cao (2600px) tu tep PDF hoac anh mat bang kien truc de doc ro chuoi dim nho.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"filePath\": {\n                        \"type\": \"string\",\n                        \"description\": \"Duong dan tep ban ve mat bang kien truc (.pdf, .png, .jpg) tren o dia (tuy chon).\"\n                    },\n                    \"pageNumber\": {\n                        \"type\": \"integer\",\n                        \"description\": \"So thu tu trang PDF (bat dau tu 1). Mac dinh 1.\"\n                    },\n                    \"cropRegionJson\": {\n                        \"type\": \"string\",\n                        \"description\": \"Vung crop chuan hoa [x1, y1, x2, y2] trong [0..1], vi du '[0.0, 0.0, 0.5, 0.5]' de phong to chuoi dim hoac mat bang goc tren trai.\"\n                    },\n                    \"buildingType\": {\n                        \"type\": \"string\",\n                        \"description\": \"Loai hinh cong trinh du kien: 'townhouse', 'villa', 'apartment', 'office', 'warehouse', 'mixed'.\"\n                    },\n                    \"includeBase64\": {\n                        \"type\": \"boolean\",\n                        \"description\": \"true: tra kem chuoi base64 PNG cua anh crop trong JSON ket qua (mac dinh false, luu file tam PNG va tra pixel_info de tranh tran context text).\"\n                    }\n                }\n            }", RequiresTransaction = false)]
	public void u31LFDj3xnA(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("filePath");
				if (obj != null)
				{
					if (obj == null)
					{
						goto IL_0010;
					}
					goto IL_039d;
				}
			}
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("file_path");
				if (obj != null)
				{
					goto IL_039d;
				}
			}
			goto IL_0010;
			IL_0077:
			object obj2;
			string text = (string)obj2;
			bool flag = jobject_0?.Value<bool?>("includeBase64") ?? (jobject_0?.Value<bool?>("include_base64") == true);
			object obj3;
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jobject_0["cropRegionJson"];
				if (obj3 != null)
				{
					goto IL_00d0;
				}
			}
			obj3 = jobject_0?["crop_region_json"];
			goto IL_00d0;
			IL_00d0:
			double[] cropNormBox = viQLFhZPCp0((JToken?)obj3);
			JObject jObject = ArchitecturalFemImporter.srbNgzEXoH7();
			jObject["building_type"] = ((!string.IsNullOrWhiteSpace(text)) ? text : "general");
			jObject["workflow_guidance"] = new JArray("1. Doc ky tat ca chuoi dim kich thuoc truc X, Y (mm) va kiem tra tong chuoi dim con so voi dim tong truoc khi dien vao grids.", "2. Xac dinh chieu tuong de dat wall_direction='X' (RotationDeg=90) hoac 'Y' (RotationDeg=0) sao cho canh dai h cua cot nam trong tuong.", "3. Gan dung room_type cho tung o san/vung phong (chu y wc_sunken san am do xi, balcony, stair, roof_inaccessible/roof_accessible).", "4. Gan tai tuong tren dam (full span hoac start_ratio..end_ratio cho doan co cua so/cua di), tuong xay tren san khong co dam (slab_partitions), va phan luc thang (stairs).", "5. Goi fem_generate_structural_skeleton_from_arch voi mode='preview' truoc de kiem dinh sai lech dim & bang tai trong, sau do moi goi mode='build'.");
			string text2;
			int int_;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				AiFileAttachmentHelper.zeYF65PGeDPmIWEEP3qK zeYF65PGeDPmIWEEP3qK = AiFileAttachmentHelper.mKMLOEFy1Du(text2, int_, cropNormBox);
				string text3 = null;
				if (zeYF65PGeDPmIWEEP3qK.Success && !string.IsNullOrEmpty(zeYF65PGeDPmIWEEP3qK.ImageBase64))
				{
					try
					{
						string text4 = Path.Combine(Path.GetTempPath(), "HtAi_ArchCrops");
						Directory.CreateDirectory(text4);
						string value = zeYF65PGeDPmIWEEP3qK.PageNumber.ToString();
						string path = $"arch_p{value}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
						text3 = Path.Combine(text4, path);
						File.WriteAllBytes(text3, Convert.FromBase64String(zeYF65PGeDPmIWEEP3qK.ImageBase64));
					}
					catch
					{
						text3 = null;
					}
				}
				JObject jObject2 = new JObject
				{
					["success"] = zeYF65PGeDPmIWEEP3qK.Success,
					["file_path"] = text2,
					["source_kind"] = zeYF65PGeDPmIWEEP3qK.SourceKind,
					["page_number"] = zeYF65PGeDPmIWEEP3qK.PageNumber,
					["total_pages"] = zeYF65PGeDPmIWEEP3qK.TotalPages,
					["source_width_px"] = zeYF65PGeDPmIWEEP3qK.SourceWidthPx,
					["source_height_px"] = zeYF65PGeDPmIWEEP3qK.SourceHeightPx,
					["output_width_px"] = zeYF65PGeDPmIWEEP3qK.WidthPx,
					["output_height_px"] = zeYF65PGeDPmIWEEP3qK.HeightPx,
					["crop_applied"] = zeYF65PGeDPmIWEEP3qK.CropNormBox != null,
					["crop_norm_box"] = ((zeYF65PGeDPmIWEEP3qK.CropNormBox == null) ? null : new JArray(zeYF65PGeDPmIWEEP3qK.CropNormBox)),
					["saved_image_path"] = text3,
					["error_message"] = zeYF65PGeDPmIWEEP3qK.ErrorMessage
				};
				if (!flag || !zeYF65PGeDPmIWEEP3qK.Success)
				{
					if (zeYF65PGeDPmIWEEP3qK.Success)
					{
						jObject2["base64_char_length"] = zeYF65PGeDPmIWEEP3qK.ImageBase64.Length;
					}
				}
				else
				{
					jObject2["image_base64"] = zeYF65PGeDPmIWEEP3qK.ImageBase64;
				}
				jObject["high_res_image"] = jObject2;
				jObject["message"] = ((!zeYF65PGeDPmIWEEP3qK.Success) ? ("Da tra ve catalog tai trong TCVN; khong trich xuat duoc anh tu filePath (" + zeYF65PGeDPmIWEEP3qK.ErrorMessage + ").") : $"Da trich xuat anh/PDF do phan giai cao ({zeYF65PGeDPmIWEEP3qK.WidthPx}x{zeYF65PGeDPmIWEEP3qK.HeightPx}px, trang {zeYF65PGeDPmIWEEP3qK.PageNumber}/{zeYF65PGeDPmIWEEP3qK.TotalPages}) va tra ve catalog tai trong TCVN.");
			}
			else
			{
				jObject["message"] = "Da tra ve bang tai trong phong TCVN 2737:2023, bang tuong VN, quy tac so bo tiet dien va mau JSON Blueprint.";
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = jObject;
			return;
			IL_0012:
			object obj5;
			text2 = (string)obj5;
			int_ = jobject_0?.Value<int?>("pageNumber") ?? jobject_0?.Value<int?>("page_number") ?? 1;
			object obj6;
			if (jobject_0 == null)
			{
				obj6 = null;
			}
			else
			{
				obj6 = jobject_0.Value<string>("buildingType");
				if (obj6 != null)
				{
					if (obj6 != null)
					{
						goto IL_0072;
					}
					goto IL_04cb;
				}
			}
			if (jobject_0 != null)
			{
				obj6 = jobject_0.Value<string>("building_type");
				if (obj6 != null)
				{
					goto IL_0072;
				}
			}
			else
			{
				obj6 = null;
			}
			goto IL_04cb;
			IL_0010:
			obj5 = null;
			goto IL_0012;
			IL_04cb:
			obj2 = null;
			goto IL_0077;
			IL_039d:
			obj5 = ((string)obj).Trim();
			goto IL_0012;
			IL_0072:
			obj2 = ((string)obj6).Trim();
			goto IL_0077;
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, "Loi phan tich ngu canh mat bang kien truc: " + ex.Message);
		}
	}

	[McpToolAttribute("fem_generate_structural_skeleton_from_arch", "Kiem dinh ('preview') hoac dung hoan chinh ('build') khung ket cau 3D FEM tu JSON mat bang kien truc: luoi truc, cao trinh, cot (xoay theo chieu tuong), dam chinh/phu/cong xon, san va lo mo, tai phong TCVN, tai tuong rong tren dam (toan nhip/mot phan), vach tren san, phan luc thang, tam cung, ngam chan cot, to hop TCVN & tick combo chuan.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"blueprintJson\": {\n                        \"type\": \"string\",\n                        \"description\": \"Chuoi JSON hoac object JSON mo ta phuong an mat bang kien truc (theo mau tu fem_analyze_arch_plan_context).\"\n                    },\n                    \"mode\": {\n                        \"type\": \"string\",\n                        \"enum\": [\"preview\", \"build\"],\n                        \"description\": \"'preview' (mac dinh): kiem dinh sai lech chuoi dim, so bo tiet dien va tinh bang tai trong ma KHONG sua Engine; 'build': dung mo hinh that vao HT-Analysis.\"\n                    },\n                    \"clearExisting\": {\n                        \"type\": \"boolean\",\n                        \"description\": \"true (mac dinh): xoa mo hinh hien tai truoc khi dung moi trong che do 'build'.\"\n                    },\n                    \"runSolverAfterBuild\": {\n                        \"type\": \"boolean\",\n                        \"description\": \"true: tu dong chay bo giai FEM 3D ngay sau khi dung xong (mac dinh false).\"\n                    }\n                },\n                \"required\": [\"blueprintJson\"]\n            }", RequiresTransaction = false)]
	public void MyhLFbGwvDm(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0["blueprintJson"];
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["blueprint_json"];
			goto IL_0027;
			IL_0027:
			JObject jObject = PprLFwXtNgd((JToken?)obj);
			if (jObject == null)
			{
				Fail(mcpToolResult_0, "Thieu hoac sai dinh dang 'blueprintJson' (can chuoi JSON hop le hoac JSON object).");
				return;
			}
			object obj2;
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("mode");
				if (obj2 != null)
				{
					goto IL_0168;
				}
			}
			obj2 = "preview";
			goto IL_0168;
			IL_0168:
			string text = ((string)obj2).Trim().ToLowerInvariant();
			if (!(text != "preview") || !(text != "build"))
			{
				bool bool_ = jobject_0?.Value<bool?>("clearExisting") ?? jobject_0?.Value<bool?>("clear_existing") ?? true;
				bool bool_2 = jobject_0?.Value<bool?>("runSolverAfterBuild") ?? (jobject_0?.Value<bool?>("run_solver_after_build") == true);
				HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
				if (text == "build")
				{
					Ts8LFRcq4lR(() =>
					{
						HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
					});
				}
				HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
				ArchitecturalImportResult architecturalImportResult2 = ArchitecturalFemImporter.cUaNanHKlWN(yju4XAN5B8vaWQyoLta7_, jObject, text, bool_, bool_2, activeInstance);
				if (!architecturalImportResult2.Success)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = ((architecturalImportResult2.ValidationErrors.Count > 0) ? string.Join(" | ", architecturalImportResult2.ValidationErrors) : "Kiem dinh/dung phuong an ket cau that bai.");
					mcpToolResult_0.Data = new JObject
					{
						["audit_markdown"] = architecturalImportResult2.AuditMarkdown,
						["audit_json"] = architecturalImportResult2.AuditJson
					};
					return;
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = ((!(text == "preview")) ? $"Da dung mo hinh 3D FEM '{architecturalImportResult2.ProjectName}' hoan chinh ({architecturalImportResult2.ColumnsCount} cot, {architecturalImportResult2.BeamsCount} dam, {architecturalImportResult2.SlabsCount} san, {architecturalImportResult2.CombosCount} to hop)." : $"Kiem dinh phuong an '{architecturalImportResult2.ProjectName}' thanh cong ({architecturalImportResult2.ColumnsCount} cot, {architecturalImportResult2.BeamsCount} dam, {architecturalImportResult2.SlabsCount} san, {architecturalImportResult2.ValidationWarnings.Count} canh bao)."),
					["mode"] = architecturalImportResult2.Mode,
					["project_name"] = architecturalImportResult2.ProjectName,
					["validation_warnings"] = new JArray(architecturalImportResult2.ValidationWarnings),
					["solver_executed"] = architecturalImportResult2.SolverExecuted,
					["solver_summary"] = architecturalImportResult2.SolverSummary,
					["audit_markdown"] = architecturalImportResult2.AuditMarkdown,
					["audit_json"] = architecturalImportResult2.AuditJson
				};
			}
			else
			{
				Fail(mcpToolResult_0, "Che do mode='" + text + "' khong hop le. Dung 'preview' hoac 'build'.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, "Loi xu ly JSON mat bang kien truc: " + ex.Message);
		}
	}

	private static List<(string, string, IList<LoadComboItem>, IList<LoadComboItem>)> KgALFvSf3rS(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		return new List<(string, string, IList<LoadComboItem>, IList<LoadComboItem>)>
		{
			("COLUMN_WALL", "Cột & Vách", hTAnalysisViewModel_0.ColumnDesignCombos, hTAnalysisViewModel_0.ColumnSlsCombos),
			("BEAM", "Dầm khung", hTAnalysisViewModel_0.BeamDesignCombos, hTAnalysisViewModel_0.BeamSlsCombos),
			("SLAB", "Bản sàn", hTAnalysisViewModel_0.SlabDesignCombos, hTAnalysisViewModel_0.SlabSlsCombos),
			("SINGLE_FOOTING", "Móng đơn", hTAnalysisViewModel_0.FoundationDesignCombos, hTAnalysisViewModel_0.FoundationSlsCombos),
			("PILE_CAP", "Đài cọc", hTAnalysisViewModel_0.PileCapDesignCombos, hTAnalysisViewModel_0.PileCapSlsCombos),
			("STRIP_FOOTING", "Bản móng băng", hTAnalysisViewModel_0.StripSlabDesignCombos, hTAnalysisViewModel_0.StripSlabSlsCombos),
			("FOUNDATION_BEAM", "Dầm móng", hTAnalysisViewModel_0.FoundationBeamDesignCombos, hTAnalysisViewModel_0.FoundationBeamSlsCombos)
		};
	}

	private static void YeKLFBVA6O3(string string_0, IList<LoadComboItem> ilist_0, IList<LoadComboItem> ilist_1, IList<HtRevitLoadCombination>? allCombos, HashSet<string>? customUls, HashSet<string>? customSls)
	{
		Dictionary<string, HtRevitLoadCombination> dictionary = new Dictionary<string, HtRevitLoadCombination>(StringComparer.OrdinalIgnoreCase);
		if (allCombos != null)
		{
			foreach (HtRevitLoadCombination allCombo in allCombos)
			{
				if (allCombo != null && !string.IsNullOrWhiteSpace(allCombo.Name) && !dictionary.ContainsKey(allCombo.Name))
				{
					dictionary[allCombo.Name] = allCombo;
				}
			}
		}
		if (ilist_0 != null)
		{
			foreach (LoadComboItem item in ilist_0)
			{
				if (item != null)
				{
					dictionary.TryGetValue(item.Name ?? string.Empty, out var value);
					bool bool_ = LoadCombinationHelper.YhDNqdawkxU(item.Name, value);
					item.SlsRole = "ULS";
					item.TargetChecks = LoadCombinationHelper.Y7ENqtZs3Qp(string_0, "ULS", "ULS", bool_);
					item.Purpose = LoadCombinationHelper.sCLNqz0I9fn(string_0, item.Name ?? string.Empty, "ULS", "ULS", bool_);
					if (customUls != null)
					{
						item.IsSelected = customUls.Contains((item.Name ?? string.Empty).Trim());
					}
				}
			}
		}
		if (ilist_1 == null)
		{
			return;
		}
		foreach (LoadComboItem item2 in ilist_1)
		{
			if (item2 != null)
			{
				dictionary.TryGetValue(item2.Name ?? string.Empty, out var value2);
				bool bool_2 = LoadCombinationHelper.YhDNqdawkxU(item2.Name, value2);
				string text = (item2.SlsRole = LoadCombinationHelper.YiVNqpT8lkb(item2.Name, value2));
				item2.TargetChecks = LoadCombinationHelper.Y7ENqtZs3Qp(string_0, "SLS", text, bool_2);
				item2.Purpose = LoadCombinationHelper.sCLNqz0I9fn(string_0, item2.Name ?? string.Empty, "SLS", text, bool_2);
				if (customSls != null)
				{
					item2.IsSelected = customSls.Contains((item2.Name ?? string.Empty).Trim());
				}
			}
		}
	}

	private static HashSet<string>? j62LFGDZBth(JToken? jtoken_0)
	{
		if (jtoken_0 == null || jtoken_0.Type == JTokenType.Null)
		{
			return null;
		}
		JArray jArray = jtoken_0 as JArray;
		if (jArray == null && jtoken_0.Type == JTokenType.String)
		{
			string text = jtoken_0.ToString().Trim();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (!text.StartsWith("[", StringComparison.Ordinal))
			{
				string[] array = text.Split(new char[4] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				for (int i = 0; i < array.Length; i++)
				{
					hashSet.Add(array[i].Trim());
				}
				return hashSet;
			}
			try
			{
				jArray = JArray.Parse(text);
			}
			catch
			{
				jArray = null;
			}
		}
		if (jArray != null)
		{
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			{
				foreach (JToken item in jArray)
				{
					object obj2;
					if (item != null)
					{
						string text2 = item.ToString();
						if (text2 != null)
						{
							obj2 = text2.Trim();
							if (obj2 != null)
							{
								goto IL_0051;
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
					obj2 = string.Empty;
					goto IL_0051;
					IL_0051:
					string text3 = (string)obj2;
					if (!string.IsNullOrEmpty(text3))
					{
						hashSet2.Add(text3);
					}
				}
				return hashSet2;
			}
		}
		return null;
	}

	private static double[]? viQLFhZPCp0(JToken? jtoken_0)
	{
		if (jtoken_0 != null && jtoken_0.Type != JTokenType.Null)
		{
			JArray jArray = jtoken_0 as JArray;
			if (jArray == null && jtoken_0.Type == JTokenType.String)
			{
				string text = jtoken_0.ToString().Trim();
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				try
				{
					jArray = JArray.Parse(text);
				}
				catch
				{
					return null;
				}
			}
			if (jArray == null || jArray.Count < 4)
			{
				return null;
			}
			try
			{
				return new double[4]
				{
					jArray[0].Value<double>(),
					jArray[1].Value<double>(),
					jArray[2].Value<double>(),
					jArray[3].Value<double>()
				};
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static JObject? PprLFwXtNgd(JToken? jtoken_0)
	{
		if (jtoken_0 != null && jtoken_0.Type != JTokenType.Null)
		{
			if (jtoken_0 is JObject result)
			{
				return result;
			}
			if (jtoken_0.Type == JTokenType.String)
			{
				string text = jtoken_0.ToString().Trim();
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				try
				{
					return JObject.Parse(text);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}
		return null;
	}

	internal static bool TgdQcJwqHFNciMF8RobJ()
	{
		return W9usUlwqsSpWiJ2YimaR == null;
	}
}
