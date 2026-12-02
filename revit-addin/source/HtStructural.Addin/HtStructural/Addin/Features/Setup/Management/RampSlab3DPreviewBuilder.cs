using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public static class RampSlab3DPreviewBuilder
{
	internal static object mETMDBQiNcBVhasmkBYP;

	public static Model3DGroup KMqiY7NwSeP(RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, double double_0, XYZ xyz_0, double double_1, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true, bool bool_5 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (list_0 == null || list_0.Count < 2)
		{
			return model3DGroup;
		}
		XYZ xyz_1 = (list_0.First() + list_0.Last()) * 0.5;
		Model3DGroup model3DGroup2 = BLaiYgFWw3N(rampSlabDetailingModel_0, list_0, double_0, xyz_0, xyz_1, bool_0, bool_1, bool_2, bool_3);
		if (model3DGroup2 != null)
		{
			model3DGroup.Children.Add(model3DGroup2);
		}
		if (bool_5)
		{
			GeometryModel3D geometryModel3D = K7EiYO6sWL4(rampSlabDetailingModel_0, list_0, double_0, xyz_0, xyz_1, (rampSlabDetailingModel_0.CurrentSlab?.Thickness ?? 200.0).UkxndTOb2wG());
			if (geometryModel3D != null)
			{
				model3DGroup.Children.Add(geometryModel3D);
			}
		}
		if (bool_4)
		{
			GeometryModel3D geometryModel3D2 = NeyiYq1l1XF(rampSlabDetailingModel_0, list_0, double_0, xyz_0, double_1, xyz_1);
			if (geometryModel3D2 != null)
			{
				model3DGroup.Children.Add(geometryModel3D2);
			}
		}
		return model3DGroup;
	}

	private static GeometryModel3D K7EiYO6sWL4(RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, double double_0, XYZ xyz_0, XYZ xyz_1, double double_1)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_0 * 0.5;
		double double_2 = 0.014;
		int num2 = list_0.Count - 1;
		RampSlabInfo rampSlabInfo = rampSlabDetailingModel_0?.CurrentSlab;
		double num3 = ((rampSlabInfo != null && !(rampSlabInfo.TopBeamWidth <= 0.0)) ? rampSlabInfo.TopBeamWidth : 300.0).UkxndTOb2wG();
		double num4 = ((rampSlabInfo != null && !(rampSlabInfo.TopBeamHeight <= 0.0)) ? rampSlabInfo.TopBeamHeight : 600.0).UkxndTOb2wG();
		double num5 = ((rampSlabInfo != null && !(rampSlabInfo.BotFootingWidth <= 0.0)) ? rampSlabInfo.BotFootingWidth : 400.0).UkxndTOb2wG();
		double num6 = ((rampSlabInfo != null && !(rampSlabInfo.BotFootingHeight <= 0.0)) ? rampSlabInfo.BotFootingHeight : 500.0).UkxndTOb2wG();
		double num7 = ((rampSlabInfo != null && !(rampSlabInfo.LeftBeamWidth <= 0.0)) ? rampSlabInfo.LeftBeamWidth : 300.0).UkxndTOb2wG();
		double num8 = ((rampSlabInfo != null && !(rampSlabInfo.LeftBeamHeight <= 0.0)) ? rampSlabInfo.LeftBeamHeight : 500.0).UkxndTOb2wG();
		double num9 = ((rampSlabInfo != null && !(rampSlabInfo.RightBeamWidth <= 0.0)) ? rampSlabInfo.RightBeamWidth : 300.0).UkxndTOb2wG();
		double num10 = ((rampSlabInfo != null && !(rampSlabInfo.RightBeamHeight <= 0.0)) ? rampSlabInfo.RightBeamHeight : 500.0).UkxndTOb2wG();
		List<XYZ> list = new List<XYZ>();
		List<XYZ> list2 = new List<XYZ>();
		for (int i = 0; i < num2; i++)
		{
			XYZ xYZ = list_0[i];
			XYZ xYZ2 = list_0[i + 1];
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = XYZ.BasisZ.CrossProduct(xYZ3).CrossProduct(xYZ3).Normalize();
			if (!(xYZ4.Z <= 0.0))
			{
				xYZ4 = -xYZ4;
			}
			list.Add(xYZ3);
			list2.Add(xYZ4);
			XYZ xYZ5 = xYZ - xyz_0 * num;
			XYZ xYZ6 = xYZ + xyz_0 * num;
			XYZ xYZ7 = xYZ2 - xyz_0 * num;
			XYZ xYZ8 = xYZ2 + xyz_0 * num;
			XYZ xyz_2 = xYZ5 + xYZ4 * double_1;
			XYZ xyz_3 = xYZ6 + xYZ4 * double_1;
			XYZ xyz_4 = xYZ7 + xYZ4 * double_1;
			XYZ xyz_5 = xYZ8 + xYZ4 * double_1;
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ5, xyz_1), qHfiYofOV6j(xYZ7, xyz_1), double_2);
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ6, xyz_1), qHfiYofOV6j(xYZ8, xyz_1), double_2);
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_2, xyz_1), qHfiYofOV6j(xyz_4, xyz_1), double_2);
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_3, xyz_1), qHfiYofOV6j(xyz_5, xyz_1), double_2);
			if (i < num2 - 1)
			{
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ7, xyz_1), qHfiYofOV6j(xYZ8, xyz_1), double_2);
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_4, xyz_1), qHfiYofOV6j(xyz_5, xyz_1), double_2);
			}
			XYZ xYZ9 = xYZ5 - xyz_0 * num7;
			XYZ xYZ10 = xYZ7 - xyz_0 * num7;
			XYZ xyz_6 = xYZ9 + xYZ4 * num8;
			XYZ xyz_7 = xYZ10 + xYZ4 * num8;
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ9, xyz_1), qHfiYofOV6j(xYZ10, xyz_1), double_2);
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_6, xyz_1), qHfiYofOV6j(xyz_7, xyz_1), double_2);
			XYZ xYZ11 = xYZ6 + xyz_0 * num9;
			XYZ xYZ12 = xYZ8 + xyz_0 * num9;
			XYZ xyz_8 = xYZ11 + xYZ4 * num10;
			XYZ xyz_9 = xYZ12 + xYZ4 * num10;
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ11, xyz_1), qHfiYofOV6j(xYZ12, xyz_1), double_2);
			O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_8, xyz_1), qHfiYofOV6j(xyz_9, xyz_1), double_2);
		}
		XYZ xYZ13 = list_0[0];
		XYZ xYZ14 = xYZ13 - xyz_0 * (num + num7) - list[0] * num3;
		XYZ xYZ15 = xYZ13 + xyz_0 * (num + num9) - list[0] * num3;
		XYZ xyz_10 = xYZ14 - XYZ.BasisZ * num4;
		XYZ xyz_11 = xYZ15 - XYZ.BasisZ * num4;
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ14, xyz_1), qHfiYofOV6j(xYZ15, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_10, xyz_1), qHfiYofOV6j(xyz_11, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ14, xyz_1), qHfiYofOV6j(xyz_10, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ15, xyz_1), qHfiYofOV6j(xyz_11, xyz_1), double_2);
		XYZ xYZ16 = list_0.Last();
		XYZ xYZ17 = xYZ16 - xyz_0 * (num + num7) + list.Last() * num5;
		XYZ xYZ18 = xYZ16 + xyz_0 * (num + num9) + list.Last() * num5;
		XYZ xyz_12 = xYZ17 - XYZ.BasisZ * num6;
		XYZ xyz_13 = xYZ18 - XYZ.BasisZ * num6;
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ17, xyz_1), qHfiYofOV6j(xYZ18, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_12, xyz_1), qHfiYofOV6j(xyz_13, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ17, xyz_1), qHfiYofOV6j(xyz_12, xyz_1), double_2);
		O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ18, xyz_1), qHfiYofOV6j(xyz_13, xyz_1), double_2);
		if (meshGeometry3D.Positions.Count != 0)
		{
			((Freezable)meshGeometry3D).Freeze();
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(240, 147, 197, 253));
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 96, 165, 250))));
			((Freezable)materialGroup).Freeze();
			return new GeometryModel3D(meshGeometry3D, materialGroup);
		}
		return null;
	}

	public static GeometryModel3D NeyiYq1l1XF(RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, double double_0, XYZ xyz_0, double double_1, XYZ xyz_1)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return null;
		}
		RampSlabInfo currentSlab = rampSlabDetailingModel_0.CurrentSlab;
		double num = (currentSlab?.Thickness ?? 200.0).UkxndTOb2wG();
		int num2 = list_0.Count - 1;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb((byte)Math.Max(25.0, Math.Min(110.0, double_1 * 170.0)), 175, 210, 245);
		double num3 = double_0 * 0.5;
		List<XYZ> list = new List<XYZ>();
		List<XYZ> list2 = new List<XYZ>();
		double num4 = ((currentSlab != null && !(currentSlab.TopBeamWidth <= 0.0)) ? currentSlab.TopBeamWidth : 300.0).UkxndTOb2wG();
		double num5 = ((currentSlab != null && !(currentSlab.TopBeamHeight <= 0.0)) ? currentSlab.TopBeamHeight : 600.0).UkxndTOb2wG();
		double num6 = ((currentSlab != null && !(currentSlab.BotFootingWidth <= 0.0)) ? currentSlab.BotFootingWidth : 400.0).UkxndTOb2wG();
		double num7 = ((currentSlab != null && !(currentSlab.BotFootingHeight <= 0.0)) ? currentSlab.BotFootingHeight : 500.0).UkxndTOb2wG();
		double num8 = ((currentSlab != null && !(currentSlab.LeftBeamWidth <= 0.0)) ? currentSlab.LeftBeamWidth : 300.0).UkxndTOb2wG();
		double num9 = ((currentSlab != null && !(currentSlab.LeftBeamHeight <= 0.0)) ? currentSlab.LeftBeamHeight : 500.0).UkxndTOb2wG();
		double num10 = ((currentSlab != null && !(currentSlab.RightBeamWidth <= 0.0)) ? currentSlab.RightBeamWidth : 300.0).UkxndTOb2wG();
		double num11 = ((currentSlab != null && !(currentSlab.RightBeamHeight <= 0.0)) ? currentSlab.RightBeamHeight : 500.0).UkxndTOb2wG();
		for (int i = 0; i < num2; i++)
		{
			XYZ xYZ = list_0[i];
			XYZ xYZ2 = list_0[i + 1];
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = XYZ.BasisZ.CrossProduct(xYZ3).CrossProduct(xYZ3).Normalize();
			if (!(xYZ4.Z <= 0.0))
			{
				xYZ4 = -xYZ4;
			}
			list.Add(xYZ3);
			list2.Add(xYZ4);
			XYZ xYZ5 = xYZ - xyz_0 * num3;
			XYZ xYZ6 = xYZ + xyz_0 * num3;
			XYZ xYZ7 = xYZ2 - xyz_0 * num3;
			XYZ xYZ8 = xYZ2 + xyz_0 * num3;
			XYZ xyz_2 = xYZ5 + xYZ4 * num;
			XYZ xyz_3 = xYZ6 + xYZ4 * num;
			XYZ xyz_4 = xYZ7 + xYZ4 * num;
			XYZ xyz_5 = xYZ8 + xYZ4 * num;
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xYZ5, xyz_1), qHfiYofOV6j(xYZ6, xyz_1), qHfiYofOV6j(xYZ8, xyz_1), qHfiYofOV6j(xYZ7, xyz_1));
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xyz_3, xyz_1), qHfiYofOV6j(xyz_2, xyz_1), qHfiYofOV6j(xyz_4, xyz_1), qHfiYofOV6j(xyz_5, xyz_1));
			XYZ xYZ9 = xYZ5 - xyz_0 * num8;
			XYZ xYZ10 = xYZ7 - xyz_0 * num8;
			XYZ xyz_6 = xYZ9 + xYZ4 * num9;
			XYZ xyz_7 = xYZ10 + xYZ4 * num9;
			XYZ xyz_8 = xYZ5 + xYZ4 * num9;
			XYZ xyz_9 = xYZ7 + xYZ4 * num9;
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xYZ9, xyz_1), qHfiYofOV6j(xYZ5, xyz_1), qHfiYofOV6j(xYZ7, xyz_1), qHfiYofOV6j(xYZ10, xyz_1));
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xyz_6, xyz_1), qHfiYofOV6j(xyz_7, xyz_1), qHfiYofOV6j(xyz_9, xyz_1), qHfiYofOV6j(xyz_8, xyz_1));
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xyz_6, xyz_1), qHfiYofOV6j(xYZ9, xyz_1), qHfiYofOV6j(xYZ10, xyz_1), qHfiYofOV6j(xyz_7, xyz_1));
			XYZ xYZ11 = xYZ6 + xyz_0 * num10;
			XYZ xYZ12 = xYZ8 + xyz_0 * num10;
			XYZ xyz_10 = xYZ6 + xYZ4 * num11;
			XYZ xyz_11 = xYZ8 + xYZ4 * num11;
			XYZ xyz_12 = xYZ11 + xYZ4 * num11;
			XYZ xyz_13 = xYZ12 + xYZ4 * num11;
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xYZ6, xyz_1), qHfiYofOV6j(xYZ11, xyz_1), qHfiYofOV6j(xYZ12, xyz_1), qHfiYofOV6j(xYZ8, xyz_1));
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xyz_10, xyz_1), qHfiYofOV6j(xyz_12, xyz_1), qHfiYofOV6j(xyz_13, xyz_1), qHfiYofOV6j(xyz_11, xyz_1));
			VX9iYEge4wG(meshGeometry3D, qHfiYofOV6j(xYZ11, xyz_1), qHfiYofOV6j(xyz_12, xyz_1), qHfiYofOV6j(xyz_13, xyz_1), qHfiYofOV6j(xYZ12, xyz_1));
		}
		XYZ xYZ13 = list_0[0];
		double num12 = num3 + num8;
		double num13 = num3 + num10;
		XYZ xYZ14 = xYZ13 - xyz_0 * num12;
		XYZ xYZ15 = xYZ13 + xyz_0 * num13;
		XYZ xyz_14 = xYZ15 - list[0] * num4;
		XYZ xyz_15 = xYZ14 - list[0] * num4;
		XYZ xyz_16 = XYZ.BasisZ * (0.0 - num5);
		eqEiY4JYOav(meshGeometry3D, qHfiYofOV6j(xYZ14, xyz_1), qHfiYofOV6j(xYZ15, xyz_1), qHfiYofOV6j(xyz_14, xyz_1), qHfiYofOV6j(xyz_15, xyz_1), xyz_16);
		XYZ xYZ16 = list_0.Last();
		XYZ xYZ17 = xYZ16 - xyz_0 * num12;
		XYZ xYZ18 = xYZ16 + xyz_0 * num13;
		XYZ xyz_17 = xYZ18 + list.Last() * num6;
		XYZ xyz_18 = xYZ17 + list.Last() * num6;
		XYZ xyz_19 = XYZ.BasisZ * (0.0 - num7);
		eqEiY4JYOav(meshGeometry3D, qHfiYofOV6j(xYZ17, xyz_1), qHfiYofOV6j(xYZ18, xyz_1), qHfiYofOV6j(xyz_17, xyz_1), qHfiYofOV6j(xyz_18, xyz_1), xyz_19);
		((Freezable)meshGeometry3D).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		((Freezable)materialGroup).Freeze();
		return new GeometryModel3D(meshGeometry3D, materialGroup);
	}

	public static Model3DGroup BLaiYgFWw3N(RampSlabDetailingModel rampSlabDetailingModel_0, List<XYZ> list_0, double double_0, XYZ xyz_0, XYZ xyz_1, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (list_0 == null || list_0.Count < 2)
		{
			return model3DGroup;
		}
		RampSlabInfo currentSlab = rampSlabDetailingModel_0.CurrentSlab;
		double num = (currentSlab?.Thickness ?? 200.0).UkxndTOb2wG();
		double num2 = ((rampSlabDetailingModel_0.TopCover <= 0.0) ? 25.0 : rampSlabDetailingModel_0.TopCover).UkxndTOb2wG();
		double num3 = ((rampSlabDetailingModel_0.BottomCover <= 0.0) ? 25.0 : rampSlabDetailingModel_0.BottomCover).UkxndTOb2wG();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		int num4 = list_0.Count - 1;
		List<XYZ> list = new List<XYZ>();
		List<XYZ> list2 = new List<XYZ>();
		for (int i = 0; i < num4; i++)
		{
			XYZ xYZ = (list_0[i + 1] - list_0[i]).Normalize();
			XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).CrossProduct(xYZ).Normalize();
			if (!(xYZ2.Z <= 0.0))
			{
				xYZ2 = -xYZ2;
			}
			list.Add(xYZ);
			list2.Add(xYZ2);
		}
		XYZ xyz_2 = list[0];
		double num5 = Math.Max(0.015, double_0 * 0.0032);
		double num6 = num5;
		double num7 = num5 * 0.85;
		double num8 = num5 * 0.8;
		double num9 = ((currentSlab != null && currentSlab.IsTopLongInside) ? (num2 + num7 * 2.0 + num6) : (num2 + num6));
		List<XYZ> list3 = new List<XYZ>();
		list3.Add(list_0[0] + list2[0] * num9);
		for (int j = 0; j < num4 - 1; j++)
		{
			XYZ xyz_3 = list_0[j] + list2[j] * num9;
			XYZ xyz_4 = list_0[j + 1] + list2[j + 1] * num9;
			list3.Add(fp4iYkCVD8u(xyz_3, list[j], xyz_4, list[j + 1], xyz_2));
		}
		list3.Add(list_0[num4] + list2[num4 - 1] * num9);
		double num10 = ((currentSlab != null && currentSlab.IsBotLongInside) ? (num3 + num7 * 2.0 + num6) : (num3 + num6));
		double num11 = num - num10;
		List<XYZ> list4 = new List<XYZ>();
		list4.Add(list_0[0] + list2[0] * num11);
		for (int k = 0; k < num4 - 1; k++)
		{
			XYZ xyz_5 = list_0[k] + list2[k] * num11;
			XYZ xyz_6 = list_0[k + 1] + list2[k + 1] * num11;
			list4.Add(fp4iYkCVD8u(xyz_5, list[k], xyz_6, list[k + 1], xyz_2));
		}
		list4.Add(list_0[num4] + list2[num4 - 1] * num11);
		double num12 = double_0 * 0.5;
		double num13 = 0.0 - num12 + 0.2;
		double num14 = num12 - 0.2;
		double num15 = Math.Max(0.5, num14 - num13);
		XYZ xYZ3 = ((Math.Abs(list[0].Z) <= 0.01) ? (-list[0]) : (-new XYZ(list[0].X, list[0].Y, 0.0).Normalize()));
		XYZ xYZ4 = ((Math.Abs(list.Last().Z) <= 0.01) ? list.Last() : new XYZ(list.Last().X, list.Last().Y, 0.0).Normalize());
		double num16 = ((currentSlab != null && currentSlab.AutoCalcLongAnchorage) ? Math.Max(0.5, (currentSlab.TopBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()) : 1.0);
		double num17 = Math.Max(0.35, (currentSlab?.TopHookLength ?? 250.0).UkxndTOb2wG());
		double num18 = ((currentSlab != null && currentSlab.AutoCalcLongAnchorage) ? Math.Max(0.5, (currentSlab.BotFootingWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()) : 1.0);
		double num19 = Math.Max(0.35, (currentSlab?.BotHookLength ?? 250.0).UkxndTOb2wG());
		if (bool_0)
		{
			double num20 = Math.Max(0.3, (currentSlab?.TopMainBarSpacing ?? 150.0).UkxndTOb2wG());
			int num21 = Math.Max(4, (int)Math.Floor(num15 / num20) + 1);
			double num22 = num15 / (double)Math.Max(1, num21 - 1);
			for (int l = 0; l < num21; l++)
			{
				double num23 = num13 + (double)l * num22;
				XYZ xYZ5 = xyz_0 * num23;
				XYZ xYZ6 = list3[0] + xYZ5;
				XYZ xYZ7 = xYZ6 + xYZ3 * num16;
				XYZ xyz_7 = xYZ7 + XYZ.BasisZ * (0.0 - num17);
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xyz_7, xyz_1), qHfiYofOV6j(xYZ7, xyz_1), num5);
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ7, xyz_1), qHfiYofOV6j(xYZ6, xyz_1), num5);
				for (int m = 0; m < list3.Count - 1; m++)
				{
					O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(list3[m] + xYZ5, xyz_1), qHfiYofOV6j(list3[m + 1] + xYZ5, xyz_1), num5);
				}
				XYZ xYZ8 = list3.Last() + xYZ5;
				XYZ xYZ9 = xYZ8 + xYZ4 * num18;
				XYZ xyz_8 = xYZ9 + XYZ.BasisZ * (0.0 - num19);
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ8, xyz_1), qHfiYofOV6j(xYZ9, xyz_1), num5);
				O6XiYK00MDY(meshGeometry3D, qHfiYofOV6j(xYZ9, xyz_1), qHfiYofOV6j(xyz_8, xyz_1), num5);
			}
		}
		if (bool_1)
		{
			double num24 = Math.Max(0.3, (currentSlab?.BotMainBarSpacing ?? 150.0).UkxndTOb2wG());
			int num25 = Math.Max(4, (int)Math.Floor(num15 / num24) + 1);
			double num26 = num15 / (double)Math.Max(1, num25 - 1);
			for (int n = 0; n < num25; n++)
			{
				double num27 = num13 + (double)n * num26;
				XYZ xYZ10 = xyz_0 * num27;
				XYZ xYZ11 = list4[0] + xYZ10;
				XYZ xYZ12 = xYZ11 + xYZ3 * num16;
				XYZ xyz_9 = ((currentSlab != null && currentSlab.InvertBotHookDirection) ? (xYZ12 + XYZ.BasisZ * (0.0 - num17)) : (xYZ12 + XYZ.BasisZ * num17));
				O6XiYK00MDY(meshGeometry3D2, qHfiYofOV6j(xyz_9, xyz_1), qHfiYofOV6j(xYZ12, xyz_1), num5);
				O6XiYK00MDY(meshGeometry3D2, qHfiYofOV6j(xYZ12, xyz_1), qHfiYofOV6j(xYZ11, xyz_1), num5);
				for (int num28 = 0; num28 < list4.Count - 1; num28++)
				{
					O6XiYK00MDY(meshGeometry3D2, qHfiYofOV6j(list4[num28] + xYZ10, xyz_1), qHfiYofOV6j(list4[num28 + 1] + xYZ10, xyz_1), num5);
				}
				XYZ xYZ13 = list4.Last() + xYZ10;
				XYZ xyz_10 = xYZ13 + xYZ4 * num18;
				O6XiYK00MDY(meshGeometry3D2, qHfiYofOV6j(xYZ13, xyz_1), qHfiYofOV6j(xyz_10, xyz_1), num5);
			}
		}
		if (bool_2)
		{
			double num29 = Math.Max(0.4, (currentSlab?.DistBarSpacing ?? 200.0).UkxndTOb2wG());
			double num30 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? Math.Max(0.5, (currentSlab.LeftBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()) : 0.0);
			double num31 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? Math.Max(0.5, (currentSlab.RightBeamWidth - rampSlabDetailingModel_0.SideCover).UkxndTOb2wG()) : 0.0);
			double num32 = Math.Max(0.35, (currentSlab?.SideHookTopLength ?? 200.0).UkxndTOb2wG());
			double num33 = Math.Max(0.35, (currentSlab?.SideHookBotLength ?? 200.0).UkxndTOb2wG());
			for (int num34 = 0; num34 < num4; num34++)
			{
				XYZ xYZ14 = list_0[num34];
				XYZ source = list_0[num34 + 1];
				double num35 = xYZ14.DistanceTo(source);
				int num36 = Math.Max(3, (int)Math.Floor(num35 / num29));
				double num37 = num35 / (double)(num36 + 1);
				for (int num38 = 1; num38 <= num36; num38++)
				{
					XYZ xYZ15 = xYZ14 + list[num34] * ((double)num38 * num37);
					double num39 = ((currentSlab != null && currentSlab.IsTopLongInside) ? (num2 + num7) : (num2 + num6 * 2.0 + num7));
					double num40 = ((currentSlab != null && currentSlab.IsBotLongInside) ? (num - num3 - num7) : (num - num3 - num6 * 2.0 - num7));
					XYZ xYZ16 = xYZ15 + list2[num34] * num39;
					XYZ xYZ17 = xYZ15 + list2[num34] * num40;
					XYZ xYZ18 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? (xYZ16 - xyz_0 * (num12 + num30)) : (xYZ16 - xyz_0 * (num12 - rampSlabDetailingModel_0.SideCover.UkxndTOb2wG())));
					XYZ xYZ19 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? (xYZ16 + xyz_0 * (num12 + num31)) : (xYZ16 + xyz_0 * (num12 - rampSlabDetailingModel_0.SideCover.UkxndTOb2wG())));
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ18, xyz_1), qHfiYofOV6j(xYZ19, xyz_1), num7);
					XYZ xyz_11 = xYZ18 + list2[num34] * num32;
					XYZ xyz_12 = xYZ19 + list2[num34] * num32;
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ18, xyz_1), qHfiYofOV6j(xyz_11, xyz_1), num7);
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ19, xyz_1), qHfiYofOV6j(xyz_12, xyz_1), num7);
					XYZ xYZ20 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? (xYZ17 - xyz_0 * (num12 + num30)) : (xYZ17 - xyz_0 * (num12 - rampSlabDetailingModel_0.SideCover.UkxndTOb2wG())));
					XYZ xYZ21 = ((currentSlab != null && currentSlab.AutoCalcSideAnchorage) ? (xYZ17 + xyz_0 * (num12 + num31)) : (xYZ17 + xyz_0 * (num12 - rampSlabDetailingModel_0.SideCover.UkxndTOb2wG())));
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ20, xyz_1), qHfiYofOV6j(xYZ21, xyz_1), num7);
					XYZ xyz_13 = xYZ20 - list2[num34] * num33;
					XYZ xyz_14 = xYZ21 - list2[num34] * num33;
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ20, xyz_1), qHfiYofOV6j(xyz_13, xyz_1), num7);
					O6XiYK00MDY(meshGeometry3D3, qHfiYofOV6j(xYZ21, xyz_1), qHfiYofOV6j(xyz_14, xyz_1), num7);
				}
			}
		}
		if (bool_3 && rampSlabDetailingModel_0.IsCreateUBar)
		{
			double num41 = Math.Max(0.8, rampSlabDetailingModel_0.UBarSpacingL.UkxndTOb2wG());
			double num42 = Math.Max(0.8, rampSlabDetailingModel_0.UBarSpacingW.UkxndTOb2wG());
			double num43 = Math.Max(0.25, ((rampSlabDetailingModel_0.UBarLegLength <= 0.0) ? 100.0 : rampSlabDetailingModel_0.UBarLegLength).UkxndTOb2wG());
			double num44 = Math.Max(0.2, ((rampSlabDetailingModel_0.HatTopWidth <= 0.0) ? 140.0 : rampSlabDetailingModel_0.HatTopWidth).UkxndTOb2wG() / 2.0);
			for (int num45 = 0; num45 < num4; num45++)
			{
				XYZ xYZ22 = list_0[num45];
				XYZ source2 = list_0[num45 + 1];
				double num46 = xYZ22.DistanceTo(source2);
				int num47 = Math.Max(2, (int)Math.Floor(num46 / num41));
				int num48 = Math.Max(2, (int)Math.Floor(num15 / num42));
				double num49 = num46 / (double)(num47 + 1);
				double num50 = num15 / (double)(num48 + 1);
				for (int num51 = 1; num51 <= num47; num51++)
				{
					XYZ xYZ23 = xYZ22 + list[num45] * ((double)num51 * num49);
					for (int num52 = 1; num52 <= num48; num52++)
					{
						XYZ xYZ24 = xYZ23 + xyz_0 * (num13 + (double)num52 * num50);
						if (rampSlabDetailingModel_0.SpacerType == null || !rampSlabDetailingModel_0.SpacerType.Contains("C"))
						{
							double num53 = num2 + num6 * 2.0 + num7 * 2.0 + num8;
							double num54 = num - num3 - num6 * 2.0 - num7 * 2.0 - num8;
							XYZ xYZ25 = xYZ24 + list2[num45] * num53;
							XYZ xYZ26 = xYZ24 + list2[num45] * num54;
							Point3D point3D_ = qHfiYofOV6j(xYZ26 - list[num45] * (num44 + num43), xyz_1);
							Point3D point3D = qHfiYofOV6j(xYZ26 - list[num45] * num44, xyz_1);
							Point3D point3D2 = qHfiYofOV6j(xYZ25 - list[num45] * num44, xyz_1);
							Point3D point3D3 = qHfiYofOV6j(xYZ25 + list[num45] * num44, xyz_1);
							Point3D point3D4 = qHfiYofOV6j(xYZ26 + list[num45] * num44, xyz_1);
							Point3D point3D_2 = qHfiYofOV6j(xYZ26 + list[num45] * (num44 + num43), xyz_1);
							O6XiYK00MDY(meshGeometry3D4, point3D_, point3D, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D, point3D2, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D2, point3D3, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D3, point3D4, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D4, point3D_2, num8);
						}
						else
						{
							double num55 = num2 + num6 * 2.0 + num7 * 2.0 + num8;
							double num56 = num - num3 - num6 * 2.0 - num7 * 2.0 - num8;
							XYZ xYZ27 = xYZ24 + list2[num45] * num55;
							XYZ xYZ28 = xYZ24 + list2[num45] * num56;
							Point3D point3D_3 = qHfiYofOV6j(xYZ27 + list[num45] * num43, xyz_1);
							Point3D point3D5 = qHfiYofOV6j(xYZ27, xyz_1);
							Point3D point3D6 = qHfiYofOV6j(xYZ28, xyz_1);
							Point3D point3D_4 = qHfiYofOV6j(xYZ28 + list[num45] * num43, xyz_1);
							O6XiYK00MDY(meshGeometry3D4, point3D_3, point3D5, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D5, point3D6, num8);
							O6XiYK00MDY(meshGeometry3D4, point3D6, point3D_4, num8);
						}
					}
				}
			}
		}
		if (bool_0)
		{
			dp3iYaRo5SA(model3DGroup, meshGeometry3D, System.Windows.Media.Color.FromRgb(byte.MaxValue, 87, 34));
		}
		if (bool_1)
		{
			dp3iYaRo5SA(model3DGroup, meshGeometry3D2, System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue));
		}
		if (bool_2)
		{
			dp3iYaRo5SA(model3DGroup, meshGeometry3D3, System.Windows.Media.Color.FromRgb(byte.MaxValue, 214, 0));
		}
		if (bool_3)
		{
			dp3iYaRo5SA(model3DGroup, meshGeometry3D4, System.Windows.Media.Color.FromRgb(224, 64, 251));
		}
		return model3DGroup;
	}

	private static void dp3iYaRo5SA(Model3DGroup model3DGroup_0, object object_1, System.Windows.Media.Color color_0)
	{
		if (((MeshGeometry3D)object_1).Positions.Count != 0)
		{
			((Freezable)object_1).Freeze();
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 50.0));
			materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, color_0.R, color_0.G, color_0.B))));
			((Freezable)materialGroup).Freeze();
			model3DGroup_0.Children.Add(new GeometryModel3D((Geometry3D)object_1, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
	}

	private static void O6XiYK00MDY(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0)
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

	private static void VX9iYEge4wG(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3)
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

	private static void eqEiY4JYOav(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3, XYZ xyz_0)
	{
		Point3D point3D = new Point3D(point3D_0.X + xyz_0.X, point3D_0.Y + xyz_0.Y, point3D_0.Z + xyz_0.Z);
		Point3D point3D2 = new Point3D(point3D_1.X + xyz_0.X, point3D_1.Y + xyz_0.Y, point3D_1.Z + xyz_0.Z);
		Point3D point3D3 = new Point3D(point3D_2.X + xyz_0.X, point3D_2.Y + xyz_0.Y, point3D_2.Z + xyz_0.Z);
		Point3D point3D4 = new Point3D(point3D_3.X + xyz_0.X, point3D_3.Y + xyz_0.Y, point3D_3.Z + xyz_0.Z);
		VX9iYEge4wG(meshGeometry3D_0, point3D_0, point3D_1, point3D_2, point3D_3);
		VX9iYEge4wG(meshGeometry3D_0, point3D4, point3D3, point3D2, point3D);
		VX9iYEge4wG(meshGeometry3D_0, point3D, point3D2, point3D_1, point3D_0);
		VX9iYEge4wG(meshGeometry3D_0, point3D3, point3D4, point3D_3, point3D_2);
		VX9iYEge4wG(meshGeometry3D_0, point3D4, point3D, point3D_0, point3D_3);
		VX9iYEge4wG(meshGeometry3D_0, point3D2, point3D3, point3D_2, point3D_1);
	}

	private static Point3D qHfiYofOV6j(XYZ xyz_0, XYZ xyz_1)
	{
		return new Point3D(xyz_0.X - xyz_1.X, xyz_0.Y - xyz_1.Y, xyz_0.Z - xyz_1.Z);
	}

	private static XYZ fp4iYkCVD8u(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4)
	{
		if (xyz_4 == null || xyz_4.IsZeroLength())
		{
			xyz_4 = XYZ.BasisX;
		}
		double num = xyz_1.DotProduct(xyz_4);
		double z = xyz_1.Z;
		double num2 = xyz_3.DotProduct(xyz_4);
		double z2 = xyz_3.Z;
		double num3 = num * (0.0 - z2) - z * (0.0 - num2);
		if (Math.Abs(num3) >= 1E-06)
		{
			double num4 = (xyz_2 - xyz_0).DotProduct(xyz_4);
			double num5 = xyz_2.Z - xyz_0.Z;
			double num6 = (num4 * (0.0 - z2) - num5 * (0.0 - num2)) / num3;
			return xyz_0 + xyz_1 * num6;
		}
		return xyz_2;
	}

	internal static bool zkXA0uQic3mtsILF00EY()
	{
		return mETMDBQiNcBVhasmkBYP == null;
	}
}
