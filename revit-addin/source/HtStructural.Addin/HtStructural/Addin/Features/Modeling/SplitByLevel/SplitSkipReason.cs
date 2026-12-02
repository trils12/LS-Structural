namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public enum SplitSkipReason
{
	None,
	Slanted,
	NoBaseLevel,
	NoTopConstraint,
	InvalidElevation,
	NoCutLevel,
	ReadOnlyParameters,
	CurtainWall,
	StackedWall,
	ProfileEdited,
	Attached
}
