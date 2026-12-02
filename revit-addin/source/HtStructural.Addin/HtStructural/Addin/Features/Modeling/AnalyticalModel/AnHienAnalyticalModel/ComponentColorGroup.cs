using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class ComponentColorGroup : ObservableObject
{
	private string MHNjxOW15A8;

	private string H5rjxqWHRi3;

	private bool raijxgFGFKh = true;

	private string yKkjxaFS1wo;

	private int h4NjxKjk2ck;

	[CompilerGenerated]
	private List<ElementId> frkjxE4seDH = new List<ElementId>();

	internal static object CkRJW0608iP8k45KMjJl;

	public string RoleName
	{
		get
		{
			return MHNjxOW15A8;
		}
		set
		{
			MHNjxOW15A8 = value;
			OnPropertyChanged("RoleName");
		}
	}

	public string RoleKey
	{
		get
		{
			return H5rjxqWHRi3;
		}
		set
		{
			H5rjxqWHRi3 = value;
			OnPropertyChanged("RoleKey");
		}
	}

	public bool IsVisible
	{
		get
		{
			return raijxgFGFKh;
		}
		set
		{
			raijxgFGFKh = value;
			OnPropertyChanged("IsVisible");
		}
	}

	public string ColorHex
	{
		get
		{
			return yKkjxaFS1wo;
		}
		set
		{
			yKkjxaFS1wo = value;
			OnPropertyChanged("ColorHex");
			OnPropertyChanged("ColorBrush");
		}
	}

	public int Count
	{
		get
		{
			return h4NjxKjk2ck;
		}
		set
		{
			h4NjxKjk2ck = value;
			OnPropertyChanged("Count");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return frkjxE4seDH;
		}
		[CompilerGenerated]
		set
		{
			frkjxE4seDH = value;
		}
	}

	public SolidColorBrush ColorBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(ColorHex ?? "#888888"));
			}
			catch
			{
				return new SolidColorBrush(Colors.Gray);
			}
		}
	}

	internal static bool c30jQx6054WOTdK9RdZw()
	{
		return CkRJW0608iP8k45KMjJl == null;
	}
}
