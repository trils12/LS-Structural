using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

internal static class SolidMeshTriangulator
{
	private static object lvxNWlwWcGfINQZbOVoV;

	internal static PreviewMeshData pDaLh2Qry1P(GeometryObject geometryObject_0)
	{
		List<Solid> list = new List<Solid>();
		if (geometryObject_0 != null)
		{
			list.Add((Solid)geometryObject_0);
		}
		return luaLhfyp2vp(list);
	}

	internal static PreviewMeshData luaLhfyp2vp(List<Solid> list_0)
	{
		PreviewMeshData previewMeshData2 = new PreviewMeshData
		{
			MinX = double.MaxValue,
			MinY = double.MaxValue,
			MinZ = double.MaxValue,
			MaxX = double.MinValue,
			MaxY = double.MinValue,
			MaxZ = double.MinValue
		};
		if (list_0 != null)
		{
			foreach (Solid item in list_0)
			{
				if (item == null)
				{
					continue;
				}
				foreach (Face face in item.Faces)
				{
					Mesh mesh;
					try
					{
						mesh = face.Triangulate(0.5);
					}
					catch (Exception ex)
					{
						SubcategoryPainterLogger.Error("Khong tam giac hoa duoc mot mat", ex);
						continue;
					}
					if (mesh == null)
					{
						continue;
					}
					int num = previewMeshData2.Vertices.Count / 3;
					for (int i = 0; i < mesh.Vertices.Count; i++)
					{
						XYZ xYZ = mesh.Vertices[i];
						previewMeshData2.Vertices.Add(xYZ.X);
						previewMeshData2.Vertices.Add(xYZ.Y);
						previewMeshData2.Vertices.Add(xYZ.Z);
						if (!(xYZ.X >= previewMeshData2.MinX))
						{
							previewMeshData2.MinX = xYZ.X;
						}
						if (!(xYZ.Y >= previewMeshData2.MinY))
						{
							previewMeshData2.MinY = xYZ.Y;
						}
						if (!(xYZ.Z >= previewMeshData2.MinZ))
						{
							previewMeshData2.MinZ = xYZ.Z;
						}
						if (!(xYZ.X <= previewMeshData2.MaxX))
						{
							previewMeshData2.MaxX = xYZ.X;
						}
						if (!(xYZ.Y <= previewMeshData2.MaxY))
						{
							previewMeshData2.MaxY = xYZ.Y;
						}
						if (!(xYZ.Z <= previewMeshData2.MaxZ))
						{
							previewMeshData2.MaxZ = xYZ.Z;
						}
					}
					for (int j = 0; j < mesh.NumTriangles; j++)
					{
						MeshTriangle meshTriangle = mesh.get_Triangle(j);
						previewMeshData2.Triangles.Add(num + (int)meshTriangle.get_Index(0));
						previewMeshData2.Triangles.Add(num + (int)meshTriangle.get_Index(1));
						previewMeshData2.Triangles.Add(num + (int)meshTriangle.get_Index(2));
					}
				}
			}
			if (previewMeshData2.IsEmpty)
			{
				double num2 = 0.0;
				previewMeshData2.MinZ = 0.0;
				double minY = num2;
				double minX = 0.0;
				previewMeshData2.MinY = minY;
				previewMeshData2.MinX = minX;
				num2 = 0.0;
				previewMeshData2.MaxZ = 0.0;
				double maxY = num2;
				minX = 0.0;
				previewMeshData2.MaxY = maxY;
				previewMeshData2.MaxX = minX;
			}
			return previewMeshData2;
		}
		return previewMeshData2;
	}

	internal static bool qNhmQewWTlMNaIfHmOSs()
	{
		return lvxNWlwWcGfINQZbOVoV == null;
	}
}
