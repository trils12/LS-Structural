using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class FormworkVisualizer
{
	public static readonly Dictionary<string, (Color, string)> UUWss08ww5I;

	private static ElementId wZbss2uJh3S;

	internal static object PopuMYwHHqKPcOl6D5m7;

	public static ElementId O1ossDb4suV(Document document_0)
	{
		if (document_0 == null)
		{
			return ElementId.InvalidElementId;
		}
		if (!(wZbss2uJh3S != ElementId.InvalidElementId) || document_0.GetElement(wZbss2uJh3S) == null)
		{
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fpe) => fpe.GetFillPattern().IsSolidFill);
			if (fillPatternElement == null)
			{
				return ElementId.InvalidElementId;
			}
			wZbss2uJh3S = fillPatternElement.Id;
			return wZbss2uJh3S;
		}
		return wZbss2uJh3S;
	}

	public static void Ecfssb3UKed(object object_1, ElementId elementId_1, Color color_0, int int_0 = 30)
	{
		if (object_1 == null || elementId_1 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			ElementId elementId = O1ossDb4suV(((Element)object_1).Document);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			if (elementId != ElementId.InvalidElementId)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color_0);
			}
			overrideGraphicSettings.SetProjectionLineColor(color_0);
			overrideGraphicSettings.SetSurfaceTransparency(Math.Max(0, Math.Min(100, int_0)));
			((View)object_1).SetElementOverrides(elementId_1, overrideGraphicSettings);
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"[FormworkVisualizer] Khong the set override graphics cho Element {elementId_1}: {ex.Message}");
		}
	}

	public static void Lp1ssvtV7yg(Dictionary<string, Color> dictionary_1)
	{
		if (dictionary_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Color> item in dictionary_1)
		{
			if (UUWss08ww5I.ContainsKey(item.Key))
			{
				(Color, string) tuple = UUWss08ww5I[item.Key];
				UUWss08ww5I[item.Key] = (item.Value, tuple.Item2);
			}
		}
	}

	public static void WEDssB5u3a1(Document document_0, int int_0 = 30)
	{
		foreach (KeyValuePair<string, (Color, string)> item3 in UUWss08ww5I)
		{
			string item = item3.Value.Item2;
			Color item2 = item3.Value.Item1;
			string Hid3sp5Ouvw = "Mat_" + item;
			Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(Hid3sp5Ouvw, StringComparison.OrdinalIgnoreCase));
			if (material == null)
			{
				try
				{
					ElementId id = Material.Create(document_0, Hid3sp5Ouvw);
					material = document_0.GetElement(id) as Material;
				}
				catch
				{
				}
			}
			if (material != null)
			{
				try
				{
					material.Color = item2;
					material.Transparency = ((!(item3.Key == "HT_Formwork_Subtracted")) ? Math.Max(0, Math.Min(100, int_0)) : 75);
				}
				catch
				{
				}
			}
		}
	}

	private static ElementId Xo2ssGUXbKU(Document document_0, object object_1)
	{
		if (!UUWss08ww5I.TryGetValue((string)object_1, out var value))
		{
			value = UUWss08ww5I["HT_Formwork_Generic"];
		}
		string krW3szepuIP = "Mat_" + value.Item2;
		Material? material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(krW3szepuIP, StringComparison.OrdinalIgnoreCase));
		object obj;
		if (material != null)
		{
			obj = material.Id;
			if (obj != null)
			{
				goto IL_007f;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_007f;
		IL_007f:
		return (ElementId)obj;
	}

	public static void fOHsshD4bTX(Document document_0, FormworkResult formworkResult_0, double double_0, BuiltInCategory builtInCategory_0, View view_0 = null, bool bool_0 = true, int int_0 = 30)
	{
		if (formworkResult_0 == null || (formworkResult_0.BottomGeometries.Count == 0 && formworkResult_0.SideGeometries.Count == 0))
		{
			return;
		}
		WEDssB5u3a1(document_0, int_0);
		X6ossQFNflF(document_0, formworkResult_0.ElementId);
		string text = "HT_Formwork_Generic";
		string text2 = "HT_Formwork_Generic";
		if (builtInCategory_0 > BuiltInCategory.OST_StructuralFoundation)
		{
			if (builtInCategory_0 == BuiltInCategory.OST_Stairs)
			{
				text = "HT_Formwork_Stair";
				text2 = "HT_Formwork_Stair";
			}
			else if (builtInCategory_0 == BuiltInCategory.OST_Floors)
			{
				text = "HT_Formwork_FloorBottom";
				text2 = "HT_Formwork_FloorSide";
			}
			else
			{
				if (builtInCategory_0 != BuiltInCategory.OST_Walls)
				{
					goto IL_0088;
				}
				text2 = "HT_Formwork_Wall";
			}
		}
		else if (builtInCategory_0 == BuiltInCategory.OST_StructuralColumns)
		{
			text2 = "HT_Formwork_Column";
		}
		else if (builtInCategory_0 != BuiltInCategory.OST_StructuralFraming)
		{
			if (builtInCategory_0 != BuiltInCategory.OST_StructuralFoundation)
			{
				goto IL_0088;
			}
			text2 = "HT_Formwork_Footing";
		}
		else
		{
			text = "HT_Formwork_BeamBottom";
			text2 = "HT_Formwork_BeamSide";
		}
		goto IL_0061;
		IL_0088:
		text = "HT_Formwork_Generic";
		text2 = "HT_Formwork_Generic";
		goto IL_0061;
		IL_0061:
		if (formworkResult_0.BottomGeometries.Count > 0)
		{
			ElementId object_ = Xo2ssGUXbKU(document_0, text);
			RywsswxeoT3(document_0, formworkResult_0, formworkResult_0.BottomGeometries, object_, "Day", text, view_0, bool_0, int_0);
		}
		if (formworkResult_0.SideGeometries.Count > 0)
		{
			ElementId object_2 = Xo2ssGUXbKU(document_0, text2);
			RywsswxeoT3(document_0, formworkResult_0, formworkResult_0.SideGeometries, object_2, "Thanh", text2, view_0, bool_0, int_0);
		}
	}

	private static void RywsswxeoT3(Document document_0, FormworkResult formworkResult_0, List<GeometryObject> list_0, object object_1, string string_0, object object_2, object object_3, bool bool_0, int int_0)
	{
		if (list_0 == null || list_0.Count == 0 || formworkResult_0 == null)
		{
			return;
		}
		long value = formworkResult_0.ElementId.bqynAg4Pog4();
		string value2 = formworkResult_0.Name ?? "Host";
		DirectShape directShape = null;
		try
		{
			directShape = DirectShape.CreateElement(document_0, new ElementId(BuiltInCategory.OST_SpecialityEquipment));
			directShape.ApplicationId = "HtStructural";
			directShape.ApplicationDataId = $"Host_{value}_{string_0}";
			directShape.Name = $"VK_{string_0}_{value2}_{value}";
			List<GeometryObject> list = new List<GeometryObject>();
			foreach (GeometryObject item in list_0)
			{
				try
				{
					List<GeometryObject> shape = new List<GeometryObject> { item };
					if (!directShape.IsValidShape(shape))
					{
						LogHelper.WjZndVAcK3k($"[FormworkVisualizer] Parent={value} {string_0} bo qua 1 GeometryObject khong hop le.");
					}
					else
					{
						list.Add(item);
					}
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k($"[FormworkVisualizer] Parent={value} {string_0} bo qua 1 GeometryObject vi loi: {ex.Message}");
				}
			}
			if (list.Count != 0)
			{
				Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null && !parameter.IsReadOnly)
				{
					string value3 = formworkResult_0.HostMark ?? string.Empty;
					parameter.Set(value3);
				}
				Parameter parameter2 = ((Element)directShape).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					string value4 = ((!(string_0 == "Day")) ? "Ván khuôn thành" : "Ván khuôn đáy");
					parameter2.Set(value4);
				}
				directShape.SetShape(list);
				try
				{
					Parameter parameter3 = directShape.LookupParameter("HT_Formwork_Host_Name");
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(value2);
					}
					Parameter parameter4 = directShape.LookupParameter("HT_Formwork_Host_Id");
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(value.ToString());
					}
					Parameter parameter5 = directShape.LookupParameter("HT_Formwork_Type");
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						parameter5.Set((!(string_0 == "Day")) ? "Ván khuôn thành" : "Ván khuôn đáy");
					}
					double value5 = ((!(string_0 == "Day")) ? formworkResult_0.SideArea : formworkResult_0.BottomArea) / 0.09290304;
					Parameter parameter6 = directShape.LookupParameter("HT_Formwork_Total_Area");
					if (parameter6 != null && !parameter6.IsReadOnly)
					{
						parameter6.Set(value5);
					}
					Parameter parameter7 = directShape.LookupParameter("HT_Formwork_Description");
					if (parameter7 != null && !parameter7.IsReadOnly)
					{
						parameter7.Set(formworkResult_0.Description);
					}
				}
				catch
				{
				}
				if (bool_0 && object_3 != null && UUWss08ww5I.TryGetValue((string)object_2, out var value6))
				{
					Ecfssb3UKed(object_3, directShape.Id, value6.Item1, int_0);
				}
			}
			else
			{
				LogHelper.WjZndVAcK3k($"[FormworkVisualizer] Parent={value} {string_0} khong con GeometryObject hop le - bo qua.");
				document_0.Delete(directShape.Id);
			}
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1($"[FormworkVisualizer] Parent={value} {string_0} Loi khi tao DirectShape", ex2);
			if (directShape != null && directShape.IsValidObject)
			{
				try
				{
					document_0.Delete(directShape.Id);
					return;
				}
				catch
				{
					return;
				}
			}
		}
	}

	public static void X6ossQFNflF(Document document_0, ElementId elementId_1)
	{
		List<DirectShape> list = JGJssrwAtlQ(document_0, elementId_1);
		if (list.Count <= 0)
		{
			return;
		}
		try
		{
			document_0.Delete(list.Select((DirectShape ds) => ds.Id).ToList());
		}
		catch
		{
		}
	}

	public static void axess6f2oF8(Document document_0)
	{
		IEnumerable<DirectShape> enumerable = new FilteredElementCollector(document_0).OfClass(typeof(DirectShape)).Cast<DirectShape>();
		List<ElementId> list = new List<ElementId>();
		foreach (DirectShape item in enumerable)
		{
			if (item.ApplicationDataId != null && item.ApplicationDataId.StartsWith("Host_"))
			{
				list.Add(item.Id);
				continue;
			}
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null && parameter.HasValue)
			{
				string text = parameter.AsString();
				if (text.StartsWith("HT_Formwork_Visual_") || text.StartsWith("VK_"))
				{
					list.Add(item.Id);
					continue;
				}
			}
			if (item.Name != null && (item.Name.StartsWith("HT_Formwork_") || item.Name.StartsWith("VK_")))
			{
				list.Add(item.Id);
			}
		}
		if (list.Count > 0)
		{
			try
			{
				document_0.Delete(list);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("[FormworkVisualizer] Loi khi xoa toan bo van khuon", ex);
			}
		}
	}

	public static List<DirectShape> JGJssrwAtlQ(Document document_0, ElementId elementId_1)
	{
		IEnumerable<DirectShape> enumerable = new FilteredElementCollector(document_0).OfClass(typeof(DirectShape)).Cast<DirectShape>();
		long value = elementId_1.bqynAg4Pog4();
		string value2 = $"Host_{value}_";
		string text = $"HT_Formwork_Visual_{value}";
		string value3 = $"_{value}";
		List<DirectShape> list = new List<DirectShape>();
		foreach (DirectShape item in enumerable)
		{
			if (item.ApplicationDataId == null || !item.ApplicationDataId.StartsWith(value2))
			{
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter == null || !parameter.HasValue || !(parameter.AsString() == text))
				{
					if (item.Name == null || !item.Name.EndsWith(value3))
					{
						Parameter parameter2 = item.LookupParameter("HT_Formwork_Host_Id");
						if (parameter2 != null && parameter2.HasValue && parameter2.AsString() == value.ToString())
						{
							list.Add(item);
						}
					}
					else
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static int zpEssXF0tyi(Document document_0, Element element_0, int int_0 = 30)
	{
		if (document_0 == null || element_0 == null)
		{
			return 0;
		}
		IEnumerable<DirectShape> enumerable = new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(DirectShape)).Cast<DirectShape>();
		int num = 0;
		foreach (DirectShape item in enumerable)
		{
			if (item.Name == null || (!item.Name.StartsWith("VK_") && !item.Name.StartsWith("HT_Formwork_")))
			{
				continue;
			}
			string key = "HT_Formwork_Generic";
			string name = item.Name;
			if (name.Contains("Mong") || name.Contains("Footing"))
			{
				key = "HT_Formwork_Footing";
			}
			else if (name.Contains("Cot") || name.Contains("Column"))
			{
				key = "HT_Formwork_Column";
			}
			else if (name.Contains("Vach") || name.Contains("Wall"))
			{
				key = "HT_Formwork_Wall";
			}
			else if (name.Contains("DayDam") || (name.Contains("Dam") && name.Contains("Day")))
			{
				key = "HT_Formwork_BeamBottom";
			}
			else if (!name.Contains("ThanhDam") && (!name.Contains("Dam") || !name.Contains("Thanh")))
			{
				if (!name.Contains("DaySan") && (!name.Contains("San") || !name.Contains("Day")))
				{
					if (name.Contains("ThanhSan") || (name.Contains("San") && name.Contains("Thanh")))
					{
						key = "HT_Formwork_FloorSide";
					}
					else if (name.Contains("CauThang") || name.Contains("Stair"))
					{
						key = "HT_Formwork_Stair";
					}
					else if (!name.Contains("Day"))
					{
						if (name.Contains("Thanh"))
						{
							key = "HT_Formwork_BeamSide";
						}
					}
					else
					{
						key = "HT_Formwork_BeamBottom";
					}
				}
				else
				{
					key = "HT_Formwork_FloorBottom";
				}
			}
			else
			{
				key = "HT_Formwork_BeamSide";
			}
			if (UUWss08ww5I.TryGetValue(key, out var value))
			{
				Ecfssb3UKed(element_0, item.Id, value.Item1, int_0);
				num++;
			}
		}
		return num;
	}

	static FormworkVisualizer()
	{
		UUWss08ww5I = new Dictionary<string, (Color, string)>
		{
			{
				"HT_Formwork_Footing",
				(new Color(0, 153, 76), "HT_VanKhuon_Mong")
			},
			{
				"HT_Formwork_Column",
				(new Color(byte.MaxValue, 204, 0), "HT_VanKhuon_Cot")
			},
			{
				"HT_Formwork_Wall",
				(new Color(30, 144, byte.MaxValue), "HT_VanKhuon_Vach")
			},
			{
				"HT_Formwork_BeamBottom",
				(new Color(180, 90, 30), "HT_VanKhuon_DayDam")
			},
			{
				"HT_Formwork_BeamSide",
				(new Color(byte.MaxValue, 140, 0), "HT_VanKhuon_ThanhDam")
			},
			{
				"HT_Formwork_FloorBottom",
				(new Color(230, 30, 130), "HT_VanKhuon_DaySan")
			},
			{
				"HT_Formwork_FloorSide",
				(new Color(220, 38, 38), "HT_VanKhuon_ThanhSan")
			},
			{
				"HT_Formwork_Stair",
				(new Color(153, 76, 0), "HT_VanKhuon_CauThang")
			},
			{
				"HT_Formwork_Generic",
				(new Color(120, 130, 145), "HT_VanKhuon_Generic")
			},
			{
				"HT_Formwork_Subtracted",
				(new Color(byte.MaxValue, 0, 0), "HT_VanKhuon_GiaoTru")
			}
		};
		wZbss2uJh3S = ElementId.InvalidElementId;
	}

	internal static bool rkDErpwHU7waUbfZLnTZ()
	{
		return PopuMYwHHqKPcOl6D5m7 == null;
	}
}
