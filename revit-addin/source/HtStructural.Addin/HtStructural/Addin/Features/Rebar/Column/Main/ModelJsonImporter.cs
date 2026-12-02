using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public class ModelJsonImporter
{
	internal static object scLXCTwIc5pqbXSOjybP;

	private static double QnQLNIuwcpp(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0.0;
		}
		if (double.TryParse(Regex.Replace(string_0.Trim().ToLower(), "[^0-9.\\-+e]", ""), out var result))
		{
			if (!string_0.ToLower().Contains("mm"))
			{
				if (string_0.ToLower().Contains("cm"))
				{
					return result * 10.0;
				}
				if (string_0.ToLower().Contains("dm"))
				{
					return result * 100.0;
				}
				if (string_0.ToLower().Contains("m") && !string_0.ToLower().Contains("mm"))
				{
					return result * 1000.0;
				}
				if (string_0.ToLower().Contains("in") || string_0.Contains("\""))
				{
					return result * 25.4;
				}
				if (string_0.ToLower().Contains("ft") || string_0.Contains("'"))
				{
					return result * 304.8;
				}
				return result;
			}
			return result;
		}
		return 0.0;
	}

	private static double? neRLNyosixs(Element element_0, BuiltInParameter builtInParameter_0)
	{
		try
		{
			Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		catch
		{
		}
		return null;
	}

	private static string V5CLNShQXXy(Element element_0)
	{
		try
		{
			Parameter parameter = element_0?.get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				switch (parameter.AsInteger())
				{
				case 3:
					return "Right";
				case 2:
					return "Center";
				case 1:
					return "Origin";
				case 0:
					return "Left";
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string tnZLNWfT5kA(Element element_0)
	{
		try
		{
			Parameter parameter = element_0?.get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				switch (parameter.AsInteger())
				{
				case 3:
					return "Bottom";
				case 1:
					return "Origin";
				case 0:
					return "Top";
				case 2:
					return "Center";
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static int? KGyLN8VjbWL(string string_0, JArray jarray_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.Trim().ToLower();
			foreach (JToken item in jarray_0)
			{
				if (item["name"].Value<string>().Trim().ToLower() == text)
				{
					return item["id"].Value<int>();
				}
			}
			foreach (JToken item2 in jarray_0)
			{
				if (text.Contains(item2["name"].Value<string>().Trim().ToLower()))
				{
					return item2["id"].Value<int>();
				}
			}
			return null;
		}
		return null;
	}

	private static ModelImportCommandResult ooQLN5XS2OG(string string_0, JObject jobject_0, object object_1, Document document_0)
	{
		ModelImportCommandResult modelImportCommandResult = new ModelImportCommandResult
		{
			Success = false,
			Data = new JObject()
		};
		try
		{
			if (string_0 != null)
			{
				switch (string_0.Length)
				{
				case 32:
					if (!(string_0 == "revit_get_element_all_parameters"))
					{
						break;
					}
					CRtLNg9bdjI(jobject_0, document_0, modelImportCommandResult);
					goto end_IL_0018;
				case 28:
				{
					char c = string_0[6];
					if (c == 'g')
					{
						if (!(string_0 == "revit_get_element_solid_mesh"))
						{
							break;
						}
						Pq1LcCmrU43(jobject_0, object_1, document_0, modelImportCommandResult);
					}
					else if (c != 'p')
					{
						if (c != 's' || !(string_0 == "revit_set_element_parameters"))
						{
							break;
						}
						WkJLNznf7gl(jobject_0, document_0, modelImportCommandResult);
					}
					else
					{
						if (!(string_0 == "revit_post_import_processing"))
						{
							break;
						}
						TLhLNp2RdIn(jobject_0, document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 18:
				{
					char c = string_0[13];
					if (c != 'f')
					{
						if (c != 'l' || !(string_0 == "revit_create_level"))
						{
							break;
						}
						Q3rLNKIAKXQ(jobject_0, document_0, modelImportCommandResult);
					}
					else
					{
						if (!(string_0 == "revit_create_floor"))
						{
							break;
						}
						jXKLNFohfjy(jobject_0, document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 20:
				{
					char c = string_0[6];
					if (c == 'd')
					{
						if (!(string_0 == "revit_duplicate_type"))
						{
							break;
						}
						yqmLN4TVdMu(jobject_0, document_0, modelImportCommandResult);
					}
					else
					{
						if (c != 'g' || !(string_0 == "revit_get_parameters"))
						{
							break;
						}
						MQVLNq412Np(jobject_0, document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 15:
					if (!(string_0 == "revit_get_grids"))
					{
						break;
					}
					PRRLN7CyE15(document_0, modelImportCommandResult);
					goto end_IL_0018;
				case 23:
				{
					char c = string_0[6];
					if (c == 'c')
					{
						if (!(string_0 == "revit_create_foundation"))
						{
							break;
						}
						A4eLNdiwoWi(jobject_0, document_0, modelImportCommandResult);
					}
					else
					{
						if (c != 'g' || !(string_0 == "revit_get_document_info"))
						{
							break;
						}
						eLdLNuOPa6k(document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 19:
				{
					char c = string_0[6];
					if (c != 'c')
					{
						if (c != 's' || !(string_0 == "revit_set_parameter"))
						{
							break;
						}
						hBVLNoaAk5y(jobject_0, document_0, modelImportCommandResult);
					}
					else
					{
						if (!(string_0 == "revit_create_column"))
						{
							break;
						}
						Cq2LNkbjLnL(jobject_0, document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 17:
				{
					char c = string_0[13];
					if (c != 'b')
					{
						if (c == 'g')
						{
							if (!(string_0 == "revit_create_grid"))
							{
								break;
							}
							YbwLNEkdyJ9(jobject_0, document_0, modelImportCommandResult);
						}
						else
						{
							if (c != 'w' || !(string_0 == "revit_create_wall"))
							{
								break;
							}
							F62LNYbP1px(jobject_0, document_0, modelImportCommandResult);
						}
					}
					else
					{
						if (!(string_0 == "revit_create_beam"))
						{
							break;
						}
						oq7LNAgbyk1(jobject_0, document_0, modelImportCommandResult);
					}
					goto end_IL_0018;
				}
				case 16:
					if (!(string_0 == "revit_get_levels"))
					{
						break;
					}
					YGbLN1CnVcr(document_0, modelImportCommandResult);
					goto end_IL_0018;
				case 26:
					if (!(string_0 == "revit_get_element_geometry"))
					{
						break;
					}
					EOaLNOpxT3g(jobject_0, document_0, modelImportCommandResult);
					goto end_IL_0018;
				case 24:
					if (!(string_0 == "revit_get_floor_boundary"))
					{
						break;
					}
					hMZLNapnZYx(jobject_0, document_0, modelImportCommandResult);
					goto end_IL_0018;
				case 25:
					if (!(string_0 == "revit_create_direct_shape"))
					{
						break;
					}
					zL4LcewaBy2(jobject_0, object_1, document_0, modelImportCommandResult);
					goto end_IL_0018;
				}
			}
			modelImportCommandResult.Error = "Hanh dong chua duoc ho tro local: " + string_0;
			end_IL_0018:;
		}
		catch (Exception ex)
		{
			modelImportCommandResult.Success = false;
			Exception? innerException = ex.InnerException;
			object obj;
			if (innerException == null)
			{
				obj = null;
			}
			else
			{
				obj = innerException.Message;
				if (obj != null)
				{
					goto IL_03c8;
				}
			}
			obj = ex.Message;
			goto IL_03c8;
			IL_03c8:
			modelImportCommandResult.Error = (string)obj;
		}
		return modelImportCommandResult;
	}

	private static void eLdLNuOPa6k(Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		modelImportCommandResult_0.Data["info"] = new JObject { ["title"] = document_0.Title };
		modelImportCommandResult_0.Success = true;
	}

	private static void YGbLN1CnVcr(Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		JArray jArray = new JArray();
		foreach (Level item in list)
		{
			jArray.Add(new JObject
			{
				["name"] = item.Name,
				["id"] = item.Id.bqynAg4Pog4(),
				["elevation"] = item.Elevation * 304.8
			});
		}
		modelImportCommandResult_0.Data["levels"] = jArray;
		modelImportCommandResult_0.Success = true;
	}

	private static void PRRLN7CyE15(Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		List<Grid> list = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		JArray jArray = new JArray();
		foreach (Grid item in list)
		{
			Line line = item.Curve as Line;
			if (line != null)
			{
				jArray.Add(new JObject
				{
					["id"] = item.Id.bqynAg4Pog4(),
					["name"] = item.Name,
					["start_x"] = line.GetEndPoint(0).X * 304.8,
					["start_y"] = line.GetEndPoint(0).Y * 304.8,
					["start_z"] = line.GetEndPoint(0).Z * 304.8,
					["end_x"] = line.GetEndPoint(1).X * 304.8,
					["end_y"] = line.GetEndPoint(1).Y * 304.8,
					["end_z"] = line.GetEndPoint(1).Z * 304.8
				});
			}
		}
		modelImportCommandResult_0.Data["grids"] = jArray;
		modelImportCommandResult_0.Success = true;
	}

	private static void EOaLNOpxT3g(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
		if (element == null)
		{
			modelImportCommandResult_0.Error = "Khong tim thay element.";
			return;
		}
		JObject jObject = new JObject();
		if (element.Location is LocationPoint locationPoint)
		{
			jObject["locationType"] = "Point";
			jObject["x"] = locationPoint.Point.X * 304.8;
			jObject["y"] = locationPoint.Point.Y * 304.8;
			jObject["z"] = locationPoint.Point.Z * 304.8;
			jObject["rotation"] = locationPoint.Rotation;
		}
		else if (element.Location is LocationCurve { Curve: var curve })
		{
			jObject["locationType"] = curve.GetType().Name;
			int num = 30;
			JArray jArray = new JArray();
			for (int i = 0; i <= num; i++)
			{
				double parameter = (double)i / (double)num;
				XYZ xYZ = curve.Evaluate(parameter, normalized: true);
				XYZ xYZ2 = curve.ComputeDerivatives(parameter, normalized: true).BasisX.Normalize();
				jArray.Add(new JObject
				{
					["x"] = xYZ.X * 304.8,
					["y"] = xYZ.Y * 304.8,
					["z"] = xYZ.Z * 304.8,
					["tx"] = xYZ2.X,
					["ty"] = xYZ2.Y,
					["tz"] = xYZ2.Z
				});
			}
			jObject["path"] = jArray;
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			jObject["start_x"] = endPoint.X * 304.8;
			jObject["start_y"] = endPoint.Y * 304.8;
			jObject["start_z"] = endPoint.Z * 304.8;
			jObject["end_x"] = endPoint2.X * 304.8;
			jObject["end_y"] = endPoint2.Y * 304.8;
			jObject["end_z"] = endPoint2.Z * 304.8;
			if (curve is Arc { Center: var center } arc)
			{
				jObject["center_x"] = center.X * 304.8;
				jObject["center_y"] = center.Y * 304.8;
				jObject["center_z"] = center.Z * 304.8;
				jObject["radius"] = arc.Radius * 304.8;
				jObject["x_dir_x"] = arc.XDirection.X;
				jObject["x_dir_y"] = arc.XDirection.Y;
				jObject["x_dir_z"] = arc.XDirection.Z;
				jObject["y_dir_x"] = arc.YDirection.X;
				jObject["y_dir_y"] = arc.YDirection.Y;
				jObject["y_dir_z"] = arc.YDirection.Z;
			}
		}
		modelImportCommandResult_0.Data["geometry"] = jObject;
		modelImportCommandResult_0.Success = true;
	}

	private static void MQVLNq412Np(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
		if (element != null)
		{
			JObject jObject = new JObject();
			foreach (Parameter parameter3 in element.Parameters)
			{
				if (!parameter3.HasValue)
				{
					continue;
				}
				string name = parameter3.Definition.Name;
				string text = parameter3.AsValueString() ?? parameter3.AsString();
				if (text == null)
				{
					if (parameter3.StorageType == StorageType.Double)
					{
						text = parameter3.AsDouble().ToString();
					}
					else if (parameter3.StorageType != StorageType.Integer)
					{
						if (parameter3.StorageType == StorageType.ElementId)
						{
							text = parameter3.AsElementId().bqynAg4Pog4().ToString();
						}
					}
					else
					{
						text = parameter3.AsInteger().ToString();
					}
				}
				jObject[name] = text;
			}
			if (document_0.GetElement(element.GetTypeId()) is ElementType elementType)
			{
				jObject["Family"] = elementType.FamilyName;
				jObject["Type"] = elementType.Name;
				foreach (Parameter parameter4 in elementType.Parameters)
				{
					if (!parameter4.HasValue)
					{
						continue;
					}
					string name2 = parameter4.Definition.Name;
					if (jObject[name2] != null)
					{
						continue;
					}
					string text2 = parameter4.AsValueString() ?? parameter4.AsString();
					if (text2 == null)
					{
						if (parameter4.StorageType != StorageType.Double)
						{
							if (parameter4.StorageType == StorageType.Integer)
							{
								text2 = parameter4.AsInteger().ToString();
							}
						}
						else
						{
							text2 = parameter4.AsDouble().ToString();
						}
					}
					jObject[name2] = text2;
				}
			}
			modelImportCommandResult_0.Data["parameters"] = jObject;
			modelImportCommandResult_0.Data["name"] = element.Name;
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Khong tim thay element.";
		}
	}

	private static void CRtLNg9bdjI(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
		if (element != null)
		{
			JObject jObject = new JObject();
			foreach (Parameter parameter in element.Parameters)
			{
				if (!parameter.HasValue)
				{
					continue;
				}
				string name = parameter.Definition.Name;
				if (jObject[name] != null)
				{
					continue;
				}
				JObject jObject2 = new JObject
				{
					["isReadOnly"] = parameter.IsReadOnly,
					["storageType"] = parameter.StorageType.ToString()
				};
				if (parameter.StorageType != StorageType.String)
				{
					if (parameter.StorageType != StorageType.Integer)
					{
						if (parameter.StorageType != StorageType.Double)
						{
							if (parameter.StorageType == StorageType.ElementId)
							{
								jObject2["value"] = parameter.AsElementId().bqynAg4Pog4();
							}
						}
						else
						{
							jObject2["value"] = parameter.AsDouble();
						}
					}
					else
					{
						jObject2["value"] = parameter.AsInteger();
					}
				}
				else
				{
					jObject2["value"] = parameter.AsString();
				}
				jObject[name] = jObject2;
			}
			modelImportCommandResult_0.Data["parameters"] = jObject;
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Khong tim thay element.";
		}
	}

	private static void hMZLNapnZYx(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		if (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is Floor { SketchId: var sketchId })
		{
			if (sketchId == null || sketchId == ElementId.InvalidElementId)
			{
				modelImportCommandResult_0.Error = "Floor khong co SketchId hop le.";
			}
			else if (document_0.GetElement(sketchId) is Sketch sketch)
			{
				JArray jArray = new JArray();
				foreach (CurveArray item in sketch.Profile)
				{
					JArray jArray2 = new JArray();
					foreach (Curve item2 in item)
					{
						JObject jObject = new JObject();
						if (!(item2 is Line line))
						{
							if (item2 is Arc arc)
							{
								jObject["type"] = "arc";
								XYZ xYZ = arc.Evaluate(0.5, normalized: true);
								jObject["p1"] = new JArray
								{
									arc.GetEndPoint(0).X * 304.8,
									arc.GetEndPoint(0).Y * 304.8,
									arc.GetEndPoint(0).Z * 304.8
								};
								jObject["p2"] = new JArray
								{
									arc.GetEndPoint(1).X * 304.8,
									arc.GetEndPoint(1).Y * 304.8,
									arc.GetEndPoint(1).Z * 304.8
								};
								jObject["mid"] = new JArray
								{
									xYZ.X * 304.8,
									xYZ.Y * 304.8,
									xYZ.Z * 304.8
								};
							}
						}
						else
						{
							jObject["type"] = "line";
							jObject["p1"] = new JArray
							{
								line.GetEndPoint(0).X * 304.8,
								line.GetEndPoint(0).Y * 304.8,
								line.GetEndPoint(0).Z * 304.8
							};
							jObject["p2"] = new JArray
							{
								line.GetEndPoint(1).X * 304.8,
								line.GetEndPoint(1).Y * 304.8,
								line.GetEndPoint(1).Z * 304.8
							};
						}
						jArray2.Add(jObject);
					}
					jArray.Add(jArray2);
				}
				modelImportCommandResult_0.Data["boundary_loops"] = jArray;
				modelImportCommandResult_0.Success = true;
			}
			else
			{
				modelImportCommandResult_0.Error = "Khong the lay sketch.";
			}
		}
		else
		{
			modelImportCommandResult_0.Data["boundary_loops"] = new JArray();
			modelImportCommandResult_0.Success = true;
		}
	}

	private static void Q3rLNKIAKXQ(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		double num = jobject_0["elevation"].Value<double>();
		string text = jobject_0["name"].Value<string>();
		double TflPRSqhFHk = num / 304.8;
		Level level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => Math.Abs(l.Elevation - TflPRSqhFHk) < 0.00328);
		if (level != null)
		{
			modelImportCommandResult_0.Data["id"] = level.Id.bqynAg4Pog4();
			modelImportCommandResult_0.Data["name"] = level.Name;
			modelImportCommandResult_0.Success = true;
			return;
		}
		Level level2 = Level.Create(document_0, TflPRSqhFHk);
		try
		{
			level2.Name = text;
		}
		catch
		{
			level2.Name = text + " (2)";
		}
		modelImportCommandResult_0.Data["id"] = level2.Id.bqynAg4Pog4();
		modelImportCommandResult_0.Data["name"] = level2.Name;
		modelImportCommandResult_0.Success = true;
	}

	private static void YbwLNEkdyJ9(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		string name = jobject_0["name"].Value<string>();
		JObject obj = jobject_0["curve"] as JObject;
		JArray jArray = obj["p1"] as JArray;
		JArray jArray2 = obj["p2"] as JArray;
		XYZ endpoint = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
		XYZ endpoint2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
		Line line = Line.CreateBound(endpoint, endpoint2);
		Grid grid = Grid.Create(document_0, line);
		try
		{
			grid.Name = name;
		}
		catch
		{
		}
		modelImportCommandResult_0.Data["id"] = grid.Id.bqynAg4Pog4();
		modelImportCommandResult_0.Success = true;
	}

	private static void yqmLN4TVdMu(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		string HepPR1LCNv7 = jobject_0["sourceTypeName"].Value<string>();
		string text = jobject_0["categoryName"].Value<string>();
		string fx9PR79Q4OL = jobject_0["newTypeName"].Value<string>();
		if (!Enum.TryParse<BuiltInCategory>(text, ignoreCase: true, out var w80PROuvDgG))
		{
			modelImportCommandResult_0.Error = "Khong tim thay category: " + text;
			return;
		}
		ElementType elementType = null;
		if (w80PROuvDgG == BuiltInCategory.OST_Floors || w80PROuvDgG == BuiltInCategory.OST_Walls || w80PROuvDgG == BuiltInCategory.OST_StructuralFoundation)
		{
			elementType = new FilteredElementCollector(document_0).OfCategory(w80PROuvDgG).WhereElementIsElementType().Cast<ElementType>()
				.FirstOrDefault((ElementType x) => x.Name.Equals(HepPR1LCNv7, StringComparison.OrdinalIgnoreCase));
		}
		if (elementType == null)
		{
			elementType = new FilteredElementCollector(document_0).OfCategory(w80PROuvDgG).OfClass(typeof(FamilySymbol)).Cast<ElementType>()
				.FirstOrDefault((ElementType x) => x.Name.Equals(HepPR1LCNv7, StringComparison.OrdinalIgnoreCase) || x.FamilyName.Equals(HepPR1LCNv7, StringComparison.OrdinalIgnoreCase));
			if (elementType == null && (w80PROuvDgG == BuiltInCategory.OST_StructuralFoundation || w80PROuvDgG == BuiltInCategory.OST_Floors))
			{
				elementType = new FilteredElementCollector(document_0).OfCategory(w80PROuvDgG).OfClass(typeof(FloorType)).Cast<ElementType>()
					.FirstOrDefault((ElementType x) => x.Name.Equals(HepPR1LCNv7, StringComparison.OrdinalIgnoreCase) || x.FamilyName.Equals(HepPR1LCNv7, StringComparison.OrdinalIgnoreCase));
			}
		}
		if (elementType != null)
		{
			ElementType elementType2 = new FilteredElementCollector(document_0).WhereElementIsElementType().Cast<ElementType>().FirstOrDefault((ElementType x) => x.Name.Equals(fx9PR79Q4OL, StringComparison.OrdinalIgnoreCase) && x.Category != null && x.Category.Id.bqynAg4Pog4() == (int)w80PROuvDgG);
			if (elementType2 != null)
			{
				modelImportCommandResult_0.Data["id"] = elementType2.Id.bqynAg4Pog4();
				modelImportCommandResult_0.Success = true;
			}
			else
			{
				ElementType elementType3 = elementType.Duplicate(fx9PR79Q4OL);
				modelImportCommandResult_0.Data["id"] = elementType3.Id.bqynAg4Pog4();
				modelImportCommandResult_0.Success = true;
			}
		}
		else
		{
			modelImportCommandResult_0.Error = "Khong tim thay Seed Type nguon '" + HepPR1LCNv7 + "'";
		}
	}

	private static void hBVLNoaAk5y(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		string name = jobject_0["paramName"].Value<string>();
		JToken? jToken = jobject_0["value"];
		object obj;
		if (jToken == null)
		{
			obj = null;
		}
		else
		{
			obj = jToken.ToString();
			if (obj != null)
			{
				goto IL_003e;
			}
		}
		obj = "";
		goto IL_003e;
		IL_003e:
		string text = (string)obj;
		Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
		if (element != null)
		{
			Parameter parameter = element.LookupParameter(name);
			if (parameter == null || parameter.IsReadOnly)
			{
				modelImportCommandResult_0.Success = true;
				return;
			}
			if (parameter.StorageType != StorageType.String)
			{
				if (parameter.StorageType != StorageType.Double)
				{
					int result2;
					if (parameter.StorageType != StorageType.Integer)
					{
						if (parameter.StorageType == StorageType.ElementId && int.TryParse(text, out var result))
						{
							parameter.Set(ElementIdCompat.KSInAEUoaV8(result));
						}
					}
					else if (int.TryParse(text, out result2))
					{
						parameter.Set(result2);
					}
				}
				else
				{
					double num = QnQLNIuwcpp(text);
					parameter.Set(num / 304.8);
				}
			}
			else
			{
				parameter.Set(text);
			}
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Element khong ton tai.";
		}
	}

	private static void Cq2LNkbjLnL(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["typeId"].Value<int>();
		int int_2 = jobject_0["levelId"].Value<int>();
		double x = jobject_0["x"].Value<double>() / 304.8;
		double y = jobject_0["y"].Value<double>() / 304.8;
		double z = jobject_0["z"].Value<double>() / 304.8;
		FamilySymbol familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as FamilySymbol;
		Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
		if (familySymbol != null && level != null)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			XYZ xYZ = new XYZ(x, y, z);
			FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, level, StructuralType.Column);
			try
			{
				if (jobject_0["baseOffset"] != null)
				{
					((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(jobject_0["baseOffset"].Value<double>() / 304.8);
				}
				if (jobject_0["topLevelId"] != null)
				{
					((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(ElementIdCompat.KSInAEUoaV8(jobject_0["topLevelId"].Value<int>()));
				}
				if (jobject_0["topOffset"] != null)
				{
					((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(jobject_0["topOffset"].Value<double>() / 304.8);
				}
			}
			catch
			{
			}
			JToken? jToken = jobject_0["rotation_deg"];
			double num = ((jToken == null) ? 0.0 : jToken.Value<double>());
			if (!(Math.Abs(num) <= 0.001))
			{
				XYZ endpoint = xYZ + XYZ.BasisZ;
				Line axis = Line.CreateBound(xYZ, endpoint);
				ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num * Math.PI / 180.0);
			}
			modelImportCommandResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Symbol hoac Level nguon khong hop le.";
		}
	}

	private static void oq7LNAgbyk1(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["typeId"].Value<int>();
		int int_2 = jobject_0["refLevelId"].Value<int>();
		JObject jObject = jobject_0["curve"] as JObject;
		string text = jObject["type"].Value<string>();
		FamilySymbol familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as FamilySymbol;
		Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
		if (familySymbol == null || level == null)
		{
			modelImportCommandResult_0.Error = "Symbol hoac Level khong hop le.";
			return;
		}
		Curve curve = null;
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		if (!(text == "line"))
		{
			if (text == "arc")
			{
				JArray jArray = jObject["p1"] as JArray;
				JArray jArray2 = jObject["p2"] as JArray;
				JArray jArray3 = jObject["mid"] as JArray;
				xYZ = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
				xYZ2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
				XYZ pointOnArc = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
				curve = Arc.Create(xYZ, xYZ2, pointOnArc);
			}
		}
		else
		{
			JArray jArray4 = jObject["p1"] as JArray;
			JArray jArray5 = jObject["p2"] as JArray;
			xYZ = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
			xYZ2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
			curve = Line.CreateBound(xYZ, xYZ2);
		}
		FamilyInstance familyInstance;
		double value;
		double value2;
		object obj2;
		if (!(curve == null))
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			familyInstance = document_0.Create.NewFamilyInstance(curve, familySymbol, level, StructuralType.Beam);
			try
			{
				StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, 0);
				StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, 1);
			}
			catch
			{
			}
			document_0.Regenerate();
			value = ((jobject_0["startOffset"] != null) ? (jobject_0["startOffset"].Value<double>() / 304.8) : 0.0);
			value2 = ((jobject_0["endOffset"] != null) ? (jobject_0["endOffset"].Value<double>() / 304.8) : 0.0);
			JToken? jToken = jobject_0["z_justification"];
			if (jToken != null)
			{
				obj2 = jToken.ToString();
				if (obj2 != null)
				{
					goto IL_03bd;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Top";
			goto IL_03bd;
		}
		modelImportCommandResult_0.Error = "Duong cong khong duoc ho tro.";
		return;
		IL_03bd:
		string text2 = (string)obj2;
		double value3 = ((jobject_0["z_offset"] != null) ? (jobject_0["z_offset"].Value<double>() / 304.8) : 0.0);
		JToken? jToken2 = jobject_0["y_justification"];
		object obj3;
		if (jToken2 != null)
		{
			obj3 = jToken2.ToString();
			if (obj3 != null)
			{
				goto IL_00ae;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Origin";
		goto IL_00ae;
		IL_00ae:
		double num = ((jobject_0["y_offset"] == null) ? 0.0 : (jobject_0["y_offset"].Value<double>() / 304.8));
		LocationCurve locationCurve = familyInstance.Location as LocationCurve;
		bool flag = false;
		if (locationCurve != null && xYZ != null && xYZ2 != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			flag = endPoint.DistanceTo(xYZ2) < endPoint.DistanceTo(xYZ);
		}
		JToken? jToken3 = jobject_0["mirrored"];
		bool flag2 = jToken3 != null && jToken3.Value<bool>();
		JToken? jToken4 = jobject_0["cross_rotation_deg"];
		double num2 = ((jToken4 != null) ? jToken4.Value<double>() : 0.0);
		int num3 = 1;
		switch (((string)obj3).ToLower())
		{
		case "center":
			num3 = 2;
			break;
		case "right":
			num3 = 3;
			break;
		case "origin":
			num3 = 1;
			break;
		case "left":
			num3 = 0;
			break;
		}
		if (flag2)
		{
			if (num3 != 0)
			{
				if (num3 == 3)
				{
					num3 = 0;
				}
			}
			else
			{
				num3 = 3;
			}
			num = 0.0 - num;
			num2 = 0.0 - num2;
		}
		if (flag)
		{
			((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(value2);
			((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(value);
			if (num3 == 0)
			{
				num3 = 3;
			}
			else if (num3 == 3)
			{
				num3 = 0;
			}
			num = 0.0 - num;
			num2 = 0.0 - num2;
		}
		else
		{
			((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(value);
			((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(value2);
		}
		try
		{
			((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.Set(num3);
			((Element)familyInstance).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.Set(num);
		}
		catch
		{
		}
		try
		{
			string text3 = text2.ToLower();
			int value4 = 0;
			switch (text3)
			{
			case "origin":
				value4 = 1;
				break;
			case "center":
				value4 = 2;
				break;
			case "bottom":
				value4 = 3;
				break;
			}
			((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(value4);
			((Element)familyInstance).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.Set(value3);
		}
		catch
		{
		}
		try
		{
			if ((jobject_0["cross_rotation_deg"] != null) | flag2)
			{
				((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE)?.Set(num2 * Math.PI / 180.0);
			}
		}
		catch
		{
		}
		modelImportCommandResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
		modelImportCommandResult_0.Success = true;
	}

	private static void jXKLNFohfjy(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["typeId"].Value<int>();
		int int_2 = jobject_0["levelId"].Value<int>();
		JToken? jToken = jobject_0["heightOffset"];
		double num = ((jToken == null) ? 0.0 : jToken.Value<double>()) / 304.8;
		FloorType floorType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as FloorType;
		Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
		if (floorType == null || level == null)
		{
			modelImportCommandResult_0.Error = "FloorType hoac Level khong hop le.";
			return;
		}
		JArray obj = jobject_0["boundary_loops"] as JArray;
		List<CurveLoop> list = new List<CurveLoop>();
		foreach (JArray item in obj)
		{
			CurveLoop curveLoop = new CurveLoop();
			foreach (JObject item2 in item)
			{
				string text = item2["type"].Value<string>();
				Curve curve = null;
				if (text == "line")
				{
					JArray jArray2 = item2["p1"] as JArray;
					JArray jArray3 = item2["p2"] as JArray;
					XYZ endpoint = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
					XYZ endpoint2 = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
					curve = Line.CreateBound(endpoint, endpoint2);
				}
				else if (text == "arc")
				{
					JArray jArray4 = item2["p1"] as JArray;
					JArray jArray5 = item2["p2"] as JArray;
					JArray jArray6 = item2["mid"] as JArray;
					XYZ end = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
					XYZ end2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
					XYZ pointOnArc = new XYZ(jArray6[0].Value<double>() / 304.8, jArray6[1].Value<double>() / 304.8, jArray6[2].Value<double>() / 304.8);
					curve = Arc.Create(end, end2, pointOnArc);
				}
				if (curve != null)
				{
					curveLoop.Append(curve);
				}
			}
			list.Add(curveLoop);
		}
		Floor floor = Floor.Create(document_0, list, floorType.Id, level.Id);
		try
		{
			((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL)?.Set(1);
		}
		catch
		{
		}
		if (num != 0.0)
		{
			((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(num);
		}
		modelImportCommandResult_0.Data["id"] = floor.Id.bqynAg4Pog4();
		modelImportCommandResult_0.Success = true;
	}

	private static void F62LNYbP1px(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["typeId"].Value<int>();
		int int_2 = jobject_0["levelId"].Value<int>();
		JObject jObject = jobject_0["curve"] as JObject;
		string text = jObject["type"].Value<string>();
		WallType wallType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as WallType;
		Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
		if (wallType == null || level == null)
		{
			modelImportCommandResult_0.Error = "WallType hoac Level khong hop le.";
			return;
		}
		Curve curve = null;
		if (!(text == "line"))
		{
			if (text == "arc")
			{
				JArray jArray = jObject["p1"] as JArray;
				JArray jArray2 = jObject["p2"] as JArray;
				JArray jArray3 = jObject["mid"] as JArray;
				XYZ end = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
				XYZ end2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
				XYZ pointOnArc = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
				curve = Arc.Create(end, end2, pointOnArc);
			}
		}
		else
		{
			JArray jArray4 = jObject["p1"] as JArray;
			JArray jArray5 = jObject["p2"] as JArray;
			XYZ endpoint = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
			XYZ endpoint2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
			curve = Line.CreateBound(endpoint, endpoint2);
		}
		if (!(curve == null))
		{
			JToken? jToken = jobject_0["height"];
			double height = ((jToken != null) ? jToken.Value<double>() : 3000.0) / 304.8;
			JToken? jToken2 = jobject_0["baseOffset"];
			double offset = ((jToken2 == null) ? 0.0 : jToken2.Value<double>()) / 304.8;
			Wall wall = Wall.Create(document_0, curve, wallType.Id, level.Id, height, offset, flip: false, structural: true);
			try
			{
				if (jobject_0["topLevelId"] != null)
				{
					((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(ElementIdCompat.KSInAEUoaV8(jobject_0["topLevelId"].Value<int>()));
				}
				if (jobject_0["topOffset"] != null)
				{
					((Element)wall).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(jobject_0["topOffset"].Value<double>() / 304.8);
				}
			}
			catch
			{
			}
			modelImportCommandResult_0.Data["id"] = wall.Id.bqynAg4Pog4();
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Duong cong vach khong duoc ho tro.";
		}
	}

	private static void A4eLNdiwoWi(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["typeId"].Value<int>();
		int int_2 = jobject_0["levelId"].Value<int>();
		double x = jobject_0["x"].Value<double>() / 304.8;
		double y = jobject_0["y"].Value<double>() / 304.8;
		double z = jobject_0["z"].Value<double>() / 304.8;
		FamilySymbol familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as FamilySymbol;
		Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
		if (familySymbol != null && level != null)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			XYZ xYZ = new XYZ(x, y, z);
			FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, level, StructuralType.Footing);
			try
			{
				if (jobject_0["heightOffset"] != null)
				{
					((Element)familyInstance).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(jobject_0["heightOffset"].Value<double>() / 304.8);
				}
			}
			catch
			{
			}
			JToken? jToken = jobject_0["rotation_deg"];
			double num = ((jToken != null) ? jToken.Value<double>() : 0.0);
			if (!(Math.Abs(num) <= 0.001))
			{
				XYZ endpoint = xYZ + XYZ.BasisZ;
				Line axis = Line.CreateBound(xYZ, endpoint);
				ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num * Math.PI / 180.0);
			}
			modelImportCommandResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Symbol hoac Level mong khong hop le.";
		}
	}

	private static void TLhLNp2RdIn(object object_1, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		View activeView = document_0.ActiveView;
		if (activeView != null)
		{
			IList<Element> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
			IList<Element> list3 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
			IList<Element> list4 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().ToElements();
			IList<Element> list5 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
			List<Element> list6 = new List<Element>();
			list6.AddRange(list);
			list6.AddRange(list2);
			list6.AddRange(list3);
			list6.AddRange(list4);
			list6.AddRange(list5);
			int num = 0;
			for (int i = 0; i < list6.Count; i++)
			{
				Element element = list6[i];
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				for (int j = i + 1; j < list6.Count; j++)
				{
					Element element2 = list6[j];
					BoundingBoxXYZ boundingBoxXYZ2 = element2.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null && !(boundingBoxXYZ.Max.X < boundingBoxXYZ2.Min.X) && !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X) && !(boundingBoxXYZ.Max.Y < boundingBoxXYZ2.Min.Y) && !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y) && !(boundingBoxXYZ.Max.Z < boundingBoxXYZ2.Min.Z) && !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z) && !JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
					{
						try
						{
							JoinGeometryUtils.JoinGeometry(document_0, element, element2);
							num++;
						}
						catch
						{
						}
					}
				}
			}
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern() != null && x.GetFillPattern().IsSolidFill);
			int num2 = 0;
			if (fillPatternElement != null)
			{
				Color color_ = new Color(235, 94, 85);
				Color color_2 = new Color(244, 162, 97);
				Color color_3 = new Color(42, 157, 143);
				Color color_4 = new Color(38, 70, 83);
				Color color_5 = new Color(100, 110, 120);
				OverrideGraphicSettings overrideGraphicSettings = zUFLNtT9EDv(color_, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings2 = zUFLNtT9EDv(color_2, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings3 = zUFLNtT9EDv(color_3, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings4 = zUFLNtT9EDv(color_4, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings5 = zUFLNtT9EDv(color_5, fillPatternElement.Id);
				foreach (Element item in list)
				{
					try
					{
						activeView.SetElementOverrides(item.Id, overrideGraphicSettings);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item2 in list2)
				{
					try
					{
						activeView.SetElementOverrides(item2.Id, overrideGraphicSettings2);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item3 in list3)
				{
					try
					{
						activeView.SetElementOverrides(item3.Id, overrideGraphicSettings3);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item4 in list4)
				{
					try
					{
						activeView.SetElementOverrides(item4.Id, overrideGraphicSettings4);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item5 in list5)
				{
					try
					{
						activeView.SetElementOverrides(item5.Id, overrideGraphicSettings5);
						num2++;
					}
					catch
					{
					}
				}
			}
			modelImportCommandResult_0.Data["joined_count"] = num;
			modelImportCommandResult_0.Data["colored_count"] = num2;
			modelImportCommandResult_0.Success = true;
		}
		else
		{
			modelImportCommandResult_0.Error = "Khong co Active View.";
		}
	}

	private static OverrideGraphicSettings zUFLNtT9EDv(Color color_0, ElementId elementId_0)
	{
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId_0);
		overrideGraphicSettings.SetSurfaceForegroundPatternColor(color_0);
		overrideGraphicSettings.SetCutForegroundPatternId(elementId_0);
		overrideGraphicSettings.SetCutForegroundPatternColor(color_0);
		return overrideGraphicSettings;
	}

	private static void WkJLNznf7gl(JObject jobject_0, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		int int_ = jobject_0["elementId"].Value<int>();
		if (!(jobject_0["parameters"] is JObject jObject))
		{
			return;
		}
		Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
		if (element == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<string, JToken> item in jObject)
		{
			string key = item.Key;
			if (!(item.Value is JObject jObject2))
			{
				continue;
			}
			JToken? jToken = jObject2["isReadOnly"];
			if (jToken != null && jToken.Value<bool>())
			{
				continue;
			}
			Parameter parameter = element.LookupParameter(key);
			if (parameter == null || parameter.IsReadOnly || !cITLcVGjxJ6(parameter))
			{
				continue;
			}
			JToken? jToken2 = jObject2["storageType"];
			string text = ((jToken2 == null) ? null : jToken2.Value<string>());
			JToken jToken3 = jObject2["value"];
			if (jToken3 == null || jToken3.Type == JTokenType.Null)
			{
				continue;
			}
			bool flag = false;
			try
			{
				switch (text)
				{
				case "String":
					flag = parameter.Set(jToken3.Value<string>());
					break;
				case "Integer":
					flag = parameter.Set(jToken3.Value<int>());
					break;
				case "ElementId":
				{
					int int_2 = jToken3.Value<int>();
					flag = parameter.Set(ElementIdCompat.KSInAEUoaV8(int_2));
					break;
				}
				case "Double":
					flag = parameter.Set(jToken3.Value<double>());
					break;
				}
			}
			catch
			{
			}
			if (flag)
			{
				num++;
			}
		}
		modelImportCommandResult_0.Data["success_count"] = num;
		modelImportCommandResult_0.Success = true;
	}

	private static bool cITLcVGjxJ6(object object_1)
	{
		try
		{
			if (((APIObject)object_1).IsReadOnly)
			{
				return false;
			}
			if (((Parameter)object_1).Id.bqynAg4Pog4() > 0)
			{
				return true;
			}
			if (((Parameter)object_1).Definition is InternalDefinition { BuiltInParameter: var builtInParameter })
			{
				switch (builtInParameter)
				{
				case BuiltInParameter.ALL_MODEL_IMAGE:
				case BuiltInParameter.ALL_MODEL_MODEL:
				case BuiltInParameter.ALL_MODEL_MANUFACTURER:
				case BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS:
				case BuiltInParameter.ALL_MODEL_TYPE_COMMENTS:
				case BuiltInParameter.ALL_MODEL_URL:
				case BuiltInParameter.ALL_MODEL_DESCRIPTION:
				case BuiltInParameter.SYMBOL_NAME_PARAM:
				case BuiltInParameter.DOOR_COST:
				case BuiltInParameter.DOOR_NUMBER:
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static string hhqLcniDMn3(UIApplication uiapplication_0, string string_0, List<string> list_0, string string_1, Action<string> action_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		action_0?.Invoke("Bat dau export mo hinh...");
		JObject jObject = (ooQLN5XS2OG("revit_get_document_info", new JObject(), uiapplication_0, document).Data["info"] as JObject) ?? new JObject();
		JArray jArray = (ooQLN5XS2OG("revit_get_levels", new JObject(), uiapplication_0, document).Data["levels"] as JArray) ?? new JArray();
		action_0?.Invoke($"Da lay {jArray.Count} Levels.");
		JArray jArray2 = (ooQLN5XS2OG("revit_get_grids", new JObject(), uiapplication_0, document).Data["grids"] as JArray) ?? new JArray();
		action_0?.Invoke($"Da lay {jArray2.Count} Grids.");
		JObject jObject2 = new JObject { ["schema_version"] = "1.0" };
		JObject jObject3 = new JObject { ["revit_version"] = uiapplication_0.Application.VersionNumber };
		JToken? jToken = jObject["title"];
		object obj;
		if (jToken != null)
		{
			obj = jToken.Value<string>();
			if (obj != null)
			{
				goto IL_0114;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unknown.rvt";
		goto IL_0114;
		IL_0114:
		jObject3["file_name"] = (string?)obj;
		jObject3["export_time"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");
		jObject3["project_base_point"] = new JArray { 0, 0, 0 };
		jObject3["survey_point"] = new JArray { 0, 0, 0 };
		jObject3["true_north_angle_deg"] = 0;
		jObject2["source"] = jObject3;
		jObject2["units"] = "mm";
		jObject2["levels"] = new JArray(jArray.Select((JToken l) => new JObject
		{
			["id"] = l["id"],
			["name"] = l["name"],
			["elevation"] = l["elevation"]
		}));
		jObject2["grids"] = new JArray();
		jObject2["type_catalog"] = new JObject
		{
			["columns"] = new JArray(),
			["beams"] = new JArray(),
			["floors"] = new JArray(),
			["walls"] = new JArray(),
			["foundations"] = new JArray()
		};
		jObject2["columns"] = new JArray();
		jObject2["beams"] = new JArray();
		jObject2["floors"] = new JArray();
		jObject2["walls"] = new JArray();
		jObject2["foundations"] = new JArray();
		jObject2["direct_shapes"] = new JArray();
		jObject2["unsupported"] = new JArray();
		JObject jObject4 = jObject2;
		foreach (JToken item in jArray2)
		{
			if (item["start_x"] == null || item["end_x"] == null)
			{
				((JArray)jObject4["unsupported"]).Add(new JObject
				{
					["source_id"] = item["id"],
					["category"] = "Grids",
					["reason"] = "multi-segment or curved grid",
					["name_hint"] = item["name"]
				});
				continue;
			}
			((JArray)jObject4["grids"]).Add(new JObject
			{
				["id"] = item["id"],
				["name"] = item["name"],
				["curve"] = new JObject
				{
					["type"] = "line",
					["p1"] = new JArray
					{
						item["start_x"],
						item["start_y"],
						item["start_z"]
					},
					["p2"] = new JArray
					{
						item["end_x"],
						item["end_y"],
						item["end_z"]
					}
				}
			});
		}
		ICollection<ElementId> collection;
		if (string_1 == "Selection")
		{
			collection = uiapplication_0.ActiveUIDocument.Selection.GetElementIds();
		}
		else
		{
			collection = ((string_1 == "ActiveView") ? new FilteredElementCollector(document, document.ActiveView.Id).WhereElementIsNotElementType().ToElementIds() : new FilteredElementCollector(document).WhereElementIsNotElementType().ToElementIds());
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int int_ = 0;
		foreach (ElementId item2 in collection)
		{
			Element element = document.GetElement(item2);
			if (element == null || element.Category == null)
			{
				continue;
			}
			string text = element.Category.BuiltInCategory.ToString();
			int num6 = element.Id.bqynAg4Pog4();
			bool flag = false;
			if (!(text == "OST_StructuralColumns") || !list_0.Contains("Columns"))
			{
				if (!(text == "OST_StructuralFraming") || !list_0.Contains("Beams"))
				{
					if (!(text == "OST_Floors") || !list_0.Contains("Floors"))
					{
						if (!(text == "OST_Walls") || !list_0.Contains("Walls"))
						{
							if (text == "OST_StructuralFoundation" && list_0.Contains("Foundations"))
							{
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			if (!((element is FamilyInstance { Symbol: var symbol } && symbol != null && symbol.Family?.IsInPlace == true) | (element is DirectShape)))
			{
				if (!(text == "OST_StructuralColumns"))
				{
					if (!(text == "OST_StructuralFraming") || !list_0.Contains("Beams"))
					{
						if (!(text == "OST_Floors") || !list_0.Contains("Floors"))
						{
							if (!(text == "OST_Walls") || !list_0.Contains("Walls"))
							{
								if (!(text == "OST_StructuralFoundation") || !list_0.Contains("Foundations"))
								{
									continue;
								}
								try
								{
									ModelImportCommandResult modelImportCommandResult = ooQLN5XS2OG("revit_get_element_geometry", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
									ModelImportCommandResult modelImportCommandResult2 = ooQLN5XS2OG("revit_get_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
									JObject jObject5 = (modelImportCommandResult.Data["geometry"] as JObject) ?? new JObject();
									JObject jObject6 = (modelImportCommandResult2.Data["parameters"] as JObject) ?? new JObject();
									JToken? jToken2 = jObject6["Family"];
									object obj2;
									if (jToken2 != null)
									{
										obj2 = jToken2.ToString();
										if (obj2 != null)
										{
											goto IL_070f;
										}
									}
									else
									{
										obj2 = null;
									}
									obj2 = "";
									goto IL_070f;
									IL_08e5:
									object obj3;
									int? num7 = KGyLN8VjbWL((string)obj3, jArray);
									JToken? jToken3 = jObject6["Height Offset From Level"];
									object obj4;
									if (jToken3 != null)
									{
										obj4 = jToken3.ToString();
										if (obj4 != null)
										{
											goto IL_090b;
										}
									}
									else
									{
										obj4 = null;
									}
									obj4 = jObject6["Offset"]?.ToString();
									goto IL_090b;
									IL_0b8a:
									object obj5;
									int? num8 = KGyLN8VjbWL((string)obj5, jArray);
									JObject value = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
									JArray jArray3;
									object obj6;
									if (jArray3.Count != 0)
									{
										JToken? jToken4 = jObject6["Thickness"];
										if (jToken4 != null)
										{
											obj6 = jToken4.ToString();
											if (obj6 != null)
											{
												goto IL_0bfe;
											}
										}
										else
										{
											obj6 = null;
										}
										JToken? jToken5 = jObject6["Default Thickness"];
										if (jToken5 != null)
										{
											obj6 = jToken5.ToString();
											if (obj6 != null)
											{
												goto IL_0bfe;
											}
										}
										else
										{
											obj6 = null;
										}
										obj6 = jObject6["Width"]?.ToString();
										goto IL_0bfe;
									}
									((JArray)jObject4["unsupported"]).Add(new JObject
									{
										["source_id"] = num6,
										["category"] = "Foundations",
										["reason"] = "cannot extract foundation slab loops",
										["name_hint"] = modelImportCommandResult2.Data["name"]?.ToString()
									});
									continue;
									IL_076d:
									object obj7;
									double num9 = QnQLNIuwcpp((string)obj7);
									JToken? jToken6 = jObject6["Thickness"];
									object obj8;
									if (jToken6 != null)
									{
										obj8 = jToken6.ToString();
										if (obj8 != null)
										{
											goto IL_0792;
										}
									}
									else
									{
										obj8 = null;
									}
									JToken? jToken7 = jObject6["Default Thickness"];
									if (jToken7 != null)
									{
										obj8 = jToken7.ToString();
										if (obj8 != null)
										{
											goto IL_0792;
										}
									}
									else
									{
										obj8 = null;
									}
									obj8 = jObject6["Height"]?.ToString();
									goto IL_0792;
									IL_0ab0:
									num5++;
									continue;
									IL_0748:
									object obj9;
									double num10 = QnQLNIuwcpp((string)obj9);
									JToken? jToken8 = jObject6["Length"];
									if (jToken8 != null)
									{
										obj7 = jToken8.ToString();
										if (obj7 != null)
										{
											goto IL_076d;
										}
									}
									else
									{
										obj7 = null;
									}
									obj7 = jObject6["h"]?.ToString();
									goto IL_076d;
									IL_07e7:
									double num11;
									string bjlPRdpiV17 = $"FOUNDATION_R_{num10}x{num9}x{num11}";
									string text2;
									if (text2.ToLower().Contains("pile") || text2.ToLower().Contains("cọc") || text2.ToLower().Contains("coc"))
									{
										bjlPRdpiV17 = "PILE_" + text2 + "_" + modelImportCommandResult2.Data["name"];
									}
									JArray jArray4 = (JArray)jObject4["type_catalog"]["foundations"];
									if (!jArray4.Any((JToken f) => f["key"]?.ToString() == bjlPRdpiV17))
									{
										jArray4.Add(new JObject
										{
											["key"] = bjlPRdpiV17,
											["width"] = num10,
											["length"] = num9,
											["thickness"] = num11,
											["material_hint"] = G18LcL6ruQk(element, document),
											["source_family"] = text2,
											["source_type"] = modelImportCommandResult2.Data["name"]?.ToString(),
											["class_name"] = "FamilySymbol",
											["is_slab"] = false
										});
									}
									JToken? jToken9 = jObject6["Associated Level"];
									if (jToken9 != null)
									{
										obj3 = jToken9.ToString();
										if (obj3 != null)
										{
											goto IL_08e5;
										}
									}
									else
									{
										obj3 = null;
									}
									obj3 = jObject6["Level"]?.ToString();
									goto IL_08e5;
									IL_07ce:
									object obj10;
									Match match = Regex.Match((string)obj10, "(\\d+)\\s*[xX*]\\s*(\\d+)");
									if (match.Success)
									{
										num10 = double.Parse(match.Groups[1].Value);
										num9 = double.Parse(match.Groups[2].Value);
									}
									goto IL_07e7;
									IL_070f:
									text2 = (string)obj2;
									if (!(element is Floor) && !text2.ToLower().Contains("slab") && !text2.ToLower().Contains("đài") && !text2.ToLower().Contains("dai"))
									{
										JToken? jToken10 = jObject6["Width"];
										if (jToken10 != null)
										{
											obj9 = jToken10.ToString();
											if (obj9 != null)
											{
												goto IL_0748;
											}
										}
										else
										{
											obj9 = null;
										}
										obj9 = jObject6["b"]?.ToString();
										goto IL_0748;
									}
									jArray3 = (ooQLN5XS2OG("revit_get_floor_boundary", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["boundary_loops"] as JArray) ?? new JArray();
									JToken? jToken11 = jObject6["Associated Level"];
									if (jToken11 != null)
									{
										obj5 = jToken11.ToString();
										if (obj5 != null)
										{
											goto IL_0b8a;
										}
									}
									else
									{
										obj5 = null;
									}
									JToken? jToken12 = jObject6["Reference Level"];
									if (jToken12 != null)
									{
										obj5 = jToken12.ToString();
										if (obj5 != null)
										{
											goto IL_0b8a;
										}
									}
									else
									{
										obj5 = null;
									}
									obj5 = jObject6["Level"]?.ToString();
									goto IL_0b8a;
									IL_090b:
									double num12 = QnQLNIuwcpp((string)obj4);
									JToken? jToken13 = jObject5["rotation"];
									double num13 = Math.Round(((jToken13 == null) ? 0.0 : jToken13.Value<double>()) * 180.0 / Math.PI);
									JObject value2 = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
									JArray jArray5 = (JArray)jObject4["foundations"];
									JObject jObject7 = new JObject
									{
										["source_id"] = num6,
										["type_key"] = bjlPRdpiV17
									};
									JArray jArray6 = new JArray();
									JToken? jToken14 = jObject5["x"];
									jArray6.Add(Math.Round((jToken14 == null) ? 0.0 : jToken14.Value<double>()));
									JToken? jToken15 = jObject5["y"];
									jArray6.Add(Math.Round((jToken15 == null) ? 0.0 : jToken15.Value<double>()));
									JToken? jToken16 = jObject5["z"];
									jArray6.Add(Math.Round((jToken16 == null) ? 0.0 : jToken16.Value<double>()));
									jObject7["point"] = jArray6;
									jObject7["level_id"] = num7;
									jObject7["height_offset"] = num12;
									jObject7["rotation_deg"] = num13;
									jObject7["is_slab"] = false;
									jObject7["parameters"] = value2;
									jArray5.Add(jObject7);
									goto IL_0ab0;
									IL_0bfe:
									double num14 = QnQLNIuwcpp((string)obj6);
									string xcFPRFiiq1e = $"FOUNDATION_SLAB_R_{num14}";
									JArray jArray7 = (JArray)jObject4["type_catalog"]["foundations"];
									if (!jArray7.Any((JToken f) => f["key"]?.ToString() == xcFPRFiiq1e))
									{
										jArray7.Add(new JObject
										{
											["key"] = xcFPRFiiq1e,
											["thickness"] = num14,
											["material_hint"] = G18LcL6ruQk(element, document),
											["source_family"] = text2,
											["source_type"] = modelImportCommandResult2.Data["name"]?.ToString(),
											["class_name"] = "FloorType",
											["is_slab"] = true
										});
									}
									double num15 = QnQLNIuwcpp(jObject6["Height Offset From Level"]?.ToString());
									((JArray)jObject4["foundations"]).Add(new JObject
									{
										["source_id"] = num6,
										["type_key"] = xcFPRFiiq1e,
										["level_id"] = num8,
										["height_offset"] = num15,
										["boundary_loops"] = jArray3,
										["is_slab"] = true,
										["parameters"] = value
									});
									goto IL_0ab0;
									IL_0792:
									num11 = QnQLNIuwcpp((string)obj8);
									if (num10 == 0.0 || num9 == 0.0)
									{
										JToken? jToken17 = modelImportCommandResult2.Data["name"];
										if (jToken17 != null)
										{
											obj10 = jToken17.ToString();
											if (obj10 != null)
											{
												goto IL_07ce;
											}
										}
										else
										{
											obj10 = null;
										}
										obj10 = "";
										goto IL_07ce;
									}
									goto IL_07e7;
								}
								catch (Exception ex)
								{
									action_0?.Invoke($"Loi khi export Mong/Coc {num6}: {ex.Message}");
								}
								continue;
							}
							try
							{
								ModelImportCommandResult modelImportCommandResult3 = ooQLN5XS2OG("revit_get_element_geometry", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
								ModelImportCommandResult modelImportCommandResult4 = ooQLN5XS2OG("revit_get_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
								JObject jObject8 = (modelImportCommandResult3.Data["geometry"] as JObject) ?? new JObject();
								JObject jObject9 = (modelImportCommandResult4.Data["parameters"] as JObject) ?? new JObject();
								JToken? jToken18 = jObject8["locationType"];
								object obj11;
								if (jToken18 != null)
								{
									obj11 = jToken18.ToString();
									if (obj11 != null)
									{
										goto IL_2e5d;
									}
								}
								else
								{
									obj11 = null;
								}
								obj11 = "";
								goto IL_2e5d;
								IL_2e5d:
								string text3 = (string)obj11;
								JObject jObject10 = null;
								if (!(text3 == "Line"))
								{
									if (text3 == "Arc")
									{
										JToken jToken19 = jObject8["mid_x"] ?? jObject8["center_x"];
										JToken jToken20 = jObject8["mid_y"] ?? jObject8["center_y"];
										JToken jToken21 = jObject8["mid_z"] ?? jObject8["center_z"];
										JObject jObject11 = new JObject { ["type"] = "arc" };
										JArray jArray8 = new JArray();
										JToken? jToken22 = jObject8["start_x"];
										jArray8.Add(Math.Round((jToken22 == null) ? 0.0 : jToken22.Value<double>()));
										JToken? jToken23 = jObject8["start_y"];
										jArray8.Add(Math.Round((jToken23 == null) ? 0.0 : jToken23.Value<double>()));
										JToken? jToken24 = jObject8["start_z"];
										jArray8.Add(Math.Round((jToken24 == null) ? 0.0 : jToken24.Value<double>()));
										jObject11["p1"] = jArray8;
										JArray jArray9 = new JArray();
										JToken? jToken25 = jObject8["end_x"];
										jArray9.Add(Math.Round((jToken25 == null) ? 0.0 : jToken25.Value<double>()));
										JToken? jToken26 = jObject8["end_y"];
										jArray9.Add(Math.Round((jToken26 == null) ? 0.0 : jToken26.Value<double>()));
										JToken? jToken27 = jObject8["end_z"];
										jArray9.Add(Math.Round((jToken27 == null) ? 0.0 : jToken27.Value<double>()));
										jObject11["p2"] = jArray9;
										jObject11["mid"] = new JArray
										{
											Math.Round((jToken19 == null) ? 0.0 : jToken19.Value<double>()),
											Math.Round((jToken20 == null) ? 0.0 : jToken20.Value<double>()),
											Math.Round((jToken21 == null) ? 0.0 : jToken21.Value<double>())
										};
										jObject10 = jObject11;
									}
								}
								else
								{
									JObject jObject12 = new JObject { ["type"] = "line" };
									JArray jArray10 = new JArray();
									JToken? jToken28 = jObject8["start_x"];
									jArray10.Add(Math.Round((jToken28 == null) ? 0.0 : jToken28.Value<double>()));
									JToken? jToken29 = jObject8["start_y"];
									jArray10.Add(Math.Round((jToken29 == null) ? 0.0 : jToken29.Value<double>()));
									JToken? jToken30 = jObject8["start_z"];
									jArray10.Add(Math.Round((jToken30 == null) ? 0.0 : jToken30.Value<double>()));
									jObject12["p1"] = jArray10;
									JArray jArray11 = new JArray();
									JToken? jToken31 = jObject8["end_x"];
									jArray11.Add(Math.Round((jToken31 == null) ? 0.0 : jToken31.Value<double>()));
									JToken? jToken32 = jObject8["end_y"];
									jArray11.Add(Math.Round((jToken32 == null) ? 0.0 : jToken32.Value<double>()));
									JToken? jToken33 = jObject8["end_z"];
									jArray11.Add(Math.Round((jToken33 == null) ? 0.0 : jToken33.Value<double>()));
									jObject12["p2"] = jArray11;
									jObject10 = jObject12;
								}
								if (jObject10 != null)
								{
									double num16 = QnQLNIuwcpp(jObject9["Width"]?.ToString());
									string yGpPRkeguLi = $"WALL_R_{num16}";
									JArray jArray12 = (JArray)jObject4["type_catalog"]["walls"];
									if (!jArray12.Any((JToken w) => w["key"]?.ToString() == yGpPRkeguLi))
									{
										jArray12.Add(new JObject
										{
											["key"] = yGpPRkeguLi,
											["thickness"] = num16,
											["material_hint"] = G18LcL6ruQk(element, document),
											["source_type"] = modelImportCommandResult4.Data["name"]?.ToString()
										});
									}
									int? num17 = KGyLN8VjbWL(jObject9["Base Constraint"]?.ToString(), jArray);
									int? num18 = KGyLN8VjbWL(jObject9["Top Constraint"]?.ToString(), jArray);
									double num19 = QnQLNIuwcpp(jObject9["Base Offset"]?.ToString());
									double num20 = QnQLNIuwcpp(jObject9["Top Offset"]?.ToString());
									double num21 = QnQLNIuwcpp(jObject9["Unconnected Height"]?.ToString());
									JObject value3 = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
									((JArray)jObject4["walls"]).Add(new JObject
									{
										["source_id"] = num6,
										["type_key"] = yGpPRkeguLi,
										["curve"] = jObject10,
										["base_level_id"] = num17,
										["top_level_id"] = num18,
										["base_offset"] = num19,
										["top_offset"] = num20,
										["unconnected_height"] = num21,
										["parameters"] = value3
									});
									num4++;
								}
								else
								{
									((JArray)jObject4["unsupported"]).Add(new JObject
									{
										["source_id"] = num6,
										["category"] = "Walls",
										["reason"] = "unsupported profile or slanted wall",
										["name_hint"] = modelImportCommandResult4.Data["name"]?.ToString()
									});
								}
							}
							catch (Exception ex2)
							{
								action_0?.Invoke($"Loi khi export Vach {num6}: {ex2.Message}");
							}
							continue;
						}
						try
						{
							ModelImportCommandResult modelImportCommandResult5 = ooQLN5XS2OG("revit_get_floor_boundary", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
							ModelImportCommandResult modelImportCommandResult6 = ooQLN5XS2OG("revit_get_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
							JArray jArray13 = (modelImportCommandResult5.Data["boundary_loops"] as JArray) ?? new JArray();
							JObject jObject13 = (modelImportCommandResult6.Data["parameters"] as JObject) ?? new JObject();
							object obj12;
							if (jArray13.Count != 0)
							{
								JToken? jToken34 = jObject13["Thickness"];
								if (jToken34 != null)
								{
									obj12 = jToken34.ToString();
									if (obj12 != null)
									{
										goto IL_2a3a;
									}
								}
								else
								{
									obj12 = null;
								}
								JToken? jToken35 = jObject13["Default Thickness"];
								if (jToken35 != null)
								{
									obj12 = jToken35.ToString();
									if (obj12 != null)
									{
										goto IL_2a3a;
									}
								}
								else
								{
									obj12 = null;
								}
								obj12 = jObject13["Width"]?.ToString();
								goto IL_2a3a;
							}
							((JArray)jObject4["unsupported"]).Add(new JObject
							{
								["source_id"] = num6,
								["category"] = "Floors",
								["reason"] = "cannot extract floor boundary loops (possibly edited shape or sloped)",
								["name_hint"] = modelImportCommandResult6.Data["name"]?.ToString()
							});
							continue;
							IL_2a3a:
							double num22 = QnQLNIuwcpp((string)obj12);
							string yWDPR4ZVI51 = $"FLOOR_R_{num22}";
							JArray jArray14 = (JArray)jObject4["type_catalog"]["floors"];
							if (!jArray14.Any((JToken f) => f["key"]?.ToString() == yWDPR4ZVI51))
							{
								jArray14.Add(new JObject
								{
									["key"] = yWDPR4ZVI51,
									["thickness"] = num22,
									["material_hint"] = G18LcL6ruQk(element, document),
									["source_type"] = modelImportCommandResult6.Data["name"]?.ToString()
								});
							}
							int? num23 = KGyLN8VjbWL(jObject13["Level"]?.ToString(), jArray);
							double num24 = QnQLNIuwcpp(jObject13["Height Offset From Level"]?.ToString());
							JObject value4 = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
							((JArray)jObject4["floors"]).Add(new JObject
							{
								["source_id"] = num6,
								["type_key"] = yWDPR4ZVI51,
								["level_id"] = num23,
								["height_offset"] = num24,
								["boundary_loops"] = jArray13,
								["parameters"] = value4
							});
							num3++;
						}
						catch (Exception ex3)
						{
							action_0?.Invoke($"Loi khi export San {num6}: {ex3.Message}");
						}
						continue;
					}
					try
					{
						ModelImportCommandResult modelImportCommandResult7 = ooQLN5XS2OG("revit_get_element_geometry", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
						ModelImportCommandResult modelImportCommandResult8 = ooQLN5XS2OG("revit_get_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
						JObject jObject14 = (modelImportCommandResult7.Data["geometry"] as JObject) ?? new JObject();
						JObject jObject15 = (modelImportCommandResult8.Data["parameters"] as JObject) ?? new JObject();
						JToken? jToken36 = jObject15["b"];
						object obj13;
						if (jToken36 != null)
						{
							obj13 = jToken36.ToString();
							if (obj13 != null)
							{
								goto IL_1c68;
							}
						}
						else
						{
							obj13 = null;
						}
						JToken? jToken37 = jObject15["Width"];
						if (jToken37 != null)
						{
							obj13 = jToken37.ToString();
							if (obj13 != null)
							{
								goto IL_1c68;
							}
						}
						else
						{
							obj13 = null;
						}
						obj13 = jObject15["b (mm)"]?.ToString();
						goto IL_1c68;
						IL_1f26:
						object obj14;
						string text4 = (string)obj14;
						JObject jObject16 = null;
						if (!(text4 == "Line"))
						{
							if (text4 == "Arc")
							{
								JToken jToken38 = jObject14["mid_x"] ?? jObject14["center_x"];
								JToken jToken39 = jObject14["mid_y"] ?? jObject14["center_y"];
								JToken jToken40 = jObject14["mid_z"] ?? jObject14["center_z"];
								JObject jObject17 = new JObject { ["type"] = "arc" };
								JArray jArray15 = new JArray();
								JToken? jToken41 = jObject14["start_x"];
								jArray15.Add(Math.Round((jToken41 == null) ? 0.0 : jToken41.Value<double>()));
								JToken? jToken42 = jObject14["start_y"];
								jArray15.Add(Math.Round((jToken42 == null) ? 0.0 : jToken42.Value<double>()));
								JToken? jToken43 = jObject14["start_z"];
								jArray15.Add(Math.Round((jToken43 == null) ? 0.0 : jToken43.Value<double>()));
								jObject17["p1"] = jArray15;
								JArray jArray16 = new JArray();
								JToken? jToken44 = jObject14["end_x"];
								jArray16.Add(Math.Round((jToken44 == null) ? 0.0 : jToken44.Value<double>()));
								JToken? jToken45 = jObject14["end_y"];
								jArray16.Add(Math.Round((jToken45 == null) ? 0.0 : jToken45.Value<double>()));
								JToken? jToken46 = jObject14["end_z"];
								jArray16.Add(Math.Round((jToken46 == null) ? 0.0 : jToken46.Value<double>()));
								jObject17["p2"] = jArray16;
								jObject17["mid"] = new JArray
								{
									Math.Round((jToken38 == null) ? 0.0 : jToken38.Value<double>()),
									Math.Round((jToken39 == null) ? 0.0 : jToken39.Value<double>()),
									Math.Round((jToken40 == null) ? 0.0 : jToken40.Value<double>())
								};
								jObject16 = jObject17;
							}
						}
						else
						{
							JObject jObject18 = new JObject { ["type"] = "line" };
							JArray jArray17 = new JArray();
							JToken? jToken47 = jObject14["start_x"];
							jArray17.Add(Math.Round((jToken47 == null) ? 0.0 : jToken47.Value<double>()));
							JToken? jToken48 = jObject14["start_y"];
							jArray17.Add(Math.Round((jToken48 == null) ? 0.0 : jToken48.Value<double>()));
							JToken? jToken49 = jObject14["start_z"];
							jArray17.Add(Math.Round((jToken49 == null) ? 0.0 : jToken49.Value<double>()));
							jObject18["p1"] = jArray17;
							JArray jArray18 = new JArray();
							JToken? jToken50 = jObject14["end_x"];
							jArray18.Add(Math.Round((jToken50 == null) ? 0.0 : jToken50.Value<double>()));
							JToken? jToken51 = jObject14["end_y"];
							jArray18.Add(Math.Round((jToken51 == null) ? 0.0 : jToken51.Value<double>()));
							JToken? jToken52 = jObject14["end_z"];
							jArray18.Add(Math.Round((jToken52 == null) ? 0.0 : jToken52.Value<double>()));
							jObject18["p2"] = jArray18;
							jObject16 = jObject18;
						}
						int? num25;
						double num27;
						object obj15;
						double? num26;
						if (jObject16 != null)
						{
							num25 = KGyLN8VjbWL(jObject15["Reference Level"]?.ToString(), jArray);
							num26 = neRLNyosixs(element, BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION);
							if (num26.HasValue)
							{
								num27 = num26.GetValueOrDefault();
								goto IL_1f9b;
							}
							JToken? jToken53 = jObject15["Start Level Offset"];
							if (jToken53 != null)
							{
								obj15 = jToken53.ToString();
								if (obj15 != null)
								{
									goto IL_27b4;
								}
							}
							else
							{
								obj15 = null;
							}
							obj15 = jObject15["Start Offset"]?.ToString();
							goto IL_27b4;
						}
						((JArray)jObject4["unsupported"]).Add(new JObject
						{
							["source_id"] = num6,
							["category"] = "Beams",
							["reason"] = "unsupported curve type: " + text4,
							["name_hint"] = modelImportCommandResult8.Data["name"]?.ToString()
						});
						continue;
						IL_1cc9:
						object obj16;
						Match match2 = Regex.Match((string)obj16, "(\\d+)\\s*[xX*]\\s*(\\d+)");
						double num28;
						double num29;
						if (match2.Success)
						{
							num28 = double.Parse(match2.Groups[1].Value);
							num29 = double.Parse(match2.Groups[2].Value);
						}
						goto IL_1ce2;
						IL_1f9b:
						double num30 = num27;
						num26 = neRLNyosixs(element, BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION);
						double num31;
						if (num26.HasValue)
						{
							num31 = num26.GetValueOrDefault();
							goto IL_1fc2;
						}
						JToken? jToken54 = jObject15["End Level Offset"];
						object obj17;
						if (jToken54 != null)
						{
							obj17 = jToken54.ToString();
							if (obj17 != null)
							{
								goto IL_27f4;
							}
						}
						else
						{
							obj17 = null;
						}
						obj17 = jObject15["End Offset"]?.ToString();
						goto IL_27f4;
						IL_27b4:
						num27 = QnQLNIuwcpp((string)obj15);
						goto IL_1f9b;
						IL_1c8d:
						object obj18;
						num29 = QnQLNIuwcpp((string)obj18);
						if (num28 == 0.0 || num29 == 0.0)
						{
							JToken? jToken55 = modelImportCommandResult8.Data["name"];
							if (jToken55 != null)
							{
								obj16 = jToken55.ToString();
								if (obj16 != null)
								{
									goto IL_1cc9;
								}
							}
							else
							{
								obj16 = null;
							}
							obj16 = "";
							goto IL_1cc9;
						}
						goto IL_1ce2;
						IL_207f:
						bool flag2 = (element as FamilyInstance)?.Mirrored ?? false;
						JObject value5 = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
						string FfiPRKkZRBX;
						double num32;
						string text5;
						double num33;
						string text6;
						double num34;
						double result;
						((JArray)jObject4["beams"]).Add(new JObject
						{
							["source_id"] = num6,
							["type_key"] = FfiPRKkZRBX,
							["curve"] = jObject16,
							["ref_level_id"] = num25,
							["start_offset"] = num30,
							["end_offset"] = num32,
							["z_justification"] = text5,
							["z_offset"] = num33,
							["y_justification"] = text6,
							["y_offset"] = num34,
							["cross_rotation_deg"] = result,
							["mirrored"] = flag2,
							["parameters"] = value5
						});
						num2++;
						continue;
						IL_2067:
						object obj19;
						double.TryParse(((string)obj19).Replace("°", ""), out result);
						goto IL_207f;
						IL_1fd1:
						object obj20;
						text5 = (string)obj20;
						num33 = neRLNyosixs(element, BuiltInParameter.Z_OFFSET_VALUE) ?? QnQLNIuwcpp(jObject15["z Offset Value"]?.ToString());
						object obj21 = V5CLNShQXXy(element);
						if (obj21 == null)
						{
							JToken? jToken56 = jObject15["y Justification"];
							if (jToken56 != null)
							{
								obj21 = jToken56.ToString();
								if (obj21 != null)
								{
									goto IL_2007;
								}
							}
							else
							{
								obj21 = null;
							}
							obj21 = "Origin";
						}
						goto IL_2007;
						IL_27f4:
						num31 = QnQLNIuwcpp((string)obj17);
						goto IL_1fc2;
						IL_2289:
						JObject jObject19;
						object obj22;
						jObject19["source_family"] = (string?)obj22;
						jObject19["source_type"] = modelImportCommandResult8.Data["name"]?.ToString();
						JArray jArray19;
						jArray19.Add(jObject19);
						goto IL_1f08;
						IL_2007:
						text6 = (string)obj21;
						num34 = neRLNyosixs(element, BuiltInParameter.Y_OFFSET_VALUE) ?? QnQLNIuwcpp(jObject15["y Offset Value"]?.ToString());
						Parameter parameter = element.get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
						if (parameter == null || !parameter.HasValue)
						{
							JToken? jToken57 = jObject15["Cross-Section Rotation"];
							if (jToken57 != null)
							{
								obj19 = jToken57.ToString();
								if (obj19 != null)
								{
									goto IL_2067;
								}
							}
							else
							{
								obj19 = null;
							}
							obj19 = "0";
							goto IL_2067;
						}
						result = parameter.AsDouble() * 180.0 / Math.PI;
						goto IL_207f;
						IL_1fc2:
						num32 = num31;
						obj20 = tnZLNWfT5kA(element);
						if (obj20 == null)
						{
							JToken? jToken58 = jObject15["z Justification"];
							if (jToken58 != null)
							{
								obj20 = jToken58.ToString();
								if (obj20 != null)
								{
									goto IL_1fd1;
								}
							}
							else
							{
								obj20 = null;
							}
							obj20 = "Top";
						}
						goto IL_1fd1;
						IL_1c68:
						num28 = QnQLNIuwcpp((string)obj13);
						JToken? jToken59 = jObject15["h"];
						if (jToken59 != null)
						{
							obj18 = jToken59.ToString();
							if (obj18 != null)
							{
								goto IL_1c8d;
							}
						}
						else
						{
							obj18 = null;
						}
						JToken? jToken60 = jObject15["Height"];
						if (jToken60 != null)
						{
							obj18 = jToken60.ToString();
							if (obj18 != null)
							{
								goto IL_1c8d;
							}
						}
						else
						{
							obj18 = null;
						}
						obj18 = jObject15["h (mm)"]?.ToString();
						goto IL_1c8d;
						IL_1ce2:
						if (num28 == 0.0 || num29 == 0.0)
						{
							((JArray)jObject4["unsupported"]).Add(new JObject
							{
								["source_id"] = num6,
								["category"] = "Beams",
								["reason"] = "cannot resolve b and h dimensions",
								["name_hint"] = modelImportCommandResult8.Data["name"]?.ToString()
							});
							continue;
						}
						FfiPRKkZRBX = $"BEAM_R_{num28}x{num29}";
						jArray19 = (JArray)jObject4["type_catalog"]["beams"];
						if (jArray19.Any((JToken bm) => bm["key"]?.ToString() == FfiPRKkZRBX))
						{
							goto IL_1f08;
						}
						jObject19 = new JObject
						{
							["key"] = FfiPRKkZRBX,
							["shape"] = "rect",
							["b"] = num28,
							["h"] = num29,
							["material_hint"] = G18LcL6ruQk(element, document)
						};
						JToken? jToken61 = jObject15["Family"];
						if (jToken61 != null)
						{
							obj22 = jToken61.ToString();
							if (obj22 != null)
							{
								goto IL_2289;
							}
						}
						else
						{
							obj22 = null;
						}
						obj22 = "M_Concrete-Rectangular-Beam";
						goto IL_2289;
						IL_1f08:
						JToken? jToken62 = jObject14["locationType"];
						if (jToken62 != null)
						{
							obj14 = jToken62.ToString();
							if (obj14 != null)
							{
								goto IL_1f26;
							}
						}
						else
						{
							obj14 = null;
						}
						obj14 = "";
						goto IL_1f26;
					}
					catch (Exception ex4)
					{
						action_0?.Invoke($"Loi khi export Dam {num6}: {ex4.Message}");
					}
					continue;
				}
				try
				{
					ModelImportCommandResult modelImportCommandResult9 = ooQLN5XS2OG("revit_get_element_geometry", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
					ModelImportCommandResult modelImportCommandResult10 = ooQLN5XS2OG("revit_get_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document);
					JObject jObject20 = (modelImportCommandResult9.Data["geometry"] as JObject) ?? new JObject();
					JObject jObject21 = (modelImportCommandResult10.Data["parameters"] as JObject) ?? new JObject();
					JToken? jToken63 = jObject21["b"];
					object obj23;
					if (jToken63 != null)
					{
						obj23 = jToken63.ToString();
						if (obj23 != null)
						{
							goto IL_143b;
						}
					}
					else
					{
						obj23 = null;
					}
					JToken? jToken64 = jObject21["Width"];
					if (jToken64 != null)
					{
						obj23 = jToken64.ToString();
						if (obj23 != null)
						{
							goto IL_143b;
						}
					}
					else
					{
						obj23 = null;
					}
					obj23 = jObject21["Width (mm)"]?.ToString();
					goto IL_143b;
					IL_1460:
					object obj24;
					double num35 = QnQLNIuwcpp((string)obj24);
					double num36;
					object obj25;
					if (num36 == 0.0 || num35 == 0.0)
					{
						JToken? jToken65 = modelImportCommandResult10.Data["name"];
						if (jToken65 != null)
						{
							obj25 = jToken65.ToString();
							if (obj25 != null)
							{
								goto IL_149c;
							}
						}
						else
						{
							obj25 = null;
						}
						obj25 = "";
						goto IL_149c;
					}
					goto IL_14b5;
					IL_14b5:
					if (num36 == 0.0 || num35 == 0.0)
					{
						((JArray)jObject4["unsupported"]).Add(new JObject
						{
							["source_id"] = num6,
							["category"] = "Columns",
							["reason"] = "cannot resolve b and h dimensions",
							["name_hint"] = modelImportCommandResult10.Data["name"]?.ToString()
						});
						continue;
					}
					string KXXPRgcIhqe = $"COL_R_{num36}x{num35}";
					JArray jArray20 = (JArray)jObject4["type_catalog"]["columns"];
					if (jArray20.Any((JToken c) => c["key"]?.ToString() == KXXPRgcIhqe))
					{
						goto IL_16fb;
					}
					JObject jObject22 = new JObject
					{
						["key"] = KXXPRgcIhqe,
						["shape"] = "rect",
						["b"] = num36,
						["h"] = num35,
						["material_hint"] = G18LcL6ruQk(element, document)
					};
					JToken? jToken66 = jObject21["Family"];
					object obj26;
					if (jToken66 != null)
					{
						obj26 = jToken66.ToString();
						if (obj26 != null)
						{
							goto IL_1a0b;
						}
					}
					else
					{
						obj26 = null;
					}
					obj26 = "M_Concrete-Rectangular-Column";
					goto IL_1a0b;
					IL_149c:
					Match match3 = Regex.Match((string)obj25, "(\\d+)\\s*[xX*]\\s*(\\d+)");
					if (match3.Success)
					{
						num36 = double.Parse(match3.Groups[1].Value);
						num35 = double.Parse(match3.Groups[2].Value);
					}
					goto IL_14b5;
					IL_1a0b:
					jObject22["source_family"] = (string?)obj26;
					jObject22["source_type"] = modelImportCommandResult10.Data["name"]?.ToString();
					jArray20.Add(jObject22);
					goto IL_16fb;
					IL_143b:
					num36 = QnQLNIuwcpp((string)obj23);
					JToken? jToken67 = jObject21["h"];
					if (jToken67 != null)
					{
						obj24 = jToken67.ToString();
						if (obj24 != null)
						{
							goto IL_1460;
						}
					}
					else
					{
						obj24 = null;
					}
					JToken? jToken68 = jObject21["Height"];
					if (jToken68 != null)
					{
						obj24 = jToken68.ToString();
						if (obj24 != null)
						{
							goto IL_1460;
						}
					}
					else
					{
						obj24 = null;
					}
					JToken? jToken69 = jObject21["Depth"];
					if (jToken69 != null)
					{
						obj24 = jToken69.ToString();
						if (obj24 != null)
						{
							goto IL_1460;
						}
					}
					else
					{
						obj24 = null;
					}
					obj24 = jObject21["Height (mm)"]?.ToString();
					goto IL_1460;
					IL_16fb:
					if (!(jObject21["Column Style"]?.ToString() == "Slanted"))
					{
						int? num37 = KGyLN8VjbWL(jObject21["Base Level"]?.ToString(), jArray);
						int? num38 = KGyLN8VjbWL(jObject21["Top Level"]?.ToString(), jArray);
						double num39 = QnQLNIuwcpp(jObject21["Base Offset"]?.ToString());
						double num40 = QnQLNIuwcpp(jObject21["Top Offset"]?.ToString());
						JObject value6 = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
						JToken? jToken70 = jObject20["rotation"];
						double num41 = Math.Round(((jToken70 == null) ? 0.0 : jToken70.Value<double>()) * 180.0 / Math.PI);
						JArray jArray21 = (JArray)jObject4["columns"];
						JObject jObject23 = new JObject
						{
							["source_id"] = num6,
							["type_key"] = KXXPRgcIhqe
						};
						JArray jArray22 = new JArray();
						JToken? jToken71 = jObject20["x"];
						jArray22.Add(Math.Round((jToken71 == null) ? 0.0 : jToken71.Value<double>()));
						JToken? jToken72 = jObject20["y"];
						jArray22.Add(Math.Round((jToken72 == null) ? 0.0 : jToken72.Value<double>()));
						JToken? jToken73 = jObject20["z"];
						jArray22.Add(Math.Round((jToken73 == null) ? 0.0 : jToken73.Value<double>()));
						jObject23["point"] = jArray22;
						jObject23["base_level_id"] = num37;
						jObject23["top_level_id"] = num38;
						jObject23["base_offset"] = num39;
						jObject23["top_offset"] = num40;
						jObject23["rotation_deg"] = num41;
						jObject23["is_slanted"] = false;
						jObject23["parameters"] = value6;
						jArray21.Add(jObject23);
						num++;
					}
					else
					{
						((JArray)jObject4["unsupported"]).Add(new JObject
						{
							["source_id"] = num6,
							["category"] = "Columns",
							["reason"] = "slanted column",
							["name_hint"] = modelImportCommandResult10.Data["name"]?.ToString()
						});
					}
				}
				catch (Exception ex5)
				{
					action_0?.Invoke($"Loi khi export Cot {num6}: {ex5.Message}");
				}
			}
			else
			{
				try
				{
					JObject jtoken_ = (ooQLN5XS2OG("revit_get_element_all_parameters", new JObject { ["elementId"] = num6 }, uiapplication_0, document).Data["parameters"] as JObject) ?? new JObject();
					Cp1Lcle1hWd(element, uiapplication_0, document, jObject4, jArray, jtoken_, G18LcL6ruQk(element, document), ref int_, action_0);
				}
				catch (Exception ex6)
				{
					action_0?.Invoke($"Loi khi export Model In-Place {num6}: {ex6.Message}");
				}
			}
		}
		string text7 = $"Hoan tat Export!\n- Cot: {num}\n- Dam: {num2}\n- San: {num3}\n- Vach: {num4}\n- Mong/Coc: {num5}\n- Model In-Place: {int_}\n- Luu tai: {string_0}";
		File.WriteAllText(string_0, jObject4.ToString(Formatting.Indented));
		action_0?.Invoke(text7);
		return text7;
	}

	public static string GlWLcsmYTex(UIApplication uiapplication_0, string string_0, JObject jobject_0, bool bool_0, bool bool_1, bool bool_2, Action<string> action_0)
	{
		if (File.Exists(string_0))
		{
			Document document = uiapplication_0.ActiveUIDocument.Document;
			string text = "";
			using (Transaction transaction = new Transaction(document, "HT: Ha Doi Model"))
			{
				transaction.Start();
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new WarningSuppressor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				try
				{
					action_0?.Invoke("Bat dau Import mo hinh...");
					JObject jObject = JObject.Parse(File.ReadAllText(string_0, Encoding.UTF8));
					JArray jArray = (jObject["levels"] as JArray) ?? new JArray();
					JArray jArray2 = (jObject["grids"] as JArray) ?? new JArray();
					JObject jObject2 = (jObject["type_catalog"] as JObject) ?? new JObject();
					JArray jArray3 = (jObject["columns"] as JArray) ?? new JArray();
					JArray jArray4 = (jObject["beams"] as JArray) ?? new JArray();
					JArray jArray5 = (jObject["floors"] as JArray) ?? new JArray();
					JArray jArray6 = (jObject["walls"] as JArray) ?? new JArray();
					JArray jArray7 = (jObject["foundations"] as JArray) ?? new JArray();
					List<Level> source = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToList();
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					foreach (JToken item7 in jArray)
					{
						int key = item7["id"].Value<int>();
						string KHoPRtKm6es = item7["name"].Value<string>();
						Level level = source.FirstOrDefault((Level l) => l.Name.Equals(KHoPRtKm6es, StringComparison.OrdinalIgnoreCase));
						if (level == null)
						{
							double num = item7["elevation"].Value<double>();
							ModelImportCommandResult modelImportCommandResult = ooQLN5XS2OG("revit_create_level", new JObject
							{
								["elevation"] = num,
								["name"] = KHoPRtKm6es
							}, uiapplication_0, document);
							if (modelImportCommandResult.Success)
							{
								dictionary[key] = modelImportCommandResult.Data["id"].Value<int>();
							}
						}
						else
						{
							dictionary[key] = level.Id.bqynAg4Pog4();
						}
					}
					action_0?.Invoke("Dang dong bo he luoi truc (Grids)...");
					List<Grid> source2 = new FilteredElementCollector(document).OfClass(typeof(Grid)).Cast<Grid>().ToList();
					int num2 = 0;
					foreach (JToken item8 in jArray2)
					{
						string g5LPJV5290x = item8["name"].Value<string>();
						if (!source2.Any((Grid x) => x.Name.Equals(g5LPJV5290x, StringComparison.OrdinalIgnoreCase)) && ooQLN5XS2OG("revit_create_grid", new JObject
						{
							["name"] = g5LPJV5290x,
							["curve"] = item8["curve"]
						}, uiapplication_0, document).Success)
						{
							num2++;
						}
					}
					action_0?.Invoke($"Da dong bo {num2} Grids.");
					action_0?.Invoke("Dang sao chep danh muc tiet dien (Type Catalog)...");
					Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
					JArray jArray8 = (jObject2["columns"] as JArray) ?? new JArray();
					foreach (JToken item9 in jArray8)
					{
						string key2 = item9["key"].Value<string>();
						string text2 = item9["source_family"].Value<string>();
						string text3 = item9["source_type"].Value<string>();
						object obj;
						if (jobject_0 != null)
						{
							JToken? jToken = jobject_0["Columns"];
							if (jToken != null)
							{
								JToken? jToken2 = jToken[text2];
								if (jToken2 != null)
								{
									obj = jToken2.ToString();
									if (obj != null)
									{
										goto IL_040a;
									}
								}
								else
								{
									obj = null;
								}
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							obj = null;
						}
						obj = text2;
						goto IL_040a;
						IL_040a:
						string text4 = (string)obj;
						string text5 = "HT_" + text3;
						ModelImportCommandResult modelImportCommandResult2 = ooQLN5XS2OG("revit_duplicate_type", new JObject
						{
							["categoryName"] = "OST_StructuralColumns",
							["sourceTypeName"] = text4,
							["newTypeName"] = text5
						}, uiapplication_0, document);
						if (modelImportCommandResult2.Success)
						{
							int num3 = (dictionary2[key2] = modelImportCommandResult2.Data["id"].Value<int>());
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num3,
								["paramName"] = "b",
								["value"] = item9["b"].ToString()
							}, uiapplication_0, document);
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num3,
								["paramName"] = "h",
								["value"] = item9["h"].ToString()
							}, uiapplication_0, document);
							if (document.GetElement(ElementIdCompat.KSInAEUoaV8(num3)) is ElementType element_)
							{
								JToken? jToken3 = item9["material_hint"];
								GIYLcUvM3Uo(element_, (jToken3 == null) ? null : jToken3.Value<string>(), document);
							}
						}
					}
					JArray jArray9 = (jObject2["beams"] as JArray) ?? new JArray();
					foreach (JToken item10 in jArray9)
					{
						string key3 = item10["key"].Value<string>();
						string text6 = item10["source_family"].Value<string>();
						string text7 = item10["source_type"].Value<string>();
						object obj2;
						if (jobject_0 != null)
						{
							JToken? jToken4 = jobject_0["Beams"];
							if (jToken4 != null)
							{
								JToken? jToken5 = jToken4[text6];
								if (jToken5 != null)
								{
									obj2 = jToken5.ToString();
									if (obj2 != null)
									{
										goto IL_0660;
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
						}
						else
						{
							obj2 = null;
						}
						obj2 = text6;
						goto IL_0660;
						IL_0660:
						string text8 = (string)obj2;
						string text9 = "HT_" + text7;
						ModelImportCommandResult modelImportCommandResult3 = ooQLN5XS2OG("revit_duplicate_type", new JObject
						{
							["categoryName"] = "OST_StructuralFraming",
							["sourceTypeName"] = text8,
							["newTypeName"] = text9
						}, uiapplication_0, document);
						if (modelImportCommandResult3.Success)
						{
							int num5 = (dictionary2[key3] = modelImportCommandResult3.Data["id"].Value<int>());
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num5,
								["paramName"] = "b",
								["value"] = item10["b"].ToString()
							}, uiapplication_0, document);
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num5,
								["paramName"] = "h",
								["value"] = item10["h"].ToString()
							}, uiapplication_0, document);
							if (document.GetElement(ElementIdCompat.KSInAEUoaV8(num5)) is ElementType element_2)
							{
								JToken? jToken6 = item10["material_hint"];
								GIYLcUvM3Uo(element_2, (jToken6 == null) ? null : jToken6.Value<string>(), document);
							}
						}
					}
					JArray jArray10 = (jObject2["floors"] as JArray) ?? new JArray();
					foreach (JToken item11 in jArray10)
					{
						string key4 = item11["key"].Value<string>();
						string text10 = item11["source_type"].Value<string>();
						object obj3;
						if (jobject_0 != null)
						{
							JToken? jToken7 = jobject_0["Floors"];
							if (jToken7 != null)
							{
								JToken? jToken8 = jToken7[text10];
								if (jToken8 != null)
								{
									obj3 = jToken8.ToString();
									if (obj3 != null)
									{
										goto IL_08a2;
									}
								}
								else
								{
									obj3 = null;
								}
							}
							else
							{
								obj3 = null;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = text10;
						goto IL_08a2;
						IL_08a2:
						string text11 = (string)obj3;
						string text12 = "HT_" + text10;
						ModelImportCommandResult modelImportCommandResult4 = ooQLN5XS2OG("revit_duplicate_type", new JObject
						{
							["categoryName"] = "OST_Floors",
							["sourceTypeName"] = text11,
							["newTypeName"] = text12
						}, uiapplication_0, document);
						if (modelImportCommandResult4.Success)
						{
							int int_ = (dictionary2[key4] = modelImportCommandResult4.Data["id"].Value<int>());
							if (document.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is ElementType object_)
							{
								JToken? jToken9 = item11["thickness"];
								double double_ = ((jToken9 == null) ? 0.0 : jToken9.Value<double>());
								JToken? jToken10 = item11["material_hint"];
								string string_1 = ((jToken10 == null) ? null : jToken10.Value<string>());
								gycLcHpIBMD(object_, double_, string_1, document);
							}
						}
					}
					JArray jArray11 = (jObject2["walls"] as JArray) ?? new JArray();
					foreach (JToken item12 in jArray11)
					{
						string key5 = item12["key"].Value<string>();
						string text13 = item12["source_type"].Value<string>();
						object obj4;
						if (jobject_0 != null)
						{
							JToken? jToken11 = jobject_0["Walls"];
							if (jToken11 != null)
							{
								JToken? jToken12 = jToken11[text13];
								if (jToken12 != null)
								{
									obj4 = jToken12.ToString();
									if (obj4 != null)
									{
										goto IL_0a4d;
									}
								}
								else
								{
									obj4 = null;
								}
							}
							else
							{
								obj4 = null;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = text13;
						goto IL_0a4d;
						IL_0a4d:
						string text14 = (string)obj4;
						string text15 = "HT_" + text13;
						ModelImportCommandResult modelImportCommandResult5 = ooQLN5XS2OG("revit_duplicate_type", new JObject
						{
							["categoryName"] = "OST_Walls",
							["sourceTypeName"] = text14,
							["newTypeName"] = text15
						}, uiapplication_0, document);
						if (modelImportCommandResult5.Success)
						{
							int int_2 = (dictionary2[key5] = modelImportCommandResult5.Data["id"].Value<int>());
							if (document.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) is ElementType object_2)
							{
								JToken? jToken13 = item12["thickness"];
								double double_2 = ((jToken13 == null) ? 0.0 : jToken13.Value<double>());
								JToken? jToken14 = item12["material_hint"];
								string string_2 = ((jToken14 == null) ? null : jToken14.Value<string>());
								gycLcHpIBMD(object_2, double_2, string_2, document);
							}
						}
					}
					JArray jArray12 = (jObject2["foundations"] as JArray) ?? new JArray();
					foreach (JToken item13 in jArray12)
					{
						string key6 = item13["key"].Value<string>();
						string text16 = item13["source_family"].Value<string>();
						string text17 = item13["source_type"].Value<string>();
						JToken? jToken15 = item13["is_slab"];
						bool flag = jToken15 != null && jToken15.Value<bool>();
						string text18 = "";
						object obj5;
						if (!flag)
						{
							if (jobject_0 != null)
							{
								JToken? jToken16 = jobject_0["Piles"];
								if (jToken16 != null)
								{
									JToken? jToken17 = jToken16[text17];
									if (jToken17 != null)
									{
										obj5 = jToken17.ToString();
										if (obj5 != null)
										{
											goto IL_0c34;
										}
									}
									else
									{
										obj5 = null;
									}
								}
								else
								{
									obj5 = null;
								}
							}
							else
							{
								obj5 = null;
							}
							if (jobject_0 != null)
							{
								JToken? jToken18 = jobject_0["Foundations"];
								if (jToken18 != null)
								{
									JToken? jToken19 = jToken18[text16];
									if (jToken19 != null)
									{
										obj5 = jToken19.ToString();
										if (obj5 != null)
										{
											goto IL_0c34;
										}
									}
									else
									{
										obj5 = null;
									}
								}
								else
								{
									obj5 = null;
								}
							}
							else
							{
								obj5 = null;
							}
							obj5 = text16;
							goto IL_0c34;
						}
						object obj6;
						if (jobject_0 != null)
						{
							JToken? jToken20 = jobject_0["Foundations"];
							if (jToken20 != null)
							{
								JToken? jToken21 = jToken20[text17];
								if (jToken21 != null)
								{
									obj6 = jToken21.ToString();
									if (obj6 != null)
									{
										goto IL_0e61;
									}
								}
								else
								{
									obj6 = null;
								}
							}
							else
							{
								obj6 = null;
							}
						}
						else
						{
							obj6 = null;
						}
						obj6 = text17;
						goto IL_0e61;
						IL_0c36:
						string text19 = "HT_" + text17;
						ModelImportCommandResult modelImportCommandResult6 = ooQLN5XS2OG("revit_duplicate_type", new JObject
						{
							["categoryName"] = "OST_StructuralFoundation",
							["sourceTypeName"] = text18,
							["newTypeName"] = text19
						}, uiapplication_0, document);
						if (!modelImportCommandResult6.Success)
						{
							continue;
						}
						int num9 = (dictionary2[key6] = modelImportCommandResult6.Data["id"].Value<int>());
						if (!flag)
						{
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num9,
								["paramName"] = "Width",
								["value"] = item13["width"].ToString()
							}, uiapplication_0, document);
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num9,
								["paramName"] = "Length",
								["value"] = item13["length"].ToString()
							}, uiapplication_0, document);
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num9,
								["paramName"] = "Thickness",
								["value"] = item13["thickness"].ToString()
							}, uiapplication_0, document);
							if (document.GetElement(ElementIdCompat.KSInAEUoaV8(num9)) is ElementType element_3)
							{
								JToken? jToken22 = item13["material_hint"];
								GIYLcUvM3Uo(element_3, (jToken22 == null) ? null : jToken22.Value<string>(), document);
							}
						}
						else if (document.GetElement(ElementIdCompat.KSInAEUoaV8(num9)) is ElementType object_3)
						{
							JToken? jToken23 = item13["thickness"];
							double double_3 = ((jToken23 == null) ? 0.0 : jToken23.Value<double>());
							JToken? jToken24 = item13["material_hint"];
							string string_3 = ((jToken24 == null) ? null : jToken24.Value<string>());
							gycLcHpIBMD(object_3, double_3, string_3, document);
						}
						continue;
						IL_0c34:
						text18 = (string)obj5;
						goto IL_0c36;
						IL_0e61:
						text18 = (string)obj6;
						goto IL_0c36;
					}
					action_0?.Invoke("Dang dung Cot ket cau...");
					int num11 = 0;
					foreach (JToken item14 in jArray3)
					{
						string y4jPJscSlPZ = item14["type_key"].Value<string>();
						if (!dictionary2.ContainsKey(y4jPJscSlPZ))
						{
							continue;
						}
						JToken? jToken25 = item14["base_level_id"];
						int key7 = ((jToken25 == null) ? (-1) : jToken25.Value<int>());
						if (!dictionary.ContainsKey(key7))
						{
							continue;
						}
						JObject jObject3 = new JObject
						{
							["typeId"] = dictionary2[y4jPJscSlPZ],
							["levelId"] = dictionary[key7],
							["x"] = item14["point"][0],
							["y"] = item14["point"][1],
							["z"] = item14["point"][2],
							["rotation_deg"] = item14["rotation_deg"] ?? ((JToken)0.0),
							["baseOffset"] = item14["base_offset"] ?? ((JToken)0.0),
							["topOffset"] = item14["top_offset"] ?? ((JToken)0.0)
						};
						if (item14["top_level_id"] != null && dictionary.ContainsKey(item14["top_level_id"].Value<int>()))
						{
							jObject3["topLevelId"] = dictionary[item14["top_level_id"].Value<int>()];
						}
						ModelImportCommandResult modelImportCommandResult7 = ooQLN5XS2OG("revit_create_column", jObject3, uiapplication_0, document);
						if (modelImportCommandResult7.Success)
						{
							num11++;
							int num12 = modelImportCommandResult7.Data["id"].Value<int>();
							FamilyInstance familyInstance = document.GetElement(ElementIdCompat.KSInAEUoaV8(num12)) as FamilyInstance;
							string string_4 = "";
							JToken jToken26 = jArray8.FirstOrDefault((JToken x) => x["key"]?.ToString() == y4jPJscSlPZ);
							if (jToken26 != null)
							{
								JToken? jToken27 = jToken26["material_hint"];
								string_4 = ((jToken27 == null) ? null : jToken27.Value<string>());
							}
							if (familyInstance != null)
							{
								GIYLcUvM3Uo(familyInstance, string_4, document);
							}
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num12,
								["paramName"] = "HT_SourceId",
								["value"] = item14["source_id"].ToString()
							}, uiapplication_0, document);
							if (bool_2 && item14["parameters"] != null)
							{
								ooQLN5XS2OG("revit_set_element_parameters", new JObject
								{
									["elementId"] = num12,
									["parameters"] = item14["parameters"]
								}, uiapplication_0, document);
							}
						}
					}
					action_0?.Invoke($"Da dung xong {num11} Cot.");
					action_0?.Invoke("Dang dung Dam ket cau...");
					int num13 = 0;
					List<Tuple<FamilyInstance, JToken, XYZ, XYZ>> list = new List<Tuple<FamilyInstance, JToken, XYZ, XYZ>>();
					foreach (JToken item15 in jArray4)
					{
						string bk7PJUmAR3w = item15["type_key"].Value<string>();
						if (!dictionary2.ContainsKey(bk7PJUmAR3w))
						{
							continue;
						}
						JToken? jToken28 = item15["ref_level_id"];
						int key8 = ((jToken28 == null) ? (-1) : jToken28.Value<int>());
						if (!dictionary.ContainsKey(key8))
						{
							continue;
						}
						JObject jobject_1 = new JObject
						{
							["typeId"] = dictionary2[bk7PJUmAR3w],
							["refLevelId"] = dictionary[key8],
							["curve"] = item15["curve"],
							["startOffset"] = item15["start_offset"] ?? ((JToken)0.0),
							["endOffset"] = item15["end_offset"] ?? ((JToken)0.0),
							["z_justification"] = item15["z_justification"] ?? ((JToken)"Top"),
							["z_offset"] = item15["z_offset"] ?? ((JToken)0.0),
							["y_justification"] = item15["y_justification"] ?? ((JToken)"Origin"),
							["y_offset"] = item15["y_offset"] ?? ((JToken)0.0),
							["cross_rotation_deg"] = item15["cross_rotation_deg"] ?? ((JToken)0.0),
							["mirrored"] = item15["mirrored"] ?? ((JToken)false)
						};
						ModelImportCommandResult modelImportCommandResult8 = ooQLN5XS2OG("revit_create_beam", jobject_1, uiapplication_0, document);
						if (!modelImportCommandResult8.Success)
						{
							continue;
						}
						num13++;
						int num14 = modelImportCommandResult8.Data["id"].Value<int>();
						FamilyInstance familyInstance2 = document.GetElement(ElementIdCompat.KSInAEUoaV8(num14)) as FamilyInstance;
						string string_5 = "";
						JToken jToken29 = jArray9.FirstOrDefault((JToken x) => x["key"]?.ToString() == bk7PJUmAR3w);
						if (jToken29 != null)
						{
							JToken? jToken30 = jToken29["material_hint"];
							string_5 = ((jToken30 == null) ? null : jToken30.Value<string>());
						}
						if (familyInstance2 != null)
						{
							GIYLcUvM3Uo(familyInstance2, string_5, document);
						}
						ooQLN5XS2OG("revit_set_parameter", new JObject
						{
							["elementId"] = num14,
							["paramName"] = "HT_SourceId",
							["value"] = item15["source_id"].ToString()
						}, uiapplication_0, document);
						if (familyInstance2 == null)
						{
							goto IL_15a0;
						}
						JObject jObject4 = item15["curve"] as JObject;
						XYZ item = null;
						XYZ item2 = null;
						if (jObject4 == null)
						{
							goto IL_16e9;
						}
						JToken? jToken31 = jObject4["type"];
						object obj7;
						if (jToken31 != null)
						{
							obj7 = jToken31.ToString();
							if (obj7 != null)
							{
								goto IL_1720;
							}
						}
						else
						{
							obj7 = null;
						}
						obj7 = "";
						goto IL_1720;
						IL_15a0:
						if (bool_2 && item15["parameters"] != null)
						{
							ooQLN5XS2OG("revit_set_element_parameters", new JObject
							{
								["elementId"] = num14,
								["parameters"] = item15["parameters"]
							}, uiapplication_0, document);
						}
						continue;
						IL_1720:
						string text20 = (string)obj7;
						if (text20 == "line" || text20 == "arc")
						{
							JArray jArray13 = jObject4["p1"] as JArray;
							JArray jArray14 = jObject4["p2"] as JArray;
							item = new XYZ(jArray13[0].Value<double>() / 304.8, jArray13[1].Value<double>() / 304.8, jArray13[2].Value<double>() / 304.8);
							item2 = new XYZ(jArray14[0].Value<double>() / 304.8, jArray14[1].Value<double>() / 304.8, jArray14[2].Value<double>() / 304.8);
						}
						goto IL_16e9;
						IL_16e9:
						list.Add(Tuple.Create(familyInstance2, item15, item, item2));
						goto IL_15a0;
					}
					action_0?.Invoke($"Da dung xong {num13} Dam.");
					action_0?.Invoke("Dang dung San ket cau...");
					int num15 = 0;
					foreach (JToken item16 in jArray5)
					{
						string CBLPJCrpYsN = item16["type_key"].Value<string>();
						if (!dictionary2.ContainsKey(CBLPJCrpYsN))
						{
							continue;
						}
						JToken? jToken32 = item16["level_id"];
						int key9 = ((jToken32 == null) ? (-1) : jToken32.Value<int>());
						if (!dictionary.ContainsKey(key9))
						{
							continue;
						}
						JObject jobject_2 = new JObject
						{
							["typeId"] = dictionary2[CBLPJCrpYsN],
							["levelId"] = dictionary[key9],
							["boundary_loops"] = item16["boundary_loops"],
							["heightOffset"] = item16["height_offset"] ?? ((JToken)0.0)
						};
						ModelImportCommandResult modelImportCommandResult9 = ooQLN5XS2OG("revit_create_floor", jobject_2, uiapplication_0, document);
						if (modelImportCommandResult9.Success)
						{
							num15++;
							int num16 = modelImportCommandResult9.Data["id"].Value<int>();
							Floor floor = document.GetElement(ElementIdCompat.KSInAEUoaV8(num16)) as Floor;
							string string_6 = "";
							JToken jToken33 = jArray10.FirstOrDefault((JToken x) => x["key"]?.ToString() == CBLPJCrpYsN);
							if (jToken33 != null)
							{
								JToken? jToken34 = jToken33["material_hint"];
								string_6 = ((jToken34 == null) ? null : jToken34.Value<string>());
							}
							if (floor != null)
							{
								GIYLcUvM3Uo(floor, string_6, document);
							}
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num16,
								["paramName"] = "HT_SourceId",
								["value"] = item16["source_id"].ToString()
							}, uiapplication_0, document);
							if (bool_2 && item16["parameters"] != null)
							{
								ooQLN5XS2OG("revit_set_element_parameters", new JObject
								{
									["elementId"] = num16,
									["parameters"] = item16["parameters"]
								}, uiapplication_0, document);
							}
						}
					}
					action_0?.Invoke($"Da dung xong {num15} San.");
					action_0?.Invoke("Dang dung Tuong ket cau...");
					int num17 = 0;
					foreach (JToken item17 in jArray6)
					{
						string ITYPJehRFQD = item17["type_key"].Value<string>();
						if (!dictionary2.ContainsKey(ITYPJehRFQD))
						{
							continue;
						}
						JToken? jToken35 = item17["base_level_id"];
						int key10 = ((jToken35 == null) ? (-1) : jToken35.Value<int>());
						if (!dictionary.ContainsKey(key10))
						{
							continue;
						}
						JObject jObject5 = new JObject
						{
							["typeId"] = dictionary2[ITYPJehRFQD],
							["levelId"] = dictionary[key10],
							["curve"] = item17["curve"],
							["height"] = item17["unconnected_height"] ?? ((JToken)3000.0),
							["baseOffset"] = item17["base_offset"] ?? ((JToken)0.0)
						};
						if (item17["top_level_id"] != null && dictionary.ContainsKey(item17["top_level_id"].Value<int>()))
						{
							jObject5["topLevelId"] = dictionary[item17["top_level_id"].Value<int>()];
						}
						if (item17["top_offset"] != null)
						{
							jObject5["topOffset"] = item17["top_offset"];
						}
						ModelImportCommandResult modelImportCommandResult10 = ooQLN5XS2OG("revit_create_wall", jObject5, uiapplication_0, document);
						if (modelImportCommandResult10.Success)
						{
							num17++;
							int num18 = modelImportCommandResult10.Data["id"].Value<int>();
							Wall wall = document.GetElement(ElementIdCompat.KSInAEUoaV8(num18)) as Wall;
							string string_7 = "";
							JToken jToken36 = jArray11.FirstOrDefault((JToken x) => x["key"]?.ToString() == ITYPJehRFQD);
							if (jToken36 != null)
							{
								JToken? jToken37 = jToken36["material_hint"];
								string_7 = ((jToken37 == null) ? null : jToken37.Value<string>());
							}
							if (wall != null)
							{
								GIYLcUvM3Uo(wall, string_7, document);
							}
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num18,
								["paramName"] = "HT_SourceId",
								["value"] = item17["source_id"].ToString()
							}, uiapplication_0, document);
							if (bool_2 && item17["parameters"] != null)
							{
								ooQLN5XS2OG("revit_set_element_parameters", new JObject
								{
									["elementId"] = num18,
									["parameters"] = item17["parameters"]
								}, uiapplication_0, document);
							}
						}
					}
					action_0?.Invoke($"Da dung xong {num17} Tuong.");
					action_0?.Invoke("Dang dung Mong & Coc...");
					int num19 = 0;
					foreach (JToken item18 in jArray7)
					{
						string XSRPJ90okKS = item18["type_key"].Value<string>();
						if (!dictionary2.ContainsKey(XSRPJ90okKS))
						{
							continue;
						}
						JToken? jToken38 = item18["level_id"];
						int key11 = ((jToken38 == null) ? (-1) : jToken38.Value<int>());
						if (!dictionary.ContainsKey(key11))
						{
							continue;
						}
						JToken? jToken39 = item18["is_slab"];
						if (jToken39 == null || !jToken39.Value<bool>())
						{
							JObject jobject_3 = new JObject
							{
								["typeId"] = dictionary2[XSRPJ90okKS],
								["levelId"] = dictionary[key11],
								["x"] = item18["point"][0],
								["y"] = item18["point"][1],
								["z"] = item18["point"][2],
								["rotation_deg"] = item18["rotation_deg"] ?? ((JToken)0.0),
								["heightOffset"] = item18["height_offset"] ?? ((JToken)0.0)
							};
							ModelImportCommandResult modelImportCommandResult11 = ooQLN5XS2OG("revit_create_foundation", jobject_3, uiapplication_0, document);
							if (modelImportCommandResult11.Success)
							{
								num19++;
								int num20 = modelImportCommandResult11.Data["id"].Value<int>();
								FamilyInstance familyInstance3 = document.GetElement(ElementIdCompat.KSInAEUoaV8(num20)) as FamilyInstance;
								string string_8 = "";
								JToken jToken40 = jArray12.FirstOrDefault((JToken x) => x["key"]?.ToString() == XSRPJ90okKS);
								if (jToken40 != null)
								{
									JToken? jToken41 = jToken40["material_hint"];
									string_8 = ((jToken41 == null) ? null : jToken41.Value<string>());
								}
								if (familyInstance3 != null)
								{
									GIYLcUvM3Uo(familyInstance3, string_8, document);
								}
								ooQLN5XS2OG("revit_set_parameter", new JObject
								{
									["elementId"] = num20,
									["paramName"] = "HT_SourceId",
									["value"] = item18["source_id"].ToString()
								}, uiapplication_0, document);
								if (bool_2 && item18["parameters"] != null)
								{
									ooQLN5XS2OG("revit_set_element_parameters", new JObject
									{
										["elementId"] = num20,
										["parameters"] = item18["parameters"]
									}, uiapplication_0, document);
								}
							}
							continue;
						}
						JObject jobject_4 = new JObject
						{
							["typeId"] = dictionary2[XSRPJ90okKS],
							["levelId"] = dictionary[key11],
							["boundary_loops"] = item18["boundary_loops"],
							["heightOffset"] = item18["height_offset"] ?? ((JToken)0.0)
						};
						ModelImportCommandResult modelImportCommandResult12 = ooQLN5XS2OG("revit_create_floor", jobject_4, uiapplication_0, document);
						if (modelImportCommandResult12.Success)
						{
							num19++;
							int num21 = modelImportCommandResult12.Data["id"].Value<int>();
							Floor floor2 = document.GetElement(ElementIdCompat.KSInAEUoaV8(num21)) as Floor;
							string string_9 = "";
							JToken jToken42 = jArray12.FirstOrDefault((JToken x) => x["key"]?.ToString() == XSRPJ90okKS);
							if (jToken42 != null)
							{
								JToken? jToken43 = jToken42["material_hint"];
								string_9 = ((jToken43 == null) ? null : jToken43.Value<string>());
							}
							if (floor2 != null)
							{
								GIYLcUvM3Uo(floor2, string_9, document);
							}
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num21,
								["paramName"] = "HT_SourceId",
								["value"] = item18["source_id"].ToString()
							}, uiapplication_0, document);
							if (bool_2 && item18["parameters"] != null)
							{
								ooQLN5XS2OG("revit_set_element_parameters", new JObject
								{
									["elementId"] = num21,
									["parameters"] = item18["parameters"]
								}, uiapplication_0, document);
							}
						}
					}
					action_0?.Invoke($"Da dung xong {num19} Mong/Coc.");
					JArray obj8 = (jObject["direct_shapes"] as JArray) ?? new JArray();
					action_0?.Invoke("Dang dung Model In-Place & DirectShapes...");
					int num22 = 0;
					foreach (JToken item19 in obj8)
					{
						JObject jobject_5 = new JObject
						{
							["vertices"] = item19["vertices"],
							["triangles"] = item19["triangles"],
							["categoryName"] = item19["category"]
						};
						ModelImportCommandResult modelImportCommandResult13 = ooQLN5XS2OG("revit_create_direct_shape", jobject_5, uiapplication_0, document);
						if (modelImportCommandResult13.Success)
						{
							num22++;
							int num23 = modelImportCommandResult13.Data["id"].Value<int>();
							Element element = document.GetElement(ElementIdCompat.KSInAEUoaV8(num23));
							JToken? jToken44 = item19["material_hint"];
							string text21 = ((jToken44 == null) ? null : jToken44.Value<string>());
							if (element != null && !string.IsNullOrEmpty(text21))
							{
								GIYLcUvM3Uo(element, text21, document);
							}
							ooQLN5XS2OG("revit_set_parameter", new JObject
							{
								["elementId"] = num23,
								["paramName"] = "HT_SourceId",
								["value"] = item19["source_id"].ToString()
							}, uiapplication_0, document);
							if (bool_2 && item19["parameters"] != null)
							{
								ooQLN5XS2OG("revit_set_element_parameters", new JObject
								{
									["elementId"] = num23,
									["parameters"] = item19["parameters"]
								}, uiapplication_0, document);
							}
						}
					}
					action_0?.Invoke($"Da dung xong {num22} Model In-Place.");
					if (bool_0 | bool_1)
					{
						action_0?.Invoke("Dang thuc hien override mau sac & auto join geometry...");
						JObject jobject_6 = new JObject
						{
							["autoJoin"] = bool_0,
							["colorOverride"] = bool_1
						};
						ModelImportCommandResult modelImportCommandResult14 = ooQLN5XS2OG("revit_post_import_processing", jobject_6, uiapplication_0, document);
						if (modelImportCommandResult14.Success)
						{
							action_0?.Invoke($"Auto-join & Override mau hoan tat! (Giao: {modelImportCommandResult14.Data["joined_count"]} cap, To mau: {modelImportCommandResult14.Data["colored_count"]} cau kien)");
						}
					}
					action_0?.Invoke("Dang can chinh cao do va le trai/phai cho dam...");
					document.Regenerate();
					int num24 = 0;
					foreach (Tuple<FamilyInstance, JToken, XYZ, XYZ> item20 in list)
					{
						try
						{
							FamilyInstance item3 = item20.Item1;
							JToken item4 = item20.Item2;
							XYZ item5 = item20.Item3;
							XYZ item6 = item20.Item4;
							if (item5 == null || item6 == null || !(item3.Location is LocationCurve locationCurve))
							{
								continue;
							}
							XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
							bool flag2 = endPoint.DistanceTo(item6) < endPoint.DistanceTo(item5);
							double value = ((item4["start_offset"] == null) ? 0.0 : (item4["start_offset"].Value<double>() / 304.8));
							double value2 = ((item4["end_offset"] == null) ? 0.0 : (item4["end_offset"].Value<double>() / 304.8));
							JToken? jToken45 = item4["y_justification"];
							object obj9;
							if (jToken45 != null)
							{
								obj9 = jToken45.ToString();
								if (obj9 != null)
								{
									goto IL_2658;
								}
							}
							else
							{
								obj9 = null;
							}
							obj9 = "Origin";
							goto IL_2658;
							IL_2658:
							string text22 = (string)obj9;
							double num25 = ((item4["y_offset"] == null) ? 0.0 : (item4["y_offset"].Value<double>() / 304.8));
							JToken? jToken46 = item4["z_justification"];
							object obj10;
							if (jToken46 != null)
							{
								obj10 = jToken46.ToString();
								if (obj10 != null)
								{
									goto IL_26a8;
								}
							}
							else
							{
								obj10 = null;
							}
							obj10 = "Top";
							goto IL_26a8;
							IL_26a8:
							string text23 = (string)obj10;
							double value3 = ((item4["z_offset"] == null) ? 0.0 : (item4["z_offset"].Value<double>() / 304.8));
							JToken? jToken47 = item4["cross_rotation_deg"];
							double num26 = ((jToken47 == null) ? 0.0 : jToken47.Value<double>());
							JToken? jToken48 = item4["mirrored"];
							bool num27 = jToken48 != null && jToken48.Value<bool>();
							int num28 = 1;
							switch (text22.ToLower())
							{
							case "left":
								num28 = 0;
								break;
							case "origin":
								num28 = 1;
								break;
							case "center":
								num28 = 2;
								break;
							case "right":
								num28 = 3;
								break;
							}
							if (num27)
							{
								if (num28 != 0)
								{
									if (num28 == 3)
									{
										num28 = 0;
									}
								}
								else
								{
									num28 = 3;
								}
								num25 = 0.0 - num25;
								num26 = 0.0 - num26;
							}
							if (!flag2)
							{
								((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(value);
								((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(value2);
							}
							else
							{
								((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(value2);
								((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(value);
								if (num28 != 0)
								{
									if (num28 == 3)
									{
										num28 = 0;
									}
								}
								else
								{
									num28 = 3;
								}
								num25 = 0.0 - num25;
								num26 = 0.0 - num26;
							}
							((Element)item3).get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.Set(num28);
							((Element)item3).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.Set(num25);
							string text24 = text23.ToLower();
							int value4 = 0;
							switch (text24)
							{
							case "origin":
								value4 = 1;
								break;
							case "center":
								value4 = 2;
								break;
							case "bottom":
								value4 = 3;
								break;
							}
							((Element)item3).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(value4);
							((Element)item3).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.Set(value3);
							((Element)item3).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE)?.Set(num26 * Math.PI / 180.0);
							num24++;
						}
						catch
						{
						}
					}
					action_0?.Invoke($"Da can le va cao do cho {num24} dam.");
					text = $"Hoan thanh Rebuild Model!\n- Grid dung moi: {num2}\n- Cot: {num11}\n- Dam: {num13}\n- San: {num15}\n- Tuong: {num17}\n- Mong/Coc: {num19}\n- Model In-Place: {num22}";
					transaction.Commit();
					action_0?.Invoke(text);
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					text = "Loi khi Rebuild: " + ex.Message;
					action_0?.Invoke(text);
				}
			}
			return text;
		}
		return "File JSON dau vao khong ton tai.";
	}

	private static void gycLcHpIBMD(object object_1, double double_0, string string_0, Document document_0)
	{
		try
		{
			CompoundStructure compoundStructure = null;
			Action<CompoundStructure> action = null;
			FloorType r7QPJNDBqJG = object_1 as FloorType;
			if (r7QPJNDBqJG != null)
			{
				compoundStructure = r7QPJNDBqJG.GetCompoundStructure();
				action = (CompoundStructure structure) =>
				{
					r7QPJNDBqJG.SetCompoundStructure(structure);
				};
			}
			else
			{
				WallType qLGPJTxeiwo = object_1 as WallType;
				if (qLGPJTxeiwo != null)
				{
					compoundStructure = qLGPJTxeiwo.GetCompoundStructure();
					action = (CompoundStructure structure) =>
					{
						qLGPJTxeiwo.SetCompoundStructure(structure);
					};
				}
			}
			if (compoundStructure == null || action == null)
			{
				return;
			}
			int firstCoreLayerIndex = compoundStructure.GetFirstCoreLayerIndex();
			if (firstCoreLayerIndex < 0)
			{
				return;
			}
			if (double_0 > 0.0)
			{
				compoundStructure.SetLayerWidth(firstCoreLayerIndex, double_0 / 304.8);
			}
			if (!string.IsNullOrEmpty(string_0))
			{
				Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || m.Name.ToLower().Contains(string_0.ToLower()));
				if (material != null)
				{
					compoundStructure.SetMaterialId(firstCoreLayerIndex, material.Id);
				}
			}
			action(compoundStructure);
		}
		catch
		{
		}
	}

	private static void GIYLcUvM3Uo(Element element_0, string string_0, Document document_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || m.Name.ToLower().Contains(string_0.ToLower()));
			if (material == null)
			{
				return;
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			if (parameter == null || parameter.IsReadOnly)
			{
				Parameter parameter2 = element_0.LookupParameter("Material") ?? element_0.LookupParameter("Vật liệu");
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(material.Id);
				}
			}
			else
			{
				parameter.Set(material.Id);
			}
		}
		catch
		{
		}
	}

	private static string G18LcL6ruQk(Element element_0, Document document_0)
	{
		if (element_0 == null)
		{
			return "B25";
		}
		try
		{
			ElementId typeId = element_0.GetTypeId();
			ElementType elementType = document_0.GetElement(typeId) as ElementType;
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM) ?? ((Element)elementType)?.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			object obj;
			if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
			{
				Element element = document_0.GetElement(parameter.AsElementId());
				if (element == null)
				{
					obj = null;
				}
				else
				{
					obj = element.Name;
					if (obj != null)
					{
						goto IL_006e;
					}
				}
				obj = "B25";
				goto IL_006e;
			}
			object obj2 = element_0.LookupParameter("Material");
			if (obj2 == null)
			{
				obj2 = element_0.LookupParameter("Vật liệu");
				if (obj2 == null)
				{
					if (elementType != null)
					{
						obj2 = elementType.LookupParameter("Material");
						if (obj2 != null)
						{
							goto IL_00bb;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = elementType?.LookupParameter("Vật liệu");
				}
			}
			goto IL_00bb;
			IL_00a5:
			object obj3;
			return (string)obj3;
			IL_00bb:
			Parameter parameter2 = (Parameter)obj2;
			if (parameter2 != null && parameter2.AsElementId() != ElementId.InvalidElementId)
			{
				Element element2 = document_0.GetElement(parameter2.AsElementId());
				if (element2 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = element2.Name;
					if (obj3 != null)
					{
						goto IL_00a5;
					}
				}
				obj3 = "B25";
				goto IL_00a5;
			}
			goto end_IL_0014;
			IL_006e:
			return (string)obj;
			end_IL_0014:;
		}
		catch
		{
		}
		return "B25";
	}

	private static void Pq1LcCmrU43(JObject jobject_0, object object_1, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		try
		{
			int int_ = jobject_0["elementId"].Value<int>();
			Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
			if (element != null)
			{
				Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false
				};
				GeometryElement geometryElement = element.get_Geometry(options);
				if (geometryElement == null)
				{
					modelImportCommandResult_0.Error = "Element khong co hinh hoc.";
					return;
				}
				List<XYZ> list = new List<XYZ>();
				List<int[]> list2 = new List<int[]>();
				JGeLciRVAyV(geometryElement, list, list2);
				if (list.Count != 0)
				{
					JArray jArray = new JArray();
					foreach (XYZ item3 in list)
					{
						JArray item = new JArray
						{
							item3.X * 304.8,
							item3.Y * 304.8,
							item3.Z * 304.8
						};
						jArray.Add(item);
					}
					JArray jArray2 = new JArray();
					foreach (int[] item4 in list2)
					{
						JArray item2 = new JArray
						{
							item4[0],
							item4[1],
							item4[2]
						};
						jArray2.Add(item2);
					}
					modelImportCommandResult_0.Data["vertices"] = jArray;
					modelImportCommandResult_0.Data["triangles"] = jArray2;
					modelImportCommandResult_0.Success = true;
				}
				else
				{
					modelImportCommandResult_0.Error = "Khong extract duoc solid mesh nao.";
				}
			}
			else
			{
				modelImportCommandResult_0.Error = "Khong tim thay element.";
			}
		}
		catch (Exception ex)
		{
			modelImportCommandResult_0.Error = "Loi khi lay solid mesh: " + ex.Message;
		}
	}

	private static void JGeLciRVAyV(object object_1, List<XYZ> list_0, List<int[]> list_1)
	{
		if (!(object_1 is GeometryElement geometryElement))
		{
			if (!(object_1 is GeometryInstance { Transform: var transform } geometryInstance))
			{
				if (!(object_1 is Solid { Volume: >0.0 } solid))
				{
					return;
				}
				{
					foreach (Face face in solid.Faces)
					{
						Mesh mesh = face.Triangulate();
						if (mesh != null)
						{
							int count = list_0.Count;
							for (int i = 0; i < mesh.Vertices.Count; i++)
							{
								list_0.Add(mesh.Vertices[i]);
							}
							for (int j = 0; j < mesh.NumTriangles; j++)
							{
								MeshTriangle meshTriangle = mesh.get_Triangle(j);
								list_1.Add(new int[3]
								{
									(int)meshTriangle.get_Index(0) + count,
									(int)meshTriangle.get_Index(1) + count,
									(int)meshTriangle.get_Index(2) + count
								});
							}
						}
					}
					return;
				}
			}
			GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
			if (!(symbolGeometry != null))
			{
				return;
			}
			List<XYZ> list = new List<XYZ>();
			List<int[]> list2 = new List<int[]>();
			JGeLciRVAyV(symbolGeometry, list, list2);
			int count2 = list_0.Count;
			foreach (XYZ item in list)
			{
				list_0.Add(transform.OfPoint(item));
			}
			{
				foreach (int[] item2 in list2)
				{
					list_1.Add(new int[3]
					{
						item2[0] + count2,
						item2[1] + count2,
						item2[2] + count2
					});
				}
				return;
			}
		}
		foreach (GeometryObject item3 in geometryElement)
		{
			JGeLciRVAyV(item3, list_0, list_1);
		}
	}

	private static void zL4LcewaBy2(JObject jobject_0, object object_1, Document document_0, ModelImportCommandResult modelImportCommandResult_0)
	{
		try
		{
			JArray jArray = jobject_0["vertices"] as JArray;
			JArray jArray2 = jobject_0["triangles"] as JArray;
			string text = jobject_0["categoryName"].Value<string>();
			Category category = null;
			try
			{
				BuiltInCategory categoryId = (BuiltInCategory)Enum.Parse(typeof(BuiltInCategory), text);
				category = Category.GetCategory(document_0, categoryId);
			}
			catch
			{
				category = ((CategoryNameMap)document_0.Settings.Categories).get_Item(text);
			}
			if (category != null)
			{
				TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
				tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.Solid;
				tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Salvage;
				tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
				List<XYZ> list = new List<XYZ>();
				foreach (JArray item in jArray)
				{
					list.Add(new XYZ(item[0].Value<double>() / 304.8, item[1].Value<double>() / 304.8, item[2].Value<double>() / 304.8));
				}
				foreach (JArray item2 in jArray2)
				{
					int index = item2[0].Value<int>();
					int index2 = item2[1].Value<int>();
					int index3 = item2[2].Value<int>();
					List<XYZ> outerLoopVertices = new List<XYZ>
					{
						list[index],
						list[index2],
						list[index3]
					};
					tessellatedShapeBuilder.AddFace(new TessellatedFace(outerLoopVertices, ElementId.InvalidElementId));
				}
				IList<GeometryObject> list2 = null;
				try
				{
					tessellatedShapeBuilder.CloseConnectedFaceSet();
					tessellatedShapeBuilder.Build();
					list2 = tessellatedShapeBuilder.GetBuildResult().GetGeometricalObjects();
				}
				catch
				{
					TessellatedShapeBuilder tessellatedShapeBuilder2 = new TessellatedShapeBuilder();
					tessellatedShapeBuilder2.Target = TessellatedShapeBuilderTarget.Mesh;
					tessellatedShapeBuilder2.Fallback = TessellatedShapeBuilderFallback.Salvage;
					tessellatedShapeBuilder2.OpenConnectedFaceSet(isSolid: true);
					foreach (JArray item3 in jArray2)
					{
						int index4 = item3[0].Value<int>();
						int index5 = item3[1].Value<int>();
						int index6 = item3[2].Value<int>();
						List<XYZ> outerLoopVertices2 = new List<XYZ>
						{
							list[index4],
							list[index5],
							list[index6]
						};
						tessellatedShapeBuilder2.AddFace(new TessellatedFace(outerLoopVertices2, ElementId.InvalidElementId));
					}
					tessellatedShapeBuilder2.CloseConnectedFaceSet();
					tessellatedShapeBuilder2.Build();
					list2 = tessellatedShapeBuilder2.GetBuildResult().GetGeometricalObjects();
				}
				if (list2 == null || list2.Count == 0)
				{
					modelImportCommandResult_0.Error = "Khong build duoc hinh hoc DirectShape ke ca sau khi fallback ve Mesh.";
					return;
				}
				DirectShape directShape = DirectShape.CreateElement(document_0, category.Id);
				directShape.SetShape(list2);
				modelImportCommandResult_0.Data["id"] = directShape.Id.bqynAg4Pog4();
				modelImportCommandResult_0.Success = true;
			}
			else
			{
				modelImportCommandResult_0.Error = "Category " + text + " khong hop le.";
			}
		}
		catch (Exception ex)
		{
			modelImportCommandResult_0.Error = "Loi khi tao DirectShape: " + ex.Message;
		}
	}

	private static void Cp1Lcle1hWd(Element element_0, object object_1, Document document_0, JObject jobject_0, object object_2, JToken jtoken_0, string string_0, ref int int_0, Action<string> action_0)
	{
		try
		{
			int num = element_0.Id.bqynAg4Pog4();
			JObject jobject_1 = new JObject { ["elementId"] = num };
			ModelImportCommandResult modelImportCommandResult = new ModelImportCommandResult();
			Pq1LcCmrU43(jobject_1, object_1, document_0, modelImportCommandResult);
			if (modelImportCommandResult.Success)
			{
				string text = element_0.Category.BuiltInCategory.ToString();
				((JArray)jobject_0["direct_shapes"]).Add(new JObject
				{
					["source_id"] = num,
					["category"] = text,
					["vertices"] = modelImportCommandResult.Data["vertices"],
					["triangles"] = modelImportCommandResult.Data["triangles"],
					["parameters"] = jtoken_0,
					["material_hint"] = string_0
				});
				int_0++;
			}
		}
		catch (Exception ex)
		{
			action_0?.Invoke($"Loi khi export DirectShape {element_0.Id.bqynAg4Pog4()}: {ex.Message}");
		}
	}

	internal static bool mHBfn5wITYkt0hqoI0d6()
	{
		return scLXCTwIc5pqbXSOjybP == null;
	}
}
