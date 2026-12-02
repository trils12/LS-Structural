using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussLoadModel
{
	[CompilerGenerated]
	private readonly ObservableCollection<TrussLoadPattern> mG6lZF9eqMp = new ObservableCollection<TrussLoadPattern>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussLoadCombo> DmSlZYIlcwe = new ObservableCollection<TrussLoadCombo>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussNodalLoad> PwulZd7r2KF = new ObservableCollection<TrussNodalLoad>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussMemberLoad> HCKlZpt6nuf = new ObservableCollection<TrussMemberLoad>();

	[CompilerGenerated]
	private readonly ObservableCollection<TrussSupport> mQvlZti43sj = new ObservableCollection<TrussSupport>();

	[CompilerGenerated]
	private bool V63lZzPhjoo = true;

	[CompilerGenerated]
	private bool GfSlPVQt2nU = true;

	[CompilerGenerated]
	private bool Dj7lPnchQWH = true;

	[CompilerGenerated]
	private bool hXOlPskM2fo;

	[CompilerGenerated]
	private string ibilPH0GnhG = "CCT34";

	private static object UZHRN2QhVmpMJiBD1LwZ;

	public ObservableCollection<TrussLoadPattern> Patterns
	{
		[CompilerGenerated]
		get
		{
			return mG6lZF9eqMp;
		}
	}

	public ObservableCollection<TrussLoadCombo> Combos
	{
		[CompilerGenerated]
		get
		{
			return DmSlZYIlcwe;
		}
	}

	public ObservableCollection<TrussNodalLoad> NodalLoads
	{
		[CompilerGenerated]
		get
		{
			return PwulZd7r2KF;
		}
	}

	public ObservableCollection<TrussMemberLoad> MemberLoads
	{
		[CompilerGenerated]
		get
		{
			return HCKlZpt6nuf;
		}
	}

	public ObservableCollection<TrussSupport> Supports
	{
		[CompilerGenerated]
		get
		{
			return mQvlZti43sj;
		}
	}

	public bool IncludeSelfWeight
	{
		[CompilerGenerated]
		get
		{
			return V63lZzPhjoo;
		}
		[CompilerGenerated]
		set
		{
			V63lZzPhjoo = value;
		}
	}

	public bool ApplyPlanarRestraint
	{
		[CompilerGenerated]
		get
		{
			return GfSlPVQt2nU;
		}
		[CompilerGenerated]
		set
		{
			GfSlPVQt2nU = value;
		}
	}

	public bool ReleaseWebEnds
	{
		[CompilerGenerated]
		get
		{
			return Dj7lPnchQWH;
		}
		[CompilerGenerated]
		set
		{
			Dj7lPnchQWH = value;
		}
	}

	public bool ReleaseChordEnds
	{
		[CompilerGenerated]
		get
		{
			return hXOlPskM2fo;
		}
		[CompilerGenerated]
		set
		{
			hXOlPskM2fo = value;
		}
	}

	public string MaterialGrade
	{
		[CompilerGenerated]
		get
		{
			return ibilPH0GnhG;
		}
		[CompilerGenerated]
		set
		{
			ibilPH0GnhG = value;
		}
	}

	public int OrphanCount => Enumerable.Count(NodalLoads, (TrussNodalLoad l) => l.IsOrphan) + Enumerable.Count(MemberLoads, (TrussMemberLoad l) => l.IsOrphan) + Enumerable.Count(Supports, (TrussSupport s) => s.IsOrphan);

	public void T9qlZab7cZa()
	{
		Patterns.Clear();
		Combos.Clear();
		Patterns.Add(new TrussLoadPattern
		{
			Name = "TT",
			Kind = TrussLoadPatternKind.Dead,
			SelfWeightMultiplier = 1.0,
			IsBuiltIn = true,
			DisplayColorHex = "#FF5252"
		});
		Patterns.Add(new TrussLoadPattern
		{
			Name = "TTHT",
			Kind = TrussLoadPatternKind.SuperDead,
			IsBuiltIn = true,
			DisplayColorHex = "#FF9800"
		});
		Patterns.Add(new TrussLoadPattern
		{
			Name = "HTMAI",
			Kind = TrussLoadPatternKind.RoofLive,
			IsBuiltIn = true,
			DisplayColorHex = "#4CAF50"
		});
		Patterns.Add(new TrussLoadPattern
		{
			Name = "GIOX",
			Kind = TrussLoadPatternKind.Wind,
			IsBuiltIn = true,
			DisplayColorHex = "#29B6F6"
		});
		Patterns.Add(new TrussLoadPattern
		{
			Name = "GIOXX",
			Kind = TrussLoadPatternKind.Wind,
			IsBuiltIn = true,
			DisplayColorHex = "#7E57C2"
		});
		Combos.Add(Combo("TH1", T("TT", 1.1), T("TTHT", 1.15), T("HTMAI", 1.3)));
		Combos.Add(Combo("TH2", T("TT", 1.1), T("TTHT", 1.15), T("GIOX", 2.1)));
		Combos.Add(Combo("TH3", T("TT", 1.1), T("TTHT", 1.15), T("GIOXX", 2.1)));
		Combos.Add(Combo("TH4", T("TT", 1.1), T("TTHT", 1.15), T("HTMAI", 1.17), T("GIOX", 1.89)));
		Combos.Add(Combo("TH5", T("TT", 1.1), T("TTHT", 1.15), T("HTMAI", 1.17), T("GIOXX", 1.89)));
		Combos.Add(Combo("TH_SD", T("TT", 1.0), T("TTHT", 1.0), T("HTMAI", 1.0)));
		TrussLoadCombo trussLoadCombo = new TrussLoadCombo
		{
			Name = "BAO",
			EtabsType = 1
		};
		for (int i = 1; i <= 5; i++)
		{
			trussLoadCombo.Terms.Add(new TrussLoadComboTerm
			{
				PatternName = "TH" + i,
				Factor = 1.0
			});
		}
		Combos.Add(trussLoadCombo);
	}

	private static TrussLoadComboTerm T(string p, double f)
	{
		return new TrussLoadComboTerm
		{
			PatternName = p,
			Factor = f
		};
	}

	private static TrussLoadCombo Combo(string name, params TrussLoadComboTerm[] terms)
	{
		TrussLoadCombo trussLoadCombo = new TrussLoadCombo();
		trussLoadCombo.Name = name;
		trussLoadCombo.EtabsType = 0;
		trussLoadCombo.Terms.AddRange(terms);
		return trussLoadCombo;
	}

	public void aRGlZKX94un(IList<TrussNodeData> ilist_0)
	{
		if (Supports.Count <= 0 && ilist_0 != null)
		{
			List<TrussNodeData> list = (from n in ilist_0
				where n.IsSupport && !string.IsNullOrEmpty(n.Key)
				orderby n.X
				select n).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				Supports.Add(new TrussSupport
				{
					NodeKey = list[num].Key,
					Type = ((num == 0) ? TrussSupportType.Pinned : TrussSupportType.RollerX),
					LastX = list[num].X,
					LastY = list[num].Y,
					ResolvedNodeId = list[num].Id
				});
			}
		}
	}

	public void BlClZE6lwsI(IList<TrussNodeData> ilist_0, IList<TrussMemberData> ilist_1)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		Dictionary<string, TrussNodeData> dictionary = new Dictionary<string, TrussNodeData>(StringComparer.Ordinal);
		foreach (TrussNodeData item in ilist_0)
		{
			if (!string.IsNullOrEmpty(item.Key))
			{
				dictionary[item.Key] = item;
			}
		}
		Dictionary<int, TrussNodeData> dictionary2 = ilist_0.ToDictionary((TrussNodeData n) => n.Id);
		Dictionary<string, TrussMemberData> dictionary3 = new Dictionary<string, TrussMemberData>(StringComparer.Ordinal);
		if (ilist_1 != null)
		{
			foreach (TrussMemberData item2 in ilist_1)
			{
				string text = TrussMemberKeyHelper.vlLlZOC6tlF(item2, dictionary2);
				if (!string.IsNullOrEmpty(text))
				{
					dictionary3[text] = item2;
				}
			}
		}
		foreach (TrussNodalLoad nodalLoad in NodalLoads)
		{
			if (string.IsNullOrEmpty(nodalLoad.NodeKey) || !dictionary.TryGetValue(nodalLoad.NodeKey, out var value))
			{
				nodalLoad.ResolvedNodeId = -1;
				nodalLoad.IsOrphan = true;
				continue;
			}
			nodalLoad.ResolvedNodeId = value.Id;
			nodalLoad.LastX = value.X;
			nodalLoad.LastY = value.Y;
			nodalLoad.IsOrphan = false;
		}
		foreach (TrussSupport support in Supports)
		{
			if (string.IsNullOrEmpty(support.NodeKey) || !dictionary.TryGetValue(support.NodeKey, out var value2))
			{
				support.ResolvedNodeId = -1;
				support.IsOrphan = true;
				continue;
			}
			support.ResolvedNodeId = value2.Id;
			support.LastX = value2.X;
			support.LastY = value2.Y;
			support.IsOrphan = false;
		}
		foreach (TrussMemberLoad memberLoad in MemberLoads)
		{
			if (string.IsNullOrEmpty(memberLoad.MemberKey) || !dictionary3.TryGetValue(memberLoad.MemberKey, out var value3))
			{
				memberLoad.ResolvedMemberId = -1;
				memberLoad.IsOrphan = true;
				continue;
			}
			memberLoad.ResolvedMemberId = value3.Id;
			memberLoad.IsOrphan = false;
			if (dictionary2.TryGetValue(value3.StartNodeId, out var value4) && dictionary2.TryGetValue(value3.EndNodeId, out var value5))
			{
				memberLoad.LastMidX = (value4.X + value5.X) / 2.0;
				memberLoad.LastMidY = (value4.Y + value5.Y) / 2.0;
			}
		}
	}

	public TrussNodalLoad wYAlZ4oACbp(TrussNodeData trussNodeData_0, string string_1)
	{
		if (trussNodeData_0 == null || string.IsNullOrEmpty(trussNodeData_0.Key))
		{
			return null;
		}
		TrussNodalLoad trussNodalLoad = NodalLoads.FirstOrDefault((TrussNodalLoad l) => l.NodeKey == trussNodeData_0.Key && l.PatternName == string_1);
		if (trussNodalLoad == null)
		{
			TrussNodalLoad trussNodalLoad2 = new TrussNodalLoad
			{
				NodeKey = trussNodeData_0.Key,
				PatternName = string_1,
				LastX = trussNodeData_0.X,
				LastY = trussNodeData_0.Y,
				ResolvedNodeId = trussNodeData_0.Id
			};
			NodalLoads.Add(trussNodalLoad2);
			return trussNodalLoad2;
		}
		return trussNodalLoad;
	}

	public TrussMemberLoad dPblZoI1gBr(string string_1, string string_2, double double_0, double double_1, int int_0)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return null;
		}
		TrussMemberLoad trussMemberLoad = MemberLoads.FirstOrDefault((TrussMemberLoad l) => l.MemberKey == string_1 && l.PatternName == string_2);
		if (trussMemberLoad == null)
		{
			TrussMemberLoad trussMemberLoad2 = new TrussMemberLoad
			{
				MemberKey = string_1,
				PatternName = string_2,
				LastMidX = double_0,
				LastMidY = double_1,
				ResolvedMemberId = int_0
			};
			MemberLoads.Add(trussMemberLoad2);
			return trussMemberLoad2;
		}
		return trussMemberLoad;
	}

	public TrussSupport V6PlZkkGtwa(TrussNodeData trussNodeData_0)
	{
		if (trussNodeData_0 == null || string.IsNullOrEmpty(trussNodeData_0.Key))
		{
			return null;
		}
		TrussSupport trussSupport = Supports.FirstOrDefault((TrussSupport s) => s.NodeKey == trussNodeData_0.Key);
		if (trussSupport != null)
		{
			return trussSupport;
		}
		TrussSupport trussSupport2 = new TrussSupport
		{
			NodeKey = trussNodeData_0.Key,
			LastX = trussNodeData_0.X,
			LastY = trussNodeData_0.Y,
			ResolvedNodeId = trussNodeData_0.Id
		};
		Supports.Add(trussSupport2);
		return trussSupport2;
	}

	public int S8VlZAjgc5r()
	{
		int num = 0;
		foreach (TrussNodalLoad item in NodalLoads.Where((TrussNodalLoad x) => x.IsOrphan).ToList())
		{
			NodalLoads.Remove(item);
			num++;
		}
		foreach (TrussMemberLoad item2 in MemberLoads.Where((TrussMemberLoad x) => x.IsOrphan).ToList())
		{
			MemberLoads.Remove(item2);
			num++;
		}
		foreach (TrussSupport item3 in Supports.Where((TrussSupport x) => x.IsOrphan).ToList())
		{
			Supports.Remove(item3);
			num++;
		}
		return num;
	}

	internal static bool njUpbGQhnWYlix35NvQm()
	{
		return UZHRN2QhVmpMJiBD1LwZ == null;
	}
}
