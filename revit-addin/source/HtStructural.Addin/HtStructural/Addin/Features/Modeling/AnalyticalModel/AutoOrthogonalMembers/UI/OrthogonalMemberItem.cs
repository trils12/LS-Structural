using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;

public class OrthogonalMemberItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly AnalyticalMember FQsjpmRsh2i;

	[CompilerGenerated]
	private readonly string VNIjpjYRrsh;

	private bool NFsjpNEf9Aw;

	[CompilerGenerated]
	private double wjCjpcMH5r9;

	[CompilerGenerated]
	private XYZ d7ujpTkDpNI;

	[CompilerGenerated]
	private string rwajp3bHgWh;

	private string zqgjpZyjxKX;

	private bool CGqjpPpmmw1;

	internal static object nOHLD467W7bZey2LmUI5;

	public AnalyticalMember Member
	{
		[CompilerGenerated]
		get
		{
			return FQsjpmRsh2i;
		}
	}

	public ElementId Id => Member.Id;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return VNIjpjYRrsh;
		}
	}

	public bool IsSelected
	{
		get
		{
			return NFsjpNEf9Aw;
		}
		set
		{
			if (NFsjpNEf9Aw != value)
			{
				NFsjpNEf9Aw = value;
				SHVjpxbY22S("IsSelected");
			}
		}
	}

	public double AngleDeviation
	{
		[CompilerGenerated]
		get
		{
			return wjCjpcMH5r9;
		}
		[CompilerGenerated]
		set
		{
			wjCjpcMH5r9 = value;
		}
	}

	public XYZ ClosestAxis
	{
		[CompilerGenerated]
		get
		{
			return d7ujpTkDpNI;
		}
		[CompilerGenerated]
		set
		{
			d7ujpTkDpNI = value;
		}
	}

	public string ClosestAxisName
	{
		[CompilerGenerated]
		get
		{
			return rwajp3bHgWh;
		}
		[CompilerGenerated]
		set
		{
			rwajp3bHgWh = value;
		}
	}

	public string StatusText
	{
		get
		{
			return zqgjpZyjxKX;
		}
		set
		{
			if (zqgjpZyjxKX != value)
			{
				zqgjpZyjxKX = value;
				SHVjpxbY22S("StatusText");
			}
		}
	}

	public bool IsWarning
	{
		get
		{
			return CGqjpPpmmw1;
		}
		set
		{
			if (CGqjpPpmmw1 != value)
			{
				CGqjpPpmmw1 = value;
				SHVjpxbY22S("IsWarning");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public OrthogonalMemberItem(AnalyticalMember analyticalMember_1, Document document_0)
	{
		FQsjpmRsh2i = analyticalMember_1;
		VNIjpjYRrsh = analyticalMember_1.Name;
	}

	protected void SHVjpxbY22S([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Kqe8xP678Dw7g7THb2UZ()
	{
		return nOHLD467W7bZey2LmUI5 == null;
	}
}
