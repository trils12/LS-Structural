using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsSectionInfo : INotifyPropertyChanged
{
	private string _materialName;

	private static object EjCCg16fOTRSdZ8fVMD6;

	public string Name { get; set; }

	public string ShapeType { get; set; }

	public string MaterialName
	{
		get
		{
			return _materialName;
		}
		set
		{
			if (!(_materialName == value))
			{
				_materialName = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("MaterialName"));
			}
		}
	}

	public double Width { get; set; }

	public double Height { get; set; }

	public double Diameter { get; set; }

	public double FlangeThickness { get; set; }

	public double WebThickness { get; set; }

	public double TopFlangeWidth { get; set; }

	public double BottomFlangeWidth { get; set; }

	public string DimensionDisplay { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool DlwUPL6fqUbvxpSlD6Xx()
	{
		return EjCCg16fOTRSdZ8fVMD6 == null;
	}
}
