using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class HtSteelDirectShapeSync
{
	private static readonly BuiltInCategory[] IHHMHqY94GC;

	private readonly Document EU5MHgrsF5h;

	internal static object TWyfuuQWCui6QYYb4Rjw;

	public HtSteelDirectShapeSync(Document document_1)
	{
		EU5MHgrsF5h = document_1 ?? throw new ArgumentNullException("document");
	}

	public static void xvfMHWZ9yxm(Document document_1)
	{
		if (document_1.IsModifiable)
		{
			string[] array = new string[8] { "HT_STEEL_ProjectId", "HT_STEEL_PartId", "HT_STEEL_AssemblyId", "HT_STEEL_Role", "HT_STEEL_Mark", "HT_STEEL_Profile", "HT_STEEL_Material", "HT_STEEL_Signature" };
			foreach (string string_ in array)
			{
				SharedParameterHelper.stMntVMF4T7(document_1, string_, IHHMHqY94GC, SpecTypeId.String.Text);
			}
			array = new string[2] { "HT_STEEL_LengthMm", "HT_STEEL_WeightKg" };
			foreach (string string_2 in array)
			{
				SharedParameterHelper.stMntVMF4T7(document_1, string_2, IHHMHqY94GC, SpecTypeId.Number);
			}
			return;
		}
		throw new InvalidOperationException("Shared parameter phai tao trong Transaction.");
	}

	public static ElementId rWaMH8TF8Qv(Document document_1, string string_0)
	{
		string SbZJuFX5Thb = "HT_Steel " + ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Q355");
		Material material = new FilteredElementCollector(document_1).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => string.Equals(m.Name, SbZJuFX5Thb, StringComparison.OrdinalIgnoreCase));
		if (material != null)
		{
			return material.Id;
		}
		ElementId elementId = Material.Create(document_1, SbZJuFX5Thb);
		if (document_1.GetElement(elementId) is Material material2)
		{
			material2.Color = new Color(150, 160, 175);
			material2.MaterialClass = "Metal";
		}
		return elementId;
	}

	public Dictionary<string, DirectShape> IQiMH5Ff87q(string string_0)
	{
		Dictionary<string, DirectShape> dictionary = new Dictionary<string, DirectShape>(StringComparer.Ordinal);
		foreach (DirectShape item in new FilteredElementCollector(EU5MHgrsF5h).OfClass(typeof(DirectShape)).Cast<DirectShape>())
		{
			if (string.Equals(item.ApplicationId, "HtStructural.HtSteel", StringComparison.Ordinal) && string.Equals(m03MHOP11Va(item, "HT_STEEL_ProjectId"), string_0, StringComparison.Ordinal))
			{
				string text = item.ApplicationDataId ?? string.Empty;
				if (text.Length != 0 && !dictionary.ContainsKey(text))
				{
					dictionary[text] = item;
				}
			}
		}
		return dictionary;
	}

	public DirectShapeSyncResult DEgMHuYcXJp(HtSteelModel htSteelModel_0, bool bool_0)
	{
		if (!EU5MHgrsF5h.IsModifiable)
		{
			throw new InvalidOperationException("Dong bo DirectShape phai chay trong Transaction.");
		}
		DirectShapeSyncResult directShapeSyncResult2 = new DirectShapeSyncResult();
		Dictionary<string, DirectShape> dictionary = IQiMH5Ff87q(htSteelModel_0.ProjectId);
		Dictionary<string, ElementId> dictionary2 = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		HashSet<string> H4FJudJO5gv = new HashSet<string>(StringComparer.Ordinal);
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			H4FJudJO5gv.Add(part.Id);
			string text = part.Signature();
			dictionary.TryGetValue(part.Id, out var value);
			ElementId elementId = n4AMH1sTynx(part);
			if (value != null && value.Category != null && value.Category.Id != elementId)
			{
				EU5MHgrsF5h.Delete(value.Id);
				value = null;
			}
			if (value == null || !string.Equals(m03MHOP11Va(value, "HT_STEEL_Signature"), text, StringComparison.Ordinal))
			{
				DirectShape directShape = null;
				try
				{
					stopwatch.Start();
					PartSolid cguYPNTJXhq2BXiUG8vq_ = HtPartSolidBuilder.RUOMwCVryiR(part);
					stopwatch.Stop();
					stopwatch2.Start();
					HtISection? section = part.Section;
					object obj;
					if (section != null)
					{
						obj = section.Material;
						if (obj != null)
						{
							goto IL_00fb;
						}
					}
					else
					{
						obj = null;
					}
					obj = "Q355";
					goto IL_00fb;
					IL_00fb:
					string text2 = (string)obj;
					if (!dictionary2.TryGetValue(text2, out var value2))
					{
						value2 = (dictionary2[text2] = rWaMH8TF8Qv(EU5MHgrsF5h, text2));
					}
					DirectShapeGeometryResult directShapeGeometryResult2 = DirectShapeGeometryBuilder.NHWMHJIfjL1(cguYPNTJXhq2BXiUG8vq_, value2);
					if (!directShapeGeometryResult2.IsSolid)
					{
						directShapeSyncResult2.MeshCount++;
					}
					else
					{
						directShapeSyncResult2.SolidCount++;
					}
					bool flag = value == null;
					if (value == null)
					{
						value = DirectShape.CreateElement(EU5MHgrsF5h, elementId);
						value.ApplicationId = "HtStructural.HtSteel";
						value.ApplicationDataId = part.Id;
						directShape = value;
					}
					value.SetShape(directShapeGeometryResult2.Geometry);
					jsvMH7bh3wu(value, htSteelModel_0, part, text);
					value.Pinned = true;
					stopwatch2.Stop();
					if (flag)
					{
						directShapeSyncResult2.Created++;
					}
					else
					{
						directShapeSyncResult2.Updated++;
					}
				}
				catch (Exception ex)
				{
					stopwatch.Stop();
					stopwatch2.Stop();
					if (directShape != null && directShape.IsValidObject)
					{
						EU5MHgrsF5h.Delete(directShape.Id);
					}
					directShapeSyncResult2.Errors.Add(part.Id + ": " + ex.Message);
				}
			}
			else
			{
				directShapeSyncResult2.Unchanged++;
			}
		}
		if (bool_0)
		{
			foreach (ElementId item in (from pair in dictionary
				where !H4FJudJO5gv.Contains(pair.Key) && pair.Value.IsValidObject
				select pair.Value.Id).ToList())
			{
				EU5MHgrsF5h.Delete(item);
				directShapeSyncResult2.Deleted++;
			}
		}
		directShapeSyncResult2.KernelMs = stopwatch.ElapsedMilliseconds;
		directShapeSyncResult2.RevitMs = stopwatch2.ElapsedMilliseconds;
		return directShapeSyncResult2;
	}

	public int DeleteAll(string projectId)
	{
		if (!EU5MHgrsF5h.IsModifiable)
		{
			throw new InvalidOperationException("Xoa DirectShape phai chay trong Transaction.");
		}
		List<ElementId> list = IQiMH5Ff87q(projectId).Values.Select((DirectShape item) => item.Id).ToList();
		if (list.Count > 0)
		{
			EU5MHgrsF5h.Delete(list);
		}
		return list.Count;
	}

	private static ElementId n4AMH1sTynx(HtPart htPart_0)
	{
		switch (htPart_0.Kind)
		{
		case HtPartKind.Plate:
		case HtPartKind.BoltGroup:
		case HtPartKind.Weld:
			return new ElementId(BuiltInCategory.OST_StructConnections);
		default:
			return new ElementId(BuiltInCategory.OST_GenericModel);
		case HtPartKind.Column:
			return new ElementId(BuiltInCategory.OST_StructuralColumns);
		case HtPartKind.Beam:
			return new ElementId(BuiltInCategory.OST_StructuralFraming);
		}
	}

	private static void jsvMH7bh3wu(Element element_0, HtSteelModel htSteelModel_0, HtPart htPart_0, string string_0)
	{
		SetText(element_0, "HT_STEEL_ProjectId", htSteelModel_0.ProjectId);
		SetText(element_0, "HT_STEEL_PartId", htPart_0.Id);
		SetText(element_0, "HT_STEEL_AssemblyId", htPart_0.AssemblyId);
		SetText(element_0, "HT_STEEL_Role", htPart_0.Role);
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_0066;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0066;
		IL_0091:
		object obj2;
		SetText(element_0, "HT_STEEL_Material", (string)obj2);
		SetNumber(element_0, "HT_STEEL_LengthMm", Math.Round(htPart_0.LengthMm, 1));
		SetNumber(element_0, "HT_STEEL_WeightKg", Math.Round(htPart_0.WeightKg, 2));
		SetText(element_0, "HT_STEEL_Mark", htPart_0.Mark);
		SetText(element_0, "HT_STEEL_Signature", string_0);
		return;
		IL_0066:
		SetText(element_0, "HT_STEEL_Profile", (string)obj);
		HtISection? section2 = htPart_0.Section;
		if (section2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = section2.Material;
			if (obj2 != null)
			{
				goto IL_0091;
			}
		}
		obj2 = string.Empty;
		goto IL_0091;
	}

	private static string m03MHOP11Va(Element element_0, string string_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter == null || parameter.StorageType != StorageType.String)
		{
			return string.Empty;
		}
		return parameter.AsString() ?? string.Empty;
	}

	private static void SetText(Element element, string name, string value)
	{
		Parameter parameter = element.LookupParameter(name);
		if (parameter != null)
		{
			if (parameter.IsReadOnly || parameter.StorageType != StorageType.String)
			{
				throw new InvalidOperationException("Không ghi được tham số " + name + ".");
			}
			parameter.Set(value ?? string.Empty);
			return;
		}
		throw new InvalidOperationException("Không tìm thấy tham số " + name + " trên DirectShape (category chưa được gán).");
	}

	private static void SetNumber(Element element, string name, double value)
	{
		Parameter parameter = element.LookupParameter(name);
		if (parameter == null)
		{
			throw new InvalidOperationException("Không tìm thấy tham số " + name + " trên DirectShape (category chưa được gán).");
		}
		if (parameter.IsReadOnly || parameter.StorageType != StorageType.Double)
		{
			throw new InvalidOperationException("Không ghi được tham số " + name + ".");
		}
		parameter.Set(value);
	}

	static HtSteelDirectShapeSync()
	{
		IHHMHqY94GC = new BuiltInCategory[4]
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructConnections,
			BuiltInCategory.OST_GenericModel
		};
	}

	internal static bool roVBajQWicH4OFBPkitj()
	{
		return TWyfuuQWCui6QYYb4Rjw == null;
	}
}
