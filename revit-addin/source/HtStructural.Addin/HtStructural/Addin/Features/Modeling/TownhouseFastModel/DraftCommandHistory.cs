using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftCommandHistory
{
	private sealed class cpsEqKJ8JBsYENBg0Gay
	{
		[CompilerGenerated]
		private readonly IDraftCommand WsPJ8DtjCRD;

		[CompilerGenerated]
		private readonly long D4RJ8bCktCy;

		[CompilerGenerated]
		private readonly long G4SJ8vjwW6e;

		internal static object PYrXrjf9Ov78GGfDlgim;

		public IDraftCommand Command
		{
			[CompilerGenerated]
			get
			{
				return WsPJ8DtjCRD;
			}
		}

		public long BeforeToken
		{
			[CompilerGenerated]
			get
			{
				return D4RJ8bCktCy;
			}
		}

		public long AfterToken
		{
			[CompilerGenerated]
			get
			{
				return G4SJ8vjwW6e;
			}
		}

		public cpsEqKJ8JBsYENBg0Gay(IDraftCommand iDraftCommand_1, long long_2, long long_3)
		{
			WsPJ8DtjCRD = iDraftCommand_1;
			D4RJ8bCktCy = long_2;
			G4SJ8vjwW6e = long_3;
		}

		internal static bool uKAlSqf9qXaHT35NbquG()
		{
			return PYrXrjf9Ov78GGfDlgim == null;
		}
	}

	private readonly DraftDocument FvtlF1f3tHn;

	private readonly List<cpsEqKJ8JBsYENBg0Gay> Mg1lF7ounwI = new List<cpsEqKJ8JBsYENBg0Gay>();

	private int zEhlFOFeYdt;

	private long IdWlFqANI0F = 1L;

	private long C2plFgWYKfO;

	private long PwxlFalnd8t;

	private static object ErJHXrQfTYdBCBsGcSUX;

	public bool CanUndo => zEhlFOFeYdt > 0;

	public bool CanRedo => zEhlFOFeYdt < Mg1lF7ounwI.Count;

	public bool IsDirty => C2plFgWYKfO != PwxlFalnd8t;

	public string? UndoDescription
	{
		get
		{
			if (CanUndo)
			{
				return Mg1lF7ounwI[zEhlFOFeYdt - 1].Command.Description;
			}
			return null;
		}
	}

	public string? RedoDescription
	{
		get
		{
			if (!CanRedo)
			{
				return null;
			}
			return Mg1lF7ounwI[zEhlFOFeYdt].Command.Description;
		}
	}

	public DraftCommandHistory(DraftDocument draftDocument_1)
	{
		FvtlF1f3tHn = draftDocument_1 ?? throw new ArgumentNullException("document");
	}

	public void VaLlF5Zde50(IDraftCommand iDraftCommand_0)
	{
		if (iDraftCommand_0 != null)
		{
			iDraftCommand_0.Execute(FvtlF1f3tHn);
			if (zEhlFOFeYdt < Mg1lF7ounwI.Count)
			{
				Mg1lF7ounwI.RemoveRange(zEhlFOFeYdt, Mg1lF7ounwI.Count - zEhlFOFeYdt);
			}
			long c2plFgWYKfO = C2plFgWYKfO;
			long num = IdWlFqANI0F++;
			Mg1lF7ounwI.Add(new cpsEqKJ8JBsYENBg0Gay(iDraftCommand_0, c2plFgWYKfO, num));
			zEhlFOFeYdt = Mg1lF7ounwI.Count;
			C2plFgWYKfO = num;
			return;
		}
		throw new ArgumentNullException("command");
	}

	public bool Undo()
	{
		if (CanUndo)
		{
			cpsEqKJ8JBsYENBg0Gay cpsEqKJ8JBsYENBg0Gay2 = Mg1lF7ounwI[zEhlFOFeYdt - 1];
			cpsEqKJ8JBsYENBg0Gay2.Command.Undo(FvtlF1f3tHn);
			zEhlFOFeYdt--;
			C2plFgWYKfO = cpsEqKJ8JBsYENBg0Gay2.BeforeToken;
			return true;
		}
		return false;
	}

	public bool Redo()
	{
		if (CanRedo)
		{
			cpsEqKJ8JBsYENBg0Gay cpsEqKJ8JBsYENBg0Gay2 = Mg1lF7ounwI[zEhlFOFeYdt];
			cpsEqKJ8JBsYENBg0Gay2.Command.Execute(FvtlF1f3tHn);
			zEhlFOFeYdt++;
			C2plFgWYKfO = cpsEqKJ8JBsYENBg0Gay2.AfterToken;
			return true;
		}
		return false;
	}

	public void AiklFu2Z9TW()
	{
		PwxlFalnd8t = C2plFgWYKfO;
	}

	public void Clear(bool markSaved = true)
	{
		Mg1lF7ounwI.Clear();
		zEhlFOFeYdt = 0;
		C2plFgWYKfO = IdWlFqANI0F++;
		if (markSaved)
		{
			PwxlFalnd8t = C2plFgWYKfO;
		}
	}

	internal static bool x7JmILQf3kAfDSluWV92()
	{
		return ErJHXrQfTYdBCBsGcSUX == null;
	}
}
