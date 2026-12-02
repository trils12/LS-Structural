using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AddElementCommand : IDraftCommand
{
	private readonly StructuralElement XTpMnQ1Qd1I;

	[CompilerGenerated]
	private readonly string ojXMn6WFPLs;

	private static object KGSXn2QyardFyM87vJ9B;

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return ojXMn6WFPLs;
		}
	}

	public AddElementCommand(StructuralElement structuralElement_1, string? description = null)
	{
		XTpMnQ1Qd1I = structuralElement_1 ?? throw new ArgumentNullException("element");
		ojXMn6WFPLs = ((!string.IsNullOrWhiteSpace(description)) ? description.Trim() : "Them cau kien");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		draftDocument_0.asClgnOdu63(XTpMnQ1Qd1I);
	}

	public void Undo(DraftDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (!document.zCSlgxtkNOk(XTpMnQ1Qd1I.Id))
		{
			throw new InvalidOperationException("Khong the undo lenh them cau kien.");
		}
	}

	internal static bool PryRhEQyKQNPVI1J1FLy()
	{
		return KGSXn2QyardFyM87vJ9B == null;
	}
}
