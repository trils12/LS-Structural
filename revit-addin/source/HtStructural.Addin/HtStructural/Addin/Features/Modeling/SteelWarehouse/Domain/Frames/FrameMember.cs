using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FrameMember
{
	[CompilerGenerated]
	private readonly FrameMemberId J27MutaYmmg;

	[CompilerGenerated]
	private readonly string pgVMuzgWDxg;

	[CompilerGenerated]
	private readonly FrameNodeId AKqM1V0L3dm;

	[CompilerGenerated]
	private readonly FrameNodeId j4SM1nev18S;

	[CompilerGenerated]
	private readonly FrameMemberRole mUAM1shApig;

	[CompilerGenerated]
	private readonly SectionId VQ3M1HQ4D3p;

	[CompilerGenerated]
	private readonly SectionAnchor g1GM1URMyTR;

	[CompilerGenerated]
	private readonly int u74M1LylSS4;

	[CompilerGenerated]
	private readonly double R6QM1CjdxqQ;

	[CompilerGenerated]
	private readonly bool XqAM1iDBO9e;

	[CompilerGenerated]
	private readonly string? CssM1eBNt6y;

	[CompilerGenerated]
	private readonly FrameMemberId? rNmM1lLuJme;

	[CompilerGenerated]
	private readonly FrameMemberId? dLOM1M9eYla;

	[CompilerGenerated]
	private readonly int unCM19cr6rL;

	[CompilerGenerated]
	private readonly int hEOM1xqosTh;

	public FrameMemberId Id
	{
		[CompilerGenerated]
		get
		{
			return J27MutaYmmg;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return pgVMuzgWDxg;
		}
	}

	public FrameNodeId StartNodeId
	{
		[CompilerGenerated]
		get
		{
			return AKqM1V0L3dm;
		}
	}

	public FrameNodeId EndNodeId
	{
		[CompilerGenerated]
		get
		{
			return j4SM1nev18S;
		}
	}

	public FrameMemberRole Role
	{
		[CompilerGenerated]
		get
		{
			return mUAM1shApig;
		}
	}

	public SectionId SectionId
	{
		[CompilerGenerated]
		get
		{
			return VQ3M1HQ4D3p;
		}
	}

	public SectionAnchor SectionAnchor
	{
		[CompilerGenerated]
		get
		{
			return g1GM1URMyTR;
		}
	}

	public int FabricationSequence
	{
		[CompilerGenerated]
		get
		{
			return u74M1LylSS4;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return R6QM1CjdxqQ;
		}
	}

	public bool MirrorSection
	{
		[CompilerGenerated]
		get
		{
			return XqAM1iDBO9e;
		}
	}

	public string? ContinuityGroup
	{
		[CompilerGenerated]
		get
		{
			return CssM1eBNt6y;
		}
	}

	public FrameMemberId? MirrorOfMemberId
	{
		[CompilerGenerated]
		get
		{
			return rNmM1lLuJme;
		}
	}

	public FrameMemberId? FabricationParentMemberId
	{
		[CompilerGenerated]
		get
		{
			return dLOM1M9eYla;
		}
	}

	public int FabricationSegmentIndex
	{
		[CompilerGenerated]
		get
		{
			return unCM19cr6rL;
		}
	}

	public int FabricationSegmentCount
	{
		[CompilerGenerated]
		get
		{
			return hEOM1xqosTh;
		}
	}

	public FrameMember(FrameMemberId frameMemberId_1, string string_2, FrameNodeId itq5sEM8ER1wN90E4Ly1_2, FrameNodeId itq5sEM8ER1wN90E4Ly1_3, FrameMemberRole frameMemberRole_1, SectionId sectionId_1, SectionAnchor sectionAnchor_1, int int_3, double double_1 = 0.0, bool bool_1 = false, string? continuityGroup = null, FrameMemberId? nullable_2 = null, FrameMemberId? nullable_3 = null, int int_4 = 0, int int_5 = 1)
	{
		if (!itq5sEM8ER1wN90E4Ly1_2.Equals(itq5sEM8ER1wN90E4Ly1_3))
		{
			if (!string.IsNullOrWhiteSpace(string_2))
			{
				if (int_3 >= 0)
				{
					if (int_5 < 1 || int_4 < 0 || int_4 >= int_5)
					{
						throw new ArgumentOutOfRangeException("fabricationSegmentIndex", "Chi so doan che tao khong hop le.");
					}
					if (double.IsNaN(double_1) || double.IsInfinity(double_1))
					{
						throw new ArgumentOutOfRangeException("rotationDegrees");
					}
					J27MutaYmmg = frameMemberId_1;
					pgVMuzgWDxg = string_2.Trim();
					AKqM1V0L3dm = itq5sEM8ER1wN90E4Ly1_2;
					j4SM1nev18S = itq5sEM8ER1wN90E4Ly1_3;
					mUAM1shApig = frameMemberRole_1;
					VQ3M1HQ4D3p = sectionId_1;
					g1GM1URMyTR = sectionAnchor_1;
					u74M1LylSS4 = int_3;
					R6QM1CjdxqQ = double_1;
					XqAM1iDBO9e = bool_1;
					CssM1eBNt6y = ((!string.IsNullOrWhiteSpace(continuityGroup)) ? continuityGroup.Trim() : null);
					rNmM1lLuJme = nullable_2;
					dLOM1M9eYla = nullable_3;
					unCM19cr6rL = int_4;
					hEOM1xqosTh = int_5;
					return;
				}
				throw new ArgumentOutOfRangeException("fabricationSequence");
			}
			throw new ArgumentException("Ma thanh khong duoc rong.", "mark");
		}
		throw new ArgumentException("Thanh khung phai noi hai nut khac nhau.", "endNodeId");
	}
}
