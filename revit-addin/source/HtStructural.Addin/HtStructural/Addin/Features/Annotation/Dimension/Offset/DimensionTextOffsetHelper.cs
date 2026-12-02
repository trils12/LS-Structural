using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Slab;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

using Dimension = Autodesk.Revit.DB.Dimension;

public class DimensionTextOffsetHelper
{
	private readonly Dimension t7jsnSyDPhg;

	private readonly double lE2snWPi0IT;

	private readonly double p8Ksn8MT0DP;

	private readonly DimDirectionInfo Qe2sn5FgiYk;

	private readonly bool mnDsnujpbbf;

	private readonly List<List<DimensionSegmentInfo>> AMfsn12CuCS;

	private readonly bool P9Xsn7LGH2Q;

	private readonly double RvMsnODWM5M;

	internal static object GqFr0SwsoqZmya2KkZ48;

	public DimensionTextOffsetHelper(Dimension dimension_1, double double_3, bool bool_1 = false)
	{
		Document document = dimension_1.Document;
		View view = dimension_1.View ?? document.ActiveView;
		t7jsnSyDPhg = dimension_1;
		lE2snWPi0IT = ((Element)dimension_1.DimensionType).get_Parameter(BuiltInParameter.TEXT_SIZE).AsDouble();
		p8Ksn8MT0DP = view.Scale;
		RvMsnODWM5M = double_3;
		P9Xsn7LGH2Q = bool_1;
		try
		{
			List<DimensionSegmentInfo> list = new List<DimensionSegmentInfo>();
			if (t7jsnSyDPhg.DimensionShape == DimensionShape.Linear)
			{
				List<DimensionSegment> list2 = t7jsnSyDPhg.Segments.Cast<DimensionSegment>().ToList();
				if (list2.Count != 1)
				{
					if (list2.Count != 2)
					{
						for (int i = 0; i < list2.Count; i++)
						{
							if (i != 0)
							{
								if (i == list2.Count - 1)
								{
									list.Add(new DimensionSegmentInfo(list2[i], list2[i - 1], null));
								}
								else
								{
									list.Add(new DimensionSegmentInfo(list2[i], list2[i - 1], list2[i + 1]));
								}
							}
							else
							{
								list.Add(new DimensionSegmentInfo(list2[i], null, list2[i + 1]));
							}
						}
					}
					else
					{
						list.Add(new DimensionSegmentInfo(list2[0], null, list2[1]));
						list.Add(new DimensionSegmentInfo(list2[1], list2[0], null));
					}
				}
				else
				{
					list.Add(new DimensionSegmentInfo(list2[0], null, null));
				}
				AMfsn12CuCS = new List<List<DimensionSegmentInfo>>();
				list.ForEach((DimensionSegmentInfo dimensionSegmentInfo_0) =>
				{
					dimensionSegmentInfo_0.CX8nZ7Tm8dJ(p8Ksn8MT0DP, lE2snWPi0IT, RvMsnODWM5M);
				});
				foreach (DimensionSegmentInfo item in list)
				{
					if (!item.NeedCorrect)
					{
						AMfsn12CuCS.Add(new List<DimensionSegmentInfo>());
						continue;
					}
					if (!AMfsn12CuCS.Any())
					{
						AMfsn12CuCS.Add(new List<DimensionSegmentInfo>());
					}
					AMfsn12CuCS.Last().Add(item);
				}
				for (int num = AMfsn12CuCS.Count - 1; num >= 0; num--)
				{
					if (AMfsn12CuCS[num].Count == 0)
					{
						AMfsn12CuCS.RemoveAt(num);
					}
				}
				Line line = t7jsnSyDPhg.Curve as Line;
				if (!(line != null))
				{
					mnDsnujpbbf = true;
					return;
				}
				Qe2sn5FgiYk = new DimDirectionInfo(view, line.Direction);
				mnDsnujpbbf = true;
			}
			else if (t7jsnSyDPhg.DimensionShape != DimensionShape.Radial && t7jsnSyDPhg.DimensionShape != DimensionShape.Diameter)
			{
				mnDsnujpbbf = false;
			}
			else if (t7jsnSyDPhg.LeaderEndPosition == null)
			{
				mnDsnujpbbf = false;
			}
			else
			{
				XYZ xyz_ = t7jsnSyDPhg.Origin.Normalize();
				Qe2sn5FgiYk = new DimDirectionInfo(view, xyz_);
				mnDsnujpbbf = true;
			}
		}
		catch
		{
			mnDsnujpbbf = false;
		}
	}

	public bool cESsnwsaX1d()
	{
		if (mnDsnujpbbf)
		{
			try
			{
				if (!oE8snQuaP5P())
				{
					bool result = false;
					if (AMfsn12CuCS == null || AMfsn12CuCS.Count == 0)
					{
						if (t7jsnSyDPhg.ValueString != null)
						{
							double num = (double)t7jsnSyDPhg.ValueString.Length * lE2snWPi0IT * p8Ksn8MT0DP * RvMsnODWM5M;
							if (num >= t7jsnSyDPhg.Value)
							{
								result = true;
								GK3sn2ACWYd(num, 1);
							}
						}
					}
					else
					{
						foreach (List<DimensionSegmentInfo> aMfsn12CuC in AMfsn12CuCS)
						{
							List<List<DimensionSegmentInfo>> list = new List<List<DimensionSegmentInfo>>();
							for (int i = 0; i < aMfsn12CuC.Count; i++)
							{
								if (i == 0 || list.Last().Last().AfterSegment == null)
								{
									list.Add(new List<DimensionSegmentInfo> { aMfsn12CuC[i] });
								}
								else
								{
									list.Last().Add(aMfsn12CuC[i]);
								}
							}
							foreach (List<DimensionSegmentInfo> item in list)
							{
								y9HsnrDX0kp(item);
							}
						}
						result = true;
					}
					return result;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private bool oE8snQuaP5P()
	{
		try
		{
			if (t7jsnSyDPhg.NumberOfSegments <= 0)
			{
				if (!t7jsnSyDPhg.IsTextPositionAdjustable())
				{
					return false;
				}
				XYZ textPosition = t7jsnSyDPhg.TextPosition;
				t7jsnSyDPhg.ResetTextPosition();
				XYZ textPosition2 = t7jsnSyDPhg.TextPosition;
				t7jsnSyDPhg.TextPosition = textPosition;
				double num = textPosition.DistanceTo(textPosition2);
				double num2 = lE2snWPi0IT * p8Ksn8MT0DP * 0.1;
				if (num > num2)
				{
					return true;
				}
			}
			else
			{
				foreach (DimensionSegment segment in t7jsnSyDPhg.Segments)
				{
					if (segment.IsTextPositionAdjustable())
					{
						XYZ textPosition3 = segment.TextPosition;
						segment.ResetTextPosition();
						XYZ textPosition4 = segment.TextPosition;
						segment.TextPosition = textPosition3;
						double num3 = textPosition3.DistanceTo(textPosition4);
						double num4 = lE2snWPi0IT * p8Ksn8MT0DP * 0.1;
						if (!(num3 <= num4))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public bool B1Bsn6xX9ev(double double_3)
	{
		try
		{
			bool result = false;
			if (AMfsn12CuCS != null && AMfsn12CuCS.Count != 0)
			{
				foreach (List<DimensionSegmentInfo> aMfsn12CuC in AMfsn12CuCS)
				{
					foreach (DimensionSegmentInfo item in aMfsn12CuC)
					{
						if (item.Segment.IsTextPositionAdjustable() && item.Value > 0.0)
						{
							double num = item.StringLength / item.Value;
							item.NeedCorrect = num >= double_3;
						}
					}
				}
				foreach (List<DimensionSegmentInfo> aMfsn12CuC2 in AMfsn12CuCS)
				{
					List<List<DimensionSegmentInfo>> list = new List<List<DimensionSegmentInfo>>();
					for (int i = 0; i < aMfsn12CuC2.Count; i++)
					{
						if (i == 0 || list.Last().Last().AfterSegment == null)
						{
							list.Add(new List<DimensionSegmentInfo> { aMfsn12CuC2[i] });
						}
						else
						{
							list.Last().Add(aMfsn12CuC2[i]);
						}
					}
					foreach (List<DimensionSegmentInfo> item2 in list)
					{
						y9HsnrDX0kp(item2);
					}
				}
				result = true;
			}
			else if (t7jsnSyDPhg.ValueString != null && t7jsnSyDPhg.Value.HasValue && t7jsnSyDPhg.Value.Value > 0.0)
			{
				double value = t7jsnSyDPhg.Value.Value;
				double num2 = (double)t7jsnSyDPhg.ValueString.Length * lE2snWPi0IT * p8Ksn8MT0DP * RvMsnODWM5M;
				if (num2 / value >= double_3)
				{
					result = true;
					GK3sn2ACWYd(num2, 1);
				}
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	private void y9HsnrDX0kp(IReadOnlyCollection<DimensionSegmentInfo> ireadOnlyCollection_0)
	{
		DimensionSegmentInfo dimensionSegmentInfo = ireadOnlyCollection_0.FirstOrDefault((DimensionSegmentInfo x) => x.IsFirst);
		if (dimensionSegmentInfo != null)
		{
			if (!P9Xsn7LGH2Q || !MCqsnIyGvXp(dimensionSegmentInfo, dimensionSegmentInfo.AfterSegment))
			{
				nwqsnfj4h1v(dimensionSegmentInfo, 1);
			}
			else
			{
				e4Fsn0CJeSl(dimensionSegmentInfo, -1, 1);
			}
		}
		DimensionSegmentInfo dimensionSegmentInfo2 = ireadOnlyCollection_0.FirstOrDefault((DimensionSegmentInfo x) => x.IsLast);
		if (dimensionSegmentInfo2 != null)
		{
			if (!P9Xsn7LGH2Q || !MCqsnIyGvXp(dimensionSegmentInfo2, dimensionSegmentInfo2.BeforeSegment))
			{
				nwqsnfj4h1v(dimensionSegmentInfo2, -1);
			}
			else
			{
				e4Fsn0CJeSl(dimensionSegmentInfo2, 1, 1);
			}
		}
		List<DimensionSegmentInfo> ireadOnlyList_ = ireadOnlyCollection_0.Where((DimensionSegmentInfo x) => x.IsMiddle).ToList();
		lBUsnXDCRCv(ireadOnlyList_);
	}

	private void lBUsnXDCRCv(IReadOnlyList<DimensionSegmentInfo> ireadOnlyList_0)
	{
		int num = 1;
		int num2 = 0;
		int num3 = Math.Max(Convert.ToInt32(Math.Ceiling((double)ireadOnlyList_0.Count / 3.0)), 2);
		int num4 = 1;
		int num5 = 0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			if (num4 == 1)
			{
				num5++;
			}
			if (ireadOnlyList_0.Count == 2 && i == 1)
			{
				num *= -1;
			}
			DimensionSegmentInfo dimensionSegmentInfo = ireadOnlyList_0[i];
			DimensionSegment beforeSegment = dimensionSegmentInfo.BeforeSegment;
			DimensionSegment afterSegment = dimensionSegmentInfo.AfterSegment;
			if (beforeSegment == null || !beforeSegment.Value.HasValue || !MCqsnIyGvXp(dimensionSegmentInfo, beforeSegment))
			{
				if (afterSegment == null || !afterSegment.Value.HasValue || !MCqsnIyGvXp(dimensionSegmentInfo, afterSegment))
				{
					if (num4 != 1 || Math.Abs(num2) < num3)
					{
						if (i != ireadOnlyList_0.Count - 1 && afterSegment != null && afterSegment.Value.HasValue)
						{
							num2 = ((num4 == 1) ? (num2 + 1) : (num2 - 1));
						}
						else
						{
							num2 = ((num4 == 1) ? 1 : (-1));
						}
					}
					else
					{
						num4 = -1;
						num2 = ireadOnlyList_0.Count - num5;
						num = -1;
					}
					e4Fsn0CJeSl(dimensionSegmentInfo, num, num2 * num4);
				}
				else
				{
					num = -1;
					if (!P9Xsn7LGH2Q)
					{
						nwqsnfj4h1v(dimensionSegmentInfo, -1);
					}
					else
					{
						e4Fsn0CJeSl(dimensionSegmentInfo, -1, 1);
					}
				}
				continue;
			}
			num = 1;
			if (!P9Xsn7LGH2Q)
			{
				if (afterSegment == null || !afterSegment.Value.HasValue || !MCqsnIyGvXp(dimensionSegmentInfo, afterSegment))
				{
					nwqsnfj4h1v(dimensionSegmentInfo, -1);
				}
				else
				{
					nwqsnfj4h1v(dimensionSegmentInfo, 1);
				}
			}
			else
			{
				num2++;
				e4Fsn0CJeSl(dimensionSegmentInfo, 1, 1);
			}
		}
	}

	private void e4Fsn0CJeSl(DimensionSegmentInfo dimensionSegmentInfo_0, int int_0, int int_1)
	{
		dimensionSegmentInfo_0.Segment.ResetTextPosition();
		XYZ textPosition = dimensionSegmentInfo_0.Segment.TextPosition;
		textPosition = SlabGeometryHelper.dJxnFb1b43v(textPosition, Qe2sn5FgiYk, dimensionSegmentInfo_0.StringLength, lE2snWPi0IT * p8Ksn8MT0DP * 2.0 * (double)int_1, int_0);
		dimensionSegmentInfo_0.Segment.TextPosition = textPosition;
	}

	private void GK3sn2ACWYd(double double_3, int int_0)
	{
		t7jsnSyDPhg.ResetTextPosition();
		XYZ textPosition = t7jsnSyDPhg.TextPosition;
		textPosition = SlabGeometryHelper.K8AnFDobPfu(textPosition, Qe2sn5FgiYk, double_3, int_0);
		t7jsnSyDPhg.TextPosition = textPosition;
	}

	private void nwqsnfj4h1v(DimensionSegmentInfo dimensionSegmentInfo_0, int int_0)
	{
		if (dimensionSegmentInfo_0.BeforeSegment != null && dimensionSegmentInfo_0.AfterSegment != null && dimensionSegmentInfo_0.BeforeSegment.Value.HasValue && dimensionSegmentInfo_0.AfterSegment.Value.HasValue && dimensionSegmentInfo_0.BeforeSegment.Value.Value > dimensionSegmentInfo_0.AfterSegment.Value.Value)
		{
			int_0 *= -1;
		}
		dimensionSegmentInfo_0.Segment.ResetTextPosition();
		XYZ textPosition = dimensionSegmentInfo_0.Segment.TextPosition;
		textPosition = SlabGeometryHelper.K8AnFDobPfu(textPosition, Qe2sn5FgiYk, dimensionSegmentInfo_0.StringLength, int_0);
		dimensionSegmentInfo_0.Segment.TextPosition = textPosition;
	}

	private bool MCqsnIyGvXp(DimensionSegmentInfo dimensionSegmentInfo_0, DimensionSegment dimensionSegment_0)
	{
		if (dimensionSegment_0 == null || !dimensionSegment_0.Value.HasValue)
		{
			return false;
		}
		double num = (double)dimensionSegment_0.ValueString.Length * p8Ksn8MT0DP * lE2snWPi0IT;
		return dimensionSegmentInfo_0.Value * 2.0 < (dimensionSegment_0.Value - num) / 2.0;
	}

	[CompilerGenerated]
	private void yEgsnyKO1E0(DimensionSegmentInfo dimensionSegmentInfo_0)
	{
		dimensionSegmentInfo_0.CX8nZ7Tm8dJ(p8Ksn8MT0DP, lE2snWPi0IT, RvMsnODWM5M);
	}

	internal static bool k2dKRfwsk2wGlnfwKQqj()
	{
		return GqFr0SwsoqZmya2KkZ48 == null;
	}
}
