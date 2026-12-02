using System.ComponentModel;
using System.Windows.Media;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.ViewUnobscured;

public class RebarDiameterColorItem : INotifyPropertyChanged
{
	private string D4f8kphMiR;

	private SolidColorBrush mnO8AXrD3E;

	private Autodesk.Revit.DB.Color VPR8FjLue0;

	internal static object PCNffBh700FeXMug1lCt;

	public string DiameterName
	{
		get
		{
			return D4f8kphMiR;
		}
		set
		{
			D4f8kphMiR = value;
			bpu8o57Vvh("DiameterName");
		}
	}

	public SolidColorBrush DisplayBrush
	{
		get
		{
			return mnO8AXrD3E;
		}
		set
		{
			mnO8AXrD3E = value;
			bpu8o57Vvh("DisplayBrush");
		}
	}

	public Autodesk.Revit.DB.Color RevitColor
	{
		get
		{
			return VPR8FjLue0;
		}
		set
		{
			VPR8FjLue0 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void bpu8o57Vvh(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool yf50xih72wpgU2NJ3HLo()
	{
		return PCNffBh700FeXMug1lCt == null;
	}
}
