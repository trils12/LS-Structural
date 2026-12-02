using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin;

public class GuideVideo
{
	[CompilerGenerated]
	private string DhqnK0cdtMc = Guid.NewGuid().ToString();

	[CompilerGenerated]
	private string hJ3nK2pSqbS = string.Empty;

	[CompilerGenerated]
	private string CygnKfyg5Wv = string.Empty;

	[CompilerGenerated]
	private string zx5nKI8mE78 = string.Empty;

	[CompilerGenerated]
	private DateTime hJdnKyYusG0 = DateTime.Now;

	[CompilerGenerated]
	private DateTime? y9enKSmWiUF;

	private static object kh8ghphtiwSSXrDk2DXu;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return DhqnK0cdtMc;
		}
		[CompilerGenerated]
		set
		{
			DhqnK0cdtMc = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return hJ3nK2pSqbS;
		}
		[CompilerGenerated]
		set
		{
			hJ3nK2pSqbS = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return CygnKfyg5Wv;
		}
		[CompilerGenerated]
		set
		{
			CygnKfyg5Wv = value;
		}
	}

	public string YoutubeUrl
	{
		[CompilerGenerated]
		get
		{
			return zx5nKI8mE78;
		}
		[CompilerGenerated]
		set
		{
			zx5nKI8mE78 = value;
		}
	}

	public DateTime CreatedDate
	{
		[CompilerGenerated]
		get
		{
			return hJdnKyYusG0;
		}
		[CompilerGenerated]
		set
		{
			hJdnKyYusG0 = value;
		}
	}

	public DateTime? UpdatedDate
	{
		[CompilerGenerated]
		get
		{
			return y9enKSmWiUF;
		}
		[CompilerGenerated]
		set
		{
			y9enKSmWiUF = value;
		}
	}

	public string C7AnK6lPIVy()
	{
		if (string.IsNullOrWhiteSpace(YoutubeUrl))
		{
			return string.Empty;
		}
		try
		{
			Uri uri = new Uri(YoutubeUrl);
			if (uri.Host.Contains("youtube.com"))
			{
				string query = uri.Query;
				if (query.Contains("v="))
				{
					string text = query.Substring(query.IndexOf("v=") + 2);
					int num = text.IndexOf('&');
					return (num > 0) ? text.Substring(0, num) : text;
				}
			}
			if (uri.Host.Contains("youtu.be"))
			{
				return uri.AbsolutePath.TrimStart('/');
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	public string rkFnKrVec4b()
	{
		string text = C7AnK6lPIVy();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return "https://www.youtube.com/embed/" + text;
		}
		return string.Empty;
	}

	public string kDdnKX7XfuU()
	{
		string text = C7AnK6lPIVy();
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		return "https://www.youtube.com/watch?v=" + text;
	}

	internal static bool eC3caqhtegLmWXS7i1Xg()
	{
		return kh8ghphtiwSSXrDk2DXu == null;
	}
}
