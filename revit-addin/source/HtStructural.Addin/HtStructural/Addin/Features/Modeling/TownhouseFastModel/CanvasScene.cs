using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasScene
{
	[CompilerGenerated]
	private readonly IReadOnlyList<CanvasPrimitive> pBfloSUHa9c;

	[CompilerGenerated]
	private readonly DraftBounds s31loWKAS6S;

	[CompilerGenerated]
	private readonly LinkUnderlayData? FMBlo8vEVFb;

	[CompilerGenerated]
	private readonly UnderlayVisibilityOptions? aBOlo5IUcNt;

	[CompilerGenerated]
	private readonly CadUnderlayData? vnglouDXfAA;

	[CompilerGenerated]
	private readonly CadUnderlayOptions? VMdlo1EvBvd;

	public IReadOnlyList<CanvasPrimitive> Primitives
	{
		[CompilerGenerated]
		get
		{
			return pBfloSUHa9c;
		}
	}

	public DraftBounds Bounds
	{
		[CompilerGenerated]
		get
		{
			return s31loWKAS6S;
		}
	}

	public LinkUnderlayData? UnderlayData
	{
		[CompilerGenerated]
		get
		{
			return FMBlo8vEVFb;
		}
	}

	public UnderlayVisibilityOptions? UnderlayOptions
	{
		[CompilerGenerated]
		get
		{
			return aBOlo5IUcNt;
		}
	}

	public CadUnderlayData? CadUnderlayData
	{
		[CompilerGenerated]
		get
		{
			return vnglouDXfAA;
		}
	}

	public CadUnderlayOptions? CadUnderlayOptions
	{
		[CompilerGenerated]
		get
		{
			return VMdlo1EvBvd;
		}
	}

	public CanvasScene(IEnumerable<CanvasPrimitive> primitives, DraftBounds draftBounds_1, LinkUnderlayData? linkUnderlayData_1 = null, UnderlayVisibilityOptions? underlayVisibilityOptions_1 = null, CadUnderlayData? cadUnderlayData_1 = null, CadUnderlayOptions? cadUnderlayOptions_1 = null)
	{
		if (primitives == null)
		{
			throw new ArgumentNullException("primitives");
		}
		pBfloSUHa9c = new ReadOnlyCollection<CanvasPrimitive>(primitives.ToList());
		s31loWKAS6S = draftBounds_1;
		FMBlo8vEVFb = linkUnderlayData_1;
		aBOlo5IUcNt = underlayVisibilityOptions_1;
		vnglouDXfAA = cadUnderlayData_1;
		VMdlo1EvBvd = cadUnderlayOptions_1;
	}
}
