using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.Stirrup;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "ColumnWallStirrup", Text = "Đai Cột - Vách", Tooltip = "Bố trí thép đai cho Cột và Vách", Panel = "Rebar", Order = 11)]
public class ColumnWallStirrupCommand : IExternalCommand
{
	private class tc1cBRZdfQX85a6NWrqd : ISelectionFilter
	{
		private static object ytNJymXoJ99w6n1fxIVx;

		public bool AllowElement(Element element_0)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001330)
			{
				return true;
			}
			return num == -2000011;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool HfYKlvXoDhZSofeVWxRu()
		{
			return ytNJymXoJ99w6n1fxIVx == null;
		}
	}

	private class TFcEF3ZdIWdk5y1wiPcf : ISelectionFilter
	{
		private static object TmQNrgXovri3dGQPk8sb;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Rebar;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool B1Q8pQXoBp8jWtyEGmHQ()
		{
			return TmQNrgXovri3dGQPk8sb == null;
		}
	}

	internal static object kOJOPxwPD5Ho3hNugx0X;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIApplication application = externalCommandData_0.Application;
			UIDocument activeUIDocument = application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			try
			{
				Reference reference;
				try
				{
					reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new tc1cBRZdfQX85a6NWrqd(), "Bước 1: Chọn Cột hoặc Vách chủ thể (Host)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				Element element = document.GetElement(reference);
				if (element != null)
				{
					IList<Reference> list;
					try
					{
						list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new TFcEF3ZdIWdk5y1wiPcf(), "Bước 2: Quét chọn các thanh thép đai mẫu (nằm trong Host)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
					List<Rebar> list2 = new List<Rebar>();
					foreach (Reference item3 in list)
					{
						if (document.GetElement(item3) is Rebar item)
						{
							list2.Add(item);
						}
					}
					if (list2.Count != 0)
					{
						List<ColumnWallStirrupSpan> list3 = new List<ColumnWallStirrupSpan>();
						if (element is FamilyInstance { Location: LocationCurve location })
						{
							_ = location.Curve is Line;
						}
						BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
						_ = boundingBoxXYZ.Min.Z;
						_ = boundingBoxXYZ.Max.Z;
						bool flag = ColumnWallStirrupStorage.feAsLqEvfMn(element);
						bool flag2 = false;
						if (flag)
						{
							TaskDialog taskDialog = new TaskDialog("HT Structural");
							taskDialog.MainInstruction = "Đối tượng đã có thông tin đai.";
							taskDialog.MainContent = "Bạn muốn Cập nhật hay Tạo mới?";
							taskDialog.CommonButtons = TaskDialogCommonButtons.Close;
							taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Cập nhật (Update)", "Giữ nguyên phân đoạn cũ");
							taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Tạo mới (Pick Lại)", "Pick điểm phân đoạn mới");
							taskDialog.DefaultButton = TaskDialogResult.CommandLink1;
							TaskDialogResult taskDialogResult = taskDialog.Show();
							if (taskDialogResult != TaskDialogResult.CommandLink1)
							{
								if (taskDialogResult != TaskDialogResult.CommandLink2)
								{
									return Result.Cancelled;
								}
								list3 = new List<ColumnWallStirrupSpan>();
								flag2 = false;
							}
							else
							{
								list3 = ColumnWallStirrupStorage.LiXsLaj3WLB(element);
								flag2 = true;
							}
						}
						while (true)
						{
							if (!flag2 || list3 == null || list3.Count == 0)
							{
								list3 = new List<ColumnWallStirrupSpan>();
								List<XYZ> list4 = new List<XYZ>();
								if (activeUIDocument.ActiveView.ViewType != ViewType.FloorPlan)
								{
									_ = activeUIDocument.ActiveView.ViewType;
								}
								if (activeUIDocument.ActiveView.ViewType == ViewType.Section || activeUIDocument.ActiveView.ViewType == ViewType.Elevation || activeUIDocument.ActiveView.ViewType == ViewType.ThreeD)
								{
									using Transaction transaction = new Transaction(document, "Set Work Plane");
									transaction.Start();
									try
									{
										Plane plane = Plane.CreateByNormalAndOrigin(activeUIDocument.ActiveView.ViewDirection, activeUIDocument.ActiveView.Origin);
										activeUIDocument.ActiveView.SketchPlane = SketchPlane.Create(document, plane);
									}
									catch
									{
									}
									transaction.Commit();
								}
								while (true)
								{
									try
									{
										XYZ item2 = activeUIDocument.Selection.PickPoint($"Pick cao độ phân đoạn {list4.Count + 1} (ESC để dừng)");
										list4.Add(item2);
									}
									catch (Autodesk.Revit.Exceptions.OperationCanceledException)
									{
										break;
									}
								}
								if (list4.Count < 2)
								{
									if (TaskDialog.Show("Confirmation", "Bạn chưa pick đủ 2 điểm. Tự động lấy chiều cao từ Bounding Box?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) != TaskDialogResult.Yes)
									{
										return Result.Cancelled;
									}
									list4.Clear();
									XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
									list4.Add(new XYZ(xYZ.X, xYZ.Y, boundingBoxXYZ.Min.Z));
									list4.Add(new XYZ(xYZ.X, xYZ.Y, boundingBoxXYZ.Max.Z));
								}
								list4 = list4.OrderBy((XYZ p) => p.Z).ToList();
								if (list4.Count % 2 != 0)
								{
									list4.RemoveAt(list4.Count - 1);
								}
								for (int num = 0; num < list4.Count; num += 2)
								{
									XYZ xYZ2 = list4[num];
									XYZ xYZ3 = list4[num + 1];
									double num2 = Math.Abs(xYZ2.Z - xYZ3.Z);
									if (num2 >= 0.1)
									{
										list3.Add(new ColumnWallStirrupSpan
										{
											Index = list3.Count,
											Length = num2.swCnd3aqcXu(),
											StartPoint = xYZ2,
											EndPoint = xYZ3,
											StartZ = xYZ2.Z,
											EndZ = xYZ3.Z,
											ElementName = element.Name
										});
									}
								}
							}
							if (list3.Count == 0)
							{
								return Result.Cancelled;
							}
							Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							object obj2;
							if (parameter == null)
							{
								obj2 = null;
							}
							else
							{
								obj2 = parameter.AsString();
								if (obj2 != null)
								{
									goto IL_0480;
								}
							}
							obj2 = "NoMark";
							goto IL_0480;
							IL_0480:
							string string_1 = (string)obj2;
							ColumnWallStirrupViewModel columnWallStirrupViewModel2 = new ColumnWallStirrupViewModel(document, list2, element, list3, string_1);
							ColumnWallStirrupWindow columnWallStirrupWindow2 = new ColumnWallStirrupWindow
							{
								DataContext = columnWallStirrupViewModel2
							};
							WindowOwnerHelper.SetRevitOwner(columnWallStirrupWindow2, application);
							columnWallStirrupWindow2.ShowDialog();
							if (!columnWallStirrupViewModel2.ShouldRePick)
							{
								break;
							}
							flag2 = false;
							list3 = null;
						}
						return Result.Succeeded;
					}
					return Result.Failed;
				}
				return Result.Failed;
			}
			catch (Exception ex4)
			{
				string_0 = ex4.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool FrpKS0wPbkrUdNP5Oqck()
	{
		return kOJOPxwPD5Ho3hNugx0X == null;
	}
}
