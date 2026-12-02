using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class CurvedBeamRebarCreator
{
	private readonly Document c14emJpwKI7;

	internal static object CaUxQ0Qxsc7GdPmswnWJ;

	public CurvedBeamRebarCreator(Document document_1)
	{
		c14emJpwKI7 = document_1;
	}

	public void eiuexzyRvMN(CurvedBeamModel curvedBeamModel_0)
	{
		if (curvedBeamModel_0 == null || curvedBeamModel_0.BeamElement == null)
		{
			return;
		}
		Element beamElement = curvedBeamModel_0.BeamElement;
		List<Curve> list = new List<Curve>();
		if (curvedBeamModel_0.OrientedCurves == null || curvedBeamModel_0.OrientedCurves.Count <= 0)
		{
			if (!(beamElement.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
			{
				return;
			}
			list = z4pemTBFa2h(new List<Curve> { locationCurve.Curve });
		}
		else
		{
			list = z4pemTBFa2h(curvedBeamModel_0.OrientedCurves);
		}
		if (list.Count == 0)
		{
			return;
		}
		CompositeCurvePath compositeCurvePath2 = new CompositeCurvePath(list);
		double num = curvedBeamModel_0.Width * 0.0032808398950131233;
		double num2 = curvedBeamModel_0.Height * 0.0032808398950131233;
		double num3 = curvedBeamModel_0.Cover * 0.0032808398950131233;
		double num4 = PR6emmjhKO4(curvedBeamModel_0.StirrupDiameter) * 0.0032808398950131233;
		RebarBarType rebarBarType = PMLemjHenWf(curvedBeamModel_0.TopDiameter);
		RebarBarType rebarBarType2 = PMLemjHenWf(curvedBeamModel_0.BottomDiameter);
		RebarBarType rebarBarType3 = PMLemjHenWf(curvedBeamModel_0.SideDiameter);
		RebarBarType rebarBarType4 = PMLemjHenWf(curvedBeamModel_0.StirrupDiameter);
		if (rebarBarType == null || rebarBarType2 == null || rebarBarType4 == null)
		{
			return;
		}
		RebarHookType rebarHookType_ = tJiemNOqnYb(c14emJpwKI7);
		HDuemCU7ora(curvedBeamModel_0, num, num2, out var double_, out var double_2);
		bool isRebarConstrainedPlacementEnabled = true;
		try
		{
			isRebarConstrainedPlacementEnabled = RebarConstraintsManager.IsRebarConstrainedPlacementEnabled;
			RebarConstraintsManager.IsRebarConstrainedPlacementEnabled = false;
		}
		catch
		{
		}
		try
		{
			ClHemsiBxJQ(beamElement, compositeCurvePath2, rebarBarType4, rebarHookType_, num, num2, num3, curvedBeamModel_0, double_, double_2);
			sFXemVJsrf8(beamElement, compositeCurvePath2, rebarBarType, num, num2, num3, num4, bool_0: true, curvedBeamModel_0.TopCount, curvedBeamModel_0.TopDiameter, double_, double_2, curvedBeamModel_0);
			sFXemVJsrf8(beamElement, compositeCurvePath2, rebarBarType2, num, num2, num3, num4, bool_0: false, curvedBeamModel_0.BottomCount, curvedBeamModel_0.BottomDiameter, double_, double_2, curvedBeamModel_0);
			if (curvedBeamModel_0.CreateTopExtraBars && curvedBeamModel_0.TopExtraCount > 0)
			{
				RebarBarType barType = PMLemjHenWf(curvedBeamModel_0.TopExtraDiameter);
				CreateTopExtraBars(beamElement, compositeCurvePath2, barType, num, num2, num3, num4, double_, double_2, curvedBeamModel_0);
			}
			if (curvedBeamModel_0.CreateSideBars && curvedBeamModel_0.SideCount > 0 && rebarBarType3 != null)
			{
				CreateSideBars(beamElement, compositeCurvePath2, rebarBarType3, num, num2, num3, num4, curvedBeamModel_0, double_, double_2);
			}
		}
		finally
		{
			try
			{
				RebarConstraintsManager.IsRebarConstrainedPlacementEnabled = isRebarConstrainedPlacementEnabled;
			}
			catch
			{
			}
		}
	}

	private void sFXemVJsrf8(Element element_0, CompositeCurvePath compositeCurvePath_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, int int_0, string string_0, double double_4, double double_5, CurvedBeamModel curvedBeamModel_0)
	{
		if (int_0 <= 0)
		{
			return;
		}
		double num = PR6emmjhKO4(string_0) * 0.0032808398950131233;
		double num2 = double_2 + double_3 + num / 2.0;
		double double_6 = (bool_0 ? (double_1 / 2.0 - num2) : (0.0 - (double_1 / 2.0 - num2)));
		double num3 = double_0 / 2.0 - double_2 - double_3 - num / 2.0;
		if (!(num3 >= 0.0))
		{
			num3 = 0.0;
		}
		double double_7 = ((!bool_0) ? (curvedBeamModel_0.AnchorageLengthBottom * 0.0032808398950131233) : (curvedBeamModel_0.AnchorageLengthTop * 0.0032808398950131233));
		double double_8 = ((!bool_0) ? (curvedBeamModel_0.AnchorageExtensionBottom * 0.0032808398950131233) : (curvedBeamModel_0.AnchorageExtensionTop * 0.0032808398950131233));
		for (int i = 0; i < int_0; i++)
		{
			double double_9 = ((int_0 != 1) ? (0.0 - num3 + (double)i * (2.0 * num3) / (double)(int_0 - 1)) : 0.0);
			IList<Curve> list = TJOemHqKtod(compositeCurvePath_0, double_6, double_9, double_4, double_5, bool_0, curvedBeamModel_0.UseAnchorageHook, double_7, double_8, curvedBeamModel_0);
			if (list == null || list.Count == 0)
			{
				continue;
			}
			try
			{
				Rebar rebar = RebarApiCompat.CreateFreeForm(c14emJpwKI7, rebarBarType_0, element_0, list);
				if (rebar == null)
				{
					continue;
				}
				RebarApiCompat.YcaeVjCEqiq($"Rebar created successfully. UseAnchorageHook={curvedBeamModel_0.UseAnchorageHook}");
				if (curvedBeamModel_0.UseAnchorageHook)
				{
					try
					{
						RebarHookType rebarHookType = maCemc2L60w(c14emJpwKI7);
						RebarApiCompat.YcaeVjCEqiq(string.Format("GetLongitudinalHookType resolved: {0}", (rebarHookType == null) ? "null" : rebarHookType.Name));
						if (rebarHookType != null)
						{
							Curve curve = list[0];
							Curve curve2 = list[list.Count - 1];
							XYZ xyz_ = ((!(curve is Line)) ? curve.ComputeDerivatives(curve.GetEndParameter(0), normalized: false).BasisX.Normalize() : (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize());
							XYZ xyz_2 = ((!(curve2 is Line)) ? curve2.ComputeDerivatives(curve2.GetEndParameter(1), normalized: false).BasisX.Normalize() : (curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize());
							RebarApiCompat.O0ieVcqAf95(rebar, rebarHookType, xyz_, xyz_2, bool_0, bool_1: true, bool_2: true);
						}
					}
					catch (Exception ex)
					{
						RebarApiCompat.YcaeVjCEqiq("Error setting hooks on longitudinal rebar: " + ex.Message);
					}
				}
				c2jemPYpmcU(rebar, string_0, bool_0 ? "ThepChu_Tren" : "ThepChu_Duoi", curvedBeamModel_0);
			}
			catch (Exception ex2)
			{
				RebarApiCompat.YcaeVjCEqiq("CreateLongitudinalBars error", ex2);
				throw new Exception("Loi khi tao thep chu doc: " + ex2.Message, ex2);
			}
		}
	}

	private void CreateTopExtraBars(Element host, CompositeCurvePath path, RebarBarType barType, double bFt, double hFt, double coverFt, double double_0, double shiftZ, double shiftY, CurvedBeamModel model)
	{
		int topExtraCount = model.TopExtraCount;
		if (topExtraCount <= 0 || barType == null)
		{
			return;
		}
		double num = PR6emmjhKO4(model.TopExtraDiameter) * 0.0032808398950131233;
		double num2 = coverFt + double_0 + num / 2.0;
		double double_1 = hFt / 2.0 - num2 - 50.0 / 381.0;
		double num3 = bFt / 2.0 - coverFt - double_0 - num / 2.0;
		double num4 = model.TopExtraLengthFactor;
		if (model.UseCustomTopExtraLength)
		{
			double num5 = model.CustomTopExtraLength * 0.0032808398950131233;
			num4 = ((!(path.TotalLength <= 1E-06)) ? (num5 / path.TotalLength) : 0.0);
			if (num4 > 1.0)
			{
				num4 = 1.0;
			}
		}
		double double_2 = model.AnchorageLengthTop * 0.0032808398950131233;
		double double_3 = model.AnchorageExtensionTop * 0.0032808398950131233;
		for (int i = 0; i < topExtraCount; i++)
		{
			double double_4 = ((topExtraCount != 1) ? (0.0 - num3 + (double)i * (2.0 * num3) / (double)(topExtraCount - 1)) : 0.0);
			IList<Curve> list = vwKemUy8RWZ(path, double_1, double_4, shiftZ, shiftY, 0.0, num4, model.UseAnchorageHook, bool_1: false, bool_2: true, double_2, double_3, model);
			if (list != null && list.Count > 0)
			{
				try
				{
					Rebar rebar = RebarApiCompat.CreateFreeForm(c14emJpwKI7, barType, host, list);
					if (rebar != null)
					{
						if (model.UseAnchorageHook)
						{
							try
							{
								RebarHookType rebarHookType = maCemc2L60w(c14emJpwKI7);
								if (rebarHookType != null)
								{
									Curve curve = list[0];
									Curve curve2 = list[list.Count - 1];
									XYZ xyz_ = ((!(curve is Line)) ? curve.ComputeDerivatives(curve.GetEndParameter(0), normalized: false).BasisX.Normalize() : (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize());
									XYZ xyz_2 = ((curve2 is Line) ? (curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize() : curve2.ComputeDerivatives(curve2.GetEndParameter(1), normalized: false).BasisX.Normalize());
									RebarApiCompat.O0ieVcqAf95(rebar, rebarHookType, xyz_, xyz_2, bool_0: true, bool_1: true, bool_2: false);
								}
							}
							catch (Exception ex)
							{
								RebarApiCompat.YcaeVjCEqiq("Error setting hooks on Left Extra rebar: " + ex.Message);
							}
						}
						c2jemPYpmcU(rebar, model.TopExtraDiameter, "GiaCuong_GoiTrai", model);
					}
				}
				catch
				{
				}
			}
			IList<Curve> list2 = vwKemUy8RWZ(path, double_1, double_4, shiftZ, shiftY, 1.0 - num4, 1.0, bool_0: false, model.UseAnchorageHook, bool_2: true, double_2, double_3, model);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			try
			{
				Rebar rebar2 = RebarApiCompat.CreateFreeForm(c14emJpwKI7, barType, host, list2);
				if (rebar2 == null)
				{
					continue;
				}
				if (model.UseAnchorageHook)
				{
					try
					{
						RebarHookType rebarHookType2 = maCemc2L60w(c14emJpwKI7);
						if (rebarHookType2 != null)
						{
							Curve curve3 = list2[0];
							Curve curve4 = list2[list2.Count - 1];
							XYZ xyz_3 = ((!(curve3 is Line)) ? curve3.ComputeDerivatives(curve3.GetEndParameter(0), normalized: false).BasisX.Normalize() : (curve3.GetEndPoint(1) - curve3.GetEndPoint(0)).Normalize());
							XYZ xyz_4 = ((!(curve4 is Line)) ? curve4.ComputeDerivatives(curve4.GetEndParameter(1), normalized: false).BasisX.Normalize() : (curve4.GetEndPoint(1) - curve4.GetEndPoint(0)).Normalize());
							RebarApiCompat.O0ieVcqAf95(rebar2, rebarHookType2, xyz_3, xyz_4, bool_0: true, bool_1: false, bool_2: true);
						}
					}
					catch (Exception ex2)
					{
						RebarApiCompat.YcaeVjCEqiq("Error setting hooks on Right Extra rebar: " + ex2.Message);
					}
				}
				c2jemPYpmcU(rebar2, model.TopExtraDiameter, "GiaCuong_GoiPhai", model);
			}
			catch
			{
			}
		}
	}

	private void CreateSideBars(Element host, CompositeCurvePath path, RebarBarType barType, double bFt, double hFt, double coverFt, double double_0, CurvedBeamModel model, double shiftZ, double shiftY)
	{
		int num = model.SideCount / 2;
		if (num <= 0)
		{
			return;
		}
		double num2 = PR6emmjhKO4(model.SideDiameter) * 0.0032808398950131233;
		double num3 = PR6emmjhKO4(model.TopDiameter) * 0.0032808398950131233;
		double num4 = PR6emmjhKO4(model.BottomDiameter) * 0.0032808398950131233;
		double num5 = bFt / 2.0 - coverFt - double_0 - num2 / 2.0;
		if (!(num5 >= 0.0))
		{
			num5 = 0.0;
		}
		double num6 = hFt / 2.0 - coverFt - double_0 - num3 - num2 / 2.0;
		double num7 = 0.0 - (hFt / 2.0 - coverFt - double_0 - num4 - num2 / 2.0);
		if (!(num6 >= num7))
		{
			return;
		}
		for (int i = 1; i <= num; i++)
		{
			double double_1 = num7 + (double)i * (num6 - num7) / (double)(num + 1);
			IList<Curve> list = bWKemLRRRea(path, double_1, 0.0 - num5, shiftZ, shiftY, model);
			IList<Curve> list2 = bWKemLRRRea(path, double_1, num5, shiftZ, shiftY, model);
			if (list != null && list.Count > 0)
			{
				TOYemndLHov(host, list, barType, model.SideDiameter, "ThepHong_Trai", model);
			}
			if (list2 != null && list2.Count > 0)
			{
				TOYemndLHov(host, list2, barType, model.SideDiameter, "ThepHong_Phai", model);
			}
		}
	}

	private void TOYemndLHov(Element element_0, IList<Curve> ilist_0, RebarBarType rebarBarType_0, string string_0, string string_1, CurvedBeamModel curvedBeamModel_0)
	{
		try
		{
			Rebar rebar = RebarApiCompat.CreateFreeForm(c14emJpwKI7, rebarBarType_0, element_0, ilist_0);
			if (rebar != null)
			{
				c2jemPYpmcU(rebar, string_0, string_1, curvedBeamModel_0);
			}
		}
		catch (Exception ex)
		{
			RebarApiCompat.YcaeVjCEqiq("CreateSingleBar error", ex);
			throw new Exception("Loi khi tao thep gia doc: " + ex.Message, ex);
		}
	}

	private void ClHemsiBxJQ(Element element_0, CompositeCurvePath compositeCurvePath_0, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, double double_0, double double_1, double double_2, CurvedBeamModel curvedBeamModel_0, double double_3, double double_4)
	{
		double totalLength = compositeCurvePath_0.TotalLength;
		double stirrupZoneFactor = curvedBeamModel_0.StirrupZoneFactor;
		double num = curvedBeamModel_0.StirrupSpacingGoi * 0.0032808398950131233;
		double num2 = curvedBeamModel_0.StirrupSpacingNhip * 0.0032808398950131233;
		double num3 = 125.0 / 762.0;
		List<double> list = new List<double>();
		if (!curvedBeamModel_0.IsStirrupUniform)
		{
			double num4 = totalLength * stirrupZoneFactor;
			double num5 = totalLength * stirrupZoneFactor;
			double num6 = totalLength - num4 - num5;
			if (!(num6 >= 0.0))
			{
				num4 = (num5 = totalLength / 2.0);
				num6 = 0.0;
			}
			for (double num7 = num3; num7 <= num4; num7 += num)
			{
				list.Add(num7);
			}
			for (double num8 = num4 + num2; num8 < num4 + num6; num8 += num2)
			{
				list.Add(num8);
			}
			double num9 = totalLength - num3;
			for (double num10 = num4 + num6; num10 <= num9; num10 += num)
			{
				list.Add(num10);
			}
		}
		else
		{
			for (double num11 = num3; num11 <= totalLength - num3; num11 += num2)
			{
				list.Add(num11);
			}
		}
		double num12 = double_0 - 2.0 * double_2;
		double num13 = double_1 - 2.0 * double_2;
		if (num12 <= 0.0 || !(num13 > 0.0))
		{
			return;
		}
		bool flag = curvedBeamModel_0.CreateSideStirrups && curvedBeamModel_0.SideCount > 0;
		int num14 = curvedBeamModel_0.SideCount / 2;
		double num15 = PR6emmjhKO4(curvedBeamModel_0.StirrupDiameter) * 0.0032808398950131233;
		double num16 = PR6emmjhKO4(curvedBeamModel_0.SideDiameter) * 0.0032808398950131233;
		double num17 = PR6emmjhKO4(curvedBeamModel_0.TopDiameter) * 0.0032808398950131233;
		double num18 = PR6emmjhKO4(curvedBeamModel_0.BottomDiameter) * 0.0032808398950131233;
		double num19 = double_1 / 2.0 - double_2 - num15 - num17 - num16 / 2.0;
		double num20 = 0.0 - (double_1 / 2.0 - double_2 - num15 - num18 - num16 / 2.0);
		double num21 = ((!curvedBeamModel_0.InvertVector) ? 1.0 : (-1.0));
		foreach (double item in list)
		{
			XYZ xYZ = compositeCurvePath_0.gtKexkekw80(item);
			XYZ xYZ2 = compositeCurvePath_0.kCUexABEgWy(item);
			XYZ xYZ3 = xYZ2.CrossProduct(XYZ.BasisZ).Normalize();
			XYZ xYZ4 = xYZ3 * num21;
			XYZ xYZ5 = xYZ + double_3 * XYZ.BasisZ + double_4 * num21 * xYZ3;
			XYZ xYZ6 = xYZ5 - num12 / 2.0 * xYZ4 - num13 / 2.0 * XYZ.BasisZ;
			XYZ xYZ7 = xYZ5 + num12 / 2.0 * xYZ4 - num13 / 2.0 * XYZ.BasisZ;
			XYZ xYZ8 = xYZ5 + num12 / 2.0 * xYZ4 + num13 / 2.0 * XYZ.BasisZ;
			XYZ xYZ9 = xYZ5 - num12 / 2.0 * xYZ4 + num13 / 2.0 * XYZ.BasisZ;
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ6, xYZ7),
				Line.CreateBound(xYZ7, xYZ8),
				Line.CreateBound(xYZ8, xYZ9),
				Line.CreateBound(xYZ9, xYZ6)
			};
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(c14emJpwKI7, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_0, xYZ2, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					RebarApiCompat.VNueVTkZ7e9(rebar, "M_T1");
					c2jemPYpmcU(rebar, curvedBeamModel_0.StirrupDiameter, "DaiChinh", curvedBeamModel_0);
				}
			}
			catch
			{
			}
		}
		if (!flag || !(num19 > num20) || num14 <= 0)
		{
			return;
		}
		double num22 = curvedBeamModel_0.SideStirrupSpacing * 0.0032808398950131233;
		if (!(num22 > 0.0))
		{
			return;
		}
		List<double> list2 = new List<double>();
		for (double num23 = num3; num23 <= totalLength - num3; num23 += num22)
		{
			list2.Add(num23);
		}
		foreach (double item2 in list2)
		{
			XYZ xYZ10 = compositeCurvePath_0.gtKexkekw80(item2);
			XYZ xYZ11 = compositeCurvePath_0.kCUexABEgWy(item2);
			XYZ xYZ12 = xYZ11.CrossProduct(XYZ.BasisZ).Normalize();
			XYZ xYZ13 = xYZ12 * num21;
			XYZ xYZ14 = xYZ10 + double_3 * XYZ.BasisZ + double_4 * num21 * xYZ12;
			for (int i = 1; i <= num14; i++)
			{
				double num24 = num20 + (double)i * (num19 - num20) / (double)(num14 + 1) - 0.5 * num16;
				XYZ xYZ15 = xYZ14 + num24 * XYZ.BasisZ + num15 * xYZ11;
				XYZ endpoint = xYZ15 - num12 / 2.0 * xYZ13;
				XYZ endpoint2 = xYZ15 + num12 / 2.0 * xYZ13;
				List<Curve> curves2 = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				try
				{
					Rebar rebar2 = RebarApiCompat.CreateFromCurves(c14emJpwKI7, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_0, xYZ11, curves2, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null)
					{
						c2jemPYpmcU(rebar2, curvedBeamModel_0.StirrupDiameter, "DaiCLink", curvedBeamModel_0);
					}
				}
				catch
				{
				}
			}
		}
	}

	private IList<Curve> TJOemHqKtod(CompositeCurvePath compositeCurvePath_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, bool bool_1, double double_4, double double_5, CurvedBeamModel curvedBeamModel_0)
	{
		List<Curve> list = new List<Curve>();
		double num = ((!curvedBeamModel_0.InvertVector) ? 1.0 : (-1.0));
		double double_6 = (double_3 + double_1) * num;
		double double_7 = double_2 + double_0;
		try
		{
			List<Curve> list2 = z4pemTBFa2h(compositeCurvePath_0.Curves);
			if (list2.Count == 0)
			{
				return list;
			}
			List<Curve> list3 = oBeemZ9elTx(list2, double_6, double_7);
			if (list3.Count == 0)
			{
				return list;
			}
			if (!(double_5 <= 0.0))
			{
				Curve curve = list3[0];
				if (!(curve is Line line))
				{
					if (curve is Arc { Radius: var radius } arc)
					{
						double endParameter = arc.GetEndParameter(0);
						double endParameter2 = arc.GetEndParameter(1);
						double num2 = double_5 / radius;
						list3[0] = Arc.Create(arc.Center, radius, endParameter - num2, endParameter2, arc.XDirection, arc.YDirection);
					}
				}
				else
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ xYZ = (endPoint2 - endPoint).Normalize();
					list3[0] = Line.CreateBound(endPoint - xYZ * double_5, endPoint2);
				}
				Curve curve2 = list3[list3.Count - 1];
				if (!(curve2 is Line line2))
				{
					if (curve2 is Arc { Radius: var radius2 } arc2)
					{
						double endParameter3 = arc2.GetEndParameter(0);
						double endParameter4 = arc2.GetEndParameter(1);
						double num3 = double_5 / radius2;
						list3[list3.Count - 1] = Arc.Create(arc2.Center, radius2, endParameter3, endParameter4 + num3, arc2.XDirection, arc2.YDirection);
					}
				}
				else
				{
					XYZ endPoint3 = line2.GetEndPoint(0);
					XYZ endPoint4 = line2.GetEndPoint(1);
					XYZ xYZ2 = (endPoint4 - endPoint3).Normalize();
					list3[list3.Count - 1] = Line.CreateBound(endPoint3, endPoint4 + xYZ2 * double_5);
				}
			}
			list.AddRange(list3);
		}
		catch (Exception exception_)
		{
			RebarApiCompat.YcaeVjCEqiq("CreateLongitudinalCurveWithHooks error", exception_);
		}
		return list;
	}

	private IList<Curve> vwKemUy8RWZ(CompositeCurvePath compositeCurvePath_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0, bool bool_1, bool bool_2, double double_6, double double_7, CurvedBeamModel curvedBeamModel_0)
	{
		List<Curve> list = new List<Curve>();
		double num = ((!curvedBeamModel_0.InvertVector) ? 1.0 : (-1.0));
		double double_8 = (double_3 + double_1) * num;
		double double_9 = double_2 + double_0;
		try
		{
			List<Curve> list2 = z4pemTBFa2h(compositeCurvePath_0.Curves);
			if (list2.Count == 0)
			{
				return list;
			}
			List<Curve> list3 = oBeemZ9elTx(list2, double_8, double_9);
			if (list3.Count == 0)
			{
				return list;
			}
			List<Curve> list4 = USPem3eo4yN(list3, double_4, double_5);
			if (list4.Count == 0)
			{
				return list;
			}
			bool num2 = !(double_4 >= 0.001) && double_7 > 0.0;
			bool flag = !(double_5 <= 0.999) && double_7 > 0.0;
			if (num2)
			{
				Curve curve = list4[0];
				if (!(curve is Line line))
				{
					if (curve is Arc { Radius: var radius } arc)
					{
						double endParameter = arc.GetEndParameter(0);
						double endParameter2 = arc.GetEndParameter(1);
						double num3 = double_7 / radius;
						list4[0] = Arc.Create(arc.Center, radius, endParameter - num3, endParameter2, arc.XDirection, arc.YDirection);
					}
				}
				else
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ xYZ = (endPoint2 - endPoint).Normalize();
					list4[0] = Line.CreateBound(endPoint - xYZ * double_7, endPoint2);
				}
			}
			if (flag)
			{
				Curve curve2 = list4[list4.Count - 1];
				if (!(curve2 is Line line2))
				{
					if (curve2 is Arc { Radius: var radius2 } arc2)
					{
						double endParameter3 = arc2.GetEndParameter(0);
						double endParameter4 = arc2.GetEndParameter(1);
						double num4 = double_7 / radius2;
						list4[list4.Count - 1] = Arc.Create(arc2.Center, radius2, endParameter3, endParameter4 + num4, arc2.XDirection, arc2.YDirection);
					}
				}
				else
				{
					XYZ endPoint3 = line2.GetEndPoint(0);
					XYZ endPoint4 = line2.GetEndPoint(1);
					XYZ xYZ2 = (endPoint4 - endPoint3).Normalize();
					list4[list4.Count - 1] = Line.CreateBound(endPoint3, endPoint4 + xYZ2 * double_7);
				}
			}
			list.AddRange(list4);
		}
		catch (Exception exception_)
		{
			RebarApiCompat.YcaeVjCEqiq("CreateParallelSegmentCurvesWithHook error", exception_);
		}
		return list;
	}

	private IList<Curve> bWKemLRRRea(CompositeCurvePath compositeCurvePath_0, double double_0, double double_1, double double_2, double double_3, CurvedBeamModel curvedBeamModel_0)
	{
		List<Curve> list = new List<Curve>();
		double num = ((!curvedBeamModel_0.InvertVector) ? 1.0 : (-1.0));
		double num2 = (double_3 + double_1) * num;
		double num3 = double_2 + double_0;
		if (compositeCurvePath_0.Curves.Count == 1 && (compositeCurvePath_0.Curves[0] is Line || compositeCurvePath_0.Curves[0] is Arc))
		{
			Curve curve = compositeCurvePath_0.Curves[0];
			try
			{
				Curve curve2 = ((Math.Abs(num2) <= 1E-06) ? curve.Clone() : curve.CreateOffset(num2, XYZ.BasisZ));
				if (curve2 != null)
				{
					Curve curve3 = ((Math.Abs(num3) <= 1E-06) ? curve2 : curve2.CreateTransformed(Transform.CreateTranslation(num3 * XYZ.BasisZ)));
					if (curve3 != null)
					{
						list.Add(curve3);
						return list;
					}
				}
			}
			catch (Exception exception_)
			{
				RebarApiCompat.YcaeVjCEqiq("CreateParallelCurves primary path error, using sampling", exception_);
			}
		}
		try
		{
			int num4 = 20;
			if (compositeCurvePath_0.Curves.Count > 1)
			{
				num4 = 20 * compositeCurvePath_0.Curves.Count;
			}
			double totalLength = compositeCurvePath_0.TotalLength;
			XYZ[] array = new XYZ[num4 + 1];
			for (int i = 0; i <= num4; i++)
			{
				double double_4 = (double)i / (double)num4 * totalLength;
				XYZ xYZ = compositeCurvePath_0.gtKexkekw80(double_4);
				XYZ xYZ2 = compositeCurvePath_0.kCUexABEgWy(double_4).CrossProduct(XYZ.BasisZ).Normalize();
				array[i] = xYZ + num2 * xYZ2 + num3 * XYZ.BasisZ;
			}
			if (compositeCurvePath_0.Curves.Count != 1 || !(compositeCurvePath_0.Curves[0] is Line))
			{
				try
				{
					list.Add(HermiteSpline.Create(array.ToList(), periodic: false));
				}
				catch
				{
					for (int j = 0; j < num4; j++)
					{
						if (!array[j].IsAlmostEqualTo(array[j + 1]))
						{
							list.Add(Line.CreateBound(array[j], array[j + 1]));
						}
					}
				}
			}
			else
			{
				list.Add(Line.CreateBound(array[0], array[num4]));
			}
		}
		catch (Exception exception_2)
		{
			RebarApiCompat.YcaeVjCEqiq("CreateParallelCurves sampling error", exception_2);
		}
		return list;
	}

	public void HDuemCU7ora(CurvedBeamModel curvedBeamModel_0, double double_0, double double_1, out double double_2, out double double_3)
	{
		Element beamElement = curvedBeamModel_0.BeamElement;
		double_2 = 0.0;
		double_3 = 0.0;
		if (!(beamElement is FamilyInstance familyInstance))
		{
			return;
		}
		int num = ((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.AsInteger() ?? 1;
		double num2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.AsDouble() ?? 0.0;
		if (num != 0)
		{
			if (num == 2)
			{
				double_2 = double_1 / 2.0;
			}
		}
		else
		{
			double_2 = (0.0 - double_1) / 2.0;
		}
		double_2 += num2;
		int num3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.AsInteger() ?? 1;
		double num4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.AsDouble() ?? 0.0;
		if (num3 != 0)
		{
			if (num3 == 3)
			{
				double_3 = (0.0 - double_0) / 2.0;
			}
		}
		else
		{
			double_3 = double_0 / 2.0;
		}
		double_3 -= num4;
		try
		{
			if (!(beamElement.Location is LocationCurve { Curve: var curve }) || curve == null)
			{
				return;
			}
			double parameter = 0.5;
			XYZ UOiRzIRXyDk = curve.Evaluate(parameter, normalized: true);
			XYZ xYZ = curve.ComputeDerivatives(parameter, normalized: true).BasisX.Normalize();
			XYZ JviRzyipDPJ = xYZ.CrossProduct(XYZ.BasisZ).Normalize();
			double num5 = double_0 * 3.0;
			if (num5 < 5.0)
			{
				num5 = 5.0;
			}
			if (curvedBeamModel_0.UseCustomEdges && curvedBeamModel_0.CustomEdgeRef1 != null && curvedBeamModel_0.CustomEdgeRef2 != null)
			{
				Transform transform = familyInstance.GetTransform();
				Edge edge = beamElement.GetGeometryObjectFromReference(curvedBeamModel_0.CustomEdgeRef1) as Edge;
				Edge edge2 = beamElement.GetGeometryObjectFromReference(curvedBeamModel_0.CustomEdgeRef2) as Edge;
				if (edge != null && edge2 != null)
				{
					Curve curve_ = edge.AsCurve().CreateTransformed(transform);
					Curve curve_2 = edge2.AsCurve().CreateTransformed(transform);
					Curve object_ = SLjemlYgEWi(curve_);
					Curve object_2 = SLjemlYgEWi(curve_2);
					XYZ xYZ2 = new XYZ(UOiRzIRXyDk.X, UOiRzIRXyDk.Y, 0.0);
					XYZ xYZ3 = new XYZ(JviRzyipDPJ.X, JviRzyipDPJ.Y, 0.0).Normalize();
					Line curve_3 = Line.CreateBound(xYZ2 - num5 * xYZ3, xYZ2 + num5 * xYZ3);
					XYZ xYZ4 = RYGemi9w7pP(curve_3, object_);
					XYZ xYZ5 = RYGemi9w7pP(curve_3, object_2);
					if (xYZ4 != null && xYZ5 != null)
					{
						double num6 = (xYZ4 - xYZ2).DotProduct(xYZ3);
						double num7 = (xYZ5 - xYZ2).DotProduct(xYZ3);
						double_3 = (num6 + num7) / 2.0;
						return;
					}
				}
			}
			Solid solid = UbaemMA5FjB(beamElement);
			if (!(solid != null) || !(solid.Volume > 1E-06))
			{
				return;
			}
			Line curve_4 = Line.CreateBound(UOiRzIRXyDk - num5 * JviRzyipDPJ, UOiRzIRXyDk + num5 * JviRzyipDPJ);
			List<XYZ> list = sUOemersKN2(solid, curve_4);
			if (list.Count >= 2)
			{
				List<(XYZ, double)> source = list.Select((XYZ p) => (p, (p - UOiRzIRXyDk).DotProduct(JviRzyipDPJ))).OrderBy(((XYZ giao, double proj) x) => x.proj).ToList();
				double item = source.First().Item2;
				double item2 = source.Last().Item2;
				double_3 = (item + item2) / 2.0;
			}
		}
		catch (Exception exception_)
		{
			RebarApiCompat.YcaeVjCEqiq("GetBeamJustificationsAndOffsets ray-casting override error", exception_);
		}
	}

	private static XYZ RYGemi9w7pP(Curve curve_0, object object_1)
	{
		try
		{
			IntersectionResultArray intersectionResultArray = null;
			SetComparisonResult setComparisonResult = SetComparisonResult.Disjoint;
			List<MethodInfo> source = (from m in typeof(Curve).GetMethods()
				where m.Name == "Intersect"
				select m).ToList();
			MethodInfo methodInfo = source.FirstOrDefault((MethodInfo m) => m.GetParameters().Length == 3);
			if (!(methodInfo != null))
			{
				MethodInfo methodInfo2 = source.FirstOrDefault((MethodInfo m) => m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType.IsByRef);
				if (methodInfo2 != null)
				{
					object[] array = new object[2] { object_1, intersectionResultArray };
					setComparisonResult = (SetComparisonResult)methodInfo2.Invoke(curve_0, array);
					intersectionResultArray = array[1] as IntersectionResultArray;
				}
			}
			else
			{
				Type type = typeof(Curve).Assembly.GetType("Autodesk.Revit.DB.CurveIntersectResultOption");
				object obj = ((type != null) ? Enum.ToObject(type, 0) : null);
				if (obj != null)
				{
					object[] array2 = new object[3] { object_1, obj, intersectionResultArray };
					setComparisonResult = (SetComparisonResult)methodInfo.Invoke(curve_0, array2);
					intersectionResultArray = array2[2] as IntersectionResultArray;
				}
			}
			if (setComparisonResult == SetComparisonResult.Overlap && intersectionResultArray != null && intersectionResultArray.Size > 0)
			{
				double num = double.MaxValue;
				XYZ result = null;
				XYZ endPoint = curve_0.GetEndPoint(0);
				foreach (IntersectionResult item in intersectionResultArray)
				{
					double num2 = endPoint.DistanceTo(item.XYZPoint);
					if (num2 < num)
					{
						num = num2;
						result = item.XYZPoint;
					}
				}
				return result;
			}
		}
		catch (Exception exception_)
		{
			RebarApiCompat.YcaeVjCEqiq("GetFirstIntersectionPoint reflection error", exception_);
		}
		return null;
	}

	private static List<XYZ> sUOemersKN2(Solid solid_0, Curve curve_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (Face face in solid_0.Faces)
		{
			if (face.Intersect(curve_0, out var results) != SetComparisonResult.Overlap || results == null)
			{
				continue;
			}
			foreach (IntersectionResult PWoRzWxHosd in results)
			{
				if (!list.Any((XYZ p) => p.IsAlmostEqualTo(PWoRzWxHosd.XYZPoint)))
				{
					list.Add(PWoRzWxHosd.XYZPoint);
				}
			}
		}
		return list;
	}

	private static Curve SLjemlYgEWi(Curve curve_0)
	{
		if (curve_0 is Line line)
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			return Line.CreateBound(new XYZ(endPoint.X, endPoint.Y, 0.0), new XYZ(endPoint2.X, endPoint2.Y, 0.0));
		}
		if (!(curve_0 is Arc arc))
		{
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			List<XYZ> list = new List<XYZ>();
			for (int i = 0; i <= 20; i++)
			{
				double parameter = endParameter + (double)i / 20.0 * (endParameter2 - endParameter);
				XYZ xYZ = curve_0.Evaluate(parameter, normalized: false);
				list.Add(new XYZ(xYZ.X, xYZ.Y, 0.0));
			}
			try
			{
				return HermiteSpline.Create(list, periodic: false);
			}
			catch
			{
				return curve_0.Clone();
			}
		}
		XYZ endPoint3 = arc.GetEndPoint(0);
		XYZ endPoint4 = arc.GetEndPoint(1);
		XYZ xYZ2 = arc.Evaluate(0.5, normalized: true);
		return Arc.Create(new XYZ(endPoint3.X, endPoint3.Y, 0.0), new XYZ(endPoint4.X, endPoint4.Y, 0.0), new XYZ(xYZ2.X, xYZ2.Y, 0.0));
	}

	private Solid UbaemMA5FjB(Element element_0)
	{
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = false
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			return ieIem9yo06G(geometryElement);
		}
		return null;
	}

	private Solid ieIem9yo06G(GeometryElement geometryElement_0)
	{
		Solid result = null;
		double num = 0.0;
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					Solid solid2 = ieIem9yo06G(instanceGeometry);
					if (solid2 != null && solid2.Volume > num)
					{
						num = solid2.Volume;
						result = solid2;
					}
				}
			}
			else if (solid.Volume > num)
			{
				num = solid.Volume;
				result = solid;
			}
		}
		return result;
	}

	private double pZ5emxnjE40(Solid solid_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		double num = double_0;
		Line curve = Line.CreateBound(xyz_0, xyz_0 + xyz_1 * double_0);
		foreach (Face face in solid_0.Faces)
		{
			if (face.Intersect(curve, out var results) != SetComparisonResult.Overlap || results == null)
			{
				continue;
			}
			foreach (IntersectionResult item in results)
			{
				double num2 = xyz_0.DistanceTo(item.XYZPoint);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	private double PR6emmjhKO4(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (double.TryParse(string_0.Replace("D", "").Replace("T", "").Replace("Φ", "")
				.Replace("d", "")
				.Trim(), out var result))
			{
				return result;
			}
			return 16.0;
		}
		return 16.0;
	}

	private RebarBarType PMLemjHenWf(string string_0)
	{
		double aJfRz59ipHE = PR6emmjhKO4(string_0) * 0.0032808398950131233;
		return new FilteredElementCollector(c14emJpwKI7).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - aJfRz59ipHE) < 0.005) ?? new FilteredElementCollector(c14emJpwKI7).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
	}

	private RebarHookType tJiemNOqnYb(Document document_1)
	{
		List<RebarHookType> source = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		return source.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") || x.Name.Contains("Stirrup/Tie")) ?? source.FirstOrDefault((RebarHookType x) => x.Style == RebarStyle.StirrupTie) ?? source.FirstOrDefault();
	}

	private RebarHookType maCemc2L60w(Document document_1)
	{
		List<RebarHookType> source = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		return source.FirstOrDefault((RebarHookType x) => x.Name.Contains("90") && !x.Name.Contains("135")) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("Standard") || x.Name.Contains("Hook") || x.Name.Contains("Standard Hook")) ?? source.FirstOrDefault((RebarHookType x) => x.Style == RebarStyle.Standard) ?? source.FirstOrDefault();
	}

	private List<Curve> z4pemTBFa2h(IList<Curve> ilist_0)
	{
		List<Curve> list = new List<Curve>();
		if (ilist_0 != null)
		{
			foreach (Curve item in ilist_0)
			{
				if (!(item == null))
				{
					if (item is Line || item is Arc)
					{
						list.Add(item.Clone());
					}
					else
					{
						XYZ xYZ = item.Evaluate(0.0, normalized: true);
						XYZ xYZ2 = item.Evaluate(0.5, normalized: true);
						XYZ xYZ3 = item.Evaluate(1.0, normalized: true);
						XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
						XYZ source = (xYZ3 - xYZ2).Normalize();
						if (Math.Abs(xYZ4.DotProduct(source)) <= 0.99999)
						{
							try
							{
								list.Add(Arc.Create(xYZ, xYZ3, xYZ2));
							}
							catch
							{
								list.Add(item.Clone());
							}
						}
						else
						{
							list.Add(Line.CreateBound(xYZ, xYZ3));
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private List<Curve> USPem3eo4yN(List<Curve> list_0, double double_0, double double_1)
	{
		List<Curve> list = new List<Curve>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		double num = list_0.Sum((Curve c) => c.Length);
		double num2 = double_0 * num;
		double num3 = double_1 * num;
		double num4 = 0.0;
		foreach (Curve item in list_0)
		{
			double length = item.Length;
			double num5 = num4 + length;
			if (!(num5 <= num2) && num4 < num3)
			{
				double num6 = Math.Max(0.0, (num2 - num4) / length);
				double num7 = Math.Min(1.0, (num3 - num4) / length);
				if (num6 >= 1E-05 || !(num7 > 0.99999))
				{
					if (!(item is Line line))
					{
						if (item is Arc arc)
						{
							XYZ end = arc.Evaluate(num6, normalized: true);
							XYZ end2 = arc.Evaluate(num7, normalized: true);
							XYZ pointOnArc = arc.Evaluate((num6 + num7) / 2.0, normalized: true);
							list.Add(Arc.Create(end, end2, pointOnArc));
						}
					}
					else
					{
						XYZ endpoint = line.Evaluate(num6, normalized: true);
						XYZ endpoint2 = line.Evaluate(num7, normalized: true);
						list.Add(Line.CreateBound(endpoint, endpoint2));
					}
				}
				else
				{
					list.Add(item.Clone());
				}
			}
			num4 = num5;
		}
		return list;
	}

	private List<Curve> oBeemZ9elTx(List<Curve> list_0, double double_0, double double_1)
	{
		List<Curve> list = new List<Curve>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		int count = list_0.Count;
		XYZ[] array = new XYZ[count + 1];
		for (int i = 0; i <= count; i++)
		{
			if (i != 0)
			{
				if (i != count)
				{
					XYZ endPoint = list_0[i].GetEndPoint(0);
					XYZ xYZ = (endPoint - list_0[i - 1].Evaluate(0.99, normalized: true)).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
					XYZ xYZ2 = (list_0[i].Evaluate(0.01, normalized: true) - endPoint).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
					XYZ xYZ3 = (xYZ + xYZ2).Normalize();
					double num = xYZ.DotProduct(xYZ2);
					if (!(num >= -0.99))
					{
						num = -0.99;
					}
					double num2 = Math.Sqrt((1.0 + num) / 2.0);
					if (!(num2 >= 0.1))
					{
						num2 = 0.1;
					}
					double num3 = double_0 / num2;
					array[i] = endPoint + num3 * xYZ3 + double_1 * XYZ.BasisZ;
				}
				else
				{
					XYZ endPoint = list_0[count - 1].GetEndPoint(1);
					XYZ xYZ4 = (endPoint - list_0[count - 1].Evaluate(0.99, normalized: true)).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
					array[i] = endPoint + double_0 * xYZ4 + double_1 * XYZ.BasisZ;
				}
			}
			else
			{
				XYZ endPoint = list_0[0].GetEndPoint(0);
				XYZ xYZ4 = (list_0[0].Evaluate(0.01, normalized: true) - endPoint).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				array[i] = endPoint + double_0 * xYZ4 + double_1 * XYZ.BasisZ;
			}
		}
		for (int j = 0; j < count; j++)
		{
			Curve curve = list_0[j];
			XYZ xYZ5 = array[j];
			XYZ xYZ6 = array[j + 1];
			if (!(curve is Line))
			{
				if (!(curve is Arc arc))
				{
					list.Add(Line.CreateBound(xYZ5, xYZ6));
					continue;
				}
				XYZ xYZ7 = arc.Evaluate(0.5, normalized: true);
				XYZ xYZ8 = arc.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				XYZ pointOnArc = xYZ7 + double_0 * xYZ8 + double_1 * XYZ.BasisZ;
				try
				{
					list.Add(Arc.Create(xYZ5, xYZ6, pointOnArc));
				}
				catch
				{
					list.Add(Line.CreateBound(xYZ5, xYZ6));
				}
			}
			else
			{
				list.Add(Line.CreateBound(xYZ5, xYZ6));
			}
		}
		return list;
	}

	private void c2jemPYpmcU(Rebar rebar_0, string string_0, string string_1, CurvedBeamModel curvedBeamModel_0)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(curvedBeamModel_0.Partition))
			{
				rebar_0.LookupParameter("Partition")?.Set(curvedBeamModel_0.Partition);
			}
			((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_1);
			rebar_0.LookupParameter("HT_REBAR_DIRECTION")?.Set("Curved");
		}
		catch (Exception exception_)
		{
			RebarApiCompat.YcaeVjCEqiq("FinalizeRebar parameter error", exception_);
		}
		View activeView = c14emJpwKI7.ActiveView;
		if (!(activeView is View3D view3D))
		{
			return;
		}
		if (curvedBeamModel_0.Enable3DViewOverrides)
		{
			try
			{
				rebar_0.SetUnobscuredInView(view3D, unobscured: true);
			}
			catch (Exception exception_2)
			{
				RebarApiCompat.YcaeVjCEqiq("SetUnobscuredInView error", exception_2);
			}
			try
			{
				rebar_0.GetType().GetMethod("SetSolidInView", new Type[2]
				{
					typeof(View3D),
					typeof(bool)
				})?.Invoke(rebar_0, new object[2] { view3D, true });
			}
			catch (Exception exception_3)
			{
				RebarApiCompat.YcaeVjCEqiq("SetSolidInView error", exception_3);
			}
		}
		if (!curvedBeamModel_0.EnableColorByDiameter)
		{
			return;
		}
		try
		{
			Color color = eD7emRbkdX3(string_0);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(c14emJpwKI7).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			}
			activeView.SetElementOverrides(rebar_0.Id, overrideGraphicSettings);
		}
		catch (Exception exception_4)
		{
			RebarApiCompat.YcaeVjCEqiq("SetElementOverrides color error", exception_4);
		}
	}

	private Color eD7emRbkdX3(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			byte[][] array = new byte[8][]
			{
				new byte[3] { 235, 64, 52 },
				new byte[3] { 52, 131, 235 },
				new byte[3] { 46, 184, 87 },
				new byte[3] { 201, 52, 235 },
				new byte[3] { 235, 147, 52 },
				new byte[3] { 52, 211, 235 },
				new byte[3] { 184, 115, 51 },
				new byte[3] { 128, 0, 128 }
			};
			int num = Math.Abs(string_0.GetHashCode());
			byte[] array2 = array[num % array.Length];
			return new Color(array2[0], array2[1], array2[2]);
		}
		return new Color(128, 128, 128);
	}

	internal static bool NyF1AnQxH9As6h3UjKwO()
	{
		return CaUxQ0Qxsc7GdPmswnWJ == null;
	}
}
