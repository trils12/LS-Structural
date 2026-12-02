using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AddGridCommand : IDraftCommand
{
	private readonly DraftGrid cCmMnYBI5Er;

	internal static object NqvMZ9QSeKqfp83wItTB;

	public string Description => "Thêm trục";

	public AddGridCommand(DraftGrid draftGrid_1)
	{
		cCmMnYBI5Er = draftGrid_1 ?? throw new ArgumentNullException("grid");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		draftDocument_0.uBqlqtuHwcc(cCmMnYBI5Er);
	}

	public void Undo(DraftDocument document)
	{
		if (!document.JLdlgc7fXJm(cCmMnYBI5Er.Id))
		{
			throw new InvalidOperationException("Khong the undo them grid.");
		}
	}

	internal static bool Vrs4iCQSlIdgYiDGIoGy()
	{
		return NqvMZ9QSeKqfp83wItTB == null;
	}
}
