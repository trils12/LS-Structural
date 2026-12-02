using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AddLevelCommand : IDraftCommand
{
	private readonly DraftLevel D2DMnOXUaVC;

	internal static object oILrryQyziD3LTTnePiT;

	public string Description => "Thêm tầng";

	public AddLevelCommand(DraftLevel draftLevel_1)
	{
		D2DMnOXUaVC = draftLevel_1 ?? throw new ArgumentNullException("level");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		draftDocument_0.Deelqp7y8N8(D2DMnOXUaVC);
	}

	public void Undo(DraftDocument document)
	{
		if (!document.tw3lgTD0GKP(D2DMnOXUaVC.Id))
		{
			throw new InvalidOperationException("Khong the undo them level.");
		}
	}

	internal static bool GHAUWIQSVuTptbvjWCAU()
	{
		return oILrryQyziD3LTTnePiT == null;
	}
}
