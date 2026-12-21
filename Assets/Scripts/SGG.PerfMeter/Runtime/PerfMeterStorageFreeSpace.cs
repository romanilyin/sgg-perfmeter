using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SGG.PerfMeter
{
	internal static class PerfMeterStorageFreeSpace
	{
		internal static long GetAvailableBytes(string directoryPath)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				return new DriveInfo(Path.GetPathRoot(directoryPath)).AvailableFreeSpace;
			}

			// Unity Mono's DriveInfo probes unrelated volumes on Windows. The native
			// query uses only the actual destination folder, including mounted volumes.
			string path = Path.GetFullPath(directoryPath);
			if (path[path.Length - 1] != Path.DirectorySeparatorChar)
			{
				path += Path.DirectorySeparatorChar;
			}

			try
			{
				if (!GetDiskFreeSpaceEx(path, out ulong availableBytes, out _, out _))
				{
					int error = Marshal.GetLastWin32Error();
					throw new IOException("Storage free space is unavailable (Win32 error " + error + ").");
				}

				return availableBytes > long.MaxValue ? long.MaxValue : (long)availableBytes;
			}
			catch (Exception exception) when (exception is DllNotFoundException || exception is EntryPointNotFoundException)
			{
				throw new IOException("The Windows storage free-space query is unavailable.", exception);
			}
		}

		[DllImport("kernel32.dll", EntryPoint = "GetDiskFreeSpaceExW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetDiskFreeSpaceEx(
			string directoryPath,
			out ulong availableBytes,
			out ulong totalBytes,
			out ulong totalFreeBytes);
	}
}
