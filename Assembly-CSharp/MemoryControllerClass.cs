using System;
using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020006D0 RID: 1744
public abstract class MemoryControllerClass
{
	// Token: 0x17000951 RID: 2385
	// (get) Token: 0x060039DF RID: 14815 RVA: 0x0019DB61 File Offset: 0x0019BD61
	public static float Single_0
	{
		get
		{
			return (float)SystemInfo.systemMemorySize / 1024f;
		}
	}

	// Token: 0x17000952 RID: 2386
	// (get) Token: 0x060039E0 RID: 14816 RVA: 0x0019DB6F File Offset: 0x0019BD6F
	// (set) Token: 0x060039E1 RID: 14817 RVA: 0x0019DB76 File Offset: 0x0019BD76
	public static MemoryControllerClass.MemoryManagementSettings Settings { get; set; }

	// Token: 0x17000953 RID: 2387
	// (get) Token: 0x060039E2 RID: 14818 RVA: 0x0019DB7E File Offset: 0x0019BD7E
	// (set) Token: 0x060039E3 RID: 14819 RVA: 0x003516F8 File Offset: 0x0034F8F8
	public static bool GCEnabled
	{
		get
		{
			return GarbageCollector.GCMode == GarbageCollector.Mode.Enabled;
		}
		set
		{
			if (value == MemoryControllerClass.GCEnabled)
			{
				return;
			}
			if (!value && MemoryControllerClass.Single_0 < (float)MemoryControllerClass.Settings.GigabytesRequiredToDisableGCDuringRaid)
			{
				UnityEngine.Debug.LogWarningFormat("Can't disable GC due to low memory size {0}GB, requested {1}GB", new object[]
				{
					MemoryControllerClass.Single_0,
					MemoryControllerClass.Settings.GigabytesRequiredToDisableGCDuringRaid
				});
				return;
			}
			GarbageCollector.Mode mode = value ? GarbageCollector.Mode.Enabled : GarbageCollector.Mode.Disabled;
			Action<string> logger = MemoryControllerClass.Logger;
			if (logger != null)
			{
				logger(string.Format("GC mode switched to {0}", mode));
			}
			GarbageCollector.GCMode = mode;
		}
	}

	// Token: 0x060039E4 RID: 14820 RVA: 0x0019DB88 File Offset: 0x0019BD88
	public static void Init(MemoryControllerClass.MemoryManagementSettings settings)
	{
		MemoryControllerClass.Settings = settings;
	}

	// Token: 0x060039E5 RID: 14821 RVA: 0x0019DB90 File Offset: 0x0019BD90
	public static void EmptyWorkingSet()
	{
		UnityEngine.Debug.Log("EmptyWorkingSet");
		MemoryControllerClass.EmptyWorkingSet_1(Process.GetCurrentProcess().Handle);
	}

	// Token: 0x060039E6 RID: 14822 RVA: 0x0019DBAC File Offset: 0x0019BDAC
	public static float Collect(bool force = false)
	{
		return MemoryControllerClass.Collect(2, GCCollectionMode.Optimized, true, false, force);
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x00351784 File Offset: 0x0034F984
	public static float Collect(int generation, GCCollectionMode gcMode, bool isBlocking, bool compacting, bool force)
	{
		float num = 0f;
		if (!force && Time.time < MemoryControllerClass.Float_1 + 600f)
		{
			return num;
		}
		bool gcenabled = MemoryControllerClass.GCEnabled;
		if (force || gcenabled)
		{
			float totalAllocatedMemoryGB = MemoryControllerClass.GetTotalAllocatedMemoryGB();
			Action<string> logger = MemoryControllerClass.Logger;
			if (logger != null)
			{
				logger(string.Format("{0} {1}", "totalMemoryBeforeCleanUp", totalAllocatedMemoryGB));
			}
			MemoryControllerClass.GCEnabled = true;
			Action<string> logger2 = MemoryControllerClass.Logger;
			if (logger2 != null)
			{
				logger2("GC::Collect");
			}
			GC.Collect();
			if (MemoryControllerClass.Settings.AggressiveGC)
			{
				Action<string> logger3 = MemoryControllerClass.Logger;
				if (logger3 != null)
				{
					logger3("GC::Collect Aggressive");
				}
				GC.WaitForPendingFinalizers();
				GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
				GC.Collect(generation, gcMode, isBlocking, compacting);
			}
			num = totalAllocatedMemoryGB - MemoryControllerClass.GetTotalAllocatedMemoryGB();
			Action<string> logger4 = MemoryControllerClass.Logger;
			if (logger4 != null)
			{
				logger4(string.Format("{0} {1}", "collectedMemoryGB", num));
			}
			MemoryControllerClass.GCEnabled = gcenabled;
		}
		MemoryControllerClass.Float_1 = Time.time;
		return num;
	}

	// Token: 0x060039E8 RID: 14824 RVA: 0x0035187C File Offset: 0x0034FA7C
	public static Task CollectAsync()
	{
		MemoryControllerClass.Struct88 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MemoryControllerClass.Struct88>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x0019DBB8 File Offset: 0x0019BDB8
	public static float GetTotalAllocatedMemoryGB()
	{
		return (float)GC.GetTotalMemory(true) / 1024f / 1024f;
	}

	// Token: 0x060039EA RID: 14826 RVA: 0x003518B8 File Offset: 0x0034FAB8
	public static void RunHeapPreAllocation()
	{
		if (!MemoryControllerClass.Settings.HeapPreAllocationEnabled)
		{
			Action<string> logger = MemoryControllerClass.Logger;
			if (logger == null)
			{
				return;
			}
			logger("Heap pre-allocation - disabled");
			return;
		}
		else
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num = Math.Max(0, MemoryControllerClass.Settings.HeapPreAllocationMB);
			Action<string> logger2 = MemoryControllerClass.Logger;
			if (logger2 != null)
			{
				logger2(string.Format("Heap pre-allocation - {0}MBs", num));
			}
			if (num <= 0)
			{
				return;
			}
			object[] array = new object[1024 * num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new byte[1024];
			}
			stopwatch.Stop();
			Action<string> logger3 = MemoryControllerClass.Logger;
			if (logger3 == null)
			{
				return;
			}
			logger3(string.Format("Heap pre-allocation for {0} mBs took {1}", num, stopwatch.ElapsedMilliseconds));
			return;
		}
	}

	// Token: 0x060039EB RID: 14827
	[DllImport("psapi.dll", EntryPoint = "EmptyWorkingSet")]
	public static extern bool EmptyWorkingSet_1(IntPtr hProcess);

	// Token: 0x04002E2D RID: 11821
	[NonSerialized]
	public const float Float_0 = 600f;

	// Token: 0x04002E2E RID: 11822
	[NonSerialized]
	public static float Float_1;

	// Token: 0x04002E2F RID: 11823
	[CompilerGenerated]
	[NonSerialized]
	public static MemoryControllerClass.MemoryManagementSettings MemoryManagementSettings_0;

	// Token: 0x04002E30 RID: 11824
	public static Action<string> Logger = new Action<string>(MemoryControllerClass.Class491.class491_0.method_0);

	// Token: 0x02002435 RID: 9269
	[Serializable]
	public struct MemoryManagementSettings
	{
		// Token: 0x0400D6C5 RID: 54981
		public static readonly MemoryControllerClass.MemoryManagementSettings Default = new MemoryControllerClass.MemoryManagementSettings
		{
			HeapPreAllocationEnabled = false,
			HeapPreAllocationMB = 200,
			OverrideRamCleanerSettings = false,
			RamCleanerEnabled = true,
			GigabytesRequiredToDisableGCDuringRaid = 12,
			AggressiveGC = true
		};

		// Token: 0x0400D6C6 RID: 54982
		public bool HeapPreAllocationEnabled;

		// Token: 0x0400D6C7 RID: 54983
		public int HeapPreAllocationMB;

		// Token: 0x0400D6C8 RID: 54984
		public bool OverrideRamCleanerSettings;

		// Token: 0x0400D6C9 RID: 54985
		public bool RamCleanerEnabled;

		// Token: 0x0400D6CA RID: 54986
		public int GigabytesRequiredToDisableGCDuringRaid;

		// Token: 0x0400D6CB RID: 54987
		public bool AggressiveGC;
	}

	// Token: 0x02002436 RID: 9270
	[CompilerGenerated]
	[Serializable]
	public class Class491
	{
		// Token: 0x0601138C RID: 70540 RVA: 0x002331E5 File Offset: 0x002313E5
		public void method_0(string s)
		{
			UnityEngine.Debug.Log(s);
		}

		// Token: 0x0400D6CC RID: 54988
		public static readonly MemoryControllerClass.Class491 class491_0 = new MemoryControllerClass.Class491();
	}
}
