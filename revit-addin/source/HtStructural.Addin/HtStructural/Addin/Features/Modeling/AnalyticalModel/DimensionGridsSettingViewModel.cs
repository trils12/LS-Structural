using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Annotation.Dimension.Column;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DimensionGridsSettingViewModel : ObservableObject
{
	private readonly Document GYoHC57R6JV;

	private List<DimensionType> bPkHCuVm7Ye = new List<DimensionType>();

	private object qH9HC1NjgVF;

	private object ykfHC7qsZBM;

	private double IbBHCONO8Qc;

	internal static object KHaxyYwx3qXhb4MAUuqN;

	public List<DimensionType> DimensionTypes
	{
		get
		{
			return bPkHCuVm7Ye;
		}
		set
		{
			bPkHCuVm7Ye = value;
			OnPropertyChanged("DimensionTypes");
		}
	}

	public DimensionType DimensionType1
	{
		get
		{
			return (DimensionType)qH9HC1NjgVF;
		}
		set
		{
			qH9HC1NjgVF = value;
			CUlHCW1Gx9F();
			OnPropertyChanged("DimensionType1");
			OnPropertyChanged("Distance");
		}
	}

	public DimensionType DimensionType2
	{
		get
		{
			return (DimensionType)ykfHC7qsZBM;
		}
		set
		{
			ykfHC7qsZBM = value;
			OnPropertyChanged("DimensionType2");
		}
	}

	public double Distance
	{
		get
		{
			return IbBHCONO8Qc;
		}
		set
		{
			IbBHCONO8Qc = value;
			OnPropertyChanged("Distance");
		}
	}

	public DimensionGridsSettingViewModel(Document document_1)
	{
		GYoHC57R6JV = document_1;
	}

	public bool WPxHCIbdJIL()
	{
		bPkHCuVm7Ye = (from DimensionType x in new FilteredElementCollector(GYoHC57R6JV).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			select x).ToList();
		string path = yGrHC8eDK9v();
		DimensionGridsSettingData HbYZC98vJ94 = null;
		if (File.Exists(path))
		{
			try
			{
				string json = File.ReadAllText(path);
				HbYZC98vJ94 = JsonSerializer.Deserialize<DimensionGridsSettingData>(json);
			}
			catch
			{
			}
		}
		if (HbYZC98vJ94 != null)
		{
			DimensionType1 = bPkHCuVm7Ye.FirstOrDefault((DimensionType x) => x.Name == HbYZC98vJ94.Dimension1);
			DimensionType2 = bPkHCuVm7Ye.FirstOrDefault((DimensionType x) => x.Name == HbYZC98vJ94.Dimension2);
			Distance = HbYZC98vJ94.Distance;
			if (DimensionType1 == null)
			{
				DimensionType1 = bPkHCuVm7Ye.FirstOrDefault();
			}
			if (DimensionType2 == null)
			{
				DimensionType2 = bPkHCuVm7Ye.FirstOrDefault();
			}
		}
		else
		{
			ElementId BusZCm4qmIi = GYoHC57R6JV.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
			DimensionType1 = bPkHCuVm7Ye.FirstOrDefault((DimensionType x) => x.Id == BusZCm4qmIi) ?? bPkHCuVm7Ye.FirstOrDefault();
			DimensionType2 = DimensionType1;
		}
		return true;
	}

	public bool Hc3HCy8Wc4v()
	{
		return new DimensionGridsSettingWindow
		{
			DataContext = this
		}.ShowDialog() == true;
	}

	public void VoOHCSj62rf()
	{
		DimensionGridsSettingData dimensionGridsSettingData = new DimensionGridsSettingData();
		if (qH9HC1NjgVF != null)
		{
			dimensionGridsSettingData.Dimension1 = ((Element)qH9HC1NjgVF).Name;
		}
		if (ykfHC7qsZBM != null)
		{
			dimensionGridsSettingData.Dimension2 = ((Element)ykfHC7qsZBM).Name;
		}
		dimensionGridsSettingData.Distance = IbBHCONO8Qc;
		string path = yGrHC8eDK9v();
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(dimensionGridsSettingData, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private void CUlHCW1Gx9F()
	{
		if (qH9HC1NjgVF == null)
		{
			return;
		}
		Parameter parameter = ((Element)qH9HC1NjgVF).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
		if (parameter != null && parameter.HasValue)
		{
			IbBHCONO8Qc = parameter.AsDouble();
			if (IbBHCONO8Qc < 0.01)
			{
				IbBHCONO8Qc = 5.0.UkxndTOb2wG();
			}
		}
		else
		{
			IbBHCONO8Qc = 5.0.UkxndTOb2wG();
		}
	}

	private string yGrHC8eDK9v()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DimensionGridsSetting.json");
	}

	internal static bool anf0IRwxZFY7nGvg5a0P()
	{
		return KHaxyYwx3qXhb4MAUuqN == null;
	}
}
