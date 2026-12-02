using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class SlabComboSelectionItem : ObservableObject
{
	private string IrI96uTaJ8A;

	private bool PJO961uYKS7;

	private static object VvkXusQtDa3PwI707HKV;

	public string Name
	{
		get
		{
			return IrI96uTaJ8A;
		}
		set
		{
			IrI96uTaJ8A = value;
			OnPropertyChanged("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return PJO961uYKS7;
		}
		set
		{
			PJO961uYKS7 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool m3GCs3QtbA24mbHuMucm()
	{
		return VvkXusQtDa3PwI707HKV == null;
	}
}
