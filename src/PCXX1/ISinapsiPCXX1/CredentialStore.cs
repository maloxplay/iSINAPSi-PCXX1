using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;

namespace ISinapsiPCXX1;

internal static class CredentialStore
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct CREDENTIAL
	{
		public int Flags;

		public int Type;

		public string TargetName;

		public string? Comment;

		public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;

		public int CredentialBlobSize;

		public IntPtr CredentialBlob;

		public int Persist;

		public int AttributeCount;

		public IntPtr Attributes;

		public string? TargetAlias;

		public string UserName;
	}

	public sealed class Protected
	{
		public string User = "";

		public string Hex = "";

		public string Label = "";

		public override string ToString()
		{
			if (Label.Length <= 0)
			{
				return User;
			}
			return User + " (salvata come \"" + Label + "\")";
		}
	}

	public const string Prefix = "iSINAPSi-PCXX1:";

	private const int CRED_TYPE_GENERIC = 1;

	private const int CRED_PERSIST_LOCAL_MACHINE = 2;

	private const int ERROR_NOT_FOUND = 1168;

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredWriteW", SetLastError = true)]
	private static extern bool CredWrite(ref CREDENTIAL credential, int flags);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredReadW", SetLastError = true)]
	private static extern bool CredRead(string target, int type, int flags, out IntPtr credential);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredEnumerateW", SetLastError = true)]
	private static extern bool CredEnumerate(string? filter, int flags, out int count, out IntPtr credentials);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredDeleteW", SetLastError = true)]
	private static extern bool CredDelete(string target, int type, int flags);

	[DllImport("advapi32.dll")]
	private static extern void CredFree(IntPtr buffer);

	public static bool IsValidName(string name)
	{
		if (name.Length > 0 && name.Length <= 64)
		{
			return name.IndexOfAny(new char[3] { '*', '\r', '\n' }) < 0;
		}
		return false;
	}

	public static string ProtectHex(byte[] unicodePassword)
	{
		byte[] array = ProtectedData.Protect(unicodePassword, (byte[])null, (DataProtectionScope)0);
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static Protected FromPassword(string user, string password, string label = "")
	{
		byte[] bytes = Encoding.Unicode.GetBytes(password);
		try
		{
			return new Protected
			{
				User = user,
				Hex = ProtectHex(bytes),
				Label = label
			};
		}
		finally
		{
			Array.Clear(bytes, 0, bytes.Length);
		}
	}

	public static void Save(string name, string user, string password)
	{
		if (!IsValidName(name))
		{
			throw new ArgumentException("Nome della credenziale non valido.");
		}
		byte[] bytes = Encoding.Unicode.GetBytes(password);
		IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, intPtr, bytes.Length);
			CREDENTIAL cREDENTIAL = default(CREDENTIAL);
			cREDENTIAL.Type = 1;
			cREDENTIAL.TargetName = "iSINAPSi-PCXX1:" + name;
			cREDENTIAL.UserName = user;
			cREDENTIAL.CredentialBlob = intPtr;
			cREDENTIAL.CredentialBlobSize = bytes.Length;
			cREDENTIAL.Persist = 2;
			cREDENTIAL.Comment = "iSINAPSi PCXX1 - remoting";
			CREDENTIAL credential = cREDENTIAL;
			if (!CredWrite(ref credential, 0))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				Marshal.WriteByte(intPtr, i, 0);
			}
			Marshal.FreeHGlobal(intPtr);
			Array.Clear(bytes, 0, bytes.Length);
		}
	}

	public static Protected? Read(string name)
	{
		if (!CredRead("iSINAPSi-PCXX1:" + name, 1, 0, out var credential))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error == 1168)
			{
				return null;
			}
			throw new Win32Exception(lastWin32Error);
		}
		try
		{
			CREDENTIAL cREDENTIAL = Marshal.PtrToStructure<CREDENTIAL>(credential);
			byte[] array = new byte[cREDENTIAL.CredentialBlobSize];
			if (cREDENTIAL.CredentialBlobSize > 0)
			{
				Marshal.Copy(cREDENTIAL.CredentialBlob, array, 0, array.Length);
			}
			try
			{
				return new Protected
				{
					User = (cREDENTIAL.UserName ?? ""),
					Hex = ProtectHex(array),
					Label = name
				};
			}
			finally
			{
				Array.Clear(array, 0, array.Length);
			}
		}
		finally
		{
			CredFree(credential);
		}
	}

	public static List<(string name, string user)> List()
	{
		List<(string, string)> list = new List<(string, string)>();
		if (!CredEnumerate("iSINAPSi-PCXX1:*", 0, out var count, out var credentials))
		{
			return list;
		}
		try
		{
			for (int i = 0; i < count; i++)
			{
				CREDENTIAL cREDENTIAL = Marshal.PtrToStructure<CREDENTIAL>(Marshal.ReadIntPtr(credentials, i * IntPtr.Size));
				if (cREDENTIAL.TargetName != null && cREDENTIAL.TargetName.StartsWith("iSINAPSi-PCXX1:", StringComparison.Ordinal))
				{
					list.Add((cREDENTIAL.TargetName.Substring("iSINAPSi-PCXX1:".Length), cREDENTIAL.UserName ?? ""));
				}
			}
			return list;
		}
		finally
		{
			CredFree(credentials);
		}
	}

	public static bool Delete(string name)
	{
		return CredDelete("iSINAPSi-PCXX1:" + name, 1, 0);
	}
}
