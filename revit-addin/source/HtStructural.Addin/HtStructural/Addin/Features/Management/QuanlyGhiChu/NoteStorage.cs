using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

internal static class NoteStorage
{
	private static readonly string Root;

	internal static object WZelbUwIAPNfGyOsPn1f;

	private static string IndexFile => Path.Combine(Root, "notes.json");

	public static string RootFolder => Root;

	public static List<CoordinationNote> Load()
	{
		Directory.CreateDirectory(Root);
		try
		{
			if (File.Exists(IndexFile))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<List<CoordinationNote>>(File.ReadAllText(IndexFile, Encoding.UTF8)) ?? new List<CoordinationNote>();
			}
			return new List<CoordinationNote>();
		}
		catch
		{
			return new List<CoordinationNote>();
		}
	}

	public static void Save(CoordinationNote item, byte[] renderedPng, byte[] rawPng = null)
	{
		if (item != null)
		{
			Directory.CreateDirectory(Root);
			item.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
			string path = ebRL3DAo7QP(item.ProjectName, "DuAn_MacDinh");
			string path2 = ebRL3DAo7QP(item.ReportName, "BaoCao_Chung");
			string text = Path.Combine(Root, path, path2);
			Directory.CreateDirectory(text);
			if (renderedPng != null && renderedPng.Length != 0)
			{
				string text2 = Path.Combine(text, item.Id + ".png");
				File.WriteAllBytes(text2, renderedPng);
				item.ImageFile = text2;
			}
			if (rawPng != null && rawPng.Length != 0)
			{
				string text3 = Path.Combine(text, item.Id + "_raw.png");
				File.WriteAllBytes(text3, rawPng);
				item.RawImageFile = text3;
			}
			List<CoordinationNote> list = Load();
			CoordinationNote coordinationNote2 = list.FirstOrDefault((CoordinationNote x) => x.Id == item.Id);
			if (coordinationNote2 != null)
			{
				list.Remove(coordinationNote2);
			}
			list.Insert(0, item);
			File.WriteAllText(IndexFile, JsonSerializerHelper.McUnYeWLV6q(list), Encoding.UTF8);
		}
	}

	public static void b53L3Jp1Hvb(CoordinationNote coordinationNote_0)
	{
		if (coordinationNote_0 != null)
		{
			coordinationNote_0.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
			List<CoordinationNote> list = Load();
			CoordinationNote coordinationNote2 = list.FirstOrDefault((CoordinationNote x) => x.Id == coordinationNote_0.Id);
			if (coordinationNote2 != null)
			{
				list.Remove(coordinationNote2);
			}
			list.Insert(0, coordinationNote_0);
			File.WriteAllText(IndexFile, JsonSerializerHelper.McUnYeWLV6q(list), Encoding.UTF8);
		}
	}

	public static void Delete(CoordinationNote item)
	{
		if (item == null)
		{
			return;
		}
		List<CoordinationNote> list = Load();
		list.RemoveAll((CoordinationNote x) => x.Id == item.Id);
		File.WriteAllText(IndexFile, JsonSerializerHelper.McUnYeWLV6q(list), Encoding.UTF8);
		if (!string.IsNullOrWhiteSpace(item.ImageFile) && File.Exists(item.ImageFile))
		{
			try
			{
				File.Delete(item.ImageFile);
			}
			catch
			{
			}
		}
		if (string.IsNullOrWhiteSpace(item.RawImageFile) || !File.Exists(item.RawImageFile))
		{
			return;
		}
		try
		{
			File.Delete(item.RawImageFile);
		}
		catch
		{
		}
	}

	public static string ebRL3DAo7QP(string string_0, string string_1)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : string_1);
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return string_1;
		}
		return text;
	}

	static NoteStorage()
	{
		Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "QuanlyGhiChu");
	}

	internal static bool doKhJlwIF3JoTP3eNnFt()
	{
		return WZelbUwIAPNfGyOsPn1f == null;
	}
}
