using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal sealed class SteelModelUndoStack
{
	private const int Limit = 100;

	private readonly LinkedList<(string, string)> FFwMhF77HRP = new LinkedList<(string, string)>();

	private readonly Stack<(string, string)> PQKMhYsBfeX = new Stack<(string, string)>();

	private static object dqGVENQ51uN79god08fy;

	public bool CanUndo => FFwMhF77HRP.Count > 0;

	public bool CanRedo => PQKMhYsBfeX.Count > 0;

	public string? UndoLabel => FFwMhF77HRP.Last?.Value.Item1;

	public string? RedoLabel
	{
		get
		{
			if (PQKMhYsBfeX.Count > 0)
			{
				return PQKMhYsBfeX.Peek().Item1;
			}
			return null;
		}
	}

	public void ldvMhkZjyqZ(string string_0, HtSteelModel htSteelModel_0)
	{
		FFwMhF77HRP.AddLast((string_0, htSteelModel_0.ToJson()));
		if (FFwMhF77HRP.Count > 100)
		{
			FFwMhF77HRP.RemoveFirst();
		}
		PQKMhYsBfeX.Clear();
	}

	public HtSteelModel? Undo(HtSteelModel current, out string label)
	{
		label = string.Empty;
		if (FFwMhF77HRP.Last != null)
		{
			(string, string) value = FFwMhF77HRP.Last.Value;
			FFwMhF77HRP.RemoveLast();
			PQKMhYsBfeX.Push((value.Item1, current.ToJson()));
			(label, _) = value;
			return HtSteelModel.FromJson(value.Item2);
		}
		return null;
	}

	public HtSteelModel? Redo(HtSteelModel current, out string label)
	{
		label = string.Empty;
		if (PQKMhYsBfeX.Count == 0)
		{
			return null;
		}
		(string, string) tuple = PQKMhYsBfeX.Pop();
		FFwMhF77HRP.AddLast((tuple.Item1, current.ToJson()));
		(label, _) = tuple;
		return HtSteelModel.FromJson(tuple.Item2);
	}

	public void deeMhAEqMre()
	{
		if (FFwMhF77HRP.Last != null)
		{
			FFwMhF77HRP.RemoveLast();
		}
	}

	public void Clear()
	{
		FFwMhF77HRP.Clear();
		PQKMhYsBfeX.Clear();
	}

	internal static bool CPjBs4Q57bKbXI3DcCE5()
	{
		return dqGVENQ51uN79god08fy == null;
	}
}
