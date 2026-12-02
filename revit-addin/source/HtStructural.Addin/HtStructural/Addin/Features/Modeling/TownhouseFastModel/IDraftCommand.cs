
namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public interface IDraftCommand
{
	string Description { get; }

	void Execute(DraftDocument draftDocument_0);

	void Undo(DraftDocument document);
}
