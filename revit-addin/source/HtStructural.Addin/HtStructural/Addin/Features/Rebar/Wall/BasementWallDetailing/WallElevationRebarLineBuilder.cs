using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public sealed class WallElevationRebarLineBuilder
{
	private const double Tolerance = 1E-05;

	internal static object axI7xRwFjMJVpFR1N1l5;

	public WallVerticalRebarLine EqaCSOVrXAd(WallElevationGeometry wallElevationGeometry_0, double double_0, double double_1, double double_2)
	{
		if (wallElevationGeometry_0 == null || wallElevationGeometry_0.ElevationVertices2D == null || wallElevationGeometry_0.ElevationVertices2D.Count < 3)
		{
			return new WallVerticalRebarLine
			{
				StationU = double_0,
				ZBottom = double_1,
				ZTop = double_2,
				BottomPointWorld = ((wallElevationGeometry_0 == null) ? XYZ.Zero : new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, double_1)),
				TopPointWorld = ((wallElevationGeometry_0 == null) ? XYZ.Zero : new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, double_2))
			};
		}
		List<XYZ> elevationVertices2D = wallElevationGeometry_0.ElevationVertices2D;
		int count = elevationVertices2D.Count;
		List<double> list = new List<double>();
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			double x = elevationVertices2D[i].X;
			double y = elevationVertices2D[i].Y;
			double x2 = elevationVertices2D[index].X;
			double y2 = elevationVertices2D[index].Y;
			double num = Math.Min(x, x2);
			double num2 = Math.Max(x, x2);
			if (double_0 < num - 1E-05 || !(double_0 <= num2 + 1E-05))
			{
				continue;
			}
			if (Math.Abs(x2 - x) > 1E-09)
			{
				double num3 = (double_0 - x) / (x2 - x);
				if (num3 >= -1E-05 && num3 <= 1.00001)
				{
					double item = y + num3 * (y2 - y);
					list.Add(item);
				}
			}
			else
			{
				list.Add(y);
				list.Add(y2);
			}
		}
		if (list.Count >= 2)
		{
			double num4 = list.Min();
			double num5 = list.Max();
			return new WallVerticalRebarLine
			{
				StationU = double_0,
				ZBottom = num4,
				ZTop = num5,
				BottomPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, num4),
				TopPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, num5)
			};
		}
		return new WallVerticalRebarLine
		{
			StationU = double_0,
			ZBottom = double_1,
			ZTop = double_2,
			BottomPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, double_1),
			TopPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_0, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_0, double_2)
		};
	}

	public WallHorizontalRebarLine PQyCSqEeU9C(WallElevationGeometry wallElevationGeometry_0, double double_0, double double_1, double double_2)
	{
		if (wallElevationGeometry_0 == null || wallElevationGeometry_0.ElevationVertices2D == null || wallElevationGeometry_0.ElevationVertices2D.Count < 3)
		{
			return new WallHorizontalRebarLine
			{
				ElevationZ = double_0,
				UStart = double_1,
				UEnd = double_2,
				StartPointWorld = ((wallElevationGeometry_0 == null) ? XYZ.Zero : new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_1, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_1, double_0)),
				EndPointWorld = ((wallElevationGeometry_0 != null) ? new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_2, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_2, double_0) : XYZ.Zero)
			};
		}
		List<XYZ> elevationVertices2D = wallElevationGeometry_0.ElevationVertices2D;
		int count = elevationVertices2D.Count;
		List<double> list = new List<double>();
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			double x = elevationVertices2D[i].X;
			double y = elevationVertices2D[i].Y;
			double x2 = elevationVertices2D[index].X;
			double y2 = elevationVertices2D[index].Y;
			double num = Math.Min(y, y2);
			double num2 = Math.Max(y, y2);
			if (double_0 < num - 1E-05 || !(double_0 <= num2 + 1E-05))
			{
				continue;
			}
			if (Math.Abs(y2 - y) <= 1E-09)
			{
				list.Add(x);
				list.Add(x2);
				continue;
			}
			double num3 = (double_0 - y) / (y2 - y);
			if (num3 >= -1E-05 && num3 <= 1.00001)
			{
				double item = x + num3 * (x2 - x);
				list.Add(item);
			}
		}
		if (list.Count < 2)
		{
			return new WallHorizontalRebarLine
			{
				ElevationZ = double_0,
				UStart = double_1,
				UEnd = double_2,
				StartPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_1, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_1, double_0),
				EndPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * double_2, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * double_2, double_0)
			};
		}
		double num4 = list.Min();
		double num5 = list.Max();
		return new WallHorizontalRebarLine
		{
			ElevationZ = double_0,
			UStart = num4,
			UEnd = num5,
			StartPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num4, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num4, double_0),
			EndPointWorld = new XYZ(wallElevationGeometry_0.WallOrigin.X + wallElevationGeometry_0.WallDir.X * num5, wallElevationGeometry_0.WallOrigin.Y + wallElevationGeometry_0.WallDir.Y * num5, double_0)
		};
	}

	public bool du2CSgQ9xE2(WallElevationGeometry wallElevationGeometry_0, double double_0, double double_1, double double_2 = 0.0)
	{
		if (wallElevationGeometry_0 == null || wallElevationGeometry_0.ElevationVertices2D == null || wallElevationGeometry_0.ElevationVertices2D.Count < 3)
		{
			if (double_0 < -1E-05)
			{
				return false;
			}
			return double_0 <= (wallElevationGeometry_0?.Length ?? 100.0) + 1E-05;
		}
		List<XYZ> elevationVertices2D = wallElevationGeometry_0.ElevationVertices2D;
		int count = elevationVertices2D.Count;
		bool flag = false;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			double x = elevationVertices2D[num].X;
			double y = elevationVertices2D[num].Y;
			double x2 = elevationVertices2D[index].X;
			double y2 = elevationVertices2D[index].Y;
			if (y > double_1 != y2 > double_1 && double_0 < (x2 - x) * (double_1 - y) / (y2 - y + 1E-12) + x)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	internal static bool f3RGlXwFN13LKWyH2Er3()
	{
		return axI7xRwFjMJVpFR1N1l5 == null;
	}
}
