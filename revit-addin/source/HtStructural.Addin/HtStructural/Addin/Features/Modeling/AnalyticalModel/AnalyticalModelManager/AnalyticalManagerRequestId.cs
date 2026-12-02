namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

public enum AnalyticalManagerRequestId
{
	None,
	CollectData,
	SelectElements,
	ZoomToElement,
	FixSelectedError,
	FixAllErrors,
	Show3DView,
	UpdateSection,
	UpdateLoadValue,
	CreateNewLoad,
	UpdateLoadGeometry,
	CreateQuickFloorLoads,
	DeleteLoad,
	CreateBeam,
	CreateSlab,
	UpdateBeamGeometry,
	UndoLastAction,
	ApplySimulatedLoads,
	DeleteLoadsBySelection,
	CreateVirtualBeam,
	ApplyLoadsToBeam,
	ApplyLoadsToSlabEdge,
	ConvertSimulatedLoadsToVirtualBeams
}
