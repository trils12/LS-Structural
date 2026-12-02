using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairViewEditRequestedEventArgs : EventArgs
{
	[CompilerGenerated]
	private string rRweE299ngA = string.Empty;

	[CompilerGenerated]
	private string rhbeEfdFLOD = string.Empty;

	[CompilerGenerated]
	private Action<StairViewEdit> imTeEIWVoAU;

	[CompilerGenerated]
	private readonly List<string> Kh6eEypvWjY = new List<string>();

	[CompilerGenerated]
	private readonly List<string> htWeESbM2KE = new List<string>();

	private static object D9VS5XQZtAI9tmHGh7VZ;

	public string ViewKey
	{
		[CompilerGenerated]
		get
		{
			return rRweE299ngA;
		}
		[CompilerGenerated]
		set
		{
			rRweE299ngA = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return rhbeEfdFLOD;
		}
		[CompilerGenerated]
		set
		{
			rhbeEfdFLOD = value;
		}
	}

	public Action<StairViewEdit> Apply
	{
		[CompilerGenerated]
		get
		{
			return imTeEIWVoAU;
		}
		[CompilerGenerated]
		set
		{
			imTeEIWVoAU = value;
		}
	}

	public List<string> ExtraEditKeys
	{
		[CompilerGenerated]
		get
		{
			return Kh6eEypvWjY;
		}
	}

	public List<string> ExtraRebuildKeys
	{
		[CompilerGenerated]
		get
		{
			return htWeESbM2KE;
		}
	}

	internal static bool CMir0kQZzIfcHLvw1CXY()
	{
		return D9VS5XQZtAI9tmHGh7VZ == null;
	}
}
