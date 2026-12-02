using System;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasHitTester
{
	private readonly CanvasSpatialIndex pbDlAD6b2I3;

	internal static object ADCYRaQ2OtS5quI9dtUh;

	public CanvasHitTester(CanvasSpatialIndex canvasSpatialIndex_1)
	{
		pbDlAD6b2I3 = canvasSpatialIndex_1 ?? throw new ArgumentNullException("index");
	}

	public CanvasHitResult? OJWlAPOkCoP(ScreenPoint screenPoint_0, CanvasViewport transform, double double_0 = 8.0, CanvasVisibilityOptions? canvasVisibilityOptions_0 = null)
	{
		if (transform != null)
		{
			if (double_0 >= 0.0)
			{
				DraftPoint Ef0J2UwnK2L = transform.a4PlA7NOSCO(screenPoint_0);
				double tmlJ2LYHDl2 = double_0 / transform.Scale;
				DraftBounds ttgwUOlArLKfEsVgoBqG_ = new DraftBounds(Ef0J2UwnK2L.X, Ef0J2UwnK2L.Y, Ef0J2UwnK2L.X, Ef0J2UwnK2L.Y).c1ulA0NWyau(tmlJ2LYHDl2);
				return (from primitive in pbDlAD6b2I3.D2Jl41LfoLR(ttgwUOlArLKfEsVgoBqG_)
					where canvasVisibilityOptions_0 == null || canvasVisibilityOptions_0.IsVisible(primitive.Kind)
					select new CanvasHitResult(primitive, Ef0J2UwnK2L, fOAlARDLYor(primitive, Ef0J2UwnK2L)) into result
					where result.DistanceMm <= tmlJ2LYHDl2
					orderby Priority(result.Primitive.Kind), result.DistanceMm
					select result).FirstOrDefault();
			}
			throw new ArgumentOutOfRangeException("tolerancePixels");
		}
		throw new ArgumentNullException("transform");
	}

	private static double fOAlARDLYor(CanvasPrimitive canvasPrimitive_0, DraftPoint draftPoint_0)
	{
		if (!canvasPrimitive_0.IsDisplayClosed)
		{
			if (canvasPrimitive_0.DisplayPoints.Count != 1)
			{
				return new DraftSegment(canvasPrimitive_0.DisplayPoints[0], canvasPrimitive_0.DisplayPoints[1]).p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0);
			}
			return qU2lAJnGdum(canvasPrimitive_0.Bounds, draftPoint_0);
		}
		DraftPolygon WMAJ2e2K9gX = new DraftPolygon(canvasPrimitive_0.DisplayPoints);
		if (!WMAJ2e2K9gX.Contains(draftPoint_0))
		{
			return Enumerable.Range(0, WMAJ2e2K9gX.Count).Min((int index) => WMAJ2e2K9gX.wEElaHyrRgk(index).p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0));
		}
		return 0.0;
	}

	private static double qU2lAJnGdum(DraftBounds draftBounds_0, DraftPoint draftPoint_0)
	{
		double num = Math.Max(Math.Max(draftBounds_0.MinX - draftPoint_0.X, 0.0), draftPoint_0.X - draftBounds_0.MaxX);
		double num2 = Math.Max(Math.Max(draftBounds_0.MinY - draftPoint_0.Y, 0.0), draftPoint_0.Y - draftBounds_0.MaxY);
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static int Priority(CanvasPrimitiveKind kind)
	{
		switch (kind)
		{
		case CanvasPrimitiveKind.Column:
		case CanvasPrimitiveKind.Foundation:
			return 1;
		default:
			return 5;
		case CanvasPrimitiveKind.Opening:
			return 0;
		case CanvasPrimitiveKind.Beam:
		case CanvasPrimitiveKind.Wall:
			return 2;
		case CanvasPrimitiveKind.Slab:
			return 3;
		case CanvasPrimitiveKind.SiteBoundary:
			return 4;
		}
	}

	internal static bool obuscaQ2q1UOgVg1KOG3()
	{
		return ADCYRaQ2OtS5quI9dtUh == null;
	}
}
