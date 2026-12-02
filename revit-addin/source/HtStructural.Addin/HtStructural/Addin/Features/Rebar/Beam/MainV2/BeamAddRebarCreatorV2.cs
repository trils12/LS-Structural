using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamAddRebarCreatorV2
{
	private readonly BeamDetailingViewModelV2 hbasme74nwr;

	private readonly UIDocument VJUsmlfn71m;

	private readonly Document DchsmMp93Sn;

	private static object djNk7qwClrZ2I9dn5Y2v;

	public BeamAddRebarCreatorV2(BeamDetailingViewModelV2 beamDetailingViewModelV2_1)
	{
		hbasme74nwr = beamDetailingViewModelV2_1;
		if (beamDetailingViewModelV2_1 != null)
		{
			VJUsmlfn71m = beamDetailingViewModelV2_1.UIDoc;
			DchsmMp93Sn = beamDetailingViewModelV2_1.Doc;
		}
	}

	public void W8PsmCTIB9M(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		double num = 0.0032808398950131233;
		int startSupportIndex = rebarSetModel_0.StartSupportIndex;
		if (startSupportIndex < 0 || startSupportIndex > hbasme74nwr.Model.Spans.Count)
		{
			return;
		}
		BeamSpanModelV2 D8S3NINrPUh = ((startSupportIndex <= 0) ? null : hbasme74nwr.Model.Spans[startSupportIndex - 1]);
		BeamSpanModelV2 beamSpanModelV22 = ((startSupportIndex >= hbasme74nwr.Model.Spans.Count) ? null : hbasme74nwr.Model.Spans[startSupportIndex]);
		object obj;
		if (beamSpanModelV22 == null)
		{
			obj = null;
		}
		else
		{
			obj = beamSpanModelV22.BeamElement;
			if (obj != null)
			{
				goto IL_14d4;
			}
		}
		obj = D8S3NINrPUh?.BeamElement;
		goto IL_14d4;
		IL_14d4:
		Element element = (Element)obj;
		if (element == null)
		{
			return;
		}
		XYZ xYZ;
		double num4;
		XYZ xYZ2;
		double num5;
		double num6;
		if (startSupportIndex == 0)
		{
			BeamSpanModelV2 beamSpanModelV23 = beamSpanModelV22;
			double num2 = ((D8S3NINrPUh == null) ? 0.0 : D8S3NINrPUh.Height);
			double num3 = ((D8S3NINrPUh != null) ? D8S3NINrPUh.Width : 0.0);
			Element element2 = ((D8S3NINrPUh == null) ? null : D8S3NINrPUh.BeamElement);
			if (D8S3NINrPUh != null && D8S3NINrPUh.VirtualSupports != null && D8S3NINrPUh.VirtualSupports.Count > 0)
			{
				BeamSectionChangePointV2 beamSectionChangePointV2 = D8S3NINrPUh.VirtualSupports.Last();
				num2 = ((beamSectionChangePointV2.HeightAfter <= 0.0) ? num2 : beamSectionChangePointV2.HeightAfter);
				num3 = ((beamSectionChangePointV2.WidthAfter <= 0.0) ? num3 : beamSectionChangePointV2.WidthAfter);
				if (D8S3NINrPUh.VirtualSupports.Count <= D8S3NINrPUh.AdditionalBeamElements?.Count)
				{
					element2 = D8S3NINrPUh.AdditionalBeamElements[D8S3NINrPUh.VirtualSupports.Count - 1] ?? D8S3NINrPUh.BeamElement;
				}
			}
			double height = beamSpanModelV23.Height;
			if (num2 > height && D8S3NINrPUh != null)
			{
				xYZ = D8S3NINrPUh.EndPoint;
				num4 = D8S3NINrPUh.RightSupportWidth * num;
				xYZ2 = (D8S3NINrPUh.EndPoint - D8S3NINrPUh.StartPoint).Normalize();
				num5 = num3;
				num6 = ((num2 <= 0.0) ? 500.0 : num2);
				element = element2 ?? D8S3NINrPUh.BeamElement;
			}
			else
			{
				xYZ = beamSpanModelV23.StartPoint;
				num4 = beamSpanModelV23.LeftSupportWidth * num;
				xYZ2 = (beamSpanModelV23.EndPoint - beamSpanModelV23.StartPoint).Normalize();
				num5 = beamSpanModelV23.Width;
				num6 = ((height <= 0.0) ? 500.0 : height);
				element = beamSpanModelV23.BeamElement;
			}
		}
		else if (startSupportIndex < hbasme74nwr.Model.Spans.Count)
		{
			BeamSpanModelV2 beamSpanModelV24 = beamSpanModelV22;
			double num7 = ((D8S3NINrPUh != null) ? D8S3NINrPUh.Height : 0.0);
			double num8 = ((D8S3NINrPUh != null) ? D8S3NINrPUh.Width : 0.0);
			Element element3 = ((D8S3NINrPUh != null) ? D8S3NINrPUh.BeamElement : null);
			if (D8S3NINrPUh != null && D8S3NINrPUh.VirtualSupports != null && D8S3NINrPUh.VirtualSupports.Count > 0)
			{
				BeamSectionChangePointV2 beamSectionChangePointV22 = D8S3NINrPUh.VirtualSupports.Last();
				num7 = ((beamSectionChangePointV22.HeightAfter <= 0.0) ? num7 : beamSectionChangePointV22.HeightAfter);
				num8 = ((beamSectionChangePointV22.WidthAfter <= 0.0) ? num8 : beamSectionChangePointV22.WidthAfter);
				if (D8S3NINrPUh.VirtualSupports.Count <= D8S3NINrPUh.AdditionalBeamElements?.Count)
				{
					element3 = D8S3NINrPUh.AdditionalBeamElements[D8S3NINrPUh.VirtualSupports.Count - 1] ?? D8S3NINrPUh.BeamElement;
				}
			}
			double height2 = beamSpanModelV24.Height;
			if (!(num7 > height2) || D8S3NINrPUh == null)
			{
				xYZ = beamSpanModelV24.StartPoint;
				num4 = beamSpanModelV24.LeftSupportWidth * num;
				xYZ2 = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).Normalize();
				num5 = beamSpanModelV24.Width;
				num6 = ((height2 <= 0.0) ? 500.0 : height2);
				element = beamSpanModelV24.BeamElement;
			}
			else
			{
				xYZ = D8S3NINrPUh.EndPoint;
				num4 = D8S3NINrPUh.RightSupportWidth * num;
				xYZ2 = (D8S3NINrPUh.EndPoint - D8S3NINrPUh.StartPoint).Normalize();
				num5 = num8;
				num6 = ((num7 <= 0.0) ? 500.0 : num7);
				element = element3 ?? D8S3NINrPUh.BeamElement;
			}
		}
		else
		{
			BeamSpanModelV2 beamSpanModelV25 = D8S3NINrPUh;
			if (beamSpanModelV25 == null)
			{
				MessageBox.Show($"TopAdd: spanLeft is null for supportIdx={startSupportIndex}, Spans.Count={hbasme74nwr.Model.Spans.Count}");
				return;
			}
			if (beamSpanModelV25.BeamElement == null)
			{
				MessageBox.Show($"TopAdd: spanLeft.BeamElement is null for supportIdx={startSupportIndex}");
				return;
			}
			xYZ = beamSpanModelV25.EndPoint;
			num4 = beamSpanModelV25.RightSupportWidth * num;
			xYZ2 = (beamSpanModelV25.EndPoint - beamSpanModelV25.StartPoint).Normalize();
			num5 = beamSpanModelV25.Width;
			num6 = ((beamSpanModelV25.Height <= 0.0) ? 500.0 : beamSpanModelV25.Height);
			element = beamSpanModelV25.BeamElement;
		}
		if (xYZ2.IsZeroLength())
		{
			xYZ2 = new XYZ(1.0, 0.0, 0.0);
		}
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ3 = xYZ2.CrossProduct(source).Normalize();
		if (xYZ3.IsZeroLength())
		{
			xYZ3 = new XYZ(1.0, 0.0, 0.0);
		}
		double num9 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(xYZ, xYZ2).Project(xYZ4);
				if (intersectionResult != null)
				{
					num9 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
				}
			}
		}
		catch
		{
		}
		xYZ += xYZ3 * num9;
		double num10 = (hbasme74nwr.ConcreteCover + hbasme74nwr.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * hbasme74nwr.LayerSpacing) * num;
		double double_1 = hbasme74nwr.ConcreteCover + hbasme74nwr.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * hbasme74nwr.LayerSpacing;
		double num11 = hbasme74nwr.tyeUlQjguT5(element, xYZ, bool_20: true);
		double num12 = num11 - num10;
		double num13 = num5 * num;
		double num14 = hbasme74nwr.ConcreteCover * num;
		double num15 = hbasme74nwr.StirrupDiameter * num;
		double num16 = double_0 * num;
		double num17 = num13 - 2.0 * num14 - 2.0 * num15 - num16;
		double num18 = num17 / 2.0;
		int num19 = rebarSetModel_0.Quantity;
		if (!(num5 >= 150.0))
		{
			num19 = 1;
		}
		double arrayLength = num17;
		double num20;
		if (num19 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num20 = num18;
				arrayLength = num17;
			}
			else
			{
				double num21 = num17 / (2.0 * (double)num19);
				num20 = num18 - num21;
				arrayLength = 2.0 * num21;
			}
		}
		else
		{
			num20 = 0.0;
		}
		double num22 = hbasme74nwr.TopAddEdgeOffset * num;
		double num23 = rebarSetModel_0.AnchorLeft * num;
		double num24 = rebarSetModel_0.AnchorRight * num;
		double num25 = hbasme74nwr.TopAnchorMultiplier * double_0;
		double num26 = num25 * num;
		double num27 = num4 - num22;
		if (!(num27 >= 0.0))
		{
			num27 = 0.0;
		}
		double num28 = num26;
		double num29 = 0.0;
		if (num28 <= num27)
		{
			num29 = 0.0;
		}
		else
		{
			num28 = num27;
			num29 = num25 - num28 * 304.8;
		}
		XYZ xYZ5 = xYZ - xYZ2 * (num4 / 2.0);
		XYZ xYZ6 = xYZ + xYZ2 * (num4 / 2.0);
		XYZ xYZ7 = xYZ;
		XYZ xYZ8 = xYZ;
		double num30 = 0.0;
		double num31 = 0.0;
		bool num32 = startSupportIndex == 0 && (num4 <= num22 || (beamSpanModelV22 != null && beamSpanModelV22.LeftSupportHeight > 0.0));
		int num33;
		if (startSupportIndex < hbasme74nwr.Model.Spans.Count)
		{
			num33 = 0;
		}
		else if (!(num4 > num22))
		{
			num33 = 1;
		}
		else
		{
			BeamSpanModelV2 beamSpanModelV26 = D8S3NINrPUh;
			num33 = ((beamSpanModelV26 != null && beamSpanModelV26.RightSupportHeight > 0.0) ? 1 : 0);
		}
		bool flag = (byte)num33 != 0;
		if (num32)
		{
			double num34 = (num6 - 2.0 * hbasme74nwr.ConcreteCover - 2.0 * hbasme74nwr.StirrupDiameter - double_0) * num;
			double num35 = hbasme74nwr.MinBendLength * num;
			if (!(num34 >= num35))
			{
				num34 = num35;
			}
			xYZ7 = xYZ5 + xYZ2 * num22;
			xYZ8 = xYZ6 + xYZ2 * num24;
			num30 = num34 * 304.8;
			if (!(num30 <= 0.0) && num30 < hbasme74nwr.MinBendLength)
			{
				num30 = hbasme74nwr.MinBendLength;
			}
		}
		else if (!flag)
		{
			if (startSupportIndex != 0)
			{
				if (startSupportIndex < hbasme74nwr.Model.Spans.Count)
				{
					if (beamSpanModelV22 != null && beamSpanModelV22.LeftSupportHeight > 0.0)
					{
						num30 = rebarSetModel_0.AnchorXLeft;
						num31 = rebarSetModel_0.AnchorXRight;
						if (!(num30 <= 0.0) && num30 < hbasme74nwr.MinBendLength)
						{
							num30 = hbasme74nwr.MinBendLength;
						}
						if (num31 > 0.0 && num31 < hbasme74nwr.MinBendLength)
						{
							num31 = hbasme74nwr.MinBendLength;
						}
					}
					double num36 = num23;
					double num37 = num24;
					xYZ7 = xYZ5 - xYZ2 * num36;
					xYZ8 = xYZ6 + xYZ2 * num37;
					double num38 = num11;
					double num39 = num11;
					Element element4 = D8S3NINrPUh?.BeamElement;
					if (D8S3NINrPUh != null && D8S3NINrPUh.VirtualSupports != null && D8S3NINrPUh.VirtualSupports.Count > 0 && D8S3NINrPUh.VirtualSupports.Count <= D8S3NINrPUh.AdditionalBeamElements?.Count)
					{
						element4 = D8S3NINrPUh.AdditionalBeamElements[D8S3NINrPUh.VirtualSupports.Count - 1] ?? D8S3NINrPUh.BeamElement;
					}
					if (element4 != null)
					{
						num38 = hbasme74nwr.tyeUlQjguT5(element4, xYZ5 - xYZ2 * 1.0, bool_20: true);
					}
					if (beamSpanModelV22?.BeamElement != null)
					{
						num39 = hbasme74nwr.tyeUlQjguT5(beamSpanModelV22.BeamElement, xYZ6 + xYZ2 * 1.0, bool_20: true);
					}
					double num40 = num38 - num10;
					double num41 = num39 - num10;
					double num42 = Math.Abs(num40 - num41) * 304.8;
					if (num42 > 5.0)
					{
						if (rebarSetModel_0.IsAutoAnchor)
						{
							if (!(num30 <= 0.0) && rebarSetModel_0.AnchorXLeft < num30)
							{
								rebarSetModel_0.AnchorXLeft = Math.Round(num30 / 50.0) * 50.0;
							}
							if (!(num31 <= 0.0) && rebarSetModel_0.AnchorXRight < num31)
							{
								rebarSetModel_0.AnchorXRight = Math.Round(num31 / 50.0) * 50.0;
							}
						}
						XYZ xYZ9 = new XYZ(xYZ5.X, xYZ5.Y, num40) + xYZ3 * num20;
						XYZ xYZ10 = new XYZ(xYZ6.X, xYZ6.Y, num41) + xYZ3 * num20;
						XYZ xYZ11 = new XYZ(xYZ7.X, xYZ7.Y, num40) + xYZ3 * num20;
						XYZ xYZ12 = new XYZ(xYZ8.X, xYZ8.Y, num41) + xYZ3 * num20;
						XYZ xYZ13 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
						double num43 = hbasme74nwr.TopAddEdgeOffset * num;
						double num44 = (num4 - num43) * 304.8;
						double val = num25 - num44;
						double num45 = Math.Max(10.0 * double_0, val);
						if (rebarSetModel_0.SplitSide == RebarSplitSide.Right)
						{
							double num46 = ((num45 >= hbasme74nwr.MinBendLength) ? num45 : hbasme74nwr.MinBendLength);
							rebarSetModel_0.AnchorXLeft = Math.Round(num46 / 50.0) * 50.0;
							if (rebarSetModel_0.AnchorXLeft < hbasme74nwr.MinBendLength)
							{
								rebarSetModel_0.AnchorXLeft = hbasme74nwr.MinBendLength;
							}
							XYZ xYZ14 = new XYZ(xYZ5.X, xYZ5.Y, num41) + xYZ3 * num20 + xYZ2 * num43;
							List<Curve> list_ = new List<Curve>();
							XYZ xyz_ = xYZ14 + new XYZ(0.0, 0.0, (0.0 - num45) * num);
							hbasme74nwr.h5sUlG7x3IY(list_, xyz_, xYZ14);
							hbasme74nwr.h5sUlG7x3IY(list_, xYZ14, xYZ10);
							hbasme74nwr.h5sUlG7x3IY(list_, xYZ10, xYZ12);
							if (!(rebarSetModel_0.AnchorXRight <= 0.0))
							{
								double num47 = rebarSetModel_0.AnchorXRight * num;
								XYZ xyz_2 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num47);
								hbasme74nwr.h5sUlG7x3IY(list_, xYZ12, xyz_2);
							}
							List<Curve> list = hbasme74nwr.Vg7UlhCOYKr(list_);
							if (list.Count <= 0)
							{
								return;
							}
							try
							{
								if (xYZ13.IsZeroLength())
								{
									xYZ13 = new XYZ(0.0, 1.0, 0.0);
								}
								Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar != null)
								{
									if (num19 > 1)
									{
										rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									hbasme74nwr.yvAUlyP0d2L(rebar, element);
									hbasme74nwr.gUZUlSdBp55(rebar, element, bool_20: true, double_1);
									hbasme74nwr.w9TUMCwg9Vv(rebar);
								}
								return;
							}
							catch (Exception)
							{
								return;
							}
						}
						List<Curve> list_2 = new List<Curve>();
						if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
						{
							double num48 = rebarSetModel_0.AnchorXLeft * num;
							XYZ xyz_3 = xYZ11 + new XYZ(0.0, 0.0, 0.0 - num48);
							hbasme74nwr.h5sUlG7x3IY(list_2, xyz_3, xYZ11);
						}
						hbasme74nwr.h5sUlG7x3IY(list_2, xYZ11, xYZ9);
						if (rebarSetModel_0.SplitSide != RebarSplitSide.Left)
						{
							if (num42 > 51.0)
							{
								XYZ xYZ15 = new XYZ(xYZ6.X, xYZ6.Y, num40) + xYZ3 * num20 - xYZ2 * num43;
								hbasme74nwr.h5sUlG7x3IY(list_2, xYZ9, xYZ15);
								XYZ xyz_4 = xYZ15 + new XYZ(0.0, 0.0, (0.0 - num45) * num);
								hbasme74nwr.h5sUlG7x3IY(list_2, xYZ15, xyz_4);
								List<Curve> list2 = hbasme74nwr.Vg7UlhCOYKr(list_2);
								if (list2.Count > 0)
								{
									try
									{
										Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
										if (rebar2 != null)
										{
											if (num19 > 1)
											{
												rebar2.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
											}
											hbasme74nwr.yvAUlyP0d2L(rebar2, element);
											hbasme74nwr.gUZUlSdBp55(rebar2, element, bool_20: true, double_1);
											hbasme74nwr.w9TUMCwg9Vv(rebar2);
										}
									}
									catch (Exception ex2)
									{
										MessageBox.Show("TopAdd Legacy Cut Left Error: " + ex2.Message);
									}
								}
								XYZ xYZ16 = new XYZ(xYZ5.X, xYZ5.Y, num41) + xYZ3 * num20 + xYZ2 * num43;
								List<Curve> list_3 = new List<Curve>();
								XYZ xyz_5 = xYZ16 + new XYZ(0.0, 0.0, (0.0 - num45) * num);
								hbasme74nwr.h5sUlG7x3IY(list_3, xyz_5, xYZ16);
								hbasme74nwr.h5sUlG7x3IY(list_3, xYZ16, xYZ10);
								hbasme74nwr.h5sUlG7x3IY(list_3, xYZ10, xYZ12);
								if (!(rebarSetModel_0.AnchorXRight <= 0.0))
								{
									double num49 = rebarSetModel_0.AnchorXRight * num;
									XYZ xyz_6 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num49);
									hbasme74nwr.h5sUlG7x3IY(list_3, xYZ12, xyz_6);
								}
								List<Curve> list3 = hbasme74nwr.Vg7UlhCOYKr(list_3);
								if (list3.Count <= 0)
								{
									return;
								}
								try
								{
									Rebar rebar3 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar3 != null)
									{
										if (num19 > 1)
										{
											rebar3.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
										hbasme74nwr.yvAUlyP0d2L(rebar3, element);
										hbasme74nwr.gUZUlSdBp55(rebar3, element, bool_20: true, double_1);
										hbasme74nwr.w9TUMCwg9Vv(rebar3);
									}
									return;
								}
								catch (Exception ex3)
								{
									MessageBox.Show("TopAdd Legacy Cut Right Error: " + ex3.Message);
									return;
								}
							}
							hbasme74nwr.h5sUlG7x3IY(list_2, xYZ9, xYZ10);
							hbasme74nwr.h5sUlG7x3IY(list_2, xYZ10, xYZ12);
							if (!(rebarSetModel_0.AnchorXRight <= 0.0))
							{
								double num50 = rebarSetModel_0.AnchorXRight * num;
								XYZ xyz_7 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num50);
								hbasme74nwr.h5sUlG7x3IY(list_2, xYZ12, xyz_7);
							}
							XYZ norm = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
							List<Curve> list4 = hbasme74nwr.Vg7UlhCOYKr(list_2);
							double num51 = xYZ11.DistanceTo(xYZ12) * 304.8;
							if (num51 >= 100.0)
							{
								if (list4.Count <= 0)
								{
									return;
								}
								try
								{
									Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, norm, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar4 != null)
									{
										if (num19 > 1)
										{
											rebar4.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
										hbasme74nwr.yvAUlyP0d2L(rebar4, element, rebarSetModel_0);
										hbasme74nwr.gUZUlSdBp55(rebar4, element, bool_20: true, double_1);
										hbasme74nwr.w9TUMCwg9Vv(rebar4);
									}
									return;
								}
								catch (Exception ex4)
								{
									MessageBox.Show($"TopAdd Error at support {startSupportIndex} (stepped): {ex4.Message}");
									return;
								}
							}
							MessageBox.Show($"TopAdd at support {startSupportIndex} (stepped): Bar too short ({num51:F0}mm)");
							return;
						}
						double num52 = ((!(num45 >= hbasme74nwr.MinBendLength)) ? hbasme74nwr.MinBendLength : num45);
						rebarSetModel_0.AnchorXRight = Math.Round(num52 / 50.0) * 50.0;
						if (rebarSetModel_0.AnchorXRight < hbasme74nwr.MinBendLength)
						{
							rebarSetModel_0.AnchorXRight = hbasme74nwr.MinBendLength;
						}
						XYZ xYZ17 = new XYZ(xYZ6.X, xYZ6.Y, num40) + xYZ3 * num20 - xYZ2 * num43;
						hbasme74nwr.h5sUlG7x3IY(list_2, xYZ9, xYZ17);
						XYZ xyz_8 = xYZ17 + new XYZ(0.0, 0.0, (0.0 - num52) * num);
						hbasme74nwr.h5sUlG7x3IY(list_2, xYZ17, xyz_8);
						List<Curve> list5 = hbasme74nwr.Vg7UlhCOYKr(list_2);
						if (list5.Count <= 0)
						{
							return;
						}
						try
						{
							if (xYZ13.IsZeroLength())
							{
								xYZ13 = new XYZ(0.0, 1.0, 0.0);
							}
							Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar5 != null)
							{
								if (num19 > 1)
								{
									rebar5.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								}
								hbasme74nwr.yvAUlyP0d2L(rebar5, element);
								hbasme74nwr.gUZUlSdBp55(rebar5, element, bool_20: true, double_1);
								hbasme74nwr.w9TUMCwg9Vv(rebar5);
							}
							return;
						}
						catch (Exception)
						{
							return;
						}
					}
				}
				else
				{
					xYZ7 = xYZ5 - xYZ2 * num23;
					xYZ8 = xYZ5 + xYZ2 * num28;
					num31 = num29;
					if (num31 > 0.0 && num31 < hbasme74nwr.MinBendLength)
					{
						num31 = hbasme74nwr.MinBendLength;
					}
				}
			}
			else
			{
				xYZ7 = xYZ6 - xYZ2 * num28;
				xYZ8 = xYZ6 + xYZ2 * num24;
				num30 = num29;
				if (num30 > 0.0 && num30 < hbasme74nwr.MinBendLength)
				{
					num30 = hbasme74nwr.MinBendLength;
				}
			}
		}
		else
		{
			double num53 = (num6 - 2.0 * hbasme74nwr.ConcreteCover - 2.0 * hbasme74nwr.StirrupDiameter - double_0) * num;
			double num54 = hbasme74nwr.MinBendLength * num;
			if (num53 < num54)
			{
				num53 = num54;
			}
			xYZ7 = xYZ5 - xYZ2 * num23;
			xYZ8 = xYZ6 - xYZ2 * num22;
			num31 = num53 * 304.8;
			if (num31 > 0.0 && num31 < hbasme74nwr.MinBendLength)
			{
				num31 = hbasme74nwr.MinBendLength;
			}
		}
		if (rebarSetModel_0.IsAutoAnchor)
		{
			if (num30 > 0.0 && !(rebarSetModel_0.AnchorXLeft >= num30))
			{
				rebarSetModel_0.AnchorXLeft = Math.Round(num30 / 50.0) * 50.0;
			}
			if (num31 > 0.0 && rebarSetModel_0.AnchorXRight < num31)
			{
				rebarSetModel_0.AnchorXRight = Math.Round(num31 / 50.0) * 50.0;
			}
		}
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, num12) + xYZ3 * num20;
		xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, num12) + xYZ3 * num20;
		List<Curve> list6 = new List<Curve>();
		double num55 = rebarSetModel_0.AnchorXLeft;
		double num56 = rebarSetModel_0.AnchorXRight;
		if (rebarSetModel_0.IsAutoAnchor && hbasme74nwr.AnchorAtBeamHeight)
		{
			double concreteCover = hbasme74nwr.ConcreteCover;
			double num57 = num6 - 2.0 * concreteCover - 2.0 * hbasme74nwr.StirrupDiameter - 2.0 * double_0;
			if (!(num57 >= hbasme74nwr.MinBendLength))
			{
				num57 = hbasme74nwr.MinBendLength;
			}
			if (!(num55 <= 0.0))
			{
				num55 = num57;
			}
			if (!(num56 <= 0.0))
			{
				num56 = num57;
			}
		}
		if (!(num55 <= 0.0))
		{
			double num58 = num55 * num;
			XYZ xyz_9 = xYZ7 + new XYZ(0.0, 0.0, 0.0 - num58);
			Line line = hbasme74nwr.MpkUlvfpe31(xyz_9, xYZ7);
			if (line != null)
			{
				list6.Add(line);
			}
		}
		List<Curve> list7 = new List<Curve>();
		bool flag2 = false;
		if (startSupportIndex != 0 || beamSpanModelV22 == null || beamSpanModelV22.VirtualSupports == null || beamSpanModelV22.VirtualSupports.Count <= 0)
		{
			if (startSupportIndex >= hbasme74nwr.Model.Spans.Count && D8S3NINrPUh != null && D8S3NINrPUh.VirtualSupports != null && D8S3NINrPUh.VirtualSupports.Count > 0)
			{
				double FP93NyOTR5j = (xYZ - xYZ7).DotProduct(xYZ2);
				BeamSectionChangePointV2 beamSectionChangePointV23 = D8S3NINrPUh.VirtualSupports.LastOrDefault((BeamSectionChangePointV2 v) => !((D8S3NINrPUh.Length - v.DistanceFromStart) / 304.8 >= FP93NyOTR5j) && (D8S3NINrPUh.Length - v.DistanceFromStart) / 304.8 > 0.1);
				if (beamSectionChangePointV23 != null)
				{
					int num59 = D8S3NINrPUh.VirtualSupports.IndexOf(beamSectionChangePointV23);
					Element element5 = element;
					if (num59 >= 0)
					{
						element5 = D8S3NINrPUh.BeamElement;
					}
					element5 = ((num59 > 0 && D8S3NINrPUh.AdditionalBeamElements != null && num59 - 1 < D8S3NINrPUh.AdditionalBeamElements.Count) ? (D8S3NINrPUh.AdditionalBeamElements[num59 - 1] ?? D8S3NINrPUh.BeamElement) : D8S3NINrPUh.BeamElement);
					double num60 = (D8S3NINrPUh.Length - beamSectionChangePointV23.DistanceFromStart) / 304.8;
					XYZ xYZ18 = xYZ - xYZ2 * num60;
					double num61 = hbasme74nwr.tyeUlQjguT5(element5, xYZ18 - xYZ2 * 0.5, bool_20: true) - num10;
					double num62 = Math.Abs(num12 - num61) * 304.8;
					if (num62 > 5.0)
					{
						flag2 = true;
						double num63 = num62 * 6.0 / 304.8;
						XYZ xYZ19 = new XYZ(xYZ18.X, xYZ18.Y, xYZ8.Z) - xYZ2 * (num63 / 2.0);
						XYZ xYZ20 = new XYZ(xYZ18.X, xYZ18.Y, num61) + xYZ2 * (num63 / 2.0);
						xYZ7 = ((!(num60 + num63 <= FP93NyOTR5j)) ? (xYZ20 - xYZ2 * 0.5) : new XYZ(xYZ7.X, xYZ7.Y, num61));
						if (!(xYZ7.DistanceTo(xYZ20) <= 0.01))
						{
							hbasme74nwr.h5sUlG7x3IY(list7, xYZ7, xYZ20);
						}
						hbasme74nwr.h5sUlG7x3IY(list7, xYZ20, xYZ19);
						hbasme74nwr.h5sUlG7x3IY(list7, xYZ19, xYZ8);
					}
				}
			}
		}
		else
		{
			double g6h3NWHR4bN = (xYZ8 - xYZ).DotProduct(xYZ2);
			BeamSectionChangePointV2 beamSectionChangePointV24 = beamSpanModelV22.VirtualSupports.FirstOrDefault((BeamSectionChangePointV2 v) => !(v.DistanceFromStart / 304.8 >= g6h3NWHR4bN) && v.DistanceFromStart / 304.8 > 0.1);
			if (beamSectionChangePointV24 != null)
			{
				int num64 = beamSpanModelV22.VirtualSupports.IndexOf(beamSectionChangePointV24);
				Element element_ = element;
				if (num64 >= 0 && beamSpanModelV22.AdditionalBeamElements != null && num64 < beamSpanModelV22.AdditionalBeamElements.Count)
				{
					element_ = beamSpanModelV22.AdditionalBeamElements[num64] ?? element;
				}
				double num65 = beamSectionChangePointV24.DistanceFromStart / 304.8;
				XYZ xYZ21 = xYZ + xYZ2 * num65;
				double num66 = hbasme74nwr.tyeUlQjguT5(element_, xYZ21 + xYZ2 * 0.5, bool_20: true) - num10;
				double num67 = Math.Abs(num12 - num66) * 304.8;
				if (num67 > 5.0)
				{
					flag2 = true;
					double num68 = num67 * 6.0 / 304.8;
					XYZ xYZ22 = new XYZ(xYZ21.X, xYZ21.Y, xYZ7.Z) - xYZ2 * (num68 / 2.0);
					XYZ xYZ23 = new XYZ(xYZ21.X, xYZ21.Y, num66) + xYZ2 * (num68 / 2.0);
					xYZ8 = ((!(num65 + num68 <= g6h3NWHR4bN)) ? (xYZ23 + xYZ2 * 0.5) : new XYZ(xYZ8.X, xYZ8.Y, num66));
					hbasme74nwr.h5sUlG7x3IY(list7, xYZ7, xYZ22);
					hbasme74nwr.h5sUlG7x3IY(list7, xYZ22, xYZ23);
					if (xYZ23.DistanceTo(xYZ8) > 0.01)
					{
						hbasme74nwr.h5sUlG7x3IY(list7, xYZ23, xYZ8);
					}
				}
			}
		}
		if (!flag2)
		{
			Line line2 = hbasme74nwr.MpkUlvfpe31(xYZ7, xYZ8);
			if (!(line2 != null))
			{
				return;
			}
			list7.Add(line2);
		}
		list6.AddRange(list7);
		if (num56 > 0.0)
		{
			double num69 = num56 * num;
			XYZ xyz_10 = xYZ8 + new XYZ(0.0, 0.0, 0.0 - num69);
			Line line3 = hbasme74nwr.MpkUlvfpe31(xYZ8, xyz_10);
			if (line3 != null)
			{
				list6.Add(line3);
			}
		}
		try
		{
			XYZ xYZ24 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
			if (xYZ24.IsZeroLength())
			{
				xYZ24 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ2);
				if (xYZ24.IsZeroLength())
				{
					xYZ24 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ24 = xYZ24.Normalize();
			List<Curve> list8 = hbasme74nwr.Vg7UlhCOYKr(list6);
			_ = xYZ7.DistanceTo(xYZ8) * 304.8;
			if (list8.Count <= 0)
			{
				return;
			}
			Rebar rebar6 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ24, list8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar6 != null)
			{
				if (num19 > 1)
				{
					rebar6.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				hbasme74nwr.yvAUlyP0d2L(rebar6, element, rebarSetModel_0);
				hbasme74nwr.gUZUlSdBp55(rebar6, element, bool_20: true, double_1);
				hbasme74nwr.w9TUMCwg9Vv(rebar6);
			}
		}
		catch (Exception)
		{
		}
	}

	public void M2ZsmiJcRBI(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		double num = 0.0032808398950131233;
		int startSupportIndex = rebarSetModel_0.StartSupportIndex;
		if (startSupportIndex < 0 || startSupportIndex >= hbasme74nwr.Model.Spans.Count)
		{
			return;
		}
		int num2 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = startSupportIndex;
		}
		if (num2 >= hbasme74nwr.Model.Spans.Count)
		{
			num2 = hbasme74nwr.Model.Spans.Count - 1;
		}
		if (num2 < startSupportIndex)
		{
			num2 = startSupportIndex;
		}
		BeamSpanModelV2 beamSpanModelV22 = hbasme74nwr.Model.Spans[startSupportIndex];
		BeamSpanModelV2 beamSpanModelV23 = hbasme74nwr.Model.Spans[num2];
		XYZ startPoint = beamSpanModelV22.StartPoint;
		XYZ endPoint = beamSpanModelV23.EndPoint;
		XYZ xYZ = (endPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		double num3 = Math.Min(beamSpanModelV22.Width, beamSpanModelV23.Width);
		if (!(beamSpanModelV22.Height <= 0.0))
		{
			_ = beamSpanModelV22.Height;
		}
		double num4 = beamSpanModelV22.LeftSupportWidth * num;
		double num5 = beamSpanModelV23.RightSupportWidth * num;
		XYZ xYZ2 = startPoint + xYZ * (num4 / 2.0);
		XYZ xYZ3 = endPoint - xYZ * (num5 / 2.0);
		XYZ xYZ4 = (xYZ2 + xYZ3) / 2.0;
		Element element = beamSpanModelV22.BeamElement;
		double num6 = beamSpanModelV22.StartPoint.DistanceTo(xYZ4);
		double num7 = 0.0;
		BeamSpanModelV2 beamSpanModelV24 = beamSpanModelV22;
		for (int i = startSupportIndex; i <= num2; i++)
		{
			BeamSpanModelV2 beamSpanModelV25 = hbasme74nwr.Model.Spans[i];
			double num8 = beamSpanModelV25.Length / 304.8;
			if (num7 + num8 < num6)
			{
				num7 += num8;
				continue;
			}
			element = beamSpanModelV25.BeamElement;
			beamSpanModelV24 = beamSpanModelV25;
			break;
		}
		if (element == null)
		{
			element = beamSpanModelV22.BeamElement;
			beamSpanModelV24 = beamSpanModelV22;
		}
		if (element != null && beamSpanModelV24.VirtualSupports != null && beamSpanModelV24.VirtualSupports.Count > 0)
		{
			double num9 = (num6 - num7) * 304.8;
			for (int j = 0; j < beamSpanModelV24.VirtualSupports.Count; j++)
			{
				if (!(num9 < beamSpanModelV24.VirtualSupports[j].DistanceFromStart) && beamSpanModelV24.AdditionalBeamElements != null && j < beamSpanModelV24.AdditionalBeamElements.Count && beamSpanModelV24.AdditionalBeamElements[j] != null)
				{
					element = beamSpanModelV24.AdditionalBeamElements[j];
				}
			}
		}
		if (element == null)
		{
			return;
		}
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ5 = xYZ.CrossProduct(source).Normalize();
		if (xYZ5.IsZeroLength())
		{
			xYZ5 = new XYZ(1.0, 0.0, 0.0);
		}
		double num10 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ6 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(xYZ4, xYZ).Project(xYZ6);
				if (intersectionResult != null)
				{
					num10 = (xYZ6 - intersectionResult.XYZPoint).DotProduct(xYZ5);
				}
			}
		}
		catch
		{
		}
		xYZ4 += xYZ5 * num10;
		double num11 = (hbasme74nwr.ConcreteCover + hbasme74nwr.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * hbasme74nwr.LayerSpacing) * num;
		double double_1 = hbasme74nwr.ConcreteCover + hbasme74nwr.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * hbasme74nwr.LayerSpacing;
		double z = hbasme74nwr.tyeUlQjguT5(element, xYZ4, bool_20: false) + num11;
		double num12 = num3 * num;
		double num13 = hbasme74nwr.ConcreteCover * num;
		double num14 = hbasme74nwr.StirrupDiameter * num;
		double num15 = double_0 * num;
		double num16 = num12 - 2.0 * num13 - 2.0 * num14 - num15;
		double num17 = num16 / 2.0;
		double num18 = rebarSetModel_0.AnchorLeft * num;
		double num19 = rebarSetModel_0.AnchorRight * num;
		XYZ xYZ7 = xYZ4 - xYZ * num18;
		XYZ xYZ8 = xYZ4 + xYZ * num19;
		double arrayLength = num16;
		int num20 = rebarSetModel_0.Quantity;
		if (!(num3 >= 150.0))
		{
			num20 = 1;
		}
		double num21;
		if (num20 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num21 = num17;
				arrayLength = num16;
			}
			else
			{
				double num22 = num16 / (2.0 * (double)num20);
				num21 = num17 - num22;
				arrayLength = 2.0 * num22;
			}
		}
		else
		{
			num21 = 0.0;
		}
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ5 * num21;
		xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, z) + xYZ5 * num21;
		List<Curve> list = new List<Curve>();
		if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
		{
			double anchorXLeft = rebarSetModel_0.AnchorXLeft;
			double z2 = ((anchorXLeft >= hbasme74nwr.MinBendLength) ? anchorXLeft : hbasme74nwr.MinBendLength) * num;
			XYZ xyz_ = xYZ7 + new XYZ(0.0, 0.0, z2);
			Line line = hbasme74nwr.MpkUlvfpe31(xyz_, xYZ7);
			if (line != null)
			{
				list.Add(line);
			}
		}
		Line line2 = hbasme74nwr.MpkUlvfpe31(xYZ7, xYZ8);
		if (!(line2 != null))
		{
			return;
		}
		list.Add(line2);
		if (rebarSetModel_0.AnchorXRight > 0.0)
		{
			double anchorXRight = rebarSetModel_0.AnchorXRight;
			double z3 = ((!(anchorXRight >= hbasme74nwr.MinBendLength)) ? hbasme74nwr.MinBendLength : anchorXRight) * num;
			XYZ xyz_2 = xYZ8 + new XYZ(0.0, 0.0, z3);
			Line line3 = hbasme74nwr.MpkUlvfpe31(xYZ8, xyz_2);
			if (line3 != null)
			{
				list.Add(line3);
			}
		}
		try
		{
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ9 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ);
			if (xYZ9.IsZeroLength())
			{
				xYZ9 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ);
				if (xYZ9.IsZeroLength())
				{
					xYZ9 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ9 = xYZ9.Normalize();
			List<Curve> list2 = hbasme74nwr.Vg7UlhCOYKr(list);
			if (list2.Count <= 0)
			{
				return;
			}
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ9, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num20 > 1)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num20, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				hbasme74nwr.yvAUlyP0d2L(rebar, element, rebarSetModel_0);
				hbasme74nwr.gUZUlSdBp55(rebar, element, bool_20: false, double_1);
				hbasme74nwr.w9TUMCwg9Vv(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static bool V33LBZwCMAjikQbkVLhX()
	{
		return djNk7qwClrZ2I9dn5Y2v == null;
	}
}
