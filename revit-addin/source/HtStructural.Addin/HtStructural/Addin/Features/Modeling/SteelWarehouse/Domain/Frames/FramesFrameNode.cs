using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FramesFrameNode
{
	[CompilerGenerated]
	private readonly FrameNodeId Tu3M1NMDekW;

	[CompilerGenerated]
	private readonly string YPiM1cVeZ6x;

	[CompilerGenerated]
	private readonly FramePoint2 KYGM1TL43do;

	[CompilerGenerated]
	private readonly FrameNodeConstraint oqTM13OscSl;

	private static object O8heYiQqzRZKHyPkTxN9;

	public FrameNodeId Id
	{
		[CompilerGenerated]
		get
		{
			return Tu3M1NMDekW;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return YPiM1cVeZ6x;
		}
	}

	public FramePoint2 Position
	{
		[CompilerGenerated]
		get
		{
			return KYGM1TL43do;
		}
	}

	public FrameNodeConstraint Constraint
	{
		[CompilerGenerated]
		get
		{
			return oqTM13OscSl;
		}
	}

	public FramesFrameNode(FrameNodeId itq5sEM8ER1wN90E4Ly1_1, string string_1, FramePoint2 framePoint2_1, FrameNodeConstraint frameNodeConstraint_1)
	{
		Tu3M1NMDekW = itq5sEM8ER1wN90E4Ly1_1;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten nut khung khong duoc rong.", "name");
		}
		YPiM1cVeZ6x = string_1.Trim();
		KYGM1TL43do = framePoint2_1;
		oqTM13OscSl = frameNodeConstraint_1;
	}

	internal static bool BMuolOQgV5AXv7qMIWhS()
	{
		return O8heYiQqzRZKHyPkTxN9 == null;
	}
}
