using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class SupportFilterItem : INotifyPropertyChanged
{
	private bool iIaUgswYl0i;

	[CompilerGenerated]
	private string pbwUgH9ulqe;

	[CompilerGenerated]
	private string vWNUgUNs5Y1;

	[CompilerGenerated]
	private string aXJUgLQBCcQ;

	[CompilerGenerated]
	private double AifUgCguus9;

	[CompilerGenerated]
	private SupportAnchorPoint gpiUgiDMjZ2;

	private static object fXkGadwwedcxQlsi7PuM;

	public bool IsSelected
	{
		get
		{
			return iIaUgswYl0i;
		}
		set
		{
			iIaUgswYl0i = value;
			Np6UgnMymAe("IsSelected");
		}
	}

	public string ElementId
	{
		[CompilerGenerated]
		get
		{
			return pbwUgH9ulqe;
		}
		[CompilerGenerated]
		set
		{
			pbwUgH9ulqe = value;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return vWNUgUNs5Y1;
		}
		[CompilerGenerated]
		set
		{
			vWNUgUNs5Y1 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return aXJUgLQBCcQ;
		}
		[CompilerGenerated]
		set
		{
			aXJUgLQBCcQ = value;
		}
	}

	public double PositionU
	{
		[CompilerGenerated]
		get
		{
			return AifUgCguus9;
		}
		[CompilerGenerated]
		set
		{
			AifUgCguus9 = value;
		}
	}

	public SupportAnchorPoint AnchorPoint
	{
		[CompilerGenerated]
		get
		{
			return gpiUgiDMjZ2;
		}
		[CompilerGenerated]
		set
		{
			gpiUgiDMjZ2 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void Np6UgnMymAe(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	internal static bool HbdbJswwlRFsGWNgh5Rv()
	{
		return fXkGadwwedcxQlsi7PuM == null;
	}
}
