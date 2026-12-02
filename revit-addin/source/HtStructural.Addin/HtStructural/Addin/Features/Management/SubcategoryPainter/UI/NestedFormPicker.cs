using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

using Family = Autodesk.Revit.DB.Family;
using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class NestedFormPicker
{
	private sealed class KxUJyoPbNNdtFg644aW4
	{
		public object Element;

		public double Distance;

		public double Volume;

		public bool nkqPbcRvlKi;

		public string Label;

		internal static object YS3fjP0Z8AKdrIGKxLE5;

		internal static bool pQ3t6t0Z5KnCbirbEWTV()
		{
			return YS3fjP0Z8AKdrIGKxLE5 == null;
		}
	}

	private readonly Document x2JLhdgGxru;

	private readonly FamilyDocumentSession kJeLhpRtmUb;

	[CompilerGenerated]
	private Solid bddLhtwsT9o;

	internal static object jpl0dnwWJANMXnrh7X5f;

	internal Solid LastPickedSolid
	{
		[CompilerGenerated]
		get
		{
			return bddLhtwsT9o;
		}
		[CompilerGenerated]
		private set
		{
			bddLhtwsT9o = value;
		}
	}

	internal NestedFormPicker(Document document_1, FamilyDocumentSession familyDocumentSession_0)
	{
		x2JLhdgGxru = document_1;
		kJeLhpRtmUb = familyDocumentSession_0;
	}

	internal FormPickResult p0MLh7ujcRN(Reference reference_0)
	{
		FormPickResult formPickResult = new FormPickResult();
		LastPickedSolid = null;
		SubcategoryPainterLogger.Section("PICK");
		if (reference_0 == null)
		{
			formPickResult.ErrorMessage = "Khong nhan duoc doi tuong.";
			return formPickResult;
		}
		Element element = x2JLhdgGxru.GetElement(reference_0.ElementId);
		if (element is FamilyInstance { Symbol: var symbol } familyInstance)
		{
			Family family = symbol?.Family;
			if (family == null)
			{
				formPickResult.ErrorMessage = "Khong xac dinh duoc family cua doi tuong.";
				return formPickResult;
			}
			SubcategoryPainterLogger.Log("Instance " + familyInstance.Id?.ToString() + " thuoc family '" + family.Name + "'");
			if (family.IsInPlace)
			{
				formPickResult.ErrorMessage = "'" + family.Name + "' la family tai cho (in-place). Revit API khong cho EditFamily voi family tai cho, phai sua thu cong trong Revit.";
				SubcategoryPainterLogger.Log("Tu choi: family tai cho");
				return formPickResult;
			}
			if (family.IsEditable)
			{
				XYZ globalPoint = reference_0.GlobalPoint;
				if (globalPoint != null)
				{
					SubcategoryPainterLogger.Log($"Diem click (project): ({globalPoint.X:F4},{globalPoint.Y:F4},{globalPoint.Z:F4})");
					Solid solid = (LastPickedSolid = vVQLhorGYR4(familyInstance, reference_0, globalPoint, out var transform_));
					if (solid != null)
					{
						SubcategoryPainterLogger.Log("Solid duoc pick (project): " + FamilyChainNode.tO0LhRPZQCr(solid));
					}
					else
					{
						SubcategoryPainterLogger.Log("Khong xac dinh duoc solid chua mat duoc pick - van tiep tuc bang diem click.");
					}
					if (transform_ != null)
					{
						XYZ xYZ;
						try
						{
							xYZ = transform_.Inverse.OfPoint(globalPoint);
						}
						catch (Exception ex)
						{
							SubcategoryPainterLogger.Error("Khong nghich dao duoc transform cua instance", ex);
							formPickResult.ErrorMessage = "Khong doi duoc toa do diem click ve he toa do family.";
							return formPickResult;
						}
						SubcategoryPainterLogger.Log($"Diem click (family cap 1): ({xYZ.X:F4},{xYZ.Y:F4},{xYZ.Z:F4})");
						double double_ = ((solid == null) ? (-1.0) : solid.Volume);
						Document document_;
						try
						{
							document_ = kJeLhpRtmUb.Open(x2JLhdgGxru, family);
						}
						catch (Exception ex2)
						{
							SubcategoryPainterLogger.Error("EditFamily that bai cho '" + family.Name + "'", ex2);
							formPickResult.ErrorMessage = "Khong mo duoc family '" + family.Name + "': " + ex2.Message + " (neu family dang mo trong tab khac, hay dong lai roi thu lai)";
							return formPickResult;
						}
						string text = null;
						try
						{
							text = reference_0.ConvertToStableRepresentation(x2JLhdgGxru);
						}
						catch (Exception ex3)
						{
							SubcategoryPainterLogger.Error("Khong lay duoc stable representation", ex3);
						}
						SubcategoryPainterLogger.Log("Stable representation: " + (text ?? "(khong co)"));
						SubcategoryPainterLogger.Log("Type cua instance: " + mZKLhFDH3aN(familyInstance.Symbol) + " - LUU Y: EditFamily mo family o type mac dinh cua chinh file family, kich thuoc trong tai lieu family co the khac ngoai project.");
						if (!g8RLhO95jqy(document_, text, formPickResult))
						{
							SubcategoryPainterLogger.Log("Khong doc duoc id tu stable representation - chuyen sang khop theo hinh hoc.");
							formPickResult.FamilyChain.Clear();
							formPickResult.NestedPath.Clear();
							koyLhgiAM5J(document_, xYZ, double_, formPickResult, 0);
							return formPickResult;
						}
						return formPickResult;
					}
					formPickResult.ErrorMessage = "Khong xac dinh duoc he toa do cua family instance.";
					return formPickResult;
				}
				formPickResult.ErrorMessage = "Khong lay duoc diem click tren mat vua chon. Hay pick truc tiep len be mat khoi.";
				return formPickResult;
			}
			formPickResult.ErrorMessage = "Family '" + family.Name + "' khong o trang thai chinh sua duoc (co the dang bi khoa hoac la family he thong).";
			SubcategoryPainterLogger.Log("Tu choi: family khong editable");
			return formPickResult;
		}
		formPickResult.ErrorMessage = "Doi tuong nay khong phai family instance. Tuong, san, mai, cot he (system family) khong co subcategory cho khoi hinh hoc nen khong gan duoc.";
		SubcategoryPainterLogger.Log("Tu choi: element " + reference_0.ElementId?.ToString() + " khong phai FamilyInstance (" + ((element != null) ? element.GetType().Name : "null") + ")");
		return formPickResult;
	}

	private bool g8RLhO95jqy(Document document_1, string string_0, FormPickResult n0vi0eLwcyRmK7ObOWF8_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = string_0.Split(':');
			Document document = document_1;
			int num = 0;
			n0vi0eLwcyRmK7ObOWF8_0.FamilyChain.Add(LRyLhY6NJgP(document));
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = ((text != null) ? text.Trim() : string.Empty);
				if (text2.Length < 20 || text2.IndexOf('-') < 0)
				{
					continue;
				}
				Element element = null;
				try
				{
					element = document.GetElement(text2);
				}
				catch
				{
				}
				if (element == null)
				{
					continue;
				}
				SubcategoryPainterLogger.Log("  token '" + text2 + "' -> " + element.GetType().Name + " " + element.Id?.ToString() + " trong '" + LRyLhY6NJgP(document) + "'");
				if (!(element is FamilyInstance familyInstance))
				{
					if (OMLLhqExRLG(element))
					{
						n0vi0eLwcyRmK7ObOWF8_0.Success = true;
						n0vi0eLwcyRmK7ObOWF8_0.FormId = element.Id;
						n0vi0eLwcyRmK7ObOWF8_0.FormName = Ve5LhKr3Adj(element);
						n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory = ObZLhExVrgE(element);
						prkLh4HPNcQ(document, n0vi0eLwcyRmK7ObOWF8_0);
						SubcategoryPainterLogger.Log("  => KHOP CHINH XAC qua stable representation: " + n0vi0eLwcyRmK7ObOWF8_0.FormName + ", subcategory hien tai: " + (string.IsNullOrEmpty(n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory) ? "(khong co)" : n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory));
						return true;
					}
					continue;
				}
				Family family = ((familyInstance.Symbol == null) ? null : familyInstance.Symbol.Family);
				if (family == null || !family.IsEditable)
				{
					SubcategoryPainterLogger.Log("  family long khong chinh sua duoc - dung duong nay.");
					return false;
				}
				if (++num > 6)
				{
					SubcategoryPainterLogger.Log("  vuot qua " + 6 + " cap long nhau - dung duong nay.");
					return false;
				}
				try
				{
					document = kJeLhpRtmUb.Open(document, family);
				}
				catch (Exception ex)
				{
					SubcategoryPainterLogger.Error("Khong mo duoc family long '" + family.Name + "'", ex);
					return false;
				}
				n0vi0eLwcyRmK7ObOWF8_0.NestedPath.Add(familyInstance.Id);
				n0vi0eLwcyRmK7ObOWF8_0.FamilyChain.Add(LRyLhY6NJgP(document));
			}
			return false;
		}
		return false;
	}

	private static bool OMLLhqExRLG(object object_1)
	{
		if (!(object_1 is GenericForm genericForm))
		{
			return object_1 is FreeFormElement;
		}
		try
		{
			return genericForm.IsSolid;
		}
		catch
		{
			return true;
		}
	}

	private void koyLhgiAM5J(Document document_1, XYZ xyz_0, double double_0, FormPickResult n0vi0eLwcyRmK7ObOWF8_0, int int_0)
	{
		string text = LRyLhY6NJgP(document_1);
		n0vi0eLwcyRmK7ObOWF8_0.FamilyChain.Add(text);
		SubcategoryPainterLogger.Log("--- Cap " + int_0 + ": tai lieu family '" + text + "' ---");
		SubcategoryPainterLogger.Log($"  Diem tim kiem: ({xyz_0.X:F4},{xyz_0.Y:F4},{xyz_0.Z:F4})");
		if (int_0 <= 6)
		{
			List<KxUJyoPbNNdtFg644aW4> list = new List<KxUJyoPbNNdtFg644aW4>();
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (Element item in bIULhaJZYlm(document_1))
			{
				if (hashSet.Add(item.Id))
				{
					List<Solid> list2 = SolidGeometryHelper.MD0LhQF4Co6(item, bool_0: false);
					list.Add(new KxUJyoPbNNdtFg644aW4
					{
						Element = item,
						Distance = SolidGeometryHelper.k4dLhreRPEJ(list2, xyz_0),
						Volume = SolidGeometryHelper.TotalVolume(list2),
						nkqPbcRvlKi = false,
						Label = Ve5LhKr3Adj(item)
					});
				}
			}
			foreach (Element item2 in new FilteredElementCollector(document_1).OfClass(typeof(FamilyInstance)))
			{
				if (item2 is FamilyInstance familyInstance)
				{
					List<Solid> list3 = SolidGeometryHelper.MD0LhQF4Co6(familyInstance, bool_0: false);
					if (list3.Count != 0)
					{
						list.Add(new KxUJyoPbNNdtFg644aW4
						{
							Element = familyInstance,
							Distance = SolidGeometryHelper.k4dLhreRPEJ(list3, xyz_0),
							Volume = SolidGeometryHelper.TotalVolume(list3),
							nkqPbcRvlKi = true,
							Label = "[nested] " + mZKLhFDH3aN(familyInstance)
						});
					}
				}
			}
			if (list.Count == 0)
			{
				n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Family '" + text + "' khong co khoi hinh hoc nao de gan.";
				SubcategoryPainterLogger.Log("  Khong co ung vien nao.");
				return;
			}
			list.Sort((KxUJyoPbNNdtFg644aW4 a, KxUJyoPbNNdtFg644aW4 b) => a.Distance.CompareTo(b.Distance));
			foreach (KxUJyoPbNNdtFg644aW4 item3 in list)
			{
				SubcategoryPainterLogger.Log(string.Format("  ung vien: {0,-40} d={1} V={2:F6}", item3.Label, (item3.Distance != double.MaxValue) ? item3.Distance.ToString("F6") : "ngoai bien", item3.Volume));
			}
			KxUJyoPbNNdtFg644aW4 kxUJyoPbNNdtFg644aW = list[0];
			KxUJyoPbNNdtFg644aW4 kxUJyoPbNNdtFg644aW2 = ((list.Count <= 1) ? null : list[1]);
			if (kxUJyoPbNNdtFg644aW.Distance <= 1.0)
			{
				if (kxUJyoPbNNdtFg644aW2 == null || kxUJyoPbNNdtFg644aW2.Distance == double.MaxValue || kxUJyoPbNNdtFg644aW.Distance <= kxUJyoPbNNdtFg644aW2.Distance * 0.5 || kxUJyoPbNNdtFg644aW2.Distance - kxUJyoPbNNdtFg644aW.Distance >= 0.33)
				{
					List<KxUJyoPbNNdtFg644aW4> list4 = new List<KxUJyoPbNNdtFg644aW4>();
					foreach (KxUJyoPbNNdtFg644aW4 item4 in list)
					{
						if (Math.Abs(item4.Distance - kxUJyoPbNNdtFg644aW.Distance) <= 0.001)
						{
							list4.Add(item4);
						}
					}
					if (list4.Count > 1)
					{
						if (!(double_0 <= 0.0))
						{
							KxUJyoPbNNdtFg644aW4 kxUJyoPbNNdtFg644aW3 = null;
							double num = double.MaxValue;
							foreach (KxUJyoPbNNdtFg644aW4 item5 in list4)
							{
								double num2 = Math.Abs(item5.Volume - double_0);
								if (num2 < num)
								{
									num = num2;
									kxUJyoPbNNdtFg644aW3 = item5;
								}
							}
							if (kxUJyoPbNNdtFg644aW3 != null)
							{
								kxUJyoPbNNdtFg644aW = kxUJyoPbNNdtFg644aW3;
							}
						}
						foreach (KxUJyoPbNNdtFg644aW4 item6 in list4)
						{
							if (item6 != kxUJyoPbNNdtFg644aW)
							{
								n0vi0eLwcyRmK7ObOWF8_0.AmbiguousCandidates.Add(item6.Label);
							}
						}
						SubcategoryPainterLogger.Log("  Co " + list4.Count + " ung vien cung sat diem click, chon '" + kxUJyoPbNNdtFg644aW.Label + "' theo the tich gan nhat.");
					}
					if (kxUJyoPbNNdtFg644aW.nkqPbcRvlKi)
					{
						FamilyInstance familyInstance2 = (FamilyInstance)kxUJyoPbNNdtFg644aW.Element;
						Family family = familyInstance2.Symbol?.Family;
						if (family == null || !family.IsEditable)
						{
							n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Khoi nay thuoc family long '" + mZKLhFDH3aN(familyInstance2) + "' nhung family do khong chinh sua duoc.";
							return;
						}
						XYZ xyz_1;
						Document document_2;
						try
						{
							xyz_1 = familyInstance2.GetTransform().Inverse.OfPoint(xyz_0);
							document_2 = kJeLhpRtmUb.Open(document_1, family);
						}
						catch (Exception ex)
						{
							SubcategoryPainterLogger.Error("Khong mo duoc family long '" + family.Name + "'", ex);
							n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Khong mo duoc family long '" + family.Name + "': " + ex.Message;
							return;
						}
						n0vi0eLwcyRmK7ObOWF8_0.NestedPath.Add(familyInstance2.Id);
						koyLhgiAM5J(document_2, xyz_1, double_0, n0vi0eLwcyRmK7ObOWF8_0, int_0 + 1);
					}
					else
					{
						Element element = (Element)kxUJyoPbNNdtFg644aW.Element;
						n0vi0eLwcyRmK7ObOWF8_0.Success = true;
						n0vi0eLwcyRmK7ObOWF8_0.FormId = element.Id;
						n0vi0eLwcyRmK7ObOWF8_0.FormName = Ve5LhKr3Adj(element);
						n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory = ObZLhExVrgE(element);
						prkLh4HPNcQ(document_1, n0vi0eLwcyRmK7ObOWF8_0);
						SubcategoryPainterLogger.Log("  => KHOP form " + element.Id?.ToString() + " (" + n0vi0eLwcyRmK7ObOWF8_0.FormName + "), subcategory hien tai: " + ((!string.IsNullOrEmpty(n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory)) ? n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory : "(khong co)"));
					}
				}
				else
				{
					n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Co nhieu khoi cung sat diem click trong family '" + text + "' (" + kxUJyoPbNNdtFg644aW.Label + " cach " + kxUJyoPbNNdtFg644aW.Distance.ToString("F4") + " ft, " + kxUJyoPbNNdtFg644aW2.Label + " cach " + kxUJyoPbNNdtFg644aW2.Distance.ToString("F4") + " ft) nen khong xac dinh chac chan duoc. Hay click vao mot mat dac trung hon cua khoi. Chi tiet: " + SubcategoryPainterLogger.FilePath;
					SubcategoryPainterLogger.Log("  KHONG CHAC CHAN - hai ung vien dau qua sat nhau.");
				}
			}
			else
			{
				n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Khong khop duoc khoi vua chon voi phan tu nao trong family '" + text + "'. Ung vien gan nhat cach diem click " + ((kxUJyoPbNNdtFg644aW.Distance != double.MaxValue) ? (kxUJyoPbNNdtFg644aW.Distance.ToString("F4") + " ft") : "rat xa") + ". Xem chi tiet trong log: " + SubcategoryPainterLogger.FilePath;
				SubcategoryPainterLogger.Log("  KHONG KHOP - ung vien gan nhat qua xa.");
			}
		}
		else
		{
			n0vi0eLwcyRmK7ObOWF8_0.ErrorMessage = "Family long qua " + 6 + " cap - dung lai de tranh de quy vo han.";
		}
	}

	internal static IEnumerable<Element> bIULhaJZYlm(Document document_1)
	{
		List<Element> list = new List<Element>();
		foreach (Element item in new FilteredElementCollector(document_1).WhereElementIsNotElementType())
		{
			if (!(item is GenericForm genericForm))
			{
				if (item is FreeFormElement)
				{
					list.Add(item);
				}
				continue;
			}
			bool flag = true;
			try
			{
				flag = genericForm.IsSolid;
			}
			catch
			{
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal static string Ve5LhKr3Adj(Element element_0)
	{
		string text = mZKLhFDH3aN(element_0);
		string name = element_0.GetType().Name;
		if (string.IsNullOrEmpty(text) || text == name)
		{
			return name + " " + element_0.Id;
		}
		return name + " '" + text + "' " + element_0.Id;
	}

	internal static string ObZLhExVrgE(Element element_0)
	{
		try
		{
			if (element_0 is GenericForm { Subcategory: not null } genericForm)
			{
				return genericForm.Subcategory.Name;
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_ELEM_SUBCATEGORY);
			if (parameter != null && parameter.HasValue)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					Category category = Category.GetCategory(element_0.Document, elementId);
					if (category != null)
					{
						return category.Name;
					}
				}
			}
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Khong doc duoc subcategory hien tai", ex);
		}
		return string.Empty;
	}

	private static void prkLh4HPNcQ(Document document_1, FormPickResult n0vi0eLwcyRmK7ObOWF8_0)
	{
		try
		{
			Category category = ((document_1.OwnerFamily != null) ? document_1.OwnerFamily.FamilyCategory : null);
			if (category == null)
			{
				return;
			}
			n0vi0eLwcyRmK7ObOWF8_0.CategoryName = category.Name;
			foreach (Category subCategory in category.SubCategories)
			{
				n0vi0eLwcyRmK7ObOWF8_0.AvailableSubcategories.Add(subCategory.Name);
			}
			n0vi0eLwcyRmK7ObOWF8_0.AvailableSubcategories.Sort(StringComparer.CurrentCultureIgnoreCase);
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Khong liet ke duoc subcategory cua family", ex);
		}
	}

	private Solid vVQLhorGYR4(FamilyInstance familyInstance_0, Reference reference_0, XYZ xyz_0, out Transform transform_0)
	{
		transform_0 = null;
		string string_ = null;
		try
		{
			string_ = reference_0.ConvertToStableRepresentation(x2JLhdgGxru);
		}
		catch
		{
		}
		List<Solid> list = new List<Solid>();
		Solid solid_ = null;
		try
		{
			GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(SolidGeometryHelper.FeiLhhOuton(bool_0: true));
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					GeometryInstance geometryInstance = item as GeometryInstance;
					if (!(geometryInstance != null))
					{
						Solid solid = item as Solid;
						if (solid != null && solid.Faces.Size > 0 && solid.Volume > 1E-09)
						{
							list.Add(solid);
							if (solid_ == null && pDILhA5JAag(x2JLhdgGxru, solid, string_))
							{
								solid_ = solid;
							}
						}
					}
					else
					{
						if (transform_0 == null)
						{
							transform_0 = geometryInstance.Transform;
						}
						ghQLhkBWAAm(geometryInstance.GetInstanceGeometry(), string_, list, ref solid_);
					}
				}
			}
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Khong duyet duoc geometry cua instance " + familyInstance_0.Id, ex);
		}
		if (transform_0 == null)
		{
			transform_0 = familyInstance_0.GetTransform();
			SubcategoryPainterLogger.Log("Khong co GeometryInstance (hinh hoc da bi join/cut) - dung FamilyInstance.GetTransform() lam he toa do.");
		}
		if (solid_ != null)
		{
			return solid_;
		}
		double num = double.MaxValue;
		Solid solid2 = null;
		foreach (Solid item2 in list)
		{
			double num2 = SolidGeometryHelper.dQvLh6QyO9X(item2, xyz_0);
			if (num2 < num)
			{
				num = num2;
				solid2 = item2;
			}
		}
		if (solid2 != null)
		{
			SubcategoryPainterLogger.Log($"Khong khop reference, chon solid gan diem click nhat (d={num:F6}).");
		}
		return solid2;
	}

	private void ghQLhkBWAAm(GeometryElement geometryElement_0, string string_0, List<Solid> list_0, ref Solid solid_1)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			Solid solid = item as Solid;
			if (!(solid != null))
			{
				GeometryInstance geometryInstance = item as GeometryInstance;
				if (geometryInstance != null)
				{
					ghQLhkBWAAm(geometryInstance.GetInstanceGeometry(), string_0, list_0, ref solid_1);
				}
			}
			else if (solid.Faces.Size > 0 && solid.Volume > 1E-09)
			{
				list_0.Add(solid);
				if (solid_1 == null && pDILhA5JAag(x2JLhdgGxru, solid, string_0))
				{
					solid_1 = solid;
				}
			}
		}
	}

	private static bool pDILhA5JAag(Document document_1, Solid solid_1, string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			foreach (Face face in solid_1.Faces)
			{
				Reference reference = face.Reference;
				if (reference == null)
				{
					continue;
				}
				try
				{
					if (reference.ConvertToStableRepresentation(document_1) == string_0)
					{
						return true;
					}
				}
				catch
				{
				}
			}
			return false;
		}
		return false;
	}

	private static string mZKLhFDH3aN(Element element_0)
	{
		try
		{
			return (element_0 != null) ? element_0.Name : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string LRyLhY6NJgP(Document document_1)
	{
		try
		{
			if (document_1.OwnerFamily == null || string.IsNullOrEmpty(document_1.OwnerFamily.Name))
			{
				return document_1.Title;
			}
			return document_1.OwnerFamily.Name;
		}
		catch
		{
			return "?";
		}
	}

	internal static bool trF3ANwWD4vn5m6yb7qT()
	{
		return jpl0dnwWJANMXnrh7X5f == null;
	}
}
