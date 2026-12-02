using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public static class BasementWall3DPreviewBuilder
{
	internal static object Vi4IclwAz4kbCPry4JdP;

	public static Model3DGroup geSCSjOVecw(BasementWallDetailModel basementWallDetailModel_0, BasementWallItem basementWallItem_0, double double_0, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true, bool bool_5 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (basementWallItem_0 != null)
		{
			double double_1 = ((basementWallItem_0.Length <= 0.0) ? 5000.0 : basementWallItem_0.Length);
			double double_2 = ((basementWallItem_0.Height <= 0.0) ? 3000.0 : basementWallItem_0.Height);
			double double_3 = ((basementWallItem_0.Thickness <= 0.0) ? 200.0 : basementWallItem_0.Thickness);
			double double_4 = double_1.UkxndTOb2wG();
			double double_5 = double_2.UkxndTOb2wG();
			double double_6 = double_3.UkxndTOb2wG();
			Model3DGroup model3DGroup2 = fWLCSNRhkXo(basementWallDetailModel_0, basementWallItem_0, double_4, double_5, double_6, bool_2, bool_3, bool_4);
			if (model3DGroup2 != null)
			{
				model3DGroup.Children.Add(model3DGroup2);
			}
			if (bool_5 && basementWallItem_0.IntersectingColumns != null && basementWallItem_0.IntersectingColumns.Any())
			{
				Model3DGroup model3DGroup3 = I73CS33gIpa(basementWallItem_0, double_4, double_5, double_6);
				if (model3DGroup3 != null)
				{
					model3DGroup.Children.Add(model3DGroup3);
				}
			}
			if (bool_1)
			{
				GeometryModel3D geometryModel3D = QreCScYjP7P(basementWallItem_0, double_4, double_5, double_6);
				if (geometryModel3D != null)
				{
					model3DGroup.Children.Add(geometryModel3D);
				}
			}
			if (bool_0)
			{
				GeometryModel3D geometryModel3D2 = t7JCSTBQEII(basementWallItem_0, double_4, double_5, double_6, double_0);
				if (geometryModel3D2 != null)
				{
					model3DGroup.Children.Add(geometryModel3D2);
				}
			}
			return model3DGroup;
		}
		return model3DGroup;
	}

	private static Model3DGroup fWLCSNRhkXo(BasementWallDetailModel basementWallDetailModel_0, BasementWallItem basementWallItem_0, double double_0, double double_1, double double_2, bool bool_0, bool bool_1, bool bool_2)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		double num = (basementWallDetailModel_0?.CoverLeftRight ?? 25.0).UkxndTOb2wG();
		double num2 = (basementWallDetailModel_0?.CoverTopBottom ?? 25.0).UkxndTOb2wG();
		double num3 = (basementWallDetailModel_0?.CoverStartEnd ?? 25.0).UkxndTOb2wG();
		double num4 = double_0 * 0.5;
		double num5 = double_1 * 0.5;
		double num6 = double_2 * 0.5;
		WallElevationGeometry elevationGeometry = basementWallItem_0.ElevationGeometry;
		bool num7 = elevationGeometry?.IsProfileEdited ?? false;
		bool flag = num7;
		WallElevationRebarLineBuilder vE3gwcCS1mKTjJAiYCo5 = (num7 ? new WallElevationRebarLineBuilder() : null);
		double num8 = Math.Max(0.012, XjhCSbSQKTP(basementWallItem_0.VerticalDiameter) * 0.5);
		double num9 = Math.Max(0.01, XjhCSbSQKTP(basementWallItem_0.HorizontalDiameter) * 0.5);
		double num10 = Math.Max(0.008, XjhCSbSQKTP(basementWallItem_0.CLinkDiameter) * 0.5);
		List<(double, double)> list = new List<(double, double)>();
		if (basementWallDetailModel_0 != null && basementWallDetailModel_0.ExcludeColumnsFromRebar && basementWallItem_0.IntersectingColumns != null)
		{
			foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
			{
				double item = 0.0 - num4 + intersectingColumn.ExclusionStart.UkxndTOb2wG();
				double item2 = 0.0 - num4 + intersectingColumn.ExclusionEnd.UkxndTOb2wG();
				list.Add((item, item2));
			}
		}
		if (bool_0)
		{
			double num11 = ((!(basementWallItem_0.VerticalSpacing <= 0.0)) ? basementWallItem_0.VerticalSpacing : 200.0).UkxndTOb2wG();
			double num12 = basementWallItem_0.TopOffset.UkxndTOb2wG();
			double num13 = basementWallItem_0.BottomOffset.UkxndTOb2wG();
			double num14 = 0.0 - num4 + num3;
			double num15 = num4 - num3 - num14;
			int num16 = Math.Max(2, (int)Math.Round(num15 / num11) + 1);
			double num17 = num15 / (double)(num16 - 1);
			for (int i = 0; i < 2; i++)
			{
				double num18 = (basementWallItem_0.FlipHorizontalLayer ? (num + num9 * 2.0 + num8) : (num + num8));
				double num19 = ((i == 0) ? (0.0 - num6 + num18) : (num6 - num18));
				bool flag2 = ((i != 0) ? basementWallItem_0.HasTopHookOuter : basementWallItem_0.HasTopHookInner);
				double num20 = ((i == 0) ? basementWallItem_0.TopHookLengthInner : basementWallItem_0.TopHookLengthOuter).UkxndTOb2wG();
				bool flag3 = ((i == 0) ? basementWallItem_0.FlipTopHookInner : basementWallItem_0.FlipTopHookOuter);
				bool flag4 = ((i == 0) ? basementWallItem_0.HasBottomHookInner : basementWallItem_0.HasBottomHookOuter);
				double num21 = ((i != 0) ? basementWallItem_0.BottomHookLengthOuter : basementWallItem_0.BottomHookLengthInner).UkxndTOb2wG();
				bool flag5 = ((i != 0) ? basementWallItem_0.FlipBottomHookOuter : basementWallItem_0.FlipBottomHookInner);
				double num22;
				if (i != 0)
				{
					num22 = (flag3 ? 1.0 : (-1.0));
				}
				else
				{
					num22 = (flag3 ? (-1.0) : 1.0);
				}
				double num23;
				if (i != 0)
				{
					num23 = ((!flag5) ? (-1.0) : 1.0);
				}
				else
				{
					num23 = ((!flag5) ? 1.0 : (-1.0));
				}
				for (int j = 0; j < num16; j++)
				{
					double x = num14 + (double)j * num17;
					if (!list.Any(((double Start, double End) tuple) => !(x < tuple.Start - 0.01) && x <= tuple.End + 0.01))
					{
						double z = num5 + num12;
						double z2 = 0.0 - num5 - num13;
						if (flag && vE3gwcCS1mKTjJAiYCo5 != null)
						{
							double double_3 = x + num4;
							WallVerticalRebarLine wallVerticalRebarLine2 = vE3gwcCS1mKTjJAiYCo5.EqaCSOVrXAd(elevationGeometry, double_3, elevationGeometry.BaseZ, elevationGeometry.TopZMax);
							z2 = 0.0 - num5 + (wallVerticalRebarLine2.ZBottom - elevationGeometry.BaseZ) - num13;
							z = 0.0 - num5 + (wallVerticalRebarLine2.ZTop - elevationGeometry.BaseZ) - num2 + num12;
						}
						Point3D point3D = new Point3D(x, num19, z);
						Point3D point3D_ = new Point3D(x, num19, z2);
						iKkCSPD93xa(meshGeometry3D, point3D_, point3D, num8);
						if (flag2 && !(num20 <= 0.003))
						{
							Point3D point3D_2 = new Point3D(x, num19 + num22 * num20, z);
							iKkCSPD93xa(meshGeometry3D, point3D, point3D_2, num8);
						}
						if (flag4 && num21 > 0.003)
						{
							Point3D point3D_3 = new Point3D(x, num19 + num23 * num21, z2);
							iKkCSPD93xa(meshGeometry3D, point3D_, point3D_3, num8);
						}
					}
				}
			}
		}
		if (bool_1)
		{
			double num24 = ((!(basementWallItem_0.HorizontalSpacing <= 0.0)) ? basementWallItem_0.HorizontalSpacing : 200.0).UkxndTOb2wG();
			double num25 = 50.0.UkxndTOb2wG();
			double num26 = 0.0 - num5 + num25;
			double num27 = num5 - num2;
			double num28 = num27 - num26;
			int num29 = Math.Max(2, (int)Math.Floor(num28 / num24) + 1);
			for (int num30 = 0; num30 < 2; num30++)
			{
				double num31 = ((!basementWallItem_0.FlipHorizontalLayer) ? (num + num8 * 2.0 + num9) : (num + num9));
				double num32 = ((num30 != 0) ? (num6 - num31) : (0.0 - num6 + num31));
				double num33 = ((num30 != 0) ? (-1.0) : 1.0);
				for (int num34 = 0; num34 < num29; num34++)
				{
					double num35 = num26 + (double)num34 * num24;
					if (!(num35 <= num27 + 0.01))
					{
						break;
					}
					double num36 = 0.0 - num4 + num3;
					double num37 = num4 - num3;
					if (flag && vE3gwcCS1mKTjJAiYCo5 != null)
					{
						double double_4 = elevationGeometry.BaseZ + (num35 + num5);
						WallHorizontalRebarLine wallHorizontalRebarLine = vE3gwcCS1mKTjJAiYCo5.PQyCSqEeU9C(elevationGeometry, double_4, num3, elevationGeometry.Length - num3);
						num36 = 0.0 - num4 + Math.Max(num3, wallHorizontalRebarLine.UStart + num3);
						num37 = 0.0 - num4 + Math.Min(elevationGeometry.Length - num3, wallHorizontalRebarLine.UEnd - num3);
						if (!(num37 - num36 >= 0.1))
						{
							continue;
						}
					}
					Point3D point3D_4 = new Point3D(num36, num32, num35);
					Point3D point3D2 = new Point3D(num37, num32, num35);
					iKkCSPD93xa(meshGeometry3D2, point3D_4, point3D2, num9);
					if (basementWallItem_0.HasHorizontalHook)
					{
						double num38 = ((basementWallItem_0.HorizontalHookLength <= 0.0) ? 100.0 : basementWallItem_0.HorizontalHookLength).UkxndTOb2wG();
						Point3D point3D_5 = new Point3D(num36, num32 + num33 * num38, num35);
						Point3D point3D_6 = new Point3D(num37, num32 + num33 * num38, num35);
						iKkCSPD93xa(meshGeometry3D2, point3D_4, point3D_5, num9);
						iKkCSPD93xa(meshGeometry3D2, point3D2, point3D_6, num9);
					}
				}
			}
		}
		if (bool_2 && basementWallItem_0.HasCLink)
		{
			double num39 = ((!(basementWallItem_0.CLinkVerticalSpacing <= 0.0)) ? basementWallItem_0.CLinkVerticalSpacing : 400.0).UkxndTOb2wG();
			double num40 = ((!(basementWallItem_0.CLinkHorizontalSpacing <= 0.0)) ? basementWallItem_0.CLinkHorizontalSpacing : 400.0).UkxndTOb2wG();
			double num41 = ((basementWallItem_0.HorizontalSpacing <= 0.0) ? 200.0 : basementWallItem_0.HorizontalSpacing).UkxndTOb2wG();
			double num42 = 50.0.UkxndTOb2wG();
			double num43 = 0.0 - num5 + num42;
			double num44 = num5 - num2;
			int num45 = Math.Max(2, (int)Math.Floor((num44 - num43) / num41) + 1);
			double num46 = ((!basementWallItem_0.FlipHorizontalLayer) ? (num + num8 * 2.0 + num9) : (num + num9));
			double num47 = 0.0 - num6 + num46;
			double num48 = num6 - num46;
			double num49 = num9 + num10;
			double num50 = XjhCSbSQKTP(basementWallItem_0.CLinkDiameter);
			double num51 = Math.Max(50.0.UkxndTOb2wG(), num48 - num47);
			double num52 = Math.Min(num51 * 0.28, Math.Max(20.0.UkxndTOb2wG(), 3.5 * num50));
			double num53 = Math.Min(num51 * 0.35, Math.Max(25.0.UkxndTOb2wG(), 4.5 * num50));
			double num54 = Math.Max(30.0.UkxndTOb2wG(), 5.0 * num50);
			double num55 = (basementWallItem_0.FlipCLinkHook ? 1.0 : (-1.0));
			double num56 = 0.0 - num4 + num3;
			double num57 = num4 - num3;
			int num58 = Math.Max(2, (int)Math.Floor((num57 - num56) / num40) + 1);
			double num59 = (num57 - num56) / (double)(num58 - 1);
			int num60 = Math.Max(0, basementWallItem_0.CLinkStartRow - 1);
			int num61 = Math.Max(1, (int)Math.Round(num39 / num41));
			for (int num62 = 0; num62 < num45; num62++)
			{
				double num63 = num43 + (double)num62 * num41;
				if (num63 > num44 + 0.01)
				{
					break;
				}
				bool flag6 = num62 >= num60 && (num62 - num60) % num61 == 0;
				if (basementWallItem_0.CLinkSkipTopRow && num62 == num45 - 1)
				{
					flag6 = false;
				}
				if (!flag6)
				{
					continue;
				}
				for (int num64 = 0; num64 < num58; num64++)
				{
					double x2 = num56 + (double)num64 * num59;
					if (list.Any(((double Start, double End) zn) => !(x2 < zn.Start - 0.01) && x2 <= zn.End + 0.01))
					{
						continue;
					}
					if (flag && vE3gwcCS1mKTjJAiYCo5 != null)
					{
						double double_5 = x2 + num4;
						double double_6 = elevationGeometry.BaseZ + (num63 + num5);
						if (!vE3gwcCS1mKTjJAiYCo5.du2CSgQ9xE2(elevationGeometry, double_5, double_6, num))
						{
							continue;
						}
					}
					double z3 = num63 - num55 * num49;
					Point3D point3D_7 = new Point3D(x2, num47, z3);
					Point3D point3D_8 = new Point3D(x2, num48, z3);
					iKkCSPD93xa(meshGeometry3D3, point3D_7, point3D_8, num10);
					string text = basementWallItem_0.CLinkHookType ?? "";
					bool flag7 = text.Contains("180");
					bool flag8 = text.Contains("90");
					if (flag7 || flag8)
					{
						if (!flag8)
						{
							if (flag7)
							{
								HtpCSRvkWcK(meshGeometry3D3, x2, num47, num63, num49, num55, bool_0: true, 180.0, num10, 5);
								Point3D point3D_9 = new Point3D(x2, num47, num63 + num55 * num49);
								iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_9.Y + num52, point3D_9.Z), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_9, double_0: num10);
								HtpCSRvkWcK(meshGeometry3D3, x2, num48, num63, num49, num55, bool_0: false, 180.0, num10, 5);
								Point3D point3D_10 = new Point3D(x2, num48, num63 + num55 * num49);
								iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_10.Y - num52, point3D_10.Z), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_10, double_0: num10);
							}
						}
						else
						{
							HtpCSRvkWcK(meshGeometry3D3, x2, num47, num63, num49, num55, bool_0: true, 90.0, num10, 3);
							Point3D point3D_11 = new Point3D(x2, num47 - num49, num63);
							iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_11.Y, point3D_11.Z + num55 * num54), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_11, double_0: num10);
							HtpCSRvkWcK(meshGeometry3D3, x2, num48, num63, num49, num55, bool_0: false, 90.0, num10, 3);
							Point3D point3D_12 = new Point3D(x2, num48 + num49, num63);
							iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_12.Y, point3D_12.Z + num55 * num54), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_12, double_0: num10);
						}
					}
					else
					{
						HtpCSRvkWcK(meshGeometry3D3, x2, num47, num63, num49, num55, bool_0: true, 135.0, num10);
						Point3D point3D_13 = new Point3D(x2, num47 - num49 * 0.7071, num63 + num55 * num49 * 0.7071);
						iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_13.Y + num53 * 0.7071, point3D_13.Z + num55 * num53 * 0.7071), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_13, double_0: num10);
						HtpCSRvkWcK(meshGeometry3D3, x2, num48, num63, num49, num55, bool_0: false, 135.0, num10);
						Point3D point3D_14 = new Point3D(x2, num48 + num49 * 0.7071, num63 + num55 * num49 * 0.7071);
						iKkCSPD93xa(point3D_1: new Point3D(x2, point3D_14.Y - num53 * 0.7071, point3D_14.Z + num55 * num53 * 0.7071), meshGeometry3D_0: meshGeometry3D3, point3D_0: point3D_14, double_0: num10);
					}
				}
			}
		}
		if (bool_0)
		{
			CgpCSZQUAT7(model3DGroup, meshGeometry3D, System.Windows.Media.Color.FromRgb(239, 68, 68));
		}
		if (bool_1)
		{
			CgpCSZQUAT7(model3DGroup, meshGeometry3D2, System.Windows.Media.Color.FromRgb(245, 158, 11));
		}
		if (bool_2)
		{
			CgpCSZQUAT7(model3DGroup, meshGeometry3D3, System.Windows.Media.Color.FromRgb(217, 70, 239));
		}
		return model3DGroup;
	}

	private static GeometryModel3D QreCScYjP7P(BasementWallItem basementWallItem_0, double double_0, double double_1, double double_2)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5;
		double double_3 = 0.012;
		WallElevationGeometry wallElevationGeometry = basementWallItem_0?.ElevationGeometry;
		if (wallElevationGeometry == null || !wallElevationGeometry.IsProfileEdited || wallElevationGeometry.ElevationVertices2D == null || wallElevationGeometry.ElevationVertices2D.Count < 3)
		{
			Point3D point3D = new Point3D(0.0 - num, 0.0 - num3, 0.0 - num2);
			Point3D point3D2 = new Point3D(num, 0.0 - num3, 0.0 - num2);
			Point3D point3D3 = new Point3D(num, num3, 0.0 - num2);
			Point3D point3D4 = new Point3D(0.0 - num, num3, 0.0 - num2);
			Point3D point3D5 = new Point3D(0.0 - num, 0.0 - num3, num2);
			Point3D point3D6 = new Point3D(num, 0.0 - num3, num2);
			Point3D point3D7 = new Point3D(num, num3, num2);
			Point3D point3D8 = new Point3D(0.0 - num, num3, num2);
			iKkCSPD93xa(meshGeometry3D, point3D, point3D2, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D2, point3D3, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D3, point3D4, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D4, point3D, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D5, point3D6, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D6, point3D7, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D7, point3D8, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D8, point3D5, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D, point3D5, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D2, point3D6, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D3, point3D7, double_3);
			iKkCSPD93xa(meshGeometry3D, point3D4, point3D8, double_3);
		}
		else
		{
			List<XYZ> elevationVertices2D = wallElevationGeometry.ElevationVertices2D;
			int count = elevationVertices2D.Count;
			for (int i = 0; i < count; i++)
			{
				int index = (i + 1) % count;
				double x = 0.0 - num + elevationVertices2D[i].X;
				double z = 0.0 - num2 + (elevationVertices2D[i].Y - wallElevationGeometry.BaseZ);
				double x2 = 0.0 - num + elevationVertices2D[index].X;
				double z2 = 0.0 - num2 + (elevationVertices2D[index].Y - wallElevationGeometry.BaseZ);
				Point3D point3D_ = new Point3D(x, 0.0 - num3, z);
				Point3D point3D_2 = new Point3D(x2, 0.0 - num3, z2);
				Point3D point3D9 = new Point3D(x, num3, z);
				Point3D point3D_3 = new Point3D(x2, num3, z2);
				iKkCSPD93xa(meshGeometry3D, point3D_, point3D_2, double_3);
				iKkCSPD93xa(meshGeometry3D, point3D9, point3D_3, double_3);
				iKkCSPD93xa(meshGeometry3D, point3D_, point3D9, double_3);
			}
		}
		if (meshGeometry3D.Positions.Count != 0)
		{
			((Freezable)meshGeometry3D).Freeze();
			System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(148, 163, 184);
			SolidColorBrush solidColorBrush = new SolidColorBrush(color);
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, color.R, color.G, color.B))));
			((Freezable)materialGroup).Freeze();
			return new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			};
		}
		return null;
	}

	private static GeometryModel3D t7JCSTBQEII(BasementWallItem basementWallItem_0, double double_0, double double_1, double double_2, double double_3)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5;
		WallElevationGeometry wallElevationGeometry = basementWallItem_0?.ElevationGeometry;
		if (wallElevationGeometry == null || !wallElevationGeometry.IsProfileEdited || wallElevationGeometry.ElevationVertices2D == null || wallElevationGeometry.ElevationVertices2D.Count < 3)
		{
			Point3D point3D = new Point3D(0.0 - num, 0.0 - num3, 0.0 - num2);
			Point3D point3D2 = new Point3D(num, 0.0 - num3, 0.0 - num2);
			Point3D point3D3 = new Point3D(num, num3, 0.0 - num2);
			Point3D point3D4 = new Point3D(0.0 - num, num3, 0.0 - num2);
			Point3D point3D5 = new Point3D(0.0 - num, 0.0 - num3, num2);
			Point3D point3D6 = new Point3D(num, 0.0 - num3, num2);
			Point3D point3D7 = new Point3D(num, num3, num2);
			Point3D point3D8 = new Point3D(0.0 - num, num3, num2);
			sErCSJ69OO4(meshGeometry3D, point3D5, point3D6, point3D7, point3D8);
			sErCSJ69OO4(meshGeometry3D, point3D4, point3D3, point3D2, point3D);
			sErCSJ69OO4(meshGeometry3D, point3D, point3D2, point3D6, point3D5);
			sErCSJ69OO4(meshGeometry3D, point3D3, point3D4, point3D8, point3D7);
			sErCSJ69OO4(meshGeometry3D, point3D4, point3D, point3D5, point3D8);
			sErCSJ69OO4(meshGeometry3D, point3D2, point3D3, point3D7, point3D6);
		}
		else
		{
			List<XYZ> elevationVertices2D = wallElevationGeometry.ElevationVertices2D;
			int count = elevationVertices2D.Count;
			for (int i = 0; i < count; i++)
			{
				int index = (i + 1) % count;
				double x = 0.0 - num + elevationVertices2D[i].X;
				double z = 0.0 - num2 + (elevationVertices2D[i].Y - wallElevationGeometry.BaseZ);
				double x2 = 0.0 - num + elevationVertices2D[index].X;
				double z2 = 0.0 - num2 + (elevationVertices2D[index].Y - wallElevationGeometry.BaseZ);
				Point3D point3D_ = new Point3D(x, 0.0 - num3, z);
				Point3D point3D_2 = new Point3D(x2, 0.0 - num3, z2);
				Point3D point3D_3 = new Point3D(x2, num3, z2);
				Point3D point3D_4 = new Point3D(x, num3, z);
				sErCSJ69OO4(meshGeometry3D, point3D_, point3D_2, point3D_3, point3D_4);
			}
			Point3D point3D_5 = new Point3D(0.0, 0.0 - num3, 0.0);
			Point3D point3D_6 = new Point3D(0.0, num3, 0.0);
			for (int j = 0; j < count; j++)
			{
				int index2 = (j + 1) % count;
				double x3 = 0.0 - num + elevationVertices2D[j].X;
				double z3 = 0.0 - num2 + (elevationVertices2D[j].Y - wallElevationGeometry.BaseZ);
				double x4 = 0.0 - num + elevationVertices2D[index2].X;
				double z4 = 0.0 - num2 + (elevationVertices2D[index2].Y - wallElevationGeometry.BaseZ);
				Point3D point3D_7 = new Point3D(x3, 0.0 - num3, z3);
				Point3D point3D_8 = new Point3D(x4, 0.0 - num3, z4);
				Point3D point3D_9 = new Point3D(x3, num3, z3);
				Point3D point3D_10 = new Point3D(x4, num3, z4);
				INdCSDjt5Yp(meshGeometry3D, point3D_5, point3D_7, point3D_8);
				INdCSDjt5Yp(meshGeometry3D, point3D_6, point3D_10, point3D_9);
			}
		}
		if (meshGeometry3D.Positions.Count != 0)
		{
			((Freezable)meshGeometry3D).Freeze();
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Max(15.0, Math.Min(180.0, double_3 * 255.0)), 100, 116, 139));
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 40.0));
			((Freezable)materialGroup).Freeze();
			return new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			};
		}
		return null;
	}

	private static Model3DGroup I73CS33gIpa(BasementWallItem basementWallItem_0, double double_0, double double_1, double double_2)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5 + 0.1;
		foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
		{
			double x = 0.0 - num + intersectingColumn.ExclusionStart.UkxndTOb2wG();
			double x2 = 0.0 - num + intersectingColumn.ExclusionEnd.UkxndTOb2wG();
			Point3D point3D = new Point3D(x, 0.0 - num3, 0.0 - num2);
			Point3D point3D2 = new Point3D(x2, 0.0 - num3, 0.0 - num2);
			Point3D point3D3 = new Point3D(x2, num3, 0.0 - num2);
			Point3D point3D4 = new Point3D(x, num3, 0.0 - num2);
			Point3D point3D5 = new Point3D(x, 0.0 - num3, num2);
			Point3D point3D6 = new Point3D(x2, 0.0 - num3, num2);
			Point3D point3D7 = new Point3D(x2, num3, num2);
			Point3D point3D8 = new Point3D(x, num3, num2);
			sErCSJ69OO4(meshGeometry3D, point3D5, point3D6, point3D7, point3D8);
			sErCSJ69OO4(meshGeometry3D, point3D4, point3D3, point3D2, point3D);
			sErCSJ69OO4(meshGeometry3D, point3D, point3D2, point3D6, point3D5);
			sErCSJ69OO4(meshGeometry3D, point3D3, point3D4, point3D8, point3D7);
			sErCSJ69OO4(meshGeometry3D, point3D4, point3D, point3D5, point3D8);
			sErCSJ69OO4(meshGeometry3D, point3D2, point3D3, point3D7, point3D6);
		}
		if (meshGeometry3D.Positions.Count == 0)
		{
			return null;
		}
		((Freezable)meshGeometry3D).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 56, 189, 248));
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
		((Freezable)materialGroup).Freeze();
		model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		return model3DGroup;
	}

	private static void CgpCSZQUAT7(Model3DGroup model3DGroup_0, object object_1, System.Windows.Media.Color color_0)
	{
		if (((MeshGeometry3D)object_1).Positions.Count != 0)
		{
			((Freezable)object_1).Freeze();
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 50.0));
			materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, color_0.R, color_0.G, color_0.B))));
			((Freezable)materialGroup).Freeze();
			model3DGroup_0.Children.Add(new GeometryModel3D((Geometry3D)object_1, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
	}

	private static void iKkCSPD93xa(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 1E-05)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int num = 8;
			int count = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < num; i++)
			{
				double num2 = (double)(i * 2) * Math.PI / (double)num;
				double num3 = Math.Cos(num2) * double_0;
				double num4 = Math.Sin(num2) * double_0;
				Vector3D vector3D3 = vector3D * num3 + vector3D2 * num4;
				meshGeometry3D_0.Positions.Add(point3D_0 + vector3D3);
				meshGeometry3D_0.Positions.Add(point3D_1 + vector3D3);
			}
			for (int j = 0; j < num; j++)
			{
				int num5 = (j + 1) % num;
				int num6 = count + j * 2;
				int value = num6 + 1;
				int num7 = count + num5 * 2;
				int value2 = num7 + 1;
				meshGeometry3D_0.TriangleIndices.Add(num6);
				meshGeometry3D_0.TriangleIndices.Add(num7);
				meshGeometry3D_0.TriangleIndices.Add(value);
				meshGeometry3D_0.TriangleIndices.Add(value);
				meshGeometry3D_0.TriangleIndices.Add(num7);
				meshGeometry3D_0.TriangleIndices.Add(value2);
			}
		}
	}

	private static void HtpCSRvkWcK(MeshGeometry3D meshGeometry3D_0, double double_0, double double_1, double double_2, double double_3, double double_4, bool bool_0, double double_5, double double_6, int int_0 = 4)
	{
		double num = ((!bool_0) ? 1.0 : (-1.0));
		Point3D point3D_ = new Point3D(double_0, double_1, double_2 - double_4 * double_3);
		for (int i = 1; i <= int_0; i++)
		{
			double num2 = double_5 * (double)i / (double)int_0 * Math.PI / 180.0;
			double y = double_1 + num * double_3 * Math.Sin(num2);
			double z = double_2 - double_4 * double_3 * Math.Cos(num2);
			Point3D point3D = new Point3D(double_0, y, z);
			iKkCSPD93xa(meshGeometry3D_0, point3D_, point3D, double_6);
			point3D_ = point3D;
		}
	}

	private static void sErCSJ69OO4(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3)
	{
		int count = meshGeometry3D_0.Positions.Count;
		meshGeometry3D_0.Positions.Add(point3D_0);
		meshGeometry3D_0.Positions.Add(point3D_1);
		meshGeometry3D_0.Positions.Add(point3D_2);
		meshGeometry3D_0.Positions.Add(point3D_3);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 1);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count + 3);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count + 1);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 3);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count);
	}

	private static void INdCSDjt5Yp(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2)
	{
		int count = meshGeometry3D_0.Positions.Count;
		meshGeometry3D_0.Positions.Add(point3D_0);
		meshGeometry3D_0.Positions.Add(point3D_1);
		meshGeometry3D_0.Positions.Add(point3D_2);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 1);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count + 1);
		meshGeometry3D_0.TriangleIndices.Add(count);
	}

	private static double XjhCSbSQKTP(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 10.0.UkxndTOb2wG();
		}
		if (double.TryParse(string_0.Replace("D", "").Replace("d", "").Replace("Φ", "")
			.Replace("φ", "")
			.Trim(), out var result))
		{
			return result.UkxndTOb2wG();
		}
		return 10.0.UkxndTOb2wG();
	}

	internal static bool hKmITFwFV3ItDNZwICfk()
	{
		return Vi4IclwAz4kbCPry4JdP == null;
	}
}
