using System;
using UnityEngine;

// Token: 0x020006C2 RID: 1730
public abstract class BaseSystemComponent<T> : MonoBehaviour, GInterface31 where T : BaseSystemComponent<T>, GInterface31
{
	// Token: 0x06003975 RID: 14709 RVA: 0x0019D6A0 File Offset: 0x0019B8A0
	public virtual void OnEnable()
	{
		GClass862.RegisterInSystem<T>((T)((object)this));
	}

	// Token: 0x06003976 RID: 14710 RVA: 0x0019D6AD File Offset: 0x0019B8AD
	public virtual void OnDisable()
	{
		GClass862.UnregisterInSystem<T>((T)((object)this));
	}

	// Token: 0x06003977 RID: 14711 RVA: 0x0019D6BA File Offset: 0x0019B8BA
	public BaseSystemComponent()
	{
	}
}
