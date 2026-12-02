using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class EditElementCommand : IDraftCommand
{
	private readonly StructuralElement NYuMnS8CFcR;

	private readonly string UecMnWqTwko;

	private StructuralElement? io6Mn8osQ2T;

	internal static object IiCwkhQyAXgtVGkoi9pu;

	public string Description => UecMnWqTwko;

	public EditElementCommand(StructuralElement structuralElement_2, string? description = null)
	{
		NYuMnS8CFcR = structuralElement_2 ?? throw new ArgumentNullException("replacement");
		UecMnWqTwko = (string.IsNullOrWhiteSpace(description) ? "Sua cau kien" : description.Trim());
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0 != null)
		{
			if (!draftDocument_0.boXlgCnG9Rl(NYuMnS8CFcR.Id, out var yt13eglalaLmuXREb6Na_))
			{
				throw new InvalidOperationException("Khong tim thay cau kien can sua.");
			}
			io6Mn8osQ2T = yt13eglalaLmuXREb6Na_;
			if (!draftDocument_0.gvVlgmw3ETo(NYuMnS8CFcR))
			{
				throw new InvalidOperationException("Khong the sua cau kien.");
			}
			return;
		}
		throw new ArgumentNullException("document");
	}

	public void Undo(DraftDocument document)
	{
		if (document != null)
		{
			if (io6Mn8osQ2T != null)
			{
				if (!document.gvVlgmw3ETo(io6Mn8osQ2T))
				{
					throw new InvalidOperationException("Khong the undo lenh sua cau kien.");
				}
				return;
			}
			throw new InvalidOperationException("Lenh sua chua duoc thuc thi.");
		}
		throw new ArgumentNullException("document");
	}

	internal static bool iHvVCeQyFenirnRYKaku()
	{
		return IiCwkhQyAXgtVGkoi9pu == null;
	}
}
