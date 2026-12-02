using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

public class OpeningGroup : INotifyPropertyChanged
{
	private double CGFl651pBpD;

	private double ebxl6uj9GI6;

	private bool vEil61mZs6w = true;

	[CompilerGenerated]
	private readonly List<OpeningInfo> Awtl67kJviy;

	[CompilerGenerated]
	private readonly string Uivl6OIpRAc;

	[CompilerGenerated]
	private readonly string oMkl6qFascI;

	[CompilerGenerated]
	private readonly double xDul6gD0f3S;

	[CompilerGenerated]
	private readonly double iYJl6aIPRk8;

	[CompilerGenerated]
	private readonly double uMal6KW3xTK;

	internal static object KwhEyNQ67yPAqTFlqfd4;

	public List<OpeningInfo> Items
	{
		[CompilerGenerated]
		get
		{
			return Awtl67kJviy;
		}
	}

	public string ElementTypes
	{
		[CompilerGenerated]
		get
		{
			return Uivl6OIpRAc;
		}
	}

	public string Levels
	{
		[CompilerGenerated]
		get
		{
			return oMkl6qFascI;
		}
	}

	public int Count => Items.Count;

	public double OpeningWidth
	{
		[CompilerGenerated]
		get
		{
			return xDul6gD0f3S;
		}
	}

	public double OpeningHeight
	{
		[CompilerGenerated]
		get
		{
			return iYJl6aIPRk8;
		}
	}

	public double WallThickness
	{
		[CompilerGenerated]
		get
		{
			return uMal6KW3xTK;
		}
	}

	public bool IsChecked
	{
		get
		{
			return vEil61mZs6w;
		}
		set
		{
			vEil61mZs6w = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public double BeamWidth
	{
		get
		{
			return CGFl651pBpD;
		}
		set
		{
			CGFl651pBpD = value;
			OnPropertyChanged("BeamWidth");
		}
	}

	public double BeamHeight
	{
		get
		{
			return ebxl6uj9GI6;
		}
		set
		{
			ebxl6uj9GI6 = value;
			OnPropertyChanged("BeamHeight");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public OpeningGroup(List<OpeningInfo> list_1)
	{
		Awtl67kJviy = list_1;
		if (list_1 != null && list_1.Count != 0)
		{
			OpeningInfo openingInfo2 = list_1[0];
			xDul6gD0f3S = openingInfo2.OpeningWidth;
			iYJl6aIPRk8 = openingInfo2.OpeningHeight;
			uMal6KW3xTK = openingInfo2.WallThickness;
			BeamWidth = WallThickness;
			BeamHeight = UnitUtils.ConvertToInternalUnits(200.0, UnitTypeId.Millimeters);
			Uivl6OIpRAc = string.Join(", ", list_1.Select((OpeningInfo x) => x.Name).Distinct());
			oMkl6qFascI = string.Join(", ", list_1.Select((OpeningInfo x) => x.LevelName).Distinct());
		}
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool vKPPlDQ6OMevxc03Lqx2()
	{
		return KwhEyNQ67yPAqTFlqfd4 == null;
	}
}
