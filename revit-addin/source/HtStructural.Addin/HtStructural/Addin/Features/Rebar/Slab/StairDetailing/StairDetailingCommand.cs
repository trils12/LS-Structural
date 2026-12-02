using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[RibbonCommandAttribute(Name = "StairDetailing", Text = "Thép Cầu Thang", Tooltip = "Bố trí thép cho cầu thang (In-place Floor)", Panel = "Rebar", Order = 18)]
[Transaction(TransactionMode.Manual)]
public class StairDetailingCommand : IExternalCommand
{
	public class hDDP7NZtfNfdUjNgFgcS : ISelectionFilter
	{
		internal static object jp8YgIXAbM3aeVxmt4GH;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num != -2000032 && num != -2000120 && num != -2000151)
			{
				return num == -2001320;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool p1mAJOXAvbDKijvC8RjR()
		{
			return jp8YgIXAbM3aeVxmt4GH == null;
		}
	}

	private sealed class InpEBdZtIsDyM7trmGbf
	{
		public readonly List<Transform> cqJZtyHWKvs = new List<Transform>();

		public int kuUZtS3brSc = -1;

		public string xyZZtWMGNTB = "chua chot quy uoc";

		internal static object R5SO1SXAGXHIQWhJgd3b;

		public Transform Active
		{
			get
			{
				if (kuUZtS3brSc < 0)
				{
					return Transform.Identity;
				}
				return cqJZtyHWKvs[kuUZtS3brSc];
			}
		}

		public bool FlipsHandedness => Active.Determinant < 0.0;

		internal static bool b6txkRXAhm3ZXGmcrwOk()
		{
			return R5SO1SXAGXHIQWhJgd3b == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public string ppjZtOOQNKT;

		internal static _003C_003Ec__DisplayClass6_0 BtmiUjXA5DJVE4fDC1F5;

		internal void XZsZt7SvZy3(string msg)
		{
			try
			{
				File.AppendAllText(ppjZtOOQNKT, $"[{DateTime.Now:HH:mm:ss}] {msg}\n");
			}
			catch
			{
			}
		}

		internal static bool bQFAjJXAucw1e35XqLJe()
		{
			return BtmiUjXA5DJVE4fDC1F5 == null;
		}
	}

	internal static object JaR3YiwPoHtKnXK0onPS;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				Reference reference;
				try
				{
					reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new hDDP7NZtfNfdUjNgFgcS(), "Chọn Cầu thang (In-Place Floor) cần vẽ thép");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				if (reference != null)
				{
					Element element = document.GetElement(reference);
					StairDetailingModel stairDetailingModel = new StairDetailingModel();
					StairInfo stairInfo2 = AhaURbynn1P(document, element, out var z57Xd5iAOUcYHFsD71cU_, out var string_2);
					if (stairInfo2 != null)
					{
						stairDetailingModel.SelectedStairs.Add(stairInfo2);
						stairDetailingModel.CurrentStair = stairInfo2;
						StairDetailingExternalEventHandler stairDetailingExternalEventHandler = new StairDetailingExternalEventHandler();
						ExternalEvent externalEvent = ExternalEvent.Create(stairDetailingExternalEventHandler);
						stairDetailingExternalEventHandler.ExternalEvent = externalEvent;
						StairDetailingViewModel stairDetailingViewModel2 = new StairDetailingViewModel(activeUIDocument, stairDetailingModel, stairDetailingExternalEventHandler);
						StairDetailingWindow stairDetailingWindow2 = new StairDetailingWindow
						{
							DataContext = stairDetailingViewModel2
						};
						WindowOwnerHelper.SetRevitOwner(stairDetailingWindow2, application);
						stairDetailingWindow2.Show();
						string string_3;
						if (z57Xd5iAOUcYHFsD71cU_ == null || !z57Xd5iAOUcYHFsD71cU_.HasImportedPlan)
						{
							if (z57Xd5iAOUcYHFsD71cU_ == null)
							{
								if (!string.IsNullOrWhiteSpace(string_2))
								{
									TaskDialog.Show("HT Structural", "Khong doc duoc du lieu thiet ke tu Family duoc chon:\n\n" + string_2 + "\n\nVan pick tay duoc binh thuong.");
								}
							}
							else
							{
								TaskDialog.Show("HT Structural", "Family cau thang nay khong co du lieu mat bang (thang kieu co san hoac Family cu),\nnen chua tu dung duoc mat cat. Hay dung nut CHON DIEM de pick tay.\n\nChieu day va be rong da lay tu Family: " + $"{stairInfo2.Thickness:F0} x {stairInfo2.Width:F0} mm.");
							}
						}
						else if (stairDetailingViewModel2.fIXHooABSR2(z57Xd5iAOUcYHFsD71cU_, out string_3) == 0 && !string.IsNullOrWhiteSpace(string_3))
						{
							TaskDialog.Show("HT Structural", string_3);
						}
						return Result.Succeeded;
					}
					TaskDialog.Show("HT Structural", "Phần tử được chọn không phải là sàn hoặc không có hình học hữu dụng.");
					return Result.Failed;
				}
				return Result.Cancelled;
			}
			LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
			WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
			licenseWarningWindow.ShowDialog();
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex2.Message);
			return Result.Failed;
		}
	}

	private StairInfo McfURJTko6I(Document document_0, Element element_0)
	{
		StairFamilyContext z57Xd5iAOUcYHFsD71cU_;
		string string_;
		return AhaURbynn1P(document_0, element_0, out z57Xd5iAOUcYHFsD71cU_, out string_);
	}

	private StairInfo WGBURDh4QUy(Document document_0, Element element_0, out StairFamilyContext stairFamilyContext_0)
	{
		string string_;
		return AhaURbynn1P(document_0, element_0, out stairFamilyContext_0, out string_);
	}

	private StairInfo AhaURbynn1P(Document document_0, Element element_0, out StairFamilyContext stairFamilyContext_0, out string string_0)
	{
		stairFamilyContext_0 = null;
		StairInfo stairInfo2 = new StairInfo
		{
			StairElement = element_0
		};
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		else
		{
			obj = null;
		}
		obj = "ST1";
		goto IL_0030;
		IL_0030:
		stairInfo2.Mark = (string)obj;
		stairInfo2.Width = 1000.0;
		StairInfo stairInfo3 = stairInfo2;
		string string_1 = (string_0 = string.Empty);
		if (!StairDesignDataReader.zhaiAAOXFwT(document_0, element_0, out var stairFamilyContext_1, out string_1))
		{
			if (element_0 is FamilyInstance)
			{
				string_0 = string_1;
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				stairInfo3.Width = Math.Min(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
			}
			stairInfo3.Thickness = 150.0;
			return stairInfo3;
		}
		stairFamilyContext_0 = stairFamilyContext_1;
		stairInfo3.HtSource = stairFamilyContext_1;
		stairInfo3.IsZigzag = stairFamilyContext_1.Layout.IsZigzag;
		stairInfo3.ZigzagThicknessMm = ((stairFamilyContext_1.Layout.ZigzagThicknessMm <= 0.0) ? 100.0 : stairFamilyContext_1.Layout.ZigzagThicknessMm);
		stairInfo3.Thickness = ((!stairFamilyContext_1.Layout.IsZigzag) ? stairFamilyContext_1.Layout.WaistThicknessMm : stairInfo3.ZigzagThicknessMm);
		stairInfo3.Width = stairFamilyContext_1.Layout.StairWidthMm;
		if (string.IsNullOrWhiteSpace(stairInfo3.Mark) || stairInfo3.Mark == "ST1")
		{
			stairInfo3.Mark = ((!string.IsNullOrWhiteSpace(stairFamilyContext_1.Layout.SourceTypeName)) ? stairFamilyContext_1.Layout.SourceTypeName : stairInfo3.Mark);
		}
		return stairInfo3;
	}

	public static void jVjURv1lcyw(Document document_0, StairDetailingViewModel stairDetailingViewModel_0, StairInfo stairInfo_0)
	{
		using Transaction transaction = new Transaction(document_0, "Tạo thép Cầu thang");
		transaction.Start();
		try
		{
			RebarBarType rebarBarType = StairRebarUtils.qolntMdKUT6(document_0, stairInfo_0.MainBarDiameter);
			RebarBarType rebarBarType2 = StairRebarUtils.qolntMdKUT6(document_0, stairInfo_0.DistBarDiameter);
			if (rebarBarType == null || rebarBarType2 == null)
			{
				TaskDialog.Show("HT Error", "Không tìm thấy loại thép trong dự án.");
				transaction.RollBack();
				return;
			}
			StairFamilyContext z57Xd5iAOUcYHFsD71cU_ = stairInfo_0.HtSource;
			if (z57Xd5iAOUcYHFsD71cU_ == null && stairInfo_0.StairElement != null)
			{
				StairDesignDataReader.zhaiAAOXFwT(document_0, stairInfo_0.StairElement, out z57Xd5iAOUcYHFsD71cU_, out var _);
			}
			string XxYZt1MTBde;
			if (!stairInfo_0.IsZigzag && (z57Xd5iAOUcYHFsD71cU_ == null || z57Xd5iAOUcYHFsD71cU_.Layout?.IsZigzag != true))
			{
				double num = (stairDetailingViewModel_0.Model?.SideCover ?? 30.0) / 304.8;
				int num2 = 0;
				XxYZt1MTBde = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "stair_rebar_debug.log");
				InpEBdZtIsDyM7trmGbf inpEBdZtIsDyM7trmGbf = rPeURGphWpm(stairInfo_0.StairElement);
				zvMUR0m6v2M($"HIEU CHUAN: co {inpEBdZtIsDyM7trmGbf.cqJZtyHWKvs.Count} quy uoc se thu, chot theo thanh dau tien dat");
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = stairInfo_0.StairElement?.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						zvMUR0m6v2M($"HOP BAO THANG: min=({boundingBoxXYZ.Min.X:F3},{boundingBoxXYZ.Min.Y:F3},{boundingBoxXYZ.Min.Z:F3}) max=({boundingBoxXYZ.Max.X:F3},{boundingBoxXYZ.Max.Y:F3},{boundingBoxXYZ.Max.Z:F3})");
					}
					Transform transform = (stairInfo_0.StairElement as FamilyInstance)?.GetTotalTransform();
					if (transform != null)
					{
						zvMUR0m6v2M($"TRANSFORM THANG: origin=({transform.Origin.X:F3},{transform.Origin.Y:F3},{transform.Origin.Z:F3}) basisX=({transform.BasisX.X:F3},{transform.BasisX.Y:F3},{transform.BasisX.Z:F3}) det={transform.Determinant:F3}");
					}
				}
				catch
				{
				}
				List<double> list = new List<double>();
				List<IGrouping<int, StairRebarLine>> list2 = (from r in stairDetailingViewModel_0.LongitudinalRebarList
					group r by r.SectionIndex into g
					orderby g.Key
					select g).ToList();
				zvMUR0m6v2M("\n=== Processing Rebars By Section ===");
				zvMUR0m6v2M($"Total sections to process: {list2.Count}");
				zvMUR0m6v2M($"DistributionSegments count: {stairDetailingViewModel_0.DistributionSegments.Count}");
				foreach (IGrouping<int, StairRebarLine> item in list2)
				{
					int key = item.Key;
					List<StairRebarLine> list3 = item.ToList();
					zvMUR0m6v2M($"\n--- Section[{key}] ---");
					zvMUR0m6v2M($"  Rebars in this section: {list3.Count}");
					int num3 = 0;
					foreach (StairRebarLine item2 in list3)
					{
						if (item2.IsEnabled && item2.Curves != null && item2.Curves.Any() && item2.ViewNormal != null)
						{
							double double_ = item2.SectionWidth / 304.8;
							List<Curve> list_ = item2.t0tHpZZmRmE();
							if (NN2URBesdyY(document_0, stairInfo_0, rebarBarType, list_, item2.ViewNormal, double_, num, item2.SectionWidthCenter, item2.WidthEdgeStart, item2.WidthEdgeEnd, item2.Type, item2.HasStartAnchor, item2.HasEndAnchor, item2.IsTop, inpEBdZtIsDyM7trmGbf, list, item2))
							{
								num2++;
								num3++;
							}
						}
					}
					zvMUR0m6v2M($"  Main rebars created: {num3}");
					int num4 = 0;
					double double_2 = StairRebarUtils.oZAnteLNVcf(rebarBarType, 0.04);
					double double_3 = StairRebarUtils.oZAnteLNVcf(rebarBarType2);
					double spacing = stairInfo_0.DistBarSpacing / 304.8;
					foreach (StairRebarPathInfo item3 in StairSegmentClipHelper.eJtiFcoKDyw(stairDetailingViewModel_0, list3, num, double_2, double_3))
					{
						try
						{
							List<Curve> ilist_ = new List<Curve> { Line.CreateBound(item3.P1, item3.P2) };
							Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType2, null, null, stairInfo_0.StairElement, X8rURQ1I7VT(item3.RebarNormal, inpEBdZtIsDyM7trmGbf.Active), UCKURwqHaLg(ilist_, inpEBdZtIsDyM7trmGbf.Active), inpEBdZtIsDyM7trmGbf.FlipsHandedness ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, (!inpEBdZtIsDyM7trmGbf.FlipsHandedness) ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar != null)
							{
								rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, item3.PathLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								rebar.LookupParameter("Partition")?.Set(stairInfo_0.Mark);
								rebar.LookupParameter("Comments")?.Set(item3.Comment);
								StairRebarUtils.MDAntLNpI1g(document_0, rebar);
								num4++;
								if (item3.IsMerged)
								{
									zvMUR0m6v2M($"  Dist {item3.SegType}: gop chieu nghi chung, dai {item3.P1.DistanceTo(item3.P2) * 304.8:F0}mm");
								}
							}
						}
						catch
						{
						}
					}
					zvMUR0m6v2M($"  Distribution bars created: {num4}");
					zvMUR0m6v2M($"  Section[{key}] COMPLETE");
				}
				int value = Enumerable.Count(stairDetailingViewModel_0.LongitudinalRebarList, (StairRebarLine r) => r.IsEnabled);
				double num5 = ((list.Count <= 0) ? 0.0 : list.Max());
				zvMUR0m6v2M("\n=== FINAL SUMMARY ===");
				zvMUR0m6v2M($"Total main rebars created: {num2}/{value}");
				zvMUR0m6v2M("Quy uoc toa do da chot: " + inpEBdZtIsDyM7trmGbf.xyZZtWMGNTB);
				zvMUR0m6v2M($"Lech lon nhat so voi vi tri da tinh: {num5:F1}mm");
				if (num5 <= 50.0)
				{
					transaction.Commit();
					TaskDialog.Show("HT Structural", (num5 <= 5.0) ? "Đã tạo thép cầu thang xong!" : $"Đã tạo thép cầu thang xong.\n\n⚠ Có thanh lệch tới {num5:F0}mm so với vị trí tính toán, nên kiểm tra lại trên mô hình.");
				}
				else
				{
					transaction.RollBack();
					TaskDialog.Show("HT Structural", $"ĐÃ HUỶ - thép tạo ra lệch {num5:F0}mm so với vị trí tính toán.\n\nHiệu chuẩn hệ toạ độ: {inpEBdZtIsDyM7trmGbf.xyZZtWMGNTB}\n\n" + "Không có thép nào được tạo. Xem chi tiết trong:\n" + XxYZt1MTBde);
				}
			}
			else
			{
				RebarBarType object_ = StairRebarUtils.qolntMdKUT6(document_0, stairInfo_0.TreadBarDiameter) ?? rebarBarType2;
				int value2 = sVkURX21TPD(document_0, stairDetailingViewModel_0, stairInfo_0, z57Xd5iAOUcYHFsD71cU_, rebarBarType, rebarBarType2, object_);
				transaction.Commit();
				TaskDialog.Show("HT Structural", $"Đã tạo hệ thép đai mắt xích Thang ZicZac thành công ({value2} cấu kiện thép)!");
			}
			void zvMUR0m6v2M(string value3)
			{
				try
				{
					File.AppendAllText(XxYZt1MTBde, $"[{DateTime.Now:HH:mm:ss}] {value3}\n");
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex.Message);
			transaction.RollBack();
		}
	}

	private static bool NN2URBesdyY(Document document_0, StairInfo stairInfo_0, object object_1, List<Curve> list_0, XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, string string_0, bool bool_0, bool bool_1, bool bool_2, object object_2, List<double> list_1, StairRebarLine stairRebarLine_0 = null)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals24.ppjZtOOQNKT = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "stair_rebar_debug.log");
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3("\n=== CreateMainRebarSet ===");
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  curves count: {list_0?.Count ?? 0}");
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  viewNormal: " + ((xyz_0 == null) ? "null" : $"({xyz_0.X:F3},{xyz_0.Y:F3},{xyz_0.Z:F3})"));
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  width: {double_0:F3}, sideCover: {double_1:F3}");
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  widthEdgeStart: " + ((xyz_2 == null) ? "null" : $"({xyz_2.X:F3},{xyz_2.Y:F3},{xyz_2.Z:F3})"));
		CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  widthEdgeEnd: " + ((xyz_3 == null) ? "null" : $"({xyz_3.X:F3},{xyz_3.Y:F3},{xyz_3.Z:F3})"));
		if (list_0 == null || !list_0.Any())
		{
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  FAILED: no curves");
			return false;
		}
		try
		{
			double spacing = stairInfo_0.MainBarSpacing / 304.8;
			double num = double_0 - 2.0 * double_1;
			XYZ xYZ;
			XYZ xYZ2;
			if (xyz_2 == null || xyz_3 == null)
			{
				if (xyz_1 == null)
				{
					xYZ = xyz_0;
					BoundingBoxXYZ boundingBoxXYZ = stairInfo_0.StairElement.get_BoundingBox((View)null);
					xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - xYZ * (num / 2.0);
				}
				else
				{
					xYZ = xyz_0;
					xYZ2 = xyz_1 - xYZ * (num / 2.0);
				}
			}
			else
			{
				xYZ = (xyz_3 - xyz_2).Normalize();
				xYZ2 = xyz_2 + xYZ * double_1;
				num = xyz_2.DistanceTo(xyz_3) - 2.0 * double_1;
			}
			double num2 = list_0[0].Evaluate(0.5, normalized: true).DotProduct(xYZ);
			double num3 = xYZ2.DotProduct(xYZ) - num2;
			XYZ YnnZtap6Idi = xYZ * num3;
			List<Curve> list = list_0.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(YnnZtap6Idi))).ToList();
			double num4 = list.Sum((Curve c) => c.Length);
			XYZ endPoint = list[0].GetEndPoint(0);
			XYZ endPoint2 = list[list.Count - 1].GetEndPoint(1);
			list = StairCurveHelper.QQPHzVJThVG(list, bool_0, bool_1, bool_2, (stairRebarLine_0?.t2gHpvZ1had(stairInfo_0.AnchorLength) ?? stairInfo_0.AnchorLength) / 304.8, (stairRebarLine_0?.yU5HpBhlZx0(stairInfo_0.AnchorLength) ?? stairInfo_0.AnchorLength) / 304.8, (stairRebarLine_0?.Vb0HpGZEPLt(stairInfo_0.AnchorBendLength) ?? stairInfo_0.AnchorBendLength) / 304.8, (stairRebarLine_0?.LenAdjustStart ?? 0.0) / 304.8, (stairRebarLine_0?.LenAdjustEnd ?? 0.0) / 304.8, stairInfo_0.IsAnchorBendFlipped ^ (stairRebarLine_0?.BendFlipStart ?? false), stairInfo_0.IsAnchorBendFlipped ^ (stairRebarLine_0?.BendFlipEnd ?? false), stairRebarLine_0?.StartAnchorVerticalDownOnly ?? false, stairRebarLine_0?.EndAnchorForceDown ?? false);
			if (stairRebarLine_0 != null && stairRebarLine_0.SegmentOffsetsMm.Count > 0)
			{
				list = StairCurveHelper.k6THttDdk6s(list, stairRebarLine_0.SegmentOffsetsMm, stairRebarLine_0.ViewNormal, stairRebarLine_0.ViewUp);
				CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  DICH DOAN: " + string.Join(", ", stairRebarLine_0.SegmentOffsetsMm.Select((KeyValuePair<int, double> kv) => $"#{kv.Key + 1}={kv.Value:F0}mm")));
			}
			object obj;
			if (stairRebarLine_0 != null)
			{
				obj = stairRebarLine_0.bgXHpDZyJSt();
				if (obj != null)
				{
					goto IL_04d0;
				}
			}
			else
			{
				obj = null;
			}
			obj = XYZ.Zero;
			goto IL_04d0;
			IL_04d0:
			XYZ MvvZtK1no6L = (XYZ)obj;
			if (!(MvvZtK1no6L.GetLength() <= 1E-09))
			{
				list = list.Select((Curve c) => StairCurveHelper.MBBHtzm6YOL(c, MvvZtK1no6L)).ToList();
				CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  DICH THANH: ngang={stairRebarLine_0.OffsetRightMm:F0}mm, dung={stairRebarLine_0.OffsetUpMm:F0}mm");
			}
			double value = stairRebarLine_0?.t2gHpvZ1had(stairInfo_0.AnchorLength) ?? stairInfo_0.AnchorLength;
			double value2 = stairRebarLine_0?.yU5HpBhlZx0(stairInfo_0.AnchorLength) ?? stairInfo_0.AnchorLength;
			double value3 = stairRebarLine_0?.Vb0HpGZEPLt(stairInfo_0.AnchorBendLength) ?? stairInfo_0.AnchorBendLength;
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  NEO: dau={value:F0}mm, cuoi={value2:F0}mm, Be Z={value3:F0}mm, dai truoc={num4 * 304.8:F0}mm, dai sau={list.Sum((Curve c) => c.Length) * 304.8:F0}mm");
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"    keo dau0 them {endPoint.DistanceTo(list[0].GetEndPoint(0)) * 304.8:F0}mm, dau1 them {endPoint2.DistanceTo(list[list.Count - 1].GetEndPoint(1)) * 304.8:F0}mm");
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  shiftedCurves count: {list.Count}");
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				Curve curve = list[num5];
				XYZ endPoint3 = curve.GetEndPoint(0);
				XYZ endPoint4 = curve.GetEndPoint(1);
				CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"    Curve[{num5}]: ({endPoint3.X:F3},{endPoint3.Y:F3},{endPoint3.Z:F3}) -> ({endPoint4.X:F3},{endPoint4.Y:F3},{endPoint4.Z:F3}), len={curve.Length:F3}");
			}
			XYZ xYZ3 = xYZ;
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  rebarNormal set to viewNormal: ({xYZ3.X:F3},{xYZ3.Y:F3},{xYZ3.Z:F3})");
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  distributionDir: ({xYZ.X:F3},{xYZ.Y:F3},{xYZ.Z:F3})");
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  rebarNormal (final): ({xYZ3.X:F3},{xYZ3.Y:F3},{xYZ3.Z:F3})");
			int num6 = ((((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc >= 0) ? ((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc : 0);
			int num7 = ((((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc < 0) ? (((InpEBdZtIsDyM7trmGbf)object_2).cqJZtyHWKvs.Count - 1) : ((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc);
			Rebar rebar = null;
			double num8 = double.MaxValue;
			for (int num9 = num6; num9 <= num7; num9++)
			{
				Transform transform = ((InpEBdZtIsDyM7trmGbf)object_2).cqJZtyHWKvs[num9];
				bool flag = transform.Determinant < 0.0;
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, object_1, null, null, stairInfo_0.StairElement, X8rURQ1I7VT(xYZ3, transform), UCKURwqHaLg(list, transform), flag ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, (!flag) ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					double num10 = JI0URhgMv8s(rebar2, list, (string msg) =>
					{
						try
						{
							File.AppendAllText(CS_0024_003C_003E8__locals24.ppjZtOOQNKT, $"[{DateTime.Now:HH:mm:ss}] {msg}\n");
						}
						catch
						{
						}
					});
					if (!(num10 > 30.0))
					{
						rebar = rebar2;
						num8 = num10;
						if (((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc < 0)
						{
							((InpEBdZtIsDyM7trmGbf)object_2).kuUZtS3brSc = num9;
							((InpEBdZtIsDyM7trmGbf)object_2).xyZZtWMGNTB = ((num9 != 0) ? $"API nhan he cua HOST, da nhan nghich dao transform (lech {num10:F1}mm)" : $"API nhan toa do PROJECT (lech {num10:F1}mm)");
							CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  CHOT QUY UOC: " + ((InpEBdZtIsDyM7trmGbf)object_2).xyZZtWMGNTB);
						}
						break;
					}
					CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  quy uoc[{num9}]: lech {num10:F0}mm > nguong {30.0:F0}mm -> bo, thu tiep");
					if (!(num10 >= num8))
					{
						num8 = num10;
					}
					try
					{
						document_0.Delete(rebar2.Id);
					}
					catch
					{
					}
				}
				else
				{
					CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  quy uoc[{num9}]: CreateFromCurves tra ve null");
				}
			}
			if (rebar != null)
			{
				list_1?.Add(num8);
				rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, Math.Max(0.01, num), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				rebar.LookupParameter("Partition")?.Set(stairInfo_0.Mark);
				rebar.LookupParameter("Comments")?.Set($"HT_Stair_Main_{stairRebarLine_0?.SectionIndex ?? 0}_{string_0}_{((!bool_2) ? "Bot" : "Top")}");
				StairRebarUtils.MDAntLNpI1g(document_0, rebar);
				CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  SUCCESS: Rebar created, id={rebar.Id.bqynAg4Pog4()}, lech={num8:F1}mm");
				return true;
			}
			if (!(num8 >= double.MaxValue))
			{
				list_1?.Add(num8);
			}
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3($"  FAILED: khong quy uoc toa do nao dat, lech tot nhat {num8:F0}mm");
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals24.XZsZt7SvZy3("  EXCEPTION: " + ex.Message);
		}
		return false;
	}

	private static InpEBdZtIsDyM7trmGbf rPeURGphWpm(object object_1)
	{
		InpEBdZtIsDyM7trmGbf inpEBdZtIsDyM7trmGbf = new InpEBdZtIsDyM7trmGbf();
		inpEBdZtIsDyM7trmGbf.cqJZtyHWKvs.Add(Transform.Identity);
		Transform transform = (object_1 as FamilyInstance)?.GetTotalTransform();
		if (transform != null && !transform.IsIdentity && transform.IsConformal)
		{
			inpEBdZtIsDyM7trmGbf.cqJZtyHWKvs.Add(transform.Inverse);
		}
		return inpEBdZtIsDyM7trmGbf;
	}

	private static double JI0URhgMv8s(Rebar rebar_0, IList<Curve> ilist_0, Action<string> action_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0 || ilist_0 == null || ilist_0.Count == 0)
			{
				return 0.0;
			}
			XYZ endPoint = centerlineCurves[0].GetEndPoint(0);
			XYZ endPoint2 = centerlineCurves[centerlineCurves.Count - 1].GetEndPoint(1);
			XYZ endPoint3 = ilist_0[0].GetEndPoint(0);
			XYZ endPoint4 = ilist_0[ilist_0.Count - 1].GetEndPoint(1);
			double num = Math.Max(endPoint.DistanceTo(endPoint3), endPoint2.DistanceTo(endPoint4));
			double num2 = Math.Max(endPoint.DistanceTo(endPoint4), endPoint2.DistanceTo(endPoint3));
			bool flag = num2 < num;
			double num3 = Math.Min(num, num2) * 304.8;
			if (num3 > 1.0)
			{
				XYZ xYZ = ((!flag) ? endPoint3 : endPoint4);
				action_0($"  LECH: dau0 ta muon ({xYZ.X:F3},{xYZ.Y:F3},{xYZ.Z:F3}) -> Revit dat ({endPoint.X:F3},{endPoint.Y:F3},{endPoint.Z:F3})" + ((!flag) ? string.Empty : " [chuoi bi dao chieu, da tinh bu]"));
				XYZ xYZ2 = endPoint - xYZ;
				action_0($"        chenh ({xYZ2.X * 304.8:F0},{xYZ2.Y * 304.8:F0},{xYZ2.Z * 304.8:F0})mm");
			}
			return num3;
		}
		catch (Exception ex)
		{
			action_0("  LECH: khong do duoc - " + ex.Message);
			return 0.0;
		}
	}

	private static IList<Curve> UCKURwqHaLg(IList<Curve> ilist_0, Transform transform_0)
	{
		if (ilist_0 == null || transform_0 == null || transform_0.IsIdentity)
		{
			return ilist_0;
		}
		return ilist_0.Select((Curve c) => c.CreateTransformed(transform_0)).ToList();
	}

	private static XYZ X8rURQ1I7VT(XYZ xyz_0, Transform transform_0)
	{
		if (xyz_0 == null || transform_0 == null || transform_0.IsIdentity)
		{
			return xyz_0;
		}
		XYZ xYZ = transform_0.OfVector(xyz_0);
		if (!(xYZ.GetLength() >= 1E-09))
		{
			return xyz_0;
		}
		return xYZ.Normalize();
	}

	private static double fg3UR6CDvVC(Element element_0, XYZ xyz_0)
	{
		if (element_0 == null || xyz_0 == null)
		{
			return 0.0;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		List<double> source = new List<XYZ>
		{
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
		}.Select((XYZ p) => p.DotProduct(xyz_0)).ToList();
		double num = source.Min();
		return Math.Abs(source.Max() - num);
	}

	public static void oWLURrek2yl(UIDocument uidocument_0, Element element_0)
	{
		if (element_0 == null)
		{
			return;
		}
		Document document = uidocument_0.Document;
		IEnumerable<View3D> source = from View3D v in new FilteredElementCollector(document).OfClass(typeof(View3D))
			where !v.IsTemplate && !v.IsAssemblyView
			select v;
		View3D view3D = source.FirstOrDefault((View3D v) => v.Name.Contains("{3D}")) ?? source.FirstOrDefault();
		if (view3D == null)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(document, "Isolate Stair 3D"))
			{
				transaction.Start();
				view3D.IsSectionBoxActive = true;
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double num = 3.0;
					XYZ min = boundingBoxXYZ.Min - new XYZ(num, num, num);
					XYZ max = boundingBoxXYZ.Max + new XYZ(num, num, num);
					view3D.SetSectionBox(new BoundingBoxXYZ
					{
						Min = min,
						Max = max
					});
				}
				transaction.Commit();
			}
			uidocument_0.ActiveView = view3D;
			uidocument_0.Selection.SetElementIds(new List<ElementId> { element_0.Id });
			uidocument_0.ShowElements(element_0);
		}
		catch (Exception)
		{
		}
	}

	private static int sVkURX21TPD(Document document_0, StairDetailingViewModel stairDetailingViewModel_0, StairInfo stairInfo_0, StairFamilyContext stairFamilyContext_0, object object_1, object object_2, object object_3)
	{
		double double_ = StairRebarUtils.oZAnteLNVcf(object_1, 0.0328);
		double double_2 = StairRebarUtils.oZAnteLNVcf(object_2, 0.0328);
		List<StairZigzagRebarSet> list = StairZigzagRebarBuilder.q02iYMGXfdI(stairInfo_0, stairFamilyContext_0, stairDetailingViewModel_0.Model?.SideCover ?? 15.0, stairDetailingViewModel_0.Model?.TopCover ?? 20.0, double_, double_2, stairDetailingViewModel_0.mXyHFey0Hxn, stairInfo_0.TreadBarCount, StairRebarUtils.oZAnteLNVcf(object_3, 10.0 / 381.0));
		int num = 0;
		foreach (StairZigzagRebarSet item in list)
		{
			if (!stairDetailingViewModel_0.GTWHFMaAAPA(item))
			{
				continue;
			}
			try
			{
				Document doc = document_0;
				object barType;
				if (item.Kind == ZigzagSetKind.TreadBar)
				{
					barType = object_3;
				}
				else
				{
					barType = (item.UsesDistType ? object_2 : object_1);
				}
				Rebar rebar = RebarApiCompat.CreateFromCurves(doc, RebarStyle.Standard, barType, null, null, stairInfo_0.StairElement, item.Normal, item.Curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					if (!(item.SpanFt <= 1E-06) && item.SpacingFt > 1E-06)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(item.SpacingFt, item.SpanFt, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					rebar.LookupParameter("Comments")?.Set(item.Comment);
					StairRebarUtils.MDAntLNpI1g(document_0, rebar);
					num++;
				}
			}
			catch
			{
			}
		}
		return num;
	}

	internal static bool ac3D0SwPkR9hrhwBkkiZ()
	{
		return JaR3YiwPoHtKnXK0onPS == null;
	}
}
