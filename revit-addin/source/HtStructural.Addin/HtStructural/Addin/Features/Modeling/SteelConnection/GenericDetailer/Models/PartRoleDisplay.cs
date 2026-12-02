namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class PartRoleDisplay
{
	private static object Vm2367QWgxnTHjp6IoB0;

	public static string Display(object role)
	{
		string text = (string)(role ?? string.Empty);
		if (text != null)
		{
			switch (text.Length)
			{
			case 9:
				switch (text[0])
				{
				case 'C':
					goto IL_00f5;
				case 'A':
					if (text == "Auxiliary")
					{
						return "Cấu kiện phụ";
					}
					break;
				case 'M':
					goto IL_01f4;
				case 'B':
					if (text == "BoltGroup")
					{
						return "Bu lông / Neo";
					}
					break;
				}
				break;
			case 6:
				switch (text[0])
				{
				case 'S':
					if (text == "SagRod")
					{
						return "Ty giằng";
					}
					break;
				case 'P':
					if (text == "Purlin")
					{
						return "Xà gồ mái";
					}
					break;
				case 'C':
					if (text == "Column")
					{
						return "Cột chính";
					}
					break;
				case 'R':
					if (text == "Rafter")
					{
						return "Kèo mái";
					}
					break;
				}
				break;
			case 8:
			{
				char c = text[1];
				if (c == 'i')
				{
					if (text == "TieStrut")
					{
						return "Thanh chống dọc";
					}
				}
				else if (c == 'k')
				{
					if (text == "Skylight")
					{
						return "Cửa trời";
					}
				}
				else if (c == 'r' && text == "TrussWeb")
				{
					return "Thanh bụng dàn";
				}
				break;
			}
			case 11:
				if (text == "GableColumn")
				{
					return "Cột đầu hồi";
				}
				break;
			case 7:
				if (text == "Bracing")
				{
					return "Giằng mái / cột";
				}
				break;
			case 15:
				if (text == "MezzanineColumn")
				{
					return "Cột sàn lửng";
				}
				break;
			case 16:
				if (text == "TrussBottomChord")
				{
					return "Cánh dưới dàn";
				}
				break;
			case 5:
			{
				char c = text[0];
				if (c != 'C')
				{
					if (c == 'P' && text == "Plate")
					{
						return "Bản mã";
					}
					break;
				}
				if (!(text == "Crane"))
				{
					break;
				}
				goto IL_00cc;
			}
			case 13:
			{
				char c = text[0];
				if (c != 'M')
				{
					if (c != 'T' || !(text == "TrussTopChord"))
					{
						break;
					}
					return "Cánh trên dàn";
				}
				if (!(text == "MezzanineBeam"))
				{
					break;
				}
				goto IL_0205;
			}
			case 4:
			{
				char c = text[0];
				if (c != 'B')
				{
					if (c == 'G')
					{
						if (text == "Girt")
						{
							return "Xà gồ tường";
						}
					}
					else if (c == 'W' && text == "Weld")
					{
						return "Đường hàn";
					}
				}
				else if (text == "Beam")
				{
					return "Dầm chính";
				}
				break;
			}
			case 3:
				{
					if (text == "Tie")
					{
						return "Thanh căng";
					}
					break;
				}
				IL_00cc:
				return "Dầm cầu trục";
				IL_01f4:
				if (!(text == "Mezzanine"))
				{
					break;
				}
				goto IL_0205;
				IL_00f5:
				if (!(text == "CraneBeam"))
				{
					break;
				}
				goto IL_00cc;
				IL_0205:
				return "Dầm sàn lửng";
			}
		}
		return (string)(role ?? string.Empty);
	}

	internal static bool wGW75mQWaQDayRMnmwLn()
	{
		return Vm2367QWgxnTHjp6IoB0 == null;
	}
}
