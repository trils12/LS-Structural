#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class MongBangEtabsReader
{
	public class OxNO7obVGTMMgorfcPQV
	{
		[CompilerGenerated]
		private string ADIbVhZWcGx;

		[CompilerGenerated]
		private double YKgbVwZhUU7;

		[CompilerGenerated]
		private double xBEbVQJ4bn7;

		[CompilerGenerated]
		private double g6nbV68MtR8;

		[CompilerGenerated]
		private double YupbVrRXD9X;

		[CompilerGenerated]
		private double fh1bVX17gJL;

		[CompilerGenerated]
		private double oXdbV09Sqx3;

		[CompilerGenerated]
		private double w2TbV2q3vGh;

		[CompilerGenerated]
		private double dmcbVfhbcSc;

		[CompilerGenerated]
		private double lfWbVIIlV8n;

		[CompilerGenerated]
		private double GALbVySRp71;

		[CompilerGenerated]
		private bool LWBbVSRrgva;

		[CompilerGenerated]
		private bool MBhbVWtnnbb;

		private static object Tpm9HxfqusBWi94IwU9L;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return ADIbVhZWcGx;
			}
			[CompilerGenerated]
			set
			{
				ADIbVhZWcGx = value;
			}
		}

		public double E
		{
			[CompilerGenerated]
			get
			{
				return YKgbVwZhUU7;
			}
			[CompilerGenerated]
			set
			{
				YKgbVwZhUU7 = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return xBEbVQJ4bn7;
			}
			[CompilerGenerated]
			set
			{
				xBEbVQJ4bn7 = value;
			}
		}

		public double A
		{
			[CompilerGenerated]
			get
			{
				return g6nbV68MtR8;
			}
			[CompilerGenerated]
			set
			{
				g6nbV68MtR8 = value;
			}
		}

		public double G
		{
			[CompilerGenerated]
			get
			{
				return YupbVrRXD9X;
			}
			[CompilerGenerated]
			set
			{
				YupbVrRXD9X = value;
			}
		}

		public double W
		{
			[CompilerGenerated]
			get
			{
				return fh1bVX17gJL;
			}
			[CompilerGenerated]
			set
			{
				fh1bVX17gJL = value;
			}
		}

		public double Fc
		{
			[CompilerGenerated]
			get
			{
				return oXdbV09Sqx3;
			}
			[CompilerGenerated]
			set
			{
				oXdbV09Sqx3 = value;
			}
		}

		public double Fy
		{
			[CompilerGenerated]
			get
			{
				return w2TbV2q3vGh;
			}
			[CompilerGenerated]
			set
			{
				w2TbV2q3vGh = value;
			}
		}

		public double Fu
		{
			[CompilerGenerated]
			get
			{
				return dmcbVfhbcSc;
			}
			[CompilerGenerated]
			set
			{
				dmcbVfhbcSc = value;
			}
		}

		public double Fye
		{
			[CompilerGenerated]
			get
			{
				return lfWbVIIlV8n;
			}
			[CompilerGenerated]
			set
			{
				lfWbVIIlV8n = value;
			}
		}

		public double Fue
		{
			[CompilerGenerated]
			get
			{
				return GALbVySRp71;
			}
			[CompilerGenerated]
			set
			{
				GALbVySRp71 = value;
			}
		}

		public bool IsConcrete
		{
			[CompilerGenerated]
			get
			{
				return LWBbVSRrgva;
			}
			[CompilerGenerated]
			set
			{
				LWBbVSRrgva = value;
			}
		}

		public bool IsRebar
		{
			[CompilerGenerated]
			get
			{
				return MBhbVWtnnbb;
			}
			[CompilerGenerated]
			set
			{
				MBhbVWtnnbb = value;
			}
		}

		internal static bool stn3Jifq18JAV0OsTo8d()
		{
			return Tpm9HxfqusBWi94IwU9L == null;
		}
	}

	private cSapModel xrsxnLFdRJf;

	private cOAPI JUlxnCda5Fs;

	private static Dictionary<string, OxNO7obVGTMMgorfcPQV> bvRxnismY4g;

	internal static object Aod6s36Lx4bmlKLTHAjE;

	public cSapModel SapModel => xrsxnLFdRJf;

	public bool IsConnected => xrsxnLFdRJf != null;

	public bool Connect(string softwareType = "ETABS", int? targetPid = null)
	{
		try
		{
			object obj = null;
			if (targetPid.HasValue)
			{
				try
				{
					Helper obj2 = new Helper();
					MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						string text = ((!(softwareType == "SAFE")) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject");
						obj = method.Invoke(obj2, new object[2] { text, targetPid.Value });
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				obj = GetActiveObject((!(softwareType == "SAFE")) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject");
			}
			if (obj == null)
			{
				return false;
			}
			JUlxnCda5Fs = (cOAPI)obj;
			xrsxnLFdRJf = JUlxnCda5Fs.SapModel;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void D80xV4XN4b4()
	{
		if (JUlxnCda5Fs != null)
		{
			if (Marshal.IsComObject(JUlxnCda5Fs))
			{
				Marshal.ReleaseComObject(JUlxnCda5Fs);
			}
			JUlxnCda5Fs = null;
			xrsxnLFdRJf = null;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void P49xVoMOpFU([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		try
		{
			P49xVoMOpFU(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	public List<string> qlaxVkRcsEv()
	{
		List<string> list = new List<string>();
		if (xrsxnLFdRJf != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (xrsxnLFdRJf.RespCombo.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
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

	public List<dynamic> jAoxVA73xvZ(string string_0)
	{
		List<object> list = new List<object>();
		if (xrsxnLFdRJf == null || string.IsNullOrEmpty(string_0))
		{
			return list;
		}
		try
		{
			xrsxnLFdRJf.SetPresentUnits(eUnits.kN_m_C);
			xrsxnLFdRJf.Results.Setup.DeselectAllCasesAndCombosForOutput();
			xrsxnLFdRJf.Results.Setup.SetComboSelectedForOutput(string_0);
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PointObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null)
			{
				return list;
			}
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
			xrsxnLFdRJf.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
			List<object> list2 = new List<object>();
			string[] array = MyName;
			foreach (string name in array)
			{
				bool[] Value = null;
				int restraint = xrsxnLFdRJf.PointObj.GetRestraint(name, ref Value);
				bool flag = false;
				if (restraint == 0 && Value != null)
				{
					for (int j = 0; j < Value.Length; j++)
					{
						if (Value[j])
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					xrsxnLFdRJf.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z);
					list2.Add(new
					{
						Name = name,
						X = X,
						Y = Y,
						Z = Z
					});
				}
			}
			int NumberResults = 0;
			string[] Obj = null;
			string[] Elm = null;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] F = null;
			double[] F2 = null;
			double[] F3 = null;
			double[] M = null;
			double[] M2 = null;
			double[] M3 = null;
			foreach (dynamic item in list2)
			{
				string name2 = item.Name;
				if (xrsxnLFdRJf.Results.JointReact(name2, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref Elm, ref LoadCase, ref StepType, ref StepNum, ref F, ref F2, ref F3, ref M, ref M2, ref M3) != 0 || NumberResults <= 0 || F3 == null || F3.Length == 0)
				{
					continue;
				}
				double num = 0.0;
				for (int k = 0; k < NumberResults; k++)
				{
					if (LoadCase[k] == string_0 && Math.Abs(F3[k]) > Math.Abs(num))
					{
						num = F3[k];
					}
				}
				list.Add(new
				{
					Name = name2,
					X = (object)item.X,
					Y = (object)item.Y,
					P = num
				});
			}
		}
		catch
		{
		}
		return list;
	}

	public string qpOxVF7f9mc()
	{
		if (xrsxnLFdRJf != null)
		{
			return xrsxnLFdRJf.GetModelFilename(IncludePath: false);
		}
		return "";
	}

	public List<string> UNgxVYxfdad()
	{
		List<string> list = new List<string>();
		if (xrsxnLFdRJf != null)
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
			if (xrsxnLFdRJf.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null)
			{
				list.Add("Base");
				string[] array = StoryNames;
				foreach (string item in array)
				{
					list.Add(item);
				}
			}
			return list;
		}
		return list;
	}

	public List<string> FgIxVdxRGKq()
	{
		List<string> list = new List<string>();
		if (xrsxnLFdRJf != null)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (xrsxnLFdRJf.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						list.Add(text);
						try
						{
							eMatType MatType = eMatType.Steel;
							int Color = 0;
							string Notes = "";
							string GUID = "";
							xrsxnLFdRJf.PropMaterial.GetMaterial(text, ref MatType, ref Color, ref Notes, ref GUID);
							OxNO7obVGTMMgorfcPQV oxNO7obVGTMMgorfcPQV = new OxNO7obVGTMMgorfcPQV
							{
								Name = text,
								IsConcrete = (MatType == eMatType.Concrete),
								IsRebar = (MatType == eMatType.Rebar)
							};
							double E = 0.0;
							double U = 0.0;
							double A = 0.0;
							double G = 0.0;
							xrsxnLFdRJf.PropMaterial.GetMPIsotropic(text, ref E, ref U, ref A, ref G);
							oxNO7obVGTMMgorfcPQV.E = E;
							oxNO7obVGTMMgorfcPQV.U = U;
							oxNO7obVGTMMgorfcPQV.A = A;
							oxNO7obVGTMMgorfcPQV.G = G;
							double W = 0.0;
							double M = 0.0;
							xrsxnLFdRJf.PropMaterial.GetWeightAndMass(text, ref W, ref M);
							oxNO7obVGTMMgorfcPQV.W = W;
							if (!oxNO7obVGTMMgorfcPQV.IsConcrete)
							{
								if (oxNO7obVGTMMgorfcPQV.IsRebar)
								{
									double Fy = 0.0;
									double Fu = 0.0;
									double EFy = 0.0;
									double EFu = 0.0;
									int SSType = 0;
									int SSHysType = 0;
									double StrainAtHardening = 0.0;
									double StrainUltimate = 0.0;
									bool UseCaltransSSDefaults = false;
									xrsxnLFdRJf.PropMaterial.GetORebar(text, ref Fy, ref Fu, ref EFy, ref EFu, ref SSType, ref SSHysType, ref StrainAtHardening, ref StrainUltimate, ref UseCaltransSSDefaults);
									oxNO7obVGTMMgorfcPQV.Fy = Fy;
									oxNO7obVGTMMgorfcPQV.Fu = Fu;
									oxNO7obVGTMMgorfcPQV.Fye = EFy;
									oxNO7obVGTMMgorfcPQV.Fue = EFu;
								}
							}
							else
							{
								double Fc = 0.0;
								bool IsLightweight = false;
								double FcsFactor = 0.0;
								int SSType2 = 0;
								int SSHysType2 = 0;
								double StrainAtFc = 0.0;
								double StrainUltimate2 = 0.0;
								double FinalSlope = 0.0;
								double FrictionAngle = 0.0;
								double DilatationalAngle = 0.0;
								xrsxnLFdRJf.PropMaterial.GetOConcrete_1(text, ref Fc, ref IsLightweight, ref FcsFactor, ref SSType2, ref SSHysType2, ref StrainAtFc, ref StrainUltimate2, ref FinalSlope, ref FrictionAngle, ref DilatationalAngle);
								oxNO7obVGTMMgorfcPQV.Fc = Fc;
							}
							bvRxnismY4g[text] = oxNO7obVGTMMgorfcPQV;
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

	public void QqBxVpiupxg(string string_0)
	{
		if (xrsxnLFdRJf == null || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if ((MyName == null || !Enumerable.Contains(MyName, string_0)) && bvRxnismY4g.TryGetValue(string_0, out var value) && value.IsConcrete)
			{
				xrsxnLFdRJf.PropMaterial.SetMaterial(value.Name, eMatType.Concrete);
				xrsxnLFdRJf.PropMaterial.SetMPIsotropic(value.Name, value.E, value.U, value.A, value.G);
				xrsxnLFdRJf.PropMaterial.SetWeightAndMass(value.Name, 1, value.W);
				xrsxnLFdRJf.PropMaterial.SetOConcrete_1(value.Name, value.Fc, IsLightweight: false, 0.0, 0, 0, 0.0, 0.0, 0.0);
			}
		}
		catch
		{
		}
	}

	public void nmixVtg6v45()
	{
		if (xrsxnLFdRJf == null)
		{
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			HashSet<string> hashSet = new HashSet<string>(MyName ?? new string[0]);
			foreach (KeyValuePair<string, OxNO7obVGTMMgorfcPQV> item in bvRxnismY4g)
			{
				OxNO7obVGTMMgorfcPQV value = item.Value;
				if (hashSet.Contains(value.Name))
				{
					continue;
				}
				if (!value.IsConcrete)
				{
					if (value.IsRebar)
					{
						xrsxnLFdRJf.PropMaterial.SetMaterial(value.Name, eMatType.Rebar);
						xrsxnLFdRJf.PropMaterial.SetMPIsotropic(value.Name, value.E, value.U, value.A, value.G);
						xrsxnLFdRJf.PropMaterial.SetWeightAndMass(value.Name, 1, value.W);
						xrsxnLFdRJf.PropMaterial.SetORebar(value.Name, value.Fy, value.Fu, value.Fye, value.Fue, 0, 0, 0.0, 0.0, UseCaltransSSDefaults: false);
					}
				}
				else
				{
					xrsxnLFdRJf.PropMaterial.SetMaterial(value.Name, eMatType.Concrete);
					xrsxnLFdRJf.PropMaterial.SetMPIsotropic(value.Name, value.E, value.U, value.A, value.G);
					xrsxnLFdRJf.PropMaterial.SetWeightAndMass(value.Name, 1, value.W);
					xrsxnLFdRJf.PropMaterial.SetOConcrete_1(value.Name, value.Fc, IsLightweight: false, 0.0, 0, 0, 0.0, 0.0, 0.0);
				}
			}
		}
		catch
		{
		}
	}

	public void C3sxVzq0OH8(string string_0, out List<dynamic> gridX, out List<dynamic> gridY, out List<dynamic> columns, out List<dynamic> beams, out List<dynamic> slabs, out List<dynamic> refColumns)
	{
		gridX = new List<object>();
		gridY = new List<object>();
		columns = new List<object>();
		beams = new List<object>();
		slabs = new List<object>();
		refColumns = new List<object>();
		if (xrsxnLFdRJf == null)
		{
			return;
		}
		try
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(xrsxnLFdRJf);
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
			string text = PlBxnVOAxEN(string_0);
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
				if (!string.IsNullOrEmpty(text) && item.Story == text)
				{
					refColumns.Add(new
					{
						Name = ((!string.IsNullOrEmpty(item.Label)) ? item.Label : item.Name),
						X = item.CenterX,
						Y = item.CenterY,
						Width = item.Width,
						Height = item.Depth,
						Angle = item.Rotation,
						Story = item.Story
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

	private string PlBxnVOAxEN(string string_0)
	{
		List<string> list = UNgxVYxfdad();
		int num = 0;
		while (true)
		{
			if (num < list.Count - 1)
			{
				if (list[num] == string_0)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return list[num + 1];
	}

	private string LqtxnnIL1Np(string string_0, double double_0)
	{
		string text = $"MB_{double_0:F0}";
		double thickness = double_0 / 1000.0;
		QqBxVpiupxg(string_0);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PropArea.GetNameList(ref NumberNames, ref MyName);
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
			if (xrsxnLFdRJf.PropArea.SetSlab(text, eSlabType.Slab, eShellType.ShellThick, string_0, thickness) != 0)
			{
				return "Default";
			}
			return text;
		}
		catch
		{
			return "Default";
		}
	}

	public int jtZxnscYxEl(string string_0, List<StripFootingOnCanvas> list_0, double double_0, string string_1, double double_1 = 0.0, double double_2 = 300.0, double double_3 = 600.0, double double_4 = 0.0)
	{
		if (xrsxnLFdRJf != null)
		{
			eUnits presentUnits = eUnits.kN_m_C;
			try
			{
				presentUnits = xrsxnLFdRJf.GetPresentUnits();
			}
			catch
			{
			}
			int num = 0;
			try
			{
				xrsxnLFdRJf.SetPresentUnits(eUnits.kN_m_C);
				nmixVtg6v45();
				string propName = LqtxnnIL1Np(string_1, double_0);
				string propName2 = B8GxnHSxs1d(string_1, double_2, double_3);
				double num2 = 0.0;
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
				xrsxnLFdRJf.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				if (!(string_0 == "Base"))
				{
					if (StoryNames != null && StoryElevations != null)
					{
						for (int i = 0; i < StoryNames.Length; i++)
						{
							if (StoryNames[i] == string_0)
							{
								num2 = StoryElevations[i];
								break;
							}
						}
					}
				}
				else
				{
					num2 = BaseElevation;
				}
				num2 += double_4 / 1000.0;
				string PDnbV51u9CY = "";
				if (!(double_1 <= 0.0))
				{
					PDnbV51u9CY = $"ASpr_Ks{double_1:F0}";
					try
					{
						int NumberNames = 0;
						string[] MyName = null;
						xrsxnLFdRJf.PropAreaSpring.GetNameList(ref NumberNames, ref MyName);
						if (MyName == null || !MyName.Any((string n) => n == PDnbV51u9CY))
						{
							xrsxnLFdRJf.PropAreaSpring.SetAreaSpringProp(PDnbV51u9CY, double_1 / 10.0, double_1 / 10.0, double_1, 0, 0);
						}
					}
					catch
					{
						PDnbV51u9CY = "";
					}
				}
				foreach (StripFootingOnCanvas item in list_0)
				{
					foreach (List<StripCoordinate> slabProfile in item.SlabProfiles)
					{
						if (slabProfile != null && slabProfile.Count > 2)
						{
							int count = slabProfile.Count;
							double[] X = new double[count];
							double[] Y = new double[count];
							double[] Z = new double[count];
							for (int num3 = 0; num3 < count; num3++)
							{
								X[num3] = slabProfile[num3].X;
								Y[num3] = slabProfile[num3].Y;
								Z[num3] = num2;
							}
							string Name = "";
							if (xrsxnLFdRJf.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name, propName) == 0 && double_1 > 0.0 && !string.IsNullOrEmpty(PDnbV51u9CY))
							{
								xrsxnLFdRJf.AreaObj.SetSpringAssignment(Name, PDnbV51u9CY);
							}
						}
					}
					if (item.FrameLine != null && item.FrameLine.Count >= 2)
					{
						string Name2 = "";
						if (xrsxnLFdRJf.FrameObj.AddByCoord(item.FrameLine[0].X, item.FrameLine[0].Y, num2, item.FrameLine[1].X, item.FrameLine[1].Y, num2, ref Name2, propName2) == 0)
						{
							num++;
						}
					}
				}
			}
			finally
			{
				try
				{
					xrsxnLFdRJf.SetPresentUnits(presentUnits);
				}
				catch
				{
				}
			}
			xrsxnLFdRJf.View.RefreshView(0, Zoom: false);
			return num;
		}
		throw new Exception("Khong co ket noi ETABS.");
	}

	private string B8GxnHSxs1d(string string_0, double double_0, double double_1)
	{
		string text = $"GM_{double_0:F0}x{double_1:F0}";
		double t = double_0 / 1000.0;
		double t2 = double_1 / 1000.0;
		QqBxVpiupxg(string_0);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PropFrame.GetNameList(ref NumberNames, ref MyName);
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
			xrsxnLFdRJf.PropFrame.SetRectangle(text, string_0, t2, t);
			OxNO7obVGTMMgorfcPQV? oxNO7obVGTMMgorfcPQV = bvRxnismY4g.Values.FirstOrDefault((OxNO7obVGTMMgorfcPQV m) => m.IsRebar);
			object obj;
			if (oxNO7obVGTMMgorfcPQV != null)
			{
				obj = oxNO7obVGTMMgorfcPQV.Name;
				if (obj != null)
				{
					goto IL_00ec;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Rebar_Foundation";
			goto IL_00ec;
			IL_00ec:
			string text2 = (string)obj;
			if (text2 == "Rebar_Foundation")
			{
				xrsxnLFdRJf.PropMaterial.SetMaterial(text2, eMatType.Rebar);
			}
			xrsxnLFdRJf.PropFrame.SetRebarBeam(text, text2, text2, 0.05, 0.05, 0.0, 0.0, 0.0, 0.0);
			return text;
		}
		catch
		{
			return "Default";
		}
	}

	public int mABxnUUjH5p()
	{
		if (xrsxnLFdRJf != null)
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
			xrsxnLFdRJf.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
			int NumberNames = 0;
			string[] MyName = null;
			xrsxnLFdRJf.PointObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null)
			{
				return 0;
			}
			int num = 0;
			double num2 = 0.01;
			string[] array = MyName;
			foreach (string name in array)
			{
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				xrsxnLFdRJf.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z);
				if (Math.Abs(Z - BaseElevation) < num2)
				{
					bool[] Value = new bool[6];
					if (xrsxnLFdRJf.PointObj.SetRestraint(name, ref Value) == 0)
					{
						num++;
					}
				}
			}
			xrsxnLFdRJf.View.RefreshView(0, Zoom: false);
			return num;
		}
		return 0;
	}

	static MongBangEtabsReader()
	{
		bvRxnismY4g = new Dictionary<string, OxNO7obVGTMMgorfcPQV>();
	}

	internal static bool zjkaeo6LmHUwUXVSy5os()
	{
		return Aod6s36Lx4bmlKLTHAjE == null;
	}
}
