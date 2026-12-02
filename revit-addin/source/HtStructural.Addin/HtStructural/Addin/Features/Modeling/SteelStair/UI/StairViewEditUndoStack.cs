using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairViewEditUndoStack
{
	private sealed class Nc6FV0JMhVlQ7tE903ug
	{
		public List<StairViewEdit> IsmJMwPn4xe;

		public string zxIJMQpLUER;

		internal static object e4cuOv2qPnNLH3sd4lsh;

		internal static bool PueFmR2qRZpySlWX5YCy()
		{
			return e4cuOv2qPnNLH3sd4lsh == null;
		}
	}

	private const int Limit = 100;

	private readonly List<Nc6FV0JMhVlQ7tE903ug> wBwe73EDBJ4 = new List<Nc6FV0JMhVlQ7tE903ug>();

	private readonly List<Nc6FV0JMhVlQ7tE903ug> oyfe7ZAmoXU = new List<Nc6FV0JMhVlQ7tE903ug>();

	private static object IMp3lsQZGSqZmvlD87Ym;

	public bool CanUndo => wBwe73EDBJ4.Count > 0;

	public bool CanRedo => oyfe7ZAmoXU.Count > 0;

	public void Clear()
	{
		wBwe73EDBJ4.Clear();
		oyfe7ZAmoXU.Clear();
	}

	public void nxDe7TPn46J(List<StairViewEdit> list_2, string string_0)
	{
		wBwe73EDBJ4.Add(new Nc6FV0JMhVlQ7tE903ug
		{
			IsmJMwPn4xe = StairAnnotationEditHelper.mJPe7jHqJac(list_2),
			zxIJMQpLUER = string_0
		});
		if (wBwe73EDBJ4.Count > 100)
		{
			wBwe73EDBJ4.RemoveAt(0);
		}
		oyfe7ZAmoXU.Clear();
	}

	public string Undo(List<StairViewEdit> current)
	{
		return Step(wBwe73EDBJ4, oyfe7ZAmoXU, current);
	}

	public string Redo(List<StairViewEdit> current)
	{
		return Step(oyfe7ZAmoXU, wBwe73EDBJ4, current);
	}

	private static string Step(List<Nc6FV0JMhVlQ7tE903ug> from, List<Nc6FV0JMhVlQ7tE903ug> to, List<StairViewEdit> current)
	{
		if (from.Count != 0)
		{
			Nc6FV0JMhVlQ7tE903ug nc6FV0JMhVlQ7tE903ug = from[from.Count - 1];
			from.RemoveAt(from.Count - 1);
			to.Add(new Nc6FV0JMhVlQ7tE903ug
			{
				IsmJMwPn4xe = StairAnnotationEditHelper.mJPe7jHqJac(current),
				zxIJMQpLUER = nc6FV0JMhVlQ7tE903ug.zxIJMQpLUER
			});
			current.Clear();
			current.AddRange(StairAnnotationEditHelper.mJPe7jHqJac(nc6FV0JMhVlQ7tE903ug.IsmJMwPn4xe));
			return nc6FV0JMhVlQ7tE903ug.zxIJMQpLUER ?? string.Empty;
		}
		return null;
	}

	internal static bool D6e7C2QZhfVgsmVm5Wh3()
	{
		return IMp3lsQZGSqZmvlD87Ym == null;
	}
}
