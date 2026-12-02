using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class GridProposalAcceptor
{
	private static object s6wJaFQIGycbFxtisOED;

	public IDraftCommand DjglpBbohRU(DraftDocument draftDocument_0, IEnumerable<ImportedGridLine> ienumerable_0)
	{
		List<IDraftCommand> list = new List<IDraftCommand>();
		int num = Enumerable.Count(draftDocument_0.Grids, (DraftGrid item) => item.Axis == GridAxis.X) + 1;
		int num2 = Enumerable.Count(draftDocument_0.Grids, (DraftGrid item) => item.Axis == GridAxis.Y);
		foreach (ImportedGridLine item in ienumerable_0)
		{
			double num3 = Math.Abs(item.End.X - item.Start.X);
			double num4 = Math.Abs(item.End.Y - item.Start.Y);
			GridAxis ECHJ5iRsMr1 = ((num4 < num3) ? GridAxis.Y : GridAxis.X);
			double rMpJ5eo1iDH = ((ECHJ5iRsMr1 != GridAxis.X) ? ((item.Start.Y + item.End.Y) * 0.5) : ((item.Start.X + item.End.X) * 0.5));
			if (!draftDocument_0.Grids.Any((DraftGrid item) => item.Axis == ECHJ5iRsMr1 && Math.Abs(item.PositionMm - rMpJ5eo1iDH) <= 1.0))
			{
				string string_ = ((ECHJ5iRsMr1 != GridAxis.X) ? ((char)(65 + num2++)).ToString() : num++.ToString());
				list.Add(new AddGridCommand(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), string_, ECHJ5iRsMr1, rMpJ5eo1iDH)));
			}
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Khong co proposal grid moi de chap nhan.");
		}
		return new CompositeDraftCommand("Chấp nhận grid từ Link", list);
	}

	internal static bool WPX8rIQIh0KfTyUrhQlJ()
	{
		return s6wJaFQIGycbFxtisOED == null;
	}
}
