using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

// Token: 0x020015A8 RID: 5544
public abstract class GClass2645
{
	// Token: 0x0600AF3E RID: 44862 RVA: 0x0050F0A8 File Offset: 0x0050D2A8
	public static string GetDriveTypeName(string directoryPath)
	{
		if (!GClass2645.smethod_1("\\\\.\\PhysicalDrive" + GClass2645.smethod_4(new DriveInfo(new DirectoryInfo(directoryPath).Root.FullName).Name[0].ToString()).ToString()))
		{
			return "SSD";
		}
		return "HDD";
	}

	// Token: 0x0600AF3F RID: 44863
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern SafeFileHandle CreateFileW([MarshalAs(UnmanagedType.LPWStr)] string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

	// Token: 0x0600AF40 RID: 44864 RVA: 0x001EC91E File Offset: 0x001EAB1E
	public static uint smethod_0(uint DeviceType, uint Function, uint Method, uint Access)
	{
		return DeviceType << 16 | Access << 14 | Function << 2 | Method;
	}

	// Token: 0x0600AF41 RID: 44865
	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeviceIoControl(SafeFileHandle hDevice, uint dwIoControlCode, ref GClass2645.Struct805 lpInBuffer, uint nInBufferSize, ref GClass2645.Struct806 lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	// Token: 0x0600AF42 RID: 44866
	[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeviceIoControl_1(SafeFileHandle hDevice, uint dwIoControlCode, ref GClass2645.Struct808 lpInBuffer, uint nInBufferSize, ref GClass2645.Struct808 lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	// Token: 0x0600AF43 RID: 44867
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint FormatMessage(uint dwFlags, IntPtr lpSource, uint dwMessageId, uint dwLanguageId, StringBuilder lpBuffer, uint nSize, IntPtr Arguments);

	// Token: 0x0600AF44 RID: 44868 RVA: 0x0050F108 File Offset: 0x0050D308
	public static bool smethod_1(string sDrive)
	{
		SafeFileHandle safeFileHandle = GClass2645.CreateFileW(sDrive, 0U, 3U, IntPtr.Zero, 3U, 128U, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			string str = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("CreateFile failed. " + str);
		}
		uint dwIoControlCode = GClass2645.smethod_0(45U, 1280U, 0U, 0U);
		GClass2645.Struct805 structure = default(GClass2645.Struct805);
		structure.PropertyId = 7U;
		structure.QueryType = 0U;
		GClass2645.Struct806 @struct = default(GClass2645.Struct806);
		uint num;
		bool flag = GClass2645.DeviceIoControl(safeFileHandle, dwIoControlCode, ref structure, (uint)Marshal.SizeOf<GClass2645.Struct805>(structure), ref @struct, (uint)Marshal.SizeOf<GClass2645.Struct806>(@struct), out num, IntPtr.Zero);
		safeFileHandle.Close();
		if (!flag)
		{
			string str2 = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("DeviceIoControl failed. " + str2);
		}
		return @struct.IncursSeekPenalty;
	}

	// Token: 0x0600AF45 RID: 44869 RVA: 0x0050F1D0 File Offset: 0x0050D3D0
	public static bool smethod_2(string sDrive)
	{
		SafeFileHandle safeFileHandle = GClass2645.CreateFileW(sDrive, 3221225472U, 3U, IntPtr.Zero, 3U, 128U, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			string str = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("CreateFile failed. " + str);
		}
		uint dwIoControlCode = GClass2645.smethod_0(4U, 1035U, 0U, 3U);
		GClass2645.Struct808 @struct = default(GClass2645.Struct808);
		@struct.data = new ushort[256];
		@struct.header.Length = (ushort)Marshal.SizeOf<GClass2645.Struct807>(@struct.header);
		@struct.header.AtaFlags = 2;
		@struct.header.DataTransferLength = (uint)(@struct.data.Length * 2);
		@struct.header.TimeOutValue = 3U;
		@struct.header.DataBufferOffset = Marshal.OffsetOf(typeof(GClass2645.Struct808), "data");
		@struct.header.PreviousTaskFile = new byte[8];
		@struct.header.CurrentTaskFile = new byte[8];
		@struct.header.CurrentTaskFile[6] = 236;
		uint num;
		bool flag = GClass2645.DeviceIoControl_1(safeFileHandle, dwIoControlCode, ref @struct, (uint)Marshal.SizeOf<GClass2645.Struct808>(@struct), ref @struct, (uint)Marshal.SizeOf<GClass2645.Struct808>(@struct), out num, IntPtr.Zero);
		safeFileHandle.Close();
		if (!flag)
		{
			string str2 = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("DeviceIoControl failed. " + str2);
		}
		return @struct.data[217] != 1;
	}

	// Token: 0x0600AF46 RID: 44870 RVA: 0x0050F344 File Offset: 0x0050D544
	public static string smethod_3(int code)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		GClass2645.FormatMessage(4096U, IntPtr.Zero, (uint)code, 0U, stringBuilder, (uint)stringBuilder.Capacity, IntPtr.Zero);
		return stringBuilder.ToString();
	}

	// Token: 0x0600AF47 RID: 44871
	[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeviceIoControl_2(SafeFileHandle hDevice, uint dwIoControlCode, IntPtr lpInBuffer, uint nInBufferSize, ref GClass2645.Struct810 lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

	// Token: 0x0600AF48 RID: 44872 RVA: 0x0050F380 File Offset: 0x0050D580
	public static uint smethod_4(string cDrive)
	{
		if (new DriveInfo(cDrive).DriveType != DriveType.Fixed)
		{
			throw new Exception("This drive is not fixed drive.");
		}
		SafeFileHandle safeFileHandle = GClass2645.CreateFileW("\\\\.\\" + cDrive + ":", 0U, 3U, IntPtr.Zero, 3U, 128U, IntPtr.Zero);
		if (safeFileHandle == null || safeFileHandle.IsInvalid)
		{
			string str = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("CreateFile failed. " + str);
		}
		uint dwIoControlCode = GClass2645.smethod_0(86U, 0U, 0U, 0U);
		GClass2645.Struct810 @struct = default(GClass2645.Struct810);
		uint num;
		bool flag = GClass2645.DeviceIoControl_2(safeFileHandle, dwIoControlCode, IntPtr.Zero, 0U, ref @struct, (uint)Marshal.SizeOf<GClass2645.Struct810>(@struct), out num, IntPtr.Zero);
		safeFileHandle.Close();
		if (!flag || @struct.Extents.Length != 1)
		{
			string str2 = GClass2645.smethod_3(Marshal.GetLastWin32Error());
			throw new Exception("DeviceIoControl failed. " + str2);
		}
		return @struct.Extents[0].DiskNumber;
	}

	// Token: 0x04008DF2 RID: 36338
	[NonSerialized]
	public const uint Uint_0 = 2147483648U;

	// Token: 0x04008DF3 RID: 36339
	[NonSerialized]
	public const uint Uint_1 = 1073741824U;

	// Token: 0x04008DF4 RID: 36340
	[NonSerialized]
	public const uint Uint_2 = 1U;

	// Token: 0x04008DF5 RID: 36341
	[NonSerialized]
	public const uint Uint_3 = 2U;

	// Token: 0x04008DF6 RID: 36342
	[NonSerialized]
	public const uint Uint_4 = 3U;

	// Token: 0x04008DF7 RID: 36343
	[NonSerialized]
	public const uint Uint_5 = 128U;

	// Token: 0x04008DF8 RID: 36344
	[NonSerialized]
	public const uint Uint_6 = 45U;

	// Token: 0x04008DF9 RID: 36345
	[NonSerialized]
	public const uint Uint_7 = 45U;

	// Token: 0x04008DFA RID: 36346
	[NonSerialized]
	public const uint Uint_8 = 4U;

	// Token: 0x04008DFB RID: 36347
	[NonSerialized]
	public const uint Uint_9 = 4U;

	// Token: 0x04008DFC RID: 36348
	[NonSerialized]
	public const uint Uint_10 = 0U;

	// Token: 0x04008DFD RID: 36349
	[NonSerialized]
	public const uint Uint_11 = 0U;

	// Token: 0x04008DFE RID: 36350
	[NonSerialized]
	public const uint Uint_12 = 1U;

	// Token: 0x04008DFF RID: 36351
	[NonSerialized]
	public const uint Uint_13 = 2U;

	// Token: 0x04008E00 RID: 36352
	[NonSerialized]
	public const uint Uint_14 = 86U;

	// Token: 0x04008E01 RID: 36353
	[NonSerialized]
	public const uint Uint_15 = 7U;

	// Token: 0x04008E02 RID: 36354
	[NonSerialized]
	public const uint Uint_16 = 0U;

	// Token: 0x04008E03 RID: 36355
	[NonSerialized]
	public const uint Uint_17 = 2U;

	// Token: 0x04008E04 RID: 36356
	[NonSerialized]
	public const uint Uint_18 = 4096U;

	// Token: 0x02002F09 RID: 12041
	public struct Struct805
	{
		// Token: 0x04010405 RID: 66565
		public uint PropertyId;

		// Token: 0x04010406 RID: 66566
		public uint QueryType;

		// Token: 0x04010407 RID: 66567
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public byte[] AdditionalParameters;
	}

	// Token: 0x02002F0A RID: 12042
	public struct Struct806
	{
		// Token: 0x04010408 RID: 66568
		public uint Version;

		// Token: 0x04010409 RID: 66569
		public uint Size;

		// Token: 0x0401040A RID: 66570
		[MarshalAs(UnmanagedType.U1)]
		public bool IncursSeekPenalty;
	}

	// Token: 0x02002F0B RID: 12043
	public struct Struct807
	{
		// Token: 0x0401040B RID: 66571
		public ushort Length;

		// Token: 0x0401040C RID: 66572
		public ushort AtaFlags;

		// Token: 0x0401040D RID: 66573
		public byte PathId;

		// Token: 0x0401040E RID: 66574
		public byte TargetId;

		// Token: 0x0401040F RID: 66575
		public byte Lun;

		// Token: 0x04010410 RID: 66576
		public byte ReservedAsUchar;

		// Token: 0x04010411 RID: 66577
		public uint DataTransferLength;

		// Token: 0x04010412 RID: 66578
		public uint TimeOutValue;

		// Token: 0x04010413 RID: 66579
		public uint ReservedAsUlong;

		// Token: 0x04010414 RID: 66580
		public IntPtr DataBufferOffset;

		// Token: 0x04010415 RID: 66581
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] PreviousTaskFile;

		// Token: 0x04010416 RID: 66582
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] CurrentTaskFile;
	}

	// Token: 0x02002F0C RID: 12044
	public struct Struct808
	{
		// Token: 0x04010417 RID: 66583
		public GClass2645.Struct807 header;

		// Token: 0x04010418 RID: 66584
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public ushort[] data;
	}

	// Token: 0x02002F0D RID: 12045
	public struct Struct809
	{
		// Token: 0x04010419 RID: 66585
		public uint DiskNumber;

		// Token: 0x0401041A RID: 66586
		public long StartingOffset;

		// Token: 0x0401041B RID: 66587
		public long ExtentLength;
	}

	// Token: 0x02002F0E RID: 12046
	public struct Struct810
	{
		// Token: 0x0401041C RID: 66588
		public uint NumberOfDiskExtents;

		// Token: 0x0401041D RID: 66589
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public GClass2645.Struct809[] Extents;
	}
}
