using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairMarkAssigner
{
	internal static object FvOxrjQP03kw1jbB4VtH;

	public static string Prefix(StairPartRole role)
	{
		switch (role)
		{
		case StairPartRole.ToePlate:
			return "LC";
		case StairPartRole.Column:
			return "C";
		case StairPartRole.EdgeBeam:
		case StairPartRole.OuterBeam:
		case StairPartRole.InnerBeam:
		case StairPartRole.MidBeam:
			return "D";
		case StairPartRole.Stringer:
			return "X";
		case StairPartRole.Tread:
			return "B";
		case StairPartRole.TreadCleat:
			return "L";
		case StairPartRole.LandingPlate:
			return "S";
		case StairPartRole.RailingPost:
			return "LC";
		case StairPartRole.Handrail:
			return "TV";
		case StairPartRole.Bolt:
			return "BL";
		case StairPartRole.AnchorBolt:
			return "BN";
		case StairPartRole.BentCleat:
			return "K";
		case StairPartRole.BentSeat:
			return "G";
		case StairPartRole.ChemAnchor:
			return "BH";
		case StairPartRole.TreadFill:
			return "BT";
		case StairPartRole.Brace:
			return "GC";
		case StairPartRole.SlabSeat:
			return "L";
		case StairPartRole.RailingInfill:
			return "LC";
		default:
			return "BM";
		}
	}

	public static void Assign(StairSolidModel model)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (StairPart item in from p in model.Parts
			orderby tMFeADHDmlh(p.Role), model.Parts.IndexOf(p)
			select p)
		{
			string text = Prefix(item.Role);
			string key = text + "|" + item.Signature;
			if (!dictionary2.TryGetValue(key, out var value))
			{
				dictionary.TryGetValue(text, out var value2);
				value2 = (dictionary[text] = value2 + 1);
				value = (dictionary2[key] = text + value2.ToString(CultureInfo.InvariantCulture));
			}
			item.Mark = value;
		}
		int num2 = 0;
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (StairJoint item2 in from j in model.Joints
			orderby u2AeAJ6OXCE(j.Type), model.Joints.IndexOf(j)
			select j)
		{
			if (!dictionary3.TryGetValue(item2.Signature, out var value3))
			{
				num2++;
				value3 = "LK" + num2.ToString(CultureInfo.InvariantCulture);
				dictionary3[item2.Signature] = value3;
			}
			item2.Mark = value3;
		}
	}

	private static int u2AeAJ6OXCE(StairJointType stairJointType_0)
	{
		return stairJointType_0 switch
		{
			StairJointType.SlabEdgeSeat => 3, 
			StairJointType.ColumnBase => 0, 
			StairJointType.BeamToColumnFlange => 1, 
			StairJointType.BeamToColumnWeb => 2, 
			StairJointType.BeamToBeam => 3, 
			StairJointType.StringerToBeam => 4, 
			StairJointType.StringerEndPlate => 5, 
			StairJointType.StringerCleat => 6, 
			StairJointType.StringerBentSeat => 7, 
			StairJointType.StringerKink => 7, 
			StairJointType.BeamToWall => 3, 
			StairJointType.StringerBase => 8, 
			StairJointType.TreadCleat => 9, 
			StairJointType.PostBase => 10, 
			StairJointType.ColumnSplice => 0, 
			StairJointType.BraceEnd => 1, 
			StairJointType.BraceCross => 1, 
			_ => (int)(20 + stairJointType_0), 
		};
	}

	private static int tMFeADHDmlh(StairPartRole stairPartRole_0)
	{
		return stairPartRole_0 switch
		{
			StairPartRole.Stringer => 5, 
			StairPartRole.Column => 0, 
			StairPartRole.EdgeBeam => 1, 
			StairPartRole.OuterBeam => 2, 
			StairPartRole.InnerBeam => 3, 
			StairPartRole.MidBeam => 4, 
			_ => (int)(10 + stairPartRole_0), 
		};
	}

	internal static bool DVnWMrQP2qSW6gFg45Z1()
	{
		return FvOxrjQP03kw1jbB4VtH == null;
	}
}
