using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ISinapsiPCXX1;

internal static class PartitionStyle
{
	public static string Detect(string drive)
	{
		string d = DismBcdCommands.NormalizeDrive(drive);
		try
		{
			byte[] sector = ReadFirstSector(d);
			if (sector.Length >= 512)
			{
				// GPT: protective MBR type 0xEE at offset 450, or EFI PART at LBA1 (not in first sector).
				if (sector[450] == 0xEE)
				{
					return "GPT";
				}
				if (sector[510] == 0x55 && sector[511] == 0xAA)
				{
					return "MBR";
				}
			}
		}
		catch
		{
		}
		if (Directory.Exists(d + @"\EFI\Microsoft\Boot"))
		{
			return "GPT";
		}
		if (File.Exists(d + @"\Boot\BCD") || File.Exists(d + @"\bootmgr"))
		{
			return "MBR";
		}
		return "sconosciuto";
	}

	public static string BackupBootSector(string drive, string backupRoot)
	{
		string d = DismBcdCommands.NormalizeDrive(drive);
		Directory.CreateDirectory(backupRoot);
		string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		byte[] sector = ReadFirstSector(d);
		string mbrPath = Path.Combine(backupRoot, "MBR_" + d.TrimEnd(':') + "_" + stamp + ".bin");
		File.WriteAllBytes(mbrPath, sector);
		string bcdUefi = d + @"\EFI\Microsoft\Boot\BCD";
		string bcdBios = d + @"\Boot\BCD";
		if (File.Exists(bcdUefi))
		{
			File.Copy(bcdUefi, Path.Combine(backupRoot, "BCD_UEFI_" + stamp), overwrite: false);
		}
		if (File.Exists(bcdBios))
		{
			File.Copy(bcdBios, Path.Combine(backupRoot, "BCD_BIOS_" + stamp), overwrite: false);
		}
		return mbrPath;
	}

	public static byte[] ReadFirstSector(string drive)
	{
		string d = DismBcdCommands.NormalizeDrive(drive);
		string path = @"\\.\" + d;
		using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		byte[] buf = new byte[512];
		int n = fs.Read(buf, 0, 512);
		if (n < 512)
		{
			throw new IOException("Lettura del settore di avvio incompleta.");
		}
		return buf;
	}
}
