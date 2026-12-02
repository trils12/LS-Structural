using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamBulkObservableCollection<T> : ObservableCollection<T>
{
	private bool yXonpAReQTa;

	private static object pDQ3LawssGfyUlQ9cEcd;

	public void zNnnp4eo7FZ()
	{
		yXonpAReQTa = true;
	}

	public void H4fnponLkPa()
	{
		yXonpAReQTa = false;
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	public void kG5npkL2X9L(IEnumerable<T> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		yXonpAReQTa = true;
		try
		{
			foreach (T item in ienumerable_0)
			{
				Add(item);
			}
		}
		finally
		{
			yXonpAReQTa = false;
			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		if (!yXonpAReQTa)
		{
			base.OnCollectionChanged(e);
		}
	}

	protected override void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		if (!yXonpAReQTa)
		{
			base.OnPropertyChanged(e);
		}
	}

	internal static bool ERkittwsHEI0ydACj9X4()
	{
		return pDQ3LawssGfyUlQ9cEcd == null;
	}
}
