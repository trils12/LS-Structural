using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasPrimitive
{
	[CompilerGenerated]
	private readonly DraftEntityId VJ4loQAuNZf;

	[CompilerGenerated]
	private readonly CanvasPrimitiveKind dGtlo6sZEOj;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> ovMlorYAsW2;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> eoCloXi4OC8;

	[CompilerGenerated]
	private readonly DraftBounds Hiklo0jI04w;

	[CompilerGenerated]
	private readonly string? MiAlo2wUbyA;

	[CompilerGenerated]
	private readonly double zK9lofXdN1B;

	internal static object XD4qulQ2mCOwJjymxpGg;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return VJ4loQAuNZf;
		}
	}

	public CanvasPrimitiveKind Kind
	{
		[CompilerGenerated]
		get
		{
			return dGtlo6sZEOj;
		}
	}

	public IReadOnlyList<DraftPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return ovMlorYAsW2;
		}
	}

	public IReadOnlyList<DraftPoint> DisplayPoints
	{
		[CompilerGenerated]
		get
		{
			return eoCloXi4OC8;
		}
	}

	public IReadOnlyList<DraftPoint> Footprint => DisplayPoints;

	public DraftBounds Bounds
	{
		[CompilerGenerated]
		get
		{
			return Hiklo0jI04w;
		}
	}

	public string? Label
	{
		[CompilerGenerated]
		get
		{
			return MiAlo2wUbyA;
		}
	}

	public double BaseOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return zK9lofXdN1B;
		}
	}

	public bool IsClosed
	{
		get
		{
			if (Kind == CanvasPrimitiveKind.SiteBoundary || Kind == CanvasPrimitiveKind.Slab)
			{
				return true;
			}
			return Kind == CanvasPrimitiveKind.Opening;
		}
	}

	public bool IsDisplayClosed
	{
		get
		{
			if (IsClosed || Kind == CanvasPrimitiveKind.Column || Kind == CanvasPrimitiveKind.Beam || Kind == CanvasPrimitiveKind.Wall)
			{
				return true;
			}
			return Kind == CanvasPrimitiveKind.Foundation;
		}
	}

	public CanvasPrimitive(DraftEntityId draftEntityId_1, CanvasPrimitiveKind canvasPrimitiveKind_1, IEnumerable<DraftPoint> points, DraftBounds draftBounds_1, IEnumerable<DraftPoint>? ienumerable_0 = null, string? string_1 = null, double double_1 = 0.0)
	{
		if (!draftEntityId_1.IsEmpty)
		{
			if (points != null)
			{
				List<DraftPoint> list = points.ToList();
				if (list.Count != 0)
				{
					VJ4loQAuNZf = draftEntityId_1;
					dGtlo6sZEOj = canvasPrimitiveKind_1;
					ovMlorYAsW2 = new ReadOnlyCollection<DraftPoint>(list);
					eoCloXi4OC8 = new ReadOnlyCollection<DraftPoint>((ienumerable_0 ?? list).ToList());
					Hiklo0jI04w = draftBounds_1;
					MiAlo2wUbyA = string_1;
					zK9lofXdN1B = double_1;
					return;
				}
				throw new ArgumentException("Canvas primitive phai co geometry.", "points");
			}
			throw new ArgumentNullException("points");
		}
		throw new ArgumentException("Canvas primitive ID khong duoc rong.", "id");
	}

	internal static bool meGWscQ2jfxmqQ6hftfk()
	{
		return XD4qulQ2mCOwJjymxpGg == null;
	}
}
