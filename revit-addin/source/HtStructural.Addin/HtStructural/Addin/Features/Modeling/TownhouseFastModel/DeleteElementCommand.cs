using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DeleteElementCommand : IDraftCommand
{
	private readonly DraftEntityId K3AMn0wNKs4;

	private StructuralElement? e3qMn2rCl5F;

	[CompilerGenerated]
	private readonly string hMrMnfJIGOW;

	internal static object vKY115Qy4cnrBTRYxWEE;

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return hMrMnfJIGOW;
		}
	}

	public DeleteElementCommand(DraftEntityId draftEntityId_1, string? string_1 = null)
	{
		if (!draftEntityId_1.IsEmpty)
		{
			K3AMn0wNKs4 = draftEntityId_1;
			hMrMnfJIGOW = (string.IsNullOrWhiteSpace(string_1) ? "Xoa cau kien" : string_1.Trim());
			return;
		}
		throw new ArgumentException("Element ID khong duoc rong.", "elementId");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0 != null)
		{
			if (draftDocument_0.boXlgCnG9Rl(K3AMn0wNKs4, out var yt13eglalaLmuXREb6Na_))
			{
				e3qMn2rCl5F = yt13eglalaLmuXREb6Na_;
				draftDocument_0.zCSlgxtkNOk(K3AMn0wNKs4);
			}
			return;
		}
		throw new ArgumentNullException("document");
	}

	public void Undo(DraftDocument document)
	{
		if (document != null)
		{
			if (e3qMn2rCl5F != null)
			{
				document.asClgnOdu63(e3qMn2rCl5F);
			}
			return;
		}
		throw new ArgumentNullException("document");
	}

	internal static bool DUdTVNQyoJnPk3BqBBTn()
	{
		return vKY115Qy4cnrBTRYxWEE == null;
	}
}
