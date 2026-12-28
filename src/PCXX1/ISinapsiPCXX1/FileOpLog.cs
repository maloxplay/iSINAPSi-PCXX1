using System;
using System.Collections.Generic;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class FileOpLog
{
	public static readonly List<ClientReport.FileOperation> Items = new List<ClientReport.FileOperation>();

	public static void Note(string op, string detail, int files, long bytes, int failed)
	{
		lock (Items)
		{
			Items.Add(new ClientReport.FileOperation
			{
				When = DateTime.Now,
				Operation = op,
				Detail = detail,
				Files = files,
				Bytes = bytes,
				Failed = failed
			});
		}
		FileLog.Write($"{op}: {detail} - {files} elementi, {bytes} byte, {failed} non riusciti");
	}

	public static List<ClientReport.FileOperation> Snapshot()
	{
		lock (Items)
		{
			return Items.ToList();
		}
	}
}
