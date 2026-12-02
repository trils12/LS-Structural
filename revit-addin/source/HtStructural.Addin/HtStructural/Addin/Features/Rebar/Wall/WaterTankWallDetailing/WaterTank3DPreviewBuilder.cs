using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public static class WaterTank3DPreviewBuilder
{
	internal static object Sm9ZFiwYG6T2b36eU6HD;

	public static Model3DGroup jjDCugfO1xX(WaterTankWallDetailModel waterTankWallDetailModel_0, List<WaterTankWallItem> list_0, List<Element> list_1, WaterTankWallItem waterTankWallItem_0, double double_0, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true, bool bool_5 = true, bool bool_6 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (list_0 == null || !list_0.Any())
		{
			return model3DGroup;
		}
		if (!bool_0 || waterTankWallItem_0 == null)
		{
			WaterTankWallItem waterTankWallItem_1 = waterTankWallItem_0 ?? list_0.First();
			return c5iCuamGAwO(waterTankWallDetailModel_0, waterTankWallItem_1, double_0, bool_1, bool_2, bool_3, bool_4, bool_5, bool_6);
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		foreach (WaterTankWallItem item in list_0)
		{
			if (item.StartPoint != null && item.EndPoint != null)
			{
				num = Math.Min(num, Math.Min(item.StartPoint.X, item.EndPoint.X));
				num2 = Math.Max(num2, Math.Max(item.StartPoint.X, item.EndPoint.X));
				num3 = Math.Min(num3, Math.Min(item.StartPoint.Y, item.EndPoint.Y));
				num4 = Math.Max(num4, Math.Max(item.StartPoint.Y, item.EndPoint.Y));
				num5 = Math.Min(num5, item.BaseZ);
				num6 = Math.Max(num6, item.TopZ);
			}
		}
		XYZ xYZ = new XYZ((num + num2) * 0.5, (num3 + num4) * 0.5, (num5 + num6) * 0.5);
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		foreach (WaterTankWallItem item2 in list_0)
		{
			if (item2.StartPoint == null || item2.EndPoint == null)
			{
				continue;
			}
			bool flag = item2 == waterTankWallItem_0;
			XYZ startPoint = item2.StartPoint;
			XYZ endPoint = item2.EndPoint;
			XYZ xYZ2 = (endPoint - startPoint).Normalize();
			XYZ xyz_ = XYZ.BasisZ.CrossProduct(xYZ2).Normalize();
			XYZ basisZ = XYZ.BasisZ;
			double double_1 = startPoint.DistanceTo(endPoint);
			double num7 = ((item2.Thickness <= 0.0) ? 250.0 : item2.Thickness).UkxndTOb2wG();
			double num8 = Math.Abs(item2.TopZ - item2.BaseZ);
			if (!(num8 >= 0.1))
			{
				num8 = 3000.0.UkxndTOb2wG();
			}
			XYZ xyz_2 = (startPoint + endPoint) * 0.5 + new XYZ(0.0, 0.0, (item2.BaseZ + item2.TopZ) * 0.5) - xYZ;
			if (bool_1)
			{
				fB9CuEfxP1l(meshGeometry3D, xyz_2, xYZ2, xyz_, basisZ, double_1, num7, num8);
			}
			if (bool_2)
			{
				ai1Cu4uubRU(meshGeometry3D2, xyz_2, xYZ2, xyz_, basisZ, double_1, num7, num8, (!flag) ? 0.006 : 0.012);
			}
			if (flag)
			{
				Model3DGroup model3DGroup2 = E8jCuKC6Mvg(waterTankWallDetailModel_0, item2, xyz_2, xYZ2, xyz_, basisZ, double_1, num8, num7, bool_3, bool_4, bool_5, bool_6, list_0, xYZ);
				if (model3DGroup2 != null)
				{
					model3DGroup.Children.Add(model3DGroup2);
				}
			}
		}
		if (bool_1)
		{
			double double_2 = 1.0;
			double z = num5 - xYZ.Z - 0.5;
			double double_3 = num2 - num + 4.0;
			double double_4 = num4 - num3 + 4.0;
			fB9CuEfxP1l(meshGeometry3D, new XYZ(0.0, 0.0, z), XYZ.BasisX, XYZ.BasisY, XYZ.BasisZ, double_3, double_4, double_2);
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)));
			((Freezable)diffuseMaterial).Freeze();
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, diffuseMaterial));
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Max(15, Math.Min(220, (int)(double_0 * 255.0))), 30, 41, 59));
			((Freezable)solidColorBrush).Freeze();
			DiffuseMaterial material = new DiffuseMaterial(solidColorBrush);
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		}
		return model3DGroup;
	}

	private static Model3DGroup c5iCuamGAwO(WaterTankWallDetailModel waterTankWallDetailModel_0, WaterTankWallItem waterTankWallItem_0, double double_0, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5, IList<WaterTankWallItem> ilist_0 = null)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (waterTankWallItem_0 != null)
		{
			double double_1 = ((waterTankWallItem_0.Length <= 0.0) ? 5000.0 : waterTankWallItem_0.Length);
			double double_2 = ((waterTankWallItem_0.Height <= 0.0) ? 3000.0 : waterTankWallItem_0.Height);
			double double_3 = ((waterTankWallItem_0.Thickness <= 0.0) ? 250.0 : waterTankWallItem_0.Thickness);
			double double_4 = double_1.UkxndTOb2wG();
			double num = double_2.UkxndTOb2wG();
			double num2 = double_3.UkxndTOb2wG();
			Model3DGroup model3DGroup2 = E8jCuKC6Mvg(waterTankWallDetailModel_0, waterTankWallItem_0, XYZ.Zero, XYZ.BasisX, XYZ.BasisY, XYZ.BasisZ, double_4, num, num2, bool_2, bool_3, bool_4, bool_5, ilist_0);
			if (model3DGroup2 != null)
			{
				model3DGroup.Children.Add(model3DGroup2);
			}
			if (bool_1)
			{
				MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
				ai1Cu4uubRU(meshGeometry3D, XYZ.Zero, XYZ.BasisX, XYZ.BasisY, XYZ.BasisZ, double_4, num2, num, 0.008);
				DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)));
				((Freezable)diffuseMaterial).Freeze();
				model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial));
			}
			if (bool_0)
			{
				MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
				fB9CuEfxP1l(meshGeometry3D2, XYZ.Zero, XYZ.BasisX, XYZ.BasisY, XYZ.BasisZ, double_4, num2, num);
				fB9CuEfxP1l(meshGeometry3D2, new XYZ(0.0, 0.0, (0.0 - num) * 0.5 - 0.5), XYZ.BasisX, XYZ.BasisY, XYZ.BasisZ, double_4, num2 + 4.0, 1.0);
				SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Max(15, Math.Min(220, (int)(double_0 * 255.0))), 30, 41, 59));
				((Freezable)solidColorBrush).Freeze();
				model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, new DiffuseMaterial(solidColorBrush)));
			}
			return model3DGroup;
		}
		return model3DGroup;
	}

	private static Model3DGroup E8jCuKC6Mvg(WaterTankWallDetailModel waterTankWallDetailModel_0, WaterTankWallItem waterTankWallItem_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2, bool bool_0, bool bool_1, bool bool_2, bool bool_3, IList<WaterTankWallItem> ilist_0 = null, XYZ xyz_4 = null)
	{
		XYZ rK6RmMLe5Z7 = xyz_0;
		XYZ OTjRm9pKtvQ = xyz_1;
		XYZ elqRmxBpxFW = xyz_2;
		XYZ TRMRmml31ZQ = xyz_3;
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		double num = (waterTankWallDetailModel_0?.CoverLeftRight ?? 25.0).UkxndTOb2wG();
		double num2 = (waterTankWallDetailModel_0?.CoverTopBottom ?? 25.0).UkxndTOb2wG();
		double num3 = (waterTankWallDetailModel_0?.CoverStartEnd ?? 25.0).UkxndTOb2wG();
		double num4 = double_0 * 0.5;
		double num5 = double_1 * 0.5;
		double num6 = double_2 * 0.5;
		double num7 = Math.Max(0.014, BWjCukxo3TO(waterTankWallItem_0.VerticalDiameter) * 0.5);
		double num8 = Math.Max(0.012, BWjCukxo3TO(waterTankWallItem_0.HorizontalDiameter) * 0.5);
		double num9 = Math.Max(0.012, BWjCukxo3TO(waterTankWallItem_0.CLinkDiameter) * 0.65);
		object obj;
		if (waterTankWallDetailModel_0 != null)
		{
			obj = waterTankWallDetailModel_0.BottomHaunchDiameter;
			if (obj != null)
			{
				goto IL_012f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "D12";
		goto IL_012f;
		IL_012f:
		double num10 = Math.Max(0.015, BWjCukxo3TO((string)obj) * 0.6);
		if (bool_0)
		{
			double num11 = ((waterTankWallItem_0.VerticalSpacing <= 0.0) ? 200.0 : waterTankWallItem_0.VerticalSpacing).UkxndTOb2wG();
			double num12 = waterTankWallItem_0.TopOffset.UkxndTOb2wG();
			double num13 = waterTankWallItem_0.BottomOffset.UkxndTOb2wG();
			double num14 = 0.0 - num4 + num3;
			double num15 = num4 - num3 - num14;
			int num16 = Math.Max(2, (int)Math.Round(num15 / num11) + 1);
			double num17 = num15 / (double)(num16 - 1);
			for (int i = 0; i < 2; i++)
			{
				double num18 = ((!waterTankWallItem_0.FlipHorizontalLayer) ? (num + num7) : (num + num8 * 2.0 + num7));
				double num19 = ((i != 0) ? (num6 - num18) : (0.0 - num6 + num18));
				bool flag = ((i != 0) ? waterTankWallItem_0.HasTopHookOuter : waterTankWallItem_0.HasTopHookInner);
				double num20 = ((i != 0) ? waterTankWallItem_0.TopHookLengthOuter : waterTankWallItem_0.TopHookLengthInner);
				double double_3;
				if (num20 <= 1.0)
				{
					double_3 = ((!flag) ? 0.0 : 200.0);
				}
				else
				{
					double_3 = num20;
				}
				double num21 = double_3.UkxndTOb2wG();
				bool flag2 = ((i != 0) ? waterTankWallItem_0.FlipTopHookOuter : waterTankWallItem_0.FlipTopHookInner);
				bool flag3 = ((i != 0) ? waterTankWallItem_0.HasBottomHookOuter : waterTankWallItem_0.HasBottomHookInner);
				double num22 = ((i != 0) ? waterTankWallItem_0.BottomHookLengthOuter : waterTankWallItem_0.BottomHookLengthInner);
				double double_4;
				if (num22 <= 1.0)
				{
					double_4 = ((!flag3) ? 0.0 : 200.0);
				}
				else
				{
					double_4 = num22;
				}
				double num23 = double_4.UkxndTOb2wG();
				bool flag4 = ((i != 0) ? waterTankWallItem_0.FlipBottomHookOuter : waterTankWallItem_0.FlipBottomHookInner);
				double num24;
				if (i != 0)
				{
					num24 = ((!flag2) ? (-1.0) : 1.0);
				}
				else
				{
					num24 = ((!flag2) ? 1.0 : (-1.0));
				}
				double num25;
				if (i != 0)
				{
					num25 = ((!flag4) ? (-1.0) : 1.0);
				}
				else
				{
					num25 = ((!flag4) ? 1.0 : (-1.0));
				}
				for (int j = 0; j < num16; j++)
				{
					double double_5 = num14 + (double)j * num17;
					double double_6 = num5 + num12;
					double double_7 = 0.0 - num5 - num13;
					Point3D point3D = DJCCuANS41V(double_5, num19, double_6);
					Point3D point3D_ = DJCCuANS41V(double_5, num19, double_7);
					FVyCuoXy90c(meshGeometry3D, point3D_, point3D, num7);
					if (flag && num21 > 0.003)
					{
						Point3D point3D_2 = DJCCuANS41V(double_5, num19 + num24 * num21, double_6);
						FVyCuoXy90c(meshGeometry3D, point3D, point3D_2, num7);
					}
					if (flag3 && num23 > 0.003)
					{
						Point3D point3D_3 = DJCCuANS41V(double_5, num19 + num25 * num23, double_7);
						FVyCuoXy90c(meshGeometry3D, point3D_, point3D_3, num7);
					}
				}
			}
		}
		if (bool_1)
		{
			double num26 = ((waterTankWallItem_0.HorizontalSpacing <= 0.0) ? 200.0 : waterTankWallItem_0.HorizontalSpacing).UkxndTOb2wG();
			double num27 = 50.0.UkxndTOb2wG();
			double num28 = 0.0 - num5 + num27;
			double num29 = num5 - num2;
			XYZ startPoint = waterTankWallItem_0.StartPoint;
			XYZ endPoint = waterTankWallItem_0.EndPoint;
			int num31;
			double num32;
			if (!waterTankWallItem_0.UseNumberWithSpacing)
			{
				int num30 = Math.Max(1, (int)Math.Ceiling((num29 - num28) / num26));
				num31 = num30 + 1;
				num32 = (num29 - num28) / (double)num30;
			}
			else
			{
				int num30 = Math.Max(1, (int)Math.Floor((num29 - num28) / num26));
				num31 = num30 + 1;
				num32 = num26;
			}
			double num33 = 0.0;
			double num34 = 0.0;
			if (ilist_0 != null)
			{
				foreach (WaterTankWallItem item in ilist_0)
				{
					if (item == waterTankWallItem_0 || item.StartPoint == null || item.EndPoint == null)
					{
						continue;
					}
					if (!(startPoint.DistanceTo(item.StartPoint) >= 1.0) || startPoint.DistanceTo(item.EndPoint) < 1.0)
					{
						double num35 = item.Thickness.UkxndTOb2wG() * 0.5 - num3;
						if (!(num35 <= num33))
						{
							num33 = num35;
						}
					}
					if (!(endPoint.DistanceTo(item.StartPoint) >= 1.0) || endPoint.DistanceTo(item.EndPoint) < 1.0)
					{
						double num36 = item.Thickness.UkxndTOb2wG() * 0.5 - num3;
						if (num36 > num34)
						{
							num34 = num36;
						}
					}
				}
			}
			for (int k = 0; k < 2; k++)
			{
				double num37 = ((!waterTankWallItem_0.FlipHorizontalLayer) ? (num + num7 * 2.0 + num8) : (num + num8));
				double num38 = ((k != 0) ? (num6 - num37) : (0.0 - num6 + num37));
				for (int l = 0; l < num31; l++)
				{
					double num39 = num28 + (double)l * num32;
					if (!(num39 <= num29 + 0.01))
					{
						break;
					}
					double double_8 = ((num33 <= 0.0) ? (0.0 - num4 + num3) : (0.0 - num4 - num33));
					double double_9 = ((num34 <= 0.0) ? (num4 - num3) : (num4 + num34));
					Point3D point3D_4 = DJCCuANS41V(double_8, num38, num39);
					Point3D point3D2 = DJCCuANS41V(double_9, num38, num39);
					FVyCuoXy90c(meshGeometry3D2, point3D_4, point3D2, num8);
					bool flag5 = ((k != 0) ? waterTankWallItem_0.HasHorizontalHookOuter : waterTankWallItem_0.HasHorizontalHookInner);
					bool flag6 = ((k != 0) ? waterTankWallItem_0.FlipHorizontalHookOuter : waterTankWallItem_0.FlipHorizontalHookInner);
					if (flag5)
					{
						double num40 = ((waterTankWallItem_0.HorizontalHookLength <= 0.0) ? 250.0 : waterTankWallItem_0.HorizontalHookLength).UkxndTOb2wG();
						double num41 = ((k != 0) ? (-1.0) : 1.0);
						double num42 = ((!flag6) ? num41 : (0.0 - num41));
						Point3D point3D_5 = DJCCuANS41V(double_8, num38 + num42 * num40, num39);
						Point3D point3D_6 = DJCCuANS41V(double_9, num38 + num42 * num40, num39);
						FVyCuoXy90c(meshGeometry3D2, point3D_4, point3D_5, num8);
						FVyCuoXy90c(meshGeometry3D2, point3D2, point3D_6, num8);
					}
				}
			}
		}
		if (bool_2 && waterTankWallItem_0.HasCLink)
		{
			double num43 = ((waterTankWallItem_0.CLinkVerticalSpacing <= 0.0) ? 400.0 : waterTankWallItem_0.CLinkVerticalSpacing).UkxndTOb2wG();
			double num44 = ((waterTankWallItem_0.CLinkHorizontalSpacing <= 0.0) ? 400.0 : waterTankWallItem_0.CLinkHorizontalSpacing).UkxndTOb2wG();
			double num45 = ((waterTankWallItem_0.HorizontalSpacing <= 0.0) ? 200.0 : waterTankWallItem_0.HorizontalSpacing).UkxndTOb2wG();
			double num46 = 50.0.UkxndTOb2wG();
			double num47 = 0.0 - num5 + num46;
			double num48 = num5 - num2;
			int num50;
			double num51;
			if (!waterTankWallItem_0.UseNumberWithSpacing)
			{
				int num49 = Math.Max(1, (int)Math.Ceiling((num48 - num47) / num45));
				num50 = num49 + 1;
				num51 = (num48 - num47) / (double)num49;
			}
			else
			{
				int num49 = Math.Max(1, (int)Math.Floor((num48 - num47) / num45));
				num50 = num49 + 1;
				num51 = num45;
			}
			double num52 = 0.0 - num6 + num;
			double num53 = num6 - num;
			double num54 = BWjCukxo3TO(waterTankWallItem_0.CLinkDiameter);
			double num55 = Math.Max(80.0.UkxndTOb2wG(), 6.0 * num54);
			double num56 = ((!waterTankWallItem_0.FlipCLinkHook) ? 1.0 : (-1.0));
			double num57 = ((!waterTankWallItem_0.FlipCLinkHook) ? (0.0 - (num8 + num9)) : (num8 + num9));
			double num58 = 0.0 - num4 + num3;
			double num59 = num4 - num3;
			int num60 = Math.Max(2, (int)Math.Floor((num59 - num58) / num44) + 1);
			double num61 = (num59 - num58) / (double)(num60 - 1);
			int num62 = Math.Max(0, waterTankWallItem_0.CLinkStartRow - 1);
			int num63 = Math.Max(1, (int)Math.Round(num43 / num51));
			for (int m = num62; m < num50; m += num63)
			{
				if (!waterTankWallItem_0.CLinkSkipTopRow || m != num50 - 1)
				{
					double num64 = num47 + (double)m * num51 + num57;
					for (int n = 0; n < num60; n++)
					{
						double double_10 = num58 + (double)n * num61;
						Point3D point3D_7 = DJCCuANS41V(double_10, num52, num64);
						Point3D point3D3 = DJCCuANS41V(double_10, num53, num64);
						FVyCuoXy90c(meshGeometry3D3, point3D_7, point3D3, num9);
						Point3D point3D_8 = DJCCuANS41V(double_10, num52 + num55 * 0.7071, num64 + num56 * num55 * 0.7071);
						FVyCuoXy90c(meshGeometry3D3, point3D_7, point3D_8, num9);
						Point3D point3D_9 = DJCCuANS41V(double_10, num53 - num55 * 0.7071, num64 + num56 * num55 * 0.7071);
						FVyCuoXy90c(meshGeometry3D3, point3D3, point3D_9, num9);
					}
				}
			}
		}
		if (bool_3 && (waterTankWallDetailModel_0 == null || waterTankWallDetailModel_0.EnableBottomHaunch))
		{
			double num65 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.BottomHaunchSpacing <= 0.0)) ? waterTankWallDetailModel_0.BottomHaunchSpacing : 200.0).UkxndTOb2wG();
			double num66 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.BottomChamferX <= 0.0)) ? waterTankWallDetailModel_0.BottomChamferX : 200.0).UkxndTOb2wG();
			double num67 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.BottomChamferX <= 0.0)) ? waterTankWallDetailModel_0.BottomChamferX : 200.0).UkxndTOb2wG();
			double num68 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.BottomHaunchL1 <= 0.0)) ? waterTankWallDetailModel_0.BottomHaunchL1 : 500.0).UkxndTOb2wG();
			double num69 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.BottomHaunchL3 <= 0.0)) ? waterTankWallDetailModel_0.BottomHaunchL3 : 500.0).UkxndTOb2wG();
			double num70 = num3;
			double num71 = num3;
			if (ilist_0 != null && waterTankWallItem_0.StartPoint != null && waterTankWallItem_0.EndPoint != null)
			{
				XYZ startPoint2 = waterTankWallItem_0.StartPoint;
				XYZ endPoint2 = waterTankWallItem_0.EndPoint;
				foreach (WaterTankWallItem item2 in ilist_0)
				{
					if (item2 != waterTankWallItem_0 && item2.StartPoint != null && item2.EndPoint != null)
					{
						if (!(startPoint2.DistanceTo(item2.StartPoint) >= 1.0) || startPoint2.DistanceTo(item2.EndPoint) < 1.0)
						{
							num70 = Math.Max(num70, item2.Thickness.UkxndTOb2wG() * 0.5 + num3);
						}
						if (!(endPoint2.DistanceTo(item2.StartPoint) >= 1.0) || endPoint2.DistanceTo(item2.EndPoint) < 1.0)
						{
							num71 = Math.Max(num71, item2.Thickness.UkxndTOb2wG() * 0.5 + num3);
						}
					}
				}
			}
			double num72 = 0.0 - num4 + num70;
			double num73 = num4 - num71;
			int num74 = Math.Max(2, (int)Math.Floor((num73 - num72) / num65) + 1);
			double num75 = (num73 - num72) / (double)(num74 - 1);
			double num76 = 350.0.UkxndTOb2wG();
			double num77 = 1.0;
			if (ilist_0 != null && ilist_0.Any() && waterTankWallItem_0.StartPoint != null && waterTankWallItem_0.EndPoint != null)
			{
				double num78 = ilist_0.Min((WaterTankWallItem w) => Math.Min(w.StartPoint.X, w.EndPoint.X));
				double num79 = ilist_0.Max((WaterTankWallItem w) => Math.Max(w.StartPoint.X, w.EndPoint.X));
				double num80 = ilist_0.Min((WaterTankWallItem w) => Math.Min(w.StartPoint.Y, w.EndPoint.Y));
				double num81 = ilist_0.Max((WaterTankWallItem w) => Math.Max(w.StartPoint.Y, w.EndPoint.Y));
				XYZ xYZ = new XYZ((num78 + num79) * 0.5, (num80 + num81) * 0.5, 0.0);
				XYZ xYZ2 = (waterTankWallItem_0.StartPoint + waterTankWallItem_0.EndPoint) * 0.5;
				XYZ source = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
				num77 = ((elqRmxBpxFW.DotProduct(source) < 0.0) ? (-1.0) : 1.0);
			}
			double num82 = 2.0 * num6 - num - num7 * 2.0 - num8 * 2.0 - num10;
			double num83 = 50.0.UkxndTOb2wG();
			double num84 = num76 - num83 - 14.0.UkxndTOb2wG() * 2.0 - num10;
			double num85 = ((num66 <= 0.0) ? 1.0 : (num67 / num66));
			double num86 = ((num67 <= 0.0) ? 1.0 : (num66 / num67));
			for (int num87 = 0; num87 < num74; num87++)
			{
				double double_11 = num72 + (double)num87 * num75;
				if (waterTankWallItem_0.HasHaunchSide1)
				{
					double num88 = num77 * num6;
					double num89 = 0.0 - num5;
					double double_12 = num88 - num77 * num82;
					double num90 = num89 + num67 + num82 * num85;
					Point3D point3D4 = DJCCuANS41V(double_11, double_12, num90);
					Point3D point3D_10 = DJCCuANS41V(double_11, double_12, num90 + num68);
					double num91 = num88 + num77 * (num66 + num84 * num86);
					double double_13 = num89 - num84;
					Point3D point3D5 = DJCCuANS41V(double_11, num91, double_13);
					Point3D point3D_11 = DJCCuANS41V(double_11, num91 + num77 * num69, double_13);
					FVyCuoXy90c(meshGeometry3D4, point3D_10, point3D4, num10);
					FVyCuoXy90c(meshGeometry3D4, point3D4, point3D5, num10);
					FVyCuoXy90c(meshGeometry3D4, point3D5, point3D_11, num10);
				}
				if (waterTankWallItem_0.HasHaunchSide2)
				{
					double num92 = (0.0 - num77) * num6;
					double num93 = 0.0 - num5;
					double double_14 = num92 + num77 * num82;
					double num94 = num93 + num67 + num82 * num85;
					Point3D point3D6 = DJCCuANS41V(double_11, double_14, num94);
					Point3D point3D_12 = DJCCuANS41V(double_11, double_14, num94 + num68);
					double num95 = num92 - num77 * (num66 + num84 * num86);
					double double_15 = num93 - num84;
					Point3D point3D7 = DJCCuANS41V(double_11, num95, double_15);
					Point3D point3D_13 = DJCCuANS41V(double_11, num95 - num77 * num69, double_15);
					FVyCuoXy90c(meshGeometry3D4, point3D_12, point3D6, num10);
					FVyCuoXy90c(meshGeometry3D4, point3D6, point3D7, num10);
					FVyCuoXy90c(meshGeometry3D4, point3D7, point3D_13, num10);
				}
			}
		}
		if (!bool_3 || (waterTankWallDetailModel_0 != null && !waterTankWallDetailModel_0.EnableCornerHaunch) || waterTankWallItem_0.CornerNodes == null)
		{
			goto IL_0168;
		}
		double num96 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.CornerHaunchSpacing <= 0.0)) ? waterTankWallDetailModel_0.CornerHaunchSpacing : 200.0).UkxndTOb2wG();
		double double_16 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.CornerChamferX <= 0.0)) ? waterTankWallDetailModel_0.CornerChamferX : 200.0).UkxndTOb2wG();
		double double_17 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.CornerChamferY <= 0.0)) ? waterTankWallDetailModel_0.CornerChamferY : 200.0).UkxndTOb2wG();
		double double_18 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.CornerHaunchL1 <= 0.0)) ? waterTankWallDetailModel_0.CornerHaunchL1 : 500.0).UkxndTOb2wG();
		double double_19 = ((waterTankWallDetailModel_0 != null && !(waterTankWallDetailModel_0.CornerHaunchL3 <= 0.0)) ? waterTankWallDetailModel_0.CornerHaunchL3 : 500.0).UkxndTOb2wG();
		object obj2;
		if (waterTankWallDetailModel_0 != null)
		{
			obj2 = waterTankWallDetailModel_0.CornerHaunchDiameter;
			if (obj2 != null)
			{
				goto IL_12b5;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "D12";
		goto IL_12b5;
		IL_12b5:
		double double_20 = Math.Max(0.012, BWjCukxo3TO((string)obj2) * 0.5);
		double num97 = waterTankWallItem_0.BaseZ + 50.0.UkxndTOb2wG();
		double num98 = waterTankWallItem_0.TopZ - 50.0.UkxndTOb2wG() - num97;
		if (num98 > 0.5)
		{
			int num99 = Math.Max(2, (int)Math.Floor(num98 / num96) + 1);
			double num100 = num98 / (double)(num99 - 1);
			XYZ xyz_5 = XYZ.Zero;
			if (ilist_0 != null && ilist_0.Any())
			{
				double num101 = ilist_0.Min((WaterTankWallItem w) => Math.Min(w.StartPoint.X, w.EndPoint.X));
				double num102 = ilist_0.Max((WaterTankWallItem w) => Math.Max(w.StartPoint.X, w.EndPoint.X));
				double num103 = ilist_0.Min((WaterTankWallItem w) => Math.Min(w.StartPoint.Y, w.EndPoint.Y));
				double num104 = ilist_0.Max((WaterTankWallItem w) => Math.Max(w.StartPoint.Y, w.EndPoint.Y));
				xyz_5 = new XYZ((num101 + num102) * 0.5, (num103 + num104) * 0.5, 0.0);
			}
			foreach (WaterTankIntersectionNode cornerNode in waterTankWallItem_0.CornerNodes)
			{
				if (!cornerNode.IsEnabled || cornerNode.IntersectionPoint == null)
				{
					continue;
				}
				foreach (WaterTankHaunchCorner item3 in WaterTankHaunchCalculator.XuBCuZ7s6aT(cornerNode, ilist_0, double_16, double_17, double_18, double_19, xyz_5))
				{
					for (int num105 = 0; num105 < num99; num105++)
					{
						double num106 = num97 + (double)num105 * num100;
						Point3D point3D_14;
						Point3D point3D8;
						Point3D point3D9;
						Point3D point3D_15;
						if (xyz_4 == null)
						{
							XYZ xYZ3 = (waterTankWallItem_0.StartPoint + waterTankWallItem_0.EndPoint) * 0.5;
							XYZ source2 = (waterTankWallItem_0.EndPoint - waterTankWallItem_0.StartPoint).Normalize();
							XYZ source3 = XYZ.BasisZ.CrossProduct(source2).Normalize();
							double z = 0.0 - num5 + 50.0.UkxndTOb2wG() + (double)num105 * num100;
							XYZ xYZ4 = item3.PtA_Ext - xYZ3;
							XYZ xYZ5 = item3.PtA - xYZ3;
							XYZ xYZ6 = item3.PtB - xYZ3;
							XYZ xYZ7 = item3.PtB_Ext - xYZ3;
							point3D_14 = new Point3D(xYZ4.DotProduct(source2), xYZ4.DotProduct(source3), z);
							point3D8 = new Point3D(xYZ5.DotProduct(source2), xYZ5.DotProduct(source3), z);
							point3D9 = new Point3D(xYZ6.DotProduct(source2), xYZ6.DotProduct(source3), z);
							point3D_15 = new Point3D(xYZ7.DotProduct(source2), xYZ7.DotProduct(source3), z);
						}
						else
						{
							double z2 = num106 - xyz_4.Z;
							point3D_14 = new Point3D(item3.PtA_Ext.X - xyz_4.X, item3.PtA_Ext.Y - xyz_4.Y, z2);
							point3D8 = new Point3D(item3.PtA.X - xyz_4.X, item3.PtA.Y - xyz_4.Y, z2);
							point3D9 = new Point3D(item3.PtB.X - xyz_4.X, item3.PtB.Y - xyz_4.Y, z2);
							point3D_15 = new Point3D(item3.PtB_Ext.X - xyz_4.X, item3.PtB_Ext.Y - xyz_4.Y, z2);
						}
						FVyCuoXy90c(meshGeometry3D4, point3D_14, point3D8, double_20);
						FVyCuoXy90c(meshGeometry3D4, point3D8, point3D9, double_20);
						FVyCuoXy90c(meshGeometry3D4, point3D9, point3D_15, double_20);
					}
				}
			}
		}
		goto IL_0168;
		IL_0168:
		if (meshGeometry3D.Positions.Count > 0)
		{
			DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 68, 68)));
			((Freezable)diffuseMaterial).Freeze();
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			DiffuseMaterial diffuseMaterial2 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 158, 11)));
			((Freezable)diffuseMaterial2).Freeze();
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, diffuseMaterial2));
		}
		if (meshGeometry3D3.Positions.Count > 0)
		{
			DiffuseMaterial diffuseMaterial3 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 70, 239)));
			((Freezable)diffuseMaterial3).Freeze();
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D3, diffuseMaterial3));
		}
		if (meshGeometry3D4.Positions.Count > 0)
		{
			DiffuseMaterial diffuseMaterial4 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(6, 182, 212)));
			((Freezable)diffuseMaterial4).Freeze();
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D4, diffuseMaterial4));
		}
		return model3DGroup;
		Point3D DJCCuANS41V(double num107, double num108, double num109)
		{
			XYZ xYZ8 = rK6RmMLe5Z7 + OTjRm9pKtvQ * num107 + elqRmxBpxFW * num108 + TRMRmml31ZQ * num109;
			return new Point3D(xYZ8.X, xYZ8.Y, xYZ8.Z);
		}
	}

	private static void fB9CuEfxP1l(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2)
	{
		int count = meshGeometry3D_0.Positions.Count;
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5;
		Point3D[] array = new Point3D[8]
		{
			aS4CuF1Glsr(0.0 - num, 0.0 - num2, 0.0 - num3),
			aS4CuF1Glsr(num, 0.0 - num2, 0.0 - num3),
			aS4CuF1Glsr(num, num2, 0.0 - num3),
			aS4CuF1Glsr(0.0 - num, num2, 0.0 - num3),
			aS4CuF1Glsr(0.0 - num, 0.0 - num2, num3),
			aS4CuF1Glsr(num, 0.0 - num2, num3),
			aS4CuF1Glsr(num, num2, num3),
			aS4CuF1Glsr(0.0 - num, num2, num3)
		};
		foreach (Point3D value in array)
		{
			meshGeometry3D_0.Positions.Add(value);
		}
		int[] array2 = new int[36]
		{
			count,
			count + 2,
			count + 1,
			count,
			count + 3,
			count + 2,
			count + 4,
			count + 5,
			count + 6,
			count + 4,
			count + 6,
			count + 7,
			count,
			count + 1,
			count + 5,
			count,
			count + 5,
			count + 4,
			count + 2,
			count + 3,
			count + 7,
			count + 2,
			count + 7,
			count + 6,
			count + 3,
			count,
			count + 4,
			count + 3,
			count + 4,
			count + 7,
			count + 1,
			count + 2,
			count + 6,
			count + 1,
			count + 6,
			count + 5
		};
		foreach (int value2 in array2)
		{
			meshGeometry3D_0.TriangleIndices.Add(value2);
		}
		Point3D aS4CuF1Glsr(double num4, double num5, double num6)
		{
			XYZ xYZ = xyz_0 + xyz_1 * num4 + xyz_2 * num5 + xyz_3 * num6;
			return new Point3D(xYZ.X, xYZ.Y, xYZ.Z);
		}
	}

	private static void ai1Cu4uubRU(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2, double double_3)
	{
		double num = double_0 * 0.5;
		double num2 = double_1 * 0.5;
		double num3 = double_2 * 0.5;
		Point3D[] array = new Point3D[8]
		{
			PmiCuYcG6y7(0.0 - num, 0.0 - num2, 0.0 - num3),
			PmiCuYcG6y7(num, 0.0 - num2, 0.0 - num3),
			PmiCuYcG6y7(num, num2, 0.0 - num3),
			PmiCuYcG6y7(0.0 - num, num2, 0.0 - num3),
			PmiCuYcG6y7(0.0 - num, 0.0 - num2, num3),
			PmiCuYcG6y7(num, 0.0 - num2, num3),
			PmiCuYcG6y7(num, num2, num3),
			PmiCuYcG6y7(0.0 - num, num2, num3)
		};
		int[,] array2 = new int[12, 2]
		{
			{ 0, 1 },
			{ 1, 2 },
			{ 2, 3 },
			{ 3, 0 },
			{ 4, 5 },
			{ 5, 6 },
			{ 6, 7 },
			{ 7, 4 },
			{ 0, 4 },
			{ 1, 5 },
			{ 2, 6 },
			{ 3, 7 }
		};
		for (int i = 0; i < 12; i++)
		{
			FVyCuoXy90c(meshGeometry3D_0, array[array2[i, 0]], array[array2[i, 1]], double_3);
		}
		Point3D PmiCuYcG6y7(double num4, double num5, double num6)
		{
			XYZ xYZ = xyz_0 + xyz_1 * num4 + xyz_2 * num5 + xyz_3 * num6;
			return new Point3D(xYZ.X, xYZ.Y, xYZ.Z);
		}
	}

	public static void FVyCuoXy90c(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0, int int_0 = 6)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.85) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int count = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < int_0; i++)
			{
				double num = Math.PI * 2.0 * (double)i / (double)int_0;
				double num2 = Math.Cos(num) * double_0;
				double num3 = Math.Sin(num) * double_0;
				Vector3D vector3D3 = vector3D * num2 + vector3D2 * num3;
				meshGeometry3D_0.Positions.Add(point3D_0 + vector3D3);
				meshGeometry3D_0.Positions.Add(point3D_1 + vector3D3);
			}
			for (int j = 0; j < int_0; j++)
			{
				int num4 = (j + 1) % int_0;
				int value = count + j * 2;
				int value2 = count + j * 2 + 1;
				int value3 = count + num4 * 2;
				int value4 = count + num4 * 2 + 1;
				meshGeometry3D_0.TriangleIndices.Add(value);
				meshGeometry3D_0.TriangleIndices.Add(value2);
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value2);
				meshGeometry3D_0.TriangleIndices.Add(value4);
			}
		}
	}

	private static double BWjCukxo3TO(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0.0328;
		}
		if (double.TryParse(new string(string_0.Where(char.IsDigit).ToArray()), out var result))
		{
			return result.UkxndTOb2wG();
		}
		return 0.0328;
	}

	internal static bool W1VakOwYhGhOHMbGVnyn()
	{
		return Sm9ZFiwYG6T2b36eU6HD == null;
	}
}
