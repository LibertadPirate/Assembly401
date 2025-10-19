using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001D47 RID: 7495
public abstract class GClass3736
{
	// Token: 0x170027A6 RID: 10150
	// (get) Token: 0x0600E58F RID: 58767 RVA: 0x00210B41 File Offset: 0x0020ED41
	public static GStruct442[] Withdraw
	{
		get
		{
			return GClass3736.Gclass835_0.Withdraw();
		}
	}

	// Token: 0x0600E590 RID: 58768 RVA: 0x00210B4D File Offset: 0x0020ED4D
	public static void Return(GStruct442[] history)
	{
		GClass3736.Gclass835_0.Return(history);
	}

	// Token: 0x0400ADA4 RID: 44452
	[NonSerialized]
	public static GClass835<GStruct442[]> Gclass835_0 = new GClass835<GStruct442[]>(15, new Func<GStruct442[]>(GClass3736.Class2722.class2722_0.method_0), null, null);

	// Token: 0x02003399 RID: 13209
	[CompilerGenerated]
	[Serializable]
	public class Class2722
	{
		// Token: 0x060148BE RID: 84158 RVA: 0x002570B1 File Offset: 0x002552B1
		public GStruct442[] method_0()
		{
			return new GStruct442[(int)Mathf.Round(1300f)];
		}

		// Token: 0x04011365 RID: 70501
		public static readonly GClass3736.Class2722 class2722_0 = new GClass3736.Class2722();
	}
}
