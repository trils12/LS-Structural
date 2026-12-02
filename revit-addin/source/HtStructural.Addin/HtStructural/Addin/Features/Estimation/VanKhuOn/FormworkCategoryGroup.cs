using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

public class FormworkCategoryGroup : INotifyPropertyChanged
{
	private string o64sHSZFvhZ = "";

	[CompilerGenerated]
	private string NjMsHWZtW1n;

	[CompilerGenerated]
	private string GffsH8yUWOH;

	[CompilerGenerated]
	private string sHIsH59otpe = "#147D87";

	[CompilerGenerated]
	private int ydesHumgoQP = 3;

	[CompilerGenerated]
	private ObservableCollection<FormworkResult> O9TsH1dKYvq = new ObservableCollection<FormworkResult>();

	[CompilerGenerated]
	private ICollectionView QoIsH7dY2DQ;

	internal static object FkxkE8wHlGEqYxyTN8BE;

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return NjMsHWZtW1n;
		}
		[CompilerGenerated]
		set
		{
			NjMsHWZtW1n = value;
		}
	}

	public string CategoryDisplayName
	{
		[CompilerGenerated]
		get
		{
			return GffsH8yUWOH;
		}
		[CompilerGenerated]
		set
		{
			GffsH8yUWOH = value;
		}
	}

	public string ColorHex
	{
		[CompilerGenerated]
		get
		{
			return sHIsH59otpe;
		}
		[CompilerGenerated]
		set
		{
			sHIsH59otpe = value;
		}
	}

	public int RoundingPlaces
	{
		[CompilerGenerated]
		get
		{
			return ydesHumgoQP;
		}
		[CompilerGenerated]
		set
		{
			ydesHumgoQP = value;
		}
	}

	public ObservableCollection<FormworkResult> Results
	{
		[CompilerGenerated]
		get
		{
			return O9TsH1dKYvq;
		}
		[CompilerGenerated]
		set
		{
			O9TsH1dKYvq = value;
		}
	}

	public ICollectionView FilteredResults
	{
		[CompilerGenerated]
		get
		{
			return QoIsH7dY2DQ;
		}
		[CompilerGenerated]
		private set
		{
			QoIsH7dY2DQ = value;
		}
	}

	public double TotalBottomArea => FormworkViewModel.JLQss1nZvwv(Results.Sum((FormworkResult r) => r.BottomArea), RoundingPlaces);

	public double TotalSideArea => FormworkViewModel.JLQss1nZvwv(Results.Sum((FormworkResult r) => r.SideArea), RoundingPlaces);

	public double TotalArea => FormworkViewModel.JLQss1nZvwv(Results.Sum((FormworkResult r) => r.TotalArea), RoundingPlaces);

	public int TotalCount => Results.Count;

	public double FilteredBottomArea
	{
		get
		{
			if (FilteredResults == null)
			{
				return TotalBottomArea;
			}
			return FormworkViewModel.JLQss1nZvwv(((IEnumerable)FilteredResults).Cast<FormworkResult>().Sum((FormworkResult r) => r.BottomArea), RoundingPlaces);
		}
	}

	public double FilteredSideArea
	{
		get
		{
			if (FilteredResults == null)
			{
				return TotalSideArea;
			}
			return FormworkViewModel.JLQss1nZvwv(((IEnumerable)FilteredResults).Cast<FormworkResult>().Sum((FormworkResult r) => r.SideArea), RoundingPlaces);
		}
	}

	public double FilteredTotalArea
	{
		get
		{
			if (FilteredResults != null)
			{
				return FormworkViewModel.JLQss1nZvwv(((IEnumerable)FilteredResults).Cast<FormworkResult>().Sum((FormworkResult r) => r.TotalArea), RoundingPlaces);
			}
			return TotalArea;
		}
	}

	public int FilteredCount
	{
		get
		{
			if (FilteredResults != null)
			{
				return ((IEnumerable)FilteredResults).Cast<object>().Count();
			}
			return Results.Count;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void LCysH2JNR7e()
	{
		FilteredResults = CollectionViewSource.GetDefaultView(Results);
		if (FilteredResults != null)
		{
			FilteredResults.Filter = JHNsHI2LIQf;
		}
	}

	public void LZHsHfG6URQ(string string_4)
	{
		o64sHSZFvhZ = string_4;
		ICollectionView filteredResults = FilteredResults;
		if (filteredResults != null)
		{
			filteredResults.Refresh();
		}
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredCount"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredBottomArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredSideArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredTotalArea"));
	}

	private bool JHNsHI2LIQf(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(o64sHSZFvhZ))
		{
			if (!(object_1 is FormworkResult formworkResult))
			{
				return true;
			}
			if ((formworkResult.ElementIdString == null || !formworkResult.ElementIdString.Contains(o64sHSZFvhZ)) && (formworkResult.Name == null || formworkResult.Name.IndexOf(o64sHSZFvhZ, StringComparison.OrdinalIgnoreCase) < 0) && (formworkResult.HostMark == null || formworkResult.HostMark.IndexOf(o64sHSZFvhZ, StringComparison.OrdinalIgnoreCase) < 0) && (formworkResult.CategoryNameVi == null || formworkResult.CategoryNameVi.IndexOf(o64sHSZFvhZ, StringComparison.OrdinalIgnoreCase) < 0) && (formworkResult.CategoryName == null || formworkResult.CategoryName.IndexOf(o64sHSZFvhZ, StringComparison.OrdinalIgnoreCase) < 0))
			{
				if (formworkResult.Description == null)
				{
					return false;
				}
				return formworkResult.Description.IndexOf(o64sHSZFvhZ, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return true;
	}

	public void y1rsHygP0mX()
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TotalBottomArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TotalSideArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TotalArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TotalCount"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredCount"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredBottomArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredSideArea"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FilteredTotalArea"));
	}

	internal static bool kZDd2owHMDmKrC8xNg4r()
	{
		return FkxkE8wHlGEqYxyTN8BE == null;
	}
}
