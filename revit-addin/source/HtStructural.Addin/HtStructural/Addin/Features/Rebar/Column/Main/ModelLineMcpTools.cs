using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ModelLineMcpTools
{
	internal static object z58eo9wqeBsyL9Pq63qV;

	[McpToolAttribute("revit_create_model_line", "Ve mot Model Line (duong thang) giua 2 diem XYZ (He Metric)", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"start_z\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"}},\"required\":[\"start_x\",\"start_y\",\"start_z\",\"end_x\",\"end_y\",\"end_z\"]}", RequiresTransaction = true)]
	private void LRDLFqbgmJb(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["start_x"].Value<double>());
		double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["start_y"].Value<double>());
		double z = McpUnitHelper.oMPLKCxaIFv(jobject_0["start_z"].Value<double>());
		double x2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>());
		double y2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>());
		double z2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>());
		XYZ xYZ = new XYZ(x, y, z);
		XYZ xYZ2 = new XYZ(x2, y2, z2);
		if (xYZ.IsAlmostEqualTo(xYZ2))
		{
			mcpToolResult_0.Error = "Hai diem qua gan nhau.";
			return;
		}
		Line geometryCurve = Line.CreateBound(xYZ, xYZ2);
		XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
		Plane plane = Plane.CreateByNormalAndOrigin((!xYZ3.IsAlmostEqualTo(XYZ.BasisZ) && !xYZ3.IsAlmostEqualTo(-XYZ.BasisZ)) ? xYZ3.CrossProduct(XYZ.BasisZ).Normalize() : XYZ.BasisX, xYZ);
		SketchPlane sketchPlane = SketchPlane.Create(document_0, plane);
		document_0.Create.NewModelCurve(geometryCurve, sketchPlane);
		mcpToolResult_0.Data["message"] = "Ve Model Line thanh cong.";
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_create_dimension", "Ve mot duong Dim lien tuc (Dimension) di qua cac mat phang/reference (Toa do he Metric)", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"},\"viewId\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"},\"references\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"line_start_x\":{\"type\":\"number\"},\"line_start_y\":{\"type\":\"number\"},\"line_start_z\":{\"type\":\"number\"},\"line_end_x\":{\"type\":\"number\"},\"line_end_y\":{\"type\":\"number\"},\"line_end_z\":{\"type\":\"number\"},\"coords\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}},\"isVertical\":{\"type\":\"boolean\"}},\"required\":[\"references\",\"line_start_x\",\"line_start_y\",\"line_start_z\",\"line_end_x\",\"line_end_y\",\"line_end_z\"]}", RequiresTransaction = true)]
	private void TlHLFgtvFH7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		View kYDPwoSN6Qe = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
		object obj3;
		if (kYDPwoSN6Qe != null && !(kYDPwoSN6Qe is View3D))
		{
			double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_start_x"].Value<double>());
			double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_start_y"].Value<double>());
			double z = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_start_z"].Value<double>());
			double x2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_end_x"].Value<double>());
			double y2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_end_y"].Value<double>());
			double z2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["line_end_z"].Value<double>());
			XYZ xYZ = new XYZ(x, y, z);
			XYZ xYZ2 = new XYZ(x2, y2, z2);
			if (xYZ.IsAlmostEqualTo(xYZ2))
			{
				mcpToolResult_0.Error = "Line length is zero.";
				return;
			}
			Plane plane = Plane.CreateByNormalAndOrigin(kYDPwoSN6Qe.ViewDirection, kYDPwoSN6Qe.Origin);
			xYZ -= (xYZ - plane.Origin).DotProduct(plane.Normal) * plane.Normal;
			xYZ2 -= (xYZ2 - plane.Origin).DotProduct(plane.Normal) * plane.Normal;
			if (xYZ.IsAlmostEqualTo(xYZ2))
			{
				mcpToolResult_0.Error = "Dimension line is perpendicular to the View Plane.";
				return;
			}
			Line wr6PwkZ3JN0 = Line.CreateBound(xYZ, xYZ2);
			List<Reference> list = new List<Reference>();
			if (jobject_0["references"] is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					string text = item.Value<string>();
					try
					{
						Reference reference = null;
						if (long.TryParse(text, out var result))
						{
							ElementId id = ElementIdCompat.KSInAEUoaV8((int)result);
							Element element = document_0.GetElement(id);
							if (element != null)
							{
								reference = new Reference(element);
							}
						}
						else
						{
							reference = Reference.ParseFromStableRepresentation(document_0, text);
						}
						if (reference != null)
						{
							list.Add(reference);
						}
					}
					catch
					{
					}
				}
			}
			if (jobject_0["elementIds"] is JArray jArray2)
			{
				foreach (JToken item2 in jArray2)
				{
					try
					{
						ElementId id2 = ElementIdCompat.KSInAEUoaV8(item2.Value<int>());
						Element element2 = document_0.GetElement(id2);
						if (element2 != null)
						{
							list.Add(new Reference(element2));
						}
					}
					catch
					{
					}
				}
			}
			if (list.Count >= 2)
			{
				ReferenceArray y5hPwAL0chb = new ReferenceArray();
				foreach (Reference item3 in list)
				{
					y5hPwAL0chb.Append(item3);
				}
				Dimension ogHPwEadKfN = null;
				if (kTFLFamjQ22(document_0, "Create Dim Base Check", () =>
				{
					ogHPwEadKfN = document_0.Create.NewDimension(kYDPwoSN6Qe, wr6PwkZ3JN0, y5hPwAL0chb);
					document_0.Regenerate();
				}))
				{
					mcpToolResult_0.Data["message"] = "Tao Dimension thanh cong.";
					mcpToolResult_0.Data["elementId"] = ogHPwEadKfN.Id.bqynAg4Pog4();
					mcpToolResult_0.Success = true;
					return;
				}
				List<Reference> Je9Pwz7GyHg = new List<Reference>();
				JArray jArray3 = jobject_0["coords"] as JArray;
				JToken? jToken = jobject_0["isVertical"];
				bool dHFPwtUK7Od = jToken != null && jToken.Value<bool>();
				double MH7PwphhdQT = (dHFPwtUK7Od ? (xYZ - kYDPwoSN6Qe.Origin).DotProduct(kYDPwoSN6Qe.RightDirection) : (xYZ - kYDPwoSN6Qe.Origin).DotProduct(kYDPwoSN6Qe.UpDirection));
				Reference HBePwFSsnJp = null;
				double PajPwdd9kgu = ((jArray3 == null || jArray3.Count <= 0) ? 0.0 : jArray3[0].Value<double>());
				kTFLFamjQ22(document_0, "Create Base Fallback Line", () =>
				{
					HBePwFSsnJp = H8gLFENTLGm(document_0, kYDPwoSN6Qe, PajPwdd9kgu, MH7PwphhdQT, dHFPwtUK7Od);
				});
				if (HBePwFSsnJp == null)
				{
					HBePwFSsnJp = list[0];
				}
				for (int num = 0; num < list.Count; num++)
				{
					Reference qVBPQnV0KT1 = list[num];
					bool flag = false;
					if (FHaLF4cc28G(document_0, kYDPwoSN6Qe, qVBPQnV0KT1, dHFPwtUK7Od))
					{
						flag = kTFLFamjQ22(document_0, "Check Test Ref", () =>
						{
							ReferenceArray referenceArray = new ReferenceArray();
							referenceArray.Append(HBePwFSsnJp);
							referenceArray.Append(qVBPQnV0KT1);
							document_0.Create.NewDimension(kYDPwoSN6Qe, wr6PwkZ3JN0, referenceArray);
							document_0.Regenerate();
						});
					}
					if (flag)
					{
						Je9Pwz7GyHg.Add(qVBPQnV0KT1);
					}
					else
					{
						if (jArray3 == null || num >= jArray3.Count)
						{
							continue;
						}
						double FupPQUZfZXj = jArray3[num].Value<double>();
						kTFLFamjQ22(document_0, "Create Fallback Line", () =>
						{
							Reference reference2 = H8gLFENTLGm(document_0, kYDPwoSN6Qe, FupPQUZfZXj, MH7PwphhdQT, dHFPwtUK7Od);
							if (reference2 != null)
							{
								Je9Pwz7GyHg.Add(reference2);
							}
						});
					}
				}
				if (Je9Pwz7GyHg.Count < 2)
				{
					mcpToolResult_0.Error = "Khong tim thay du 2 references song song de tao Dimension.";
					mcpToolResult_0.Success = false;
					return;
				}
				ReferenceArray U7DPQe0QsXU = new ReferenceArray();
				foreach (Reference item4 in Je9Pwz7GyHg)
				{
					U7DPQe0QsXU.Append(item4);
				}
				Exception exception_ = null;
				Dimension peSPQiAs9SN = null;
				if (bknLFKUyZKw(document_0, "Create Final Dim", () =>
				{
					peSPQiAs9SN = document_0.Create.NewDimension(kYDPwoSN6Qe, wr6PwkZ3JN0, U7DPQe0QsXU);
				}, out exception_))
				{
					mcpToolResult_0.Data["message"] = "Tao Dimension thanh cong sau khi loc/thay the reference loi.";
					mcpToolResult_0.Data["elementId"] = peSPQiAs9SN.Id.bqynAg4Pog4();
					mcpToolResult_0.Success = true;
					return;
				}
				if (exception_ == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = exception_.Message;
					if (obj3 != null)
					{
						goto IL_04c5;
					}
				}
				obj3 = "Unknown";
				goto IL_04c5;
			}
			mcpToolResult_0.Error = "Can it nhat 2 References de tao Dimension.";
			return;
		}
		mcpToolResult_0.Error = "Khong the tao Dimension trong 3D View hoac khi khong co View hop le.";
		return;
		IL_04c5:
		mcpToolResult_0.Error = "Loi khi tao Dimension cuoi cung: " + (string?)obj3;
		mcpToolResult_0.Success = false;
	}

	private static bool kTFLFamjQ22(Document document_0, string string_0, Action action_0)
	{
		Exception exception_;
		return bknLFKUyZKw(document_0, string_0, action_0, out exception_);
	}

	private static bool bknLFKUyZKw(Document document_0, string string_0, Action action_0, out Exception exception_0)
	{
		exception_0 = null;
		if (document_0.IsModifiable)
		{
			using (SubTransaction subTransaction = new SubTransaction(document_0))
			{
				subTransaction.Start();
				try
				{
					action_0();
					subTransaction.Commit();
					return true;
				}
				catch (Exception ex)
				{
					exception_0 = ex;
					if (subTransaction.HasStarted())
					{
						subTransaction.RollBack();
					}
					return false;
				}
			}
		}
		using Transaction transaction = new Transaction(document_0, string_0);
		FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new McpFailuresPreprocessor());
		transaction.SetFailureHandlingOptions(failureHandlingOptions);
		transaction.Start();
		try
		{
			action_0();
			transaction.Commit();
			return true;
		}
		catch (Exception ex2)
		{
			exception_0 = ex2;
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			return false;
		}
	}

	private Reference H8gLFENTLGm(Document document_0, View view_0, double double_0, double double_1, bool bool_0)
	{
		XYZ xYZ = (bool_0 ? view_0.RightDirection : view_0.UpDirection);
		XYZ xYZ2 = view_0.Origin + ((!bool_0) ? (double_0 * view_0.RightDirection + double_1 * view_0.UpDirection) : (double_1 * view_0.RightDirection + double_0 * view_0.UpDirection));
		XYZ endpoint = xYZ2 - xYZ * (25.0 / 762.0);
		XYZ endpoint2 = xYZ2 + xYZ * (25.0 / 762.0);
		Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
		DetailLine detailLine = document_0.Create.NewDetailCurve(view_0, geometryCurve) as DetailLine;
		try
		{
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name.Contains("Invisible"));
			if (graphicsStyle != null)
			{
				detailLine.LineStyle = graphicsStyle;
			}
		}
		catch
		{
		}
		return new Reference(detailLine);
	}

	private bool FHaLF4cc28G(Document document_0, View view_0, Reference reference_0, bool bool_0)
	{
		try
		{
			Element element = document_0.GetElement(reference_0.ElementId);
			if (element == null)
			{
				return true;
			}
			GeometryObject geometryObject = null;
			try
			{
				geometryObject = element.GetGeometryObjectFromReference(reference_0);
			}
			catch
			{
			}
			if (geometryObject == null && element is CurveElement curveElement)
			{
				geometryObject = curveElement.GeometryCurve;
			}
			if (geometryObject == null)
			{
				if (!(element is Grid))
				{
					return true;
				}
				return true;
			}
			Transform transform = Transform.Identity;
			if (element is Instance instance)
			{
				transform = instance.GetTransform();
			}
			XYZ source = (bool_0 ? view_0.UpDirection : view_0.RightDirection);
			if (geometryObject is PlanarFace { FaceNormal: var faceNormal })
			{
				XYZ xYZ = transform.OfVector(faceNormal);
				if (!(Math.Abs(Math.Abs(xYZ.DotProduct(source)) - 1.0) <= 0.05))
				{
					return false;
				}
			}
			else if (!(geometryObject is Edge edge))
			{
				if (geometryObject is Line { Direction: var direction })
				{
					XYZ xYZ2 = transform.OfVector(direction);
					if (Math.Abs(xYZ2.DotProduct(source)) > 0.05)
					{
						return false;
					}
				}
			}
			else if (edge.AsCurve() is Line { Direction: var direction2 })
			{
				XYZ xYZ3 = transform.OfVector(direction2);
				if (Math.Abs(xYZ3.DotProduct(source)) > 0.05)
				{
					return false;
				}
			}
		}
		catch
		{
			return true;
		}
		return true;
	}

	internal static bool tEBWjewql8dmyKIvVxCn()
	{
		return z58eo9wqeBsyL9Pq63qV == null;
	}
}
