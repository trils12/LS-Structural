using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamGroupModelV2 : ObservableObject
{
	[CompilerGenerated]
	private int cSjnovwXka9;

	[CompilerGenerated]
	private string XCknoB2lBFk;

	[CompilerGenerated]
	private string CG5noG5mfcy;

	[CompilerGenerated]
	private double N5nnohGAoWi;

	[CompilerGenerated]
	private double yO9nowOoGA6;

	[CompilerGenerated]
	private double N2lnoQPw9Vr = 25.0;

	[CompilerGenerated]
	private string lEkno686Odf = "Unknown";

	[CompilerGenerated]
	private List<BeamSpanModelV2> GknnorwJ5b2 = new List<BeamSpanModelV2>();

	[CompilerGenerated]
	private List<string> nD4noXEewDs = new List<string>();

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> Mx6no0Ducan = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private ObservableCollection<BeamStructuralStirrupModel> nuMno2NUXNN = new ObservableCollection<BeamStructuralStirrupModel>();

	[CompilerGenerated]
	private List<SecondaryBeamInfo> uf7noflmdaO = new List<SecondaryBeamInfo>();

	[CompilerGenerated]
	private List<double> a1InoIvd8Ai = new List<double>();

	private bool HaEnoyZ4LCo;

	[CompilerGenerated]
	private Element KP2noS8xZHB;

	[CompilerGenerated]
	private List<ElementId> LE6noWHk7je = new List<ElementId>();

	internal static object LF6uZMhzwOwejpxjepTa;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return cSjnovwXka9;
		}
		[CompilerGenerated]
		set
		{
			cSjnovwXka9 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return XCknoB2lBFk;
		}
		[CompilerGenerated]
		set
		{
			XCknoB2lBFk = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return CG5noG5mfcy;
		}
		[CompilerGenerated]
		set
		{
			CG5noG5mfcy = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return N5nnohGAoWi;
		}
		[CompilerGenerated]
		set
		{
			N5nnohGAoWi = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return yO9nowOoGA6;
		}
		[CompilerGenerated]
		set
		{
			yO9nowOoGA6 = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return N2lnoQPw9Vr;
		}
		[CompilerGenerated]
		set
		{
			N2lnoQPw9Vr = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return lEkno686Odf;
		}
		[CompilerGenerated]
		set
		{
			lEkno686Odf = value;
		}
	}

	public List<BeamSpanModelV2> Spans
	{
		[CompilerGenerated]
		get
		{
			return GknnorwJ5b2;
		}
		[CompilerGenerated]
		set
		{
			GknnorwJ5b2 = value;
		}
	}

	public List<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return nD4noXEewDs;
		}
		[CompilerGenerated]
		set
		{
			nD4noXEewDs = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return Mx6no0Ducan;
		}
		[CompilerGenerated]
		set
		{
			Mx6no0Ducan = value;
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return nuMno2NUXNN;
		}
		[CompilerGenerated]
		set
		{
			nuMno2NUXNN = value;
		}
	}

	public List<SecondaryBeamInfo> SecondaryBeams
	{
		[CompilerGenerated]
		get
		{
			return uf7noflmdaO;
		}
		[CompilerGenerated]
		set
		{
			uf7noflmdaO = value;
		}
	}

	public List<double> MergedSupportParams
	{
		[CompilerGenerated]
		get
		{
			return a1InoIvd8Ai;
		}
		[CompilerGenerated]
		set
		{
			a1InoIvd8Ai = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return HaEnoyZ4LCo;
		}
		set
		{
			HaEnoyZ4LCo = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public Element HostElement
	{
		[CompilerGenerated]
		get
		{
			return KP2noS8xZHB;
		}
		[CompilerGenerated]
		set
		{
			KP2noS8xZHB = value;
		}
	}

	public List<ElementId> BeamElementIds
	{
		[CompilerGenerated]
		get
		{
			return LE6noWHk7je;
		}
		[CompilerGenerated]
		set
		{
			LE6noWHk7je = value;
		}
	}

	public void hPAnob1k5ne()
	{
		if (Spans == null || Spans.Count <= 1)
		{
			return;
		}
		if (!string.Equals(Direction, "Y", StringComparison.OrdinalIgnoreCase))
		{
			List<BeamSpanModelV2> collection = Spans.OrderBy((BeamSpanModelV2 s) => (s.StartPoint.X + s.EndPoint.X) / 2.0).ToList();
			Spans.Clear();
			Spans.AddRange(collection);
		}
		else
		{
			List<BeamSpanModelV2> collection2 = Spans.OrderBy((BeamSpanModelV2 s) => (s.StartPoint.Y + s.EndPoint.Y) / 2.0).ToList();
			Spans.Clear();
			Spans.AddRange(collection2);
		}
		for (int num = 0; num < Spans.Count; num++)
		{
			Spans[num].Index = num;
		}
	}

	internal static bool tIBiFBhzQA9LnlEJrjE9()
	{
		return LF6uZMhzwOwejpxjepTa == null;
	}
}
