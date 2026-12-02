using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationMeshLayerSetting : ObservableObject
{
	private bool jmFnyRZ1rsZ;

	private int LywnyJlk93D = 1;

	private int D33nyDh3k79 = 2;

	private int MvLnyb2gBG9 = 3;

	private string Jm6nyvjqwA4 = "D12";

	private string vCunyBc3xyX = "D12";

	private double FERnyGilO3l = 200.0;

	private double WTWnyhNXLBL = 100.0;

	private bool cH9nywqrqg1;

	private string qY5nyQqSKOU = "400";

	internal static object jVoyl1hYijDVsaZBbgKu;

	public bool IsEnabled
	{
		get
		{
			return jmFnyRZ1rsZ;
		}
		set
		{
			jmFnyRZ1rsZ = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public int LayerQuantity
	{
		get
		{
			return LywnyJlk93D;
		}
		set
		{
			LywnyJlk93D = value;
			OnPropertyChanged("LayerQuantity");
		}
	}

	public int WingLayerQuantity
	{
		get
		{
			return D33nyDh3k79;
		}
		set
		{
			D33nyDh3k79 = value;
			OnPropertyChanged("WingLayerQuantity");
		}
	}

	public int DeepLayerQuantity
	{
		get
		{
			return MvLnyb2gBG9;
		}
		set
		{
			MvLnyb2gBG9 = value;
			OnPropertyChanged("DeepLayerQuantity");
		}
	}

	public string DiameterX
	{
		get
		{
			return Jm6nyvjqwA4;
		}
		set
		{
			Jm6nyvjqwA4 = value;
			OnPropertyChanged("DiameterX");
		}
	}

	public string DiameterY
	{
		get
		{
			return vCunyBc3xyX;
		}
		set
		{
			vCunyBc3xyX = value;
			OnPropertyChanged("DiameterY");
		}
	}

	public double Spacing
	{
		get
		{
			return FERnyGilO3l;
		}
		set
		{
			FERnyGilO3l = value;
			OnPropertyChanged("Spacing");
		}
	}

	public double BendLength
	{
		get
		{
			return WTWnyhNXLBL;
		}
		set
		{
			WTWnyhNXLBL = value;
			OnPropertyChanged("BendLength");
		}
	}

	public bool BendEnabled
	{
		get
		{
			return cH9nywqrqg1;
		}
		set
		{
			cH9nywqrqg1 = value;
			OnPropertyChanged("BendEnabled");
		}
	}

	public string SpacingZ
	{
		get
		{
			return qY5nyQqSKOU;
		}
		set
		{
			qY5nyQqSKOU = value;
			OnPropertyChanged("SpacingZ");
		}
	}

	public List<double> Gs8nyZy5NwE(double double_2, double double_3 = 0.0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(qY5nyQqSKOU))
		{
			string text = qY5nyQqSKOU.Trim().Replace("@", "").Replace("a", "")
				.Replace("A", "");
			if (text.Contains("*") || text.Contains("x") || text.Contains("X"))
			{
				string[] array = text.Split(new char[3] { '*', 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && int.TryParse(array[0].Trim(), out var result) && double.TryParse(array[1].Trim(), out var result2))
				{
					double num = double_3;
					for (int i = 0; i < result; i++)
					{
						num += result2;
						if (!(num >= double_3 + double_2 - 20.0))
						{
							list.Add(num);
						}
					}
					if (list.Count > 0)
					{
						return list;
					}
				}
			}
			string[] array2 = text.Split(new char[4] { ',', ';', ' ', '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length != 1 || !double.TryParse(array2[0], out var result3) || !(result3 > 50.0))
			{
				if (array2.Length > 1)
				{
					double num2 = double_3;
					string[] array3 = array2;
					for (int j = 0; j < array3.Length; j++)
					{
						if (double.TryParse(array3[j], out var result4) && result4 > 20.0)
						{
							num2 += result4;
							if (num2 < double_3 + double_2 - 20.0)
							{
								list.Add(num2);
							}
						}
					}
				}
			}
			else
			{
				for (double num3 = double_3 + result3; num3 < double_3 + double_2 - 50.0; num3 += result3)
				{
					list.Add(num3);
				}
			}
			if (list.Count == 0 && double_2 > 100.0)
			{
				int num4 = ((LywnyJlk93D <= 0) ? 2 : LywnyJlk93D);
				double num5 = double_2 / (double)(num4 + 1);
				for (int k = 1; k <= num4; k++)
				{
					list.Add(double_3 + (double)k * num5);
				}
			}
			return list;
		}
		int num6 = ((LywnyJlk93D <= 0) ? 2 : LywnyJlk93D);
		double num7 = double_2 / (double)(num6 + 1);
		for (int l = 1; l <= num6; l++)
		{
			list.Add(double_3 + (double)l * num7);
		}
		return list;
	}

	public FoundationMeshLayerSetting YbrnyPikfXR()
	{
		return new FoundationMeshLayerSetting
		{
			IsEnabled = IsEnabled,
			LayerQuantity = LayerQuantity,
			WingLayerQuantity = WingLayerQuantity,
			DeepLayerQuantity = DeepLayerQuantity,
			SpacingZ = SpacingZ,
			DiameterX = DiameterX,
			DiameterY = DiameterY,
			Spacing = Spacing,
			BendLength = BendLength,
			BendEnabled = BendEnabled
		};
	}

	internal static bool VZC62whYefIKalI8rDsj()
	{
		return jVoyl1hYijDVsaZBbgKu == null;
	}
}
