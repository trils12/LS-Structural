using System.Text.Json.Serialization;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Models.V2;

public class SecondaryBeamInfo
{
	private static object TBcSn5hz2JQCwRvLHnwk;

	[JsonIgnore]
	public Element Element { get; set; }

	public double CenterParam { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public string Mark { get; set; }

	internal static bool t0umZuhzfFZfTWLZOrTu()
	{
		return TBcSn5hz2JQCwRvLHnwk == null;
	}
}
