using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ComponentSelectionItem : INotifyPropertyChanged
{
	private bool TK1nmzGahmr;

	private ElementId DhsnjVUhiXG;

	private readonly Dictionary<string, string> lnQnjniZhKZ = new Dictionary<string, string>();

	[CompilerGenerated]
	private string wCHnjsaWfpK;

	[CompilerGenerated]
	private string Q2mnjHvqNil;

	[CompilerGenerated]
	private string iRCnjUbg4p3;

	[CompilerGenerated]
	private string FK9njL55VeJ;

	[CompilerGenerated]
	private double G3DnjC43CiB;

	[CompilerGenerated]
	private string LVVnji4YX4I;

	[CompilerGenerated]
	private string NpZnje7kOeP;

	[CompilerGenerated]
	private string jpdnjlukeVD;

	[CompilerGenerated]
	private Element jHKnjMXUojY;

	internal static object W5mKLfhKlZGY4AhrhbXq;

	public ElementId ElementId
	{
		get
		{
			return DhsnjVUhiXG;
		}
		set
		{
			DhsnjVUhiXG = value;
			if (value != null)
			{
				ElementIdString = value.bqynAg4Pog4().ToString();
			}
			else
			{
				ElementIdString = string.Empty;
			}
		}
	}

	public string ElementIdString
	{
		[CompilerGenerated]
		get
		{
			return wCHnjsaWfpK;
		}
		[CompilerGenerated]
		private set
		{
			wCHnjsaWfpK = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return Q2mnjHvqNil;
		}
		[CompilerGenerated]
		set
		{
			Q2mnjHvqNil = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return iRCnjUbg4p3;
		}
		[CompilerGenerated]
		set
		{
			iRCnjUbg4p3 = value;
		}
	}

	public string Dimensions
	{
		[CompilerGenerated]
		get
		{
			return FK9njL55VeJ;
		}
		[CompilerGenerated]
		set
		{
			FK9njL55VeJ = value;
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return G3DnjC43CiB;
		}
		[CompilerGenerated]
		set
		{
			G3DnjC43CiB = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return LVVnji4YX4I;
		}
		[CompilerGenerated]
		set
		{
			LVVnji4YX4I = value;
		}
	}

	public string BaseLevelName
	{
		[CompilerGenerated]
		get
		{
			return NpZnje7kOeP;
		}
		[CompilerGenerated]
		set
		{
			NpZnje7kOeP = value;
		}
	}

	public string CodeDisplay
	{
		[CompilerGenerated]
		get
		{
			return jpdnjlukeVD;
		}
		[CompilerGenerated]
		set
		{
			jpdnjlukeVD = value;
		}
	}

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return jHKnjMXUojY;
		}
		[CompilerGenerated]
		set
		{
			jHKnjMXUojY = value;
		}
	}

	public string ParameterValues => string.Empty;

	public bool IsSelected
	{
		get
		{
			return TK1nmzGahmr;
		}
		set
		{
			TK1nmzGahmr = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public string bQJnmphcx5Z(string string_6)
	{
		if (lnQnjniZhKZ.TryGetValue(string_6, out var value))
		{
			return value;
		}
		if (Element == null)
		{
			return "N/A";
		}
		Parameter parameter = Element.LookupParameter(string_6);
		if (parameter == null || !parameter.HasValue)
		{
			Element element = Element.Document.GetElement(Element.GetTypeId());
			if (element != null)
			{
				parameter = element.LookupParameter(string_6);
				if (parameter != null && parameter.HasValue)
				{
					value = hU7nmtIaqdV(parameter);
					lnQnjniZhKZ[string_6] = value;
					return value;
				}
			}
			return "N/A";
		}
		value = hU7nmtIaqdV(parameter);
		lnQnjniZhKZ[string_6] = value;
		return value;
	}

	private string hU7nmtIaqdV(Parameter parameter_0)
	{
		try
		{
			object obj;
			switch (parameter_0.StorageType)
			{
			case StorageType.ElementId:
			{
				ElementId elementId = parameter_0.AsElementId();
				if (!(elementId != null) || elementId.bqynAg4Pog4() == -1)
				{
					return "N/A";
				}
				Element element = parameter_0.Element.Document.GetElement(elementId);
				if (element == null)
				{
					obj = null;
				}
				else
				{
					obj = element.Name;
					if (obj != null)
					{
						goto IL_0067;
					}
				}
				obj = "N/A";
				goto IL_0067;
			}
			default:
				return "N/A";
			case StorageType.Integer:
				return parameter_0.AsInteger().ToString();
			case StorageType.Double:
				return parameter_0.AsDouble().ToString("F2");
			case StorageType.String:
				{
					return parameter_0.AsString() ?? "N/A";
				}
				IL_0067:
				return (string)obj;
			}
		}
		catch
		{
			return "N/A";
		}
	}

	protected virtual void OnPropertyChanged(string string_6)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_6));
	}

	internal static bool Kh8WrIhKMjMt3UnYhUCO()
	{
		return W5mKLfhKlZGY4AhrhbXq == null;
	}
}
