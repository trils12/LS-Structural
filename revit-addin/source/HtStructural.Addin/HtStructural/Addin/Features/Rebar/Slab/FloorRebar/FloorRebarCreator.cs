using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Slab.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class FloorRebarCreator
{
	private class U4OG7nRAL8H880fADVPK : IFamilyLoadOptions
	{
		private static object SND44U2r2w10wBFyZb5F;

		public bool OnFamilyFound(bool bool_0, out bool bool_1)
		{
			bool_1 = true;
			return true;
		}

		public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
		{
			familySource_0 = FamilySource.Family;
			bool_1 = true;
			return true;
		}

		internal static bool aOGfVW2rfuRC2uYnY7La()
		{
			return SND44U2r2w10wBFyZb5F == null;
		}
	}

	private static object Djd3VJQeM0WM4dibejoS;

	public static void LBCizAgFxPA(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, FloorRebarViewModel floorRebarViewModel_0)
	{
		if (floorRebarViewModel_0.SelectedOptionIndex != 3)
		{
			using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Vẽ Thép Sàn Thủ Công");
			transactionGroup.Start();
			CaqizFbvwV9(document_0, element_0, xyz_0, xyz_1, xyz_2, xyz_3, floorRebarViewModel_0, floorRebarViewModel_0.SelectedOptionIndex);
			transactionGroup.Assimilate();
			return;
		}
		using TransactionGroup transactionGroup2 = new TransactionGroup(document_0, "Vẽ Thép Sàn 2 Lớp");
		transactionGroup2.Start();
		CaqizFbvwV9(document_0, element_0, xyz_0, xyz_1, xyz_2, xyz_3, floorRebarViewModel_0, 0);
		CaqizFbvwV9(document_0, element_0, xyz_0, xyz_1, xyz_2, xyz_3, floorRebarViewModel_0, 1);
		transactionGroup2.Assimilate();
	}

	private static void CaqizFbvwV9(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, FloorRebarViewModel floorRebarViewModel_0, int int_0)
	{
		FloorRebarHostContext floorRebarHostContext = FloorRebarHostContext.b2jitv2Dqat(element_0, floorRebarViewModel_0.HostMode);
		XYZ xYZ = floorRebarHostContext.uM8itJlT0vk(xyz_0);
		XYZ xYZ2 = floorRebarHostContext.uM8itJlT0vk(xyz_1);
		XYZ xYZ3 = floorRebarHostContext.uM8itJlT0vk(xyz_2);
		XYZ xYZ4 = floorRebarHostContext.uM8itJlT0vk(xyz_3);
		XYZ xyz_4 = new XYZ(floorRebarViewModel_0.SlantedAxisX_X, floorRebarViewModel_0.SlantedAxisX_Y, 0.0);
		XYZ xyz_5 = new XYZ(floorRebarViewModel_0.SlantedAxisY_X, floorRebarViewModel_0.SlantedAxisY_Y, 0.0);
		XYZ xYZ5 = floorRebarHostContext.EOBitB66pR6(xYZ2 - xYZ, floorRebarViewModel_0.IsSlantedMode && floorRebarViewModel_0.HostMode == FloorRebarHostMode.HorizontalSlab, xyz_4, xyz_5);
		double num = (xYZ2 - xYZ).DotProduct(xYZ5);
		if (!(Math.Abs(num) >= 0.1))
		{
			return;
		}
		xYZ2 = xYZ + xYZ5 * num;
		bool flag = int_0 == 0;
		double num2 = (flag ? floorRebarViewModel_0.CoverEnd1Bottom : floorRebarViewModel_0.CoverEnd1Top) / 304.8;
		double num3 = ((!flag) ? floorRebarViewModel_0.CoverEnd2Top : floorRebarViewModel_0.CoverEnd2Bottom) / 304.8;
		bool flag2 = (flag ? floorRebarViewModel_0.IsHook180Bottom : floorRebarViewModel_0.IsHook180Top);
		bool flag3 = (flag ? floorRebarViewModel_0.IsCreateHook1Bottom : floorRebarViewModel_0.IsCreateHook1Top);
		double num4 = (flag ? floorRebarViewModel_0.HookLength1Bottom : floorRebarViewModel_0.HookLength1Top);
		bool flag4 = (flag ? floorRebarViewModel_0.IsCreateHook2Bottom : floorRebarViewModel_0.IsCreateHook2Top);
		double num5 = ((!flag) ? floorRebarViewModel_0.HookLength2Top : floorRebarViewModel_0.HookLength2Bottom);
		XYZ xYZ6 = xYZ + xYZ5 * num2;
		XYZ xYZ7 = xYZ2 - xYZ5 * num3;
		double num6 = xYZ6.DistanceTo(xYZ7);
		if (!(num6 >= 0.1))
		{
			return;
		}
		XYZ xYZ8 = floorRebarHostContext.Normal.CrossProduct(xYZ5).Normalize();
		double val = (xYZ3 - xYZ).DotProduct(xYZ8);
		double val2 = (xYZ4 - xYZ).DotProduct(xYZ8);
		double num7 = Math.Min(val, val2);
		double num8 = Math.Max(val, val2);
		double num9 = num8 - num7;
		if (!(num9 >= 0.1))
		{
			return;
		}
		int num10 = 0;
		bool flag5 = Math.Abs(xYZ5.DotProduct(floorRebarHostContext.AxisU)) >= Math.Abs(xYZ5.DotProduct(floorRebarHostContext.AxisV));
		num10 = ((int_0 != 2 && ((floorRebarViewModel_0.LayerIndex != 0) ? flag5 : (!flag5))) ? 1 : 0);
		double num11 = floorRebarViewModel_0.Cover / 304.8;
		double num12 = Y47eVs1cwwR(document_0, floorRebarViewModel_0.MainDiameter)?.BarModelDiameter ?? (Convert.ToDouble(floorRebarViewModel_0.MainDiameter) / 304.8);
		double num13 = num11 + num12 / 2.0;
		if (num10 == 1)
		{
			num13 += num12;
		}
		double num14 = ((!floorRebarHostContext.IsWall) ? floorRebarHostContext.Thickness : (floorRebarHostContext.Thickness / 2.0));
		if (!(num13 > 0.0) || num13 >= num14)
		{
			throw new InvalidOperationException("Lớp bảo vệ và đường kính thép không phù hợp với chiều dày cấu kiện.");
		}
		XYZ xYZ9 = floorRebarHostContext.hTsitDixLes(int_0, num13);
		XYZ xYZ10 = xYZ9 - floorRebarHostContext.CenterOrigin;
		double num15 = 0.0;
		XYZ xYZ11 = xYZ6 + xYZ8 * (num7 + num15);
		XYZ xYZ12 = xYZ11 + xYZ5 * num6;
		List<Curve> list = new List<Curve>();
		XYZ xYZ13 = floorRebarHostContext.NRwitbTTtSY(int_0);
		if (flag3 && !(num4 <= 0.0))
		{
			double num16 = num4 / 304.8 - num12 / 2.0;
			if (num16 > 0.01)
			{
				XYZ endpoint = xYZ11 + xYZ13 * num16;
				list.Add(Line.CreateBound(endpoint, xYZ11));
			}
		}
		list.Add(Line.CreateBound(xYZ11, xYZ12));
		if (flag4 && !(num5 <= 0.0))
		{
			double num17 = num5 / 304.8 - num12 / 2.0;
			if (num17 > 0.01)
			{
				XYZ endpoint2 = xYZ12 + xYZ13 * num17;
				list.Add(Line.CreateBound(xYZ12, endpoint2));
			}
		}
		RebarBarType rebarBarType = Y47eVs1cwwR(document_0, floorRebarViewModel_0.MainDiameter);
		if (rebarBarType == null)
		{
			return;
		}
		RebarHookType rebarHookType = null;
		if (flag2)
		{
			rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => !(Math.Abs(h.HookAngle - Math.PI) >= 0.01) || h.Name.Contains("180"));
		}
		if (JBfizYX5eIv(document_0, element_0, xYZ3, xYZ4, floorRebarViewModel_0, int_0, xYZ5, xYZ13, rebarBarType, num12, num11, num10, flag5, flag3, num4, flag4, num5, flag2, rebarHookType))
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Tạo Thép Sàn Thủ Công");
		FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new FloorRebarFailuresPreprocessor());
		transaction.SetFailureHandlingOptions(failureHandlingOptions);
		transaction.Start();
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType, rebarHookType, rebarHookType, element_0, xYZ8, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
			string value;
			object obj;
			if (rebar != null)
			{
				if (!(xYZ10.GetLength() <= 0.0001))
				{
					ElementTransformUtils.MoveElement(document_0, rebar.Id, xYZ10);
				}
				value = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(value);
				}
				else if (element_0.LevelId != ElementId.InvalidElementId && document_0.GetElement(element_0.LevelId) is Level level)
				{
					((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(level.Name);
				}
				SlabUserSettings slabUserSettings = SlabUserSettingsStorage.zF8sCP1Et1W();
				if (slabUserSettings != null)
				{
					obj = slabUserSettings.InfoSettings;
					if (obj != null)
					{
						goto IL_074d;
					}
				}
				else
				{
					obj = null;
				}
				obj = new RebarInfoSettings();
				goto IL_074d;
			}
			goto IL_09f7;
			IL_09f7:
			transaction.Commit();
			return;
			IL_074d:
			RebarInfoSettings rebarInfoSettings = (RebarInfoSettings)obj;
			string value2 = "";
			if (!floorRebarHostContext.IsWall)
			{
				if (floorRebarViewModel_0.HostMode != FloorRebarHostMode.SlopedSlab)
				{
					if (int_0 != 0)
					{
						if (int_0 != 1)
						{
							if (int_0 == 2)
							{
								value2 = (flag5 ? (rebarInfoSettings.TagHatX ?? "Mũ X") : (rebarInfoSettings.TagHatY ?? "Mũ Y"));
							}
						}
						else
						{
							value2 = ((!flag5) ? (rebarInfoSettings.TagTopY ?? "Lớp trên Y") : (rebarInfoSettings.TagTopX ?? "Lớp trên X"));
						}
					}
					else
					{
						value2 = ((!flag5) ? (rebarInfoSettings.TagBottomY ?? "Lớp dưới Y") : (rebarInfoSettings.TagBottomX ?? "Lớp dưới X"));
					}
				}
				else
				{
					string text = (flag5 ? "Dốc" : "Ngang");
					if (int_0 != 0)
					{
						if (int_0 != 1)
						{
							if (int_0 == 2)
							{
								value2 = "Mũ " + text;
							}
						}
						else
						{
							value2 = "Lớp trên " + text;
						}
					}
					else
					{
						value2 = "Lớp dưới " + text;
					}
				}
			}
			else
			{
				string text2 = (flag5 ? "Đứng" : "Ngang");
				value2 = ((int_0 == 0) ? ("Vách Mặt 1 " + text2) : ("Vách Mặt 2 " + text2));
			}
			if (!string.IsNullOrEmpty(value2))
			{
				((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(value2);
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
			double spacing = floorRebarViewModel_0.MainSpacing / 304.8;
			shapeDrivenAccessor.SetLayoutAsMaximumSpacing(spacing, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
			double num18 = ((xYZ3 + xYZ4) / 2.0 - xYZ).DotProduct(xYZ5);
			double num19 = (xYZ6 - xYZ).DotProduct(xYZ5);
			double num20 = (xYZ7 - xYZ).DotProduct(xYZ5);
			double num21 = num18 - num19;
			double num22 = num20 - num18;
			if (!(num21 >= 0.1))
			{
				num21 = 0.1;
			}
			if (!(num22 >= 0.1))
			{
				num22 = 0.1;
			}
			double num23 = (num7 + num8) / 2.0;
			XYZ xyz_6 = xYZ + xYZ5 * num18 + xYZ8 * num23 + xYZ10;
			NrQizdF3yA5(document_0, rebar, xyz_6, xYZ5, xYZ8, floorRebarHostContext, num21, num22, num9, floorRebarViewModel_0, int_0);
			if (int_0 == 2 && floorRebarViewModel_0.DrawDistributionBar)
			{
				double num24 = Y47eVs1cwwR(document_0, floorRebarViewModel_0.DistDiameter)?.BarModelDiameter ?? (Convert.ToDouble(floorRebarViewModel_0.DistDiameter) / 304.8);
				XYZ xYZ14 = xYZ9 - floorRebarHostContext.Normal * (num12 / 2.0 + num24 / 2.0) - floorRebarHostContext.CenterOrigin;
				double num25 = 125.0 / 762.0;
				if (125.0 / 381.0 >= num6)
				{
					num25 = num6 / 4.0;
				}
				XYZ xYZ15 = xYZ6 + xYZ5 * num25;
				XYZ source = xYZ7 - xYZ5 * num25;
				double arrayLength = xYZ15.DistanceTo(source);
				XYZ xYZ16 = xYZ15 + xYZ8 * num7;
				XYZ endpoint3 = xYZ16 + xYZ8 * num9;
				List<Curve> curves = new List<Curve> { Line.CreateBound(xYZ16, endpoint3) };
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, Y47eVs1cwwR(document_0, floorRebarViewModel_0.DistDiameter), null, null, element_0, xYZ5, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					if (!(xYZ14.GetLength() <= 0.0001))
					{
						ElementTransformUtils.MoveElement(document_0, rebar2.Id, xYZ14);
					}
					if (string.IsNullOrEmpty(value))
					{
						if (element_0.LevelId != ElementId.InvalidElementId && document_0.GetElement(element_0.LevelId) is Level level2)
						{
							((Element)rebar2).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(level2.Name);
						}
					}
					else
					{
						((Element)rebar2).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(value);
					}
					((Element)rebar2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(rebarInfoSettings.TagDist ?? "Cấu tạo Mũ");
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
					double spacing2 = floorRebarViewModel_0.DistSpacing / 304.8;
					shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(spacing2, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
			goto IL_09f7;
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			throw new Exception("Lỗi khi sinh Rebar 3D: " + ex.Message);
		}
	}

	private static bool JBfizYX5eIv(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, FloorRebarViewModel floorRebarViewModel_0, int int_0, XYZ xyz_2, XYZ xyz_3, RebarBarType rebarBarType_0, double double_0, double double_1, int int_1, bool bool_0, bool bool_1, double double_2, bool bool_2, double double_3, bool bool_3, RebarHookType rebarHookType_0)
	{
		if (floorRebarViewModel_0 == null || !floorRebarViewModel_0.UseVaryingConstraints)
		{
			return false;
		}
		Floor floor = element_0 as Floor;
		string value = null;
		if (floor != null && floorRebarViewModel_0.HostMode == FloorRebarHostMode.HorizontalSlab)
		{
			if (int_0 != 2)
			{
				if (!bool_3 || rebarHookType_0 != null)
				{
					if (xyz_2 != null && Math.Abs(xyz_2.Normalize().DotProduct(XYZ.BasisZ)) <= 1E-06)
					{
						if (!(floorRebarViewModel_0.MainSpacing > 0.0))
						{
							value = "spacing khong hop le";
						}
					}
					else
					{
						value = "phuong thanh khong nam ngang";
					}
				}
				else
				{
					value = "khong tim thay RebarHookType 180 do";
				}
			}
			else
			{
				value = "thep mu khong ho tro varying";
			}
		}
		else
		{
			value = "host khong phai Floor ngang";
		}
		if (string.IsNullOrEmpty(value))
		{
			using (Transaction transaction = new Transaction(document_0, "Tạo Thép Sàn Varying Constraints"))
			{
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new FloorRebarFailuresPreprocessor());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				transaction.Start();
				try
				{
					bool flag;
					double num = ((flag = int_0 == 0) ? floorRebarViewModel_0.CoverEnd1Bottom : floorRebarViewModel_0.CoverEnd1Top) / 304.8;
					double num2 = (flag ? floorRebarViewModel_0.CoverEnd2Bottom : floorRebarViewModel_0.CoverEnd2Top) / 304.8;
					VaryingRebarSetRequest request = new VaryingRebarSetRequest
					{
						Floor = floor,
						BarType = rebarBarType_0,
						BarDirection = xyz_2,
						Spacing = floorRebarViewModel_0.MainSpacing / 304.8,
						TopCover = double_1,
						BottomCover = double_1,
						SideCover = Math.Min(num, num2),
						StartSideCover = num,
						EndSideCover = num2,
						DistributionEdgeOffset = 0.08202099737532809,
						DistributionStartPoint = xyz_0,
						DistributionEndPoint = xyz_1,
						HookDirection = xyz_3,
						StartHookLength = ((bool_1 && !(double_2 <= 0.0)) ? (double_2 / 304.8) : 0.0),
						EndHookLength = ((bool_2 && !(double_3 <= 0.0)) ? (double_3 / 304.8) : 0.0),
						StartHookType = ((!bool_3) ? null : rebarHookType_0),
						EndHookType = (bool_3 ? rebarHookType_0 : null),
						StartHookOrientation = HTRebarHookOrientation.Right,
						EndHookOrientation = HTRebarHookOrientation.Right,
						LayerOffset = ((int_1 != 1) ? 0.0 : double_0),
						PlaceAtBottom = flag,
						RequireVariableLength = false
					};
					VaryingRebarSetResult varyingRebarSetResult = new VaryingRebarSetCreator(document_0).Create(request);
					if (varyingRebarSetResult.Rebars == null || varyingRebarSetResult.Rebars.Count == 0)
					{
						throw new InvalidOperationException("Varying service khong tao duoc Rebar nao.");
					}
					SlabUserSettings slabUserSettings = SlabUserSettingsStorage.zF8sCP1Et1W();
					object obj;
					if (slabUserSettings != null)
					{
						obj = slabUserSettings.InfoSettings;
						if (obj != null)
						{
							goto IL_0594;
						}
					}
					else
					{
						obj = null;
					}
					obj = new RebarInfoSettings();
					goto IL_0594;
					IL_0594:
					RebarInfoSettings rebarInfoSettings = (RebarInfoSettings)obj;
					string value2;
					if (flag)
					{
						value2 = ((!bool_0) ? (rebarInfoSettings.TagBottomY ?? "Lớp dưới Y") : (rebarInfoSettings.TagBottomX ?? "Lớp dưới X"));
					}
					else
					{
						value2 = ((!bool_0) ? (rebarInfoSettings.TagTopY ?? "Lớp trên Y") : (rebarInfoSettings.TagTopX ?? "Lớp trên X"));
					}
					string value3 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					foreach (Rebar rebar in varyingRebarSetResult.Rebars)
					{
						if (string.IsNullOrEmpty(value3))
						{
							if (element_0.LevelId != ElementId.InvalidElementId && document_0.GetElement(element_0.LevelId) is Level level)
							{
								((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(level.Name);
							}
						}
						else
						{
							((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(value3);
						}
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(value2);
					}
					document_0.Regenerate();
					if ((floorRebarViewModel_0.SelectedOptionIndex != 3 || int_0 != 0) && document_0.ActiveView is ViewPlan)
					{
						SlabDrawingMode drawingMode = ((floorRebarViewModel_0.SelectedOptionIndex == 3) ? SlabDrawingMode.TwoLayers : ((!flag) ? SlabDrawingMode.Top : SlabDrawingMode.Bottom));
						SlabPresentationResult slabPresentationResult2 = SlabRebarPresentationHelper.Create(document_0, document_0.ActiveView, varyingRebarSetResult.Rebars.Select((Rebar r) => r.Id).ToList(), rebarInfoSettings, FloorRebarSettings.Load(), drawingMode);
						LogHelper.Log($"[FLOOR-REBAR-VARYING-2D] details={slabPresentationResult2.DetailItemCount}; bending={slabPresentationResult2.BendingDetailCount}; tags={slabPresentationResult2.TagCount}; warning={slabPresentationResult2.Warning}");
					}
					transaction.Commit();
					LogHelper.Log($"[FLOOR-REBAR-VARYING] success option={int_0}; bars={varyingRebarSetResult.BarCount}; sets={varyingRebarSetResult.SetCount}; varyingSets={varyingRebarSetResult.VaryingSetCount}; uniformSets={varyingRebarSetResult.UniformSetCount}; hooks={double_2:F0}/{double_3:F0}mm; ids=" + string.Join(",", varyingRebarSetResult.Rebars.Select((Rebar r) => r.Id.bqynAg4Pog4())));
					return true;
				}
				catch (Exception ex)
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
					LogHelper.Log($"[FLOOR-REBAR-VARYING] fallback option={int_0}; reason={ex.Message}");
					return false;
				}
			}
		}
		LogHelper.Log($"[FLOOR-REBAR-VARYING] fallback option={int_0}; reason={value}");
		return false;
	}

	private static void NrQizdF3yA5(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, FloorRebarHostContext floorRebarHostContext_0, double double_0, double double_1, double double_2, FloorRebarViewModel floorRebarViewModel_0, int int_0)
	{
		if (floorRebarViewModel_0.SelectedOptionIndex != 3 || int_0 != 0)
		{
			FamilySymbol familySymbol = QlUizp8vX1R(floorRebarViewModel_0, floorRebarHostContext_0, int_0);
			if (familySymbol == null)
			{
				TaskDialog.Show("HT Structural", "Chưa chọn Detail Item 2D phù hợp cho tab hiện tại.");
			}
			else
			{
				hH8iztCvMFM(document_0, familySymbol, element_0, xyz_0, xyz_1, xyz_2, double_0, double_1, double_2);
			}
		}
		if (!floorRebarViewModel_0.IsAutoTag)
		{
			return;
		}
		double double_3 = floorRebarViewModel_0.TagOffsetY;
		if (floorRebarViewModel_0.SelectedOptionIndex == 3)
		{
			double num = floorRebarViewModel_0.TagDistance2Layer / 2.0;
			if (int_0 == 1)
			{
				double_3 = num + floorRebarViewModel_0.TagOffsetY;
			}
			else if (int_0 == 0)
			{
				double_3 = 0.0 - num + floorRebarViewModel_0.TagOffsetY;
			}
		}
		RZIizzmMxQv(document_0, element_0, xyz_0, xyz_1, xyz_2, floorRebarViewModel_0.SelectedSlabTagType, floorRebarViewModel_0.TagOffsetX, double_3, bool_0: true);
	}

	private static FamilySymbol QlUizp8vX1R(FloorRebarViewModel floorRebarViewModel_0, FloorRebarHostContext floorRebarHostContext_0, int int_0)
	{
		if (floorRebarHostContext_0.HostMode != FloorRebarHostMode.VerticalWall)
		{
			if (floorRebarHostContext_0.HostMode != FloorRebarHostMode.SlopedSlab)
			{
				if (floorRebarViewModel_0.SelectedOptionIndex != 3)
				{
					return int_0 switch
					{
						0 => floorRebarViewModel_0.SelectedSlabBottomFamily, 
						1 => floorRebarViewModel_0.SelectedSlabTopFamily, 
						2 => floorRebarViewModel_0.SelectedSlabHatFamily, 
						_ => floorRebarViewModel_0.SelectedSlabBottomFamily, 
					};
				}
				return floorRebarViewModel_0.SelectedSlab2LayerFamily;
			}
			if (floorRebarViewModel_0.SelectedOptionIndex != 3)
			{
				return floorRebarViewModel_0.SelectedSlopedSlabFamily;
			}
			return floorRebarViewModel_0.SelectedSlopedSlab2LayerFamily;
		}
		if (floorRebarViewModel_0.SelectedOptionIndex == 3)
		{
			return floorRebarViewModel_0.SelectedWall2FaceFamily;
		}
		return floorRebarViewModel_0.SelectedWallFamily;
	}

	public static FamilyInstance hH8iztCvMFM(Document document_0, object object_1, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2)
	{
		FamilyPlacementType familyPlacementType = ((FamilySymbol)object_1).Family.FamilyPlacementType;
		if (familyPlacementType == FamilyPlacementType.ViewBased || familyPlacementType == FamilyPlacementType.CurveBasedDetail)
		{
			View activeView = document_0.ActiveView;
			XYZ xYZ = activeView.ViewDirection.Normalize();
			XYZ xYZ2 = activeView.Origin;
			try
			{
				if (activeView.SketchPlane != null)
				{
					xYZ2 = activeView.SketchPlane.GetPlane().Origin;
				}
			}
			catch
			{
			}
			if (activeView is ViewPlan && activeView.GenLevel != null)
			{
				xYZ2 = new XYZ(0.0, 0.0, activeView.GenLevel.ProjectElevation);
			}
			XYZ xYZ3 = xyz_0 - xYZ * (xyz_0 - xYZ2).DotProduct(xYZ);
			XYZ xYZ4 = xyz_1 - xYZ * xyz_1.DotProduct(xYZ);
			double length = xYZ4.GetLength();
			if (length >= 1E-06)
			{
				XYZ xYZ5 = xYZ4.Normalize();
				double length2 = (xyz_2 - xYZ * xyz_2.DotProduct(xYZ)).GetLength();
				double num = double_0 * length;
				double num2 = double_1 * length;
				double num3 = double_2 * length2;
				if (!((FamilySymbol)object_1).IsActive)
				{
					((FamilySymbol)object_1).Activate();
				}
				FamilyInstance familyInstance = null;
				if (familyPlacementType != FamilyPlacementType.CurveBasedDetail)
				{
					familyInstance = document_0.Create.NewFamilyInstance(xYZ3, (FamilySymbol)object_1, activeView);
					if (familyInstance != null)
					{
						double num4 = activeView.RightDirection.Normalize().AngleOnPlaneTo(xYZ5, xYZ);
						if (!(Math.Abs(num4) <= 0.001))
						{
							Line axis = Line.CreateBound(xYZ3, xYZ3 + xYZ);
							ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num4);
						}
					}
				}
				else
				{
					XYZ xYZ6 = xYZ3 - xYZ5 * num;
					XYZ xYZ7 = xYZ3 + xYZ5 * num2;
					if (xYZ6.DistanceTo(xYZ7) > 0.01)
					{
						familyInstance = document_0.Create.NewFamilyInstance(Line.CreateBound(xYZ6, xYZ7), (FamilySymbol)object_1, activeView);
					}
				}
				if (familyInstance == null)
				{
					return null;
				}
				JkMeVVIGy9o(familyInstance, "L1", num);
				JkMeVVIGy9o(familyInstance, "L2", num2);
				JkMeVVIGy9o(familyInstance, "S1", num3 / 2.0);
				JkMeVVIGy9o(familyInstance, "S2", num3 / 2.0);
				KiLeVniVhgc(familyInstance, BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS, element_0.Id.ToString());
				return familyInstance;
			}
			TaskDialog.Show("HT Structural", "Phương thanh thép đang vuông góc view nên không thể tạo Detail Item 2D.");
			return null;
		}
		TaskDialog.Show("HT Structural", $"Family '{((ElementType)object_1).FamilyName}: {((Element)object_1).Name}' không hỗ trợ đặt Detail Item trong view. " + "Hãy chọn family dạng View Based hoặc Curve Based Detail.");
		return null;
	}

	public static IndependentTag RZIizzmMxQv(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, object object_1, double double_0, double double_1, bool bool_0)
	{
		if (document_0 == null || element_0 == null || object_1 == null)
		{
			return null;
		}
		if (bool_0)
		{
			document_0.Regenerate();
		}
		Reference reference = null;
		try
		{
			dynamic subelements = ((dynamic)element_0).GetSubelements();
			if (subelements != null)
			{
				{
					IEnumerator enumerator = ((IEnumerable)subelements).GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							dynamic current = enumerator.Current;
							reference = current.GetReference();
						}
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
			}
		}
		catch
		{
		}
		if (reference == null)
		{
			reference = new Reference(element_0);
		}
		if (!((FamilySymbol)object_1).IsActive)
		{
			((FamilySymbol)object_1).Activate();
		}
		XYZ xYZ = xyz_0 + xyz_2 * double_1.UkxndTOb2wG() + xyz_1 * double_0.UkxndTOb2wG();
		IndependentTag independentTag = IndependentTag.Create(document_0, document_0.ActiveView.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
		if (independentTag == null)
		{
			return null;
		}
		independentTag.ChangeTypeId(((Element)object_1).Id);
		XYZ xYZ2 = document_0.ActiveView.ViewDirection.Normalize();
		XYZ xYZ3 = document_0.ActiveView.RightDirection.Normalize();
		XYZ xYZ4 = xyz_1 - xYZ2 * xyz_1.DotProduct(xYZ2);
		if (xYZ4.GetLength() > 1E-06)
		{
			double num = xYZ3.AngleOnPlaneTo(xYZ4.Normalize(), xYZ2);
			if (!(Math.Abs(num) <= 0.001))
			{
				Line axis = Line.CreateBound(xYZ, xYZ + xYZ2);
				ElementTransformUtils.RotateElement(document_0, independentTag.Id, axis, num);
			}
		}
		return independentTag;
	}

	private static void JkMeVVIGy9o(Element element_0, string string_0, double double_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(double_0);
		}
	}

	private static void KiLeVniVhgc(Element element_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(string_0);
		}
	}

	private static RebarBarType Y47eVs1cwwR(Document document_0, string string_0)
	{
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		return source.FirstOrDefault((RebarBarType t) => t.Name.Contains(string_0)) ?? source.FirstOrDefault();
	}

	public static void NSKeVH1Wcx0(Document document_0, bool bool_0 = true)
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(location))
			{
				return;
			}
			string directoryName = Path.GetDirectoryName(location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return;
			}
			string text = Path.Combine(directoryName, "Family", "04_FamilyThepSan");
			string text2 = null;
			if (Directory.Exists(text))
			{
				text2 = text;
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
				for (int i = 0; i < 5; i++)
				{
					if (directoryInfo == null)
					{
						break;
					}
					if (string.IsNullOrEmpty(directoryInfo.FullName))
					{
						break;
					}
					string text3 = Path.Combine(directoryInfo.FullName, "Family", "04_FamilyThepSan");
					if (Directory.Exists(text3))
					{
						text2 = text3;
						break;
					}
					directoryInfo = directoryInfo.Parent;
				}
			}
			if (text2 == null)
			{
				string text4 = "f:\\00_HtCode\\HtStructural\\Family\\04_FamilyThepSan";
				if (Directory.Exists(text4))
				{
					text2 = text4;
				}
			}
			if (text2 != null && Directory.Exists(text2))
			{
				string[] files = Directory.GetFiles(text2, "*.rfa");
				int num = 0;
				using (Transaction transaction = new Transaction(document_0, "Load Family Thep San"))
				{
					transaction.Start();
					string[] array = files;
					foreach (string text5 in array)
					{
						string wEYRAiW1h3Q = Path.GetFileNameWithoutExtension(text5);
						if (!new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().Any((Family x) => x.Name.Equals(wEYRAiW1h3Q, StringComparison.OrdinalIgnoreCase)) && document_0.LoadFamily(text5, new U4OG7nRAL8H880fADVPK(), out var _))
						{
							num++;
						}
					}
					transaction.Commit();
				}
				if (bool_0)
				{
					TaskDialog.Show("Thanh cong", $"Da load thanh cong {num} Family thep san moi.");
				}
			}
			else if (bool_0)
			{
				TaskDialog.Show("Loi", "Khong tim thay thu muc chua Family thep san.");
			}
		}
		catch (Exception ex)
		{
			if (bool_0)
			{
				TaskDialog.Show("Loi", "Khong the load Family: " + ex.Message);
			}
		}
	}

	private static FamilySymbol Gk2eVUbMD4W(Document document_0, string string_0)
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(location))
			{
				return null;
			}
			string directoryName = Path.GetDirectoryName(location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return null;
			}
			string text = Path.Combine(directoryName, "Family", "04_FamilyThepSan");
			string text2 = null;
			if (Directory.Exists(text))
			{
				text2 = text;
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
				for (int i = 0; i < 5; i++)
				{
					if (directoryInfo == null)
					{
						break;
					}
					if (string.IsNullOrEmpty(directoryInfo.FullName))
					{
						break;
					}
					string text3 = Path.Combine(directoryInfo.FullName, "Family", "04_FamilyThepSan");
					if (!Directory.Exists(text3))
					{
						directoryInfo = directoryInfo.Parent;
						continue;
					}
					text2 = text3;
					break;
				}
			}
			if (text2 == null)
			{
				string text4 = "f:\\00_HtCode\\HtStructural\\Family\\04_FamilyThepSan";
				if (Directory.Exists(text4))
				{
					text2 = text4;
				}
			}
			if (text2 != null && Directory.Exists(text2))
			{
				string text5 = Directory.GetFiles(text2, "*.rfa").FirstOrDefault((string f) => Path.GetFileNameWithoutExtension(f).Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (text5 != null && document_0.LoadFamily(text5, new U4OG7nRAL8H880fADVPK(), out var _))
				{
					return new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.FamilyName == string_0);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("AutoLoadSlabFamily Error: " + ex.Message);
		}
		return null;
	}

	internal static bool StHOVnQe9ggawThu7lIn()
	{
		return Djd3VJQeM0WM4dibejoS == null;
	}
}
