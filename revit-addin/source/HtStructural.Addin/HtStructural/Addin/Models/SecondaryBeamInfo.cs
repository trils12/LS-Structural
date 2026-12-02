using System.Text.Json.Serialization;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Models;

public class SecondaryBeamInfo
{
	private static object YiLG5OhkOBVk6NgZi30i;

	[JsonIgnore]
	public Element Element { get; set; }

	public double CenterParam { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public string Mark { get; set; }

	internal static bool PhbSnYhkqpWNlj5sOyAD()
	{
		return YiLG5OhkOBVk6NgZi30i == null;
	}
}
