using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class RevitStairsReader
{
	private static object LnQL6aQRPZhFYg3Fu2mZ;

	private static double Kkmed2N8N9H(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	public static Stairs oZAedfJr12o(object object_1)
	{
		if (object_1 is Stairs result)
		{
			return result;
		}
		if (!(object_1 is StairsRun stairsRun))
		{
			if (!(object_1 is StairsLanding stairsLanding))
			{
				return null;
			}
			return stairsLanding.GetStairs();
		}
		return stairsRun.GetStairs();
	}

	public static bool T6yedIu2lMa(object object_1)
	{
		if (!(object_1 is CurveElement curveElement) || !(curveElement.GeometryCurve is Line))
		{
			return false;
		}
		if (object_1 is ModelCurve modelCurve)
		{
			return !modelCurve.IsReferenceLine;
		}
		return true;
	}

	public static SteelStairStairSketchData M5eedyp7WZD(Document document_0, object object_1)
	{
		SteelStairStairSketchData steelStairStairSketchData2 = new SteelStairStairSketchData
		{
			Source = "Stairs",
			SourceName = (((Element)object_1).Name ?? "Stairs")
		};
		if (((Stairs)object_1).IsInEditMode())
		{
			steelStairStairSketchData2.Warnings.Add("Stairs đang ở chế độ sửa - số liệu có thể chưa cập nhật.");
		}
		if (((Stairs)object_1).MultistoryStairsId != null && ((Stairs)object_1).MultistoryStairsId != ElementId.InvalidElementId)
		{
			steelStairStairSketchData2.Warnings.Add("Stairs thuộc thang nhiều tầng - lấy tầng được chọn, các tầng trên chọn bằng Level kết thúc.");
		}
		double num = Kkmed2N8N9H(((Stairs)object_1).BaseElevation);
		steelStairStairSketchData2.RiserMm = Kkmed2N8N9H(((Stairs)object_1).ActualRiserHeight);
		steelStairStairSketchData2.TreadMm = Kkmed2N8N9H(((Stairs)object_1).ActualTreadDepth);
		steelStairStairSketchData2.TotalRisers = ((Stairs)object_1).ActualRisersNumber;
		foreach (ElementId stairsRun in ((Stairs)object_1).GetStairsRuns())
		{
			Element element = document_0.GetElement(stairsRun);
			StairsRun FoTJP8DBHIp = element as StairsRun;
			if (FoTJP8DBHIp == null)
			{
				continue;
			}
			StairSketchRun stairSketchRun2 = new StairSketchRun
			{
				WidthMm = Kkmed2N8N9H(FoTJP8DBHIp.ActualRunWidth),
				BaseZMm = num + Kkmed2N8N9H(FoTJP8DBHIp.BaseElevation),
				TopZMm = num + Kkmed2N8N9H(FoTJP8DBHIp.TopElevation),
				Risers = FoTJP8DBHIp.ActualRisersNumber,
				Treads = FoTJP8DBHIp.ActualTreadsNumber,
				Order = stairsRun.HRlnAakAwKx()
			};
			if (FoTJP8DBHIp.StairsRunStyle != StairsRunStyle.Straight)
			{
				stairSketchRun2.IsStraight = false;
			}
			List<Curve> list = igxed8VWUBt(FoTJP8DBHIp.GetStairsPath());
			if (list.Count != 0)
			{
				XYZ endPoint = list[0].GetEndPoint(0);
				XYZ endPoint2 = list[list.Count - 1].GetEndPoint(1);
				stairSketchRun2.X0 = Kkmed2N8N9H(endPoint.X);
				stairSketchRun2.Y0 = Kkmed2N8N9H(endPoint.Y);
				stairSketchRun2.X1 = Kkmed2N8N9H(endPoint2.X);
				stairSketchRun2.Y1 = Kkmed2N8N9H(endPoint2.Y);
				if (list.Count > 1 || !(list[0] is Line))
				{
					stairSketchRun2.IsStraight = false;
				}
				MC9ed5TPCov(stairSketchRun2.Footprint, FTnedW8EU6h(() => FoTJP8DBHIp.GetFootprintBoundary()));
				steelStairStairSketchData2.Runs.Add(stairSketchRun2);
			}
		}
		foreach (ElementId stairsLanding in ((Stairs)object_1).GetStairsLandings())
		{
			Element element = document_0.GetElement(stairsLanding);
			StairsLanding UtNJPuAIrKG = element as StairsLanding;
			if (UtNJPuAIrKG != null)
			{
				StairSketchLanding stairSketchLanding2 = new StairSketchLanding
				{
					ElevationMm = num + Kkmed2N8N9H(UtNJPuAIrKG.BaseElevation)
				};
				MC9ed5TPCov(stairSketchLanding2.Footprint, FTnedW8EU6h(() => UtNJPuAIrKG.GetFootprintBoundary()));
				steelStairStairSketchData2.Landings.Add(stairSketchLanding2);
			}
		}
		Level level = YyVedueaFJZ(document_0, (Element)object_1, BuiltInParameter.STAIRS_BASE_LEVEL_PARAM);
		Level level2 = YyVedueaFJZ(document_0, (Element)object_1, BuiltInParameter.STAIRS_TOP_LEVEL_PARAM);
		if (level != null)
		{
			steelStairStairSketchData2.BaseLevel = PfOed1MlP9e(level);
			steelStairStairSketchData2.BaseOffsetMm = num - steelStairStairSketchData2.BaseLevel.ElevationMm;
		}
		if (level2 != null)
		{
			steelStairStairSketchData2.TopLevel = PfOed1MlP9e(level2);
			steelStairStairSketchData2.TopOffsetMm = Kkmed2N8N9H(((Stairs)object_1).TopElevation) - steelStairStairSketchData2.TopLevel.ElevationMm;
		}
		if (steelStairStairSketchData2.BaseLevel == null || steelStairStairSketchData2.TopLevel == null)
		{
			steelStairStairSketchData2.Warnings.Add("Stairs không gắn Level chân / đỉnh - giữ Level đang chọn.");
		}
		return steelStairStairSketchData2;
	}

	public static SteelStairStairSketchData t6qedSbWtkK(object object_1, IEnumerable<Element> ienumerable_0)
	{
		SteelStairStairSketchData steelStairStairSketchData2 = new SteelStairStairSketchData
		{
			Source = "Lines",
			SourceName = "nét tim vế"
		};
		foreach (CurveElement item in ienumerable_0.OfType<CurveElement>())
		{
			if (item.GeometryCurve is Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				steelStairStairSketchData2.Runs.Add(new StairSketchRun
				{
					X0 = Kkmed2N8N9H(endPoint.X),
					Y0 = Kkmed2N8N9H(endPoint.Y),
					X1 = Kkmed2N8N9H(endPoint2.X),
					Y1 = Kkmed2N8N9H(endPoint2.Y),
					BaseZMm = Kkmed2N8N9H(Math.Min(endPoint.Z, endPoint2.Z)),
					TopZMm = Kkmed2N8N9H(Math.Max(endPoint.Z, endPoint2.Z)),
					Order = item.Id.HRlnAakAwKx()
				});
			}
		}
		if (steelStairStairSketchData2.Runs.Count > 2)
		{
			steelStairStairSketchData2.Warnings.Add("Chọn " + steelStairStairSketchData2.Runs.Count + " nét - chỉ dùng 2 nét đầu (thấp nhất / vẽ trước).");
		}
		return steelStairStairSketchData2;
	}

	private static CurveLoop FTnedW8EU6h(Func<CurveLoop> func_0)
	{
		try
		{
			return func_0();
		}
		catch
		{
			return null;
		}
	}

	private static List<Curve> igxed8VWUBt(CurveLoop curveLoop_0)
	{
		List<Curve> list = new List<Curve>();
		if (curveLoop_0 != null)
		{
			foreach (Curve item in curveLoop_0)
			{
				list.Add(item);
			}
			return list;
		}
		return list;
	}

	private static void MC9ed5TPCov(List<double[]> list_0, CurveLoop curveLoop_0)
	{
		if (curveLoop_0 == null)
		{
			return;
		}
		foreach (Curve item in curveLoop_0)
		{
			foreach (XYZ item2 in item.Tessellate())
			{
				list_0.Add(new double[2]
				{
					Kkmed2N8N9H(item2.X),
					Kkmed2N8N9H(item2.Y)
				});
			}
		}
	}

	private static Level YyVedueaFJZ(Document document_0, Element element_0, BuiltInParameter builtInParameter_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || parameter.StorageType != StorageType.ElementId)
		{
			return null;
		}
		return document_0.GetElement(parameter.AsElementId()) as Level;
	}

	private static SteelStairLevel PfOed1MlP9e(object object_1)
	{
		return new SteelStairLevel
		{
			UniqueId = ((Element)object_1).UniqueId,
			Name = ((Element)object_1).Name,
			ElevationMm = Kkmed2N8N9H(((Level)object_1).Elevation)
		};
	}

	internal static bool XQHdWpQRRlgmlPCDYigF()
	{
		return LnQL6aQRPZhFYg3Fu2mZ == null;
	}
}
