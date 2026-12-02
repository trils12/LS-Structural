using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot.Core.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class RobotMongDonConnector
{
	private RobotApplicationConnector CV89XsFp21s;

	private Dictionary<string, int> BYB9XHr97Lj = new Dictionary<string, int>();

	internal static object Eio6vmQt2PJ1s8U6mYos;

	public bool IsConnected => CV89XsFp21s.IsConnected;

	public RobotMongDonConnector()
	{
		CV89XsFp21s = new RobotApplicationConnector();
	}

	public bool Connect()
	{
		return CV89XsFp21s.Connect();
	}

	public string e5l9rkM3NbH()
	{
		try
		{
			object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
			return (string)CV89XsFp21s.JqKmsn4Fmp7(object_, "Name");
		}
		catch
		{
			return "Robot Analysis";
		}
	}

	public List<RobotInstanceInfo> MLI9rAkOZJt()
	{
		List<RobotInstanceInfo> list = new List<RobotInstanceInfo>();
		try
		{
			if (CV89XsFp21s.Connect())
			{
				list.Add(new RobotInstanceInfo
				{
					Id = 1,
					Title = e5l9rkM3NbH(),
					IsActiveText = "Active"
				});
			}
		}
		catch
		{
		}
		return list;
	}

	public bool Xlr9rF2Z4ID(int int_0)
	{
		return CV89XsFp21s.Connect();
	}

	public List<string> kq59rYQTpCN()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
				object object_2 = CV89XsFp21s.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = CV89XsFp21s.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)CV89XsFp21s.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object obj = CV89XsFp21s.m11msHmsXiX(object_4, "Get", new object[1] { i });
					if (obj != null)
					{
						int value = (int)CV89XsFp21s.JqKmsn4Fmp7(obj, "Number");
						string value2 = (string)CV89XsFp21s.JqKmsn4Fmp7(obj, "Name");
						list.Add($"{value}-{value2}");
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public (List<double>, List<string>, List<double>, List<string>) DWi9rdTJxDf()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (!IsConnected || BYB9XHr97Lj.Count == 0)
		{
			return (list, list2, list3, list4);
		}
		try
		{
			List<double> list5 = new List<double>();
			List<double> list6 = new List<double>();
			foreach (string key in BYB9XHr97Lj.Keys)
			{
				if (RDq9rtRlaY9(key, out var double_, out var double_2, out var _))
				{
					list5.Add(double_);
					list6.Add(double_2);
				}
			}
			list5.Sort();
			list6.Sort();
			foreach (double item in list5)
			{
				if (list.Count == 0 || Math.Abs(item - list.Last()) > 0.1)
				{
					list.Add(item);
				}
			}
			foreach (double item2 in list6)
			{
				if (list3.Count == 0 || Math.Abs(item2 - list3.Last()) > 0.1)
				{
					list3.Add(item2);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add("X" + (i + 1));
			}
			for (int j = 0; j < list3.Count; j++)
			{
				list4.Add("Y" + (j + 1));
			}
		}
		catch
		{
		}
		return (list, list2, list3, list4);
	}

	public List<string> GetAllRestrainedPoints()
	{
		List<string> list = new List<string>();
		BYB9XHr97Lj.Clear();
		if (IsConnected)
		{
			try
			{
				object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
				object object_2 = CV89XsFp21s.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Bars");
				object object_4 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Nodes");
				object object_5 = CV89XsFp21s.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)CV89XsFp21s.JqKmsn4Fmp7(object_5, "Count");
				List<Tuple<int, int, double>> list2 = new List<Tuple<int, int, double>>();
				double num2 = double.MaxValue;
				for (int i = 1; i <= num; i++)
				{
					try
					{
						object obj = CV89XsFp21s.m11msHmsXiX(object_5, "Get", new object[1] { i });
						if (obj == null)
						{
							continue;
						}
						int num3 = (int)CV89XsFp21s.JqKmsn4Fmp7(obj, "StartNode");
						int num4 = (int)CV89XsFp21s.JqKmsn4Fmp7(obj, "EndNode");
						object obj2 = CV89XsFp21s.m11msHmsXiX(object_4, "Get", new object[1] { num3 });
						object obj3 = CV89XsFp21s.m11msHmsXiX(object_4, "Get", new object[1] { num4 });
						if (obj2 == null || obj3 == null)
						{
							continue;
						}
						double num5 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj2, "Z");
						double num6 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj3, "Z");
						double num7 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj2, "X");
						double num8 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj3, "X");
						double num9 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj2, "Y");
						double num10 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj3, "Y");
						if (Math.Abs(num5 - num6) > 0.1 && Math.Abs(num7 - num8) < 0.1 && Math.Abs(num9 - num10) < 0.1)
						{
							object object_6 = ((num5 >= num6) ? obj3 : obj2);
							double num11 = ((num5 >= num6) ? num6 : num5);
							int item = Convert.ToInt32(CV89XsFp21s.JqKmsn4Fmp7(object_6, "Number"));
							int item2 = Convert.ToInt32(CV89XsFp21s.JqKmsn4Fmp7(obj, "Number"));
							list2.Add(new Tuple<int, int, double>(item, item2, num11));
							if (num11 < num2)
							{
								num2 = num11;
							}
						}
					}
					catch
					{
					}
				}
				if (list2.Count > 0 && num2 != double.MaxValue)
				{
					foreach (Tuple<int, int, double> item3 in list2)
					{
						if (Math.Abs(item3.Item3 - num2) < 0.5)
						{
							string text = item3.Item1.ToString();
							if (!list.Contains(text))
							{
								list.Add(text);
								BYB9XHr97Lj[text] = item3.Item2;
							}
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public string gt39rpf1H47()
	{
		List<string> allRestrainedPoints = GetAllRestrainedPoints();
		if (allRestrainedPoints.Count > 0)
		{
			return allRestrainedPoints[0];
		}
		return string.Empty;
	}

	public bool RDq9rtRlaY9(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (!IsConnected || !int.TryParse(string_0, out var result))
		{
			return false;
		}
		try
		{
			object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
			object object_2 = CV89XsFp21s.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Nodes");
			object obj = CV89XsFp21s.m11msHmsXiX(object_3, "Get", new object[1] { result });
			if (obj == null)
			{
				return false;
			}
			double_0 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "X");
			double_1 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "Y");
			double_2 = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "Z");
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool mhM9rzHKrE8(string string_0, out double double_0, out double double_1)
	{
		double_0 = 400.0;
		double_1 = 400.0;
		if (IsConnected && BYB9XHr97Lj.TryGetValue(string_0, out var value))
		{
			try
			{
				object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
				object object_2 = CV89XsFp21s.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Bars");
				object object_4 = CV89XsFp21s.m11msHmsXiX(object_3, "Get", new object[1] { value });
				object object_5 = CV89XsFp21s.m11msHmsXiX(object_4, "GetLabel", new object[1] { 3 });
				object object_6 = CV89XsFp21s.JqKmsn4Fmp7(object_5, "Data");
				double num = (double)CV89XsFp21s.m11msHmsXiX(object_6, "GetValue", new object[1] { (short)12 });
				double num2 = (double)CV89XsFp21s.m11msHmsXiX(object_6, "GetValue", new object[1] { (short)13 });
				if (!(num <= 0.0) && num2 > 0.0)
				{
					double_1 = num * 1000.0;
					double_0 = num2 * 1000.0;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	private int GRc9XVcjmZ7(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = string_0.Split('-');
			if (array.Length != 0 && int.TryParse(array[0].Trim(), out var result))
			{
				return result;
			}
			return -1;
		}
		return -1;
	}

	public RobotPadForceSet vf29XnTNo29(string string_0, string string_1, LoadCaseType loadCaseType_0)
	{
		if (!IsConnected || !int.TryParse(string_0, out var result))
		{
			return null;
		}
		int num = GRc9XVcjmZ7(string_1);
		if (num > 0)
		{
			try
			{
				object object_ = CV89XsFp21s.JqKmsn4Fmp7(CV89XsFp21s.RobotApplication, "Project");
				object object_2 = CV89XsFp21s.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = CV89XsFp21s.JqKmsn4Fmp7(object_2, "Results");
				object object_4 = CV89XsFp21s.JqKmsn4Fmp7(object_3, "Nodes");
				object object_5 = CV89XsFp21s.JqKmsn4Fmp7(object_4, "Reactions");
				object obj = CV89XsFp21s.m11msHmsXiX(object_5, "Value", new object[2] { result, num });
				if (obj != null)
				{
					double qx = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "FX") / 1000.0;
					double qy = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "FY") / 1000.0;
					double value = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "FZ") / 1000.0;
					double mx = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "MX") / 1000.0;
					double my = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "MY") / 1000.0;
					_ = (double)CV89XsFp21s.JqKmsn4Fmp7(obj, "MZ") / 1000.0;
					double nz = Math.Abs(value);
					return new RobotPadForceSet
					{
						NodeId = string_0,
						LoadCase = string_1,
						Type = loadCaseType_0,
						Nz = nz,
						Qx = qx,
						Qy = qy,
						Mx = mx,
						My = my
					};
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	internal static bool XjbrWlQtf0hrc0neR9DF()
	{
		return Eio6vmQt2PJ1s8U6mYos == null;
	}
}
