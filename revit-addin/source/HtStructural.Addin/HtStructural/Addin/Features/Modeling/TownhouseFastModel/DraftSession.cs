using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftSession
{
	[CompilerGenerated]
	private readonly DraftDocument jAulAkZYvms;

	[CompilerGenerated]
	private readonly DraftCommandHistory F8GlAAUkOQg;

	[CompilerGenerated]
	private readonly DraftSelection NK8lAFnaFVL;

	private static object YfLv06Q2z9IbhfTKlt5D;

	public DraftDocument Document
	{
		[CompilerGenerated]
		get
		{
			return jAulAkZYvms;
		}
	}

	public DraftCommandHistory History
	{
		[CompilerGenerated]
		get
		{
			return F8GlAAUkOQg;
		}
	}

	public DraftSelection Selection
	{
		[CompilerGenerated]
		get
		{
			return NK8lAFnaFVL;
		}
	}

	public bool IsDirty => History.IsDirty;

	public DraftSession(DraftDocument draftDocument_1)
	{
		jAulAkZYvms = draftDocument_1 ?? throw new ArgumentNullException("document");
		F8GlAAUkOQg = new DraftCommandHistory(Document);
		NK8lAFnaFVL = new DraftSelection();
	}

	public void jsllAo6DhwW(IDraftCommand iDraftCommand_0)
	{
		History.VaLlF5Zde50(iDraftCommand_0);
		Selection.ChYldG3IJOt(Document);
	}

	public bool Undo()
	{
		bool flag = History.Undo();
		if (flag)
		{
			Selection.ChYldG3IJOt(Document);
		}
		return flag;
	}

	public bool Redo()
	{
		bool flag = History.Redo();
		if (flag)
		{
			Selection.ChYldG3IJOt(Document);
		}
		return flag;
	}

	internal static bool MtfqXGQfVvFe6IJ1F7XA()
	{
		return YfLv06Q2z9IbhfTKlt5D == null;
	}
}
