using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public static class SquarePileConfigStorage
{
	private static readonly string V9SigBQsS92;

	private static readonly string sFuigGxICxf;

	internal static object VuH16iQLmXq4wYsvjIMv;

	static SquarePileConfigStorage()
	{
		V9SigBQsS92 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Rebar", "SquarePile");
		sFuigGxICxf = Path.Combine(V9SigBQsS92, "Templates");
		try
		{
			if (!Directory.Exists(V9SigBQsS92))
			{
				Directory.CreateDirectory(V9SigBQsS92);
			}
			if (!Directory.Exists(sFuigGxICxf))
			{
				Directory.CreateDirectory(sFuigGxICxf);
			}
			eiJigbgUXH4();
		}
		catch
		{
		}
	}

	public static void Save(string hostMark, object model)
	{
		if (string.IsNullOrWhiteSpace(hostMark) || model == null)
		{
			return;
		}
		try
		{
			string path = PrWigv9kJQp(hostMark) + ".json";
			string path2 = Path.Combine(V9SigBQsS92, path);
			string contents = JsonConvert.SerializeObject(model, Formatting.Indented);
			File.WriteAllText(path2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	public static SquarePileDetailModel Load(string hostMark)
	{
		if (string.IsNullOrWhiteSpace(hostMark))
		{
			return null;
		}
		try
		{
			string path = PrWigv9kJQp(hostMark) + ".json";
			string path2 = Path.Combine(V9SigBQsS92, path);
			if (File.Exists(path2))
			{
				return JsonConvert.DeserializeObject<SquarePileDetailModel>(File.ReadAllText(path2, Encoding.UTF8));
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static void lX2igRwbWGs(string string_2, object object_1)
	{
		if (string.IsNullOrWhiteSpace(string_2) || object_1 == null)
		{
			return;
		}
		try
		{
			string path = PrWigv9kJQp(string_2) + ".json";
			string path2 = Path.Combine(sFuigGxICxf, path);
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	public static SquarePileDetailModel LhaigJVk61R(string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			try
			{
				string path = PrWigv9kJQp(string_2) + ".json";
				string path2 = Path.Combine(sFuigGxICxf, path);
				if (File.Exists(path2))
				{
					return JsonConvert.DeserializeObject<SquarePileDetailModel>(File.ReadAllText(path2, Encoding.UTF8));
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public static IReadOnlyList<string> PhGigDQ1wZb()
	{
		try
		{
			if (Directory.Exists(sFuigGxICxf))
			{
				string[] files = Directory.GetFiles(sFuigGxICxf, "*.json");
				List<string> list = new List<string>();
				string[] array = files;
				foreach (string path in array)
				{
					list.Add(Path.GetFileNameWithoutExtension(path));
				}
				list.Sort();
				return list;
			}
			return Array.Empty<string>();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private static void eiJigbgUXH4()
	{
		try
		{
			foreach (KeyValuePair<string, SquarePileDetailModel> item in new Dictionary<string, SquarePileDetailModel>
			{
				["Cọc 200x200 - Đoạn Thân P1 (L=6m, 4D14)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 200 P-1",
					SegmentKind = SquarePileSegmentKind.BodyP1,
					WidthMm = 200.0,
					HeightMm = 200.0,
					LengthMm = 6000.0,
					CoverMm = 20.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 14.0,
					HasBottomEndMesh = true
				},
				["Cọc 200x200 - Đoạn Mũi P2 (L=7m, 4D14)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 200 P-2",
					SegmentKind = SquarePileSegmentKind.TipP2,
					WidthMm = 200.0,
					HeightMm = 200.0,
					LengthMm = 7000.0,
					CoverMm = 20.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 14.0,
					TipLengthMm = 300.0,
					CenterTipBarDiameterMm = 20.0,
					CenterTipBarLengthMm = 600.0
				},
				["Cọc 250x250 - Đoạn Thân P1 (L=6m, 4D16)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 250 P-1",
					SegmentKind = SquarePileSegmentKind.BodyP1,
					WidthMm = 250.0,
					HeightMm = 250.0,
					LengthMm = 6000.0,
					CoverMm = 25.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 16.0,
					HasBottomEndMesh = true
				},
				["Cọc 250x250 - Đoạn Mũi P2 (L=7m, 4D16)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 250 P-2",
					SegmentKind = SquarePileSegmentKind.TipP2,
					WidthMm = 250.0,
					HeightMm = 250.0,
					LengthMm = 7000.0,
					CoverMm = 25.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 16.0,
					TipLengthMm = 420.0,
					CenterTipBarDiameterMm = 22.0,
					CenterTipBarLengthMm = 750.0
				},
				["Cọc 300x300 - Đoạn Thân P1 (L=8m, 4D18)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 300 P-1",
					SegmentKind = SquarePileSegmentKind.BodyP1,
					WidthMm = 300.0,
					HeightMm = 300.0,
					LengthMm = 8000.0,
					CoverMm = 30.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 18.0,
					HasBottomEndMesh = true
				},
				["Cọc 300x300 - Đoạn Mũi P2 (L=8m, 4D18)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 300 P-2",
					SegmentKind = SquarePileSegmentKind.TipP2,
					WidthMm = 300.0,
					HeightMm = 300.0,
					LengthMm = 8000.0,
					CoverMm = 30.0,
					MainCornerBarCount = 4,
					MainBarDiameterMm = 18.0,
					TipLengthMm = 450.0,
					CenterTipBarDiameterMm = 25.0,
					CenterTipBarLengthMm = 750.0
				},
				["Cọc 350x350 - Đoạn Thân P1 (L=9m, 8D18)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 350 P-1",
					SegmentKind = SquarePileSegmentKind.BodyP1,
					WidthMm = 350.0,
					HeightMm = 350.0,
					LengthMm = 9000.0,
					CoverMm = 30.0,
					MainCornerBarCount = 4,
					MainSideBarCount = 4,
					MainBarDiameterMm = 18.0,
					HasBottomEndMesh = true
				},
				["Cọc 350x350 - Đoạn Mũi P2 (L=9m, 8D18)"] = new SquarePileDetailModel
				{
					HostMark = "Cọc 350 P-2",
					SegmentKind = SquarePileSegmentKind.TipP2,
					WidthMm = 350.0,
					HeightMm = 350.0,
					LengthMm = 9000.0,
					CoverMm = 30.0,
					MainCornerBarCount = 4,
					MainSideBarCount = 4,
					MainBarDiameterMm = 18.0,
					TipLengthMm = 500.0,
					CenterTipBarDiameterMm = 25.0,
					CenterTipBarLengthMm = 750.0
				}
			})
			{
				string path = PrWigv9kJQp(item.Key) + ".json";
				string path2 = Path.Combine(sFuigGxICxf, path);
				if (!File.Exists(path2))
				{
					SquarePileValidator.nP0iOEroWtH(item.Value);
					string contents = JsonConvert.SerializeObject(item.Value, Formatting.Indented);
					File.WriteAllText(path2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
		}
		catch
		{
		}
	}

	private static string PrWigv9kJQp(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return "Default";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char value in string_2)
		{
			if (Array.IndexOf(invalidFileNameChars, value) >= 0)
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	internal static bool a6IFqSQLjR2Y8qh6uiYr()
	{
		return VuH16iQLmXq4wYsvjIMv == null;
	}
}
