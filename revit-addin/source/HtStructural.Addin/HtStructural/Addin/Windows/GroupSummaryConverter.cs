using System;
using System.Globalization;
using System.Windows.Data;
using HtStructural.Addin.Features.Estimation.Cost;

namespace HtStructural.Addin.Windows;

public class GroupSummaryConverter : IValueConverter
{
	private static object xoYnABhgcyduasjEUb61;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CollectionViewGroup collectionViewGroup && parameter is string text)
		{
			double num = 0.0;
			foreach (object item in collectionViewGroup.Items)
			{
				if (item is CostEstimationElement costEstimationElement)
				{
					switch (text)
					{
					case "Rebar":
						num += costEstimationElement.RebarWeight;
						break;
					case "Concrete":
						num += costEstimationElement.ConcreteVolume;
						break;
					case "Formwork":
						num += costEstimationElement.FormworkArea;
						break;
					}
				}
			}
			switch (text)
			{
			case "Concrete":
				return $"{num:N3} m3";
			case "Formwork":
				return $"{num:N2} m2";
			case "Rebar":
				return $"{num:N2} kg";
			}
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool kMYbpIhgTiVnW6QNSnWr()
	{
		return xoYnABhgcyduasjEUb61 == null;
	}
}
