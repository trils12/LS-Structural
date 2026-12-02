using System;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

[Flags]
public enum MongBangOsnapModes
{
	None = 0,
	Endpoint = 1,
	Midpoint = 2,
	Center = 4,
	Intersection = 8,
	Perpendicular = 0x10,
	Nearest = 0x20,
	All = Endpoint | Midpoint | Center | Intersection | Perpendicular | Nearest
}
