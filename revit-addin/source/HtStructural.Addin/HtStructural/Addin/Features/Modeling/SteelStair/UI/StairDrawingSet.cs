using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairDrawingSet
{
	[CompilerGenerated]
	private readonly List<StairDrawingView> QLde8dhU7Br = new List<StairDrawingView>();

	[CompilerGenerated]
	private readonly List<string> B7Be8pYbTiO = new List<string>();

	[CompilerGenerated]
	private readonly Dictionary<string, string> e7Re8t4nu2Q = new Dictionary<string, string>(StringComparer.Ordinal);

	internal static object XGbkP0Q3BGxjc6nCyBBG;

	public List<StairDrawingView> Views
	{
		[CompilerGenerated]
		get
		{
			return QLde8dhU7Br;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return B7Be8pYbTiO;
		}
	}

	public Dictionary<string, string> JointMarkOwner
	{
		[CompilerGenerated]
		get
		{
			return e7Re8t4nu2Q;
		}
	}

	public StairDrawingView Find(string key)
	{
		return Views.FirstOrDefault((StairDrawingView view) => string.Equals(view.Key, key, StringComparison.Ordinal));
	}

	public StairDrawingSet coRe8YKI8UD()
	{
		StairDrawingSet stairDrawingSet = new StairDrawingSet();
		stairDrawingSet.Views.AddRange(Views);
		stairDrawingSet.Warnings.AddRange(Warnings);
		foreach (KeyValuePair<string, string> item in JointMarkOwner)
		{
			stairDrawingSet.JointMarkOwner[item.Key] = item.Value;
		}
		return stairDrawingSet;
	}

	internal static bool JLZ67iQ3GZ0dmJ9JXMw4()
	{
		return XGbkP0Q3BGxjc6nCyBBG == null;
	}
}
