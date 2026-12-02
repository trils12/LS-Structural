using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamSupportNode : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string upeNrTOGvnk = Guid.NewGuid().ToString();

	[CompilerGenerated]
	private double FwWNr3TcSOA;

	[CompilerGenerated]
	private string Y8wNrZVKIdT = string.Empty;

	[CompilerGenerated]
	private string UwvNrPeyus6 = "BEAM";

	private string bs4NrRYEd4n = "SUPPORT";

	[CompilerGenerated]
	private string wLjNrJbsBMG = "SUPPORT";

	[CompilerGenerated]
	private bool cjVNrDDyjCl;

	[CompilerGenerated]
	private string dMaNrbjgULX = string.Empty;

	[CompilerGenerated]
	private int pB7NrvA0TP7;

	[CompilerGenerated]
	private double uZsNrBIZVvs;

	[CompilerGenerated]
	private double LEKNrGeEppj;

	internal static object D5y9ol6k4Jeb8AijQZKt;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return upeNrTOGvnk;
		}
		[CompilerGenerated]
		set
		{
			upeNrTOGvnk = value;
		}
	}

	public double PositionM
	{
		[CompilerGenerated]
		get
		{
			return FwWNr3TcSOA;
		}
		[CompilerGenerated]
		set
		{
			FwWNr3TcSOA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Y8wNrZVKIdT;
		}
		[CompilerGenerated]
		set
		{
			Y8wNrZVKIdT = value;
		}
	}

	public string NodeType
	{
		[CompilerGenerated]
		get
		{
			return UwvNrPeyus6;
		}
		[CompilerGenerated]
		set
		{
			UwvNrPeyus6 = value;
		}
	}

	public string NodeTypeDisplay => NodeType switch
	{
		"WALL" => "Vách", 
		"PLANTING_COLUMN" => "Cột cấy", 
		"FREE_TIP" => "Đầu thừa", 
		"COLUMN" => "Cột", 
		"BEAM" => "Dầm", 
		_ => NodeType, 
	};

	public string Role
	{
		get
		{
			return bs4NrRYEd4n;
		}
		set
		{
			if (bs4NrRYEd4n != value)
			{
				bs4NrRYEd4n = value;
				omuNrc6okF3("Role");
				omuNrc6okF3("RoleDisplay");
				omuNrc6okF3("ActionDisplay");
			}
		}
	}

	public string DefaultRole
	{
		[CompilerGenerated]
		get
		{
			return wLjNrJbsBMG;
		}
		[CompilerGenerated]
		set
		{
			wLjNrJbsBMG = value;
		}
	}

	public bool IsLocked
	{
		[CompilerGenerated]
		get
		{
			return cjVNrDDyjCl;
		}
		[CompilerGenerated]
		set
		{
			cjVNrDDyjCl = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return dMaNrbjgULX;
		}
		[CompilerGenerated]
		set
		{
			dMaNrbjgULX = value;
		}
	}

	public int IntersectingElementId
	{
		[CompilerGenerated]
		get
		{
			return pB7NrvA0TP7;
		}
		[CompilerGenerated]
		set
		{
			pB7NrvA0TP7 = value;
		}
	}

	public string RoleDisplay
	{
		get
		{
			if (Role == "CANTILEVER")
			{
				return "Console";
			}
			if (!(Role == "SECONDARY"))
			{
				if (Role == "DELETED")
				{
					return "Đã xóa";
				}
				if (NodeType == "COLUMN" || NodeType == "PLANTING_COLUMN")
				{
					return "Gối cột";
				}
				if (!(NodeType == "WALL"))
				{
					return "Gối dầm";
				}
				return "Gối vách";
			}
			if (NodeType == "COLUMN" || NodeType == "PLANTING_COLUMN")
			{
				return "Cột cấy (đai treo)";
			}
			return "Dầm phụ";
		}
	}

	public string ActionDisplay
	{
		get
		{
			if (Role == "SUPPORT")
			{
				if (NodeType == "COLUMN" || NodeType == "PLANTING_COLUMN")
				{
					return "Chuyển cột cấy";
				}
				return "Hạ dầm phụ";
			}
			if (NodeType == "COLUMN" || NodeType == "PLANTING_COLUMN")
			{
				return "Nâng thành gối";
			}
			return "Nâng làm gối";
		}
	}

	public bool IsColumnType
	{
		get
		{
			if (!(NodeType == "COLUMN"))
			{
				return NodeType == "PLANTING_COLUMN";
			}
			return true;
		}
	}

	public double ScreenX
	{
		[CompilerGenerated]
		get
		{
			return uZsNrBIZVvs;
		}
		[CompilerGenerated]
		set
		{
			uZsNrBIZVvs = value;
		}
	}

	public double ScreenY
	{
		[CompilerGenerated]
		get
		{
			return LEKNrGeEppj;
		}
		[CompilerGenerated]
		set
		{
			LEKNrGeEppj = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void omuNrc6okF3([CallerMemberName] string? propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool VQ6wAe6koGgydu823rxy()
	{
		return D5y9ol6k4Jeb8AijQZKt == null;
	}
}
