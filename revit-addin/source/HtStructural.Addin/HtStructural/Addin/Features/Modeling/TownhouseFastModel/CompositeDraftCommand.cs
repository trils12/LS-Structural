using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CompositeDraftCommand : IDraftCommand
{
	private readonly ReadOnlyCollection<IDraftCommand> GeqMnBM0EvE;

	[CompilerGenerated]
	private readonly string Q2nMnGWI5Fw;

	private static object gmtZdXQyOBhQyD3yyeL1;

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return Q2nMnGWI5Fw;
		}
	}

	public IReadOnlyList<IDraftCommand> Commands => GeqMnBM0EvE;

	public CompositeDraftCommand(string string_1, IEnumerable<IDraftCommand> ienumerable_0)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			if (ienumerable_0 != null)
			{
				List<IDraftCommand> list = ienumerable_0.ToList();
				if (list.Count != 0)
				{
					if (list.Any((IDraftCommand command) => command == null))
					{
						throw new ArgumentException("Composite command khong duoc chua null.", "commands");
					}
					Q2nMnGWI5Fw = string_1.Trim();
					GeqMnBM0EvE = new ReadOnlyCollection<IDraftCommand>(list);
					return;
				}
				throw new ArgumentException("Composite command phai co it nhat mot command.", "commands");
			}
			throw new ArgumentNullException("commands");
		}
		throw new ArgumentException("Mo ta command khong duoc rong.", "description");
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		int i = 0;
		try
		{
			for (; i < GeqMnBM0EvE.Count; i++)
			{
				GeqMnBM0EvE[i].Execute(draftDocument_0);
			}
		}
		catch
		{
			for (int num = i - 1; num >= 0; num--)
			{
				GeqMnBM0EvE[num].Undo(draftDocument_0);
			}
			throw;
		}
	}

	public void Undo(DraftDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		for (int num = GeqMnBM0EvE.Count - 1; num >= 0; num--)
		{
			GeqMnBM0EvE[num].Undo(document);
		}
	}

	internal static bool t5jbbiQyqhit8YnKlAlw()
	{
		return gmtZdXQyOBhQyD3yyeL1 == null;
	}
}
