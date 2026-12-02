using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class EstimationRow
{
	[CompilerGenerated]
	private int wIpnmMCFDu9;

	[CompilerGenerated]
	private int? rolnm9FiHhj;

	[CompilerGenerated]
	private string rZ0nmx7mYqH = string.Empty;

	[CompilerGenerated]
	private string NH4nmmivarN = string.Empty;

	[CompilerGenerated]
	private string QwZnmjOC7G2 = string.Empty;

	[CompilerGenerated]
	private int tJ0nmNIq888;

	[CompilerGenerated]
	private bool cXxnmcqwefZ;

	private string hVenmT80rpG = string.Empty;

	private bool AGQnm3luWt3;

	private double NPZnmZeI4JU;

	private double tkJnmP5SfPU;

	private double KionmRINH2M;

	private double q8HnmJVKdmn;

	[CompilerGenerated]
	private double oL8nmDAY54I;

	[CompilerGenerated]
	private double FrTnmbRl8ha;

	[CompilerGenerated]
	private string mNqnmvhFxtr = string.Empty;

	private static object SJ3CdJhKV3fXtki65xON;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return wIpnmMCFDu9;
		}
		[CompilerGenerated]
		set
		{
			wIpnmMCFDu9 = value;
		}
	}

	public int? WorkCodeId
	{
		[CompilerGenerated]
		get
		{
			return rolnm9FiHhj;
		}
		[CompilerGenerated]
		set
		{
			rolnm9FiHhj = value;
		}
	}

	public string WorkCode
	{
		[CompilerGenerated]
		get
		{
			return rZ0nmx7mYqH;
		}
		[CompilerGenerated]
		set
		{
			rZ0nmx7mYqH = value;
		}
	}

	public string WorkItemName
	{
		[CompilerGenerated]
		get
		{
			return NH4nmmivarN;
		}
		[CompilerGenerated]
		set
		{
			NH4nmmivarN = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return QwZnmjOC7G2;
		}
		[CompilerGenerated]
		set
		{
			QwZnmjOC7G2 = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return tJ0nmNIq888;
		}
		[CompilerGenerated]
		set
		{
			tJ0nmNIq888 = value;
		}
	}

	public bool IsHeader
	{
		[CompilerGenerated]
		get
		{
			return cXxnmcqwefZ;
		}
		[CompilerGenerated]
		set
		{
			cXxnmcqwefZ = value;
		}
	}

	public string Dimensions
	{
		get
		{
			return hVenmT80rpG;
		}
		set
		{
			if (hVenmT80rpG != value)
			{
				hVenmT80rpG = value;
				if (!AGQnm3luWt3)
				{
					TpjnmeXIVVd();
				}
			}
		}
	}

	public double Length
	{
		get
		{
			return NPZnmZeI4JU;
		}
		set
		{
			if (NPZnmZeI4JU != value)
			{
				NPZnmZeI4JU = value;
				wYinmluL9Qr();
			}
		}
	}

	public double Width
	{
		get
		{
			return tkJnmP5SfPU;
		}
		set
		{
			if (tkJnmP5SfPU != value)
			{
				tkJnmP5SfPU = value;
				wYinmluL9Qr();
			}
		}
	}

	public double Height
	{
		get
		{
			return KionmRINH2M;
		}
		set
		{
			if (KionmRINH2M != value)
			{
				KionmRINH2M = value;
				wYinmluL9Qr();
			}
		}
	}

	public double Thickness
	{
		get
		{
			return q8HnmJVKdmn;
		}
		set
		{
			if (q8HnmJVKdmn != value)
			{
				q8HnmJVKdmn = value;
				wYinmluL9Qr();
			}
		}
	}

	public double PerPart
	{
		[CompilerGenerated]
		get
		{
			return oL8nmDAY54I;
		}
		[CompilerGenerated]
		set
		{
			oL8nmDAY54I = value;
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return FrTnmbRl8ha;
		}
		[CompilerGenerated]
		set
		{
			FrTnmbRl8ha = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return mNqnmvhFxtr;
		}
		[CompilerGenerated]
		set
		{
			mNqnmvhFxtr = value;
		}
	}

	private void TpjnmeXIVVd()
	{
		AGQnm3luWt3 = true;
		try
		{
			NPZnmZeI4JU = 0.0;
			tkJnmP5SfPU = 0.0;
			KionmRINH2M = 0.0;
			q8HnmJVKdmn = 0.0;
			if (!string.IsNullOrWhiteSpace(hVenmT80rpG))
			{
				string[] array = hVenmT80rpG.ToLower().Replace("x", "|").Replace("*", "|")
					.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length >= 1)
				{
					double.TryParse(array[0].Trim(), out NPZnmZeI4JU);
				}
				if (array.Length >= 2)
				{
					double.TryParse(array[1].Trim(), out tkJnmP5SfPU);
				}
				if (array.Length >= 3)
				{
					double.TryParse(array[2].Trim(), out KionmRINH2M);
				}
				if (array.Length >= 4)
				{
					double.TryParse(array[3].Trim(), out q8HnmJVKdmn);
				}
			}
		}
		finally
		{
			AGQnm3luWt3 = false;
		}
	}

	private void wYinmluL9Qr()
	{
		if (AGQnm3luWt3)
		{
			return;
		}
		AGQnm3luWt3 = true;
		try
		{
			List<string> list = new List<string>();
			list.Add(NPZnmZeI4JU.ToString());
			if (tkJnmP5SfPU != 0.0 || KionmRINH2M != 0.0 || q8HnmJVKdmn != 0.0)
			{
				list.Add(tkJnmP5SfPU.ToString());
			}
			if (KionmRINH2M != 0.0 || q8HnmJVKdmn != 0.0)
			{
				list.Add(KionmRINH2M.ToString());
			}
			if (q8HnmJVKdmn != 0.0)
			{
				list.Add(q8HnmJVKdmn.ToString());
			}
			hVenmT80rpG = string.Join("x", list);
		}
		finally
		{
			AGQnm3luWt3 = false;
		}
	}

	internal static bool hVFQ4ahKncQIp7KZ8oXp()
	{
		return SJ3CdJhKV3fXtki65xON == null;
	}
}
