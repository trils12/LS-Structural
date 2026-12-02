using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public static class RC2DPackageReader
{
	internal static object VvbRCAw5C1iDs5LtiINA;

	public static RC2DPackage agKL2P3pB6E(string string_0)
	{
		if (Directory.Exists(string_0))
		{
			string wktPbIrtxMC = Path.GetFullPath(string_0).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			return H2kL2JnPZF1((string relative) =>
			{
				string fullPath = Path.GetFullPath(Path.Combine(wktPbIrtxMC, relative.Replace('/', Path.DirectorySeparatorChar)));
				if (!fullPath.StartsWith(wktPbIrtxMC, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("Đường dẫn vượt thư mục gói.");
				}
				FileInfo fileInfo = new FileInfo(fullPath);
				if (fileInfo.Exists && fileInfo.Length <= 4194304L && (fileInfo.Attributes & FileAttributes.ReparsePoint) == 0)
				{
					DirectoryInfo directoryInfo = fileInfo.Directory;
					while (true)
					{
						if (directoryInfo == null || directoryInfo.FullName.Length < wktPbIrtxMC.TrimEnd(Path.DirectorySeparatorChar).Length)
						{
							using (FileStream stream_ = File.OpenRead(fullPath))
							{
								return MDQL2RfeYvm(stream_);
							}
						}
						if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != FileAttributes.None)
						{
							break;
						}
						directoryInfo = directoryInfo.Parent;
					}
					throw new InvalidDataException("Gói chứa liên kết thư mục.");
				}
				throw new InvalidDataException("Thiếu hoặc không đọc được: " + relative);
			});
		}
		using FileStream stream = File.OpenRead(string_0);
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		if (zipArchive.Entries.Count <= 2000)
		{
			Dictionary<string, ZipArchiveEntry> AUBPbS10aFy = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string text = entry.FullName.Replace('\\', '/');
				if (!text.StartsWith("/") && !text.Contains(":") && !text.Split('/').Any((string p) => p == ".."))
				{
					if (!AUBPbS10aFy.ContainsKey(text))
					{
						AUBPbS10aFy.Add(text, entry);
						continue;
					}
					throw new InvalidDataException("ZIP trùng đường dẫn: " + text);
				}
				throw new InvalidDataException("Đường dẫn ZIP không hợp lệ: " + text);
			}
			List<string> list = AUBPbS10aFy.Keys.Where((string n) => n == "manifest.json" || n.EndsWith("/manifest.json", StringComparison.Ordinal)).ToList();
			if (list.Count != 1)
			{
				throw new InvalidDataException("Gói phải có đúng một manifest.json.");
			}
			string G76PbWMFv0F = list[0].Substring(0, list[0].Length - "manifest.json".Length);
			return H2kL2JnPZF1((string relative) =>
			{
				if (AUBPbS10aFy.TryGetValue(G76PbWMFv0F + relative, out var value) && value.Length <= 4194304L)
				{
					using (Stream stream_ = value.Open())
					{
						return MDQL2RfeYvm(stream_);
					}
				}
				throw new InvalidDataException("Thiếu hoặc quá lớn: " + relative);
			});
		}
		throw new InvalidDataException("Gói có quá nhiều tệp.");
	}

	private static string MDQL2RfeYvm(Stream stream_0)
	{
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[8192];
		int num;
		while ((num = stream_0.Read(array, 0, array.Length)) > 0)
		{
			if (memoryStream.Length + num <= 4194304L)
			{
				memoryStream.Write(array, 0, num);
				continue;
			}
			throw new InvalidDataException("Tệp vượt giới hạn đọc.");
		}
		return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(memoryStream.ToArray()).TrimStart('\ufeff');
	}

	private static T Json<T>(string text) where T : class
	{
		using JsonTextReader reader = new JsonTextReader(new StringReader(text))
		{
			MaxDepth = 32,
			DateParseHandling = DateParseHandling.None
		};
		return JsonSerializer.Create(new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.None,
			CheckAdditionalContent = true
		}).Deserialize<T>(reader) ?? throw new InvalidDataException("JSON rỗng.");
	}

	private static RC2DPackage H2kL2JnPZF1(Func<string, string> func_0)
	{
		RC2DPackageManifest rC2DPackageManifest = Json<RC2DPackageManifest>(func_0("manifest.json"));
		RC2DPackage lvjPbu1NliT = new RC2DPackage
		{
			Manifest = rC2DPackageManifest,
			Components = Json<List<RC2DComponentInfo>>(func_0("Catalog/components_master.json")),
			SharedParameterText = func_0("SharedParameters/HT_RC_SharedParameters.txt"),
			BeamProfile = Json<RC2DBeamProfile>(func_0(rC2DPackageManifest.ProfilePath))
		};
		if (lvjPbu1NliT.Manifest.Name != "HT_RC_2D_COMPONENT_LIBRARY" || lvjPbu1NliT.Manifest.Version != "3.0.0")
		{
			throw new InvalidDataException("Chỉ hỗ trợ hợp đồng thư viện HT RC 2D phiên bản 3.0.0.");
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		string[] array = lvjPbu1NliT.SharedParameterText.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].TrimEnd('\r').Split('\t');
			if (array2.Length != 0 && !(array2[0] != "PARAM"))
			{
				if (array2.Length < 9 || !Guid.TryParse(array2[1], out var result) || !hashSet.Add(result))
				{
					throw new InvalidDataException("Shared Parameter sai định dạng hoặc trùng GUID.");
				}
				string text = array2[2];
				if (lvjPbu1NliT.Parameters.ContainsKey(text))
				{
					throw new InvalidDataException("Trùng tham số: " + text);
				}
				if (!Enumerable.Contains(new string[5] { "TEXT", "LENGTH", "NUMBER", "INTEGER", "YESNO" }, array2[3]))
				{
					throw new InvalidDataException("Chưa hỗ trợ kiểu tham số: " + array2[3]);
				}
				lvjPbu1NliT.Parameters.Add(text, new RC2DSharedParameter
				{
					Guid = result,
					Name = text,
					DataType = array2[3]
				});
			}
		}
		HashSet<string> jQtPb1xKp4j = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (RC2DComponentInfo component in lvjPbu1NliT.Components)
		{
			if (component == null || string.IsNullOrWhiteSpace(component.Code) || !jQtPb1xKp4j.Add(component.Code) || string.IsNullOrWhiteSpace(component.FamilyName) || !hashSet2.Add(component.FamilyName) || component.FamilyName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || component.Category != "Detail Items" || component.Parameters == null)
			{
				throw new InvalidDataException("Catalog trùng tên/mã hoặc sai loại Family.");
			}
			if (!component.Parameters.Any((string p) => !lvjPbu1NliT.Parameters.ContainsKey(p)))
			{
				if (component.Parameters.Distinct().Count() != component.Parameters.Count)
				{
					lvjPbu1NliT.Warnings.Add(component.Code + ": đã loại tham chiếu tham số lặp.");
					component.Parameters = component.Parameters.Distinct().ToList();
				}
				if (component.Supported && component.Shared != (component.Code != "ASM_BEAM"))
				{
					throw new InvalidDataException(component.Code + ": Shared không đúng hợp đồng mốc dầm.");
				}
				continue;
			}
			throw new InvalidDataException(component.Code + ": thiếu Shared Parameter.");
		}
		if (lvjPbu1NliT.Components.Count != lvjPbu1NliT.Manifest.ComponentCount || lvjPbu1NliT.Parameters.Count != lvjPbu1NliT.Manifest.ParameterCount || Enumerable.Count(lvjPbu1NliT.Components, (RC2DComponentInfo c) => c.Group == "ASSEMBLY") != lvjPbu1NliT.Manifest.AssemblyCount || Enumerable.Count(lvjPbu1NliT.Components, (RC2DComponentInfo c) => c.Group != "ASSEMBLY") != lvjPbu1NliT.Manifest.PrimitiveCount || lvjPbu1NliT.Components.Count == 0)
		{
			throw new InvalidDataException("Số component/tham số không khớp manifest hoặc catalog rỗng.");
		}
		foreach (RC2DComponentInfo item in lvjPbu1NliT.Components.Where((RC2DComponentInfo c) => c.Supported && c.Group != "ASSEMBLY"))
		{
			if (RC2DSupportedComponents.BfSLIRCc64w(item.Code).Any((string dependency) => !jQtPb1xKp4j.Contains(dependency)))
			{
				throw new InvalidDataException("Thiếu Family phụ thuộc của " + item.Code);
			}
		}
		if (lvjPbu1NliT.BeamProfile.HostCategory == "SECTION" && (lvjPbu1NliT.Components.Count != 1 || !jQtPb1xKp4j.Contains("SEC_RECT")))
		{
			throw new InvalidDataException("Profile SECTION hiện chỉ hỗ trợ gói một Family SEC_RECT.");
		}
		RC2DParameterValidator.FvuLIqwRTiO(lvjPbu1NliT.BeamProfile);
		return lvjPbu1NliT;
	}

	internal static bool rDEmdHw5iBNltKZlRyq7()
	{
		return VvbRCAw5C1iDs5LtiINA == null;
	}
}
