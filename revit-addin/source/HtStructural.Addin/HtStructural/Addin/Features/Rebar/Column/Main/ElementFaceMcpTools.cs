using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ElementFaceMcpTools
{
	private class EdgeInfo
	{
		[CompilerGenerated]
		private string BJpP65ryclr;

		[CompilerGenerated]
		private double wjOP6uueUQI;

		[CompilerGenerated]
		private double jFgP61xWefE;

		[CompilerGenerated]
		private double CHrP67VMegB;

		[CompilerGenerated]
		private double UorP6O60MMZ;

		internal static object xcsp0h0wb3KVfJydM3OT;

		public string StableRef
		{
			[CompilerGenerated]
			get
			{
				return BJpP65ryclr;
			}
			[CompilerGenerated]
			set
			{
				BJpP65ryclr = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return wjOP6uueUQI;
			}
			[CompilerGenerated]
			set
			{
				wjOP6uueUQI = value;
			}
		}

		public double VMin
		{
			[CompilerGenerated]
			get
			{
				return jFgP61xWefE;
			}
			[CompilerGenerated]
			set
			{
				jFgP61xWefE = value;
			}
		}

		public double VMax
		{
			[CompilerGenerated]
			get
			{
				return CHrP67VMegB;
			}
			[CompilerGenerated]
			set
			{
				CHrP67VMegB = value;
			}
		}

		public double W
		{
			[CompilerGenerated]
			get
			{
				return UorP6O60MMZ;
			}
			[CompilerGenerated]
			set
			{
				UorP6O60MMZ = value;
			}
		}

		internal static bool wBZKGc0wvSmp35JVCp7r()
		{
			return xcsp0h0wb3KVfJydM3OT == null;
		}
	}

	internal static object RlZH72wq2DPUqrw82gMy;

	[McpToolAttribute("revit_analyze_element_faces", "Phan tich hinh hoc cua Element: Lay danh sach cac mat phang (PlanarFaces), Vector phap tuyen (Normal) va chuoi Reference (StableRepresentation) de ho tro code Dim", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void f6BLpJVNAVa(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		ElementId id = new ElementId(jobject_0["elementId"].Value<int>());
		Element element = document_0.GetElement(id);
		if (element == null)
		{
			mcpToolResult_0.Error = "Khong tim thay Element.";
			return;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = false,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element.get_Geometry(options);
		if (!(geometryElement == null))
		{
			JArray jArray = new JArray();
			DS3LpDv9PBg(document_0, geometryElement, jArray);
			mcpToolResult_0.Data["faces"] = jArray;
			mcpToolResult_0.Success = true;
		}
		else
		{
			mcpToolResult_0.Error = "Element khong co hinh hoc.";
		}
	}

	private void DS3LpDv9PBg(Document document_0, GeometryElement geometryElement_0, JArray jarray_0)
	{
		foreach (GeometryObject item2 in geometryElement_0)
		{
			if (!(item2 is Solid solid))
			{
				if (item2 is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					DS3LpDv9PBg(document_0, instanceGeometry, jarray_0);
				}
				continue;
			}
			try
			{
				if (solid.Faces == null || solid.Faces.Size <= 0)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (!(face is PlanarFace planarFace))
					{
						continue;
					}
					JObject jObject = new JObject
					{
						["area"] = planarFace.Area,
						["normal_x"] = planarFace.FaceNormal.X,
						["normal_y"] = planarFace.FaceNormal.Y,
						["normal_z"] = planarFace.FaceNormal.Z,
						["origin_x"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.X),
						["origin_y"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.Y),
						["origin_z"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.Z)
					};
					JArray jArray = new JArray();
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						JArray jArray2 = new JArray();
						foreach (Edge item3 in edgeLoop)
						{
							XYZ endPoint = item3.AsCurve().GetEndPoint(0);
							JObject item = new JObject
							{
								["x"] = McpUnitHelper.NaILKiM0nmS(endPoint.X),
								["y"] = McpUnitHelper.NaILKiM0nmS(endPoint.Y),
								["z"] = McpUnitHelper.NaILKiM0nmS(endPoint.Z)
							};
							jArray2.Add(item);
						}
						jArray.Add(jArray2);
					}
					jObject["edgeLoops"] = jArray;
					if (planarFace.Reference != null)
					{
						jObject["stableReference"] = planarFace.Reference.ConvertToStableRepresentation(document_0);
					}
					jarray_0.Add(jObject);
				}
			}
			catch
			{
			}
		}
	}

	[McpToolAttribute("revit_get_family_reference_planes", "Lay danh sach Reference cua cac ReferencePlane hoac FamilyInstanceReferenceType (Left/Right/Front/Back) cua FamilyInstance", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void LNaLpbsbyea(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		ElementId id = new ElementId(jobject_0["elementId"].Value<int>());
		Element element = document_0.GetElement(id);
		if (element is FamilyInstance familyInstance)
		{
			JArray jArray = new JArray();
			FamilyInstanceReferenceType[] array = new FamilyInstanceReferenceType[9]
			{
				FamilyInstanceReferenceType.Left,
				FamilyInstanceReferenceType.Right,
				FamilyInstanceReferenceType.Front,
				FamilyInstanceReferenceType.Back,
				FamilyInstanceReferenceType.CenterLeftRight,
				FamilyInstanceReferenceType.CenterFrontBack,
				FamilyInstanceReferenceType.Top,
				FamilyInstanceReferenceType.Bottom,
				FamilyInstanceReferenceType.CenterElevation
			};
			for (int i = 0; i < array.Length; i++)
			{
				FamilyInstanceReferenceType referenceType = array[i];
				IList<Reference> references = familyInstance.GetReferences(referenceType);
				if (references == null || references.Count <= 0)
				{
					continue;
				}
				foreach (Reference item in references)
				{
					JObject jObject = new JObject
					{
						["type"] = referenceType.ToString(),
						["stableReference"] = item.ConvertToStableRepresentation(document_0)
					};
					try
					{
						GeometryObject geometryObjectFromReference = element.GetGeometryObjectFromReference(item);
						if (geometryObjectFromReference is PlanarFace planarFace)
						{
							jObject["origin_x"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.X);
							jObject["origin_y"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.Y);
							jObject["origin_z"] = McpUnitHelper.NaILKiM0nmS(planarFace.Origin.Z);
							jObject["normal_x"] = planarFace.FaceNormal.X;
							jObject["normal_y"] = planarFace.FaceNormal.Y;
							jObject["normal_z"] = planarFace.FaceNormal.Z;
						}
						else if (geometryObjectFromReference is Line line)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ direction = line.Direction;
							jObject["origin_x"] = McpUnitHelper.NaILKiM0nmS(endPoint.X);
							jObject["origin_y"] = McpUnitHelper.NaILKiM0nmS(endPoint.Y);
							jObject["origin_z"] = McpUnitHelper.NaILKiM0nmS(endPoint.Z);
							jObject["normal_x"] = 0.0 - direction.Y;
							jObject["normal_y"] = direction.X;
							jObject["normal_z"] = 0;
						}
					}
					catch
					{
					}
					jArray.Add(jObject);
				}
			}
			mcpToolResult_0.Data["references"] = jArray;
			mcpToolResult_0.Success = true;
		}
		else
		{
			mcpToolResult_0.Error = "Element khong phai la FamilyInstance.";
		}
	}

	[McpToolAttribute("revit_inspect_element_geometry", "Inspect element geometry in detail", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void JZDLpvoEo5p(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			if (element == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
				return;
			}
			View activeView = document_0.ActiveView;
			Options options = new Options
			{
				ComputeReferences = true,
				View = activeView
			};
			GeometryElement geometryElement = element.get_Geometry(options);
			JArray jArray = new JArray();
			if (geometryElement != null)
			{
				HQrLpB7ofJL(document_0, geometryElement, jArray);
			}
			mcpToolResult_0.Data["objects"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi: " + ex.Message;
		}
	}

	private void HQrLpB7ofJL(Document document_0, IEnumerable<GeometryObject> ienumerable_0, JArray jarray_0)
	{
		using IEnumerator<GeometryObject> enumerator = ienumerable_0.GetEnumerator();
		JObject jObject;
		for (; enumerator.MoveNext(); jarray_0.Add(jObject))
		{
			GeometryObject current = enumerator.Current;
			jObject = new JObject { ["type"] = current.GetType().Name };
			if (!(current is Curve curve))
			{
				if (!(current is Solid solid))
				{
					if (current is GeometryInstance geometryInstance)
					{
						JArray jArray = new JArray();
						HQrLpB7ofJL(document_0, geometryInstance.GetInstanceGeometry(), jArray);
						jObject["instance_objects"] = jArray;
					}
					continue;
				}
				jObject["faces_count"] = solid.Faces.Size;
				JArray jArray2 = new JArray();
				{
					IEnumerator enumerator2 = solid.Faces.GetEnumerator();
					try
					{
						object obj;
						for (; enumerator2.MoveNext(); jArray2.Add((string?)obj))
						{
							Face face = (Face)enumerator2.Current;
							Reference reference = face.Reference;
							if (reference != null)
							{
								obj = reference.ConvertToStableRepresentation(document_0);
								if (obj != null)
								{
									continue;
								}
							}
							else
							{
								obj = null;
							}
							obj = "null";
						}
					}
					finally
					{
						IDisposable disposable = enumerator2 as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				jObject["faces"] = jArray2;
				continue;
			}
			jObject["length"] = McpUnitHelper.NaILKiM0nmS(curve.Length);
			Reference reference2 = curve.Reference;
			object obj2;
			if (reference2 != null)
			{
				obj2 = reference2.ConvertToStableRepresentation(document_0);
				if (obj2 != null)
				{
					goto IL_00a8;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "null";
			goto IL_00a8;
			IL_00a8:
			jObject["reference"] = (string?)obj2;
			try
			{
				Reference endPointReference = curve.GetEndPointReference(0);
				object obj3;
				if (endPointReference != null)
				{
					obj3 = endPointReference.ConvertToStableRepresentation(document_0);
					if (obj3 != null)
					{
						goto IL_00d1;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "null";
				goto IL_00d1;
				IL_010e:
				object obj4;
				jObject["ref_end_1"] = (string?)obj4;
				continue;
				IL_00d1:
				jObject["ref_end_0"] = (string?)obj3;
				Reference endPointReference2 = curve.GetEndPointReference(1);
				if (endPointReference2 != null)
				{
					obj4 = endPointReference2.ConvertToStableRepresentation(document_0);
					if (obj4 != null)
					{
						goto IL_010e;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "null";
				goto IL_010e;
			}
			catch (Exception ex)
			{
				jObject["ref_endpoints_error"] = ex.Message;
			}
		}
	}

	[McpToolAttribute("revit_get_column_cut_edges", "Lay cac Reference va toa do (U, V) cua cac canh dung (Cut-Edges) cua cot trong View (He Metric)", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"},\"viewId\":{\"type\":\"integer\",\"optional\":true}},\"required\":[\"elementId\"]}")]
	private void Y5YLpGpiGV4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			if (element != null)
			{
				View view = document_0.ActiveView;
				if (jobject_0["viewId"] != null)
				{
					int int_ = jobject_0["viewId"].Value<int>();
					view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
				}
				if (view == null)
				{
					mcpToolResult_0.Error = "View khong hop le.";
					return;
				}
				_ = view.Origin;
				_ = view.RightDirection;
				_ = view.UpDirection;
				_ = view.ViewDirection;
				Options options = new Options
				{
					ComputeReferences = true,
					View = view
				};
				GeometryElement geometryElement = element.get_Geometry(options);
				if (!(geometryElement == null))
				{
					List<EdgeInfo> list = new List<EdgeInfo>();
					fFpLphfAS2v(document_0, geometryElement, view, element, list);
					JArray jArray = new JArray();
					foreach (EdgeInfo item2 in list)
					{
						JObject item = new JObject
						{
							["stableReference"] = item2.StableRef,
							["u"] = McpUnitHelper.NaILKiM0nmS(item2.U),
							["v_min"] = McpUnitHelper.NaILKiM0nmS(item2.VMin),
							["v_max"] = McpUnitHelper.NaILKiM0nmS(item2.VMax),
							["w"] = McpUnitHelper.NaILKiM0nmS(item2.W)
						};
						jArray.Add(item);
					}
					mcpToolResult_0.Data["edges"] = jArray;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Element khong co hinh hoc.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi thuc thi GetColumnCutEdges: " + ex.Message + "\n" + ex.StackTrace;
			mcpToolResult_0.Success = false;
		}
	}

	private void fFpLphfAS2v(Document document_0, GeometryElement geometryElement_0, View view_0, Element element_0, List<EdgeInfo> list_0)
	{
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ origin = view_0.Origin;
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				try
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						fFpLphfAS2v(document_0, instanceGeometry, view_0, element_0, list_0);
					}
				}
				catch
				{
				}
				continue;
			}
			try
			{
				if (solid.Edges == null || solid.Edges.Size <= 0)
				{
					continue;
				}
				foreach (Edge edge in solid.Edges)
				{
					try
					{
						if (edge.AsCurve() is Line line && Math.Abs(line.Direction.DotProduct(upDirection)) > 0.99)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ endPoint2 = line.GetEndPoint(1);
							double num = (endPoint - origin).DotProduct(rightDirection);
							double num2 = (endPoint2 - origin).DotProduct(rightDirection);
							double val = (endPoint - origin).DotProduct(upDirection);
							double val2 = (endPoint2 - origin).DotProduct(upDirection);
							double w = (endPoint - origin).DotProduct(viewDirection);
							double u = (num + num2) / 2.0;
							double vMin = Math.Min(val, val2);
							double vMax = Math.Max(val, val2);
							Reference reference = edge.Reference;
							if (reference != null)
							{
								string stableRef = reference.ConvertToStableRepresentation(document_0);
								list_0.Add(new EdgeInfo
								{
									StableRef = stableRef,
									U = u,
									VMin = vMin,
									VMax = vMax,
									W = w
								});
							}
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
	}

	internal static bool Cr4ukDwqfOPlqYWRICWO()
	{
		return RlZH72wq2DPUqrw82gMy == null;
	}
}
