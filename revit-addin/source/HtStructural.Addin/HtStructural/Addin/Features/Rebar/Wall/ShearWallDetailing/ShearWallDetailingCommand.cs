using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ShearWallDetailing", Text = "Vẽ Vách Lõi", Tooltip = "Bố trí thép cho vách lõi phức tạp (C, L, I...)", Panel = "Rebar", Order = 16)]
public class ShearWallDetailingCommand : IExternalCommand
{
	private class U7tnFPZzntK1Jm6Gnqbl : ISelectionFilter
	{
		private static object t895AgXFnZQQTW791ux8;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Wall;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool xvByJXXFs5RnvjjxeSdJ()
		{
			return t895AgXFnZQQTW791ux8 == null;
		}
	}

	private static object sE4WGTwRGqpBKqrjnYcc;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document kjPZzUp0pI1 = activeUIDocument.Document;
		try
		{
			List<Reference> list;
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new U7tnFPZzntK1Jm6Gnqbl(), "Quét chọn toàn bộ các vách của lõi thang máy").ToList();
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			List<Wall> list2 = (from r in list
				select kjPZzUp0pI1.GetElement(r) as Wall into w
				where w != null
				select w).ToList();
			IOrderedEnumerable<IGrouping<int, Wall>> orderedEnumerable = from w in list2
				group w by w.LevelId.bqynAg4Pog4() into g
				orderby (kjPZzUp0pI1.GetElement(ElementIdCompat.KSInAEUoaV8(g.Key)) as Level)?.Elevation ?? 0.0
				select g;
			ShearWallDetailModel shearWallDetailModel2 = new ShearWallDetailModel();
			Parameter parameter = ((Element)list2[0]).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0323;
				}
			}
			else
			{
				obj = null;
			}
			obj = "CW1";
			goto IL_0323;
			IL_0323:
			shearWallDetailModel2.HostMark = (string)obj;
			ShearWallDetailModel shearWallDetailModel3 = shearWallDetailModel2;
			int value = 0;
			foreach (IGrouping<int, Wall> item in orderedEnumerable)
			{
				Level level = kjPZzUp0pI1.GetElement(ElementIdCompat.KSInAEUoaV8(item.Key)) as Level;
				ShearWallStory shearWallStory2 = new ShearWallStory
				{
					Index = value++
				};
				object obj2;
				if (level != null)
				{
					obj2 = level.Name;
					if (obj2 != null)
					{
						goto IL_00db;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = $"L{value}";
				goto IL_00db;
				IL_00db:
				shearWallStory2.LevelName = (string)obj2;
				shearWallStory2.Height = ((Element)item.First()).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 10.0;
				ShearWallStory shearWallStory3 = shearWallStory2;
				foreach (Wall item2 in item)
				{
					if (item2.Location is LocationCurve locationCurve)
					{
						ShearWallSegment shearWallSegment2 = new ShearWallSegment
						{
							Id = item2.Id.bqynAg4Pog4(),
							StartPoint = locationCurve.Curve.GetEndPoint(0),
							EndPoint = locationCurve.Curve.GetEndPoint(1),
							Thickness = item2.WallType.Width,
							WallElement = item2
						};
						gexUJUArC55(kjPZzUp0pI1, item2, shearWallSegment2);
						shearWallStory3.Segments.Add(shearWallSegment2);
					}
				}
				List<ShearWallSegment> list3 = ShearWallTopologyHelper.Jrfn7zvmXJG(shearWallStory3.Segments.ToList());
				shearWallStory3.Segments.Clear();
				foreach (ShearWallSegment item3 in list3)
				{
					shearWallStory3.Segments.Add(item3);
				}
				if (shearWallStory3.Segments.Count > 0)
				{
					shearWallDetailModel3.Stories.Add(shearWallStory3);
				}
			}
			if (shearWallDetailModel3.Stories.Count != 0)
			{
				ShearWallDetailingViewModel dataContext = new ShearWallDetailingViewModel(kjPZzUp0pI1, shearWallDetailModel3);
				ShearWallDetailingWindow j6VjVosfk0sgsnCF4L21 = new ShearWallDetailingWindow
				{
					DataContext = dataContext
				};
				WindowOwnerHelper.SetRevitOwner(j6VjVosfk0sgsnCF4L21, application);
				j6VjVosfk0sgsnCF4L21.ShowDialog();
				return Result.Succeeded;
			}
			string_0 = "Không tìm thấy dữ liệu vách hợp lệ.";
			return Result.Failed;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private static void gexUJUArC55(Document document_0, object object_1, ShearWallSegment shearWallSegment_0)
	{
		if (object_1 == null || shearWallSegment_0 == null)
		{
			return;
		}
		try
		{
			if (!(((Element)object_1).Location is LocationCurve locationCurve))
			{
				return;
			}
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ source = (locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize();
			IList<ElementId> list = ((HostObject)object_1).FindInserts(true, true, true, true);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			foreach (ElementId item in list)
			{
				Element element = document_0.GetElement(item);
				if (element == null)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double num = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5 - endPoint).DotProduct(source);
				FamilyInstance familyInstance = element as FamilyInstance;
				ElementType elementType = ((familyInstance == null) ? null : (document_0.GetElement(familyInstance.GetTypeId()) as ElementType));
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				Parameter parameter = element.get_Parameter(BuiltInParameter.INSTANCE_HEAD_HEIGHT_PARAM);
				Parameter parameter2 = element.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM);
				if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.0)
				{
					double num5 = parameter.AsDouble();
					double num6 = ((parameter2 != null && parameter2.HasValue) ? parameter2.AsDouble() : 0.0);
					if (num5 > num6 && num5 - num6 > 0.5)
					{
						num3 = num5 - num6;
						num4 = num6;
					}
				}
				object obj = element.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
				if (obj == null)
				{
					if (elementType == null)
					{
						obj = null;
					}
					else
					{
						obj = ((Element)elementType).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
						if (obj != null)
						{
							goto IL_010d;
						}
					}
					obj = element.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
					if (obj == null)
					{
						if (elementType == null)
						{
							obj = null;
						}
						else
						{
							obj = ((Element)elementType).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
							if (obj != null)
							{
								goto IL_010d;
							}
						}
						obj = element.LookupParameter("Width");
						if (obj == null)
						{
							if (elementType != null)
							{
								obj = elementType.LookupParameter("Width");
								if (obj != null)
								{
									goto IL_010d;
								}
							}
							else
							{
								obj = null;
							}
							obj = element.LookupParameter("Rộng");
							if (obj == null)
							{
								if (elementType != null)
								{
									obj = elementType.LookupParameter("Rộng");
									if (obj != null)
									{
										goto IL_010d;
									}
								}
								else
								{
									obj = null;
								}
								obj = element.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? ((Element)elementType)?.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
							}
						}
					}
				}
				goto IL_010d;
				IL_03f7:
				object obj2;
				Parameter parameter3 = (Parameter)obj2;
				if (parameter3 == null || !parameter3.HasValue || !(parameter3.AsDouble() > 0.0))
				{
					num3 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
					if (num3 <= 0.001)
					{
						num3 = 2100.0.UkxndTOb2wG();
					}
				}
				else
				{
					num3 = parameter3.AsDouble();
				}
				goto IL_0164;
				IL_0164:
				if (!(num4 > 0.0))
				{
					num4 = boundingBoxXYZ.Min.Z - endPoint.Z;
					if (num4 < 0.0)
					{
						num4 = 0.0;
					}
				}
				double num7 = num - num2 * 0.5;
				if (!(num7 >= 0.0))
				{
					num7 = 0.0;
				}
				string text = element.Name ?? "Cửa";
				if (familyInstance != null && familyInstance.Symbol != null)
				{
					text = familyInstance.Symbol.Name ?? text;
				}
				shearWallSegment_0.Openings.Add(new ShearWallOpening
				{
					Name = text,
					OffsetX = num7.swCnd3aqcXu(),
					OffsetZ = num4.swCnd3aqcXu(),
					Width = num2.swCnd3aqcXu(),
					Height = num3.swCnd3aqcXu()
				});
				continue;
				IL_010d:
				Parameter parameter4 = (Parameter)obj;
				if (parameter4 == null || !parameter4.HasValue || !(parameter4.AsDouble() > 0.0))
				{
					XYZ min = boundingBoxXYZ.Min;
					num2 = Math.Abs((boundingBoxXYZ.Max - min).DotProduct(source));
					if (!(num2 > 0.001))
					{
						num2 = 900.0.UkxndTOb2wG();
					}
				}
				else
				{
					num2 = parameter4.AsDouble();
				}
				if (num3 > 0.001)
				{
					goto IL_0164;
				}
				obj2 = element.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
				if (obj2 == null)
				{
					if (elementType != null)
					{
						obj2 = ((Element)elementType).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
						if (obj2 != null)
						{
							goto IL_03f7;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = element.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
					if (obj2 == null)
					{
						if (elementType != null)
						{
							obj2 = ((Element)elementType).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
							if (obj2 != null)
							{
								goto IL_03f7;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = element.LookupParameter("Height");
						if (obj2 == null)
						{
							if (elementType != null)
							{
								obj2 = elementType.LookupParameter("Height");
								if (obj2 != null)
								{
									goto IL_03f7;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = element.LookupParameter("Cao");
							if (obj2 == null)
							{
								if (elementType == null)
								{
									obj2 = null;
								}
								else
								{
									obj2 = elementType.LookupParameter("Cao");
									if (obj2 != null)
									{
										goto IL_03f7;
									}
								}
								obj2 = element.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? ((Element)elementType)?.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
							}
						}
					}
				}
				goto IL_03f7;
			}
		}
		catch
		{
		}
	}

	internal static bool WcY2yawRhSMFPtL285pF()
	{
		return sE4WGTwRGqpBKqrjnYcc == null;
	}
}
