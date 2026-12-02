using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallSegment : ObservableObject
{
	[CompilerGenerated]
	private int SLunOBPuATy;

	[CompilerGenerated]
	private string pWhnOGeEkXL;

	[CompilerGenerated]
	private int MM0nOhJyJw3;

	[CompilerGenerated]
	private string TH6nOwVt4Yx;

	[CompilerGenerated]
	private bool CIonOQemY49;

	[CompilerGenerated]
	private int mfDnO63jY8U;

	[CompilerGenerated]
	private ObservableCollection<ShearWallOpening> n5AnOrOhqjt = new ObservableCollection<ShearWallOpening>();

	[CompilerGenerated]
	private XYZ V8snOXkyHLL;

	[CompilerGenerated]
	private XYZ LN4nO0PREoJ;

	[CompilerGenerated]
	private double yMQnO2UqNYq;

	[CompilerGenerated]
	private Element poanOfoyyYA;

	private bool Bf5nOI2oiq5;

	private double? f8wnOyHvE9C;

	private double? JgHnOSmTOPY;

	private double? DISnOWIq6d8;

	private double? rvnnO8J1e2N;

	private bool QdSnO5fCrju;

	private int? ag8nOu5dDYN;

	private int? MMunO14btXs;

	private int? RscnO75EmDo;

	[CompilerGenerated]
	private Dictionary<string, int> PKDnOOYgjwt = new Dictionary<string, int>();

	[CompilerGenerated]
	private Dictionary<string, int> TEAnOqSwUqv = new Dictionary<string, int>();

	[CompilerGenerated]
	private Dictionary<string, int> oK5nOgpG1TI = new Dictionary<string, int>();

	internal static object FcMFIhhplFnn4L7X4Gg9;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return SLunOBPuATy;
		}
		[CompilerGenerated]
		set
		{
			SLunOBPuATy = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return pWhnOGeEkXL;
		}
		[CompilerGenerated]
		set
		{
			pWhnOGeEkXL = value;
		}
	}

	public int ParentWallId
	{
		[CompilerGenerated]
		get
		{
			return MM0nOhJyJw3;
		}
		[CompilerGenerated]
		set
		{
			MM0nOhJyJw3 = value;
		}
	}

	public string ParentWallName
	{
		[CompilerGenerated]
		get
		{
			return TH6nOwVt4Yx;
		}
		[CompilerGenerated]
		set
		{
			TH6nOwVt4Yx = value;
		}
	}

	public bool IsSubSegment
	{
		[CompilerGenerated]
		get
		{
			return CIonOQemY49;
		}
		[CompilerGenerated]
		set
		{
			CIonOQemY49 = value;
		}
	}

	public int SubSegmentIndex
	{
		[CompilerGenerated]
		get
		{
			return mfDnO63jY8U;
		}
		[CompilerGenerated]
		set
		{
			mfDnO63jY8U = value;
		}
	}

	public ObservableCollection<ShearWallOpening> Openings
	{
		[CompilerGenerated]
		get
		{
			return n5AnOrOhqjt;
		}
		[CompilerGenerated]
		set
		{
			n5AnOrOhqjt = value;
		}
	}

	[Bindable(false)]
	internal XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return V8snOXkyHLL;
		}
		[CompilerGenerated]
		set
		{
			V8snOXkyHLL = value;
		}
	}

	[Bindable(false)]
	internal XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return LN4nO0PREoJ;
		}
		[CompilerGenerated]
		set
		{
			LN4nO0PREoJ = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return yMQnO2UqNYq;
		}
		[CompilerGenerated]
		set
		{
			yMQnO2UqNYq = value;
		}
	}

	[Bindable(false)]
	internal Element WallElement
	{
		[CompilerGenerated]
		get
		{
			return poanOfoyyYA;
		}
		[CompilerGenerated]
		set
		{
			poanOfoyyYA = value;
		}
	}

	[Bindable(false)]
	internal double Length
	{
		get
		{
			if (StartPoint == null || EndPoint == null)
			{
				return 0.0;
			}
			return Math.Sqrt(Math.Pow(EndPoint.X - StartPoint.X, 2.0) + Math.Pow(EndPoint.Y - StartPoint.Y, 2.0) + Math.Pow(EndPoint.Z - StartPoint.Z, 2.0));
		}
	}

	public bool IsSelected
	{
		get
		{
			return Bf5nOI2oiq5;
		}
		set
		{
			Bf5nOI2oiq5 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public double? CustomLcStart
	{
		get
		{
			return f8wnOyHvE9C;
		}
		set
		{
			f8wnOyHvE9C = value;
			OnPropertyChanged("CustomLcStart");
			OnPropertyChanged("LcStartInput");
		}
	}

	public double? CustomLcEnd
	{
		get
		{
			return JgHnOSmTOPY;
		}
		set
		{
			JgHnOSmTOPY = value;
			OnPropertyChanged("CustomLcEnd");
			OnPropertyChanged("LcEndInput");
		}
	}

	public double? CustomLcMidLeft
	{
		get
		{
			return DISnOWIq6d8;
		}
		set
		{
			DISnOWIq6d8 = value;
			OnPropertyChanged("CustomLcMidLeft");
			OnPropertyChanged("LcMidLeftInput");
		}
	}

	public double? CustomLcMidRight
	{
		get
		{
			return rvnnO8J1e2N;
		}
		set
		{
			rvnnO8J1e2N = value;
			OnPropertyChanged("CustomLcMidRight");
			OnPropertyChanged("LcMidRightInput");
		}
	}

	public bool HasMidConns
	{
		get
		{
			return QdSnO5fCrju;
		}
		set
		{
			QdSnO5fCrju = value;
			OnPropertyChanged("HasMidConns");
			OnPropertyChanged("LcMidLeftInput");
			OnPropertyChanged("LcMidRightInput");
		}
	}

	public int? CustomBdVertCountStart
	{
		get
		{
			return ag8nOu5dDYN;
		}
		set
		{
			ag8nOu5dDYN = value;
			OnPropertyChanged("CustomBdVertCountStart");
			OnPropertyChanged("LcStartInput");
		}
	}

	public int? CustomBdVertCountEnd
	{
		get
		{
			return MMunO14btXs;
		}
		set
		{
			MMunO14btXs = value;
			OnPropertyChanged("CustomBdVertCountEnd");
			OnPropertyChanged("LcEndInput");
		}
	}

	public int? CustomBdVertCountMid
	{
		get
		{
			return RscnO75EmDo;
		}
		set
		{
			RscnO75EmDo = value;
			OnPropertyChanged("CustomBdVertCountMid");
		}
	}

	[Bindable(false)]
	public Dictionary<string, int> ZoneQuantities
	{
		[CompilerGenerated]
		get
		{
			return PKDnOOYgjwt;
		}
		[CompilerGenerated]
		set
		{
			PKDnOOYgjwt = value;
		}
	}

	[Bindable(false)]
	public Dictionary<string, int> ZoneTransverseCount
	{
		[CompilerGenerated]
		get
		{
			return TEAnOqSwUqv;
		}
		[CompilerGenerated]
		set
		{
			TEAnOqSwUqv = value;
		}
	}

	[Bindable(false)]
	public Dictionary<string, int> DefaultZoneQuantities
	{
		[CompilerGenerated]
		get
		{
			return oK5nOgpG1TI;
		}
		[CompilerGenerated]
		set
		{
			oK5nOgpG1TI = value;
		}
	}

	public string LcStartInput
	{
		get
		{
			return v4inOZoEyqc(CustomLcStart, "Bd_Start");
		}
		set
		{
			RC8nOPT9qpk(value, (double? nullable_7) =>
			{
				CustomLcStart = nullable_7;
			}, "Bd_Start");
		}
	}

	public string LcEndInput
	{
		get
		{
			return v4inOZoEyqc(CustomLcEnd, "Bd_End");
		}
		set
		{
			RC8nOPT9qpk(value, (double? nullable_7) =>
			{
				CustomLcEnd = nullable_7;
			}, "Bd_End");
		}
	}

	public string LcMidLeftInput
	{
		get
		{
			if (!HasMidConns)
			{
				return "-";
			}
			return v4inOZoEyqc(CustomLcMidLeft, "Bd_Mid_0_Left");
		}
		set
		{
			if (HasMidConns)
			{
				RC8nOPT9qpk(value, (double? nullable_7) =>
				{
					CustomLcMidLeft = nullable_7;
				}, "Bd_Mid_0_Left");
			}
		}
	}

	public string LcMidRightInput
	{
		get
		{
			if (HasMidConns)
			{
				return v4inOZoEyqc(CustomLcMidRight, "Bd_Mid_0_Right");
			}
			return "-";
		}
		set
		{
			if (HasMidConns)
			{
				RC8nOPT9qpk(value, (double? nullable_7) =>
				{
					CustomLcMidRight = nullable_7;
				}, "Bd_Mid_0_Right");
			}
		}
	}

	public string Web1Input
	{
		get
		{
			if (!ZoneQuantities.ContainsKey("Web_0"))
			{
				if (!DefaultZoneQuantities.ContainsKey("Web_0"))
				{
					return "";
				}
				return DefaultZoneQuantities["Web_0"].ToString();
			}
			return ZoneQuantities["Web_0"].ToString();
		}
		set
		{
			if (!int.TryParse(value, out var result))
			{
				ZoneQuantities.Remove("Web_0");
			}
			else
			{
				ZoneQuantities["Web_0"] = result;
			}
			OnPropertyChanged("Web1Input");
		}
	}

	public string Web2Input
	{
		get
		{
			if (ZoneQuantities.ContainsKey("Web_1"))
			{
				return ZoneQuantities["Web_1"].ToString();
			}
			if (DefaultZoneQuantities.ContainsKey("Web_1"))
			{
				return DefaultZoneQuantities["Web_1"].ToString();
			}
			return "";
		}
		set
		{
			if (int.TryParse(value, out var result))
			{
				ZoneQuantities["Web_1"] = result;
			}
			else
			{
				ZoneQuantities.Remove("Web_1");
			}
			OnPropertyChanged("Web2Input");
		}
	}

	public string Web3Input
	{
		get
		{
			if (!ZoneQuantities.ContainsKey("Web_2"))
			{
				if (!DefaultZoneQuantities.ContainsKey("Web_2"))
				{
					return "";
				}
				return DefaultZoneQuantities["Web_2"].ToString();
			}
			return ZoneQuantities["Web_2"].ToString();
		}
		set
		{
			if (int.TryParse(value, out var result))
			{
				ZoneQuantities["Web_2"] = result;
			}
			else
			{
				ZoneQuantities.Remove("Web_2");
			}
			OnPropertyChanged("Web3Input");
		}
	}

	private string v4inOZoEyqc(double? nullable_7, string string_2)
	{
		string text = ((!nullable_7.HasValue) ? "" : nullable_7.Value.ToString());
		int num = 0;
		if (!ZoneQuantities.ContainsKey(string_2))
		{
			if (DefaultZoneQuantities.ContainsKey(string_2))
			{
				num = DefaultZoneQuantities[string_2];
			}
		}
		else
		{
			num = ZoneQuantities[string_2];
		}
		if (num <= 0)
		{
			return text;
		}
		if (!ZoneTransverseCount.ContainsKey(string_2) || ZoneTransverseCount[string_2] <= 2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				return $"{text}/{num}";
			}
			return $"/{num}";
		}
		if (!string.IsNullOrEmpty(text))
		{
			return $"{text}/{num}/{ZoneTransverseCount[string_2]}";
		}
		return $"/{num}/{ZoneTransverseCount[string_2]}";
	}

	private void RC8nOPT9qpk(string string_2, Action<double?> action_0, string string_3)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			string[] array = string_2.Split('/');
			double? obj = null;
			bool flag = false;
			if (array.Length == 0 || !double.TryParse(array[0], out var result))
			{
				if (array.Length != 0 && string.IsNullOrWhiteSpace(array[0]))
				{
					obj = null;
					flag = true;
				}
			}
			else
			{
				obj = result;
				flag = true;
			}
			int? num = null;
			bool flag2 = false;
			if (array.Length <= 1 || !int.TryParse(array[1], out var result2))
			{
				if (array.Length == 1 && !string_2.Contains("/"))
				{
					flag2 = true;
				}
			}
			else
			{
				num = result2;
			}
			int? num2 = null;
			if (array.Length > 2 && int.TryParse(array[2], out var result3))
			{
				num2 = result3;
			}
			if (!num.HasValue)
			{
				if (flag2)
				{
					ZoneQuantities.Remove(string_3);
				}
			}
			else
			{
				ZoneQuantities[string_3] = num.Value;
			}
			if (!num2.HasValue)
			{
				ZoneTransverseCount.Remove(string_3);
			}
			else
			{
				ZoneTransverseCount[string_3] = num2.Value;
			}
			if (flag)
			{
				action_0(obj);
			}
			OnPropertyChanged("LcStartInput");
			OnPropertyChanged("LcEndInput");
			OnPropertyChanged("LcMidLeftInput");
			OnPropertyChanged("LcMidRightInput");
		}
		else
		{
			ZoneQuantities.Remove(string_3);
			ZoneTransverseCount.Remove(string_3);
			action_0(null);
			OnPropertyChanged("LcStartInput");
			OnPropertyChanged("LcEndInput");
			OnPropertyChanged("LcMidLeftInput");
			OnPropertyChanged("LcMidRightInput");
		}
	}

	public void hWAnOR6dFyI()
	{
		OnPropertyChanged("LcStartInput");
		OnPropertyChanged("LcEndInput");
		OnPropertyChanged("LcMidLeftInput");
		OnPropertyChanged("LcMidRightInput");
		OnPropertyChanged("Web1Input");
		OnPropertyChanged("Web2Input");
		OnPropertyChanged("Web3Input");
	}

	[CompilerGenerated]
	private void spgnOJD1Lrr(double? nullable_7)
	{
		CustomLcStart = nullable_7;
	}

	[CompilerGenerated]
	private void PZ1nODS4VPP(double? nullable_7)
	{
		CustomLcEnd = nullable_7;
	}

	[CompilerGenerated]
	private void bixnOb8XeJ4(double? nullable_7)
	{
		CustomLcMidLeft = nullable_7;
	}

	[CompilerGenerated]
	private void yZInOv1HkTN(double? nullable_7)
	{
		CustomLcMidRight = nullable_7;
	}

	internal static bool tym29thpMvqbd0IXxyhh()
	{
		return FcMFIhhplFnn4L7X4Gg9 == null;
	}
}
