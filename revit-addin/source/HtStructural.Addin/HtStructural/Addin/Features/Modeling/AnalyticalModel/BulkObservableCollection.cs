using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BulkObservableCollection<T> : ObservableCollection<T>
{
	internal static object I5EtM36pYhl5fYGyG8ZQ;

	public BulkObservableCollection()
	{
	}

	public BulkObservableCollection(IEnumerable<T> ienumerable_0)
		: base(ienumerable_0)
	{
	}

	public void Ph6NFmIXEFS(IEnumerable<T> ienumerable_0)
	{
		Items.Clear();
		if (ienumerable_0 != null)
		{
			foreach (T item in ienumerable_0)
			{
				Items.Add(item);
			}
		}
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
	}

	public void ukKNFjkaX2V(IEnumerable<T> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (T item in ienumerable_0)
		{
			Items.Add(item);
		}
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
	}

	internal static bool VHQJLw6pdoZNPswQStrq()
	{
		return I5EtM36pYhl5fYGyG8ZQ == null;
	}
}
