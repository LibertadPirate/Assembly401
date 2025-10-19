using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.LowLevel;

// Token: 0x02000DF8 RID: 3576
public abstract class GClass1469
{
	// Token: 0x06006ED4 RID: 28372 RVA: 0x00444CF8 File Offset: 0x00442EF8
	[Conditional("DEVELOPMENT_BUILD")]
	public static void smethod_0()
	{
		PlayerLoopSystem playerLoopSystem = PlayerLoop.GetDefaultPlayerLoop();
		playerLoopSystem = GClass1469.smethod_2(playerLoopSystem, 0, playerLoopSystem.updateFunction);
		PlayerLoop.SetPlayerLoop(playerLoopSystem);
	}

	// Token: 0x06006ED5 RID: 28373 RVA: 0x00444D20 File Offset: 0x00442F20
	public static void smethod_1(int level, string name)
	{
		for (int i = level; i <= GClass1469.Int_0; i++)
		{
			GClass1469.Gclass23_0.EndSample();
		}
		GClass1469.Gclass23_0.BeginSample(name);
		GClass1469.Int_0 = level;
	}

	// Token: 0x06006ED6 RID: 28374 RVA: 0x00444D58 File Offset: 0x00442F58
	public static PlayerLoopSystem smethod_2(PlayerLoopSystem system, int level, IntPtr nullFnc)
	{
		GClass1469.Class932 @class = new GClass1469.Class932();
		@class.level = level;
		@class.systemDelegate = null;
		if (system.updateFunction.ToInt64() != 0L)
		{
			IntPtr ptr = Marshal.ReadIntPtr(system.updateFunction);
			if (ptr.ToInt64() != 0L)
			{
				@class.systemDelegate = (GClass1469.Delegate5)Marshal.GetDelegateForFunctionPointer(ptr, typeof(GClass1469.Delegate5));
			}
		}
		@class.type = system.type;
		system.updateDelegate = new PlayerLoopSystem.UpdateFunction(@class.method_0);
		system.updateFunction = nullFnc;
		if (system.subSystemList == null)
		{
			return system;
		}
		for (int i = 0; i < system.subSystemList.Length; i++)
		{
			system.subSystemList[i] = GClass1469.smethod_2(system.subSystemList[i], @class.level + 1, nullFnc);
		}
		return system;
	}

	// Token: 0x040060CF RID: 24783
	[NonSerialized]
	public static int Int_0 = 0;

	// Token: 0x040060D0 RID: 24784
	[NonSerialized]
	public static GClass23 Gclass23_0 = new GClass23();

	// Token: 0x020027D1 RID: 10193
	// (Invoke) Token: 0x06011DDF RID: 73183
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate uint Delegate5();

	// Token: 0x020027D2 RID: 10194
	[CompilerGenerated]
	public class Class932
	{
		// Token: 0x06011DE3 RID: 73187 RVA: 0x0023A37E File Offset: 0x0023857E
		public void method_0()
		{
			GClass1469.smethod_1(this.level, this.type.Name);
			if (this.systemDelegate != null)
			{
				this.systemDelegate();
			}
		}

		// Token: 0x0400E6D4 RID: 59092
		public int level;

		// Token: 0x0400E6D5 RID: 59093
		public Type type;

		// Token: 0x0400E6D6 RID: 59094
		public GClass1469.Delegate5 systemDelegate;
	}
}
