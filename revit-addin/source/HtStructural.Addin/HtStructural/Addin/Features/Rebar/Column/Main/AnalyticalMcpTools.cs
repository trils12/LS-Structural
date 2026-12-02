using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class AnalyticalMcpTools
{
	public class RBejLlPrU8sCIMYx5Bbk
	{
		public XYZ P;

		public List<Ddf2eyPrLf9FBNwlHTa5> Edges = new List<Ddf2eyPrLf9FBNwlHTa5>();

		private static object PMottI0QM0KjdtgyGLx5;

		internal static bool OiMYSA0Q9ucEEQIkTxfY()
		{
			return PMottI0QM0KjdtgyGLx5 == null;
		}
	}

	public class Ddf2eyPrLf9FBNwlHTa5
	{
		public RBejLlPrU8sCIMYx5Bbk p1uPrCj5sZo;

		public RBejLlPrU8sCIMYx5Bbk End;

		public double Angle;

		public Ddf2eyPrLf9FBNwlHTa5 fmdPriNN5c5;

		public object maAPreBOVAE;

		public bool YKaPrlyFyp5;

		internal static object uEZf7b0QmYmkMmjW91J1;

		internal static bool XAc09q0QjaaFfphF7Tx0()
		{
			return uEZf7b0QmYmkMmjW91J1 == null;
		}
	}

	private static object OOfTP6wqKpluVhhF9Z2M;

	[McpToolAttribute("revit_create_analytical_member", "Tao Analytical Member (So do tinh Cot/Dam) bang 2 diem start va end", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"start_z\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"}},\"required\":[\"start_x\",\"start_y\",\"start_z\",\"end_x\",\"end_y\",\"end_z\"]}", RequiresTransaction = true)]
	public static void wKgLtNlIJpU(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["start_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_z"].Value<double>()));
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>()));
			if (!xYZ.IsAlmostEqualTo(xYZ2))
			{
				Line curve = Line.CreateBound(xYZ, xYZ2);
				AnalyticalMember analyticalMember = AnalyticalMember.Create(document_0, curve);
				mcpToolResult_0.Data["id"] = analyticalMember.Id.Value;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Hai diem trung nhau, khong the tao Analytical Member.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Analytical Member: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_analytical_panel", "Tao Analytical Panel (So do tinh San/Vach) bang danh sach toa do Polygon", "{\"type\":\"object\",\"properties\":{\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}}},\"required\":[\"points\"]}", RequiresTransaction = true)]
	public static void F73LtccCN3X(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(jobject_0["points"] is JArray { Count: >=3 } jArray))
			{
				mcpToolResult_0.Error = "Phai co it nhat 3 diem de tao Analytical Panel.";
				return;
			}
			List<XYZ> list = new List<XYZ>();
			foreach (JToken item in jArray)
			{
				XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(item["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item["z"].Value<double>()));
				if (list.Count == 0 || !list.Last().IsAlmostEqualTo(xYZ))
				{
					list.Add(xYZ);
				}
			}
			if (list.Count > 1 && list.First().IsAlmostEqualTo(list.Last()))
			{
				list.RemoveAt(list.Count - 1);
			}
			if (list.Count >= 3)
			{
				List<Curve> list2 = new List<Curve>();
				for (int i = 0; i < list.Count; i++)
				{
					XYZ endpoint = list[i];
					XYZ endpoint2 = list[(i + 1) % list.Count];
					list2.Add(Line.CreateBound(endpoint, endpoint2));
				}
				CurveLoop curveLoop = CurveLoop.Create(list2);
				AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(document_0, curveLoop);
				mcpToolResult_0.Data["id"] = analyticalPanel.Id.Value;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong du so diem hop le de tao Panel (can it nhat 3 diem khong trung nhau).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Analytical Panel: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_edit_analytical_member", "Thay doi duong cong (Curve) cua Analytical Member hien co", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"start_z\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"}},\"required\":[\"elementId\",\"start_x\",\"start_y\",\"start_z\",\"end_x\",\"end_y\",\"end_z\"]}", RequiresTransaction = true)]
	public static void h0cLtTLJbio(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			if (!(document_0.GetElement(new ElementId(num)) is AnalyticalMember analyticalMember))
			{
				mcpToolResult_0.Error = "Khong tim thay Analytical Member.";
				return;
			}
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["start_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_z"].Value<double>()));
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>()));
			if (!xYZ.IsAlmostEqualTo(xYZ2))
			{
				analyticalMember.SetCurve(Line.CreateBound(xYZ, xYZ2));
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Cap nhat Curve thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "Hai diem trung nhau.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi edit Analytical Member: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_analytical_structural_role", "Chinh sua vai tro ket cau (Structural Role) cua Member hoac Panel", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"role\":{\"type\":\"string\",\"enum\":[\"Column\",\"Beam\",\"Member\",\"Wall\",\"Floor\",\"Panel\"]}},\"required\":[\"elementId\",\"role\"]}", RequiresTransaction = true)]
	public static void KUjLt3tVmRd(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			Element element = document_0.GetElement(new ElementId(num));
			string text = jobject_0["role"].Value<string>();
			if (!(element is AnalyticalMember analyticalMember))
			{
				if (!(element is AnalyticalPanel analyticalPanel))
				{
					mcpToolResult_0.Error = "Element khong phai la Analytical Member hay Panel.";
					return;
				}
				switch (text)
				{
				case "Floor":
					analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
					break;
				case "Wall":
					analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRoleWall;
					break;
				case "Panel":
					analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRolePanel;
					break;
				default:
					mcpToolResult_0.Error = "Role khong hop le cho Panel.";
					return;
				}
			}
			else
			{
				switch (text)
				{
				case "Column":
					analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleColumn;
					break;
				case "Beam":
					analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
					break;
				default:
					mcpToolResult_0.Error = "Role khong hop le cho Member.";
					return;
				case "Member":
					analyticalMember.StructuralRole = AnalyticalStructuralRole.StructuralRoleMember;
					break;
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = "Da set Structural Role thanh " + text + ".";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set Structural Role: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_edit_analytical_panel", "Thay doi duong bao (Boundary) cua Analytical Panel hien co", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"points\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"}}}}},\"required\":[\"elementId\",\"points\"]}", RequiresTransaction = true)]
	public static void K8FLtZnsgV1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			if (document_0.GetElement(new ElementId(num)) is AnalyticalPanel analyticalPanel)
			{
				if (!(jobject_0["points"] is JArray { Count: >=3 } jArray))
				{
					mcpToolResult_0.Error = "Phai co it nhat 3 diem.";
					return;
				}
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item in jArray)
				{
					XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(item["x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item["y"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(item["z"].Value<double>()));
					if (list.Count == 0 || !list.Last().IsAlmostEqualTo(xYZ))
					{
						list.Add(xYZ);
					}
				}
				if (list.Count > 1 && list.First().IsAlmostEqualTo(list.Last()))
				{
					list.RemoveAt(list.Count - 1);
				}
				if (list.Count >= 3)
				{
					List<Curve> list2 = new List<Curve>();
					for (int i = 0; i < list.Count; i++)
					{
						XYZ endpoint = list[i];
						XYZ endpoint2 = list[(i + 1) % list.Count];
						list2.Add(Line.CreateBound(endpoint, endpoint2));
					}
					CurveLoop outerContour = CurveLoop.Create(list2);
					analyticalPanel.SetOuterContour(outerContour);
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["message"] = "Cap nhat Boundary thanh cong.";
				}
				else
				{
					mcpToolResult_0.Error = "Khong du so diem hop le.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Analytical Panel.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi edit Analytical Panel: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_align_analytical_panel_to_members", "Dieu chinh bien Analytical Panel (San/Vach) bat diem vao Analytical Member (Dam/Cot) gan nhat.", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"tolerance\":{\"type\":\"number\",\"description\":\"Khoang cach bat diem toi da (mm)\"}},\"required\":[\"elementId\"]}", RequiresTransaction = true, WebScriptName = "align_analytical_panel.js")]
	public static void QCFLtPd5SE1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			double num2 = McpUnitHelper.oMPLKCxaIFv((jobject_0["tolerance"] != null) ? jobject_0["tolerance"].Value<double>() : 500.0);
			if (!(document_0.GetElement(new ElementId(num)) is AnalyticalPanel analyticalPanel))
			{
				mcpToolResult_0.Error = "Khong tim thay Analytical Panel.";
				return;
			}
			CurveLoop outerContour = analyticalPanel.GetOuterContour();
			if (outerContour != null)
			{
				List<AnalyticalMember> list = new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
				List<Line> list2 = new List<Line>();
				foreach (AnalyticalMember item2 in list)
				{
					if (item2.GetCurve() is Line item)
					{
						list2.Add(item);
					}
				}
				List<XYZ> list3 = new List<XYZ>();
				foreach (Curve item3 in outerContour)
				{
					XYZ endPoint = item3.GetEndPoint(0);
					XYZ xYZ = endPoint;
					double num3 = num2;
					foreach (Line item4 in list2)
					{
						for (int i = 0; i < 2; i++)
						{
							XYZ endPoint2 = item4.GetEndPoint(i);
							double num4 = endPoint.DistanceTo(endPoint2);
							if (!(num4 >= num3))
							{
								num3 = num4;
								xYZ = endPoint2;
							}
						}
					}
					if (xYZ.IsAlmostEqualTo(endPoint))
					{
						foreach (Line item5 in list2)
						{
							IntersectionResult intersectionResult = item5.Project(endPoint);
							if (intersectionResult != null)
							{
								double distance = intersectionResult.Distance;
								if (distance < num3)
								{
									num3 = distance;
									xYZ = intersectionResult.XYZPoint;
								}
							}
						}
					}
					list3.Add(xYZ);
				}
				List<XYZ> list4 = new List<XYZ>();
				foreach (XYZ item6 in list3)
				{
					if (list4.Count == 0 || !list4.Last().IsAlmostEqualTo(item6))
					{
						list4.Add(item6);
					}
				}
				if (list4.Count > 1 && list4.First().IsAlmostEqualTo(list4.Last()))
				{
					list4.RemoveAt(list4.Count - 1);
				}
				if (list4.Count >= 3)
				{
					List<Curve> list5 = new List<Curve>();
					for (int j = 0; j < list4.Count; j++)
					{
						XYZ endpoint = list4[j];
						XYZ endpoint2 = list4[(j + 1) % list4.Count];
						list5.Add(Line.CreateBound(endpoint, endpoint2));
					}
					CurveLoop outerContour2 = CurveLoop.Create(list5);
					analyticalPanel.SetOuterContour(outerContour2);
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["message"] = "Align Analytical Panel thanh cong.";
				}
				else
				{
					mcpToolResult_0.Error = "Sau khi snap, panel khong du 3 diem hop le (bi suy bien).";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong the lay bien cua Panel.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi align Analytical Panel: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_analytical_panel_from_nodes", "Tao Analytical Panel bang danh sach ID cua cac Analytical Nodes. Ho tro gan do day (mm), vat lieu va Structural Role.", "{\"type\":\"object\",\"properties\":{\"nodeIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"thickness\":{\"type\":\"number\"},\"materialName\":{\"type\":\"string\"},\"role\":{\"type\":\"string\",\"enum\":[\"Wall\",\"Floor\",\"Panel\"]},\"analyzeAs\":{\"type\":\"string\",\"enum\":[\"Gravity\",\"Lateral\",\"GravityAndLateral\"]}},\"required\":[\"nodeIds\"]}", RequiresTransaction = true, WebScriptName = "create_panel_from_nodes.js")]
	public static void gaPLtRjBq7p(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0["nodeIds"] is JArray { Count: >=3 } jArray)
			{
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item in jArray)
				{
					int num = item.Value<int>();
					Element element = document_0.GetElement(new ElementId(num));
					if (element == null)
					{
						continue;
					}
					XYZ nKTPrv4gb4N = null;
					if (element.Location is LocationPoint locationPoint)
					{
						nKTPrv4gb4N = locationPoint.Point;
					}
					else
					{
						BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							nKTPrv4gb4N = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						}
					}
					if (nKTPrv4gb4N != null && (list.Count == 0 || !list.Any((XYZ v) => v.IsAlmostEqualTo(nKTPrv4gb4N))))
					{
						list.Add(nKTPrv4gb4N);
					}
				}
				if (list.Count >= 3)
				{
					XYZ cBTPrRh1rJc = XYZ.Zero;
					foreach (XYZ item2 in list)
					{
						cBTPrRh1rJc += item2;
					}
					cBTPrRh1rJc /= (double)list.Count;
					XYZ xYZ = list[1] - list[0];
					XYZ xYZ2 = XYZ.Zero;
					for (int num2 = 2; num2 < list.Count; num2++)
					{
						XYZ source = list[num2] - list[0];
						xYZ2 = xYZ.CrossProduct(source);
						if (!xYZ2.IsAlmostEqualTo(XYZ.Zero))
						{
							xYZ2 = xYZ2.Normalize();
							break;
						}
					}
					if (!xYZ2.IsAlmostEqualTo(XYZ.Zero))
					{
						XYZ OviPrJwEtvU = xYZ.Normalize();
						XYZ wsIPrDXvUoy = xYZ2.CrossProduct(OviPrJwEtvU).Normalize();
						for (int num3 = 0; num3 < list.Count; num3++)
						{
							double num4 = (list[num3] - cBTPrRh1rJc).DotProduct(xYZ2);
							list[num3] -= num4 * xYZ2;
						}
						list = list.OrderBy((XYZ pt) =>
						{
							XYZ xYZ3 = pt - cBTPrRh1rJc;
							return Math.Atan2(x: xYZ3.DotProduct(OviPrJwEtvU), y: xYZ3.DotProduct(wsIPrDXvUoy));
						}).ToList();
						List<Curve> list2 = new List<Curve>();
						for (int num5 = 0; num5 < list.Count; num5++)
						{
							XYZ endpoint = list[num5];
							XYZ endpoint2 = list[(num5 + 1) % list.Count];
							list2.Add(Line.CreateBound(endpoint, endpoint2));
						}
						CurveLoop curveLoop = CurveLoop.Create(list2);
						AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(document_0, curveLoop);
						if (jobject_0["thickness"] != null)
						{
							double double_ = jobject_0["thickness"].Value<double>();
							analyticalPanel.Thickness = McpUnitHelper.oMPLKCxaIFv(double_);
						}
						if (jobject_0["materialName"] != null)
						{
							string GMDPrGorJIx = jobject_0["materialName"].Value<string>();
							Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(GMDPrGorJIx, StringComparison.OrdinalIgnoreCase));
							if (material != null)
							{
								analyticalPanel.MaterialId = material.Id;
							}
						}
						if (jobject_0["role"] != null)
						{
							switch (jobject_0["role"].Value<string>())
							{
							case "Wall":
								analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRoleWall;
								break;
							case "Panel":
								analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRolePanel;
								break;
							case "Floor":
								analyticalPanel.StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
								break;
							}
						}
						if (jobject_0["analyzeAs"] != null)
						{
							switch (jobject_0["analyzeAs"].Value<string>())
							{
							case "Lateral":
								analyticalPanel.AnalyzeAs = AnalyzeAs.Lateral;
								break;
							case "GravityAndLateral":
								analyticalPanel.AnalyzeAs = AnalyzeAs.GravityLateral;
								break;
							case "Gravity":
								analyticalPanel.AnalyzeAs = AnalyzeAs.Gravity;
								break;
							}
						}
						mcpToolResult_0.Data["id"] = analyticalPanel.Id.Value;
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data["message"] = "Tao Analytical Panel thanh cong.";
					}
					else
					{
						mcpToolResult_0.Error = "Tat ca cac diem deu thang hang, khong the tao Panel.";
					}
				}
				else
				{
					mcpToolResult_0.Error = "Khong du so diem hop le (can it nhat 3 nodes co toa do rieng biet).";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Phai co it nhat 3 nodeIds.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Analytical Panel: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_cleanup_duplicate_analytical_models", "Quet toan bo mo hinh va xoa cac Analytical Member hoac Panel bi trung lap tai cung 1 vi tri.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = true, WebScriptName = "cleanup_duplicate_analytical_models.js")]
	public static void U7jLtJipn8r(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			List<ElementId> list = new List<ElementId>();
			List<AnalyticalMember> list2 = new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			List<AnalyticalMember> list3 = new List<AnalyticalMember>();
			foreach (AnalyticalMember item in list2)
			{
				if (!(item.GetCurve() is Line line))
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				bool flag = false;
				foreach (AnalyticalMember item2 in list3)
				{
					if (item2.StructuralRole == item.StructuralRole && item2.GetCurve() is Line line2)
					{
						XYZ endPoint3 = line2.GetEndPoint(0);
						XYZ endPoint4 = line2.GetEndPoint(1);
						if ((endPoint.IsAlmostEqualTo(endPoint3) && endPoint2.IsAlmostEqualTo(endPoint4)) || (endPoint.IsAlmostEqualTo(endPoint4) && endPoint2.IsAlmostEqualTo(endPoint3)))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					list.Add(item.Id);
					num++;
				}
				else
				{
					list3.Add(item);
				}
			}
			List<AnalyticalPanel> list4 = new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>().ToList();
			List<AnalyticalPanel> list5 = new List<AnalyticalPanel>();
			foreach (AnalyticalPanel item3 in list4)
			{
				CurveLoop outerContour = item3.GetOuterContour();
				if (outerContour == null)
				{
					continue;
				}
				List<XYZ> list6 = new List<XYZ>();
				foreach (Curve item4 in outerContour)
				{
					list6.Add(item4.GetEndPoint(0));
				}
				bool flag2 = false;
				foreach (AnalyticalPanel item5 in list5)
				{
					if (item5.StructuralRole != item3.StructuralRole)
					{
						continue;
					}
					CurveLoop outerContour2 = item5.GetOuterContour();
					if (outerContour2 == null)
					{
						continue;
					}
					List<XYZ> list7 = new List<XYZ>();
					foreach (Curve item6 in outerContour2)
					{
						list7.Add(item6.GetEndPoint(0));
					}
					if (list6.Count != list7.Count)
					{
						continue;
					}
					bool flag3 = true;
					foreach (XYZ f9pPrw1QCsd in list6)
					{
						if (!list7.Any((XYZ u) => u.IsAlmostEqualTo(f9pPrw1QCsd)))
						{
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					list.Add(item3.Id);
					num2++;
				}
				else
				{
					list5.Add(item3);
				}
			}
			if (list.Count > 0)
			{
				document_0.Delete(list);
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = $"Da xoa {num} Analytical Members va {num2} Analytical Panels trung lap.";
			mcpToolResult_0.Data["deletedMembers"] = num;
			mcpToolResult_0.Data["deletedPanels"] = num2;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa Analytical Models trung lap: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_auto_connect_analytical_nodes_internal", "Quet toan bo mo hinh, tim cac nut (nodes) cua Analytical Member nam trong vung tolerance (mac dinh 100mm) nhung chua lien ket, va tu dong bat diem chung vao nhau.", "{\"type\":\"object\",\"properties\":{\"tolerance\":{\"type\":\"number\",\"description\":\"Khoang cach bat diem toi da (mm)\"}}}", RequiresTransaction = true, WebScriptName = "auto_connect_analytical_nodes.js")]
	public static void liZLtD3UNBV(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			double num = McpUnitHelper.oMPLKCxaIFv((jobject_0["tolerance"] == null) ? 100.0 : jobject_0["tolerance"].Value<double>());
			List<AnalyticalMember> list = new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			Dictionary<ElementId, XYZ[]> dictionary = new Dictionary<ElementId, XYZ[]>();
			List<Tuple<AnalyticalMember, int, XYZ>> list2 = new List<Tuple<AnalyticalMember, int, XYZ>>();
			foreach (AnalyticalMember item2 in list)
			{
				if (item2.GetCurve() is Line line)
				{
					list2.Add(new Tuple<AnalyticalMember, int, XYZ>(item2, 0, line.GetEndPoint(0)));
					list2.Add(new Tuple<AnalyticalMember, int, XYZ>(item2, 1, line.GetEndPoint(1)));
					dictionary[item2.Id] = new XYZ[2]
					{
						line.GetEndPoint(0),
						line.GetEndPoint(1)
					};
				}
			}
			List<List<Tuple<AnalyticalMember, int, XYZ>>> list3 = new List<List<Tuple<AnalyticalMember, int, XYZ>>>();
			foreach (Tuple<AnalyticalMember, int, XYZ> item3 in list2)
			{
				bool flag = false;
				foreach (List<Tuple<AnalyticalMember, int, XYZ>> item4 in list3)
				{
					if (!(item4[0].Item3.DistanceTo(item3.Item3) > num))
					{
						item4.Add(item3);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list3.Add(new List<Tuple<AnalyticalMember, int, XYZ>> { item3 });
				}
			}
			int num2 = 0;
			int num3 = 0;
			foreach (List<Tuple<AnalyticalMember, int, XYZ>> item5 in list3)
			{
				if (item5.Count <= 1)
				{
					continue;
				}
				bool flag2 = true;
				XYZ item = item5[0].Item3;
				for (int i = 1; i < item5.Count; i++)
				{
					if (!item5[i].Item3.IsAlmostEqualTo(item))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				num2++;
				XYZ xYZ = XYZ.Zero;
				Tuple<AnalyticalMember, int, XYZ> tuple = item5.FirstOrDefault((Tuple<AnalyticalMember, int, XYZ> n) => n.Item1.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn);
				if (tuple != null)
				{
					xYZ = tuple.Item3;
				}
				else
				{
					foreach (Tuple<AnalyticalMember, int, XYZ> item6 in item5)
					{
						xYZ += item6.Item3;
					}
					xYZ /= (double)item5.Count;
				}
				foreach (Tuple<AnalyticalMember, int, XYZ> item7 in item5)
				{
					dictionary[item7.Item1.Id][item7.Item2] = xYZ;
				}
			}
			foreach (AnalyticalMember item8 in list)
			{
				if (dictionary.ContainsKey(item8.Id))
				{
					XYZ xYZ2 = dictionary[item8.Id][0];
					XYZ xYZ3 = dictionary[item8.Id][1];
					if (!xYZ2.IsAlmostEqualTo(xYZ3) && item8.GetCurve() is Line line2 && (!line2.GetEndPoint(0).IsAlmostEqualTo(xYZ2) || !line2.GetEndPoint(1).IsAlmostEqualTo(xYZ3)))
					{
						item8.SetCurve(Line.CreateBound(xYZ2, xYZ3));
						num3++;
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = $"Phat hien {num2} vi tri roi rac. Da tu dong ket noi {num3} Analytical Members vao nhau.";
			mcpToolResult_0.Data["warningsCount"] = num2;
			mcpToolResult_0.Data["membersModified"] = num3;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi auto connect nodes: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_auto_extend_trim_analytical_members_internal", "Quet toan bo mo hinh de Extend hoac Trim cac dau mien phi (free endpoints) cua Analytical Member doc theo truc cua no de dam vao/lien ket voi thanh giao ngag nhat trong khoang tolerance.", "{\"type\":\"object\",\"properties\":{\"tolerance\":{\"type\":\"number\",\"description\":\"Khoang cach Extend/Trim toi da (mm)\"}}}", RequiresTransaction = true, WebScriptName = "auto_extend_trim_analytical_members.js")]
	public static void SiBLtb6Ae0d(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			double num = McpUnitHelper.oMPLKCxaIFv((jobject_0["tolerance"] == null) ? 100.0 : jobject_0["tolerance"].Value<double>());
			double num2 = McpUnitHelper.oMPLKCxaIFv(10.0);
			List<AnalyticalMember> list = new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			List<Tuple<AnalyticalMember, Line, XYZ, XYZ>> list2 = new List<Tuple<AnalyticalMember, Line, XYZ, XYZ>>();
			List<Tuple<AnalyticalMember, XYZ>> list3 = new List<Tuple<AnalyticalMember, XYZ>>();
			foreach (AnalyticalMember item5 in list)
			{
				if (item5.GetCurve() is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					list2.Add(new Tuple<AnalyticalMember, Line, XYZ, XYZ>(item5, line, endPoint, endPoint2));
					list3.Add(new Tuple<AnalyticalMember, XYZ>(item5, endPoint));
					list3.Add(new Tuple<AnalyticalMember, XYZ>(item5, endPoint2));
				}
			}
			Dictionary<ElementId, XYZ[]> dictionary = new Dictionary<ElementId, XYZ[]>();
			foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item6 in list2)
			{
				dictionary[item6.Item1.Id] = new XYZ[2] { item6.Item3, item6.Item4 };
			}
			int num3 = 0;
			foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item7 in list2)
			{
				AnalyticalMember item = item7.Item1;
				Line item2 = item7.Item2;
				XYZ[] array = new XYZ[2] { item7.Item3, item7.Item4 };
				for (int i = 0; i < 2; i++)
				{
					XYZ xYZ = array[i];
					bool flag = true;
					foreach (Tuple<AnalyticalMember, XYZ> item8 in list3)
					{
						if (item8.Item1.Id != item.Id && !(item8.Item2.DistanceTo(xYZ) >= 1E-05))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
					XYZ xYZ2 = null;
					double num4 = double.MaxValue;
					foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item9 in list2)
					{
						AnalyticalMember item3 = item9.Item1;
						if (item.Id == item3.Id)
						{
							continue;
						}
						Line item4 = item9.Item2;
						if (!DoTLtvJHpHX(item2, item4, out var xyz_, out var xyz_2) || !(xyz_.DistanceTo(xyz_2) <= num2))
						{
							continue;
						}
						XYZ endPoint3 = item4.GetEndPoint(0);
						XYZ endPoint4 = item4.GetEndPoint(1);
						if ((xyz_2 - endPoint3).DotProduct(xyz_2 - endPoint4) <= 1E-05)
						{
							double num5 = xYZ.DistanceTo(xyz_2);
							if (num5 > 1E-05 && num5 <= num && num5 < num4)
							{
								num4 = num5;
								xYZ2 = xyz_2;
							}
						}
					}
					if (xYZ2 != null)
					{
						dictionary[item.Id][i] = xYZ2;
					}
				}
			}
			foreach (AnalyticalMember item10 in list)
			{
				if (dictionary.ContainsKey(item10.Id))
				{
					XYZ xYZ3 = dictionary[item10.Id][0];
					XYZ xYZ4 = dictionary[item10.Id][1];
					if (!xYZ3.IsAlmostEqualTo(xYZ4) && item10.GetCurve() is Line line2 && (!line2.GetEndPoint(0).IsAlmostEqualTo(xYZ3) || !line2.GetEndPoint(1).IsAlmostEqualTo(xYZ4)))
					{
						item10.SetCurve(Line.CreateBound(xYZ3, xYZ4));
						num3++;
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = $"Da Auto Extend/Trim thanh cong {num3} diem dau mut (nodes) vao cac dầm/cột giao thoa.";
			mcpToolResult_0.Data["modifiedCount"] = num3;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Extend/Trim nodes: " + ex.Message;
		}
	}

	private static bool DoTLtvJHpHX(object object_1, object object_2, out XYZ xyz_0, out XYZ xyz_1)
	{
		XYZ endPoint = ((Curve)object_1).GetEndPoint(0);
		XYZ direction = ((Line)object_1).Direction;
		XYZ endPoint2 = ((Curve)object_2).GetEndPoint(0);
		XYZ direction2 = ((Line)object_2).Direction;
		XYZ source = endPoint - endPoint2;
		double num = direction.DotProduct(direction);
		double num2 = direction.DotProduct(direction2);
		double num3 = direction2.DotProduct(direction2);
		double num4 = direction.DotProduct(source);
		double num5 = direction2.DotProduct(source);
		double num6 = num * num3 - num2 * num2;
		if (Math.Abs(num6) >= 1E-09)
		{
			double num7 = (num2 * num5 - num3 * num4) / num6;
			double num8 = (num * num5 - num2 * num4) / num6;
			xyz_0 = endPoint + num7 * direction;
			xyz_1 = endPoint2 + num8 * direction2;
			return true;
		}
		xyz_0 = XYZ.Zero;
		xyz_1 = XYZ.Zero;
		return false;
	}

	[McpToolAttribute("revit_auto_divide_analytical_panels_internal", "Quet toan mo hinh de chia Sàn/Vách (Analytical Panel) thanh cac o nho dua tren su giao cat voi cac dầm/cột (Analytical Member) giong tinh nang Auto Mesh/Divide Shell cua ETABS.", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId cua Analytical Panel va Analytical Member (tuy chon, neu trong se lay Selection)\"}}}", RequiresTransaction = true, WebScriptName = "auto_divide_analytical_panels.js")]
	public static void VDdLtBwb1a4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ICollection<ElementId> collection = new List<ElementId>();
			if (!(jobject_0?["element_ids"] is JArray { Count: >0 } jArray))
			{
				if (uiapplication_0?.ActiveUIDocument?.Selection != null)
				{
					collection = uiapplication_0.ActiveUIDocument.Selection.GetElementIds();
				}
			}
			else
			{
				foreach (JToken item2 in jArray)
				{
					collection.Add(ElementIdCompat.KSInAEUoaV8(item2.Value<int>()));
				}
			}
			if (collection.Count != 0)
			{
				List<AnalyticalMember> list = collection.Select((ElementId id) => document_0.GetElement(id)).OfType<AnalyticalMember>().ToList();
				List<AnalyticalPanel> list2 = collection.Select((ElementId id) => document_0.GetElement(id)).OfType<AnalyticalPanel>().ToList();
				if (list2.Count == 0)
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Khong tim thay Analytical Panel (San/Vach) nao trong tap hop duoc chon.";
					return;
				}
				int num = 0;
				int num2 = 0;
				List<ElementId> list3 = new List<ElementId>();
				List<string> list4 = new List<string>();
				foreach (AnalyticalPanel item3 in list2)
				{
					CurveLoop outerContour = item3.GetOuterContour();
					if (outerContour == null)
					{
						continue;
					}
					XYZ endPoint = outerContour.First().GetEndPoint(0);
					XYZ xYZ = (outerContour.First().GetEndPoint(1) - endPoint).Normalize();
					XYZ xYZ2 = XYZ.Zero;
					foreach (Curve item4 in outerContour)
					{
						XYZ source = (item4.GetEndPoint(1) - item4.GetEndPoint(0)).Normalize();
						XYZ xYZ3 = xYZ.CrossProduct(source);
						if (!(xYZ3.GetLength() <= 1E-05))
						{
							xYZ2 = xYZ3.Normalize();
							break;
						}
					}
					if (xYZ2.IsAlmostEqualTo(XYZ.Zero))
					{
						continue;
					}
					XYZ basisY = xYZ2.CrossProduct(xYZ).Normalize();
					Transform identity = Transform.Identity;
					identity.Origin = endPoint;
					identity.BasisX = xYZ;
					identity.BasisY = basisY;
					identity.BasisZ = xYZ2;
					Transform transform = identity;
					identity = transform.Inverse;
					List<Line> list5 = new List<Line>();
					List<XYZ> list6 = new List<XYZ>();
					foreach (Curve item5 in outerContour)
					{
						if (item5 is Line line)
						{
							XYZ xYZ4 = identity.OfPoint(line.GetEndPoint(0));
							XYZ xYZ5 = identity.OfPoint(line.GetEndPoint(1));
							xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
							xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, 0.0);
							list5.Add(Line.CreateBound(xYZ4, xYZ5));
							list6.Add(xYZ4);
						}
					}
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item3).get_BoundingBox((View)null);
					double num3 = McpUnitHelper.oMPLKCxaIFv(1000.0);
					double num4 = McpUnitHelper.oMPLKCxaIFv(1000.0);
					foreach (AnalyticalMember item6 in list)
					{
						if (!(item6.GetCurve() is Line line2))
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item6).get_BoundingBox((View)null);
						if (boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X + num3 || boundingBoxXYZ.Max.X < boundingBoxXYZ2.Min.X - num3 || boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y + num3 || boundingBoxXYZ.Max.Y < boundingBoxXYZ2.Min.Y - num3 || boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z + num3 || boundingBoxXYZ.Max.Z < boundingBoxXYZ2.Min.Z - num3)
						{
							continue;
						}
						XYZ xYZ6 = identity.OfPoint(line2.GetEndPoint(0));
						XYZ xYZ7 = identity.OfPoint(line2.GetEndPoint(1));
						if (Math.Abs(xYZ6.Z) < num4 && Math.Abs(xYZ7.Z) < num4)
						{
							xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, 0.0);
							xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, 0.0);
							if (xYZ6.DistanceTo(xYZ7) > 0.0001)
							{
								list5.Add(Line.CreateBound(xYZ6, xYZ7));
							}
						}
					}
					List<Line> list7 = new List<Line>();
					for (int num5 = 0; num5 < list5.Count; num5++)
					{
						Line L1 = list5[num5];
						List<XYZ> list8 = new List<XYZ>
						{
							L1.GetEndPoint(0),
							L1.GetEndPoint(1)
						};
						for (int num6 = 0; num6 < list5.Count; num6++)
						{
							if (num5 == num6)
							{
								continue;
							}
							Line line3 = list5[num6];
							XYZ endPoint2 = L1.GetEndPoint(0);
							XYZ endPoint3 = L1.GetEndPoint(1);
							XYZ endPoint4 = line3.GetEndPoint(0);
							XYZ endPoint5 = line3.GetEndPoint(1);
							double num7 = (endPoint2.X - endPoint3.X) * (endPoint4.Y - endPoint5.Y) - (endPoint2.Y - endPoint3.Y) * (endPoint4.X - endPoint5.X);
							if (Math.Abs(num7) > 1E-09)
							{
								double num8 = ((endPoint2.X - endPoint4.X) * (endPoint4.Y - endPoint5.Y) - (endPoint2.Y - endPoint4.Y) * (endPoint4.X - endPoint5.X)) / num7;
								XYZ xYZ8 = new XYZ(endPoint2.X + num8 * (endPoint3.X - endPoint2.X), endPoint2.Y + num8 * (endPoint3.Y - endPoint2.Y), 0.0);
								if (AKmLtGvELhd(xYZ8, L1) && AKmLtGvELhd(xYZ8, line3))
								{
									list8.Add(xYZ8);
								}
							}
							else if (pTKLthvRE54(endPoint4, L1) < 0.0001)
							{
								if (AKmLtGvELhd(endPoint4, L1))
								{
									list8.Add(endPoint4);
								}
								if (AKmLtGvELhd(endPoint5, L1))
								{
									list8.Add(endPoint5);
								}
							}
						}
						list8 = list8.OrderBy((XYZ pt) => pt.DistanceTo(L1.GetEndPoint(0))).ToList();
						List<XYZ> list9 = new List<XYZ>();
						foreach (XYZ TnZPrNP8MId in list8)
						{
							if (!list9.Any((XYZ cp) => cp.DistanceTo(TnZPrNP8MId) < 0.005))
							{
								list9.Add(TnZPrNP8MId);
							}
						}
						for (int num9 = 0; num9 < list9.Count - 1; num9++)
						{
							if (list9[num9].DistanceTo(list9[num9 + 1]) > 0.005)
							{
								list7.Add(Line.CreateBound(list9[num9], list9[num9 + 1]));
							}
						}
					}
					List<Line> list10 = new List<Line>();
					foreach (Line item7 in list7)
					{
						XYZ endPoint6 = item7.GetEndPoint(0);
						XYZ endPoint7 = item7.GetEndPoint(1);
						bool flag = false;
						foreach (Line item8 in list10)
						{
							XYZ endPoint8 = item8.GetEndPoint(0);
							XYZ endPoint9 = item8.GetEndPoint(1);
							if ((!(endPoint6.DistanceTo(endPoint8) >= 0.005) && endPoint7.DistanceTo(endPoint9) < 0.005) || (endPoint6.DistanceTo(endPoint9) < 0.005 && !(endPoint7.DistanceTo(endPoint8) >= 0.005)))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list10.Add(item7);
						}
					}
					List<RBejLlPrU8sCIMYx5Bbk> list11 = new List<RBejLlPrU8sCIMYx5Bbk>();
					foreach (Line item9 in list10)
					{
						XYZ EpkPr3QIsw8 = item9.GetEndPoint(0);
						XYZ vcpPrZOsmAl = item9.GetEndPoint(1);
						RBejLlPrU8sCIMYx5Bbk rBejLlPrU8sCIMYx5Bbk = list11.FirstOrDefault((RBejLlPrU8sCIMYx5Bbk n) => n.P.DistanceTo(EpkPr3QIsw8) < 0.005);
						if (rBejLlPrU8sCIMYx5Bbk == null)
						{
							rBejLlPrU8sCIMYx5Bbk = new RBejLlPrU8sCIMYx5Bbk
							{
								P = EpkPr3QIsw8
							};
							list11.Add(rBejLlPrU8sCIMYx5Bbk);
						}
						RBejLlPrU8sCIMYx5Bbk rBejLlPrU8sCIMYx5Bbk2 = list11.FirstOrDefault((RBejLlPrU8sCIMYx5Bbk n) => n.P.DistanceTo(vcpPrZOsmAl) < 0.005);
						if (rBejLlPrU8sCIMYx5Bbk2 == null)
						{
							rBejLlPrU8sCIMYx5Bbk2 = new RBejLlPrU8sCIMYx5Bbk
							{
								P = vcpPrZOsmAl
							};
							list11.Add(rBejLlPrU8sCIMYx5Bbk2);
						}
						Ddf2eyPrLf9FBNwlHTa5 ddf2eyPrLf9FBNwlHTa = new Ddf2eyPrLf9FBNwlHTa5
						{
							p1uPrCj5sZo = rBejLlPrU8sCIMYx5Bbk,
							End = rBejLlPrU8sCIMYx5Bbk2,
							Angle = Math.Atan2(vcpPrZOsmAl.Y - EpkPr3QIsw8.Y, vcpPrZOsmAl.X - EpkPr3QIsw8.X)
						};
						Ddf2eyPrLf9FBNwlHTa5 ddf2eyPrLf9FBNwlHTa2 = (ddf2eyPrLf9FBNwlHTa.fmdPriNN5c5 = new Ddf2eyPrLf9FBNwlHTa5
						{
							p1uPrCj5sZo = rBejLlPrU8sCIMYx5Bbk2,
							End = rBejLlPrU8sCIMYx5Bbk,
							Angle = Math.Atan2(EpkPr3QIsw8.Y - vcpPrZOsmAl.Y, EpkPr3QIsw8.X - vcpPrZOsmAl.X)
						});
						ddf2eyPrLf9FBNwlHTa2.fmdPriNN5c5 = ddf2eyPrLf9FBNwlHTa;
						rBejLlPrU8sCIMYx5Bbk.Edges.Add(ddf2eyPrLf9FBNwlHTa);
						rBejLlPrU8sCIMYx5Bbk2.Edges.Add(ddf2eyPrLf9FBNwlHTa2);
					}
					foreach (RBejLlPrU8sCIMYx5Bbk item10 in list11)
					{
						item10.Edges.Sort((Ddf2eyPrLf9FBNwlHTa5 a, Ddf2eyPrLf9FBNwlHTa5 b) => a.Angle.CompareTo(b.Angle));
					}
					foreach (RBejLlPrU8sCIMYx5Bbk item11 in list11)
					{
						for (int num10 = 0; num10 < item11.Edges.Count; num10++)
						{
							Ddf2eyPrLf9FBNwlHTa5 ddf2eyPrLf9FBNwlHTa3 = item11.Edges[num10];
							int num11 = ddf2eyPrLf9FBNwlHTa3.End.Edges.IndexOf(ddf2eyPrLf9FBNwlHTa3.fmdPriNN5c5);
							ddf2eyPrLf9FBNwlHTa3.maAPreBOVAE = ddf2eyPrLf9FBNwlHTa3.End.Edges[(num11 + 1) % ddf2eyPrLf9FBNwlHTa3.End.Edges.Count];
						}
					}
					List<List<XYZ>> list12 = new List<List<XYZ>>();
					foreach (RBejLlPrU8sCIMYx5Bbk item12 in list11)
					{
						foreach (Ddf2eyPrLf9FBNwlHTa5 edge in item12.Edges)
						{
							if (!edge.YKaPrlyFyp5)
							{
								List<XYZ> list13 = new List<XYZ>();
								Ddf2eyPrLf9FBNwlHTa5 ddf2eyPrLf9FBNwlHTa4 = edge;
								while (!ddf2eyPrLf9FBNwlHTa4.YKaPrlyFyp5)
								{
									ddf2eyPrLf9FBNwlHTa4.YKaPrlyFyp5 = true;
									list13.Add(ddf2eyPrLf9FBNwlHTa4.p1uPrCj5sZo.P);
									ddf2eyPrLf9FBNwlHTa4 = (Ddf2eyPrLf9FBNwlHTa5)ddf2eyPrLf9FBNwlHTa4.maAPreBOVAE;
								}
								double num12 = 0.0;
								for (int num13 = 0; num13 < list13.Count; num13++)
								{
									XYZ xYZ9 = list13[num13];
									XYZ xYZ10 = list13[(num13 + 1) % list13.Count];
									num12 += (xYZ10.X - xYZ9.X) * (xYZ10.Y + xYZ9.Y);
								}
								if (num12 > 0.0001)
								{
									list12.Add(list13);
								}
							}
						}
					}
					List<List<XYZ>> list14 = new List<List<XYZ>>();
					foreach (List<XYZ> item13 in list12)
					{
						XYZ zero = XYZ.Zero;
						foreach (XYZ item14 in item13)
						{
							zero += item14;
						}
						zero /= (double)item13.Count;
						bool flag2 = false;
						int num14 = 0;
						int index = list6.Count - 1;
						while (num14 < list6.Count)
						{
							if (list6[num14].Y > zero.Y != list6[index].Y > zero.Y && zero.X < (list6[index].X - list6[num14].X) * (zero.Y - list6[num14].Y) / (list6[index].Y - list6[num14].Y) + list6[num14].X)
							{
								flag2 = !flag2;
							}
							index = num14++;
						}
						if (flag2)
						{
							list14.Add(item13);
						}
					}
					if (list14.Count > 1)
					{
						bool flag3 = true;
						List<CurveLoop> list15 = new List<CurveLoop>();
						foreach (List<XYZ> item15 in list14)
						{
							foreach (List<XYZ> item16 in EdcLtQVfGYM(S0oLtwm6Sle(item15)))
							{
								if (item16.Count < 3)
								{
									continue;
								}
								List<Curve> list16 = new List<Curve>();
								for (int num15 = 0; num15 < item16.Count; num15++)
								{
									XYZ xYZ11 = transform.OfPoint(item16[num15]);
									XYZ xYZ12 = transform.OfPoint(item16[(num15 + 1) % item16.Count]);
									if (!(xYZ11.DistanceTo(xYZ12) <= 0.005))
									{
										list16.Add(Line.CreateBound(xYZ11, xYZ12));
									}
								}
								try
								{
									CurveLoop item = CurveLoop.Create(list16);
									list15.Add(item);
								}
								catch
								{
									flag3 = false;
									break;
								}
							}
							if (!flag3)
							{
								break;
							}
						}
						if (flag3 && list15.Count > 1)
						{
							List<ElementId> list17 = new List<ElementId>();
							bool flag4 = true;
							foreach (CurveLoop item17 in list15)
							{
								try
								{
									AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(document_0, item17);
									analyticalPanel.Thickness = item3.Thickness;
									analyticalPanel.MaterialId = item3.MaterialId;
									analyticalPanel.StructuralRole = item3.StructuralRole;
									analyticalPanel.AnalyzeAs = item3.AnalyzeAs;
									list17.Add(analyticalPanel.Id);
								}
								catch (Exception ex)
								{
									flag4 = false;
									list4.Add($"P[{item3.Id}] err: {ex.Message}");
									break;
								}
							}
							if (flag4)
							{
								list3.Add(item3.Id);
								num2 += list15.Count;
								num++;
							}
							else if (list17.Count > 0)
							{
								document_0.Delete(list17);
							}
						}
					}
					list4.Add($"P[{item3.Id}]: M={list5.Count}, N={list11.Count}, polys={list12.Count}, valid={list14.Count}");
				}
				if (list3.Count > 0)
				{
					document_0.Delete(list3);
				}
				mcpToolResult_0.Success = true;
				string value = string.Join(" | ", list4);
				mcpToolResult_0.Data["message"] = $"Da chia {num} Panel goc thanh {num2} Panel nho hon. (Debug: {list2.Count} panels, {list.Count} members. Logs: {value})";
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = "Ban chua chon doi tuong nao! Vui long quet chon cac San (Analytical Panel) va Dam (Analytical Member) can chia.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi khi chia Panel: " + ex2.Message;
		}
	}

	private static bool AKmLtGvELhd(XYZ xyz_0, Curve curve_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		double num = Math.Min(endPoint.X, endPoint2.X) - 0.0001;
		double num2 = Math.Max(endPoint.X, endPoint2.X) + 0.0001;
		double num3 = Math.Min(endPoint.Y, endPoint2.Y) - 0.0001;
		double num4 = Math.Max(endPoint.Y, endPoint2.Y) + 0.0001;
		if (xyz_0.X < num || !(xyz_0.X <= num2) || !(xyz_0.Y >= num3))
		{
			return false;
		}
		return xyz_0.Y <= num4;
	}

	private static double pTKLthvRE54(XYZ xyz_0, Curve curve_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		double num = Math.Abs((endPoint2.X - endPoint.X) * (endPoint.Y - xyz_0.Y) - (endPoint.X - xyz_0.X) * (endPoint2.Y - endPoint.Y));
		double num2 = Math.Sqrt(Math.Pow(endPoint2.X - endPoint.X, 2.0) + Math.Pow(endPoint2.Y - endPoint.Y, 2.0));
		if (num2 >= 1E-09)
		{
			return num / num2;
		}
		return xyz_0.DistanceTo(endPoint);
	}

	private static List<XYZ> S0oLtwm6Sle(List<XYZ> list_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item in list_0)
		{
			if (list.Count <= 0 || !(list.Last().DistanceTo(item) < 0.005))
			{
				if (list.Count < 2 || !(list[list.Count - 2].DistanceTo(item) < 0.005))
				{
					list.Add(item);
				}
				else
				{
					list.RemoveAt(list.Count - 1);
				}
			}
		}
		bool flag = true;
		while (flag && list.Count >= 3)
		{
			flag = false;
			if (!(list[list.Count - 1].DistanceTo(list[1]) >= 0.005) && list[0].DistanceTo(list[list.Count - 2]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				list.RemoveAt(0);
				flag = true;
			}
			if (list[0].DistanceTo(list[list.Count - 1]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				flag = true;
			}
		}
		if (list.Count >= 3)
		{
			List<XYZ> list2 = new List<XYZ>();
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = list[(i - 1 + list.Count) % list.Count];
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
				XYZ source = (xYZ3 - xYZ2).Normalize();
				if (!(Math.Abs(xYZ4.DotProduct(source)) >= 0.999))
				{
					list2.Add(xYZ2);
				}
			}
			list = list2;
		}
		return list;
	}

	private static List<List<XYZ>> EdcLtQVfGYM(List<XYZ> list_0)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item in list_0)
		{
			int num = -1;
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(list2[i].DistanceTo(item) >= 0.005))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				list2.Add(item);
				continue;
			}
			List<XYZ> list3 = new List<XYZ>();
			for (int j = num; j < list2.Count; j++)
			{
				list3.Add(list2[j]);
			}
			if (list3.Count >= 3)
			{
				list.Add(list3);
			}
			list2.RemoveRange(num + 1, list2.Count - num - 1);
		}
		if (list2.Count >= 3)
		{
			list.Add(list2);
		}
		return list;
	}

	[McpToolAttribute("revit_simplify_analytical_panel_contour_internal", "Don gian hoa duong bao cua Analytical Panel, gop cac duong thang noi tiep thanh 1 duong.", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}", RequiresTransaction = true)]
	public static void piLLt6Ytvaf(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["elementId"].Value<int>();
			if (document_0.GetElement(new ElementId(num)) is AnalyticalPanel analyticalPanel)
			{
				CurveLoop outerContour = analyticalPanel.GetOuterContour();
				if (outerContour == null)
				{
					mcpToolResult_0.Error = "Khong lay duoc duong bao.";
					return;
				}
				List<XYZ> list = new List<XYZ>();
				foreach (Curve item in outerContour)
				{
					list.Add(item.GetEndPoint(0));
				}
				if (list.Count >= 3)
				{
					List<XYZ> list2 = new List<XYZ>();
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						XYZ xYZ = list[(i - 1 + count) % count];
						XYZ xYZ2 = list[i];
						XYZ xYZ3 = list[(i + 1) % count];
						XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
						XYZ source = (xYZ3 - xYZ2).Normalize();
						if (Math.Abs(xYZ4.DotProduct(source)) < 0.999)
						{
							list2.Add(xYZ2);
						}
					}
					if (list2.Count >= 3)
					{
						if (list2.Count != list.Count)
						{
							List<Curve> list3 = new List<Curve>();
							for (int j = 0; j < list2.Count; j++)
							{
								XYZ endpoint = list2[j];
								XYZ endpoint2 = list2[(j + 1) % list2.Count];
								list3.Add(Line.CreateBound(endpoint, endpoint2));
							}
							CurveLoop outerContour2 = CurveLoop.Create(list3);
							analyticalPanel.SetOuterContour(outerContour2);
							mcpToolResult_0.Success = true;
							mcpToolResult_0.Data["message"] = $"Da gop tu {list.Count} canh xuong con {list2.Count} canh.";
						}
						else
						{
							mcpToolResult_0.Success = true;
							mcpToolResult_0.Data["message"] = "Duong bao da toi uu, khong co canh nao de gop.";
						}
					}
					else
					{
						mcpToolResult_0.Error = "Sau khi gop canh, so diem < 3 (suy bien).";
					}
				}
				else
				{
					mcpToolResult_0.Error = "So diem duong bao < 3.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Analytical Panel.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_load_combinations", "Lay danh sach to hop tai trong (Load Combinations) tu Revit", "{\"type\":\"object\",\"properties\":{}}")]
	public static void GUaLtrNuVPF(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<LoadCombination> list = new FilteredElementCollector(document_0).OfClass(typeof(LoadCombination)).Cast<LoadCombination>().ToList();
			JArray jArray = new JArray();
			foreach (LoadCombination item2 in list)
			{
				if (item2 == null)
				{
					continue;
				}
				JObject jObject = new JObject
				{
					["name"] = item2.Name ?? $"Combo_{item2.Id}",
					["type"] = item2.Type.ToString(),
					["state"] = item2.State.ToString()
				};
				JArray jArray2 = new JArray();
				IList<LoadComponent> components = item2.GetComponents();
				if (components != null)
				{
					foreach (LoadComponent item3 in components)
					{
						if (item3 == null)
						{
							continue;
						}
						string text = "";
						try
						{
							Element element = document_0.GetElement(item3.LoadCaseOrCombinationId);
							if (element != null)
							{
								text = element.Name ?? "";
							}
						}
						catch
						{
						}
						if (!string.IsNullOrEmpty(text))
						{
							JObject item = new JObject
							{
								["loadCaseName"] = text,
								["factor"] = item3.Factor
							};
							jArray2.Add(item);
						}
					}
				}
				jObject["components"] = jArray2;
				jArray.Add(jObject);
			}
			mcpToolResult_0.Data["load_combinations"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay to hop tai trong: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_load_cases", "Lay danh sach tat ca cac Load Cases tu Revit", "{\"type\":\"object\",\"properties\":{}}")]
	public static void BIOLtXQNpgc(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<LoadCase> list = new FilteredElementCollector(document_0).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
			JArray jArray = new JArray();
			foreach (LoadCase item2 in list)
			{
				if (item2 == null)
				{
					continue;
				}
				string text = "Dead";
				if (item2.NatureId != ElementId.InvalidElementId)
				{
					Element element = document_0.GetElement(item2.NatureId);
					if (element != null)
					{
						text = element.Name ?? "Dead";
					}
				}
				JObject item = new JObject
				{
					["name"] = item2.Name ?? $"Case_{item2.Id}",
					["number"] = item2.Number,
					["nature"] = text
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["load_cases"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay danh sach load cases: " + ex.Message;
		}
	}

	internal static bool V0VPSswqEK4TxtS3nsYs()
	{
		return OOfTP6wqKpluVhhF9Z2M == null;
	}
}
