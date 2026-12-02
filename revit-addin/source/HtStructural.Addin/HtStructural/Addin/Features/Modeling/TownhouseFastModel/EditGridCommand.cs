using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class EditGridCommand : IDraftCommand
{
	private readonly DraftGrid qLtMntjdHb7;

	private DraftGrid? r4HMnzuBZYa;

	internal static object ebI5SOQS9p36b96bEgn6;

	public string Description => "Sửa trục";

	public EditGridCommand(DraftGrid draftGrid_2)
	{
		qLtMntjdHb7 = draftGrid_2 ?? throw new ArgumentNullException("replacement");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0.imglgUvROSb(qLtMntjdHb7.Id, out var qctkcFlqWSLUZOg3NJGY_))
		{
			r4HMnzuBZYa = qctkcFlqWSLUZOg3NJGY_;
			if (!draftDocument_0.Jnclgjm1gK6(qLtMntjdHb7))
			{
				throw new InvalidOperationException("Khong the sua grid.");
			}
			return;
		}
		throw new InvalidOperationException("Khong tim thay grid.");
	}

	public void Undo(DraftDocument document)
	{
		if (r4HMnzuBZYa == null || !document.Jnclgjm1gK6(r4HMnzuBZYa))
		{
			throw new InvalidOperationException("Khong the undo sua grid.");
		}
	}

	internal static bool Udgi54QSxWkA1m9Jsm9W()
	{
		return ebI5SOQS9p36b96bEgn6 == null;
	}
}
