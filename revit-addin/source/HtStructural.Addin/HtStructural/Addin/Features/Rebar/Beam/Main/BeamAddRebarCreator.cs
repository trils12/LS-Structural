using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamAddRebarCreator
{
	private readonly BeamDetailingViewModel zRxsU78LuI9;

	private readonly UIDocument IWgsUOCBFRd;

	private readonly Document zujsUqf83eH;

	internal static object ifpxvLwHQTr2oPTnZrQ5;

	public BeamAddRebarCreator(BeamDetailingViewModel beamDetailingViewModel_1)
	{
		zRxsU78LuI9 = beamDetailingViewModel_1;
		if (beamDetailingViewModel_1 != null)
		{
			IWgsUOCBFRd = beamDetailingViewModel_1.UIDoc;
			zujsUqf83eH = beamDetailingViewModel_1.Doc;
		}
	}

	public void FZhsUuxFBcN(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		double num;
		int startSupportIndex;
		BeamSpanModel iKK3LmXHYKA;
		BeamSpanModel beamSpanModel;
		object obj;
		if (rebarSetModel_0.PlacementMode != RebarPlacementMode.BySpan)
		{
			num = 0.0032808398950131233;
			startSupportIndex = rebarSetModel_0.StartSupportIndex;
			if (startSupportIndex < 0 || startSupportIndex > zRxsU78LuI9.Model.Spans.Count)
			{
				return;
			}
			iKK3LmXHYKA = ((startSupportIndex <= 0) ? null : zRxsU78LuI9.Model.Spans[startSupportIndex - 1]);
			beamSpanModel = ((startSupportIndex >= zRxsU78LuI9.Model.Spans.Count) ? null : zRxsU78LuI9.Model.Spans[startSupportIndex]);
			if (beamSpanModel != null)
			{
				obj = beamSpanModel.BeamElement;
				if (obj != null)
				{
					goto IL_1a23;
				}
			}
			else
			{
				obj = null;
			}
			obj = iKK3LmXHYKA?.BeamElement;
			goto IL_1a23;
		}
		xJksU12qYQ4(document_1, rebarSetModel_0, rebarBarType_0, double_0);
		return;
		IL_1a23:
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
			BeamSpanModel beamSpanModel2 = beamSpanModel;
			double num2 = ((iKK3LmXHYKA != null) ? iKK3LmXHYKA.Height : 0.0);
			double num3 = ((iKK3LmXHYKA != null) ? iKK3LmXHYKA.Width : 0.0);
			Element element2 = ((iKK3LmXHYKA != null) ? iKK3LmXHYKA.BeamElement : null);
			if (iKK3LmXHYKA != null && iKK3LmXHYKA.VirtualSupports != null && iKK3LmXHYKA.VirtualSupports.Count > 0)
			{
				BeamSectionChangePoint beamSectionChangePoint = iKK3LmXHYKA.VirtualSupports.Last();
				num2 = ((!(beamSectionChangePoint.HeightAfter <= 0.0)) ? beamSectionChangePoint.HeightAfter : num2);
				num3 = ((beamSectionChangePoint.WidthAfter <= 0.0) ? num3 : beamSectionChangePoint.WidthAfter);
				if (iKK3LmXHYKA.VirtualSupports.Count <= iKK3LmXHYKA.AdditionalBeamElements?.Count)
				{
					element2 = iKK3LmXHYKA.AdditionalBeamElements[iKK3LmXHYKA.VirtualSupports.Count - 1] ?? iKK3LmXHYKA.BeamElement;
				}
			}
			double height = beamSpanModel2.Height;
			if (num2 <= height || iKK3LmXHYKA == null)
			{
				xYZ = beamSpanModel2.StartPoint;
				num4 = beamSpanModel2.LeftSupportWidth * num;
				xYZ2 = (beamSpanModel2.EndPoint - beamSpanModel2.StartPoint).Normalize();
				num5 = beamSpanModel2.Width;
				num6 = ((!(height <= 0.0)) ? height : 500.0);
				element = beamSpanModel2.BeamElement;
			}
			else
			{
				xYZ = iKK3LmXHYKA.EndPoint;
				num4 = iKK3LmXHYKA.RightSupportWidth * num;
				xYZ2 = (iKK3LmXHYKA.EndPoint - iKK3LmXHYKA.StartPoint).Normalize();
				num5 = num3;
				num6 = ((num2 <= 0.0) ? 500.0 : num2);
				element = element2 ?? iKK3LmXHYKA.BeamElement;
			}
		}
		else if (startSupportIndex < zRxsU78LuI9.Model.Spans.Count)
		{
			BeamSpanModel beamSpanModel3 = beamSpanModel;
			double num7 = ((iKK3LmXHYKA == null) ? 0.0 : iKK3LmXHYKA.Height);
			double num8 = ((iKK3LmXHYKA != null) ? iKK3LmXHYKA.Width : 0.0);
			Element element3 = ((iKK3LmXHYKA != null) ? iKK3LmXHYKA.BeamElement : null);
			if (iKK3LmXHYKA != null && iKK3LmXHYKA.VirtualSupports != null && iKK3LmXHYKA.VirtualSupports.Count > 0)
			{
				BeamSectionChangePoint beamSectionChangePoint2 = iKK3LmXHYKA.VirtualSupports.Last();
				num7 = ((beamSectionChangePoint2.HeightAfter <= 0.0) ? num7 : beamSectionChangePoint2.HeightAfter);
				num8 = ((beamSectionChangePoint2.WidthAfter <= 0.0) ? num8 : beamSectionChangePoint2.WidthAfter);
				if (iKK3LmXHYKA.VirtualSupports.Count <= iKK3LmXHYKA.AdditionalBeamElements?.Count)
				{
					element3 = iKK3LmXHYKA.AdditionalBeamElements[iKK3LmXHYKA.VirtualSupports.Count - 1] ?? iKK3LmXHYKA.BeamElement;
				}
			}
			double height2 = beamSpanModel3.Height;
			if (num7 <= height2 || iKK3LmXHYKA == null)
			{
				xYZ = beamSpanModel3.StartPoint;
				num4 = beamSpanModel3.LeftSupportWidth * num;
				xYZ2 = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).Normalize();
				num5 = beamSpanModel3.Width;
				num6 = ((height2 <= 0.0) ? 500.0 : height2);
				element = beamSpanModel3.BeamElement;
			}
			else
			{
				xYZ = iKK3LmXHYKA.EndPoint;
				num4 = iKK3LmXHYKA.RightSupportWidth * num;
				xYZ2 = (iKK3LmXHYKA.EndPoint - iKK3LmXHYKA.StartPoint).Normalize();
				num5 = num8;
				num6 = ((num7 <= 0.0) ? 500.0 : num7);
				element = element3 ?? iKK3LmXHYKA.BeamElement;
			}
		}
		else
		{
			BeamSpanModel beamSpanModel4 = iKK3LmXHYKA;
			if (beamSpanModel4 == null)
			{
				MessageBox.Show($"TopAdd: spanLeft is null for supportIdx={startSupportIndex}, Spans.Count={zRxsU78LuI9.Model.Spans.Count}");
				return;
			}
			if (beamSpanModel4.BeamElement == null)
			{
				MessageBox.Show($"TopAdd: spanLeft.BeamElement is null for supportIdx={startSupportIndex}");
				return;
			}
			xYZ = beamSpanModel4.EndPoint;
			num4 = beamSpanModel4.RightSupportWidth * num;
			xYZ2 = (beamSpanModel4.EndPoint - beamSpanModel4.StartPoint).Normalize();
			num5 = beamSpanModel4.Width;
			num6 = ((beamSpanModel4.Height <= 0.0) ? 500.0 : beamSpanModel4.Height);
			element = beamSpanModel4.BeamElement;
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
		double num10 = (zRxsU78LuI9.ConcreteCover + zRxsU78LuI9.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * zRxsU78LuI9.LayerSpacing) * num;
		double double_1 = zRxsU78LuI9.ConcreteCover + zRxsU78LuI9.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * zRxsU78LuI9.LayerSpacing;
		bool flag = rebarSetModel_0.Type.ToString().Contains("Bottom");
		double num11 = zRxsU78LuI9.EvyskPMET2f(element, xYZ, !flag);
		double num12 = ((!flag) ? (num11 - num10) : (num11 + num10));
		double num13 = num5 * num;
		double num14 = zRxsU78LuI9.ConcreteCover * num;
		double num15 = zRxsU78LuI9.StirrupDiameter * num;
		double num16 = double_0 * num;
		double num17 = num13 - 2.0 * num14 - 2.0 * num15 - num16;
		double num18 = num17 / 2.0;
		int num19 = rebarSetModel_0.Quantity;
		if (!(num5 >= 150.0))
		{
			num19 = 1;
		}
		double num20 = num17;
		double num21;
		if (num19 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num21 = num18;
				num20 = num17;
			}
			else
			{
				double num22 = num17 / (2.0 * (double)num19);
				num21 = num18 - num22;
				num20 = 2.0 * num22;
			}
		}
		else
		{
			num21 = 0.0;
			if (rebarSetModel_0.LayerIndex >= 2)
			{
				int num23 = zRxsU78LuI9.xhWskrZavTe(!flag);
				if (num23 > 1)
				{
					List<int> list = LayerBarDistributionHelper.C6NnDWvBwBM(num23, 1, rebarSetModel_0.LayerDistributionMode, rebarSetModel_0.CustomColumnIndices);
					double num24 = ((list != null && list.Count > 0) ? ((double)list[0] / (double)(num23 - 1)) : 0.0);
					num21 = num18 - num24 * num17;
				}
			}
		}
		double num25 = Math.Max(zRxsU78LuI9.ConcreteCover, zRxsU78LuI9.TopAddEdgeOffset) * num;
		double num26 = rebarSetModel_0.AnchorLeft * num;
		double num27 = rebarSetModel_0.AnchorRight * num;
		double num28 = zRxsU78LuI9.TopAnchorMultiplier * double_0;
		double num29 = num28 * num;
		double num30 = num4 - num25;
		if (!(num30 >= 0.0))
		{
			num30 = 0.0;
		}
		double num31 = num29;
		double num32 = 0.0;
		if (num31 <= num30)
		{
			num32 = 0.0;
		}
		else
		{
			num31 = num30;
			double num33 = (double)Math.Max(0, rebarSetModel_0.LayerIndex - 1) * ((zRxsU78LuI9.LayerSpacing <= 0.0) ? 35.0 : zRxsU78LuI9.LayerSpacing);
			double num34 = Math.Max(zRxsU78LuI9.MinBendLength, Math.Round(num6 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - 2.0 * double_0 - num33));
			num32 = (zRxsU78LuI9.AnchorAtBeamHeight ? num34 : Math.Max(zRxsU78LuI9.MinBendLength, Math.Round(num28 - num31 * 304.8)));
		}
		XYZ xYZ5 = xYZ - xYZ2 * (num4 / 2.0);
		XYZ xYZ6 = xYZ + xYZ2 * (num4 / 2.0);
		XYZ xYZ7 = xYZ;
		XYZ xYZ8 = xYZ;
		double num35 = 0.0;
		double num36 = 0.0;
		int endSupportIndex = rebarSetModel_0.EndSupportIndex;
		if (endSupportIndex <= startSupportIndex || endSupportIndex > zRxsU78LuI9.Model.Spans.Count)
		{
			bool num37 = startSupportIndex == 0 && (!(num4 > num25) || (beamSpanModel != null && beamSpanModel.LeftSupportHeight > 0.0));
			int num38;
			if (startSupportIndex < zRxsU78LuI9.Model.Spans.Count)
			{
				num38 = 0;
			}
			else if (!(num4 > num25))
			{
				num38 = 1;
			}
			else
			{
				BeamSpanModel beamSpanModel5 = iKK3LmXHYKA;
				num38 = ((beamSpanModel5 != null && beamSpanModel5.RightSupportHeight > 0.0) ? 1 : 0);
			}
			bool flag2 = (byte)num38 != 0;
			if (!num37)
			{
				if (!flag2)
				{
					if (startSupportIndex == 0)
					{
						xYZ7 = xYZ6 - xYZ2 * num31;
						xYZ8 = xYZ6 + xYZ2 * num27;
						xYZ7 = xYZ6 - xYZ2 * ((rebarSetModel_0.AnchorLeft <= rebarSetModel_0.AnchorXLeft) ? num31 : Math.Min(num30, (rebarSetModel_0.AnchorLeft - rebarSetModel_0.AnchorXLeft) * num));
						num35 = ((rebarSetModel_0.AnchorLeft <= 0.0) ? num32 : rebarSetModel_0.AnchorXLeft);
						if (!(num35 <= 0.0) && num35 < zRxsU78LuI9.MinBendLength)
						{
							num35 = zRxsU78LuI9.MinBendLength;
						}
					}
					else if (startSupportIndex < zRxsU78LuI9.Model.Spans.Count)
					{
						if ((beamSpanModel != null && beamSpanModel.LeftSupportHeight > 0.0) || !(rebarSetModel_0.AnchorXLeft <= 0.0) || rebarSetModel_0.AnchorXRight > 0.0)
						{
							if (!(num35 > 0.0))
							{
								num35 = rebarSetModel_0.AnchorXLeft;
							}
							if (num36 <= 0.0)
							{
								num36 = rebarSetModel_0.AnchorXRight;
							}
							if (num35 > 0.0 && num35 < zRxsU78LuI9.MinBendLength)
							{
								num35 = zRxsU78LuI9.MinBendLength;
							}
							if (!(num36 <= 0.0) && num36 < zRxsU78LuI9.MinBendLength)
							{
								num36 = zRxsU78LuI9.MinBendLength;
							}
						}
						double num39 = num26;
						double num40 = num27;
						xYZ7 = xYZ5 - xYZ2 * num39;
						xYZ8 = xYZ6 + xYZ2 * num40;
						double num41 = num11;
						double num42 = num11;
						Element element4 = iKK3LmXHYKA?.BeamElement;
						if (iKK3LmXHYKA != null && iKK3LmXHYKA.VirtualSupports != null && iKK3LmXHYKA.VirtualSupports.Count > 0 && iKK3LmXHYKA.VirtualSupports.Count <= iKK3LmXHYKA.AdditionalBeamElements?.Count)
						{
							element4 = iKK3LmXHYKA.AdditionalBeamElements[iKK3LmXHYKA.VirtualSupports.Count - 1] ?? iKK3LmXHYKA.BeamElement;
						}
						if (element4 != null && iKK3LmXHYKA != null)
						{
							num41 = zRxsU78LuI9.YCaskZcpLrQ(iKK3LmXHYKA, !flag);
						}
						if (beamSpanModel?.BeamElement != null)
						{
							num42 = zRxsU78LuI9.YCaskZcpLrQ(beamSpanModel, !flag);
						}
						double num43 = Math.Abs(num41 - num42) * 304.8;
						double num44 = num11;
						double num45 = num11;
						double num46 = 0.0;
						if (!(num43 <= 5.0))
						{
							num44 = num41;
							num45 = num42;
							double num47 = ((!flag) ? (num44 - num10) : (num44 + num10));
							double num48 = ((!flag) ? (num45 - num10) : (num45 + num10));
							num46 = Math.Abs(num47 - num48) * 304.8;
						}
						double z = (flag ? (num44 + num10) : (num44 - num10));
						double z2 = ((!flag) ? (num45 - num10) : (num45 + num10));
						if (num46 > 5.0)
						{
							if (rebarSetModel_0.IsAutoAnchor)
							{
								if (!(num35 <= 0.0) && rebarSetModel_0.AnchorXLeft <= 0.0)
								{
									rebarSetModel_0.AnchorXLeft = Math.Round(num35);
								}
								if (!(num36 <= 0.0) && rebarSetModel_0.AnchorXRight <= 0.0)
								{
									rebarSetModel_0.AnchorXRight = Math.Round(num36);
								}
							}
							XYZ xYZ9 = new XYZ(xYZ5.X, xYZ5.Y, z) + xYZ3 * num21;
							XYZ xYZ10 = new XYZ(xYZ6.X, xYZ6.Y, z2) + xYZ3 * num21;
							XYZ xYZ11 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ3 * num21;
							XYZ xYZ12 = new XYZ(xYZ8.X, xYZ8.Y, z2) + xYZ3 * num21;
							XYZ xYZ13 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
							double num49 = zRxsU78LuI9.TopAddEdgeOffset * num;
							double num50 = (num4 - num49) * 304.8;
							double val = num28 - num50;
							double num51 = Math.Max(10.0 * double_0, val);
							if (rebarSetModel_0.SplitSide != RebarSplitSide.Right)
							{
								List<Curve> list_ = new List<Curve>();
								if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
								{
									double num52 = rebarSetModel_0.AnchorXLeft * num;
									XYZ xyz_ = xYZ11 + new XYZ(0.0, 0.0, 0.0 - num52);
									zRxsU78LuI9.TakskTbj96l(list_, xyz_, xYZ11);
								}
								zRxsU78LuI9.TakskTbj96l(list_, xYZ11, xYZ9);
								if (rebarSetModel_0.SplitSide != RebarSplitSide.Left)
								{
									if (num46 > 51.0)
									{
										XYZ xYZ14 = new XYZ(xYZ6.X, xYZ6.Y, z) + xYZ3 * num21 - xYZ2 * num49;
										zRxsU78LuI9.TakskTbj96l(list_, xYZ9, xYZ14);
										XYZ xyz_2 = xYZ14 + new XYZ(0.0, 0.0, (0.0 - num51) * num);
										zRxsU78LuI9.TakskTbj96l(list_, xYZ14, xyz_2);
										List<Curve> list2 = zRxsU78LuI9.qf1sk3Obcv3(list_);
										if (list2.Count > 0)
										{
											try
											{
												Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar != null)
												{
													if (num19 > 1)
													{
														rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
													}
													zRxsU78LuI9.Kgtsk63BMBM(rebar, element);
													zRxsU78LuI9.jTbsk0fe8Wu(rebar, element, bool_89: true, double_1);
													zRxsU78LuI9.yyrskXqt1rv(rebar, rebarSetModel_0, !flag, num19, num20, xYZ3);
													zRxsU78LuI9.PblsAHpuoPD(rebar);
												}
											}
											catch (Exception ex)
											{
												MessageBox.Show("TopAdd Legacy Cut Left Error: " + ex.Message);
											}
										}
										XYZ xYZ15 = new XYZ(xYZ5.X, xYZ5.Y, z2) + xYZ3 * num21 + xYZ2 * num49;
										List<Curve> list_2 = new List<Curve>();
										XYZ xyz_3 = xYZ15 + new XYZ(0.0, 0.0, (0.0 - num51) * num);
										zRxsU78LuI9.TakskTbj96l(list_2, xyz_3, xYZ15);
										zRxsU78LuI9.TakskTbj96l(list_2, xYZ15, xYZ10);
										zRxsU78LuI9.TakskTbj96l(list_2, xYZ10, xYZ12);
										if (!(rebarSetModel_0.AnchorXRight <= 0.0))
										{
											double num53 = rebarSetModel_0.AnchorXRight * num;
											XYZ xyz_4 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num53);
											zRxsU78LuI9.TakskTbj96l(list_2, xYZ12, xyz_4);
										}
										List<Curve> list3 = zRxsU78LuI9.qf1sk3Obcv3(list_2);
										if (list3.Count <= 0)
										{
											return;
										}
										try
										{
											Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar2 != null)
											{
												if (num19 > 1)
												{
													rebar2.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
												}
												zRxsU78LuI9.Kgtsk63BMBM(rebar2, element);
												zRxsU78LuI9.jTbsk0fe8Wu(rebar2, element, bool_89: true, double_1);
												zRxsU78LuI9.yyrskXqt1rv(rebar2, rebarSetModel_0, !flag, num19, num20, xYZ3);
												zRxsU78LuI9.PblsAHpuoPD(rebar2);
											}
											return;
										}
										catch (Exception ex2)
										{
											MessageBox.Show("TopAdd Legacy Cut Right Error: " + ex2.Message);
											return;
										}
									}
									zRxsU78LuI9.TakskTbj96l(list_, xYZ9, xYZ10);
									zRxsU78LuI9.TakskTbj96l(list_, xYZ10, xYZ12);
									if (rebarSetModel_0.AnchorXRight > 0.0)
									{
										double num54 = rebarSetModel_0.AnchorXRight * num;
										XYZ xyz_5 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num54);
										zRxsU78LuI9.TakskTbj96l(list_, xYZ12, xyz_5);
									}
									XYZ norm = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
									List<Curve> list4 = zRxsU78LuI9.qf1sk3Obcv3(list_);
									double num55 = xYZ11.DistanceTo(xYZ12) * 304.8;
									if (num55 >= 100.0)
									{
										if (list4.Count <= 0)
										{
											return;
										}
										try
										{
											Rebar rebar3 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, norm, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar3 != null)
											{
												if (num19 > 1)
												{
													rebar3.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
												}
												zRxsU78LuI9.Kgtsk63BMBM(rebar3, element, rebarSetModel_0);
												zRxsU78LuI9.jTbsk0fe8Wu(rebar3, element, bool_89: true, double_1);
												zRxsU78LuI9.yyrskXqt1rv(rebar3, rebarSetModel_0, !flag, num19, num20, xYZ3);
												zRxsU78LuI9.PblsAHpuoPD(rebar3);
											}
											return;
										}
										catch (Exception ex3)
										{
											MessageBox.Show($"TopAdd Error at support {startSupportIndex} (stepped): {ex3.Message}");
											return;
										}
									}
									MessageBox.Show($"TopAdd at support {startSupportIndex} (stepped): Bar too short ({num55:F0}mm)");
									return;
								}
								double num56 = ((num51 >= zRxsU78LuI9.MinBendLength) ? num51 : zRxsU78LuI9.MinBendLength);
								rebarSetModel_0.AnchorXRight = Math.Round(num56 / 50.0) * 50.0;
								if (!(rebarSetModel_0.AnchorXRight >= zRxsU78LuI9.MinBendLength))
								{
									rebarSetModel_0.AnchorXRight = zRxsU78LuI9.MinBendLength;
								}
								XYZ xYZ16 = new XYZ(xYZ6.X, xYZ6.Y, z) + xYZ3 * num21 - xYZ2 * num49;
								zRxsU78LuI9.TakskTbj96l(list_, xYZ9, xYZ16);
								XYZ xyz_6 = xYZ16 + new XYZ(0.0, 0.0, (0.0 - num56) * num);
								zRxsU78LuI9.TakskTbj96l(list_, xYZ16, xyz_6);
								List<Curve> list5 = zRxsU78LuI9.qf1sk3Obcv3(list_);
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
									Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar4 != null)
									{
										if (num19 > 1)
										{
											rebar4.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
										zRxsU78LuI9.Kgtsk63BMBM(rebar4, element);
										zRxsU78LuI9.jTbsk0fe8Wu(rebar4, element, bool_89: true, double_1);
										zRxsU78LuI9.yyrskXqt1rv(rebar4, rebarSetModel_0, !flag, num19, num20, xYZ3);
										zRxsU78LuI9.PblsAHpuoPD(rebar4);
									}
									return;
								}
								catch (Exception)
								{
									return;
								}
							}
							double num57 = ((!(num51 >= zRxsU78LuI9.MinBendLength)) ? zRxsU78LuI9.MinBendLength : num51);
							rebarSetModel_0.AnchorXLeft = Math.Round(num57 / 50.0) * 50.0;
							if (!(rebarSetModel_0.AnchorXLeft >= zRxsU78LuI9.MinBendLength))
							{
								rebarSetModel_0.AnchorXLeft = zRxsU78LuI9.MinBendLength;
							}
							XYZ xYZ17 = new XYZ(xYZ5.X, xYZ5.Y, z2) + xYZ3 * num21 + xYZ2 * num49;
							List<Curve> list_3 = new List<Curve>();
							XYZ xyz_7 = xYZ17 + new XYZ(0.0, 0.0, (0.0 - num51) * num);
							zRxsU78LuI9.TakskTbj96l(list_3, xyz_7, xYZ17);
							zRxsU78LuI9.TakskTbj96l(list_3, xYZ17, xYZ10);
							zRxsU78LuI9.TakskTbj96l(list_3, xYZ10, xYZ12);
							if (!(rebarSetModel_0.AnchorXRight <= 0.0))
							{
								double num58 = rebarSetModel_0.AnchorXRight * num;
								XYZ xyz_8 = xYZ12 + new XYZ(0.0, 0.0, 0.0 - num58);
								zRxsU78LuI9.TakskTbj96l(list_3, xYZ12, xyz_8);
							}
							List<Curve> list6 = zRxsU78LuI9.qf1sk3Obcv3(list_3);
							if (list6.Count <= 0)
							{
								return;
							}
							try
							{
								if (xYZ13.IsZeroLength())
								{
									xYZ13 = new XYZ(0.0, 1.0, 0.0);
								}
								Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list6, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar5 != null)
								{
									if (num19 > 1)
									{
										rebar5.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									zRxsU78LuI9.Kgtsk63BMBM(rebar5, element);
									zRxsU78LuI9.jTbsk0fe8Wu(rebar5, element, bool_89: true, double_1);
									zRxsU78LuI9.yyrskXqt1rv(rebar5, rebarSetModel_0, !flag, num19, num20, xYZ3);
									zRxsU78LuI9.PblsAHpuoPD(rebar5);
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
						xYZ7 = xYZ5 - xYZ2 * num26;
						xYZ8 = xYZ5 + xYZ2 * num31;
						xYZ8 = xYZ5 + xYZ2 * ((rebarSetModel_0.AnchorRight <= rebarSetModel_0.AnchorXRight) ? num31 : Math.Min(num30, (rebarSetModel_0.AnchorRight - rebarSetModel_0.AnchorXRight) * num));
						num36 = ((!(rebarSetModel_0.AnchorRight <= 0.0)) ? rebarSetModel_0.AnchorXRight : num32);
						if (num36 > 0.0 && num36 < zRxsU78LuI9.MinBendLength)
						{
							num36 = zRxsU78LuI9.MinBendLength;
						}
					}
				}
				else
				{
					double num59 = (num6 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
					double num60 = zRxsU78LuI9.MinBendLength * num;
					if (num59 < num60)
					{
						num59 = num60;
					}
					xYZ7 = xYZ5 - xYZ2 * num26;
					xYZ8 = xYZ6 - xYZ2 * num25;
					num36 = num59 * 304.8;
					if (num36 > 0.0 && num36 < zRxsU78LuI9.MinBendLength)
					{
						num36 = zRxsU78LuI9.MinBendLength;
					}
				}
			}
			else
			{
				double num61 = (num6 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
				double num62 = zRxsU78LuI9.MinBendLength * num;
				if (num61 < num62)
				{
					num61 = num62;
				}
				xYZ7 = xYZ5 + xYZ2 * num25;
				xYZ8 = xYZ6 + xYZ2 * num27;
				num35 = num61 * 304.8;
				if (num35 > 0.0 && num35 < zRxsU78LuI9.MinBendLength)
				{
					num35 = zRxsU78LuI9.MinBendLength;
				}
			}
		}
		else
		{
			BeamSpanModel beamSpanModel6 = ((endSupportIndex <= 0) ? null : zRxsU78LuI9.Model.Spans[endSupportIndex - 1]);
			BeamSpanModel beamSpanModel7 = ((endSupportIndex < zRxsU78LuI9.Model.Spans.Count) ? zRxsU78LuI9.Model.Spans[endSupportIndex] : null);
			XYZ xYZ18;
			double num63;
			double num64;
			if (endSupportIndex < zRxsU78LuI9.Model.Spans.Count)
			{
				BeamSpanModel beamSpanModel8 = beamSpanModel7;
				xYZ18 = beamSpanModel8.StartPoint;
				num63 = beamSpanModel8.LeftSupportWidth * num;
				num64 = ((beamSpanModel8.Height <= 0.0) ? 500.0 : beamSpanModel8.Height);
			}
			else
			{
				BeamSpanModel beamSpanModel9 = beamSpanModel6;
				xYZ18 = beamSpanModel9.EndPoint;
				num63 = beamSpanModel9.RightSupportWidth * num;
				num64 = ((!(beamSpanModel9.Height <= 0.0)) ? beamSpanModel9.Height : 500.0);
			}
			XYZ xYZ19 = xYZ18 - xYZ2 * (num63 / 2.0);
			XYZ xYZ20 = xYZ18 + xYZ2 * (num63 / 2.0);
			if (startSupportIndex == 0 && (!(num4 > num25) || (beamSpanModel != null && beamSpanModel.LeftSupportHeight > 0.0)))
			{
				double num65 = (num6 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
				double num66 = zRxsU78LuI9.MinBendLength * num;
				if (!(num65 >= num66))
				{
					num65 = num66;
				}
				xYZ7 = xYZ5 + xYZ2 * num25;
				num35 = num65 * 304.8;
			}
			else if (startSupportIndex != 0)
			{
				xYZ7 = xYZ5 - xYZ2 * num26;
				num35 = rebarSetModel_0.AnchorXLeft;
			}
			else
			{
				xYZ7 = xYZ6 - xYZ2 * num31;
				xYZ7 = xYZ6 - xYZ2 * ((rebarSetModel_0.AnchorLeft <= rebarSetModel_0.AnchorXLeft) ? num31 : Math.Min(num30, (rebarSetModel_0.AnchorLeft - rebarSetModel_0.AnchorXLeft) * num));
				num35 = ((rebarSetModel_0.AnchorLeft <= 0.0) ? num32 : rebarSetModel_0.AnchorXLeft);
			}
			if (!(num35 <= 0.0) && num35 < zRxsU78LuI9.MinBendLength)
			{
				num35 = zRxsU78LuI9.MinBendLength;
			}
			if (endSupportIndex >= zRxsU78LuI9.Model.Spans.Count && (num63 <= num25 || (beamSpanModel6 != null && beamSpanModel6.RightSupportHeight > 0.0)))
			{
				double num67 = (num64 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
				double num68 = zRxsU78LuI9.MinBendLength * num;
				if (!(num67 >= num68))
				{
					num67 = num68;
				}
				xYZ8 = xYZ20 - xYZ2 * num25;
				num36 = num67 * 304.8;
			}
			else if (endSupportIndex >= zRxsU78LuI9.Model.Spans.Count)
			{
				double num69 = num63 - num25;
				if (num69 < 0.0)
				{
					num69 = 0.0;
				}
				double num70 = num29;
				double num71 = 0.0;
				if (!(num70 <= num69))
				{
					num70 = num69;
					num71 = num28 - num70 * 304.8;
				}
				xYZ8 = xYZ19 + xYZ2 * num70;
				xYZ8 = xYZ19 + xYZ2 * ((rebarSetModel_0.AnchorRight <= rebarSetModel_0.AnchorXRight) ? num70 : Math.Min(num69, (rebarSetModel_0.AnchorRight - rebarSetModel_0.AnchorXRight) * num));
				num36 = ((rebarSetModel_0.AnchorRight <= 0.0) ? num71 : rebarSetModel_0.AnchorXRight);
			}
			else
			{
				xYZ8 = xYZ20 + xYZ2 * num27;
				num36 = rebarSetModel_0.AnchorXRight;
			}
			if (num36 > 0.0 && num36 < zRxsU78LuI9.MinBendLength)
			{
				num36 = zRxsU78LuI9.MinBendLength;
			}
		}
		if (rebarSetModel_0.IsAutoAnchor)
		{
			if (!(num35 <= 0.0) && rebarSetModel_0.AnchorXLeft <= 0.0)
			{
				rebarSetModel_0.AnchorXLeft = Math.Round(num35);
			}
			if (!(num36 <= 0.0) && rebarSetModel_0.AnchorXRight <= 0.0)
			{
				rebarSetModel_0.AnchorXRight = Math.Round(num36);
			}
		}
		double num72 = (xYZ7 - xYZ).DotProduct(xYZ2);
		double num73 = (xYZ8 - xYZ).DotProduct(xYZ2);
		XYZ xYZ21 = xYZ + xYZ3 * num21;
		xYZ7 = new XYZ(xYZ21.X, xYZ21.Y, num12) + xYZ2 * num72;
		xYZ8 = new XYZ(xYZ21.X, xYZ21.Y, num12) + xYZ2 * num73;
		List<Curve> list7 = new List<Curve>();
		double num74 = (double)Math.Max(0, rebarSetModel_0.LayerIndex - 1) * ((zRxsU78LuI9.LayerSpacing <= 0.0) ? 35.0 : zRxsU78LuI9.LayerSpacing);
		double num75 = Math.Max(zRxsU78LuI9.MinBendLength, Math.Round(num6 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - 2.0 * double_0 - num74));
		int num76;
		if (zRxsU78LuI9.AnchorAtBeamHeight || (startSupportIndex == 0 && (!(num4 > num25) || (beamSpanModel != null && beamSpanModel.LeftSupportHeight > 0.0))))
		{
			num76 = 1;
		}
		else if (startSupportIndex < zRxsU78LuI9.Model.Spans.Count)
		{
			num76 = 0;
		}
		else if (!(num4 <= num25))
		{
			BeamSpanModel beamSpanModel10 = iKK3LmXHYKA;
			num76 = ((beamSpanModel10 != null && beamSpanModel10.RightSupportHeight > 0.0) ? 1 : 0);
		}
		else
		{
			num76 = 1;
		}
		bool flag3 = (byte)num76 != 0;
		double num77;
		if (rebarSetModel_0.AnchorXLeft <= 0.0)
		{
			num77 = 0.0;
		}
		else
		{
			num77 = ((!flag3) ? rebarSetModel_0.AnchorXLeft : Math.Min(rebarSetModel_0.AnchorXLeft, num75));
		}
		double num78;
		if (rebarSetModel_0.AnchorXRight <= 0.0)
		{
			num78 = 0.0;
		}
		else
		{
			num78 = (flag3 ? Math.Min(rebarSetModel_0.AnchorXRight, num75) : rebarSetModel_0.AnchorXRight);
		}
		if (rebarSetModel_0.IsAutoAnchor && zRxsU78LuI9.AnchorAtBeamHeight)
		{
			_ = zRxsU78LuI9.ConcreteCover;
			double num79 = num75;
			if (!(num79 >= zRxsU78LuI9.MinBendLength))
			{
				num79 = zRxsU78LuI9.MinBendLength;
			}
			if (!(num77 <= 0.0))
			{
				num77 = num79;
			}
			if (num78 > 0.0)
			{
				num78 = num79;
			}
		}
		List<Curve> list8 = new List<Curve>();
		bool flag4 = false;
		if (startSupportIndex != 0 || beamSpanModel == null || beamSpanModel.VirtualSupports == null || beamSpanModel.VirtualSupports.Count <= 0)
		{
			if (startSupportIndex >= zRxsU78LuI9.Model.Spans.Count && iKK3LmXHYKA != null && iKK3LmXHYKA.VirtualSupports != null && iKK3LmXHYKA.VirtualSupports.Count > 0)
			{
				double rnD3LjqgI3Q = (xYZ - xYZ7).DotProduct(xYZ2);
				BeamSectionChangePoint beamSectionChangePoint3 = iKK3LmXHYKA.VirtualSupports.LastOrDefault((BeamSectionChangePoint v) => !((iKK3LmXHYKA.Length - v.DistanceFromStart) / 304.8 >= rnD3LjqgI3Q) && (iKK3LmXHYKA.Length - v.DistanceFromStart) / 304.8 > 0.1);
				if (beamSectionChangePoint3 != null)
				{
					int num80 = iKK3LmXHYKA.VirtualSupports.IndexOf(beamSectionChangePoint3);
					Element element5 = element;
					if (num80 >= 0)
					{
						element5 = iKK3LmXHYKA.BeamElement;
					}
					element5 = ((num80 > 0 && iKK3LmXHYKA.AdditionalBeamElements != null && num80 - 1 < iKK3LmXHYKA.AdditionalBeamElements.Count) ? (iKK3LmXHYKA.AdditionalBeamElements[num80 - 1] ?? iKK3LmXHYKA.BeamElement) : iKK3LmXHYKA.BeamElement);
					double num81 = (iKK3LmXHYKA.Length - beamSectionChangePoint3.DistanceFromStart) / 304.8;
					XYZ xYZ22 = xYZ - xYZ2 * num81;
					double num82 = zRxsU78LuI9.EvyskPMET2f(element5, xYZ22 - xYZ2 * 0.5, bool_89: true) - num10;
					double num83 = Math.Abs(num12 - num82) * 304.8;
					if (num83 > 5.0)
					{
						flag4 = true;
						double num84 = num83 * 6.0 / 304.8;
						XYZ xYZ23 = new XYZ(xYZ22.X, xYZ22.Y, xYZ8.Z) - xYZ2 * (num84 / 2.0);
						XYZ xYZ24 = new XYZ(xYZ22.X, xYZ22.Y, num82) + xYZ2 * (num84 / 2.0);
						xYZ7 = ((!(num81 + num84 <= rnD3LjqgI3Q)) ? (xYZ24 - xYZ2 * 0.5) : new XYZ(xYZ7.X, xYZ7.Y, num82));
						if (!(xYZ7.DistanceTo(xYZ24) <= 0.01))
						{
							zRxsU78LuI9.TakskTbj96l(list8, xYZ7, xYZ24);
						}
						zRxsU78LuI9.TakskTbj96l(list8, xYZ24, xYZ23);
						zRxsU78LuI9.TakskTbj96l(list8, xYZ23, xYZ8);
					}
				}
			}
		}
		else
		{
			double V7r3LcuPXNm = (xYZ8 - xYZ).DotProduct(xYZ2);
			BeamSectionChangePoint beamSectionChangePoint4 = beamSpanModel.VirtualSupports.FirstOrDefault((BeamSectionChangePoint v) => !(v.DistanceFromStart / 304.8 >= V7r3LcuPXNm) && v.DistanceFromStart / 304.8 > 0.1);
			if (beamSectionChangePoint4 != null)
			{
				int num85 = beamSpanModel.VirtualSupports.IndexOf(beamSectionChangePoint4);
				Element element_ = element;
				if (num85 >= 0 && beamSpanModel.AdditionalBeamElements != null && num85 < beamSpanModel.AdditionalBeamElements.Count)
				{
					element_ = beamSpanModel.AdditionalBeamElements[num85] ?? element;
				}
				double num86 = beamSectionChangePoint4.DistanceFromStart / 304.8;
				XYZ xYZ25 = xYZ + xYZ2 * num86;
				double num87 = zRxsU78LuI9.EvyskPMET2f(element_, xYZ25 + xYZ2 * 0.5, bool_89: true) - num10;
				double num88 = Math.Abs(num12 - num87) * 304.8;
				if (num88 > 5.0)
				{
					flag4 = true;
					double num89 = num88 * 6.0 / 304.8;
					XYZ xYZ26 = new XYZ(xYZ25.X, xYZ25.Y, xYZ7.Z) - xYZ2 * (num89 / 2.0);
					XYZ xYZ27 = new XYZ(xYZ25.X, xYZ25.Y, num87) + xYZ2 * (num89 / 2.0);
					xYZ8 = ((!(num86 + num89 <= V7r3LcuPXNm)) ? (xYZ27 + xYZ2 * 0.5) : new XYZ(xYZ8.X, xYZ8.Y, num87));
					zRxsU78LuI9.TakskTbj96l(list8, xYZ7, xYZ26);
					zRxsU78LuI9.TakskTbj96l(list8, xYZ26, xYZ27);
					if (xYZ27.DistanceTo(xYZ8) > 0.01)
					{
						zRxsU78LuI9.TakskTbj96l(list8, xYZ27, xYZ8);
					}
				}
			}
		}
		if (!flag4)
		{
			double num90 = (xYZ8 - xYZ7).DotProduct(xYZ2);
			List<Tuple<double, double, double>> list9 = new List<Tuple<double, double, double>>();
			BeamSpanModel[] array = new BeamSpanModel[2] { iKK3LmXHYKA, beamSpanModel };
			foreach (BeamSpanModel beamSpanModel11 in array)
			{
				if (beamSpanModel11 == null || !beamSpanModel11.HasDropCote || beamSpanModel11.DropInfos == null)
				{
					continue;
				}
				foreach (BeamDropInfo dropInfo in beamSpanModel11.DropInfos)
				{
					XYZ xYZ28 = beamSpanModel11.StartPoint + xYZ2 * (dropInfo.DistanceFromStart * num);
					XYZ xYZ29 = xYZ28 + xYZ2 * (dropInfo.DropLength * num);
					double num92 = (xYZ28 - xYZ7).DotProduct(xYZ2);
					double num93 = (xYZ29 - xYZ7).DotProduct(xYZ2);
					if (((dropInfo.DistanceFromStart + dropInfo.DropLength >= beamSpanModel11.Length - beamSpanModel11.RightSupportWidth - 100.0) & (startSupportIndex >= zRxsU78LuI9.Model.Spans.Count || endSupportIndex >= zRxsU78LuI9.Model.Spans.Count || beamSpanModel11.RightSupportHeight > 0.0)) && num93 > num90 - 1.5)
					{
						num93 = num90;
					}
					if (num93 > 0.05 && num92 < num90 - 0.05)
					{
						list9.Add(Tuple.Create(num92, num93, dropInfo.DropDepth * num));
					}
				}
			}
			if (list9.Count > 0)
			{
				flag4 = true;
				list9 = list9.OrderBy((Tuple<double, double, double> x) => x.Item1).ToList();
				XYZ xYZ30 = xYZ7;
				double z3 = xYZ7.Z;
				foreach (Tuple<double, double, double> item4 in list9)
				{
					double item = item4.Item1;
					double item2 = item4.Item2;
					double item3 = item4.Item3;
					double num94 = item3 * 6.0;
					XYZ xYZ31 = xYZ7 + xYZ2 * item;
					XYZ xYZ32 = xYZ7 + xYZ2 * item2;
					if (item <= 0.05)
					{
						xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z3 - item3);
						xYZ30 = xYZ7;
					}
					else
					{
						double num95 = (xYZ31 - xYZ30).DotProduct(xYZ2);
						double num96 = Math.Min(num94, Math.Max(0.05, num95 * 0.8));
						XYZ xYZ33 = xYZ31 - xYZ2 * num96;
						xYZ33 = new XYZ(xYZ33.X, xYZ33.Y, z3);
						XYZ xYZ34 = new XYZ(xYZ31.X, xYZ31.Y, z3 - item3);
						if (!((xYZ33 - xYZ30).DotProduct(xYZ2) <= 0.005))
						{
							zRxsU78LuI9.TakskTbj96l(list8, xYZ30, xYZ33);
						}
						zRxsU78LuI9.TakskTbj96l(list8, xYZ33, xYZ34);
						xYZ30 = xYZ34;
					}
					double num97 = (xYZ8 - xYZ32).DotProduct(xYZ2);
					bool flag5 = num97 <= Math.Max(num94 * 1.5, 1.4763779527559056);
					bool flag6 = startSupportIndex >= zRxsU78LuI9.Model.Spans.Count || endSupportIndex >= zRxsU78LuI9.Model.Spans.Count || (list9.Any() && num97 <= 1.48);
					if (!(item2 < num90 - 0.05) || flag5 || flag6 || !(num97 > 0.05))
					{
						xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, z3 - item3);
						if ((xYZ8 - xYZ30).DotProduct(xYZ2) > 0.005)
						{
							zRxsU78LuI9.TakskTbj96l(list8, xYZ30, xYZ8);
						}
						xYZ30 = xYZ8;
						continue;
					}
					double num98 = Math.Min(num94, Math.Max(0.05, num97 * 0.8));
					XYZ xYZ35 = new XYZ(xYZ32.X, xYZ32.Y, z3 - item3);
					XYZ xYZ36 = xYZ32 + xYZ2 * num98;
					xYZ36 = new XYZ(xYZ36.X, xYZ36.Y, z3);
					if ((xYZ35 - xYZ30).DotProduct(xYZ2) > 0.005)
					{
						zRxsU78LuI9.TakskTbj96l(list8, xYZ30, xYZ35);
					}
					zRxsU78LuI9.TakskTbj96l(list8, xYZ35, xYZ36);
					xYZ30 = xYZ36;
				}
				if ((xYZ8 - xYZ30).DotProduct(xYZ2) > 0.005)
				{
					zRxsU78LuI9.TakskTbj96l(list8, xYZ30, xYZ8);
				}
			}
		}
		if (!flag4)
		{
			Line line = zRxsU78LuI9.v07skNh3u0f(xYZ7, xYZ8);
			if (!(line != null))
			{
				return;
			}
			list8.Add(line);
		}
		if (!(num77 <= 0.0))
		{
			double num99 = num77 * num;
			if (!(xYZ7.Z >= num12 - 0.05))
			{
				double num100 = (num6 - (num12 - xYZ7.Z) * 304.8 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
				if (num100 > 0.0 && num99 > num100)
				{
					num99 = num100;
				}
			}
			XYZ xyz_9 = xYZ7 + new XYZ(0.0, 0.0, (!flag) ? (0.0 - num99) : num99);
			Line line2 = zRxsU78LuI9.v07skNh3u0f(xyz_9, xYZ7);
			if (line2 != null)
			{
				list7.Add(line2);
			}
		}
		list7.AddRange(list8);
		if (!(num78 <= 0.0))
		{
			double num101 = num78 * num;
			if (xYZ8.Z < num12 - 0.05)
			{
				double num102 = (num6 - (num12 - xYZ8.Z) * 304.8 - 2.0 * zRxsU78LuI9.ConcreteCover - 2.0 * zRxsU78LuI9.StirrupDiameter - double_0) * num;
				if (!(num102 <= 0.0) && num101 > num102)
				{
					num101 = num102;
				}
			}
			XYZ xyz_10 = xYZ8 + new XYZ(0.0, 0.0, (!flag) ? (0.0 - num101) : num101);
			Line line3 = zRxsU78LuI9.v07skNh3u0f(xYZ8, xyz_10);
			if (line3 != null)
			{
				list7.Add(line3);
			}
		}
		try
		{
			XYZ xYZ37 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
			if (xYZ37.IsZeroLength())
			{
				xYZ37 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ2);
				if (xYZ37.IsZeroLength())
				{
					xYZ37 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ37 = xYZ37.Normalize();
			List<Curve> list10 = zRxsU78LuI9.qf1sk3Obcv3(list7);
			_ = xYZ7.DistanceTo(xYZ8) * 304.8;
			if (list10.Count <= 0)
			{
				return;
			}
			Rebar rebar6 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ37, list10, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar6 != null)
			{
				if (num19 > 1)
				{
					rebar6.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num19, num20, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				zRxsU78LuI9.Kgtsk63BMBM(rebar6, element, rebarSetModel_0);
				try
				{
					zRxsU78LuI9.jTbsk0fe8Wu(rebar6, element, !flag, double_1);
				}
				catch (Exception ex6)
				{
					zRxsU78LuI9.Log("Warning cover constraint: " + ex6.Message);
				}
				zRxsU78LuI9.yyrskXqt1rv(rebar6, rebarSetModel_0, !flag, num19, num20, xYZ3);
				zRxsU78LuI9.PblsAHpuoPD(rebar6);
				zRxsU78LuI9.Log($"Tao thep TopAdd thanh cong tai Goi {startSupportIndex + 1}{((endSupportIndex <= startSupportIndex) ? "" : $"-{endSupportIndex + 1}")}: {rebarSetModel_0.Name}");
			}
		}
		catch (Exception ex7)
		{
			zRxsU78LuI9.Log($"Loi tao thep TopAdd tai Goi {startSupportIndex + 1}: {ex7.Message}");
		}
	}

	public void xJksU12qYQ4(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0)
	{
		if (rebarSetModel_0.PlacementMode == RebarPlacementMode.BySupport)
		{
			FZhsUuxFBcN(document_1, rebarSetModel_0, rebarBarType_0, double_0);
			return;
		}
		double num = 0.0032808398950131233;
		int startSupportIndex = rebarSetModel_0.StartSupportIndex;
		if (startSupportIndex < 0 || startSupportIndex >= zRxsU78LuI9.Model.Spans.Count)
		{
			return;
		}
		int num2 = rebarSetModel_0.EndSpanIndex;
		if (num2 < startSupportIndex)
		{
			num2 = startSupportIndex;
		}
		if (num2 >= zRxsU78LuI9.Model.Spans.Count)
		{
			num2 = zRxsU78LuI9.Model.Spans.Count - 1;
		}
		BeamSpanModel beamSpanModel = zRxsU78LuI9.Model.Spans[startSupportIndex];
		BeamSpanModel beamSpanModel2 = zRxsU78LuI9.Model.Spans[num2];
		XYZ startPoint = beamSpanModel.StartPoint;
		XYZ xYZ = (beamSpanModel2.EndPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		double num3 = Math.Min(beamSpanModel.Width, beamSpanModel2.Width);
		if (!(beamSpanModel.Height <= 0.0))
		{
			_ = beamSpanModel.Height;
		}
		double num4 = beamSpanModel.LeftSupportWidth * num;
		double num5 = beamSpanModel.RightSupportWidth * num;
		XYZ xYZ2 = beamSpanModel.StartPoint + xYZ * (num4 / 2.0);
		XYZ xYZ3 = beamSpanModel.EndPoint - xYZ * (num5 / 2.0);
		XYZ xYZ4 = (xYZ2 + xYZ3) / 2.0;
		double num6 = beamSpanModel2.LeftSupportWidth * num;
		double num7 = beamSpanModel2.RightSupportWidth * num;
		XYZ xYZ5 = beamSpanModel2.StartPoint + xYZ * (num6 / 2.0);
		XYZ xYZ6 = beamSpanModel2.EndPoint - xYZ * (num7 / 2.0);
		XYZ xYZ7 = (xYZ5 + xYZ6) / 2.0;
		XYZ source = (xYZ4 + xYZ7) / 2.0;
		Element element = beamSpanModel.BeamElement;
		double num8 = beamSpanModel.StartPoint.DistanceTo(source);
		double num9 = 0.0;
		BeamSpanModel beamSpanModel3 = beamSpanModel;
		for (int i = startSupportIndex; i <= num2; i++)
		{
			BeamSpanModel beamSpanModel4 = zRxsU78LuI9.Model.Spans[i];
			double num10 = beamSpanModel4.Length / 304.8;
			if (!(num9 + num10 >= num8))
			{
				num9 += num10;
				continue;
			}
			element = beamSpanModel4.BeamElement;
			beamSpanModel3 = beamSpanModel4;
			break;
		}
		if (element == null)
		{
			element = beamSpanModel.BeamElement;
			beamSpanModel3 = beamSpanModel;
		}
		if (element != null && beamSpanModel3.VirtualSupports != null && beamSpanModel3.VirtualSupports.Count > 0)
		{
			double num11 = (num8 - num9) * 304.8;
			for (int j = 0; j < beamSpanModel3.VirtualSupports.Count; j++)
			{
				if (!(num11 < beamSpanModel3.VirtualSupports[j].DistanceFromStart) && beamSpanModel3.AdditionalBeamElements != null && j < beamSpanModel3.AdditionalBeamElements.Count && beamSpanModel3.AdditionalBeamElements[j] != null)
				{
					element = beamSpanModel3.AdditionalBeamElements[j];
				}
			}
		}
		if (element == null)
		{
			return;
		}
		XYZ source2 = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ8 = xYZ.CrossProduct(source2).Normalize();
		if (xYZ8.IsZeroLength())
		{
			xYZ8 = new XYZ(1.0, 0.0, 0.0);
		}
		double num12 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ9 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(xYZ4, xYZ).Project(xYZ9);
				if (intersectionResult != null)
				{
					num12 = (xYZ9 - intersectionResult.XYZPoint).DotProduct(xYZ8);
				}
			}
		}
		catch
		{
		}
		xYZ4 += xYZ8 * num12;
		xYZ7 += xYZ8 * num12;
		bool flag = rebarSetModel_0.Type.ToString().Contains("Top");
		double num13 = (zRxsU78LuI9.ConcreteCover + zRxsU78LuI9.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * zRxsU78LuI9.LayerSpacing) * num;
		double double_1 = zRxsU78LuI9.ConcreteCover + zRxsU78LuI9.StirrupDiameter + double_0 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * zRxsU78LuI9.LayerSpacing;
		double z = (flag ? (zRxsU78LuI9.EvyskPMET2f(element, xYZ4, bool_89: true) - num13) : (zRxsU78LuI9.EvyskPMET2f(element, xYZ4, bool_89: false) + num13));
		double num14 = num3 * num;
		double num15 = zRxsU78LuI9.ConcreteCover * num;
		double num16 = zRxsU78LuI9.StirrupDiameter * num;
		double num17 = double_0 * num;
		double num18 = num14 - 2.0 * num15 - 2.0 * num16 - num17;
		double num19 = num18 / 2.0;
		double num20 = rebarSetModel_0.AnchorLeft * num;
		double num21 = rebarSetModel_0.AnchorRight * num;
		XYZ xYZ10 = xYZ4 - xYZ * num20;
		XYZ xYZ11 = xYZ7 + xYZ * num21;
		double num22 = num18;
		int num23 = rebarSetModel_0.Quantity;
		if (!(num3 >= 150.0))
		{
			num23 = 1;
		}
		double num24;
		if (num23 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num24 = num19;
				num22 = num18;
			}
			else
			{
				double num25 = num18 / (2.0 * (double)num23);
				num24 = num19 - num25;
				num22 = 2.0 * num25;
			}
		}
		else
		{
			num24 = 0.0;
			if (rebarSetModel_0.LayerIndex >= 2)
			{
				int num26 = zRxsU78LuI9.xhWskrZavTe(flag);
				if (num26 > 1)
				{
					List<int> list = LayerBarDistributionHelper.C6NnDWvBwBM(num26, 1, rebarSetModel_0.LayerDistributionMode, rebarSetModel_0.CustomColumnIndices);
					double num27 = ((list != null && list.Count > 0) ? ((double)list[0] / (double)(num26 - 1)) : 0.0);
					num24 = num19 - num27 * num18;
				}
			}
		}
		xYZ10 = new XYZ(xYZ10.X, xYZ10.Y, z) + xYZ8 * num24;
		xYZ11 = new XYZ(xYZ11.X, xYZ11.Y, z) + xYZ8 * num24;
		List<Curve> list2 = new List<Curve>();
		if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
		{
			double anchorXLeft = rebarSetModel_0.AnchorXLeft;
			double num28 = ((!(anchorXLeft >= zRxsU78LuI9.MinBendLength)) ? zRxsU78LuI9.MinBendLength : anchorXLeft) * num;
			XYZ xyz_ = xYZ10 + new XYZ(0.0, 0.0, flag ? (0.0 - num28) : num28);
			Line line = zRxsU78LuI9.v07skNh3u0f(xyz_, xYZ10);
			if (line != null)
			{
				list2.Add(line);
			}
		}
		Line line2 = zRxsU78LuI9.v07skNh3u0f(xYZ10, xYZ11);
		if (!(line2 != null))
		{
			return;
		}
		list2.Add(line2);
		if (rebarSetModel_0.AnchorXRight > 0.0)
		{
			double anchorXRight = rebarSetModel_0.AnchorXRight;
			double num29 = ((anchorXRight >= zRxsU78LuI9.MinBendLength) ? anchorXRight : zRxsU78LuI9.MinBendLength) * num;
			XYZ xyz_2 = xYZ11 + new XYZ(0.0, 0.0, (!flag) ? num29 : (0.0 - num29));
			Line line3 = zRxsU78LuI9.v07skNh3u0f(xYZ11, xyz_2);
			if (line3 != null)
			{
				list2.Add(line3);
			}
		}
		try
		{
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ12 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ);
			if (xYZ12.IsZeroLength())
			{
				xYZ12 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ);
				if (xYZ12.IsZeroLength())
				{
					xYZ12 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ12 = xYZ12.Normalize();
			List<Curve> list3 = zRxsU78LuI9.qf1sk3Obcv3(list2);
			if (list3.Count <= 0)
			{
				return;
			}
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ12, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num23 > 1)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num23, num22, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				zRxsU78LuI9.Kgtsk63BMBM(rebar, element, rebarSetModel_0);
				zRxsU78LuI9.jTbsk0fe8Wu(rebar, element, flag, double_1);
				zRxsU78LuI9.yyrskXqt1rv(rebar, rebarSetModel_0, flag, num23, num22, xYZ8);
				zRxsU78LuI9.PblsAHpuoPD(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static bool g3BvPtwH6VsyKu1awM69()
	{
		return ifpxvLwHQTr2oPTnZrQ5 == null;
	}
}
