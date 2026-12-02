namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Revit;

public enum TownhouseRevitRequestKind
{
	None,
	Preflight,
	Commit,
	ImportLinks,
	RefreshLinks,
	ExtractLinkData,
	ExtractGridsOnly,
	ExtractLevelsOnly,
	ExtractUnderlayOnly,
	RefreshCadLinks,
	ExtractRevitCadLinkData
}
