using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CSiAPIv1;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class EtabsMcpTools
{
	private static object UAeQNewgCZQr8mtJltn5;

	[McpToolAttribute("etabs_connect", "Ket noi voi phan mem ETABS dang mo. Tra ve ten file model.", "{\"type\":\"object\",\"properties\":{}}")]
	private void YvdLzrIA3PM(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			mcpToolResult_0.Data["connected"] = true;
			mcpToolResult_0.Data["modelName"] = yogvdm6y8gWpk59qsYJ.ModelFileName;
			mcpToolResult_0.Data["numStories"] = yogvdm6y8gWpk59qsYJ.NumStories;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("etabs_get_model_info", "Lay thong tin tong quan model ETABS (Tang, Vat lieu, Tiet dien...)", "{\"type\":\"object\",\"properties\":{}}")]
	private void TujLzXpor4Y(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				List<string> list = yogvdm6y8gWpk59qsYJ.tldm6uA5QUS();
				JArray jArray = new JArray();
				foreach (string item2 in list)
				{
					jArray.Add(item2);
				}
				List<(string, string)> list2 = yogvdm6y8gWpk59qsYJ.FQum6qgqYqS();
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
				List<string> list3 = yogvdm6y8gWpk59qsYJ.DgAm61De19X();
				JArray jArray3 = new JArray();
				foreach (string item4 in list3)
				{
					jArray3.Add(item4);
				}
				mcpToolResult_0.Data["modelName"] = yogvdm6y8gWpk59qsYJ.ModelFileName;
				mcpToolResult_0.Data["numStories"] = yogvdm6y8gWpk59qsYJ.NumStories;
				mcpToolResult_0.Data["stories"] = jArray;
				mcpToolResult_0.Data["loadPatterns"] = jArray2;
				mcpToolResult_0.Data["frameSections"] = jArray3;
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
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("etabs_get_story_data", "Lay chi tiet thong tin cac tang (Cao do, Chieu cao) tu ETABS", "{\"type\":\"object\",\"properties\":{}}")]
	private void awELz0v8mfw(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				if (cSapModel2 == null)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong lay duoc SapModel.";
					return;
				}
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
					mcpToolResult_0.Error = "Loi khi doc thong tin tang.";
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
						["isMaster"] = IsMasterStory[i],
						["similarTo"] = SimilarToStory[i]
					};
					jArray.Add(item);
				}
				mcpToolResult_0.Data["baseElevation"] = BaseElevation;
				mcpToolResult_0.Data["numStories"] = NumberStories;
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
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("etabs_get_frames", "Lay danh sach tat ca cac Frame (Dam, Cot) kem tiet dien va lien ket nut", "{\"type\":\"object\",\"properties\":{}}")]
	private void YMNLz20nPqa(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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
						string Story = "";
						string Label = "";
						cSapModel2.FrameObj.GetLabelFromName(text, ref Label, ref Story);
						JObject item = new JObject
						{
							["name"] = text,
							["section"] = PropName,
							["startNode"] = Point,
							["endNode"] = Point2,
							["story"] = Story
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

	[McpToolAttribute("etabs_get_areas", "Lay danh sach tat ca cac Area (San, Vach) kem tiet dien va nut bien", "{\"type\":\"object\",\"properties\":{}}")]
	private void avjLzfFwRbH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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
					string Story = "";
					string Label = "";
					cSapModel2.AreaObj.GetLabelFromName(text, ref Label, ref Story);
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
						["nodes"] = jArray2,
						["story"] = Story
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

	[McpToolAttribute("etabs_set_units", "Thiet lap he don vi hien hanh cho ETABS (mac dinh 6 = kN_m_C)", "{\"type\":\"object\",\"properties\":{\"units\":{\"type\":\"integer\",\"description\":\"6=kN_m_C, 5=kN_mm_C, 9=N_mm_C\"}}}")]
	private void v8SLzIxVYkS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				int num = ((jobject_0["units"] != null) ? jobject_0["units"].Value<int>() : 6);
				int num2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().SetPresentUnits((eUnits)num);
				if (num2 == 0)
				{
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["units"] = num;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the thiet lap don vi. Loi: " + num2;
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

	[McpToolAttribute("etabs_create_node", "Tao mot nut toa do moi (Joint) trong he toa do Cartesian", "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\",\"description\":\"Toa do X (mm)\"},\"y\":{\"type\":\"number\",\"description\":\"Toa do Y (mm)\"},\"z\":{\"type\":\"number\",\"description\":\"Toa do Z (mm)\"}},\"required\":[\"x\",\"y\",\"z\"]}")]
	private void vBgLzyI3I5s(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				double x = jobject_0["x"].Value<double>() / 1000.0;
				double y = jobject_0["y"].Value<double>() / 1000.0;
				double z = jobject_0["z"].Value<double>() / 1000.0;
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				string Name = "";
				if (cSapModel2.PointObj.AddCartesian(x, y, z, ref Name) == 0)
				{
					mcpToolResult_0.Data["nodeName"] = Name;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao nut trong ETABS.";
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

	[McpToolAttribute("etabs_create_frame", "Tao mot Frame (Dam, Cot) moi di qua 2 nut va gan tiet dien", "{\"type\":\"object\",\"properties\":{\"node1\":{\"type\":\"string\",\"description\":\"Ten nut bat dau\"},\"node2\":{\"type\":\"string\",\"description\":\"Ten nut ket thuc\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien\"}},\"required\":[\"node1\",\"node2\",\"sectionName\"]}")]
	private void dASLzSA7qbo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string point = jobject_0["node1"].ToString();
				string point2 = jobject_0["node2"].ToString();
				string propName = jobject_0["sectionName"].ToString();
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				string Name = "";
				if (cSapModel2.FrameObj.AddByPoint(point, point2, ref Name, propName) == 0)
				{
					mcpToolResult_0.Data["frameName"] = Name;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao Frame.";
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

	[McpToolAttribute("etabs_set_frame_section", "Gan lai tiet dien Frame (Dam, Cot) cho doi tuong chi dinh", "{\"type\":\"object\",\"properties\":{\"frameName\":{\"type\":\"string\",\"description\":\"Ten doi tuong Frame\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien moi\"}},\"required\":[\"frameName\",\"sectionName\"]}")]
	private void TxxLzWeEjQV(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string name = jobject_0["frameName"].ToString();
				string propName = jobject_0["sectionName"].ToString();
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().FrameObj.SetSection(name, propName) == 0)
				{
					mcpToolResult_0.Success = true;
					return;
				}
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the gan tiet dien cho Frame.";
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

	[McpToolAttribute("etabs_assign_frame_load", "Gan tai trong phan bo deu len Frame (Dam, Cot)", "{\"type\":\"object\",\"properties\":{\"frameName\":{\"type\":\"string\",\"description\":\"Ten doi tuong Frame\"},\"loadPattern\":{\"type\":\"string\",\"description\":\"Ten case tai trong\"},\"value\":{\"type\":\"number\",\"description\":\"Gia tri tai trong (kN/m)\"},\"direction\":{\"type\":\"integer\",\"description\":\"Huong tai trong (1=Global X, 2=Global Y, 3=Global Z, 10=Gravity, mac dinh=10)\"}},\"required\":[\"frameName\",\"loadPattern\",\"value\"]}")]
	private void IUtLz8gHAEZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string name = jobject_0["frameName"].ToString();
				string loadPat = jobject_0["loadPattern"].ToString();
				double num = jobject_0["value"].Value<double>();
				int dir = ((jobject_0["direction"] != null) ? jobject_0["direction"].Value<int>() : 10);
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().FrameObj.SetLoadDistributed(name, loadPat, 1, dir, 0.0, 1.0, num, num) == 0)
				{
					mcpToolResult_0.Success = true;
					return;
				}
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the gan tai trong len Frame.";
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

	[McpToolAttribute("etabs_assign_frame_releases", "Giai phong lien ket khop (Moment Releases) cho Frame (Dam, Giang)", "{\"type\":\"object\",\"properties\":{\"frameName\":{\"type\":\"string\",\"description\":\"Ten frame (de trong neu ap dung cho mang frames)\"},\"frameNames\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten frame can release\"},\"releaseM3\":{\"type\":\"boolean\",\"description\":\"Mac dinh true (giai phong M3 2 dau)\"},\"releaseM2\":{\"type\":\"boolean\",\"description\":\"Mac dinh false\"},\"releaseTorsion\":{\"type\":\"boolean\",\"description\":\"Mac dinh false\"}}}")]
	private void wrbLz5AGpUo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			bool flag = jobject_0["releaseM3"] == null || jobject_0["releaseM3"].Value<bool>();
			bool flag2 = jobject_0["releaseM2"] != null && jobject_0["releaseM2"].Value<bool>();
			bool flag3 = jobject_0["releaseTorsion"] != null && jobject_0["releaseTorsion"].Value<bool>();
			bool[] II = new bool[6] { false, false, false, flag3, flag2, flag };
			bool[] JJ = new bool[6] { false, false, false, false, flag2, flag };
			double[] StartValue = new double[6];
			double[] EndValue = new double[6];
			List<string> list = new List<string>();
			if (!(jobject_0["frameNames"] is JArray { Count: >0 } jArray))
			{
				if (jobject_0["frameName"] == null || string.IsNullOrEmpty(jobject_0["frameName"].ToString()))
				{
					int NumberNames = 0;
					string[] MyName = null;
					cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName);
					if (MyName != null)
					{
						string[] array = MyName;
						foreach (string text in array)
						{
							string PropName = "";
							string SAuto = "";
							cSapModel2.FrameObj.GetSection(text, ref PropName, ref SAuto);
							if (PropName.StartsWith("B") || PropName.Contains("Bm") || PropName.Contains("Dam"))
							{
								list.Add(text);
							}
						}
					}
				}
				else
				{
					list.Add(jobject_0["frameName"].ToString());
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					list.Add(item.ToString());
				}
			}
			int num = 0;
			foreach (string item2 in list)
			{
				if (cSapModel2.FrameObj.SetReleases(item2, ref II, ref JJ, ref StartValue, ref EndValue) == 0)
				{
					num++;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["releasedCount"] = num;
			mcpToolResult_0.Data["message"] = $"Da giai phong lien ket (Releases) cho {num} frames.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_set_frame_automesh", "Bat tinh nang tu dong chia luoi tai diem giao va nut trung gian cho danh sach Frame (Auto Frame Mesh)", "{\"type\":\"object\",\"properties\":{\"frameNames\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten frame can bat AutoMesh (de trong de ap dung cho toan bo)\"},\"autoMesh\":{\"type\":\"boolean\",\"description\":\"Bat/tat AutoMesh (mac dinh true)\"},\"atPoints\":{\"type\":\"boolean\",\"description\":\"Chia tai cac nut trung gian (mac dinh true)\"},\"atLines\":{\"type\":\"boolean\",\"description\":\"Chia tai cac duong giao nhau (mac dinh true)\"}}}")]
	private void rmgLzuiPFSl(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				bool autoMesh = jobject_0["autoMesh"] == null || jobject_0["autoMesh"].Value<bool>();
				bool autoMeshAtPoints = jobject_0["atPoints"] == null || jobject_0["atPoints"].Value<bool>();
				bool autoMeshAtLines = jobject_0["atLines"] == null || jobject_0["atLines"].Value<bool>();
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				List<string> list = new List<string>();
				if (jobject_0["frameNames"] == null || !(jobject_0["frameNames"] is JArray { Count: >0 } jArray))
				{
					int NumberNames = 0;
					string[] MyName = null;
					if (cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
					{
						list.AddRange(MyName);
					}
				}
				else
				{
					foreach (JToken item in jArray)
					{
						list.Add(item.ToString());
					}
				}
				int num = 0;
				foreach (string item2 in list)
				{
					if (cSapModel2.FrameObj.SetAutoMesh(item2, autoMesh, autoMeshAtPoints, autoMeshAtLines, 0, 0.0) == 0)
					{
						num++;
					}
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["meshedCount"] = num;
				mcpToolResult_0.Data["message"] = $"Da bat Auto Frame Mesh cho {num} frames.";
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

	[McpToolAttribute("etabs_create_combos_tcvn", "Tao tu dong to hop tai trong SLS & ULS theo TCVN 2737:2023", "{\"type\":\"object\",\"properties\":{}}")]
	private void zMZLz1wDs4a(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			List<(string, string)> list = yogvdm6y8gWpk59qsYJ.FQum6qgqYqS();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			foreach (var item in list)
			{
				if (item.Item2 == "G")
				{
					list2.Add(item.Item1);
				}
				else if (!(item.Item2 == "Qt") || (!item.Item1.Contains("W") && !item.Item1.Contains("GIO")))
				{
					if (item.Item2 == "Qt")
					{
						list3.Add(item.Item1);
					}
				}
				else
				{
					list4.Add(item.Item1);
				}
			}
			string text = "CO_BAN_1_ULS";
			cSapModel2.RespCombo.Add(text, 0);
			eCNameType CNameType = eCNameType.LoadCase;
			foreach (string item2 in list2)
			{
				cSapModel2.RespCombo.SetCaseList(text, ref CNameType, item2, 1.2);
			}
			foreach (string item3 in list3)
			{
				cSapModel2.RespCombo.SetCaseList(text, ref CNameType, item3, 1.3);
			}
			string name = "BAO_ULS";
			cSapModel2.RespCombo.Add(name, 1);
			eCNameType CNameType2 = eCNameType.LoadCombo;
			cSapModel2.RespCombo.SetCaseList(name, ref CNameType2, text, 1.0);
			mcpToolResult_0.Data["message"] = "Da tao thanh cong to hop ULS va Envelope theo TCVN 2737:2023.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_assign_mass_source", "Tu dong thiet lap Mass Source tinh dong dat (100% Dead + 50% Live)", "{\"type\":\"object\",\"properties\":{}}")]
	private void OeeLz7YPKB8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				List<(string, string)> list = yogvdm6y8gWpk59qsYJ.FQum6qgqYqS();
				List<string> list2 = new List<string>();
				List<double> list3 = new List<double>();
				foreach (var item in list)
				{
					if (item.Item2 == "G")
					{
						list2.Add(item.Item1);
						list3.Add(1.0);
					}
					else if (item.Item2 == "Qt" && !item.Item1.Contains("W") && !item.Item1.Contains("GIO"))
					{
						list2.Add(item.Item1);
						list3.Add(0.5);
					}
				}
				string[] LoadPat = list2.ToArray();
				double[] SF = list3.ToArray();
				string text = "MsSrc1";
				try
				{
					int NumberNames = 0;
					string[] MyName = null;
					if (cSapModel2.SourceMass.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && MyName.Length != 0)
					{
						text = MyName[0];
					}
				}
				catch
				{
				}
				if (cSapModel2.SourceMass.SetMassSource(text, MassFromElements: false, MassFromMasses: false, MassFromLoads: true, IsDefault: true, LoadPat.Length, ref LoadPat, ref SF) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the gan Mass Source.";
				}
				else
				{
					mcpToolResult_0.Data["message"] = "Da gan Mass Source '" + text + "' thanh cong.";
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

	[McpToolAttribute("etabs_assign_diaphragm", "Gan Rigid Diaphragm cho tat ca cac san theo tang", "{\"type\":\"object\",\"properties\":{}}")]
	private void D3rLzO3IFer(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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
				int stories_ = cSapModel2.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				int NumberNames = 0;
				string[] MyName = null;
				cSapModel2.AreaObj.GetNameList(ref NumberNames, ref MyName);
				int num = 0;
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						string Story = "";
						string Label = "";
						cSapModel2.AreaObj.GetLabelFromName(name, ref Label, ref Story);
						if (stories_ == 0 && StoryNames != null && StoryElevations != null)
						{
							int NumberPoints = 0;
							string[] Point = null;
							cSapModel2.AreaObj.GetPoints(name, ref NumberPoints, ref Point);
							if (Point != null && NumberPoints > 0)
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								if (cSapModel2.PointObj.GetCoordCartesian(Point[0], ref X, ref Y, ref Z) == 0)
								{
									double num2 = double.MaxValue;
									string text = Story;
									for (int j = 0; j < StoryNames.Length; j++)
									{
										double num3 = Math.Abs(StoryElevations[j] - Z);
										if (!(num3 >= num2))
										{
											num2 = num3;
											text = StoryNames[j];
										}
									}
									Story = text;
								}
							}
						}
						if (!string.IsNullOrEmpty(Story))
						{
							string text2 = "D_" + Story.Replace(" ", "_").Replace("-", "_");
							cSapModel2.Diaphragm.SetDiaphragm(text2, SemiRigid: true);
							cSapModel2.AreaObj.SetDiaphragm(name, text2);
							num++;
						}
					}
				}
				mcpToolResult_0.Data["message"] = $"Da gan thanh cong Rigid Diaphragm cho {num} o san.";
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

	[McpToolAttribute("etabs_assign_pier_spandrel", "Tu dong gan Pier Label cho cac vach dung dong truc", "{\"type\":\"object\",\"properties\":{}}")]
	private void TyALzqpudRo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				int NumberNames = 0;
				string[] MyName = null;
				cSapModel2.AreaObj.GetNameList(ref NumberNames, ref MyName);
				int num = 0;
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						string PropName = "";
						cSapModel2.AreaObj.GetProperty(text, ref PropName);
						if (PropName.Contains("WALL") || PropName.Contains("Vach"))
						{
							string text2 = "P_" + text;
							cSapModel2.PierLabel.SetPier(text2);
							cSapModel2.AreaObj.SetPier(text, text2);
							num++;
						}
					}
				}
				mcpToolResult_0.Data["message"] = $"Da tu dong gan Pier Label cho {num} vach.";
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

	[McpToolAttribute("etabs_get_reactions", "Trich xuat phan luc chan cot/chan vach tai mat ngam", "{\"type\":\"object\",\"properties\":{\"comboName\":{\"type\":\"string\",\"description\":\"Ten combo noi luc\"}},\"required\":[\"comboName\"]}")]
	private void dJiLzglJhlA(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string name = jobject_0["comboName"].ToString();
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.PointObj.GetNameList(ref NumberNames, ref MyName);
			JArray jArray = new JArray();
			int num = 100;
			int num2 = 0;
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string name2 in array)
				{
					if (num2 >= num)
					{
						break;
					}
					bool[] Value = null;
					if (cSapModel2.PointObj.GetRestraint(name2, ref Value) != 0 || Value == null)
					{
						continue;
					}
					bool flag = false;
					bool[] array2 = Value;
					for (int j = 0; j < array2.Length; j++)
					{
						if (array2[j])
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
					int NumberResults = 0;
					string[] Obj = null;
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
					if (cSapModel2.Results.JointReact(name2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || Elm == null)
					{
						continue;
					}
					for (int k = 0; k < NumberResults; k++)
					{
						JObject item = new JObject
						{
							["point"] = Elm[k],
							["combo"] = LoadCase[k],
							["Fz"] = Math.Round(F3[k], 2),
							["Mx"] = Math.Round(M[k], 2),
							["My"] = Math.Round(M2[k], 2)
						};
						jArray.Add(item);
						num2++;
						if (num2 >= num)
						{
							break;
						}
					}
				}
			}
			mcpToolResult_0.Data["reactions"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_get_column_forces", "Doc noi luc cot (P, M2, M3) o cac tang dung de tinh thep cot", "{\"type\":\"object\",\"properties\":{}}")]
	private void xlYLzaeZYnP(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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
			int NumberNames2 = 0;
			string[] MyName2 = null;
			cSapModel2.FrameObj.GetNameList(ref NumberNames2, ref MyName2);
			JArray jArray = new JArray();
			int num = 0;
			if (MyName2 != null)
			{
				string[] array = MyName2;
				foreach (string text in array)
				{
					if (num >= 100)
					{
						break;
					}
					if (!text.StartsWith("C"))
					{
						continue;
					}
					int NumberResults = 0;
					string[] Obj = null;
					string[] Elm = null;
					double[] ObjSta = null;
					double[] ElmSta = null;
					string[] LoadCase = null;
					string[] StepType = null;
					double[] StepNum = null;
					double[] P = null;
					double[] V = null;
					double[] V2 = null;
					double[] T = null;
					double[] M = null;
					double[] M2 = null;
					if (cSapModel2.Results.FrameForce(text, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || Obj == null)
					{
						continue;
					}
					for (int j = 0; j < NumberResults; j++)
					{
						JObject item = new JObject
						{
							["column"] = Obj[j],
							["combo"] = LoadCase[j],
							["P"] = Math.Round(P[j], 2),
							["M2"] = Math.Round(M[j], 2),
							["M3"] = Math.Round(M2[j], 2)
						};
						jArray.Add(item);
						num++;
						if (num >= 100)
						{
							break;
						}
					}
				}
			}
			mcpToolResult_0.Data["columnForces"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_get_materials", "Lay danh sach tat ca cac vat lieu da duoc dinh nghia trong ETABS", "{\"type\":\"object\",\"properties\":{}}")]
	private void lyNLzKFd9bJ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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

	[McpToolAttribute("etabs_create_material", "Tao vat lieu be tong moi trong ETABS", "{\"type\":\"object\",\"properties\":{\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu moi (VD: B25)\"}},\"required\":[\"materialName\"]}")]
	private void xKWLzEQm4A5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string text = jobject_0["materialName"].ToString();
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().PropMaterial.SetMaterial(text, eMatType.Concrete) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao vat lieu.";
				}
				else
				{
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["materialName"] = text;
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

	[McpToolAttribute("etabs_get_defined_sections", "Lay tat ca cac tiet dien frame da dinh nghia trong database cua ETABS (ca da dung va chua dung)", "{\"type\":\"object\",\"properties\":{}}")]
	private void o1gLz4CdgMa(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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

	[McpToolAttribute("etabs_create_frame_section", "Tao tiet dien be tong chu nhat moi trong ETABS", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien (VD: B220x400)\"},\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu (VD: B25, C30, CONC)\"},\"width\":{\"type\":\"number\",\"description\":\"Chieu rong tiet dien (mm)\"},\"height\":{\"type\":\"number\",\"description\":\"Chieu cao tiet dien (mm)\"}},\"required\":[\"sectionName\",\"materialName\",\"width\",\"height\"]}")]
	private void deyLzoWoGwE(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["sectionName"].ToString();
			string matProp = jobject_0["materialName"].ToString();
			double t = jobject_0["width"].Value<double>() / 1000.0;
			double t2 = jobject_0["height"].Value<double>() / 1000.0;
			if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().PropFrame.SetRectangle(text, matProp, t2, t) != 0)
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

	[McpToolAttribute("etabs_create_steel_i_section", "Tao tiet dien thep chu I hoac H trong ETABS", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\"},\"materialName\":{\"type\":\"string\"},\"t3\":{\"type\":\"number\",\"description\":\"Chieu cao h (mm)\"},\"t2\":{\"type\":\"number\",\"description\":\"Chieu rong canh bf (mm)\"},\"tf\":{\"type\":\"number\",\"description\":\"Chieu day canh tf (mm)\"},\"tw\":{\"type\":\"number\",\"description\":\"Chieu day bung tw (mm)\"},\"t2b\":{\"type\":\"number\",\"description\":\"Chieu rong canh duoi (mm), mac dinh bang t2\"},\"tfb\":{\"type\":\"number\",\"description\":\"Chieu day canh duoi (mm), mac dinh bang tf\"}},\"required\":[\"sectionName\",\"materialName\",\"t3\",\"t2\",\"tf\",\"tw\"]}")]
	private void wuNLzk2BTZf(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string text = jobject_0["sectionName"].ToString();
				string matProp = jobject_0["materialName"].ToString();
				double t = jobject_0["t3"].Value<double>() / 1000.0;
				double num = jobject_0["t2"].Value<double>() / 1000.0;
				double num2 = jobject_0["tf"].Value<double>() / 1000.0;
				double tw = jobject_0["tw"].Value<double>() / 1000.0;
				double t2b = ((jobject_0["t2b"] != null) ? (jobject_0["t2b"].Value<double>() / 1000.0) : num);
				double tfb = ((jobject_0["tfb"] != null) ? (jobject_0["tfb"].Value<double>() / 1000.0) : num2);
				int num3 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().PropFrame.SetISection(text, matProp, t, num, num2, tw, t2b, tfb);
				if (num3 == 0)
				{
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["sectionName"] = text;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao tiet dien thep I/H. Ma loi: " + num3;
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

	[McpToolAttribute("etabs_get_defined_slabs", "Lay tat ca cac tiet dien san da dinh nghia trong database cua ETABS", "{\"type\":\"object\",\"properties\":{}}")]
	private void B83LzAOAOv7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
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

	[McpToolAttribute("etabs_create_slab_section", "Tao tiet dien san (Slab Property) moi trong ETABS", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien san (VD: S120)\"},\"materialName\":{\"type\":\"string\",\"description\":\"Ten vat lieu (VD: B20)\"},\"thickness\":{\"type\":\"number\",\"description\":\"Chieu day san (mm)\"},\"shellType\":{\"type\":\"integer\",\"description\":\"1=ShellThin, 2=ShellThick, 3=Membrane (mac dinh 3 de truyen tai dam)\"}},\"required\":[\"sectionName\",\"materialName\",\"thickness\"]}")]
	private void EDuLzF5Zfi3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["sectionName"].ToString();
			string matProp = jobject_0["materialName"].ToString();
			double thickness = jobject_0["thickness"].Value<double>() / 1000.0;
			int shellType = ((jobject_0["shellType"] != null) ? jobject_0["shellType"].Value<int>() : 3);
			if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().PropArea.SetSlab(text, eSlabType.Slab, (eShellType)shellType, matProp, thickness) == 0)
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

	[McpToolAttribute("etabs_create_deck_section", "Tao tiet dien san Deck (Ton song do be tong - Metal Deck Filled) cho nha thep", "{\"type\":\"object\",\"properties\":{\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien (VD: Deck_120)\"},\"concreteMaterial\":{\"type\":\"string\",\"description\":\"Ten vat lieu be tong (VD: B20)\"},\"totalThickness\":{\"type\":\"number\",\"description\":\"Tong chieu day san (mm, mac dinh 120)\"},\"ribDepth\":{\"type\":\"number\",\"description\":\"Chieu cao song ton (mm, mac dinh 50)\"},\"slabDepth\":{\"type\":\"number\",\"description\":\"Chieu day be tong tren dinh song (mm, mac dinh 70)\"}}}")]
	private void axQLzY6dqBs(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = ((jobject_0["sectionName"] != null) ? jobject_0["sectionName"].ToString() : "Deck_120");
			string matProp = ((jobject_0["concreteMaterial"] != null) ? jobject_0["concreteMaterial"].ToString() : "B20");
			double num = ((jobject_0["slabDepth"] == null) ? 0.07 : (jobject_0["slabDepth"].Value<double>() / 1000.0));
			double num2 = ((jobject_0["ribDepth"] == null) ? 0.05 : (jobject_0["ribDepth"].Value<double>() / 1000.0));
			double ribWidthTop = 0.15;
			double ribWidthBot = 0.13;
			double ribSpacing = 0.3;
			double shearThickness = 0.001;
			double unitWeight = 0.1;
			double shearStudDia = 0.019;
			double shearStudHt = 0.08;
			double shearStudFu = 400000.0;
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			int num3 = cSapModel2.PropArea.SetDeck(text, eDeckType.Filled, eShellType.Membrane, matProp, num + num2, 0);
			if (num3 == 0)
			{
				cSapModel2.PropArea.SetDeckFilled(text, num, num2, ribWidthTop, ribWidthBot, ribSpacing, shearThickness, unitWeight, shearStudDia, shearStudHt, shearStudFu);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["sectionName"] = text;
				mcpToolResult_0.Data["totalThickness"] = (num + num2) * 1000.0;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao tiet dien san Deck. Ret: " + num3;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_create_area", "Tao mot Area (San, Vach) moi qua cac nut lien ket va gan tiet dien", "{\"type\":\"object\",\"properties\":{\"nodes\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten cac nut theo thu tu chieu kim dong ho\"},\"sectionName\":{\"type\":\"string\",\"description\":\"Ten tiet dien san/vach\"}},\"required\":[\"nodes\",\"sectionName\"]}")]
	private void V9sLzdiQkUn(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
			}
			else if (jobject_0["nodes"] is JArray { Count: >=3 } jArray)
			{
				string propName = jobject_0["sectionName"].ToString();
				int count = jArray.Count;
				string[] Point = new string[count];
				for (int i = 0; i < count; i++)
				{
					Point[i] = jArray[i].ToString();
				}
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				string Name = "";
				if (cSapModel2.AreaObj.AddByPoint(count, ref Point, ref Name, propName) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao Area trong ETABS.";
				}
				else
				{
					mcpToolResult_0.Data["areaName"] = Name;
					mcpToolResult_0.Success = true;
				}
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "So luong nut phai tu 3 tro len.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_create_load_pattern", "Tao load pattern moi trong ETABS", "{\"type\":\"object\",\"properties\":{\"patternName\":{\"type\":\"string\"},\"patternType\":{\"type\":\"integer\"}},\"required\":[\"patternName\",\"patternType\"]}")]
	private void v5oLzpOFbGl(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string text = jobject_0["patternName"].ToString();
			int myType = jobject_0["patternType"].Value<int>();
			if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().LoadPatterns.Add(text, (eLoadPatternType)myType) == 0)
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["patternName"] = text;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the tao load pattern.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_delete_load_pattern", "Xoa mot Load Pattern trong ETABS", "{\"type\":\"object\",\"properties\":{\"patternName\":{\"type\":\"string\"}},\"required\":[\"patternName\"]}")]
	private void hTSLzttsFcv(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			string name = jobject_0["patternName"].ToString();
			if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().LoadPatterns.Delete(name) != 0)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the xoa load pattern.";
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

	[McpToolAttribute("etabs_assign_area_load", "Gan tai trong phan bo deu len Area (Slab)", "{\"type\":\"object\",\"properties\":{\"areaName\":{\"type\":\"string\"},\"loadPattern\":{\"type\":\"string\"},\"value\":{\"type\":\"number\"}},\"required\":[\"areaName\",\"loadPattern\",\"value\"]}")]
	private void iiILzzyTwE8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string name = jobject_0["areaName"].ToString();
				string loadPat = jobject_0["loadPattern"].ToString();
				double value = jobject_0["value"].Value<double>();
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().AreaObj.SetLoadUniform(name, loadPat, value, 10) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the gan tai trong len Area.";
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

	[McpToolAttribute("etabs_clear_all", "Xoa toan bo Frame va Area cu trong model ETABS", "{\"type\":\"object\",\"properties\":{}}")]
	private void OVMCVVW32D4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.AreaObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					cSapModel2.AreaObj.Delete(name);
				}
			}
			int NumberNames2 = 0;
			string[] MyName2 = null;
			cSapModel2.FrameObj.GetNameList(ref NumberNames2, ref MyName2);
			if (MyName2 != null)
			{
				string[] array = MyName2;
				foreach (string name2 in array)
				{
					cSapModel2.FrameObj.Delete(name2);
				}
			}
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_assign_joint_restraints", "Gan lien ket goi tua (restraints) cho nut (ngam/khop...)", "{\"type\":\"object\",\"properties\":{\"nodeName\":{\"type\":\"string\"},\"restraints\":{\"type\":\"array\",\"items\":{\"type\":\"boolean\"},\"description\":\"Mang 6 gia tri boolean: Ux, Uy, Uz, Rx, Ry, Rz\"}},\"required\":[\"nodeName\",\"restraints\"]}")]
	private void gOXCVncicj0(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string name = jobject_0["nodeName"].ToString();
				if (!(jobject_0["restraints"] is JArray { Count: 6 } jArray))
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Mang restraints phai co dung 6 gia tri boolean.";
					return;
				}
				bool[] Value = new bool[6];
				for (int i = 0; i < 6; i++)
				{
					Value[i] = jArray[i].Value<bool>();
				}
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().PointObj.SetRestraint(name, ref Value) == 0)
				{
					mcpToolResult_0.Success = true;
					return;
				}
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the gan restraints cho nut.";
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

	[McpToolAttribute("etabs_create_combination", "Tao load combo tuy chinh trong ETABS", "{\"type\":\"object\",\"properties\":{\"comboName\":{\"type\":\"string\"},\"comboType\":{\"type\":\"integer\",\"description\":\"0=Additive, 1=Envelope\"},\"loadItems\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"loadName\":{\"type\":\"string\"},\"isCombo\":{\"type\":\"boolean\"},\"factor\":{\"type\":\"number\"}},\"required\":[\"loadName\",\"isCombo\",\"factor\"]}}},\"required\":[\"comboName\",\"comboType\",\"loadItems\"]}")]
	private void y0lCVstceYo(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				string name = jobject_0["comboName"].ToString();
				int comboType = jobject_0["comboType"].Value<int>();
				JArray jArray = jobject_0["loadItems"] as JArray;
				cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				cSapModel2.RespCombo.Delete(name);
				if (cSapModel2.RespCombo.Add(name, comboType) != 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong the tao load combo.";
					return;
				}
				foreach (JToken item in jArray)
				{
					string cName = item["loadName"].ToString();
					bool flag = item["isCombo"].Value<bool>();
					double sF = item["factor"].Value<double>();
					eCNameType CNameType = (flag ? eCNameType.LoadCombo : eCNameType.LoadCase);
					cSapModel2.RespCombo.SetCaseList(name, ref CNameType, cName, sF);
				}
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

	[McpToolAttribute("etabs_run_analysis", "Chay phan tich noi luc (Run Analysis) trong ETABS", "{\"type\":\"object\",\"properties\":{}}")]
	private void h84CVHtqk0I(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				cSapModel PyGPrdvuO9o = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
				PyGPrdvuO9o.File.Save();
				Task.Run(() => PyGPrdvuO9o.Analyze.RunAnalysis()).ContinueWith((Task<int> t) =>
				{
					if (t.Result != 0)
					{
						mcpToolResult_0.Success = false;
						mcpToolResult_0.Error = "Loi khi chay phan tich noi luc.";
					}
					else
					{
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = "Chay phan tich noi luc thanh cong.";
					}
				}).Wait();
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

	[McpToolAttribute("etabs_get_frame_forces", "Lay noi luc cua mot hoac tat ca Frame (Dam, Cot) tu ket qua phan tich", "{\"type\":\"object\",\"properties\":{\"frameName\":{\"type\":\"string\",\"description\":\"De trong de lay tat ca\"},\"comboName\":{\"type\":\"string\"}},\"required\":[\"comboName\"]}")]
	private void qEdCVUd9Egy(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (!yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = errorMsg;
				return;
			}
			JToken? jToken = jobject_0["frameName"];
			object obj;
			if (jToken != null)
			{
				obj = jToken.ToString();
				if (obj != null)
				{
					goto IL_01e9;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_01e9;
			IL_01e9:
			string text = (string)obj;
			string name = jobject_0["comboName"].ToString();
			cSapModel cSapModel2 = yogvdm6y8gWpk59qsYJ.gBEm6WbVh27();
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			cSapModel2.Results.Setup.SetComboSelectedForOutput(name);
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(text))
			{
				int NumberNames = 0;
				string[] MyName = null;
				cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			else
			{
				list.Add(text);
			}
			JArray jArray = new JArray();
			int num = 200;
			int num2 = 0;
			foreach (string item2 in list)
			{
				if (num2 >= num)
				{
					break;
				}
				int NumberResults = 0;
				string[] Obj = null;
				string[] Elm = null;
				double[] ObjSta = null;
				double[] ElmSta = null;
				string[] LoadCase = null;
				string[] StepType = null;
				double[] StepNum = null;
				double[] P = null;
				double[] V = null;
				double[] V2 = null;
				double[] T = null;
				double[] M = null;
				double[] M2 = null;
				if (cSapModel2.Results.FrameForce(item2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || Obj == null)
				{
					continue;
				}
				for (int i = 0; i < NumberResults; i++)
				{
					JObject item = new JObject
					{
						["frame"] = Obj[i],
						["station"] = Math.Round(ObjSta[i], 3),
						["P"] = Math.Round(P[i], 2),
						["V2"] = Math.Round(V[i], 2),
						["M3"] = Math.Round(M2[i], 2)
					};
					jArray.Add(item);
					num2++;
					if (num2 >= num)
					{
						break;
					}
				}
			}
			mcpToolResult_0.Data["forces"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("etabs_set_model_locked", "Khoa hoac mo khoa model ETABS", "{\"type\":\"object\",\"properties\":{\"locked\":{\"type\":\"boolean\"}},\"required\":[\"locked\"]}")]
	private void GyqCVLRvJJ7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			EtabsReportConnector yogvdm6y8gWpk59qsYJ = new EtabsReportConnector();
			if (yogvdm6y8gWpk59qsYJ.Connect(out var errorMsg))
			{
				bool modelIsLocked = jobject_0["locked"].Value<bool>();
				if (yogvdm6y8gWpk59qsYJ.gBEm6WbVh27().SetModelIsLocked(modelIsLocked) == 0)
				{
					mcpToolResult_0.Success = true;
					return;
				}
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Khong the thay doi trang thai khoa model.";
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

	internal static bool AAFElowgiHZUSAWFYpBM()
	{
		return UAeQNewgCZQr8mtJltn5 == null;
	}
}
