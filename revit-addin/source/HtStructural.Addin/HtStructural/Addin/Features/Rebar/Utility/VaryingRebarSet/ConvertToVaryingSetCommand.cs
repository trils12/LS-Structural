using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Utility;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[RibbonCommandAttribute(Name = "ConvertToVaryingSet", Text = "Gộp Thép Sàn", Tooltip = "Chuyển các thanh thép sàn rời rạc thành Varying Rebar Set (Maximum Spacing)", Panel = "Rebar", Order = 102)]
[Transaction(TransactionMode.Manual)]
public class ConvertToVaryingSetCommand : IExternalCommand
{
	private static object qWiLyOQea0nFjkV11vyc;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		LogHelper.Log("[ConvertToVaryingSetCommand] Execute started");
		if (LicenseGuard.tOJnY6IkaNh())
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			try
			{
				DirectionFilterDialog directionFilterDialog2 = new DirectionFilterDialog();
				if (directionFilterDialog2.ShowDialog() != true || !directionFilterDialog2.DialogResultOk)
				{
					LogHelper.Log("[ConvertToVaryingSetCommand] Direction selection cancelled");
					return Result.Cancelled;
				}
				RebarDirectionFilter selectedDirection = directionFilterDialog2.SelectedDirection;
				LogHelper.Log($"[ConvertToVaryingSetCommand] Direction filter: {selectedDirection}");
				IList<Reference> list;
				try
				{
					SlabRebarSelectionFilter selectionFilter = new SlabRebarSelectionFilter();
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chọn các thanh thép sàn cần gộp (ESC để hủy)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					LogHelper.Log("[ConvertToVaryingSetCommand] Selection cancelled");
					return Result.Cancelled;
				}
				if (list == null || list.Count < 2)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectAtLeast2Rebar);
					return Result.Cancelled;
				}
				LogHelper.Log($"[ConvertToVaryingSetCommand] Selected {list.Count} references");
				List<Rebar> list2 = new List<Rebar>();
				foreach (Reference item2 in list)
				{
					try
					{
						if (document.GetElement(item2) is Rebar item)
						{
							list2.Add(item);
						}
					}
					catch (Exception ex2)
					{
						LogHelper.Log("[ConvertToVaryingSetCommand] Error getting element: " + ex2.Message);
					}
				}
				LogHelper.Log($"[ConvertToVaryingSetCommand] Collected {list2.Count} rebars before filtering");
				if (selectedDirection != RebarDirectionFilter.All)
				{
					list2 = XWwesnUai0o(list2, selectedDirection);
					LogHelper.Log($"[ConvertToVaryingSetCommand] After direction filter: {list2.Count} rebars");
				}
				if (list2.Count >= 2)
				{
					ConvertToVaryingSetService convertToVaryingSetService2 = new ConvertToVaryingSetService(document);
					ConvertToVaryingSetService.D8xyJURAkj8DJOhFoAsv d8xyJURAkj8DJOhFoAsv = convertToVaryingSetService2.AamesU8CNl2(list2);
					if (d8xyJURAkj8DJOhFoAsv.IsValid)
					{
						LogHelper.Log("[ConvertToVaryingSetCommand] Validation passed");
						double num = d8xyJURAkj8DJOhFoAsv.MinSpacing.swCnd3aqcXu();
						double num2 = d8xyJURAkj8DJOhFoAsv.DistributionLength.swCnd3aqcXu();
						double value = d8xyJURAkj8DJOhFoAsv.ShortestBarLength.swCnd3aqcXu();
						ConvertToVaryingSetViewModel convertToVaryingSetViewModel2 = new ConvertToVaryingSetViewModel
						{
							Spacing = num,
							DistributionLength = num2,
							RebarCount = d8xyJURAkj8DJOhFoAsv.RebarCount,
							BarTypeName = (d8xyJURAkj8DJOhFoAsv.BarTypeName ?? "Unknown"),
							HostName = (d8xyJURAkj8DJOhFoAsv.HostName ?? "Unknown"),
							ShortestBarLength = d8xyJURAkj8DJOhFoAsv.ShortestBarLength.swCnd3aqcXu(),
							LongestBarLength = d8xyJURAkj8DJOhFoAsv.LongestBarLength.swCnd3aqcXu(),
							UseShortestBar = true
						};
						convertToVaryingSetViewModel2.VYmeUL9KpwO(d8xyJURAkj8DJOhFoAsv.AdjacentSpacings);
						LogHelper.Log($"[ConvertToVaryingSetCommand] Dialog: Spacing={num:F0}mm, DistLen={num2:F0}mm, ShortestL={value:F0}mm");
						ConvertToVaryingSetView fxyhAeHdfilMbQBpTvW = new ConvertToVaryingSetView(convertToVaryingSetViewModel2);
						bool? flag;
						try
						{
							flag = fxyhAeHdfilMbQBpTvW.ShowDialog();
						}
						catch (Exception ex3)
						{
							LogHelper.Log("[ConvertToVaryingSetCommand] Dialog error: " + ex3.Message);
							TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_CannotShowDialog, ex3.Message));
							return Result.Failed;
						}
						if (flag != true || !convertToVaryingSetViewModel2.DialogResult)
						{
							LogHelper.Log("[ConvertToVaryingSetCommand] Dialog cancelled");
							return Result.Cancelled;
						}
						LogHelper.Log($"[ConvertToVaryingSetCommand] Dialog confirmed: Spacing={convertToVaryingSetViewModel2.Spacing:F0}mm");
						using (Transaction transaction = new Transaction(document, "Gop Thep San - Varying Set"))
						{
							transaction.Start();
							LogHelper.Log("[ConvertToVaryingSetCommand] Transaction started");
							try
							{
								double double_ = convertToVaryingSetViewModel2.Spacing.UkxndTOb2wG();
								Rebar rebar = convertToVaryingSetService2.i04esLBTYib(d8xyJURAkj8DJOhFoAsv, double_, convertToVaryingSetViewModel2.UseShortestBar);
								if (rebar == null)
								{
									transaction.RollBack();
									LogHelper.Log("[ConvertToVaryingSetCommand] Failed to create new rebar");
									TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotCreateVarying);
									return Result.Failed;
								}
								LogHelper.Log($"[ConvertToVaryingSetCommand] New rebar created: {rebar.Id}");
								int value2 = convertToVaryingSetService2.xdsesC4hVmX(list2);
								LogHelper.Log($"[ConvertToVaryingSetCommand] Deleted {value2} original rebars");
								transaction.Commit();
								LogHelper.Log("[ConvertToVaryingSetCommand] Transaction committed");
								TaskDialog taskDialog = new TaskDialog(Strings.Common_Dialog_Result);
								taskDialog.MainInstruction = $"Da gop {value2} thanh thep thanh 1 Varying Rebar Set";
								taskDialog.MainContent = $"Spacing: {convertToVaryingSetViewModel2.Spacing:F0} mm\nChieu dai phan bo: {convertToVaryingSetViewModel2.DistributionLength:F0} mm\nSo thanh uoc tinh: {convertToVaryingSetViewModel2.EstimatedBarCount}\nChieu dai template (ngan nhat): {value:F0} mm\n\n" + "BUOC TIEP THEO:\n1. Chon Rebar Set vua tao\n2. Click Edit Constraints trong Ribbon\n3. Chon canh xien de gan constraint\n4. Chieu dai se tu dong thay doi theo vi tri";
								taskDialog.Show();
							}
							catch (Exception ex4)
							{
								LogHelper.Log("[ConvertToVaryingSetCommand] Transaction error: " + ex4.Message + "\n" + ex4.StackTrace);
								if (transaction.HasStarted() && !transaction.HasEnded())
								{
									transaction.RollBack();
								}
								TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message));
								return Result.Failed;
							}
						}
						return Result.Succeeded;
					}
					LogHelper.Log("[ConvertToVaryingSetCommand] Validation failed: " + d8xyJURAkj8DJOhFoAsv.ErrorMessage);
					TaskDialog.Show(Strings.Common_Dialog_Error, d8xyJURAkj8DJOhFoAsv.ErrorMessage);
					return Result.Failed;
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_NotEnoughRebarFound, list2.Count));
				return Result.Failed;
			}
			catch (Exception ex5)
			{
				LogHelper.Log("[ConvertToVaryingSetCommand] Unhandled error: " + ex5.Message + "\n" + ex5.StackTrace);
				string_0 = ex5.Message;
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex5.Message));
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	private List<Rebar> XWwesnUai0o(List<Rebar> list_0, RebarDirectionFilter rebarDirectionFilter_0)
	{
		List<Rebar> list = new List<Rebar>();
		foreach (Rebar item in list_0)
		{
			try
			{
				IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count == 0)
				{
					continue;
				}
				Line line = centerlineCurves[0] as Line;
				if (line == null)
				{
					continue;
				}
				XYZ xYZ = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
				double num = Math.Abs(xYZ.DotProduct(XYZ.BasisX));
				double num2 = Math.Abs(xYZ.DotProduct(XYZ.BasisY));
				bool flag = num > 0.8;
				bool flag2 = num2 > 0.8;
				if (!((rebarDirectionFilter_0 == RebarDirectionFilter.DirectionX) & flag))
				{
					if ((rebarDirectionFilter_0 == RebarDirectionFilter.DirectionY) & flag2)
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log("[ConvertToVaryingSetCommand] Error filtering rebar: " + ex.Message);
			}
		}
		return list;
	}

	internal static bool RdqeW6QeKBtlmq8i6Ipj()
	{
		return qWiLyOQea0nFjkV11vyc == null;
	}
}
