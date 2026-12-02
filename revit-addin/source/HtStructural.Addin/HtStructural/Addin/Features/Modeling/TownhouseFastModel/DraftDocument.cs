using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftDocument
{
	private readonly Dictionary<DraftLevelId, DraftLevel> Wl3lgvMnyFp = new Dictionary<DraftLevelId, DraftLevel>();

	private readonly Dictionary<DraftEntityId, DraftGrid> GxnlgBsEaZg = new Dictionary<DraftEntityId, DraftGrid>();

	private readonly Dictionary<DraftSectionId, SectionProfile> klklgGJEFdt = new Dictionary<DraftSectionId, SectionProfile>();

	private readonly Dictionary<DraftEntityId, StructuralElement> Ku2lghBEWGt = new Dictionary<DraftEntityId, StructuralElement>();

	private readonly Dictionary<TypicalGroupId, TypicalFloorGroup> khPlgwYXaV2 = new Dictionary<TypicalGroupId, TypicalFloorGroup>();

	[CompilerGenerated]
	private readonly DraftProjectId PrUlgQDMegA;

	[CompilerGenerated]
	private readonly string d9mlg6baum0;

	[CompilerGenerated]
	private DraftBoundary? O2rlgrLS5Yy;

	private static object c9Dts6QX1nLomfXEZVUO;

	public DraftProjectId Id
	{
		[CompilerGenerated]
		get
		{
			return PrUlgQDMegA;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return d9mlg6baum0;
		}
	}

	public DraftBoundary? SiteBoundary
	{
		[CompilerGenerated]
		get
		{
			return O2rlgrLS5Yy;
		}
		[CompilerGenerated]
		private set
		{
			O2rlgrLS5Yy = value;
		}
	}

	public IReadOnlyCollection<DraftLevel> Levels => Snapshot(Wl3lgvMnyFp.Values);

	public IReadOnlyCollection<DraftGrid> Grids => Snapshot(GxnlgBsEaZg.Values);

	public IReadOnlyCollection<SectionProfile> Sections => Snapshot(klklgGJEFdt.Values);

	public IReadOnlyCollection<StructuralElement> Elements => Snapshot(Ku2lghBEWGt.Values);

	public IReadOnlyCollection<TypicalFloorGroup> TypicalFloorGroups => Snapshot(khPlgwYXaV2.Values);

	public DraftDocument(DraftProjectId draftProjectId_1, string string_1)
	{
		if (draftProjectId_1.IsEmpty)
		{
			throw new ArgumentException("Project ID khong duoc rong.", "id");
		}
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten project khong duoc rong.", "name");
		}
		PrUlgQDMegA = draftProjectId_1;
		d9mlg6baum0 = string_1.Trim();
	}

	public void Deelqp7y8N8(DraftLevel draftLevel_0)
	{
		if (draftLevel_0 == null)
		{
			throw new ArgumentNullException("level");
		}
		raelgPeItJl(Wl3lgvMnyFp, draftLevel_0.Id, draftLevel_0, "Level ID da ton tai.");
	}

	public void uBqlqtuHwcc(DraftGrid draftGrid_0)
	{
		if (draftGrid_0 == null)
		{
			throw new ArgumentNullException("grid");
		}
		raelgPeItJl(GxnlgBsEaZg, draftGrid_0.Id, draftGrid_0, "Grid ID da ton tai.");
	}

	public void RROlqzT9USG(SectionProfile sectionProfile_0)
	{
		if (sectionProfile_0 == null)
		{
			throw new ArgumentNullException("section");
		}
		raelgPeItJl(klklgGJEFdt, sectionProfile_0.Id, sectionProfile_0, "Section ID da ton tai.");
	}

	public bool eyKlgVL7KLM(SectionProfile sectionProfile_0)
	{
		if (sectionProfile_0 == null)
		{
			throw new ArgumentNullException("section");
		}
		if (!klklgGJEFdt.ContainsKey(sectionProfile_0.Id))
		{
			return false;
		}
		klklgGJEFdt[sectionProfile_0.Id] = sectionProfile_0;
		return true;
	}

	public void asClgnOdu63(StructuralElement structuralElement_0)
	{
		if (structuralElement_0 == null)
		{
			throw new ArgumentNullException("element");
		}
		raelgPeItJl(Ku2lghBEWGt, structuralElement_0.Id, structuralElement_0, "Element ID da ton tai.");
	}

	public void jsAlgsFDq3n(DraftBoundary? njT0WZlqOmatJyYnDuQ3_1)
	{
		SiteBoundary = njT0WZlqOmatJyYnDuQ3_1;
	}

	public bool CJqlgHN2OXp(DraftLevelId cg7MEClqRoP1PRRXRqF0_0, out DraftLevel draftLevel_0)
	{
		return Wl3lgvMnyFp.TryGetValue(cg7MEClqRoP1PRRXRqF0_0, out draftLevel_0);
	}

	public bool imglgUvROSb(DraftEntityId draftEntityId_0, out DraftGrid draftGrid_0)
	{
		return GxnlgBsEaZg.TryGetValue(draftEntityId_0, out draftGrid_0);
	}

	public bool CKklgLXWDhO(DraftSectionId draftSectionId_0, out SectionProfile sectionProfile_0)
	{
		return klklgGJEFdt.TryGetValue(draftSectionId_0, out sectionProfile_0);
	}

	public bool boXlgCnG9Rl(DraftEntityId draftEntityId_0, out StructuralElement structuralElement_0)
	{
		return Ku2lghBEWGt.TryGetValue(draftEntityId_0, out structuralElement_0);
	}

	public bool VoglgiIWFE4(TypicalGroupId typicalGroupId_0, out TypicalFloorGroup typicalFloorGroup_0)
	{
		return khPlgwYXaV2.TryGetValue(typicalGroupId_0, out typicalFloorGroup_0);
	}

	public TypicalFloorGroup? d1HlgeZSMfa(DraftLevelId cg7MEClqRoP1PRRXRqF0_0)
	{
		return khPlgwYXaV2.Values.FirstOrDefault((TypicalFloorGroup item) => item.Contains(cg7MEClqRoP1PRRXRqF0_0));
	}

	public void Q7qlgltgSsq(TypicalFloorGroup typicalFloorGroup_0)
	{
		if (typicalFloorGroup_0 == null)
		{
			throw new ArgumentNullException("group");
		}
		if (CJqlgHN2OXp(typicalFloorGroup_0.TemplateLevelId, out var _) && !typicalFloorGroup_0.MemberLevelIds.Any((DraftLevelId id) => !CJqlgHN2OXp(id, out var _)))
		{
			if (khPlgwYXaV2.Values.Any((TypicalFloorGroup existing) => existing.Contains(typicalFloorGroup_0.TemplateLevelId) || typicalFloorGroup_0.MemberLevelIds.Any(existing.Contains)))
			{
				throw new InvalidOperationException("Level da thuoc typical group khac.");
			}
			raelgPeItJl(khPlgwYXaV2, typicalFloorGroup_0.Id, typicalFloorGroup_0, "Typical group ID da ton tai.");
			return;
		}
		throw new InvalidOperationException("Typical group tham chieu level khong ton tai.");
	}

	public bool e2ulgMV8YOc(TypicalFloorGroup typicalFloorGroup_0)
	{
		if (typicalFloorGroup_0 == null)
		{
			throw new ArgumentNullException("group");
		}
		if (!khPlgwYXaV2.ContainsKey(typicalFloorGroup_0.Id))
		{
			return false;
		}
		khPlgwYXaV2[typicalFloorGroup_0.Id] = typicalFloorGroup_0;
		return true;
	}

	public bool CD3lg9OFKTG(TypicalGroupId typicalGroupId_0)
	{
		return khPlgwYXaV2.Remove(typicalGroupId_0);
	}

	public bool zCSlgxtkNOk(DraftEntityId draftEntityId_0)
	{
		return Ku2lghBEWGt.Remove(draftEntityId_0);
	}

	public bool gvVlgmw3ETo(StructuralElement structuralElement_0)
	{
		if (structuralElement_0 == null)
		{
			throw new ArgumentNullException("element");
		}
		if (Ku2lghBEWGt.ContainsKey(structuralElement_0.Id))
		{
			Ku2lghBEWGt[structuralElement_0.Id] = structuralElement_0;
			return true;
		}
		return false;
	}

	public bool Jnclgjm1gK6(DraftGrid draftGrid_0)
	{
		if (draftGrid_0 != null)
		{
			if (!GxnlgBsEaZg.ContainsKey(draftGrid_0.Id))
			{
				return false;
			}
			GxnlgBsEaZg[draftGrid_0.Id] = draftGrid_0;
			return true;
		}
		throw new ArgumentNullException("grid");
	}

	public bool WNLlgNo1K4T(DraftEntityId draftEntityId_0)
	{
		if (!Ku2lghBEWGt.ContainsKey(draftEntityId_0) && !GxnlgBsEaZg.ContainsKey(draftEntityId_0))
		{
			if (SiteBoundary == null)
			{
				return false;
			}
			return SiteBoundary.Id == draftEntityId_0;
		}
		return true;
	}

	public bool JLdlgc7fXJm(DraftEntityId draftEntityId_0)
	{
		return GxnlgBsEaZg.Remove(draftEntityId_0);
	}

	public bool tw3lgTD0GKP(DraftLevelId cg7MEClqRoP1PRRXRqF0_0)
	{
		if (!Ku2lghBEWGt.Values.Any((StructuralElement element) => element.LevelId == cg7MEClqRoP1PRRXRqF0_0))
		{
			if (khPlgwYXaV2.Values.Any((TypicalFloorGroup group) => group.Contains(cg7MEClqRoP1PRRXRqF0_0)))
			{
				return false;
			}
			return Wl3lgvMnyFp.Remove(cg7MEClqRoP1PRRXRqF0_0);
		}
		return false;
	}

	public bool Hjjlg32Zv0L(DraftLevel draftLevel_0)
	{
		if (draftLevel_0 != null)
		{
			if (!Wl3lgvMnyFp.ContainsKey(draftLevel_0.Id))
			{
				return false;
			}
			Wl3lgvMnyFp[draftLevel_0.Id] = draftLevel_0;
			return true;
		}
		throw new ArgumentNullException("level");
	}

	public bool W3PlgZpCfh6(DraftSectionId draftSectionId_0)
	{
		if (!Ku2lghBEWGt.Values.Any((StructuralElement element) => element.SectionProfileId == draftSectionId_0))
		{
			return klklgGJEFdt.Remove(draftSectionId_0);
		}
		return false;
	}

	private static IReadOnlyCollection<T> Snapshot<T>(IEnumerable<T> values)
	{
		return new ReadOnlyCollection<T>(values.ToList());
	}

	private static void raelgPeItJl<T, U>(IDictionary<T, U> idictionary_0, T gparam_0, U gparam_1, string string_1)
	{
		if (idictionary_0.ContainsKey(gparam_0))
		{
			throw new InvalidOperationException(string_1);
		}
		idictionary_0.Add(gparam_0, gparam_1);
	}

	internal static bool GM8MRFQX7OjaLKAx2q21()
	{
		return c9Dts6QX1nLomfXEZVUO == null;
	}
}
