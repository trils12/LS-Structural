using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamSideBarRebarCreatorV2
{
	private readonly BeamDetailingViewModelV2 q4csmN4nsVZ;

	private readonly UIDocument rkxsmcYeiDp;

	private readonly Document U0ismTQU9Po;

	internal static object UM1bMVwCxXVHi93yootC;

	public BeamSideBarRebarCreatorV2(BeamDetailingViewModelV2 beamDetailingViewModelV2_1)
	{
		q4csmN4nsVZ = beamDetailingViewModelV2_1;
		if (beamDetailingViewModelV2_1 != null)
		{
			rkxsmcYeiDp = beamDetailingViewModelV2_1.UIDoc;
			U0ismTQU9Po = beamDetailingViewModelV2_1.Doc;
		}
	}

	public void zY3smmsuf7F(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		double num = 0.0032808398950131233;
		int num2 = rebarSetModel_0.StartSupportIndex;
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num3 >= q4csmN4nsVZ.Model.Spans.Count)
		{
			num3 = q4csmN4nsVZ.Model.Spans.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		int layerIndex = rebarSetModel_0.LayerIndex;
		List<Curve> list = new List<Curve>();
		Element element = null;
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		double num4 = 0.0;
		XYZ xYZ3 = null;
		for (int i = num2; i <= num3; i++)
		{
			BeamSpanModelV2 beamSpanModelV22 = q4csmN4nsVZ.Model.Spans[i];
			double num5 = beamSpanModelV22.Height;
			if (num5 <= 0.0 && beamSpanModelV22.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModelV22.BeamElement.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < q4csmN4nsVZ.SideBarMinHeight || beamSpanModelV22.BeamElement == null)
			{
				continue;
			}
			if (element == null)
			{
				element = beamSpanModelV22.BeamElement;
			}
			xYZ = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			if (beamSpanModelV22.BeamElement is FamilyInstance familyInstance)
			{
				xYZ2 = familyInstance.GetTransform().BasisY.Normalize();
			}
			else
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ4 = xYZ.CrossProduct(basisZ);
				if (xYZ4.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ4 = xYZ.CrossProduct(basisZ);
				}
				xYZ2 = xYZ4.Normalize();
			}
			double num6 = beamSpanModelV22.Width;
			double num7 = 0.0;
			if (!(num6 > 0.0))
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModelV22.BeamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModelV22.StartPoint, xYZ).Project(xYZ5);
					if (intersectionResult != null)
					{
						num7 = (xYZ5 - intersectionResult.XYZPoint).DotProduct(xYZ2);
					}
				}
			}
			catch
			{
			}
			q4csmN4nsVZ.fgYUl6Ijm52(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, xYZ2, out var double_1, out var double_2);
			if (!(double_2 <= double_1) && double_2 - double_1 > 0.01)
			{
				num6 = (double_2 - double_1) / num;
			}
			double num8 = q4csmN4nsVZ.tyeUlQjguT5(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, bool_20: true);
			double num9 = q4csmN4nsVZ.tyeUlQjguT5(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, bool_20: false);
			double num10 = (q4csmN4nsVZ.ConcreteCover + q4csmN4nsVZ.StirrupDiameter + (double)q4csmN4nsVZ.TopMainDiameter / 2.0) * num;
			double num11 = (q4csmN4nsVZ.ConcreteCover + q4csmN4nsVZ.StirrupDiameter + (double)q4csmN4nsVZ.BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(q4csmN4nsVZ.SideBarLayers + 1);
			double z = num12 - num14 * (double)layerIndex;
			double num15 = num6 * num;
			double num16 = q4csmN4nsVZ.ConcreteCover * num;
			double result = 8.0;
			double.TryParse(q4csmN4nsVZ.SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out result);
			double num17 = result * num;
			double num18 = double_0 * num;
			double num19 = num16 + num17 + num18 / 2.0;
			num4 = num15 - 2.0 * num19;
			double num20 = beamSpanModelV22.LeftSupportWidth * num;
			double num21 = beamSpanModelV22.RightSupportWidth * num;
			XYZ xYZ6 = beamSpanModelV22.StartPoint + xYZ * (num20 / 2.0);
			XYZ xYZ7 = beamSpanModelV22.EndPoint - xYZ * (num21 / 2.0);
			if (i == num2)
			{
				xYZ6 -= xYZ * (rebarSetModel_0.AnchorLeft * num);
			}
			if (i == num3)
			{
				xYZ7 += xYZ * (rebarSetModel_0.AnchorRight * num);
			}
			double num22 = num7 - num4 / 2.0;
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, z) + xYZ2 * num22;
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ2 * num22;
			if (xYZ3 != null && !(Math.Abs(xYZ6.Z - xYZ3.Z) * 304.8 > 50.5))
			{
				q4csmN4nsVZ.h5sUlG7x3IY(list, xYZ3, xYZ6);
			}
			q4csmN4nsVZ.h5sUlG7x3IY(list, xYZ6, xYZ7);
			xYZ3 = xYZ7;
		}
		if (list.Count == 0 || element == null)
		{
			return;
		}
		XYZ xYZ8 = xYZ2;
		if (xYZ8.IsZeroLength())
		{
			xYZ8 = new XYZ(0.0, 1.0, 0.0);
		}
		List<Curve> list2 = q4csmN4nsVZ.Vg7UlhCOYKr(list);
		if (list2.Count <= 0)
		{
			return;
		}
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ8, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num4 > 0.0)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num4, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				q4csmN4nsVZ.yvAUlyP0d2L(rebar, element, rebarSetModel_0);
				q4csmN4nsVZ.w9TUMCwg9Vv(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	public void HtJsmjShUwH(Document document_1, RebarSetModel rebarSetModel_0, double double_0)
	{
		double num = 0.0032808398950131233;
		string iZC3N5DyBgQ = q4csmN4nsVZ.SideBarTieDiameter;
		List<RebarBarType> source = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name == iZC3N5DyBgQ);
		if (rebarBarType == null)
		{
			double result = 0.0;
			if (double.TryParse(iZC3N5DyBgQ.Replace("D", "").Replace("T", "").Replace("F", "")
				.Trim(), out result) && result > 0.0)
			{
				double FMg3N1A5xdy = result * num;
				rebarBarType = source.FirstOrDefault((RebarBarType x) => Math.Abs(x.BarNominalDiameter - FMg3N1A5xdy) < 0.002);
			}
		}
		if (rebarBarType == null)
		{
			rebarBarType = source.FirstOrDefault();
		}
		if (rebarBarType == null)
		{
			return;
		}
		int num2 = rebarSetModel_0.StartSupportIndex;
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num3 >= q4csmN4nsVZ.Model.Spans.Count)
		{
			num3 = q4csmN4nsVZ.Model.Spans.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		int layerIndex = rebarSetModel_0.LayerIndex;
		for (int num4 = num2; num4 <= num3; num4++)
		{
			BeamSpanModelV2 beamSpanModelV22 = q4csmN4nsVZ.Model.Spans[num4];
			double num5 = beamSpanModelV22.Height;
			if (num5 <= 0.0 && beamSpanModelV22.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModelV22.BeamElement.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < q4csmN4nsVZ.SideBarMinHeight || beamSpanModelV22.BeamElement == null)
			{
				continue;
			}
			Element beamElement = beamSpanModelV22.BeamElement;
			XYZ xYZ = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			XYZ xYZ3 = xYZ2.Normalize();
			double num6 = beamSpanModelV22.Width;
			double num7 = 0.0;
			if (!(num6 > 0.0))
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModelV22.BeamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModelV22.StartPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num7 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			q4csmN4nsVZ.fgYUl6Ijm52(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, xYZ3, out var double_1, out var double_2);
			if (!(double_2 <= double_1) && double_2 - double_1 > 0.01)
			{
				num6 = (double_2 - double_1) / num;
			}
			double num8 = q4csmN4nsVZ.tyeUlQjguT5(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, bool_20: true);
			double num9 = q4csmN4nsVZ.tyeUlQjguT5(beamSpanModelV22.BeamElement, beamSpanModelV22.StartPoint, bool_20: false);
			double num10 = (q4csmN4nsVZ.ConcreteCover + q4csmN4nsVZ.StirrupDiameter + (double)q4csmN4nsVZ.TopMainDiameter / 2.0) * num;
			double num11 = (q4csmN4nsVZ.ConcreteCover + q4csmN4nsVZ.StirrupDiameter + (double)q4csmN4nsVZ.BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(q4csmN4nsVZ.SideBarLayers + 1);
			double z = num12 - num14 * (double)layerIndex;
			double num15 = num6 * num;
			double num16 = q4csmN4nsVZ.ConcreteCover * num;
			double num17 = 0.0;
			if (rebarBarType != null)
			{
				Parameter parameter = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null)
				{
					num17 = parameter.AsDouble();
				}
			}
			if (!(num17 > 0.0))
			{
				if (!double.TryParse(q4csmN4nsVZ.SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result2))
				{
					num17 = 10.0 / 381.0;
				}
				else
				{
					num17 = result2 / 304.8;
				}
			}
			double num18 = num16;
			double num19 = beamSpanModelV22.LeftSupportWidth * num;
			double num20 = beamSpanModelV22.RightSupportWidth * num;
			XYZ xYZ5 = beamSpanModelV22.StartPoint + xYZ * (num19 / 2.0);
			XYZ source2 = beamSpanModelV22.EndPoint - xYZ * (num20 / 2.0);
			double arrayLength = xYZ5.DistanceTo(source2);
			double spacing = q4csmN4nsVZ.SideBarTieSpacing * num;
			XYZ xYZ6 = new XYZ(xYZ5.X, xYZ5.Y, z) + xYZ3 * num7;
			double num21 = num15 / 2.0 - num18;
			XYZ xyz_ = xYZ6 - xYZ3 * num21;
			XYZ xyz_2 = xYZ6 + xYZ3 * num21;
			List<Curve> list = new List<Curve>();
			q4csmN4nsVZ.h5sUlG7x3IY(list, xyz_, xyz_2);
			RebarHookType rebarHookType = q4csmN4nsVZ.SideBarTieSelectedHook;
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135"));
			}
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			}
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, beamElement, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					q4csmN4nsVZ.yvAUlyP0d2L(rebar, beamElement, rebarSetModel_0, "ThepGia_Dai");
					q4csmN4nsVZ.w9TUMCwg9Vv(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	internal static bool DpJleFwCmlRw7ImYStmV()
	{
		return UM1bMVwCxXVHi93yootC == null;
	}
}
