using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public static class LoadDatabasePathSettings
{
	internal static object giE83IwVVMrYnEiO5dFB;

	private static string ICBnAjHlExK(string string_0)
	{
		if (string_0 == "WallLoad")
		{
			return "WallLoadPath";
		}
		if (string_0 == "FloorDeadLoad")
		{
			return "FloorLoadPath";
		}
		return "DatabasePath";
	}

	public static string dX4nAN4ovsl(string string_0)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\HtStructural", writable: false);
			if (registryKey != null)
			{
				string name = ICBnAjHlExK(string_0);
				string text = registryKey.GetValue(name) as string;
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string HX7nAcmY3XO(string string_0)
	{
		string text = dX4nAN4ovsl(string_0);
		if (string.IsNullOrEmpty(text))
		{
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructuralSettings", string_0);
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			return text2;
		}
		return text;
	}

	public static bool WCXnATYyJxm(string string_0)
	{
		using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
		{
			string text = ((string_0 == "WallLoad") ? "Tai Tuong" : "Tai San");
			folderBrowserDialog.Description = "Chon thu muc luu tru co so du lieu cau hinh cho tool " + text;
			string text2 = dX4nAN4ovsl(string_0);
			if (string.IsNullOrEmpty(text2))
			{
				folderBrowserDialog.SelectedPath = HX7nAcmY3XO(string_0);
			}
			else
			{
				folderBrowserDialog.SelectedPath = text2;
			}
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string selectedPath = folderBrowserDialog.SelectedPath;
				if (!string.IsNullOrEmpty(selectedPath) && Directory.Exists(selectedPath))
				{
					if (string.Equals(selectedPath, text2, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					string path = HX7nAcmY3XO(string_0);
					string text3 = "";
					text3 = ((!(string_0 == "WallLoad")) ? "Ban co muon sao chep toan bo file cau hinh Tai San va CSDL vat lieu hien tai sang thu muc moi khong?" : "Ban co muon sao chep toan bo file cau hinh Tai Tuong hien tai sang thu muc moi khong?");
					DialogResult dialogResult = MessageBox.Show(text3, "Sao chep du lieu", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
					if (dialogResult != DialogResult.Cancel)
					{
						try
						{
							using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\HtStructural");
							if (registryKey != null)
							{
								string name = ICBnAjHlExK(string_0);
								registryKey.SetValue(name, selectedPath);
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show("Loi khi luu vao Registry: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return false;
						}
						if (dialogResult == DialogResult.Yes)
						{
							try
							{
								if (Directory.Exists(path))
								{
									string[] files = Directory.GetFiles(path, "*.json");
									foreach (string text4 in files)
									{
										string destFileName = Path.Combine(selectedPath, Path.GetFileName(text4));
										File.Copy(text4, destFileName, overwrite: true);
									}
								}
								if (string_0 == "FloorDeadLoad")
								{
									string text5 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructuralSettings", "analytical_floor_materials.json");
									if (!string.IsNullOrEmpty(text2))
									{
										text5 = Path.Combine(text2, "analytical_floor_materials.json");
									}
									string destFileName2 = Path.Combine(selectedPath, "analytical_floor_materials.json");
									if (File.Exists(text5))
									{
										File.Copy(text5, destFileName2, overwrite: true);
									}
								}
							}
							catch (Exception ex2)
							{
								MessageBox.Show("Co loi khi sao chep du lieu: " + ex2.Message + "\nNhung thu muc lam viec van duoc thay doi.", "Canh bao", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
						}
						MessageBox.Show("Da thay doi thu muc luu cau hinh tool " + text + " thanh cong sang:\n" + selectedPath, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return true;
					}
					return false;
				}
				return false;
			}
		}
		return false;
	}

	internal static bool VNTnANwVndYdBl2sn2lM()
	{
		return giE83IwVVMrYnEiO5dFB == null;
	}
}
