using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DetachTypicalLevelCommand : IDraftCommand
{
	private readonly TypicalFloorGroup UAvMsml4q8M;

	private TypicalFloorGroup? Hd4MsjSKREJ;

	internal static object MJmi6eQSDqeLBNC49WFV;

	public string Description => "Tách tầng khỏi nhóm điển hình";

	public DetachTypicalLevelCommand(TypicalFloorGroup typicalFloorGroup_2)
	{
		UAvMsml4q8M = typicalFloorGroup_2;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0.VoglgiIWFE4(UAvMsml4q8M.Id, out var y7VOQ0lqEdXpvVUTAXVV_))
		{
			Hd4MsjSKREJ = y7VOQ0lqEdXpvVUTAXVV_;
			if (!draftDocument_0.e2ulgMV8YOc(UAvMsml4q8M))
			{
				throw new InvalidOperationException("Khong the sua typical group.");
			}
			return;
		}
		throw new InvalidOperationException("Khong tim thay typical group.");
	}

	public void Undo(DraftDocument document)
	{
		if (Hd4MsjSKREJ == null || !document.e2ulgMV8YOc(Hd4MsjSKREJ))
		{
			throw new InvalidOperationException("Khong the undo typical group.");
		}
	}

	internal static bool S3fAjmQSbuM6HYq1RK2S()
	{
		return MJmi6eQSDqeLBNC49WFV == null;
	}
}
