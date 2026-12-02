using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseCommitSnapshot
{
	[CompilerGenerated]
	private readonly DraftProjectId srLMVOExVhB;

	[CompilerGenerated]
	private readonly string WXRMVq5yeo2;

	[CompilerGenerated]
	private readonly DateTime Ud9MVgTRl1P;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftLevel> zf1MVa0YvVR;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftGrid> YTHMVKxC7EQ;

	[CompilerGenerated]
	private readonly IReadOnlyList<SectionProfile> D1rMVEXHOPZ;

	[CompilerGenerated]
	private readonly IReadOnlyList<StructuralElement> FQWMV4tnJUK;

	[CompilerGenerated]
	private readonly DraftBoundary? mH4MVoD2ekE;

	[CompilerGenerated]
	private readonly string? dSRMVkkRvEJ;

	[CompilerGenerated]
	private readonly string? mJBMVAqRJ2m;

	[CompilerGenerated]
	private readonly string? xRVMVF4xXGn;

	[CompilerGenerated]
	private readonly string? HRUMVYSRov6;

	[CompilerGenerated]
	private readonly string? X0MMVdh64sX;

	[CompilerGenerated]
	private readonly bool nbuMVpaF8GM;

	[CompilerGenerated]
	private readonly double CscMVtoANax;

	internal static object? YAqsmRQyhrnP8j5cbH6T;

	public DraftProjectId ProjectId
	{
		[CompilerGenerated]
		get
		{
			return srLMVOExVhB;
		}
	}

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return WXRMVq5yeo2;
		}
	}

	public DateTime CreatedAtUtc
	{
		[CompilerGenerated]
		get
		{
			return Ud9MVgTRl1P;
		}
	}

	public IReadOnlyList<DraftLevel> Levels
	{
		[CompilerGenerated]
		get
		{
			return zf1MVa0YvVR;
		}
	}

	public IReadOnlyList<DraftGrid> Grids
	{
		[CompilerGenerated]
		get
		{
			return YTHMVKxC7EQ;
		}
	}

	public IReadOnlyList<SectionProfile> Sections
	{
		[CompilerGenerated]
		get
		{
			return D1rMVEXHOPZ;
		}
	}

	public IReadOnlyList<StructuralElement> Elements
	{
		[CompilerGenerated]
		get
		{
			return FQWMV4tnJUK;
		}
	}

	public DraftBoundary? SiteBoundary
	{
		[CompilerGenerated]
		get
		{
			return mH4MVoD2ekE;
		}
	}

	public string? DefaultColumnFamily
	{
		[CompilerGenerated]
		get
		{
			return dSRMVkkRvEJ;
		}
	}

	public string? DefaultBeamFamily
	{
		[CompilerGenerated]
		get
		{
			return mJBMVAqRJ2m;
		}
	}

	public string? DefaultFoundationFamily
	{
		[CompilerGenerated]
		get
		{
			return xRVMVF4xXGn;
		}
	}

	public string? DefaultFloorType
	{
		[CompilerGenerated]
		get
		{
			return HRUMVYSRov6;
		}
	}

	public string? DefaultWallType
	{
		[CompilerGenerated]
		get
		{
			return X0MMVdh64sX;
		}
	}

	public bool EnableStructuralOffset
	{
		[CompilerGenerated]
		get
		{
			return nbuMVpaF8GM;
		}
	}

	public double StructuralOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return CscMVtoANax;
		}
	}

	public TownhouseCommitSnapshot(DraftDocument document, string? string_6 = null, string? string_7 = null, string? string_8 = null, string? string_9 = null, string? string_10 = null, bool bool_1 = false, double double_1 = 50.0)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		srLMVOExVhB = document.Id;
		WXRMVq5yeo2 = document.Name;
		zf1MVa0YvVR = Copy(document.Levels);
		YTHMVKxC7EQ = Copy(document.Grids);
		D1rMVEXHOPZ = Copy(document.Sections);
		FQWMV4tnJUK = Copy(document.Elements);
		mH4MVoD2ekE = document.SiteBoundary;
		Ud9MVgTRl1P = DateTime.UtcNow;
		dSRMVkkRvEJ = string_6;
		mJBMVAqRJ2m = string_7;
		xRVMVF4xXGn = string_8;
		HRUMVYSRov6 = string_9;
		X0MMVdh64sX = string_10;
		nbuMVpaF8GM = bool_1;
		CscMVtoANax = double_1;
	}

	private static IReadOnlyList<T> Copy<T>(IEnumerable<T> source)
	{
		return new ReadOnlyCollection<T>(source.ToList());
	}

	internal static bool uVCEGoQywtbfLe9v3cCI()
	{
		return YAqsmRQyhrnP8j5cbH6T == null;
	}
}
