using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class EtabsReportConnector
{
	private cOAPI LAMm6ECj7AH;

	private cSapModel bT6m64gG3qI;

	[CompilerGenerated]
	private string KQ8m6opEUFV = "";

	[CompilerGenerated]
	private int wZfm6ksCK1r;

	internal static object KF3CYp6v9Fweq0X1jOtp;

	public bool IsConnected => bT6m64gG3qI != null;

	public string ModelFileName
	{
		[CompilerGenerated]
		get
		{
			return KQ8m6opEUFV;
		}
		[CompilerGenerated]
		private set
		{
			KQ8m6opEUFV = value;
		}
	}

	public int NumStories
	{
		[CompilerGenerated]
		get
		{
			return wZfm6ksCK1r;
		}
		[CompilerGenerated]
		private set
		{
			wZfm6ksCK1r = value;
		}
	}

	public cSapModel gBEm6WbVh27()
	{
		return bT6m64gG3qI;
	}

	public bool Connect(out string errorMsg)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return MeEm68HabJk(out errorMsg);
	}

	private bool MeEm68HabJk(out string string_1)
	{
		string_1 = "";
		try
		{
			if ((object)Type.GetTypeFromProgID("CSI.ETABS.API.ETABSObject") != null)
			{
				object activeObject = GetActiveObject("CSI.ETABS.API.ETABSObject");
				LAMm6ECj7AH = (cOAPI)activeObject;
				bT6m64gG3qI = LAMm6ECj7AH.SapModel;
				if (bT6m64gG3qI == null)
				{
					string_1 = "Không lấy được SapModel từ ETABS. Hãy mở file .edb trước.";
					return false;
				}
				try
				{
					bT6m64gG3qI.SetPresentUnits(eUnits.kN_m_C);
				}
				catch
				{
				}
				fJZm65dwwMM();
				return true;
			}
			string_1 = "Không tìm thấy ETABS trong Registry. Hãy cài đặt ETABS v18 trở lên.";
			return false;
		}
		catch (Exception ex)
		{
			bT6m64gG3qI = null;
			LAMm6ECj7AH = null;
			string_1 = "Không thể kết nối ETABS. Hãy chắc chắn ETABS đang mở file model.\nChi tiết: " + ex.Message;
			return false;
		}
	}

	private void fJZm65dwwMM()
	{
		try
		{
			string modelFilename = bT6m64gG3qI.GetModelFilename(IncludePath: false);
			ModelFileName = (string.IsNullOrEmpty(modelFilename) ? "(unknown)" : (Path.GetFileName(modelFilename) + ".edb"));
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
			int stories_ = bT6m64gG3qI.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
			NumStories = ((stories_ == 0 && NumberStories > 0) ? NumberStories : 0);
		}
		catch
		{
			ModelFileName = "(unknown)";
			NumStories = 0;
		}
	}

	public List<string> tldm6uA5QUS()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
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
				if (bT6m64gG3qI.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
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

	public List<string> DgAm61De19X()
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				bT6m64gG3qI.FrameObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						string PropName = "";
						string SAuto = "";
						if (bT6m64gG3qI.FrameObj.GetSection(name, ref PropName, ref SAuto) == 0 && !string.IsNullOrEmpty(PropName) && PropName != "None")
						{
							hashSet.Add(PropName);
						}
					}
				}
			}
			catch
			{
			}
			List<string> list = new List<string>(hashSet);
			list.Sort();
			return list;
		}
		return new List<string>();
	}

	public List<string> MNMm67jGSZN()
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				bT6m64gG3qI.AreaObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						string PropName = "";
						if (bT6m64gG3qI.AreaObj.GetProperty(name, ref PropName) == 0 && !string.IsNullOrEmpty(PropName) && PropName != "None")
						{
							hashSet.Add(PropName);
						}
					}
				}
			}
			catch
			{
			}
			List<string> list = new List<string>(hashSet);
			list.Sort();
			return list;
		}
		return new List<string>();
	}

	public List<string> W6Mm6Okm8Pl()
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (IsConnected)
		{
			try
			{
				foreach (string item in DgAm61De19X())
				{
					string MatProp = "";
					try
					{
						if (bT6m64gG3qI.PropFrame.GetMaterial(item, ref MatProp) == 0 && !string.IsNullOrEmpty(MatProp))
						{
							hashSet.Add(MatProp);
						}
					}
					catch
					{
					}
				}
				foreach (string item2 in MNMm67jGSZN())
				{
					string MatProp2 = "";
					double Thickness = 0.0;
					int color = 0;
					string notes = "";
					string GUID = "";
					try
					{
						eSlabType SlabType = eSlabType.Slab;
						eShellType ShellType = eShellType.ShellThin;
						bT6m64gG3qI.PropArea.GetSlab(item2, ref SlabType, ref ShellType, ref MatProp2, ref Thickness, ref color, ref notes, ref GUID);
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(MatProp2))
					{
						try
						{
							eWallPropType WallPropType = eWallPropType.Specified;
							eShellType ShellType2 = eShellType.ShellThin;
							bT6m64gG3qI.PropArea.GetWall(item2, ref WallPropType, ref ShellType2, ref MatProp2, ref Thickness, ref color, ref notes, ref GUID);
						}
						catch
						{
						}
					}
					if (!string.IsNullOrEmpty(MatProp2))
					{
						hashSet.Add(MatProp2);
					}
				}
			}
			catch
			{
			}
			List<string> list = new List<string>(hashSet);
			list.Sort();
			return list;
		}
		return new List<string>();
	}

	public List<(string, string)> FQum6qgqYqS()
	{
		List<(string, string)> list = new List<(string, string)>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				bT6m64gG3qI.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						eLoadPatternType MyType = eLoadPatternType.Dead;
						bT6m64gG3qI.LoadPatterns.GetLoadType(text, ref MyType);
						string item = uxAm6gNUVxw(MyType);
						list.Add((text, item));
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

	private static string uxAm6gNUVxw(eLoadPatternType eLoadPatternType_0)
	{
		return eLoadPatternType_0 switch
		{
			eLoadPatternType.Wind => "Qt", 
			eLoadPatternType.Dead => "G", 
			eLoadPatternType.SuperDead => "G", 
			eLoadPatternType.Live => "Qt", 
			eLoadPatternType.ReduceLive => "Qt", 
			eLoadPatternType.Quake => "A", 
			_ => "G", 
		};
	}

	public void QcNm6a3Gx4Q()
	{
		bT6m64gG3qI = null;
		LAMm6ECj7AH = null;
		ModelFileName = "";
		NumStories = 0;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void JEPm6Kxmg2R([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		try
		{
			JEPm6Kxmg2R(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			throw new Exception("ETABS chua duoc mo. Hay mo ETABS va load file model truoc.");
		}
	}

	internal static bool cI1y1a6vxcckUHMLVBt3()
	{
		return KF3CYp6v9Fweq0X1jOtp == null;
	}
}
