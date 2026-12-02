using System;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "CurvedFloorVaryingRebar", Text = "Thép Sàn Biến Đổi", Tooltip = "Tạo Shape Driven Varying Rebar Set theo biên Arc hoặc Line xiên của Floor.", Panel = "Rebar", Order = 103)]
public class CurvedFloorVaryingRebarCommand : IExternalCommand
{
	internal static object qZnVRIQeAMBIut27Y5lu;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			if (!(document.ActiveView is ViewPlan))
			{
				TaskDialog.Show("Thép sàn biến đổi", "Tool hiện chỉ chạy trong mặt bằng (ViewPlan).");
				return Result.Cancelled;
			}
			CurvedFloorVaryingRebarOptionsWindow curvedFloorVaryingRebarOptionsWindow2 = new CurvedFloorVaryingRebarOptionsWindow(document);
			WindowOwnerHelper.SetRevitOwner(curvedFloorVaryingRebarOptionsWindow2, externalCommandData_0.Application);
			if (curvedFloorVaryingRebarOptionsWindow2.ShowDialog() == true)
			{
				try
				{
					SelectionPromptBanner.Show("THÉP SÀN BIẾN ĐỔI", "Chọn Floor có biên Arc hoặc Line xiên, sau đó chọn 2 điểm xác định hướng thanh.", "Nhấn ESC để hủy");
					Floor floor;
					XYZ xYZ;
					XYZ xYZ2;
					try
					{
						Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new FloorSelectionFilter(), "Chọn Floor có biên Arc hoặc Line xiên");
						floor = document.GetElement(reference) as Floor;
						xYZ = activeUIDocument.Selection.PickPoint("Chọn điểm thứ nhất của hướng thanh");
						xYZ2 = activeUIDocument.Selection.PickPoint("Chọn điểm thứ hai của hướng thanh");
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					XYZ barDirection = xYZ2 - xYZ;
					VaryingRebarSetRequest request = new VaryingRebarSetRequest
					{
						Floor = floor,
						BarType = curvedFloorVaryingRebarOptionsWindow2.SelectedBarType,
						BarDirection = barDirection,
						Spacing = UnitUtils.ConvertToInternalUnits(curvedFloorVaryingRebarOptionsWindow2.SpacingMillimeters, UnitTypeId.Millimeters),
						TopCover = UnitUtils.ConvertToInternalUnits(curvedFloorVaryingRebarOptionsWindow2.TopCoverMillimeters, UnitTypeId.Millimeters),
						SideCover = UnitUtils.ConvertToInternalUnits(curvedFloorVaryingRebarOptionsWindow2.SideCoverMillimeters, UnitTypeId.Millimeters)
					};
					VaryingRebarSetResult varyingRebarSetResult;
					using (Transaction transaction = new Transaction(document, "Tao thep san cong varying set"))
					{
						transaction.Start();
						try
						{
							varyingRebarSetResult = new VaryingRebarSetCreator(document).Create(request);
							if (varyingRebarSetResult.Rebars == null || varyingRebarSetResult.Rebars.Count == 0)
							{
								throw new System.InvalidOperationException("Khong co rebar set nao duoc tao tu cac zone da lap.");
							}
							transaction.Commit();
						}
						catch
						{
							if (transaction.HasStarted() && !transaction.HasEnded())
							{
								transaction.RollBack();
							}
							throw;
						}
					}
					activeUIDocument.Selection.SetElementIds(varyingRebarSetResult.Rebars.Select((Rebar r) => r.Id).ToList());
					TaskDialog.Show("Thép sàn biến đổi", $"Đã tạo {varyingRebarSetResult.SetCount} rebar set, tổng cộng {varyingRebarSetResult.BarCount} thanh.\nVarying set: {varyingRebarSetResult.VaryingSetCount}\nUniform/Single set: {varyingRebarSetResult.UniformSetCount}\nAPI mode: {varyingRebarSetResult.ApiMode}\n" + varyingRebarSetResult.ValidationMessage);
					return Result.Succeeded;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					SelectionPromptBanner.kgo9bEPQU1();
					return Result.Cancelled;
				}
				catch (Exception ex2)
				{
					SelectionPromptBanner.kgo9bEPQU1();
					LogHelper.Log("[CURVED-FLOOR-VARYING] error=" + ex2.Message + "\n" + ex2.StackTrace);
					string_0 = ex2.Message;
					TaskDialog.Show("Thép sàn biến đổi - Lỗi", ex2.Message);
					return Result.Failed;
				}
			}
			return Result.Cancelled;
		}
		return Result.Cancelled;
	}

	internal static bool mJ2yU6QeF2VBSwlH6QUV()
	{
		return qZnVRIQeAMBIut27Y5lu == null;
	}
}
