using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows.Threading;
using Autodesk.Windows;

namespace HtStructural.Addin.Features.Setup.Management;

public static class TabVisibilityStorage
{
	[DataContract]
	public sealed class TabVisibility
	{
		private static TabVisibility ADALGVrWOqHJgo6uxYmx;

		[DataMember]
		public Dictionary<string, bool> Tabs { get; set; } = new Dictionary<string, bool>();

		internal static bool XQC9PErWqTnaOdtpK7qw()
		{
			return ADALGVrWOqHJgo6uxYmx == null;
		}
	}

	private static object jb6y2iwn6P346UJ6LyFC;

	private static string LKKnpCvXcNi()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
		Directory.CreateDirectory(text);
		return Path.Combine(text, "tab-visibility.json");
	}

	public static TabVisibility Load()
	{
		try
		{
			string text = LKKnpCvXcNi();
			if (File.Exists(text))
			{
				return xc8npimbV6B(text);
			}
		}
		catch
		{
		}
		return new TabVisibility();
	}

	public static TabVisibility xc8npimbV6B(string string_0)
	{
		try
		{
			if (File.Exists(string_0))
			{
				using FileStream stream = File.OpenRead(string_0);
				if (new DataContractJsonSerializer(typeof(TabVisibility)).ReadObject(stream) is TabVisibility result)
				{
					return result;
				}
			}
		}
		catch
		{
		}
		return new TabVisibility();
	}

	public static void Save(object v)
	{
		JLxnpeX2m03(LKKnpCvXcNi(), v);
	}

	public static void JLxnpeX2m03(string string_0, object object_1)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			new DataContractJsonSerializer(typeof(TabVisibility)).WriteObject(memoryStream, object_1);
			File.WriteAllBytes(string_0, memoryStream.ToArray());
		}
		catch
		{
		}
	}

	public static IReadOnlyList<(string, string, bool)> g8dnpldiv9y()
	{
		RibbonControl ribbon = ComponentManager.Ribbon;
		if (ribbon != null)
		{
			return ribbon.Tabs.Select((RibbonTab t) => (Id: t.Id, Title: t.Title, IsVisible: t.IsVisible)).ToList();
		}
		return Array.Empty<(string, string, bool)>();
	}

	public static bool tobnpMdXhDw(TabVisibility tabVisibility_0)
	{
		RibbonControl ribbon = ComponentManager.Ribbon;
		if (ribbon == null)
		{
			return false;
		}
		foreach (RibbonTab Vfb3n5TF13F in ribbon.Tabs)
		{
			bool isVisible = Vfb3n5TF13F.IsVisible;
			if (tabVisibility_0.Tabs.TryGetValue(Vfb3n5TF13F.Id, out var value))
			{
				isVisible = value;
			}
			if (Vfb3n5TF13F.Id == "ID_TAB_ADDINS")
			{
				isVisible = true;
			}
			string[] source = new string[7] { "HT Structural", "HtStructural", "HT-Structural", "HT_Structural", "HT-BIM", "Add-Ins", "AddIns" };
			if (string.IsNullOrEmpty(Vfb3n5TF13F.Title) || !source.Any((string k) => Vfb3n5TF13F.Title.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				if (!string.IsNullOrEmpty(Vfb3n5TF13F.Id) && source.Any((string k) => Vfb3n5TF13F.Id.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					isVisible = true;
				}
			}
			else
			{
				isVisible = true;
			}
			Vfb3n5TF13F.IsVisible = isVisible;
		}
		return true;
	}

	public static void aBCnp9KVfmL(object object_1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		TabVisibility KdG3n1mceAm = Load();
		if (tobnpMdXhDw(KdG3n1mceAm))
		{
			return;
		}
		DispatcherTimer r5S3n7tpRQN = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(300.0)
		};
		r5S3n7tpRQN.Tick += (object? sender, EventArgs e) =>
		{
			if (tobnpMdXhDw(KdG3n1mceAm))
			{
				r5S3n7tpRQN.Stop();
			}
		};
		r5S3n7tpRQN.Start();
	}

	internal static bool eMQKuhwnrU7ic30ueZnS()
	{
		return jb6y2iwn6P346UJ6LyFC == null;
	}
}
