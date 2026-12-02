using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.Features.Rebar.Foundation.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

internal static class Foundation3DPreviewBuilder
{
	private struct yJeY4XRbVWUqEyS0TlAF
	{
		public int A;

		public int B;

		public int C;
	}

	internal static object vWSP6JwzI51BweYypRS5;

	public static Model3DGroup MyeijGgiy31(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, double double_0)
	{
		return new Model3DGroup
		{
			Children = 
			{
				(Model3D)hUSijhBrMab(efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, double_0),
				(Model3D)EsMij0PThkL(efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0)
			}
		};
	}

	public static Model3DGroup hUSijhBrMab(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, object object_1, FoundationGroupModel foundationGroupModel_0, double double_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || object_1 == null || foundationGroupModel_0 == null)
		{
			return model3DGroup;
		}
		byte a = (byte)Math.Max(18.0, Math.Min(180.0, double_0 * 255.0));
		Color color_ = Color.FromArgb(a, 120, 144, 156);
		FoundationStepAnchorSettings coreRebarSettings = foundationGroupModel_0.CoreRebarSettings;
		if (coreRebarSettings == null || coreRebarSettings.ShowConcrete)
		{
			if (efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom)
			{
				RraijQWtjjN(model3DGroup, efj1Pjn2Mp6NNsuaeNp6_0, color_);
			}
			else if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation != null)
			{
				double double_1 = Math.Max(0.0, efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness);
				YslijwSRbIW(model3DGroup, efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices, 0.0, double_1, efj1Pjn2Mp6NNsuaeNp6_0.Thickness, color_);
			}
			else
			{
				xGBijfSF5n5(model3DGroup, efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, 0.0, efj1Pjn2Mp6NNsuaeNp6_0.Thickness, color_);
				if (efj1Pjn2Mp6NNsuaeNp6_0.HasCoreUpstand)
				{
					xGBijfSF5n5(model3DGroup, efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices, efj1Pjn2Mp6NNsuaeNp6_0.Thickness, efj1Pjn2Mp6NNsuaeNp6_0.CoreTopElevationMm, Color.FromArgb(a, 176, 190, 197));
				}
			}
		}
		rcLij1rp7YV(model3DGroup, efj1Pjn2Mp6NNsuaeNp6_0);
		return model3DGroup;
	}

	private static void YslijwSRbIW(Model3DGroup model3DGroup_0, List<(double, double)> list_0, List<(double, double)> list_1, double double_0, double double_1, double double_2, Color color_0)
	{
		if (list_0 == null || list_0.Count < 3 || !(double_2 > double_0))
		{
			return;
		}
		List<(double, double)> list = trLijyWuaaN(list_0);
		if (list.Count < 3)
		{
			return;
		}
		if (!(RvSijSYjStt(list) >= 0.0))
		{
			list.Reverse();
		}
		bool flag = list_1 != null && list_1.Count >= 3 && double_1 < double_2 && double_1 >= double_0;
		List<(double, double)> list2 = null;
		if (flag)
		{
			list2 = trLijyWuaaN(list_1);
			if (list2.Count >= 3)
			{
				if (RvSijSYjStt(list2) < 0.0)
				{
					list2.Reverse();
				}
			}
			else
			{
				flag = false;
			}
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		int count = list.Count;
		int count2 = meshGeometry3D.Positions.Count;
		foreach (var item in list)
		{
			meshGeometry3D.Positions.Add(new Point3D(item.Item1, item.Item2, double_0));
		}
		List<yJeY4XRbVWUqEyS0TlAF> list3 = LoHijWsVMq2(list);
		foreach (yJeY4XRbVWUqEyS0TlAF item2 in list3)
		{
			meshGeometry3D.TriangleIndices.Add(count2 + item2.A);
			meshGeometry3D.TriangleIndices.Add(count2 + item2.C);
			meshGeometry3D.TriangleIndices.Add(count2 + item2.B);
		}
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			Point3D point3D_ = new Point3D(list[i].Item1, list[i].Item2, double_0);
			Point3D point3D_2 = new Point3D(list[index].Item1, list[index].Item2, double_0);
			Point3D point3D_3 = new Point3D(list[index].Item1, list[index].Item2, double_2);
			Point3D point3D_4 = new Point3D(list[i].Item1, list[i].Item2, double_2);
			yG9ijXi2dJD(meshGeometry3D, point3D_, point3D_2, point3D_3, point3D_4);
		}
		if (!flag)
		{
			int count3 = meshGeometry3D.Positions.Count;
			foreach (var item3 in list)
			{
				meshGeometry3D.Positions.Add(new Point3D(item3.Item1, item3.Item2, double_2));
			}
			foreach (yJeY4XRbVWUqEyS0TlAF item4 in list3)
			{
				meshGeometry3D.TriangleIndices.Add(count3 + item4.A);
				meshGeometry3D.TriangleIndices.Add(count3 + item4.B);
				meshGeometry3D.TriangleIndices.Add(count3 + item4.C);
			}
		}
		else
		{
			int count4 = list2.Count;
			int count5 = meshGeometry3D.Positions.Count;
			foreach (var item5 in list2)
			{
				meshGeometry3D.Positions.Add(new Point3D(item5.Item1, item5.Item2, double_1));
			}
			foreach (yJeY4XRbVWUqEyS0TlAF item6 in LoHijWsVMq2(list2))
			{
				meshGeometry3D.TriangleIndices.Add(count5 + item6.A);
				meshGeometry3D.TriangleIndices.Add(count5 + item6.B);
				meshGeometry3D.TriangleIndices.Add(count5 + item6.C);
			}
			for (int j = 0; j < count4; j++)
			{
				int index2 = (j + 1) % count4;
				Point3D point3D_5 = new Point3D(list2[j].Item1, list2[j].Item2, double_1);
				Point3D point3D_6 = new Point3D(list2[index2].Item1, list2[index2].Item2, double_1);
				Point3D point3D_7 = new Point3D(list2[index2].Item1, list2[index2].Item2, double_2);
				Point3D point3D_8 = new Point3D(list2[j].Item1, list2[j].Item2, double_2);
				yG9ijXi2dJD(meshGeometry3D, point3D_6, point3D_5, point3D_8, point3D_7);
			}
			ARFij6OE5F7(meshGeometry3D, list, list2, double_2);
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		((Freezable)meshGeometry3D).Freeze();
		((Freezable)materialGroup).Freeze();
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
	}

	private static void RraijQWtjjN(Model3DGroup model3DGroup_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, Color color_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
		{
			return;
		}
		List<(double, double)> list = trLijyWuaaN(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices);
		if (list.Count < 3)
		{
			return;
		}
		if (!(RvSijSYjStt(list) >= 0.0))
		{
			list.Reverse();
		}
		double num = list.Min(((double X, double Y) p) => p.X);
		double num2 = list.Max(((double X, double Y) p) => p.X);
		double num3 = list.Min(((double X, double Y) p) => p.Y);
		double num4 = list.Max(((double X, double Y) p) => p.Y);
		double thickness = efj1Pjn2Mp6NNsuaeNp6_0.Thickness;
		double z = thickness - efj1Pjn2Mp6NNsuaeNp6_0.WingThickness;
		double z2 = 0.0;
		double wingLeftLengthX = efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX;
		double chamferRunLeftX = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX;
		double wingRightLengthX = efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX;
		double chamferRunRightX = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX;
		double wingBottomLengthY = efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY;
		double chamferRunBottomY = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY;
		double wingTopLengthY = efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY;
		double chamferRunTopY = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY;
		List<(double, double)> list2 = new List<(double, double)>
		{
			(num + wingLeftLengthX + chamferRunLeftX, num3 + wingBottomLengthY + chamferRunBottomY),
			(num2 - wingRightLengthX - chamferRunRightX, num3 + wingBottomLengthY + chamferRunBottomY),
			(num2 - wingRightLengthX - chamferRunRightX, num4 - wingTopLengthY - chamferRunTopY),
			(num + wingLeftLengthX + chamferRunLeftX, num4 - wingTopLengthY - chamferRunTopY)
		};
		List<(double, double)> list3 = new List<(double, double)>
		{
			(num + wingLeftLengthX, num3 + wingBottomLengthY),
			(num2 - wingRightLengthX, num3 + wingBottomLengthY),
			(num2 - wingRightLengthX, num4 - wingTopLengthY),
			(num + wingLeftLengthX, num4 - wingTopLengthY)
		};
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		int count = meshGeometry3D.Positions.Count;
		foreach (var item in list2)
		{
			meshGeometry3D.Positions.Add(new Point3D(item.Item1, item.Item2, z2));
		}
		foreach (yJeY4XRbVWUqEyS0TlAF item2 in LoHijWsVMq2(list2))
		{
			meshGeometry3D.TriangleIndices.Add(count + item2.A);
			meshGeometry3D.TriangleIndices.Add(count + item2.C);
			meshGeometry3D.TriangleIndices.Add(count + item2.B);
		}
		for (int num5 = 0; num5 < 4; num5++)
		{
			int index = (num5 + 1) % 4;
			Point3D point3D_ = new Point3D(list2[num5].Item1, list2[num5].Item2, z2);
			Point3D point3D_2 = new Point3D(list2[index].Item1, list2[index].Item2, z2);
			Point3D point3D_3 = new Point3D(list3[index].Item1, list3[index].Item2, z);
			Point3D point3D_4 = new Point3D(list3[num5].Item1, list3[num5].Item2, z);
			yG9ijXi2dJD(meshGeometry3D, point3D_, point3D_2, point3D_3, point3D_4);
		}
		for (int num6 = 0; num6 < 4; num6++)
		{
			int index2 = (num6 + 1) % 4;
			Point3D point3D_5 = new Point3D(list[num6].Item1, list[num6].Item2, z);
			Point3D point3D_6 = new Point3D(list[index2].Item1, list[index2].Item2, z);
			Point3D point3D_7 = new Point3D(list3[index2].Item1, list3[index2].Item2, z);
			Point3D point3D_8 = new Point3D(list3[num6].Item1, list3[num6].Item2, z);
			yG9ijXi2dJD(meshGeometry3D, point3D_5, point3D_6, point3D_7, point3D_8);
		}
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			int index3 = (num7 + 1) % list.Count;
			Point3D point3D_9 = new Point3D(list[num7].Item1, list[num7].Item2, z);
			Point3D point3D_10 = new Point3D(list[index3].Item1, list[index3].Item2, z);
			Point3D point3D_11 = new Point3D(list[index3].Item1, list[index3].Item2, thickness);
			Point3D point3D_12 = new Point3D(list[num7].Item1, list[num7].Item2, thickness);
			yG9ijXi2dJD(meshGeometry3D, point3D_9, point3D_10, point3D_11, point3D_12);
		}
		bool flag;
		if (!(flag = efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count >= 3))
		{
			int count2 = meshGeometry3D.Positions.Count;
			foreach (var item3 in list)
			{
				meshGeometry3D.Positions.Add(new Point3D(item3.Item1, item3.Item2, thickness));
			}
			foreach (yJeY4XRbVWUqEyS0TlAF item4 in LoHijWsVMq2(list))
			{
				meshGeometry3D.TriangleIndices.Add(count2 + item4.A);
				meshGeometry3D.TriangleIndices.Add(count2 + item4.B);
				meshGeometry3D.TriangleIndices.Add(count2 + item4.C);
			}
		}
		else
		{
			List<(double, double)> list4 = trLijyWuaaN(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices);
			if (!(RvSijSYjStt(list4) >= 0.0))
			{
				list4.Reverse();
			}
			double z3 = thickness - ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null) ? 1200.0 : (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness));
			int count3 = meshGeometry3D.Positions.Count;
			foreach (var item5 in list4)
			{
				meshGeometry3D.Positions.Add(new Point3D(item5.Item1, item5.Item2, z3));
			}
			foreach (yJeY4XRbVWUqEyS0TlAF item6 in LoHijWsVMq2(list4))
			{
				meshGeometry3D.TriangleIndices.Add(count3 + item6.A);
				meshGeometry3D.TriangleIndices.Add(count3 + item6.B);
				meshGeometry3D.TriangleIndices.Add(count3 + item6.C);
			}
			for (int num8 = 0; num8 < list4.Count; num8++)
			{
				int index4 = (num8 + 1) % list4.Count;
				Point3D point3D_13 = new Point3D(list4[num8].Item1, list4[num8].Item2, z3);
				Point3D point3D_14 = new Point3D(list4[index4].Item1, list4[index4].Item2, z3);
				Point3D point3D_15 = new Point3D(list4[index4].Item1, list4[index4].Item2, thickness);
				Point3D point3D_16 = new Point3D(list4[num8].Item1, list4[num8].Item2, thickness);
				yG9ijXi2dJD(meshGeometry3D, point3D_14, point3D_13, point3D_16, point3D_15);
			}
			ARFij6OE5F7(meshGeometry3D, list, list4, thickness);
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		((Freezable)meshGeometry3D).Freeze();
		((Freezable)materialGroup).Freeze();
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		double double_ = 6.0;
		for (int num9 = 0; num9 < list.Count; num9++)
		{
			int index5 = (num9 + 1) % list.Count;
			Point3D point3D = new Point3D(list[num9].Item1, list[num9].Item2, thickness);
			Point3D point3D_17 = new Point3D(list[index5].Item1, list[index5].Item2, thickness);
			Point3D point3D_18 = new Point3D(list[num9].Item1, list[num9].Item2, z);
			Point3D point3D_19 = new Point3D(list[index5].Item1, list[index5].Item2, z);
			teGijIERren(meshGeometry3D2, point3D, point3D_17, double_);
			teGijIERren(meshGeometry3D2, point3D_18, point3D_19, double_);
			teGijIERren(meshGeometry3D2, point3D_18, point3D, double_);
		}
		for (int num10 = 0; num10 < 4; num10++)
		{
			int index6 = (num10 + 1) % 4;
			Point3D point3D_20 = new Point3D(list3[num10].Item1, list3[num10].Item2, z);
			Point3D point3D_21 = new Point3D(list3[index6].Item1, list3[index6].Item2, z);
			Point3D point3D2 = new Point3D(list2[num10].Item1, list2[num10].Item2, z2);
			Point3D point3D_22 = new Point3D(list2[index6].Item1, list2[index6].Item2, z2);
			teGijIERren(meshGeometry3D2, point3D_20, point3D_21, double_);
			teGijIERren(meshGeometry3D2, point3D2, point3D_22, double_);
			teGijIERren(meshGeometry3D2, point3D_20, point3D2, double_);
		}
		if (flag)
		{
			List<(double, double)> list5 = trLijyWuaaN(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices);
			if (!(RvSijSYjStt(list5) >= 0.0))
			{
				list5.Reverse();
			}
			double z4 = thickness - ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null) ? 1200.0 : (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness));
			for (int num11 = 0; num11 < list5.Count; num11++)
			{
				int index7 = (num11 + 1) % list5.Count;
				Point3D point3D3 = new Point3D(list5[num11].Item1, list5[num11].Item2, thickness);
				Point3D point3D_23 = new Point3D(list5[index7].Item1, list5[index7].Item2, thickness);
				Point3D point3D_24 = new Point3D(list5[num11].Item1, list5[num11].Item2, z4);
				Point3D point3D_25 = new Point3D(list5[index7].Item1, list5[index7].Item2, z4);
				teGijIERren(meshGeometry3D2, point3D3, point3D_23, double_);
				teGijIERren(meshGeometry3D2, point3D_24, point3D_25, double_);
				teGijIERren(meshGeometry3D2, point3D_24, point3D3, double_);
			}
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(230, 144, 202, 249));
			((Freezable)solidColorBrush2).Freeze();
			MaterialGroup materialGroup2 = new MaterialGroup();
			materialGroup2.Children.Add(new DiffuseMaterial(solidColorBrush2));
			materialGroup2.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(120, 144, 202, 249))));
			((Freezable)meshGeometry3D2).Freeze();
			((Freezable)materialGroup2).Freeze();
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D2, materialGroup2)
			{
				BackMaterial = materialGroup2
			});
		}
	}

	private static void ARFij6OE5F7(MeshGeometry3D meshGeometry3D_0, List<(double, double)> list_0, List<(double, double)> list_1, double double_0)
	{
		if (list_0.Count != list_1.Count)
		{
			List<(double, double)> collection = tpNijr9poQP(list_0, list_1);
			List<(double, double)> list = new List<(double, double)>();
			list.AddRange(list_0);
			list.Add(list_0[0]);
			List<(double, double)> list2 = new List<(double, double)>(collection);
			list2.Reverse();
			list.AddRange(list2);
			list.Add(list2[0]);
			list.Add(list_0[0]);
			List<yJeY4XRbVWUqEyS0TlAF> list3 = LoHijWsVMq2(list);
			int count = meshGeometry3D_0.Positions.Count;
			foreach (var item in list)
			{
				meshGeometry3D_0.Positions.Add(new Point3D(item.Item1, item.Item2, double_0));
			}
			{
				foreach (yJeY4XRbVWUqEyS0TlAF item2 in list3)
				{
					meshGeometry3D_0.TriangleIndices.Add(count + item2.A);
					meshGeometry3D_0.TriangleIndices.Add(count + item2.B);
					meshGeometry3D_0.TriangleIndices.Add(count + item2.C);
				}
				return;
			}
		}
		List<(double, double)> list4 = tpNijr9poQP(list_0, list_1);
		int count2 = list_0.Count;
		for (int i = 0; i < count2; i++)
		{
			int index = (i + 1) % count2;
			Point3D point3D_ = new Point3D(list_0[i].Item1, list_0[i].Item2, double_0);
			Point3D point3D_2 = new Point3D(list_0[index].Item1, list_0[index].Item2, double_0);
			Point3D point3D_3 = new Point3D(list4[index].Item1, list4[index].Item2, double_0);
			Point3D point3D_4 = new Point3D(list4[i].Item1, list4[i].Item2, double_0);
			yG9ijXi2dJD(meshGeometry3D_0, point3D_, point3D_2, point3D_3, point3D_4);
		}
	}

	private static List<(double, double)> tpNijr9poQP(List<(double, double)> list_0, List<(double, double)> list_1)
	{
		if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return list_1;
		}
		(double, double) a = list_0[0];
		int num = 0;
		double num2 = double.MaxValue;
		for (int i = 0; i < list_1.Count; i++)
		{
			double num3 = Distance(a, list_1[i]);
			if (!(num3 >= num2))
			{
				num2 = num3;
				num = i;
			}
		}
		if (num != 0)
		{
			List<(double, double)> list = new List<(double, double)>();
			for (int j = 0; j < list_1.Count; j++)
			{
				list.Add(list_1[(num + j) % list_1.Count]);
			}
			return list;
		}
		return list_1;
	}

	private static void yG9ijXi2dJD(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3)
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

	public static Model3DGroup EsMij0PThkL(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, ISet<FoundationPreviewBarKind> iset_0 = null)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || foundationSlabModel_0 == null || foundationGroupModel_0 == null)
		{
			return model3DGroup;
		}
		FoundationPreviewData foundationPreviewData = FoundationPreviewBuilder.c5pijHpvwe7(efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0);
		Dictionary<string, MeshGeometry3D> dictionary = new Dictionary<string, MeshGeometry3D>(StringComparer.OrdinalIgnoreCase);
		foreach (FoundationPreviewBar item in foundationPreviewData.Bars.Where((FoundationPreviewBar x) => iset_0 == null || iset_0.Contains(x.Kind)))
		{
			if (item.Points.Count >= 2)
			{
				if (!dictionary.TryGetValue(item.Color ?? "#FFFFFF", out var value))
				{
					value = new MeshGeometry3D();
					dictionary[item.Color ?? "#FFFFFF"] = value;
				}
				double double_ = Math.Max(7.0, FoundationPreviewBuilder.jq7ijPmCnsY(item.Diameter) / 2.0);
				for (int num = 0; num + 1 < item.Points.Count; num++)
				{
					FoundationPoint3 foundationPoint3 = item.Points[num];
					FoundationPoint3 foundationPoint32 = item.Points[num + 1];
					teGijIERren(value, new Point3D(foundationPoint3.X, foundationPoint3.Y, foundationPoint3.Z), new Point3D(foundationPoint32.X, foundationPoint32.Y, foundationPoint32.Z), double_);
				}
			}
		}
		foreach (KeyValuePair<string, MeshGeometry3D> item2 in dictionary)
		{
			if (item2.Value.Positions.Count != 0)
			{
				Color color = DoLij2ChpOy(item2.Key);
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				((Freezable)solidColorBrush).Freeze();
				MaterialGroup materialGroup = new MaterialGroup();
				materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
				materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 35.0));
				materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(30, color.R, color.G, color.B))));
				((Freezable)item2.Value).Freeze();
				((Freezable)materialGroup).Freeze();
				model3DGroup.Children.Add(new GeometryModel3D(item2.Value, materialGroup)
				{
					BackMaterial = materialGroup
				});
			}
		}
		return model3DGroup;
	}

	private static Color DoLij2ChpOy(string string_0)
	{
		try
		{
			return (Color)ColorConverter.ConvertFromString(string_0);
		}
		catch
		{
			return Colors.White;
		}
	}

	private static void xGBijfSF5n5(Model3DGroup model3DGroup_0, List<(double, double)> list_0, double double_0, double double_1, Color color_0)
	{
		if (list_0 == null || list_0.Count < 3 || !(double_1 > double_0))
		{
			return;
		}
		List<(double, double)> list = trLijyWuaaN(list_0);
		if (list.Count < 3)
		{
			return;
		}
		if (!(RvSijSYjStt(list) >= 0.0))
		{
			list.Reverse();
		}
		List<yJeY4XRbVWUqEyS0TlAF> list2 = LoHijWsVMq2(list);
		if (list2.Count == 0)
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		foreach (var item in list)
		{
			meshGeometry3D.Positions.Add(new Point3D(item.Item1, item.Item2, double_0));
		}
		foreach (var item2 in list)
		{
			meshGeometry3D.Positions.Add(new Point3D(item2.Item1, item2.Item2, double_1));
		}
		int count = list.Count;
		foreach (yJeY4XRbVWUqEyS0TlAF item3 in list2)
		{
			meshGeometry3D.TriangleIndices.Add(item3.A);
			meshGeometry3D.TriangleIndices.Add(item3.C);
			meshGeometry3D.TriangleIndices.Add(item3.B);
			meshGeometry3D.TriangleIndices.Add(count + item3.A);
			meshGeometry3D.TriangleIndices.Add(count + item3.B);
			meshGeometry3D.TriangleIndices.Add(count + item3.C);
		}
		for (int i = 0; i < count; i++)
		{
			int num = (i + 1) % count;
			int value = i;
			int value2 = num;
			int value3 = count + i;
			int value4 = count + num;
			meshGeometry3D.TriangleIndices.Add(value);
			meshGeometry3D.TriangleIndices.Add(value2);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value2);
			meshGeometry3D.TriangleIndices.Add(value4);
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
	}

	private static void teGijIERren(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 1E-06)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int count = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < 12; i++)
			{
				double num = (double)i * 2.0 * Math.PI / 12.0;
				double num2 = Math.Cos(num);
				double num3 = Math.Sin(num);
				Vector3D vector3D3 = vector3D * num2 + vector3D2 * num3;
				vector3D3.Normalize();
				Vector3D vector3D4 = vector3D3 * double_0;
				meshGeometry3D_0.Positions.Add(point3D_0 + vector3D4);
				meshGeometry3D_0.Positions.Add(point3D_1 + vector3D4);
				meshGeometry3D_0.Normals.Add(vector3D3);
				meshGeometry3D_0.Normals.Add(vector3D3);
			}
			for (int j = 0; j < 12; j++)
			{
				int num4 = (j + 1) % 12;
				int num5 = count + j * 2;
				int value = num5 + 1;
				int num6 = count + num4 * 2;
				int value2 = num6 + 1;
				meshGeometry3D_0.TriangleIndices.Add(num5);
				meshGeometry3D_0.TriangleIndices.Add(num6);
				meshGeometry3D_0.TriangleIndices.Add(value);
				meshGeometry3D_0.TriangleIndices.Add(value);
				meshGeometry3D_0.TriangleIndices.Add(num6);
				meshGeometry3D_0.TriangleIndices.Add(value2);
			}
		}
	}

	private static List<(double, double)> trLijyWuaaN(List<(double, double)> list_0)
	{
		List<(double, double)> list = new List<(double, double)>();
		foreach (var item in list_0)
		{
			if (list.Count == 0 || Distance(list[list.Count - 1], item) > 0.5)
			{
				list.Add(item);
			}
		}
		if (list.Count > 2 && Distance(list[0], list[list.Count - 1]) <= 0.5)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private static double Distance((double X, double Y) a, (double X, double Y) b)
	{
		double num = b.X - a.X;
		double num2 = b.Y - a.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static double RvSijSYjStt(List<(double, double)> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		return num / 2.0;
	}

	private static List<yJeY4XRbVWUqEyS0TlAF> LoHijWsVMq2(List<(double, double)> list_0)
	{
		List<yJeY4XRbVWUqEyS0TlAF> list = new List<yJeY4XRbVWUqEyS0TlAF>();
		List<int> list2 = Enumerable.Range(0, list_0.Count).ToList();
		int num = list_0.Count * list_0.Count;
		while (list2.Count > 3 && num-- > 0)
		{
			bool flag = false;
			for (int i = 0; i < list2.Count; i++)
			{
				int l6kRbHprBtG = list2[(i + list2.Count - 1) % list2.Count];
				int XdgRbUW689P = list2[i];
				int pGERbLY0v8R = list2[(i + 1) % list2.Count];
				if (FyDij8Lkq08(list_0[l6kRbHprBtG], list_0[XdgRbUW689P], list_0[pGERbLY0v8R]) && !list2.Any((int index) => index != l6kRbHprBtG && index != XdgRbUW689P && index != pGERbLY0v8R && eD5ij5yt2UP(list_0[index], list_0[l6kRbHprBtG], list_0[XdgRbUW689P], list_0[pGERbLY0v8R])))
				{
					list.Add(new yJeY4XRbVWUqEyS0TlAF
					{
						A = l6kRbHprBtG,
						B = XdgRbUW689P,
						C = pGERbLY0v8R
					});
					list2.RemoveAt(i);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		if (list2.Count == 3)
		{
			list.Add(new yJeY4XRbVWUqEyS0TlAF
			{
				A = list2[0],
				B = list2[1],
				C = list2[2]
			});
		}
		return list;
	}

	private static bool FyDij8Lkq08((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2)
	{
		return (valueTuple_1.Item1 - valueTuple_0.Item1) * (valueTuple_2.Item2 - valueTuple_1.Item2) - (valueTuple_1.Item2 - valueTuple_0.Item2) * (valueTuple_2.Item1 - valueTuple_1.Item1) > 1E-08;
	}

	private static bool eD5ij5yt2UP((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2, (double, double) valueTuple_3)
	{
		double num = Cimijusifjx(valueTuple_0, valueTuple_1, valueTuple_2);
		double num2 = Cimijusifjx(valueTuple_0, valueTuple_2, valueTuple_3);
		double num3 = Cimijusifjx(valueTuple_0, valueTuple_3, valueTuple_1);
		bool flag = !(num >= 0.0) || num2 < 0.0 || num3 < 0.0;
		bool flag2 = !(num <= 0.0) || num2 > 0.0 || num3 > 0.0;
		return !(flag & flag2);
	}

	private static double Cimijusifjx((double, double) valueTuple_0, (double, double) valueTuple_1, (double, double) valueTuple_2)
	{
		return (valueTuple_0.Item1 - valueTuple_2.Item1) * (valueTuple_1.Item2 - valueTuple_2.Item2) - (valueTuple_1.Item1 - valueTuple_2.Item1) * (valueTuple_0.Item2 - valueTuple_2.Item2);
	}

	public static void rcLij1rp7YV(Model3DGroup model3DGroup_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (model3DGroup_0 == null || efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		List<(double, double)> boundaryVertices = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
		double num = ((boundaryVertices == null || boundaryVertices.Count <= 0) ? 0.0 : boundaryVertices.Min(((double X, double Y) p) => p.X));
		double num2 = ((boundaryVertices != null && boundaryVertices.Count > 0) ? boundaryVertices.Max(((double X, double Y) p) => p.X) : 2000.0);
		double num3 = ((boundaryVertices == null || boundaryVertices.Count <= 0) ? 0.0 : boundaryVertices.Min(((double X, double Y) p) => p.Y));
		double num4 = ((boundaryVertices == null || boundaryVertices.Count <= 0) ? 2000.0 : boundaryVertices.Max(((double X, double Y) p) => p.Y));
		double val = Math.Max(500.0, num2 - num);
		double val2 = Math.Max(500.0, num4 - num3);
		double num5 = Math.Max(val, val2);
		double num6 = Math.Max(350.0, Math.Min(900.0, num5 * 0.22));
		double num7 = Math.Max(5.0, num6 * 0.022);
		double double_ = num7 * 2.4;
		double num8 = num6 * 0.2;
		double x = num - num6 * 0.25;
		double y = num3 - num6 * 0.25;
		double z = 0.0;
		Point3D point3D = new Point3D(x, y, z);
		Vector3D vector3D = new Vector3D(1.0, 0.0, 0.0);
		Vector3D vector3D2 = new Vector3D(0.0, 1.0, 0.0);
		Vector3D vector3D3 = new Vector3D(0.0, 0.0, 1.0);
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasCustomDirection && efj1Pjn2Mp6NNsuaeNp6_0.DirectionX != null && efj1Pjn2Mp6NNsuaeNp6_0.DirectionY != null)
		{
			vector3D = new Vector3D(efj1Pjn2Mp6NNsuaeNp6_0.DirectionX.X, efj1Pjn2Mp6NNsuaeNp6_0.DirectionX.Y, 0.0);
			vector3D2 = new Vector3D(efj1Pjn2Mp6NNsuaeNp6_0.DirectionY.X, efj1Pjn2Mp6NNsuaeNp6_0.DirectionY.Y, 0.0);
			if (!(vector3D.Length <= 0.0001))
			{
				vector3D.Normalize();
			}
			if (vector3D2.Length > 0.0001)
			{
				vector3D2.Normalize();
			}
		}
		Point3D point3D_ = point3D + vector3D * num6;
		Point3D point3D2 = point3D + vector3D * (num6 - num8);
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		teGijIERren(meshGeometry3D, point3D, point3D2, num7);
		iWyij7KHV1k(meshGeometry3D, point3D2, point3D_, double_);
		o50ijqU6Y9O(model3DGroup_0, meshGeometry3D, Color.FromRgb(229, 57, 53));
		Point3D point3D_2 = point3D + vector3D2 * num6;
		Point3D point3D3 = point3D + vector3D2 * (num6 - num8);
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		teGijIERren(meshGeometry3D2, point3D, point3D3, num7);
		iWyij7KHV1k(meshGeometry3D2, point3D3, point3D_2, double_);
		o50ijqU6Y9O(model3DGroup_0, meshGeometry3D2, Color.FromRgb(67, 160, 71));
		Point3D point3D_3 = point3D + vector3D3 * num6;
		Point3D point3D4 = point3D + vector3D3 * (num6 - num8);
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		teGijIERren(meshGeometry3D3, point3D, point3D4, num7);
		iWyij7KHV1k(meshGeometry3D3, point3D4, point3D_3, double_);
		o50ijqU6Y9O(model3DGroup_0, meshGeometry3D3, Color.FromRgb(30, 136, 229));
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		oeWijOE3QIp(meshGeometry3D4, point3D, num7 * 1.6);
		o50ijqU6Y9O(model3DGroup_0, meshGeometry3D4, Color.FromRgb(byte.MaxValue, 215, 0));
	}

	private static void iWyij7KHV1k(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0)
	{
		Vector3D vector3D = point3D_1 - point3D_0;
		if (vector3D.Length >= 1E-06)
		{
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			Vector3D vector3D3 = Vector3D.CrossProduct(vector3D, vector3D2);
			vector3D3.Normalize();
			int count = meshGeometry3D_0.Positions.Count;
			meshGeometry3D_0.Positions.Add(point3D_1);
			meshGeometry3D_0.Normals.Add(vector3D);
			int count2 = meshGeometry3D_0.Positions.Count;
			meshGeometry3D_0.Positions.Add(point3D_0);
			meshGeometry3D_0.Normals.Add(-vector3D);
			int count3 = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < 12; i++)
			{
				double num = (double)i * 2.0 * Math.PI / 12.0;
				Vector3D vector3D4 = vector3D2 * Math.Cos(num) + vector3D3 * Math.Sin(num);
				vector3D4.Normalize();
				meshGeometry3D_0.Positions.Add(point3D_0 + vector3D4 * double_0);
				meshGeometry3D_0.Normals.Add(vector3D4);
			}
			for (int j = 0; j < 12; j++)
			{
				int num2 = (j + 1) % 12;
				meshGeometry3D_0.TriangleIndices.Add(count);
				meshGeometry3D_0.TriangleIndices.Add(count3 + j);
				meshGeometry3D_0.TriangleIndices.Add(count3 + num2);
				meshGeometry3D_0.TriangleIndices.Add(count2);
				meshGeometry3D_0.TriangleIndices.Add(count3 + num2);
				meshGeometry3D_0.TriangleIndices.Add(count3 + j);
			}
		}
	}

	private static void oeWijOE3QIp(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, double double_0)
	{
		int count = meshGeometry3D_0.Positions.Count;
		for (int i = 0; i <= 6; i++)
		{
			double num = (double)i * Math.PI / 6.0;
			double num2 = Math.Sin(num);
			double z = Math.Cos(num);
			for (int j = 0; j <= 12; j++)
			{
				double num3 = (double)j * 2.0 * Math.PI / 12.0;
				double num4 = Math.Sin(num3);
				double num5 = Math.Cos(num3);
				Vector3D vector3D = new Vector3D(num2 * num5, num2 * num4, z);
				meshGeometry3D_0.Positions.Add(point3D_0 + vector3D * double_0);
				meshGeometry3D_0.Normals.Add(vector3D);
			}
		}
		for (int k = 0; k < 6; k++)
		{
			for (int l = 0; l < 12; l++)
			{
				int num6 = count + k * 13 + l;
				int num7 = num6 + 12 + 1;
				meshGeometry3D_0.TriangleIndices.Add(num6);
				meshGeometry3D_0.TriangleIndices.Add(num7);
				meshGeometry3D_0.TriangleIndices.Add(num6 + 1);
				meshGeometry3D_0.TriangleIndices.Add(num7);
				meshGeometry3D_0.TriangleIndices.Add(num7 + 1);
				meshGeometry3D_0.TriangleIndices.Add(num6 + 1);
			}
		}
	}

	private static void o50ijqU6Y9O(Model3DGroup model3DGroup_0, object object_1, Color color_0)
	{
		if (((MeshGeometry3D)object_1).Positions.Count != 0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(solidColorBrush));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 40.0));
			((Freezable)object_1).Freeze();
			((Freezable)materialGroup).Freeze();
			model3DGroup_0.Children.Add(new GeometryModel3D((Geometry3D)object_1, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
	}

	internal static bool IbSVsmwzyt5x2RgvXTxp()
	{
		return vWSP6JwzI51BweYypRS5 == null;
	}
}
