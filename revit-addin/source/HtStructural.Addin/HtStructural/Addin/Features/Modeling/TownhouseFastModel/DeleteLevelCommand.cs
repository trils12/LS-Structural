using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DeleteLevelCommand : IDraftCommand
{
	private readonly DraftLevelId FyHMno7pG9R;

	private DraftLevel? PcHMnkMVr46;

	internal static object HM504tQSLlRkGd05Pug0;

	public string Description => "Xóa tầng";

	public DeleteLevelCommand(DraftLevelId cg7MEClqRoP1PRRXRqF0_1)
	{
		FyHMno7pG9R = cg7MEClqRoP1PRRXRqF0_1;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0.CJqlgHN2OXp(FyHMno7pG9R, out var a1pAeylq2gKgmJQGorCV_))
		{
			PcHMnkMVr46 = a1pAeylq2gKgmJQGorCV_;
			if (!draftDocument_0.tw3lgTD0GKP(FyHMno7pG9R))
			{
				throw new InvalidOperationException("Chi duoc xoa level khong co cau kien.");
			}
			return;
		}
		throw new InvalidOperationException("Khong tim thay level.");
	}

	public void Undo(DraftDocument document)
	{
		if (PcHMnkMVr46 == null)
		{
			throw new InvalidOperationException("Khong co level de undo.");
		}
		document.Deelqp7y8N8(PcHMnkMVr46);
	}

	internal static bool QL4C0uQSCDGfaDrgWp16()
	{
		return HM504tQSLlRkGd05Pug0 == null;
	}
}
