using System;
using EFT;
using UnityEngine;

// Token: 0x020003A5 RID: 933
public abstract class GClass356 : BaseBrain
{
	// Token: 0x06001DFB RID: 7675 RVA: 0x0018ADC6 File Offset: 0x00188FC6
	public GClass356(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001DFC RID: 7676
	public abstract void SetCorePosition(Vector3 pos);
}
