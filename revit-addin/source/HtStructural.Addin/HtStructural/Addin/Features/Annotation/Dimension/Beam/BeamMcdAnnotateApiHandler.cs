using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

using Parameter = Autodesk.Revit.DB.Parameter;

public class BeamMcdAnnotateApiHandler
{
	private struct jBMf4RP4GUfcmVlGS7iO
	{
		public int DplP4huCZ1l;

		public int H1YP4wod2Gn;

		public int VUEP4QhbS2j;

		public int etvP468NA5H;

		public int Details;
	}

	internal static object tIlNQYwadRfIIvjXERtR;

	[McpToolAttribute("revit_beam_mcd_annotate", "Chay Auto Dim/Tag MCD dam (mat cat doc) tren cac view MCD bang AutoDimRebarMcdService (giong lenh Multi MCD). Truyen view_ids hoac beam_ids (tu tim view MCD chua dam, view song song truc dam). Tra ve so dim/tag da tao tung view.", "{\"type\":\"object\",\"properties\":{\"view_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"ID view MCD (Section/Detail/Elevation)\"},\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"ID dam de tu tim view MCD (neu khong truyen view_ids)\"},\"config_name\":{\"type\":\"string\",\"description\":\"Ten template cau hinh MCD (mac dinh Default)\"},\"clear_2d\":{\"type\":\"boolean\",\"description\":\"Xoa dim/tag/2D cu truoc khi ve (mac dinh true)\"},\"create_mcn\":{\"type\":\"boolean\",\"description\":\"Dong thoi tao MCN kem tag theo cau hinh MCD (mac dinh false)\"},\"include_views_on_sheet\":{\"type\":\"boolean\",\"description\":\"Khi tu tim theo beam_ids co lay ca view da dat len sheet (mac dinh true)\"}}}", RequiresTransaction = false)]
	public static void UULCeAm6pWo(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				if (object_1 == null)
				{
					object_1 = new JObject();
				}
				UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
				if (uIDocument != null && uIDocument.Document.Equals(document_0))
				{
					string text = ((JToken)object_1).Value<string>((object)"config_name");
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "Default";
					}
					bool flag = ((JToken)object_1).Value<bool?>((object)"clear_2d") ?? true;
					bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"create_mcn") == true;
					bool bool_ = ((JToken)object_1).Value<bool?>((object)"include_views_on_sheet") ?? true;
					JArray jArray = new JArray();
					List<View> list = new List<View>();
					if (((JObject)object_1)["view_ids"] is JArray { Count: >0 } jArray2)
					{
						foreach (JToken item in jArray2)
						{
							if (la3ClHqkbuk(item, out var long_))
							{
								View hnfP4Xw2uCD = document_0.GetElement(new ElementId(long_)) as View;
								if (hnfP4Xw2uCD == null || hnfP4Xw2uCD.IsTemplate)
								{
									jArray.Add("Bo qua id " + long_ + ": khong phai view hop le.");
								}
								else if (!bTjCetQnL5X(hnfP4Xw2uCD))
								{
									jArray.Add("Bo qua view " + hnfP4Xw2uCD.Name + ": khong phai Section/Detail/Elevation.");
								}
								else if (!list.Any((View x) => x.Id == hnfP4Xw2uCD.Id))
								{
									list.Add(hnfP4Xw2uCD);
								}
							}
						}
					}
					else
					{
						HashSet<long> hashSet = TxoClssl3m7(((JObject)object_1)["beam_ids"] as JArray);
						if (hashSet.Count == 0)
						{
							mcpToolResult_0.Error = "Can truyen view_ids hoac beam_ids.";
							return;
						}
						list = Ta9CezyfSmi(document_0, hashSet, bool_);
						if (list.Count == 0)
						{
							mcpToolResult_0.Error = "Khong tim thay view MCD nao chua cac dam da chon. Hay tao view bang revit_create_beam_mcd_views truoc.";
							return;
						}
					}
					if (list.Count == 0)
					{
						mcpToolResult_0.Error = "Khong co view MCD hop le de xu ly.";
						return;
					}
					AutoDimRebarMcdViewModel bgnVcUuODxo4S369Wrq = new AutoDimRebarMcdViewModel(uIDocument, new List<FamilyInstance>());
					bgnVcUuODxo4S369Wrq.IsAutoDetectMode = true;
					if (bgnVcUuODxo4S369Wrq.SavedConfigs != null && !bgnVcUuODxo4S369Wrq.SavedConfigs.Contains(text))
					{
						jArray.Add("Khong tim thay template '" + text + "', dung Default.");
						text = "Default";
					}
					bgnVcUuODxo4S369Wrq.SelectedConfigName = text;
					bgnVcUuODxo4S369Wrq.C9tU1Hhfj99();
					AutoDimRebarMcdService autoDimRebarMcdService = new AutoDimRebarMcdService();
					JArray jArray3 = new JArray();
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					JArray jArray4 = new JArray();
					using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP Auto Dim Tag MCD"))
					{
						transactionGroup.Start();
						foreach (View item2 in list)
						{
							JObject jObject = new JObject
							{
								["view_id"] = item2.Id.bqynAg4Pog4(),
								["view_name"] = item2.Name
							};
							try
							{
								List<FamilyInstance> list2 = BeamSupportDetector.oeJUq1BkpOZ(document_0, item2);
								if (list2 != null && list2.Count != 0)
								{
									bgnVcUuODxo4S369Wrq.SelectedBeams = list2;
									bgnVcUuODxo4S369Wrq.TargetView = item2;
									bgnVcUuODxo4S369Wrq.SelectedTabIndex = 0;
									bgnVcUuODxo4S369Wrq.IsUseManualGeometry = false;
									bgnVcUuODxo4S369Wrq.SuppressSuccessMessage = true;
									bgnVcUuODxo4S369Wrq.IsClear2D = flag;
									bgnVcUuODxo4S369Wrq.IsCreateMcnWithTag = valueOrDefault;
									if (flag)
									{
										autoDimRebarMcdService.tvbUuCKcZmL(document_0, item2);
									}
									jBMf4RP4GUfcmVlGS7iO jBMf4RP4GUfcmVlGS7iO2 = UyGCeYZHAuf(document_0, item2);
									HashSet<long> hashSet2 = ((!valueOrDefault) ? null : IRNCepAA3lf(document_0));
									autoDimRebarMcdService.XCpUuUHBy3J(uIDocument, bgnVcUuODxo4S369Wrq);
									jBMf4RP4GUfcmVlGS7iO jBMf4RP4GUfcmVlGS7iO3 = UyGCeYZHAuf(document_0, item2);
									int num5 = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.DplP4huCZ1l - jBMf4RP4GUfcmVlGS7iO2.DplP4huCZ1l);
									int num6 = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.H1YP4wod2Gn - jBMf4RP4GUfcmVlGS7iO2.H1YP4wod2Gn);
									int num7 = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.VUEP4QhbS2j - jBMf4RP4GUfcmVlGS7iO2.VUEP4QhbS2j);
									int num8 = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.etvP468NA5H - jBMf4RP4GUfcmVlGS7iO2.etvP468NA5H);
									int num9 = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.Details - jBMf4RP4GUfcmVlGS7iO2.Details);
									jObject["beam_count"] = list2.Count;
									jObject["dim_count"] = num5;
									jObject["spot_elevation_count"] = num6;
									jObject["rebar_tag_count"] = num7;
									jObject["multi_rebar_annotation_count"] = num8;
									jObject["detail_component_count"] = num9;
									if (valueOrDefault && hashSet2 != null)
									{
										JArray jArray5 = new JArray();
										foreach (long item3 in IRNCepAA3lf(document_0))
										{
											if (!hashSet2.Contains(item3))
											{
												jArray5.Add(item3);
												jArray4.Add(item3);
											}
										}
										jObject["new_mcn_view_ids"] = jArray5;
									}
									bool flag2 = num5 + num6 + num7 + num8 + num9 > 0;
									jObject["success"] = flag2;
									if (!flag2)
									{
										jObject["message"] = "Khong tao duoc dim/tag nao (xem log %APPDATA%\\HtStructural\\auto_dim_mcd.log).";
									}
									if (!flag2)
									{
										num2++;
									}
									else
									{
										num++;
									}
									num3 += num5 + num6;
									num4 += num7 + num8;
									goto IL_0627;
								}
								jObject["success"] = false;
								jObject["message"] = "Khong tim thay dam trong view.";
								num2++;
								jArray3.Add(jObject);
							}
							catch (Exception ex)
							{
								jObject["success"] = false;
								jObject["message"] = "Loi: " + ex.Message;
								num2++;
								goto IL_0627;
							}
							continue;
							IL_0627:
							jArray3.Add(jObject);
						}
						if (num <= 0)
						{
							transactionGroup.RollBack();
						}
						else
						{
							transactionGroup.Assimilate();
						}
					}
					mcpToolResult_0.Data["views"] = jArray3;
					mcpToolResult_0.Data["config_name"] = text;
					mcpToolResult_0.Data["success_count"] = num;
					mcpToolResult_0.Data["fail_count"] = num2;
					mcpToolResult_0.Data["total_dims"] = num3;
					mcpToolResult_0.Data["total_tags"] = num4;
					if (valueOrDefault)
					{
						mcpToolResult_0.Data["new_mcn_view_ids"] = jArray4;
					}
					if (jArray.Count > 0)
					{
						mcpToolResult_0.Data["warnings"] = jArray;
					}
					mcpToolResult_0.Data["message"] = "Da chay Dim/Tag MCD: thanh cong " + num + "/" + list.Count + " view, tong " + num3 + " dim, " + num4 + " tag.";
					if (num != 0)
					{
						mcpToolResult_0.Success = true;
					}
					else
					{
						mcpToolResult_0.Error = "Khong view nao duoc ghi chu thanh cong. Da hoan tac.";
					}
				}
				else
				{
					mcpToolResult_0.Error = "Khong lay duoc ActiveUIDocument tuong ung voi tai lieu hien hanh.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi khi chay Dim/Tag MCD dam: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_beam_mcn_create_annotate", "Tao view mat cat ngang dam (MCN) tai cac vi tri tuong doi tren truc dam bang CreatMcnDamService, sau do ghi chu dim/tag thep bang AutoMcnDamService.ProcessSingleView. Tra ve view_ids.", "{\"type\":\"object\",\"properties\":{\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"ID dam can tao MCN (bat buoc)\"},\"relative_positions\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"Vi tri tuong doi 0..1 doc truc dam, vd [0.15,0.5,0.85]. Uu tien hon section_count\"},\"section_count\":{\"type\":\"integer\",\"description\":\"So mat cat moi dam (mac dinh 3: 0.15/0.5/0.85)\"},\"mcd_view_id\":{\"type\":\"integer\",\"description\":\"View MCD tham chieu (mac dinh ActiveView neu la Section)\"},\"create_config_name\":{\"type\":\"string\",\"description\":\"Template cua tool Tao MCN (CreatMcnDam)\"},\"annotate_config_name\":{\"type\":\"string\",\"description\":\"Template cua tool Auto MCN Dam (ghi chu)\"},\"annotate\":{\"type\":\"boolean\",\"description\":\"Ghi chu dim/tag thep sau khi tao (mac dinh true)\"},\"naming_rule\":{\"type\":\"string\",\"description\":\"Quy tac ten, ho tro {Mark} {STT}. Mac dinh theo template ({Mark}_MCN_{STT})\"},\"scale\":{\"type\":\"integer\"},\"offset_top_mm\":{\"type\":\"number\"},\"offset_bottom_mm\":{\"type\":\"number\"},\"offset_side_mm\":{\"type\":\"number\"},\"far_clip_mm\":{\"type\":\"number\"},\"detail_type_x\":{\"type\":\"string\",\"description\":\"Ten ViewFamilyType Detail cho dam phuong X\"},\"detail_type_y\":{\"type\":\"string\",\"description\":\"Ten ViewFamilyType Detail cho dam phuong Y\"}},\"required\":[\"beam_ids\"]}", RequiresTransaction = false)]
	public static void mlDCeFUOxsZ(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				if (object_1 == null)
				{
					object_1 = new JObject();
				}
				UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
				if (uIDocument != null && uIDocument.Document.Equals(document_0))
				{
					JArray jArray = new JArray();
					HashSet<long> hashSet = TxoClssl3m7(((JObject)object_1)["beam_ids"] as JArray);
					if (hashSet.Count != 0)
					{
						List<FamilyInstance> list = new List<FamilyInstance>();
						foreach (long item in hashSet)
						{
							if (document_0.GetElement(new ElementId(item)) is FamilyInstance familyInstance && aSNClUOZaPF(familyInstance))
							{
								if (!(familyInstance.Location is LocationCurve locationCurve) || !(locationCurve.Curve is Line))
								{
									jArray.Add("Bo qua dam " + item + ": truc dam khong phai duong thang.");
								}
								else
								{
									list.Add(familyInstance);
								}
							}
							else
							{
								jArray.Add("Bo qua id " + item + ": khong phai dam.");
							}
						}
						if (list.Count != 0)
						{
							List<double> list2 = iIfClnkfCQh(object_1);
							if (list2.Count == 0)
							{
								mcpToolResult_0.Error = "Khong co vi tri cat hop le (relative_positions trong khoang 0..1).";
								return;
							}
							ViewSection viewSection = null;
							if (la3ClHqkbuk(((JObject)object_1)["mcd_view_id"], out var long_))
							{
								viewSection = document_0.GetElement(new ElementId(long_)) as ViewSection;
							}
							if (viewSection == null)
							{
								viewSection = document_0.ActiveView as ViewSection;
							}
							if (viewSection == null || viewSection.IsTemplate)
							{
								viewSection = new FilteredElementCollector(document_0).OfClass(typeof(ViewSection)).Cast<ViewSection>().FirstOrDefault((ViewSection v) => !v.IsTemplate);
							}
							if (viewSection == null)
							{
								mcpToolResult_0.Error = "Khong tim thay ViewSection nao de lam view tham chieu (mcd_view_id).";
								return;
							}
							bool flag = ((JToken)object_1).Value<bool?>((object)"annotate") ?? true;
							string text = ((JToken)object_1).Value<string>((object)"create_config_name");
							string text2 = ((JToken)object_1).Value<string>((object)"annotate_config_name");
							AutoMcnDamViewModel autoMcnDamViewModel2 = null;
							List<Element> list3 = null;
							AutoMcnDamService autoMcnDamService = null;
							if (flag)
							{
								autoMcnDamViewModel2 = new AutoMcnDamViewModel(document_0);
								if (!string.IsNullOrWhiteSpace(text2))
								{
									if (autoMcnDamViewModel2.SavedConfigs == null || !autoMcnDamViewModel2.SavedConfigs.Contains(text2))
									{
										jArray.Add("Khong tim thay template ghi chu '" + text2 + "', dung mac dinh.");
									}
									else
									{
										autoMcnDamViewModel2.SelectedConfigItem = text2;
									}
								}
								autoMcnDamService = new AutoMcnDamService();
								list3 = new List<Element>();
								list3.AddRange(new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements());
								list3.AddRange(new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements());
							}
							McnSectionCreator mcnSectionCreator2 = new McnSectionCreator();
							JArray jArray2 = new JArray();
							JArray jArray3 = new JArray();
							int num = 0;
							using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP Tao va ghi chu MCN dam"))
							{
								transactionGroup.Start();
								foreach (FamilyInstance item2 in list)
								{
									JObject jObject = new JObject { ["beam_id"] = item2.Id.bqynAg4Pog4() };
									Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
									object obj;
									if (parameter != null)
									{
										obj = parameter.AsString();
										if (obj != null)
										{
											goto IL_0395;
										}
									}
									else
									{
										obj = null;
									}
									obj = string.Empty;
									goto IL_0395;
									IL_0395:
									jObject["mark"] = (string?)obj;
									JObject jObject2 = jObject;
									try
									{
										CreatMcnDamViewModel creatMcnDamViewModel2 = new CreatMcnDamViewModel(uIDocument, new List<FamilyInstance> { item2 }, new List<XYZ>(), viewSection);
										if (!string.IsNullOrWhiteSpace(text))
										{
											if (creatMcnDamViewModel2.SavedConfigs != null && creatMcnDamViewModel2.SavedConfigs.Contains(text))
											{
												creatMcnDamViewModel2.SelectedConfigItem = text;
											}
											else if (jArray3.Count == 0)
											{
												jArray.Add("Khong tim thay template tao MCN '" + text + "', dung mac dinh.");
											}
										}
										gb9ClVkNTAU(creatMcnDamViewModel2, (JToken)object_1);
										creatMcnDamViewModel2.PlaceOnSheet = false;
										Line line = (Line)((LocationCurve)item2.Location).Curve;
										string text3 = jObject2.Value<string>("mark");
										if (string.IsNullOrEmpty(text3))
										{
											text3 = item2.Name;
										}
										creatMcnDamViewModel2.PickedPoints.Clear();
										int num2 = 1;
										foreach (double item3 in list2)
										{
											XYZ worldPoint = line.Evaluate(item3, normalized: true);
											creatMcnDamViewModel2.PickedPoints.Add(new McnPickPoint
											{
												Index = num2,
												WorldPoint = worldPoint,
												NearestBeam = item2,
												BeamMark = text3,
												ExpectedName = (creatMcnDamViewModel2.NamingRule ?? "{Mark}_MCN_{STT}").Replace("{Mark}", text3).Replace("{STT}", num2.ToString())
											});
											num2++;
										}
										List<ElementId> list4 = mcnSectionCreator2.KgIU5VoJsHQ(document_0, creatMcnDamViewModel2) ?? new List<ElementId>();
										JArray jArray4 = new JArray();
										foreach (ElementId item4 in list4)
										{
											View view = document_0.GetElement(item4) as View;
											JObject jObject3 = new JObject
											{
												["view_id"] = item4.bqynAg4Pog4(),
												["view_name"] = ((view == null) ? string.Empty : view.Name)
											};
											if (flag && view != null)
											{
												jBMf4RP4GUfcmVlGS7iO jBMf4RP4GUfcmVlGS7iO2 = UyGCeYZHAuf(document_0, view);
												bool flag2 = false;
												string text4 = null;
												using (Transaction transaction = new Transaction(document_0, "MCP Ghi chu MCN: " + view.Name))
												{
													transaction.Start();
													try
													{
														flag2 = autoMcnDamService.k2vUEsmjCDL(document_0, view, item2, list3, autoMcnDamViewModel2);
														transaction.Commit();
													}
													catch (Exception ex)
													{
														if (transaction.GetStatus() == TransactionStatus.Started)
														{
															transaction.RollBack();
														}
														text4 = ex.Message;
													}
												}
												jBMf4RP4GUfcmVlGS7iO jBMf4RP4GUfcmVlGS7iO3 = UyGCeYZHAuf(document_0, view);
												jObject3["annotated"] = flag2;
												jObject3["dim_count"] = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.DplP4huCZ1l - jBMf4RP4GUfcmVlGS7iO2.DplP4huCZ1l);
												jObject3["rebar_tag_count"] = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.VUEP4QhbS2j - jBMf4RP4GUfcmVlGS7iO2.VUEP4QhbS2j);
												jObject3["multi_rebar_annotation_count"] = Math.Max(0, jBMf4RP4GUfcmVlGS7iO3.etvP468NA5H - jBMf4RP4GUfcmVlGS7iO2.etvP468NA5H);
												if (text4 != null)
												{
													jObject3["annotate_error"] = text4;
												}
												if (flag2)
												{
													num++;
												}
											}
											jArray4.Add(jObject3);
											jArray2.Add(item4.bqynAg4Pog4());
										}
										jObject2["views"] = jArray4;
										jObject2["created_count"] = list4.Count;
										if (list4.Count < list2.Count)
										{
											jObject2["message"] = "Chi tao duoc " + list4.Count + "/" + list2.Count + " MCN (kiem tra ViewFamilyType Detail).";
										}
									}
									catch (Exception ex2)
									{
										jObject2["created_count"] = 0;
										jObject2["message"] = "Loi: " + ex2.Message;
									}
									jArray3.Add(jObject2);
								}
								if (jArray2.Count <= 0)
								{
									transactionGroup.RollBack();
								}
								else
								{
									transactionGroup.Assimilate();
								}
							}
							mcpToolResult_0.Data["view_ids"] = jArray2;
							mcpToolResult_0.Data["beams"] = jArray3;
							mcpToolResult_0.Data["relative_positions"] = new JArray(list2);
							mcpToolResult_0.Data["mcd_view_id"] = viewSection.Id.bqynAg4Pog4();
							if (flag)
							{
								mcpToolResult_0.Data["annotated_count"] = num;
							}
							if (jArray.Count > 0)
							{
								mcpToolResult_0.Data["warnings"] = jArray;
							}
							mcpToolResult_0.Data["message"] = "Da tao " + jArray2.Count + " view MCN cho " + list.Count + " dam" + (flag ? (", ghi chu thanh cong " + num + " view.") : ".");
							if (jArray2.Count != 0)
							{
								mcpToolResult_0.Success = true;
							}
							else
							{
								mcpToolResult_0.Error = "Khong tao duoc view MCN nao. Kiem tra ViewFamilyType Detail trong du an.";
							}
						}
						else
						{
							mcpToolResult_0.Error = "Khong co dam hop le.";
						}
					}
					else
					{
						mcpToolResult_0.Error = "Thieu tham so beam_ids.";
					}
				}
				else
				{
					mcpToolResult_0.Error = "Khong lay duoc ActiveUIDocument tuong ung voi tai lieu hien hanh.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi khi tao/ghi chu MCN dam: " + ex3.Message;
		}
	}

	private static jBMf4RP4GUfcmVlGS7iO UyGCeYZHAuf(Document document_0, Element element_0)
	{
		jBMf4RP4GUfcmVlGS7iO result = default;
		try
		{
			result.DplP4huCZ1l = D5HCedBIwjD(document_0, element_0, BuiltInCategory.OST_Dimensions);
			result.H1YP4wod2Gn = D5HCedBIwjD(document_0, element_0, BuiltInCategory.OST_SpotElevations);
			result.VUEP4QhbS2j = D5HCedBIwjD(document_0, element_0, BuiltInCategory.OST_RebarTags);
			result.etvP468NA5H = D5HCedBIwjD(document_0, element_0, BuiltInCategory.OST_MultiReferenceAnnotations);
			result.Details = D5HCedBIwjD(document_0, element_0, BuiltInCategory.OST_DetailComponents);
		}
		catch
		{
		}
		return result;
	}

	private static int D5HCedBIwjD(Document document_0, Element element_0, BuiltInCategory builtInCategory_0)
	{
		try
		{
			return new FilteredElementCollector(document_0, element_0.Id).OfCategory(builtInCategory_0).WhereElementIsNotElementType().GetElementCount();
		}
		catch
		{
			return 0;
		}
	}

	private static HashSet<long> IRNCepAA3lf(Document document_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		foreach (ElementId item in new FilteredElementCollector(document_0).OfClass(typeof(ViewSection)).ToElementIds())
		{
			hashSet.Add(item.bqynAg4Pog4());
		}
		return hashSet;
	}

	private static bool bTjCetQnL5X(View view_0)
	{
		if (view_0.ViewType == ViewType.Section || view_0.ViewType == ViewType.Detail)
		{
			return true;
		}
		return view_0.ViewType == ViewType.Elevation;
	}

	private static List<View> Ta9CezyfSmi(Document document_0, HashSet<long> hashSet_0, bool bool_0)
	{
		List<View> list = new List<View>();
		Dictionary<long, XYZ> dictionary = new Dictionary<long, XYZ>();
		foreach (long item in hashSet_0)
		{
			if (document_0.GetElement(new ElementId(item)) is FamilyInstance { Location: LocationCurve { Curve: Line curve } })
			{
				dictionary[item] = curve.Direction.Normalize();
			}
		}
		if (dictionary.Count != 0)
		{
			HashSet<long> hashSet = new HashSet<long>();
			if (!bool_0)
			{
				foreach (Viewport item2 in new FilteredElementCollector(document_0).OfClass(typeof(Viewport)).Cast<Viewport>())
				{
					hashSet.Add(item2.ViewId.bqynAg4Pog4());
				}
			}
			foreach (ViewSection item3 in new FilteredElementCollector(document_0).OfClass(typeof(ViewSection)).Cast<ViewSection>().Where((ViewSection v) =>
			{
				if (v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail;
			})
				.ToList())
			{
				try
				{
					if (!bool_0 && hashSet.Contains(item3.Id.bqynAg4Pog4()))
					{
						continue;
					}
					XYZ viewDirection = item3.ViewDirection;
					foreach (ElementId item4 in new FilteredElementCollector(document_0, item3.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElementIds())
					{
						if (dictionary.TryGetValue(item4.bqynAg4Pog4(), out var value) && !(Math.Abs(viewDirection.DotProduct(value)) >= 0.3))
						{
							list.Add(item3);
							break;
						}
					}
				}
				catch
				{
				}
			}
			return list.OrderBy((View x) => x.Name).ToList();
		}
		return list;
	}

	private static void gb9ClVkNTAU(CreatMcnDamViewModel creatMcnDamViewModel_0, JToken jtoken_0)
	{
		string text = jtoken_0.Value<string>("naming_rule");
		if (!string.IsNullOrWhiteSpace(text))
		{
			creatMcnDamViewModel_0.NamingRule = text;
		}
		int? num = jtoken_0.Value<int?>("scale");
		if (num.HasValue && num.Value > 0)
		{
			creatMcnDamViewModel_0.ScaleMCN = num.Value;
		}
		double? num2 = jtoken_0.Value<double?>("offset_top_mm");
		if (num2.HasValue)
		{
			creatMcnDamViewModel_0.OffsetTop = num2.Value;
		}
		num2 = jtoken_0.Value<double?>("offset_bottom_mm");
		if (num2.HasValue)
		{
			creatMcnDamViewModel_0.OffsetBottom = num2.Value;
		}
		num2 = jtoken_0.Value<double?>("offset_side_mm");
		if (num2.HasValue)
		{
			creatMcnDamViewModel_0.OffsetSide = num2.Value;
		}
		num2 = jtoken_0.Value<double?>("far_clip_mm");
		if (num2.HasValue && num2.Value > 0.0)
		{
			creatMcnDamViewModel_0.FarClipOffset = num2.Value;
		}
		string VAYP4f9s2V4 = jtoken_0.Value<string>("detail_type_x");
		string tVpP4IhNg2X = jtoken_0.Value<string>("detail_type_y");
		if (creatMcnDamViewModel_0.DetailTypes == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(VAYP4f9s2V4))
		{
			ViewFamilyType viewFamilyType = creatMcnDamViewModel_0.DetailTypes.FirstOrDefault((ViewFamilyType x) => x.Name.Equals(VAYP4f9s2V4.Trim(), StringComparison.OrdinalIgnoreCase));
			if (viewFamilyType != null)
			{
				creatMcnDamViewModel_0.SelectedDetailTypeX = viewFamilyType;
			}
		}
		if (!string.IsNullOrWhiteSpace(tVpP4IhNg2X))
		{
			ViewFamilyType viewFamilyType2 = creatMcnDamViewModel_0.DetailTypes.FirstOrDefault((ViewFamilyType x) => x.Name.Equals(tVpP4IhNg2X.Trim(), StringComparison.OrdinalIgnoreCase));
			if (viewFamilyType2 != null)
			{
				creatMcnDamViewModel_0.SelectedDetailTypeY = viewFamilyType2;
			}
		}
	}

	private static List<double> iIfClnkfCQh(object object_1)
	{
		List<double> list = new List<double>();
		if (!(((JObject)object_1)["relative_positions"] is JArray { Count: >0 } jArray))
		{
			int num = ((JToken)object_1).Value<int?>((object)"section_count") ?? 3;
			if (num < 1)
			{
				num = 1;
			}
			if (num > 20)
			{
				num = 20;
			}
			if (num != 1)
			{
				double num2 = 0.15;
				double num3 = 0.85;
				for (int i = 0; i < num; i++)
				{
					list.Add(Math.Round(num2 + (num3 - num2) * (double)i / (double)(num - 1), 4));
				}
				return list;
			}
			list.Add(0.5);
			return list;
		}
		foreach (JToken item in jArray)
		{
			try
			{
				double num4 = item.Value<double>();
				if (num4 >= 0.0 && num4 <= 1.0)
				{
					list.Add(num4);
				}
			}
			catch
			{
			}
		}
		return (from x in list.Distinct()
			orderby x
			select x).ToList();
	}

	private static HashSet<long> TxoClssl3m7(JArray jarray_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		if (jarray_0 != null)
		{
			foreach (JToken item in jarray_0)
			{
				if (la3ClHqkbuk(item, out var long_))
				{
					hashSet.Add(long_);
				}
			}
			return hashSet;
		}
		return hashSet;
	}

	private static bool la3ClHqkbuk(object object_1, out long long_0)
	{
		long_0 = 0L;
		if (object_1 != null && ((JToken)object_1).Type != JTokenType.Null)
		{
			try
			{
				long_0 = ((IEnumerable<JToken>)object_1).Value<long>();
				return long_0 > 0L;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private static bool aSNClUOZaPF(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2001320L;
	}

	internal static bool YR7tL3wapH59TTGlHbQT()
	{
		return tIlNQYwadRfIIvjXERtR == null;
	}
}
