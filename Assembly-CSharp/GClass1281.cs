using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000C98 RID: 3224
public abstract class GClass1281
{
	// Token: 0x060063CE RID: 25550
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static extern bool DeviceIoControl([In] SafeFileHandle hDevice, [In] int dwIoControlCode, [In] void* lpInBuffer, [In] int nInBufferSize, [Out] void* lpOutBuffer, [In] int nOutBufferSize, out int lpBytesReturned, [In] IntPtr lpOverlapped);

	// Token: 0x060063CF RID: 25551
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern SafeFileHandle CreateFileW([MarshalAs(UnmanagedType.LPWStr)] string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

	// Token: 0x060063D0 RID: 25552 RVA: 0x0041E78C File Offset: 0x0041C98C
	public unsafe static bool IsSsd(string driveLetter)
	{
		string text = "\\\\.\\" + driveLetter + ":";
		SafeFileHandle safeFileHandle = GClass1281.CreateFileW(text, 0U, 3U, IntPtr.Zero, 3U, 128U, IntPtr.Zero);
		if (safeFileHandle.IsClosed | safeFileHandle.IsInvalid)
		{
			throw new IOException("Error opening drive " + text);
		}
		GClass1281.Struct250 structure = new GClass1281.Struct250
		{
			PropertyId = GClass1281.StoragePropertyId.StorageDeviceSeekPenaltyProperty,
			QueryType = GClass1281.StorageQueryType.PropertyStandardQuery
		};
		GClass1281.Struct249 @struct = default(GClass1281.Struct249);
		int num;
		if (!GClass1281.DeviceIoControl(safeFileHandle, 2954240, (void*)(&structure), Marshal.SizeOf<GClass1281.Struct250>(structure), (void*)(&@struct), Marshal.SizeOf<GClass1281.Struct249>(@struct), out num, IntPtr.Zero))
		{
			throw new IOException("Could not determine whether the disk is " + text + " SSD");
		}
		return !@struct.IncursSeekPenalty;
	}

	// Token: 0x040058FD RID: 22781
	[NonSerialized]
	public const int Int_0 = 2954240;

	// Token: 0x040058FE RID: 22782
	[NonSerialized]
	public const uint Uint_0 = 1U;

	// Token: 0x040058FF RID: 22783
	[NonSerialized]
	public const uint Uint_1 = 2U;

	// Token: 0x04005900 RID: 22784
	[NonSerialized]
	public const uint Uint_2 = 3U;

	// Token: 0x04005901 RID: 22785
	[NonSerialized]
	public const uint Uint_3 = 128U;

	// Token: 0x02002759 RID: 10073
	public enum StoragePropertyId
	{
		// Token: 0x0400E44E RID: 58446
		StorageDeviceProperty,
		// Token: 0x0400E44F RID: 58447
		StorageAdapterProperty,
		// Token: 0x0400E450 RID: 58448
		StorageDeviceIdProperty,
		// Token: 0x0400E451 RID: 58449
		StorageDeviceUniqueIdProperty,
		// Token: 0x0400E452 RID: 58450
		StorageDeviceWriteCacheProperty,
		// Token: 0x0400E453 RID: 58451
		StorageMiniportProperty,
		// Token: 0x0400E454 RID: 58452
		StorageAccessAlignmentProperty,
		// Token: 0x0400E455 RID: 58453
		StorageDeviceSeekPenaltyProperty,
		// Token: 0x0400E456 RID: 58454
		StorageDeviceTrimProperty,
		// Token: 0x0400E457 RID: 58455
		StorageDeviceWriteAggregationProperty,
		// Token: 0x0400E458 RID: 58456
		StorageDeviceDeviceTelemetryProperty,
		// Token: 0x0400E459 RID: 58457
		StorageDeviceLBProvisioningProperty,
		// Token: 0x0400E45A RID: 58458
		StorageDevicePowerProperty,
		// Token: 0x0400E45B RID: 58459
		StorageDeviceCopyOffloadProperty,
		// Token: 0x0400E45C RID: 58460
		StorageDeviceResiliencyProperty,
		// Token: 0x0400E45D RID: 58461
		StorageDeviceMediumProductType,
		// Token: 0x0400E45E RID: 58462
		StorageAdapterRpmbProperty,
		// Token: 0x0400E45F RID: 58463
		StorageAdapterCryptoProperty,
		// Token: 0x0400E460 RID: 58464
		StorageDeviceIoCapabilityProperty,
		// Token: 0x0400E461 RID: 58465
		StorageAdapterProtocolSpecificProperty,
		// Token: 0x0400E462 RID: 58466
		StorageDeviceProtocolSpecificProperty,
		// Token: 0x0400E463 RID: 58467
		StorageAdapterTemperatureProperty,
		// Token: 0x0400E464 RID: 58468
		StorageDeviceTemperatureProperty,
		// Token: 0x0400E465 RID: 58469
		StorageAdapterPhysicalTopologyProperty,
		// Token: 0x0400E466 RID: 58470
		StorageDevicePhysicalTopologyProperty,
		// Token: 0x0400E467 RID: 58471
		StorageDeviceAttributesProperty,
		// Token: 0x0400E468 RID: 58472
		StorageDeviceManagementStatus,
		// Token: 0x0400E469 RID: 58473
		StorageAdapterSerialNumberProperty,
		// Token: 0x0400E46A RID: 58474
		StorageDeviceLocationProperty,
		// Token: 0x0400E46B RID: 58475
		StorageDeviceNumaProperty,
		// Token: 0x0400E46C RID: 58476
		StorageDeviceZonedDeviceProperty,
		// Token: 0x0400E46D RID: 58477
		StorageDeviceUnsafeShutdownCount
	}

	// Token: 0x0200275A RID: 10074
	public enum StorageQueryType
	{
		// Token: 0x0400E46F RID: 58479
		PropertyStandardQuery,
		// Token: 0x0400E470 RID: 58480
		PropertyExistsQuery,
		// Token: 0x0400E471 RID: 58481
		PropertyMaskQuery,
		// Token: 0x0400E472 RID: 58482
		PropertyQueryMaxDefined
	}

	// Token: 0x0200275B RID: 10075
	public struct Struct249
	{
		// Token: 0x0400E473 RID: 58483
		public int Version;

		// Token: 0x0400E474 RID: 58484
		public int Size;

		// Token: 0x0400E475 RID: 58485
		public bool IncursSeekPenalty;
	}

	// Token: 0x0200275C RID: 10076
	public struct Struct250
	{
		// Token: 0x0400E476 RID: 58486
		public GClass1281.StoragePropertyId PropertyId;

		// Token: 0x0400E477 RID: 58487
		public GClass1281.StorageQueryType QueryType;

		// Token: 0x0400E478 RID: 58488
		public byte AdditionalParameters;
	}
}
