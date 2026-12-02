using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class ModalResponseSpectrumResult
{
	[CompilerGenerated]
	private List<ModalModeResult> NpIxlOVbh7t = new List<ModalModeResult>();

	[CompilerGenerated]
	private List<ModalModeResult> MwTxlqeyI17 = new List<ModalModeResult>();

	[CompilerGenerated]
	private List<SrssStoryResult> dyTxlgbFTH9 = new List<SrssStoryResult>();

	[CompilerGenerated]
	private List<SrssStoryResult> T6Axla20q7N = new List<SrssStoryResult>();

	internal static object FEM7VT6C4ubP8ZDc4IPh;

	public List<ModalModeResult> ModesX
	{
		[CompilerGenerated]
		get
		{
			return NpIxlOVbh7t;
		}
		[CompilerGenerated]
		set
		{
			NpIxlOVbh7t = value;
		}
	}

	public List<ModalModeResult> ModesY
	{
		[CompilerGenerated]
		get
		{
			return MwTxlqeyI17;
		}
		[CompilerGenerated]
		set
		{
			MwTxlqeyI17 = value;
		}
	}

	public int ConsideredModesCountX => ModesX.Count;

	public int ConsideredModesCountY => ModesY.Count;

	public List<SrssStoryResult> SrssStoriesX
	{
		[CompilerGenerated]
		get
		{
			return dyTxlgbFTH9;
		}
		[CompilerGenerated]
		set
		{
			dyTxlgbFTH9 = value;
		}
	}

	public List<SrssStoryResult> SrssStoriesY
	{
		[CompilerGenerated]
		get
		{
			return T6Axla20q7N;
		}
		[CompilerGenerated]
		set
		{
			T6Axla20q7N = value;
		}
	}

	internal static bool yZccmr6CohQX5xxsKCwh()
	{
		return FEM7VT6C4ubP8ZDc4IPh == null;
	}
}
