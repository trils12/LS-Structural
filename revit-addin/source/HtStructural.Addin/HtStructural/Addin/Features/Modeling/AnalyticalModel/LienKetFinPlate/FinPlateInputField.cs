using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateInputField : FinPlateObservableBase, IDataErrorInfo
{
	private readonly FinPlateInput W1axvaJBuTy;

	private readonly PropertyInfo E7pxvKj1uXo;

	private readonly Action xK7xvE0pyj9;

	private string Erfxv4dsg1Y;

	[CompilerGenerated]
	private readonly string cEwxvoNCTqU;

	[CompilerGenerated]
	private string IEZxvk31g18 = "";

	private static object SBVM9f69HoeiUsO3VD8d;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return cEwxvoNCTqU;
		}
	}

	public string Error
	{
		[CompilerGenerated]
		get
		{
			return IEZxvk31g18;
		}
		[CompilerGenerated]
		private set
		{
			IEZxvk31g18 = value;
		}
	}

	public string this[string string_3] => Error;

	public string Value
	{
		get
		{
			return Erfxv4dsg1Y;
		}
		set
		{
			Erfxv4dsg1Y = value;
			Error = "";
			if (double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) || double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				if (FinPlateBoltCalculator.QrGxvI2omEJ(result))
				{
					if (E7pxvKj1uXo.PropertyType == typeof(int) && (result != Math.Truncate(result) || result < -2147483648.0 || result > 2147483647.0))
					{
						Error = "Phải là số nguyên.";
					}
				}
				else
				{
					Error = "Giá trị phải hữu hạn.";
				}
			}
			else
			{
				Error = "Nhập số hợp lệ; không dùng dấu phân nhóm hàng nghìn.";
			}
			if (Error.Length == 0)
			{
				E7pxvKj1uXo.SetValue(W1axvaJBuTy, (E7pxvKj1uXo.PropertyType == typeof(int)) ? ((object)(int)result) : ((object)result));
			}
			l8bxbmtgAMW("Value");
			l8bxbmtgAMW("Error");
			xK7xvE0pyj9();
		}
	}

	public FinPlateInputField(FinPlateInput finPlateInput_1, PropertyInfo propertyInfo_1, string string_3, Action action_1)
	{
		W1axvaJBuTy = finPlateInput_1;
		E7pxvKj1uXo = propertyInfo_1;
		cEwxvoNCTqU = string_3;
		xK7xvE0pyj9 = action_1;
		Erfxv4dsg1Y = Convert.ToString(propertyInfo_1.GetValue(finPlateInput_1), CultureInfo.CurrentCulture);
	}

	internal static bool ve2InO69UGRLeYpMJsSu()
	{
		return SBVM9f69HoeiUsO3VD8d == null;
	}
}
