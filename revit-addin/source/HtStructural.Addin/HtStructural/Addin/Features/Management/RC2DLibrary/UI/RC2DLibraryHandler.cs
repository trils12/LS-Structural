using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DLibraryHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private RC2DPackage? M3GL0vEnM8w;

	[CompilerGenerated]
	private string ul1L0Btgqex = "";

	[CompilerGenerated]
	private string VXML0GLTa2T = "";

	[CompilerGenerated]
	private bool K4RL0hjStP8;

	[CompilerGenerated]
	private string n95L0wQbFWn = "SEC_RECT";

	[CompilerGenerated]
	private bool NPeL0QjbUOo;

	[CompilerGenerated]
	private Action<bool, string>? Xn8L06QmTrI;

	private RC2DFamilyGenerationJob? lrhL0rAK021;

	private static object moBmD6w8FPC4W7nBm73Z;

	public RC2DPackage? Package
	{
		[CompilerGenerated]
		get
		{
			return M3GL0vEnM8w;
		}
		[CompilerGenerated]
		set
		{
			M3GL0vEnM8w = value;
		}
	}

	public string TemplatePath
	{
		[CompilerGenerated]
		get
		{
			return ul1L0Btgqex;
		}
		[CompilerGenerated]
		set
		{
			ul1L0Btgqex = value;
		}
	}

	public string OutputPath
	{
		[CompilerGenerated]
		get
		{
			return VXML0GLTa2T;
		}
		[CompilerGenerated]
		set
		{
			VXML0GLTa2T = value;
		}
	}

	public bool LoadIntoProject
	{
		[CompilerGenerated]
		get
		{
			return K4RL0hjStP8;
		}
		[CompilerGenerated]
		set
		{
			K4RL0hjStP8 = value;
		}
	}

	public string ComponentCode
	{
		[CompilerGenerated]
		get
		{
			return n95L0wQbFWn;
		}
		[CompilerGenerated]
		set
		{
			n95L0wQbFWn = value;
		}
	}

	public bool CancelRequested
	{
		[CompilerGenerated]
		get
		{
			return NPeL0QjbUOo;
		}
		[CompilerGenerated]
		set
		{
			NPeL0QjbUOo = value;
		}
	}

	public Action<bool, string>? Updated
	{
		[CompilerGenerated]
		get
		{
			return Xn8L06QmTrI;
		}
		[CompilerGenerated]
		set
		{
			Xn8L06QmTrI = value;
		}
	}

	public void Reset()
	{
		lrhL0rAK021 = null;
		CancelRequested = false;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		bool arg = true;
		string text;
		try
		{
			object obj;
			if (CancelRequested)
			{
				lrhL0rAK021?.GQqLfUAN5mK("Đã hủy giữa các Family; giữ staging để kiểm tra.");
				RC2DFamilyGenerationJob? rC2DFamilyGenerationJob = lrhL0rAK021;
				if (rC2DFamilyGenerationJob == null)
				{
					obj = null;
				}
				else
				{
					obj = rC2DFamilyGenerationJob.OutputPath;
					if (obj != null)
					{
						goto IL_0036;
					}
				}
				obj = "Chưa tạo tệp.";
				goto IL_0036;
			}
			if (lrhL0rAK021 == null)
			{
				lrhL0rAK021 = new RC2DFamilyGenerationJob(uiapplication_0, Package ?? throw new InvalidOperationException("Chưa đọc gói."), TemplatePath, OutputPath, LoadIntoProject, ComponentCode);
			}
			arg = lrhL0rAK021.Step(uiapplication_0);
			text = string.Join(Environment.NewLine, lrhL0rAK021.Log);
			goto end_IL_0002;
			IL_0036:
			text = "Đã hủy. " + (string?)obj;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			text = "Dừng: " + ex.Message;
			try
			{
				lrhL0rAK021?.GQqLfUAN5mK(text);
			}
			catch (Exception ex2)
			{
				text = text + Environment.NewLine + "Không ghi được báo cáo: " + ex2.Message;
			}
			if (lrhL0rAK021 != null)
			{
				text = text + Environment.NewLine + "Kết quả/nhật ký: " + lrhL0rAK021.OutputPath;
			}
		}
		Updated?.Invoke(arg, text);
	}

	public string GetName()
	{
		return "HT RC 2D Library - M1";
	}

	internal static bool pqjMWnw8YTYMGIoAqkOD()
	{
		return moBmD6w8FPC4W7nBm73Z == null;
	}
}
