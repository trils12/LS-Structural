using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class SkylightMemberBuilder
{
	public static IReadOnlyList<SpatialMember> GgUMW5nSKwR(FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, double double_0, SectionDefinition sectionDefinition_0)
	{
		if (frameTopology_0 != null)
		{
			if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
			{
				return Array.Empty<SpatialMember>();
			}
			if (double_0 > 0.0)
			{
				double num = frameTopology_0.Nodes.Min((FramesFrameNode item) => item.Position.X);
				double num2 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.X);
				double num3 = (num + num2) * 0.5;
				double double_1 = num3 - double_0 * 0.5;
				double double_2 = num3 + double_0 * 0.5;
				double double_3 = ireadOnlyList_0.Min();
				double double_4 = ireadOnlyList_0.Max();
				double double_5 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.Y) + 250.0;
				return new ReadOnlyCollection<SpatialMember>(new List<SpatialMember>
				{
					new SpatialMember("SKYLIGHT-L", "SK-L", WarehouseSystemKind.Skylight, FrameMemberRole.Auxiliary, new FramePoint3(double_1, double_3, double_5), new FramePoint3(double_1, double_4, double_5), sectionDefinition_0),
					new SpatialMember("SKYLIGHT-R", "SK-R", WarehouseSystemKind.Skylight, FrameMemberRole.Auxiliary, new FramePoint3(double_2, double_3, double_5), new FramePoint3(double_2, double_4, double_5), sectionDefinition_0, 0.0, bool_1: true)
				});
			}
			throw new ArgumentOutOfRangeException("widthMm");
		}
		throw new ArgumentNullException("topology");
	}
}
