using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace ISinapsiPCXX1;

internal static class AesZip
{
	public const int MinPasswordLength = 8;

	private const int Iterations = 1000;

	private const int SaltLen = 16;

	private const int KeyLen = 32;

	private const int MacLen = 10;

	public static string? CheckPassword(string pw, string confirm)
	{
		if (pw.Length < 8)
		{
			return $"la password deve avere almeno {8} caratteri";
		}
		if (pw != confirm)
		{
			return "le due password non coincidono";
		}
		return null;
	}

	public static void Write(string path, IList<(string name, byte[] data)> entries, string password)
	{
		if (string.IsNullOrEmpty(password))
		{
			throw new ArgumentException("password mancante");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(password);
		MemoryStream memoryStream = new MemoryStream();
		string text = path + ".tmp";
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				BinaryWriter binaryWriter2 = new BinaryWriter(memoryStream);
				var (value, value2) = DosDateTime(DateTime.Now);
				foreach (var entry in entries)
				{
					string item = entry.name;
					byte[] item2 = entry.data;
					byte[] bytes2 = Encoding.UTF8.GetBytes(item.Replace('\\', '/'));
					byte[] array = EncryptEntry(Deflate(item2), bytes);
					long position = fileStream.Position;
					byte[] array2 = AesExtra();
					binaryWriter.Write(67324752u);
					binaryWriter.Write((ushort)51);
					binaryWriter.Write((ushort)2049);
					binaryWriter.Write((ushort)99);
					binaryWriter.Write(value);
					binaryWriter.Write(value2);
					binaryWriter.Write(0u);
					binaryWriter.Write((uint)array.Length);
					binaryWriter.Write((uint)item2.Length);
					binaryWriter.Write((ushort)bytes2.Length);
					binaryWriter.Write((ushort)array2.Length);
					binaryWriter.Write(bytes2);
					binaryWriter.Write(array2);
					binaryWriter.Write(array);
					binaryWriter2.Write(33639248u);
					binaryWriter2.Write((ushort)819);
					binaryWriter2.Write((ushort)51);
					binaryWriter2.Write((ushort)2049);
					binaryWriter2.Write((ushort)99);
					binaryWriter2.Write(value);
					binaryWriter2.Write(value2);
					binaryWriter2.Write(0u);
					binaryWriter2.Write((uint)array.Length);
					binaryWriter2.Write((uint)item2.Length);
					binaryWriter2.Write((ushort)bytes2.Length);
					binaryWriter2.Write((ushort)array2.Length);
					binaryWriter2.Write((ushort)0);
					binaryWriter2.Write((ushort)0);
					binaryWriter2.Write((ushort)0);
					binaryWriter2.Write(2175008768u);
					binaryWriter2.Write((uint)position);
					binaryWriter2.Write(bytes2);
					binaryWriter2.Write(array2);
				}
				long position2 = fileStream.Position;
				memoryStream.Position = 0L;
				memoryStream.CopyTo(fileStream);
				binaryWriter.Write(101010256u);
				binaryWriter.Write((ushort)0);
				binaryWriter.Write((ushort)0);
				binaryWriter.Write((ushort)entries.Count);
				binaryWriter.Write((ushort)entries.Count);
				binaryWriter.Write((uint)memoryStream.Length);
				binaryWriter.Write((uint)position2);
				binaryWriter.Write((ushort)0);
				binaryWriter.Flush();
			}
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			File.Move(text, path);
		}
		finally
		{
			Array.Clear(bytes, 0, bytes.Length);
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
		}
	}

	private static byte[] AesExtra()
	{
		return new byte[11]
		{
			1, 153, 7, 0, 2, 0, 65, 69, 3, 8,
			0
		};
	}

	private static byte[] Deflate(byte[] data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
		{
			deflateStream.Write(data, 0, data.Length);
		}
		return (memoryStream.Length != 0L) ? memoryStream.ToArray() : new byte[2] { 3, 0 };
	}

	internal static byte[] EncryptEntry(byte[] plain, byte[] pw, byte[]? fixedSalt = null)
	{
		byte[] array = fixedSalt ?? new byte[16];
		if (fixedSalt == null)
		{
			using RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
			randomNumberGenerator.GetBytes(array);
		}
		byte[] bytes;
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(pw, array, 1000))
		{
			bytes = rfc2898DeriveBytes.GetBytes(66);
		}
		byte[] array2 = new byte[32];
		byte[] array3 = new byte[32];
		Buffer.BlockCopy(bytes, 0, array2, 0, 32);
		Buffer.BlockCopy(bytes, 32, array3, 0, 32);
		byte[] array4 = AesCtr(plain, array2);
		byte[] src;
		using (HMACSHA1 hMACSHA = new HMACSHA1(array3))
		{
			src = hMACSHA.ComputeHash(array4);
		}
		byte[] array5 = new byte[18 + array4.Length + 10];
		Buffer.BlockCopy(array, 0, array5, 0, 16);
		array5[16] = bytes[64];
		array5[17] = bytes[65];
		Buffer.BlockCopy(array4, 0, array5, 18, array4.Length);
		Buffer.BlockCopy(src, 0, array5, 18 + array4.Length, 10);
		Array.Clear(bytes, 0, bytes.Length);
		Array.Clear(array2, 0, 32);
		Array.Clear(array3, 0, 32);
		return array5;
	}

	private static byte[] AesCtr(byte[] input, byte[] key)
	{
		byte[] array = new byte[input.Length];
		using Aes aes = Aes.Create();
		aes.KeySize = 256;
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.None;
		aes.Key = key;
		using ICryptoTransform cryptoTransform = aes.CreateEncryptor();
		byte[] array2 = new byte[16];
		byte[] array3 = new byte[16];
		ulong num = 0uL;
		for (int i = 0; i < input.Length; i += 16)
		{
			num++;
			byte[] bytes = BitConverter.GetBytes(num);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse((Array)bytes);
			}
			Buffer.BlockCopy(bytes, 0, array2, 0, 8);
			cryptoTransform.TransformBlock(array2, 0, 16, array3, 0);
			int num2 = Math.Min(16, input.Length - i);
			for (int j = 0; j < num2; j++)
			{
				array[i + j] = (byte)(input[i + j] ^ array3[j]);
			}
		}
		return array;
	}

	private static (ushort time, ushort date) DosDateTime(DateTime t)
	{
		if (t.Year < 1980)
		{
			t = new DateTime(1980, 1, 1);
		}
		return (time: (ushort)((t.Hour << 11) | (t.Minute << 5) | (t.Second / 2)), date: (ushort)((t.Year - 1980 << 9) | (t.Month << 4) | t.Day));
	}
}
