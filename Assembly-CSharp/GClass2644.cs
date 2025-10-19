using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x020015A5 RID: 5541
public abstract class GClass2644
{
	// Token: 0x0600AF36 RID: 44854
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool GetLogicalProcessorInformation(IntPtr buffer, ref uint returnLength);

	// Token: 0x0600AF37 RID: 44855
	[DllImport("kernel32.dll")]
	public static extern bool SetProcessAffinityMask(IntPtr hProcess, UIntPtr dwProcessAffinityMask);

	// Token: 0x0600AF38 RID: 44856
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern int GetProcessAffinityMask(int hProcess, ref int lpProcessAffinityMask, ref int systemAffinityMask);

	// Token: 0x0600AF39 RID: 44857 RVA: 0x0050EE6C File Offset: 0x0050D06C
	public static void SetAffinityToLogicalCoresEnabled(bool enabled)
	{
		IntPtr handle = Process.GetCurrentProcess().Handle;
		int num = 0;
		int num2 = 0;
		GClass2644.GetProcessAffinityMask(handle.ToInt32(), ref num, ref num2);
		try
		{
			int num3 = GClass2644.smethod_0().Count(new Func<GClass2644.Struct804, bool>(GClass2644.Class2122.class2122_0.method_0));
			int processorCount = Environment.ProcessorCount;
			if (num3 == processorCount)
			{
				UnityEngine.Debug.LogWarning("Affinity won't changed: logical cores number is equal to processors number");
			}
			else
			{
				int num4 = 0;
				if (enabled)
				{
					for (int i = 0; i < num3; i++)
					{
						num4 |= 1 << i * 2;
					}
				}
				else
				{
					for (int j = 0; j < processorCount; j++)
					{
						num4 |= 1 << j;
					}
				}
				if (!GClass2644.SetProcessAffinityMask(handle, (UIntPtr)((ulong)((long)num4))))
				{
					UnityEngine.Debug.LogErrorFormat("Can't set affinity mask. Error code: {0}", new object[]
					{
						Marshal.GetLastWin32Error()
					});
				}
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogError("Exception happened during affinity mask changing");
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x0600AF3A RID: 44858 RVA: 0x0050EF74 File Offset: 0x0050D174
	public static GClass2644.Struct804[] smethod_0()
	{
		uint num = 0U;
		GClass2644.GetLogicalProcessorInformation(IntPtr.Zero, ref num);
		if (Marshal.GetLastWin32Error() == 122)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((int)num);
			GClass2644.Struct804[] result;
			try
			{
				if (!GClass2644.GetLogicalProcessorInformation(intPtr, ref num))
				{
					goto IL_93;
				}
				int num2 = Marshal.SizeOf(typeof(GClass2644.Struct804));
				int num3 = (int)(num / (uint)num2);
				GClass2644.Struct804[] array = new GClass2644.Struct804[num3];
				IntPtr intPtr2 = intPtr;
				for (int i = 0; i < num3; i++)
				{
					array[i] = (GClass2644.Struct804)Marshal.PtrToStructure(intPtr2, typeof(GClass2644.Struct804));
					intPtr2 += num2;
				}
				result = array;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return result;
		}
		IL_93:
		return null;
	}

	// Token: 0x04008DEA RID: 36330
	[NonSerialized]
	public const int Int_0 = 122;

	// Token: 0x02002F01 RID: 12033
	public struct Struct800
	{
		// Token: 0x040103E8 RID: 66536
		public byte Flags;
	}

	// Token: 0x02002F02 RID: 12034
	public struct Struct801
	{
		// Token: 0x040103E9 RID: 66537
		public uint NodeNumber;
	}

	// Token: 0x02002F03 RID: 12035
	public enum PROCESSOR_CACHE_TYPE
	{
		// Token: 0x040103EB RID: 66539
		CacheUnified,
		// Token: 0x040103EC RID: 66540
		CacheInstruction,
		// Token: 0x040103ED RID: 66541
		CacheData,
		// Token: 0x040103EE RID: 66542
		CacheTrace
	}

	// Token: 0x02002F04 RID: 12036
	public struct Struct802
	{
		// Token: 0x040103EF RID: 66543
		public byte Level;

		// Token: 0x040103F0 RID: 66544
		public byte Associativity;

		// Token: 0x040103F1 RID: 66545
		public ushort LineSize;

		// Token: 0x040103F2 RID: 66546
		public uint Size;

		// Token: 0x040103F3 RID: 66547
		public GClass2644.PROCESSOR_CACHE_TYPE Type;
	}

	// Token: 0x02002F05 RID: 12037
	[StructLayout(LayoutKind.Explicit)]
	public struct Struct803
	{
		// Token: 0x040103F4 RID: 66548
		[FieldOffset(0)]
		public GClass2644.Struct800 ProcessorCore;

		// Token: 0x040103F5 RID: 66549
		[FieldOffset(0)]
		public GClass2644.Struct801 NumaNode;

		// Token: 0x040103F6 RID: 66550
		[FieldOffset(0)]
		public GClass2644.Struct802 Cache;

		// Token: 0x040103F7 RID: 66551
		[NonSerialized]
		[FieldOffset(0)]
		public ulong Ulong_0;

		// Token: 0x040103F8 RID: 66552
		[NonSerialized]
		[FieldOffset(8)]
		public ulong Ulong_1;
	}

	// Token: 0x02002F06 RID: 12038
	public enum LOGICAL_PROCESSOR_RELATIONSHIP
	{
		// Token: 0x040103FA RID: 66554
		RelationProcessorCore,
		// Token: 0x040103FB RID: 66555
		RelationNumaNode,
		// Token: 0x040103FC RID: 66556
		RelationCache,
		// Token: 0x040103FD RID: 66557
		RelationProcessorPackage,
		// Token: 0x040103FE RID: 66558
		RelationGroup,
		// Token: 0x040103FF RID: 66559
		RelationAll = 65535
	}

	// Token: 0x02002F07 RID: 12039
	public struct Struct804
	{
		// Token: 0x04010400 RID: 66560
		public UIntPtr ProcessorMask;

		// Token: 0x04010401 RID: 66561
		public GClass2644.LOGICAL_PROCESSOR_RELATIONSHIP Relationship;

		// Token: 0x04010402 RID: 66562
		public GClass2644.Struct803 ProcessorInformation;
	}

	// Token: 0x02002F08 RID: 12040
	[CompilerGenerated]
	[Serializable]
	public class Class2122
	{
		// Token: 0x060137EA RID: 79850 RVA: 0x0024BB0C File Offset: 0x00249D0C
		public bool method_0(GClass2644.Struct804 information)
		{
			return information.Relationship == GClass2644.LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore;
		}

		// Token: 0x04010403 RID: 66563
		public static readonly GClass2644.Class2122 class2122_0 = new GClass2644.Class2122();

		// Token: 0x04010404 RID: 66564
		public static Func<GClass2644.Struct804, bool> func_0;
	}
}
