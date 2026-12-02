using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Slab.StairDetailing;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RampSlabRebarCreator
{
	private readonly Document GxsiY52HBrN;

	private static object PynM4BQixENcmhZ0c6II;

	public RampSlabRebarCreator(Document document_1)
	{
		GxsiY52HBrN = document_1;
	}

	public List<Rebar> GiSiYX1nbq5(Element element_0, RampSlabDetailingModel rampSlabDetailingModel_0, RampSlabGeometryInfo rampSlabGeometryInfo_0, List<XYZ> list_0)
	{
		List<Rebar> list = new List<Rebar>();
		RampSlabInfo currentSlab = rampSlabDetailingModel_0.CurrentSlab;
		if (currentSlab == null || element_0 == null)
		{
			return list;
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0035;
			}
		}
		else
		{
			obj = null;
		}
		obj = "RS";
		goto IL_0035;
		IL_0126:
		object obj2;
		XYZ xYZ = (XYZ)obj2;
		if (xYZ.IsZeroLength())
		{
			xYZ = XYZ.BasisX;
		}
		object obj3;
		if (rampSlabGeometryInfo_0 != null)
		{
			obj3 = rampSlabGeometryInfo_0.TransDir;
			if (obj3 != null)
			{
				goto IL_0146;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = XYZ.BasisY;
		goto IL_0146;
		IL_0035:
		string string_ = (string)obj;
		double num = currentSlab.Thickness.UkxndTOb2wG();
		double num2 = rampSlabDetailingModel_0.TopCover.UkxndTOb2wG();
		double num3 = rampSlabDetailingModel_0.BottomCover.UkxndTOb2wG();
		double num4 = rampSlabDetailingModel_0.SideCover.UkxndTOb2wG();
		RebarBarType rebarBarType = StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.TopMainBarDiameter);
		RebarBarType rebarBarType2 = StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.BotMainBarDiameter);
		RebarBarType rebarBarType3 = StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.DistBarDiameter);
		if (rebarBarType == null || rebarBarType2 == null || rebarBarType3 == null)
		{
			RebarBarType rebarBarType4 = new FilteredElementCollector(GxsiY52HBrN).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
			if (rebarBarType4 != null)
			{
				if (rebarBarType == null)
				{
					rebarBarType = rebarBarType4;
				}
				if (rebarBarType2 == null)
				{
					rebarBarType2 = rebarBarType4;
				}
				if (rebarBarType3 == null)
				{
					rebarBarType3 = rebarBarType4;
				}
			}
		}
		if (rebarBarType == null || rebarBarType2 == null || rebarBarType3 == null)
		{
			return list;
		}
		if (rampSlabGeometryInfo_0 != null)
		{
			obj2 = rampSlabGeometryInfo_0.LongDir;
			if (obj2 != null)
			{
				goto IL_0126;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = XYZ.BasisX;
		goto IL_0126;
		IL_0146:
		XYZ xYZ2 = (XYZ)obj3;
		if (xYZ2.IsZeroLength() || xYZ2.GetLength() < 0.0001)
		{
			xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).Normalize();
		}
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		foreach (Solid item in SlabGeometryHelper.V9KnF9ORWXd(element_0))
		{
			if (item == null || item.Volume < 1E-06)
			{
				continue;
			}
			foreach (Edge edge in item.Edges)
			{
				XYZ[] array = new XYZ[2]
				{
					edge.AsCurve().GetEndPoint(0),
					edge.AsCurve().GetEndPoint(1)
				};
				for (int i = 0; i < array.Length; i++)
				{
					double val = (array[i] - list_0[0]).DotProduct(xYZ2);
					num5 = Math.Min(num5, val);
					num6 = Math.Max(num6, val);
				}
			}
		}
		double num7;
		if (num6 <= num5)
		{
			num7 = ((currentSlab.Width <= 100.0) ? 9.84 : currentSlab.Width.UkxndTOb2wG());
		}
		else
		{
			num7 = num6 - num5;
		}
		double num8 = num5 + num4;
		double num9 = num6 - num4;
		double num10 = num9 - num8;
		if (!(num10 >= 0.1))
		{
			num10 = num7;
		}
		double num11 = currentSlab.TopMainBarSpacing.UkxndTOb2wG();
		double double_ = currentSlab.TopHookLength.UkxndTOb2wG();
		double num12 = rebarBarType?.BarModelDiameter ?? 0.045;
		double num13 = rebarBarType3?.BarModelDiameter ?? 0.033;
		double double_2 = ((!currentSlab.IsTopLongInside) ? (num2 + num12 / 2.0) : (num2 + num13 + num12 / 2.0));
		List<Curve> list2 = Vy2iY0Z1400(list_0, num, double_2, double_, xYZ, currentSlab, rampSlabDetailingModel_0);
		if (list2.Count > 0)
		{
			XYZ wUgRovdZ42i = xYZ2 * num8;
			List<Curve> curves = list2.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(wUgRovdZ42i))).ToList();
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType, null, null, element_0, xYZ2, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					bool flag = false;
					try
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor != null)
						{
							shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num11, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							flag = true;
						}
					}
					catch
					{
					}
					StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar, string_, rampSlabDetailingModel_0.Comments);
					list.Add(rebar);
					if (!flag)
					{
						int num14 = Math.Max(2, (int)Math.Floor(num10 / num11) + 1);
						double num15 = num10 / (double)Math.Max(1, num14 - 1);
						for (int num16 = 1; num16 < num14; num16++)
						{
							double num17 = num8 + (double)num16 * num15;
							XYZ rIPRoGg8MPq = xYZ2 * num17;
							List<Curve> curves2 = list2.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(rIPRoGg8MPq))).ToList();
							Rebar rebar2 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType, null, null, element_0, xYZ2, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar2 != null)
							{
								StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar2, string_, rampSlabDetailingModel_0.Comments);
								list.Add(rebar2);
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		double num18 = currentSlab.BotMainBarSpacing.UkxndTOb2wG();
		double double_3 = currentSlab.BotHookLength.UkxndTOb2wG();
		double num19 = rebarBarType2?.BarModelDiameter ?? 0.045;
		double double_4 = ((!currentSlab.IsBotLongInside) ? (num3 + num19 / 2.0) : (num3 + num13 + num19 / 2.0));
		List<Curve> list3 = nYAiY2uxynd(list_0, num, double_4, double_3, xYZ, currentSlab, rampSlabDetailingModel_0);
		if (list3.Count > 0)
		{
			XYZ mXFRow6hGUN = xYZ2 * num8;
			List<Curve> curves3 = list3.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(mXFRow6hGUN))).ToList();
			try
			{
				Rebar rebar3 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType2, null, null, element_0, xYZ2, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar3 != null)
				{
					bool flag2 = false;
					try
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar3.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor2 != null)
						{
							shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num18, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							flag2 = true;
						}
					}
					catch
					{
					}
					StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar3, string_, rampSlabDetailingModel_0.Comments);
					list.Add(rebar3);
					if (!flag2)
					{
						int num20 = Math.Max(2, (int)Math.Floor(num10 / num18) + 1);
						double num21 = num10 / (double)Math.Max(1, num20 - 1);
						for (int num22 = 1; num22 < num20; num22++)
						{
							double num23 = num8 + (double)num22 * num21;
							XYZ f9WRo6MEYBQ = xYZ2 * num23;
							List<Curve> curves4 = list3.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(f9WRo6MEYBQ))).ToList();
							Rebar rebar4 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType2, null, null, element_0, xYZ2, curves4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar4 != null)
							{
								StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar4, string_, rampSlabDetailingModel_0.Comments);
								list.Add(rebar4);
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		double double_5 = currentSlab.DistBarSpacing.UkxndTOb2wG();
		List<Rebar> collection = ausiYyaIIey(element_0, currentSlab, rampSlabDetailingModel_0, list_0, rebarBarType3, xYZ2, num8, num9, num, num2, num3, double_5, string_);
		list.AddRange(collection);
		if (rampSlabDetailingModel_0.IsCreateUBar)
		{
			RebarBarType rebarBarType_ = StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, rampSlabDetailingModel_0.UBarDiameter) ?? rebarBarType3;
			List<Rebar> collection2 = w3EiYWbZHgE(element_0, rampSlabDetailingModel_0, list_0, rebarBarType_, xYZ2, num8, num9, num, num2, num3, string_);
			list.AddRange(collection2);
		}
		return list;
	}

	private List<Curve> Vy2iY0Z1400(List<XYZ> list_0, double double_0, double double_1, double double_2, XYZ xyz_0, RampSlabInfo rampSlabInfo_0, RampSlabDetailingModel rampSlabDetailingModel_0)
	{
		List<Curve> list = new List<Curve>();
		int num = list_0.Count - 1;
		if (num >= 1)
		{
			List<XYZ> list2 = new List<XYZ>();
			List<XYZ> list3 = new List<XYZ>();
			for (int i = 0; i < num; i++)
			{
				XYZ xYZ = (list_0[i + 1] - list_0[i]).Normalize();
				list2.Add(xYZ);
				XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).CrossProduct(xYZ).Normalize();
				if (!(xYZ2.Z <= 0.0))
				{
					xYZ2 = -xYZ2;
				}
				list3.Add(xYZ2);
			}
			List<XYZ> list4 = new List<XYZ>();
			list4.Add(list_0[0] + list3[0] * double_1);
			for (int j = 0; j < num - 1; j++)
			{
				XYZ xyz_1 = list_0[j] + list3[j] * double_1;
				XYZ xYZ3 = list_0[j + 1] + list3[j + 1] * double_1;
				XYZ xYZ4 = K2xiY8wktdk(xyz_1, list2[j], xYZ3, list2[j + 1], xyz_0);
				list4.Add(xYZ4 ?? xYZ3);
			}
			list4.Add(list_0[num] + list3[num - 1] * double_1);
			double num2 = ((!rampSlabInfo_0.AutoCalcLongAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.TopBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
			double num3 = Math.Max(0.35, ((rampSlabInfo_0.TopHookLength <= 0.0) ? 250.0 : rampSlabInfo_0.TopHookLength).UkxndTOb2wG());
			double num4 = ((!rampSlabInfo_0.AutoCalcLongAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.BotFootingWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
			double num5 = Math.Max(0.35, ((rampSlabInfo_0.BotHookLength <= 0.0) ? 250.0 : rampSlabInfo_0.BotHookLength).UkxndTOb2wG());
			XYZ xYZ5 = ((Math.Abs(list2[0].Z) <= 0.01) ? (-list2[0]) : (-new XYZ(list2[0].X, list2[0].Y, 0.0).Normalize()));
			if (num2 <= 0.01)
			{
				XYZ xyz_2 = list4[0] + XYZ.BasisZ * (0.0 - num3);
				m7YiYfTjehj(list, xyz_2, list4[0]);
			}
			else
			{
				XYZ xYZ6 = list4[0] + xYZ5 * num2;
				XYZ xyz_3 = xYZ6 + XYZ.BasisZ * (0.0 - num3);
				m7YiYfTjehj(list, xyz_3, xYZ6);
				m7YiYfTjehj(list, xYZ6, list4[0]);
			}
			for (int k = 0; k < list4.Count - 1; k++)
			{
				m7YiYfTjehj(list, list4[k], list4[k + 1]);
			}
			XYZ xYZ7 = ((Math.Abs(list2.Last().Z) <= 0.01) ? list2.Last() : new XYZ(list2.Last().X, list2.Last().Y, 0.0).Normalize());
			if (num4 <= 0.01)
			{
				XYZ xyz_4 = list4.Last() + XYZ.BasisZ * (0.0 - num5);
				m7YiYfTjehj(list, list4.Last(), xyz_4);
			}
			else
			{
				XYZ xYZ8 = list4.Last() + xYZ7 * num4;
				XYZ xyz_5 = xYZ8 + XYZ.BasisZ * (0.0 - num5);
				m7YiYfTjehj(list, list4.Last(), xYZ8);
				m7YiYfTjehj(list, xYZ8, xyz_5);
			}
			return rVfiYIC2SU3(list);
		}
		return list;
	}

	private List<Curve> nYAiY2uxynd(List<XYZ> list_0, double double_0, double double_1, double double_2, XYZ xyz_0, RampSlabInfo rampSlabInfo_0, RampSlabDetailingModel rampSlabDetailingModel_0)
	{
		List<Curve> list = new List<Curve>();
		int num = list_0.Count - 1;
		if (num >= 1)
		{
			List<XYZ> list2 = new List<XYZ>();
			List<XYZ> list3 = new List<XYZ>();
			for (int i = 0; i < num; i++)
			{
				XYZ xYZ = (list_0[i + 1] - list_0[i]).Normalize();
				list2.Add(xYZ);
				XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).CrossProduct(xYZ).Normalize();
				if (!(xYZ2.Z <= 0.0))
				{
					xYZ2 = -xYZ2;
				}
				list3.Add(xYZ2);
			}
			double num2 = double_0 - double_1;
			List<XYZ> list4 = new List<XYZ>();
			list4.Add(list_0[0] + list3[0] * num2);
			for (int j = 0; j < num - 1; j++)
			{
				XYZ xyz_1 = list_0[j] + list3[j] * num2;
				XYZ xYZ3 = list_0[j + 1] + list3[j + 1] * num2;
				XYZ xYZ4 = K2xiY8wktdk(xyz_1, list2[j], xYZ3, list2[j + 1], xyz_0);
				list4.Add(xYZ4 ?? xYZ3);
			}
			list4.Add(list_0[num] + list3[num - 1] * num2);
			double num3 = ((!rampSlabInfo_0.AutoCalcLongAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.TopBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
			double num4 = Math.Max(0.35, ((rampSlabInfo_0.TopHookLength <= 0.0) ? 250.0 : rampSlabInfo_0.TopHookLength).UkxndTOb2wG());
			double num5 = ((!rampSlabInfo_0.AutoCalcLongAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.BotFootingWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
			XYZ xYZ5 = ((Math.Abs(list2[0].Z) <= 0.01) ? (-list2[0]) : (-new XYZ(list2[0].X, list2[0].Y, 0.0).Normalize()));
			if (num3 <= 0.01)
			{
				XYZ xyz_2 = ((!rampSlabInfo_0.InvertBotHookDirection) ? (list4[0] + XYZ.BasisZ * num4) : (list4[0] + XYZ.BasisZ * (0.0 - num4)));
				m7YiYfTjehj(list, xyz_2, list4[0]);
			}
			else
			{
				XYZ xYZ6 = list4[0] + xYZ5 * num3;
				XYZ xyz_3 = ((!rampSlabInfo_0.InvertBotHookDirection) ? (xYZ6 + XYZ.BasisZ * num4) : (xYZ6 + XYZ.BasisZ * (0.0 - num4)));
				m7YiYfTjehj(list, xyz_3, xYZ6);
				m7YiYfTjehj(list, xYZ6, list4[0]);
			}
			for (int k = 0; k < list4.Count - 1; k++)
			{
				m7YiYfTjehj(list, list4[k], list4[k + 1]);
			}
			XYZ xYZ7 = ((Math.Abs(list2.Last().Z) <= 0.01) ? list2.Last() : new XYZ(list2.Last().X, list2.Last().Y, 0.0).Normalize());
			if (num5 > 0.01)
			{
				XYZ xyz_4 = list4.Last() + xYZ7 * num5;
				m7YiYfTjehj(list, list4.Last(), xyz_4);
			}
			return rVfiYIC2SU3(list);
		}
		return list;
	}

	private static void m7YiYfTjehj(List<Curve> list_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (xyz_0 != null && xyz_1 != null && list_0 != null && xyz_0.DistanceTo(xyz_1) >= 0.005)
		{
			list_0.Add(Line.CreateBound(xyz_0, xyz_1));
		}
	}

	private static List<Curve> rVfiYIC2SU3(IList<Curve> ilist_0)
	{
		List<Curve> list = new List<Curve>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		List<Curve> list2 = new List<Curve>();
		foreach (Curve item in ilist_0)
		{
			if (item != null && item.Length > 0.006)
			{
				list2.Add(item);
			}
		}
		if (list2.Count != 0)
		{
			Curve curve = list2[0];
			for (int i = 1; i < list2.Count; i++)
			{
				Curve curve2 = list2[i];
				if (curve is Line line && curve2 is Line line2)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ endPoint3 = line2.GetEndPoint(0);
					XYZ endPoint4 = line2.GetEndPoint(1);
					if (endPoint2.DistanceTo(endPoint3) < 0.01)
					{
						XYZ xYZ = (endPoint2 - endPoint).Normalize();
						XYZ source = (endPoint4 - endPoint3).Normalize();
						if (xYZ.DotProduct(source) > 0.9998)
						{
							curve = Line.CreateBound(endPoint, endPoint4);
							continue;
						}
					}
				}
				list.Add(curve);
				curve = curve2;
			}
			list.Add(curve);
			return list;
		}
		return list;
	}

	private List<Rebar> ausiYyaIIey(Element element_0, RampSlabInfo rampSlabInfo_0, RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, RebarBarType rebarBarType_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		List<Rebar> list = new List<Rebar>();
		int num = list_0.Count - 1;
		for (int i = 0; i < num; i++)
		{
			XYZ xYZ = list_0[i];
			XYZ xYZ2 = list_0[i + 1];
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = XYZ.BasisZ.CrossProduct(xYZ3).CrossProduct(xYZ3).Normalize();
			if (!(xYZ4.Z <= 0.0))
			{
				xYZ4 = -xYZ4;
			}
			double num2 = xYZ.DistanceTo(xYZ2);
			double num3 = Math.Max(0.5, num2 - 0.2);
			double num4 = ((rampSlabInfo_0.TopMainBarDiameter == null) ? ((double?)null) : StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, rampSlabInfo_0.TopMainBarDiameter)?.BarModelDiameter) ?? 0.045;
			double num5 = ((rampSlabInfo_0.BotMainBarDiameter == null) ? ((double?)null) : StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, rampSlabInfo_0.BotMainBarDiameter)?.BarModelDiameter) ?? 0.045;
			double num6 = rebarBarType_0?.BarModelDiameter ?? 0.033;
			double num7 = ((!rampSlabInfo_0.IsTopLongInside) ? (double_3 + num4 + num6 / 2.0) : (double_3 + num6 / 2.0));
			double num8 = ((!rampSlabInfo_0.IsBotLongInside) ? (double_2 - double_4 - num5 - num6 / 2.0) : (double_2 - double_4 - num6 / 2.0));
			XYZ xYZ5 = xYZ + xYZ3 * 0.1;
			XYZ xyz_1 = xYZ5 + xYZ4 * num7;
			List<Curve> list2 = hOtiYStcatr(xyz_1, xyz_0, double_0, double_1, rampSlabInfo_0, rampSlabDetailingModel_0, xYZ4, bool_0: true);
			if (list2.Count > 0)
			{
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xYZ3, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						bool flag = false;
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
							if (shapeDrivenAccessor != null)
							{
								shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_5, num3, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								flag = true;
							}
						}
						catch
						{
						}
						StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar, string_0, rampSlabDetailingModel_0.Comments);
						list.Add(rebar);
						if (!flag)
						{
							int num9 = Math.Max(1, (int)Math.Floor(num3 / double_5));
							double num10 = num3 / (double)Math.Max(1, num9);
							for (int j = 1; j <= num9; j++)
							{
								XYZ xyz_2 = xYZ5 + xYZ3 * ((double)j * num10) + xYZ4 * num7;
								List<Curve> curves = hOtiYStcatr(xyz_2, xyz_0, double_0, double_1, rampSlabInfo_0, rampSlabDetailingModel_0, xYZ4, bool_0: true);
								Rebar rebar2 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xYZ3, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar2 != null)
								{
									StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar2, string_0, rampSlabDetailingModel_0.Comments);
									list.Add(rebar2);
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			XYZ xyz_3 = xYZ5 + xYZ4 * num8;
			List<Curve> list3 = hOtiYStcatr(xyz_3, xyz_0, double_0, double_1, rampSlabInfo_0, rampSlabDetailingModel_0, -xYZ4, bool_0: false);
			if (list3.Count <= 0)
			{
				continue;
			}
			try
			{
				Rebar rebar3 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xYZ3, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar3 == null)
				{
					continue;
				}
				bool flag2 = false;
				try
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar3.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor2 != null)
					{
						shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(double_5, num3, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						flag2 = true;
					}
				}
				catch
				{
				}
				StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar3, string_0, rampSlabDetailingModel_0.Comments);
				list.Add(rebar3);
				if (flag2)
				{
					continue;
				}
				int num11 = Math.Max(1, (int)Math.Floor(num3 / double_5));
				double num12 = num3 / (double)Math.Max(1, num11);
				for (int k = 1; k <= num11; k++)
				{
					XYZ xyz_4 = xYZ5 + xYZ3 * ((double)k * num12) + xYZ4 * num8;
					List<Curve> curves2 = hOtiYStcatr(xyz_4, xyz_0, double_0, double_1, rampSlabInfo_0, rampSlabDetailingModel_0, -xYZ4, bool_0: false);
					Rebar rebar4 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xYZ3, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar4 != null)
					{
						StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar4, string_0, rampSlabDetailingModel_0.Comments);
						list.Add(rebar4);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private List<Curve> hOtiYStcatr(XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, RampSlabInfo rampSlabInfo_0, RampSlabDetailingModel rampSlabDetailingModel_0, XYZ xyz_2, bool bool_0)
	{
		List<Curve> list = new List<Curve>();
		XYZ xYZ = xyz_0 + xyz_1 * double_0;
		XYZ xYZ2 = xyz_0 + xyz_1 * double_1;
		double num = ((!bool_0) ? Math.Max(0.35, ((rampSlabInfo_0.SideHookBotLength <= 0.0) ? 200.0 : rampSlabInfo_0.SideHookBotLength).UkxndTOb2wG()) : Math.Max(0.35, ((rampSlabInfo_0.SideHookTopLength <= 0.0) ? 200.0 : rampSlabInfo_0.SideHookTopLength).UkxndTOb2wG()));
		double num2 = ((!rampSlabInfo_0.AutoCalcSideAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.LeftBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
		double num3 = ((!rampSlabInfo_0.AutoCalcSideAnchorage) ? 0.0 : Math.Max(0.5, (rampSlabInfo_0.RightBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()));
		if (rampSlabInfo_0.LeftEdgeType == RampEdgeSupportType.WallHook || rampSlabInfo_0.LeftEdgeType == RampEdgeSupportType.BeamHook)
		{
			if (num2 <= 0.01)
			{
				XYZ xyz_3 = xYZ + xyz_2 * num;
				m7YiYfTjehj(list, xyz_3, xYZ);
			}
			else
			{
				XYZ xYZ3 = xYZ - xyz_1 * num2;
				XYZ xyz_4 = xYZ3 + xyz_2 * num;
				m7YiYfTjehj(list, xyz_4, xYZ3);
				m7YiYfTjehj(list, xYZ3, xYZ);
			}
		}
		else if (rampSlabInfo_0.LeftEdgeType == RampEdgeSupportType.FreeEdgeHairpin)
		{
			XYZ xyz_5 = xYZ + xyz_2 * (num * 0.6);
			m7YiYfTjehj(list, xyz_5, xYZ);
		}
		m7YiYfTjehj(list, xYZ, xYZ2);
		if (rampSlabInfo_0.RightEdgeType == RampEdgeSupportType.WallHook || rampSlabInfo_0.RightEdgeType == RampEdgeSupportType.BeamHook)
		{
			if (num3 <= 0.01)
			{
				XYZ xyz_6 = xYZ2 + xyz_2 * num;
				m7YiYfTjehj(list, xYZ2, xyz_6);
			}
			else
			{
				XYZ xYZ4 = xYZ2 + xyz_1 * num3;
				XYZ xyz_7 = xYZ4 + xyz_2 * num;
				m7YiYfTjehj(list, xYZ2, xYZ4);
				m7YiYfTjehj(list, xYZ4, xyz_7);
			}
		}
		else if (rampSlabInfo_0.RightEdgeType == RampEdgeSupportType.FreeEdgeHairpin)
		{
			XYZ xyz_8 = xYZ2 + xyz_2 * (num * 0.6);
			m7YiYfTjehj(list, xYZ2, xyz_8);
		}
		return rVfiYIC2SU3(list);
	}

	private List<Rebar> w3EiYWbZHgE(Element element_0, RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, RebarBarType rebarBarType_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0)
	{
		List<Rebar> list = new List<Rebar>();
		RampSlabInfo currentSlab = rampSlabDetailingModel_0.CurrentSlab;
		double num = Math.Max(0.5, ((rampSlabDetailingModel_0.UBarSpacingL <= 0.0) ? 1000.0 : rampSlabDetailingModel_0.UBarSpacingL).UkxndTOb2wG());
		Math.Max(0.5, ((rampSlabDetailingModel_0.UBarSpacingW <= 0.0) ? 1000.0 : rampSlabDetailingModel_0.UBarSpacingW).UkxndTOb2wG());
		double num2 = Math.Max(0.25, ((rampSlabDetailingModel_0.UBarLegLength <= 0.0) ? 100.0 : rampSlabDetailingModel_0.UBarLegLength).UkxndTOb2wG());
		double num3 = Math.Max(0.35, ((rampSlabDetailingModel_0.HatTopWidth <= 0.0) ? 140.0 : rampSlabDetailingModel_0.HatTopWidth).UkxndTOb2wG()) / 2.0;
		int num4 = list_0.Count - 1;
		for (int i = 0; i < num4; i++)
		{
			XYZ xYZ = list_0[i];
			XYZ xYZ2 = list_0[i + 1];
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = XYZ.BasisZ.CrossProduct(xYZ3).CrossProduct(xYZ3).Normalize();
			if (!(xYZ4.Z <= 0.0))
			{
				xYZ4 = -xYZ4;
			}
			double num5 = xYZ.DistanceTo(xYZ2);
			int num6 = Math.Max(1, (int)Math.Floor(num5 / num));
			double num7 = num5 / (double)(num6 + 1);
			double num8 = double_1 - double_0;
			double num9 = ((currentSlab != null && currentSlab.TopMainBarDiameter != null) ? StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.TopMainBarDiameter)?.BarModelDiameter : ((double?)null)) ?? 0.045;
			double num10 = ((currentSlab != null && currentSlab.BotMainBarDiameter != null) ? StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.BotMainBarDiameter)?.BarModelDiameter : ((double?)null)) ?? 0.045;
			double num11 = ((currentSlab != null && currentSlab.DistBarDiameter != null) ? StairRebarUtils.qolntMdKUT6(GxsiY52HBrN, currentSlab.DistBarDiameter)?.BarModelDiameter : ((double?)null)) ?? 0.033;
			double num12 = rebarBarType_0?.BarModelDiameter ?? 0.026;
			double num13 = double_3 + num9 + num11 + num12 / 2.0;
			double num14 = num9 + num11;
			double num15 = num10 + num11;
			double num16 = ((!rampSlabDetailingModel_0.AutoCalcChairHeight) ? rampSlabDetailingModel_0.ChairHeight.UkxndTOb2wG() : Math.Max(0.1, double_2 - double_3 - double_4 - num14 - num15 - num12));
			double num17 = num13 + num16;
			double num18 = Math.Max(0.5, ((rampSlabDetailingModel_0.UBarSpacingW <= 0.0) ? 600.0 : rampSlabDetailingModel_0.UBarSpacingW).UkxndTOb2wG());
			for (int j = 1; j <= num6; j++)
			{
				XYZ xYZ5 = xYZ + xYZ3 * ((double)j * num7) + xyz_0 * double_0;
				XYZ xYZ6 = xYZ5 + xYZ4 * num13;
				XYZ xYZ7 = xYZ5 + xYZ4 * num17;
				List<Curve> list2 = new List<Curve>();
				if (rampSlabDetailingModel_0.SpacerType == null || !rampSlabDetailingModel_0.SpacerType.Contains("C"))
				{
					XYZ endpoint = xYZ7 - xYZ3 * (num3 + num2);
					XYZ xYZ8 = xYZ7 - xYZ3 * num3;
					XYZ xYZ9 = xYZ6 - xYZ3 * num3;
					XYZ xYZ10 = xYZ6 + xYZ3 * num3;
					XYZ xYZ11 = xYZ7 + xYZ3 * num3;
					XYZ endpoint2 = xYZ7 + xYZ3 * (num3 + num2);
					list2.Add(Line.CreateBound(endpoint, xYZ8));
					list2.Add(Line.CreateBound(xYZ8, xYZ9));
					list2.Add(Line.CreateBound(xYZ9, xYZ10));
					list2.Add(Line.CreateBound(xYZ10, xYZ11));
					list2.Add(Line.CreateBound(xYZ11, endpoint2));
				}
				else
				{
					XYZ endpoint3 = xYZ6 + xYZ3 * num2;
					XYZ xYZ12 = xYZ6;
					XYZ xYZ13 = xYZ7;
					XYZ endpoint4 = xYZ7 + xYZ3 * num2;
					list2.Add(Line.CreateBound(endpoint3, xYZ12));
					list2.Add(Line.CreateBound(xYZ12, xYZ13));
					list2.Add(Line.CreateBound(xYZ13, endpoint4));
				}
				List<Curve> list3 = rVfiYIC2SU3(list2);
				if (list3.Count < 3)
				{
					continue;
				}
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xyz_0, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar == null)
					{
						continue;
					}
					bool flag = false;
					try
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor != null)
						{
							shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num18, num8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							flag = true;
						}
					}
					catch
					{
					}
					StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar, string_0, rampSlabDetailingModel_0.Comments);
					list.Add(rebar);
					if (flag)
					{
						continue;
					}
					int num19 = Math.Max(1, (int)Math.Floor(num8 / num18));
					double num20 = num8 / (double)Math.Max(1, num19);
					for (int k = 1; k <= num19; k++)
					{
						XYZ zUeRoXamMNX = xyz_0 * ((double)k * num20);
						List<Curve> curves = list3.Select((Curve c) => c.CreateTransformed(Transform.CreateTranslation(zUeRoXamMNX))).ToList();
						Rebar rebar2 = RebarApiCompat.CreateFromCurves(GxsiY52HBrN, RebarStyle.Standard, rebarBarType_0, null, null, element_0, xyz_0, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar2 != null)
						{
							StairRebarUtils.cxBntmJcGYd(GxsiY52HBrN, rebar2, string_0, rampSlabDetailingModel_0.Comments);
							list.Add(rebar2);
						}
					}
				}
				catch
				{
				}
			}
		}
		return list;
	}

	private static XYZ K2xiY8wktdk(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4)
	{
		if (xyz_4 == null || xyz_4.IsZeroLength())
		{
			xyz_4 = XYZ.BasisX;
		}
		double num = xyz_1.DotProduct(xyz_4);
		double z = xyz_1.Z;
		double num2 = xyz_3.DotProduct(xyz_4);
		double z2 = xyz_3.Z;
		double num3 = num * (0.0 - z2) - z * (0.0 - num2);
		if (Math.Abs(num3) >= 1E-06)
		{
			double num4 = (xyz_2 - xyz_0).DotProduct(xyz_4);
			double num5 = xyz_2.Z - xyz_0.Z;
			double num6 = (num4 * (0.0 - z2) - num5 * (0.0 - num2)) / num3;
			return xyz_0 + xyz_1 * num6;
		}
		return xyz_2;
	}

	internal static bool jLYUU5QimOnAcbOcuixb()
	{
		return PynM4BQixENcmhZ0c6II == null;
	}
}
