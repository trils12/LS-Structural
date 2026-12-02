using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnSafeConnector
{
	private cOAPI YqDCVcEnNZ4;

	private cSapModel UnXCVTKIU4W;

	[CompilerGenerated]
	private string qNeCV3inoc5 = "";

	[CompilerGenerated]
	private int gcwCVZ6SfMa;

	internal static object Y8kEM1wglFEuL19LMXNt;

	public bool IsConnected => UnXCVTKIU4W != null;

	public string ModelFileName
	{
		[CompilerGenerated]
		get
		{
			return qNeCV3inoc5;
		}
		[CompilerGenerated]
		private set
		{
			qNeCV3inoc5 = value;
		}
	}

	public int NumStories
	{
		[CompilerGenerated]
		get
		{
			return gcwCVZ6SfMa;
		}
		[CompilerGenerated]
		private set
		{
			gcwCVZ6SfMa = value;
		}
	}

	public cSapModel YYICVejvvY6()
	{
		return UnXCVTKIU4W;
	}

	public bool Connect(out string errorMsg)
	{
		errorMsg = "";
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if ((object)Type.GetTypeFromProgID("CSI.SAFE.API.ETABSObject") != null)
			{
				object activeObject = GetActiveObject("CSI.SAFE.API.ETABSObject");
				YqDCVcEnNZ4 = (cOAPI)activeObject;
				UnXCVTKIU4W = YqDCVcEnNZ4.SapModel;
				if (UnXCVTKIU4W != null)
				{
					bTUCVlgKPH3();
					return true;
				}
				errorMsg = "Khong lay duoc SapModel tu SAFE. Hay mo file model .fdb truoc.";
				return false;
			}
			errorMsg = "Khong tim thay SAFE trong Registry. Yeu cau SAFE v20 tro len.";
			return false;
		}
		catch (Exception ex)
		{
			UnXCVTKIU4W = null;
			YqDCVcEnNZ4 = null;
			errorMsg = "Khong the ket noi voi SAFE. Chi tiet: " + ex.Message;
			return false;
		}
	}

	private void bTUCVlgKPH3()
	{
		try
		{
			string modelFilename = UnXCVTKIU4W.GetModelFilename(IncludePath: false);
			ModelFileName = (string.IsNullOrEmpty(modelFilename) ? "(unknown)" : Path.GetFileName(modelFilename));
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
			int stories_ = UnXCVTKIU4W.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
			NumStories = ((stories_ == 0 && NumberStories > 0) ? NumberStories : 0);
		}
		catch
		{
			ModelFileName = "(unknown)";
			NumStories = 0;
		}
	}

	public List<string> Tf6CVMyMxwc()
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
				if (UnXCVTKIU4W.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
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

	public List<(string, string)> QBYCV981I59()
	{
		List<(string, string)> list = new List<(string, string)>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				UnXCVTKIU4W.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						eLoadPatternType MyType = eLoadPatternType.Dead;
						UnXCVTKIU4W.LoadPatterns.GetLoadType(text, ref MyType);
						string item = MyType.ToString();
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

	public List<string> UkICVxA9Qbg()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				UnXCVTKIU4W.PropMaterial.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> PV8CVmjrnIN()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				UnXCVTKIU4W.PropFrame.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> QqGCVj2LAcR()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				UnXCVTKIU4W.PropArea.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					list.AddRange(MyName);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void wAICVNFvroU([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		wAICVNFvroU(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	internal static bool ENgxuZwgM91AvoPXkicc()
	{
		return Y8kEM1wglFEuL19LMXNt == null;
	}
}
