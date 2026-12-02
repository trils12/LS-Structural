using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CreateTypicalGroupCommand : IDraftCommand
{
	private readonly TypicalFloorGroup WTEMsM4ku84;

	private static object aUGWONQSPqCVWSvXpvcM;

	public string Description => "Tạo nhóm tầng điển hình";

	public CreateTypicalGroupCommand(TypicalFloorGroup typicalFloorGroup_1)
	{
		WTEMsM4ku84 = typicalFloorGroup_1 ?? throw new ArgumentNullException("group");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		draftDocument_0.Q7qlgltgSsq(WTEMsM4ku84);
	}

	public void Undo(DraftDocument document)
	{
		if (!document.CD3lg9OFKTG(WTEMsM4ku84.Id))
		{
			throw new InvalidOperationException("Khong the undo typical group.");
		}
	}

	internal static bool U5SryAQSRDMlKJIkA2b3()
	{
		return aUGWONQSPqCVWSvXpvcM == null;
	}
}
