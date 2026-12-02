#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;

public class EtabsFoundationService
{
	private cSapModel l4pmobXcbP4;

	private static object qUJ5X76QU7TdxuYuiKid;

	public bool Connect()
	{
		try
		{
			cOAPI cOAPI2 = ((cHelper)new Helper()).GetObject("CSI.ETABS.API.ETABSObject");
			if (cOAPI2 != null)
			{
				l4pmobXcbP4 = cOAPI2.SapModel;
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public string xEpmocbdoaa()
	{
		if (l4pmobXcbP4 == null)
		{
			return "";
		}
		return l4pmobXcbP4.GetModelFilename(IncludePath: false);
	}

	public List<string> A5KmoTWLgpj()
	{
		List<string> list = new List<string>();
		if (l4pmobXcbP4 != null)
		{
			double BaseElevation = 0.0;
			int NumberStories = 0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			bool[] IsMasterStory = null;
			string[] SimilarToStory = null;
			bool[] SpliceAbove = null;
			double[] SpliceHeight = null;
			int[] color = null;
			if (l4pmobXcbP4.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0)
			{
				list.Add("Base");
				if (StoryNames != null)
				{
					string[] array = StoryNames;
					foreach (string item in array)
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	public double CIImo35i6wE(string string_0)
	{
		if (l4pmobXcbP4 != null)
		{
			double BaseElevation = 0.0;
			int NumberStories = 0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			bool[] IsMasterStory = null;
			string[] SimilarToStory = null;
			bool[] SpliceAbove = null;
			double[] SpliceHeight = null;
			int[] color = null;
			if (l4pmobXcbP4.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0)
			{
				switch (string_0)
				{
				case "Base":
				case "BASE":
				case "base":
					return BaseElevation;
				}
				if (StoryNames != null && StoryElevations != null)
				{
					for (int i = 0; i < StoryNames.Length; i++)
					{
						if (StoryNames[i] == string_0)
						{
							return StoryElevations[i];
						}
					}
				}
			}
		}
		return 0.0;
	}

	public void s8nmoZDhcjQ(string string_0, out List<dynamic> gridX, out List<dynamic> gridY, out List<dynamic> columns, out List<dynamic> beams, out List<dynamic> slabs)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		columns = new List<object>();
		beams = new List<object>();
		slabs = new List<object>();
		if (l4pmobXcbP4 == null)
		{
			return;
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(l4pmobXcbP4);
			(List<double>, List<string>, List<double>, List<string>) tuple = etabsDataReader2.bhO9hmlEqu9();
			for (int i = 0; i < tuple.Item1.Count; i++)
			{
				gridX.Add(new
				{
					Name = tuple.Item2[i],
					Value = tuple.Item1[i]
				});
			}
			for (int j = 0; j < tuple.Item3.Count; j++)
			{
				gridY.Add(new
				{
					Name = tuple.Item4[j],
					Value = tuple.Item3[j]
				});
			}
			(List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) tuple2 = etabsDataReader2.lk79h6XaXSf();
			foreach (EtabsColumnGeometry item in tuple2.Item2)
			{
				if (item.Story == string_0)
				{
					columns.Add(new
					{
						Name = (string.IsNullOrEmpty(item.Label) ? item.Name : item.Label),
						X = item.CenterX,
						Y = item.CenterY,
						Width = item.Width,
						Height = item.Depth,
						Angle = item.Rotation
					});
				}
			}
			foreach (EtabsBeamGeometry item2 in tuple2.Item1)
			{
				if (item2.Story == string_0)
				{
					beams.Add(item2);
				}
			}
			foreach (EtabsSlabGeometry item3 in tuple2.Item3)
			{
				if (item3.Story == string_0)
				{
					slabs.Add(item3);
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi GetData: " + ex.Message);
		}
	}

	public List<string> YQBmoP4tNga()
	{
		List<string> list = new List<string>();
		if (l4pmobXcbP4 != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (l4pmobXcbP4.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string item in array)
					{
						list.Add(item);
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

	public List<string> WqxmoRFVuJd()
	{
		List<string> list = new List<string>();
		if (l4pmobXcbP4 != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (l4pmobXcbP4.PropPointSpring.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string item in array)
					{
						list.Add(item);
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

	private string R2LmoJJjS8j(string string_0, double double_0)
	{
		string text = $"DaiCoc_{double_0:F0}mm";
		double thickness = double_0 / 1000.0;
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			l4pmobXcbP4.PropArea.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == text)
					{
						return text;
					}
				}
			}
			int num = l4pmobXcbP4.PropArea.SetSlab(text, eSlabType.Slab, eShellType.ShellThick, string_0, thickness);
			if (num != 0)
			{
				Trace.WriteLine($"Loi tao section {text}: ret={num}");
				return "Default";
			}
			return text;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi EnsureFoundationSection: " + ex.Message);
			return "Default";
		}
	}

	public int lpkmoDJ6Us9(string string_0, List<PileCapFootprint> list_0, double double_0, string string_1, string string_2)
	{
		if (l4pmobXcbP4 != null)
		{
			string propName = R2LmoJJjS8j(string_1, double_0);
			int num = 0;
			double num2 = CIImo35i6wE(string_0);
			foreach (PileCapFootprint item in list_0)
			{
				if (item.Profile != null && item.Profile.Count > 2)
				{
					int count = item.Profile.Count;
					double[] X = new double[count];
					double[] Y = new double[count];
					double[] Z = new double[count];
					for (int i = 0; i < count; i++)
					{
						X[i] = item.Profile[i].X;
						Y[i] = item.Profile[i].Y;
						Z[i] = num2;
					}
					string Name = "";
					if (l4pmobXcbP4.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name, propName) != 0)
					{
						continue;
					}
				}
				if (item.Piles != null)
				{
					foreach (FoundationPileItem pile in item.Piles)
					{
						string Name2 = "";
						if (l4pmobXcbP4.PointObj.AddCartesian(pile.X, pile.Y, num2, ref Name2, "", "Global", MergeOff: true) == 0 && !string.IsNullOrEmpty(string_2))
						{
							l4pmobXcbP4.PointObj.SetSpringAssignment(Name2, string_2);
						}
					}
				}
				num++;
			}
			l4pmobXcbP4.View.RefreshView(0, Zoom: false);
			return num;
		}
		throw new Exception("Khong co ket noi ETABS.");
	}

	internal static bool d3lENn6QLbCIaOkZ12Oe()
	{
		return qUJ5X76QU7TdxuYuiKid == null;
	}
}
