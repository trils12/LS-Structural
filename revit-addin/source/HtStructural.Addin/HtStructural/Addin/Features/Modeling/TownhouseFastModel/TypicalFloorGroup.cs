using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TypicalFloorGroup
{
	[CompilerGenerated]
	private readonly TypicalGroupId IkrlqoxW9rt;

	[CompilerGenerated]
	private readonly string SZglqkXJMBX;

	[CompilerGenerated]
	private readonly DraftLevelId wcalqABrUeK;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftLevelId> aR0lqFC851B;

	private static object OkqmStQX81d3nufuHBaH;

	public TypicalGroupId Id
	{
		[CompilerGenerated]
		get
		{
			return IkrlqoxW9rt;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return SZglqkXJMBX;
		}
	}

	public DraftLevelId TemplateLevelId
	{
		[CompilerGenerated]
		get
		{
			return wcalqABrUeK;
		}
	}

	public IReadOnlyList<DraftLevelId> MemberLevelIds
	{
		[CompilerGenerated]
		get
		{
			return aR0lqFC851B;
		}
	}

	public TypicalFloorGroup(TypicalGroupId typicalGroupId_1, string string_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, IEnumerable<DraftLevelId> ienumerable_0)
	{
		if (!typicalGroupId_1.IsEmpty)
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				if (!cg7MEClqRoP1PRRXRqF0_1.IsEmpty)
				{
					object obj;
					if (ienumerable_0 != null)
					{
						obj = ienumerable_0.Where((DraftLevelId item) => item != cg7MEClqRoP1PRRXRqF0_1).Distinct().ToList();
						if (obj != null)
						{
							List<DraftLevelId> list = (List<DraftLevelId>)obj;
							if (list.Count == 0)
							{
								throw new ArgumentException("Typical group phai co it nhat mot member level.", "memberLevelIds");
							}
							IkrlqoxW9rt = typicalGroupId_1;
							SZglqkXJMBX = string_1.Trim();
							wcalqABrUeK = cg7MEClqRoP1PRRXRqF0_1;
							aR0lqFC851B = new ReadOnlyCollection<DraftLevelId>(list);
							return;
						}
					}
					else
					{
						obj = null;
					}
					throw new ArgumentNullException("memberLevelIds");
				}
				throw new ArgumentException("Template level ID khong duoc rong.", "templateLevelId");
			}
			throw new ArgumentException("Ten typical group khong duoc rong.", "name");
		}
		throw new ArgumentException("Typical group ID khong duoc rong.", "id");
	}

	public bool Contains(DraftLevelId levelId)
	{
		if (TemplateLevelId == levelId)
		{
			return true;
		}
		return MemberLevelIds.Contains(levelId);
	}

	internal static bool DLvP7RQX5wERoKPFJp1x()
	{
		return OkqmStQX81d3nufuHBaH == null;
	}
}
