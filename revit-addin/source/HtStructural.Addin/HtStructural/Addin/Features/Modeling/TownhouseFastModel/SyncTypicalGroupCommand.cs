using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SyncTypicalGroupCommand : IDraftCommand
{
	private readonly TypicalGroupId qOcMsR5h3UD;

	private readonly List<StructuralElement> hbfMsJ2utA8 = new List<StructuralElement>();

	private readonly List<DraftEntityId> HRPMsDMu0M7 = new List<DraftEntityId>();

	internal static object FAAKKcQSwEOgasFHynot;

	public string Description => "Đồng bộ tầng điển hình";

	public SyncTypicalGroupCommand(TypicalGroupId typicalGroupId_1)
	{
		qOcMsR5h3UD = typicalGroupId_1;
	}

	public void Execute(DraftDocument draftDocument_0)
	{
		if (!draftDocument_0.VoglgiIWFE4(qOcMsR5h3UD, out var r9YJ538KOJ7))
		{
			throw new InvalidOperationException("Khong tim thay typical group.");
		}
		hbfMsJ2utA8.Clear();
		HRPMsDMu0M7.Clear();
		hbfMsJ2utA8.AddRange(draftDocument_0.Elements.Where((StructuralElement item) => r9YJ538KOJ7.MemberLevelIds.Contains(item.LevelId)));
		foreach (StructuralElement item in hbfMsJ2utA8.OrderBy((StructuralElement item) => (!(item is SlabOpeningElement)) ? 1 : 0))
		{
			draftDocument_0.zCSlgxtkNOk(item.Id);
		}
		List<DraftEntityId> list = (from item in draftDocument_0.Elements
			where item.LevelId == r9YJ538KOJ7.TemplateLevelId
			select item.Id).ToList();
		if (list.Count != 0)
		{
			ElementEditOperations.uuMldmqFsYL(draftDocument_0, list, r9YJ538KOJ7.MemberLevelIds, out IReadOnlyList<DraftEntityId> ireadOnlyList_).Execute(draftDocument_0);
			HRPMsDMu0M7.AddRange(ireadOnlyList_);
		}
	}

	public void Undo(DraftDocument document)
	{
		foreach (DraftEntityId item in HRPMsDMu0M7)
		{
			document.zCSlgxtkNOk(item);
		}
		foreach (StructuralElement item2 in hbfMsJ2utA8.OrderBy((StructuralElement item) => (item is SlabOpeningElement) ? 1 : 0))
		{
			document.asClgnOdu63(item2);
		}
	}

	internal static bool G4fYHQQSQoAKoEduj7kS()
	{
		return FAAKKcQSwEOgasFHynot == null;
	}
}
