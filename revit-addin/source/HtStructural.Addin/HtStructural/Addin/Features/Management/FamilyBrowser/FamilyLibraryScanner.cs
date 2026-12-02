using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class FamilyLibraryScanner
{
	internal static object f1VKfvwS749g77wHM44Q;

	public string TKxLBSqbMHG()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Family");
	}

	public List<string> XODLBWfOyDc()
	{
		List<string> list = new List<string>();
		list.Add(TKxLBSqbMHG());
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				string item = Path.Combine(Path.GetDirectoryName(location), "Family");
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		catch
		{
		}
		try
		{
			string codeBase = Assembly.GetExecutingAssembly().CodeBase;
			if (!string.IsNullOrEmpty(codeBase))
			{
				string item2 = Path.Combine(Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(codeBase).Path)), "Family");
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public async Task<ObservableCollection<FamilyCategoryNode>> YqyLB82nJgV()
	{
		return await Task.Run(() =>
		{
			Dictionary<string, FamilyCategoryNode> dictionary = new Dictionary<string, FamilyCategoryNode>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in XODLBWfOyDc())
			{
				if (Directory.Exists(item))
				{
					string[] directories = Directory.GetDirectories(item);
					foreach (string text in directories)
					{
						string name = new DirectoryInfo(text).Name;
						if (!dictionary.TryGetValue(name, out var value))
						{
							value = (dictionary[name] = new FamilyCategoryNode(name, text));
						}
						d4uLB51hX3n(value, text);
					}
				}
			}
			return new ObservableCollection<FamilyCategoryNode>(dictionary.Values.OrderBy((FamilyCategoryNode c) => c.Name));
		});
	}

	private void d4uLB51hX3n(FamilyCategoryNode hxkOsyLB4K4jWXWLsfr7_0, string string_0)
	{
		if (!Directory.Exists(string_0))
		{
			return;
		}
		try
		{
			string[] files = Directory.GetFiles(string_0, "*.rfa");
			foreach (string string_1 in files)
			{
				GlDLBulXGDD(hxkOsyLB4K4jWXWLsfr7_0, string_1);
			}
		}
		catch
		{
		}
		try
		{
			string[] files = Directory.GetDirectories(string_0);
			foreach (string text in files)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				string IDIPDagSDcq = directoryInfo.Name;
				FamilyCategoryNode familyCategoryNode = hxkOsyLB4K4jWXWLsfr7_0.SubCategories.FirstOrDefault((FamilyCategoryNode sc) => sc.Name.Equals(IDIPDagSDcq, StringComparison.OrdinalIgnoreCase));
				if (familyCategoryNode == null)
				{
					familyCategoryNode = new FamilyCategoryNode(IDIPDagSDcq, text);
					hxkOsyLB4K4jWXWLsfr7_0.SubCategories.Add(familyCategoryNode);
				}
				d4uLB51hX3n(familyCategoryNode, text);
			}
		}
		catch
		{
		}
	}

	private void GlDLBulXGDD(FamilyCategoryNode hxkOsyLB4K4jWXWLsfr7_0, string string_0)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(string_0);
			string Ax2PDE5rJoA = Path.GetFileNameWithoutExtension(fileInfo.Name);
			if (!hxkOsyLB4K4jWXWLsfr7_0.Families.Any((FamilyFileItem f) => f.Name.Equals(Ax2PDE5rJoA, StringComparison.OrdinalIgnoreCase)))
			{
				hxkOsyLB4K4jWXWLsfr7_0.Families.Add(new FamilyFileItem
				{
					Name = Ax2PDE5rJoA,
					FileName = fileInfo.Name,
					FilePath = fileInfo.FullName,
					IsLoaded = false
				});
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private ObservableCollection<FamilyCategoryNode> dOxLB1snjbR()
	{
		Dictionary<string, FamilyCategoryNode> dictionary = new Dictionary<string, FamilyCategoryNode>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in XODLBWfOyDc())
		{
			if (!Directory.Exists(item))
			{
				continue;
			}
			string[] directories = Directory.GetDirectories(item);
			foreach (string text in directories)
			{
				string name = new DirectoryInfo(text).Name;
				if (!dictionary.TryGetValue(name, out var value))
				{
					value = (dictionary[name] = new FamilyCategoryNode(name, text));
				}
				d4uLB51hX3n(value, text);
			}
		}
		return new ObservableCollection<FamilyCategoryNode>(dictionary.Values.OrderBy((FamilyCategoryNode c) => c.Name));
	}

	internal static bool K3ueetwSOUuv082Qx9KV()
	{
		return f1VKfvwS749g77wHM44Q == null;
	}
}
