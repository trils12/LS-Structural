using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CSiAPIv1;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class SafeMcpTools
{
	internal static object po3YaLwgxu7QQ5aAJGdq;

	[McpToolAttribute("safe_connect", "Ket noi voi phan mem SAFE dang hoat dong qua COM. Tra ve ten file model.", "{\"type\":\"object\",\"properties\":{}}")]
	private void uAXCVJsvk9m(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			mcpToolResult_0.Data["connected"] = true;
			mcpToolResult_0.Data["modelName"] = columnSafeConnector.ModelFileName;
			mcpToolResult_0.Data["numStories"] = columnSafeConnector.NumStories;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("safe_get_model_info", "Lay thong tin tong quan ve model SAFE hien tai (Tang, Vat lieu, Tiet dien)", "{\"type\":\"object\",\"properties\":{}}")]
	private void ObYCVDG6CJ5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				List<string> list = columnSafeConnector.Tf6CVMyMxwc();
				JArray jArray = new JArray();
				foreach (string item2 in list)
				{
					jArray.Add(item2);
				}
				List<(string, string)> list2 = columnSafeConnector.QBYCV981I59();
				JArray jArray2 = new JArray();
				foreach (var item3 in list2)
				{
					JObject item = new JObject
					{
						["name"] = item3.Item1,
						["type"] = item3.Item2
					};
					jArray2.Add(item);
				}
				mcpToolResult_0.Data["modelName"] = columnSafeConnector.ModelFileName;
				mcpToolResult_0.Data["numStories"] = columnSafeConnector.NumStories;
				mcpToolResult_0.Data["stories"] = jArray;
				mcpToolResult_0.Data["loadPatterns"] = jArray2;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_story_data", "Lay chi tiet thong tin cac tang tu SAFE", "{\"type\":\"object\",\"properties\":{}}")]
	private void rwUCVbdeyFD(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				double BaseElevation = 0.0;
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				string[] SimilarToStory = null;
				bool[] SpliceAbove = null;
				double[] SpliceHeight = null;
				int[] color = null;
				if (cSapModel2.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) != 0 || StoryNames == null)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the lay thong tin Story.";
					return;
				}
				JArray jArray = new JArray();
				for (int i = 0; i < NumberStories; i++)
				{
					JObject item = new JObject
					{
						["name"] = StoryNames[i],
						["elevation"] = StoryElevations[i],
						["height"] = StoryHeights[i],
						["isMaster"] = IsMasterStory[i]
					};
					jArray.Add(item);
				}
				mcpToolResult_0.Data["baseElevation"] = BaseElevation;
				mcpToolResult_0.Data["stories"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_frames", "Lay danh sach tat ca cac Frame (Dam, Cot) cua SAFE kem tiet dien", "{\"type\":\"object\",\"properties\":{}}")]
	private void CT3CVvpjITj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				int NumberNames = 0;
				string[] MyName = null;
				int nameList = cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName);
				JArray jArray = new JArray();
				if (nameList == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						string PropName = "";
						string SAuto = "";
						cSapModel2.FrameObj.GetSection(text, ref PropName, ref SAuto);
						string Point = "";
						string Point2 = "";
						cSapModel2.FrameObj.GetPoints(text, ref Point, ref Point2);
						JObject item = new JObject
						{
							["name"] = text,
							["section"] = PropName,
							["startNode"] = Point,
							["endNode"] = Point2
						};
						jArray.Add(item);
					}
				}
				mcpToolResult_0.Data["frames"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_areas", "Lay danh sach tat ca cac o san, mong be cua SAFE", "{\"type\":\"object\",\"properties\":{}}")]
	private void HxiCVB4SKJ3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
			int NumberNames = 0;
			string[] MyName = null;
			int nameList = cSapModel2.AreaObj.GetNameList(ref NumberNames, ref MyName);
			JArray jArray = new JArray();
			if (nameList == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					string PropName = "";
					cSapModel2.AreaObj.GetProperty(text, ref PropName);
					int NumberPoints = 0;
					string[] Point = null;
					cSapModel2.AreaObj.GetPoints(text, ref NumberPoints, ref Point);
					JArray jArray2 = new JArray();
					if (Point != null)
					{
						string[] array2 = Point;
						foreach (string text2 in array2)
						{
							jArray2.Add(text2);
						}
					}
					JObject item = new JObject
					{
						["name"] = text,
						["property"] = PropName,
						["nodes"] = jArray2
					};
					jArray.Add(item);
				}
			}
			mcpToolResult_0.Data["areas"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_node", "Tao mot nut toa do moi trong SAFE", "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\",\"description\":\"X (mm)\"},\"y\":{\"type\":\"number\",\"description\":\"Y (mm)\"},\"z\":{\"type\":\"number\",\"description\":\"Z (mm)\"}},\"required\":[\"x\",\"y\",\"z\"]}")]
	private void FyZCVGsTRZW(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			double x = jobject_0["x"].Value<double>() / 1000.0;
			double y = jobject_0["y"].Value<double>() / 1000.0;
			double z = jobject_0["z"].Value<double>() / 1000.0;
			cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
			string Name = "";
			if (cSapModel2.PointObj.AddCartesian(x, y, z, ref Name) == 0)
			{
				mcpToolResult_0.Data["nodeName"] = Name;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao nut trong SAFE.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_frame", "Tao mot Frame dam mong moi trong SAFE", "{\"type\":\"object\",\"properties\":{\"node1\":{\"type\":\"string\",\"description\":\"Nut dau\"},\"node2\":{\"type\":\"string\",\"description\":\"Nut cuoi\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien\"}},\"required\":[\"node1\",\"node2\",\"sectionName\"]}")]
	private void f2uCVhHQdqF(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string point = jobject_0["node1"].ToString();
			string point2 = jobject_0["node2"].ToString();
			string propName = jobject_0["sectionName"].ToString();
			cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
			string Name = "";
			if (cSapModel2.FrameObj.AddByPoint(point, point2, ref Name, propName) == 0)
			{
				mcpToolResult_0.Data["frameName"] = Name;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao Frame trong SAFE.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_area", "Tao mot o mong be hoac san trong SAFE qua danh sach cac nut", "{\"type\":\"object\",\"properties\":{\"nodeNames\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten cac nut bao quanh\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien san\"}},\"required\":[\"nodeNames\",\"sectionName\"]}")]
	private void utHCVwChDKf(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				List<string> list = new List<string>();
				foreach (JToken item in (IEnumerable<JToken>)jobject_0["nodeNames"])
				{
					list.Add(item.ToString());
				}
				string propName = jobject_0["sectionName"].ToString();
				string[] Point = list.ToArray();
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				string Name = "";
				if (cSapModel2.AreaObj.AddByPoint(Point.Length, ref Point, ref Name, propName) == 0)
				{
					mcpToolResult_0.Data["areaName"] = Name;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao o san trong SAFE.";
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_set_frame_section", "Gan lai tiet dien dam trong SAFE", "{\"type\":\"object\",\"properties\":{\"frameName\":{\"type\":\"string\",\"description\":\"Ten Frame\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien moi\"}},\"required\":[\"frameName\",\"sectionName\"]}")]
	private void i6hCVQRmBEH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				string name = jobject_0["frameName"].ToString();
				string propName = jobject_0["sectionName"].ToString();
				if (columnSafeConnector.YYICVejvvY6().FrameObj.SetSection(name, propName) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the doi tiet dien dam.";
				}
				else
				{
					mcpToolResult_0.Success = true;
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_set_area_section", "Gan lai do day / tiet dien mong be trong SAFE", "{\"type\":\"object\",\"properties\":{\"areaName\":{\"type\":\"string\",\"description\":\"Ten o san/mong be\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien moi\"}},\"required\":[\"areaName\",\"sectionName\"]}")]
	private void SRRCV6uj4NT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string name = jobject_0["areaName"].ToString();
			string propName = jobject_0["sectionName"].ToString();
			if (columnSafeConnector.YYICVejvvY6().AreaObj.SetProperty(name, propName) != 0)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the doi tiet dien san.";
			}
			else
			{
				mcpToolResult_0.Success = true;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_assign_subgrade_modulus", "Gan he so nen mong be (Area Springs) trong SAFE de tinh lun", "{\"type\":\"object\",\"properties\":{\"areaName\":{\"type\":\"string\",\"description\":\"Ten o mong be\"},\"modulus\":{\"type\":\"number\",\"description\":\"He so nen Kz (kN/m3)\"}},\"required\":[\"areaName\",\"modulus\"]}")]
	private void gpOCVrZmNSg(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				string text = jobject_0["areaName"].ToString();
				double num = jobject_0["modulus"].Value<double>();
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				string text2 = "SPRING_" + (int)num;
				if (cSapModel2.PropAreaSpring.SetAreaSpringProp(text2, num / 10.0, num / 10.0, num, 0, 0) != 0 || cSapModel2.AreaObj.SetSpringAssignment(text, text2) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Loi khi thiet lap he so nen vao SAFE.";
					return;
				}
				mcpToolResult_0.Data["message"] = $"Da gan he so nen Kz = {num} kN/m3 vao mong be '{text}'";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_assign_pile_spring", "Gan lo xo dan hoi (Point Springs) tai cac dau coc mong", "{\"type\":\"object\",\"properties\":{\"nodeNames\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten cac nut dau coc\"},\"stiffness\":{\"type\":\"number\",\"description\":\"Do cung lo xo coc Kz (kN/m)\"}},\"required\":[\"nodeNames\",\"stiffness\"]}")]
	private void bqTCVX1HotN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				List<string> list = new List<string>();
				foreach (JToken item in (IEnumerable<JToken>)jobject_0["nodeNames"])
				{
					list.Add(item.ToString());
				}
				double num = jobject_0["stiffness"].Value<double>();
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				string text = "PILE_" + (int)(num / 1000.0) + "K";
				double[] k = new double[6] { 0.0, 0.0, num, 0.0, 0.0, 0.0 };
				if (cSapModel2.PropPointSpring.SetPointSpringProp(text, 1, ref k, "Global", "", "", 0.0, -1) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the khai bao Point Spring.";
					return;
				}
				int num2 = 0;
				foreach (string item2 in list)
				{
					if (cSapModel2.PointObj.SetSpringAssignment(item2, text) == 0)
					{
						num2++;
					}
				}
				mcpToolResult_0.Data["message"] = $"Da gan lo xo coc Kz = {num} kN/m cho {num2}/{list.Count} dau coc.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_pile_forces", "Trich xuat phan luc doc dau coc (Fz) tu ket qua phan tich SAFE", "{\"type\":\"object\",\"properties\":{}}")]
	private void mBCCV0TluGP(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
				}
			}
			int NumberResults = 0;
			string[] Elm = null;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] F = null;
			double[] F2 = null;
			double[] F3 = null;
			double[] M = null;
			double[] M2 = null;
			double[] M3 = null;
			string[] Obj = null;
			int num = cSapModel2.Results.JointReact("", eItemTypeElm.Element, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3);
			JArray jArray = new JArray();
			if (num == 0 && Elm != null)
			{
				int num2 = 0;
				for (int j = 0; j < NumberResults; j++)
				{
					if (Elm[j].StartsWith("PIL") || Elm[j].StartsWith("COC") || Elm[j].StartsWith("P"))
					{
						JObject item = new JObject
						{
							["node"] = Elm[j],
							["combo"] = LoadCase[j],
							["Fz"] = Math.Round(F3[j], 2)
						};
						jArray.Add(item);
						num2++;
						if (num2 >= 100)
						{
							break;
						}
					}
				}
			}
			mcpToolResult_0.Data["pileForces"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_materials", "Lay danh sach tat ca cac vat lieu da duoc dinh nghia trong SAFE", "{\"type\":\"object\",\"properties\":{}}")]
	private void nAACV2eXsOt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				int NumberNames = 0;
				string[] MyName = null;
				int nameList = cSapModel2.PropMaterial.GetNameList(ref NumberNames, ref MyName);
				JArray jArray = new JArray();
				if (nameList == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						jArray.Add(text);
					}
				}
				mcpToolResult_0.Data["materials"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_material", "Tao vat lieu be tong moi trong SAFE", "{\"type\":\"object\",\"properties\":{\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu moi (VD: B25)\"}},\"required\":[\"materialName\"]}")]
	private void XRsCVfKyxUt(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["materialName"].ToString();
			if (columnSafeConnector.YYICVejvvY6().PropMaterial.SetMaterial(text, eMatType.Concrete) == 0)
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["materialName"] = text;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao vat lieu.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_defined_sections", "Lay tat ca cac tiet dien frame da dinh nghia trong database cua SAFE (ca da dung va chua dung)", "{\"type\":\"object\",\"properties\":{}}")]
	private void DwyCVIWylZq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				int NumberNames = 0;
				string[] MyName = null;
				int nameList = cSapModel2.PropFrame.GetNameList(ref NumberNames, ref MyName);
				JArray jArray = new JArray();
				if (nameList == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						jArray.Add(text);
					}
				}
				mcpToolResult_0.Data["sections"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_frame_section", "Tao tiet dien be tong chu nhat moi trong SAFE", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien (VD: B220x400)\"},\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu (VD: B25, C30, CONC)\"},\"width\":{\"type\":\"number\",\"description\":\"Chieu rong tiet dien (mm)\"},\"height\":{\"type\":\"number\",\"description\":\"Chieu cao tiet dien (mm)\"}},\"required\":[\"sectionName\",\"materialName\",\"width\",\"height\"]}")]
	private void f4MCVyXhRSS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["sectionName"].ToString();
			string matProp = jobject_0["materialName"].ToString();
			double t = jobject_0["width"].Value<double>() / 1000.0;
			double t2 = jobject_0["height"].Value<double>() / 1000.0;
			if (columnSafeConnector.YYICVejvvY6().PropFrame.SetRectangle(text, matProp, t2, t) != 0)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao tiet dien frame. Vat lieu phai ton tai truoc.";
			}
			else
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["sectionName"] = text;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_get_defined_slabs", "Lay tat ca cac tiet dien san da dinh nghia trong database cua SAFE", "{\"type\":\"object\",\"properties\":{}}")]
	private void K3XCVSaeZ7t(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (columnSafeConnector.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = columnSafeConnector.YYICVejvvY6();
				int NumberNames = 0;
				string[] MyName = null;
				int nameList = cSapModel2.PropArea.GetNameList(ref NumberNames, ref MyName);
				JArray jArray = new JArray();
				if (nameList == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						jArray.Add(text);
					}
				}
				mcpToolResult_0.Data["slabs"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("safe_create_slab_section", "Tao tiet dien san (Slab Property) moi trong SAFE", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien san (VD: S120)\"},\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu (VD: B20)\"},\"thickness\":{\"type\":\"number\",\"description\":\"Chieu day san (mm)\"}},\"required\":[\"sectionName\",\"materialName\",\"thickness\"]}")]
	private void CCqCVWR60jH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ColumnSafeConnector columnSafeConnector = new ColumnSafeConnector();
			if (!columnSafeConnector.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["sectionName"].ToString();
			string matProp = jobject_0["materialName"].ToString();
			double thickness = jobject_0["thickness"].Value<double>() / 1000.0;
			if (columnSafeConnector.YYICVejvvY6().PropArea.SetSlab(text, eSlabType.Slab, eShellType.ShellThin, matProp, thickness) == 0)
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["sectionName"] = text;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao tiet dien san. Vat lieu phai ton tai truoc.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	internal static bool W6IvedwgmaVimWUBstQ9()
	{
		return po3YaLwgxu7QQ5aAJGdq == null;
	}
}
