using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftAutosaveService
{
	private readonly DraftFileStore F7klpxoDePq;

	private readonly AutosaveLocator wm0lpmieCAA;

	internal static object G0gVqHQINB8rbiQ8KV7t;

	public DraftAutosaveService(DraftFileStore? draftFileStore_1 = null, AutosaveLocator? autosaveLocator_1 = null)
	{
		F7klpxoDePq = draftFileStore_1 ?? new DraftFileStore();
		wm0lpmieCAA = autosaveLocator_1 ?? new AutosaveLocator();
	}

	public void K7ulpMqoy9t(DraftSession draftSession_0, string string_0, DateTime dateTime_0)
	{
		if (draftSession_0 == null)
		{
			throw new ArgumentNullException("session");
		}
		F7klpxoDePq.Smyld4D9vM7(string_0, draftSession_0.Document, dateTime_0);
		draftSession_0.History.AiklFu2Z9TW();
	}

	public bool Autosave(DraftSession session, string documentFingerprint, DateTime savedAtUtc)
	{
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		if (!session.IsDirty)
		{
			return false;
		}
		string string_ = wm0lpmieCAA.Ak2lpUdJmWw(session.Document.Id, documentFingerprint);
		F7klpxoDePq.Smyld4D9vM7(string_, session.Document, savedAtUtc);
		return true;
	}

	public DraftSession Load(string filePath)
	{
		return new DraftSession(F7klpxoDePq.Load(filePath));
	}

	public AutosaveFileInfo? pADlp9B8Ir4(DraftSession draftSession_0, string string_0, string? manualDraftPath)
	{
		if (draftSession_0 == null)
		{
			throw new ArgumentNullException("session");
		}
		return wm0lpmieCAA.sBflpL0PW6T(draftSession_0.Document.Id, string_0, manualDraftPath);
	}

	internal static bool eYs3OwQIcPPdlqoj2xpK()
	{
		return G0gVqHQINB8rbiQ8KV7t == null;
	}
}
