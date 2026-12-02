using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftSelection
{
	private readonly HashSet<DraftEntityId> lhaldwbOByj = new HashSet<DraftEntityId>();

	internal static object APuCqCQfrMA4ds20N2P5;

	public IReadOnlyCollection<DraftEntityId> SelectedIds => new ReadOnlyCollection<DraftEntityId>(lhaldwbOByj.ToList());

	public bool IsSelected(DraftEntityId id)
	{
		return lhaldwbOByj.Contains(id);
	}

	public void Uk2ldbR52nO(DraftEntityId draftEntityId_0)
	{
		a3oldhMPY3W(draftEntityId_0);
		lhaldwbOByj.Clear();
		lhaldwbOByj.Add(draftEntityId_0);
	}

	public void Add(DraftEntityId id)
	{
		a3oldhMPY3W(id);
		lhaldwbOByj.Add(id);
	}

	public void r3oldvErhoq(IEnumerable<DraftEntityId> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			foreach (DraftEntityId item in ienumerable_0)
			{
				Add(item);
			}
			return;
		}
		throw new ArgumentNullException("ids");
	}

	public bool GINldBMkb2Z(DraftEntityId draftEntityId_0)
	{
		return lhaldwbOByj.Remove(draftEntityId_0);
	}

	public void Toggle(DraftEntityId id)
	{
		a3oldhMPY3W(id);
		if (!lhaldwbOByj.Remove(id))
		{
			lhaldwbOByj.Add(id);
		}
	}

	public void Clear()
	{
		lhaldwbOByj.Clear();
	}

	public void ChYldG3IJOt(DraftDocument draftDocument_0)
	{
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		lhaldwbOByj.RemoveWhere((DraftEntityId id) => !draftDocument_0.WNLlgNo1K4T(id));
	}

	private static void a3oldhMPY3W(DraftEntityId draftEntityId_0)
	{
		if (draftEntityId_0.IsEmpty)
		{
			throw new ArgumentException("Selection ID khong duoc rong.", "id");
		}
	}

	internal static bool HBJsZ3QfXwf831gdK82Q()
	{
		return APuCqCQfrMA4ds20N2P5 == null;
	}
}
