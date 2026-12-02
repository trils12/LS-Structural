using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DeleteGridCommand : IDraftCommand
{
	private readonly DraftEntityId oshMssyiAFc;

	private DraftGrid? yeJMsHCbxdT;

	private static object ysRv9lQSjwvFVJTBsnhn;

	public string Description => "Xóa trục";

	public DeleteGridCommand(DraftEntityId draftEntityId_1)
	{
		oshMssyiAFc = draftEntityId_1;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (!draftDocument_0.imglgUvROSb(oshMssyiAFc, out var qctkcFlqWSLUZOg3NJGY_))
		{
			throw new InvalidOperationException("Khong tim thay grid.");
		}
		yeJMsHCbxdT = qctkcFlqWSLUZOg3NJGY_;
		if (!draftDocument_0.JLdlgc7fXJm(oshMssyiAFc))
		{
			throw new InvalidOperationException("Khong the xoa grid.");
		}
	}

	public void Undo(DraftDocument document)
	{
		if (yeJMsHCbxdT == null)
		{
			throw new InvalidOperationException("Khong co grid de undo.");
		}
		document.uBqlqtuHwcc(yeJMsHCbxdT);
	}

	internal static bool W815Z3QSNwLWoYY2doI8()
	{
		return ysRv9lQSjwvFVJTBsnhn == null;
	}
}
