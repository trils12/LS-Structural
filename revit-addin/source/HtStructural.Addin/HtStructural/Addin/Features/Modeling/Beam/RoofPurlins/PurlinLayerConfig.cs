using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public class PurlinLayerConfig : ObservableObject
{
	private bool OKPnUohmtWo;

	private FamilySymbol YptnUk0rJVU;

	private double PMcnUAUiNB0;

	private System.Windows.Media.Color StKnUFpmgVf;

	private int sT1nUY8dy4P;

	private RoofBeamDirectionType d0InUdn6LpN;

	private string IEBnUp7BZL5 = "<Tự động>";

	private BeamTypeWrapper ergnUtfGGHf;

	private static object br1xpZha9t29BN7xKUIh;

	public int LayerIndex
	{
		get
		{
			return sT1nUY8dy4P;
		}
		set
		{
			sT1nUY8dy4P = value;
			OnPropertyChanged("LayerIndex");
		}
	}

	public string LayerName => sT1nUY8dy4P switch
	{
		3 => "Lớp 3 (Trên)", 
		2 => "Lớp 2 (Giữa)", 
		1 => "Lớp 1 (Dưới)", 
		_ => $"Lớp {sT1nUY8dy4P}", 
	};

	public bool IsEnabled
	{
		get
		{
			return OKPnUohmtWo;
		}
		set
		{
			OKPnUohmtWo = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public FamilySymbol BeamType
	{
		get
		{
			return YptnUk0rJVU;
		}
		set
		{
			YptnUk0rJVU = value;
			OnPropertyChanged("BeamType");
		}
	}

	public double Spacing
	{
		get
		{
			return PMcnUAUiNB0;
		}
		set
		{
			PMcnUAUiNB0 = value;
			OnPropertyChanged("Spacing");
		}
	}

	public System.Windows.Media.Color Color
	{
		get
		{
			return StKnUFpmgVf;
		}
		set
		{
			StKnUFpmgVf = value;
			OnPropertyChanged("Color");
			OnPropertyChanged("ColorBrush");
		}
	}

	public SolidColorBrush ColorBrush => new SolidColorBrush(StKnUFpmgVf);

	public RoofBeamDirectionType DirectionType
	{
		get
		{
			return d0InUdn6LpN;
		}
		set
		{
			d0InUdn6LpN = value;
			OnPropertyChanged("DirectionType");
		}
	}

	public string SelectedParameterName
	{
		get
		{
			return IEBnUp7BZL5;
		}
		set
		{
			IEBnUp7BZL5 = value;
			OnPropertyChanged("SelectedParameterName");
		}
	}

	public BeamTypeWrapper SelectedBeamTypeWrapper
	{
		get
		{
			return ergnUtfGGHf;
		}
		set
		{
			ergnUtfGGHf = value;
			YptnUk0rJVU = value?.FamilySymbol;
			OnPropertyChanged("SelectedBeamTypeWrapper");
		}
	}

	internal static bool CPd5WVhax9VK1OWmwZ4a()
	{
		return br1xpZha9t29BN7xKUIh == null;
	}
}
