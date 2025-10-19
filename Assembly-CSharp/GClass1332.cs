using System;
using UnityEngine;

// Token: 0x02000CDB RID: 3291
public abstract class GClass1332<T, U> : GInterface122 where T : StateMachineBehaviour where U : GClass1328, new()
{
	// Token: 0x060065E5 RID: 26085 RVA: 0x001BC3E5 File Offset: 0x001BA5E5
	public virtual U InternalCreate(T behaviour, GClass1312 state)
	{
		return GClass1328.Create<U>(state);
	}

	// Token: 0x060065E6 RID: 26086 RVA: 0x00421BB0 File Offset: 0x0041FDB0
	public GClass1328 Create(StateMachineBehaviour behaviour, GClass1312 state)
	{
		T behaviour2 = behaviour as T;
		return this.InternalCreate(behaviour2, state);
	}

	// Token: 0x060065E7 RID: 26087 RVA: 0x001BC3ED File Offset: 0x001BA5ED
	public GClass1332()
	{
	}
}
