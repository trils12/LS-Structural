using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public sealed class BridgeLevelItem : INotifyPropertyChanged
{
	private ElementId tYNer6qsal2 = ElementId.InvalidElementId;

	private long ovjerrWr63a;

	private string stGerXuKWeq = "";

	private double Vrfer0m2ymf;

	private bool fqIer27Ia8X = true;

	internal static object tXUdeuQNevThQggcVTke;

	public ElementId LevelId
	{
		get
		{
			return tYNer6qsal2;
		}
		set
		{
			if (tYNer6qsal2 != value)
			{
				tYNer6qsal2 = value;
				E9ferQDr0q3("LevelId");
			}
		}
	}

	public long LevelIdValue
	{
		get
		{
			return ovjerrWr63a;
		}
		set
		{
			if (ovjerrWr63a != value)
			{
				ovjerrWr63a = value;
				E9ferQDr0q3("LevelIdValue");
			}
		}
	}

	public string Name
	{
		get
		{
			return stGerXuKWeq;
		}
		set
		{
			string text = value ?? "";
			if (stGerXuKWeq != text)
			{
				stGerXuKWeq = text;
				E9ferQDr0q3("Name");
			}
		}
	}

	public double ElevationMm
	{
		get
		{
			return Vrfer0m2ymf;
		}
		set
		{
			if (Vrfer0m2ymf != value)
			{
				Vrfer0m2ymf = value;
				E9ferQDr0q3("ElevationMm");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return fqIer27Ia8X;
		}
		set
		{
			if (fqIer27Ia8X != value)
			{
				fqIer27Ia8X = value;
				E9ferQDr0q3("IsSelected");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void E9ferQDr0q3([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool HXtIuoQNlCJ6t4cm6X8P()
	{
		return tXUdeuQNevThQggcVTke == null;
	}
}
