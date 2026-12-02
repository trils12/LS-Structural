using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class LoadCaseColorGroup : ObservableObject
{
	[CompilerGenerated]
	private ElementId wdMjxkY9Qo8;

	private string wT4jxAKZnhC;

	private string IThjxF9gQbD;

	private int ykCjxYDUyyw;

	[CompilerGenerated]
	private List<ElementId> u9RjxdJ35DU = new List<ElementId>();

	internal static object lOSVCW601kSfJGnxoEc6;

	public ElementId LoadCaseId
	{
		[CompilerGenerated]
		get
		{
			return wdMjxkY9Qo8;
		}
		[CompilerGenerated]
		set
		{
			wdMjxkY9Qo8 = value;
		}
	}

	public string LoadCaseName
	{
		get
		{
			return wT4jxAKZnhC;
		}
		set
		{
			wT4jxAKZnhC = value;
			OnPropertyChanged("LoadCaseName");
		}
	}

	public string ColorHex
	{
		get
		{
			return IThjxF9gQbD;
		}
		set
		{
			IThjxF9gQbD = value;
			OnPropertyChanged("ColorHex");
			OnPropertyChanged("ColorBrush");
		}
	}

	public int Count
	{
		get
		{
			return ykCjxYDUyyw;
		}
		set
		{
			ykCjxYDUyyw = value;
			OnPropertyChanged("Count");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return u9RjxdJ35DU;
		}
		[CompilerGenerated]
		set
		{
			u9RjxdJ35DU = value;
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

	internal static bool AKVUYn607qe9KovUhrZJ()
	{
		return lOSVCW601kSfJGnxoEc6 == null;
	}
}
