using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

internal static class Column3DPreviewBuilder
{
	internal static object Nq2koIwkktthloKX7D0f;

	public static Model3DGroup OynCrQdHnWg(ColumnGroupModel columnGroupModel_0, double double_0, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true, bool bool_5 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (columnGroupModel_0 == null || columnGroupModel_0.Stories == null || !columnGroupModel_0.Stories.Any())
		{
			return model3DGroup;
		}
		List<ColumnStoryModel> list = columnGroupModel_0.Stories.OrderBy((ColumnStoryModel s) => s.Index).ToList();
		XYZ xyz_ = rt7Cr6b93JS(list[0]);
		if (bool_2 | bool_3 | bool_4 | bool_5)
		{
			Model3DGroup model3DGroup2 = UvuCrrNWWFH(columnGroupModel_0, list, xyz_, bool_2, bool_3, bool_4, bool_5);
			if (model3DGroup2 != null)
			{
				model3DGroup.Children.Add(model3DGroup2);
			}
		}
		if (bool_0)
		{
			Model3DGroup model3DGroup3 = rlkCrIUZUKO(columnGroupModel_0, list, xyz_, double_0);
			if (model3DGroup3 != null)
			{
				model3DGroup.Children.Add(model3DGroup3);
			}
		}
		if (bool_1)
		{
			Model3DGroup model3DGroup4 = n8jCryaLXSx(columnGroupModel_0, list, xyz_);
			if (model3DGroup4 != null)
			{
				model3DGroup.Children.Add(model3DGroup4);
			}
		}
		return model3DGroup;
	}

	private static XYZ rt7Cr6b93JS(ColumnStoryModel columnStoryModel_0)
	{
		if (columnStoryModel_0 == null || columnStoryModel_0.BasePoint == null)
		{
			return XYZ.Zero;
		}
		return new XYZ(columnStoryModel_0.BasePoint.X, columnStoryModel_0.BasePoint.Y, 0.0);
	}

	private static Model3DGroup UvuCrrNWWFH(ColumnGroupModel columnGroupModel_0, List<ColumnStoryModel> list_0, XYZ xyz_0, bool bool_0, bool bool_1, bool bool_2, bool bool_3)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		double num = ((columnGroupModel_0.Cover <= 0.0) ? 25.0 : columnGroupModel_0.Cover) / 304.8;
		double num2 = ((columnGroupModel_0.FoundationHeight <= 0.0) ? 1000.0 : columnGroupModel_0.FoundationHeight) / 304.8;
		double num3 = ((columnGroupModel_0.DowelHorizontalBend <= 0.0) ? 300.0 : columnGroupModel_0.DowelHorizontalBend) / 304.8;
		double num4 = ((columnGroupModel_0.TopAnchorLength <= 0.0) ? 300.0 : columnGroupModel_0.TopAnchorLength) / 304.8;
		double num5;
		if (columnGroupModel_0.UseSpliceGapAuto)
		{
			num5 = 250.0 / 381.0;
		}
		else
		{
			num5 = ((columnGroupModel_0.SpliceGap <= 0.0) ? (125.0 / 381.0) : (columnGroupModel_0.SpliceGap / 304.8));
		}
		double num6 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			ColumnStoryModel SYuRiABX1Yx = list_0[i];
			bool flag = i == 0;
			bool flag2 = i == list_0.Count - 1;
			double angle = 0.0;
			if (SYuRiABX1Yx.ColumnElement?.Location is LocationPoint locationPoint)
			{
				angle = locationPoint.Rotation;
			}
			Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.CreateRotation(XYZ.BasisZ, angle);
			XYZ xYZ = transform.OfVector(XYZ.BasisX);
			XYZ xYZ2 = transform.OfVector(XYZ.BasisY);
			double x = ((SYuRiABX1Yx.BasePoint != null && xyz_0 != null) ? (SYuRiABX1Yx.BasePoint.X - xyz_0.X) : 0.0);
			double y = ((SYuRiABX1Yx.BasePoint != null && xyz_0 != null) ? (SYuRiABX1Yx.BasePoint.Y - xyz_0.Y) : 0.0);
			XYZ xYZ3 = new XYZ(x, y, num6);
			double num7 = num6;
			double num8 = ((SYuRiABX1Yx.Height <= 0.0) ? 11.811023622047244 : (SYuRiABX1Yx.Height / 304.8));
			double num9 = num7 + num8;
			num6 = num9;
			ColumnMainRebarItem columnMainRebarItem2 = columnGroupModel_0.MainRebarList.FirstOrDefault((ColumnMainRebarItem m) => m.StoryIndex == SYuRiABX1Yx.Index) ?? ((columnGroupModel_0.MainRebarList.Count <= i) ? null : columnGroupModel_0.MainRebarList[i]);
			ColumnStirrupItem columnStirrupItem2 = columnGroupModel_0.StirrupList.FirstOrDefault((ColumnStirrupItem s) => s.StoryIndex == SYuRiABX1Yx.Index) ?? ((columnGroupModel_0.StirrupList.Count <= i) ? null : columnGroupModel_0.StirrupList[i]);
			ColumnStructuralStirrupItem columnStructuralStirrupItem = columnGroupModel_0.StructuralStirrupList.FirstOrDefault((ColumnStructuralStirrupItem s) => s.StoryIndex == SYuRiABX1Yx.Index) ?? ((columnGroupModel_0.StructuralStirrupList.Count <= i) ? null : columnGroupModel_0.StructuralStirrupList[i]);
			if (columnMainRebarItem2 == null)
			{
				continue;
			}
			double num10 = ((columnStirrupItem2 == null) ? 8.0 : G0TCrqgmqlN(columnStirrupItem2.Diameter, 8.0)) / 304.8;
			double val = G0TCrqgmqlN(columnMainRebarItem2.EffectiveCornerDia);
			double val2 = G0TCrqgmqlN(columnMainRebarItem2.EffectiveSideBDia);
			double val3 = G0TCrqgmqlN(columnMainRebarItem2.EffectiveSideHDia);
			double num11 = Math.Max(val, Math.Max(val2, val3)) / 304.8;
			double double_ = num + num10 + num11 / 2.0;
			List<XYZ> list = lEXCr7dov0A(SYuRiABX1Yx, columnMainRebarItem2, double_);
			int count = list.Count;
			int num12 = ((!SYuRiABX1Yx.IsRotatedRelative) ? columnMainRebarItem2.QuantityB : columnMainRebarItem2.QuantityH);
			int num13 = ((!SYuRiABX1Yx.IsRotatedRelative) ? columnMainRebarItem2.QuantityH : columnMainRebarItem2.QuantityB);
			if (num12 < 2)
			{
				num12 = 2;
			}
			if (num13 < 2)
			{
				num13 = 2;
			}
			for (int num14 = 0; num14 < count; num14++)
			{
				XYZ xYZ4 = list[num14];
				double num15 = O2fCrO31eLg(num14, num12, num13, columnMainRebarItem2) / 304.8;
				double double_2 = Math.Max(0.015, num15 * 0.5);
				XYZ xYZ5 = xYZ3 + xYZ * xYZ4.X + xYZ2 * xYZ4.Y;
				double num16 = columnGroupModel_0.LapLengthMultiplier * num15;
				bool flag3 = columnGroupModel_0.EnableSoleSplicing && num14 % 2 == 1;
				double num17 = num7;
				double num18 = num9;
				if (!flag)
				{
					if (columnGroupModel_0.EnableSoleSplicing & flag3)
					{
						num17 = num7 + num16 + num5;
					}
				}
				else if (!columnGroupModel_0.SeparateFoundationDowels)
				{
					double num19 = num7 - num2 + num;
					num17 = num19;
					if (bool_1 | bool_0)
					{
						XYZ xYZ6 = NUHCr2aWMEf(columnGroupModel_0, num14, xYZ4, xYZ, xYZ2);
						LXiCr1LmUT0(point3D_0: new Point3D(xYZ5.X, xYZ5.Y, num19), point3D_1: new Point3D(xYZ5.X + xYZ6.X * num3, xYZ5.Y + xYZ6.Y * num3, num19), meshGeometry3D_0: (!bool_1) ? meshGeometry3D : meshGeometry3D2, double_0: double_2);
					}
				}
				else
				{
					num17 = (flag3 ? (num7 + num16 + num5) : num7);
					if (bool_1)
					{
						double z = num7 - num2 + num;
						double z2 = num7 + num16;
						if (flag3)
						{
							z2 = num7 + 2.0 * num16 + num5;
						}
						Point3D point3D_ = new Point3D(xYZ5.X, xYZ5.Y, z);
						Point3D point3D_2 = new Point3D(xYZ5.X, xYZ5.Y, z2);
						LXiCr1LmUT0(meshGeometry3D2, point3D_, point3D_2, double_2);
						XYZ xYZ7 = NUHCr2aWMEf(columnGroupModel_0, num14, xYZ4, xYZ, xYZ2);
						Point3D point3D_3 = new Point3D(xYZ5.X + xYZ7.X * num3, xYZ5.Y + xYZ7.Y * num3, z);
						LXiCr1LmUT0(meshGeometry3D2, point3D_, point3D_3, double_2);
					}
				}
				if (flag2)
				{
					num18 = num9 - num;
				}
				else
				{
					num18 = ((columnGroupModel_0.EnableSoleSplicing & flag3) ? (num9 + 2.0 * num16 + num5) : (num9 + num16));
				}
				if (bool_0 && num18 > num17)
				{
					Point3D point3D_4 = new Point3D(xYZ5.X, xYZ5.Y, num17);
					Point3D point3D = new Point3D(xYZ5.X, xYZ5.Y, num18);
					LXiCr1LmUT0(meshGeometry3D, point3D_4, point3D, double_2);
					if (flag2 && num4 > 0.0)
					{
						XYZ xYZ8 = xYZ3 - xYZ5;
						xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, 0.0);
						XYZ xYZ9 = ((xYZ8.GetLength() <= 0.001) ? (-xYZ) : xYZ8.Normalize());
						Point3D point3D_5 = new Point3D(xYZ5.X + xYZ9.X * num4, xYZ5.Y + xYZ9.Y * num4, num18);
						LXiCr1LmUT0(meshGeometry3D, point3D, point3D_5, double_2);
					}
				}
			}
			if (bool_2 && columnStirrupItem2 != null)
			{
				double double_3 = Math.Max(0.01, num10 * 0.5);
				double num20 = SYuRiABX1Yx.SectionB / 304.8;
				double num21 = SYuRiABX1Yx.SectionH / 304.8;
				double num22 = num20 * 0.5 - num - num10 * 0.5;
				double num23 = num21 * 0.5 - num - num10 * 0.5;
				if (num22 > 0.01 && num23 > 0.01)
				{
					XYZ xyz_1 = new XYZ(0.0 - num22, num23, 0.0);
					XYZ xyz_2 = new XYZ(num22, num23, 0.0);
					XYZ xyz_3 = new XYZ(num22, 0.0 - num23, 0.0);
					XYZ xyz_4 = new XYZ(0.0 - num22, 0.0 - num23, 0.0);
					double num24 = ((columnGroupModel_0.StirrupOffset <= 0.0) ? 50.0 : columnGroupModel_0.StirrupOffset) / 304.8;
					double num25 = num7 + num24;
					double num26 = ((SYuRiABX1Yx.ClearHeight <= 0.0) ? num8 : (SYuRiABX1Yx.ClearHeight / 304.8));
					double num27 = num7 + num26 - num24 - num25;
					if (!(num27 <= 0.05))
					{
						foreach (double item in P3xCrXSx4Kv(columnGroupModel_0, SYuRiABX1Yx, columnStirrupItem2, columnMainRebarItem2, num25, num27))
						{
							o9dCrfhEnOD(meshGeometry3D3, xYZ3, xYZ, xYZ2, xyz_1, xyz_2, xyz_3, xyz_4, item, double_3);
						}
					}
					if (columnGroupModel_0.EnableBeamJointStirrups && SYuRiABX1Yx.BeamDepthTop > 0.0)
					{
						double num28 = SYuRiABX1Yx.BeamDepthTop / 304.8;
						double num29 = num9 - num28 + 125.0 / 762.0;
						double num30 = num9 - 125.0 / 762.0;
						double num31 = ((columnStirrupItem2.SpacingSupport <= 0.0) ? 100.0 : columnStirrupItem2.SpacingSupport) / 304.8;
						for (double num32 = num29; num32 <= num30; num32 += num31)
						{
							o9dCrfhEnOD(meshGeometry3D3, xYZ3, xYZ, xYZ2, xyz_1, xyz_2, xyz_3, xyz_4, num32, double_3);
						}
					}
					if (flag && columnGroupModel_0.EnableFoundationDowelStirrup && columnGroupModel_0.FoundationHeight > 0.0)
					{
						double num33 = num7 - num2 + num + 125.0 / 762.0;
						double num34 = num7 - num - 125.0 / 762.0;
						if (num34 > num33)
						{
							if (columnGroupModel_0.FoundationDowelStirrupMode != FoundationDowelStirrupMode.BySpacing)
							{
								int foundationDowelStirrupCount = columnGroupModel_0.FoundationDowelStirrupCount;
								if (foundationDowelStirrupCount > 0)
								{
									double num35 = (num34 - num33) / (double)(foundationDowelStirrupCount + 1);
									for (int num36 = 1; num36 <= foundationDowelStirrupCount; num36++)
									{
										double double_4 = num33 + (double)num36 * num35;
										o9dCrfhEnOD(meshGeometry3D3, xYZ3, xYZ, xYZ2, xyz_1, xyz_2, xyz_3, xyz_4, double_4, double_3);
									}
								}
							}
							else
							{
								double num37 = ((columnGroupModel_0.FoundationDowelStirrupSpacing <= 0.0) ? 150.0 : columnGroupModel_0.FoundationDowelStirrupSpacing) / 304.8;
								for (double num38 = num33; num38 <= num34; num38 += num37)
								{
									o9dCrfhEnOD(meshGeometry3D3, xYZ3, xYZ, xYZ2, xyz_1, xyz_2, xyz_3, xyz_4, num38, double_3);
								}
							}
						}
					}
				}
			}
			if (!bool_3 || columnStructuralStirrupItem == null || columnStructuralStirrupItem.DefinedPairs == null || columnStructuralStirrupItem.DefinedPairs.Count <= 0)
			{
				continue;
			}
			double num39 = G0TCrqgmqlN(columnStructuralStirrupItem.Diameter, 6.0) / 304.8;
			double num40 = Math.Max(0.008, num39 * 0.5);
			double num41 = ((columnGroupModel_0.StirrupOffset <= 0.0) ? 50.0 : columnGroupModel_0.StirrupOffset) / 304.8;
			double num42 = num7 + num41;
			double num43 = ((SYuRiABX1Yx.ClearHeight <= 0.0) ? num8 : (SYuRiABX1Yx.ClearHeight / 304.8));
			double num44 = num7 + num43 - num41 - num42;
			List<double> list2 = new List<double>();
			if (columnStirrupItem2 != null && num44 > 0.05)
			{
				list2 = P3xCrXSx4Kv(columnGroupModel_0, SYuRiABX1Yx, columnStirrupItem2, columnMainRebarItem2, num42, num44);
			}
			foreach (int[] definedPair in columnStructuralStirrupItem.DefinedPairs)
			{
				int num45 = definedPair[0];
				int num46 = definedPair[1];
				bool flag4 = definedPair.Length > 2 && definedPair[2] == 1;
				if (num45 < 0 || num45 >= list.Count || num46 < 0 || num46 >= list.Count)
				{
					continue;
				}
				XYZ xYZ10 = list[num45];
				XYZ xYZ11 = list[num46];
				if (!flag4)
				{
					XYZ xYZ12 = xYZ3 + xYZ * xYZ10.X + xYZ2 * xYZ10.Y;
					XYZ xYZ13 = xYZ3 + xYZ * xYZ11.X + xYZ2 * xYZ11.Y;
					XYZ xYZ14 = xYZ13 - xYZ12;
					XYZ xYZ15 = ((xYZ14.GetLength() <= 0.001) ? xYZ : xYZ14.Normalize());
					XYZ xYZ16 = new XYZ(0.0 - xYZ15.Y, xYZ15.X, 0.0);
					double num47 = 0.19685039370078738;
					foreach (double item2 in list2)
					{
						Point3D point3D_6 = new Point3D(xYZ12.X, xYZ12.Y, item2);
						Point3D point3D2 = new Point3D(xYZ13.X, xYZ13.Y, item2);
						LXiCr1LmUT0(meshGeometry3D4, point3D_6, point3D2, num40, 6);
						Point3D point3D_7 = new Point3D(point3D_6.X + xYZ16.X * num47, point3D_6.Y + xYZ16.Y * num47, item2);
						Point3D point3D_8 = new Point3D(point3D2.X - xYZ16.X * num47, point3D2.Y - xYZ16.Y * num47, item2);
						LXiCr1LmUT0(meshGeometry3D4, point3D_6, point3D_7, num40, 6);
						LXiCr1LmUT0(meshGeometry3D4, point3D2, point3D_8, num40, 6);
					}
					continue;
				}
				double num48 = Math.Max(Math.Abs(xYZ10.X), Math.Abs(xYZ11.X)) + num11 * 0.5 + num39 * 0.5;
				double num49 = Math.Max(Math.Abs(xYZ10.Y), Math.Abs(xYZ11.Y)) + num11 * 0.5 + num39 * 0.5;
				XYZ xyz_5 = new XYZ(0.0 - num48, num49, 0.0);
				XYZ xyz_6 = new XYZ(num48, num49, 0.0);
				XYZ xyz_7 = new XYZ(num48, 0.0 - num49, 0.0);
				XYZ xyz_8 = new XYZ(0.0 - num48, 0.0 - num49, 0.0);
				foreach (double item3 in list2)
				{
					o9dCrfhEnOD(meshGeometry3D4, xYZ3, xYZ, xYZ2, xyz_5, xyz_6, xyz_7, xyz_8, item3, num40);
				}
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material = G00Cr8fuJFO(System.Windows.Media.Color.FromRgb(56, 189, 248));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material2 = G00Cr8fuJFO(System.Windows.Media.Color.FromRgb(251, 146, 60));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, material2));
		}
		if (meshGeometry3D3.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material3 = G00Cr8fuJFO(System.Windows.Media.Color.FromRgb(74, 222, 128));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D3, material3));
		}
		if (meshGeometry3D4.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material4 = G00Cr8fuJFO(System.Windows.Media.Color.FromRgb(244, 114, 182));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D4, material4));
		}
		return model3DGroup;
	}

	private static List<double> P3xCrXSx4Kv(ColumnGroupModel columnGroupModel_0, ColumnStoryModel columnStoryModel_0, ColumnStirrupItem columnStirrupItem_0, ColumnMainRebarItem columnMainRebarItem_0, double double_0, double double_1)
	{
		List<double> list = new List<double>();
		double num = ((columnStirrupItem_0.SpacingSupport <= 0.0) ? 100.0 : columnStirrupItem_0.SpacingSupport) / 304.8;
		double num2 = ((columnStirrupItem_0.SpacingCenter <= 0.0) ? 200.0 : columnStirrupItem_0.SpacingCenter) / 304.8;
		if (columnStirrupItem_0.DistributionType != StirrupDistributionType.Uniform)
		{
			if (columnStirrupItem_0.DistributionType != StirrupDistributionType.LapZone)
			{
				if (columnStirrupItem_0.DistributionType != StirrupDistributionType.TwoZone)
				{
					double num3 = ((columnGroupModel_0.SupportZoneDivisor <= 0.0) ? 4.0 : columnGroupModel_0.SupportZoneDivisor);
					double num4 = ((columnStoryModel_0.ClearHeight <= 0.0) ? columnStoryModel_0.Height : columnStoryModel_0.ClearHeight) / num3 / 304.8;
					double num5 = double_1 - 2.0 * num4;
					if (num5 <= 0.05)
					{
						for (double num6 = double_0; num6 <= double_0 + double_1 + 0.001; num6 += num)
						{
							list.Add(num6);
						}
					}
					else
					{
						for (double num7 = double_0; num7 <= double_0 + num4 + 0.001; num7 += num)
						{
							list.Add(num7);
						}
						for (double num7 = double_0 + num4 + num2; num7 <= double_0 + num4 + num5 + 0.001; num7 += num2)
						{
							list.Add(num7);
						}
						for (double num7 = double_0 + num4 + num5 + num; num7 <= double_0 + double_1 + 0.001; num7 += num)
						{
							list.Add(num7);
						}
					}
				}
				else
				{
					double num8 = ((columnGroupModel_0.SupportZoneDivisor <= 0.0) ? 4.0 : columnGroupModel_0.SupportZoneDivisor);
					double num9 = ((columnStoryModel_0.ClearHeight <= 0.0) ? columnStoryModel_0.Height : columnStoryModel_0.ClearHeight) / num8 / 304.8;
					if (!(num9 <= double_1))
					{
						num9 = double_1;
					}
					for (double num10 = double_0; num10 <= double_0 + num9 + 0.001; num10 += num)
					{
						list.Add(num10);
					}
					for (double num10 = double_0 + num9 + num2; num10 <= double_0 + double_1 + 0.001; num10 += num2)
					{
						list.Add(num10);
					}
				}
			}
			else
			{
				double num11 = gxHCr0DaBrH(columnGroupModel_0, columnStoryModel_0, columnMainRebarItem_0) / 304.8;
				if (!(num11 <= double_1))
				{
					num11 = double_1;
				}
				for (double num12 = double_0; num12 <= double_0 + num11 + 0.001; num12 += num)
				{
					list.Add(num12);
				}
				for (double num12 = double_0 + num11 + num2; num12 <= double_0 + double_1 + 0.001; num12 += num2)
				{
					list.Add(num12);
				}
			}
		}
		else
		{
			for (double num13 = double_0; num13 <= double_0 + double_1 + 0.001; num13 += num)
			{
				list.Add(num13);
			}
		}
		return list;
	}

	private static double gxHCr0DaBrH(ColumnGroupModel columnGroupModel_0, object object_1, ColumnMainRebarItem columnMainRebarItem_0)
	{
		double num = G0TCrqgmqlN(columnMainRebarItem_0.Diameter);
		double num2 = num * columnGroupModel_0.LapLengthMultiplier;
		if (!columnGroupModel_0.EnableSoleSplicing)
		{
			return num2;
		}
		double num3 = ((!columnGroupModel_0.UseSpliceGapAuto) ? columnGroupModel_0.SpliceGap : (10.0 * num));
		return num2 + num3;
	}

	private static XYZ NUHCr2aWMEf(ColumnGroupModel columnGroupModel_0, int int_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		if (columnGroupModel_0.DowelHookAngles == null || int_0 < 0 || int_0 >= columnGroupModel_0.DowelHookAngles.Count)
		{
			XYZ xYZ = ((xyz_0.X <= 0.0) ? xyz_1 : (-xyz_1));
			if (!(Math.Abs(xyz_0.X) >= 0.001))
			{
				xYZ = ((xyz_0.Y <= 0.0) ? xyz_2 : (-xyz_2));
			}
			if (columnGroupModel_0.ReverseFoundationDowelBend)
			{
				xYZ = -xYZ;
			}
			return xYZ;
		}
		double num = columnGroupModel_0.DowelHookAngles[int_0] * Math.PI / 180.0;
		return xyz_1 * Math.Cos(num) + xyz_2 * Math.Sin(num);
	}

	private static void o9dCrfhEnOD(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, XYZ xyz_5, XYZ xyz_6, double double_0, double double_1)
	{
		Point3D point3D = new Point3D((xyz_0 + xyz_1 * xyz_3.X + xyz_2 * xyz_3.Y).X, (xyz_0 + xyz_1 * xyz_3.X + xyz_2 * xyz_3.Y).Y, double_0);
		Point3D point3D2 = new Point3D((xyz_0 + xyz_1 * xyz_4.X + xyz_2 * xyz_4.Y).X, (xyz_0 + xyz_1 * xyz_4.X + xyz_2 * xyz_4.Y).Y, double_0);
		Point3D point3D3 = new Point3D((xyz_0 + xyz_1 * xyz_5.X + xyz_2 * xyz_5.Y).X, (xyz_0 + xyz_1 * xyz_5.X + xyz_2 * xyz_5.Y).Y, double_0);
		Point3D point3D4 = new Point3D((xyz_0 + xyz_1 * xyz_6.X + xyz_2 * xyz_6.Y).X, (xyz_0 + xyz_1 * xyz_6.X + xyz_2 * xyz_6.Y).Y, double_0);
		LXiCr1LmUT0(meshGeometry3D_0, point3D, point3D2, double_1, 6);
		LXiCr1LmUT0(meshGeometry3D_0, point3D2, point3D3, double_1, 6);
		LXiCr1LmUT0(meshGeometry3D_0, point3D3, point3D4, double_1, 6);
		LXiCr1LmUT0(meshGeometry3D_0, point3D4, point3D, double_1, 6);
	}

	private static Model3DGroup rlkCrIUZUKO(ColumnGroupModel columnGroupModel_0, List<ColumnStoryModel> list_0, XYZ xyz_0, double double_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = ((columnGroupModel_0.FoundationHeight <= 0.0) ? 1000.0 : columnGroupModel_0.FoundationHeight) / 304.8;
		double num2 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			ColumnStoryModel columnStoryModel = list_0[i];
			double angle = 0.0;
			if (columnStoryModel.ColumnElement?.Location is LocationPoint locationPoint)
			{
				angle = locationPoint.Rotation;
			}
			Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.CreateRotation(XYZ.BasisZ, angle);
			XYZ xyz_1 = transform.OfVector(XYZ.BasisX);
			XYZ xyz_2 = transform.OfVector(XYZ.BasisY);
			double x = ((columnStoryModel.BasePoint != null && xyz_0 != null) ? (columnStoryModel.BasePoint.X - xyz_0.X) : 0.0);
			double y = ((columnStoryModel.BasePoint != null && xyz_0 != null) ? (columnStoryModel.BasePoint.Y - xyz_0.Y) : 0.0);
			XYZ xyz_3 = new XYZ(x, y, num2);
			double num3 = num2;
			double num4 = ((columnStoryModel.Height <= 0.0) ? 11.811023622047244 : (columnStoryModel.Height / 304.8));
			double num5 = num3 + num4;
			num2 = num5;
			double num6 = ((columnStoryModel.SectionB <= 0.0) ? 400.0 : columnStoryModel.SectionB) / 304.8 * 0.5;
			double num7 = ((columnStoryModel.SectionH <= 0.0) ? 400.0 : columnStoryModel.SectionH) / 304.8 * 0.5;
			iToCrSITEuZ(meshGeometry3D, xyz_3, xyz_1, xyz_2, num6, num7, num3, num5);
			if (i == 0 && columnGroupModel_0.FoundationHeight > 0.0)
			{
				double double_1 = num6 + 0.9842519685039369;
				double double_2 = num7 + 0.9842519685039369;
				double double_3 = num3 - num;
				iToCrSITEuZ(meshGeometry3D, xyz_3, xyz_1, xyz_2, double_1, double_2, double_3, num3);
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			byte b = (byte)Math.Max(15.0, Math.Min(220.0, double_0 * 255.0));
			System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(b, 148, 163, 184);
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)((double)(int)b * 0.5), byte.MaxValue, byte.MaxValue, byte.MaxValue)), 30.0));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup));
		}
		return model3DGroup;
	}

	private static Model3DGroup n8jCryaLXSx(ColumnGroupModel columnGroupModel_0, List<ColumnStoryModel> list_0, XYZ xyz_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = 0.012;
		double num2 = ((columnGroupModel_0.FoundationHeight <= 0.0) ? 1000.0 : columnGroupModel_0.FoundationHeight) / 304.8;
		double num3 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			ColumnStoryModel columnStoryModel = list_0[i];
			double angle = 0.0;
			if (columnStoryModel.ColumnElement?.Location is LocationPoint locationPoint)
			{
				angle = locationPoint.Rotation;
			}
			Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.CreateRotation(XYZ.BasisZ, angle);
			XYZ xYZ = transform.OfVector(XYZ.BasisX);
			XYZ xYZ2 = transform.OfVector(XYZ.BasisY);
			double x = ((columnStoryModel.BasePoint != null && xyz_0 != null) ? (columnStoryModel.BasePoint.X - xyz_0.X) : 0.0);
			double y = ((columnStoryModel.BasePoint != null && xyz_0 != null) ? (columnStoryModel.BasePoint.Y - xyz_0.Y) : 0.0);
			XYZ xYZ3 = new XYZ(x, y, num3);
			double num4 = num3;
			double num5 = ((columnStoryModel.Height <= 0.0) ? 11.811023622047244 : (columnStoryModel.Height / 304.8));
			double num6 = num4 + num5;
			num3 = num6;
			double num7 = ((columnStoryModel.SectionB <= 0.0) ? 400.0 : columnStoryModel.SectionB) / 304.8 * 0.5;
			double num8 = ((columnStoryModel.SectionH <= 0.0) ? 400.0 : columnStoryModel.SectionH) / 304.8 * 0.5;
			q5BCrWPoLP9(meshGeometry3D, xYZ3, xYZ, xYZ2, num7, num8, num4, num6, num);
			if (!(columnStoryModel.BeamDepthTop <= 0.0))
			{
				double num9 = columnStoryModel.BeamDepthTop / 304.8;
				double z = num6 - num9;
				XYZ xYZ4 = xYZ3 - xYZ * num7 + xYZ2 * num8;
				XYZ xYZ5 = xYZ3 + xYZ * num7 + xYZ2 * num8;
				XYZ xYZ6 = xYZ3 + xYZ * num7 - xYZ2 * num8;
				XYZ xYZ7 = xYZ3 - xYZ * num7 - xYZ2 * num8;
				Point3D point3D = new Point3D(xYZ4.X, xYZ4.Y, z);
				Point3D point3D2 = new Point3D(xYZ5.X, xYZ5.Y, z);
				Point3D point3D3 = new Point3D(xYZ6.X, xYZ6.Y, z);
				Point3D point3D4 = new Point3D(xYZ7.X, xYZ7.Y, z);
				LXiCr1LmUT0(meshGeometry3D, point3D, point3D2, num, 4);
				LXiCr1LmUT0(meshGeometry3D, point3D2, point3D3, num, 4);
				LXiCr1LmUT0(meshGeometry3D, point3D3, point3D4, num, 4);
				LXiCr1LmUT0(meshGeometry3D, point3D4, point3D, num, 4);
			}
			if (i == 0 && columnGroupModel_0.FoundationHeight > 0.0)
			{
				double double_ = num7 + 0.9842519685039369;
				double double_2 = num8 + 0.9842519685039369;
				double double_3 = num4 - num2;
				q5BCrWPoLP9(meshGeometry3D, xYZ3, xYZ, xYZ2, double_, double_2, double_3, num4, num);
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material = G00Cr8fuJFO(System.Windows.Media.Color.FromRgb(203, 213, 225));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		}
		return model3DGroup;
	}

	private static void iToCrSITEuZ(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3)
	{
		XYZ xYZ = xyz_0 - xyz_1 * double_0 - xyz_2 * double_1;
		XYZ xYZ2 = xyz_0 + xyz_1 * double_0 - xyz_2 * double_1;
		XYZ xYZ3 = xyz_0 + xyz_1 * double_0 + xyz_2 * double_1;
		XYZ xYZ4 = xyz_0 - xyz_1 * double_0 + xyz_2 * double_1;
		Point3D point3D_ = new Point3D(xYZ.X, xYZ.Y, double_2);
		Point3D point3D_2 = new Point3D(xYZ2.X, xYZ2.Y, double_2);
		Point3D point3D_3 = new Point3D(xYZ3.X, xYZ3.Y, double_2);
		Point3D point3D_4 = new Point3D(xYZ4.X, xYZ4.Y, double_2);
		Point3D point3D_5 = new Point3D(xYZ.X, xYZ.Y, double_3);
		Point3D point3D_6 = new Point3D(xYZ2.X, xYZ2.Y, double_3);
		Point3D point3D_7 = new Point3D(xYZ3.X, xYZ3.Y, double_3);
		Point3D point3D_8 = new Point3D(xYZ4.X, xYZ4.Y, double_3);
		DN0Cr5F63yV(meshGeometry3D_0, point3D_, point3D_2, point3D_3, point3D_4, point3D_5, point3D_6, point3D_7, point3D_8);
	}

	private static void q5BCrWPoLP9(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		XYZ xYZ = xyz_0 - xyz_1 * double_0 - xyz_2 * double_1;
		XYZ xYZ2 = xyz_0 + xyz_1 * double_0 - xyz_2 * double_1;
		XYZ xYZ3 = xyz_0 + xyz_1 * double_0 + xyz_2 * double_1;
		XYZ xYZ4 = xyz_0 - xyz_1 * double_0 + xyz_2 * double_1;
		Point3D point3D = new Point3D(xYZ.X, xYZ.Y, double_2);
		Point3D point3D2 = new Point3D(xYZ2.X, xYZ2.Y, double_2);
		Point3D point3D3 = new Point3D(xYZ3.X, xYZ3.Y, double_2);
		Point3D point3D4 = new Point3D(xYZ4.X, xYZ4.Y, double_2);
		Point3D point3D5 = new Point3D(xYZ.X, xYZ.Y, double_3);
		Point3D point3D6 = new Point3D(xYZ2.X, xYZ2.Y, double_3);
		Point3D point3D7 = new Point3D(xYZ3.X, xYZ3.Y, double_3);
		Point3D point3D8 = new Point3D(xYZ4.X, xYZ4.Y, double_3);
		LXiCr1LmUT0(meshGeometry3D_0, point3D, point3D5, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D2, point3D6, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D3, point3D7, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D4, point3D8, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D, point3D2, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D2, point3D3, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D3, point3D4, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D4, point3D, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D5, point3D6, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D6, point3D7, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D7, point3D8, double_4, 4);
		LXiCr1LmUT0(meshGeometry3D_0, point3D8, point3D5, double_4, 4);
	}

	private static System.Windows.Media.Media3D.Material G00Cr8fuJFO(System.Windows.Media.Color color_0)
	{
		return new MaterialGroup
		{
			Children = 
			{
				(System.Windows.Media.Media3D.Material)new DiffuseMaterial(new SolidColorBrush(color_0)),
				(System.Windows.Media.Media3D.Material)new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 40.0)
			}
		};
	}

	private static void DN0Cr5F63yV(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3, Point3D point3D_4, Point3D point3D_5, Point3D point3D_6, Point3D point3D_7)
	{
		oUbCrunXj65(meshGeometry3D_0, point3D_3, point3D_2, point3D_1, point3D_0);
		oUbCrunXj65(meshGeometry3D_0, point3D_4, point3D_5, point3D_6, point3D_7);
		oUbCrunXj65(meshGeometry3D_0, point3D_0, point3D_1, point3D_5, point3D_4);
		oUbCrunXj65(meshGeometry3D_0, point3D_1, point3D_2, point3D_6, point3D_5);
		oUbCrunXj65(meshGeometry3D_0, point3D_2, point3D_3, point3D_7, point3D_6);
		oUbCrunXj65(meshGeometry3D_0, point3D_3, point3D_0, point3D_4, point3D_7);
	}

	private static void oUbCrunXj65(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3)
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
	}

	private static void LXiCr1LmUT0(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0, int int_0 = 8)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int count = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < int_0; i++)
			{
				double num = Math.PI * 2.0 * (double)i / (double)int_0;
				Vector3D vector3D3 = vector3D * Math.Cos(num) + vector3D2 * Math.Sin(num);
				Point3D value = point3D_0 + vector3D3 * double_0;
				Point3D value2 = point3D_1 + vector3D3 * double_0;
				meshGeometry3D_0.Positions.Add(value);
				meshGeometry3D_0.Positions.Add(value2);
			}
			for (int j = 0; j < int_0; j++)
			{
				int num2 = (j + 1) % int_0;
				int value3 = count + j * 2;
				int value4 = count + j * 2 + 1;
				int value5 = count + num2 * 2 + 1;
				int value6 = count + num2 * 2;
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value4);
				meshGeometry3D_0.TriangleIndices.Add(value5);
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value5);
				meshGeometry3D_0.TriangleIndices.Add(value6);
			}
		}
	}

	private static List<XYZ> lEXCr7dov0A(ColumnStoryModel columnStoryModel_0, ColumnMainRebarItem columnMainRebarItem_0, double double_0)
	{
		double num = ((!columnStoryModel_0.IsRotatedRelative) ? columnStoryModel_0.SectionB : columnStoryModel_0.SectionH) / 304.8;
		double num2 = ((!columnStoryModel_0.IsRotatedRelative) ? columnStoryModel_0.SectionH : columnStoryModel_0.SectionB) / 304.8;
		int num3 = ((!columnStoryModel_0.IsRotatedRelative) ? columnMainRebarItem_0.QuantityB : columnMainRebarItem_0.QuantityH);
		int num4 = ((!columnStoryModel_0.IsRotatedRelative) ? columnMainRebarItem_0.QuantityH : columnMainRebarItem_0.QuantityB);
		if (num3 < 2)
		{
			num3 = 2;
		}
		if (num4 < 2)
		{
			num4 = 2;
		}
		if (columnStoryModel_0.SectionB >= 150.0)
		{
			double num5 = num - 2.0 * double_0;
			double num6 = num2 - 2.0 * double_0;
			List<XYZ> list = new List<XYZ>();
			double num7 = ((num3 <= 1) ? 0.0 : (num5 / (double)(num3 - 1)));
			double num8 = (0.0 - num5) / 2.0;
			double num9 = num6 / 2.0;
			for (int i = 0; i < num3; i++)
			{
				list.Add(new XYZ(num8 + (double)i * num7, num9, 0.0));
				list.Add(new XYZ(num8 + (double)i * num7, 0.0 - num9, 0.0));
			}
			if (num4 > 2)
			{
				double num10 = num6 / (double)(num4 - 1);
				for (int j = 1; j < num4 - 1; j++)
				{
					list.Add(new XYZ(num8, num9 - (double)j * num10, 0.0));
					list.Add(new XYZ(0.0 - num8, num9 - (double)j * num10, 0.0));
				}
			}
			return list;
		}
		double num11 = num2 - 2.0 * double_0;
		List<XYZ> list2 = new List<XYZ>();
		double num12 = ((num4 <= 1) ? 0.0 : (num11 / (double)(num4 - 1)));
		double num13 = num11 / 2.0;
		for (int k = 0; k < num4; k++)
		{
			list2.Add(new XYZ(0.0, num13 - (double)k * num12, 0.0));
		}
		return list2;
	}

	private static double O2fCrO31eLg(int int_0, int int_1, int int_2, ColumnMainRebarItem columnMainRebarItem_0)
	{
		if (int_0 != 0 && int_0 != 1 && int_0 != (int_1 - 1) * 2 && int_0 != (int_1 - 1) * 2 + 1)
		{
			if (int_0 >= 2 * int_1)
			{
				return G0TCrqgmqlN(columnMainRebarItem_0.EffectiveSideHDia);
			}
			return G0TCrqgmqlN(columnMainRebarItem_0.EffectiveSideBDia);
		}
		return G0TCrqgmqlN(columnMainRebarItem_0.EffectiveCornerDia);
	}

	private static double G0TCrqgmqlN(string string_0, double double_0 = 20.0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!double.TryParse(string_0.Replace("D", "").Replace("d", "").Replace("Φ", "")
				.Replace("phi", "")
				.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				return double_0;
			}
			return result;
		}
		return double_0;
	}

	internal static bool LmkcfswkAnbKKliypQKK()
	{
		return Nq2koIwkktthloKX7D0f == null;
	}
}
