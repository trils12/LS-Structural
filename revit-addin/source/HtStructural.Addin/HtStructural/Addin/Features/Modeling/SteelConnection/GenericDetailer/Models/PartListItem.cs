using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class PartListItem
{
	[CompilerGenerated]
	private readonly string tXxMPiGIDa3;

	[CompilerGenerated]
	private readonly string bJ2MPexbIup;

	[CompilerGenerated]
	private readonly string USPMPlsclqQ;

	[CompilerGenerated]
	private readonly string SYcMPMdG9P4;

	[CompilerGenerated]
	private readonly string hwhMP9g6wmM;

	[CompilerGenerated]
	private readonly double arbMPxMFft3;

	[CompilerGenerated]
	private readonly double ydmMPmTAiQ8;

	[CompilerGenerated]
	private readonly string qe1MPjiWoMr;

	[CompilerGenerated]
	private readonly Brush I6wMPNJabY1;

	internal static object mIAlcrQWXksjHE0V3vwS;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return tXxMPiGIDa3;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return bJ2MPexbIup;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return USPMPlsclqQ;
		}
	}

	public string Profile
	{
		[CompilerGenerated]
		get
		{
			return SYcMPMdG9P4;
		}
	}

	public string Material
	{
		[CompilerGenerated]
		get
		{
			return hwhMP9g6wmM;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return arbMPxMFft3;
		}
	}

	public double WeightKg
	{
		[CompilerGenerated]
		get
		{
			return ydmMPmTAiQ8;
		}
	}

	public string Source
	{
		[CompilerGenerated]
		get
		{
			return qe1MPjiWoMr;
		}
	}

	public Brush RoleBrush
	{
		[CompilerGenerated]
		get
		{
			return I6wMPNJabY1;
		}
	}

	public PartListItem(HtPart htPart_0)
	{
		tXxMPiGIDa3 = htPart_0.Id;
		bJ2MPexbIup = htPart_0.Mark;
		USPMPlsclqQ = PartRoleDisplay.Display(htPart_0.Role);
		HtISection? section = htPart_0.Section;
		object obj;
		if (section == null)
		{
			obj = null;
		}
		else
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_0045;
			}
		}
		obj = "-";
		goto IL_0045;
		IL_0063:
		object obj2;
		hwhMP9g6wmM = (string)obj2;
		arbMPxMFft3 = Math.Round(htPart_0.LengthMm, 0);
		ydmMPmTAiQ8 = Math.Round(htPart_0.WeightKg, 1);
		qe1MPjiWoMr = ((!string.IsNullOrEmpty(htPart_0.SourceId)) ? "Generator" : ((!htPart_0.Id.StartsWith("U:", StringComparison.Ordinal)) ? "Sửa tay" : "Tạo tay"));
		SolidColorBrush solidColorBrush = new SolidColorBrush(HtSteelViewport3D.f66MbUKDRqN(htPart_0.Role));
		((Freezable)solidColorBrush).Freeze();
		I6wMPNJabY1 = solidColorBrush;
		return;
		IL_0045:
		SYcMPMdG9P4 = (string)obj;
		HtISection? section2 = htPart_0.Section;
		if (section2 != null)
		{
			obj2 = section2.Material;
			if (obj2 != null)
			{
				goto IL_0063;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "-";
		goto IL_0063;
	}

	internal static bool mB0fWNQW00SRKUKkGcm7()
	{
		return mIAlcrQWXksjHE0V3vwS == null;
	}
}
