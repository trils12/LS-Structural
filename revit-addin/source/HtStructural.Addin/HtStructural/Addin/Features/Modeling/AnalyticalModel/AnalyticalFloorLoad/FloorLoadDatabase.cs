using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class FloorLoadDatabase
{
	[CompilerGenerated]
	private List<Material> nQln3tuYZIq = new List<Material>();

	[CompilerGenerated]
	private Dictionary<string, FloorTypeTemplate> V5fn3zXn8TX = new Dictionary<string, FloorTypeTemplate>();

	[CompilerGenerated]
	private List<LiveLoadDefinition> W2FnZVOcJ7Q = new List<LiveLoadDefinition>();

	internal static object yTKLkPhEuaayUhA09TD4;

	public List<Material> Materials
	{
		[CompilerGenerated]
		get
		{
			return nQln3tuYZIq;
		}
		[CompilerGenerated]
		set
		{
			nQln3tuYZIq = value;
		}
	}

	public Dictionary<string, FloorTypeTemplate> FloorTypes
	{
		[CompilerGenerated]
		get
		{
			return V5fn3zXn8TX;
		}
		[CompilerGenerated]
		set
		{
			V5fn3zXn8TX = value;
		}
	}

	public List<LiveLoadDefinition> LiveLoads
	{
		[CompilerGenerated]
		get
		{
			return W2FnZVOcJ7Q;
		}
		[CompilerGenerated]
		set
		{
			W2FnZVOcJ7Q = value;
		}
	}

	internal static bool vpXA0ZhE1Oo3nN0xpulp()
	{
		return yTKLkPhEuaayUhA09TD4 == null;
	}
}
