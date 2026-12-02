using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class CadDocumentItem : INotifyPropertyChanged
{
	private bool p77cXD17U4O = true;

	private string RkGcXbUaGV2;

	[CompilerGenerated]
	private string btNcXvJi0BT;

	[CompilerGenerated]
	private double[] x8tcXBlqxu4;

	[CompilerGenerated]
	private bool YY6cXGNcTja;

	internal static object klEw4prnJyd9MoLGdhb7;

	public bool IsSelected
	{
		get
		{
			return p77cXD17U4O;
		}
		set
		{
			p77cXD17U4O = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Name
	{
		get
		{
			return RkGcXbUaGV2;
		}
		set
		{
			RkGcXbUaGV2 = value;
			OnPropertyChanged("Name");
		}
	}

	public string FilePath
	{
		[CompilerGenerated]
		get
		{
			return btNcXvJi0BT;
		}
		[CompilerGenerated]
		set
		{
			btNcXvJi0BT = value;
		}
	}

	public double[] CadBasePoint
	{
		[CompilerGenerated]
		get
		{
			return x8tcXBlqxu4;
		}
		[CompilerGenerated]
		set
		{
			x8tcXBlqxu4 = value;
		}
	}

	public string CadPointText
	{
		get
		{
			if (CadBasePoint != null)
			{
				return $"X: {CadBasePoint[0]:F0}, Y: {CadBasePoint[1]:F0}";
			}
			return "";
		}
	}

	public bool RequiresTranslation
	{
		[CompilerGenerated]
		get
		{
			return YY6cXGNcTja;
		}
		[CompilerGenerated]
		set
		{
			YY6cXGNcTja = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool nZHl8crnDSk5pmeVkKMy()
	{
		return klEw4prnJyd9MoLGdhb7 == null;
	}
}
