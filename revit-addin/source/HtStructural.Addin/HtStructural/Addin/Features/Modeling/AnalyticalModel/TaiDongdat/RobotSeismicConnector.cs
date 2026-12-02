using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal class RobotSeismicConnector : ISeismicSoftwareConnector
{
	private readonly RobotAnalysisConnector CPKxM72QcGq;

	private object u30xMOCT2PB;

	private bool aRfxMqJPIqr;

	internal static object fbjhOM6iT8eE3mHZosf6;

	public bool IsConnected
	{
		get
		{
			if (!aRfxMqJPIqr)
			{
				return false;
			}
			return CPKxM72QcGq.IsConnected;
		}
	}

	public RobotSeismicConnector()
	{
		CPKxM72QcGq = new RobotAnalysisConnector();
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (typeFromProgID != null)
			{
				u30xMOCT2PB = Activator.CreateInstance(typeFromProgID);
				object obj = c35xMupbk0b(u30xMOCT2PB, "Project");
				object obj2 = ((obj != null) ? c35xMupbk0b(obj, "IsActive") : null);
				aRfxMqJPIqr = obj2 != null && Convert.ToInt32(obj2) != 0;
			}
		}
		catch
		{
			aRfxMqJPIqr = false;
		}
	}

	private object c35xMupbk0b(object object_2, string string_0, params object[] args)
	{
		object obj = object_2;
		string[] array = string_0.Split('.');
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				if (obj == null)
				{
					break;
				}
				bool flag = num == array.Length - 1;
				obj = obj.GetType().InvokeMember(array[num], (flag && args.Length != 0) ? BindingFlags.InvokeMethod : (BindingFlags.InvokeMethod | BindingFlags.GetProperty), null, obj, (flag && args.Length != 0) ? args : null);
				num++;
				continue;
			}
			return obj;
		}
		return null;
	}

	public string CrthhRp9b5u()
	{
		return CPKxM72QcGq.CrthhRp9b5u();
	}

	public List<SeismicStoryItem> TOyhhJZZlB8()
	{
		return (from s in CPKxM72QcGq.TOyhhJZZlB8()
			select new SeismicStoryItem
			{
				StoryName = s.StoryName,
				Elevation = s.Elevation,
				StoryHeight = s.StoryHeight,
				Lx = s.Bx,
				Ly = s.By,
				IsIncluded = true
			} into s
			orderby s.Elevation
			select s).ToList();
	}

	public List<ModalModeItem> ELrhhbZ2d4B()
	{
		return CPKxM72QcGq.ELrhhbZ2d4B();
	}

	public Dictionary<(string, int), (double, double)> M4VhhvhHJHk()
	{
		return new Dictionary<(string, int), (double, double)>();
	}

	public (double, double) L25hhBy9eu3(string string_0)
	{
		return CPKxM72QcGq.L25hhBy9eu3(string_0);
	}

	public List<(string, string, double, double)> IN5hhGSLrEm()
	{
		return CPKxM72QcGq.IN5hhGSLrEm();
	}

	public List<(string, int)> I1Rhhho3W6F()
	{
		return CPKxM72QcGq.I1Rhhho3W6F();
	}

	public List<string> lZMhhwv819Y()
	{
		return new List<string>();
	}

	public bool VtLhhQ1sZwT()
	{
		return true;
	}

	public bool qnghh68d05Q()
	{
		return false;
	}

	public bool UhLhhrJjvI0()
	{
		return true;
	}

	public Dictionary<string, double> jBXhhD50ChS()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (IsConnected)
		{
			try
			{
				object object_ = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Storeys");
				int num = Convert.ToInt32(c35xMupbk0b(object_, "Count"));
				object object_2 = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Cases.GetAll");
				int num2 = Convert.ToInt32(c35xMupbk0b(object_2, "Count"));
				object obj = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Results.Storeys");
				if (obj == null)
				{
					return dictionary;
				}
				for (int i = 1; i <= num; i++)
				{
					object object_3 = c35xMupbk0b(object_, "Get", i);
					string key = (string)c35xMupbk0b(object_3, "Name");
					for (int j = 1; j <= num2; j++)
					{
						try
						{
							object object_4 = c35xMupbk0b(object_2, "Get", j);
							int num3 = Convert.ToInt32(c35xMupbk0b(object_4, "Number"));
							object obj2 = c35xMupbk0b(obj, "Values", i, num3);
							if (obj2 != null)
							{
								double num4 = Convert.ToDouble(c35xMupbk0b(obj2, "Mass"));
								if (!(num4 <= 0.0))
								{
									dictionary[key] = Math.Round(num4 / 1000.0, 3);
									break;
								}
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
			return dictionary;
		}
		return dictionary;
	}

	public (bool, string) DirhhXGXGYc(string string_0)
	{
		if (IsConnected)
		{
			try
			{
				object object_ = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Cases");
				object object_2 = c35xMupbk0b(object_, "GetAll");
				int num = Convert.ToInt32(c35xMupbk0b(object_2, "Count"));
				for (int i = 1; i <= num; i++)
				{
					object object_3 = c35xMupbk0b(object_2, "Get", i);
					if (string.Equals((string)c35xMupbk0b(object_3, "Name"), string_0, StringComparison.OrdinalIgnoreCase))
					{
						return (true, "Case '" + string_0 + "' da ton tai.");
					}
				}
				int num2 = Convert.ToInt32(c35xMupbk0b(object_, "FreeNumber"));
				c35xMupbk0b(object_, "CreateSimple", num2, string_0, 6, 0);
				return (true, $"Da tao Case #{num2} '{string_0}' (Seismic, static linear).");
			}
			catch (Exception ex)
			{
				return (false, ex.Message);
			}
		}
		return (false, "Khong ket noi duoc Robot.");
	}

	public (bool, string) GIfhh0JRCm9(string string_0, List<StoryLateralLoad> list_0)
	{
		if (IsConnected)
		{
			try
			{
				object object_ = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Cases.GetAll");
				int num = Convert.ToInt32(c35xMupbk0b(object_, "Count"));
				object obj = null;
				for (int i = 1; i <= num; i++)
				{
					object obj2 = c35xMupbk0b(object_, "Get", i);
					if (string.Equals((string)c35xMupbk0b(obj2, "Name"), string_0, StringComparison.OrdinalIgnoreCase))
					{
						obj = obj2;
						break;
					}
				}
				if (obj != null)
				{
					object object_2 = c35xMupbk0b(obj, "Records");
					object object_3 = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Storeys");
					int num2 = Convert.ToInt32(c35xMupbk0b(object_3, "Count"));
					StringBuilder stringBuilder = new StringBuilder();
					int num3 = 0;
					foreach (StoryLateralLoad item in list_0)
					{
						try
						{
							double double_ = 0.0;
							bool flag = false;
							for (int j = 1; j <= num2; j++)
							{
								object object_4 = c35xMupbk0b(object_3, "Get", j);
								if (string.Equals((string)c35xMupbk0b(object_4, "Name"), item.Story, StringComparison.OrdinalIgnoreCase))
								{
									double_ = Convert.ToDouble(c35xMupbk0b(object_4, "Level")) + Convert.ToDouble(c35xMupbk0b(object_4, "Height"));
									flag = true;
									break;
								}
							}
							if (flag)
							{
								int num4 = ynYxM10LjA0(item.X, item.Y, double_);
								if (num4 > 0)
								{
									object object_5 = c35xMupbk0b(object_2, "Create", 0);
									c35xMupbk0b(object_5, "SetValue", (short)0, item.Fx * 1000.0);
									c35xMupbk0b(object_5, "SetValue", (short)1, item.Fy * 1000.0);
									c35xMupbk0b(object_5, "SetValue", (short)5, item.Mz * 1000.0);
									object object_6 = c35xMupbk0b(object_5, "Objects");
									c35xMupbk0b(object_6, "FromText", num4.ToString());
									num3++;
								}
								else
								{
									StringBuilder stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder3 = stringBuilder2;
									StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
									handler.AppendFormatted(item.Story);
									handler.AppendLiteral(": khong tao duoc node tam.");
									stringBuilder3.AppendLine(ref handler);
								}
							}
							else
							{
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder4 = stringBuilder2;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
								handler.AppendFormatted(item.Story);
								handler.AppendLiteral(": khong tim thay Storey.");
								stringBuilder4.AppendLine(ref handler);
							}
						}
						catch (Exception ex)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder5 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
							handler.AppendFormatted(item.Story);
							handler.AppendLiteral(": ");
							handler.AppendFormatted(ex.Message);
							stringBuilder5.AppendLine(ref handler);
						}
					}
					return (num3 > 0, $"Da gan {num3}/{list_0.Count} node.\n" + stringBuilder);
				}
				return (false, "Khong tim thay Case '" + string_0 + "'.");
			}
			catch (Exception ex2)
			{
				return (false, "Loi gan tai Robot: " + ex2.Message);
			}
		}
		return (false, "Khong ket noi duoc Robot.");
	}

	private int ynYxM10LjA0(double double_0, double double_1, double double_2)
	{
		try
		{
			object object_ = c35xMupbk0b(u30xMOCT2PB, "Project.Structure.Nodes");
			int num = Convert.ToInt32(c35xMupbk0b(object_, "FindXYZ", double_0, double_1, double_2));
			if (num <= 0)
			{
				int num2 = Convert.ToInt32(c35xMupbk0b(object_, "FreeNumber"));
				c35xMupbk0b(object_, "Create", num2, double_0, double_1, double_2);
				return num2;
			}
			return num;
		}
		catch
		{
			return -1;
		}
	}

	public (bool, string) ERFhh2ohPff(ResponseSpectrumCaseDefinition responseSpectrumCaseDefinition_0)
	{
		if (responseSpectrumCaseDefinition_0?.Points == null || responseSpectrumCaseDefinition_0.Points.Count < 2)
		{
			return (false, "Chua co du lieu pho.");
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT_Structural", "Configs");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "Spectrum_" + responseSpectrumCaseDefinition_0.YrdxMJJ9nrT + ".txt");
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SpectrumPoint point in responseSpectrumCaseDefinition_0.Points)
			{
				double num = ((!responseSpectrumCaseDefinition_0.UseDesignSpectrum) ? point.Se : point.Sd);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
				handler.AppendFormatted(point.T.ToString("0.0000", CultureInfo.InvariantCulture));
				handler.AppendLiteral("\t");
				handler.AppendFormatted(num.ToString("0.0000", CultureInfo.InvariantCulture));
				stringBuilder2.AppendLine(ref handler);
			}
			File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return (true, $"Da xuat pho ({responseSpectrumCaseDefinition_0.Points.Count} diem, T[s] - a[m/s2]) ra:\n{text2}\n\n" + "Trong Robot: Analysis > Analysis Types > New > Spectral > Spectrum definition > Points > Open file, " + $"sau do gan phuong {((responseSpectrumCaseDefinition_0.Direction != 2) ? "X" : "Y")}, lech tam {responseSpectrumCaseDefinition_0.Vq3xMDnVTwl:P0}, do can {responseSpectrumCaseDefinition_0.x03xMbjYYrH:P0}.");
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public void Close()
	{
		CPKxM72QcGq.Close();
	}

	internal static bool sbVMwH6i3m5e7kLythiF()
	{
		return fbjhOM6iT8eE3mHZosf6 == null;
	}
}
