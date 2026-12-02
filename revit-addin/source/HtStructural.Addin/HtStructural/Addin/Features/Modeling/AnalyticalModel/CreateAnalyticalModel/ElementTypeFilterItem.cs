using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class ElementTypeFilterItem : ObservableObject
{
	[CompilerGenerated]
	private string NXQjHhnG3wn;

	[CompilerGenerated]
	private string i3SjHwobrtp;

	[CompilerGenerated]
	private string acdjHQR1Luy;

	[CompilerGenerated]
	private ElementId AdqjH6rprrc;

	private bool jypjHrYVMss = true;

	internal static object cRyGJX6rYuOKre8pEqRF;

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return NXQjHhnG3wn;
		}
		[CompilerGenerated]
		set
		{
			NXQjHhnG3wn = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return i3SjHwobrtp;
		}
		[CompilerGenerated]
		set
		{
			i3SjHwobrtp = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return acdjHQR1Luy;
		}
		[CompilerGenerated]
		set
		{
			acdjHQR1Luy = value;
		}
	}

	public ElementId TypeId
	{
		[CompilerGenerated]
		get
		{
			return AdqjH6rprrc;
		}
		[CompilerGenerated]
		set
		{
			AdqjH6rprrc = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return jypjHrYVMss;
		}
		set
		{
			jypjHrYVMss = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool nBiXdQ6rd12pKbJvikrB()
	{
		return cRyGJX6rYuOKre8pEqRF == null;
	}
}
