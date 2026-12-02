using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Dimension;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public static class BeamDimensionHelper
{
	private static object yQ7EONQ0QsKrms2yeTiS;

	public static BeamDimInfo? TYllKnv2qNe(DraftDocument draftDocument_0, BeamElement beamElement_0, DimMeasureMode dimMeasureMode_0 = DimMeasureMode.FaceToFace)
	{
		if (draftDocument_0 != null && beamElement_0 != null)
		{
			DraftSegment centerLine = beamElement_0.CenterLine;
			if (centerLine.Length > 0.1)
			{
				DraftVector2 draftVector2 = centerLine.Direction.Mt9lgurumdG();
				DraftVector2 draftVector22 = draftVector2.SV0lg1UGYiP();
				DraftPoint draftPoint2 = centerLine.Midpoint();
				bool flag = Math.Abs(centerLine.End.Y - centerLine.Start.Y) <= Math.Abs(centerLine.End.X - centerLine.Start.X);
				double num = 200.0;
				if (beamElement_0.SectionProfileId.HasValue && draftDocument_0.CKklgLXWDhO(beamElement_0.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
				{
					num = ((pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0) ? 200.0 : pRHT0GlqVLOP9ZMEH8dQ_.WidthMm);
				}
				double num2 = num * 0.5;
				List<(string, double, DraftPoint, DraftPoint)> list = new List<(string, double, DraftPoint, DraftPoint)>();
				List<(string, double, DraftPoint, DraftPoint)> list2 = new List<(string, double, DraftPoint, DraftPoint)>();
				List<(string, double, DraftPoint, DraftPoint)> list3 = new List<(string, double, DraftPoint, DraftPoint)>();
				List<(string, double, DraftPoint, DraftPoint)> list4 = new List<(string, double, DraftPoint, DraftPoint)>();
				foreach (BeamElement item19 in (from b in draftDocument_0.Elements.OfType<BeamElement>()
					where b.Id != beamElement_0.Id && b.LevelId == beamElement_0.LevelId
					select b).ToList())
				{
					if (item19.CenterLine.Length <= 0.1)
					{
						continue;
					}
					DraftVector2 other = item19.CenterLine.Direction.Mt9lgurumdG();
					if (!(Math.Abs(draftVector2.Dot(other)) >= 0.95))
					{
						continue;
					}
					double num3 = (item19.CenterLine.Midpoint() - draftPoint2).Dot(draftVector22);
					if (Math.Abs(num3) > 15.0)
					{
						double num4 = 200.0;
						if (item19.SectionProfileId.HasValue && draftDocument_0.CKklgLXWDhO(item19.SectionProfileId.Value, out var sectionProfile_2))
						{
							num4 = ((sectionProfile_2.WidthMm <= 0.0) ? 200.0 : sectionProfile_2.WidthMm);
						}
						double num5 = num4 * 0.5;
						if (num3 <= 0.0)
						{
							double num6 = Math.Abs(num3);
							DraftPoint item = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? (draftPoint2 - draftVector22 * num2) : draftPoint2);
							DraftPoint item2 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? (draftPoint2 - draftVector22 * (num6 - num5)) : (draftPoint2 - draftVector22 * num6));
							double item3 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? Math.Max(0.0, num6 - num2 - num5) : num6);
							string item4 = ((dimMeasureMode_0 == DimMeasureMode.FaceToFace) ? "Mép dầm" : "Dầm");
							list2.Add((item4, item3, item, item2));
						}
						else
						{
							DraftPoint item5 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? draftPoint2 : (draftPoint2 + draftVector22 * num2));
							DraftPoint item6 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? (draftPoint2 + draftVector22 * num3) : (draftPoint2 + draftVector22 * (num3 - num5)));
							double item7 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? num3 : Math.Max(0.0, num3 - num2 - num5));
							string item8 = ((dimMeasureMode_0 != DimMeasureMode.FaceToFace) ? "Dầm" : "Mép dầm");
							list.Add((item8, item7, item5, item6));
						}
					}
				}
				if (flag)
				{
					foreach (DraftGrid item20 in draftDocument_0.Grids.Where((DraftGrid g) => g.Axis == GridAxis.Y))
					{
						double num7 = item20.PositionMm - draftPoint2.Y;
						if (!(Math.Abs(num7) > 10.0))
						{
							continue;
						}
						double num8 = new DraftVector2(0.0, num7).Dot(draftVector22);
						if (Math.Abs(num8) > 10.0)
						{
							DraftPoint item9 = new DraftPoint(draftPoint2.X, item20.PositionMm);
							if (num8 <= 0.0)
							{
								double num9 = Math.Abs(num8);
								DraftPoint item10 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? (draftPoint2 - draftVector22 * num2) : draftPoint2);
								double item11 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? Math.Max(0.0, num9 - num2) : num9);
								list4.Add(("Trục " + item20.Name, item11, item10, item9));
							}
							else
							{
								DraftPoint item12 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? draftPoint2 : (draftPoint2 + draftVector22 * num2));
								double item13 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? Math.Max(0.0, num8 - num2) : num8);
								list3.Add(("Trục " + item20.Name, item13, item12, item9));
							}
						}
					}
				}
				else
				{
					foreach (DraftGrid item21 in draftDocument_0.Grids.Where((DraftGrid g) => g.Axis == GridAxis.X))
					{
						double num10 = item21.PositionMm - draftPoint2.X;
						if (!(Math.Abs(num10) > 10.0))
						{
							continue;
						}
						double num11 = new DraftVector2(num10, 0.0).Dot(draftVector22);
						if (Math.Abs(num11) > 10.0)
						{
							DraftPoint item14 = new DraftPoint(item21.PositionMm, draftPoint2.Y);
							if (num11 <= 0.0)
							{
								double num12 = Math.Abs(num11);
								DraftPoint item15 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? (draftPoint2 - draftVector22 * num2) : draftPoint2);
								double item16 = ((dimMeasureMode_0 != DimMeasureMode.CenterToCenter) ? Math.Max(0.0, num12 - num2) : num12);
								list4.Add(("Trục " + item21.Name, item16, item15, item14));
							}
							else
							{
								DraftPoint item17 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? draftPoint2 : (draftPoint2 + draftVector22 * num2));
								double item18 = ((dimMeasureMode_0 == DimMeasureMode.CenterToCenter) ? num11 : Math.Max(0.0, num11 - num2));
								list3.Add(("Trục " + item21.Name, item18, item17, item14));
							}
						}
					}
				}
				(string, double, DraftPoint, DraftPoint)? tuple = null;
				(string, double, DraftPoint, DraftPoint)? tuple2 = null;
				if (dimMeasureMode_0 != DimMeasureMode.FaceToGrid)
				{
					tuple = list.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					if (!tuple.HasValue || tuple.Value.Item2 <= 0.0)
					{
						tuple = list3.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					}
					tuple2 = list2.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					if (!tuple2.HasValue || tuple2.Value.Item2 <= 0.0)
					{
						tuple2 = list4.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					}
				}
				else
				{
					tuple = list3.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					if (!tuple.HasValue || !(tuple.Value.Item2 > 0.0))
					{
						tuple = list.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					}
					tuple2 = list4.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					if (!tuple2.HasValue || tuple2.Value.Item2 <= 0.0)
					{
						tuple2 = list2.OrderBy(((string Name, double DistanceMm, DraftPoint StartPt, DraftPoint EndPt) r) => r.DistanceMm).FirstOrDefault();
					}
				}
				string string_ = tuple?.Item1;
				double double_ = (tuple.HasValue ? Math.Round(tuple.Value.Item2, 0) : 0.0);
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = tuple?.Item3 ?? draftPoint2;
				DraftPoint draftPoint_2 = tuple?.Item4 ?? draftPoint2;
				string string_2 = tuple2?.Item1;
				double double_2 = (tuple2.HasValue ? Math.Round(tuple2.Value.Item2, 0) : 0.0);
				DraftPoint draftPoint_3 = tuple2?.Item3 ?? draftPoint2;
				DraftPoint draftPoint_4 = tuple2?.Item4 ?? draftPoint2;
				return new BeamDimInfo(beamElement_0, dimMeasureMode_0, string_, double_, loI0k5lg2Z3RJo5lEPGj_, draftPoint_2, string_2, double_2, draftPoint_3, draftPoint_4, draftVector22, draftPoint2);
			}
			return null;
		}
		return null;
	}

	internal static bool un3ZyiQ06BoylAbfL9ps()
	{
		return yQ7EONQ0QsKrms2yeTiS == null;
	}
}
