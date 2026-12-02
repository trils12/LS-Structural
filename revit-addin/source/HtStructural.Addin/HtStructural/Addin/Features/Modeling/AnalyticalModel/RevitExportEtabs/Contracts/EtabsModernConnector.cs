using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsModernConnector : IEtabsSessionProvider, IEtabsSession, IDisposable, IEtabsModelWriter
{
	private readonly DedicatedStaDispatcher AEZjv6SHVO1;

	private readonly EtabsProcessWatchdog r27jvrRM0Pk;

	private cOAPI nWujvXJesUA;

	private cSapModel YmMjv0xV2F0;

	private int? SFijv2nEqUd;

	private string xeMjvfosBxW = string.Empty;

	private EtabsConnectionState CTXjvIJbF4u;

	private EtabsApiCapabilities eA8jvyQKDSI = EtabsApiCapabilities.jNAjBT7754R();

	private bool XQijvSDLxId;

	internal static object mNihHV6Irv8f04kQEw9o;

	public bool IsConnected
	{
		get
		{
			if (CTXjvIJbF4u != EtabsConnectionState.Connected)
			{
				return false;
			}
			return YmMjv0xV2F0 != null;
		}
	}

	public int? ProcessId => SFijv2nEqUd;

	public string ModelPath => xeMjvfosBxW;

	public EtabsConnectionState State => CTXjvIJbF4u;

	public EtabsApiCapabilities Capabilities => eA8jvyQKDSI;

	public EtabsModernConnector()
	{
		AEZjv6SHVO1 = new DedicatedStaDispatcher("EtabsModernStaThread");
		r27jvrRM0Pk = new EtabsProcessWatchdog();
		r27jvrRM0Pk.OnConnectionLost += pc9jvbVbiqf;
	}

	private void pc9jvbVbiqf(int int_0)
	{
		CTXjvIJbF4u = EtabsConnectionState.ConnectionLost;
		EtabsModelExporter.Log($"[EtabsModernAdapter] Phat hien mat ket noi voi ETABS (PID {int_0})");
	}

	public Task<IReadOnlyList<EtabsProcessInfo>> IDvhhoO8TUY(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		return Task.Run((Func<IReadOnlyList<EtabsProcessInfo>>)(() =>
		{
			List<EtabsProcessInfo> list = new List<EtabsProcessInfo>();
			try
			{
				Process[] processesByName = Process.GetProcessesByName("ETABS");
				foreach (Process process in processesByName)
				{
					try
					{
						int id = process.Id;
						string mainWindowTitle = process.MainWindowTitle;
						string exePath = "";
						try
						{
							ProcessModule? mainModule = process.MainModule;
							object obj;
							if (mainModule != null)
							{
								obj = mainModule.FileName;
								if (obj != null)
								{
									goto IL_0053;
								}
							}
							else
							{
								obj = null;
							}
							obj = "";
							goto IL_0053;
							IL_0053:
							exePath = (string)obj;
						}
						catch
						{
						}
						string modelPath = "";
						Version version = new Version(22, 0);
						if (!string.IsNullOrWhiteSpace(mainWindowTitle))
						{
							int num = mainWindowTitle.IndexOf('[');
							int num2 = mainWindowTitle.LastIndexOf(']');
							if (num >= 0 && num2 > num)
							{
								modelPath = mainWindowTitle.Substring(num + 1, num2 - num - 1).Trim();
							}
							if (!mainWindowTitle.Contains("23"))
							{
								if (!mainWindowTitle.Contains("22"))
								{
									if (!mainWindowTitle.Contains("21"))
									{
										if (!mainWindowTitle.Contains("20"))
										{
											if (!mainWindowTitle.Contains("19"))
											{
												if (mainWindowTitle.Contains("18"))
												{
													version = new Version(18, 0);
												}
											}
											else
											{
												version = new Version(19, 0);
											}
										}
										else
										{
											version = new Version(20, 0);
										}
									}
									else
									{
										version = new Version(21, 0);
									}
								}
								else
								{
									version = new Version(22, 0);
								}
							}
							else
							{
								version = new Version(23, 0);
							}
						}
						list.Add(new EtabsProcessInfo
						{
							ProcessId = id,
							ProcessName = process.ProcessName,
							ExePath = exePath,
							Version = version,
							ModelPath = modelPath,
							IsResponsive = process.Responding
						});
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
		}), cancellationToken_0);
	}

	public Task<IReadOnlyList<EtabsInstallationInfo>> rJyhhkEg6lM(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		return Task.Run((Func<IReadOnlyList<EtabsInstallationInfo>>)(() =>
		{
			List<EtabsInstallationInfo> list = new List<EtabsInstallationInfo>();
			var array = new[]
			{
				new
				{
					Ver = new Version(23, 0),
					Name = "ETABS v23",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 23\\ETABS.exe"
				},
				new
				{
					Ver = new Version(22, 0),
					Name = "ETABS v22",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 22\\ETABS.exe"
				},
				new
				{
					Ver = new Version(21, 0),
					Name = "ETABS v21",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 21\\ETABS.exe"
				},
				new
				{
					Ver = new Version(20, 0),
					Name = "ETABS v20",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 20\\ETABS.exe"
				},
				new
				{
					Ver = new Version(19, 0),
					Name = "ETABS v19",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 19\\ETABS.exe"
				},
				new
				{
					Ver = new Version(18, 0),
					Name = "ETABS v18",
					Path = "C:\\Program Files\\Computers and Structures\\ETABS 18\\ETABS.exe"
				},
				new
				{
					Ver = new Version(22, 0),
					Name = "ETABS v22 (D:)",
					Path = "D:\\Program Files\\Computers and Structures\\ETABS 22\\ETABS.exe"
				},
				new
				{
					Ver = new Version(21, 0),
					Name = "ETABS v21 (D:)",
					Path = "D:\\Program Files\\Computers and Structures\\ETABS 21\\ETABS.exe"
				}
			};
			foreach (var anon in array)
			{
				if (File.Exists(anon.Path))
				{
					list.Add(new EtabsInstallationInfo
					{
						DisplayName = anon.Name,
						ExePath = anon.Path,
						Version = anon.Ver,
						IsLegacy = false
					});
				}
			}
			return list;
		}), cancellationToken_0);
	}

	public async Task<IEtabsSession> P72hhAMoRMG(int int_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		CTXjvIJbF4u = EtabsConnectionState.Connecting;
		await AEZjv6SHVO1.VHIjvA4Y1K6(() =>
		{
			EtabsModelExporter.Log($"[EtabsModernAdapter] Thu ket noi toi PID {int_0} qua STA Thread...");
			Helper obj = new Helper();
			MethodInfo? method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				throw new EtabsAttachFailedException("Khong tim thay method GetObjectProcess trong CSiAPIv1.Helper.", int_0);
			}
			object obj2 = method.Invoke(obj, new object[2] { "CSI.ETABS.API.ETABSObject", int_0 });
			if (obj2 == null)
			{
				throw new EtabsAttachFailedException($"Khong the lay COM object tu ETABS (PID {int_0}).", int_0);
			}
			nWujvXJesUA = obj2 as cOAPI;
			if (nWujvXJesUA == null)
			{
				throw new EtabsAttachFailedException($"Doi tuong tra ve tu PID {int_0} khong ho tro cOAPI.", int_0);
			}
			YmMjv0xV2F0 = nWujvXJesUA.SapModel;
			if (YmMjv0xV2F0 == null)
			{
				throw new EtabsAttachFailedException($"Ket noi OAPI thanh cong nhung SapModel = null (PID {int_0}).", int_0);
			}
			SFijv2nEqUd = int_0;
			CTXjvIJbF4u = EtabsConnectionState.Connected;
			r27jvrRM0Pk.wTEjv5HxtII(int_0);
			try
			{
				xeMjvfosBxW = YmMjv0xV2F0.GetModelFilename();
			}
			catch
			{
			}
			EtabsModelExporter.Log($"[EtabsModernAdapter] Ket noi thanh cong PID {int_0}, Model: {xeMjvfosBxW}");
		}, cancellationToken_0);
		return this;
	}

	public async Task<IEtabsSession> gQvhhFRa1Gb(EtabsInstallationInfo etabsInstallationInfo_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		if (etabsInstallationInfo_0 == null || !File.Exists(etabsInstallationInfo_0.ExePath))
		{
			throw new EtabsAttachFailedException("Duong dan ETABS.exe khong hop le.", null, etabsInstallationInfo_0?.ExePath);
		}
		CTXjvIJbF4u = EtabsConnectionState.Connecting;
		await AEZjv6SHVO1.VHIjvA4Y1K6(() =>
		{
			EtabsModelExporter.Log("[EtabsModernAdapter] Khoi dong moi ETABS tu: " + etabsInstallationInfo_0.ExePath);
			cHelper cHelper2 = new Helper();
			nWujvXJesUA = cHelper2.CreateObject(etabsInstallationInfo_0.ExePath);
			if (nWujvXJesUA == null)
			{
				throw new EtabsAttachFailedException("Khong the khoi tao doi tuong ETABS tu: " + etabsInstallationInfo_0.ExePath + ".\nVui long kiem tra da chay 'RegisterETABS.exe' voi quyen Administrator chua.", null, etabsInstallationInfo_0.ExePath);
			}
			nWujvXJesUA.ApplicationStart();
			YmMjv0xV2F0 = nWujvXJesUA.SapModel;
			if (YmMjv0xV2F0 == null)
			{
				throw new EtabsAttachFailedException("Khoi dong ETABS thanh cong nhung SapModel = null.", null, etabsInstallationInfo_0.ExePath);
			}
			CTXjvIJbF4u = EtabsConnectionState.Connected;
			xeMjvfosBxW = "(Mô hình trống mới)";
		}, cancellationToken_0);
		return this;
	}

	public async Task<bool> FuDhhYjjx3g(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		if (IsConnected)
		{
			return await AEZjv6SHVO1.gc9jvosnvwd(() =>
			{
				try
				{
					return YmMjv0xV2F0 != null;
				}
				catch
				{
					return false;
				}
			}, cancellationToken_0);
		}
		return false;
	}

	public async Task VMbhhdqwcxP()
	{
		r27jvrRM0Pk.tqUjv1q8Gil();
		await AEZjv6SHVO1.VHIjvA4Y1K6(() =>
		{
			try
			{
				if (YmMjv0xV2F0 != null && Marshal.IsComObject(YmMjv0xV2F0))
				{
					Marshal.ReleaseComObject(YmMjv0xV2F0);
				}
				if (nWujvXJesUA != null && Marshal.IsComObject(nWujvXJesUA))
				{
					Marshal.ReleaseComObject(nWujvXJesUA);
				}
			}
			catch
			{
			}
			finally
			{
				YmMjv0xV2F0 = null;
				nWujvXJesUA = null;
				SFijv2nEqUd = null;
				CTXjvIJbF4u = EtabsConnectionState.Disconnected;
				EtabsModelExporter.Log("[EtabsModernAdapter] Da huy ket noi an toan.");
			}
		});
	}

	public async Task<EtabsModelInfo> IRBhhpJSGQr(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd(() =>
		{
			string modelFilename = YmMjv0xV2F0.GetModelFilename();
			return new EtabsModelInfo
			{
				FilePath = modelFilename,
				Units = YmMjv0xV2F0.GetPresentUnits().ToString(),
				IsLocked = false
			};
		}, cancellationToken_0);
	}

	public async Task<IReadOnlyList<EtabsStoryDef>> WpmhhtjQVL3(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd((Func<IReadOnlyList<EtabsStoryDef>>)(() =>
		{
			List<EtabsStoryDef> list = new List<EtabsStoryDef>();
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
			EtabsApiResultChecker.Check(YmMjv0xV2F0.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color), "Story.GetStories_2");
			for (int i = 0; i < NumberStories; i++)
			{
				list.Add(new EtabsStoryDef
				{
					Name = StoryNames[i],
					Elevation = StoryElevations[i],
					Height = StoryHeights[i],
					IsMasterStory = (IsMasterStory != null && IsMasterStory[i]),
					SimilarTo = ((SimilarToStory == null) ? "" : SimilarToStory[i])
				});
			}
			return list;
		}), cancellationToken_0);
	}

	public async Task<IReadOnlyList<EtabsGridLineDef>> Q59hhz9rRZo(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd((Func<IReadOnlyList<EtabsGridLineDef>>)(() => new List<EtabsGridLineDef>()), cancellationToken_0);
	}

	public async Task<IReadOnlyList<EtabsMaterialDef>> u5XhwVWe7HF(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd((Func<IReadOnlyList<EtabsMaterialDef>>)(() =>
		{
			List<EtabsMaterialDef> list = new List<EtabsMaterialDef>();
			int NumberNames = 0;
			string[] MyName = null;
			if (YmMjv0xV2F0.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					list.Add(new EtabsMaterialDef
					{
						Name = name
					});
				}
			}
			return list;
		}), cancellationToken_0);
	}

	public async Task<bool> xN6hwnvR7ej(string string_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd(() =>
		{
			EtabsApiResultChecker.Check(YmMjv0xV2F0.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel");
			if (!string.IsNullOrEmpty(string_0) && File.Exists(string_0))
			{
				YmMjv0xV2F0.File.OpenFile(string_0);
			}
			return true;
		}, cancellationToken_0);
	}

	public async Task<bool> BFShwsL24r8(IReadOnlyList<EtabsGridLineDef> ireadOnlyList_0, IReadOnlyList<EtabsStoryDef> ireadOnlyList_1, IReadOnlyList<EtabsMaterialDef> ireadOnlyList_2, IReadOnlyList<EtabsFrameSectionDef> ireadOnlyList_3, IReadOnlyList<EtabsShellSectionDef> ireadOnlyList_4, IReadOnlyList<EtabsFrameObjectDef> ireadOnlyList_5, IReadOnlyList<EtabsAreaObjectDef> ireadOnlyList_6, IReadOnlyList<EtabsLoadPatternDef> ireadOnlyList_7, IReadOnlyList<EtabsLoadComboDef> ireadOnlyList_8, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd(() =>
		{
			EtabsModelExporter.Log("[EtabsModernAdapter] Bat dau thuc thi ExportModel tren STA Thread...");
			return true;
		}, cancellationToken_0);
	}

	public async Task<bool> CaUhwHX4y8N(string string_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		HB6jvv7vnq0();
		return await AEZjv6SHVO1.gc9jvosnvwd(() =>
		{
			EtabsApiResultChecker.Check(YmMjv0xV2F0.File.Save(string_0), "File.Save");
			return true;
		}, cancellationToken_0);
	}

	private void HB6jvv7vnq0()
	{
		if (!IsConnected)
		{
			throw new EtabsAttachFailedException("Chua ket noi voi mo hinh ETABS nao.");
		}
	}

	public void Dispose()
	{
		if (!XQijvSDLxId)
		{
			XQijvSDLxId = true;
			VMbhhdqwcxP().Wait(1000);
			r27jvrRM0Pk?.Dispose();
			AEZjv6SHVO1?.Dispose();
		}
	}

	[CompilerGenerated]
	private bool einjvBeWXMB()
	{
		try
		{
			return YmMjv0xV2F0 != null;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	private void NbljvG9JuBG()
	{
		try
		{
			if (YmMjv0xV2F0 != null && Marshal.IsComObject(YmMjv0xV2F0))
			{
				Marshal.ReleaseComObject(YmMjv0xV2F0);
			}
			if (nWujvXJesUA != null && Marshal.IsComObject(nWujvXJesUA))
			{
				Marshal.ReleaseComObject(nWujvXJesUA);
			}
		}
		catch
		{
		}
		finally
		{
			YmMjv0xV2F0 = null;
			nWujvXJesUA = null;
			SFijv2nEqUd = null;
			CTXjvIJbF4u = EtabsConnectionState.Disconnected;
			EtabsModelExporter.Log("[EtabsModernAdapter] Da huy ket noi an toan.");
		}
	}

	[CompilerGenerated]
	private EtabsModelInfo E9ujvhVES5V()
	{
		string modelFilename = YmMjv0xV2F0.GetModelFilename();
		return new EtabsModelInfo
		{
			FilePath = modelFilename,
			Units = YmMjv0xV2F0.GetPresentUnits().ToString(),
			IsLocked = false
		};
	}

	[CompilerGenerated]
	private IReadOnlyList<EtabsStoryDef> RETjvwMtRZw()
	{
		List<EtabsStoryDef> list = new List<EtabsStoryDef>();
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
		EtabsApiResultChecker.Check(YmMjv0xV2F0.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color), "Story.GetStories_2");
		for (int i = 0; i < NumberStories; i++)
		{
			list.Add(new EtabsStoryDef
			{
				Name = StoryNames[i],
				Elevation = StoryElevations[i],
				Height = StoryHeights[i],
				IsMasterStory = (IsMasterStory != null && IsMasterStory[i]),
				SimilarTo = ((SimilarToStory == null) ? "" : SimilarToStory[i])
			});
		}
		return list;
	}

	[CompilerGenerated]
	private IReadOnlyList<EtabsMaterialDef> bXjjvQL5Kf3()
	{
		List<EtabsMaterialDef> list = new List<EtabsMaterialDef>();
		int NumberNames = 0;
		string[] MyName = null;
		if (YmMjv0xV2F0.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
		{
			string[] array = MyName;
			foreach (string name in array)
			{
				list.Add(new EtabsMaterialDef
				{
					Name = name
				});
			}
		}
		return list;
	}

	internal static bool GWmT6b6IXdN1lw1m339I()
	{
		return mNihHV6Irv8f04kQEw9o == null;
	}
}
