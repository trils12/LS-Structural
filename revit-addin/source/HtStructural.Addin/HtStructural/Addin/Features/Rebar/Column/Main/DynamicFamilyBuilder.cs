using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public static class DynamicFamilyBuilder
{
	internal static object MAs7QywOmtTXbaeLPHVC;

	public static bool NIBLE5OXZU8(Document document_0, object object_1, out JObject jobject_0, out string string_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("familyDoc");
		}
		if (document_0.IsFamilyDocument)
		{
			jobject_0 = new JObject();
			List<string> list = new List<string>();
			if (object_1 != null && string.Equals(((JToken)object_1).Value<string>((object)"category"), "OST_Doors", StringComparison.OrdinalIgnoreCase))
			{
				bool num = ((JObject)object_1)["forms"] is JArray jArray && jArray.Count > 0;
				string a = ((JToken)object_1).Value<string>((object)"doorEngine");
				if (!num || string.Equals(a, "standard_2leaves", StringComparison.OrdinalIgnoreCase))
				{
					return xe5L4gC55gl(document_0, (JToken)object_1, out jobject_0, out string_0);
				}
			}
			using (Transaction transaction = new Transaction(document_0, "Xay dung Sieu Dynamic Family"))
			{
				transaction.Start();
				View view = tUDLEqMDJfx(document_0);
				if (view == null)
				{
					throw new InvalidOperationException("Khong tim thay View mat bang hop le trong Family de tao hinh hoc.");
				}
				SketchPlane sketchPlane = oQjLEgci7Lf(document_0, view);
				if (((JToken)object_1).Value<bool?>((object)"clearArtifacts") ?? true)
				{
					K70LEu9GENn(document_0);
				}
				kB2LE1c3MkU(document_0, (JToken)object_1, list);
				Dictionary<string, GraphicsStyle> dictionary = new Dictionary<string, GraphicsStyle>(StringComparer.OrdinalIgnoreCase);
				if (((JObject)object_1)["subcategories"] is JArray object_2)
				{
					fMILEOb3L8X(document_0, object_2, dictionary, list);
				}
				FamilyManager familyManager = document_0.FamilyManager;
				Dictionary<string, FamilyParameter> dictionary2 = new Dictionary<string, FamilyParameter>(StringComparer.OrdinalIgnoreCase);
				EoGLEKY3VML(familyManager, ((JToken)object_1).Value<string>((object)"defaultTypeName") ?? "Standard");
				JArray jArray2 = ((JObject)object_1)["parameters"] as JArray;
				if (jArray2 == null)
				{
					foreach (FamilyParameter parameter in familyManager.Parameters)
					{
						dictionary2[parameter.Definition.Name] = parameter;
					}
				}
				else
				{
					SekLEEkQRr0(document_0, familyManager, jArray2, dictionary2, list);
				}
				Dictionary<string, ReferencePlane> dictionary_ = new Dictionary<string, ReferencePlane>(StringComparer.OrdinalIgnoreCase);
				XJgLEa0UyLu(document_0, dictionary_);
				JArray jArray3 = ((JObject)object_1)["referencePlanes"] as JArray;
				int num2 = 0;
				if (jArray3 != null)
				{
					num2 = Do3LEY2QFti(document_0, view, jArray3, dictionary_, list);
				}
				Dictionary<string, ModelCurve> dictionary3 = new Dictionary<string, ModelCurve>(StringComparer.OrdinalIgnoreCase);
				JArray jArray4 = ((JObject)object_1)["referenceLines"] as JArray;
				int num3 = 0;
				if (jArray4 != null && sketchPlane != null)
				{
					num3 = u8aLEdR1h7y(document_0, sketchPlane, jArray4, dictionary3, list);
				}
				document_0.Regenerate();
				Dictionary<string, CurveElement> dictionary4 = new Dictionary<string, CurveElement>(StringComparer.OrdinalIgnoreCase);
				JArray jArray5 = ((JObject)object_1)["curves"] as JArray;
				int num4 = 0;
				if (jArray5 != null)
				{
					num4 = viULEpCe2tj(document_0, view, sketchPlane, jArray5, dictionary4, dictionary, dictionary2, list);
				}
				JArray jArray6 = ((JObject)object_1)["filledRegions"] as JArray;
				int num5 = 0;
				if (jArray6 != null)
				{
					num5 = tknLEzfh1QX(document_0, view, jArray6, dictionary2, list);
				}
				JArray jArray7 = ((JObject)object_1)["forms"] as JArray;
				int num6 = 0;
				if (jArray7 != null && sketchPlane != null)
				{
					num6 = u2kL4n6F39v(document_0, view, sketchPlane, jArray7, dictionary_, dictionary2, list);
				}
				sGaL4a6QouQ(document_0, (JToken)object_1, dictionary2, list);
				document_0.Regenerate();
				JArray jArray8 = ((JObject)object_1)["dimensions"] as JArray;
				int num7 = 0;
				if (jArray8 != null)
				{
					num7 = G6JL4M0Qrno(document_0, view, jArray8, dictionary_, dictionary4, dictionary3, dictionary2, list);
				}
				document_0.Regenerate();
				JArray jArray9 = ((JObject)object_1)["alignments"] as JArray;
				int num8 = 0;
				if (jArray9 != null)
				{
					num8 = DTLL4mfWcTI(document_0, view, jArray9, dictionary_, dictionary4, list);
				}
				JArray jArray10 = ((JObject)object_1)["textNotes"] as JArray;
				int num9 = 0;
				if (jArray10 != null)
				{
					num9 = NHEL4NGJVk7(document_0, view, jArray10, list);
				}
				JArray jArray11 = ((JObject)object_1)["controls"] as JArray;
				int num10 = 0;
				if (jArray11 != null)
				{
					num10 = brvL4j5gt6p(document_0, view, jArray11, list);
				}
				JArray jArray12 = ((JObject)object_1)["nestedFamilies"] as JArray;
				int num11 = 0;
				if (jArray12 != null)
				{
					num11 = vWlL4ciOE1x(document_0, view, jArray12, dictionary2, list);
				}
				JArray jArray13 = ((JObject)object_1)["labels"] as JArray;
				int num12 = 0;
				if (jArray13 != null)
				{
					num12 = nmlL4T5RtXK(document_0, view, jArray13, dictionary2, list);
				}
				cbnLEoc8aul(familyManager, jArray2, ((JObject)object_1)["formulas"] as JObject, dictionary2, list);
				if (((JObject)object_1)["reorderParameters"] is JArray jarray_)
				{
					wqdLEAkC9gd(familyManager, jarray_, dictionary2, list);
				}
				if (((JObject)object_1)["types"] is JArray ienumerable_)
				{
					RiZLEFLUU22(familyManager, ienumerable_, dictionary2, list);
				}
				string text = ((JToken)object_1).Value<string>((object)"exportTypeCatalogPath");
				if (!string.IsNullOrWhiteSpace(text))
				{
					mGTL43x4EcW(familyManager, text, list);
				}
				transaction.Commit();
				if (((JToken)object_1).Value<bool?>((object)"purgeUnused") == true)
				{
					zpjL4Zy7xl7(document_0);
				}
				jobject_0["createdPlanesCount"] = num2;
				jobject_0["createdRefLinesCount"] = num3;
				jobject_0["createdCurvesCount"] = num4;
				jobject_0["createdRegionsCount"] = num5;
				jobject_0["createdFormsCount"] = num6;
				jobject_0["createdDimensionsCount"] = num7;
				jobject_0["createdAlignmentsCount"] = num8;
				jobject_0["createdNotesCount"] = num9;
				jobject_0["createdControlsCount"] = num10;
				jobject_0["createdNestedCount"] = num11;
				jobject_0["managedLabelsCount"] = num12;
				jobject_0["parametersCount"] = dictionary2.Count;
			}
			string_0 = ((list.Count <= 0) ? string.Empty : string.Join("; ", list));
			return true;
		}
		throw new InvalidOperationException("Tai lieu hien tai khong phai la Family Document (.rfa / .rft).");
	}

	private static void K70LEu9GENn(Document document_0)
	{
		bool wUqPGaEoJX3 = false;
		try
		{
			Category category = document_0.OwnerFamily?.FamilyCategory;
			if (category != null)
			{
				int num = category.Id.bqynAg4Pog4();
				if (num == -2000023 || num == -2000014)
				{
					wUqPGaEoJX3 = true;
				}
			}
		}
		catch
		{
		}
		foreach (CurveElement item in new FilteredElementCollector(document_0).OfClass(typeof(CurveElement)).WhereElementIsNotElementType().Cast<CurveElement>()
			.ToList())
		{
			try
			{
				object obj2;
				if (wUqPGaEoJX3)
				{
					Category category2 = item.Category;
					if (category2 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = category2.Name;
						if (obj2 != null)
						{
							goto IL_00a7;
						}
					}
					obj2 = string.Empty;
					goto IL_00a7;
				}
				goto IL_00fc;
				IL_00a7:
				string text = (string)obj2;
				int num2 = item.Category?.Id.bqynAg4Pog4() ?? 0;
				if (text.IndexOf("Opening", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Cut", StringComparison.OrdinalIgnoreCase) < 0 && num2 != -2000027)
				{
					goto IL_00fc;
				}
				continue;
				IL_00fc:
				document_0.Delete(item.Id);
			}
			catch
			{
			}
		}
		foreach (Dimension item2 in new FilteredElementCollector(document_0).OfClass(typeof(Dimension)).WhereElementIsNotElementType().Cast<Dimension>()
			.ToList())
		{
			try
			{
				if (!wUqPGaEoJX3)
				{
					goto IL_01e1;
				}
				try
				{
					if (item2.FamilyLabel == null)
					{
						goto IL_019f;
					}
					string name = item2.FamilyLabel.Definition.Name;
					if (name.Equals("Width", StringComparison.OrdinalIgnoreCase) || name.Equals("Height", StringComparison.OrdinalIgnoreCase) || name.Equals("ChieuRong", StringComparison.OrdinalIgnoreCase) || name.Equals("ChieuCao", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					goto IL_019f;
					IL_019f:
					if (item2.AreSegmentsEqual)
					{
						continue;
					}
					goto IL_01e1;
				}
				catch
				{
					goto IL_01e1;
				}
				IL_01e1:
				document_0.Delete(item2.Id);
			}
			catch
			{
			}
		}
		foreach (ElementId item3 in (from e in new FilteredElementCollector(document_0).OfClass(typeof(FilledRegion)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item3);
			}
			catch
			{
			}
		}
		foreach (ElementId item4 in (from e in new FilteredElementCollector(document_0).OfClass(typeof(GenericForm)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item4);
			}
			catch
			{
			}
		}
		foreach (ElementId item5 in (from rp in new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().Where((ReferencePlane rp) =>
			{
				if (!rp.Pinned)
				{
					string text2 = rp.Name ?? string.Empty;
					if (text2.IndexOf("Center", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return false;
					}
					if (wUqPGaEoJX3)
					{
						if (text2.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text2.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text2.IndexOf("Top", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text2.IndexOf("Interior", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text2.IndexOf("Exterior", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
					}
					return true;
				}
				return false;
			})
			select rp.Id).ToList())
		{
			try
			{
				document_0.Delete(item5);
			}
			catch
			{
			}
		}
		foreach (ElementId item6 in (from e in new FilteredElementCollector(document_0).OfClass(typeof(TextNote)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item6);
			}
			catch
			{
			}
		}
		foreach (ElementId item7 in (from e in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
			select e.Id).ToList())
		{
			try
			{
				document_0.Delete(item7);
			}
			catch
			{
			}
		}
	}

	private static void kB2LE1c3MkU(Document document_0, JToken jtoken_0, List<string> list_0)
	{
		try
		{
			Family ownerFamily = document_0.OwnerFamily;
			if (ownerFamily == null)
			{
				return;
			}
			string text = jtoken_0.Value<string>("category");
			if (!string.IsNullOrWhiteSpace(text))
			{
				BuiltInCategory? builtInCategory = hU1LE7qXHRQ(text);
				if (builtInCategory.HasValue)
				{
					Category category = Category.GetCategory(document_0, builtInCategory.Value);
					if (category != null)
					{
						try
						{
							ownerFamily.FamilyCategory = category;
						}
						catch
						{
						}
					}
				}
			}
			bool? flag = jtoken_0.Value<bool?>("isShared");
			if (flag.HasValue)
			{
				Parameter parameter = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_SHARED);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(flag.Value ? 1 : 0);
				}
			}
			bool? flag2 = jtoken_0.Value<bool?>("isWorkPlaneBased");
			if (flag2.HasValue)
			{
				Parameter parameter2 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_WORK_PLANE_BASED);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(flag2.Value ? 1 : 0);
				}
			}
			bool? flag3 = jtoken_0.Value<bool?>("isAlwaysVertical");
			if (flag3.HasValue)
			{
				Parameter parameter3 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALWAYS_VERTICAL);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(flag3.Value ? 1 : 0);
				}
			}
			bool? flag4 = jtoken_0.Value<bool?>("allowCutWithVoids");
			if (flag4.HasValue)
			{
				Parameter parameter4 = ((Element)ownerFamily).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
				if (parameter4 != null && !parameter4.IsReadOnly)
				{
					parameter4.Set(flag4.Value ? 1 : 0);
				}
			}
		}
		catch (Exception ex)
		{
			list_0.Add("Loi cau hinh Family Settings: " + ex.Message);
		}
	}

	private static BuiltInCategory? hU1LE7qXHRQ(string string_0)
	{
		string text = string_0.ToLowerInvariant().Replace(" ", "").Replace("_", "");
		if (text.Contains("genericannotation") || text == "annotation")
		{
			return BuiltInCategory.OST_GenericAnnotation;
		}
		if (text.Contains("framingtag") || text.Contains("beamtag"))
		{
			return BuiltInCategory.OST_StructuralFramingTags;
		}
		if (!text.Contains("columntag"))
		{
			if (!text.Contains("foundationtag"))
			{
				if (text.Contains("rebartag") || text.Contains("multirebar"))
				{
					return BuiltInCategory.OST_RebarTags;
				}
				if (!text.Contains("walltag"))
				{
					if (text.Contains("floortag") || text.Contains("slabtag"))
					{
						return BuiltInCategory.OST_FloorTags;
					}
					if (text.Contains("detailtag") || text.Contains("detailcomponenttag"))
					{
						return BuiltInCategory.OST_DetailComponentTags;
					}
					if (!text.Contains("materialtag"))
					{
						if (!text.Contains("roomtag"))
						{
							if (!text.Contains("doortag"))
							{
								if (!text.Contains("windowtag"))
								{
									if (!text.Contains("titleblock"))
									{
										if (!text.Contains("detail"))
										{
											if (!text.Contains("generic"))
											{
												if (text.Contains("structuralframing") || text.Contains("beam"))
												{
													return BuiltInCategory.OST_StructuralFraming;
												}
												if (!text.Contains("column"))
												{
													if (!text.Contains("foundation"))
													{
														if (!text.Contains("rebar"))
														{
															return null;
														}
														return BuiltInCategory.OST_Rebar;
													}
													return BuiltInCategory.OST_StructuralFoundation;
												}
												return BuiltInCategory.OST_StructuralColumns;
											}
											return BuiltInCategory.OST_GenericModel;
										}
										return BuiltInCategory.OST_DetailComponents;
									}
									return BuiltInCategory.OST_TitleBlocks;
								}
								return BuiltInCategory.OST_WindowTags;
							}
							return BuiltInCategory.OST_DoorTags;
						}
						return BuiltInCategory.OST_RoomTags;
					}
					return BuiltInCategory.OST_MaterialTags;
				}
				return BuiltInCategory.OST_WallTags;
			}
			return BuiltInCategory.OST_StructuralFoundationTags;
		}
		return BuiltInCategory.OST_StructuralColumnTags;
	}

	private static void fMILEOb3L8X(Document document_0, object object_1, Dictionary<string, GraphicsStyle> dictionary_0, List<string> list_0)
	{
		if (object_1 == null || ((JContainer)object_1).Count == 0)
		{
			return;
		}
		try
		{
			Category category = document_0.OwnerFamily?.FamilyCategory;
			if (category == null)
			{
				return;
			}
			foreach (JObject item in ((IEnumerable)object_1).OfType<JObject>())
			{
				string text = item.Value<string>("name");
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				Category category2 = null;
				if (category.SubCategories.Contains(text))
				{
					category2 = category.SubCategories.get_Item(text);
				}
				else
				{
					try
					{
						category2 = document_0.Settings.Categories.NewSubcategory(category, text);
					}
					catch
					{
					}
				}
				if (category2 != null)
				{
					if (item["color"] is JArray { Count: >=3 } jArray)
					{
						byte red = (byte)(jArray[0].Value<int>() & 0xFF);
						byte green = (byte)(jArray[1].Value<int>() & 0xFF);
						byte blue = (byte)(jArray[2].Value<int>() & 0xFF);
						category2.LineColor = new Color(red, green, blue);
					}
					int? num = item.Value<int?>("lineWeight");
					if (num.HasValue && num.Value >= 1 && num.Value <= 16)
					{
						category2.SetLineWeight(num.Value, GraphicsStyleType.Projection);
					}
					GraphicsStyle graphicsStyle = category2.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle != null)
					{
						dictionary_0[text] = graphicsStyle;
					}
				}
			}
		}
		catch (Exception ex)
		{
			list_0.Add("Loi tao Subcategories: " + ex.Message);
		}
	}

	private static View tUDLEqMDJfx(Document document_0)
	{
		List<View> source = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
			where v != null && !v.IsTemplate && !(v is View3D)
			select v).ToList();
		View view = source.FirstOrDefault((View v) =>
		{
			if (v.ViewType != ViewType.FloorPlan)
			{
				return false;
			}
			return v.Name.IndexOf("Ref", StringComparison.OrdinalIgnoreCase) >= 0 || v.Name.IndexOf("Level", StringComparison.OrdinalIgnoreCase) >= 0;
		});
		if (view != null)
		{
			return view;
		}
		view = source.FirstOrDefault((View v) => v.ViewType == ViewType.FloorPlan);
		if (view == null)
		{
			if (document_0.ActiveView == null || document_0.ActiveView.IsTemplate || document_0.ActiveView is View3D)
			{
				return source.FirstOrDefault((View v) => v.ViewType == ViewType.EngineeringPlan) ?? source.FirstOrDefault((View v) => v.ViewType == ViewType.DraftingView) ?? source.FirstOrDefault((View v) => v.ViewType == ViewType.Elevation) ?? source.FirstOrDefault();
			}
			return document_0.ActiveView;
		}
		return view;
	}

	private static SketchPlane oQjLEgci7Lf(Document document_0, View view_0)
	{
		if (view_0 != null && view_0.SketchPlane != null)
		{
			try
			{
				Plane plane = view_0.SketchPlane.GetPlane();
				if (!(Math.Abs(plane.Normal.Z) <= 0.8) && Math.Abs(plane.Origin.Z) < 0.001)
				{
					return view_0.SketchPlane;
				}
			}
			catch
			{
			}
		}
		try
		{
			Plane plane2 = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.Zero);
			return SketchPlane.Create(document_0, plane2);
		}
		catch
		{
			return new FilteredElementCollector(document_0).OfClass(typeof(SketchPlane)).Cast<SketchPlane>().ToList()
				.FirstOrDefault();
		}
	}

	private static void XJgLEa0UyLu(Document document_0, Dictionary<string, ReferencePlane> dictionary_0)
	{
		foreach (ReferencePlane item in new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList())
		{
			string text = item.Name ?? string.Empty;
			if (item.Pinned || text.IndexOf("Center", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				XYZ direction = item.Direction;
				if (Math.Abs(direction.Y) > Math.Abs(direction.X) || text.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					dictionary_0["rp_center_y"] = item;
					dictionary_0["center_lr"] = item;
					dictionary_0["center_y"] = item;
					dictionary_0["rp_center_lr"] = item;
					dictionary_0["origin_y"] = item;
				}
				else
				{
					dictionary_0["rp_center_x"] = item;
					dictionary_0["center_fb"] = item;
					dictionary_0["center_x"] = item;
					dictionary_0["rp_center_fb"] = item;
					dictionary_0["origin_x"] = item;
				}
			}
		}
	}

	private static void EoGLEKY3VML(FamilyManager familyManager_0, string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_0 = "Standard";
		}
		FamilyType familyType = null;
		if (familyManager_0.Types.Size > 0)
		{
			foreach (FamilyType type in familyManager_0.Types)
			{
				if (type.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
				{
					familyType = type;
					break;
				}
			}
		}
		if (familyType == null)
		{
			try
			{
				familyManager_0.CurrentType = familyManager_0.NewType(string_0);
				return;
			}
			catch
			{
				if (familyManager_0.Types.Size > 0)
				{
					IEnumerator enumerator = familyManager_0.Types.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							FamilyType currentType = (FamilyType)enumerator.Current;
							familyManager_0.CurrentType = currentType;
						}
						return;
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				return;
			}
		}
		familyManager_0.CurrentType = familyType;
	}

	private static void SekLEEkQRr0(Document document_0, FamilyManager familyManager_0, IEnumerable ienumerable_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		foreach (FamilyParameter parameter in familyManager_0.Parameters)
		{
			dictionary_0[parameter.Definition.Name] = parameter;
		}
		try
		{
			FamilyParameter familyParameter2 = familyManager_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? familyManager_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
			if (familyParameter2 != null && !dictionary_0.ContainsKey("Width"))
			{
				dictionary_0["Width"] = familyParameter2;
			}
		}
		catch
		{
		}
		try
		{
			FamilyParameter familyParameter3 = familyManager_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? familyManager_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
			if (familyParameter3 != null && !dictionary_0.ContainsKey("Height"))
			{
				dictionary_0["Height"] = familyParameter3;
			}
		}
		catch
		{
		}
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = item.Value<string>("name");
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			bool valueOrDefault = item.Value<bool?>("isInstance") == true;
			string text2 = item.Value<string>("type") ?? "Length";
			bool valueOrDefault2 = item.Value<bool?>("isShared") == true;
			FamilyParameter value = null;
			if (!dictionary_0.TryGetValue(text, out value))
			{
				if (text.Equals("Width", StringComparison.OrdinalIgnoreCase) || text.Equals("Height", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					if (valueOrDefault2)
					{
						value = yImLE4SMusB(document_0, familyManager_0, text, valueOrDefault);
					}
					if (value == null)
					{
						if (text2.Equals("Angle", StringComparison.OrdinalIgnoreCase))
						{
							value = familyManager_0.AddParameter(text, GroupTypeId.Geometry, SpecTypeId.Angle, valueOrDefault);
						}
						else if (text2.Equals("Integer", StringComparison.OrdinalIgnoreCase))
						{
							value = familyManager_0.AddParameter(text, GroupTypeId.General, SpecTypeId.Int.Integer, valueOrDefault);
						}
						else if (text2.Equals("Number", StringComparison.OrdinalIgnoreCase))
						{
							value = familyManager_0.AddParameter(text, GroupTypeId.General, SpecTypeId.Number, valueOrDefault);
						}
						else if (!text2.Equals("YesNo", StringComparison.OrdinalIgnoreCase) && !text2.Equals("Boolean", StringComparison.OrdinalIgnoreCase))
						{
							if (!text2.Equals("Text", StringComparison.OrdinalIgnoreCase) && !text2.Equals("String", StringComparison.OrdinalIgnoreCase))
							{
								value = (text2.Equals("Material", StringComparison.OrdinalIgnoreCase) ? familyManager_0.AddParameter(text, GroupTypeId.Materials, SpecTypeId.Reference.Material, valueOrDefault) : familyManager_0.AddParameter(text, GroupTypeId.Geometry, SpecTypeId.Length, valueOrDefault));
							}
							else
							{
								value = familyManager_0.AddParameter(text, GroupTypeId.IdentityData, SpecTypeId.String.Text, valueOrDefault);
							}
						}
						else
						{
							value = familyManager_0.AddParameter(text, GroupTypeId.Visibility, SpecTypeId.Boolean.YesNo, valueOrDefault);
						}
					}
					if (value != null)
					{
						dictionary_0[text] = value;
					}
				}
				catch (Exception ex)
				{
					list_0.Add("Khong the tao parameter '" + text + "': " + ex.Message);
				}
			}
			string text3 = item.Value<string>("description");
			if (!string.IsNullOrWhiteSpace(text3) && value != null)
			{
				try
				{
					familyManager_0.SetDescription(value, text3);
				}
				catch
				{
				}
			}
			if (value == null || familyManager_0.CurrentType == null)
			{
				continue;
			}
			try
			{
				if (text2.Equals("YesNo", StringComparison.OrdinalIgnoreCase) || text2.Equals("Boolean", StringComparison.OrdinalIgnoreCase))
				{
					bool? flag = item.Value<bool?>("value");
					if (flag.HasValue)
					{
						familyManager_0.Set(value, flag.Value ? 1 : 0);
					}
				}
				else if (text2.Equals("Text", StringComparison.OrdinalIgnoreCase) || text2.Equals("String", StringComparison.OrdinalIgnoreCase))
				{
					string text4 = item.Value<string>("value");
					if (text4 != null)
					{
						familyManager_0.Set(value, text4);
					}
				}
				else
				{
					if (!text2.Equals("Integer", StringComparison.OrdinalIgnoreCase))
					{
						if (!text2.Equals("Material", StringComparison.OrdinalIgnoreCase))
						{
							if (item["valueMm"] == null)
							{
								if (item["value"] == null)
								{
									continue;
								}
								double num = item.Value<double>("value");
								if (!text2.Equals("Angle", StringComparison.OrdinalIgnoreCase))
								{
									if (!text2.Equals("Length", StringComparison.OrdinalIgnoreCase))
									{
										familyManager_0.Set(value, num);
									}
									else
									{
										familyManager_0.Set(value, num * 0.0032808398950131233);
									}
								}
								else
								{
									familyManager_0.Set(value, num * Math.PI / 180.0);
								}
							}
							else
							{
								double num2 = item.Value<double>("valueMm");
								familyManager_0.Set(value, num2 * 0.0032808398950131233);
							}
							continue;
						}
						string robPGfhCHvA = item.Value<string>("value");
						if (string.IsNullOrWhiteSpace(robPGfhCHvA))
						{
							continue;
						}
						Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material m) => m.Name.Equals(robPGfhCHvA, StringComparison.OrdinalIgnoreCase));
						if (material == null)
						{
							try
							{
								ElementId id = Material.Create(document_0, robPGfhCHvA);
								material = document_0.GetElement(id) as Material;
								if (material != null && item["color"] is JArray { Count: >=3 } jArray)
								{
									byte red = (byte)(jArray[0].Value<int>() & 0xFF);
									byte green = (byte)(jArray[1].Value<int>() & 0xFF);
									byte blue = (byte)(jArray[2].Value<int>() & 0xFF);
									material.Color = new Color(red, green, blue);
								}
							}
							catch
							{
							}
						}
						if (material != null)
						{
							try
							{
								familyManager_0.Set(value, material.Id);
							}
							catch
							{
							}
						}
						continue;
					}
					int? num3 = item.Value<int?>("value");
					if (num3.HasValue)
					{
						familyManager_0.Set(value, num3.Value);
					}
				}
			}
			catch
			{
			}
		}
	}

	private static FamilyParameter yImLE4SMusB(Document document_0, FamilyManager familyManager_0, string string_0, bool bool_0)
	{
		try
		{
			DefinitionFile definitionFile = document_0.Application.OpenSharedParameterFile();
			if (definitionFile == null)
			{
				return null;
			}
			foreach (DefinitionGroup group in definitionFile.Groups)
			{
				if (group.Definitions.get_Item(string_0) is ExternalDefinition familyDefinition)
				{
					return familyManager_0.AddParameter(familyDefinition, GroupTypeId.Geometry, bool_0);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void cbnLEoc8aul(FamilyManager familyManager_0, IEnumerable ienumerable_0, JObject jobject_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			foreach (JObject item in ienumerable_0.OfType<JObject>())
			{
				string text = item.Value<string>("name");
				string text2 = item.Value<string>("formula");
				if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
				{
					dIqLEkSmNBE(familyManager_0, text, text2, dictionary_0, list_0);
				}
			}
		}
		if (jobject_0 == null)
		{
			return;
		}
		foreach (JProperty item2 in jobject_0.Properties())
		{
			string name = item2.Name;
			string text3 = item2.Value?.ToString();
			if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(text3))
			{
				dIqLEkSmNBE(familyManager_0, name, text3, dictionary_0, list_0);
			}
		}
	}

	private static void dIqLEkSmNBE(FamilyManager familyManager_0, string string_0, string string_1, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		if (dictionary_0.TryGetValue(string_0, out var value))
		{
			try
			{
				familyManager_0.SetFormula(value, string_1);
			}
			catch (Exception ex)
			{
				list_0.Add($"Loi gan formula cho '{string_0}' ('{string_1}'): {ex.Message}");
			}
		}
	}

	private static void wqdLEAkC9gd(FamilyManager familyManager_0, JArray jarray_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		try
		{
			List<FamilyParameter> list = new List<FamilyParameter>();
			foreach (JToken item in jarray_0)
			{
				string key = item.ToString();
				if (dictionary_0.TryGetValue(key, out var value))
				{
					list.Add(value);
				}
			}
			if (list.Count > 0)
			{
				familyManager_0.ReorderParameters(list);
			}
		}
		catch (Exception ex)
		{
			list_0.Add("Loi sap xep tham so: " + ex.Message);
		}
	}

	private static void RiZLEFLUU22(FamilyManager familyManager_0, IEnumerable ienumerable_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = item.Value<string>("name");
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			FamilyType familyType = null;
			foreach (FamilyType type in familyManager_0.Types)
			{
				if (type.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					familyType = type;
					break;
				}
			}
			if (familyType == null)
			{
				try
				{
					familyType = familyManager_0.NewType(text);
				}
				catch (Exception ex)
				{
					list_0.Add("Khong the tao Type '" + text + "': " + ex.Message);
					continue;
				}
			}
			familyManager_0.CurrentType = familyType;
			if (!(item["values"] is JObject jObject))
			{
				continue;
			}
			foreach (JProperty item2 in jObject.Properties())
			{
				if (!dictionary_0.TryGetValue(item2.Name, out var value))
				{
					continue;
				}
				try
				{
					if (!(value.Definition.GetDataType() == SpecTypeId.Boolean.YesNo))
					{
						if (!(value.Definition.GetDataType() == SpecTypeId.String.Text))
						{
							if (!(value.Definition.GetDataType() == SpecTypeId.Int.Integer))
							{
								if (double.TryParse(item2.Value.ToString(), out var result))
								{
									familyManager_0.Set(value, result * 0.0032808398950131233);
								}
							}
							else
							{
								familyManager_0.Set(value, item2.Value.Value<int>());
							}
						}
						else
						{
							familyManager_0.Set(value, item2.Value.ToString());
						}
					}
					else
					{
						bool value2 = item2.Value.Value<bool>();
						familyManager_0.Set(value, value2 ? 1 : 0);
					}
				}
				catch
				{
				}
			}
		}
	}

	private static int Do3LEY2QFti(Document document_0, View view_0, IEnumerable ienumerable_0, Dictionary<string, ReferencePlane> dictionary_0, List<string> list_0)
	{
		int num = 0;
		XYZ basisZ = XYZ.BasisZ;
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = item.Value<string>("id");
			string text2 = item.Value<string>("name") ?? text;
			XYZ xYZ = zlVL4R4sbPx(item["origin"]);
			XYZ xYZ2 = pbHL4JpVn3t(item["direction"], XYZ.BasisY);
			double num2 = (item.Value<double?>("extentMm") ?? 3000.0) * 0.0032808398950131233;
			XYZ bubbleEnd = xYZ - xYZ2 * (num2 * 0.5);
			XYZ freeEnd = xYZ + xYZ2 * (num2 * 0.5);
			try
			{
				ReferencePlane referencePlane = document_0.FamilyCreate.NewReferencePlane(bubbleEnd, freeEnd, basisZ, view_0);
				if (referencePlane == null)
				{
					continue;
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					try
					{
						referencePlane.Name = text2;
					}
					catch
					{
					}
				}
				if (item.Value<bool?>("pinned") == true)
				{
					try
					{
						referencePlane.Pinned = true;
					}
					catch
					{
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					dictionary_0[text] = referencePlane;
				}
				num++;
			}
			catch (Exception ex)
			{
				list_0.Add("Loi tao ReferencePlane '" + text2 + "': " + ex.Message);
			}
		}
		return num;
	}

	private static int u8aLEdR1h7y(Document document_0, SketchPlane sketchPlane_0, IEnumerable ienumerable_0, Dictionary<string, ModelCurve> dictionary_0, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			int num = 0;
			{
				foreach (JObject item in ienumerable_0.OfType<JObject>())
				{
					string text = item.Value<string>("id");
					try
					{
						XYZ xYZ = zlVL4R4sbPx(item["start"]);
						XYZ xYZ2 = zlVL4R4sbPx(item["end"]);
						if (xYZ.IsAlmostEqualTo(xYZ2))
						{
							continue;
						}
						Line geometryCurve = Line.CreateBound(xYZ, xYZ2);
						ModelCurve modelCurve = document_0.FamilyCreate.NewModelCurve(geometryCurve, sketchPlane_0);
						if (modelCurve != null)
						{
							modelCurve.ChangeToReferenceLine();
							if (!string.IsNullOrEmpty(text))
							{
								dictionary_0[text] = modelCurve;
							}
							num++;
						}
					}
					catch (Exception ex)
					{
						list_0.Add("Loi tao ReferenceLine '" + text + "': " + ex.Message);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static int viULEpCe2tj(Document document_0, View view_0, SketchPlane sketchPlane_0, IEnumerable ienumerable_0, Dictionary<string, CurveElement> dictionary_0, Dictionary<string, GraphicsStyle> dictionary_1, Dictionary<string, FamilyParameter> dictionary_2, List<string> list_0)
	{
		int num = 0;
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = item.Value<string>("id");
			string? text2 = item.Value<string>("type");
			object obj;
			if (text2 != null)
			{
				obj = text2.ToLowerInvariant();
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			else
			{
				obj = null;
			}
			obj = "line";
			goto IL_0045;
			IL_0064:
			object obj2;
			string string_ = (string)obj2;
			Curve curve = null;
			string text3;
			try
			{
				switch (text3)
				{
				default:
					if (curve != null)
					{
						yYkLEtoe912(document_0, view_0, sketchPlane_0, curve, string_, text, dictionary_0, dictionary_1, item, dictionary_2);
						num++;
					}
					break;
				case "line":
				{
					XYZ xYZ = zlVL4R4sbPx(item["start"]);
					XYZ xYZ2 = zlVL4R4sbPx(item["end"]);
					if (!xYZ.IsAlmostEqualTo(xYZ2))
					{
						curve = Line.CreateBound(xYZ, xYZ2);
						goto default;
					}
					list_0.Add("Line '" + text + "' co diem dau va diem cuoi qua gan nhau.");
					break;
				}
				case "arc3pt":
				{
					XYZ end = zlVL4R4sbPx(item["p1"]);
					XYZ end2 = zlVL4R4sbPx(item["p2"]);
					XYZ pointOnArc = zlVL4R4sbPx(item["mid"]);
					curve = Arc.Create(end, end2, pointOnArc);
					goto default;
				}
				case "arccenterradius":
				{
					XYZ center2 = zlVL4R4sbPx(item["center"]);
					double num3 = item.Value<double>("radiusMm");
					if (!(num3 > 0.0) && item["radius"] != null)
					{
						num3 = item.Value<double>("radius");
					}
					double radius2 = num3 * 0.0032808398950131233;
					double valueOrDefault = item.Value<double?>("startAngleDeg").GetValueOrDefault();
					double num4 = item.Value<double?>("endAngleDeg") ?? 90.0;
					double startAngle = valueOrDefault * Math.PI / 180.0;
					double endAngle = num4 * Math.PI / 180.0;
					curve = Arc.Create(center2, radius2, startAngle, endAngle, XYZ.BasisX, XYZ.BasisY);
					goto default;
				}
				case "circle":
				{
					XYZ center = zlVL4R4sbPx(item["center"]);
					double num2 = item.Value<double>("radiusMm");
					if (num2 <= 0.0 && item["radius"] != null)
					{
						num2 = item.Value<double>("radius");
					}
					double radius = num2 * 0.0032808398950131233;
					Arc curve_ = Arc.Create(center, radius, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY);
					Arc curve_2 = Arc.Create(center, radius, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY);
					yYkLEtoe912(document_0, view_0, sketchPlane_0, curve_, string_, text, dictionary_0, dictionary_1, item, dictionary_2);
					yYkLEtoe912(document_0, view_0, sketchPlane_0, curve_2, string_, text + "_half2", dictionary_0, dictionary_1, item, dictionary_2);
					num += 2;
					break;
				}
				}
			}
			catch (Exception ex)
			{
				list_0.Add($"Loi tao Curve '{text}' (type={text3}): {ex.Message}");
			}
			continue;
			IL_0045:
			text3 = (string)obj;
			string? text4 = item.Value<string>("kind");
			if (text4 != null)
			{
				obj2 = text4.ToLowerInvariant();
				if (obj2 != null)
				{
					goto IL_0064;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "detail";
			goto IL_0064;
		}
		return num;
	}

	private static void yYkLEtoe912(Document document_0, View view_0, SketchPlane sketchPlane_0, Curve curve_0, string string_0, string string_1, Dictionary<string, CurveElement> dictionary_0, Dictionary<string, GraphicsStyle> dictionary_1, JToken jtoken_0, Dictionary<string, FamilyParameter> dictionary_2)
	{
		CurveElement curveElement = null;
		if (string_0 == "symbolic")
		{
			curveElement = document_0.FamilyCreate.NewSymbolicCurve(curve_0, sketchPlane_0);
		}
		else
		{
			curveElement = ((string_0 == "model") ? ((CurveElement)document_0.FamilyCreate.NewModelCurve(curve_0, sketchPlane_0)) : ((CurveElement)document_0.FamilyCreate.NewDetailCurve(view_0, curve_0)));
		}
		if (curveElement == null)
		{
			return;
		}
		string text = jtoken_0.Value<string>("subcategory");
		if (!string.IsNullOrEmpty(text) && dictionary_1.TryGetValue(text, out var value))
		{
			try
			{
				curveElement.LineStyle = value;
			}
			catch
			{
			}
		}
		string text2 = jtoken_0.Value<string>("visibleParam");
		if (!string.IsNullOrEmpty(text2) && dictionary_2.TryGetValue(text2, out var value2))
		{
			uypL4Pxugj6(document_0.FamilyManager, curveElement, value2);
		}
		if (!string.IsNullOrEmpty(string_1))
		{
			dictionary_0[string_1] = curveElement;
		}
	}

	private static int tknLEzfh1QX(Document document_0, Element element_0, IEnumerable ienumerable_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			int num = 0;
			ElementId elementId = new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType)).FirstElementId();
			{
				foreach (JObject item in ienumerable_0.OfType<JObject>())
				{
					string text = item.Value<string>("id");
					try
					{
						JArray jArray = (item["boundary"] as JArray) ?? (item["loops"] as JArray);
						if (jArray == null || jArray.Count == 0)
						{
							continue;
						}
						List<CurveLoop> list = aoeL4V5lUTp(jArray);
						if (list.Count == 0)
						{
							continue;
						}
						ElementId elementId2 = elementId;
						string e8APGyR15V3 = item.Value<string>("typeName");
						if (!string.IsNullOrEmpty(e8APGyR15V3))
						{
							FilledRegionType filledRegionType = new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault((FilledRegionType t) => t.Name.Equals(e8APGyR15V3, StringComparison.OrdinalIgnoreCase));
							if (filledRegionType != null)
							{
								elementId2 = filledRegionType.Id;
							}
						}
						if (!(elementId2 != null) || !(elementId2 != ElementId.InvalidElementId))
						{
							continue;
						}
						FilledRegion filledRegion = FilledRegion.Create(document_0, elementId2, element_0.Id, list);
						if (filledRegion != null)
						{
							string text2 = item.Value<string>("visibleParam");
							if (!string.IsNullOrEmpty(text2) && dictionary_0.TryGetValue(text2, out var value))
							{
								uypL4Pxugj6(document_0.FamilyManager, filledRegion, value);
							}
							num++;
						}
					}
					catch (Exception ex)
					{
						list_0.Add("Loi tao FilledRegion '" + text + "': " + ex.Message);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static List<CurveLoop> aoeL4V5lUTp(JArray jarray_0)
	{
		List<CurveLoop> list = new List<CurveLoop>();
		CurveLoop curveLoop = new CurveLoop();
		foreach (JToken item in jarray_0)
		{
			if (!(item is JObject jObject))
			{
				continue;
			}
			string? text = jObject.Value<string>("type");
			object obj;
			if (text != null)
			{
				obj = text.ToLowerInvariant();
				if (obj != null)
				{
					goto IL_0048;
				}
			}
			else
			{
				obj = null;
			}
			obj = "line";
			goto IL_0048;
			IL_0048:
			string text2 = (string)obj;
			if (!(text2 == "line"))
			{
				if (text2 == "arc3pt")
				{
					XYZ end = zlVL4R4sbPx(jObject["p1"]);
					XYZ end2 = zlVL4R4sbPx(jObject["p2"]);
					XYZ pointOnArc = zlVL4R4sbPx(jObject["mid"]);
					curveLoop.Append(Arc.Create(end, end2, pointOnArc));
				}
			}
			else
			{
				XYZ xYZ = zlVL4R4sbPx(jObject["start"]);
				XYZ xYZ2 = zlVL4R4sbPx(jObject["end"]);
				if (!xYZ.IsAlmostEqualTo(xYZ2))
				{
					curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
				}
			}
		}
		if (curveLoop.IsOpen())
		{
			try
			{
				XYZ endPoint = curveLoop.First().GetEndPoint(0);
				XYZ endPoint2 = curveLoop.Last().GetEndPoint(1);
				if (!endPoint.IsAlmostEqualTo(endPoint2))
				{
					curveLoop.Append(Line.CreateBound(endPoint2, endPoint));
				}
			}
			catch
			{
			}
		}
		list.Add(curveLoop);
		return list;
	}

	private static int u2kL4n6F39v(Document document_0, View view_0, SketchPlane sketchPlane_0, IEnumerable ienumerable_0, Dictionary<string, ReferencePlane> dictionary_0, Dictionary<string, FamilyParameter> dictionary_1, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			int num = 0;
			{
				foreach (JObject item in ienumerable_0.OfType<JObject>())
				{
					string text = item.Value<string>("id");
					if (!string.IsNullOrEmpty(text) && (text.StartsWith("HostWall", StringComparison.OrdinalIgnoreCase) || text.IndexOf("wall_host", StringComparison.OrdinalIgnoreCase) >= 0))
					{
						continue;
					}
					string text2 = item.Value<string>("category");
					if (!string.IsNullOrEmpty(text2) && text2.Equals("wall_host", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string? text3 = item.Value<string>("formType");
					object obj;
					if (text3 != null)
					{
						obj = text3.ToLowerInvariant();
						if (obj != null)
						{
							goto IL_0070;
						}
					}
					else
					{
						obj = null;
					}
					obj = "extrusion";
					goto IL_0070;
					IL_0070:
					string text4 = (string)obj;
					bool isSolid = item.Value<bool?>("isSolid") ?? true;
					try
					{
						GenericForm genericForm = null;
						switch (text4)
						{
						case "sweptblend":
						case "swept_blend":
						{
							XYZ xYZ = zlVL4R4sbPx(item["start"]);
							XYZ xYZ2 = zlVL4R4sbPx(item["end"]);
							if (xYZ.IsAlmostEqualTo(xYZ2))
							{
								double x = 3.937007874015748;
								xYZ2 = xYZ + new XYZ(x, 0.0, 0.0);
							}
							Curve path = Line.CreateBound(xYZ, xYZ2);
							JArray jArray7 = (item["bottomProfile"] ?? item["startProfile"] ?? item["profile"]) as JArray;
							JArray jArray8 = (item["topProfile"] ?? item["endProfile"]) as JArray;
							if (jArray7 != null && jArray8 != null)
							{
								CurveArrArray curveArrArray = FvXL4H7aq0A(jArray7);
								CurveArrArray curveArrArray2 = FvXL4H7aq0A(jArray8);
								if (curveArrArray.Size > 0 && curveArrArray2.Size > 0)
								{
									SweepProfile bottomProfile = document_0.Application.Create.NewCurveLoopsProfile(curveArrArray);
									SweepProfile topProfile = document_0.Application.Create.NewCurveLoopsProfile(curveArrArray2);
									genericForm = document_0.FamilyCreate.NewSweptBlend(isSolid, path, sketchPlane_0, bottomProfile, topProfile);
								}
							}
							break;
						}
						case "extrusion":
						{
							if (!(item["profile"] is JArray { Count: >0 } jArray12))
							{
								break;
							}
							CurveArrArray curveArrArray5 = FvXL4H7aq0A(jArray12);
							if (curveArrArray5.Size <= 0)
							{
								break;
							}
							double value = item.Value<double?>("startOffsetMm").GetValueOrDefault() * 0.0032808398950131233;
							double end = (item.Value<double?>("endOffsetMm") ?? 300.0) * 0.0032808398950131233;
							SketchPlane sketchPlane = sketchPlane_0;
							if (item["sketchPlane"] is JObject jObject2)
							{
								try
								{
									XYZ normal = pbHL4JpVn3t(jObject2["normal"], XYZ.BasisZ);
									XYZ origin = zlVL4R4sbPx(jObject2["origin"]);
									Plane plane = Plane.CreateByNormalAndOrigin(normal, origin);
									sketchPlane = SketchPlane.Create(document_0, plane);
								}
								catch (Exception ex2)
								{
									list_0.Add("Loi tao custom SketchPlane cho '" + text + "': " + ex2.Message);
								}
							}
							Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid, curveArrArray5, sketchPlane, end);
							if (extrusion == null)
							{
								break;
							}
							try
							{
								Parameter parameter = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_START_PARAM);
								if (parameter != null && !parameter.IsReadOnly)
								{
									parameter.Set(value);
								}
							}
							catch
							{
							}
							if (item["boundPlanes"] is JObject jObject3 && extrusion.Sketch != null && extrusion.Sketch.Id != ElementId.InvalidElementId && view_0 != null)
							{
								try
								{
									document_0.Regenerate();
									List<CurveElement> list4 = new FilteredElementCollector(document_0, extrusion.Sketch.Id).OfClass(typeof(CurveElement)).Cast<CurveElement>().ToList();
									string text6 = jObject3.Value<string>("left");
									string text7 = jObject3.Value<string>("right");
									string text8 = jObject3.Value<string>("back");
									string text9 = jObject3.Value<string>("front");
									ReferencePlane referencePlane = ((!string.IsNullOrEmpty(text6) && dictionary_0.TryGetValue(text6, out var value2)) ? value2 : null);
									ReferencePlane referencePlane2 = ((!string.IsNullOrEmpty(text7) && dictionary_0.TryGetValue(text7, out var value3)) ? value3 : null);
									ReferencePlane referencePlane3 = ((!string.IsNullOrEmpty(text8) && dictionary_0.TryGetValue(text8, out var value4)) ? value4 : null);
									ReferencePlane referencePlane4 = ((!string.IsNullOrEmpty(text9) && dictionary_0.TryGetValue(text9, out var value5)) ? value5 : null);
									double num6 = double.MaxValue;
									double num7 = double.MinValue;
									double num8 = double.MaxValue;
									double num9 = double.MinValue;
									foreach (JToken item2 in jArray12)
									{
										if (item2 is JObject jObject4)
										{
											XYZ xYZ7 = zlVL4R4sbPx(jObject4["start"]);
											XYZ xYZ8 = zlVL4R4sbPx(jObject4["end"]);
											num6 = Math.Min(num6, Math.Min(xYZ7.X, xYZ8.X));
											num7 = Math.Max(num7, Math.Max(xYZ7.X, xYZ8.X));
											num8 = Math.Min(num8, Math.Min(xYZ7.Y, xYZ8.Y));
											num9 = Math.Max(num9, Math.Max(xYZ7.Y, xYZ8.Y));
										}
									}
									foreach (CurveElement item3 in list4)
									{
										Line line = item3.GeometryCurve as Line;
										if (line == null)
										{
											continue;
										}
										XYZ xYZ9 = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
										if (referencePlane == null || !(Math.Abs(xYZ9.X - num6) < 0.01) || !(Math.Abs(line.Direction.Y) > 0.8))
										{
											if (referencePlane2 == null || !(Math.Abs(xYZ9.X - num7) < 0.01) || !(Math.Abs(line.Direction.Y) > 0.8))
											{
												if (referencePlane3 == null || !(Math.Abs(xYZ9.Y - num8) < 0.01) || !(Math.Abs(line.Direction.X) > 0.8))
												{
													if (referencePlane4 != null && Math.Abs(xYZ9.Y - num9) < 0.01 && Math.Abs(line.Direction.X) > 0.8)
													{
														F9kL45JGSBw(document_0, view_0, referencePlane4, item3);
													}
												}
												else
												{
													F9kL45JGSBw(document_0, view_0, referencePlane3, item3);
												}
											}
											else
											{
												F9kL45JGSBw(document_0, view_0, referencePlane2, item3);
											}
										}
										else
										{
											F9kL45JGSBw(document_0, view_0, referencePlane, item3);
										}
									}
								}
								catch
								{
								}
							}
							genericForm = extrusion;
							break;
						}
						case "sweep":
						{
							CurveArray curveArray3 = new CurveArray();
							if (!(item["path"] is JArray { Count: >0 } jArray10))
							{
								double x2 = 3.937007874015748;
								FamilyParameter familyParameter = dictionary_1.Values.FirstOrDefault((FamilyParameter p) => p.Definition.Name.Equals("Length", StringComparison.OrdinalIgnoreCase));
								if (familyParameter != null && document_0.FamilyManager.CurrentType != null)
								{
									double? num5 = document_0.FamilyManager.CurrentType.AsDouble(familyParameter);
									if (num5.HasValue && num5.Value > 0.0)
									{
										x2 = num5.Value;
									}
								}
								curveArray3.Append(Line.CreateBound(XYZ.Zero, new XYZ(x2, 0.0, 0.0)));
							}
							else
							{
								foreach (JToken item4 in jArray10)
								{
									if (item4 is JObject jObject)
									{
										XYZ xYZ5 = zlVL4R4sbPx(jObject["start"]);
										XYZ xYZ6 = zlVL4R4sbPx(jObject["end"]);
										if (!xYZ5.IsAlmostEqualTo(xYZ6))
										{
											curveArray3.Append(Line.CreateBound(xYZ5, xYZ6));
										}
									}
								}
							}
							string NFOPG8VPKhO = item.Value<string>("profileFamilyName") ?? item.Value<string>("profileSymbolName");
							string text5 = item.Value<string>("profileFamilyPath");
							FamilySymbol familySymbol = null;
							if (string.IsNullOrEmpty(text5) || !File.Exists(text5))
							{
								if (!string.IsNullOrEmpty(NFOPG8VPKhO))
								{
									familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol s) =>
									{
										if (s.Name.Equals(NFOPG8VPKhO, StringComparison.OrdinalIgnoreCase))
										{
											return true;
										}
										return s.Family != null && s.Family.Name.Equals(NFOPG8VPKhO, StringComparison.OrdinalIgnoreCase);
									});
								}
							}
							else
							{
								try
								{
									document_0.LoadFamily(text5, new ColumnOverwriteFamilyLoadOptions(), out var family);
									if (family == null && !string.IsNullOrEmpty(NFOPG8VPKhO))
									{
										family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(NFOPG8VPKhO, StringComparison.OrdinalIgnoreCase));
									}
									if (family != null)
									{
										ISet<ElementId> familySymbolIds = family.GetFamilySymbolIds();
										if (familySymbolIds.Count > 0)
										{
											familySymbol = document_0.GetElement(familySymbolIds.First()) as FamilySymbol;
										}
									}
								}
								catch
								{
								}
							}
							if (familySymbol == null || curveArray3.Size <= 0)
							{
								if (item["profile"] is JArray { Count: >0 } jArray11 && curveArray3.Size > 0)
								{
									CurveArrArray curveArrArray4 = FvXL4H7aq0A(jArray11);
									if (curveArrArray4.Size > 0)
									{
										SweepProfile profile = document_0.Application.Create.NewCurveLoopsProfile(curveArrArray4);
										genericForm = document_0.FamilyCreate.NewSweep(isSolid, curveArray3, sketchPlane_0, profile, 0, ProfilePlaneLocation.Start);
									}
								}
								break;
							}
							if (!familySymbol.IsActive)
							{
								try
								{
									familySymbol.Activate();
								}
								catch
								{
								}
							}
							SweepProfile profile2 = document_0.Application.Create.NewFamilySymbolProfile(familySymbol);
							genericForm = document_0.FamilyCreate.NewSweep(isSolid, curveArray3, sketchPlane_0, profile2, 0, ProfilePlaneLocation.Start);
							if (item["parameterBindings"] is JObject jobject_)
							{
								UGOL4Dy2Xl8(document_0, familySymbol, jobject_, dictionary_1);
							}
							break;
						}
						case "revolve":
						{
							XYZ xYZ3 = zlVL4R4sbPx(item["axisStart"] ?? item["axis"]?[0]);
							XYZ xYZ4 = zlVL4R4sbPx(item["axisEnd"] ?? item["axis"]?[1]);
							if (xYZ3.IsAlmostEqualTo(xYZ4))
							{
								xYZ4 = xYZ3 + XYZ.BasisY;
							}
							Line axis = Line.CreateBound(xYZ3, xYZ4);
							if (item["profile"] is JArray { Count: >0 } jArray9)
							{
								CurveArrArray curveArrArray3 = FvXL4H7aq0A(jArray9);
								if (curveArrArray3.Size > 0)
								{
									double startAngle = item.Value<double?>("startAngleDeg").GetValueOrDefault() * Math.PI / 180.0;
									double endAngle = (item.Value<double?>("endAngleDeg") ?? 360.0) * Math.PI / 180.0;
									genericForm = document_0.FamilyCreate.NewRevolution(isSolid, curveArrArray3, sketchPlane_0, axis, startAngle, endAngle);
								}
							}
							break;
						}
						case "blend":
						{
							JArray jArray5 = (item["bottomProfile"] ?? item["profile"]) as JArray;
							JArray jArray6 = item["topProfile"] as JArray;
							if (jArray5 == null || jArray6 == null)
							{
								break;
							}
							CurveArray curveArray = BZxL4UYhUqL(jArray5);
							CurveArray curveArray2 = BZxL4UYhUqL(jArray6);
							if (curveArray.Size <= 0 || curveArray2.Size <= 0)
							{
								break;
							}
							Blend blend = document_0.FamilyCreate.NewBlend(isSolid, curveArray2, curveArray, sketchPlane_0);
							if (blend != null)
							{
								double bottomOffset = item.Value<double?>("startOffsetMm").GetValueOrDefault() * 0.0032808398950131233;
								double topOffset = (item.Value<double?>("endOffsetMm") ?? 300.0) * 0.0032808398950131233;
								try
								{
									blend.BottomOffset = bottomOffset;
								}
								catch
								{
								}
								try
								{
									blend.TopOffset = topOffset;
								}
								catch
								{
								}
								genericForm = blend;
							}
							break;
						}
						case "loft":
						case "freeform_loft":
						case "freeform":
						{
							if (!((item["sections"] ?? item["profiles"]) is JArray { Count: >=2 } jArray13))
							{
								list_0.Add("Loft '" + text + "' can it nhat 2 mat cat trong 'sections' hoac 'profiles'.");
								break;
							}
							List<CurveLoop> list5 = tQHL4LPNgFx(jArray13);
							if (list5.Count < 2)
							{
								list_0.Add($"Loft '{text}' can it nhat 2 CurveLoop hop le (nhan duoc {list5.Count}).");
								break;
							}
							for (int num10 = 0; num10 < list5.Count - 1; num10++)
							{
								try
								{
									Solid solid4 = GeometryCreationUtilities.CreateBlendGeometry(list5[num10], list5[num10 + 1], null);
									if (solid4 != null && solid4.Volume > 1E-06)
									{
										FreeFormElement freeFormElement2 = FreeFormElement.Create(document_0, solid4);
										if (freeFormElement2 != null)
										{
											genericForm = freeFormElement2;
										}
									}
								}
								catch (Exception ex3)
								{
									list_0.Add($"Blend segment {num10}->{num10 + 1} cua '{text}' bi loi: {ex3.Message}");
								}
							}
							break;
						}
						case "mesh":
						case "brep":
						case "tessellated":
						{
							JArray jArray = item["vertices"] as JArray;
							JArray jArray2 = item["faces"] as JArray;
							if (jArray == null || jArray.Count < 4 || jArray2 == null || jArray2.Count < 4)
							{
								list_0.Add("Mesh '" + text + "' can it nhat 4 vertices va 4 faces hop le.");
								break;
							}
							List<XYZ> list = new List<XYZ>();
							foreach (JToken item5 in jArray)
							{
								list.Add(zlVL4R4sbPx(item5));
							}
							TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
							tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
							foreach (JToken item6 in jArray2)
							{
								if (!(item6 is JArray { Count: >=3 } jArray3))
								{
									continue;
								}
								List<XYZ> list2 = new List<XYZ>();
								for (int i = 0; i < jArray3.Count; i++)
								{
									int num2 = jArray3[i].Value<int>();
									if (num2 >= 0 && num2 < list.Count)
									{
										list2.Add(list[num2]);
									}
								}
								if (list2.Count >= 3)
								{
									tessellatedShapeBuilder.AddFace(new TessellatedFace(list2, ElementId.InvalidElementId));
								}
							}
							tessellatedShapeBuilder.CloseConnectedFaceSet();
							tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.Solid;
							tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Salvage;
							tessellatedShapeBuilder.Build();
							TessellatedShapeBuilderResult buildResult = tessellatedShapeBuilder.GetBuildResult();
							Solid solid = null;
							foreach (GeometryObject geometricalObject in buildResult.GetGeometricalObjects())
							{
								Solid solid2 = geometricalObject as Solid;
								if (solid2 != null && !(solid2.Volume <= 1E-06))
								{
									solid = solid2;
									break;
								}
							}
							if (solid == null)
							{
								try
								{
									TessellatedShapeBuilder tessellatedShapeBuilder2 = new TessellatedShapeBuilder();
									tessellatedShapeBuilder2.OpenConnectedFaceSet(isSolid: true);
									foreach (JToken item7 in jArray2)
									{
										if (!(item7 is JArray { Count: >=3 } jArray4))
										{
											continue;
										}
										List<XYZ> list3 = new List<XYZ>();
										for (int num3 = jArray4.Count - 1; num3 >= 0; num3--)
										{
											int num4 = jArray4[num3].Value<int>();
											if (num4 >= 0 && num4 < list.Count)
											{
												list3.Add(list[num4]);
											}
										}
										if (list3.Count >= 3)
										{
											tessellatedShapeBuilder2.AddFace(new TessellatedFace(list3, ElementId.InvalidElementId));
										}
									}
									tessellatedShapeBuilder2.CloseConnectedFaceSet();
									tessellatedShapeBuilder2.Target = TessellatedShapeBuilderTarget.Solid;
									tessellatedShapeBuilder2.Fallback = TessellatedShapeBuilderFallback.Salvage;
									tessellatedShapeBuilder2.Build();
									foreach (GeometryObject geometricalObject2 in tessellatedShapeBuilder2.GetBuildResult().GetGeometricalObjects())
									{
										Solid solid3 = geometricalObject2 as Solid;
										if (solid3 != null && !(solid3.Volume <= 1E-06))
										{
											solid = solid3;
											break;
										}
									}
								}
								catch
								{
								}
							}
							if (!(solid != null))
							{
								list_0.Add("Mesh '" + text + "' khong the tao Solid qua TessellatedShapeBuilder (Volume <= 0).");
								break;
							}
							try
							{
								FreeFormElement freeFormElement = FreeFormElement.Create(document_0, solid);
								if (freeFormElement != null)
								{
									genericForm = freeFormElement;
								}
							}
							catch (Exception ex)
							{
								list_0.Add("FreeFormElement.Create cho '" + text + "' that bai: " + ex.Message);
							}
							break;
						}
						case "divided_surface":
						case "dividedsurface":
						{
							int int_ = item.Value<int?>("uNumber") ?? 10;
							int int_2 = item.Value<int?>("vNumber") ?? 10;
							a2bL4lrsGty(document_0, item, int_, int_2, list_0);
							break;
						}
						}
						if (genericForm != null)
						{
							j2SL4sjZJqe(document_0, genericForm, item, dictionary_1);
							num++;
						}
					}
					catch (Exception ex4)
					{
						list_0.Add($"Loi tao 3D Form '{text}' (type={text4}): {ex4.Message}");
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static void j2SL4sjZJqe(Document document_0, object object_1, JToken jtoken_0, Dictionary<string, FamilyParameter> dictionary_0)
	{
		if (object_1 == null || jtoken_0 == null)
		{
			return;
		}
		try
		{
			string text = jtoken_0.Value<string>("materialParam");
			if (!string.IsNullOrEmpty(text) && dictionary_0.TryGetValue(text, out var value))
			{
				Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter != null)
				{
					if (document_0.FamilyManager.CurrentType != null)
					{
						ElementId elementId = document_0.FamilyManager.CurrentType.AsElementId(value);
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							try
							{
								parameter.Set(elementId);
							}
							catch
							{
							}
						}
					}
					if (document_0.FamilyManager.CanElementParameterBeAssociated(parameter))
					{
						try
						{
							document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter, value);
						}
						catch
						{
						}
					}
				}
			}
			string text2 = jtoken_0.Value<string>("visibleParam");
			if (!string.IsNullOrEmpty(text2) && dictionary_0.TryGetValue(text2, out var value2))
			{
				uypL4Pxugj6(document_0.FamilyManager, (Element)object_1, value2);
			}
			if (object_1 is Extrusion extrusion)
			{
				string text3 = jtoken_0.Value<string>("startOffsetParam");
				if (!string.IsNullOrEmpty(text3) && dictionary_0.TryGetValue(text3, out var value3))
				{
					Parameter parameter2 = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_START_PARAM);
					if (parameter2 != null && document_0.FamilyManager.CanElementParameterBeAssociated(parameter2))
					{
						try
						{
							document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter2, value3);
						}
						catch
						{
						}
					}
				}
				string text4 = jtoken_0.Value<string>("endOffsetParam");
				if (!string.IsNullOrEmpty(text4) && dictionary_0.TryGetValue(text4, out var value4))
				{
					Parameter parameter3 = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_END_PARAM);
					if (parameter3 != null && document_0.FamilyManager.CanElementParameterBeAssociated(parameter3))
					{
						try
						{
							document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter3, value4);
						}
						catch
						{
						}
					}
				}
			}
			try
			{
				string text5 = jtoken_0.Value<string>("subCategory") ?? jtoken_0.Value<string>("subcategory") ?? jtoken_0.Value<string>("category");
				string text6 = jtoken_0.Value<string>("id") ?? string.Empty;
				if (!string.IsNullOrEmpty(text5))
				{
					if (!text5.Equals("frame", StringComparison.OrdinalIgnoreCase))
					{
						if (!text5.Equals("glass", StringComparison.OrdinalIgnoreCase))
						{
							if (text5.Equals("panel", StringComparison.OrdinalIgnoreCase) || text5.Equals("door", StringComparison.OrdinalIgnoreCase))
							{
								text5 = "Panel";
							}
						}
						else
						{
							text5 = "Glass";
						}
					}
					else
					{
						text5 = "Frame/Mullion";
					}
				}
				else if (text6.IndexOf("kinh", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("glass", StringComparison.OrdinalIgnoreCase) >= 0 || (text != null && text.IndexOf("kinh", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					text5 = "Glass";
				}
				else if (text6.IndexOf("kb_", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("khung", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("do_", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("frame", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text5 = "Frame/Mullion";
				}
				else if (text6.IndexOf("canh", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("door", StringComparison.OrdinalIgnoreCase) >= 0 || text6.IndexOf("panel", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text5 = "Panel";
				}
				if (string.IsNullOrEmpty(text5))
				{
					return;
				}
				Category category = document_0.OwnerFamily?.FamilyCategory;
				if (category != null && category.SubCategories.Contains(text5))
				{
					Category category2 = category.SubCategories.get_Item(text5);
					if (category2 != null)
					{
						((GenericForm)object_1).Subcategory = category2;
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private static CurveArrArray FvXL4H7aq0A(JArray jarray_0)
	{
		CurveArrArray curveArrArray = new CurveArrArray();
		CurveArray curveArray = new CurveArray();
		foreach (JToken item in jarray_0)
		{
			if (item is JObject object_)
			{
				Curve curve = luwL4eL9Mra(object_);
				if (curve != null)
				{
					curveArray.Append(curve);
				}
			}
		}
		if (curveArray.Size > 0)
		{
			curveArrArray.Append(curveArray);
		}
		return curveArrArray;
	}

	private static CurveArray BZxL4UYhUqL(JArray jarray_0)
	{
		CurveArray curveArray = new CurveArray();
		if (jarray_0 == null)
		{
			return curveArray;
		}
		foreach (JToken item in jarray_0)
		{
			if (item is JObject object_)
			{
				Curve curve = luwL4eL9Mra(object_);
				if (curve != null)
				{
					curveArray.Append(curve);
				}
			}
		}
		return curveArray;
	}

	private static List<CurveLoop> tQHL4LPNgFx(JArray jarray_0)
	{
		List<CurveLoop> list = new List<CurveLoop>();
		if (jarray_0 != null)
		{
			foreach (JToken item in jarray_0)
			{
				if (item is JArray { Count: not 0 } jArray)
				{
					CurveLoop curveLoop = vInL4CZsOgV(jArray);
					if (curveLoop != null && curveLoop.Count() > 0)
					{
						if (curveLoop.IsOpen())
						{
							try
							{
								XYZ endPoint = curveLoop.First().GetEndPoint(0);
								XYZ endPoint2 = curveLoop.Last().GetEndPoint(1);
								if (!endPoint.IsAlmostEqualTo(endPoint2))
								{
									Line line = Line.CreateBound(endPoint2, endPoint);
									if (line.Length > 0.0026)
									{
										curveLoop.Append(line);
									}
								}
							}
							catch
							{
							}
						}
						if (!curveLoop.IsOpen())
						{
							list.Add(curveLoop);
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static CurveLoop vInL4CZsOgV(JArray jarray_0)
	{
		CurveLoop curveLoop = new CurveLoop();
		if (jarray_0 != null)
		{
			foreach (JToken item in jarray_0)
			{
				if (item is JObject object_)
				{
					Curve curve = luwL4eL9Mra(object_);
					if (curve != null)
					{
						i4YL4iJKlpn(curveLoop, curve);
					}
				}
			}
			return curveLoop;
		}
		return curveLoop;
	}

	private static void i4YL4iJKlpn(CurveLoop curveLoop_0, object object_1)
	{
		if (curveLoop_0 == null || (GeometryObject)object_1 == null)
		{
			return;
		}
		if (curveLoop_0.Count() == 0)
		{
			curveLoop_0.Append((Curve)object_1);
			return;
		}
		XYZ endPoint = curveLoop_0.Last().GetEndPoint(1);
		XYZ endPoint2 = ((Curve)object_1).GetEndPoint(0);
		XYZ endPoint3 = ((Curve)object_1).GetEndPoint(1);
		if (!endPoint.IsAlmostEqualTo(endPoint2))
		{
			if (!endPoint.IsAlmostEqualTo(endPoint3))
			{
				try
				{
					Line line = Line.CreateBound(endPoint, endPoint2);
					if (line.Length > 0.0026)
					{
						curveLoop_0.Append(line);
					}
				}
				catch
				{
				}
				try
				{
					curveLoop_0.Append((Curve)object_1);
					return;
				}
				catch
				{
					return;
				}
			}
			try
			{
				curveLoop_0.Append(((Curve)object_1).CreateReversed());
				return;
			}
			catch
			{
				curveLoop_0.Append((Curve)object_1);
				return;
			}
		}
		curveLoop_0.Append((Curve)object_1);
	}

	private static Curve luwL4eL9Mra(object object_1)
	{
		object obj;
		if (object_1 != null)
		{
			string? text = ((JToken)object_1).Value<string>((object)"type");
			if (text != null)
			{
				obj = text.ToLowerInvariant();
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			else
			{
				obj = null;
			}
			obj = "line";
			goto IL_0027;
		}
		return null;
		IL_0027:
		string text2 = (string)obj;
		try
		{
			switch (text2)
			{
			case "line":
			{
				XYZ xYZ3 = zlVL4R4sbPx(((JObject)object_1)["start"]);
				XYZ xYZ4 = zlVL4R4sbPx(((JObject)object_1)["end"]);
				if (xYZ3.IsAlmostEqualTo(xYZ4))
				{
					break;
				}
				return Line.CreateBound(xYZ3, xYZ4);
			}
			case "arc3pt":
			{
				XYZ end = zlVL4R4sbPx(((JObject)object_1)["p1"]);
				XYZ end2 = zlVL4R4sbPx(((JObject)object_1)["p2"]);
				XYZ pointOnArc = zlVL4R4sbPx(((JObject)object_1)["mid"]);
				return Arc.Create(end, end2, pointOnArc);
			}
			case "spline":
			case "hermite":
			{
				if (!(((JObject)object_1)["points"] is JArray { Count: >=2 } jArray))
				{
					break;
				}
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item in jArray)
				{
					XYZ xYZ7 = zlVL4R4sbPx(item);
					if (list.Count == 0 || list[list.Count - 1].DistanceTo(xYZ7) > 0.003)
					{
						list.Add(xYZ7);
					}
				}
				if (list.Count >= 2)
				{
					if (list.Count != 2)
					{
						return HermiteSpline.Create(list, periodic: false);
					}
					return Line.CreateBound(list[0], list[1]);
				}
				return null;
			}
			case "ellipse":
			{
				XYZ center2 = zlVL4R4sbPx(((JObject)object_1)["center"]);
				double num = ((JToken)object_1).Value<double?>((object)"radiusXMm") ?? ((JToken)object_1).Value<double?>((object)"xRadiusMm") ?? 100.0;
				double num2 = ((JToken)object_1).Value<double?>((object)"radiusYMm") ?? ((JToken)object_1).Value<double?>((object)"yRadiusMm") ?? 50.0;
				double xRadius = num * 0.0032808398950131233;
				double yRadius = num2 * 0.0032808398950131233;
				XYZ xYZ5 = pbHL4JpVn3t(((JObject)object_1)["normal"], XYZ.BasisZ);
				XYZ xYZ6 = xYZ5.CrossProduct(XYZ.BasisY).Normalize();
				XYZ yAxis2 = xYZ5.CrossProduct(xYZ6).Normalize();
				double valueOrDefault = ((JToken)object_1).Value<double?>((object)"startParam").GetValueOrDefault();
				double endParameter = ((JToken)object_1).Value<double?>((object)"endParam") ?? (Math.PI * 2.0);
				return Ellipse.CreateCurve(center2, xRadius, yRadius, xYZ6, yAxis2, valueOrDefault, endParameter);
			}
			case "arccenterradius":
			{
				XYZ center = zlVL4R4sbPx(((JObject)object_1)["center"]);
				double radius = (((JToken)object_1).Value<double?>((object)"radiusMm") ?? ((JToken)object_1).Value<double?>((object)"radius") ?? 100.0) * 0.0032808398950131233;
				double startAngle = ((JToken)object_1).Value<double?>((object)"startAngleDeg").GetValueOrDefault() * Math.PI / 180.0;
				double endAngle = (((JToken)object_1).Value<double?>((object)"endAngleDeg") ?? 360.0) * Math.PI / 180.0;
				XYZ xYZ = pbHL4JpVn3t(((JObject)object_1)["normal"], XYZ.BasisZ);
				XYZ xYZ2 = (xYZ.CrossProduct(XYZ.BasisX).IsAlmostEqualTo(XYZ.Zero) ? xYZ.CrossProduct(XYZ.BasisY).Normalize() : xYZ.CrossProduct(XYZ.BasisX).Normalize());
				XYZ yAxis = xYZ.CrossProduct(xYZ2).Normalize();
				return Arc.Create(center, radius, startAngle, endAngle, xYZ2, yAxis);
			}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void a2bL4lrsGty(Document document_0, object object_1, int int_0, int int_1, List<string> list_0)
	{
		try
		{
			foreach (GenericForm item in new FilteredElementCollector(document_0).OfClass(typeof(GenericForm)).Cast<GenericForm>().ToList())
			{
				Options options = new Options
				{
					ComputeReferences = true
				};
				GeometryElement geometryElement = ((Element)item).get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement)
				{
					Solid solid = item2 as Solid;
					if (solid == null || solid.Faces.IsEmpty)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference == null || !DividedSurface.CanBeDivided(document_0, face.Reference))
						{
							continue;
						}
						DividedSurface dividedSurface = DividedSurface.Create(document_0, face.Reference);
						if (dividedSurface != null)
						{
							try
							{
								dividedSurface.USpacingRule.Number = int_0;
								dividedSurface.VSpacingRule.Number = int_1;
							}
							catch
							{
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			list_0.Add("Loi khi tao DividedSurface: " + ex.Message);
		}
	}

	private static int G6JL4M0Qrno(Document document_0, View view_0, IEnumerable ienumerable_0, Dictionary<string, ReferencePlane> dictionary_0, Dictionary<string, CurveElement> dictionary_1, Dictionary<string, ModelCurve> dictionary_2, Dictionary<string, FamilyParameter> dictionary_3, List<string> list_0)
	{
		int num = 0;
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string? text = item.Value<string>("type");
			object obj;
			if (text != null)
			{
				obj = text.ToLowerInvariant();
				if (obj != null)
				{
					goto IL_0038;
				}
			}
			else
			{
				obj = null;
			}
			obj = "linear";
			goto IL_0038;
			IL_0038:
			string text2 = (string)obj;
			string text3 = item.Value<string>("label");
			FamilyParameter value = null;
			if (!string.IsNullOrEmpty(text3))
			{
				dictionary_3.TryGetValue(text3, out value);
			}
			try
			{
				switch (text2)
				{
				case "radial":
				{
					string text5 = item.Value<string>("curveId");
					if (string.IsNullOrEmpty(text5) || !dictionary_1.TryGetValue(text5, out var value3))
					{
						continue;
					}
					Reference reference3 = value3.GeometryCurve?.Reference;
					XYZ origin = zlVL4R4sbPx(item["textPos"]);
					if (reference3 == null)
					{
						continue;
					}
					Dimension dimension2 = document_0.FamilyCreate.NewRadialDimension(view_0, reference3, origin);
					if (dimension2 != null)
					{
						if (value != null)
						{
							dimension2.FamilyLabel = value;
						}
						Fo5L49dnsX2(dimension2, item);
						num++;
					}
					continue;
				}
				case "diameter":
				{
					string text6 = item.Value<string>("curveId");
					if (string.IsNullOrEmpty(text6) || !dictionary_1.TryGetValue(text6, out var value4))
					{
						continue;
					}
					Reference reference6 = value4.GeometryCurve?.Reference;
					XYZ origin2 = zlVL4R4sbPx(item["textPos"]);
					if (reference6 == null)
					{
						continue;
					}
					Dimension dimension4 = document_0.FamilyCreate.NewDiameterDimension(view_0, reference6, origin2);
					if (dimension4 != null)
					{
						if (value != null)
						{
							dimension4.FamilyLabel = value;
						}
						Fo5L49dnsX2(dimension4, item);
						num++;
					}
					continue;
				}
				case "angular":
				{
					if (!(item["refs"] is JArray { Count: >=2 } jArray))
					{
						continue;
					}
					Reference reference4 = t88L4xxaSHC(jArray[0].ToString(), dictionary_0, dictionary_1, dictionary_2);
					Reference reference5 = t88L4xxaSHC(jArray[1].ToString(), dictionary_0, dictionary_1, dictionary_2);
					if (reference4 == null || reference5 == null)
					{
						continue;
					}
					XYZ center = zlVL4R4sbPx(item["center"]);
					double radius = (item.Value<double?>("radiusMm") ?? 50.0) * 0.0032808398950131233;
					Arc arc = Arc.Create(center, radius, 0.0, Math.PI / 2.0, XYZ.BasisX, XYZ.BasisY);
					Dimension dimension3 = document_0.FamilyCreate.NewAngularDimension(view_0, arc, reference4, reference5);
					if (dimension3 != null)
					{
						if (value != null)
						{
							dimension3.FamilyLabel = value;
						}
						Fo5L49dnsX2(dimension3, item);
						num++;
					}
					continue;
				}
				case "linear_endpoints":
				{
					string text4 = item.Value<string>("curveId");
					if (string.IsNullOrEmpty(text4) || !dictionary_1.TryGetValue(text4, out var value2))
					{
						continue;
					}
					Reference reference = value2.GeometryCurve?.GetEndPointReference(0);
					Reference reference2 = value2.GeometryCurve?.GetEndPointReference(1);
					if (reference == null || reference2 == null)
					{
						continue;
					}
					ReferenceArray referenceArray = new ReferenceArray();
					referenceArray.Append(reference);
					referenceArray.Append(reference2);
					XYZ endPoint = value2.GeometryCurve.GetEndPoint(0);
					XYZ endPoint2 = value2.GeometryCurve.GetEndPoint(1);
					XYZ xYZ = (endPoint2 - endPoint).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
					double num2 = (item.Value<double?>("offsetMm") ?? 25.0) * 0.0032808398950131233;
					Line line = Line.CreateBound(endPoint + num2 * xYZ, endPoint2 + num2 * xYZ);
					Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
					if (dimension != null)
					{
						if (value != null)
						{
							dimension.FamilyLabel = value;
						}
						Fo5L49dnsX2(dimension, item);
						num++;
					}
					continue;
				}
				}
				if (!(item["refs"] is JArray { Count: >=2 } jArray2))
				{
					list_0.Add("Linear dimension: Yeu cau toi thieu 2 tham chieu trong 'refs'.");
					continue;
				}
				ReferenceArray referenceArray2 = new ReferenceArray();
				List<XYZ> list = new List<XYZ>();
				foreach (JToken item2 in jArray2)
				{
					string key = item2.ToString();
					if (!dictionary_0.TryGetValue(key, out var value5))
					{
						if (dictionary_1.TryGetValue(key, out var value6))
						{
							Reference reference7 = value6.GeometryCurve?.Reference;
							if (reference7 != null)
							{
								referenceArray2.Append(reference7);
								list.Add(value6.GeometryCurve.GetEndPoint(0));
							}
						}
					}
					else
					{
						Reference reference8 = value5.GetReference();
						if (reference8 != null)
						{
							referenceArray2.Append(reference8);
							list.Add(value5.BubbleEnd);
						}
					}
				}
				if (referenceArray2.Size >= 2)
				{
					Line line2 = null;
					if (!(item["line"] is JArray { Count: 2 } jArray3))
					{
						XYZ endpoint = list[0];
						XYZ endpoint2 = list[list.Count - 1];
						line2 = Line.CreateBound(endpoint, endpoint2);
					}
					else
					{
						XYZ endpoint3 = zlVL4R4sbPx(jArray3[0]);
						XYZ endpoint4 = zlVL4R4sbPx(jArray3[1]);
						line2 = Line.CreateBound(endpoint3, endpoint4);
					}
					Dimension dimension5 = document_0.FamilyCreate.NewDimension(view_0, line2, referenceArray2);
					if (dimension5 == null)
					{
						continue;
					}
					if (item.Value<bool?>("equality") != true || dimension5.NumberOfSegments <= 1)
					{
						if (value != null)
						{
							try
							{
								dimension5.FamilyLabel = value;
							}
							catch
							{
							}
						}
					}
					else
					{
						try
						{
							dimension5.AreSegmentsEqual = true;
						}
						catch
						{
						}
					}
					Fo5L49dnsX2(dimension5, item);
					num++;
				}
				else
				{
					list_0.Add("Linear dimension: Khong tim du tham chieu hop le.");
				}
			}
			catch (Exception ex)
			{
				list_0.Add($"Loi tao Dimension (type={text2}, label={text3}): {ex.Message}");
			}
		}
		return num;
	}

	private static void Fo5L49dnsX2(Dimension dimension_0, JToken jtoken_0)
	{
		if (dimension_0 == null || jtoken_0 == null)
		{
			return;
		}
		try
		{
			string text = jtoken_0.Value<string>("prefix");
			string text2 = jtoken_0.Value<string>("suffix");
			string text3 = jtoken_0.Value<string>("above");
			string text4 = jtoken_0.Value<string>("below");
			string text5 = jtoken_0.Value<string>("valueOverride");
			if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(text4) && string.IsNullOrEmpty(text5))
			{
				return;
			}
			if (dimension_0.NumberOfSegments > 0)
			{
				foreach (DimensionSegment segment in dimension_0.Segments)
				{
					if (!string.IsNullOrEmpty(text))
					{
						segment.Prefix = text;
					}
					if (!string.IsNullOrEmpty(text2))
					{
						segment.Suffix = text2;
					}
					if (!string.IsNullOrEmpty(text3))
					{
						segment.Above = text3;
					}
					if (!string.IsNullOrEmpty(text4))
					{
						segment.Below = text4;
					}
					if (!string.IsNullOrEmpty(text5))
					{
						try
						{
							segment.ValueOverride = text5;
						}
						catch
						{
						}
					}
				}
				return;
			}
			if (!string.IsNullOrEmpty(text))
			{
				dimension_0.Prefix = text;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				dimension_0.Suffix = text2;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				dimension_0.Above = text3;
			}
			if (!string.IsNullOrEmpty(text4))
			{
				dimension_0.Below = text4;
			}
			if (!string.IsNullOrEmpty(text5))
			{
				try
				{
					dimension_0.ValueOverride = text5;
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static Reference t88L4xxaSHC(object object_1, Dictionary<string, ReferencePlane> dictionary_0, Dictionary<string, CurveElement> dictionary_1, Dictionary<string, ModelCurve> dictionary_2)
	{
		if (!dictionary_0.TryGetValue((string)object_1, out var value))
		{
			if (!dictionary_2.TryGetValue((string)object_1, out var value2))
			{
				if (!dictionary_1.TryGetValue((string)object_1, out var value3))
				{
					return null;
				}
				return value3.GeometryCurve?.Reference;
			}
			return value2.GeometryCurve?.Reference;
		}
		return value.GetReference();
	}

	private static int DTLL4mfWcTI(Document document_0, View view_0, IEnumerable ienumerable_0, Dictionary<string, ReferencePlane> dictionary_0, Dictionary<string, CurveElement> dictionary_1, List<string> list_0)
	{
		int num = 0;
		foreach (JObject item in ienumerable_0.OfType<JObject>())
		{
			string text = item.Value<string>("ref");
			string text2 = item.Value<string>("curveId");
			Reference reference = null;
			if (!string.IsNullOrEmpty(text) && dictionary_0.TryGetValue(text, out var value))
			{
				reference = value.GetReference();
			}
			Reference reference2 = null;
			if (!string.IsNullOrEmpty(text2) && dictionary_1.TryGetValue(text2, out var value2))
			{
				int? num2 = item.Value<int?>("curveEndPoint");
				reference2 = (num2.HasValue ? value2.GeometryCurve?.GetEndPointReference(num2.Value) : value2.GeometryCurve?.Reference);
			}
			if (reference != null && reference2 != null)
			{
				try
				{
					document_0.FamilyCreate.NewAlignment(view_0, reference, reference2);
					num++;
				}
				catch (Exception ex)
				{
					list_0.Add($"Loi Alignment '{text}' <-> '{text2}': {ex.Message}");
				}
			}
		}
		return num;
	}

	private static int brvL4j5gt6p(Document document_0, View view_0, IEnumerable ienumerable_0, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			int num = 0;
			{
				foreach (JObject item in ienumerable_0.OfType<JObject>())
				{
					string text = item.Value<string>("type") ?? "SingleHorizontal";
					XYZ origin = zlVL4R4sbPx(item["origin"]);
					ControlShape controlShape = ControlShape.HorizontalArrow;
					if (!text.Equals("DoubleHorizontal", StringComparison.OrdinalIgnoreCase))
					{
						if (!text.Equals("SingleVertical", StringComparison.OrdinalIgnoreCase))
						{
							if (text.Equals("DoubleVertical", StringComparison.OrdinalIgnoreCase))
							{
								controlShape = ControlShape.DoubleVerticalArrow;
							}
						}
						else
						{
							controlShape = ControlShape.VerticalArrow;
						}
					}
					else
					{
						controlShape = ControlShape.DoubleHorizontalArrow;
					}
					try
					{
						document_0.FamilyCreate.NewControl(controlShape, view_0, origin);
						num++;
					}
					catch (Exception ex)
					{
						list_0.Add("Loi tao Control (" + text + "): " + ex.Message);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static int NHEL4NGJVk7(Document document_0, Element element_0, IEnumerable ienumerable_0, List<string> list_0)
	{
		if (ienumerable_0 != null)
		{
			int num = 0;
			ElementId defaultElementTypeId = document_0.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
			{
				foreach (JObject item in ienumerable_0.OfType<JObject>())
				{
					string text = item.Value<string>("text");
					if (!string.IsNullOrWhiteSpace(text))
					{
						XYZ position = zlVL4R4sbPx(item["origin"]);
						try
						{
							TextNoteOptions options = new TextNoteOptions(defaultElementTypeId);
							TextNote.Create(document_0, element_0.Id, position, text, options);
							num++;
						}
						catch (Exception ex)
						{
							list_0.Add("Loi tao TextNote: " + ex.Message);
						}
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static int vWlL4ciOE1x(Document document_0, View view_0, object object_1, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		if (object_1 == null || ((JContainer)object_1).Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (JObject item in ((IEnumerable)object_1).OfType<JObject>())
		{
			try
			{
				string text = item.Value<string>("familyPath");
				string X1xPGuG7oUw = item.Value<string>("familyName");
				string value = item.Value<string>("typeName");
				Family family = null;
				if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
				{
					if (!string.IsNullOrWhiteSpace(X1xPGuG7oUw))
					{
						family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(X1xPGuG7oUw, StringComparison.OrdinalIgnoreCase));
					}
				}
				else if (!document_0.LoadFamily(text, out family))
				{
					string PWgPG70FfgT = Path.GetFileNameWithoutExtension(text);
					family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(PWgPG70FfgT, StringComparison.OrdinalIgnoreCase));
				}
				if (family != null)
				{
					FamilySymbol familySymbol = null;
					ISet<ElementId> familySymbolIds = family.GetFamilySymbolIds();
					foreach (ElementId item2 in familySymbolIds)
					{
						if (document_0.GetElement(item2) is FamilySymbol familySymbol2 && (string.IsNullOrWhiteSpace(value) || familySymbol2.Name.Equals(value, StringComparison.OrdinalIgnoreCase)))
						{
							familySymbol = familySymbol2;
							break;
						}
					}
					if (familySymbol == null && familySymbolIds.Count > 0)
					{
						familySymbol = document_0.GetElement(familySymbolIds.First()) as FamilySymbol;
					}
					if (familySymbol != null)
					{
						if (!familySymbol.IsActive)
						{
							familySymbol.Activate();
						}
						XYZ xYZ = zlVL4R4sbPx(item["location"]);
						FamilyInstance familyInstance = null;
						if (view_0 == null)
						{
							familyInstance = document_0.FamilyCreate.NewFamilyInstance(xYZ, familySymbol, StructuralType.NonStructural);
						}
						else
						{
							try
							{
								familyInstance = document_0.FamilyCreate.NewFamilyInstance(xYZ, familySymbol, view_0);
							}
							catch
							{
								familyInstance = document_0.FamilyCreate.NewFamilyInstance(xYZ, familySymbol, StructuralType.NonStructural);
							}
						}
						if (familyInstance != null)
						{
							if (item["parameterBindings"] is JObject jObject)
							{
								foreach (JProperty item3 in jObject.Properties())
								{
									string name = item3.Name;
									string text2 = item3.Value?.ToString();
									if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(text2))
									{
										continue;
									}
									Parameter parameter = familyInstance.LookupParameter(name);
									if (parameter == null)
									{
										parameter = familySymbol.LookupParameter(name);
									}
									if (parameter != null && dictionary_0.TryGetValue(text2, out var value2) && document_0.FamilyManager.CanElementParameterBeAssociated(parameter))
									{
										try
										{
											document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter, value2);
										}
										catch (Exception ex)
										{
											list_0.Add($"Loi lien ket tham so '{name}' -> '{text2}': {ex.Message}");
										}
									}
								}
							}
							string text3 = item.Value<string>("visibleParam");
							if (!string.IsNullOrEmpty(text3) && dictionary_0.TryGetValue(text3, out var value3))
							{
								uypL4Pxugj6(document_0.FamilyManager, familyInstance, value3);
							}
							num++;
						}
						else
						{
							list_0.Add("Khong the tao instance cho Nested Family: '" + family.Name + "'.");
						}
					}
					else
					{
						list_0.Add("Khong tim thay Symbol cho Nested Family: '" + family.Name + "'.");
					}
				}
				else
				{
					list_0.Add("Khong tim thay hoac khong the load Nested Family: '" + (text ?? X1xPGuG7oUw) + "'.");
				}
			}
			catch (Exception ex2)
			{
				list_0.Add("Loi xu ly Nested Family: " + ex2.Message);
			}
		}
		return num;
	}

	private static int nmlL4T5RtXK(Document document_0, object object_1, object object_2, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		if (object_2 == null || ((JContainer)object_2).Count == 0)
		{
			return 0;
		}
		int num = 0;
		List<TextElement> list = new FilteredElementCollector(document_0).OfClass(typeof(TextElement)).WhereElementIsNotElementType().Cast<TextElement>()
			.ToList();
		foreach (JObject item in ((IEnumerable)object_2).OfType<JObject>())
		{
			try
			{
				string QM1PGqRbn7H = item.Value<string>("targetText");
				int? num2 = item.Value<int?>("index");
				TextElement textElement = null;
				if (!num2.HasValue || num2.Value < 0 || num2.Value >= list.Count)
				{
					if (string.IsNullOrEmpty(QM1PGqRbn7H))
					{
						if (list.Count > 0)
						{
							textElement = list[0];
						}
					}
					else
					{
						textElement = list.FirstOrDefault((TextElement te) => te.Text.IndexOf(QM1PGqRbn7H, StringComparison.OrdinalIgnoreCase) >= 0);
					}
				}
				else
				{
					textElement = list[num2.Value];
				}
				if (textElement != null)
				{
					if (item["positionMm"] is JArray { Count: >=2 } jArray)
					{
						XYZ xYZ = zlVL4R4sbPx(jArray);
						XYZ coord = textElement.Coord;
						XYZ xYZ2 = xYZ - coord;
						if (!xYZ2.IsAlmostEqualTo(XYZ.Zero))
						{
							ElementTransformUtils.MoveElement(document_0, textElement.Id, xYZ2);
						}
					}
					string text = item.Value<string>("visibleParam");
					if (!string.IsNullOrEmpty(text) && dictionary_0.TryGetValue(text, out var value))
					{
						uypL4Pxugj6(document_0.FamilyManager, textElement, value);
					}
					num++;
				}
				else
				{
					list_0.Add("Khong tim thay TextElement/Label phu hop trong Family.");
				}
			}
			catch (Exception ex)
			{
				list_0.Add("Loi quan ly Label/TextElement: " + ex.Message);
			}
		}
		return num;
	}

	private static void mGTL43x4EcW(FamilyManager familyManager_0, string string_0, List<string> list_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<FamilyParameter> list = (from FamilyParameter p in familyManager_0.Parameters
				where !p.IsInstance
				select p).ToList();
			List<string> list2 = new List<string> { "" };
			foreach (FamilyParameter item in list)
			{
				list2.Add(item.Definition.Name + "##OTHER##");
			}
			stringBuilder.AppendLine(string.Join(",", list2));
			foreach (FamilyType type in familyManager_0.Types)
			{
				List<string> list3 = new List<string> { type.Name };
				foreach (FamilyParameter item2 in list)
				{
					if (!type.HasValue(item2))
					{
						list3.Add("");
						continue;
					}
					double? num = type.AsDouble(item2);
					if (!num.HasValue)
					{
						list3.Add(type.AsString(item2) ?? "");
					}
					else
					{
						list3.Add((num.Value * 304.8).ToString("F2"));
					}
				}
				stringBuilder.AppendLine(string.Join(",", list3));
			}
			File.WriteAllText(string_0, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch (Exception ex)
		{
			list_0.Add("Loi xuat Type Catalog: " + ex.Message);
		}
	}

	private static void zpjL4Zy7xl7(object object_1)
	{
	}

	private static void uypL4Pxugj6(FamilyManager familyManager_0, Element element_0, FamilyParameter familyParameter_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.IS_VISIBLE_PARAM);
			if (parameter != null && familyManager_0.CanElementParameterBeAssociated(parameter))
			{
				familyManager_0.AssociateElementParameterToFamilyParameter(parameter, familyParameter_0);
			}
		}
		catch
		{
		}
	}

	private static XYZ zlVL4R4sbPx(object object_1)
	{
		if (object_1 == null)
		{
			return XYZ.Zero;
		}
		if (!(object_1 is JArray { Count: >=2 } jArray))
		{
			if (!(object_1 is JObject jObject))
			{
				return XYZ.Zero;
			}
			double x = jObject.Value<double?>("x").GetValueOrDefault() * 0.0032808398950131233;
			double y = jObject.Value<double?>("y").GetValueOrDefault() * 0.0032808398950131233;
			double z = jObject.Value<double?>("z").GetValueOrDefault() * 0.0032808398950131233;
			return new XYZ(x, y, z);
		}
		double x2 = jArray[0].Value<double>() * 0.0032808398950131233;
		double y2 = jArray[1].Value<double>() * 0.0032808398950131233;
		double z2 = ((jArray.Count < 3) ? 0.0 : (jArray[2].Value<double>() * 0.0032808398950131233));
		return new XYZ(x2, y2, z2);
	}

	private static XYZ pbHL4JpVn3t(object object_1, object object_2)
	{
		if (object_1 == null)
		{
			return (XYZ)object_2;
		}
		if (!(object_1 is JArray { Count: >=2 } jArray))
		{
			return (XYZ)object_2;
		}
		double x = jArray[0].Value<double>();
		double y = jArray[1].Value<double>();
		double z = ((jArray.Count < 3) ? 0.0 : jArray[2].Value<double>());
		XYZ xYZ = new XYZ(x, y, z);
		if (xYZ.IsAlmostEqualTo(XYZ.Zero))
		{
			return (XYZ)object_2;
		}
		return xYZ.Normalize();
	}

	private static void UGOL4Dy2Xl8(Document document_0, Element element_0, JObject jobject_0, Dictionary<string, FamilyParameter> dictionary_0)
	{
		if (element_0 == null || jobject_0 == null)
		{
			return;
		}
		FamilyManager familyManager = document_0.FamilyManager;
		foreach (JProperty item in jobject_0.Properties())
		{
			string name = item.Name;
			string text = item.Value?.ToString();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter == null || !dictionary_0.TryGetValue(text, out var value))
			{
				continue;
			}
			try
			{
				if (familyManager.CanElementParameterBeAssociated(parameter))
				{
					familyManager.AssociateElementParameterToFamilyParameter(parameter, value);
				}
			}
			catch
			{
			}
		}
	}

	public static string py5L4baZTki(Application application_0)
	{
		string[] array = new string[6]
		{
			"C:\\ProgramData\\Autodesk\\RVT 2027\\Family Templates\\English\\Metric Profile.rft",
			"C:\\ProgramData\\Autodesk\\RVT 2026\\Family Templates\\English\\Metric Profile.rft",
			"C:\\ProgramData\\Autodesk\\RVT 2025\\Family Templates\\English\\Metric Profile.rft",
			"C:\\ProgramData\\Autodesk\\RVT 2024\\Family Templates\\English\\Metric Profile.rft",
			Path.Combine(application_0.FamilyTemplatePath ?? "", "Metric Profile.rft"),
			Path.Combine(application_0.FamilyTemplatePath ?? "", "English", "Metric Profile.rft")
		};
		int num = 0;
		string text;
		while (true)
		{
			if (num >= array.Length)
			{
				string path = "C:\\ProgramData\\Autodesk";
				if (Directory.Exists(path))
				{
					try
					{
						string[] files = Directory.GetFiles(path, "Metric Profile.rft", SearchOption.AllDirectories);
						if (files.Length != 0)
						{
							return files[0];
						}
					}
					catch
					{
					}
				}
				return null;
			}
			text = array[num];
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				num++;
				continue;
			}
			break;
		}
		return text;
	}

	private static ReferencePlane feiL4vCZXcT(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, string string_0)
	{
		try
		{
			View pView = ((view_0 == null || view_0 is View3D) ? tUDLEqMDJfx(document_0) : view_0);
			double num = 20.0;
			XYZ bubbleEnd = xyz_0 - xyz_1 * num;
			XYZ freeEnd = xyz_0 + xyz_1 * num;
			ReferencePlane referencePlane = document_0.FamilyCreate.NewReferencePlane(bubbleEnd, freeEnd, XYZ.BasisZ, pView);
			if (referencePlane != null && !string.IsNullOrEmpty(string_0))
			{
				try
				{
					referencePlane.Name = string_0;
				}
				catch
				{
				}
			}
			return referencePlane;
		}
		catch
		{
			return null;
		}
	}

	private static void jUIL4BPG6wO(Document document_0, View view_0, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, ReferencePlane referencePlane_2, double double_0)
	{
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(referencePlane_1.GetReference());
			referenceArray.Append(referencePlane_2.GetReference());
			Line line = Line.CreateBound(new XYZ(referencePlane_0.BubbleEnd.X, double_0, 0.0), new XYZ(referencePlane_2.BubbleEnd.X, double_0, 0.0));
			Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
			if (dimension != null)
			{
				dimension.AreSegmentsEqual = true;
			}
		}
		catch
		{
		}
	}

	private static void m1OL4G5gXty(Document document_0, View view_0, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, double double_0, FamilyParameter familyParameter_0)
	{
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(referencePlane_1.GetReference());
			Line line = Line.CreateBound(new XYZ(referencePlane_0.BubbleEnd.X, double_0, 0.0), new XYZ(referencePlane_1.BubbleEnd.X, double_0, 0.0));
			Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
			if (dimension != null && familyParameter_0 != null)
			{
				dimension.FamilyLabel = familyParameter_0;
			}
		}
		catch
		{
		}
	}

	private static void iwiL4hiZL4g(Document document_0, View view_0, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, double double_0, FamilyParameter familyParameter_0)
	{
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(referencePlane_1.GetReference());
			Line line = Line.CreateBound(new XYZ(double_0, referencePlane_0.BubbleEnd.Y, 0.0), new XYZ(double_0, referencePlane_1.BubbleEnd.Y, 0.0));
			Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
			if (dimension != null && familyParameter_0 != null)
			{
				dimension.FamilyLabel = familyParameter_0;
			}
		}
		catch
		{
		}
	}

	private static void M9OL4wQ6IZQ(Document document_0, View view_0, CurveElement curveElement_0, ReferencePlane referencePlane_0)
	{
		if (curveElement_0 == null || referencePlane_0 == null)
		{
			return;
		}
		try
		{
			Reference reference = curveElement_0.GeometryCurve?.Reference;
			Reference reference2 = referencePlane_0.GetReference();
			if (reference != null && reference2 != null)
			{
				document_0.FamilyCreate.NewAlignment(view_0, reference2, reference);
			}
		}
		catch
		{
		}
	}

	private static FamilyParameter VRvL4Q3udjZ(FamilyManager familyManager_0, string string_0, bool bool_0)
	{
		foreach (FamilyParameter parameter in familyManager_0.Parameters)
		{
			if (parameter.Definition.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				return parameter;
			}
		}
		if (string_0.Equals("Width", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				return familyManager_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? familyManager_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
			}
			catch
			{
			}
		}
		if (string_0.Equals("Height", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				return familyManager_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? familyManager_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
			}
			catch
			{
			}
		}
		try
		{
			return familyManager_0.AddParameter(string_0, GroupTypeId.Geometry, SpecTypeId.Length, bool_0);
		}
		catch
		{
			return null;
		}
	}

	private static FamilyParameter Mk4L46YUiyo(FamilyManager familyManager_0, string string_0, bool bool_0)
	{
		foreach (FamilyParameter parameter in familyManager_0.Parameters)
		{
			if (parameter.Definition.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				return parameter;
			}
		}
		try
		{
			return familyManager_0.AddParameter(string_0, GroupTypeId.Materials, SpecTypeId.Reference.Material, bool_0);
		}
		catch
		{
			return null;
		}
	}

	private static void MscL4rABFWd(FamilyManager familyManager_0, FamilyParameter familyParameter_0, double double_0)
	{
		if (familyParameter_0 == null || familyManager_0.CurrentType == null)
		{
			return;
		}
		try
		{
			familyManager_0.Set(familyParameter_0, double_0);
		}
		catch
		{
		}
	}

	public static Family xSBL4XkRseZ(Document document_0, JToken jtoken_0, out string string_0, out string string_1)
	{
		string_1 = string.Empty;
		string_0 = string.Empty;
		Application application = document_0.Application;
		string text = py5L4baZTki(application);
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string_1 = "Khong tim thay template Metric Profile.rft tren he thong.";
			return null;
		}
		string Nl9PGExuf8L = jtoken_0?.Value<string>("profileFamilyName");
		if (string.IsNullOrWhiteSpace(Nl9PGExuf8L))
		{
			Nl9PGExuf8L = "HT_Profile_MongBang";
		}
		double num = jtoken_0?.Value<double?>("B_Mong") ?? 1300.0;
		double num2 = jtoken_0?.Value<double?>("B_Dam") ?? 300.0;
		double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 600.0;
		double num4 = jtoken_0?.Value<double?>("H_Canh") ?? 200.0;
		double num5 = jtoken_0?.Value<double?>("H_Vat") ?? 150.0;
		Document document = application.NewFamilyDocument(text);
		if (document != null)
		{
			try
			{
				using (Transaction transaction = new Transaction(document, "Dung Profile Mong Bang Parametric"))
				{
					transaction.Start();
					View view = tUDLEqMDJfx(document);
					if (view == null)
					{
						throw new InvalidOperationException("Khong tim thay View hop le trong Profile template.");
					}
					FamilyManager familyManager = document.FamilyManager;
					EoGLEKY3VML(familyManager, "Standard");
					FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Mong", bool_0: false);
					FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "B_Dam", bool_0: false);
					FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
					FamilyParameter familyParameter_4 = VRvL4Q3udjZ(familyManager, "H_Canh", bool_0: false);
					FamilyParameter familyParameter_5 = VRvL4Q3udjZ(familyManager, "H_Vat", bool_0: false);
					MscL4rABFWd(familyManager, familyParameter_, num * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_2, num2 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_3, num3 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_4, num4 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_5, num5 * 0.0032808398950131233);
					List<ReferencePlane> source = new FilteredElementCollector(document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
					ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
					{
						if (p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
						return p.Pinned && Math.Abs(p.Normal.X) > 0.8;
					});
					ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
					{
						if (p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Reference Level", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
						return p.Pinned && Math.Abs(p.Normal.Y) > 0.8;
					});
					if (referencePlane == null)
					{
						referencePlane = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisY, "RP_Center");
						try
						{
							referencePlane.Pinned = true;
						}
						catch
						{
						}
					}
					if (referencePlane2 == null)
					{
						referencePlane2 = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisX, "RP_Top");
						try
						{
							referencePlane2.Pinned = true;
						}
						catch
						{
						}
					}
					double num6 = num * 0.5 * 0.0032808398950131233;
					double num7 = num2 * 0.5 * 0.0032808398950131233;
					double num8 = num3 * 0.0032808398950131233;
					double num9 = num4 * 0.0032808398950131233;
					double num10 = num5 * 0.0032808398950131233;
					double num11 = 0.0 - num8;
					double y = 0.0 - (num8 - num9);
					double y2 = 0.0 - (num8 - num9 - num10);
					ReferencePlane referencePlane_ = feiL4vCZXcT(document, view, new XYZ(0.0 - num7, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Left");
					ReferencePlane referencePlane3 = feiL4vCZXcT(document, view, new XYZ(num7, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Right");
					ReferencePlane referencePlane_2 = feiL4vCZXcT(document, view, new XYZ(0.0 - num6, 0.0, 0.0), XYZ.BasisY, "RP_Mong_Left");
					ReferencePlane referencePlane4 = feiL4vCZXcT(document, view, new XYZ(num6, 0.0, 0.0), XYZ.BasisY, "RP_Mong_Right");
					ReferencePlane referencePlane5 = feiL4vCZXcT(document, view, new XYZ(0.0, num11, 0.0), XYZ.BasisX, "RP_Bottom");
					ReferencePlane referencePlane6 = feiL4vCZXcT(document, view, new XYZ(0.0, y, 0.0), XYZ.BasisX, "RP_CanhTop");
					ReferencePlane referencePlane_3 = feiL4vCZXcT(document, view, new XYZ(0.0, y2, 0.0), XYZ.BasisX, "RP_VatTop");
					document.Regenerate();
					jUIL4BPG6wO(document, view, referencePlane_, referencePlane, referencePlane3, 0.4);
					m1OL4G5gXty(document, view, referencePlane_, referencePlane3, 0.8, familyParameter_2);
					jUIL4BPG6wO(document, view, referencePlane_2, referencePlane, referencePlane4, num11 - 0.4);
					m1OL4G5gXty(document, view, referencePlane_2, referencePlane4, num11 - 0.8, familyParameter_);
					iwiL4hiZL4g(document, view, referencePlane2, referencePlane5, num6 + 0.8, familyParameter_3);
					iwiL4hiZL4g(document, view, referencePlane5, referencePlane6, num6 + 0.4, familyParameter_4);
					iwiL4hiZL4g(document, view, referencePlane6, referencePlane_3, num6 + 0.4, familyParameter_5);
					document.Regenerate();
					XYZ xYZ = new XYZ(0.0 - num7, 0.0, 0.0);
					XYZ xYZ2 = new XYZ(0.0 - num7, y2, 0.0);
					XYZ xYZ3 = new XYZ(0.0 - num6, y, 0.0);
					XYZ xYZ4 = new XYZ(0.0 - num6, num11, 0.0);
					XYZ xYZ5 = new XYZ(num6, num11, 0.0);
					XYZ xYZ6 = new XYZ(num6, y, 0.0);
					XYZ xYZ7 = new XYZ(num7, y2, 0.0);
					XYZ xYZ8 = new XYZ(num7, 0.0, 0.0);
					DetailCurve curveElement_ = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ8, xYZ));
					DetailCurve curveElement_2 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ, xYZ2));
					document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ2, xYZ3));
					DetailCurve curveElement_3 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ3, xYZ4));
					DetailCurve curveElement_4 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ4, xYZ5));
					DetailCurve curveElement_5 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ5, xYZ6));
					document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ6, xYZ7));
					DetailCurve curveElement_6 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ7, xYZ8));
					document.Regenerate();
					M9OL4wQ6IZQ(document, view, curveElement_, referencePlane2);
					M9OL4wQ6IZQ(document, view, curveElement_2, referencePlane_);
					M9OL4wQ6IZQ(document, view, curveElement_3, referencePlane_2);
					M9OL4wQ6IZQ(document, view, curveElement_4, referencePlane5);
					M9OL4wQ6IZQ(document, view, curveElement_5, referencePlane4);
					M9OL4wQ6IZQ(document, view, curveElement_6, referencePlane3);
					transaction.Commit();
				}
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Profiles");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				string_0 = Path.Combine(text2, Nl9PGExuf8L + ".rfa");
				document.SaveAs(string_0, new SaveAsOptions
				{
					OverwriteExistingFile = true
				});
				document.Close(saveModified: false);
				Family family = null;
				using (Transaction transaction2 = new Transaction(document_0, "Load Profile Family"))
				{
					transaction2.Start();
					try
					{
						document_0.LoadFamily(string_0, new ColumnOverwriteFamilyLoadOptions(), out family);
					}
					catch (Exception ex)
					{
						string_1 = "Loi khi LoadFamily vao Host Doc: " + ex.Message;
					}
					if (family == null)
					{
						family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(Nl9PGExuf8L, StringComparison.OrdinalIgnoreCase));
					}
					if (family != null)
					{
						foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
						{
							if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
							{
								try
								{
									familySymbol.Activate();
								}
								catch
								{
								}
							}
						}
					}
					transaction2.Commit();
				}
				if (family != null)
				{
					return family;
				}
				if (string.IsNullOrEmpty(string_1))
				{
					string_1 = "Da luu file Profile tai '" + string_0 + "' nhung khong the Load vao Host Family Document.";
				}
				return null;
			}
			catch (Exception ex2)
			{
				if (document != null)
				{
					try
					{
						document.Close(saveModified: false);
					}
					catch
					{
					}
				}
				string_1 = "Loi tao Profile Family: " + ex2.Message;
				return null;
			}
		}
		string_1 = "Khong the tao Document moi tu template Profile.";
		return null;
	}

	public static Family KjdL408eeDb(Document document_0, JToken jtoken_0, out string string_0, out string string_1)
	{
		string_0 = string.Empty;
		string_1 = string.Empty;
		double num = jtoken_0?.Value<double?>("B_Mong") ?? 1300.0;
		double num2 = jtoken_0?.Value<double?>("B_LotChia") ?? 100.0;
		double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 600.0;
		double num4 = jtoken_0?.Value<double?>("H_Lot") ?? 100.0;
		double num5 = jtoken_0?.Value<double?>("B_Lot") ?? (num + 2.0 * num2);
		string dQYPGoZeC0c = "HT_Profile_BeTongLot";
		string text = py5L4baZTki(document_0.Application);
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string_1 = "Khong tim thay file template 'Metric Profile.rft'.";
			return null;
		}
		Document document = null;
		try
		{
			document = document_0.Application.NewFamilyDocument(text);
			if (document == null)
			{
				string_1 = "Khong the khoi tao Profile Document tu template.";
				return null;
			}
			using (Transaction transaction = new Transaction(document, "Dung Profile Be Tong Lot Parametric"))
			{
				transaction.Start();
				View view = tUDLEqMDJfx(document);
				if (view == null)
				{
					throw new InvalidOperationException("Khong tim thay View hop le trong Profile template.");
				}
				FamilyManager familyManager = document.FamilyManager;
				EoGLEKY3VML(familyManager, "Standard");
				FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Lot", bool_0: false);
				FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
				FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "H_Lot", bool_0: false);
				MscL4rABFWd(familyManager, familyParameter_, num5 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_2, num3 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_3, num4 * 0.0032808398950131233);
				List<ReferencePlane> source = new FilteredElementCollector(document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
				ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.X) > 0.8;
				});
				ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Reference Level", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.Y) > 0.8;
				});
				if (referencePlane == null)
				{
					referencePlane = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisY, "RP_Center");
					try
					{
						referencePlane.Pinned = true;
					}
					catch
					{
					}
				}
				if (referencePlane2 == null)
				{
					referencePlane2 = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisX, "RP_Top");
					try
					{
						referencePlane2.Pinned = true;
					}
					catch
					{
					}
				}
				double num6 = num5 * 0.5 * 0.0032808398950131233;
				double num7 = num3 * 0.0032808398950131233;
				double num8 = num4 * 0.0032808398950131233;
				double y = 0.0 - num7;
				double num9 = 0.0 - (num7 + num8);
				ReferencePlane referencePlane_ = feiL4vCZXcT(document, view, new XYZ(0.0 - num6, 0.0, 0.0), XYZ.BasisY, "RP_Lot_Left");
				ReferencePlane referencePlane3 = feiL4vCZXcT(document, view, new XYZ(num6, 0.0, 0.0), XYZ.BasisY, "RP_Lot_Right");
				ReferencePlane referencePlane4 = feiL4vCZXcT(document, view, new XYZ(0.0, y, 0.0), XYZ.BasisX, "RP_Lot_Top");
				ReferencePlane referencePlane5 = feiL4vCZXcT(document, view, new XYZ(0.0, num9, 0.0), XYZ.BasisX, "RP_Lot_Bottom");
				document.Regenerate();
				jUIL4BPG6wO(document, view, referencePlane_, referencePlane, referencePlane3, num9 - 0.4);
				m1OL4G5gXty(document, view, referencePlane_, referencePlane3, num9 - 0.8, familyParameter_);
				iwiL4hiZL4g(document, view, referencePlane2, referencePlane4, num6 + 0.8, familyParameter_2);
				iwiL4hiZL4g(document, view, referencePlane4, referencePlane5, num6 + 0.4, familyParameter_3);
				document.Regenerate();
				XYZ xYZ = new XYZ(0.0 - num6, y, 0.0);
				XYZ xYZ2 = new XYZ(num6, y, 0.0);
				XYZ xYZ3 = new XYZ(num6, num9, 0.0);
				XYZ xYZ4 = new XYZ(0.0 - num6, num9, 0.0);
				DetailCurve curveElement_ = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ, xYZ2));
				DetailCurve curveElement_2 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ2, xYZ3));
				DetailCurve curveElement_3 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ3, xYZ4));
				DetailCurve curveElement_4 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ4, xYZ));
				document.Regenerate();
				M9OL4wQ6IZQ(document, view, curveElement_, referencePlane4);
				M9OL4wQ6IZQ(document, view, curveElement_2, referencePlane3);
				M9OL4wQ6IZQ(document, view, curveElement_3, referencePlane5);
				M9OL4wQ6IZQ(document, view, curveElement_4, referencePlane_);
				transaction.Commit();
			}
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Profiles");
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			string_0 = Path.Combine(text2, dQYPGoZeC0c + ".rfa");
			document.SaveAs(string_0, new SaveAsOptions
			{
				OverwriteExistingFile = true
			});
			document.Close(saveModified: false);
			Family family = null;
			using (Transaction transaction2 = new Transaction(document_0, "Load Lean Concrete Profile Family"))
			{
				transaction2.Start();
				try
				{
					document_0.LoadFamily(string_0, new ColumnOverwriteFamilyLoadOptions(), out family);
				}
				catch (Exception ex)
				{
					string_1 = "Loi khi Load Lean Concrete Profile vao Host Doc: " + ex.Message;
				}
				if (family == null)
				{
					family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(dQYPGoZeC0c, StringComparison.OrdinalIgnoreCase));
				}
				if (family != null)
				{
					foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
					{
						if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
						{
							try
							{
								familySymbol.Activate();
							}
							catch
							{
							}
						}
					}
				}
				transaction2.Commit();
			}
			if (family != null)
			{
				return family;
			}
			if (string.IsNullOrEmpty(string_1))
			{
				string_1 = "Da luu file Profile tai '" + string_0 + "' nhung khong the Load vao Host Family Document.";
			}
			return null;
		}
		catch (Exception ex2)
		{
			if (document != null)
			{
				try
				{
					document.Close(saveModified: false);
				}
				catch
				{
				}
			}
			string_1 = "Loi tao Profile Be Tong Lot: " + ex2.Message;
			return null;
		}
	}

	public static bool GdBL42vNKwx(Document document_0, JToken jtoken_0, out JObject jobject_0, out string string_0)
	{
		if (document_0 != null)
		{
			jobject_0 = new JObject();
			string_0 = string.Empty;
			if (!document_0.IsFamilyDocument)
			{
				string_0 = "Tai lieu hien tai khong phai la Family Document (.rfa / .rft).";
				return false;
			}
			Family family = xSBL4XkRseZ(document_0, jtoken_0, out var string_1, out var string_2);
			if (family != null)
			{
				FamilySymbol familySymbol = null;
				foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
				{
					familySymbol = document_0.GetElement(familySymbolId) as FamilySymbol;
					if (familySymbol != null)
					{
						break;
					}
				}
				if (familySymbol != null)
				{
					Family family2 = KjdL408eeDb(document_0, jtoken_0, out var _, out var _);
					FamilySymbol familySymbol2 = null;
					if (family2 != null)
					{
						foreach (ElementId familySymbolId2 in family2.GetFamilySymbolIds())
						{
							familySymbol2 = document_0.GetElement(familySymbolId2) as FamilySymbol;
							if (familySymbol2 != null)
							{
								break;
							}
						}
					}
					using (Transaction transaction = new Transaction(document_0, "Xay dung Family Mong Bang 3D Parametric"))
					{
						transaction.Start();
						View view_ = tUDLEqMDJfx(document_0);
						SketchPlane pathPlane = oQjLEgci7Lf(document_0, view_);
						foreach (ElementId item in (from e in new FilteredElementCollector(document_0).OfClass(typeof(GenericForm)).WhereElementIsNotElementType()
							select e.Id).ToList())
						{
							try
							{
								document_0.Delete(item);
							}
							catch
							{
							}
						}
						FamilyManager familyManager = document_0.FamilyManager;
						EoGLEKY3VML(familyManager, "MB 1300x600");
						FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Mong", bool_0: false);
						FamilyParameter familyParameter = VRvL4Q3udjZ(familyManager, "B_Dam", bool_0: false);
						FamilyParameter familyParameter2 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
						FamilyParameter familyParameter3 = VRvL4Q3udjZ(familyManager, "H_Canh", bool_0: false);
						FamilyParameter familyParameter4 = VRvL4Q3udjZ(familyManager, "H_Vat", bool_0: false);
						FamilyParameter familyParameter5 = Mk4L46YUiyo(familyManager, "VatLieu_BeTong", bool_0: false);
						FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "H_Lot", bool_0: false);
						FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "B_LotChia", bool_0: false);
						FamilyParameter familyParameter6 = VRvL4Q3udjZ(familyManager, "B_Lot", bool_0: false);
						FamilyParameter familyParameter7 = Mk4L46YUiyo(familyManager, "VatLieu_BeTongLot", bool_0: false);
						double num = jtoken_0?.Value<double?>("B_Mong") ?? 1300.0;
						double num2 = jtoken_0?.Value<double?>("B_Dam") ?? 300.0;
						double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 600.0;
						double num4 = jtoken_0?.Value<double?>("H_Canh") ?? 200.0;
						double num5 = jtoken_0?.Value<double?>("H_Vat") ?? 150.0;
						double num6 = jtoken_0?.Value<double?>("H_Lot") ?? 100.0;
						double num7 = jtoken_0?.Value<double?>("B_LotChia") ?? 100.0;
						MscL4rABFWd(familyManager, familyParameter_, num * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter, num2 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter2, num3 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter3, num4 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter4, num5 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter_2, num6 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter_3, num7 * 0.0032808398950131233);
						if (familyParameter6 != null)
						{
							try
							{
								familyManager.SetFormula(familyParameter6, "B_Mong + 2 * B_LotChia");
							}
							catch
							{
							}
						}
						double num8 = 6.561679790026247;
						FamilyParameter familyParameter8 = familyManager.Parameters.Cast<FamilyParameter>().FirstOrDefault((FamilyParameter p) => p.Definition.Name.Equals("Length", StringComparison.OrdinalIgnoreCase));
						if (familyParameter8 != null && familyManager.CurrentType != null)
						{
							double? num9 = familyManager.CurrentType.AsDouble(familyParameter8);
							if (num9.HasValue && num9.Value > 0.0)
							{
								num8 = num9.Value;
							}
						}
						CurveArray curveArray = new CurveArray();
						curveArray.Append(Line.CreateBound(XYZ.Zero, new XYZ(num8, 0.0, 0.0)));
						if (!familySymbol.IsActive)
						{
							try
							{
								familySymbol.Activate();
							}
							catch
							{
							}
						}
						SweepProfile profile = document_0.Application.Create.NewFamilySymbolProfile(familySymbol);
						Sweep sweep = document_0.FamilyCreate.NewSweep(isSolid: true, curveArray, pathPlane, profile, 0, ProfilePlaneLocation.Start);
						if (familySymbol != null)
						{
							yCiL4fowWbi(familyManager, familySymbol, "B_Mong", familyParameter_);
							yCiL4fowWbi(familyManager, familySymbol, "B_Dam", familyParameter);
							yCiL4fowWbi(familyManager, familySymbol, "H_Dam", familyParameter2);
							yCiL4fowWbi(familyManager, familySymbol, "H_Canh", familyParameter3);
							yCiL4fowWbi(familyManager, familySymbol, "H_Vat", familyParameter4);
						}
						if (sweep != null && familyParameter5 != null)
						{
							Parameter parameter = ((Element)sweep).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
							if (parameter != null && familyManager.CanElementParameterBeAssociated(parameter))
							{
								try
								{
									familyManager.AssociateElementParameterToFamilyParameter(parameter, familyParameter5);
								}
								catch
								{
								}
							}
						}
						if (familySymbol2 != null)
						{
							if (!familySymbol2.IsActive)
							{
								try
								{
									familySymbol2.Activate();
								}
								catch
								{
								}
							}
							double num10 = num7 * 0.0032808398950131233;
							CurveArray curveArray2 = new CurveArray();
							curveArray2.Append(Line.CreateBound(new XYZ(0.0 - num10, 0.0, 0.0), new XYZ(num8 + num10, 0.0, 0.0)));
							SweepProfile profile2 = document_0.Application.Create.NewFamilySymbolProfile(familySymbol2);
							Sweep sweep2 = document_0.FamilyCreate.NewSweep(isSolid: true, curveArray2, pathPlane, profile2, 0, ProfilePlaneLocation.Start);
							yCiL4fowWbi(familyManager, familySymbol2, "B_Lot", familyParameter6);
							yCiL4fowWbi(familyManager, familySymbol2, "H_Dam", familyParameter2);
							yCiL4fowWbi(familyManager, familySymbol2, "H_Lot", familyParameter_2);
							if (sweep2 != null && familyParameter7 != null)
							{
								Parameter parameter2 = ((Element)sweep2).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
								if (parameter2 != null && familyManager.CanElementParameterBeAssociated(parameter2))
								{
									try
									{
										familyManager.AssociateElementParameterToFamilyParameter(parameter2, familyParameter7);
									}
									catch
									{
									}
								}
							}
						}
						GR2L4I4QqBb(familyManager, "MB 1300x600", 1300.0, 300.0, 600.0, 200.0, 150.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						GR2L4I4QqBb(familyManager, "MB 1500x700", 1500.0, 350.0, 700.0, 250.0, 200.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						GR2L4I4QqBb(familyManager, "MB 1800x800", 1800.0, 400.0, 800.0, 300.0, 200.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						transaction.Commit();
					}
					jobject_0["familyName"] = document_0.Title;
					jobject_0["profilePath"] = string_1;
					jobject_0["profileFamily"] = family.Name;
					jobject_0["status"] = "Da tao thanh cong Family Mong Bang 3D Parametric bang Nested Profile va Rang buoc Hinh hoc 100%!";
					jobject_0["parameters"] = new JArray { "B_Mong", "B_Dam", "H_Dam", "H_Canh", "H_Vat", "B_Lot", "H_Lot", "VatLieu_BeTong", "VatLieu_BeTongLot" };
					jobject_0["types"] = new JArray { "MB 1300x600", "MB 1500x700", "MB 1800x800" };
					return true;
				}
				string_0 = "Khong tim thay FamilySymbol trong Profile Family vua nap.";
				return false;
			}
			string_0 = "Khong the tao hoac nap Profile Family: " + string_2;
			return false;
		}
		throw new ArgumentNullException("hostFamilyDoc");
	}

	private static void yCiL4fowWbi(FamilyManager familyManager_0, Element element_0, string string_0, FamilyParameter familyParameter_0)
	{
		if (element_0 == null || familyParameter_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.LookupParameter(string_0);
			if (parameter != null && familyManager_0.CanElementParameterBeAssociated(parameter))
			{
				familyManager_0.AssociateElementParameterToFamilyParameter(parameter, familyParameter_0);
			}
		}
		catch
		{
		}
	}

	private static void GR2L4I4QqBb(FamilyManager familyManager_0, string string_0, double double_0, double double_1, double double_2, double double_3, double double_4, FamilyParameter familyParameter_0, FamilyParameter familyParameter_1, FamilyParameter familyParameter_2, FamilyParameter familyParameter_3, FamilyParameter familyParameter_4)
	{
		try
		{
			FamilyType familyType = null;
			foreach (FamilyType type in familyManager_0.Types)
			{
				if (type.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
				{
					familyType = type;
					break;
				}
			}
			if (familyType == null)
			{
				familyType = familyManager_0.NewType(string_0);
			}
			familyManager_0.CurrentType = familyType;
			MscL4rABFWd(familyManager_0, familyParameter_0, double_0 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_1, double_1 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_2, double_2 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_3, double_3 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_4, double_4 * 0.0032808398950131233);
		}
		catch
		{
		}
	}

	public static Family DisL4yDGKGT(Document document_0, JToken jtoken_0, out string string_0, out string string_1)
	{
		string_0 = string.Empty;
		string_1 = string.Empty;
		double num = jtoken_0?.Value<double?>("B_Mong") ?? 1200.0;
		double num2 = jtoken_0?.Value<double?>("B_Dam") ?? 300.0;
		double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 700.0;
		double num4 = jtoken_0?.Value<double?>("H_Canh") ?? 250.0;
		double num5 = jtoken_0?.Value<double?>("H_Vat") ?? 200.0;
		string dfOPGAyrc6O = "HT_Profile_MongBang_LechTam";
		string text = py5L4baZTki(document_0.Application);
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string_1 = "Khong tim thay file template 'Metric Profile.rft'.";
			return null;
		}
		Document document = null;
		try
		{
			document = document_0.Application.NewFamilyDocument(text);
			if (document == null)
			{
				string_1 = "Khong the khoi tao Profile Document tu template.";
				return null;
			}
			using (Transaction transaction = new Transaction(document, "Dung Profile Mong Bang Lech Tam Parametric"))
			{
				transaction.Start();
				View view = tUDLEqMDJfx(document);
				if (view == null)
				{
					throw new InvalidOperationException("Khong tim thay View hop le trong Profile template.");
				}
				FamilyManager familyManager = document.FamilyManager;
				EoGLEKY3VML(familyManager, "Standard");
				FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Mong", bool_0: false);
				FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "B_Dam", bool_0: false);
				FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
				FamilyParameter familyParameter_4 = VRvL4Q3udjZ(familyManager, "H_Canh", bool_0: false);
				FamilyParameter familyParameter_5 = VRvL4Q3udjZ(familyManager, "H_Vat", bool_0: false);
				MscL4rABFWd(familyManager, familyParameter_, num * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_2, num2 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_3, num3 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_4, num4 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_5, num5 * 0.0032808398950131233);
				List<ReferencePlane> source = new FilteredElementCollector(document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
				ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.X) > 0.8;
				});
				ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Reference Level", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.Y) > 0.8;
				});
				if (referencePlane == null)
				{
					referencePlane = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisY, "RP_Center");
					try
					{
						referencePlane.Pinned = true;
					}
					catch
					{
					}
				}
				if (referencePlane2 == null)
				{
					referencePlane2 = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisX, "RP_Top");
					try
					{
						referencePlane2.Pinned = true;
					}
					catch
					{
					}
				}
				double num6 = num2 * 0.5 * 0.0032808398950131233;
				double num7 = num * 0.0032808398950131233;
				double num8 = num3 * 0.0032808398950131233;
				double num9 = num4 * 0.0032808398950131233;
				double num10 = num5 * 0.0032808398950131233;
				double x = 0.0 - num6;
				double x2 = num6;
				double num11 = 0.0 - num6 + num7;
				double num12 = 0.0 - num8;
				double y = 0.0 - (num8 - num9);
				double y2 = 0.0 - (num8 - num9 - num10);
				ReferencePlane referencePlane_ = feiL4vCZXcT(document, view, new XYZ(x, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Left");
				ReferencePlane referencePlane3 = feiL4vCZXcT(document, view, new XYZ(x2, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Right");
				ReferencePlane referencePlane4 = feiL4vCZXcT(document, view, new XYZ(num11, 0.0, 0.0), XYZ.BasisY, "RP_Mong_Right");
				ReferencePlane referencePlane5 = feiL4vCZXcT(document, view, new XYZ(0.0, num12, 0.0), XYZ.BasisX, "RP_Bottom");
				ReferencePlane referencePlane6 = feiL4vCZXcT(document, view, new XYZ(0.0, y, 0.0), XYZ.BasisX, "RP_CanhTop");
				ReferencePlane referencePlane_2 = feiL4vCZXcT(document, view, new XYZ(0.0, y2, 0.0), XYZ.BasisX, "RP_VatTop");
				document.Regenerate();
				jUIL4BPG6wO(document, view, referencePlane_, referencePlane, referencePlane3, 0.4);
				m1OL4G5gXty(document, view, referencePlane_, referencePlane3, 0.8, familyParameter_2);
				m1OL4G5gXty(document, view, referencePlane_, referencePlane4, num12 - 0.8, familyParameter_);
				iwiL4hiZL4g(document, view, referencePlane2, referencePlane5, num11 + 0.8, familyParameter_3);
				iwiL4hiZL4g(document, view, referencePlane5, referencePlane6, num11 + 0.4, familyParameter_4);
				iwiL4hiZL4g(document, view, referencePlane6, referencePlane_2, num11 + 0.4, familyParameter_5);
				document.Regenerate();
				XYZ xYZ = new XYZ(x, 0.0, 0.0);
				XYZ xYZ2 = new XYZ(x2, 0.0, 0.0);
				XYZ xYZ3 = new XYZ(x2, y2, 0.0);
				XYZ xYZ4 = new XYZ(num11, y, 0.0);
				XYZ xYZ5 = new XYZ(num11, num12, 0.0);
				XYZ xYZ6 = new XYZ(x, num12, 0.0);
				DetailCurve curveElement_ = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ, xYZ2));
				DetailCurve curveElement_2 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ2, xYZ3));
				document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ3, xYZ4));
				DetailCurve curveElement_3 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ4, xYZ5));
				DetailCurve curveElement_4 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ5, xYZ6));
				DetailCurve curveElement_5 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ6, xYZ));
				document.Regenerate();
				M9OL4wQ6IZQ(document, view, curveElement_, referencePlane2);
				M9OL4wQ6IZQ(document, view, curveElement_2, referencePlane3);
				M9OL4wQ6IZQ(document, view, curveElement_3, referencePlane4);
				M9OL4wQ6IZQ(document, view, curveElement_4, referencePlane5);
				M9OL4wQ6IZQ(document, view, curveElement_5, referencePlane_);
				transaction.Commit();
			}
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Profiles");
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			string_0 = Path.Combine(text2, dfOPGAyrc6O + ".rfa");
			document.SaveAs(string_0, new SaveAsOptions
			{
				OverwriteExistingFile = true
			});
			document.Close(saveModified: false);
			Family family = null;
			using (Transaction transaction2 = new Transaction(document_0, "Load Eccentric Profile Family"))
			{
				transaction2.Start();
				try
				{
					document_0.LoadFamily(string_0, new ColumnOverwriteFamilyLoadOptions(), out family);
				}
				catch (Exception ex)
				{
					string_1 = "Loi khi Load Eccentric Profile vao Host Doc: " + ex.Message;
				}
				if (family == null)
				{
					family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(dfOPGAyrc6O, StringComparison.OrdinalIgnoreCase));
				}
				if (family != null)
				{
					foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
					{
						if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
						{
							try
							{
								familySymbol.Activate();
							}
							catch
							{
							}
						}
					}
				}
				transaction2.Commit();
			}
			if (family == null)
			{
				if (string.IsNullOrEmpty(string_1))
				{
					string_1 = "Da luu file Profile tai '" + string_0 + "' nhung khong the Load vao Host Family Document.";
				}
				return null;
			}
			return family;
		}
		catch (Exception ex2)
		{
			if (document != null)
			{
				try
				{
					document.Close(saveModified: false);
				}
				catch
				{
				}
			}
			string_1 = "Loi tao Profile Mong Bang Lech Tam: " + ex2.Message;
			return null;
		}
	}

	public static Family UefL4ScH20l(Document document_0, JToken jtoken_0, out string string_0, out string string_1)
	{
		string_0 = string.Empty;
		string_1 = string.Empty;
		double num = jtoken_0?.Value<double?>("B_Mong") ?? 1200.0;
		double num2 = jtoken_0?.Value<double?>("B_Dam") ?? 300.0;
		double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 700.0;
		double num4 = jtoken_0?.Value<double?>("H_Lot") ?? 100.0;
		double num5 = jtoken_0?.Value<double?>("B_LotChia_Trong") ?? 100.0;
		double valueOrDefault = (jtoken_0?.Value<double?>("B_LotChia_Ngoai")).GetValueOrDefault();
		double num6 = jtoken_0?.Value<double?>("B_Lot") ?? (num + num5 + valueOrDefault);
		string Pj9PGY7PLCW = "HT_Profile_BeTongLot_LechTam";
		string text = py5L4baZTki(document_0.Application);
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string_1 = "Khong tim thay file template 'Metric Profile.rft'.";
			return null;
		}
		Document document = null;
		try
		{
			document = document_0.Application.NewFamilyDocument(text);
			if (document != null)
			{
				using (Transaction transaction = new Transaction(document, "Dung Profile Be Tong Lot Lech Tam Parametric"))
				{
					transaction.Start();
					View view = tUDLEqMDJfx(document);
					if (view == null)
					{
						throw new InvalidOperationException("Khong tim thay View hop le trong Profile template.");
					}
					FamilyManager familyManager = document.FamilyManager;
					EoGLEKY3VML(familyManager, "Standard");
					FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Lot", bool_0: false);
					FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "B_Dam", bool_0: false);
					FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
					FamilyParameter familyParameter_4 = VRvL4Q3udjZ(familyManager, "H_Lot", bool_0: false);
					MscL4rABFWd(familyManager, familyParameter_, num6 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_2, num2 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_3, num3 * 0.0032808398950131233);
					MscL4rABFWd(familyManager, familyParameter_4, num4 * 0.0032808398950131233);
					List<ReferencePlane> source = new FilteredElementCollector(document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
					ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
					{
						if (p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
						return p.Pinned && Math.Abs(p.Normal.X) > 0.8;
					});
					ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
					{
						if (p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Reference Level", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
						return p.Pinned && Math.Abs(p.Normal.Y) > 0.8;
					});
					if (referencePlane == null)
					{
						referencePlane = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisY, "RP_Center");
						try
						{
							referencePlane.Pinned = true;
						}
						catch
						{
						}
					}
					if (referencePlane2 == null)
					{
						referencePlane2 = feiL4vCZXcT(document, view, XYZ.Zero, XYZ.BasisX, "RP_Top");
						try
						{
							referencePlane2.Pinned = true;
						}
						catch
						{
						}
					}
					double num7 = num2 * 0.5 * 0.0032808398950131233;
					double num8 = num6 * 0.0032808398950131233;
					double num9 = num3 * 0.0032808398950131233;
					double num10 = num4 * 0.0032808398950131233;
					double x = 0.0 - num7;
					double x2 = num7;
					double num11 = 0.0 - num7 + num8;
					double y = 0.0 - num9;
					double num12 = 0.0 - (num9 + num10);
					ReferencePlane referencePlane_ = feiL4vCZXcT(document, view, new XYZ(x, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Left");
					ReferencePlane referencePlane3 = feiL4vCZXcT(document, view, new XYZ(x2, 0.0, 0.0), XYZ.BasisY, "RP_Dam_Right");
					ReferencePlane referencePlane4 = feiL4vCZXcT(document, view, new XYZ(num11, 0.0, 0.0), XYZ.BasisY, "RP_Lot_Right");
					ReferencePlane referencePlane5 = feiL4vCZXcT(document, view, new XYZ(0.0, y, 0.0), XYZ.BasisX, "RP_Lot_Top");
					ReferencePlane referencePlane6 = feiL4vCZXcT(document, view, new XYZ(0.0, num12, 0.0), XYZ.BasisX, "RP_Lot_Bottom");
					document.Regenerate();
					jUIL4BPG6wO(document, view, referencePlane_, referencePlane, referencePlane3, 0.4);
					m1OL4G5gXty(document, view, referencePlane_, referencePlane3, 0.8, familyParameter_2);
					m1OL4G5gXty(document, view, referencePlane_, referencePlane4, num12 - 0.8, familyParameter_);
					iwiL4hiZL4g(document, view, referencePlane2, referencePlane5, num11 + 0.8, familyParameter_3);
					iwiL4hiZL4g(document, view, referencePlane5, referencePlane6, num11 + 0.4, familyParameter_4);
					document.Regenerate();
					XYZ xYZ = new XYZ(x, y, 0.0);
					XYZ xYZ2 = new XYZ(num11, y, 0.0);
					XYZ xYZ3 = new XYZ(num11, num12, 0.0);
					XYZ xYZ4 = new XYZ(x, num12, 0.0);
					DetailCurve curveElement_ = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ, xYZ2));
					DetailCurve curveElement_2 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ2, xYZ3));
					DetailCurve curveElement_3 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ3, xYZ4));
					DetailCurve curveElement_4 = document.FamilyCreate.NewDetailCurve(view, Line.CreateBound(xYZ4, xYZ));
					document.Regenerate();
					M9OL4wQ6IZQ(document, view, curveElement_, referencePlane5);
					M9OL4wQ6IZQ(document, view, curveElement_2, referencePlane4);
					M9OL4wQ6IZQ(document, view, curveElement_3, referencePlane6);
					M9OL4wQ6IZQ(document, view, curveElement_4, referencePlane_);
					transaction.Commit();
				}
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Profiles");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				string_0 = Path.Combine(text2, Pj9PGY7PLCW + ".rfa");
				document.SaveAs(string_0, new SaveAsOptions
				{
					OverwriteExistingFile = true
				});
				document.Close(saveModified: false);
				Family family = null;
				using (Transaction transaction2 = new Transaction(document_0, "Load Eccentric Lean Concrete Profile"))
				{
					transaction2.Start();
					try
					{
						document_0.LoadFamily(string_0, new ColumnOverwriteFamilyLoadOptions(), out family);
					}
					catch (Exception ex)
					{
						string_1 = "Loi khi Load Eccentric Lean Concrete Profile vao Host Doc: " + ex.Message;
					}
					if (family == null)
					{
						family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(Pj9PGY7PLCW, StringComparison.OrdinalIgnoreCase));
					}
					if (family != null)
					{
						foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
						{
							if (document_0.GetElement(familySymbolId) is FamilySymbol { IsActive: false } familySymbol)
							{
								try
								{
									familySymbol.Activate();
								}
								catch
								{
								}
							}
						}
					}
					transaction2.Commit();
				}
				if (family != null)
				{
					return family;
				}
				if (string.IsNullOrEmpty(string_1))
				{
					string_1 = "Da luu file Profile tai '" + string_0 + "' nhung khong the Load vao Host Family Document.";
				}
				return null;
			}
			string_1 = "Khong the khoi tao Profile Document tu template.";
			return null;
		}
		catch (Exception ex2)
		{
			if (document != null)
			{
				try
				{
					document.Close(saveModified: false);
				}
				catch
				{
				}
			}
			string_1 = "Loi tao Profile Be Tong Lot Lech Tam: " + ex2.Message;
			return null;
		}
	}

	public static bool DFML4WfvIXL(Document document_0, JToken jtoken_0, out JObject jobject_0, out string string_0)
	{
		if (document_0 != null)
		{
			jobject_0 = new JObject();
			string_0 = string.Empty;
			if (!document_0.IsFamilyDocument)
			{
				string_0 = "Tai lieu hien tai khong phai la Family Document (.rfa / .rft).";
				return false;
			}
			Family family = DisL4yDGKGT(document_0, jtoken_0, out var string_1, out var string_2);
			if (family != null)
			{
				FamilySymbol familySymbol = null;
				foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
				{
					familySymbol = document_0.GetElement(familySymbolId) as FamilySymbol;
					if (familySymbol != null)
					{
						break;
					}
				}
				if (familySymbol != null)
				{
					Family family2 = UefL4ScH20l(document_0, jtoken_0, out var _, out var _);
					FamilySymbol familySymbol2 = null;
					if (family2 != null)
					{
						foreach (ElementId familySymbolId2 in family2.GetFamilySymbolIds())
						{
							familySymbol2 = document_0.GetElement(familySymbolId2) as FamilySymbol;
							if (familySymbol2 != null)
							{
								break;
							}
						}
					}
					using (Transaction transaction = new Transaction(document_0, "Xay dung Family Mong Bang Lech Tam 3D Parametric"))
					{
						transaction.Start();
						View view = tUDLEqMDJfx(document_0);
						SketchPlane pathPlane = oQjLEgci7Lf(document_0, view);
						foreach (ElementId item in (from e in new FilteredElementCollector(document_0).OfClass(typeof(GenericForm)).WhereElementIsNotElementType()
							select e.Id).ToList())
						{
							try
							{
								document_0.Delete(item);
							}
							catch
							{
							}
						}
						FamilyManager familyManager = document_0.FamilyManager;
						EoGLEKY3VML(familyManager, "MBLT 1200x700");
						FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "B_Mong", bool_0: false);
						FamilyParameter familyParameter = VRvL4Q3udjZ(familyManager, "B_Dam", bool_0: false);
						FamilyParameter familyParameter2 = VRvL4Q3udjZ(familyManager, "H_Dam", bool_0: false);
						FamilyParameter familyParameter3 = VRvL4Q3udjZ(familyManager, "H_Canh", bool_0: false);
						FamilyParameter familyParameter4 = VRvL4Q3udjZ(familyManager, "H_Vat", bool_0: false);
						FamilyParameter familyParameter5 = Mk4L46YUiyo(familyManager, "VatLieu_BeTong", bool_0: false);
						FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "H_Lot", bool_0: false);
						FamilyParameter familyParameter_3 = VRvL4Q3udjZ(familyManager, "B_LotChia_Trong", bool_0: false);
						FamilyParameter familyParameter_4 = VRvL4Q3udjZ(familyManager, "B_LotChia_Ngoai", bool_0: false);
						FamilyParameter familyParameter6 = VRvL4Q3udjZ(familyManager, "B_Lot", bool_0: false);
						FamilyParameter familyParameter7 = Mk4L46YUiyo(familyManager, "VatLieu_BeTongLot", bool_0: false);
						double num = jtoken_0?.Value<double?>("B_Mong") ?? 1200.0;
						double num2 = jtoken_0?.Value<double?>("B_Dam") ?? 300.0;
						double num3 = jtoken_0?.Value<double?>("H_Dam") ?? 700.0;
						double num4 = jtoken_0?.Value<double?>("H_Canh") ?? 250.0;
						double num5 = jtoken_0?.Value<double?>("H_Vat") ?? 200.0;
						double num6 = jtoken_0?.Value<double?>("H_Lot") ?? 100.0;
						double num7 = jtoken_0?.Value<double?>("B_LotChia_Trong") ?? 100.0;
						double valueOrDefault = (jtoken_0?.Value<double?>("B_LotChia_Ngoai")).GetValueOrDefault();
						MscL4rABFWd(familyManager, familyParameter_, num * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter, num2 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter2, num3 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter3, num4 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter4, num5 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter_2, num6 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter_3, num7 * 0.0032808398950131233);
						MscL4rABFWd(familyManager, familyParameter_4, valueOrDefault * 0.0032808398950131233);
						if (familyParameter6 != null)
						{
							try
							{
								familyManager.SetFormula(familyParameter6, "B_Mong + B_LotChia_Trong + B_LotChia_Ngoai");
							}
							catch
							{
							}
						}
						double num8 = 6.561679790026247;
						FamilyParameter familyParameter8 = familyManager.Parameters.Cast<FamilyParameter>().FirstOrDefault((FamilyParameter p) => p.Definition.Name.Equals("Length", StringComparison.OrdinalIgnoreCase));
						if (familyParameter8 != null && familyManager.CurrentType != null)
						{
							double? num9 = familyManager.CurrentType.AsDouble(familyParameter8);
							if (num9.HasValue && num9.Value > 0.0)
							{
								num8 = num9.Value;
							}
						}
						CurveArray curveArray = new CurveArray();
						curveArray.Append(Line.CreateBound(XYZ.Zero, new XYZ(num8, 0.0, 0.0)));
						if (!familySymbol.IsActive)
						{
							try
							{
								familySymbol.Activate();
							}
							catch
							{
							}
						}
						SweepProfile profile = document_0.Application.Create.NewFamilySymbolProfile(familySymbol);
						Sweep sweep = document_0.FamilyCreate.NewSweep(isSolid: true, curveArray, pathPlane, profile, 0, ProfilePlaneLocation.Start);
						if (familySymbol != null)
						{
							yCiL4fowWbi(familyManager, familySymbol, "B_Mong", familyParameter_);
							yCiL4fowWbi(familyManager, familySymbol, "B_Dam", familyParameter);
							yCiL4fowWbi(familyManager, familySymbol, "H_Dam", familyParameter2);
							yCiL4fowWbi(familyManager, familySymbol, "H_Canh", familyParameter3);
							yCiL4fowWbi(familyManager, familySymbol, "H_Vat", familyParameter4);
						}
						if (sweep != null && familyParameter5 != null)
						{
							Parameter parameter = ((Element)sweep).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
							if (parameter != null && familyManager.CanElementParameterBeAssociated(parameter))
							{
								try
								{
									familyManager.AssociateElementParameterToFamilyParameter(parameter, familyParameter5);
								}
								catch
								{
								}
							}
						}
						if (familySymbol2 != null)
						{
							if (!familySymbol2.IsActive)
							{
								try
								{
									familySymbol2.Activate();
								}
								catch
								{
								}
							}
							double num10 = num7 * 0.0032808398950131233;
							CurveArray curveArray2 = new CurveArray();
							curveArray2.Append(Line.CreateBound(new XYZ(0.0 - num10, 0.0, 0.0), new XYZ(num8 + num10, 0.0, 0.0)));
							SweepProfile profile2 = document_0.Application.Create.NewFamilySymbolProfile(familySymbol2);
							Sweep sweep2 = document_0.FamilyCreate.NewSweep(isSolid: true, curveArray2, pathPlane, profile2, 0, ProfilePlaneLocation.Start);
							yCiL4fowWbi(familyManager, familySymbol2, "B_Dam", familyParameter);
							yCiL4fowWbi(familyManager, familySymbol2, "B_Lot", familyParameter6);
							yCiL4fowWbi(familyManager, familySymbol2, "H_Dam", familyParameter2);
							yCiL4fowWbi(familyManager, familySymbol2, "H_Lot", familyParameter_2);
							if (sweep2 != null && familyParameter7 != null)
							{
								Parameter parameter2 = ((Element)sweep2).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
								if (parameter2 != null && familyManager.CanElementParameterBeAssociated(parameter2))
								{
									try
									{
										familyManager.AssociateElementParameterToFamilyParameter(parameter2, familyParameter7);
									}
									catch
									{
									}
								}
							}
						}
						try
						{
							document_0.FamilyCreate.NewControl(ControlShape.DoubleHorizontalArrow, view, new XYZ(num8 * 0.5, 0.0, 0.0));
						}
						catch
						{
						}
						GR2L4I4QqBb(familyManager, "MBLT 1000x600", 1000.0, 300.0, 600.0, 200.0, 150.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						GR2L4I4QqBb(familyManager, "MBLT 1200x700", 1200.0, 300.0, 700.0, 250.0, 200.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						GR2L4I4QqBb(familyManager, "MBLT 1400x800", 1400.0, 350.0, 800.0, 300.0, 200.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4);
						transaction.Commit();
					}
					jobject_0["familyName"] = document_0.Title;
					jobject_0["profilePath"] = string_1;
					jobject_0["profileFamily"] = family.Name;
					jobject_0["status"] = "Da tao thanh cong Family Mong Bang Lech Tam 3D Parametric (Mong Bien) bang Nested Profile va Rang buoc Hinh hoc 100%!";
					jobject_0["parameters"] = new JArray
					{
						"B_Mong", "B_Dam", "H_Dam", "H_Canh", "H_Vat", "B_Lot", "H_Lot", "B_LotChia_Trong", "B_LotChia_Ngoai", "VatLieu_BeTong",
						"VatLieu_BeTongLot"
					};
					jobject_0["types"] = new JArray { "MBLT 1000x600", "MBLT 1200x700", "MBLT 1400x800" };
					return true;
				}
				string_0 = "Khong tim thay FamilySymbol trong Profile Mong Bang Lech Tam vua nap.";
				return false;
			}
			string_0 = "Khong the tao hoac nap Profile Mong Bang Lech Tam: " + string_2;
			return false;
		}
		throw new ArgumentNullException("hostFamilyDoc");
	}

	private static FamilyParameter sZ1L48RwrFh(FamilyManager familyManager_0, string string_0, bool bool_0)
	{
		foreach (FamilyParameter parameter in familyManager_0.Parameters)
		{
			if (parameter.Definition.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
			{
				return parameter;
			}
		}
		try
		{
			return familyManager_0.AddParameter(string_0, GroupTypeId.Visibility, SpecTypeId.Boolean.YesNo, bool_0);
		}
		catch
		{
			return null;
		}
	}

	private static void F9kL45JGSBw(Document document_0, View view_0, ReferencePlane referencePlane_0, CurveElement curveElement_0)
	{
		if (referencePlane_0 == null || curveElement_0 == null)
		{
			return;
		}
		try
		{
			Reference reference = referencePlane_0.GetReference();
			Reference reference2 = curveElement_0.GeometryCurve?.Reference;
			if (reference != null && reference2 != null)
			{
				document_0.FamilyCreate.NewAlignment(view_0, reference, reference2);
			}
		}
		catch
		{
		}
	}

	private static Extrusion Pq9L4uOtLek(Document document_0, View view_0, SketchPlane sketchPlane_0, FamilyManager familyManager_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, FamilyParameter familyParameter_0, FamilyParameter familyParameter_1, FamilyParameter familyParameter_2, FamilyParameter familyParameter_3, ReferencePlane referencePlane_0, ReferencePlane referencePlane_1, ReferencePlane referencePlane_2, ReferencePlane referencePlane_3)
	{
		try
		{
			if (sketchPlane_0 == null)
			{
				sketchPlane_0 = oQjLEgci7Lf(document_0, view_0);
			}
			double num = double_0 * 0.0032808398950131233;
			double num2 = double_1 * 0.0032808398950131233;
			double num3 = double_2 * 0.0032808398950131233;
			double num4 = double_3 * 0.0032808398950131233;
			double value = double_4 * 0.0032808398950131233;
			double end = double_5 * 0.0032808398950131233;
			CurveArrArray curveArrArray = new CurveArrArray();
			CurveArray curveArray = new CurveArray();
			curveArray.Append(Line.CreateBound(new XYZ(num, num2, 0.0), new XYZ(num3, num2, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(num3, num2, 0.0), new XYZ(num3, num4, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(num3, num4, 0.0), new XYZ(num, num4, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(num, num4, 0.0), new XYZ(num, num2, 0.0)));
			curveArrArray.Append(curveArray);
			Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray, sketchPlane_0, end);
			if (extrusion == null)
			{
				return null;
			}
			Parameter parameter = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_START_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(value);
			}
			if (familyParameter_0 != null && parameter != null && familyManager_0.CanElementParameterBeAssociated(parameter))
			{
				try
				{
					familyManager_0.AssociateElementParameterToFamilyParameter(parameter, familyParameter_0);
				}
				catch
				{
				}
			}
			Parameter parameter2 = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_END_PARAM);
			if (familyParameter_1 != null && parameter2 != null && familyManager_0.CanElementParameterBeAssociated(parameter2))
			{
				try
				{
					familyManager_0.AssociateElementParameterToFamilyParameter(parameter2, familyParameter_1);
				}
				catch
				{
				}
			}
			if (familyParameter_2 != null)
			{
				Parameter parameter3 = ((Element)extrusion).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter3 != null && familyManager_0.CanElementParameterBeAssociated(parameter3))
				{
					try
					{
						familyManager_0.AssociateElementParameterToFamilyParameter(parameter3, familyParameter_2);
					}
					catch
					{
					}
				}
			}
			if (familyParameter_3 != null)
			{
				uypL4Pxugj6(familyManager_0, extrusion, familyParameter_3);
			}
			if (extrusion.Sketch != null && extrusion.Sketch.Id != ElementId.InvalidElementId && view_0 != null && !(view_0 is View3D))
			{
				try
				{
					document_0.Regenerate();
					foreach (CurveElement item in new FilteredElementCollector(document_0, extrusion.Sketch.Id).OfClass(typeof(CurveElement)).Cast<CurveElement>().ToList())
					{
						Line line = item.GeometryCurve as Line;
						if (line == null)
						{
							continue;
						}
						XYZ xYZ = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
						if (referencePlane_0 == null || Math.Abs(xYZ.X - num) >= 0.01 || !(Math.Abs(line.Direction.Y) > 0.8))
						{
							if (referencePlane_1 == null || Math.Abs(xYZ.X - num3) >= 0.01 || !(Math.Abs(line.Direction.Y) > 0.8))
							{
								if (referencePlane_2 == null || Math.Abs(xYZ.Y - num2) >= 0.01 || !(Math.Abs(line.Direction.X) > 0.8))
								{
									if (referencePlane_3 != null && Math.Abs(xYZ.Y - num4) < 0.01 && Math.Abs(line.Direction.X) > 0.8)
									{
										F9kL45JGSBw(document_0, view_0, referencePlane_3, item);
									}
								}
								else
								{
									F9kL45JGSBw(document_0, view_0, referencePlane_2, item);
								}
							}
							else
							{
								F9kL45JGSBw(document_0, view_0, referencePlane_1, item);
							}
						}
						else
						{
							F9kL45JGSBw(document_0, view_0, referencePlane_0, item);
						}
					}
				}
				catch
				{
				}
			}
			return extrusion;
		}
		catch
		{
			return null;
		}
	}

	public static bool knHL41CWu6a(Document document_0, JToken jtoken_0, out JObject jobject_0, out string string_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("hostFamilyDoc");
		}
		jobject_0 = new JObject();
		string_0 = string.Empty;
		if (document_0.IsFamilyDocument)
		{
			using (Transaction transaction = new Transaction(document_0, "Xay dung Family Tu Ao 3D Parametric"))
			{
				transaction.Start();
				View view = tUDLEqMDJfx(document_0);
				SketchPlane sketchPlane_ = oQjLEgci7Lf(document_0, view);
				try
				{
					Category category = Category.GetCategory(document_0, BuiltInCategory.OST_Casework);
					if (category != null && document_0.OwnerFamily != null)
					{
						document_0.OwnerFamily.FamilyCategory = category;
					}
				}
				catch
				{
				}
				K70LEu9GENn(document_0);
				FamilyManager familyManager = document_0.FamilyManager;
				EoGLEKY3VML(familyManager, "Tu Ao 2000x2000 (Canh Dong)");
				FamilyParameter familyParameter = VRvL4Q3udjZ(familyManager, "W_Tong", bool_0: false);
				FamilyParameter familyParameter2 = VRvL4Q3udjZ(familyManager, "H_Tong", bool_0: false);
				FamilyParameter familyParameter3 = VRvL4Q3udjZ(familyManager, "D_Tong", bool_0: false);
				FamilyParameter familyParameter4 = VRvL4Q3udjZ(familyManager, "H_ChanTu", bool_0: false);
				FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "Do_Day_Van", bool_0: false);
				FamilyParameter familyParameter5 = VRvL4Q3udjZ(familyManager, "W_KhoangGiua", bool_0: false);
				FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "H_NganKeo", bool_0: false);
				FamilyParameter familyParameter_3 = sZ1L48RwrFh(familyManager, "HienThi_CanhTu", bool_0: false);
				FamilyParameter familyParameter_4 = Mk4L46YUiyo(familyManager, "VatLieu_ThungTu", bool_0: false);
				FamilyParameter familyParameter_5 = Mk4L46YUiyo(familyManager, "VatLieu_CanhTu", bool_0: false);
				FamilyParameter familyParameter_6 = Mk4L46YUiyo(familyManager, "VatLieu_PhuKien", bool_0: false);
				double num = jtoken_0?.Value<double?>("W_Tong") ?? 2000.0;
				double num2 = jtoken_0?.Value<double?>("H_Tong") ?? 2000.0;
				double num3 = jtoken_0?.Value<double?>("D_Tong") ?? 600.0;
				double num4 = jtoken_0?.Value<double?>("H_ChanTu") ?? 68.0;
				double num5 = jtoken_0?.Value<double?>("Do_Day_Van") ?? 18.0;
				double num6 = jtoken_0?.Value<double?>("W_KhoangGiua") ?? 400.0;
				double num7 = jtoken_0?.Value<double?>("H_NganKeo") ?? 378.0;
				MscL4rABFWd(familyManager, familyParameter, num * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter2, num2 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter3, num3 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter4, num4 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_, num5 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter5, num6 * 0.0032808398950131233);
				MscL4rABFWd(familyManager, familyParameter_2, num7 * 0.0032808398950131233);
				List<ReferencePlane> source = new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
				ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.X) > 0.8;
				});
				ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
				{
					if (p.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return p.Pinned && Math.Abs(p.Normal.Y) > 0.8;
				});
				if (referencePlane == null)
				{
					referencePlane = feiL4vCZXcT(document_0, view, XYZ.Zero, XYZ.BasisY, "RP_Center_LR");
					try
					{
						referencePlane.Pinned = true;
					}
					catch
					{
					}
				}
				if (referencePlane2 == null)
				{
					referencePlane2 = feiL4vCZXcT(document_0, view, XYZ.Zero, XYZ.BasisX, "RP_Center_FB");
					try
					{
						referencePlane2.Pinned = true;
					}
					catch
					{
					}
				}
				double num8 = num * 0.5 * 0.0032808398950131233;
				double num9 = num3 * 0.0032808398950131233;
				double num10 = num6 * 0.5 * 0.0032808398950131233;
				ReferencePlane referencePlane3 = feiL4vCZXcT(document_0, view, new XYZ(0.0 - num8, 0.0, 0.0), XYZ.BasisY, "RP_Trai");
				ReferencePlane referencePlane4 = feiL4vCZXcT(document_0, view, new XYZ(num8, 0.0, 0.0), XYZ.BasisY, "RP_Phai");
				ReferencePlane referencePlane5 = feiL4vCZXcT(document_0, view, XYZ.Zero, XYZ.BasisX, "RP_Hau");
				ReferencePlane referencePlane6 = feiL4vCZXcT(document_0, view, new XYZ(0.0, num9, 0.0), XYZ.BasisX, "RP_Truoc");
				ReferencePlane referencePlane7 = feiL4vCZXcT(document_0, view, new XYZ(0.0 - num10, 0.0, 0.0), XYZ.BasisY, "RP_Vach_1");
				ReferencePlane referencePlane8 = feiL4vCZXcT(document_0, view, new XYZ(num10, 0.0, 0.0), XYZ.BasisY, "RP_Vach_2");
				document_0.Regenerate();
				try
				{
					if (referencePlane3 != null && referencePlane4 != null && referencePlane != null && view != null && !(view is View3D))
					{
						ReferenceArray referenceArray = new ReferenceArray();
						referenceArray.Append(referencePlane3.GetReference());
						referenceArray.Append(referencePlane.GetReference());
						referenceArray.Append(referencePlane4.GetReference());
						Line line = Line.CreateBound(new XYZ(0.0 - num8, num9 + 0.35, 0.0), new XYZ(num8, num9 + 0.35, 0.0));
						Dimension dimension = document_0.FamilyCreate.NewDimension(view, line, referenceArray);
						if (dimension != null)
						{
							dimension.AreSegmentsEqual = true;
						}
						ReferenceArray referenceArray2 = new ReferenceArray();
						referenceArray2.Append(referencePlane3.GetReference());
						referenceArray2.Append(referencePlane4.GetReference());
						Line line2 = Line.CreateBound(new XYZ(0.0 - num8, num9 + 0.7, 0.0), new XYZ(num8, num9 + 0.7, 0.0));
						Dimension dimension2 = document_0.FamilyCreate.NewDimension(view, line2, referenceArray2);
						if (dimension2 != null && familyParameter != null)
						{
							dimension2.FamilyLabel = familyParameter;
						}
					}
				}
				catch
				{
				}
				try
				{
					if (referencePlane5 != null && referencePlane6 != null && view != null && !(view is View3D))
					{
						ReferenceArray referenceArray3 = new ReferenceArray();
						referenceArray3.Append(referencePlane5.GetReference());
						referenceArray3.Append(referencePlane6.GetReference());
						Line line3 = Line.CreateBound(new XYZ(num8 + 0.35, 0.0, 0.0), new XYZ(num8 + 0.35, num9, 0.0));
						Dimension dimension3 = document_0.FamilyCreate.NewDimension(view, line3, referenceArray3);
						if (dimension3 != null && familyParameter3 != null)
						{
							dimension3.FamilyLabel = familyParameter3;
						}
					}
				}
				catch
				{
				}
				try
				{
					if (referencePlane7 != null && referencePlane8 != null && referencePlane != null && view != null && !(view is View3D))
					{
						ReferenceArray referenceArray4 = new ReferenceArray();
						referenceArray4.Append(referencePlane7.GetReference());
						referenceArray4.Append(referencePlane.GetReference());
						referenceArray4.Append(referencePlane8.GetReference());
						Line line4 = Line.CreateBound(new XYZ(0.0 - num10, num9 + 1.05, 0.0), new XYZ(num10, num9 + 1.05, 0.0));
						Dimension dimension4 = document_0.FamilyCreate.NewDimension(view, line4, referenceArray4);
						if (dimension4 != null)
						{
							dimension4.AreSegmentsEqual = true;
						}
						ReferenceArray referenceArray5 = new ReferenceArray();
						referenceArray5.Append(referencePlane7.GetReference());
						referenceArray5.Append(referencePlane8.GetReference());
						Line line5 = Line.CreateBound(new XYZ(0.0 - num10, num9 + 1.4, 0.0), new XYZ(num10, num9 + 1.4, 0.0));
						Dimension dimension5 = document_0.FamilyCreate.NewDimension(view, line5, referenceArray5);
						if (dimension5 != null && familyParameter5 != null)
						{
							dimension5.FamilyLabel = familyParameter5;
						}
					}
				}
				catch
				{
				}
				document_0.Regenerate();
				double num11 = num * 0.5;
				double num12 = num6 * 0.5;
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11, 0.0, 0.0 - num11 + num5, num3, num4, num2, familyParameter4, familyParameter2, familyParameter_4, null, referencePlane3, null, referencePlane5, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num11 - num5, 0.0, num11, num3, num4, num2, familyParameter4, familyParameter2, familyParameter_4, null, null, referencePlane4, referencePlane5, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, 0.0, num11 - num5, num3, num2 - num5, num2, null, familyParameter2, familyParameter_4, null, referencePlane3, referencePlane4, referencePlane5, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, 0.0, num11 - num5, num3, num4, num4 + num5, familyParameter4, null, familyParameter_4, null, referencePlane3, referencePlane4, referencePlane5, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, 0.0, num11 - num5, 9.0, num4 + num5, num2 - num5, null, null, familyParameter_4, null, referencePlane3, referencePlane4, referencePlane5, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + 20.0, 20.0, num11 - 20.0, num3 - 20.0, 0.0, num4, null, familyParameter4, familyParameter_4, null, null, null, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num12 - num5, 9.0, 0.0 - num12, num3 - 20.0, num4 + num5, num2 - num5, null, null, familyParameter_4, null, null, referencePlane7, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num12, 9.0, num12 + num5, num3 - 20.0, num4 + num5, num2 - num5, null, null, familyParameter_4, null, referencePlane8, null, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, 9.0, 0.0 - num12 - num5, num3 - 20.0, 998.0, 1016.0, null, null, familyParameter_4, null, referencePlane3, referencePlane7, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, num3 * 0.5 - 12.0, 0.0 - num12 - num5, num3 * 0.5 + 12.0, 1910.0, 1934.0, null, null, familyParameter_6, null, referencePlane3, referencePlane7, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num5, num3 * 0.5 - 12.0, 0.0 - num12 - num5, num3 * 0.5 + 12.0, 940.0, 964.0, null, null, familyParameter_6, null, referencePlane3, referencePlane7, null, null);
				double[] array = new double[4] { 474.0, 878.0, 1282.0, 1686.0 };
				for (int num13 = 0; num13 < array.Length; num13++)
				{
					Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num12, 9.0, num12, num3 - 20.0, array[num13], array[num13] + num5, null, null, familyParameter_4, null, referencePlane7, referencePlane8, null, null);
				}
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num12 + num5, 9.0, num11 - num5, num3 - 20.0, num4 + num5 + num7, num4 + num5 + num7 + num5, null, null, familyParameter_4, null, referencePlane8, referencePlane4, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num12 + num5 + 6.0, num3 - 40.0, num11 - num5 - 6.0, num3 - 22.0, num4 + num5 + 6.0, num4 + num5 + 186.0, null, null, familyParameter_5, null, null, null, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num12 + num5 + 6.0, num3 - 40.0, num11 - num5 - 6.0, num3 - 22.0, num4 + num5 + 194.0, num4 + num5 + num7 - 4.0, null, null, familyParameter_5, null, null, null, null, null);
				double num14 = (num12 + num5 + num11 - num5) * 0.5;
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num14 - 10.0, num3 - 22.0, num14 + 10.0, num3 + 3.0, num4 + num5 + 86.0, num4 + num5 + 106.0, null, null, familyParameter_6, null, null, null, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num14 - 10.0, num3 - 22.0, num14 + 10.0, num3 + 3.0, num4 + num5 + 274.0, num4 + num5 + 294.0, null, null, familyParameter_6, null, null, null, null, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num12 + num5, num3 * 0.5 - 12.0, num11 - num5, num3 * 0.5 + 12.0, 1910.0, 1934.0, null, null, familyParameter_6, null, referencePlane8, referencePlane4, null, null);
				double num15 = num * 0.25;
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + 2.0, num3 - 18.0, 0.0 - num11 + num15 - 2.0, num3, num4, num2 - 2.0, familyParameter4, familyParameter2, familyParameter_5, familyParameter_3, referencePlane3, null, null, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num15 + 2.0, num3 - 18.0, -2.0, num3, num4, num2 - 2.0, familyParameter4, familyParameter2, familyParameter_5, familyParameter_3, null, referencePlane, null, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 2.0, num3 - 18.0, num15 - 2.0, num3, num4, num2 - 2.0, familyParameter4, familyParameter2, familyParameter_5, familyParameter_3, referencePlane, null, null, referencePlane6);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num15 + 2.0, num3 - 18.0, num11 - 2.0, num3, num4, num2 - 2.0, familyParameter4, familyParameter2, familyParameter_5, familyParameter_3, null, referencePlane4, null, referencePlane6);
				double double_ = 700.0;
				double double_2 = 1300.0;
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 0.0 - num11 + num15 - 35.0, num3, 0.0 - num11 + num15 - 25.0, num3 + 30.0, double_, double_2, null, null, familyParameter_6, familyParameter_3, null, null, referencePlane6, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, -35.0, num3, -25.0, num3 + 30.0, double_, double_2, null, null, familyParameter_6, familyParameter_3, null, null, referencePlane6, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, 25.0, num3, 35.0, num3 + 30.0, double_, double_2, null, null, familyParameter_6, familyParameter_3, null, null, referencePlane6, null);
				Pq9L4uOtLek(document_0, view, sketchPlane_, familyManager, num11 - num15 + 25.0, num3, num11 - num15 + 35.0, num3 + 30.0, double_, double_2, null, null, familyParameter_6, familyParameter_3, null, null, referencePlane6, null);
				kOYL474BJZf(familyManager, "Tu Ao 2000x2000 (Canh Dong)", 2000.0, 2000.0, 600.0, bool_0: true, familyParameter, familyParameter2, familyParameter3, familyParameter_3);
				kOYL474BJZf(familyManager, "Tu Ao 2000x2000 (Mo Canh / Noi That)", 2000.0, 2000.0, 600.0, bool_0: false, familyParameter, familyParameter2, familyParameter3, familyParameter_3);
				kOYL474BJZf(familyManager, "Tu Ao 2200x2400 (Canh Dong)", 2200.0, 2400.0, 600.0, bool_0: true, familyParameter, familyParameter2, familyParameter3, familyParameter_3);
				kOYL474BJZf(familyManager, "Tu Ao 1800x2000 (Canh Dong)", 1800.0, 2000.0, 600.0, bool_0: true, familyParameter, familyParameter2, familyParameter3, familyParameter_3);
				transaction.Commit();
			}
			jobject_0["familyName"] = document_0.Title;
			jobject_0["status"] = "Da tao thanh cong Family Tu Ao 4 Canh 3D Parametric (Casework) voi day du Rang buoc Hinh hoc (Alignments & Associated Heights) 100%!";
			jobject_0["parameters"] = new JArray
			{
				"W_Tong", "H_Tong", "D_Tong", "H_ChanTu", "Do_Day_Van", "W_KhoangGiua", "H_NganKeo", "HienThi_CanhTu", "VatLieu_ThungTu", "VatLieu_CanhTu",
				"VatLieu_PhuKien"
			};
			jobject_0["types"] = new JArray { "Tu Ao 2000x2000 (Canh Dong)", "Tu Ao 2000x2000 (Mo Canh / Noi That)", "Tu Ao 2200x2400 (Canh Dong)", "Tu Ao 1800x2000 (Canh Dong)" };
			return true;
		}
		string_0 = "Tai lieu hien tai khong phai la Family Document (.rfa / .rft).";
		return false;
	}

	private static void kOYL474BJZf(FamilyManager familyManager_0, string string_0, double double_0, double double_1, double double_2, bool bool_0, FamilyParameter familyParameter_0, FamilyParameter familyParameter_1, FamilyParameter familyParameter_2, FamilyParameter familyParameter_3)
	{
		try
		{
			FamilyType familyType = null;
			foreach (FamilyType type in familyManager_0.Types)
			{
				if (type.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
				{
					familyType = type;
					break;
				}
			}
			if (familyType == null)
			{
				familyType = familyManager_0.NewType(string_0);
			}
			familyManager_0.CurrentType = familyType;
			MscL4rABFWd(familyManager_0, familyParameter_0, double_0 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_1, double_1 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_2, double_2 * 0.0032808398950131233);
			if (familyParameter_3 != null)
			{
				try
				{
					familyManager_0.Set(familyParameter_3, bool_0 ? 1 : 0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static View tfmL4OrLpGX(Document document_0)
	{
		List<View> source = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
			where v != null && !v.IsTemplate && !(v is View3D)
			select v).ToList();
		View view = source.FirstOrDefault((View v) =>
		{
			if (v.ViewType != ViewType.Elevation)
			{
				return false;
			}
			return v.Name.IndexOf("Exterior", StringComparison.OrdinalIgnoreCase) >= 0 || v.Name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0;
		});
		if (view == null)
		{
			return source.FirstOrDefault((View v) => v.ViewType == ViewType.Elevation);
		}
		return view;
	}

	private static ReferencePlane NToL4qfJyJU(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, string string_0)
	{
		try
		{
			View view = view_0 ?? tfmL4OrLpGX(document_0);
			if (view == null)
			{
				return null;
			}
			double num = 20.0;
			XYZ bubbleEnd = xyz_0 - xyz_1 * num;
			XYZ freeEnd = xyz_0 + xyz_1 * num;
			XYZ viewDirection = view.ViewDirection;
			ReferencePlane referencePlane = document_0.FamilyCreate.NewReferencePlane(bubbleEnd, freeEnd, viewDirection, view);
			if (referencePlane != null && !string.IsNullOrEmpty(string_0))
			{
				try
				{
					referencePlane.Name = string_0;
				}
				catch
				{
				}
			}
			return referencePlane;
		}
		catch
		{
			return null;
		}
	}

	public static bool xe5L4gC55gl(Document document_0, JToken jtoken_0, out JObject jobject_0, out string string_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("hostFamilyDoc");
		}
		jobject_0 = new JObject();
		string_0 = string.Empty;
		if (!document_0.IsFamilyDocument)
		{
			string_0 = "Tai lieu hien tai khong phai la Family Document (.rfa / .rft).";
			return false;
		}
		using (Transaction transaction = new Transaction(document_0, "Xay dung Family Cua Di 2 Canh O Thoang 3D"))
		{
			transaction.Start();
			View view = tUDLEqMDJfx(document_0);
			View view_ = tfmL4OrLpGX(document_0);
			if (view == null)
			{
				string_0 = "Khong tim thay View mat bang hop le trong Family template.";
				transaction.RollBack();
				return false;
			}
			SketchPlane sketchPlane_ = oQjLEgci7Lf(document_0, view);
			K70LEu9GENn(document_0);
			FamilyManager familyManager = document_0.FamilyManager;
			EoGLEKY3VML(familyManager, "Cua Di 1800x2600 mm");
			try
			{
				Category category = Category.GetCategory(document_0, BuiltInCategory.OST_Doors);
				if (category != null && document_0.OwnerFamily != null)
				{
					document_0.OwnerFamily.FamilyCategory = category;
				}
			}
			catch
			{
			}
			FamilyParameter familyParameter_ = VRvL4Q3udjZ(familyManager, "Width", bool_0: false);
			FamilyParameter familyParameter = VRvL4Q3udjZ(familyManager, "Height", bool_0: false);
			FamilyParameter familyParameter2 = VRvL4Q3udjZ(familyManager, "ChieuCao_OThoang", bool_0: false);
			FamilyParameter familyParameter3 = VRvL4Q3udjZ(familyManager, "BanRong_KhungBao", bool_0: false);
			FamilyParameter familyParameter4 = VRvL4Q3udjZ(familyManager, "ChieuSau_KhungBao", bool_0: false);
			FamilyParameter familyParameter5 = VRvL4Q3udjZ(familyManager, "BanRong_KhungCanh", bool_0: false);
			FamilyParameter familyParameter_2 = VRvL4Q3udjZ(familyManager, "DoDay_Kinh", bool_0: false);
			FamilyParameter familyParameter_3 = Mk4L46YUiyo(familyManager, "VatLieu_KhungNhom", bool_0: false);
			FamilyParameter familyParameter_4 = Mk4L46YUiyo(familyManager, "VatLieu_Kinh", bool_0: false);
			FamilyParameter familyParameter_5 = Mk4L46YUiyo(familyManager, "VatLieu_PhuKien", bool_0: false);
			double num = jtoken_0?.Value<double?>("Width") ?? 1800.0;
			double num2 = jtoken_0?.Value<double?>("Height") ?? 2600.0;
			double num3 = jtoken_0?.Value<double?>("ChieuCao_OThoang") ?? 400.0;
			double num4 = jtoken_0?.Value<double?>("BanRong_KhungBao") ?? 50.0;
			double num5 = jtoken_0?.Value<double?>("ChieuSau_KhungBao") ?? 55.0;
			double num6 = jtoken_0?.Value<double?>("BanRong_KhungCanh") ?? 85.0;
			double num7 = jtoken_0?.Value<double?>("DoDay_Kinh") ?? 8.38;
			MscL4rABFWd(familyManager, familyParameter_, num * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter, num2 * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter2, num3 * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter3, num4 * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter4, num5 * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter5, num6 * 0.0032808398950131233);
			MscL4rABFWd(familyManager, familyParameter_2, num7 * 0.0032808398950131233);
			document_0.Regenerate();
			List<ReferencePlane> source = new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
			ReferencePlane referencePlane = source.FirstOrDefault((ReferencePlane p) =>
			{
				if (p.Name.IndexOf("Center (Left/Right)", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Center(Left/Right)", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return p.Pinned && !(Math.Abs(p.Normal.X) <= 0.8) && Math.Abs(p.BubbleEnd.X) < 0.001;
			});
			ReferencePlane referencePlane2 = source.FirstOrDefault((ReferencePlane p) =>
			{
				if (p.Name.IndexOf("Center (Front/Back)", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Center(Front/Back)", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return p.Pinned && Math.Abs(p.Normal.Y) > 0.8 && Math.Abs(p.BubbleEnd.Y) < 0.001;
			});
			if (referencePlane == null)
			{
				referencePlane = feiL4vCZXcT(document_0, view, XYZ.Zero, XYZ.BasisY, "Center (Left/Right)");
				try
				{
					referencePlane.Pinned = true;
				}
				catch
				{
				}
			}
			if (referencePlane2 == null)
			{
				referencePlane2 = feiL4vCZXcT(document_0, view, XYZ.Zero, XYZ.BasisX, "Center (Front/Back)");
				try
				{
					referencePlane2.Pinned = true;
				}
				catch
				{
				}
			}
			ReferencePlane referencePlane3 = source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("Left", StringComparison.OrdinalIgnoreCase));
			ReferencePlane referencePlane4 = source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("Right", StringComparison.OrdinalIgnoreCase));
			ReferencePlane? referencePlane5 = source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("Top", StringComparison.OrdinalIgnoreCase));
			double num8 = num * 0.5 * 0.0032808398950131233;
			double num9 = num2 * 0.0032808398950131233;
			double num10 = num3 * 0.0032808398950131233;
			double num11 = num4 * 0.0032808398950131233;
			double num12 = num5 * 0.5 * 0.0032808398950131233;
			if (referencePlane3 == null)
			{
				referencePlane3 = feiL4vCZXcT(document_0, view, new XYZ(0.0 - num8, 0.0, 0.0), XYZ.BasisY, "Left");
			}
			if (referencePlane4 == null)
			{
				referencePlane4 = feiL4vCZXcT(document_0, view, new XYZ(num8, 0.0, 0.0), XYZ.BasisY, "Right");
			}
			if (referencePlane5 == null)
			{
				NToL4qfJyJU(document_0, view_, new XYZ(0.0, 0.0, num9), XYZ.BasisX, "Top");
			}
			if (source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("RP_Transom", StringComparison.OrdinalIgnoreCase)) == null)
			{
				NToL4qfJyJU(document_0, view_, new XYZ(0.0, 0.0, num9 - num10), XYZ.BasisX, "RP_Transom");
			}
			if (source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("RP_Transom_Bottom", StringComparison.OrdinalIgnoreCase)) == null)
			{
				NToL4qfJyJU(document_0, view_, new XYZ(0.0, 0.0, num9 - num10 - num11), XYZ.BasisX, "RP_Transom_Bottom");
			}
			if (source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("RP_Frame_Left_Inner", StringComparison.OrdinalIgnoreCase)) == null)
			{
				feiL4vCZXcT(document_0, view, new XYZ(0.0 - num8 + num11, 0.0, 0.0), XYZ.BasisY, "RP_Frame_Left_Inner");
			}
			if (source.FirstOrDefault((ReferencePlane p) => p.Name.Equals("RP_Frame_Right_Inner", StringComparison.OrdinalIgnoreCase)) == null)
			{
				feiL4vCZXcT(document_0, view, new XYZ(num8 - num11, 0.0, 0.0), XYZ.BasisY, "RP_Frame_Right_Inner");
			}
			document_0.Regenerate();
			List<Dimension> source2 = new FilteredElementCollector(document_0).OfClass(typeof(Dimension)).WhereElementIsNotElementType().Cast<Dimension>()
				.ToList();
			bool flag = source2.Any((Dimension d) => d.AreSegmentsEqual);
			bool flag2 = source2.Any((Dimension d) =>
			{
				try
				{
					return d.FamilyLabel != null && (d.FamilyLabel.Definition.Name.Equals("Width", StringComparison.OrdinalIgnoreCase) || d.FamilyLabel.Definition.Name.Equals("ChieuRong", StringComparison.OrdinalIgnoreCase));
				}
				catch
				{
					return false;
				}
			});
			if (!flag && referencePlane3 != null && referencePlane != null && referencePlane4 != null)
			{
				jUIL4BPG6wO(document_0, view, referencePlane3, referencePlane, referencePlane4, 1.2);
			}
			if (!flag2 && referencePlane3 != null && referencePlane4 != null)
			{
				m1OL4G5gXty(document_0, view, referencePlane3, referencePlane4, 1.8, familyParameter_);
			}
			Wall wall = new FilteredElementCollector(document_0).OfClass(typeof(Wall)).Cast<Wall>().FirstOrDefault();
			if (new FilteredElementCollector(document_0).OfClass(typeof(Opening)).Cast<Opening>().ToList()
				.Count == 0 && wall != null)
			{
				NKgL4Kq0AuY(document_0, wall, num8, num9);
			}
			Category category_ = YQ6L44fUDSL(document_0, "Frame/Mullion");
			Category category_2 = YQ6L44fUDSL(document_0, "Glass");
			Category category_3 = YQ6L44fUDSL(document_0, "Panel");
			nMIL4EiJdIn(document_0, sketchPlane_, 0.0 - num8, 0.0 - num12, 0.0 - num8 + num11, num12, 0.0, num9, familyParameter_3, category_, familyParameter, referencePlane3, null, view);
			nMIL4EiJdIn(document_0, sketchPlane_, num8 - num11, 0.0 - num12, num8, num12, 0.0, num9, familyParameter_3, category_, familyParameter, null, referencePlane4, view);
			nMIL4EiJdIn(document_0, sketchPlane_, 0.0 - num8 + num11, 0.0 - num12, num8 - num11, num12, num9 - num11, num9, familyParameter_3, category_, familyParameter);
			nMIL4EiJdIn(document_0, sketchPlane_, 0.0 - num8 + num11, 0.0 - num12, num8 - num11, num12, num9 - num10 - num11, num9 - num10, familyParameter_3, category_);
			nMIL4EiJdIn(document_0, sketchPlane_, (0.0 - num11) * 0.5, 0.0 - num12, num11 * 0.5, num12, num9 - num10, num9 - num11, familyParameter_3, category_);
			double num13 = num7 * 0.5 * 0.0032808398950131233;
			nMIL4EiJdIn(document_0, sketchPlane_, 0.0 - num8 + num11, 0.0 - num13, (0.0 - num11) * 0.5, num13, num9 - num10, num9 - num11, familyParameter_4, category_2);
			nMIL4EiJdIn(document_0, sketchPlane_, num11 * 0.5, 0.0 - num13, num8 - num11, num13, num9 - num10, num9 - num11, familyParameter_4, category_2);
			double num14 = num9 - num10 - num11;
			double num15 = num6 * 0.0032808398950131233;
			double num16 = 5.0 / 508.0;
			double num17 = 0.0 - num8 + num11 + num16;
			double num18 = num17 + num15;
			double num19 = 0.0 - num15 - 0.004921259842519685;
			double num20 = -0.004921259842519685;
			nMIL4EiJdIn(document_0, sketchPlane_, num17, 0.0 - num12, num18, num12, 5.0 / 254.0, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num19, 0.0 - num12, num20, num12, 5.0 / 254.0, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num18, 0.0 - num12, num19, num12, num14 - num15 - num16, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num18, 0.0 - num12, num19, num12, 5.0 / 254.0, 105.0 / 254.0, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num18, 0.0 - num13, num19, num13, 105.0 / 254.0, num14 - num15 - num16, familyParameter_4, category_2);
			double num21 = num19 + 25.0 / 762.0;
			double double_ = num21 + 0.08202099737532809;
			nMIL4EiJdIn(document_0, sketchPlane_, num21, num12, double_, num12 + 0.09842519685039369, 2.952755905511811, 4.2650918635170605, familyParameter_5, category_);
			nMIL4EiJdIn(document_0, sketchPlane_, num21, 0.0 - num12 - 0.09842519685039369, double_, 0.0 - num12, 2.952755905511811, 4.2650918635170605, familyParameter_5, category_);
			double num22 = 0.004921259842519685;
			double num23 = num22 + num15;
			double num24 = num8 - num11 - num16;
			double num25 = num24 - num15;
			nMIL4EiJdIn(document_0, sketchPlane_, num22, 0.0 - num12, num23, num12, 5.0 / 254.0, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num25, 0.0 - num12, num24, num12, 5.0 / 254.0, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num23, 0.0 - num12, num25, num12, num14 - num15 - num16, num14 - num16, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num23, 0.0 - num12, num25, num12, 5.0 / 254.0, 105.0 / 254.0, familyParameter_3, category_3);
			nMIL4EiJdIn(document_0, sketchPlane_, num23, 0.0 - num13, num25, num13, 105.0 / 254.0, num14 - num15 - num16, familyParameter_4, category_2);
			double num26 = num23 - 25.0 / 762.0;
			double double_2 = num26 - 0.08202099737532809;
			nMIL4EiJdIn(document_0, sketchPlane_, double_2, num12, num26, num12 + 0.09842519685039369, 2.952755905511811, 4.2650918635170605, familyParameter_5, category_);
			nMIL4EiJdIn(document_0, sketchPlane_, double_2, 0.0 - num12 - 0.09842519685039369, num26, 0.0 - num12, 2.952755905511811, 4.2650918635170605, familyParameter_5, category_);
			EEwL4krofus(document_0, sketchPlane_, num17, 0.0 - num12, num24, 0.0 - num12, num20 - num17);
			try
			{
				document_0.FamilyCreate.NewControl(ControlShape.DoubleHorizontalArrow, view, new XYZ(0.0, 0.0 - num12 - 0.5, 0.0));
				document_0.FamilyCreate.NewControl(ControlShape.DoubleVerticalArrow, view, new XYZ(0.0, 0.0 - num12 - 1.0, 0.0));
			}
			catch
			{
			}
			eRAL4AtNJJx(familyManager, "Cua Di 1800x2600 mm", 1800.0, 2600.0, 400.0, 50.0, 55.0, 85.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4, familyParameter5);
			eRAL4AtNJJx(familyManager, "Cua Di 1600x2400 mm", 1600.0, 2400.0, 400.0, 50.0, 55.0, 85.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4, familyParameter5);
			eRAL4AtNJJx(familyManager, "Cua Di 2000x2800 mm", 2000.0, 2800.0, 500.0, 50.0, 55.0, 85.0, familyParameter_, familyParameter, familyParameter2, familyParameter3, familyParameter4, familyParameter5);
			transaction.Commit();
		}
		jobject_0["familyName"] = document_0.Title;
		jobject_0["status"] = "Da tao thanh cong Family Cua Di 2 Canh O Thoang 3D Parametric (Wall-Hosted) can giua doi xung X=0, duc thung tuong host 100%!";
		jobject_0["parameters"] = new JArray { "Width", "Height", "ChieuCao_OThoang", "BanRong_KhungBao", "ChieuSau_KhungBao", "BanRong_KhungCanh", "DoDay_Kinh", "VatLieu_KhungNhom", "VatLieu_Kinh", "VatLieu_PhuKien" };
		jobject_0["types"] = new JArray { "Cua Di 1800x2600 mm", "Cua Di 1600x2400 mm", "Cua Di 2000x2800 mm" };
		return true;
	}

	private static void sGaL4a6QouQ(Document document_0, JToken jtoken_0, Dictionary<string, FamilyParameter> dictionary_0, List<string> list_0)
	{
		try
		{
			Category category = document_0.OwnerFamily?.FamilyCategory;
			if (category == null)
			{
				return;
			}
			int num = category.Id.bqynAg4Pog4();
			if (num != -2000023 && num != -2000014)
			{
				return;
			}
			Wall wall = new FilteredElementCollector(document_0).OfClass(typeof(Wall)).Cast<Wall>().FirstOrDefault();
			if (wall == null || new FilteredElementCollector(document_0).OfClass(typeof(Opening)).Cast<Opening>().ToList()
				.Count > 0)
			{
				return;
			}
			double num2 = jtoken_0.Value<double?>("Width") ?? 1800.0;
			double num3 = jtoken_0.Value<double?>("Height") ?? 2600.0;
			if (dictionary_0.TryGetValue("Width", out var value) && document_0.FamilyManager.CurrentType != null)
			{
				double? num4 = document_0.FamilyManager.CurrentType.AsDouble(value);
				if (num4.HasValue && num4.Value > 0.0)
				{
					num2 = num4.Value * 304.8;
				}
			}
			if (dictionary_0.TryGetValue("Height", out var value2) && document_0.FamilyManager.CurrentType != null)
			{
				double? num5 = document_0.FamilyManager.CurrentType.AsDouble(value2);
				if (num5.HasValue && num5.Value > 0.0)
				{
					num3 = num5.Value * 304.8;
				}
			}
			double double_ = num2 * 0.5 * 0.0032808398950131233;
			double double_2 = num3 * 0.0032808398950131233;
			NKgL4Kq0AuY(document_0, wall, double_, double_2);
		}
		catch (Exception ex)
		{
			list_0.Add("Khong the tao Opening Cut cho tuong Host: " + ex.Message);
		}
	}

	private static void NKgL4Kq0AuY(Document document_0, Element element_0, double double_0, double double_1)
	{
		try
		{
			CurveArray curveArray = new CurveArray();
			curveArray.Append(Line.CreateBound(new XYZ(0.0 - double_0, 0.0, 0.0), new XYZ(double_0, 0.0, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(double_0, 0.0, 0.0), new XYZ(double_0, 0.0, double_1)));
			curveArray.Append(Line.CreateBound(new XYZ(double_0, 0.0, double_1), new XYZ(0.0 - double_0, 0.0, double_1)));
			curveArray.Append(Line.CreateBound(new XYZ(0.0 - double_0, 0.0, double_1), new XYZ(0.0 - double_0, 0.0, 0.0)));
			document_0.FamilyCreate.NewOpening(element_0, curveArray);
		}
		catch
		{
		}
	}

	private static Extrusion nMIL4EiJdIn(Document document_0, SketchPlane sketchPlane_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, FamilyParameter familyParameter_0, Category category_0, FamilyParameter familyParameter_1 = null, ReferencePlane referencePlane_0 = null, ReferencePlane referencePlane_1 = null, View view_0 = null)
	{
		try
		{
			CurveArrArray curveArrArray = new CurveArrArray();
			CurveArray curveArray = new CurveArray();
			curveArray.Append(Line.CreateBound(new XYZ(double_0, double_1, 0.0), new XYZ(double_2, double_1, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(double_2, double_1, 0.0), new XYZ(double_2, double_3, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(double_2, double_3, 0.0), new XYZ(double_0, double_3, 0.0)));
			curveArray.Append(Line.CreateBound(new XYZ(double_0, double_3, 0.0), new XYZ(double_0, double_1, 0.0)));
			curveArrArray.Append(curveArray);
			Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray, sketchPlane_0, double_5);
			if (extrusion != null)
			{
				Parameter parameter = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_START_PARAM);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(double_4);
				}
				if (familyParameter_1 != null)
				{
					Parameter parameter2 = ((Element)extrusion).get_Parameter(BuiltInParameter.EXTRUSION_END_PARAM);
					if (parameter2 != null && document_0.FamilyManager.CanElementParameterBeAssociated(parameter2))
					{
						try
						{
							document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter2, familyParameter_1);
						}
						catch
						{
						}
					}
				}
				if (familyParameter_0 != null)
				{
					Parameter parameter3 = ((Element)extrusion).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
					if (parameter3 != null && document_0.FamilyManager.CanElementParameterBeAssociated(parameter3))
					{
						try
						{
							document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter3, familyParameter_0);
						}
						catch
						{
						}
					}
				}
				if (category_0 != null)
				{
					try
					{
						extrusion.Subcategory = category_0;
					}
					catch
					{
					}
				}
				if ((referencePlane_0 != null || referencePlane_1 != null) && extrusion.Sketch != null && view_0 != null)
				{
					try
					{
						document_0.Regenerate();
						foreach (CurveElement item in new FilteredElementCollector(document_0, extrusion.Sketch.Id).OfClass(typeof(CurveElement)).Cast<CurveElement>().ToList())
						{
							Line line = item.GeometryCurve as Line;
							if (line == null)
							{
								continue;
							}
							XYZ xYZ = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
							if (referencePlane_0 == null || !(Math.Abs(xYZ.X - double_0) < 0.02) || !(Math.Abs(line.Direction.Y) > 0.8))
							{
								if (referencePlane_1 != null && Math.Abs(xYZ.X - double_2) < 0.02 && Math.Abs(line.Direction.Y) > 0.8)
								{
									F9kL45JGSBw(document_0, view_0, referencePlane_1, item);
								}
							}
							else
							{
								F9kL45JGSBw(document_0, view_0, referencePlane_0, item);
							}
						}
					}
					catch
					{
					}
				}
				return extrusion;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static Category YQ6L44fUDSL(Document document_0, string string_0)
	{
		try
		{
			Family ownerFamily = document_0.OwnerFamily;
			object obj;
			if (ownerFamily != null)
			{
				obj = ownerFamily.FamilyCategory;
				if (obj != null)
				{
					goto IL_0012;
				}
			}
			else
			{
				obj = null;
			}
			obj = Category.GetCategory(document_0, BuiltInCategory.OST_Doors);
			goto IL_0012;
			IL_0012:
			Category category = (Category)obj;
			if (category != null && category.SubCategories.Contains(string_0))
			{
				return category.SubCategories.get_Item(string_0);
			}
		}
		catch
		{
		}
		return null;
	}

	private static GraphicsStyle P0mL4ovKWMW(Document document_0, string string_0)
	{
		return YQ6L44fUDSL(document_0, string_0)?.GetGraphicsStyle(GraphicsStyleType.Projection);
	}

	private static void EEwL4krofus(Document document_0, SketchPlane sketchPlane_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		try
		{
			GraphicsStyle graphicsStyle = P0mL4ovKWMW(document_0, "Plan Swing");
			XYZ endpoint = new XYZ(double_0, double_1, 0.0);
			XYZ end = new XYZ(double_0 + double_4, double_1, 0.0);
			XYZ xYZ = new XYZ(double_0, double_1 - double_4, 0.0);
			XYZ pointOnArc = new XYZ(double_0 + double_4 * 0.7071, double_1 - double_4 * 0.29290000000000005, 0.0);
			Arc curve = Arc.Create(end, xYZ, pointOnArc);
			SymbolicCurve symbolicCurve = document_0.FamilyCreate.NewSymbolicCurve(curve, sketchPlane_0);
			if (symbolicCurve != null && graphicsStyle != null)
			{
				try
				{
					symbolicCurve.Subcategory = graphicsStyle;
				}
				catch
				{
				}
			}
			Line curve2 = Line.CreateBound(endpoint, xYZ);
			SymbolicCurve symbolicCurve2 = document_0.FamilyCreate.NewSymbolicCurve(curve2, sketchPlane_0);
			if (symbolicCurve2 != null && graphicsStyle != null)
			{
				try
				{
					symbolicCurve2.Subcategory = graphicsStyle;
				}
				catch
				{
				}
			}
			XYZ endpoint2 = new XYZ(double_2, double_3, 0.0);
			XYZ end2 = new XYZ(double_2 - double_4, double_3, 0.0);
			XYZ xYZ2 = new XYZ(double_2, double_3 - double_4, 0.0);
			XYZ pointOnArc2 = new XYZ(double_2 - double_4 * 0.7071, double_3 - double_4 * 0.29290000000000005, 0.0);
			Arc curve3 = Arc.Create(end2, xYZ2, pointOnArc2);
			SymbolicCurve symbolicCurve3 = document_0.FamilyCreate.NewSymbolicCurve(curve3, sketchPlane_0);
			if (symbolicCurve3 != null && graphicsStyle != null)
			{
				try
				{
					symbolicCurve3.Subcategory = graphicsStyle;
				}
				catch
				{
				}
			}
			Line curve4 = Line.CreateBound(endpoint2, xYZ2);
			SymbolicCurve symbolicCurve4 = document_0.FamilyCreate.NewSymbolicCurve(curve4, sketchPlane_0);
			if (symbolicCurve4 != null && graphicsStyle != null)
			{
				try
				{
					symbolicCurve4.Subcategory = graphicsStyle;
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static void eRAL4AtNJJx(FamilyManager familyManager_0, string string_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, FamilyParameter familyParameter_0, FamilyParameter familyParameter_1, FamilyParameter familyParameter_2, FamilyParameter familyParameter_3, FamilyParameter familyParameter_4, FamilyParameter familyParameter_5)
	{
		try
		{
			FamilyType familyType = null;
			foreach (FamilyType type in familyManager_0.Types)
			{
				if (type.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
				{
					familyType = type;
					break;
				}
			}
			if (familyType == null)
			{
				familyType = familyManager_0.NewType(string_0);
			}
			familyManager_0.CurrentType = familyType;
			MscL4rABFWd(familyManager_0, familyParameter_0, double_0 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_1, double_1 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_2, double_2 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_3, double_3 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_4, double_4 * 0.0032808398950131233);
			MscL4rABFWd(familyManager_0, familyParameter_5, double_5 * 0.0032808398950131233);
		}
		catch
		{
		}
	}

	internal static bool lDpv27wOjLiNV8D70NKp()
	{
		return MAs7QywOmtTXbaeLPHVC == null;
	}
}
