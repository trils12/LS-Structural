using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class RebarShapeMcpTools
{
	internal static object tlqSHwwac1gtr7KfWqpk;

	[McpToolAttribute("revit_analyze_rebar_shape", "Phan tich hinh hoc cot thep trong Revit (tim tim thep, goc uon, ban kinh) va trich xuat tham so A, B, C, D, L_Tong", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"elementId\": { \"type\": \"integer\", \"description\": \"ElementId cua Rebar can phan tich (tuy chon)\" },\r\n                    \"useSelection\": { \"type\": \"boolean\", \"description\": \"True neu muon phan tich thanh thep dang duoc chon tren man hinh Revit\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void kipCLPVW7Ui(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		Rebar rebar = null;
		int num = jobject_0?.Value<int?>("elementId") ?? (-1);
		if (num > 0)
		{
			rebar = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) as Rebar;
		}
		if (rebar == null && uiapplication_0.ActiveUIDocument != null)
		{
			foreach (ElementId elementId in uiapplication_0.ActiveUIDocument.Selection.GetElementIds())
			{
				if (document_0.GetElement(elementId) is Rebar rebar2)
				{
					rebar = rebar2;
					break;
				}
			}
		}
		if (rebar == null && document_0.ActiveView != null)
		{
			rebar = new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfClass(typeof(Rebar)).Cast<Rebar>().FirstOrDefault();
		}
		if (rebar != null)
		{
			RebarShapeSignature rebarShapeSignature = RebarShapeAnalyzer.F4lLEMFqEAs(rebar, document_0);
			JObject jObject = new JObject
			{
				["elementId"] = rebarShapeSignature.ElementId,
				["shapeCode"] = rebarShapeSignature.ShapeCode,
				["shapeDescription"] = rebarShapeSignature.ShapeDescription,
				["barDiameterMm"] = rebarShapeSignature.BarDiameterMm,
				["bendRadiusMm"] = rebarShapeSignature.BendRadiusMm,
				["totalLengthMm"] = rebarShapeSignature.TotalLengthMm,
				["formula"] = rebarShapeSignature.Formula,
				["signatureHash"] = rebarShapeSignature.SignatureHash,
				["parameters"] = JObject.FromObject(rebarShapeSignature.Parameters),
				["segmentsCount"] = rebarShapeSignature.Segments.Count
			};
			JArray jArray = new JArray();
			foreach (RebarShapeSegment segment in rebarShapeSignature.Segments)
			{
				jArray.Add(new JObject
				{
					["index"] = segment.Index,
					["paramName"] = segment.ParamName,
					["type"] = segment.Type,
					["lengthMm"] = segment.LengthMm,
					["angleDeg"] = segment.AngleDeg
				});
			}
			jObject["segments"] = jArray;
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = jObject;
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay thanh thep (Rebar) nao de phan tich. Vui long chon 1 thanh thep tren man hinh hoac truyen elementId.";
		}
	}

	[McpToolAttribute("revit_create_rebar_2d_family", "Tu dong tao mot Family Shape thep 2D (.rfa) co gan tham bien co gian (A, B, C, D, L_Tong) va nap vao Project Revit", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"familyName\": { \"type\": \"string\", \"description\": \"Ten Family tuy chinh (vi du: HT_Rebar2D_UBar_D16)\" },\r\n                    \"shapeCode\": { \"type\": \"string\", \"description\": \"Ma kieu dang: Shape_00 (Thang), Shape_11 (Chu L), Shape_21 (Chu U), Shape_51 (Dai chu nhat)\" },\r\n                    \"parameters\": {\r\n                        \"type\": \"object\",\r\n                        \"description\": \"Doi tuong chua gia tri cac tham bien do dai mm (vi du: {\\\"A\\\": 400, \\\"B\\\": 250, \\\"C\\\": 250, \\\"d\\\": 12, \\\"R\\\": 24})\"\r\n                    },\r\n                    \"formula\": { \"type\": \"string\", \"description\": \"Cong thuc tinh tong chieu dai L_Tong (tuy chon, vi du: A + B + C)\" },\r\n                    \"isInstanceParameter\": { \"type\": \"boolean\", \"description\": \"True neu muon cac bien A, B, C la bien Instance, False la Type\" },\r\n                    \"mode\": { \"type\": \"string\", \"description\": \"DetailItem (mac dinh) hoac GenericAnnotation\" }\r\n                },\r\n                \"required\": [\"shapeCode\"]\r\n            }", RequiresTransaction = false)]
	public void WPiCLR5nqD3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		object obj;
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = jobject_0.Value<string>("shapeCode");
			if (obj != null)
			{
				goto IL_02e6;
			}
		}
		obj = "Shape_00";
		goto IL_02e6;
		IL_02e6:
		string text = (string)obj;
		string familyName = jobject_0?.Value<string>("familyName");
		string formula = jobject_0?.Value<string>("formula");
		bool valueOrDefault = jobject_0?.Value<bool?>("isInstanceParameter") == true;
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
				goto IL_004b;
			}
		}
		obj2 = "DetailItem";
		goto IL_004b;
		IL_004b:
		string mode = (string)obj2;
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		if (jobject_0?["parameters"] is JObject jObject)
		{
			foreach (JProperty item in jObject.Properties())
			{
				if (double.TryParse(item.Value.ToString(), out var result))
				{
					dictionary[item.Name] = result;
				}
			}
		}
		RebarShapeFamilySpec aqZKH4LEclurgWuWC75X_ = new RebarShapeFamilySpec
		{
			FamilyName = familyName,
			ShapeCode = text,
			Parameters = dictionary,
			Formula = formula,
			IsInstanceParameter = valueOrDefault,
			Mode = mode
		};
		try
		{
			if (document_0.IsFamilyDocument)
			{
				ParametricRebarShapeFamilyBuilder.MKGLEwD9eOB(document_0, aqZKH4LEclurgWuWC75X_, out var string_);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["familyName"] = document_0.Title,
					["isFamilyDocument"] = true,
					["shapeCode"] = text,
					["warning"] = string_,
					["status"] = "Da tao thanh cong Shape thep 2D co tham bien truc tiep tren Family dang mo!"
				};
				return;
			}
			Family family = ParametricRebarShapeFamilyBuilder.gMaLEhAMjOt(document_0, aqZKH4LEclurgWuWC75X_, out var string_2, out var string_3, out var string_4);
			List<int> o = ((family != null) ? (from id in family.GetFamilySymbolIds()
				select id.bqynAg4Pog4()).ToList() : new List<int>());
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["familyName"] = string_2,
				["rfaPath"] = string_3,
				["shapeCode"] = text,
				["familyId"] = family?.Id.bqynAg4Pog4() ?? (-1),
				["symbolIds"] = JArray.FromObject(o),
				["warning"] = string_4,
				["status"] = "Family da duoc tao va nap thanh cong vao Project"
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi khi tao Family thep 2D: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_batch_generate_rebar_families", "Quet toan bo cot thep trong View hoac Du an, loc trung lap theo Signature Hash va tu dong sinh bo Family 2D cho tat ca cac Shape thep", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"viewOnly\": { \"type\": \"boolean\", \"description\": \"True neu chi quet cac thanh thep trong Active View hien tai\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void TenCLJ6UdXa(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 != null)
		{
			List<Rebar> list = (((jobject_0?.Value<bool?>("viewOnly") ?? true) && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0)).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong tim thay thanh thep nao trong pham vi quet.";
				return;
			}
			Dictionary<string, RebarShapeSignature> dictionary = new Dictionary<string, RebarShapeSignature>();
			foreach (Rebar item in list)
			{
				try
				{
					RebarShapeSignature rebarShapeSignature = RebarShapeAnalyzer.F4lLEMFqEAs(item, document_0);
					if (!string.IsNullOrEmpty(rebarShapeSignature.SignatureHash) && !dictionary.ContainsKey(rebarShapeSignature.SignatureHash))
					{
						dictionary[rebarShapeSignature.SignatureHash] = rebarShapeSignature;
					}
				}
				catch
				{
				}
			}
			JArray jArray = new JArray();
			int num = 0;
			foreach (KeyValuePair<string, RebarShapeSignature> item2 in dictionary)
			{
				RebarShapeSignature value = item2.Value;
				string familyName = "HT_Rebar2D_" + value.ShapeCode + "_" + value.SignatureHash;
				RebarShapeFamilySpec aqZKH4LEclurgWuWC75X_ = new RebarShapeFamilySpec
				{
					FamilyName = familyName,
					ShapeCode = value.ShapeCode,
					Parameters = value.Parameters,
					Formula = value.Formula,
					IsInstanceParameter = false,
					Mode = "DetailItem"
				};
				try
				{
					Family family = ParametricRebarShapeFamilyBuilder.gMaLEhAMjOt(document_0, aqZKH4LEclurgWuWC75X_, out var string_, out var _, out var _);
					jArray.Add(new JObject
					{
						["familyName"] = string_,
						["shapeCode"] = value.ShapeCode,
						["signatureHash"] = value.SignatureHash,
						["familyId"] = family?.Id.bqynAg4Pog4() ?? (-1),
						["parameters"] = JObject.FromObject(value.Parameters)
					});
					num++;
				}
				catch
				{
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["totalRebarsScanned"] = list.Count,
				["uniqueShapesFound"] = dictionary.Count,
				["familiesGeneratedCount"] = num,
				["families"] = jArray
			};
		}
		else
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
		}
	}

	private static string t54CLDUPwYu(Application application_0, string string_0)
	{
		string text = (string_0 ?? "").ToLowerInvariant();
		List<string> list = new List<string>();
		if (!text.Contains("door") && !text.Contains("cua"))
		{
			if (text.Contains("window") || text.Contains("cuaso"))
			{
				list.Add("*Metric Window*.rft");
				list.Add("*Window*.rft");
			}
			else if (!text.Contains("wall") && !text.Contains("tuong"))
			{
				if (!text.Contains("casework") && !text.Contains("cabinet") && !text.Contains("tu"))
				{
					if (text.Contains("furniture") || text.Contains("noithat"))
					{
						list.Add("*Metric Furniture*.rft");
						list.Add("*Furniture*.rft");
					}
				}
				else
				{
					list.Add("*Metric Casework*.rft");
					list.Add("*Casework*.rft");
				}
			}
			else
			{
				list.Add("*Metric Generic Model wall based*.rft");
				list.Add("*wall based*.rft");
			}
		}
		else
		{
			list.Add("*Metric Door*.rft");
			list.Add("*Door*.rft");
		}
		list.Add("*Metric Generic Model*.rft");
		list.Add("*Generic Model*.rft");
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Templates");
		if (Directory.Exists(path))
		{
			foreach (string item in list)
			{
				try
				{
					string[] files = Directory.GetFiles(path, item, SearchOption.AllDirectories);
					if (files.Length != 0)
					{
						return files[0];
					}
				}
				catch
				{
				}
			}
		}
		string familyTemplatePath = application_0.FamilyTemplatePath;
		if (!string.IsNullOrEmpty(familyTemplatePath) && Directory.Exists(familyTemplatePath))
		{
			foreach (string item2 in list)
			{
				try
				{
					string[] files2 = Directory.GetFiles(familyTemplatePath, item2, SearchOption.AllDirectories);
					if (files2.Length == 0)
					{
						continue;
					}
					return files2[0];
				}
				catch
				{
				}
			}
		}
		string path2 = "C:\\ProgramData\\Autodesk";
		if (Directory.Exists(path2))
		{
			foreach (string item3 in list)
			{
				try
				{
					string[] files3 = Directory.GetFiles(path2, item3, SearchOption.AllDirectories);
					if (files3.Length != 0)
					{
						return files3[0];
					}
				}
				catch
				{
				}
			}
		}
		return null;
	}

	[McpToolAttribute("revit_build_dynamic_family", "Sieu Cong Cu Xay dung hoac Cap nhat Revit Family hoan toan dong qua JSON: ho tro toan dien Parameters (Length, Angle, Int, Num, YesNo, Text, Material, Shared), ReferencePlanes, ReferenceLines, Curves (Detail, Symbolic, Model), Subcategories/ObjectStyles, FilledRegions (Hatch), 3D Forms (Extrusions Solid & Void), Dimensions (Linear, Endpoints, Radial, Diameter, Angular, ArcLength, EQ, Prefix, Suffix, Above, Below), Nested Families (nhan dong long vao va binding tham so), Labels quan ly nhan Tag/Annotation, Alignments, TextNotes, Controls (Flip), Formulas, Types, Category & System Settings (Tag/Model/Detail), Type Catalog .txt", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"clearArtifacts\": { \"type\": \"boolean\", \"description\": \"True neu muon xoa sach hinh hoc cu va ve lai tu dau (bao ton Origin RefPlanes)\" },\r\n                    \"purgeUnused\": { \"type\": \"boolean\", \"description\": \"True neu muon tu dong don dep rac lam nhe file Family\" },\r\n                    \"category\": { \"type\": \"string\", \"description\": \"Doi Category: GenericAnnotation, RebarTags, StructuralFramingTags, DetailComponents, GenericModel, StructuralFraming, StructuralColumns...\" },\r\n                    \"isShared\": { \"type\": \"boolean\", \"description\": \"True neu muon danh dau Shared Family de thong ke doc lap trong Project\" },\r\n                    \"isWorkPlaneBased\": { \"type\": \"boolean\", \"description\": \"True neu dat theo Work Plane\" },\r\n                    \"defaultTypeName\": { \"type\": \"string\", \"description\": \"Ten kieu FamilyType mac dinh\" },\r\n                    \"subcategories\": { \"type\": \"array\", \"description\": \"Danh sach Subcategories Object Styles (name, color: [r,g,b], lineWeight: 1-16)\" },\r\n                    \"parameters\": { \"type\": \"array\", \"description\": \"Danh sach tham so (name, type: Length/Angle/Integer/Number/YesNo/Text/Material, value, isInstance, isShared, description)\" },\r\n                    \"referencePlanes\": { \"type\": \"array\", \"description\": \"Danh sach Reference Planes (id, origin, direction, name, pinned)\" },\r\n                    \"referenceLines\": { \"type\": \"array\", \"description\": \"Danh sach Reference Lines xoay (id, start, end)\" },\r\n                    \"curves\": { \"type\": \"array\", \"description\": \"Danh sach Curves (id, type: line/arc3pt/arcCenterRadius/circle, kind: detail/symbolic/model, subcategory, visibleParam, start, end, p1, p2, mid...)\" },\r\n                    \"filledRegions\": { \"type\": \"array\", \"description\": \"Danh sach Filled Regions (id, typeName, boundary/loops, visibleParam)\" },\r\n                    \"forms\": { \"type\": \"array\", \"description\": \"Danh sach 3D Forms (id, formType: extrusion/blend/revolve/sweep/sweptblend, isSolid: true/false, profile, bottomProfile, topProfile, path, startOffsetMm, endOffsetMm, axisStart, axisEnd, startAngleDeg, endAngleDeg, materialParam, visibleParam)\" },\r\n                    \"dimensions\": { \"type\": \"array\", \"description\": \"Danh sach Dimensions (type: linear/linear_endpoints/radial/diameter/angular, refs, curveId, line, label, prefix, suffix, above, below, valueOverride, equality, center)\" },\r\n                    \"nestedFamilies\": { \"type\": \"array\", \"description\": \"Danh sach Nested Families / Annotations long vao (familyPath/familyName, location, typeName, parameterBindings, visibleParam)\" },\r\n                    \"labels\": { \"type\": \"array\", \"description\": \"Danh sach quan ly TextElement/Label trong Family Tag/Annotation (targetText, index, positionMm, visibleParam)\" },\r\n                    \"alignments\": { \"type\": \"array\", \"description\": \"Danh sach khoa Alignment giua RefPlane va Curve (ref, curveId, curveEndPoint)\" },\r\n                    \"textNotes\": { \"type\": \"array\", \"description\": \"Danh sach TextNotes ghi chu (text, origin)\" },\r\n                    \"controls\": { \"type\": \"array\", \"description\": \"Danh sach nut lat hinh Flip Controls (type: SingleHorizontal/DoubleHorizontal/SingleVertical/DoubleVertical, origin)\" },\r\n                    \"formulas\": { \"type\": \"object\", \"description\": \"Doi tuong cong thuc toan hoc cho cac tham so\" },\r\n                    \"reorderParameters\": { \"type\": \"array\", \"description\": \"Danh sach ten tham so sap xep thu tu hien thi\" },\r\n                    \"types\": { \"type\": \"array\", \"description\": \"Danh sach Family Types va gia tri tham so theo type\" },\r\n                    \"exportTypeCatalogPath\": { \"type\": \"string\", \"description\": \"Duong dan luu file bang tra .txt Type Catalog\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void HQPCLbRl9gE(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		try
		{
			if (document_0.IsFamilyDocument)
			{
				bool success = DynamicFamilyBuilder.NIBLE5OXZU8(document_0, jobject_0 ?? new JObject(), out var jobject_1, out var string_);
				mcpToolResult_0.Success = success;
				mcpToolResult_0.Data = new JObject
				{
					["mode"] = "family_document",
					["familyName"] = document_0.Title,
					["isFamilyDocument"] = true,
					["summary"] = jobject_1,
					["warning"] = string_,
					["status"] = "Kich ban JSON da duoc thuc thi thanh cong trong Family Document!"
				};
				return;
			}
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("category");
				if (obj != null)
				{
					goto IL_00e0;
				}
			}
			else
			{
				obj = null;
			}
			obj = "OST_Casework";
			goto IL_00e0;
			IL_00e0:
			string string_2 = (string)obj;
			string text = t54CLDUPwYu(uiapplication_0.Application, string_2);
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				mcpToolResult_0.Error = "Khong tim thay file Family Template (.rft) tren may tinh. Vui long mo 1 file Family (.rfa) tren Revit truoc khi ban lenh.";
				return;
			}
			Document document = uiapplication_0.Application.NewFamilyDocument(text);
			JObject jobject_2;
			string string_3;
			object obj2;
			if (document != null)
			{
				if (!DynamicFamilyBuilder.NIBLE5OXZU8(document, jobject_0 ?? new JObject(), out jobject_2, out string_3))
				{
					document.Close(saveModified: false);
					mcpToolResult_0.Error = "Loi khi tao hinh hoc trong Family: " + string_3;
					return;
				}
				if (jobject_0 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jobject_0.Value<string>("defaultTypeName");
					if (obj2 != null)
					{
						goto IL_052a;
					}
				}
				obj2 = $"HT_Cabinet_{DateTime.Now:yyyyMMdd_HHmmss}";
				goto IL_052a;
			}
			mcpToolResult_0.Error = "Khong the khoi tao Family Document tu template: " + text;
			return;
			IL_052a:
			string text2 = (string)obj2;
			string HXsPqtt8CXb = text2;
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				HXsPqtt8CXb = HXsPqtt8CXb.Replace(oldChar, '_');
			}
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "GeneratedFamilies");
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			string text4 = Path.Combine(text3, HXsPqtt8CXb + ".rfa");
			SaveAsOptions options = new SaveAsOptions
			{
				OverwriteExistingFile = true
			};
			document.SaveAs(text4, options);
			document.Close(saveModified: false);
			Family family = null;
			using Transaction transaction = new Transaction(document_0, "Nap Family Tu Web Studio");
			transaction.Start();
			document_0.LoadFamily(text4, new ColumnOverwriteFamilyLoadOptions(), out family);
			if (family == null)
			{
				family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(HXsPqtt8CXb, StringComparison.OrdinalIgnoreCase));
			}
			int num = -1;
			if (family != null)
			{
				ElementId elementId = family.GetFamilySymbolIds().FirstOrDefault();
				if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is FamilySymbol familySymbol)
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
					Level level = document_0.ActiveView?.GenLevel;
					if (level == null)
					{
						level = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
							orderby l.Elevation
							select l).FirstOrDefault();
					}
					if (level != null)
					{
						try
						{
							if (familySymbol.Family.FamilyPlacementType != FamilyPlacementType.OneLevelBasedHosted)
							{
								FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(XYZ.Zero, familySymbol, level, StructuralType.NonStructural);
								if (familyInstance != null)
								{
									num = familyInstance.Id.bqynAg4Pog4();
								}
							}
							else
							{
								Wall wall = new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfClass(typeof(Wall)).Cast<Wall>().FirstOrDefault();
								if (wall != null)
								{
									XYZ location = ((!(wall.Location is LocationCurve locationCurve)) ? XYZ.Zero : ((locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5));
									FamilyInstance familyInstance2 = document_0.Create.NewFamilyInstance(location, familySymbol, wall, level, StructuralType.NonStructural);
									if (familyInstance2 != null)
									{
										num = familyInstance2.Id.bqynAg4Pog4();
									}
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			transaction.Commit();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["mode"] = "project_document",
				["familyName"] = HXsPqtt8CXb,
				["rfaPath"] = text4,
				["familyId"] = family?.Id.bqynAg4Pog4() ?? (-1),
				["instanceId"] = num,
				["summary"] = jobject_2,
				["warning"] = string_3,
				["status"] = "Da tu dong tao Family, nap vao Project va dat vao ban ve thanh cong!"
			};
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi khi thuc thi Dynamic Family Builder: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_strip_footing_family", "Tu dong xay dung Family Mong Bang 3D Parametric tren Family dang mo (Line-based): tu dong tao Profile HT_Profile_MongBang.rfa co day du rang buoc hinh hoc (RefPlanes, EQ, Dimensions, Labels, Alignments), nap vao Host Family, dung Sweep 3D Than Mong va Be Tong Lot, associate tham so va tao 3 Type mau", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"B_Mong\": { \"type\": \"number\", \"description\": \"Chieu rong ban mong mm (mac dinh 1300)\" },\r\n                    \"B_Dam\": { \"type\": \"number\", \"description\": \"Chieu rong suon dam mm (mac dinh 300)\" },\r\n                    \"H_Dam\": { \"type\": \"number\", \"description\": \"Tong chieu cao dam mong mm (mac dinh 600)\" },\r\n                    \"H_Canh\": { \"type\": \"number\", \"description\": \"Chieu cao canh mong dung mm (mac dinh 200)\" },\r\n                    \"H_Vat\": { \"type\": \"number\", \"description\": \"Chieu cao vat nghieng mm (mac dinh 150)\" },\r\n                    \"H_Lot\": { \"type\": \"number\", \"description\": \"Chieu day be tong lot mm (mac dinh 100)\" },\r\n                    \"B_LotChia\": { \"type\": \"number\", \"description\": \"Be rong lot chia moi ben mm (mac dinh 100)\" },\r\n                    \"profileFamilyName\": { \"type\": \"string\", \"description\": \"Ten Profile Family (mac dinh HT_Profile_MongBang)\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void uqICLvD4CXe(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		if (document_0.IsFamilyDocument)
		{
			try
			{
				if (!(mcpToolResult_0.Success = DynamicFamilyBuilder.GdBL42vNKwx(document_0, jobject_0 ?? new JObject(), out var jobject_1, out var string_)))
				{
					mcpToolResult_0.Error = string_;
				}
				else
				{
					jobject_1["warning"] = string_;
					mcpToolResult_0.Data = jobject_1;
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Loi khi tao Family Mong Bang 3D Parametric: " + ex.Message;
				return;
			}
		}
		mcpToolResult_0.Error = "Lenh nay chi hoat dong tren Family Document (.rfa / .rft). Vui long mo file Family tren Revit.";
	}

	[McpToolAttribute("revit_create_eccentric_strip_footing_family", "Tu dong xay dung Family Mong Bang Lech Tam 3D Parametric (Mong Bien sat ranh dat) tren Family dang mo (Line-based): mep ngoai phang dung sat ranh, canh mong vuon vao trong, be tong lot bat host day mong va offset deu cac phia, co nut Lat (DoubleHorizontal Flip Control) va 3 Type mau", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"B_Mong\": { \"type\": \"number\", \"description\": \"Tong chieu rong ban mong mm (mac dinh 1200)\" },\r\n                    \"B_Dam\": { \"type\": \"number\", \"description\": \"Chieu rong suon dam mm (mac dinh 300)\" },\r\n                    \"H_Dam\": { \"type\": \"number\", \"description\": \"Tong chieu cao dam mong mm (mac dinh 700)\" },\r\n                    \"H_Canh\": { \"type\": \"number\", \"description\": \"Chieu cao canh mong dung mm (mac dinh 250)\" },\r\n                    \"H_Vat\": { \"type\": \"number\", \"description\": \"Chieu cao vat nghieng mm (mac dinh 200)\" },\r\n                    \"H_Lot\": { \"type\": \"number\", \"description\": \"Chieu day be tong lot mm (mac dinh 100)\" },\r\n                    \"B_LotChia_Trong\": { \"type\": \"number\", \"description\": \"Be rong lot chia phia trong mm (mac dinh 100)\" },\r\n                    \"B_LotChia_Ngoai\": { \"type\": \"number\", \"description\": \"Be rong lot chia phia sat ranh ngoai mm (mac dinh 0)\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void WtmCLBsiMvt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		if (document_0.IsFamilyDocument)
		{
			try
			{
				if (!(mcpToolResult_0.Success = DynamicFamilyBuilder.DFML4WfvIXL(document_0, jobject_0 ?? new JObject(), out var jobject_1, out var string_)))
				{
					mcpToolResult_0.Error = string_;
					return;
				}
				jobject_1["warning"] = string_;
				mcpToolResult_0.Data = jobject_1;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Loi khi tao Family Mong Bang Lech Tam 3D Parametric: " + ex.Message;
				return;
			}
		}
		mcpToolResult_0.Error = "Lenh nay chi hoat dong tren Family Document (.rfa / .rft). Vui long mo file Family tren Revit.";
	}

	[McpToolAttribute("revit_create_wardrobe_family", "Tu dong xay dung Family Tu Ao 4 Canh 3D Parametric (Casework) tren Family dang mo: 3 khoang (suot treo ao, dot gap, 2 ngan keo), day du he Reference Planes co EQ va Label, khoa rang buoc hinh hoc (Alignments & Associated Heights) chong loi chet hinh hoc khi flex, ho tro tham so VatLieu va HienThi_CanhTu kem 4 Type mau", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"W_Tong\": { \"type\": \"number\", \"description\": \"Tong chieu rong tu mm (mac dinh 2000)\" },\r\n                    \"H_Tong\": { \"type\": \"number\", \"description\": \"Tong chieu cao tu mm (mac dinh 2000)\" },\r\n                    \"D_Tong\": { \"type\": \"number\", \"description\": \"Tong chieu sau tu mm (mac dinh 600)\" },\r\n                    \"H_ChanTu\": { \"type\": \"number\", \"description\": \"Chieu cao len chan tu mm (mac dinh 68)\" },\r\n                    \"Do_Day_Van\": { \"type\": \"number\", \"description\": \"Do day van go mm (mac dinh 18)\" },\r\n                    \"W_KhoangGiua\": { \"type\": \"number\", \"description\": \"Chieu rong khoang giua mm (mac dinh 400)\" },\r\n                    \"H_NganKeo\": { \"type\": \"number\", \"description\": \"Chieu cao cum ngan keo mm (mac dinh 378)\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void mg9CLG0K0xj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 != null)
		{
			if (document_0.IsFamilyDocument)
			{
				try
				{
					if (mcpToolResult_0.Success = DynamicFamilyBuilder.knHL41CWu6a(document_0, jobject_0 ?? new JObject(), out var jobject_1, out var string_))
					{
						jobject_1["warning"] = string_;
						mcpToolResult_0.Data = jobject_1;
					}
					else
					{
						mcpToolResult_0.Error = string_;
					}
					return;
				}
				catch (Exception ex)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Loi khi tao Family Tu Ao 3D Parametric: " + ex.Message;
					return;
				}
			}
			mcpToolResult_0.Error = "Lenh nay chi hoat dong tren Family Document (.rfa / .rft). Vui long mo file Family tren Revit.";
		}
		else
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
		}
	}

	[McpToolAttribute("revit_create_door_family", "Tu dong xay dung tron goi Family Cua Di 2 Canh co O Thoang 3D Parametric (Wall-Hosted): can giua tim doi xung X=0, Dimension EQ, Labels, Rang buoc Hinh hoc (Align & Lock), duc thung tuong host 100% (Opening Cut / Void Extrusion), Vat lieu Khung Nhom / Kinh va 3 Types mau", "{\r\n                \"type\": \"object\",\r\n                \"properties\": {\r\n                    \"Width\": { \"type\": \"number\", \"description\": \"Chieu rong cua mm (mac dinh 1800)\" },\r\n                    \"Height\": { \"type\": \"number\", \"description\": \"Chieu cao cua mm (mac dinh 2600)\" },\r\n                    \"ChieuCao_OThoang\": { \"type\": \"number\", \"description\": \"Chieu cao o thoang mm (mac dinh 400)\" },\r\n                    \"BanRong_KhungBao\": { \"type\": \"number\", \"description\": \"Ban rong khung bao mm (mac dinh 50)\" },\r\n                    \"ChieuSau_KhungBao\": { \"type\": \"number\", \"description\": \"Chieu sau khung bao mm (mac dinh 55)\" },\r\n                    \"BanRong_KhungCanh\": { \"type\": \"number\", \"description\": \"Ban rong khung canh mm (mac dinh 85)\" },\r\n                    \"DoDay_Kinh\": { \"type\": \"number\", \"description\": \"Do day kinh mm (mac dinh 8.38)\" }\r\n                }\r\n            }", RequiresTransaction = false)]
	public void KtHCLhjRIYS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (document_0 == null)
		{
			mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			return;
		}
		if (document_0.IsFamilyDocument)
		{
			try
			{
				if (mcpToolResult_0.Success = DynamicFamilyBuilder.xe5L4gC55gl(document_0, jobject_0 ?? new JObject(), out var jobject_1, out var string_))
				{
					jobject_1["warning"] = string_;
					mcpToolResult_0.Data = jobject_1;
				}
				else
				{
					mcpToolResult_0.Error = string_;
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Loi khi tao Family Cua Di 3D Parametric: " + ex.Message;
				return;
			}
		}
		mcpToolResult_0.Error = "Lenh nay chi hoat dong tren Family Document (.rfa / .rft). Vui long mo file Family Door hoac template Metric Door tren Revit.";
	}

	internal static bool dWovYrwaTkwyrt6sV6u7()
	{
		return tlqSHwwac1gtr7KfWqpk == null;
	}
}
