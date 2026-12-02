using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsAreaSectionInfo : INotifyPropertyChanged
{
	private string _materialName;

	internal static object htXEgF6faqD4psmUgC4q;

	public string Name { get; set; }

	public string ShellType { get; set; }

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

	public double Thickness { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool mMoeye6fKMLFARyVN9dW()
	{
		return htXEgF6faqD4psmUgC4q == null;
	}
}
