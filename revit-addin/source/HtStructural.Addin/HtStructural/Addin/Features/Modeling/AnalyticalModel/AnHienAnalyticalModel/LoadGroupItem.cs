using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class LoadGroupItem : ObservableObject
{
	private string QWtjx2CGO7d;

	private bool xJbjxf2Jmhm;

	private bool BGxjxIZW0DG = true;

	private string PXfjxyVe7AF = "#4A9FE5";

	private LoadTypeGroup kvHjxSM3sUY = LoadTypeGroup.All;

	private int zP5jxWIIARV;

	private string lnpjx8yQh5T;

	private string yBCjx5hOVrK;

	[CompilerGenerated]
	private List<ElementId> TZrjxukxq5x = new List<ElementId>();

	private static object ca0pha60yccKP1D8skAx;

	public string Name
	{
		get
		{
			return QWtjx2CGO7d;
		}
		set
		{
			QWtjx2CGO7d = value;
			OnPropertyChanged("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return xJbjxf2Jmhm;
		}
		set
		{
			xJbjxf2Jmhm = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public bool IsVisible
	{
		get
		{
			return BGxjxIZW0DG;
		}
		set
		{
			BGxjxIZW0DG = value;
			OnPropertyChanged("IsVisible");
		}
	}

	public string ColorHex
	{
		get
		{
			return PXfjxyVe7AF;
		}
		set
		{
			PXfjxyVe7AF = value;
			OnPropertyChanged("ColorHex");
			OnPropertyChanged("ColorBrush");
		}
	}

	public SolidColorBrush ColorBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(ColorHex ?? "#4A9FE5"));
			}
			catch
			{
				return new SolidColorBrush(Colors.DodgerBlue);
			}
		}
	}

	public LoadTypeGroup LoadType
	{
		get
		{
			return kvHjxSM3sUY;
		}
		set
		{
			kvHjxSM3sUY = value;
			OnPropertyChanged("LoadType");
		}
	}

	public int Count
	{
		get
		{
			return zP5jxWIIARV;
		}
		set
		{
			zP5jxWIIARV = value;
			OnPropertyChanged("Count");
		}
	}

	public string LevelName
	{
		get
		{
			return lnpjx8yQh5T;
		}
		set
		{
			lnpjx8yQh5T = value;
			OnPropertyChanged("LevelName");
		}
	}

	public string LoadCaseName
	{
		get
		{
			return yBCjx5hOVrK;
		}
		set
		{
			yBCjx5hOVrK = value;
			OnPropertyChanged("LoadCaseName");
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return TZrjxukxq5x;
		}
		[CompilerGenerated]
		set
		{
			TZrjxukxq5x = value;
		}
	}

	public string DisplayText => $"{Name} ({Count})";

	internal static bool HF8XCp60SsG8QeW6J6Ac()
	{
		return ca0pha60yccKP1D8skAx == null;
	}
}
