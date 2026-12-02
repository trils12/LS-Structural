using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairRebarSegmentItem : ObservableObject
{
	private int JSNHdb3whHI;

	private int QDLHdvdLWOJ;

	[CompilerGenerated]
	private int wc7HdBxsVcW;

	private string tRaHdGHCIqu;

	private string PBMHdhGG768;

	private double kQnHdwCvV2j;

	private double mYXHdQ6vyW5;

	private bool u01Hd61Gtu4;

	private bool e6OHdrVHni4;

	[CompilerGenerated]
	private List<Curve> bK6HdXUFyDQ = new List<Curve>();

	[CompilerGenerated]
	private XYZ vIVHd0WXXNU;

	[CompilerGenerated]
	private Action jOsHd2EmJuF;

	internal static object BywyINwcnCenB4MgR4YN;

	public int SectionIndex
	{
		get
		{
			return JSNHdb3whHI;
		}
		set
		{
			JSNHdb3whHI = value;
			OnPropertyChanged("SectionIndex");
		}
	}

	public int SegmentIndex
	{
		get
		{
			return QDLHdvdLWOJ;
		}
		set
		{
			QDLHdvdLWOJ = value;
			OnPropertyChanged("SegmentIndex");
		}
	}

	public int OrdinalInGroup
	{
		[CompilerGenerated]
		get
		{
			return wc7HdBxsVcW;
		}
		[CompilerGenerated]
		set
		{
			wc7HdBxsVcW = value;
		}
	}

	public string Id
	{
		get
		{
			return tRaHdGHCIqu;
		}
		set
		{
			tRaHdGHCIqu = value;
			OnPropertyChanged("Id");
		}
	}

	public string Layer
	{
		get
		{
			return PBMHdhGG768;
		}
		set
		{
			PBMHdhGG768 = value;
			OnPropertyChanged("Layer");
		}
	}

	public double LenAdjustStart
	{
		get
		{
			return kQnHdwCvV2j;
		}
		set
		{
			kQnHdwCvV2j = value;
			OnPropertyChanged("LenAdjustStart");
			OnChanged?.Invoke();
		}
	}

	public double LenAdjustEnd
	{
		get
		{
			return mYXHdQ6vyW5;
		}
		set
		{
			mYXHdQ6vyW5 = value;
			OnPropertyChanged("LenAdjustEnd");
			OnChanged?.Invoke();
		}
	}

	public bool HasStartAnchor
	{
		get
		{
			return u01Hd61Gtu4;
		}
		set
		{
			u01Hd61Gtu4 = value;
			OnPropertyChanged("HasStartAnchor");
			OnChanged?.Invoke();
		}
	}

	public bool HasEndAnchor
	{
		get
		{
			return e6OHdrVHni4;
		}
		set
		{
			e6OHdrVHni4 = value;
			OnPropertyChanged("HasEndAnchor");
			OnChanged?.Invoke();
		}
	}

	[JsonIgnore]
	public List<Curve> BaseCurves
	{
		[CompilerGenerated]
		get
		{
			return bK6HdXUFyDQ;
		}
		[CompilerGenerated]
		set
		{
			bK6HdXUFyDQ = value;
		}
	}

	[JsonIgnore]
	public XYZ NeighborDirection
	{
		[CompilerGenerated]
		get
		{
			return vIVHd0WXXNU;
		}
		[CompilerGenerated]
		set
		{
			vIVHd0WXXNU = value;
		}
	}

	[JsonIgnore]
	public Action OnChanged
	{
		[CompilerGenerated]
		get
		{
			return jOsHd2EmJuF;
		}
		[CompilerGenerated]
		set
		{
			jOsHd2EmJuF = value;
		}
	}

	public StairRebarSegmentItem()
	{
		PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName != "SegmentIndex")
			{
				OnChanged?.Invoke();
			}
		};
	}

	[CompilerGenerated]
	private void yuaHdD3LyBj(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "SegmentIndex")
		{
			OnChanged?.Invoke();
		}
	}

	internal static bool SjDcqbwcsYQWinDHuMwh()
	{
		return BywyINwcnCenB4MgR4YN == null;
	}
}
