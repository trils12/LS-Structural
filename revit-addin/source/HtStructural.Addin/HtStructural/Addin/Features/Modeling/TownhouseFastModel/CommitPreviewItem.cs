using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Commit;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CommitPreviewItem
{
	[CompilerGenerated]
	private readonly CommitDisposition KSwMnxgeJG8;

	[CompilerGenerated]
	private readonly string X69MnmhLnqU;

	[CompilerGenerated]
	private readonly string TPfMnj6dkUW;

	[CompilerGenerated]
	private readonly DraftEntityId? jI1MnNoGwy7;

	[CompilerGenerated]
	private readonly DraftLevelId? VeGMncRm5DA;

	[CompilerGenerated]
	private string? v6DMnTHjAV5;

	private static object juvxhPQyIC4o9SOSPxN5;

	public CommitDisposition Disposition
	{
		[CompilerGenerated]
		get
		{
			return KSwMnxgeJG8;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return X69MnmhLnqU;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return TPfMnj6dkUW;
		}
	}

	public DraftEntityId? EntityId
	{
		[CompilerGenerated]
		get
		{
			return jI1MnNoGwy7;
		}
	}

	public DraftLevelId? LevelId
	{
		[CompilerGenerated]
		get
		{
			return VeGMncRm5DA;
		}
	}

	public string? LevelName
	{
		[CompilerGenerated]
		get
		{
			return v6DMnTHjAV5;
		}
		[CompilerGenerated]
		set
		{
			v6DMnTHjAV5 = value;
		}
	}

	public bool IsError => Disposition == CommitDisposition.Error;

	public bool IsWarning => Disposition == CommitDisposition.Warning;

	public CommitPreviewItem(CommitDisposition commitDisposition_1, string string_3, string string_4, DraftEntityId? nullable_2 = null, DraftLevelId? nullable_3 = null, string? levelName = null)
	{
		KSwMnxgeJG8 = commitDisposition_1;
		X69MnmhLnqU = string_3;
		TPfMnj6dkUW = string_4;
		jI1MnNoGwy7 = nullable_2;
		VeGMncRm5DA = nullable_3;
		LevelName = levelName;
	}

	internal static bool x4geDHQyynlQX5fHwXnM()
	{
		return juvxhPQyIC4o9SOSPxN5 == null;
	}
}
