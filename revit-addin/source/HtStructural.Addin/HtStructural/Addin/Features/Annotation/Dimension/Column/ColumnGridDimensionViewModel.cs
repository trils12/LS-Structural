using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Autodesk.Revit.DB;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Column;

public class ColumnGridDimensionViewModel : ObservableObject
{
	public enum DimensionDirection
	{
		LeftBottom,
		LeftRight,
		TopLeft,
		TopRight,
		All
	}

	private readonly Document nH2HCvXZopq;

	private List<DimensionType> oBRHCBGyMds = new List<DimensionType>();

	private object jwZHCGl0Cs3;

	private DimensionDirection JdJHChb7D8w = DimensionDirection.All;

	private double aodHCwQJQmn = 600.0;

	private double vtUHCQhAFvb = 500.0;

	private bool eJTHC6WxbVL;

	private bool raIHCrowJ58 = true;

	private double yLeHCXBdRDC = 0.5;

	private double xTHHC0qBHvW = 1.5;

	internal static object DWJAGIwxxuQB0Fn7AHbP;

	public List<DimensionType> DimensionTypes
	{
		get
		{
			return oBRHCBGyMds;
		}
		set
		{
			oBRHCBGyMds = value;
			OnPropertyChanged("DimensionTypes");
		}
	}

	public DimensionType SelectedDimensionType
	{
		get
		{
			return (DimensionType)jwZHCGl0Cs3;
		}
		set
		{
			jwZHCGl0Cs3 = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public DimensionDirection SelectedDirection
	{
		get
		{
			return JdJHChb7D8w;
		}
		set
		{
			JdJHChb7D8w = value;
			OnPropertyChanged("SelectedDirection");
		}
	}

	public double DistanceToColumn
	{
		get
		{
			return aodHCwQJQmn;
		}
		set
		{
			aodHCwQJQmn = value;
			OnPropertyChanged("DistanceToColumn");
		}
	}

	public double DistanceBetweenRows
	{
		get
		{
			return vtUHCQhAFvb;
		}
		set
		{
			vtUHCQhAFvb = value;
			OnPropertyChanged("DistanceBetweenRows");
		}
	}

	public bool CreateTotalDimension
	{
		get
		{
			return eJTHC6WxbVL;
		}
		set
		{
			eJTHC6WxbVL = value;
			OnPropertyChanged("CreateTotalDimension");
		}
	}

	public bool AutoMoveSmallDimText
	{
		get
		{
			return raIHCrowJ58;
		}
		set
		{
			raIHCrowJ58 = value;
			OnPropertyChanged("AutoMoveSmallDimText");
		}
	}

	public double TextOffsetFactor
	{
		get
		{
			return yLeHCXBdRDC;
		}
		set
		{
			yLeHCXBdRDC = value;
			OnPropertyChanged("TextOffsetFactor");
		}
	}

	public double TextMoveThreshold
	{
		get
		{
			return xTHHC0qBHvW;
		}
		set
		{
			xTHHC0qBHvW = value;
			OnPropertyChanged("TextMoveThreshold");
		}
	}

	public List<DimensionDirection> AvailableDirections => new List<DimensionDirection>
	{
		DimensionDirection.LeftBottom,
		DimensionDirection.LeftRight,
		DimensionDirection.TopLeft,
		DimensionDirection.TopRight,
		DimensionDirection.All
	};

	public ColumnGridDimensionViewModel(Document document_1)
	{
		nH2HCvXZopq = document_1;
	}

	public bool HnKHCRs3DkE()
	{
		oBRHCBGyMds = (from DimensionType x in new FilteredElementCollector(nH2HCvXZopq).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			select x).ToList();
		string path = mrmHCbq53ah();
		ColumnGridDimensionSettingData IZfZCC8OF4d = null;
		if (File.Exists(path))
		{
			try
			{
				string json = File.ReadAllText(path);
				IZfZCC8OF4d = JsonSerializer.Deserialize<ColumnGridDimensionSettingData>(json);
			}
			catch
			{
			}
		}
		if (IZfZCC8OF4d != null)
		{
			SelectedDimensionType = oBRHCBGyMds.FirstOrDefault((DimensionType x) => x.Name == IZfZCC8OF4d.DimensionType);
			DistanceToColumn = IZfZCC8OF4d.DistanceToColumn;
			DistanceBetweenRows = IZfZCC8OF4d.DistanceBetweenRows;
			CreateTotalDimension = IZfZCC8OF4d.CreateTotalDimension;
			AutoMoveSmallDimText = IZfZCC8OF4d.AutoMoveSmallDimText;
			TextOffsetFactor = IZfZCC8OF4d.TextOffsetFactor;
			TextMoveThreshold = IZfZCC8OF4d.TextMoveThreshold;
			if (!Enum.TryParse<DimensionDirection>(IZfZCC8OF4d.Direction, out var result))
			{
				SelectedDirection = IZfZCC8OF4d.Direction switch
				{
					"Top" => DimensionDirection.TopRight, 
					"Bottom" => DimensionDirection.LeftBottom, 
					"Left" => DimensionDirection.LeftBottom, 
					"Right" => DimensionDirection.TopRight, 
					_ => DimensionDirection.LeftBottom, 
				};
			}
			else
			{
				SelectedDirection = result;
			}
			if (SelectedDimensionType == null)
			{
				SelectedDimensionType = oBRHCBGyMds.FirstOrDefault();
			}
		}
		else
		{
			ElementId GvMZCeSicw6 = nH2HCvXZopq.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
			SelectedDimensionType = oBRHCBGyMds.FirstOrDefault((DimensionType x) => x.Id == GvMZCeSicw6) ?? oBRHCBGyMds.FirstOrDefault();
			DistanceToColumn = 600.0;
			DistanceBetweenRows = 500.0;
			SelectedDirection = DimensionDirection.LeftBottom;
			CreateTotalDimension = false;
			AutoMoveSmallDimText = true;
			TextOffsetFactor = 0.5;
			TextMoveThreshold = 1.5;
		}
		return true;
	}

	public bool fNIHCJPuSor()
	{
		return new ColumnGridDimensionWindow
		{
			DataContext = this
		}.ShowDialog() == true;
	}

	public void CxZHCDys5t6()
	{
		ColumnGridDimensionSettingData columnGridDimensionSettingData = new ColumnGridDimensionSettingData();
		if (jwZHCGl0Cs3 != null)
		{
			columnGridDimensionSettingData.DimensionType = ((Element)jwZHCGl0Cs3).Name;
		}
		columnGridDimensionSettingData.DistanceToColumn = aodHCwQJQmn;
		columnGridDimensionSettingData.DistanceBetweenRows = vtUHCQhAFvb;
		columnGridDimensionSettingData.Direction = JdJHChb7D8w.ToString();
		columnGridDimensionSettingData.CreateTotalDimension = eJTHC6WxbVL;
		columnGridDimensionSettingData.AutoMoveSmallDimText = raIHCrowJ58;
		columnGridDimensionSettingData.TextOffsetFactor = yLeHCXBdRDC;
		columnGridDimensionSettingData.TextMoveThreshold = xTHHC0qBHvW;
		string path = mrmHCbq53ah();
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(columnGridDimensionSettingData, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string mrmHCbq53ah()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ColumnGridDimensionSetting.json");
	}

	internal static bool urQqdpwxmCc9JQ2mEux5()
	{
		return DWJAGIwxxuQB0Fn7AHbP == null;
	}
}
