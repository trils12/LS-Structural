using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class Stair3DPreviewBuilder
{
	private readonly Dictionary<Color, MeshGeometry3D> infiFv4xhBs = new Dictionary<Color, MeshGeometry3D>();

	private readonly Dictionary<Color, MeshGeometry3D> wo7iFB51eML = new Dictionary<Color, MeshGeometry3D>();

	[CompilerGenerated]
	private Vector3D tauiFGbqW94;

	private static object hYATW6QCoQ44U9el4vEY;

	public Vector3D Offset
	{
		[CompilerGenerated]
		get
		{
			return tauiFGbqW94;
		}
		[CompilerGenerated]
		set
		{
			tauiFGbqW94 = value;
		}
	}

	public bool IsEmpty
	{
		get
		{
			if (infiFv4xhBs.Count == 0)
			{
				return wo7iFB51eML.Count == 0;
			}
			return false;
		}
	}

	private MeshGeometry3D rFEiFPshik8(Color color_0)
	{
		Dictionary<Color, MeshGeometry3D> dictionary = ((color_0.A >= byte.MaxValue) ? infiFv4xhBs : wo7iFB51eML);
		if (!dictionary.TryGetValue(color_0, out var value))
		{
			value = (dictionary[color_0] = new MeshGeometry3D());
		}
		return value;
	}

	public void XTpiFRB1wED(Point3D point3D_0, Point3D point3D_1, double double_0, Color color_0, int int_0 = 8)
	{
		point3D_0 -= Offset;
		point3D_1 -= Offset;
		Vector3D vector = point3D_1 - point3D_0;
		double length = vector.Length;
		if (length >= 1E-06 && double_0 > 0.0)
		{
			vector /= length;
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			MeshGeometry3D meshGeometry3D = rFEiFPshik8(color_0);
			int count = meshGeometry3D.Positions.Count;
			for (int i = 0; i < int_0; i++)
			{
				double num = Math.PI * 2.0 * (double)i / (double)int_0;
				Vector3D vector3D3 = vector3D * Math.Cos(num) + vector3D2 * Math.Sin(num);
				meshGeometry3D.Positions.Add(point3D_0 + vector3D3 * double_0);
				meshGeometry3D.Positions.Add(point3D_1 + vector3D3 * double_0);
				meshGeometry3D.Normals.Add(vector3D3);
				meshGeometry3D.Normals.Add(vector3D3);
			}
			for (int j = 0; j < int_0; j++)
			{
				int num2 = count + 2 * j;
				int value = num2 + 1;
				int num3 = count + 2 * ((j + 1) % int_0);
				int value2 = num3 + 1;
				meshGeometry3D.TriangleIndices.Add(num2);
				meshGeometry3D.TriangleIndices.Add(num3);
				meshGeometry3D.TriangleIndices.Add(value);
				meshGeometry3D.TriangleIndices.Add(value);
				meshGeometry3D.TriangleIndices.Add(num3);
				meshGeometry3D.TriangleIndices.Add(value2);
			}
		}
	}

	public void ppAiFJowiuC(Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3, Color color_0)
	{
		point3D_0 -= Offset;
		point3D_1 -= Offset;
		point3D_2 -= Offset;
		point3D_3 -= Offset;
		Vector3D value = Vector3D.CrossProduct(point3D_1 - point3D_0, point3D_3 - point3D_0);
		if (value.Length >= 1E-09)
		{
			value.Normalize();
			MeshGeometry3D meshGeometry3D = rFEiFPshik8(color_0);
			int count = meshGeometry3D.Positions.Count;
			Point3D[] array = new Point3D[4] { point3D_0, point3D_1, point3D_2, point3D_3 };
			foreach (Point3D value2 in array)
			{
				meshGeometry3D.Positions.Add(value2);
				meshGeometry3D.Normals.Add(value);
			}
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count + 1);
			meshGeometry3D.TriangleIndices.Add(count + 2);
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count + 2);
			meshGeometry3D.TriangleIndices.Add(count + 3);
		}
	}

	public Model3DGroup fHdiFDcuUsY()
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		foreach (KeyValuePair<Color, MeshGeometry3D> infiFv4xhB in infiFv4xhBs)
		{
			model3DGroup.Children.Add(bqiiFb6oVuT(infiFv4xhB.Value, infiFv4xhB.Key, bool_0: false));
		}
		foreach (KeyValuePair<Color, MeshGeometry3D> item in wo7iFB51eML)
		{
			model3DGroup.Children.Add(bqiiFb6oVuT(item.Value, item.Key, bool_0: true));
		}
		((Freezable)model3DGroup).Freeze();
		return model3DGroup;
	}

	private static GeometryModel3D bqiiFb6oVuT(object object_1, Color color_0, bool bool_0)
	{
		((Freezable)object_1).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		Material material;
		if (bool_0)
		{
			material = new DiffuseMaterial(solidColorBrush);
		}
		else
		{
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)((double)(int)color_0.R * 0.35), (byte)((double)(int)color_0.G * 0.35), (byte)((double)(int)color_0.B * 0.35)));
			((Freezable)solidColorBrush2).Freeze();
			material = new MaterialGroup
			{
				Children = 
				{
					(Material)new DiffuseMaterial(solidColorBrush),
					(Material)new EmissiveMaterial(solidColorBrush2)
				}
			};
		}
		((Freezable)material).Freeze();
		GeometryModel3D geometryModel3D = new GeometryModel3D((Geometry3D)object_1, material)
		{
			BackMaterial = material
		};
		((Freezable)geometryModel3D).Freeze();
		return geometryModel3D;
	}

	internal static bool r5ls6GQCkBjulUl8J9eN()
	{
		return hYATW6QCoQ44U9el4vEY == null;
	}
}
