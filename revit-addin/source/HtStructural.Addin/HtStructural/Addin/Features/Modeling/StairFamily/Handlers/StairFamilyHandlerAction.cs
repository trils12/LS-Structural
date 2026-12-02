namespace HtStructural.Addin.Features.Modeling.StairFamily.Handlers;

public enum StairFamilyHandlerAction
{
	Generate = 0,
	ReadExisting = 1,
	ImportDetailPlan = 2,
	ImportRevitStair = 3,
	ImportLinkedRevitStair = 4,
	GenerateNativeStair = 5,
	DrawNativeStairDetailLines = 6,
	CreateStairViews = 7,
	ExportDrafting2D = 8,
	ExportScheduleDrafting2D = 12,
	ActivateRevitView = 9,
	PickDcnProfileInRevit = 10,
	Generate3DRebar = 11
}
