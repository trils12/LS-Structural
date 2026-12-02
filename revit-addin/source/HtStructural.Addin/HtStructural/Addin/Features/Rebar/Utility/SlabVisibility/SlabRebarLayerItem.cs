using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.SlabVisibility;

public class SlabRebarLayerItem : INotifyPropertyChanged
{
	private string KG98HrIsU9;

	private bool XBX8Ust2eS;

	private string nwq8LWra5q;

	private string YeO8Cu75YL;

	[CompilerGenerated]
	private List<ElementId> Csl8ikqpHq = new List<ElementId>();

	internal static object fu7R02h7vgUWQdRd6j8l;

	public string LayerName
	{
		get
		{
			return KG98HrIsU9;
		}
		set
		{
			KG98HrIsU9 = value;
			mhX8sppgiB("LayerName");
		}
	}

	public bool IsVisible
	{
		get
		{
			return XBX8Ust2eS;
		}
		set
		{
			XBX8Ust2eS = value;
			mhX8sppgiB("IsVisible");
		}
	}

	public string CountText
	{
		get
		{
			return nwq8LWra5q;
		}
		set
		{
			nwq8LWra5q = value;
			mhX8sppgiB("CountText");
		}
	}

	public string CountBadgeText
	{
		get
		{
			return YeO8Cu75YL;
		}
		set
		{
			YeO8Cu75YL = value;
			mhX8sppgiB("CountBadgeText");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return Csl8ikqpHq;
		}
		[CompilerGenerated]
		set
		{
			Csl8ikqpHq = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void mhX8sppgiB(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	internal static bool BovQynh7BQ1UZGgEXIxU()
	{
		return fu7R02h7vgUWQdRd6j8l == null;
	}
}
