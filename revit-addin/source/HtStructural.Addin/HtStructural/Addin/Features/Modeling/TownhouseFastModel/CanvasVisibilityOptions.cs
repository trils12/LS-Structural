using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasVisibilityOptions : INotifyPropertyChanged, IEquatable<CanvasVisibilityOptions>
{
	private bool DOslotwr3J8 = true;

	private bool ihIlozKOGgs = true;

	private bool fmllkV3eMhZ;

	private bool yjulkngcv8m = true;

	private bool DcZlksnq8g4 = true;

	private bool YDDlkHE7fOr = true;

	private bool u5DlkUVuHEH = true;

	private bool X87lkLIaTmH = true;

	private bool miGlkCy8qvv = true;

	private bool dydlkicqMQI = true;

	private bool NF5lke9oUFK = true;

	private bool GntlklGPiaH = true;

	private bool SutlkMx8kRM = true;

	private bool xs3lk9y6ddZ = true;

	private bool rDnlkxNo3tU = true;

	private bool zJ3lkmv4lKZ = true;

	private bool N52lkjPRpqx = true;

	private double BA8lkNcFkhd = 9.5;

	private static object? tZ7uusQ2JIpH6nLZDAeJ;

	public bool ShowGrids
	{
		get
		{
			return DOslotwr3J8;
		}
		set
		{
			if (DOslotwr3J8 != value)
			{
				DOslotwr3J8 = value;
				Ku4lodbpU4P("ShowGrids");
			}
		}
	}

	public bool ShowColumns
	{
		get
		{
			return ihIlozKOGgs;
		}
		set
		{
			if (ihIlozKOGgs != value)
			{
				ihIlozKOGgs = value;
				Ku4lodbpU4P("ShowColumns");
			}
		}
	}

	public bool ShowColumnsBelow
	{
		get
		{
			return fmllkV3eMhZ;
		}
		set
		{
			if (fmllkV3eMhZ != value)
			{
				fmllkV3eMhZ = value;
				Ku4lodbpU4P("ShowColumnsBelow");
			}
		}
	}

	public bool ShowBeams
	{
		get
		{
			return yjulkngcv8m;
		}
		set
		{
			if (yjulkngcv8m != value)
			{
				yjulkngcv8m = value;
				Ku4lodbpU4P("ShowBeams");
			}
		}
	}

	public bool ShowWalls
	{
		get
		{
			return DcZlksnq8g4;
		}
		set
		{
			if (DcZlksnq8g4 != value)
			{
				DcZlksnq8g4 = value;
				Ku4lodbpU4P("ShowWalls");
			}
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return YDDlkHE7fOr;
		}
		set
		{
			if (YDDlkHE7fOr != value)
			{
				YDDlkHE7fOr = value;
				Ku4lodbpU4P("ShowSlabs");
			}
		}
	}

	public bool ShowOpenings
	{
		get
		{
			return u5DlkUVuHEH;
		}
		set
		{
			if (u5DlkUVuHEH != value)
			{
				u5DlkUVuHEH = value;
				Ku4lodbpU4P("ShowOpenings");
			}
		}
	}

	public bool ShowFoundations
	{
		get
		{
			return X87lkLIaTmH;
		}
		set
		{
			if (X87lkLIaTmH != value)
			{
				X87lkLIaTmH = value;
				Ku4lodbpU4P("ShowFoundations");
			}
		}
	}

	public bool ShowSiteBoundary
	{
		get
		{
			return miGlkCy8qvv;
		}
		set
		{
			if (miGlkCy8qvv != value)
			{
				miGlkCy8qvv = value;
				Ku4lodbpU4P("ShowSiteBoundary");
			}
		}
	}

	public bool ShowDimensions
	{
		get
		{
			return dydlkicqMQI;
		}
		set
		{
			if (dydlkicqMQI != value)
			{
				dydlkicqMQI = value;
				Ku4lodbpU4P("ShowDimensions");
			}
		}
	}

	public bool ShowTemporaryDimensions
	{
		get
		{
			return NF5lke9oUFK;
		}
		set
		{
			if (NF5lke9oUFK != value)
			{
				NF5lke9oUFK = value;
				Ku4lodbpU4P("ShowTemporaryDimensions");
			}
		}
	}

	public bool ShowLabels
	{
		get
		{
			return GntlklGPiaH;
		}
		set
		{
			if (GntlklGPiaH != value)
			{
				GntlklGPiaH = value;
				Ku4lodbpU4P("ShowLabels");
			}
		}
	}

	public bool ShowColumnLabels
	{
		get
		{
			return SutlkMx8kRM;
		}
		set
		{
			if (SutlkMx8kRM != value)
			{
				SutlkMx8kRM = value;
				Ku4lodbpU4P("ShowColumnLabels");
			}
		}
	}

	public bool ShowBeamLabels
	{
		get
		{
			return xs3lk9y6ddZ;
		}
		set
		{
			if (xs3lk9y6ddZ != value)
			{
				xs3lk9y6ddZ = value;
				Ku4lodbpU4P("ShowBeamLabels");
			}
		}
	}

	public bool ShowWallLabels
	{
		get
		{
			return rDnlkxNo3tU;
		}
		set
		{
			if (rDnlkxNo3tU != value)
			{
				rDnlkxNo3tU = value;
				Ku4lodbpU4P("ShowWallLabels");
			}
		}
	}

	public bool ShowSlabLabels
	{
		get
		{
			return zJ3lkmv4lKZ;
		}
		set
		{
			if (zJ3lkmv4lKZ != value)
			{
				zJ3lkmv4lKZ = value;
				Ku4lodbpU4P("ShowSlabLabels");
			}
		}
	}

	public bool ShowFoundationLabels
	{
		get
		{
			return N52lkjPRpqx;
		}
		set
		{
			if (N52lkjPRpqx != value)
			{
				N52lkjPRpqx = value;
				Ku4lodbpU4P("ShowFoundationLabels");
			}
		}
	}

	public double LabelFontSize
	{
		get
		{
			return BA8lkNcFkhd;
		}
		set
		{
			double num = Math.Max(6.0, Math.Min(24.0, value));
			if (Math.Abs(BA8lkNcFkhd - num) > 0.01)
			{
				BA8lkNcFkhd = num;
				Ku4lodbpU4P("LabelFontSize");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void Ku4lodbpU4P([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public bool IsVisible(CanvasPrimitiveKind kind)
	{
		return kind switch
		{
			CanvasPrimitiveKind.Foundation => ShowFoundations, 
			CanvasPrimitiveKind.Grid => ShowGrids, 
			CanvasPrimitiveKind.SiteBoundary => ShowSiteBoundary, 
			CanvasPrimitiveKind.Column => ShowColumns, 
			CanvasPrimitiveKind.Beam => ShowBeams, 
			CanvasPrimitiveKind.Wall => ShowWalls, 
			CanvasPrimitiveKind.Slab => ShowSlabs, 
			CanvasPrimitiveKind.Opening => ShowOpenings, 
			_ => true, 
		};
	}

	public CanvasVisibilityOptions Yadlophc22X()
	{
		return new CanvasVisibilityOptions
		{
			ShowGrids = ShowGrids,
			ShowColumns = ShowColumns,
			ShowColumnsBelow = ShowColumnsBelow,
			ShowBeams = ShowBeams,
			ShowWalls = ShowWalls,
			ShowSlabs = ShowSlabs,
			ShowOpenings = ShowOpenings,
			ShowFoundations = ShowFoundations,
			ShowSiteBoundary = ShowSiteBoundary,
			ShowDimensions = ShowDimensions,
			ShowTemporaryDimensions = ShowTemporaryDimensions,
			ShowLabels = ShowLabels,
			ShowColumnLabels = ShowColumnLabels,
			ShowBeamLabels = ShowBeamLabels,
			ShowWallLabels = ShowWallLabels,
			ShowSlabLabels = ShowSlabLabels,
			ShowFoundationLabels = ShowFoundationLabels,
			LabelFontSize = LabelFontSize
		};
	}

	public bool Equals(CanvasVisibilityOptions? other)
	{
		if (other != null)
		{
			if (ShowGrids != other.ShowGrids || ShowColumns != other.ShowColumns || ShowColumnsBelow != other.ShowColumnsBelow || ShowBeams != other.ShowBeams || ShowWalls != other.ShowWalls || ShowSlabs != other.ShowSlabs || ShowOpenings != other.ShowOpenings || ShowFoundations != other.ShowFoundations || ShowSiteBoundary != other.ShowSiteBoundary || ShowDimensions != other.ShowDimensions || ShowTemporaryDimensions != other.ShowTemporaryDimensions || ShowLabels != other.ShowLabels || ShowColumnLabels != other.ShowColumnLabels || ShowBeamLabels != other.ShowBeamLabels || ShowWallLabels != other.ShowWallLabels || ShowSlabLabels != other.ShowSlabLabels || ShowFoundationLabels != other.ShowFoundationLabels)
			{
				return false;
			}
			return Math.Abs(LabelFontSize - other.LabelFontSize) < 0.01;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is CanvasVisibilityOptions other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((((((((((((((527 + ShowGrids.GetHashCode()) * 31 + ShowColumns.GetHashCode()) * 31 + ShowColumnsBelow.GetHashCode()) * 31 + ShowBeams.GetHashCode()) * 31 + ShowWalls.GetHashCode()) * 31 + ShowSlabs.GetHashCode()) * 31 + ShowOpenings.GetHashCode()) * 31 + ShowFoundations.GetHashCode()) * 31 + ShowSiteBoundary.GetHashCode()) * 31 + ShowDimensions.GetHashCode()) * 31 + ShowTemporaryDimensions.GetHashCode()) * 31 + ShowLabels.GetHashCode()) * 31 + ShowColumnLabels.GetHashCode()) * 31 + ShowBeamLabels.GetHashCode()) * 31 + ShowWallLabels.GetHashCode()) * 31 + ShowSlabLabels.GetHashCode()) * 31 + ShowFoundationLabels.GetHashCode()) * 31 + LabelFontSize.GetHashCode();
	}

	internal static bool bHF7kSQ2DJrR8Od8GFng()
	{
		return tZ7uusQ2JIpH6nLZDAeJ == null;
	}
}
