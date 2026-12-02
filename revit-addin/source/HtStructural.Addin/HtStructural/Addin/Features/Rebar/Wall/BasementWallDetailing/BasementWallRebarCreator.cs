using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public sealed class BasementWallRebarCreator
{
	private sealed class pfFXKdR9Nqqn4G20lTTV
	{
		[CompilerGenerated]
		private double RtIR9cKlBOc;

		[CompilerGenerated]
		private double v2FR9T6ApsV;

		[CompilerGenerated]
		private bool cU7R935Obl8;

		internal static object hE96rS0tm77CpGRg9Qnj;

		public double Start
		{
			[CompilerGenerated]
			get
			{
				return RtIR9cKlBOc;
			}
			[CompilerGenerated]
			set
			{
				RtIR9cKlBOc = value;
			}
		}

		public double End
		{
			[CompilerGenerated]
			get
			{
				return v2FR9T6ApsV;
			}
			[CompilerGenerated]
			set
			{
				v2FR9T6ApsV = value;
			}
		}

		public bool IsVarying
		{
			[CompilerGenerated]
			get
			{
				return cU7R935Obl8;
			}
			[CompilerGenerated]
			set
			{
				cU7R935Obl8 = value;
			}
		}

		internal static bool x1L35C0tjpP5b71pjlZT()
		{
			return hE96rS0tm77CpGRg9Qnj == null;
		}
	}

	private readonly Document uvACSpqHixg;

	private readonly BasementWallDetailModel EOSCSthV4ND;

	private readonly WallElevationRebarLineBuilder NhfCSzXVV9Y;

	private readonly List<Rebar> wS3CWV1KV1E;

	private readonly RebarConstraintHelper X7wCWnLqG9a;

	private static object CY6a5YwFTyRUi5vobgnW;

	public BasementWallRebarCreator(Document document_1, BasementWallDetailModel basementWallDetailModel_1, List<Rebar> list_1)
	{
		uvACSpqHixg = document_1 ?? throw new ArgumentNullException("doc");
		EOSCSthV4ND = basementWallDetailModel_1 ?? throw new ArgumentNullException("model");
		wS3CWV1KV1E = list_1 ?? throw new ArgumentNullException("createdRebars");
		NhfCSzXVV9Y = new WallElevationRebarLineBuilder();
		X7wCWnLqG9a = new RebarConstraintHelper();
	}

	public void cNhCSEwLBgD(BasementWallItem basementWallItem_0, WallElevationGeometry wallElevationGeometry_0)
	{
		if (!(basementWallItem_0.WallElement is Wall host) || wallElevationGeometry_0 == null)
		{
			return;
		}
		RebarBarType rebarBarType = US6CSYfxaF1(basementWallItem_0.VerticalDiameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num = basementWallItem_0.VerticalSpacing.UkxndTOb2wG();
		double num2 = EOSCSthV4ND.CoverLeftRight.UkxndTOb2wG();
		double num3 = EOSCSthV4ND.CoverStartEnd.UkxndTOb2wG();
		double num4 = wallElevationGeometry_0.Thickness / 2.0;
		List<(double, double)> list = new List<(double, double)>();
		if (EOSCSthV4ND.ExcludeColumnsFromRebar && basementWallItem_0.IntersectingColumns != null)
		{
			foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
			{
				double num5 = Math.Max(0.0, intersectingColumn.ExclusionStart.UkxndTOb2wG());
				double num6 = Math.Min(wallElevationGeometry_0.Length, intersectingColumn.ExclusionEnd.UkxndTOb2wG());
				if (num6 > num5)
				{
					list.Add((num5, num6));
				}
			}
		}
		list = list.OrderBy(((double Start, double End) z) => z.Start).ToList();
		List<(double, double)> list2 = new List<(double, double)>();
		double num7 = num3;
		double num8 = wallElevationGeometry_0.Length - num3;
		foreach (var item in list)
		{
			if (!(item.Item1 <= num7 + 0.05))
			{
				list2.Add((num7, item.Item1 - num7));
			}
			num7 = Math.Max(num7, item.Item2);
		}
		if (!(num7 >= num8 - 0.05))
		{
			list2.Add((num7, num8 - num7));
		}
		double num9 = EOSCSthV4ND.CoverTopBottom.UkxndTOb2wG();
		double num10 = basementWallItem_0.BottomOffset.UkxndTOb2wG();
		double num11 = basementWallItem_0.TopOffset.UkxndTOb2wG();
		for (int num12 = 0; num12 < 2; num12++)
		{
			double num13 = ((num12 == 0) ? (0.0 - num4 + num2) : (num4 - num2));
			bool flag = ((num12 != 0) ? basementWallItem_0.HasTopHookOuter : basementWallItem_0.HasTopHookInner);
			double double_ = ((num12 != 0) ? basementWallItem_0.TopHookLengthOuter : basementWallItem_0.TopHookLengthInner).UkxndTOb2wG();
			bool flag2 = ((num12 == 0) ? basementWallItem_0.FlipTopHookInner : basementWallItem_0.FlipTopHookOuter);
			bool bool_ = ((num12 == 0) ? basementWallItem_0.HasBottomHookInner : basementWallItem_0.HasBottomHookOuter);
			double double_2 = ((num12 == 0) ? basementWallItem_0.BottomHookLengthInner : basementWallItem_0.BottomHookLengthOuter).UkxndTOb2wG();
			bool flag3 = ((num12 == 0) ? basementWallItem_0.FlipBottomHookInner : basementWallItem_0.FlipBottomHookOuter);
			XYZ xyz_;
			if (num12 != 0)
			{
				xyz_ = ((!flag2) ? (-wallElevationGeometry_0.WallNormal) : wallElevationGeometry_0.WallNormal);
			}
			else
			{
				xyz_ = (flag2 ? (-wallElevationGeometry_0.WallNormal) : wallElevationGeometry_0.WallNormal);
			}
			XYZ xyz_2;
			if (num12 != 0)
			{
				xyz_2 = (flag3 ? wallElevationGeometry_0.WallNormal : (-wallElevationGeometry_0.WallNormal));
			}
			else
			{
				xyz_2 = (flag3 ? (-wallElevationGeometry_0.WallNormal) : wallElevationGeometry_0.WallNormal);
			}
			foreach (var item2 in list2)
			{
				List<pfFXKdR9Nqqn4G20lTTV> list3 = r4gCSAJfWP0(wallElevationGeometry_0, item2.Item1, item2.Item1 + item2.Item2);
				var (val, _) = item2;
				foreach (pfFXKdR9Nqqn4G20lTTV item3 in list3)
				{
					double num14 = Math.Max(item3.Start, val);
					double num15 = item3.End - num14;
					if (num15 < 0.03)
					{
						continue;
					}
					int num16 = (int)Math.Floor(num15 / num) + 1;
					if (num16 < 1)
					{
						continue;
					}
					double arrayLength = (double)(num16 - 1) * num;
					val = num14 + (double)num16 * num;
					WallVerticalRebarLine wallVerticalRebarLine2 = NhfCSzXVV9Y.EqaCSOVrXAd(wallElevationGeometry_0, num14, wallElevationGeometry_0.BaseZ, wallElevationGeometry_0.TopZMax);
					XYZ xYZ = wallElevationGeometry_0.WallOrigin + wallElevationGeometry_0.WallDir * num14 + wallElevationGeometry_0.WallNormal * num13;
					XYZ xyz_3 = new XYZ(xYZ.X, xYZ.Y, wallVerticalRebarLine2.ZBottom - num10);
					XYZ xyz_4 = new XYZ(xYZ.X, xYZ.Y, wallVerticalRebarLine2.ZTop - num9 + num11);
					List<Curve> list4 = za6CSkTgQnn(xyz_3, xyz_4, bool_, double_2, xyz_2, flag, double_, xyz_);
					try
					{
						Rebar rebar = RebarApiCompat.CreateFromCurves(uvACSpqHixg, RebarStyle.Standard, rebarBarType, null, null, host, wallElevationGeometry_0.WallDir, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar == null)
						{
							continue;
						}
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor == null || num16 < 2)
						{
							continue;
						}
						if (EOSCSthV4ND.UseNumberWithSpacing)
						{
							shapeDrivenAccessor.SetLayoutAsNumberWithSpacing(num16, num, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						else
						{
							shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						uvACSpqHixg.Regenerate();
						if (item3.IsVarying)
						{
							try
							{
								VaryingRebarValidator.Y5ZeH1atavL(rebar, shapeDrivenAccessor);
								uvACSpqHixg.Regenerate();
								double stationU = (item3.Start + item3.End) / 2.0;
								Face face = wallElevationGeometry_0.FindTopConstraintFace(stationU);
								if (face?.Reference != null)
								{
									RebarConstraintsManager rebarConstraintsManager = rebar.GetRebarConstraintsManager();
									if (rebarConstraintsManager != null && rebarConstraintsManager.HasValidRebar())
									{
										IList<RebarConstrainedHandle> allHandles = rebarConstraintsManager.GetAllHandles();
										int? if9R9bsYPB2 = ((!flag) ? ((int?)null) : new int?(list4.Count - 1));
										RebarConstrainedHandle rebarConstrainedHandle = (if9R9bsYPB2.HasValue ? allHandles.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.Edge && h.GetEdgeNumber() == if9R9bsYPB2.Value) : allHandles.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.EndOfBar));
										if (rebarConstrainedHandle != null)
										{
											RebarConstraint rebarConstraint = rebarConstraintsManager.GetConstraintCandidatesForHandle(rebarConstrainedHandle, face.Reference)?.FirstOrDefault((RebarConstraint c) => c.IsValid() && c.IsToHostFaceOrCover());
											if (rebarConstraint != null)
											{
												if (!rebarConstraint.IsToCover())
												{
													rebarConstraint.SetDistanceToTargetHostFace(num11);
												}
												else
												{
													rebarConstraint.SetDistanceToTargetCover(num11);
												}
												rebarConstraintsManager.SetPreferredConstraint(rebarConstraint);
												uvACSpqHixg.Regenerate();
											}
										}
									}
								}
							}
							catch
							{
							}
						}
						wS3CWV1KV1E.Add(rebar);
					}
					catch
					{
					}
				}
			}
		}
	}

	public void PteCS403dZH(BasementWallItem basementWallItem_0, WallElevationGeometry wallElevationGeometry_0)
	{
		if (!(basementWallItem_0.WallElement is Wall host) || wallElevationGeometry_0 == null)
		{
			return;
		}
		RebarBarType rebarBarType = US6CSYfxaF1(basementWallItem_0.HorizontalDiameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num = 0.0;
		RebarBarType rebarBarType2 = US6CSYfxaF1(basementWallItem_0.VerticalDiameter);
		if (rebarBarType2 != null)
		{
			num = rebarBarType2.BarNominalDiameter;
		}
		double num2 = rebarBarType.BarNominalDiameter / 2.0;
		double num3 = basementWallItem_0.HorizontalSpacing.UkxndTOb2wG();
		double num4 = EOSCSthV4ND.CoverLeftRight.UkxndTOb2wG();
		double num5 = 50.0.UkxndTOb2wG();
		double num6 = EOSCSthV4ND.CoverTopBottom.UkxndTOb2wG();
		double num7 = EOSCSthV4ND.CoverStartEnd.UkxndTOb2wG();
		double num8 = wallElevationGeometry_0.Thickness / 2.0;
		RebarHookType rebarHookType = (basementWallItem_0.HasHorizontalHook ? l0cCSdOFvfM(basementWallItem_0.HorizontalHookType) : null);
		RebarStyle style = FGFCSF3aqcX(rebarHookType);
		double num9 = wallElevationGeometry_0.BaseZ + num5;
		double num10 = wallElevationGeometry_0.TopZMax - num6;
		int num11 = Math.Max(1, (int)Math.Floor((num10 - num9) / num3) + 1);
		double num12 = wallElevationGeometry_0.TopZMax;
		if (wallElevationGeometry_0.ElevationVertices2D != null && wallElevationGeometry_0.ElevationVertices2D.Count >= 3)
		{
			List<XYZ> list = (from p in wallElevationGeometry_0.ElevationVertices2D
				where !(p.Y <= wallElevationGeometry_0.BaseZ + 0.1) && p.Y < wallElevationGeometry_0.TopZMax - 0.1
				orderby p.Y
				select p).ToList();
			if (list.Count > 0)
			{
				num12 = list.First().Y;
			}
		}
		for (int num13 = 0; num13 < 2; num13++)
		{
			double num14 = (basementWallItem_0.FlipHorizontalLayer ? (num4 + num2) : (num4 + num + num2));
			double num15 = ((num13 == 0) ? (0.0 - num8 + num14) : (num8 - num14));
			int num16 = 0;
			for (int num17 = 0; num17 < num11 && !(num9 + (double)num17 * num3 >= num12 - 0.05); num17++)
			{
				num16++;
			}
			if (num16 < 2)
			{
				num16 = 0;
			}
			else
			{
				double num18 = num7;
				double num19 = wallElevationGeometry_0.Length - num7;
				XYZ endpoint = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num18 + wallElevationGeometry_0.WallNormal.X * num15, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num18 + wallElevationGeometry_0.WallNormal.Y * num15, num9);
				XYZ endpoint2 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num19 + wallElevationGeometry_0.WallNormal.X * num15, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num19 + wallElevationGeometry_0.WallNormal.Y * num15, num9);
				List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(uvACSpqHixg, style, rebarBarType, rebarHookType, rebarHookType, host, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (!EOSCSthV4ND.UseNumberWithSpacing)
						{
							double arrayLength = (double)(num16 - 1) * num3;
							shapeDrivenAccessor?.SetLayoutAsMaximumSpacing(num3, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						else
						{
							shapeDrivenAccessor?.SetLayoutAsNumberWithSpacing(num16, num3, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						wS3CWV1KV1E.Add(rebar);
					}
				}
				catch
				{
				}
			}
			for (int num20 = num16; num20 < num11; num20++)
			{
				double num21 = num9 + (double)num20 * num3;
				WallHorizontalRebarLine wallHorizontalRebarLine = NhfCSzXVV9Y.PQyCSqEeU9C(wallElevationGeometry_0, num21, num7, wallElevationGeometry_0.Length - num7);
				double num22 = Math.Max(num7, wallHorizontalRebarLine.UStart + num7);
				double num23 = Math.Min(wallElevationGeometry_0.Length - num7, wallHorizontalRebarLine.UEnd - num7);
				if (num23 - num22 < 0.15)
				{
					continue;
				}
				XYZ endpoint3 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num22 + wallElevationGeometry_0.WallNormal.X * num15, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num22 + wallElevationGeometry_0.WallNormal.X * num15, num21);
				XYZ endpoint4 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num23 + wallElevationGeometry_0.WallNormal.X * num15, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num23 + wallElevationGeometry_0.WallNormal.X * num15, num21);
				List<Curve> curves2 = new List<Curve> { Line.CreateBound(endpoint3, endpoint4) };
				try
				{
					Rebar rebar2 = RebarApiCompat.CreateFromCurves(uvACSpqHixg, style, rebarBarType, rebarHookType, rebarHookType, host, XYZ.BasisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null)
					{
						wS3CWV1KV1E.Add(rebar2);
					}
				}
				catch
				{
				}
			}
		}
	}

	public void PjNCSo7jQss(BasementWallItem basementWallItem_0, WallElevationGeometry wallElevationGeometry_0)
	{
		if (!(basementWallItem_0.WallElement is Wall host) || wallElevationGeometry_0 == null || !basementWallItem_0.HasCLink)
		{
			return;
		}
		RebarBarType rebarBarType = US6CSYfxaF1(basementWallItem_0.CLinkDiameter);
		if (rebarBarType == null)
		{
			return;
		}
		RebarHookType rebarHookType = l0cCSdOFvfM(basementWallItem_0.CLinkHookType);
		if (rebarHookType == null)
		{
			rebarHookType = l0cCSdOFvfM("Stirrup/Tie - 135 deg.");
		}
		_ = US6CSYfxaF1(basementWallItem_0.VerticalDiameter)?.BarNominalDiameter;
		double num = 0.0;
		RebarBarType rebarBarType2 = US6CSYfxaF1(basementWallItem_0.HorizontalDiameter);
		if (rebarBarType2 != null)
		{
			num = rebarBarType2.BarNominalDiameter / 2.0;
		}
		double num2 = rebarBarType.BarNominalDiameter / 2.0;
		double num3 = EOSCSthV4ND.CoverLeftRight.UkxndTOb2wG();
		double num4 = EOSCSthV4ND.CoverStartEnd.UkxndTOb2wG();
		double num5 = 50.0.UkxndTOb2wG();
		double num6 = EOSCSthV4ND.CoverTopBottom.UkxndTOb2wG();
		double num7 = wallElevationGeometry_0.Thickness / 2.0;
		double num8 = basementWallItem_0.CLinkVerticalSpacing.UkxndTOb2wG();
		double num9 = basementWallItem_0.CLinkHorizontalSpacing.UkxndTOb2wG();
		double num10 = basementWallItem_0.HorizontalSpacing.UkxndTOb2wG();
		List<(double, double)> list = new List<(double, double)>();
		if (EOSCSthV4ND.ExcludeColumnsFromRebar && basementWallItem_0.IntersectingColumns != null)
		{
			foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
			{
				double num11 = Math.Max(0.0, intersectingColumn.ExclusionStart.UkxndTOb2wG());
				double num12 = Math.Min(wallElevationGeometry_0.Length, intersectingColumn.ExclusionEnd.UkxndTOb2wG());
				if (num12 > num11)
				{
					list.Add((num11, num12));
				}
			}
		}
		int num13 = Math.Max(0, basementWallItem_0.CLinkStartRow - 1);
		int num14 = Math.Max(1, (int)Math.Round(num8 / num10));
		double num15 = wallElevationGeometry_0.BaseZ + num5;
		double num16 = wallElevationGeometry_0.TopZMax - num6;
		int num17 = Math.Max(1, (int)Math.Floor((num16 - num15) / num10) + 1);
		double num18 = num3;
		double num19 = 0.0 - num7 + num18;
		double num20 = num7 - num18;
		HTRebarHookOrientation hTRebarHookOrientation = (basementWallItem_0.FlipCLinkHook ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
		RebarStyle style = FGFCSF3aqcX(rebarHookType);
		for (int i = 0; i < num17; i++)
		{
			double num21 = num15 + (double)i * num10;
			if (num21 > num16 + 0.01)
			{
				break;
			}
			bool flag = i >= num13 && (i - num13) % num14 == 0;
			if (basementWallItem_0.CLinkSkipTopRow && i == num17 - 1)
			{
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			WallHorizontalRebarLine wallHorizontalRebarLine = NhfCSzXVV9Y.PQyCSqEeU9C(wallElevationGeometry_0, num21, num4, wallElevationGeometry_0.Length - num4);
			double num22 = Math.Max(num4, wallHorizontalRebarLine.UStart + num4);
			double num23 = Math.Min(wallElevationGeometry_0.Length - num4, wallHorizontalRebarLine.UEnd - num4);
			double num24 = num23 - num22;
			if (num24 < 0.2)
			{
				continue;
			}
			double z = num21 + num + num2;
			if (list.Count == 0)
			{
				XYZ endpoint = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num22 + wallElevationGeometry_0.WallNormal.X * num19, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num22 + wallElevationGeometry_0.WallNormal.Y * num19, z);
				XYZ endpoint2 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num22 + wallElevationGeometry_0.WallNormal.X * num20, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num22 + wallElevationGeometry_0.WallNormal.Y * num20, z);
				List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(uvACSpqHixg, style, rebarBarType, rebarHookType, rebarHookType, host, wallElevationGeometry_0.WallDir, curves, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (EOSCSthV4ND.UseNumberWithSpacing)
						{
							int numberOfBarPositions = Math.Max(2, (int)Math.Round(num24 / num9) + 1);
							shapeDrivenAccessor?.SetLayoutAsNumberWithSpacing(numberOfBarPositions, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						else
						{
							shapeDrivenAccessor?.SetLayoutAsMaximumSpacing(num9, num24, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						wS3CWV1KV1E.Add(rebar);
					}
				}
				catch
				{
				}
				continue;
			}
			double num25 = num22;
			foreach (var item in list)
			{
				if (!(item.Item1 <= num25 + 0.1))
				{
					double num26 = Math.Min(num23, item.Item1) - num25;
					if (num26 >= 0.1)
					{
						XYZ endpoint3 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num25 + wallElevationGeometry_0.WallNormal.X * num19, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num25 + wallElevationGeometry_0.WallNormal.Y * num19, z);
						XYZ endpoint4 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num25 + wallElevationGeometry_0.WallNormal.X * num20, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num25 + wallElevationGeometry_0.WallNormal.Y * num20, z);
						List<Curve> curves2 = new List<Curve> { Line.CreateBound(endpoint3, endpoint4) };
						try
						{
							Rebar rebar2 = RebarApiCompat.CreateFromCurves(uvACSpqHixg, style, rebarBarType, rebarHookType, rebarHookType, host, wallElevationGeometry_0.WallDir, curves2, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar2 != null)
							{
								RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
								if (EOSCSthV4ND.UseNumberWithSpacing)
								{
									int numberOfBarPositions2 = Math.Max(2, (int)Math.Round(num26 / num9) + 1);
									shapeDrivenAccessor2?.SetLayoutAsNumberWithSpacing(numberOfBarPositions2, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								}
								else
								{
									shapeDrivenAccessor2?.SetLayoutAsMaximumSpacing(num9, num26, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								}
								wS3CWV1KV1E.Add(rebar2);
							}
						}
						catch
						{
						}
					}
				}
				num25 = Math.Max(num25, item.Item2);
			}
			if (!(num25 < num23 - 0.1))
			{
				continue;
			}
			double num27 = num23 - num25;
			XYZ endpoint5 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num25 + wallElevationGeometry_0.WallNormal.X * num19, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num25 + wallElevationGeometry_0.WallNormal.Y * num19, z);
			XYZ endpoint6 = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num25 + wallElevationGeometry_0.WallNormal.X * num20, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num25 + wallElevationGeometry_0.WallNormal.Y * num20, z);
			List<Curve> curves3 = new List<Curve> { Line.CreateBound(endpoint5, endpoint6) };
			try
			{
				Rebar rebar3 = RebarApiCompat.CreateFromCurves(uvACSpqHixg, style, rebarBarType, rebarHookType, rebarHookType, host, wallElevationGeometry_0.WallDir, curves3, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar3 != null)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar3.GetShapeDrivenAccessor();
					if (!EOSCSthV4ND.UseNumberWithSpacing)
					{
						shapeDrivenAccessor3?.SetLayoutAsMaximumSpacing(num9, num27, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					else
					{
						int numberOfBarPositions3 = Math.Max(2, (int)Math.Round(num27 / num9) + 1);
						shapeDrivenAccessor3?.SetLayoutAsNumberWithSpacing(numberOfBarPositions3, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					wS3CWV1KV1E.Add(rebar3);
				}
			}
			catch
			{
			}
		}
	}

	private static List<Curve> za6CSkTgQnn(XYZ xyz_0, XYZ xyz_1, bool bool_0, double double_0, XYZ xyz_2, bool bool_1, double double_1, XYZ xyz_3)
	{
		List<Curve> list = new List<Curve>();
		if (bool_0 && double_0 > 0.003)
		{
			XYZ endpoint = xyz_0 + xyz_2 * double_0;
			list.Add(Line.CreateBound(endpoint, xyz_0));
		}
		list.Add(Line.CreateBound(xyz_0, xyz_1));
		if (bool_1 && double_1 > 0.003)
		{
			XYZ endpoint2 = xyz_1 + xyz_3 * double_1;
			list.Add(Line.CreateBound(xyz_1, endpoint2));
		}
		return list;
	}

	private List<pfFXKdR9Nqqn4G20lTTV> r4gCSAJfWP0(WallElevationGeometry wallElevationGeometry_0, double double_0, double double_1)
	{
		List<pfFXKdR9Nqqn4G20lTTV> list = new List<pfFXKdR9Nqqn4G20lTTV>();
		if (wallElevationGeometry_0 != null)
		{
			List<double> list2 = new List<double> { double_0, double_1 };
			if (wallElevationGeometry_0.ElevationBoundaryCurves != null && wallElevationGeometry_0.ElevationBoundaryCurves.Count > 0)
			{
				foreach (Curve elevationBoundaryCurf in wallElevationGeometry_0.ElevationBoundaryCurves)
				{
					XYZ endPoint = elevationBoundaryCurf.GetEndPoint(0);
					XYZ endPoint2 = elevationBoundaryCurf.GetEndPoint(1);
					if ((endPoint.Z + endPoint2.Z) / 2.0 > wallElevationGeometry_0.BaseZ + 0.15 * (wallElevationGeometry_0.TopZMax - wallElevationGeometry_0.BaseZ))
					{
						double num = (endPoint - wallElevationGeometry_0.WallOrigin).DotProduct(wallElevationGeometry_0.WallDir);
						double num2 = (endPoint2 - wallElevationGeometry_0.WallOrigin).DotProduct(wallElevationGeometry_0.WallDir);
						if (num > double_0 + 0.15 && num < double_1 - 0.15)
						{
							list2.Add(num);
						}
						if (num2 > double_0 + 0.15 && num2 < double_1 - 0.15)
						{
							list2.Add(num2);
						}
					}
				}
			}
			list2 = list2.OrderBy((double u) => u).Distinct().ToList();
			List<double> list3 = new List<double> { list2[0] };
			for (int num3 = 1; num3 < list2.Count; num3++)
			{
				if (!(list2[num3] - list3.Last() < 0.3))
				{
					list3.Add(list2[num3]);
				}
			}
			if (!(Math.Abs(list3.Last() - double_1) <= 0.05))
			{
				if (list3.Count <= 1 || !(double_1 - list3.Last() < 0.3))
				{
					list3.Add(double_1);
				}
				else
				{
					list3[list3.Count - 1] = double_1;
				}
			}
			for (int num4 = 0; num4 < list3.Count - 1; num4++)
			{
				double num5 = list3[num4];
				double num6 = list3[num4 + 1];
				if (num6 - num5 >= 0.15)
				{
					double double_2 = (num5 + num6) / 2.0;
					WallVerticalRebarLine wallVerticalRebarLine2 = NhfCSzXVV9Y.EqaCSOVrXAd(wallElevationGeometry_0, num5, wallElevationGeometry_0.BaseZ, wallElevationGeometry_0.TopZMax);
					WallVerticalRebarLine wallVerticalRebarLine3 = NhfCSzXVV9Y.EqaCSOVrXAd(wallElevationGeometry_0, num6, wallElevationGeometry_0.BaseZ, wallElevationGeometry_0.TopZMax);
					WallVerticalRebarLine wallVerticalRebarLine4 = NhfCSzXVV9Y.EqaCSOVrXAd(wallElevationGeometry_0, double_2, wallElevationGeometry_0.BaseZ, wallElevationGeometry_0.TopZMax);
					bool flag = Math.Abs(wallVerticalRebarLine3.ZTop - wallVerticalRebarLine2.ZTop) > 0.03;
					bool flag2 = Math.Abs(wallVerticalRebarLine4.ZTop - (wallVerticalRebarLine2.ZTop + wallVerticalRebarLine3.ZTop) / 2.0) > 0.03;
					bool isVarying = flag | flag2;
					list.Add(new pfFXKdR9Nqqn4G20lTTV
					{
						Start = num5,
						End = num6,
						IsVarying = isVarying
					});
				}
			}
			if (list.Count == 0)
			{
				list.Add(new pfFXKdR9Nqqn4G20lTTV
				{
					Start = double_0,
					End = double_1,
					IsVarying = false
				});
			}
			return list;
		}
		list.Add(new pfFXKdR9Nqqn4G20lTTV
		{
			Start = double_0,
			End = double_1,
			IsVarying = false
		});
		return list;
	}

	private static RebarStyle FGFCSF3aqcX(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.REBAR_HOOK_STYLE);
				if (parameter != null)
				{
					return (parameter.AsInteger() == 1) ? RebarStyle.StirrupTie : RebarStyle.Standard;
				}
			}
			catch
			{
			}
			string text = element_0.Name ?? "";
			if (text.IndexOf("stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("tie", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("đai", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return RebarStyle.StirrupTie;
			}
			return RebarStyle.Standard;
		}
		return RebarStyle.Standard;
	}

	private RebarBarType US6CSYfxaF1(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return new FilteredElementCollector(uvACSpqHixg).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType t) => t.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	private RebarHookType l0cCSdOFvfM(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		return new FilteredElementCollector(uvACSpqHixg).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
	}

	internal static bool PtJ3L5wF3RCY2mElSCm2()
	{
		return CY6a5YwFTyRUi5vobgnW == null;
	}
}
