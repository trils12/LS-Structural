using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class DetailDrawingMcpTools
{
	private static object iK7gMiwqF09Yf05ZbE11;

	[McpToolAttribute("revit_create_detail_line", "Ve 1 duong 2D (Detail Line) tren View (mac dinh Active View)", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"start_z\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"},\"lineStyle\":{\"type\":\"string\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"start_x\",\"start_y\",\"start_z\",\"end_x\",\"end_y\",\"end_z\"]}", RequiresTransaction = true)]
	public static void okuLtSYdjZT(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null || view.ViewType == ViewType.ThreeD)
			{
				mcpToolResult_0.Error = "Khong the ve Detail Line tren 3D View.";
				return;
			}
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["start_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_z"].Value<double>()));
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>()));
			Plane plane = Plane.CreateByNormalAndOrigin(view.ViewDirection, view.Origin);
			xYZ -= (xYZ - plane.Origin).DotProduct(plane.Normal) * plane.Normal;
			xYZ2 -= (xYZ2 - plane.Origin).DotProduct(plane.Normal) * plane.Normal;
			if (!xYZ.IsAlmostEqualTo(xYZ2))
			{
				Line geometryCurve = Line.CreateBound(xYZ, xYZ2);
				DetailCurve detailCurve = document_0.Create.NewDetailCurve(view, geometryCurve);
				if (jobject_0["lineStyle"] != null)
				{
					string HwpPr6BUwof = jobject_0["lineStyle"].Value<string>();
					GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == HwpPr6BUwof);
					if (graphicsStyle != null)
					{
						detailCurve.LineStyle = graphicsStyle;
					}
				}
				mcpToolResult_0.Data["id"] = detailCurve.Id.Value;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khoang cach qua ngan hoac vuong goc hoan toan voi mat phang View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi ve Detail Line: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_independent_tag", "Tao Independent Tag cho mot Element", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"hasLeader\":{\"type\":\"boolean\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"},\"elbow_x\":{\"type\":\"number\"},\"elbow_y\":{\"type\":\"number\"},\"elbow_z\":{\"type\":\"number\"},\"tagTypeId\":{\"type\":\"integer\"},\"stableReference\":{\"type\":\"string\"},\"stableReferences\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"ends\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}},\"elbows\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}}},\"required\":[\"elementId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void ANnLtWrVl95(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<Reference> list = new List<Reference>();
			if (jobject_0["stableReferences"] != null && jobject_0["stableReferences"] is JArray jArray)
			{
				foreach (JToken item2 in jArray)
				{
					try
					{
						string text = item2.Value<string>();
						if (!string.IsNullOrEmpty(text))
						{
							Reference reference = Reference.ParseFromStableRepresentation(document_0, text);
							if (reference != null)
							{
								list.Add(reference);
							}
						}
					}
					catch
					{
					}
				}
			}
			if (list.Count == 0)
			{
				if (jobject_0["stableReference"] != null && !string.IsNullOrEmpty(jobject_0["stableReference"].Value<string>()))
				{
					string representation = jobject_0["stableReference"].Value<string>();
					Reference reference2 = Reference.ParseFromStableRepresentation(document_0, representation);
					if (reference2 != null)
					{
						list.Add(reference2);
					}
				}
				else
				{
					ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
					Element element = document_0.GetElement(id);
					if (element == null)
					{
						mcpToolResult_0.Error = "Khong tim thay Element.";
						return;
					}
					list.Add(new Reference(element));
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong co Reference hop le de tag.";
				return;
			}
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
				return;
			}
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["z"].Value<double>()));
			bool flag = jobject_0["hasLeader"] != null && jobject_0["hasLeader"].Value<bool>();
			ElementId elementId = null;
			if (jobject_0["tagTypeId"] != null && jobject_0["tagTypeId"].Value<int>() > 0)
			{
				elementId = ElementIdCompat.KSInAEUoaV8(jobject_0["tagTypeId"].Value<int>());
			}
			IndependentTag independentTag = null;
			Reference reference3 = list[0];
			try
			{
				independentTag = ((elementId != null) ? IndependentTag.Create(document_0, elementId, view.Id, reference3, flag, TagOrientation.Horizontal, xYZ) : IndependentTag.Create(document_0, view.Id, reference3, flag, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ));
			}
			catch (Exception ex)
			{
				ElementId id2 = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
				Element element2 = document_0.GetElement(id2);
				if (element2 is Rebar rebar)
				{
					try
					{
						IList<Subelement> subelements = rebar.GetSubelements();
						if (subelements != null && subelements.Count > 0)
						{
							reference3 = subelements[0].GetReference();
							independentTag = ((elementId != null) ? IndependentTag.Create(document_0, elementId, view.Id, reference3, flag, TagOrientation.Horizontal, xYZ) : IndependentTag.Create(document_0, view.Id, reference3, flag, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ));
						}
					}
					catch
					{
					}
				}
				if (independentTag == null && element2 != null)
				{
					try
					{
						reference3 = new Reference(element2);
						independentTag = ((elementId != null) ? IndependentTag.Create(document_0, elementId, view.Id, reference3, flag, TagOrientation.Horizontal, xYZ) : IndependentTag.Create(document_0, view.Id, reference3, flag, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ));
					}
					catch (Exception ex2)
					{
						mcpToolResult_0.Error = "Tao tag that bai. Loi chinh: " + ex.Message + ". Loi fallback: " + ex2.Message;
						return;
					}
				}
			}
			if (independentTag == null)
			{
				mcpToolResult_0.Error = "Tao tag that bai.";
				return;
			}
			list[0] = reference3;
			bool flag2 = jobject_0["isFreeEnd"] != null && jobject_0["isFreeEnd"].Value<bool>();
			if (flag & flag2)
			{
				try
				{
					bool flag3 = independentTag.CanLeaderEndConditionBeAssigned(LeaderEndCondition.Free);
					mcpToolResult_0.Data["canBeFree"] = flag3;
					if (flag3)
					{
						independentTag.LeaderEndCondition = LeaderEndCondition.Free;
					}
					mcpToolResult_0.Data["actualEndCondition"] = independentTag.LeaderEndCondition.ToString();
				}
				catch (Exception ex3)
				{
					mcpToolResult_0.Data["freeEndException"] = ex3.Message;
				}
			}
			if (list.Count > 1)
			{
				try
				{
					MethodInfo methodInfo = independentTag.GetType().GetMethod("AddReferences", new Type[1] { typeof(IList<Reference>) }) ?? independentTag.GetType().GetMethod("AddReferences", new Type[1] { typeof(ICollection<Reference>) });
					if (!(methodInfo != null))
					{
						MethodInfo method = independentTag.GetType().GetMethod("AddReference", new Type[1] { typeof(Reference) });
						if (method != null)
						{
							for (int i = 1; i < list.Count; i++)
							{
								method.Invoke(independentTag, new object[1] { list[i] });
							}
						}
					}
					else
					{
						methodInfo.Invoke(independentTag, new object[1] { list.Skip(1).ToList() });
					}
				}
				catch
				{
				}
			}
			try
			{
				independentTag.TagHeadPosition = xYZ;
			}
			catch
			{
			}
			if (jobject_0["tagTypeId"] != null && jobject_0["tagTypeId"].Value<int>() > 0)
			{
				int int_ = jobject_0["tagTypeId"].Value<int>();
				independentTag.ChangeTypeId(ElementIdCompat.KSInAEUoaV8(int_));
				try
				{
					independentTag.TagHeadPosition = xYZ;
				}
				catch
				{
				}
			}
			document_0.Regenerate();
			if (flag & flag2)
			{
				JArray jArray2 = jobject_0["ends"] as JArray;
				JArray jArray3 = jobject_0["elbows"] as JArray;
				IList<Reference> list2 = null;
				try
				{
					MethodInfo method2 = independentTag.GetType().GetMethod("GetTaggedReferences");
					if (method2 != null)
					{
						object obj6 = method2.Invoke(independentTag, null);
						if (obj6 is IList<Reference> list3)
						{
							list2 = list3;
						}
						else if (obj6 is IEnumerable enumerable)
						{
							List<Reference> list4 = new List<Reference>();
							foreach (object item3 in enumerable)
							{
								if (item3 is Reference item)
								{
									list4.Add(item);
								}
							}
							list2 = list4;
						}
					}
				}
				catch
				{
				}
				List<string> list5 = new List<string>();
				for (int j = 0; j < list.Count; j++)
				{
					Reference referenceTagged = ((list2 == null || j >= list2.Count) ? list[j] : list2[j]);
					if (jArray2 == null || j >= jArray2.Count)
					{
						if (jobject_0["end_x"] != null && jobject_0["end_y"] != null && jobject_0["end_z"] != null)
						{
							XYZ pointEnd = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>()));
							try
							{
								independentTag.SetLeaderEnd(referenceTagged, pointEnd);
							}
							catch (Exception ex4)
							{
								list5.Add("SetLeaderEnd failed: " + ex4.Message);
							}
						}
					}
					else
					{
						JToken jToken = jArray2[j];
						if (jToken["x"] != null && jToken["y"] != null && jToken["z"] != null)
						{
							XYZ pointEnd2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jToken["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken["z"].Value<double>()));
							try
							{
								independentTag.SetLeaderEnd(referenceTagged, pointEnd2);
							}
							catch (Exception ex5)
							{
								list5.Add("SetLeaderEnd[arr] failed: " + ex5.Message);
							}
						}
					}
					if (jArray3 == null || j >= jArray3.Count)
					{
						if (jobject_0["elbow_x"] != null && jobject_0["elbow_y"] != null && jobject_0["elbow_z"] != null)
						{
							XYZ elbowPosition = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["elbow_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["elbow_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["elbow_z"].Value<double>()));
							try
							{
								independentTag.SetLeaderElbow(referenceTagged, elbowPosition);
							}
							catch (Exception ex6)
							{
								list5.Add("SetLeaderElbow failed: " + ex6.Message);
							}
						}
						continue;
					}
					JToken jToken2 = jArray3[j];
					if (jToken2["x"] != null && jToken2["y"] != null && jToken2["z"] != null)
					{
						XYZ elbowPosition2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jToken2["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken2["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken2["z"].Value<double>()));
						try
						{
							independentTag.SetLeaderElbow(referenceTagged, elbowPosition2);
						}
						catch (Exception ex7)
						{
							list5.Add("SetLeaderElbow[arr] failed: " + ex7.Message);
						}
					}
				}
				if (list5.Count > 0)
				{
					mcpToolResult_0.Data["errors"] = JArray.FromObject(list5);
				}
			}
			mcpToolResult_0.Data["id"] = independentTag.Id.Value;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex8)
		{
			mcpToolResult_0.Error = "Loi khi gan Tag: " + ex8.Message;
		}
	}

	[McpToolAttribute("revit_get_rebar_tag_types", "Lay danh sach tat ca cac Tag Type (FamilySymbol) thuoc Category Rebar Tags", "{\"type\":\"object\",\"properties\":{}}")]
	public static void jSJLt8UNG2o(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_RebarTags).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
				.ToList();
			JArray jArray = new JArray();
			foreach (FamilySymbol item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["familyName"] = item2.FamilyName,
					["id"] = item2.Id.Value
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay tag types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_flip_dimension", "Dao chieu chan dim (Witness Lines) cua 1 Dimension bang cach tao lai voi Curve bi dao nguoc", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}", RequiresTransaction = true)]
	public static void yhHLt5Vp8P7(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = new ElementId(jobject_0["elementId"].Value<int>());
			if (document_0.GetElement(id) is Dimension dimension)
			{
				Line line = null;
				try
				{
					line = dimension.Curve as Line;
				}
				catch
				{
					if (dimension.NumberOfSegments > 1)
					{
						XYZ origin = dimension.Segments.get_Item(0).Origin;
						XYZ direction = (dimension.Segments.get_Item(1).Origin - origin).Normalize();
						line = Line.CreateUnbound(origin, direction);
					}
				}
				if (line == null)
				{
					mcpToolResult_0.Error = "Khong the lay Curve cua Dimension (chi ho tro duong thang).";
					return;
				}
				Line line2 = ((!line.IsBound) ? Line.CreateUnbound(line.Origin, -line.Direction) : Line.CreateBound(line.GetEndPoint(1), line.GetEndPoint(0)));
				ReferenceArray referenceArray = new ReferenceArray();
				if (dimension.References != null)
				{
					List<Reference> list = new List<Reference>();
					foreach (Reference reference in dimension.References)
					{
						list.Add(reference);
					}
					list.Reverse();
					foreach (Reference item in list)
					{
						referenceArray.Append(item);
					}
				}
				if (referenceArray.Size < 2)
				{
					mcpToolResult_0.Error = $"Invalid number of references ({referenceArray.Size}). Can it nhat 2 Reference de tao Dimension.";
					return;
				}
				Dimension dimension2 = null;
				try
				{
					dimension2 = document_0.Create.NewDimension(dimension.View, line2, referenceArray, dimension.DimensionType);
				}
				catch (Exception ex)
				{
					mcpToolResult_0.Error = $"Loi tao Dimension moi: {ex.Message} (oldDim.References size: {dimension.References?.Size}, refArray.Size: {referenceArray.Size})";
					return;
				}
				if (dimension.IsLocked)
				{
					dimension2.IsLocked = true;
				}
				document_0.Delete(dimension.Id);
				mcpToolResult_0.Data["id"] = dimension2.Id.Value;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Dao chieu chan dim thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Dimension hoac Element khong phai la Dimension.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi khi dao chieu Dimension: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_set_dim_fixed_witness_line", "Doi DimensionType cua 1 Dimension sang che do 'Fixed to Dimension Line' va set chieu dai chan dim", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"length\":{\"type\":\"number\"}},\"required\":[\"elementId\",\"length\"]}", RequiresTransaction = true)]
	public static void C25Ltumppku(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			double num2 = jobject_0["length"].Value<double>();
			double num3 = McpUnitHelper.oMPLKCxaIFv(num2);
			ElementId id = new ElementId(num);
			if (document_0.GetElement(id) is Dimension { DimensionType: var dimensionType } dimension)
			{
				if (dimensionType != null)
				{
					Parameter parameter = ((Element)dimensionType).get_Parameter(BuiltInParameter.DIM_WITNS_LINE_CNTRL);
					Parameter parameter2 = ((Element)dimensionType).get_Parameter(BuiltInParameter.DIM_WITNS_LINE_EXTENSION_BELOW);
					if (parameter == null || parameter2 == null || !((parameter.AsInteger() == 1) & (Math.Abs(parameter2.AsDouble() - num3) < 1E-06)))
					{
						string text = $"{dimensionType.Name}_Fixed_{num2}mm";
						DimensionType dimensionType2 = null;
						foreach (DimensionType item in new FilteredElementCollector(document_0).OfClass(typeof(DimensionType)))
						{
							if (item.Name == text && item.FamilyName == dimensionType.FamilyName)
							{
								dimensionType2 = item;
								break;
							}
						}
						if (dimensionType2 == null)
						{
							dimensionType2 = dimensionType.Duplicate(text) as DimensionType;
							Parameter parameter3 = ((Element)dimensionType2).get_Parameter(BuiltInParameter.DIM_WITNS_LINE_CNTRL);
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(1);
							}
							Parameter parameter4 = ((Element)dimensionType2).get_Parameter(BuiltInParameter.DIM_WITNS_LINE_EXTENSION_BELOW);
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(num3);
							}
						}
						dimension.DimensionType = dimensionType2;
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = "Da doi thanh DimensionType: " + text;
					}
					else
					{
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = "Dimension da co chieu dai chan dim giong yeu cau, khong can thay doi.";
					}
				}
				else
				{
					mcpToolResult_0.Error = "Dimension khong co DimensionType.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Dimension hoac Element khong phai la Dimension.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set Fixed Witness Line: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_split_dimension_by_elements", "Tach cac Dimension thanh cac phan nho hon tai cac vi tri reference cua elementId duoc chi dinh", "{\"type\":\"object\",\"properties\":{\"dimensionIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"splitElementIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}}},\"required\":[\"dimensionIds\",\"splitElementIds\"]}", RequiresTransaction = true)]
	public static void JCYLt1ZjkF1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JArray jArray = jobject_0["dimensionIds"] as JArray;
			JArray jArray2 = jobject_0["splitElementIds"] as JArray;
			if (jArray != null && jArray2 != null)
			{
				HashSet<int> hashSet = new HashSet<int>();
				foreach (JToken item3 in jArray2)
				{
					hashSet.Add(item3.Value<int>());
				}
				List<int> list = new List<int>();
				int num = 0;
				foreach (JToken item4 in jArray)
				{
					ElementId id = ElementIdCompat.KSInAEUoaV8(item4.Value<int>());
					if (!(document_0.GetElement(id) is Dimension dimension))
					{
						continue;
					}
					Line line = dimension.Curve as Line;
					if (line == null)
					{
						continue;
					}
					List<Reference> list2 = new List<Reference>();
					if (dimension.References != null)
					{
						foreach (Reference reference in dimension.References)
						{
							list2.Add(reference);
						}
					}
					if (list2.Count < 2)
					{
						continue;
					}
					List<int> list3 = new List<int>();
					for (int i = 0; i < list2.Count; i++)
					{
						int item2 = list2[i].ElementId.bqynAg4Pog4();
						if (hashSet.Contains(item2))
						{
							list3.Add(i);
						}
					}
					if (list3.Count == 0)
					{
						continue;
					}
					list3.Sort();
					List<List<Reference>> list4 = new List<List<Reference>>();
					int num2 = 0;
					foreach (int item5 in list3)
					{
						if (item5 > num2)
						{
							List<Reference> list5 = new List<Reference>();
							for (int j = num2; j <= item5; j++)
							{
								list5.Add(list2[j]);
							}
							list4.Add(list5);
						}
						num2 = item5;
					}
					if (list2.Count - 1 > num2)
					{
						List<Reference> list6 = new List<Reference>();
						for (int k = num2; k < list2.Count; k++)
						{
							list6.Add(list2[k]);
						}
						list4.Add(list6);
					}
					foreach (List<Reference> item6 in list4)
					{
						if (item6.Count < 2)
						{
							continue;
						}
						ReferenceArray referenceArray = new ReferenceArray();
						foreach (Reference item7 in item6)
						{
							referenceArray.Append(item7);
						}
						try
						{
							Dimension dimension2 = document_0.Create.NewDimension(dimension.View, line, referenceArray, dimension.DimensionType);
							if (dimension2 != null)
							{
								list.Add(dimension2.Id.bqynAg4Pog4());
							}
						}
						catch (Exception ex)
						{
							Console.WriteLine("[SplitDimension] Loi khi tao Dimension moi: " + ex.Message);
						}
					}
					document_0.Delete(dimension.Id);
					num++;
				}
				JArray jArray3 = new JArray();
				foreach (int item8 in list)
				{
					jArray3.Add(item8);
				}
				mcpToolResult_0.Data["newDimensionIds"] = jArray3;
				mcpToolResult_0.Data["splitCount"] = num;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = $"Da tach {num} duong dim thanh {list.Count} duong dim moi.";
			}
			else
			{
				mcpToolResult_0.Error = "Thieu tham so dimensionIds hoac splitElementIds.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi khi tach Dimension: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_create_spot_elevation", "Tao Spot Elevation tai mot diem trong 2D View (Metric)", "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"right_x\":{\"type\":\"number\"},\"right_y\":{\"type\":\"number\"},\"right_z\":{\"type\":\"number\"},\"up_x\":{\"type\":\"number\"},\"up_y\":{\"type\":\"number\"},\"up_z\":{\"type\":\"number\"},\"spotDimensionTypeId\":{\"type\":\"integer\"},\"text_offset_y\":{\"type\":\"number\"},\"viewId\":{\"type\":\"integer\"},\"stableReference\":{\"type\":\"string\"},\"text_x\":{\"type\":\"number\"},\"text_y\":{\"type\":\"number\"},\"text_z\":{\"type\":\"number\"}},\"required\":[\"x\",\"y\",\"z\",\"right_x\",\"right_y\",\"right_z\",\"up_x\",\"up_y\",\"up_z\",\"spotDimensionTypeId\"]}", RequiresTransaction = true)]
	public static void GdqLt7iNVID(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["z"].Value<double>()));
			XYZ xYZ2 = new XYZ(jobject_0["right_x"].Value<double>(), jobject_0["right_y"].Value<double>(), jobject_0["right_z"].Value<double>()).Normalize();
			XYZ xYZ3 = new XYZ(jobject_0["up_x"].Value<double>(), jobject_0["up_y"].Value<double>(), jobject_0["up_z"].Value<double>()).Normalize();
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["spotDimensionTypeId"].Value<int>());
			if (!(document_0.GetElement(id) is SpotDimensionType dimensionType))
			{
				mcpToolResult_0.Error = "Khong tim thay SpotDimensionType.";
				return;
			}
			View view = document_0.ActiveView;
			if (jobject_0["viewId"] != null)
			{
				ElementId id2 = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
				view = document_0.GetElement(id2) as View;
			}
			if (view != null && view.ViewType != ViewType.ThreeD)
			{
				Reference reference = null;
				if (jobject_0["stableReference"] != null)
				{
					string representation = jobject_0["stableReference"].Value<string>();
					try
					{
						reference = Reference.ParseFromStableRepresentation(document_0, representation);
					}
					catch
					{
					}
				}
				if (reference == null)
				{
					XYZ endpoint = xYZ - xYZ2 * 0.08202099737532809;
					XYZ endpoint2 = xYZ + xYZ2 * 0.08202099737532809;
					Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
					DetailCurve detailCurve = document_0.Create.NewDetailCurve(view, geometryCurve);
					GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>");
					if (graphicsStyle != null)
					{
						detailCurve.LineStyle = graphicsStyle;
					}
					document_0.Regenerate();
					reference = detailCurve.GeometryCurve.Reference;
				}
				else
				{
					try
					{
						Element element = document_0.GetElement(reference);
						mcpToolResult_0.Data["debug_element_type"] = ((element != null) ? element.GetType().Name : "null");
						if (element != null)
						{
							GeometryObject geometryObjectFromReference = element.GetGeometryObjectFromReference(reference);
							mcpToolResult_0.Data["debug_geom_type"] = ((geometryObjectFromReference != null) ? geometryObjectFromReference.GetType().Name : "null");
							Face face = geometryObjectFromReference as Face;
							if (face != null)
							{
								IntersectionResult intersectionResult = face.Project(xYZ);
								if (intersectionResult == null)
								{
									mcpToolResult_0.Data["debug_projected"] = "projection failed (null)";
								}
								else
								{
									xYZ = intersectionResult.XYZPoint;
									mcpToolResult_0.Data["debug_projected"] = $"({xYZ.X}, {xYZ.Y}, {xYZ.Z})";
								}
							}
							else
							{
								mcpToolResult_0.Data["debug_face_null"] = "true";
							}
						}
					}
					catch (Exception ex)
					{
						mcpToolResult_0.Data["debug_error"] = ex.Message;
					}
				}
				XYZ xYZ4 = xYZ;
				bool hasLeader = false;
				XYZ xYZ5;
				XYZ bend;
				if (jobject_0["text_x"] == null || jobject_0["text_y"] == null || jobject_0["text_z"] == null)
				{
					double num = McpUnitHelper.oMPLKCxaIFv((jobject_0["text_offset_y"] == null) ? 200.0 : jobject_0["text_offset_y"].Value<double>());
					xYZ5 = xYZ4 + xYZ3 * num;
					bend = xYZ4 + xYZ3 * (num / 2.0);
				}
				else
				{
					XYZ xYZ6 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["text_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["text_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["text_z"].Value<double>()));
					xYZ5 = new XYZ(xYZ6.X, xYZ6.Y, xYZ4.Z);
					bend = (xYZ4 + xYZ5) / 2.0;
					hasLeader = true;
				}
				SpotDimension spotDimension = document_0.Create.NewSpotElevation(view, reference, xYZ4, bend, xYZ5, xYZ4, hasLeader);
				spotDimension.DimensionType = dimensionType;
				mcpToolResult_0.Data["id"] = spotDimension.Id.Value;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Tao Spot Elevation thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "View khong hop le hoac dang o 3D view.";
			}
		}
		catch (Exception ex2)
		{
			string text = "";
			if (mcpToolResult_0.Data != null && mcpToolResult_0.Data.Count > 0)
			{
				text = " | Debug: " + mcpToolResult_0.Data.ToString(Formatting.None);
			}
			mcpToolResult_0.Error = "Loi khi tao Spot Elevation: " + ex2.Message + text;
		}
	}

	[McpToolAttribute("revit_place_detail_instance", "Dat mot Detail Component Instance (FamilyInstance 2D) vao View (Metric)", "{\"type\":\"object\",\"properties\":{\"symbolId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"length\":{\"type\":\"number\"},\"rotate_deg\":{\"type\":\"number\"},\"viewId\":{\"type\":\"integer\"}},\"required\":[\"symbolId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void cS8LtOSmF7C(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["symbolId"].Value<int>());
			if (!(document_0.GetElement(id) is FamilySymbol familySymbol))
			{
				mcpToolResult_0.Error = "Khong tim thay FamilySymbol.";
				return;
			}
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["z"].Value<double>()));
			View view = document_0.ActiveView;
			if (jobject_0["viewId"] != null)
			{
				ElementId id2 = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
				view = document_0.GetElement(id2) as View;
			}
			if (view != null && view.ViewType != ViewType.ThreeD)
			{
				FamilyPlacementType familyPlacementType = familySymbol.Family.FamilyPlacementType;
				FamilyInstance familyInstance = null;
				if (familyPlacementType != FamilyPlacementType.CurveBasedDetail || jobject_0["length"] == null)
				{
					familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, view);
				}
				else
				{
					double num = McpUnitHelper.oMPLKCxaIFv(jobject_0["length"].Value<double>());
					XYZ upDirection = view.UpDirection;
					XYZ endpoint = xYZ - upDirection * (num / 2.0);
					XYZ endpoint2 = xYZ + upDirection * (num / 2.0);
					Line line = Line.CreateBound(endpoint, endpoint2);
					familyInstance = document_0.Create.NewFamilyInstance(line, familySymbol, view);
				}
				if (familyInstance == null)
				{
					mcpToolResult_0.Error = "Khong the tao FamilyInstance.";
					return;
				}
				if (jobject_0["rotate_deg"] != null)
				{
					double num2 = jobject_0["rotate_deg"].Value<double>();
					if (Math.Abs(num2) > 0.0001)
					{
						double angle = num2 * Math.PI / 180.0;
						Line axis = Line.CreateBound(xYZ, xYZ + view.ViewDirection);
						ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, angle);
					}
				}
				mcpToolResult_0.Data["id"] = familyInstance.Id.Value;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Dat Detail Instance thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "View khong hop le hoac dang o 3D view.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dat Detail Instance: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_dimension_types", "Lay danh sach tat ca cac Dimension Type trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void r6NLtqJc26M(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<DimensionType> list = (from DimensionType t in new FilteredElementCollector(document_0).OfClass(typeof(DimensionType))
				orderby t.Name
				select t).ToList();
			JArray jArray = new JArray();
			foreach (DimensionType item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["familyName"] = item2.FamilyName,
					["id"] = item2.Id.Value,
					["styleType"] = item2.StyleType.ToString()
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay dimension types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_text_note_types", "Lay danh sach tat ca cac Text Note Type trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void BwoLtgVKpau(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<TextNoteType> list = (from TextNoteType t in new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType))
				orderby t.Name
				select t).ToList();
			JArray jArray = new JArray();
			foreach (TextNoteType item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["id"] = item2.Id.Value
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay text note types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_filled_region_types", "Lay danh sach tat ca cac Filled Region Type (Hatch) trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void UMiLtac3ydI(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<FilledRegionType> list = (from FilledRegionType t in new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType))
				orderby t.Name
				select t).ToList();
			JArray jArray = new JArray();
			foreach (FilledRegionType item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["id"] = item2.Id.Value
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay filled region types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_filled_region", "Tao mot Filled Region (Hatch 2D) tren Active View tu danh sach diem (Metric)", "{\"type\":\"object\",\"properties\":{\"filledRegionTypeId\":{\"type\":\"integer\"},\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}},\"viewId\":{\"type\":\"integer\"}},\"required\":[\"filledRegionTypeId\",\"points\"]}", RequiresTransaction = true)]
	public static void yp0LtKdiIkR(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId typeId = ElementIdCompat.KSInAEUoaV8(jobject_0["filledRegionTypeId"].Value<int>());
			View view = document_0.ActiveView;
			if (jobject_0["viewId"] != null)
			{
				ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
				view = document_0.GetElement(id) as View;
			}
			if (view == null || view.ViewType == ViewType.ThreeD)
			{
				mcpToolResult_0.Error = "View khong hop le hoac dang o 3D view.";
			}
			else if (jobject_0["points"] is JArray { Count: >=3 } jArray)
			{
				Plane plane = Plane.CreateByNormalAndOrigin(view.ViewDirection, view.Origin);
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item2 in jArray)
				{
					XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(item2["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item2["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item2["z"].Value<double>()));
					XYZ item = xYZ - (xYZ - plane.Origin).DotProduct(plane.Normal) * plane.Normal;
					list.Add(item);
				}
				CurveLoop curveLoop = new CurveLoop();
				for (int i = 0; i < list.Count; i++)
				{
					XYZ xYZ2 = list[i];
					XYZ xYZ3 = list[(i + 1) % list.Count];
					if (!xYZ2.IsAlmostEqualTo(xYZ3))
					{
						Line curve = Line.CreateBound(xYZ2, xYZ3);
						curveLoop.Append(curve);
					}
				}
				if (!curveLoop.IsOpen())
				{
					List<CurveLoop> boundaries = new List<CurveLoop> { curveLoop };
					FilledRegion filledRegion = FilledRegion.Create(document_0, typeId, view.Id, boundaries);
					mcpToolResult_0.Data["id"] = filledRegion.Id.Value;
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["message"] = "Tao Filled Region thanh cong.";
				}
				else
				{
					mcpToolResult_0.Error = "Duong bao lay tu danh sach diem khong khep kin.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Can it nhat 3 diem de tao Filled Region.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Filled Region: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_view_tags", "Lay danh sach tat ca cac Independent Tag va Multi-Reference Annotation trong Active View", "{\"type\":\"object\",\"properties\":{}}")]
	public static void YEyLtE6tXyR(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
				return;
			}
			List<IndependentTag> list = new FilteredElementCollector(document_0, view.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList();
			JArray jArray = new JArray();
			foreach (IndependentTag item3 in list)
			{
				JObject jObject = new JObject
				{
					["id"] = item3.Id.bqynAg4Pog4(),
					["type"] = "independent",
					["tagTypeId"] = item3.GetTypeId().bqynAg4Pog4(),
					["tagText"] = item3.TagText,
					["head_x"] = McpUnitHelper.NaILKiM0nmS(item3.TagHeadPosition.X),
					["head_y"] = McpUnitHelper.NaILKiM0nmS(item3.TagHeadPosition.Y),
					["head_z"] = McpUnitHelper.NaILKiM0nmS(item3.TagHeadPosition.Z),
					["hasLeader"] = item3.HasLeader,
					["leaderEndCondition"] = item3.LeaderEndCondition.ToString(),
					["orientation"] = item3.TagOrientation.ToString(),
					["isOrphaned"] = item3.IsOrphaned
				};
				JArray jArray2 = new JArray();
				JArray jArray3 = new JArray();
				JArray jArray4 = new JArray();
				MethodInfo method = item3.GetType().GetMethod("GetTaggedReferences");
				if (!(method != null))
				{
					PropertyInfo property = item3.GetType().GetProperty("TaggedLocalElementId");
					if (property != null)
					{
						ElementId elementId = property.GetValue(item3) as ElementId;
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							jArray2.Add(elementId.bqynAg4Pog4());
							Reference referenceTagged = new Reference(document_0.GetElement(elementId));
							if (item3.HasLeader)
							{
								try
								{
									XYZ leaderEnd = item3.GetLeaderEnd(referenceTagged);
									jArray3.Add(new JObject
									{
										["x"] = McpUnitHelper.NaILKiM0nmS(leaderEnd.X),
										["y"] = McpUnitHelper.NaILKiM0nmS(leaderEnd.Y),
										["z"] = McpUnitHelper.NaILKiM0nmS(leaderEnd.Z)
									});
								}
								catch
								{
								}
								try
								{
									XYZ leaderElbow = item3.GetLeaderElbow(referenceTagged);
									jArray4.Add(new JObject
									{
										["x"] = McpUnitHelper.NaILKiM0nmS(leaderElbow.X),
										["y"] = McpUnitHelper.NaILKiM0nmS(leaderElbow.Y),
										["z"] = McpUnitHelper.NaILKiM0nmS(leaderElbow.Z)
									});
								}
								catch
								{
								}
							}
						}
					}
				}
				else if (method.Invoke(item3, null) is IEnumerable enumerable)
				{
					foreach (object item4 in enumerable)
					{
						if (!(item4 is Reference reference))
						{
							continue;
						}
						jArray2.Add(reference.ElementId.bqynAg4Pog4());
						if (item3.HasLeader)
						{
							try
							{
								XYZ leaderEnd2 = item3.GetLeaderEnd(reference);
								jArray3.Add(new JObject
								{
									["x"] = McpUnitHelper.NaILKiM0nmS(leaderEnd2.X),
									["y"] = McpUnitHelper.NaILKiM0nmS(leaderEnd2.Y),
									["z"] = McpUnitHelper.NaILKiM0nmS(leaderEnd2.Z)
								});
							}
							catch
							{
							}
							try
							{
								XYZ leaderElbow2 = item3.GetLeaderElbow(reference);
								jArray4.Add(new JObject
								{
									["x"] = McpUnitHelper.NaILKiM0nmS(leaderElbow2.X),
									["y"] = McpUnitHelper.NaILKiM0nmS(leaderElbow2.Y),
									["z"] = McpUnitHelper.NaILKiM0nmS(leaderElbow2.Z)
								});
							}
							catch
							{
							}
						}
					}
				}
				jObject["taggedElementIds"] = jArray2;
				jObject["ends"] = jArray3;
				jObject["elbows"] = jArray4;
				jArray.Add(jObject);
			}
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.MultiReferenceAnnotation") ?? typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotation");
			if (type != null)
			{
				foreach (Element item5 in new FilteredElementCollector(document_0, view.Id).OfClass(type).ToList())
				{
					JObject jObject2 = new JObject
					{
						["id"] = item5.Id.bqynAg4Pog4(),
						["type"] = "multi_reference",
						["mraTypeId"] = item5.GetTypeId().bqynAg4Pog4()
					};
					PropertyInfo property2 = item5.GetType().GetProperty("TagId");
					if (property2 != null)
					{
						ElementId elementId2 = property2.GetValue(item5) as ElementId;
						if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
						{
							jObject2["innerTagId"] = elementId2.bqynAg4Pog4();
							if (document_0.GetElement(elementId2) is IndependentTag independentTag)
							{
								jObject2["tagText"] = independentTag.TagText;
								jObject2["head_x"] = McpUnitHelper.NaILKiM0nmS(independentTag.TagHeadPosition.X);
								jObject2["head_y"] = McpUnitHelper.NaILKiM0nmS(independentTag.TagHeadPosition.Y);
								jObject2["head_z"] = McpUnitHelper.NaILKiM0nmS(independentTag.TagHeadPosition.Z);
								JArray jArray5 = new JArray();
								JArray jArray6 = new JArray();
								MethodInfo method2 = independentTag.GetType().GetMethod("GetTaggedReferences");
								if (method2 != null && method2.Invoke(independentTag, null) is IEnumerable enumerable2)
								{
									foreach (object item6 in enumerable2)
									{
										if (item6 is Reference referenceTagged2)
										{
											try
											{
												XYZ leaderEnd3 = independentTag.GetLeaderEnd(referenceTagged2);
												jArray5.Add(new JObject
												{
													["x"] = McpUnitHelper.NaILKiM0nmS(leaderEnd3.X),
													["y"] = McpUnitHelper.NaILKiM0nmS(leaderEnd3.Y),
													["z"] = McpUnitHelper.NaILKiM0nmS(leaderEnd3.Z)
												});
											}
											catch
											{
											}
											try
											{
												XYZ leaderElbow3 = independentTag.GetLeaderElbow(referenceTagged2);
												jArray6.Add(new JObject
												{
													["x"] = McpUnitHelper.NaILKiM0nmS(leaderElbow3.X),
													["y"] = McpUnitHelper.NaILKiM0nmS(leaderElbow3.Y),
													["z"] = McpUnitHelper.NaILKiM0nmS(leaderElbow3.Z)
												});
											}
											catch
											{
											}
										}
									}
								}
								jObject2["ends"] = jArray5;
								jObject2["elbows"] = jArray6;
							}
						}
					}
					PropertyInfo property3 = item5.GetType().GetProperty("DimensionId");
					if (property3 != null)
					{
						ElementId elementId3 = property3.GetValue(item5) as ElementId;
						if (elementId3 != null && elementId3 != ElementId.InvalidElementId)
						{
							jObject2["dimensionId"] = elementId3.bqynAg4Pog4();
						}
					}
					jArray.Add(jObject2);
				}
			}
			foreach (SpotDimension item7 in new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_SpotElevations).WhereElementIsNotElementType().Cast<SpotDimension>()
				.ToList())
			{
				JObject item = new JObject
				{
					["id"] = item7.Id.bqynAg4Pog4(),
					["type"] = "spot_elevation",
					["spotTypeId"] = item7.GetTypeId().bqynAg4Pog4()
				};
				jArray.Add(item);
			}
			foreach (FamilyInstance item8 in new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().Cast<FamilyInstance>()
				.ToList())
			{
				if (item8.Symbol != null && (item8.Symbol.FamilyName.IndexOf("Break Line", StringComparison.OrdinalIgnoreCase) >= 0 || item8.Symbol.Name.IndexOf("Break Line", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					JObject item2 = new JObject
					{
						["id"] = item8.Id.bqynAg4Pog4(),
						["type"] = "detail_component",
						["symbolId"] = item8.GetTypeId().bqynAg4Pog4(),
						["familyName"] = item8.Symbol.FamilyName,
						["typeName"] = item8.Symbol.Name
					};
					jArray.Add(item2);
				}
			}
			mcpToolResult_0.Data["tags"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay view tags: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_move_tag", "Di chuyen hoac thay doi thong so Leader cua mot Independent Tag co san", "{\"type\":\"object\",\"properties\":{\"tagId\":{\"type\":\"integer\"},\"head_x\":{\"type\":\"number\"},\"head_y\":{\"type\":\"number\"},\"head_z\":{\"type\":\"number\"},\"ends\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}},\"elbows\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}}},\"required\":[\"tagId\"]}", RequiresTransaction = true)]
	public static void qkiLt4nJc00(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["tagId"].Value<int>());
			if (!(document_0.GetElement(id) is IndependentTag independentTag))
			{
				mcpToolResult_0.Error = "Khong tim thay IndependentTag.";
				return;
			}
			if (jobject_0["head_x"] != null && jobject_0["head_y"] != null && jobject_0["head_z"] != null)
			{
				XYZ tagHeadPosition = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["head_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["head_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["head_z"].Value<double>()));
				independentTag.TagHeadPosition = tagHeadPosition;
			}
			bool flag = independentTag.HasLeader && independentTag.LeaderEndCondition == LeaderEndCondition.Free;
			if (independentTag.HasLeader & flag)
			{
				List<Reference> list = new List<Reference>();
				MethodInfo method = independentTag.GetType().GetMethod("GetTaggedReferences");
				if (!(method != null))
				{
					PropertyInfo property = independentTag.GetType().GetProperty("TaggedLocalElementId");
					if (property != null)
					{
						ElementId elementId = property.GetValue(independentTag) as ElementId;
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							Element element = document_0.GetElement(elementId);
							if (element != null)
							{
								list.Add(new Reference(element));
							}
						}
					}
				}
				else if (method.Invoke(independentTag, null) is IEnumerable enumerable)
				{
					foreach (object item2 in enumerable)
					{
						if (item2 is Reference item)
						{
							list.Add(item);
						}
					}
				}
				JArray jArray = jobject_0["ends"] as JArray;
				JArray jArray2 = jobject_0["elbows"] as JArray;
				for (int i = 0; i < list.Count; i++)
				{
					Reference referenceTagged = list[i];
					if (jArray != null && i < jArray.Count)
					{
						JToken jToken = jArray[i];
						if (jToken["x"] != null && jToken["y"] != null && jToken["z"] != null)
						{
							XYZ pointEnd = new XYZ(McpUnitHelper.oMPLKCxaIFv(jToken["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken["z"].Value<double>()));
							try
							{
								independentTag.SetLeaderEnd(referenceTagged, pointEnd);
							}
							catch
							{
							}
						}
					}
					if (jArray2 == null || i >= jArray2.Count)
					{
						continue;
					}
					JToken jToken2 = jArray2[i];
					if (jToken2["x"] != null && jToken2["y"] != null && jToken2["z"] != null)
					{
						XYZ elbowPosition = new XYZ(McpUnitHelper.oMPLKCxaIFv(jToken2["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken2["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jToken2["z"].Value<double>()));
						try
						{
							independentTag.SetLeaderElbow(referenceTagged, elbowPosition);
						}
						catch
						{
						}
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = "Di chuyen tag thanh cong.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi di chuyen tag: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_measure_tag_type_size", "Do kich thuoc thuc te (Width, Height) cua Tag Type khi dat vao View (tra ve mm thuc te trong model space)", "{\"type\":\"object\",\"properties\":{\"tagTypeId\":{\"type\":\"integer\"},\"stableReference\":{\"type\":\"string\"}},\"required\":[\"tagTypeId\",\"stableReference\"]}", RequiresTransaction = true)]
	public static void xLpLtoIl18t(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["tagTypeId"].Value<int>();
			string representation = jobject_0["stableReference"].Value<string>();
			ElementId typeId = ElementIdCompat.KSInAEUoaV8(int_);
			Reference reference = Reference.ParseFromStableRepresentation(document_0, representation);
			if (reference == null)
			{
				mcpToolResult_0.Error = "Khong the parse stableReference.";
				return;
			}
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view != null)
			{
				IndependentTag independentTag = IndependentTag.Create(document_0, view.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, view.Origin);
				if (independentTag == null)
				{
					mcpToolResult_0.Error = "Khong the tao tag tam thoi.";
					return;
				}
				independentTag.ChangeTypeId(typeId);
				document_0.Regenerate();
				BoundingBoxXYZ boundingBoxXYZ = ((Element)independentTag).get_BoundingBox(view);
				if (boundingBoxXYZ != null)
				{
					double double_ = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(view.RightDirection));
					double double_2 = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(view.UpDirection));
					document_0.Delete(independentTag.Id);
					mcpToolResult_0.Data["width"] = McpUnitHelper.NaILKiM0nmS(double_);
					mcpToolResult_0.Data["height"] = McpUnitHelper.NaILKiM0nmS(double_2);
					mcpToolResult_0.Success = true;
				}
				else
				{
					document_0.Delete(independentTag.Id);
					mcpToolResult_0.Error = "Khong the lay BoundingBox cua tag.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi do kich thuoc tag type: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_detail_component_types", "Lay danh sach tat ca cac Detail Component Type trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void HLqLtky0JFP(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<FamilySymbol> list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_DetailComponents).OfClass(typeof(FamilySymbol))
				orderby s.Name
				select s).ToList();
			JArray jArray = new JArray();
			foreach (FamilySymbol item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["familyName"] = item2.FamilyName,
					["id"] = item2.Id.bqynAg4Pog4()
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["types"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay detail component types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_clear_view_2d_annotations", "Xoa sach tat ca cac doi tuong 2D (Dim, Tag, Spot, Detail Line, Detail Component, TextNote) trong View chi dinh", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"}},\"required\":[\"viewId\"]}", RequiresTransaction = true)]
	public static void hFwLtAar6Qm(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
			if (document_0.GetElement(id) is View view)
			{
				List<Type> list = new List<Type>
				{
					typeof(Dimension),
					typeof(IndependentTag),
					typeof(SpotDimension),
					typeof(CurveElement),
					typeof(TextNote),
					typeof(FilledRegion),
					typeof(FamilyInstance)
				};
				Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.MultiReferenceAnnotation") ?? typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiReferenceAnnotation");
				if (type != null)
				{
					list.Add(type);
				}
				int num = 0;
				foreach (Type item in list)
				{
					foreach (Element item2 in new FilteredElementCollector(document_0, view.Id).OfClass(item).WhereElementIsNotElementType().ToList())
					{
						if (item2 is FamilyInstance familyInstance)
						{
							if (familyInstance.Category != null && familyInstance.Category.Id.bqynAg4Pog4() == -2002000)
							{
								document_0.Delete(item2.Id);
								num++;
							}
						}
						else if (!(item == typeof(CurveElement)))
						{
							document_0.Delete(item2.Id);
							num++;
						}
						else if (item2 is DetailCurve)
						{
							document_0.Delete(item2.Id);
							num++;
						}
					}
				}
				mcpToolResult_0.Data["deletedCount"] = num;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = $"Da xoa sach {num} doi tuong 2D trong View: {view.Name}";
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa sach 2D trong View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_auto_dim_elements", "Tu dong tao chuoi duong kich thuoc (Dimension) lien tuc cho Cot, Mong hoac Luoi truc tren View hien hanh", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"'column' (cot), 'foundation' (mong), 'grid' (luoi)\"},\"direction\":{\"type\":\"string\",\"description\":\"'X', 'Y', hoac 'both' (mac dinh 'both')\"},\"scope\":{\"type\":\"string\",\"description\":\"'active_view' (mac dinh) hoac 'selected'\"},\"offset_distance\":{\"type\":\"number\",\"description\":\"Khoang cach dat duong Dim ra ngoai (mm), mac dinh 800\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId can Dim (tuy chon, khong phu thuoc Selection)\"}},\"required\":[\"category\"]}", RequiresTransaction = true)]
	public static void iyvLtF4emTo(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View aBRPr0YiLTL = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			if (aBRPr0YiLTL == null || aBRPr0YiLTL is View3D)
			{
				mcpToolResult_0.Error = "Auto Dim chi ho tro tren Mat bang (Plan View) hoac Section, khong ho tro 3D View.";
				return;
			}
			string text = (((JToken)object_1).Value<string>((object)"category") ?? "column").ToLowerInvariant();
			string text2 = (((JToken)object_1).Value<string>((object)"direction") ?? "both").ToLowerInvariant();
			string text3 = (((JToken)object_1).Value<string>((object)"scope") ?? "active_view").ToLowerInvariant();
			double num = (((JToken)object_1).Value<double?>((object)"offset_distance") ?? 800.0) / 304.8;
			BuiltInCategory builtInCategory = BuiltInCategory.OST_StructuralColumns;
			if (!text.Contains("found") && !text.Contains("foot") && !text.Contains("mong"))
			{
				if (text.Contains("grid") || text.Contains("truc"))
				{
					builtInCategory = BuiltInCategory.OST_Grids;
				}
			}
			else
			{
				builtInCategory = BuiltInCategory.OST_StructuralFoundation;
			}
			List<Element> list = new List<Element>();
			object obj;
			object obj2;
			if (uiapplication_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = uiapplication_0.ActiveUIDocument;
				if (obj != null)
				{
					obj2 = ((UIDocument)obj).Selection?.GetElementIds();
					goto IL_047e;
				}
			}
			obj2 = null;
			goto IL_047e;
			IL_047e:
			ICollection<ElementId> collection = (ICollection<ElementId>)obj2;
			if (!(((JObject)object_1)["element_ids"] is JArray { Count: >0 } jArray))
			{
				if (!(text3 == "selected") || collection == null || collection.Count <= 0)
				{
					list = new FilteredElementCollector(document_0, aBRPr0YiLTL.Id).OfCategory(builtInCategory).WhereElementIsNotElementType().ToList();
				}
				else
				{
					foreach (ElementId item in collection)
					{
						Element element = document_0.GetElement(item);
						if (element != null && element.Category != null && element.Category.Id.bqynAg4Pog4() == (int)builtInCategory)
						{
							list.Add(element);
						}
					}
				}
			}
			else
			{
				foreach (JToken item2 in jArray)
				{
					Element element2 = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(item2.Value<int>()));
					if (element2 != null)
					{
						list.Add(element2);
					}
				}
			}
			if (list.Count >= 2)
			{
				List<int> list2 = new List<int>();
				if (text2 == "x" || text2 == "both")
				{
					try
					{
						var list3 = (from e in list
							select new
							{
								Elem = e,
								Center = Fd8LtY0CTot(e, aBRPr0YiLTL)
							} into anon
							orderby anon.Center.X
							select anon).ToList();
						ReferenceArray referenceArray = new ReferenceArray();
						list3.Min(item => item.Center.Y);
						double num2 = list3.Max(item => item.Center.Y);
						double x = list3.First().Center.X;
						double x2 = list3.Last().Center.X;
						foreach (var item3 in list3)
						{
							Reference reference = O1iLtdfCMmQ(item3.Elem, document_0, bool_0: true);
							if (reference != null)
							{
								referenceArray.Append(reference);
							}
						}
						if (referenceArray.Size >= 2)
						{
							double y = num2 + num;
							XYZ endpoint = new XYZ(x - 1.0, y, list3[0].Center.Z);
							XYZ endpoint2 = new XYZ(x2 + 1.0, y, list3[0].Center.Z);
							Line line = Line.CreateBound(endpoint, endpoint2);
							Dimension dimension = document_0.Create.NewDimension(aBRPr0YiLTL, line, referenceArray);
							if (dimension != null)
							{
								list2.Add(dimension.Id.bqynAg4Pog4());
							}
						}
					}
					catch
					{
					}
				}
				if (text2 == "y" || text2 == "both")
				{
					try
					{
						var list4 = (from e in list
							select new
							{
								Elem = e,
								Center = Fd8LtY0CTot(e, aBRPr0YiLTL)
							} into anon
							orderby anon.Center.Y
							select anon).ToList();
						ReferenceArray referenceArray2 = new ReferenceArray();
						double num3 = list4.Min(item => item.Center.X);
						list4.Max(item => item.Center.X);
						double y2 = list4.First().Center.Y;
						double y3 = list4.Last().Center.Y;
						foreach (var item4 in list4)
						{
							Reference reference2 = O1iLtdfCMmQ(item4.Elem, document_0, bool_0: false);
							if (reference2 != null)
							{
								referenceArray2.Append(reference2);
							}
						}
						if (referenceArray2.Size >= 2)
						{
							double x3 = num3 - num;
							XYZ endpoint3 = new XYZ(x3, y2 - 1.0, list4[0].Center.Z);
							XYZ endpoint4 = new XYZ(x3, y3 + 1.0, list4[0].Center.Z);
							Line line2 = Line.CreateBound(endpoint3, endpoint4);
							Dimension dimension2 = document_0.Create.NewDimension(aBRPr0YiLTL, line2, referenceArray2);
							if (dimension2 != null)
							{
								list2.Add(dimension2.Id.bqynAg4Pog4());
							}
						}
					}
					catch
					{
					}
				}
				if (list2.Count <= 0)
				{
					mcpToolResult_0.Error = "Khong the tao duoc duong Dim. Vui long kiem tra lai References hoac huong View.";
					return;
				}
				mcpToolResult_0.Data["created_count"] = list2.Count;
				mcpToolResult_0.Data["dimension_ids"] = JArray.FromObject(list2);
				mcpToolResult_0.Data["message"] = $"Tu dong tao thanh cong {list2.Count} chuoi duong Dimension cho {list.Count} cau kien.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = $"Can it nhat 2 cau kien de tao duong Dim. Tim thay {list.Count} cau kien.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Auto Dim: " + ex.Message;
		}
	}

	private static XYZ Fd8LtY0CTot(Element element_0, View view_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			if (familyInstance.Location is LocationPoint locationPoint)
			{
				return locationPoint.Point;
			}
			if (familyInstance.Location is LocationCurve locationCurve)
			{
				return (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5;
			}
		}
		if (element_0 is Grid grid)
		{
			return (grid.Curve.GetEndPoint(0) + grid.Curve.GetEndPoint(1)) * 0.5;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
		}
		return XYZ.Zero;
	}

	private static Reference O1iLtdfCMmQ(Element element_0, object object_1, bool bool_0)
	{
		if (!(element_0 is Grid element))
		{
			if (element_0 is FamilyInstance familyInstance)
			{
				try
				{
					IList<Reference> references = familyInstance.GetReferences(bool_0 ? FamilyInstanceReferenceType.CenterLeftRight : FamilyInstanceReferenceType.CenterFrontBack);
					if (references != null && references.Count > 0)
					{
						return references.First();
					}
				}
				catch
				{
				}
				try
				{
					IList<Reference> references2 = familyInstance.GetReferences(FamilyInstanceReferenceType.NotAReference);
					if (references2 != null && references2.Count > 0)
					{
						return references2.First();
					}
				}
				catch
				{
				}
			}
			try
			{
				return new Reference(element_0);
			}
			catch
			{
				return null;
			}
		}
		return new Reference(element);
	}

	[McpToolAttribute("revit_split_dimension", "Tach 1 duong Dimension lien tuc thanh cac doan nho hon dua tren cac cau kien duoc chi dinh", "{\"type\":\"object\",\"properties\":{\"dimension_id\":{\"type\":\"integer\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"dimension_id\"]}", RequiresTransaction = true)]
	public static void teRLtpWCL6D(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["dimension_id"].Value<int>();
			if (!(document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is Dimension dimension))
			{
				mcpToolResult_0.Error = "Khong tim thay Dimension can tach.";
				return;
			}
			Line line = dimension.Curve as Line;
			if (!(line == null))
			{
				ReferenceArray references = dimension.References;
				if (references == null || references.Size < 3)
				{
					mcpToolResult_0.Error = "Dimension phai co it nhat 3 moc reference moi co the tach.";
					return;
				}
				int num = references.Size / 2;
				ReferenceArray referenceArray = new ReferenceArray();
				ReferenceArray referenceArray2 = new ReferenceArray();
				for (int i = 0; i <= num; i++)
				{
					referenceArray.Append(references.get_Item(i));
				}
				for (int j = num; j < references.Size; j++)
				{
					referenceArray2.Append(references.get_Item(j));
				}
				View view = dimension.View ?? McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
				Dimension dimension2 = document_0.Create.NewDimension(view, line, referenceArray);
				Dimension dimension3 = document_0.Create.NewDimension(view, line, referenceArray2);
				document_0.Delete(dimension.Id);
				List<int> list = new List<int>();
				if (dimension2 != null)
				{
					list.Add(dimension2.Id.bqynAg4Pog4());
				}
				if (dimension3 != null)
				{
					list.Add(dimension3.Id.bqynAg4Pog4());
				}
				mcpToolResult_0.Data["dimension_ids"] = JArray.FromObject(list);
				mcpToolResult_0.Data["message"] = $"Da tach duong Dim thanh {list.Count} duong Dim moi.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Dimension khong phai duong thang.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tach Dimension: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_text_note", "Tao ghi chu TextNote vao Active View tai toa do x, y (mm) hoac tam cau kien.", "{\"type\":\"object\",\"properties\":{\"text\":{\"type\":\"string\",\"description\":\"Noi dung ghi chu\"},\"x\":{\"type\":\"number\",\"description\":\"Toa do X (mm)\"},\"y\":{\"type\":\"number\",\"description\":\"Toa do Y (mm)\"},\"z\":{\"type\":\"number\",\"description\":\"Toa do Z (mm), mac dinh 0\"},\"element_id\":{\"type\":\"integer\",\"description\":\"ElementId cua cau kien can dat ghi chu ben canh (tuy chon)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"text\"]}", RequiresTransaction = true)]
	public static void QjqLttE5fSn(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["text"];
			string text = ((jToken == null) ? null : jToken.Value<string>());
			if (!string.IsNullOrWhiteSpace(text))
			{
				View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
				if (view == null || view.ViewType == ViewType.ThreeD)
				{
					mcpToolResult_0.Error = "Vui long mo mot View 2D (Mat bang, Mat dung hoac Mat cat) de dat TextNote.";
					return;
				}
				XYZ xYZ = XYZ.Zero;
				if (jobject_0["element_id"] != null)
				{
					Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(jobject_0["element_id"].Value<int>()));
					if (element != null)
					{
						xYZ = Fd8LtY0CTot(element, view) + new XYZ(250.0 / 381.0, 250.0 / 381.0, 0.0);
					}
				}
				if (jobject_0["x"] != null && jobject_0["y"] != null)
				{
					double x = jobject_0["x"].Value<double>() / 304.8;
					double y = jobject_0["y"].Value<double>() / 304.8;
					JToken? jToken2 = jobject_0["z"];
					xYZ = new XYZ(x, y, ((jToken2 == null) ? 0.0 : jToken2.Value<double>()) / 304.8);
				}
				ElementId elementId = document_0.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
				if (elementId == null || elementId == ElementId.InvalidElementId)
				{
					elementId = new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType)).FirstElementId();
				}
				if (elementId == null || elementId == ElementId.InvalidElementId)
				{
					mcpToolResult_0.Error = "Khong tim thay TextNoteType nao trong du an.";
					return;
				}
				TextNote textNote = TextNote.Create(document_0, view.Id, xYZ, text, elementId);
				mcpToolResult_0.Data["id"] = textNote.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["text"] = text;
				mcpToolResult_0.Data["message"] = $"Da tao ghi chu TextNote thanh cong: \"{text}\" tai vi tri ({Math.Round(xYZ.X * 304.8)}, {Math.Round(xYZ.Y * 304.8)}).";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Noi dung text khong duoc de trong.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao TextNote: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_tag", "Tu dong gan nhan (Tag) cho cac cau kien trong Active View (Dam, Cot, Mong, San, Thep).", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"'columns', 'framing' (dam), 'foundations' (mong), 'floors', 'rebar', 'all'\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"has_leader\":{\"type\":\"boolean\",\"description\":\"Co duong dan leader khong (mac dinh: false)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void AHZLtzaUPw0(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			if (view != null)
			{
				JToken? jToken = ((JObject)object_1)["has_leader"];
				bool flag = jToken != null && jToken.Value<bool>();
				List<Element> list = new List<Element>();
				if (!(((JObject)object_1)["element_ids"] is JArray { Count: >0 } jArray))
				{
					string text = (((JToken)object_1).Value<string>((object)"category") ?? "columns").ToLowerInvariant();
					FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, view.Id).WhereElementIsNotElementType();
					if (!text.Contains("col"))
					{
						if (text.Contains("beam") || text.Contains("framing"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFraming);
						}
						else if (!text.Contains("found"))
						{
							if (text.Contains("floor") || text.Contains("slab"))
							{
								filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Floors);
							}
							else if (text.Contains("rebar"))
							{
								filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Rebar);
							}
						}
						else
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFoundation);
						}
					}
					else
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralColumns);
					}
					list = filteredElementCollector.ToList();
				}
				else
				{
					foreach (JToken item in jArray)
					{
						Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
						if (element != null)
						{
							list.Add(element);
						}
					}
				}
				if (list.Count == 0)
				{
					mcpToolResult_0.Error = "Khong tim thay cau kien phu hop de gan Tag trong View.";
					return;
				}
				List<int> list2 = new List<int>();
				foreach (Element item2 in list)
				{
					try
					{
						XYZ xYZ = Fd8LtY0CTot(item2, view);
						XYZ pnt = xYZ;
						if (flag)
						{
							pnt = xYZ + new XYZ(0.9842519685039369, 0.9842519685039369, 0.0);
						}
						IndependentTag independentTag = IndependentTag.Create(document_0, view.Id, new Reference(item2), flag, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt);
						if (independentTag != null)
						{
							list2.Add(independentTag.Id.bqynAg4Pog4());
						}
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["created_count"] = list2.Count;
				mcpToolResult_0.Data["tag_ids"] = JArray.FromObject(list2);
				mcpToolResult_0.Data["message"] = $"Da gan thanh cong {list2.Count} the Tag cho {list.Count} cau kien trong View.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Active View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi gan Tag: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_dimension_linear", "Tao mot duong kich thuoc (Dimension) 2D do khoang cach giua 2 diem toa do (mm) tren View hien hanh", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"offset\":{\"type\":\"number\",\"description\":\"Khoang cach dat duong Dim ra ngoai (mm), mac dinh 500\"},\"direction\":{\"type\":\"string\",\"description\":\"aligned, horizontal, vertical (mac dinh: aligned)\"},\"view_id\":{\"type\":\"integer\"}},\"required\":[\"start_x\",\"start_y\",\"end_x\",\"end_y\"]}", RequiresTransaction = true)]
	public static void PKxLzVGW5KR(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (((JObject)object_1)["view_id"] != null)
			{
				int int_ = ((JObject)object_1)["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view != null && view.ViewType != ViewType.ThreeD)
			{
				XYZ xYZ = new XYZ(((JObject)object_1)["start_x"].Value<double>() / 304.8, ((JObject)object_1)["start_y"].Value<double>() / 304.8, view.Origin.Z);
				XYZ xYZ2 = new XYZ(((JObject)object_1)["end_x"].Value<double>() / 304.8, ((JObject)object_1)["end_y"].Value<double>() / 304.8, view.Origin.Z);
				if (!xYZ.IsAlmostEqualTo(xYZ2, 0.0001))
				{
					double num = (((JToken)object_1).Value<double?>((object)"offset") ?? 500.0) / 304.8;
					string text = (((JToken)object_1).Value<string>((object)"direction") ?? "aligned").ToLowerInvariant();
					XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
					XYZ xYZ4 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0).Normalize();
					if (!text.Contains("horiz"))
					{
						if (text.Contains("vert"))
						{
							xYZ4 = new XYZ(1.0, 0.0, 0.0);
							xYZ3 = new XYZ(0.0, 1.0, 0.0);
						}
					}
					else
					{
						xYZ4 = new XYZ(0.0, 1.0, 0.0);
						xYZ3 = new XYZ(1.0, 0.0, 0.0);
					}
					Reference reference = FB1Lzsgg2cp(document_0, view, xYZ, xYZ4);
					Reference reference2 = FB1Lzsgg2cp(document_0, view, xYZ2, xYZ4);
					if (reference == null || reference2 == null)
					{
						mcpToolResult_0.Error = "Khong the khoi tao References cho duong Dim.";
						return;
					}
					XYZ endpoint = xYZ + xYZ4 * num;
					XYZ endpoint2 = xYZ2 + xYZ4 * num;
					Line line = Line.CreateBound(endpoint, endpoint2);
					ReferenceArray referenceArray = new ReferenceArray();
					referenceArray.Append(reference);
					referenceArray.Append(reference2);
					Dimension dimension = document_0.Create.NewDimension(view, line, referenceArray);
					if (dimension != null)
					{
						int num2 = dimension.Id.bqynAg4Pog4();
						double value = xYZ.DistanceTo(xYZ2) * 304.8;
						mcpToolResult_0.Data["dimension_id"] = num2;
						mcpToolResult_0.Data["distance_mm"] = Math.Round(value, 1);
						mcpToolResult_0.Data["message"] = $"Tao duong Dim thanh cong: {value:F0} mm (ID: {num2}).";
						mcpToolResult_0.Success = true;
					}
					else
					{
						mcpToolResult_0.Error = "Revit khong the tao duoc Dimension voi cac thong so da cho.";
					}
				}
				else
				{
					mcpToolResult_0.Error = "Hai diem do kich thuoc qua gan nhau hoac trung nhau.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong the tao Dimension tren 3D View. Vui long mo mot View 2D (Mat bang, Mat dung, Mat cat).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Dimension Linear: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_continuous_dimension", "Tao chuoi duong kich thuoc (Dimension Chain) lien tuc qua mot danh sach cac diem toa do (mm)", "{\"type\":\"object\",\"properties\":{\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}}}},\"offset\":{\"type\":\"number\",\"description\":\"Khoang cach dat duong Dim (mm), mac dinh 600\"},\"direction\":{\"type\":\"string\",\"description\":\"aligned, horizontal, vertical\"},\"view_id\":{\"type\":\"integer\"}},\"required\":[\"points\"]}", RequiresTransaction = true)]
	public static void U48LznAvayx(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (((JObject)object_1)["view_id"] != null)
			{
				int int_ = ((JObject)object_1)["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view != null && view.ViewType != ViewType.ThreeD)
			{
				if (!(((JObject)object_1)["points"] is JArray { Count: >=2 } jArray))
				{
					mcpToolResult_0.Error = "Can it nhat 2 diem de tao chuoi duong Dim.";
					return;
				}
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item in jArray)
				{
					double x = item["x"].Value<double>() / 304.8;
					double y = item["y"].Value<double>() / 304.8;
					list.Add(new XYZ(x, y, view.Origin.Z));
				}
				double num = (((JToken)object_1).Value<double?>((object)"offset") ?? 600.0) / 304.8;
				string text = (((JToken)object_1).Value<string>((object)"direction") ?? "aligned").ToLowerInvariant();
				XYZ xYZ = (list.Last() - list.First()).Normalize();
				XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
				if (!text.Contains("horiz"))
				{
					if (text.Contains("vert"))
					{
						xYZ2 = new XYZ(1.0, 0.0, 0.0);
						xYZ = new XYZ(0.0, 1.0, 0.0);
					}
				}
				else
				{
					xYZ2 = new XYZ(0.0, 1.0, 0.0);
					xYZ = new XYZ(1.0, 0.0, 0.0);
				}
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (XYZ item2 in list)
				{
					Reference reference = FB1Lzsgg2cp(document_0, view, item2, xYZ2);
					if (reference != null)
					{
						referenceArray.Append(reference);
					}
				}
				if (referenceArray.Size >= 2)
				{
					XYZ endpoint = list.First() + xYZ2 * num;
					XYZ endpoint2 = list.Last() + xYZ2 * num;
					Line line = Line.CreateBound(endpoint, endpoint2);
					Dimension dimension = document_0.Create.NewDimension(view, line, referenceArray);
					if (dimension == null)
					{
						mcpToolResult_0.Error = "Revit khong the tao chuoi Dimension.";
						return;
					}
					int num2 = dimension.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["dimension_id"] = num2;
					mcpToolResult_0.Data["segments_count"] = referenceArray.Size - 1;
					mcpToolResult_0.Data["message"] = $"Tao chuoi duong Dim lien tuc thanh cong gom {referenceArray.Size - 1} doan (ID: {num2}).";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong tao du References hop le cho chuoi duong Dim.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong the tao Dimension tren 3D View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao chuoi Dimension: " + ex.Message;
		}
	}

	private static Reference FB1Lzsgg2cp(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1)
	{
		try
		{
			XYZ xYZ = xyz_1.Normalize();
			double num = 25.0 / 762.0;
			XYZ endpoint = xyz_0 - xYZ * num;
			XYZ endpoint2 = xyz_0 + xYZ * num;
			Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0);
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			document_0.Regenerate();
			return detailCurve.GeometryCurve.Reference;
		}
		catch
		{
			return null;
		}
	}

	[McpToolAttribute("revit_create_revision_cloud", "Tao dam may sua doi (Revision Cloud) tren Active View tu danh sach diem hoac toa do hinh chu nhat", "{\"type\":\"object\",\"properties\":{\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}}}},\"min_x\":{\"type\":\"number\"},\"min_y\":{\"type\":\"number\"},\"max_x\":{\"type\":\"number\"},\"max_y\":{\"type\":\"number\"},\"view_id\":{\"type\":\"integer\"}}}", RequiresTransaction = true)]
	public static void p6OLzHNOgI2(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (jobject_0["view_id"] != null)
			{
				int int_ = jobject_0["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view == null || view.ViewType == ViewType.ThreeD)
			{
				mcpToolResult_0.Error = "Khong the tao Revision Cloud tren 3D View.";
				return;
			}
			List<XYZ> list = new List<XYZ>();
			if (jobject_0["points"] is JArray { Count: >=3 } jArray)
			{
				foreach (JToken item in jArray)
				{
					double x = item["x"].Value<double>() / 304.8;
					double y = item["y"].Value<double>() / 304.8;
					list.Add(new XYZ(x, y, view.Origin.Z));
				}
			}
			else if (jobject_0["min_x"] != null && jobject_0["min_y"] != null && jobject_0["max_x"] != null && jobject_0["max_y"] != null)
			{
				double x2 = jobject_0["min_x"].Value<double>() / 304.8;
				double y2 = jobject_0["min_y"].Value<double>() / 304.8;
				double x3 = jobject_0["max_x"].Value<double>() / 304.8;
				double y3 = jobject_0["max_y"].Value<double>() / 304.8;
				list.Add(new XYZ(x2, y2, view.Origin.Z));
				list.Add(new XYZ(x3, y2, view.Origin.Z));
				list.Add(new XYZ(x3, y3, view.Origin.Z));
				list.Add(new XYZ(x2, y3, view.Origin.Z));
			}
			if (list.Count >= 3)
			{
				List<Curve> list2 = new List<Curve>();
				for (int i = 0; i < list.Count; i++)
				{
					XYZ xYZ = list[i];
					XYZ xYZ2 = list[(i + 1) % list.Count];
					if (!xYZ.IsAlmostEqualTo(xYZ2, 0.0001))
					{
						list2.Add(Line.CreateBound(xYZ, xYZ2));
					}
				}
				ElementId elementId = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Revisions).FirstElementId();
				if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
				{
					RevisionCloud revisionCloud = RevisionCloud.Create(document_0, view, elementId, list2);
					if (revisionCloud == null)
					{
						mcpToolResult_0.Error = "Khong the tao Revision Cloud.";
						return;
					}
					int num = revisionCloud.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["cloud_id"] = num;
					mcpToolResult_0.Data["message"] = $"Tao Revision Cloud thanh cong tren View '{view.Name}' (ID: {num}).";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Du an chua co Revision nao duoc khoi tao trong Sheet Issues/Revisions.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Can it nhat 3 diem de tao duong bao khep kin cho Revision Cloud.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Revision Cloud: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_place_detail_symbol", "Dat mot ky hieu 2D Detail Component (vi du: Break Line, mui ten, ky hieu mat cat) vao View", "{\"type\":\"object\",\"properties\":{\"family_name\":{\"type\":\"string\"},\"type_name\":{\"type\":\"string\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"rotation_deg\":{\"type\":\"number\"},\"view_id\":{\"type\":\"integer\"}},\"required\":[\"family_name\",\"x\",\"y\"]}", RequiresTransaction = true)]
	public static void j9PLzUYx2TP(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string jQ3PrIVnrFD = ((JObject)object_1)["family_name"].Value<string>().ToLowerInvariant();
			string qVSPryWfrhY = ((JToken)object_1).Value<string>((object)"type_name")?.ToLowerInvariant();
			View view = document_0.ActiveView;
			if (((JObject)object_1)["view_id"] != null)
			{
				int int_ = ((JObject)object_1)["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view != null && view.ViewType != ViewType.ThreeD)
			{
				List<FamilySymbol> source = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_DetailComponents).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
					.ToList();
				FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol s) => s.FamilyName.ToLowerInvariant().Contains(jQ3PrIVnrFD) && (string.IsNullOrEmpty(qVSPryWfrhY) || s.Name.ToLowerInvariant().Contains(qVSPryWfrhY)));
				if (familySymbol == null)
				{
					familySymbol = source.FirstOrDefault((FamilySymbol s) => s.Name.ToLowerInvariant().Contains(jQ3PrIVnrFD));
				}
				if (familySymbol != null)
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
					double x = ((JObject)object_1)["x"].Value<double>() / 304.8;
					double y = ((JObject)object_1)["y"].Value<double>() / 304.8;
					double z = (((JToken)object_1).Value<double?>((object)"z") ?? (view.Origin.Z * 304.8)) / 304.8;
					XYZ xYZ = new XYZ(x, y, z);
					FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, view);
					if (familyInstance == null)
					{
						mcpToolResult_0.Error = "Khong the tao FamilyInstance.";
						return;
					}
					double valueOrDefault = ((JToken)object_1).Value<double?>((object)"rotation_deg").GetValueOrDefault();
					if (!(Math.Abs(valueOrDefault) <= 0.001))
					{
						Line axis = Line.CreateBound(xYZ, xYZ + view.ViewDirection);
						ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, valueOrDefault * Math.PI / 180.0);
					}
					int num = familyInstance.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["instance_id"] = num;
					mcpToolResult_0.Data["family_name"] = familySymbol.FamilyName;
					mcpToolResult_0.Data["type_name"] = familySymbol.Name;
					mcpToolResult_0.Data["message"] = $"Dat ky hieu 2D '{familySymbol.FamilyName} - {familySymbol.Name}' thanh cong (ID: {num}).";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong tim thay Family 2D Detail Component phu hop voi ten '" + jQ3PrIVnrFD + "' trong du an.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong the dat Detail Component tren 3D View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dat ky hieu 2D: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_batch_tag_elements", "Gan the Tag hang loat cho cac cau kien trong View voi tuy chon huong (Ngang/Doc), Leader va toa do Offset", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"columns, framing, foundations, floors, rebar, all\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"orientation\":{\"type\":\"string\",\"description\":\"horizontal hoac vertical (mac dinh: horizontal)\"},\"has_leader\":{\"type\":\"boolean\"},\"offset_x\":{\"type\":\"number\",\"description\":\"Do lech X cua tag so voi tam (mm)\"},\"offset_y\":{\"type\":\"number\",\"description\":\"Do lech Y cua tag so voi tam (mm)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}}}", RequiresTransaction = true)]
	public static void epeLzLCo5hx(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			if (view == null || view is View3D)
			{
				mcpToolResult_0.Error = "Vui long mo mot View 2D de gan Tag.";
				return;
			}
			bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"has_leader") == true;
			TagOrientation tagOrientation = ((((JToken)object_1).Value<string>((object)"orientation") ?? "horizontal").ToLowerInvariant().Contains("vert") ? TagOrientation.Vertical : TagOrientation.Horizontal);
			double x = ((JToken)object_1).Value<double?>((object)"offset_x").GetValueOrDefault() / 304.8;
			double y = ((JToken)object_1).Value<double?>((object)"offset_y").GetValueOrDefault() / 304.8;
			XYZ xYZ = new XYZ(x, y, 0.0);
			List<Element> list = new List<Element>();
			if (!(((JObject)object_1)["element_ids"] is JArray { Count: >0 } jArray))
			{
				string text = (((JToken)object_1).Value<string>((object)"category") ?? "columns").ToLowerInvariant();
				FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, view.Id).WhereElementIsNotElementType();
				if (text.Contains("col"))
				{
					filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralColumns);
				}
				else if (!text.Contains("beam") && !text.Contains("framing"))
				{
					if (text.Contains("found"))
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFoundation);
					}
					else if (!text.Contains("floor") && !text.Contains("san"))
					{
						if (text.Contains("rebar") || text.Contains("thep"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Rebar);
						}
					}
					else
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Floors);
					}
				}
				else
				{
					filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFraming);
				}
				list = filteredElementCollector.ToList();
			}
			else
			{
				foreach (JToken item in jArray)
				{
					Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
					if (element != null)
					{
						list.Add(element);
					}
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong tim thay cau kien phu hop de gan Tag.";
				return;
			}
			List<int> list2 = new List<int>();
			foreach (Element item2 in list)
			{
				try
				{
					XYZ xYZ2 = Fd8LtY0CTot(item2, view);
					XYZ pnt = xYZ2 + xYZ;
					if (valueOrDefault && xYZ.IsZeroLength())
					{
						pnt = xYZ2 + new XYZ(1.0, 1.0, 0.0);
					}
					IndependentTag independentTag = IndependentTag.Create(document_0, view.Id, new Reference(item2), valueOrDefault, TagMode.TM_ADDBY_CATEGORY, tagOrientation, pnt);
					if (independentTag != null)
					{
						list2.Add(independentTag.Id.bqynAg4Pog4());
					}
				}
				catch
				{
				}
			}
			mcpToolResult_0.Data["created_count"] = list2.Count;
			mcpToolResult_0.Data["tag_ids"] = JArray.FromObject(list2);
			mcpToolResult_0.Data["message"] = $"Da gan thanh cong {list2.Count} the Tag cho {list.Count} cau kien.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi gan Tag hang loat: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_simple_section_view", "Tao mot mat cat (Section View) cat qua 2 diem toa do (mm) voi chieu cao va chieu sau nhin chi dinh", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"height\":{\"type\":\"number\",\"description\":\"Chieu cao khung nhin Section (mm), mac dinh 3000\"},\"depth\":{\"type\":\"number\",\"description\":\"Chieu sau tam nhin Section (mm), mac dinh 1500\"},\"name\":{\"type\":\"string\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[\"start_x\",\"start_y\",\"end_x\",\"end_y\"]}", RequiresTransaction = true)]
	public static void CreateSectionView(object p, object app, Document doc, McpToolResult result)
	{
		try
		{
			double x = ((JObject)p)["start_x"].Value<double>() / 304.8;
			double y = ((JObject)p)["start_y"].Value<double>() / 304.8;
			double x2 = ((JObject)p)["end_x"].Value<double>() / 304.8;
			double y2 = ((JObject)p)["end_y"].Value<double>() / 304.8;
			double z = McpUnitHelper.kqXLKeHpk57((JObject)p, doc)?.Origin.Z ?? 0.0;
			XYZ xYZ = new XYZ(x, y, z);
			XYZ xYZ2 = new XYZ(x2, y2, z);
			if (xYZ.IsAlmostEqualTo(xYZ2, 0.0001))
			{
				result.Error = "Hai diem cat mat cat qua gan nhau.";
				return;
			}
			double num = ((JToken)p).Value<double?>((object)"height") ?? 3000.0;
			double num2 = ((JToken)p).Value<double?>((object)"depth") ?? 1500.0;
			double y3 = num / 304.8;
			double num3 = num2 / 304.8;
			double num4 = xYZ.DistanceTo(xYZ2);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ basisZ = XYZ.BasisZ;
			XYZ basisZ2 = xYZ3.CrossProduct(basisZ).Normalize();
			XYZ origin = (xYZ + xYZ2) * 0.5;
			Transform identity = Transform.Identity;
			identity.Origin = origin;
			identity.BasisX = xYZ3;
			identity.BasisY = basisZ;
			identity.BasisZ = basisZ2;
			BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ
			{
				Transform = identity
			};
			double num5 = num4 * 0.5;
			double num6 = num3 * 0.5;
			boundingBoxXYZ.Min = new XYZ(0.0 - num5, -1.0, 0.0 - num6);
			boundingBoxXYZ.Max = new XYZ(num5, y3, num6);
			ViewFamilyType viewFamilyType = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType viewFamilyType2) => viewFamilyType2.ViewFamily == ViewFamily.Section);
			if (viewFamilyType == null)
			{
				result.Error = "Khong tim thay ViewFamilyType cho Section.";
				return;
			}
			ViewSection viewSection = ViewSection.CreateSection(doc, viewFamilyType.Id, boundingBoxXYZ);
			string text = ((JToken)p).Value<string>((object)"name");
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					viewSection.Name = text;
				}
				catch
				{
				}
			}
			int num7 = viewSection.Id.bqynAg4Pog4();
			result.Data["section_id"] = num7;
			result.Data["name"] = viewSection.Name;
			result.Data["message"] = $"Tao thanh cong Section View '{viewSection.Name}' (ID: {num7}).";
			result.Success = true;
		}
		catch (Exception ex)
		{
			result.Error = "Loi khi tao Section View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_view_crop", "Bat/tat va thiet lap kich thuoc khung nhin CropBox cua View", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\"},\"crop_active\":{\"type\":\"boolean\"},\"crop_visible\":{\"type\":\"boolean\"},\"min_x\":{\"type\":\"number\"},\"min_y\":{\"type\":\"number\"},\"max_x\":{\"type\":\"number\"},\"max_y\":{\"type\":\"number\"}}}", RequiresTransaction = true)]
	public static void gXVLzCuyG1H(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (((JObject)object_1)["view_id"] != null)
			{
				int int_ = ((JObject)object_1)["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view != null)
			{
				bool cropBoxActive = ((JToken)object_1).Value<bool?>((object)"crop_active") ?? true;
				bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"crop_visible") == true;
				view.CropBoxActive = cropBoxActive;
				view.CropBoxVisible = valueOrDefault;
				if (((JObject)object_1)["min_x"] != null && ((JObject)object_1)["min_y"] != null && ((JObject)object_1)["max_x"] != null && ((JObject)object_1)["max_y"] != null)
				{
					double val = ((JObject)object_1)["min_x"].Value<double>() / 304.8;
					double val2 = ((JObject)object_1)["min_y"].Value<double>() / 304.8;
					double val3 = ((JObject)object_1)["max_x"].Value<double>() / 304.8;
					double val4 = ((JObject)object_1)["max_y"].Value<double>() / 304.8;
					BoundingBoxXYZ cropBox = view.CropBox;
					cropBox.Min = new XYZ(Math.Min(val, val3), Math.Min(val2, val4), cropBox.Min.Z);
					cropBox.Max = new XYZ(Math.Max(val, val3), Math.Max(val2, val4), cropBox.Max.Z);
					view.CropBox = cropBox;
				}
				mcpToolResult_0.Data["view_id"] = view.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["crop_active"] = view.CropBoxActive;
				mcpToolResult_0.Data["crop_visible"] = view.CropBoxVisible;
				mcpToolResult_0.Data["message"] = "Cap nhat CropBox cho View '" + view.Name + "' thanh cong.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set View Crop: " + ex.Message;
		}
	}

	internal static bool KWcI0vwqYURpnsuw3Cm2()
	{
		return iK7gMiwqF09Yf05ZbE11 == null;
	}
}
