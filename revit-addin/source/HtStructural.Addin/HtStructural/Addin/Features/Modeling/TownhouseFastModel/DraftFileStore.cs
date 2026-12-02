using System;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftFileStore
{
	private static readonly UTF8Encoding L8KldoWu0fj;

	private readonly DraftJsonSerializer A1eldku0WEt;

	private static object qxEm2mQf8SD07GvAFeZN;

	public DraftFileStore(DraftJsonSerializer? draftJsonSerializer_1 = null)
	{
		A1eldku0WEt = draftJsonSerializer_1 ?? new DraftJsonSerializer();
	}

	public void Smyld4D9vM7(string string_0, DraftDocument draftDocument_0, DateTime dateTime_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			throw new ArgumentException("Duong dan draft khong duoc rong.", "filePath");
		}
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		string fullPath = Path.GetFullPath(string_0);
		string? directoryName = Path.GetDirectoryName(fullPath);
		if (string.IsNullOrWhiteSpace(directoryName))
		{
			throw new ArgumentException("Duong dan draft khong hop le.", "filePath");
		}
		Directory.CreateDirectory(directoryName);
		string text = Path.Combine(directoryName, $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp");
		try
		{
			string contents = A1eldku0WEt.pFFldYYBlTN(draftDocument_0, dateTime_0);
			File.WriteAllText(text, contents, L8KldoWu0fj);
			if (!File.Exists(fullPath))
			{
				File.Move(text, fullPath);
			}
			else
			{
				File.Replace(text, fullPath, null);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public DraftDocument Load(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			throw new ArgumentException("Duong dan draft khong duoc rong.", "filePath");
		}
		return A1eldku0WEt.gQLlddFUiGH(File.ReadAllText(Path.GetFullPath(filePath), L8KldoWu0fj));
	}

	static DraftFileStore()
	{
		L8KldoWu0fj = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
	}

	internal static bool UDxTWRQf5UUky7p15uif()
	{
		return qxEm2mQf8SD07GvAFeZN == null;
	}
}
