using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class EditLevelCommand : IDraftCommand
{
	private readonly DraftLevel y35Mnae38GY;

	private DraftLevel? z0pMnKOBFyC;

	internal static object MwjSyKQSsynNlLC2Nocr;

	public string Description => "Sửa tầng";

	public EditLevelCommand(DraftLevel draftLevel_2)
	{
		y35Mnae38GY = draftLevel_2 ?? throw new ArgumentNullException("replacement");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0.CJqlgHN2OXp(y35Mnae38GY.Id, out var a1pAeylq2gKgmJQGorCV_))
		{
			z0pMnKOBFyC = a1pAeylq2gKgmJQGorCV_;
			if (!draftDocument_0.Hjjlg32Zv0L(y35Mnae38GY))
			{
				throw new InvalidOperationException("Khong the sua level.");
			}
			return;
		}
		throw new InvalidOperationException("Khong tim thay level.");
	}

	public void Undo(DraftDocument document)
	{
		if (z0pMnKOBFyC == null || !document.Hjjlg32Zv0L(z0pMnKOBFyC))
		{
			throw new InvalidOperationException("Khong the undo sua level.");
		}
	}

	internal static bool m1nA8PQSHNnLs0wgYPx9()
	{
		return MwjSyKQSsynNlLC2Nocr == null;
	}
}
