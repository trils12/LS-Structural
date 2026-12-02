using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.ViewSheet.View.SelectCropView;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SelectCropView", Text = "Chọn Crop View", Tooltip = "Tạo crop region mới bằng cách chọn vùng trên view.", Panel = "View", Order = 15)]
public class SelectCropViewCommand : IExternalCommand
{
	private static object vM9XQcwJWoJJYWWT6PaK;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					Document document = activeUIDocument.Document;
					View activeView = activeUIDocument.ActiveView;
					if (activeView != null)
					{
						SelectCropViewWindow selectCropViewWindow2 = new SelectCropViewWindow();
						new WindowInteropHelper(selectCropViewWindow2).Owner = externalCommandData_0.Application.MainWindowHandle;
						if (selectCropViewWindow2.ShowDialog() != true)
						{
							return Result.Cancelled;
						}
						double num = selectCropViewWindow2.OffsetMillimeters * 0.0032808398950131233;
						bool showCropBorder = selectCropViewWindow2.ShowCropBorder;
						View3D view3D = activeView as View3D;
						bool flag;
						if ((flag = view3D != null && !view3D.IsPerspective) || knWUDyu0kJq(activeView))
						{
							while (true)
							{
								PickedBox pickedBox;
								try
								{
									pickedBox = activeUIDocument.Selection.PickBox(PickBoxStyle.Enclosing, "Chọn một vùng để tạo Crop View");
								}
								catch (Autodesk.Revit.Exceptions.OperationCanceledException)
								{
									break;
								}
								catch (Exception ex2)
								{
									TaskDialog.Show(Strings.Common_Dialog_Error, ex2.Message);
									break;
								}
								if (!vKmUDSjExK0(activeView, flag, out var boundingBoxXYZ_))
								{
									TaskDialog.Show("Lỗi Crop", "Không thể lấy CropBox hiện tại.");
									break;
								}
								Transform transform = boundingBoxXYZ_.Transform ?? Transform.Identity;
								Transform inverse = transform.Inverse;
								XYZ xYZ = inverse.OfPoint(pickedBox.Min);
								XYZ xYZ2 = inverse.OfPoint(pickedBox.Max);
								double x = Math.Min(xYZ.X, xYZ2.X) - num;
								double y = Math.Min(xYZ.Y, xYZ2.Y) - num;
								double x2 = Math.Max(xYZ.X, xYZ2.X) + num;
								double y2 = Math.Max(xYZ.Y, xYZ2.Y) + num;
								double z;
								double z2;
								if (flag)
								{
									z = Math.Min(xYZ.Z, xYZ2.Z) - num;
									z2 = Math.Max(xYZ.Z, xYZ2.Z) + num;
								}
								else
								{
									z = boundingBoxXYZ_.Min.Z;
									z2 = boundingBoxXYZ_.Max.Z;
								}
								BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ
								{
									Transform = transform,
									Min = new XYZ(x, y, z),
									Max = new XYZ(x2, y2, z2)
								};
								using Transaction transaction = new Transaction(document, "Select Crop View");
								try
								{
									transaction.Start();
									if (!flag || view3D == null)
									{
										activeView.CropBoxActive = true;
										zbcUDWMxFjZ(activeView, showCropBorder);
										activeView.CropBox = boundingBoxXYZ;
									}
									else
									{
										view3D.IsSectionBoxActive = true;
										view3D.SetSectionBox(boundingBoxXYZ);
									}
									transaction.Commit();
								}
								catch (Exception ex3)
								{
									if (transaction.HasStarted())
									{
										transaction.RollBack();
									}
									TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
									break;
								}
							}
							return Result.Succeeded;
						}
						TaskDialog.Show(Strings.Common_Dialog_Notice, "View hiện tại không hỗ trợ Crop. Vui lòng mở Plan, Section hoặc Elevation.");
						return Result.Cancelled;
					}
					string_0 = "Không có view đang hoạt động.";
					return Result.Cancelled;
				}
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			catch (Exception ex4)
			{
				string_0 = ex4.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	private static bool knWUDyu0kJq(View view_0)
	{
		try
		{
			return view_0.CropBox != null;
		}
		catch
		{
			return false;
		}
	}

	private static bool vKmUDSjExK0(View view_0, bool bool_0, out BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (!bool_0 || !(view_0 is View3D view3D))
		{
			boundingBoxXYZ_0 = view_0.CropBox;
			return boundingBoxXYZ_0 != null;
		}
		boundingBoxXYZ_0 = view3D.GetSectionBox();
		return boundingBoxXYZ_0 != null;
	}

	private static void zbcUDWMxFjZ(View view_0, bool bool_0)
	{
		try
		{
			view_0.CropBoxVisible = bool_0;
		}
		catch
		{
		}
	}

	internal static bool WBLO4xwJ8w3QqIHriPQX()
	{
		return vM9XQcwJWoJJYWWT6PaK == null;
	}
}
