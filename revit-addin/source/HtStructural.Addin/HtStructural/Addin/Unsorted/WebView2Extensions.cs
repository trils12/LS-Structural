using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace HtStructural.Addin.Unsorted;

public static class WebView2Extensions
{
	private static object jyx5TrwsDiUI3wMmVQb2;

	public static async Task IMGntIsfEMF(this WebView2 webView2_0)
	{
		try
		{
			string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural.RevitCourse");
			await webView2_0.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null, userDataFolder));
		}
		catch (Exception)
		{
		}
	}

	internal static bool TBL2w6wsbD2wrV9IBSiX()
	{
		return jyx5TrwsDiUI3wMmVQb2 == null;
	}
}
