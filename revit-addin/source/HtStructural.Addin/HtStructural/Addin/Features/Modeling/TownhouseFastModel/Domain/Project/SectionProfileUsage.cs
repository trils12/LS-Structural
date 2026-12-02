using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

[Flags]
public enum SectionProfileUsage
{
	None = 0,
	Column = 1,
	Beam = 2,
	Wall = 4,
	Slab = 8,
	Foundation = 0x10
}
