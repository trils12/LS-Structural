using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamSideBarRebarCreator
{
	private readonly BeamDetailingViewModel e6tsU4BAK7Q;

	private readonly UIDocument TRisUoGD9CJ;

	private readonly Document tgKsUkgFreY;

	private static object dES7NxwHXbm6AWqvLnVE;

	public BeamSideBarRebarCreator(BeamDetailingViewModel beamDetailingViewModel_1)
	{
		e6tsU4BAK7Q = beamDetailingViewModel_1;
		if (beamDetailingViewModel_1 != null)
		{
			TRisUoGD9CJ = beamDetailingViewModel_1.UIDoc;
			tgKsUkgFreY = beamDetailingViewModel_1.Doc;
		}
	}

	public void z8IsUKDSLqb(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		double num = 0.0032808398950131233;
		int num2 = rebarSetModel_0.StartSupportIndex;
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num3 >= e6tsU4BAK7Q.Model.Spans.Count)
		{
			num3 = e6tsU4BAK7Q.Model.Spans.Count - 1;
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
			BeamSpanModel beamSpanModel = e6tsU4BAK7Q.Model.Spans[i];
			double num5 = beamSpanModel.Height;
			if (num5 <= 0.0 && beamSpanModel.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModel.BeamElement.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < e6tsU4BAK7Q.SideBarMinHeight || beamSpanModel.BeamElement == null)
			{
				continue;
			}
			if (element == null)
			{
				element = beamSpanModel.BeamElement;
			}
			xYZ = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			if (beamSpanModel.BeamElement is FamilyInstance familyInstance)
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
			double num6 = beamSpanModel.Width;
			double num7 = 0.0;
			if (!(num6 > 0.0))
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModel.BeamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModel.StartPoint, xYZ).Project(xYZ5);
					if (intersectionResult != null)
					{
						num7 = (xYZ5 - intersectionResult.XYZPoint).DotProduct(xYZ2);
					}
				}
			}
			catch
			{
			}
			e6tsU4BAK7Q.aJLskRWMOER(beamSpanModel.BeamElement, beamSpanModel.StartPoint, xYZ2, out var double_1, out var double_2);
			if (!(double_2 <= double_1) && double_2 - double_1 > 0.01)
			{
				num6 = (double_2 - double_1) / num;
			}
			double num8 = e6tsU4BAK7Q.EvyskPMET2f(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_89: true);
			double num9 = e6tsU4BAK7Q.EvyskPMET2f(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_89: false);
			double num10 = (e6tsU4BAK7Q.ConcreteCover + e6tsU4BAK7Q.StirrupDiameter + (double)e6tsU4BAK7Q.TopMainDiameter / 2.0) * num;
			double num11 = (e6tsU4BAK7Q.ConcreteCover + e6tsU4BAK7Q.StirrupDiameter + (double)e6tsU4BAK7Q.BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(e6tsU4BAK7Q.SideBarLayers + 1);
			double z = num12 - num14 * (double)layerIndex;
			double num15 = num6 * num;
			double num16 = e6tsU4BAK7Q.ConcreteCover * num;
			double result = 8.0;
			double.TryParse(e6tsU4BAK7Q.SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out result);
			double num17 = result * num;
			double num18 = double_0 * num;
			double num19 = num16 + num17 + num18 / 2.0;
			num4 = num15 - 2.0 * num19;
			double num20 = beamSpanModel.LeftSupportWidth * num;
			double num21 = beamSpanModel.RightSupportWidth * num;
			XYZ xYZ6 = beamSpanModel.StartPoint + xYZ * (num20 / 2.0);
			XYZ xYZ7 = beamSpanModel.EndPoint - xYZ * (num21 / 2.0);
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
				e6tsU4BAK7Q.TakskTbj96l(list, xYZ3, xYZ6);
			}
			e6tsU4BAK7Q.TakskTbj96l(list, xYZ6, xYZ7);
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
		List<Curve> list2 = e6tsU4BAK7Q.qf1sk3Obcv3(list);
		if (list2.Count <= 0)
		{
			return;
		}
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ8, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num4 > 0.0)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num4, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				e6tsU4BAK7Q.Kgtsk63BMBM(rebar, element, rebarSetModel_0);
				e6tsU4BAK7Q.PblsAHpuoPD(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Rl2sUE9wBJs(Document document_0, RebarSetModel rebarSetModel_0, double double_0)
	{
		double num = 0.0032808398950131233;
		string nau3L34spXk = e6tsU4BAK7Q.SideBarTieDiameter;
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name == nau3L34spXk);
		if (rebarBarType == null)
		{
			double result = 0.0;
			if (double.TryParse(nau3L34spXk.Replace("D", "").Replace("T", "").Replace("F", "")
				.Trim(), out result) && result > 0.0)
			{
				double nMY3LP2k4pe = result * num;
				rebarBarType = source.FirstOrDefault((RebarBarType x) => Math.Abs(x.BarNominalDiameter - nMY3LP2k4pe) < 0.002);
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
		if (num3 >= e6tsU4BAK7Q.Model.Spans.Count)
		{
			num3 = e6tsU4BAK7Q.Model.Spans.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		int layerIndex = rebarSetModel_0.LayerIndex;
		for (int num4 = num2; num4 <= num3; num4++)
		{
			BeamSpanModel beamSpanModel = e6tsU4BAK7Q.Model.Spans[num4];
			double num5 = beamSpanModel.Height;
			if (num5 <= 0.0 && beamSpanModel.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModel.BeamElement.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < e6tsU4BAK7Q.SideBarMinHeight || beamSpanModel.BeamElement == null)
			{
				continue;
			}
			Element beamElement = beamSpanModel.BeamElement;
			XYZ xYZ = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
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
			double num6 = beamSpanModel.Width;
			double num7 = 0.0;
			if (num6 <= 0.0)
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModel.BeamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModel.StartPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num7 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			e6tsU4BAK7Q.aJLskRWMOER(beamSpanModel.BeamElement, beamSpanModel.StartPoint, xYZ3, out var double_1, out var double_2);
			if (!(double_2 <= double_1) && double_2 - double_1 > 0.01)
			{
				num6 = (double_2 - double_1) / num;
			}
			double num8 = e6tsU4BAK7Q.EvyskPMET2f(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_89: true);
			double num9 = e6tsU4BAK7Q.EvyskPMET2f(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_89: false);
			double num10 = (e6tsU4BAK7Q.ConcreteCover + e6tsU4BAK7Q.StirrupDiameter + (double)e6tsU4BAK7Q.TopMainDiameter / 2.0) * num;
			double num11 = (e6tsU4BAK7Q.ConcreteCover + e6tsU4BAK7Q.StirrupDiameter + (double)e6tsU4BAK7Q.BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(e6tsU4BAK7Q.SideBarLayers + 1);
			double z = num12 - num14 * (double)layerIndex;
			double num15 = num6 * num;
			double num16 = e6tsU4BAK7Q.ConcreteCover * num;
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
				if (double.TryParse(e6tsU4BAK7Q.SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result2))
				{
					num17 = result2 / 304.8;
				}
				else
				{
					num17 = 10.0 / 381.0;
				}
			}
			double num18 = num16;
			double num19 = beamSpanModel.LeftSupportWidth * num;
			double num20 = beamSpanModel.RightSupportWidth * num;
			XYZ xYZ5 = beamSpanModel.StartPoint + xYZ * (num19 / 2.0);
			XYZ source2 = beamSpanModel.EndPoint - xYZ * (num20 / 2.0);
			double arrayLength = xYZ5.DistanceTo(source2);
			double spacing = e6tsU4BAK7Q.SideBarTieSpacing * num;
			XYZ xYZ6 = new XYZ(xYZ5.X, xYZ5.Y, z) + xYZ3 * num7;
			double num21 = num15 / 2.0 - num18;
			XYZ xyz_ = xYZ6 - xYZ3 * num21;
			XYZ xyz_2 = xYZ6 + xYZ3 * num21;
			List<Curve> list = new List<Curve>();
			e6tsU4BAK7Q.TakskTbj96l(list, xyz_, xyz_2);
			RebarHookType rebarHookType = e6tsU4BAK7Q.SideBarTieSelectedHook;
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135"));
			}
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			}
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, beamElement, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					e6tsU4BAK7Q.Kgtsk63BMBM(rebar, beamElement, rebarSetModel_0, "ThepGia_Dai");
					e6tsU4BAK7Q.PblsAHpuoPD(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	internal static bool Hsf0GZwH0WAhCvZU6cIB()
	{
		return dES7NxwHXbm6AWqvLnVE == null;
	}
}
