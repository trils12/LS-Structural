using System;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.Truss.Models;

public class TrussMemberLoad
{
	internal static object fNCFMmQGod51ehYL37no;

	public string MemberKey { get; set; }

	public string PatternName { get; set; }

	public double W1 { get; set; }

	public double W2 { get; set; }

	public TrussMemberLoadDir Dir { get; set; } = TrussMemberLoadDir.Gravity;

	public double LastMidX { get; set; }

	public double LastMidY { get; set; }

	[JsonIgnore]
	public int ResolvedMemberId { get; set; } = -1;

	[JsonIgnore]
	public bool IsOrphan { get; set; }

	[JsonIgnore]
	public bool HasValue => Math.Abs(W1) + Math.Abs(W2) > 1E-09;

	[JsonIgnore]
	public string StatusText
	{
		get
		{
			if (IsOrphan)
			{
				return "Mất thanh";
			}
			return "OK";
		}
	}

	internal static bool LidWcOQGk3K60KPPfpN5()
	{
		return fNCFMmQGod51ehYL37no == null;
	}
}
