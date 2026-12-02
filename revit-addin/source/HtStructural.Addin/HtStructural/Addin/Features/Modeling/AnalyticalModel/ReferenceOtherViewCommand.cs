using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.ViewSheet.View.ReferenceOtherView;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ReferenceOtherView", Text = "Reference View", Tooltip = "Chuyển section thành tham chiếu đến view gốc.", Panel = "View", Order = 10)]
public class ReferenceOtherViewCommand : IExternalCommand
{
	public class Ax9nkmZzZvVJjhiw2jbe : ISelectionFilter
	{
		internal static object uxCQbxXFOnyTmeDZodup;

		public bool AllowElement(Element element_0)
		{
			if (element_0 is ViewSection)
			{
				return true;
			}
			if (element_0.Category != null)
			{
				int num = element_0.Category.Id.bqynAg4Pog4();
				if (num == -2000278 || num == -2000537)
				{
					return true;
				}
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return true;
		}

		internal static bool pAPvJOXFqfoip531ychZ()
		{
			return uxCQbxXFOnyTmeDZodup == null;
		}
	}

	internal static object OwGeWRwJ0LTW7aFHjFoi;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new Ax9nkmZzZvVJjhiw2jbe(), "Bước 1: Chọn Section View GỐC (Source)");
			Element element = document.GetElement(reference);
			ElementId elementId = g5sUDrPGvkX(document, element);
			object obj2;
			if (!(elementId == ElementId.InvalidElementId))
			{
				View obj = document.GetElement(elementId) as View;
				if (obj != null)
				{
					obj2 = obj.Name;
					if (obj2 != null)
					{
						goto IL_007d;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "Unknown";
				goto IL_007d;
			}
			string_0 = "Đối tượng đã chọn không phải là View hợp lệ.";
			return Result.Failed;
			IL_007d:
			string text = (string)obj2;
			ReferenceViewSettingsDialog referenceViewSettingsDialog = new ReferenceViewSettingsDialog();
			if (referenceViewSettingsDialog.ShowDialog() != true || !referenceViewSettingsDialog.IsConfirmed)
			{
				return Result.Cancelled;
			}
			double double_ = UnitUtils.ConvertToInternalUnits(referenceViewSettingsDialog.OffsetMm, UnitTypeId.Millimeters);
			IList<Reference> list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new Ax9nkmZzZvVJjhiw2jbe(), "Bước 2: Chọn các Section/Reference View cần trỏ tham chiếu về '" + text + "'");
			if (list == null || list.Count == 0)
			{
				string_0 = Strings.Common_Msg_NoObjectSelected;
				return Result.Cancelled;
			}
			List<Element> list2 = new List<Element>();
			List<ViewSection> list3 = new List<ViewSection>();
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (Reference item in list)
			{
				Element element2 = document.GetElement(item);
				if (element2 == null || hashSet.Contains(element2.Id))
				{
					continue;
				}
				if (element2 is ViewSection viewSection)
				{
					if (viewSection.Id != elementId)
					{
						hashSet.Add(viewSection.Id);
						list3.Add(viewSection);
					}
					continue;
				}
				Parameter parameter = element2.get_Parameter(BuiltInParameter.VIEWPORT_SCALE);
				if (parameter == null || !parameter.HasValue || !(parameter.AsElementId() == elementId))
				{
					hashSet.Add(element2.Id);
					list2.Add(element2);
				}
			}
			if (list2.Count != 0 || list3.Count != 0)
			{
				int num = 0;
				int num2 = 0;
				List<string> list4 = new List<string>();
				using (Transaction transaction = new Transaction(document, "Chuyển đổi sang Reference View"))
				{
					transaction.Start();
					foreach (Element item2 in list2)
					{
						try
						{
							if (item2.IsValidObject)
							{
								Parameter parameter2 = item2.get_Parameter(BuiltInParameter.VIEWPORT_SCALE);
								if (parameter2 == null)
								{
									goto IL_027e;
								}
								try
								{
									parameter2.Set(elementId);
									num++;
								}
								catch
								{
									goto IL_027e;
								}
							}
							continue;
							IL_027e:
							bool flag = false;
							foreach (Parameter parameter3 in item2.Parameters)
							{
								if (parameter3.Definition.Name.Contains("View") && !parameter3.IsReadOnly && parameter3.StorageType == StorageType.ElementId)
								{
									try
									{
										parameter3.Set(elementId);
										num++;
										flag = true;
									}
									catch
									{
										continue;
									}
									break;
								}
							}
							if (flag)
							{
								continue;
							}
							ElementId elementId2 = item2.OwnerViewId;
							if (elementId2 == ElementId.InvalidElementId)
							{
								elementId2 = document.ActiveView.Id;
							}
							BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox(document.GetElement(elementId2) as View);
							if (boundingBoxXYZ == null)
							{
								list4.Add("'" + item2.Name + "': Không thể thay đổi tham chiếu.");
								num2++;
								continue;
							}
							XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
							double num3 = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
							double num4 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
							double num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
							XYZ xYZ2;
							double num6;
							if (num5 <= num3 || !(num5 > num4))
							{
								if (num4 <= num3)
								{
									xYZ2 = XYZ.BasisX;
									num6 = num3;
								}
								else
								{
									xYZ2 = XYZ.BasisY;
									num6 = num4;
								}
							}
							else
							{
								xYZ2 = XYZ.BasisZ;
								num6 = num5;
							}
							if (!(num6 >= 0.1))
							{
								num6 = 5.0;
							}
							XYZ headPoint = xYZ - xYZ2 * (num6 / 2.0);
							XYZ tailPoint = xYZ + xYZ2 * (num6 / 2.0);
							document.Delete(item2.Id);
							ViewSection.CreateReferenceSection(document, elementId2, elementId, headPoint, tailPoint);
							num++;
						}
						catch (Exception ex)
						{
							list4.Add("'" + item2.Name + "': " + ex.Message);
							num2++;
						}
					}
					foreach (ViewSection item3 in list3)
					{
						try
						{
							if (!item3.IsValidObject || item3.Id == elementId)
							{
								continue;
							}
							if (eY1UD6WsRYa(document, item3, elementId, element, double_, out var string_1))
							{
								num++;
								continue;
							}
							num2++;
							if (!string.IsNullOrEmpty(string_1))
							{
								list4.Add("'" + item3.Name + "': " + string_1);
							}
						}
						catch (InvalidObjectException)
						{
							list4.Add("Bỏ qua: View đã bị xóa trong quá trình xử lý.");
							num2++;
						}
						catch (Exception ex3)
						{
							list4.Add(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
							num2++;
						}
					}
					transaction.Commit();
				}
				string text2 = $"Hoàn thành!\n• Thành công: {num}\n• Thất bại: {num2}";
				if (list4.Count > 0 && list4.Count <= 5)
				{
					text2 = text2 + "\n\nChi tiết lỗi:\n" + string.Join("\n", list4);
				}
				TaskDialog.Show("Reference View", text2);
				return (num <= 0) ? Result.Failed : Result.Succeeded;
			}
			TaskDialog.Show("Reference View", "Không tìm thấy View Section hợp lệ để chuyển đổi.\n(Có thể bạn đã chọn View gốc hoặc các symbol không hợp lệ)");
			return Result.Cancelled;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex5)
		{
			string_0 = ex5.Message;
			return Result.Failed;
		}
	}

	private bool eY1UD6WsRYa(Document document_0, ViewSection viewSection_0, ElementId elementId_0, Element element_0, double double_0, out string string_0)
	{
		string_0 = null;
		try
		{
			ElementId elementId = viewSection_0.OwnerViewId;
			if (elementId == ElementId.InvalidElementId)
			{
				elementId = document_0.ActiveView.Id;
			}
			ElementId typeId = viewSection_0.GetTypeId();
			View obj = document_0.GetElement(elementId) as View;
			XYZ origin = viewSection_0.CropBox.Transform.Origin;
			double num = double_0 / 2.0;
			XYZ xYZ = new XYZ(origin.X, origin.Y, origin.Z + num);
			XYZ xYZ2 = new XYZ(origin.X, origin.Y, origin.Z - num);
			if (obj is ViewPlan viewPlan)
			{
				double z = viewPlan.Origin.Z;
				if (viewPlan.GenLevel != null)
				{
					z = viewPlan.GenLevel.Elevation;
				}
				xYZ = new XYZ(xYZ.X, xYZ.Y, z);
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, z);
			}
			document_0.Delete(viewSection_0.Id);
			ICollection<ElementId> second = new FilteredElementCollector(document_0, elementId).OfClass(typeof(ViewSection)).ToElementIds();
			ViewSection.CreateReferenceSection(document_0, elementId, elementId_0, xYZ, xYZ2);
			ElementId elementId2 = new FilteredElementCollector(document_0, elementId).OfClass(typeof(ViewSection)).ToElementIds().Except(second)
				.FirstOrDefault();
			ViewSection viewSection;
			object obj2;
			if (elementId2 != null)
			{
				viewSection = document_0.GetElement(elementId2) as ViewSection;
				if (element_0 != null)
				{
					obj2 = element_0.GetTypeId();
					if (obj2 != null)
					{
						goto IL_0165;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_0165;
			}
			goto IL_025e;
			IL_025e:
			return true;
			IL_0165:
			ElementId elementId3 = (ElementId)obj2;
			if (elementId3 != ElementId.InvalidElementId && viewSection != null)
			{
				try
				{
					viewSection.ChangeTypeId(elementId3);
				}
				catch
				{
					if (typeId != ElementId.InvalidElementId)
					{
						try
						{
							viewSection.ChangeTypeId(typeId);
						}
						catch
						{
						}
					}
				}
			}
			if (viewSection != null)
			{
				try
				{
					viewSection.CropBoxActive = true;
					BoundingBoxXYZ cropBox = viewSection.CropBox;
					cropBox.Min = new XYZ(0.0 - num, cropBox.Min.Y, cropBox.Min.Z);
					cropBox.Max = new XYZ(num, cropBox.Max.Y, cropBox.Max.Z);
					viewSection.CropBox = cropBox;
				}
				catch
				{
				}
			}
			goto IL_025e;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return false;
		}
	}

	private ElementId g5sUDrPGvkX(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.VIEWPORT_SCALE);
		if (parameter != null && parameter.HasValue)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is View)
			{
				return elementId;
			}
		}
		if (!(element_0 is View))
		{
			if (!string.IsNullOrEmpty(element_0.Name))
			{
				List<View> list = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
					where v.Name.Equals(element_0.Name, StringComparison.OrdinalIgnoreCase) && !v.IsTemplate
					select v).ToList();
				if (list.Count > 0)
				{
					View view = list.FirstOrDefault((View v) => v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail);
					if (view != null)
					{
						return view.Id;
					}
					return list[0].Id;
				}
			}
			return ElementId.InvalidElementId;
		}
		return element_0.Id;
	}

	private void wt9UDXPAGLu(GeometryElement geometryElement_0, ref Line line_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Line line)
			{
				if (line_0 == null || line.Length > line_0.Length)
				{
					line_0 = line;
				}
			}
			else if (item is GeometryInstance geometryInstance)
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					wt9UDXPAGLu(instanceGeometry, ref line_0);
				}
			}
		}
	}

	internal static bool g2ATZ5wJ2NfuJVumph93()
	{
		return OwGeWRwJ0LTW7aFHjFoi == null;
	}
}
