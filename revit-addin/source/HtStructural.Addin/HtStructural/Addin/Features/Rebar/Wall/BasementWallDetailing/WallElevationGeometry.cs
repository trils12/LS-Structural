using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public sealed class WallElevationGeometry
{
	internal static object tOJ7mWwFsuHXdgonlS2k;

	public Autodesk.Revit.DB.Wall WallElement { get; set; }

	public bool IsProfileEdited { get; set; }

	public double BaseZ { get; set; }

	public double TopZMax { get; set; }

	public double Length { get; set; }

	public double Thickness { get; set; }

	public XYZ WallOrigin { get; set; }

	public XYZ WallDir { get; set; }

	public XYZ WallNormal { get; set; }

	public IList<Curve> ElevationBoundaryCurves { get; set; } = new List<Curve>();

	public List<XYZ> ElevationVertices2D { get; set; } = new List<XYZ>();

	public List<ConstraintFaceInfo> TopConstraintFaces { get; set; } = new List<ConstraintFaceInfo>();

	public List<ConstraintFaceInfo> BottomConstraintFaces { get; set; } = new List<ConstraintFaceInfo>();

	public Face FindTopConstraintFace(double stationU)
	{
		if (TopConstraintFaces == null || TopConstraintFaces.Count == 0)
		{
			return null;
		}
		if (TopConstraintFaces.Count != 1)
		{
			Line curve = Line.CreateUnbound(WallOrigin + WallDir * stationU + XYZ.BasisZ * (BaseZ - 5.0), XYZ.BasisZ);
			foreach (ConstraintFaceInfo topConstraintFace in TopConstraintFaces)
			{
				Face face = topConstraintFace.Face;
				if (face == null)
				{
					continue;
				}
				try
				{
					if (face.Intersect(curve, out var results) != SetComparisonResult.Overlap || results == null || results.Size <= 0)
					{
						continue;
					}
					return face;
				}
				catch
				{
				}
			}
			return TopConstraintFaces.FirstOrDefault()?.Face;
		}
		return TopConstraintFaces[0].Face;
	}

	public Face FindBottomConstraintFace(double stationU)
	{
		if (BottomConstraintFaces != null && BottomConstraintFaces.Count != 0)
		{
			if (BottomConstraintFaces.Count != 1)
			{
				Line curve = Line.CreateUnbound(WallOrigin + WallDir * stationU + XYZ.BasisZ * (TopZMax + 5.0), -XYZ.BasisZ);
				foreach (ConstraintFaceInfo bottomConstraintFace in BottomConstraintFaces)
				{
					Face face = bottomConstraintFace.Face;
					if (face == null)
					{
						continue;
					}
					try
					{
						if (face.Intersect(curve, out var results) != SetComparisonResult.Overlap || results == null || results.Size <= 0)
						{
							continue;
						}
						return face;
					}
					catch
					{
					}
				}
				return BottomConstraintFaces.FirstOrDefault()?.Face;
			}
			return BottomConstraintFaces[0].Face;
		}
		return null;
	}

	internal static bool uc08OkwFHXVZEk0YWKq8()
	{
		return tOJ7mWwFsuHXdgonlS2k == null;
	}
}
