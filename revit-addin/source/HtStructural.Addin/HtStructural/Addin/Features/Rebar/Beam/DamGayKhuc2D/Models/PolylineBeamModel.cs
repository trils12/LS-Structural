using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamModel : PolylineBeamObservableBase
{
	[CompilerGenerated]
	private Action s7cebNLl26t;

	private string kLaebcHaLhV = "DM1";

	private int TWhebTHedK1 = 1;

	private double zCieb3cZ0IG;

	private double cV2ebZNabjm = 25.0;

	private double RVSebPxNH4U = 40.0;

	private double YCSebR4H0M7 = 12.0;

	private int JcbebJjEcEu = 2;

	private int X7FebDVTP1q = 18;

	private int AlXebbcVB02 = 2;

	private int eS6ebvLYvB6 = 18;

	private bool BRZebBN8k7N = true;

	private int xBeebGQPDXN = 2;

	private int kxXebhZAuAM = 18;

	private double T2YebwVyy7E = 0.25;

	private bool aVNebQWkkgU = true;

	private int E26eb6b0X9J = 2;

	private int Ibmebr0ghBo = 18;

	private double V65ebX44yUF = 0.15;

	private bool Ii0eb0uRnWG;

	private int oeaeb23LEM4 = 2;

	private int v0lebf2MwnE = 12;

	private bool fIiebI4ILi5 = true;

	private bool jErebyZTB8d;

	private bool HHUebSlBcrd = true;

	private bool HiuebWwcpaw;

	private PolylineBeamSectionCutMode lFeeb89Snbc = PolylineBeamSectionCutMode.SupportAndMidPerSegment;

	[CompilerGenerated]
	private readonly List<PolylineBeamSectionCut> hGweb54tKqx = new List<PolylineBeamSectionCut>();

	[CompilerGenerated]
	private double DWMebuPbK9Q;

	[CompilerGenerated]
	private double ee1eb1wXUEE;

	[CompilerGenerated]
	private double JqXeb7ucbJH;

	[CompilerGenerated]
	private double ghrebOPsWdC;

	[CompilerGenerated]
	private readonly Dictionary<int, DamGayKhuc2DVec2> KsSebqS0JuM = new Dictionary<int, DamGayKhuc2DVec2>();

	[CompilerGenerated]
	private readonly ObservableCollection<PolylineBeamSegment> B3Uebg9UVBX = new ObservableCollection<PolylineBeamSegment>();

	[CompilerGenerated]
	private readonly ObservableCollection<PolylineBeamNode> vsbebalBDjg = new ObservableCollection<PolylineBeamNode>();

	private bool lMwebKQp3Ws;

	private static object QYrVaaQjMEhFo7TVxX4f;

	public string BeamName
	{
		get
		{
			return kLaebcHaLhV;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? "DM1" : value.Trim());
			if (kLaebcHaLhV != text)
			{
				kLaebcHaLhV = text;
				M7CeJsXiY0d("BeamName");
				M7CeJsXiY0d("DisplayTitle");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int BeamCount
	{
		get
		{
			return TWhebTHedK1;
		}
		set
		{
			int num = Math.Max(1, Math.Min(100, value));
			if (TWhebTHedK1 != num)
			{
				TWhebTHedK1 = num;
				M7CeJsXiY0d("BeamCount");
				M7CeJsXiY0d("DisplayTitle");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public string DisplayTitle => $"{kLaebcHaLhV} ({TWhebTHedK1} CK - {Segments.Count} đoạn)";

	public double StartElevationMm
	{
		get
		{
			return zCieb3cZ0IG;
		}
		set
		{
			double num = Math.Round(value);
			if (!(Math.Abs(zCieb3cZ0IG - num) <= 0.01))
			{
				zCieb3cZ0IG = num;
				M7CeJsXiY0d("StartElevationMm");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public double CoverMm
	{
		get
		{
			return cV2ebZNabjm;
		}
		set
		{
			double num = Math.Max(15.0, Math.Min(80.0, Math.Round(value)));
			if (!(Math.Abs(cV2ebZNabjm - num) <= 0.01))
			{
				cV2ebZNabjm = num;
				M7CeJsXiY0d("CoverMm");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public double AnchorageFactorD
	{
		get
		{
			return RVSebPxNH4U;
		}
		set
		{
			double num = Math.Max(20.0, Math.Min(65.0, Math.Round(value)));
			if (!(Math.Abs(RVSebPxNH4U - num) <= 0.01))
			{
				RVSebPxNH4U = num;
				M7CeJsXiY0d("AnchorageFactorD");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public double EndHookFactorD
	{
		get
		{
			return YCSebR4H0M7;
		}
		set
		{
			double num = Math.Max(8.0, Math.Min(25.0, Math.Round(value)));
			if (!(Math.Abs(YCSebR4H0M7 - num) <= 0.01))
			{
				YCSebR4H0M7 = num;
				M7CeJsXiY0d("EndHookFactorD");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int TopMainCount
	{
		get
		{
			return JcbebJjEcEu;
		}
		set
		{
			int num = Math.Max(2, Math.Min(12, value));
			if (JcbebJjEcEu != num)
			{
				JcbebJjEcEu = num;
				M7CeJsXiY0d("TopMainCount");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int TopMainDiameter
	{
		get
		{
			return X7FebDVTP1q;
		}
		set
		{
			int num = Math.Max(10, value);
			if (X7FebDVTP1q != num)
			{
				X7FebDVTP1q = num;
				M7CeJsXiY0d("TopMainDiameter");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int BotMainCount
	{
		get
		{
			return AlXebbcVB02;
		}
		set
		{
			int num = Math.Max(2, Math.Min(12, value));
			if (AlXebbcVB02 != num)
			{
				AlXebbcVB02 = num;
				M7CeJsXiY0d("BotMainCount");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int BotMainDiameter
	{
		get
		{
			return eS6ebvLYvB6;
		}
		set
		{
			int num = Math.Max(10, value);
			if (eS6ebvLYvB6 != num)
			{
				eS6ebvLYvB6 = num;
				M7CeJsXiY0d("BotMainDiameter");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public bool EnableTopAddRebar
	{
		get
		{
			return BRZebBN8k7N;
		}
		set
		{
			if (BRZebBN8k7N != value)
			{
				BRZebBN8k7N = value;
				M7CeJsXiY0d("EnableTopAddRebar");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int DefaultTopAddCount
	{
		get
		{
			return xBeebGQPDXN;
		}
		set
		{
			int num = Math.Max(0, Math.Min(10, value));
			if (xBeebGQPDXN != num)
			{
				xBeebGQPDXN = num;
				M7CeJsXiY0d("DefaultTopAddCount");
				VTpeblVeNHR();
			}
		}
	}

	public int DefaultTopAddDiameter
	{
		get
		{
			return kxXebhZAuAM;
		}
		set
		{
			int num = Math.Max(10, value);
			if (kxXebhZAuAM != num)
			{
				kxXebhZAuAM = num;
				M7CeJsXiY0d("DefaultTopAddDiameter");
				VTpeblVeNHR();
			}
		}
	}

	public double DefaultTopAddReachRatio
	{
		get
		{
			return T2YebwVyy7E;
		}
		set
		{
			double num = Math.Max(0.1, Math.Min(0.45, Math.Round(value, 2)));
			if (Math.Abs(T2YebwVyy7E - num) > 0.001)
			{
				T2YebwVyy7E = num;
				M7CeJsXiY0d("DefaultTopAddReachRatio");
				VTpeblVeNHR();
			}
		}
	}

	public bool EnableBotAddRebar
	{
		get
		{
			return aVNebQWkkgU;
		}
		set
		{
			if (aVNebQWkkgU != value)
			{
				aVNebQWkkgU = value;
				M7CeJsXiY0d("EnableBotAddRebar");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public int DefaultBotAddCount
	{
		get
		{
			return E26eb6b0X9J;
		}
		set
		{
			int num = Math.Max(0, Math.Min(10, value));
			if (E26eb6b0X9J != num)
			{
				E26eb6b0X9J = num;
				M7CeJsXiY0d("DefaultBotAddCount");
				IFxebMJdrvn();
			}
		}
	}

	public int DefaultBotAddDiameter
	{
		get
		{
			return Ibmebr0ghBo;
		}
		set
		{
			int num = Math.Max(10, value);
			if (Ibmebr0ghBo != num)
			{
				Ibmebr0ghBo = num;
				M7CeJsXiY0d("DefaultBotAddDiameter");
				IFxebMJdrvn();
			}
		}
	}

	public double DefaultBotAddTrimRatio
	{
		get
		{
			return V65ebX44yUF;
		}
		set
		{
			double num = Math.Max(0.0, Math.Min(0.4, Math.Round(value, 2)));
			if (Math.Abs(V65ebX44yUF - num) > 0.001)
			{
				V65ebX44yUF = num;
				M7CeJsXiY0d("DefaultBotAddTrimRatio");
				IFxebMJdrvn();
			}
		}
	}

	public bool EnableSideRebar
	{
		get
		{
			return Ii0eb0uRnWG;
		}
		set
		{
			if (Ii0eb0uRnWG != value)
			{
				Ii0eb0uRnWG = value;
				M7CeJsXiY0d("EnableSideRebar");
				if (!Ii0eb0uRnWG || !Segments.All((PolylineBeamSegment s) => s.SideBarCount <= 0))
				{
					s7cebNLl26t?.Invoke();
				}
				else
				{
					F0Ieb9D9u2o();
				}
			}
		}
	}

	public int DefaultSideBarCount
	{
		get
		{
			return oeaeb23LEM4;
		}
		set
		{
			int num = Math.Max(0, Math.Min(8, value));
			if (oeaeb23LEM4 != num)
			{
				oeaeb23LEM4 = num;
				M7CeJsXiY0d("DefaultSideBarCount");
				F0Ieb9D9u2o();
			}
		}
	}

	public int DefaultSideBarDiameter
	{
		get
		{
			return v0lebf2MwnE;
		}
		set
		{
			int num = Math.Max(10, value);
			if (v0lebf2MwnE != num)
			{
				v0lebf2MwnE = num;
				M7CeJsXiY0d("DefaultSideBarDiameter");
				F0Ieb9D9u2o();
			}
		}
	}

	public bool ShowMcd
	{
		get
		{
			return fIiebI4ILi5;
		}
		set
		{
			if (fIiebI4ILi5 != value)
			{
				fIiebI4ILi5 = value;
				M7CeJsXiY0d("ShowMcd");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public bool ShowPullout
	{
		get
		{
			return jErebyZTB8d;
		}
		set
		{
			if (jErebyZTB8d != value)
			{
				jErebyZTB8d = value;
				M7CeJsXiY0d("ShowPullout");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public bool ShowMcn
	{
		get
		{
			return HHUebSlBcrd;
		}
		set
		{
			if (HHUebSlBcrd != value)
			{
				HHUebSlBcrd = value;
				M7CeJsXiY0d("ShowMcn");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public bool ShowSchedule
	{
		get
		{
			return HiuebWwcpaw;
		}
		set
		{
			if (HiuebWwcpaw != value)
			{
				HiuebWwcpaw = value;
				M7CeJsXiY0d("ShowSchedule");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public PolylineBeamSectionCutMode SectionCutMode
	{
		get
		{
			return lFeeb89Snbc;
		}
		set
		{
			if (lFeeb89Snbc != value)
			{
				lFeeb89Snbc = value;
				SectionCuts.Clear();
				wnNebiyfaNg();
				M7CeJsXiY0d("SectionCutMode");
				s7cebNLl26t?.Invoke();
			}
		}
	}

	public List<PolylineBeamSectionCut> SectionCuts
	{
		[CompilerGenerated]
		get
		{
			return hGweb54tKqx;
		}
	}

	public double McdOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return DWMebuPbK9Q;
		}
		[CompilerGenerated]
		set
		{
			DWMebuPbK9Q = value;
		}
	}

	public double McdOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return ee1eb1wXUEE;
		}
		[CompilerGenerated]
		set
		{
			ee1eb1wXUEE = value;
		}
	}

	public double ScheduleOffsetXScene
	{
		[CompilerGenerated]
		get
		{
			return JqXeb7ucbJH;
		}
		[CompilerGenerated]
		set
		{
			JqXeb7ucbJH = value;
		}
	}

	public double ScheduleOffsetYScene
	{
		[CompilerGenerated]
		get
		{
			return ghrebOPsWdC;
		}
		[CompilerGenerated]
		set
		{
			ghrebOPsWdC = value;
		}
	}

	public Dictionary<int, DamGayKhuc2DVec2> McdTagOffsetsScene
	{
		[CompilerGenerated]
		get
		{
			return KsSebqS0JuM;
		}
	}

	public ObservableCollection<PolylineBeamSegment> Segments
	{
		[CompilerGenerated]
		get
		{
			return B3Uebg9UVBX;
		}
	}

	public ObservableCollection<PolylineBeamNode> Nodes
	{
		[CompilerGenerated]
		get
		{
			return vsbebalBDjg;
		}
	}

	public event Action Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = s7cebNLl26t;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref s7cebNLl26t, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = s7cebNLl26t;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref s7cebNLl26t, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void wnNebiyfaNg()
	{
		int count = Segments.Count;
		int num = ((lFeeb89Snbc == PolylineBeamSectionCutMode.ThreePerSegment) ? 3 : ((lFeeb89Snbc != PolylineBeamSectionCutMode.SupportAndMidPerSegment) ? 1 : 2));
		int num2 = count * num;
		if (SectionCuts.Count == num2)
		{
			for (int i = 0; i < SectionCuts.Count; i++)
			{
				SectionCuts[i].CutIndex = i;
			}
			return;
		}
		List<PolylineBeamSectionCut> source = SectionCuts.ToList();
		SectionCuts.Clear();
		int num3 = 0;
		int z6WJnKUM5uQ;
		for (z6WJnKUM5uQ = 0; z6WJnKUM5uQ < count; z6WJnKUM5uQ++)
		{
			switch (num)
			{
			default:
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = 0.15,
					ZoneHint = "Gối trái"
				});
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = 0.5,
					ZoneHint = "Nhịp"
				});
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = 0.85,
					ZoneHint = "Gối phải"
				});
				break;
			case 1:
			{
				PolylineBeamSectionCut polylineBeamSectionCut2 = source.FirstOrDefault((PolylineBeamSectionCut c) => c.SegmentIndex == z6WJnKUM5uQ);
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = (polylineBeamSectionCut2?.RatioAlongSegment ?? 0.52),
					ZoneHint = "Nhịp",
					OffsetXScene = (polylineBeamSectionCut2?.OffsetXScene ?? 0.0),
					OffsetYScene = (polylineBeamSectionCut2?.OffsetYScene ?? 0.0)
				});
				break;
			}
			case 2:
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = 0.15,
					ZoneHint = "Gối"
				});
				SectionCuts.Add(new PolylineBeamSectionCut
				{
					CutIndex = num3++,
					SegmentIndex = z6WJnKUM5uQ,
					RatioAlongSegment = 0.52,
					ZoneHint = "Nhịp"
				});
				break;
			}
		}
	}

	public void mJkebev700B()
	{
		McdOffsetXScene = 0.0;
		McdOffsetYScene = 0.0;
		ScheduleOffsetXScene = 0.0;
		ScheduleOffsetYScene = 0.0;
		McdTagOffsetsScene.Clear();
		SectionCuts.Clear();
		wnNebiyfaNg();
		s7cebNLl26t?.Invoke();
	}

	private void VTpeblVeNHR()
	{
		lMwebKQp3Ws = true;
		try
		{
			foreach (PolylineBeamNode node in Nodes)
			{
				node.TopAddCount = xBeebGQPDXN;
				node.TopAddDiameter = kxXebhZAuAM;
				node.TopAddReachRatio = T2YebwVyy7E;
			}
		}
		finally
		{
			lMwebKQp3Ws = false;
		}
		s7cebNLl26t?.Invoke();
	}

	private void IFxebMJdrvn()
	{
		lMwebKQp3Ws = true;
		try
		{
			foreach (PolylineBeamSegment segment in Segments)
			{
				segment.BotAddCount = E26eb6b0X9J;
				segment.BotAddDiameter = Ibmebr0ghBo;
				segment.BotAddTrimRatio = V65ebX44yUF;
			}
		}
		finally
		{
			lMwebKQp3Ws = false;
		}
		s7cebNLl26t?.Invoke();
	}

	private void F0Ieb9D9u2o()
	{
		lMwebKQp3Ws = true;
		try
		{
			foreach (PolylineBeamSegment segment in Segments)
			{
				segment.SideBarCount = oeaeb23LEM4;
				segment.SideBarDiameter = v0lebf2MwnE;
			}
		}
		finally
		{
			lMwebKQp3Ws = false;
		}
		s7cebNLl26t?.Invoke();
	}

	public void lOWebxjvO6B()
	{
		foreach (PolylineBeamSegment segment in Segments)
		{
			segment.Changed -= egaebmgGysa;
			segment.Changed += egaebmgGysa;
		}
		foreach (PolylineBeamNode node in Nodes)
		{
			node.Changed -= egaebmgGysa;
			node.Changed += egaebmgGysa;
		}
		M7CeJsXiY0d("DisplayTitle");
	}

	private void egaebmgGysa()
	{
		if (!lMwebKQp3Ws)
		{
			s7cebNLl26t?.Invoke();
		}
	}

	public void eMxebjv1Q59(bool bool_7 = false)
	{
		int num = Segments.Count + 1;
		while (Nodes.Count < num)
		{
			int count = Nodes.Count;
			string nodeName = ((count >= 26) ? $"N{count + 1}" : ((char)(65 + count)).ToString());
			PolylineBeamNode polylineBeamNode2 = new PolylineBeamNode
			{
				NodeIndex = count,
				NodeName = nodeName,
				SupportKind = ((count != 0 && count != num - 1) ? PolylineBeamSupportKind.Column : PolylineBeamSupportKind.Column),
				SupportWidthMm = 250.0,
				SupportHeightBelowMm = 650.0,
				TopAddCount = xBeebGQPDXN,
				TopAddDiameter = kxXebhZAuAM,
				TopAddReachRatio = T2YebwVyy7E
			};
			polylineBeamNode2.Changed += egaebmgGysa;
			Nodes.Add(polylineBeamNode2);
		}
		while (Nodes.Count > num && Nodes.Count > 2)
		{
			Nodes[Nodes.Count - 1].Changed -= egaebmgGysa;
			Nodes.RemoveAt(Nodes.Count - 1);
		}
		for (int i = 0; i < Segments.Count; i++)
		{
			Segments[i].Index = i + 1;
		}
		for (int j = 0; j < Nodes.Count; j++)
		{
			Nodes[j].NodeIndex = j;
		}
		lOWebxjvO6B();
		if (bool_7)
		{
			s7cebNLl26t?.Invoke();
		}
	}

	internal static bool uii5C0Qj9gN7JXjwS3js()
	{
		return QYrVaaQjMEhFo7TVxX4f == null;
	}
}
