using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;

public class CustomProfileRepository
{
	private static object El7R2aQDdwJCYtWC8UwP;

	public string RootPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Profiles");

	public string UfTezoKdieb(ProfileDefinition profileDefinition_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(profileDefinition_0?.Category)) ? profileDefinition_0.Category : "Custom");
		return Path.Combine(RootPath, text.Replace("_", "-"));
	}

	public string ctrezk3Fs7F(ProfileDefinition profileDefinition_0)
	{
		return Path.Combine(UfTezoKdieb(profileDefinition_0), oNCezdAPgIt(profileDefinition_0.Name) + ".rfa");
	}

	public string sXUezAbmNJZ(ProfileDefinition profileDefinition_0)
	{
		return Path.Combine(UfTezoKdieb(profileDefinition_0), oNCezdAPgIt(profileDefinition_0.Name) + ".profile.json");
	}

	public void RihezFMhsuE(ProfileDefinition profileDefinition_0)
	{
		if (profileDefinition_0 == null)
		{
			throw new ArgumentNullException("definition");
		}
		Directory.CreateDirectory(UfTezoKdieb(profileDefinition_0));
		string path = sXUezAbmNJZ(profileDefinition_0);
		string contents = JsonConvert.SerializeObject(profileDefinition_0, Formatting.Indented);
		File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public IReadOnlyList<ProfileDefinition> o6jezY95HSp()
	{
		if (Directory.Exists(RootPath))
		{
			List<ProfileDefinition> list = new List<ProfileDefinition>();
			foreach (string item in Directory.EnumerateFiles(RootPath, "*.profile.json", SearchOption.AllDirectories))
			{
				try
				{
					ProfileDefinition profileDefinition = JsonConvert.DeserializeObject<ProfileDefinition>(File.ReadAllText(item, Encoding.UTF8));
					if (profileDefinition != null && (string.IsNullOrWhiteSpace(profileDefinition.RfaPath) || File.Exists(profileDefinition.RfaPath)))
					{
						list.Add(profileDefinition);
					}
				}
				catch
				{
				}
			}
			return (from p in list
				orderby p.Category, p.Name
				select p).ToList();
		}
		return Array.Empty<ProfileDefinition>();
	}

	private static string oNCezdAPgIt(string string_0)
	{
		string text = (string.IsNullOrWhiteSpace(string_0) ? "HT_Profile" : string_0.Trim());
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text;
	}

	internal static bool ELKt8ZQDpeh9HXVKcQQX()
	{
		return El7R2aQDdwJCYtWC8UwP == null;
	}
}
