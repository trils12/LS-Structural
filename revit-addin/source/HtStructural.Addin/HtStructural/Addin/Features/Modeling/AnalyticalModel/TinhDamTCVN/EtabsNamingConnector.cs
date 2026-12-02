using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal class EtabsNamingConnector : IDisposable
{
	private cOAPI f3GjfqS6y1Y;

	private cSapModel MEKjfgrnaD3;

	internal static object FrtLmd68Q7Lr0reZKIUj;

	public bool IsConnected => MEKjfgrnaD3 != null;

	public void Connect()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		JbNjfrkaiHM();
	}

	private void JbNjfrkaiHM()
	{
		try
		{
			object activeObject = EtabsConnection.GetActiveObject("CSI.ETABS.API.ETABSObject");
			f3GjfqS6y1Y = (cOAPI)activeObject;
			MEKjfgrnaD3 = f3GjfqS6y1Y.SapModel;
		}
		catch (Exception ex)
		{
			throw new Exception("Khong the ket noi den ETABS. Hay dam bao ETABS dang chay.\nChi tiet: " + ex.Message);
		}
	}

	public List<string> YNtjfX7Ff58()
	{
		if (IsConnected)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (MEKjfgrnaD3.FrameObj.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> KZEjf0yeVbx()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (MEKjfgrnaD3.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 2)
						{
							list.Add(ObjectName[i]);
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

	public List<string> u10jf2QTfla()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				List<string> list2 = YNtjfX7Ff58();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (string item in list2)
				{
					string Label = "";
					string Story = "";
					if (MEKjfgrnaD3.FrameObj.GetLabelFromName(item, ref Label, ref Story) == 0 && !string.IsNullOrEmpty(Story))
					{
						hashSet.Add(Story);
					}
				}
				list = hashSet.ToList();
				list.Sort((string a, string b) => lRqjfO5angh(a).CompareTo(lRqjfO5angh(b)));
				list.RemoveAll((string s) => s.Equals("Base", StringComparison.OrdinalIgnoreCase));
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public bool rvpjffPDy1w(string string_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = 0.0;
		double_5 = 0.0;
		double num2 = num;
		num = 0.0;
		double_4 = num2;
		double num3 = num;
		num = 0.0;
		double_3 = num3;
		double num4 = num;
		num = 0.0;
		double_2 = num4;
		double num5 = num;
		num = 0.0;
		double_1 = num5;
		double_0 = num;
		if (!IsConnected)
		{
			return false;
		}
		try
		{
			MEKjfgrnaD3.SetPresentUnits(eUnits.kN_m_C);
			string Point = "";
			string Point2 = "";
			if (MEKjfgrnaD3.FrameObj.GetPoints(string_0, ref Point, ref Point2) == 0)
			{
				MEKjfgrnaD3.PointObj.GetCoordCartesian(Point, ref double_0, ref double_1, ref double_2);
				MEKjfgrnaD3.PointObj.GetCoordCartesian(Point2, ref double_3, ref double_4, ref double_5);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public string bimjfIp07mi(string string_0)
	{
		if (IsConnected)
		{
			try
			{
				string PropName = "";
				string SAuto = "";
				return (MEKjfgrnaD3.FrameObj.GetSection(string_0, ref PropName, ref SAuto) == 0) ? PropName : "";
			}
			catch
			{
				return "";
			}
		}
		return "";
	}

	public bool uKUjfyKQvR7(string string_0, out string string_1, out string string_2)
	{
		string_1 = "";
		string_2 = "";
		if (IsConnected)
		{
			try
			{
				return MEKjfgrnaD3.FrameObj.GetLabelFromName(string_0, ref string_1, ref string_2) == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public string nIfjfSE3IlQ(string string_0)
	{
		if (!rvpjffPDy1w(string_0, out var _, out var _, out var double_3, out var _, out var _, out var double_6))
		{
			return "Unknown";
		}
		if (!(Math.Abs(double_6 - double_3) <= 0.1))
		{
			return "Column";
		}
		return "Beam";
	}

	public List<EtabsFrameRenameItem> VwejfWnw5fh(List<string> list_0, string string_0 = null)
	{
		List<EtabsFrameRenameItem> list = new List<EtabsFrameRenameItem>();
		if (IsConnected)
		{
			MEKjfgrnaD3.SetPresentUnits(eUnits.kN_m_C);
			{
				foreach (string item in list_0)
				{
					EtabsFrameRenameItem etabsFrameRenameItem = new EtabsFrameRenameItem
					{
						OriginalName = item
					};
					if (rvpjffPDy1w(item, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6))
					{
						etabsFrameRenameItem.X1 = double_;
						etabsFrameRenameItem.Y1 = double_2;
						etabsFrameRenameItem.Z1 = double_3;
						etabsFrameRenameItem.X2 = double_4;
						etabsFrameRenameItem.Y2 = double_5;
						etabsFrameRenameItem.Z2 = double_6;
					}
					double num = Math.Abs(double_6 - double_3);
					etabsFrameRenameItem.FrameType = ((num <= 0.1) ? "Beam" : "Column");
					if (string_0 != null && etabsFrameRenameItem.FrameType != string_0)
					{
						continue;
					}
					etabsFrameRenameItem.SectionName = bimjfIp07mi(item);
					if (uKUjfyKQvR7(item, out var _, out var string_2))
					{
						etabsFrameRenameItem.StoryName = string_2;
						etabsFrameRenameItem.StoryNumber = lRqjfO5angh(string_2);
					}
					if (etabsFrameRenameItem.FrameType == "Beam")
					{
						double num2 = Math.Abs(double_4 - double_);
						double num3 = Math.Abs(double_5 - double_2);
						if (num2 < num3)
						{
							etabsFrameRenameItem.Direction = "Y";
							etabsFrameRenameItem.CoaxialCoord = Math.Round((double_ + double_4) / 2.0, 3);
						}
						else
						{
							etabsFrameRenameItem.Direction = "X";
							etabsFrameRenameItem.CoaxialCoord = Math.Round((double_2 + double_5) / 2.0, 3);
						}
					}
					list.Add(etabsFrameRenameItem);
				}
				return list;
			}
		}
		return list;
	}

	public void zKJjf8KAskP(List<EtabsFrameRenameItem> list_0, string string_0, string string_1 = "{T}-D{P}{N}-{S}")
	{
		if (list_0 != null && list_0.Count != 0)
		{
			BeamGroupConfig beamGroupConfig2 = BeamGroupConfig.qqMjQlPm8UK();
			double double_ = 0.05;
			List<EtabsFrameRenameItem> list_1 = list_0.Where((EtabsFrameRenameItem b) => b.Direction == "X").ToList();
			List<EtabsFrameRenameItem> list_2 = list_0.Where((EtabsFrameRenameItem b) => b.Direction == "Y").ToList();
			List<EtabsFrameRenameItem> list_3 = Mi1jf5Jvb9k(list_1, "X", double_);
			List<EtabsFrameRenameItem> list_4 = Mi1jf5Jvb9k(list_2, "Y", double_);
			int int_ = beamGroupConfig2.StartNumberX;
			l97jfuv6w8f(list_3, double_, string_0, "X", ref int_, string_1, beamGroupConfig2);
			int int_2 = beamGroupConfig2.StartNumberY;
			l97jfuv6w8f(list_4, double_, string_0, "Y", ref int_2, string_1, beamGroupConfig2);
		}
	}

	private List<EtabsFrameRenameItem> Mi1jf5Jvb9k(List<EtabsFrameRenameItem> list_0, string string_0, double double_0)
	{
		List<EtabsFrameRenameItem> list = new List<EtabsFrameRenameItem>();
		List<EtabsFrameRenameItem> list2 = list_0.ToList();
		while (list2.Count > 0)
		{
			EtabsFrameRenameItem etabsFrameRenameItem = list2.OrderBy((EtabsFrameRenameItem b) => b.CoaxialCoord).First();
			double htBBRMZwO47 = etabsFrameRenameItem.CoaxialCoord;
			List<EtabsFrameRenameItem> list3 = list2.Where((EtabsFrameRenameItem b) => Math.Abs(b.CoaxialCoord - htBBRMZwO47) <= double_0).ToList();
			if (!(string_0 == "X"))
			{
				List<EtabsFrameRenameItem> collection = list3.OrderBy((EtabsFrameRenameItem b) => Math.Min(b.Y1, b.Y2)).ToList();
				list.AddRange(collection);
			}
			else
			{
				List<EtabsFrameRenameItem> collection2 = list3.OrderBy((EtabsFrameRenameItem b) => Math.Min(b.X1, b.X2)).ToList();
				list.AddRange(collection2);
			}
			foreach (EtabsFrameRenameItem item in list3)
			{
				list2.Remove(item);
			}
		}
		return list;
	}

	private void l97jfuv6w8f(List<EtabsFrameRenameItem> list_0, double double_0, string string_0, string string_1, ref int int_0, string string_2, BeamGroupConfig beamGroupConfig_0)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		double num = beamGroupConfig_0.MaxGap / 1000.0;
		double maxSupportWidth = beamGroupConfig_0.MaxSupportWidth;
		List<EtabsFrameRenameItem> list = new List<EtabsFrameRenameItem>();
		double coaxialCoord = list_0[0].CoaxialCoord;
		int num2 = 1;
		int num3 = int_0;
		foreach (EtabsFrameRenameItem item in list_0)
		{
			bool flag = Math.Abs(item.CoaxialCoord - coaxialCoord) <= double_0;
			bool flag2 = true;
			if (flag && list.Count > 0)
			{
				EtabsFrameRenameItem etabsFrameRenameItem = list.Last();
				double num4 = 0.0;
				if (!(string_1 == "X"))
				{
					double num5 = Math.Max(etabsFrameRenameItem.Y1, etabsFrameRenameItem.Y2);
					num4 = Math.Min(item.Y1, item.Y2) - num5;
				}
				else
				{
					double num6 = Math.Max(etabsFrameRenameItem.X1, etabsFrameRenameItem.X2);
					num4 = Math.Min(item.X1, item.X2) - num6;
				}
				if (num4 > maxSupportWidth + num)
				{
					flag2 = false;
				}
			}
			if (!flag || !flag2)
			{
				num3++;
				num2 = 1;
				coaxialCoord = item.CoaxialCoord;
				list.Clear();
			}
			item.GroupLabel = $"{string_1}{num3}";
			item.NewName = string_2.Replace("{T}", string_0).Replace("{P}", string_1).Replace("{N}", num3.ToString())
				.Replace("{S}", num2.ToString());
			list.Add(item);
			num2++;
		}
		int_0 = num3;
	}

	public bool hLFjf1lSY3o(string string_0, string string_1)
	{
		if (IsConnected)
		{
			try
			{
				return MEKjfgrnaD3.FrameObj.ChangeName(string_0, string_1) == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public int hKajf7HZJ01(List<EtabsFrameRenameItem> list_0)
	{
		int num = 0;
		foreach (EtabsFrameRenameItem item in list_0.Where((EtabsFrameRenameItem x) => !string.IsNullOrWhiteSpace(x.NewName) && x.NewName != x.OriginalName).ToList())
		{
			string text = item.NewName + "_HTTEMP";
			if (hLFjf1lSY3o(item.OriginalName, text))
			{
				item.OriginalName = text;
			}
		}
		foreach (EtabsFrameRenameItem item2 in list_0)
		{
			if (string.IsNullOrWhiteSpace(item2.NewName))
			{
				continue;
			}
			if (!(item2.NewName == item2.OriginalName))
			{
				if (item2.IsRenamed = hLFjf1lSY3o(item2.OriginalName, item2.NewName))
				{
					num++;
				}
			}
			else
			{
				item2.IsRenamed = true;
				num++;
			}
		}
		return num;
	}

	public static int lRqjfO5angh(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = "";
			int num = string_0.Length - 1;
			while (num >= 0 && char.IsDigit(string_0[num]))
			{
				text = string_0[num] + text;
				num--;
			}
			if (!int.TryParse(text, out var result))
			{
				return 0;
			}
			return result;
		}
		return 0;
	}

	public void Dispose()
	{
		if (f3GjfqS6y1Y != null)
		{
			try
			{
				Marshal.ReleaseComObject(f3GjfqS6y1Y);
			}
			catch
			{
			}
			f3GjfqS6y1Y = null;
			MEKjfgrnaD3 = null;
		}
	}

	internal static bool r4oOIK686j7pwcnuqQL3()
	{
		return FrtLmd68Q7Lr0reZKIUj == null;
	}
}
