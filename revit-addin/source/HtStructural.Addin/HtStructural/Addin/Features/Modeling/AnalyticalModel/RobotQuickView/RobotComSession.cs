using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public sealed class RobotComSession : IDisposable
{
	private static readonly object iWjjdspnFjQ;

	private static RobotComSession XYdjdH1v3qg;

	private RobotComConnection f7AjdUm4ZPc;

	[CompilerGenerated]
	private string JRLjdLaM0UF;

	internal static object hnbUHS61EZ2hbRtvIJsr;

	public static RobotComSession Instance
	{
		get
		{
			lock (iWjjdspnFjQ)
			{
				return XYdjdH1v3qg ?? (XYdjdH1v3qg = new RobotComSession());
			}
		}
	}

	public string LastError
	{
		[CompilerGenerated]
		get
		{
			return JRLjdLaM0UF;
		}
		[CompilerGenerated]
		private set
		{
			JRLjdLaM0UF = value;
		}
	}

	public bool IsAlive
	{
		get
		{
			if (f7AjdUm4ZPc == null || !f7AjdUm4ZPc.IsConnected)
			{
				return false;
			}
			return PbhjYtL35Kj();
		}
	}

	public RobotComConnection Com => f7AjdUm4ZPc;

	public object Project
	{
		get
		{
			if (f7AjdUm4ZPc == null)
			{
				return null;
			}
			return f7AjdUm4ZPc.Get(f7AjdUm4ZPc.App, "Project");
		}
	}

	private RobotComSession()
	{
	}

	public bool akljYpUfpB8()
	{
		if (f7AjdUm4ZPc != null && f7AjdUm4ZPc.IsConnected && PbhjYtL35Kj())
		{
			return true;
		}
		yFajYzHCluE();
		f7AjdUm4ZPc = new RobotComConnection();
		if (!f7AjdUm4ZPc.Connect())
		{
			LastError = f7AjdUm4ZPc.LastError;
			yFajYzHCluE();
			return false;
		}
		LogHelper.Log("[QuickView] Da ket noi Robot, phien duoc giu lai cho cac lenh sau.");
		return true;
	}

	private bool PbhjYtL35Kj()
	{
		try
		{
			object obj = f7AjdUm4ZPc.Get(f7AjdUm4ZPc.App, "Project");
			if (obj == null)
			{
				return false;
			}
			return f7AjdUm4ZPc.Get(obj, "IsActive") != null;
		}
		catch
		{
			return false;
		}
	}

	private void yFajYzHCluE()
	{
		if (f7AjdUm4ZPc != null)
		{
			try
			{
				f7AjdUm4ZPc.Dispose();
			}
			catch
			{
			}
			f7AjdUm4ZPc = null;
		}
	}

	public object uZGjdVvUT0B(out object object_2)
	{
		object_2 = null;
		object project = Project;
		if (project != null)
		{
			object_2 = f7AjdUm4ZPc.Get(project, "ViewMngr");
			if (object_2 == null)
			{
				return null;
			}
			object obj = f7AjdUm4ZPc.Get(object_2, "ViewCount");
			int num = 0;
			if (obj != null)
			{
				try
				{
					num = Convert.ToInt32(obj);
				}
				catch
				{
				}
			}
			if (num == 0)
			{
				return null;
			}
			for (int i = 1; i <= num; i++)
			{
				object obj3 = f7AjdUm4ZPc.iPnm8BEC5XZ(object_2, "GetView", i);
				if (obj3 == null)
				{
					continue;
				}
				object obj4 = f7AjdUm4ZPc.Get(obj3, "Window");
				if (obj4 != null)
				{
					object obj5 = f7AjdUm4ZPc.Get(obj4, "IsActive");
					if (obj5 == null)
					{
						continue;
					}
					try
					{
						if (!Convert.ToBoolean(obj5))
						{
							continue;
						}
						return obj3;
					}
					catch
					{
					}
					continue;
				}
				object obj7 = f7AjdUm4ZPc.Get(obj3, "Visible");
				if (obj7 == null)
				{
					continue;
				}
				try
				{
					if (Convert.ToBoolean(obj7))
					{
						return obj3;
					}
				}
				catch
				{
				}
			}
			return f7AjdUm4ZPc.iPnm8BEC5XZ(object_2, "GetView", 1);
		}
		return null;
	}

	public void Dispose()
	{
		yFajYzHCluE();
		lock (iWjjdspnFjQ)
		{
			if (XYdjdH1v3qg == this)
			{
				XYdjdH1v3qg = null;
			}
		}
	}

	public static void coJjdnlWIZ7()
	{
		lock (iWjjdspnFjQ)
		{
			XYdjdH1v3qg?.yFajYzHCluE();
			XYdjdH1v3qg = null;
		}
	}

	static RobotComSession()
	{
		iWjjdspnFjQ = new object();
	}

	internal static bool D3srxB614OgEpw2KRTa1()
	{
		return hnbUHS61EZ2hbRtvIJsr == null;
	}
}
