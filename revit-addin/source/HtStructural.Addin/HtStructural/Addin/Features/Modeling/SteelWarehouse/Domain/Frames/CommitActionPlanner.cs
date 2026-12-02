using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class CommitActionPlanner
{
	public static IReadOnlyList<CommitAction> Plan(WarehouseRevitPayload payload, IEnumerable<ExistingOwnedElement> existing)
	{
		if (payload != null)
		{
			if (existing != null)
			{
				Dictionary<string, ExistingOwnedElement> dictionary = existing.ToDictionary((ExistingOwnedElement item) => item.ElementKey, StringComparer.Ordinal);
				List<CommitAction> list = new List<CommitAction>();
				foreach (WarehouseMemberPayload member in payload.Members)
				{
					if (dictionary.TryGetValue(member.ElementKey, out var value))
					{
						if (!string.Equals(value.Signature, member.Signature, StringComparison.Ordinal))
						{
							list.Add(new CommitAction(SteelWarehouseCommitActionKind.Update, member.ElementKey, member));
						}
						else
						{
							list.Add(new CommitAction(SteelWarehouseCommitActionKind.Skip, member.ElementKey, member));
						}
					}
					else
					{
						list.Add(new CommitAction(SteelWarehouseCommitActionKind.Create, member.ElementKey, member));
					}
					dictionary.Remove(member.ElementKey);
				}
				if (payload.DeleteStaleManaged)
				{
					list.AddRange(from item in dictionary.Keys.OrderBy((string item) => item, StringComparer.Ordinal)
						select new CommitAction(SteelWarehouseCommitActionKind.DeleteManaged, item, null));
				}
				return new ReadOnlyCollection<CommitAction>(list);
			}
			throw new ArgumentNullException("existing");
		}
		throw new ArgumentNullException("payload");
	}
}
