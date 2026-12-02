using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SlabProposal
{
	[CompilerGenerated]
	private readonly DraftEntityId RMZMsX3w7FO;

	[CompilerGenerated]
	private readonly DraftPolygon YO1Ms0Q9xea;

	internal static object CAM19kQS2jAZXgjKVnGp;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return RMZMsX3w7FO;
		}
	}

	public DraftPolygon Boundary
	{
		[CompilerGenerated]
		get
		{
			return YO1Ms0Q9xea;
		}
	}

	public SlabProposal(DraftPolygon draftPolygon_1)
	{
		RMZMsX3w7FO = DraftEntityId.tUjlq3yy5Z6();
		YO1Ms0Q9xea = draftPolygon_1;
	}

	internal static bool LmNHo3QSfgZmUNS3kbch()
	{
		return CAM19kQS2jAZXgjKVnGp == null;
	}
}
