using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class LoadComboSelectionItem : INotifyPropertyChanged
{
	private string iBI9X8dSEok;

	private bool CBP9X5f97UG;

	private bool Qd49Xuhrtkj;

	internal static object Twcf9eQtKFPWdeuf4nJh;

	public string Name
	{
		get
		{
			return iBI9X8dSEok;
		}
		set
		{
			iBI9X8dSEok = value;
			oXp9XWe5Juh("Name");
		}
	}

	public bool IsULS
	{
		get
		{
			return CBP9X5f97UG;
		}
		set
		{
			CBP9X5f97UG = value;
			oXp9XWe5Juh("IsULS");
		}
	}

	public bool IsSLS
	{
		get
		{
			return Qd49Xuhrtkj;
		}
		set
		{
			Qd49Xuhrtkj = value;
			oXp9XWe5Juh("IsSLS");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void oXp9XWe5Juh([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool olZsBuQtESNMjPLEdHEP()
	{
		return Twcf9eQtKFPWdeuf4nJh == null;
	}
}
