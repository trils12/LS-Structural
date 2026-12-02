
namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class EditSiteBoundaryCommand : IDraftCommand
{
	private readonly DraftBoundary? Ki4MsCidMSt;

	private DraftBoundary? BYgMsihi8iG;

	private static object xXFBu3QSTvRKdBrSEHTF;

	public string Description => "Sửa ranh đất";

	public EditSiteBoundaryCommand(DraftBoundary? njT0WZlqOmatJyYnDuQ3_2)
	{
		Ki4MsCidMSt = njT0WZlqOmatJyYnDuQ3_2;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		BYgMsihi8iG = draftDocument_0.SiteBoundary;
		draftDocument_0.jsAlgsFDq3n(Ki4MsCidMSt);
	}

	public void Undo(DraftDocument document)
	{
		document.jsAlgsFDq3n(BYgMsihi8iG);
	}

	internal static bool fu186MQS3MVDHOSRa9v9()
	{
		return xXFBu3QSTvRKdBrSEHTF == null;
	}
}
