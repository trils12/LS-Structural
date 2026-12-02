using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Services;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairProfileCatalog
{
	private sealed class zxIwiTJP1DFDTgHqh74h
	{
		public string Name;

		public SteelStairSectionKind Kind;

		public double H;

		public double B;

		public double Tw;

		public double Tf;

		public SteelStairCatalogUse[] IQ4JP7hlTNt;

		internal static object f8Q8YX2AIqi5nZLEeFUL;

		internal static bool OeR0Mw2AyXaoVvZ7qjSV()
		{
			return f8Q8YX2AIqi5nZLEeFUL == null;
		}
	}

	public const string Prefix = "HTCAT:";

	private static readonly SteelStairCatalogUse oKXepi1t7TH;

	private static readonly SteelStairCatalogUse QjnepeeMcRV;

	private static readonly SteelStairCatalogUse JBlepl5pBVu;

	private static readonly List<zxIwiTJP1DFDTgHqh74h> ITSepM6EigK;

	internal static object onJi8HQRrwv82PWfEl6q;

	private static zxIwiTJP1DFDTgHqh74h E(string name, SteelStairSectionKind kind, double h, double b, double tw, double tf, params SteelStairCatalogUse[] uses)
	{
		return new zxIwiTJP1DFDTgHqh74h
		{
			Name = name,
			Kind = kind,
			H = h,
			B = b,
			Tw = tw,
			Tf = tf,
			IQ4JP7hlTNt = uses
		};
	}

	public static string gqXepHArteN(SteelStairCatalogUse steelStairCatalogUse_3)
	{
		return steelStairCatalogUse_3 switch
		{
			SteelStairCatalogUse.Beam => "I200x100x5.5x8", 
			SteelStairCatalogUse.Column => "H150x150x7x10", 
			_ => "C200x80x7.5x11", 
		};
	}

	public static IEnumerable<SteelStairProfileReference> lbkepUttJdD(SteelStairCatalogUse steelStairCatalogUse_3)
	{
		return ITSepM6EigK.Where((zxIwiTJP1DFDTgHqh74h e) => Enumerable.Contains(e.IQ4JP7hlTNt, steelStairCatalogUse_3)).Select((Func<zxIwiTJP1DFDTgHqh74h, SteelStairProfileReference>)((zxIwiTJP1DFDTgHqh74h e) => VSsepCBucYd((string)(object)e)));
	}

	public static bool xc1epLkWU7S(SteelStairProfileReference steelStairProfileReference_0)
	{
		if (steelStairProfileReference_0 == null || steelStairProfileReference_0.UniqueId == null)
		{
			return false;
		}
		return steelStairProfileReference_0.UniqueId.StartsWith("HTCAT:", StringComparison.Ordinal);
	}

	private static SteelStairProfileReference VSsepCBucYd(string string_0)
	{
		return new SteelStairProfileReference
		{
			UniqueId = "HTCAT:" + ((zxIwiTJP1DFDTgHqh74h)(object)string_0).Name,
			FamilyName = "Thép hình mẫu",
			TypeName = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).Name,
			SectionKind = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).Kind,
			SectionHeightMm = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).H,
			SectionWidthMm = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).B,
			WebThicknessMm = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).Tw,
			FlangeThicknessMm = ((zxIwiTJP1DFDTgHqh74h)(object)string_0).Tf
		};
	}

	static StairProfileCatalog()
	{
		oKXepi1t7TH = SteelStairCatalogUse.Column;
		QjnepeeMcRV = SteelStairCatalogUse.Beam;
		JBlepl5pBVu = SteelStairCatalogUse.Stringer;
		ITSepM6EigK = new List<zxIwiTJP1DFDTgHqh74h>
		{
			E("H100x100x6x8", SteelStairSectionKind.IShape, 100.0, 100.0, 6.0, 8.0, oKXepi1t7TH, QjnepeeMcRV),
			E("H125x125x6.5x9", SteelStairSectionKind.IShape, 125.0, 125.0, 6.5, 9.0, oKXepi1t7TH, QjnepeeMcRV),
			E("H150x150x7x10", SteelStairSectionKind.IShape, 150.0, 150.0, 7.0, 10.0, oKXepi1t7TH, QjnepeeMcRV),
			E("H175x175x7.5x11", SteelStairSectionKind.IShape, 175.0, 175.0, 7.5, 11.0, oKXepi1t7TH),
			E("H200x200x8x12", SteelStairSectionKind.IShape, 200.0, 200.0, 8.0, 12.0, oKXepi1t7TH),
			E("I150x75x5x7", SteelStairSectionKind.IShape, 150.0, 75.0, 5.0, 7.0, QjnepeeMcRV),
			E("I200x100x5.5x8", SteelStairSectionKind.IShape, 200.0, 100.0, 5.5, 8.0, QjnepeeMcRV, JBlepl5pBVu),
			E("I250x125x6x9", SteelStairSectionKind.IShape, 250.0, 125.0, 6.0, 9.0, QjnepeeMcRV, JBlepl5pBVu),
			E("C100x50x5x7.5", SteelStairSectionKind.Channel, 100.0, 50.0, 5.0, 7.5, QjnepeeMcRV),
			E("C125x65x6x8", SteelStairSectionKind.Channel, 125.0, 65.0, 6.0, 8.0, QjnepeeMcRV),
			E("C150x75x6.5x10", SteelStairSectionKind.Channel, 150.0, 75.0, 6.5, 10.0, QjnepeeMcRV, JBlepl5pBVu),
			E("C180x75x7x10.5", SteelStairSectionKind.Channel, 180.0, 75.0, 7.0, 10.5, QjnepeeMcRV, JBlepl5pBVu),
			E("C200x80x7.5x11", SteelStairSectionKind.Channel, 200.0, 80.0, 7.5, 11.0, QjnepeeMcRV, JBlepl5pBVu),
			E("C250x90x9x13", SteelStairSectionKind.Channel, 250.0, 90.0, 9.0, 13.0, JBlepl5pBVu),
			E("SHS100x100x4", SteelStairSectionKind.Hollow, 100.0, 100.0, 4.0, 4.0, oKXepi1t7TH, QjnepeeMcRV),
			E("SHS125x125x5", SteelStairSectionKind.Hollow, 125.0, 125.0, 5.0, 5.0, oKXepi1t7TH),
			E("SHS150x150x5", SteelStairSectionKind.Hollow, 150.0, 150.0, 5.0, 5.0, oKXepi1t7TH),
			E("SHS150x150x6", SteelStairSectionKind.Hollow, 150.0, 150.0, 6.0, 6.0, oKXepi1t7TH),
			E("SHS200x200x6", SteelStairSectionKind.Hollow, 200.0, 200.0, 6.0, 6.0, oKXepi1t7TH),
			E("RHS150x100x4", SteelStairSectionKind.Hollow, 150.0, 100.0, 4.0, 4.0, QjnepeeMcRV, JBlepl5pBVu),
			E("RHS200x100x5", SteelStairSectionKind.Hollow, 200.0, 100.0, 5.0, 5.0, QjnepeeMcRV, JBlepl5pBVu),
			E("PL200x10", SteelStairSectionKind.Rectangle, 200.0, 10.0, 10.0, 10.0, JBlepl5pBVu),
			E("PL250x12", SteelStairSectionKind.Rectangle, 250.0, 12.0, 12.0, 12.0, JBlepl5pBVu)
		};
	}

	internal static bool IvhEhKQRXinw7U8y1I9j()
	{
		return onJi8HQRrwv82PWfEl6q == null;
	}
}
