using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindProvince
{
	[CompilerGenerated]
	private string IdQNZuFMc77;

	[CompilerGenerated]
	private List<WindLocationInfo> jJsNZ1KkiI5 = new List<WindLocationInfo>();

	private static object opwPwT6EJE1cJVWV55ol;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IdQNZuFMc77;
		}
		[CompilerGenerated]
		set
		{
			IdQNZuFMc77 = value;
		}
	}

	public List<WindLocationInfo> Locations
	{
		[CompilerGenerated]
		get
		{
			return jJsNZ1KkiI5;
		}
		[CompilerGenerated]
		set
		{
			jJsNZ1KkiI5 = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool j3ZEoP6EDuGLwYHYSmqp()
	{
		return opwPwT6EJE1cJVWV55ol == null;
	}
}
