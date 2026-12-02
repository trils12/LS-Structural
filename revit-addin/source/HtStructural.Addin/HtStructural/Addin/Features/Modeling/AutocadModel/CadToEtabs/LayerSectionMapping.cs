using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class LayerSectionMapping : INotifyPropertyChanged
{
	private string LQicQo4knMF;

	private CadElementType A8WcQkHHYec;

	private string lZucQAr6k6l;

	internal static object MRuKy0rVtuW6qvPPf61x;

	public string LayerName
	{
		get
		{
			return LQicQo4knMF;
		}
		set
		{
			LQicQo4knMF = value;
			DWLcQ48IibI("LayerName");
		}
	}

	public CadElementType Type
	{
		get
		{
			return A8WcQkHHYec;
		}
		set
		{
			A8WcQkHHYec = value;
			DWLcQ48IibI("Type");
		}
	}

	public string EtabsSection
	{
		get
		{
			return lZucQAr6k6l;
		}
		set
		{
			lZucQAr6k6l = value;
			DWLcQ48IibI("EtabsSection");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void DWLcQ48IibI([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool QQZYlwrVzjcVX7M1J8jB()
	{
		return MRuKy0rVtuW6qvPPf61x == null;
	}
}
