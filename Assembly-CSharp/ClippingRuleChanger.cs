using System;
using UnityEngine;

// Token: 0x02000790 RID: 1936
public class ClippingRuleChanger : MonoBehaviour
{
	// Token: 0x17000A08 RID: 2568
	// (get) Token: 0x06004042 RID: 16450 RVA: 0x001A27D0 File Offset: 0x001A09D0
	public EClippingCustoms GetClippingCustoms
	{
		get
		{
			return this._clippingCustoms;
		}
	}

	// Token: 0x04003462 RID: 13410
	[SerializeField]
	private EClippingCustoms _clippingCustoms;
}
