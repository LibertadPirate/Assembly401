using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000698 RID: 1688
public abstract class GClass827
{
	// Token: 0x060037FD RID: 14333
	[DllImport("kernel32.dll")]
	public static extern IntPtr GetCurrentProcess();

	// Token: 0x060037FE RID: 14334
	[DllImport("psapi.dll", SetLastError = true)]
	public static extern bool GetProcessMemoryInfo(IntPtr hProcess, out GClass827.GStruct50 counters, uint size);

	// Token: 0x060037FF RID: 14335 RVA: 0x0034BFD0 File Offset: 0x0034A1D0
	public static GClass827.GStruct50 smethod_0()
	{
		IntPtr currentProcess = GClass827.GetCurrentProcess();
		GClass827.GStruct50 gstruct;
		gstruct.cb = (uint)Marshal.SizeOf(typeof(GClass827.GStruct50));
		if (!GClass827.GetProcessMemoryInfo(currentProcess, out gstruct, gstruct.cb))
		{
			throw new Exception("GetProcessMemoryInfo returned false. Error Code is " + Marshal.GetLastWin32Error().ToString());
		}
		return gstruct;
	}

	// Token: 0x06003800 RID: 14336 RVA: 0x0034C028 File Offset: 0x0034A228
	public static GClass827.GStruct50 GetCounters()
	{
		GClass827.GStruct50 result = default(GClass827.GStruct50);
		try
		{
			result = GClass827.smethod_0();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return result;
	}

	// Token: 0x0200240C RID: 9228
	[StructLayout(LayoutKind.Sequential, Size = 72)]
	public struct GStruct50
	{
		// Token: 0x0601130C RID: 70412 RVA: 0x00653048 File Offset: 0x00651248
		public override string ToString()
		{
			return string.Format("PageFaultCount={0}, PeakWorkingSetSize={1}, WorkingSetSize={2}, QuotaPeakPagedPoolUsage={3}, QuotaPagedPoolUsage={4}, QuotaPeakNonPagedPoolUsage={5}, QuotaNonPagedPoolUsage={6}, PagefileUsage={7}, PeakPagefileUsage={8}", new object[]
			{
				this.PageFaultCount,
				this.PeakWorkingSetSize,
				this.WorkingSetSize,
				this.QuotaPeakPagedPoolUsage,
				this.QuotaPagedPoolUsage,
				this.QuotaPeakNonPagedPoolUsage,
				this.QuotaNonPagedPoolUsage,
				this.PagefileUsage,
				this.PeakPagefileUsage
			});
		}

		// Token: 0x0400D644 RID: 54852
		public uint cb;

		// Token: 0x0400D645 RID: 54853
		public uint PageFaultCount;

		// Token: 0x0400D646 RID: 54854
		public ulong PeakWorkingSetSize;

		// Token: 0x0400D647 RID: 54855
		public ulong WorkingSetSize;

		// Token: 0x0400D648 RID: 54856
		public ulong QuotaPeakPagedPoolUsage;

		// Token: 0x0400D649 RID: 54857
		public ulong QuotaPagedPoolUsage;

		// Token: 0x0400D64A RID: 54858
		public ulong QuotaPeakNonPagedPoolUsage;

		// Token: 0x0400D64B RID: 54859
		public ulong QuotaNonPagedPoolUsage;

		// Token: 0x0400D64C RID: 54860
		public ulong PagefileUsage;

		// Token: 0x0400D64D RID: 54861
		public ulong PeakPagefileUsage;
	}
}
