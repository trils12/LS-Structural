using System.ComponentModel;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class RebarFilterOption : INotifyPropertyChanged
{
	private bool zfHQqhJ4FT = true;

	private string yPWQgbVPOk = string.Empty;

	private bool OBIQajP9jj = true;

	internal static object i7XRNLhuDT2IaFQC6khS;

	public string Name
	{
		get
		{
			return yPWQgbVPOk;
		}
		set
		{
			if (yPWQgbVPOk != value)
			{
				yPWQgbVPOk = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return zfHQqhJ4FT;
		}
		set
		{
			if (zfHQqhJ4FT != value)
			{
				zfHQqhJ4FT = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public bool IsVisible
	{
		get
		{
			return OBIQajP9jj;
		}
		set
		{
			if (OBIQajP9jj != value)
			{
				OBIQajP9jj = value;
				OnPropertyChanged("IsVisible");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool RSv9sthubBVkuS5cCanG()
	{
		return i7XRNLhuDT2IaFQC6khS == null;
	}
}
