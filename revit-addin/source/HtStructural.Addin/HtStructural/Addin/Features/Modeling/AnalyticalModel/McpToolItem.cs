using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class McpToolItem : ObservableObject
{
	[CompilerGenerated]
	private string J2tLA66vlCm;

	[CompilerGenerated]
	private string YhLLArxANP4;

	[CompilerGenerated]
	private string M2eLAX7Ywq8;

	[CompilerGenerated]
	private string xn1LA02LVjP;

	[CompilerGenerated]
	private string N87LA2BvBoe;

	[CompilerGenerated]
	private string m20LAf4Jp6S;

	[CompilerGenerated]
	private bool QcoLAIA99a3;

	[CompilerGenerated]
	private string kgcLAys3SVs = "{}";

	[CompilerGenerated]
	private string UkFLASPYTxy;

	private static object OhC46JwOAFWhRJXlr6Gw;

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return J2tLA66vlCm;
		}
		[CompilerGenerated]
		set
		{
			J2tLA66vlCm = value;
		}
	}

	public string JsFileName
	{
		[CompilerGenerated]
		get
		{
			return YhLLArxANP4;
		}
		[CompilerGenerated]
		set
		{
			YhLLArxANP4 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return M2eLAX7Ywq8;
		}
		[CompilerGenerated]
		set
		{
			M2eLAX7Ywq8 = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return xn1LA02LVjP;
		}
		[CompilerGenerated]
		set
		{
			xn1LA02LVjP = value;
		}
	}

	public string PromptTemplate
	{
		[CompilerGenerated]
		get
		{
			return N87LA2BvBoe;
		}
		[CompilerGenerated]
		set
		{
			N87LA2BvBoe = value;
		}
	}

	public string JsonConfigFileName
	{
		[CompilerGenerated]
		get
		{
			return m20LAf4Jp6S;
		}
		[CompilerGenerated]
		set
		{
			m20LAf4Jp6S = value;
		}
	}

	public bool HasJsonConfig
	{
		[CompilerGenerated]
		get
		{
			return QcoLAIA99a3;
		}
		[CompilerGenerated]
		set
		{
			QcoLAIA99a3 = value;
		}
	}

	public string DefaultJsonContent
	{
		[CompilerGenerated]
		get
		{
			return kgcLAys3SVs;
		}
		[CompilerGenerated]
		set
		{
			kgcLAys3SVs = value;
		}
	}

	public string FilePath
	{
		[CompilerGenerated]
		get
		{
			return UkFLASPYTxy;
		}
		[CompilerGenerated]
		set
		{
			UkFLASPYTxy = value;
		}
	}

	public string GeneratedPrompt
	{
		get
		{
			if (IsOfflineScript)
			{
				return ((!(Path.GetExtension(FilePath).ToLower() == ".py")) ? "node" : "python") + " \"" + FilePath + "\"";
			}
			if (!HasJsonConfig || string.IsNullOrEmpty(JsonConfigFileName))
			{
				return PromptTemplate;
			}
			string text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpConfigs"), JsonConfigFileName);
			return PromptTemplate + " với cấu hình từ file " + text;
		}
	}

	public bool IsOfflineScript => !string.IsNullOrEmpty(FilePath);

	public ICommand OpenJsonCommand => new RelayCommand((object object_2) =>
	{
		At0LAGwGUSY();
	});

	public ICommand CopyCommand => new RelayCommand((object object_2) =>
	{
		if (!IsOfflineScript)
		{
			Clipboard.SetText(GeneratedPrompt);
		}
		else
		{
			Clipboard.SetText(((Path.GetExtension(FilePath).ToLower() == ".py") ? "python" : "node") + " \"" + FilePath + "\"");
		}
		MessageBox.Show("Đã chép câu lệnh vào bộ nhớ tạm!", "Copy thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	});

	public ICommand RunInTerminalCommand => new RelayCommand((object object_2) =>
	{
		if (!IsOfflineScript)
		{
			return;
		}
		try
		{
			string fileName = ((!(Path.GetExtension(FilePath).ToLower() == ".py")) ? "node.exe" : "python.exe");
			McpServerViewModel.YbfLANahvdm?.Invoke("\n--- Chạy Script: " + Path.GetFileName(FilePath) + " ---");
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = "\"" + FilePath + "\"",
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8,
				WorkingDirectory = Path.GetDirectoryName(FilePath)
			};
			process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					McpServerViewModel.YbfLANahvdm?.Invoke(e.Data);
				}
			};
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					McpServerViewModel.YbfLANahvdm?.Invoke("ERROR: " + e.Data);
				}
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi chạy Script: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			McpServerViewModel.YbfLANahvdm?.Invoke("EXCEPTION: " + ex.Message);
		}
	});

	private void At0LAGwGUSY()
	{
		if (!HasJsonConfig || string.IsNullOrEmpty(JsonConfigFileName))
		{
			return;
		}
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpConfigs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = Path.Combine(text, JsonConfigFileName);
		if (!File.Exists(text2))
		{
			File.WriteAllText(text2, DefaultJsonContent, Encoding.UTF8);
		}
		try
		{
			Process.Start("notepad.exe", text2);
			OnPropertyChanged("GeneratedPrompt");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không thể mở file JSON: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void DHbLAhbJcLj(object object_2)
	{
		At0LAGwGUSY();
	}

	[CompilerGenerated]
	private void hY4LAwAHkTi(object object_2)
	{
		if (!IsOfflineScript)
		{
			Clipboard.SetText(GeneratedPrompt);
		}
		else
		{
			Clipboard.SetText(((Path.GetExtension(FilePath).ToLower() == ".py") ? "python" : "node") + " \"" + FilePath + "\"");
		}
		MessageBox.Show("Đã chép câu lệnh vào bộ nhớ tạm!", "Copy thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	[CompilerGenerated]
	private void fgyLAQ8W2B9(object object_2)
	{
		if (!IsOfflineScript)
		{
			return;
		}
		try
		{
			string fileName = ((!(Path.GetExtension(FilePath).ToLower() == ".py")) ? "node.exe" : "python.exe");
			McpServerViewModel.YbfLANahvdm?.Invoke("\n--- Chạy Script: " + Path.GetFileName(FilePath) + " ---");
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = "\"" + FilePath + "\"",
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8,
				WorkingDirectory = Path.GetDirectoryName(FilePath)
			};
			process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					McpServerViewModel.YbfLANahvdm?.Invoke(e.Data);
				}
			};
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					McpServerViewModel.YbfLANahvdm?.Invoke("ERROR: " + e.Data);
				}
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi chạy Script: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			McpServerViewModel.YbfLANahvdm?.Invoke("EXCEPTION: " + ex.Message);
		}
	}

	internal static bool UPVYGewOFSaniwMmLpFE()
	{
		return OhC46JwOAFWhRJXlr6Gw == null;
	}
}
