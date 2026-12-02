#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

public class PierNumberService
{
	private cOAPI jOOm7enLrne;

	private cSapModel jmPm7lEfIhc;

	internal static object yVmEeL6GA8yBOpxFhTcT;

	public bool Phim1trIeHH()
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject != null)
			{
				jOOm7enLrne = activeComObject as cOAPI;
				if (jOOm7enLrne != null)
				{
					jmPm7lEfIhc = jOOm7enLrne.SapModel;
					return jmPm7lEfIhc != null;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public List<EtabsWallAreaInfo> kb4m1zqrGdt()
	{
		List<EtabsWallAreaInfo> list = new List<EtabsWallAreaInfo>();
		if (jmPm7lEfIhc != null)
		{
			try
			{
				eUnits presentUnits = jmPm7lEfIhc.GetPresentUnits();
				jmPm7lEfIhc.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				jmPm7lEfIhc.AreaObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null || MyName.Length == 0)
				{
					jmPm7lEfIhc.SetPresentUnits(presentUnits);
					return list;
				}
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
				Dictionary<string, (double, double)> dictionary2 = new Dictionary<string, (double, double)>();
				string[] array = MyName;
				foreach (string name in array)
				{
					try
					{
						string PropName = "";
						jmPm7lEfIhc.AreaObj.GetProperty(name, ref PropName);
						if (!dictionary.TryGetValue(PropName, out var value))
						{
							value = (dictionary[PropName] = mlxm7Vo9pX4(PropName));
						}
						if (!value)
						{
							continue;
						}
						string PierName = "";
						jmPm7lEfIhc.AreaObj.GetPier(name, ref PierName);
						string Label = "";
						jmPm7lEfIhc.AreaObj.GetLabelFromName(name, ref Label, ref Label);
						int NumberPoints = 0;
						string[] Point = null;
						jmPm7lEfIhc.AreaObj.GetPoints(name, ref NumberPoints, ref Point);
						double centerX = 0.0;
						double centerY = 0.0;
						if (Point != null && Point.Length != 0)
						{
							double num = 0.0;
							double num2 = 0.0;
							string[] array2 = Point;
							foreach (string text in array2)
							{
								if (!dictionary2.TryGetValue(text, out var value2))
								{
									double X = 0.0;
									double Y = 0.0;
									double Z = 0.0;
									jmPm7lEfIhc.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z);
									value2 = (dictionary2[text] = (X, Y));
								}
								num += value2.Item1;
								num2 += value2.Item2;
							}
							centerX = num / (double)Point.Length;
							centerY = num2 / (double)Point.Length;
						}
						list.Add(new EtabsWallAreaInfo
						{
							Name = name,
							SectionName = PropName,
							CurrentPier = PierName,
							CenterX = centerX,
							CenterY = centerY,
							Story = Label
						});
					}
					catch
					{
					}
				}
				jmPm7lEfIhc.SetPresentUnits(presentUnits);
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[PierNumberService] GetAllWalls error: " + ex.Message);
			}
			return list;
		}
		return list;
	}

	private bool mlxm7Vo9pX4(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				eWallPropType WallPropType = (eWallPropType)0;
				eShellType ShellType = (eShellType)0;
				string MatProp = "";
				double Thickness = 0.0;
				int color = 0;
				string notes = "";
				string GUID = "";
				return jmPm7lEfIhc.PropArea.GetWall(string_0, ref WallPropType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public PierAssignResult mUpm7nkkSWG(List<PierAssignment> list_0)
	{
		PierAssignResult pierAssignResult2 = new PierAssignResult();
		if (jmPm7lEfIhc == null || list_0 == null)
		{
			return pierAssignResult2;
		}
		try
		{
			foreach (string item in list_0.Select((PierAssignment a) => a.PierName).Distinct().ToList())
			{
				int num = jmPm7lEfIhc.PierLabel.SetPier(item);
				if (num != 0)
				{
					pierAssignResult2.Warnings.Add($"Khong the dinh nghia Pier '{item}' (ret={num})");
				}
			}
			foreach (PierAssignment item2 in list_0)
			{
				try
				{
					int num2 = jmPm7lEfIhc.AreaObj.SetPier(item2.AreaName, item2.PierName);
					if (num2 != 0)
					{
						pierAssignResult2.Warnings.Add($"Area '{item2.AreaName}' -> '{item2.PierName}': SetPier failed (ret={num2})");
					}
					else
					{
						pierAssignResult2.SuccessCount++;
					}
				}
				catch (Exception ex)
				{
					pierAssignResult2.Warnings.Add("Area '" + item2.AreaName + "': " + ex.Message);
				}
			}
			jmPm7lEfIhc.View.RefreshView(0, Zoom: false);
			MEMm7sWMn95();
			pierAssignResult2.Success = true;
		}
		catch (Exception ex2)
		{
			pierAssignResult2.Success = false;
			pierAssignResult2.Warnings.Add("AssignPierLabels error: " + ex2.Message);
		}
		return pierAssignResult2;
	}

	public void MEMm7sWMn95()
	{
		if (jmPm7lEfIhc == null)
		{
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (jmPm7lEfIhc.PierLabel.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || MyName.Length == 0)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int NumberNames2 = 0;
			string[] MyName2 = null;
			jmPm7lEfIhc.AreaObj.GetNameList(ref NumberNames2, ref MyName2);
			string[] array;
			if (MyName2 != null)
			{
				array = MyName2;
				foreach (string name in array)
				{
					string PierName = "";
					jmPm7lEfIhc.AreaObj.GetPier(name, ref PierName);
					if (!string.IsNullOrEmpty(PierName) && !PierName.Equals("None", StringComparison.OrdinalIgnoreCase))
					{
						hashSet.Add(PierName);
					}
				}
			}
			int NumberNames3 = 0;
			string[] MyName3 = null;
			jmPm7lEfIhc.FrameObj.GetNameList(ref NumberNames3, ref MyName3);
			if (MyName3 != null)
			{
				array = MyName3;
				foreach (string name2 in array)
				{
					string PierName2 = "";
					jmPm7lEfIhc.FrameObj.GetPier(name2, ref PierName2);
					if (!string.IsNullOrEmpty(PierName2) && !PierName2.Equals("None", StringComparison.OrdinalIgnoreCase))
					{
						hashSet.Add(PierName2);
					}
				}
			}
			array = MyName;
			foreach (string text in array)
			{
				if (!text.Equals("None", StringComparison.OrdinalIgnoreCase) && !hashSet.Contains(text))
				{
					jmPm7lEfIhc.PierLabel.Delete(text);
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[PierNumberService] CleanGhostPiers error: " + ex.Message);
		}
	}

	public List<PierAssignment> G6Vm7Hdb51P(List<EtabsWallAreaInfo> list_0, string string_0, int int_0, double double_0, PierSortOrder pierSortOrder_0)
	{
		List<PierAssignment> list = new List<PierAssignment>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<List<EtabsWallAreaInfo>> list2 = new List<List<EtabsWallAreaInfo>>();
		bool[] array = new bool[list_0.Count];
		for (int i = 0; i < list_0.Count; i++)
		{
			if (array[i])
			{
				continue;
			}
			List<EtabsWallAreaInfo> list3 = new List<EtabsWallAreaInfo> { list_0[i] };
			array[i] = true;
			for (int j = i + 1; j < list_0.Count; j++)
			{
				if (!array[j])
				{
					double num = Math.Abs(list_0[i].CenterX - list_0[j].CenterX);
					double num2 = Math.Abs(list_0[i].CenterY - list_0[j].CenterY);
					if (num <= double_0 && num2 <= double_0)
					{
						list3.Add(list_0[j]);
						array[j] = true;
					}
				}
			}
			list2.Add(list3);
		}
		IOrderedEnumerable<List<EtabsWallAreaInfo>> orderedEnumerable = pierSortOrder_0 switch
		{
			PierSortOrder.BottomToTop_LeftToRight => from g in list2
				orderby Math.Round(g[0].CenterY, 1), Math.Round(g[0].CenterX, 1)
				select g, 
			PierSortOrder.LeftToRight_TopToBottom => from g in list2
				orderby Math.Round(g[0].CenterX, 1), Math.Round(g[0].CenterY, 1) descending
				select g, 
			PierSortOrder.TopToBottom_LeftToRight => from g in list2
				orderby Math.Round(g[0].CenterY, 1) descending, Math.Round(g[0].CenterX, 1)
				select g, 
			_ => from g in list2
				orderby Math.Round(g[0].CenterX, 1), Math.Round(g[0].CenterY, 1) descending
				select g, 
		};
		int num3 = int_0;
		foreach (List<EtabsWallAreaInfo> item in orderedEnumerable)
		{
			string pierName = $"{string_0}{num3}";
			foreach (EtabsWallAreaInfo item2 in item)
			{
				list.Add(new PierAssignment
				{
					AreaName = item2.Name,
					PierName = pierName,
					Story = item2.Story
				});
			}
			num3++;
		}
		return list;
	}

	public List<PierGroupItem> sERm7UalIiP(List<EtabsWallAreaInfo> list_0, string string_0, int int_0, double double_0, PierSortOrder pierSortOrder_0)
	{
		List<PierGroupItem> list = new List<PierGroupItem>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<List<EtabsWallAreaInfo>> list2 = new List<List<EtabsWallAreaInfo>>();
		bool[] array = new bool[list_0.Count];
		for (int i = 0; i < list_0.Count; i++)
		{
			if (array[i])
			{
				continue;
			}
			List<EtabsWallAreaInfo> list3 = new List<EtabsWallAreaInfo> { list_0[i] };
			array[i] = true;
			for (int j = i + 1; j < list_0.Count; j++)
			{
				if (!array[j])
				{
					double num = Math.Abs(list_0[i].CenterX - list_0[j].CenterX);
					double num2 = Math.Abs(list_0[i].CenterY - list_0[j].CenterY);
					if (num <= double_0 && num2 <= double_0)
					{
						list3.Add(list_0[j]);
						array[j] = true;
					}
				}
			}
			list2.Add(list3);
		}
		IOrderedEnumerable<List<EtabsWallAreaInfo>> orderedEnumerable = pierSortOrder_0 switch
		{
			PierSortOrder.BottomToTop_LeftToRight => from g in list2
				orderby Math.Round(g[0].CenterY, 1), Math.Round(g[0].CenterX, 1)
				select g, 
			PierSortOrder.LeftToRight_TopToBottom => from g in list2
				orderby Math.Round(g[0].CenterX, 1), Math.Round(g[0].CenterY, 1) descending
				select g, 
			PierSortOrder.TopToBottom_LeftToRight => from g in list2
				orderby Math.Round(g[0].CenterY, 1) descending, Math.Round(g[0].CenterX, 1)
				select g, 
			_ => from g in list2
				orderby Math.Round(g[0].CenterX, 1), Math.Round(g[0].CenterY, 1) descending
				select g, 
		};
		int num3 = int_0;
		foreach (List<EtabsWallAreaInfo> item in orderedEnumerable)
		{
			string pierName = $"{string_0}{num3}";
			double value = item.Average((EtabsWallAreaInfo w) => w.CenterX);
			double value2 = item.Average((EtabsWallAreaInfo w) => w.CenterY);
			List<string> values = (from s in (from w in item
					select w.Story into s
					where !string.IsNullOrEmpty(s)
					select s).Distinct()
				orderby s
				select s).ToList();
			List<string> values2 = item.Select((EtabsWallAreaInfo w) => w.SectionName).Distinct().ToList();
			List<string> list4 = (from w in item
				select w.CurrentPier into p
				where !string.IsNullOrEmpty(p)
				select p).Distinct().ToList();
			list.Add(new PierGroupItem
			{
				Index = num3,
				PierName = pierName,
				CenterX = Math.Round(value, 2),
				CenterY = Math.Round(value2, 2),
				SectionName = string.Join(", ", values2),
				WallCount = item.Count,
				StoriesText = string.Join(", ", values),
				CurrentPier = ((list4.Count == 1) ? list4[0] : ((list4.Count <= 1) ? "" : string.Join("/", list4))),
				AreaNames = item.Select((EtabsWallAreaInfo w) => w.Name).ToList()
			});
			num3++;
		}
		return list;
	}

	public List<string> eCZm7Luocrq()
	{
		List<string> list = new List<string>();
		if (jmPm7lEfIhc != null)
		{
			try
			{
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				string[] SimilarToStory = null;
				bool[] SpliceAbove = null;
				double[] SpliceHeight = null;
				int[] color = null;
				double BaseElevation = 0.0;
				jmPm7lEfIhc.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				if (StoryNames != null)
				{
					list.AddRange(StoryNames);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> CkHm7CDsX7I()
	{
		List<string> list = new List<string>();
		if (jmPm7lEfIhc != null)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (jmPm7lEfIhc.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || ObjectName == null)
				{
					return list;
				}
				for (int i = 0; i < NumberItems; i++)
				{
					if (ObjectType[i] == 5)
					{
						list.Add(ObjectName[i]);
					}
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[PierNumberService] GetSelectedAreaNames error: " + ex.Message);
			}
			return list;
		}
		return list;
	}

	private static object GetActiveComObject(string progId)
	{
		if (LqEm7iNjYeT(progId, out var guid_) < 0)
		{
			return null;
		}
		if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) < 0)
		{
			return null;
		}
		return ppunk;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int LqEm7iNjYeT([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	internal static bool gsvO3Z6GFHAxXiIsYvYs()
	{
		return yVmEeL6GA8yBOpxFhTcT == null;
	}
}
