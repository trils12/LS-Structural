using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DeleteTypicalGroupCommand : IDraftCommand
{
	private readonly TypicalGroupId vqrMsTmA2j0;

	private TypicalFloorGroup? Jm8Ms3u3rqR;

	private static object DeeAhuQSBvYYh6h5SHbu;

	public string Description => "Hủy nhóm tầng điển hình";

	public DeleteTypicalGroupCommand(TypicalGroupId typicalGroupId_1)
	{
		vqrMsTmA2j0 = typicalGroupId_1;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (!draftDocument_0.VoglgiIWFE4(vqrMsTmA2j0, out var y7VOQ0lqEdXpvVUTAXVV_))
		{
			throw new InvalidOperationException("Khong tim thay typical group.");
		}
		Jm8Ms3u3rqR = y7VOQ0lqEdXpvVUTAXVV_;
		if (!draftDocument_0.CD3lg9OFKTG(vqrMsTmA2j0))
		{
			throw new InvalidOperationException("Khong the xoa typical group.");
		}
	}

	public void Undo(DraftDocument document)
	{
		if (Jm8Ms3u3rqR == null)
		{
			throw new InvalidOperationException("Khong co typical group de undo.");
		}
		document.Q7qlgltgSsq(Jm8Ms3u3rqR);
	}

	internal static bool H1oh6dQSGur2Wo3TBkLN()
	{
		return DeeAhuQSBvYYh6h5SHbu == null;
	}
}
