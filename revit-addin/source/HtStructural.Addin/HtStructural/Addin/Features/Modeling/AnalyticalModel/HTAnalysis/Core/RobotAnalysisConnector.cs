using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal class RobotAnalysisConnector : IAnalysisConnector
{
	private object bhYNZ4jm5n0;

	private object YPINZoftrRJ;

	private object dVBNZkLXogR;

	private bool LGDNZAH1PLH;

	internal static object RWbrgS6EhhfcBptxRuXI;

	public bool IsConnected => LGDNZAH1PLH;

	public RobotAnalysisConnector()
	{
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (!(typeFromProgID != null))
			{
				return;
			}
			bhYNZ4jm5n0 = Activator.CreateInstance(typeFromProgID);
			object obj = z0nNZakXfsV(bhYNZ4jm5n0, "Project");
			if (obj != null)
			{
				object obj2 = z0nNZakXfsV(obj, "IsActive");
				if (obj2 != null && Convert.ToInt32(obj2) != 0 && !string.IsNullOrEmpty(z0nNZakXfsV(obj, "Name") as string))
				{
					LGDNZAH1PLH = true;
				}
			}
		}
		catch
		{
			LGDNZAH1PLH = false;
		}
	}

	private object z0nNZakXfsV(object object_4, string string_0, params object[] args)
	{
		object obj = object_4;
		string[] array = string_0.Split('.');
		for (int i = 0; i < array.Length; i++)
		{
			if (obj != null)
			{
				bool flag = i == array.Length - 1;
				obj = obj.GetType().InvokeMember(array[i], (!flag || args.Length == 0) ? (BindingFlags.InvokeMethod | BindingFlags.GetProperty) : BindingFlags.InvokeMethod, null, obj, (!flag || args.Length == 0) ? null : args);
				continue;
			}
			return null;
		}
		return obj;
	}

	public string CrthhRp9b5u()
	{
		if (LGDNZAH1PLH)
		{
			try
			{
				return (string)z0nNZakXfsV(bhYNZ4jm5n0, "Project.Name");
			}
			catch
			{
				return "Robot Model";
			}
		}
		return "";
	}

	public List<WindStoryItem> TOyhhJZZlB8()
	{
		List<WindStoryItem> list = new List<WindStoryItem>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object obj = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Storeys");
				if (obj != null)
				{
					int num = (int)z0nNZakXfsV(obj, "Count");
					for (int i = 1; i <= num; i++)
					{
						object object_ = z0nNZakXfsV(obj, "Get", i);
						string storyName = (string)z0nNZakXfsV(object_, "Name");
						double num2 = Convert.ToDouble(z0nNZakXfsV(object_, "Level"));
						double num3 = Convert.ToDouble(z0nNZakXfsV(object_, "Height"));
						list.Add(new WindStoryItem
						{
							StoryName = storyName,
							Elevation = num2 + num3,
							StoryHeight = num3,
							Bx = 0.0,
							By = 0.0
						});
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

	public (double, double) L25hhBy9eu3(string string_0)
	{
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Storeys");
				int num = Convert.ToInt32(z0nNZakXfsV(object_, "Count"));
				object obj = null;
				for (int i = 1; i <= num; i++)
				{
					object obj2 = z0nNZakXfsV(object_, "Get", i);
					if (((string)z0nNZakXfsV(obj2, "Name")).Equals(string_0, StringComparison.OrdinalIgnoreCase))
					{
						obj = obj2;
						break;
					}
				}
				if (obj == null)
				{
					return (0.0, 0.0);
				}
				double num2 = Convert.ToDouble(z0nNZakXfsV(obj, "Level"));
				double num3 = Convert.ToDouble(z0nNZakXfsV(obj, "Height"));
				object object_2 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Nodes.GetAll");
				int num4 = Convert.ToInt32(z0nNZakXfsV(object_2, "Count"));
				double num5 = double.MaxValue;
				double num6 = double.MinValue;
				double num7 = double.MaxValue;
				double num8 = double.MinValue;
				bool flag = false;
				for (int j = 1; j <= num4; j++)
				{
					object object_3 = z0nNZakXfsV(object_2, "Get", j);
					double num9 = Convert.ToDouble(z0nNZakXfsV(object_3, "Z"));
					if (!(num9 < num2 - 0.1) && num9 <= num2 + num3 + 0.1)
					{
						double num10 = Convert.ToDouble(z0nNZakXfsV(object_3, "X"));
						double num11 = Convert.ToDouble(z0nNZakXfsV(object_3, "Y"));
						if (!(num10 >= num5))
						{
							num5 = num10;
						}
						if (!(num10 <= num6))
						{
							num6 = num10;
						}
						if (!(num11 >= num7))
						{
							num7 = num11;
						}
						if (!(num11 <= num8))
						{
							num8 = num11;
						}
						flag = true;
					}
				}
				if (flag)
				{
					return (Math.Abs(num6 - num5), Math.Abs(num8 - num7));
				}
			}
			catch
			{
			}
			return (0.0, 0.0);
		}
		return (0.0, 0.0);
	}

	public List<ModalModeItem> ELrhhbZ2d4B()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Cases.GetAll");
				int num = Convert.ToInt32(z0nNZakXfsV(object_, "Count"));
				int num2 = 0;
				object obj = null;
				for (int i = 1; i <= num; i++)
				{
					object obj2 = z0nNZakXfsV(object_, "Get", i);
					int num3 = Convert.ToInt32(z0nNZakXfsV(obj2, "Nature"));
					string text = (string)z0nNZakXfsV(obj2, "Name");
					if (num3 == -1 || text.IndexOf("Modal", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						obj = obj2;
						num2 = Convert.ToInt32(z0nNZakXfsV(obj2, "Number"));
						break;
					}
				}
				if (num2 > 0 && obj != null)
				{
					int num4 = Convert.ToInt32(z0nNZakXfsV(obj, "ModesCount"));
					object object_2 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Results");
					object object_3 = z0nNZakXfsV(object_2, "Advanced");
					object object_4 = z0nNZakXfsV(object_3, "Eigenvalues");
					object object_5 = z0nNZakXfsV(object_3, "MassSum");
					for (int j = 1; j <= num4; j++)
					{
						try
						{
							object obj3 = z0nNZakXfsV(object_4, "Value", num2, j);
							if (obj3 != null)
							{
								double period = Convert.ToDouble(z0nNZakXfsV(obj3, "Period"));
								double frequency = Convert.ToDouble(z0nNZakXfsV(obj3, "Frequence"));
								object object_6 = z0nNZakXfsV(object_5, "Current", num2, j);
								double massRatioX = Convert.ToDouble(z0nNZakXfsV(object_6, "UX"));
								double massRatioY = Convert.ToDouble(z0nNZakXfsV(object_6, "UY"));
								list.Add(new ModalModeItem
								{
									ModeId = j,
									Period = period,
									Frequency = frequency,
									MassRatioX = massRatioX,
									MassRatioY = massRatioY,
									IsSelectedX = false,
									IsSelectedY = false
								});
							}
						}
						catch
						{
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

	public bool VtLhhQ1sZwT()
	{
		return true;
	}

	public List<(string, int)> I1Rhhho3W6F()
	{
		List<(string, int)> list = new List<(string, int)>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Cases.GetAll");
				int num = Convert.ToInt32(z0nNZakXfsV(object_, "Count"));
				for (int i = 1; i <= num; i++)
				{
					object object_2 = z0nNZakXfsV(object_, "Get", i);
					string item = (string)z0nNZakXfsV(object_2, "Name");
					int item2 = Convert.ToInt32(z0nNZakXfsV(object_2, "Nature"));
					list.Add((item, item2));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private object SMLNZKl2IyB(int int_0)
	{
		try
		{
			object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Cases.GetAll");
			int num = Convert.ToInt32(z0nNZakXfsV(object_, "Count"));
			object obj = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Results.Storeys");
			if (obj == null)
			{
				return null;
			}
			for (int i = 1; i <= num; i++)
			{
				try
				{
					object object_2 = z0nNZakXfsV(object_, "Get", i);
					int num2 = Convert.ToInt32(z0nNZakXfsV(object_2, "Number"));
					object obj2 = z0nNZakXfsV(obj, "Values", int_0, num2);
					if (obj2 == null || z0nNZakXfsV(obj2, "G") == null)
					{
						continue;
					}
					return obj2;
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public List<(string, string, double, double)> IN5hhGSLrEm()
	{
		List<(string, string, double, double)> list = new List<(string, string, double, double)>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Storeys");
				int num = Convert.ToInt32(z0nNZakXfsV(object_, "Count"));
				object object_2 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Nodes.GetAll");
				int num2 = Convert.ToInt32(z0nNZakXfsV(object_2, "Count"));
				for (int i = 1; i <= num; i++)
				{
					object object_3 = z0nNZakXfsV(object_, "Get", i);
					string item = (string)z0nNZakXfsV(object_3, "Name");
					double item2 = 0.0;
					double item3 = 0.0;
					bool flag = false;
					object obj = SMLNZKl2IyB(i);
					if (obj != null)
					{
						try
						{
							object obj2 = z0nNZakXfsV(obj, "G");
							if (obj2 != null)
							{
								item2 = Convert.ToDouble(z0nNZakXfsV(obj2, "X"));
								item3 = Convert.ToDouble(z0nNZakXfsV(obj2, "Y"));
								flag = true;
							}
						}
						catch
						{
						}
					}
					if (!flag)
					{
						double num3 = Convert.ToDouble(z0nNZakXfsV(object_3, "Level"));
						double num4 = Convert.ToDouble(z0nNZakXfsV(object_3, "Height"));
						double num5 = num3 + num4;
						double num6 = double.MaxValue;
						double num7 = double.MinValue;
						double num8 = double.MaxValue;
						double num9 = double.MinValue;
						bool flag2 = false;
						for (int j = 1; j <= num2; j++)
						{
							object object_4 = z0nNZakXfsV(object_2, "Get", j);
							if (!(Math.Abs(Convert.ToDouble(z0nNZakXfsV(object_4, "Z")) - num5) >= 0.2))
							{
								double num10 = Convert.ToDouble(z0nNZakXfsV(object_4, "X"));
								double num11 = Convert.ToDouble(z0nNZakXfsV(object_4, "Y"));
								if (!(num10 >= num6))
								{
									num6 = num10;
								}
								if (!(num10 <= num7))
								{
									num7 = num10;
								}
								if (!(num11 >= num8))
								{
									num8 = num11;
								}
								if (!(num11 <= num9))
								{
									num9 = num11;
								}
								flag2 = true;
							}
						}
						if (flag2)
						{
							item2 = (num6 + num7) / 2.0;
							item3 = (num8 + num9) / 2.0;
						}
					}
					list.Add((item, "D1", item2, item3));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private int AtTNZEsPCbm(double double_0, double double_1, double double_2)
	{
		try
		{
			object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Nodes");
			int num = Convert.ToInt32(z0nNZakXfsV(object_, "FindXYZ", double_0, double_1, double_2));
			if (num <= 0)
			{
				int num2 = Convert.ToInt32(z0nNZakXfsV(object_, "FreeNumber"));
				z0nNZakXfsV(object_, "Create", num2, double_0, double_1, double_2);
				return num2;
			}
			return num;
		}
		catch
		{
			return -1;
		}
	}

	public List<string> MGFhwjNjj8e()
	{
		List<string> list = new List<string>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Groups");
				int num = Convert.ToInt32(z0nNZakXfsV(object_, "GetCount", 1));
				for (int i = 1; i <= num; i++)
				{
					try
					{
						object obj = z0nNZakXfsV(object_, "Get", 1, i);
						if (obj != null)
						{
							string item = (string)z0nNZakXfsV(obj, "Name");
							if (!list.Contains(item))
							{
								list.Add(item);
							}
						}
					}
					catch
					{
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

	public (bool, string) IeXhwN2sgqc(string string_0, List<(string, string, double, double, double, double)> list_0)
	{
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Cases.GetAll");
				int num = (int)z0nNZakXfsV(object_, "Count");
				object obj = null;
				for (int i = 1; i <= num; i++)
				{
					object obj2 = z0nNZakXfsV(object_, "Get", i);
					if ((string)z0nNZakXfsV(obj2, "Name") == string_0)
					{
						obj = obj2;
						break;
					}
				}
				if (obj != null)
				{
					object object_2 = z0nNZakXfsV(obj, "Records");
					int num2 = 0;
					StringBuilder stringBuilder = new StringBuilder();
					foreach (var item in list_0)
					{
						try
						{
							object object_3 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Storeys");
							int num3 = Convert.ToInt32(z0nNZakXfsV(object_3, "Count"));
							double num4 = 0.0;
							double num5 = 0.0;
							for (int j = 1; j <= num3; j++)
							{
								object object_4 = z0nNZakXfsV(object_3, "Get", j);
								if (((string)z0nNZakXfsV(object_4, "Name")).Equals(item.Item1, StringComparison.OrdinalIgnoreCase))
								{
									num4 = Convert.ToDouble(z0nNZakXfsV(object_4, "Level"));
									num5 = Convert.ToDouble(z0nNZakXfsV(object_4, "Height"));
									break;
								}
							}
							double num6 = num4 + num5;
							int num7 = AtTNZEsPCbm(item.Item5, item.Item6, num6);
							if (num7 != -1)
							{
								object object_5 = z0nNZakXfsV(object_2, "Create", 0);
								z0nNZakXfsV(object_5, "SetValue", (short)0, item.Item3 * 1000.0);
								z0nNZakXfsV(object_5, "SetValue", (short)1, item.Item4 * 1000.0);
								object object_6 = z0nNZakXfsV(object_5, "Objects");
								z0nNZakXfsV(object_6, "FromText", num7.ToString());
								num2++;
							}
							else
							{
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder3 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(40, 4, stringBuilder2);
								handler.AppendFormatted(item.Item1);
								handler.AppendLiteral(": Không thể tạo/tìm Node tại tâm G(");
								handler.AppendFormatted(item.Item5);
								handler.AppendLiteral(", ");
								handler.AppendFormatted(item.Item6);
								handler.AppendLiteral(", ");
								handler.AppendFormatted(num6);
								handler.AppendLiteral(")");
								stringBuilder3.AppendLine(ref handler);
							}
						}
						catch (Exception ex)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder4 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
							handler.AppendFormatted(item.Item1);
							handler.AppendLiteral(": ");
							handler.AppendFormatted(ex.Message);
							stringBuilder4.AppendLine(ref handler);
						}
					}
					return (num2 > 0, $"Đã gắn {num2} nút.\n" + stringBuilder.ToString());
				}
				return (false, "Không tìm thấy Case '" + string_0 + "' trong Robot.");
			}
			catch (Exception ex2)
			{
				return (false, "Lỗi khi gán tải Robot: " + ex2.Message);
			}
		}
		return (false, "Không kết nối được với Robot.");
	}

	public (bool, string) omQhwcMivli(string string_0, List<(string, string, double, double, double, double)> list_0, string string_1, List<(string, string, double, double, double, double)> list_1)
	{
		List<string> list = new List<string>();
		bool item = false;
		if (!string.IsNullOrEmpty(string_0) && list_0 != null && list_0.Count > 0)
		{
			var (flag, text) = IeXhwN2sgqc(string_0, list_0);
			list.Add("Phuong X (" + string_0 + "): " + text);
			if (flag)
			{
				item = true;
			}
		}
		if (!string.IsNullOrEmpty(string_1) && list_1 != null && list_1.Count > 0)
		{
			var (flag2, text2) = IeXhwN2sgqc(string_1, list_1);
			list.Add("Phuong Y (" + string_1 + "): " + text2);
			if (flag2)
			{
				item = true;
			}
		}
		return (item, string.Join("\n", list));
	}

	public (int, int, List<string>) coAhwTvbZDu(string string_0, string string_1, int int_0, Dictionary<string, double> dictionary_0)
	{
		List<string> list = new List<string>();
		if (LGDNZAH1PLH)
		{
			try
			{
				object object_ = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Cases.GetAll");
				int num = (int)z0nNZakXfsV(object_, "Count");
				object obj = null;
				for (int i = 1; i <= num; i++)
				{
					object obj2 = z0nNZakXfsV(object_, "Get", i);
					if ((string)z0nNZakXfsV(obj2, "Name") == string_1)
					{
						obj = obj2;
						break;
					}
				}
				if (obj == null)
				{
					return (0, 0, new List<string> { "Không tìm thấy Case '" + string_1 + "'." });
				}
				object object_2 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Groups");
				int num2 = Convert.ToInt32(z0nNZakXfsV(object_2, "Find", 1, string_0));
				if (num2 <= 0)
				{
					return (0, 0, new List<string> { "Không tìm thấy Group/Selection '" + string_0 + "'." });
				}
				object object_3 = z0nNZakXfsV(object_2, "Get", 1, num2);
				string text = (string)z0nNZakXfsV(object_3, "SelList");
				if (string.IsNullOrEmpty(text))
				{
					return (0, 0, new List<string> { "Group rong." });
				}
				object object_4 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Selections");
				object object_5 = z0nNZakXfsV(object_4, "Get", 1);
				z0nNZakXfsV(object_5, "FromText", text);
				int num3 = Convert.ToInt32(z0nNZakXfsV(object_5, "Count"));
				object object_6 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Bars");
				object object_7 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Nodes");
				List<(string, double, double)> list2 = new List<(string, double, double)>();
				object object_8 = z0nNZakXfsV(bhYNZ4jm5n0, "Project.Structure.Storeys");
				int num4 = Convert.ToInt32(z0nNZakXfsV(object_8, "Count"));
				for (int j = 1; j <= num4; j++)
				{
					object object_9 = z0nNZakXfsV(object_8, "Get", j);
					list2.Add(((string)z0nNZakXfsV(object_9, "Name"), Convert.ToDouble(z0nNZakXfsV(object_9, "Level")), Convert.ToDouble(z0nNZakXfsV(object_9, "Height"))));
				}
				int num5 = 0;
				object object_10 = z0nNZakXfsV(obj, "Records");
				for (int k = 1; k <= num3; k++)
				{
					int num6 = Convert.ToInt32(z0nNZakXfsV(object_5, "Get", k));
					object obj3 = z0nNZakXfsV(object_6, "Get", num6);
					if (obj3 != null)
					{
						object obj4 = z0nNZakXfsV(obj3, "StartNode");
						object obj5 = z0nNZakXfsV(obj3, "EndNode");
						object object_11 = z0nNZakXfsV(object_7, "Get", obj4);
						object object_12 = z0nNZakXfsV(object_7, "Get", obj5);
						double num7 = Convert.ToDouble(z0nNZakXfsV(object_11, "Z"));
						double num8 = Convert.ToDouble(z0nNZakXfsV(object_12, "Z"));
						double num9 = (num7 + num8) / 2.0;
						string text2 = "";
						double num10 = double.MaxValue;
						foreach (var item in list2)
						{
							if (!(num9 < item.Item2 - 0.2) && num9 <= item.Item2 + item.Item3 + 0.2)
							{
								(text2, _, _) = item;
								break;
							}
							double num11 = Math.Abs(item.Item2 + item.Item3 - num9);
							if (num11 < num10)
							{
								num10 = num11;
								(text2, _, _) = item;
							}
						}
						if (!string.IsNullOrEmpty(text2) && dictionary_0.TryGetValue(text2, out var value))
						{
							object object_13 = z0nNZakXfsV(object_10, "Create", 5);
							if (int_0 != 4)
							{
								if (int_0 == 5)
								{
									z0nNZakXfsV(object_13, "SetValue", (short)1, value * 1000.0);
								}
							}
							else
							{
								z0nNZakXfsV(object_13, "SetValue", (short)0, value * 1000.0);
							}
							object object_14 = z0nNZakXfsV(object_13, "Objects");
							z0nNZakXfsV(object_14, "FromText", num6.ToString());
							num5++;
						}
					}
				}
				return (num5, num3, list);
			}
			catch (Exception ex)
			{
				list.Add(ex.Message);
				return (0, 0, list);
			}
		}
		return (0, 0, new List<string> { "Khong ket noi Robot." });
	}

	public (int, int, string) hQlhw3L57pw(string string_0, string string_1)
	{
		return (0, 0, "Chưa hỗ trợ xóa tải tự động cho Robot.");
	}

	public void Close()
	{
		bhYNZ4jm5n0 = null;
	}

	internal static bool goPTO26EwT7kFXMRshK9()
	{
		return RWbrgS6EhhfcBptxRuXI == null;
	}
}
