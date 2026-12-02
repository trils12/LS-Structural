using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

public class LeanConcreteSectionGroup : INotifyPropertyChanged
{
	private bool ttyeXglC0Wo = true;

	[CompilerGenerated]
	private string hWQeXaHmyjg;

	[CompilerGenerated]
	private string RqFeXKjA4nj;

	[CompilerGenerated]
	private int bWOeXE3jcFE;

	[CompilerGenerated]
	private List<ElementId> ljceX4RGKu7 = new List<ElementId>();

	private static object LUiWGMQN2r8pkHP9ne6x;

	public bool IsSelected
	{
		get
		{
			return ttyeXglC0Wo;
		}
		set
		{
			ttyeXglC0Wo = value;
			IJ2eXqcDDxZ("IsSelected");
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return hWQeXaHmyjg;
		}
		[CompilerGenerated]
		set
		{
			hWQeXaHmyjg = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return RqFeXKjA4nj;
		}
		[CompilerGenerated]
		set
		{
			RqFeXKjA4nj = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return bWOeXE3jcFE;
		}
		[CompilerGenerated]
		set
		{
			bWOeXE3jcFE = value;
		}
	}

	public List<ElementId> Instances
	{
		[CompilerGenerated]
		get
		{
			return ljceX4RGKu7;
		}
		[CompilerGenerated]
		set
		{
			ljceX4RGKu7 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void IJ2eXqcDDxZ(string string_2 = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
	}

	internal static bool AAMfEaQNfdUIMiZFCtZj()
	{
		return LUiWGMQN2r8pkHP9ne6x == null;
	}
}
