using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Commit;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CommitPreview
{
	[CompilerGenerated]
	private readonly IReadOnlyList<CommitPreviewItem> glvMnPvg72S;

	internal static object b9PFAOQyWbjlYN9uu5KT;

	public IReadOnlyList<CommitPreviewItem> Items
	{
		[CompilerGenerated]
		get
		{
			return glvMnPvg72S;
		}
	}

	public bool CanCommit => Items.All((CommitPreviewItem item) => item.Disposition != CommitDisposition.Error);

	public string Summary => $"Tạo {Count(CommitDisposition.Create)} | Cập nhật {Count(CommitDisposition.Update)} | Cảnh báo {Count(CommitDisposition.Warning)} | Lỗi {Count(CommitDisposition.Error)}";

	public CommitPreview(IEnumerable<CommitPreviewItem> ienumerable_0)
	{
		glvMnPvg72S = new ReadOnlyCollection<CommitPreviewItem>(ienumerable_0.ToList());
	}

	public int Count(CommitDisposition value)
	{
		return Enumerable.Count(Items, (CommitPreviewItem item) => item.Disposition == value);
	}

	internal static bool CD0RVQQy8rXWZuBbUQHZ()
	{
		return b9PFAOQyWbjlYN9uu5KT == null;
	}
}
