using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001B96 RID: 7062
public class GClass3553 : GClass3542
{
	// Token: 0x1700248F RID: 9359
	// (get) Token: 0x0600D677 RID: 54903 RVA: 0x00205F97 File Offset: 0x00204197
	public IPlayer FiredPlayer
	{
		get
		{
			return this.Iplayer_0;
		}
	}

	// Token: 0x17002490 RID: 9360
	// (get) Token: 0x0600D678 RID: 54904 RVA: 0x00205F9F File Offset: 0x0020419F
	public Vector3 PlayerPosOnFiredFlare
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x17002491 RID: 9361
	// (get) Token: 0x0600D679 RID: 54905 RVA: 0x00205FA7 File Offset: 0x002041A7
	public AmmoTemplate AmmoTemplate
	{
		get
		{
			return this.AmmoTemplate_0;
		}
	}

	// Token: 0x0600D67A RID: 54906 RVA: 0x00205FAF File Offset: 0x002041AF
	public void Invoke(IPlayer firedPlayer, Vector3 playerPosOnFiredFlare, Vector3 flarePosition, AmmoTemplate ammoTemplate)
	{
		this.Iplayer_0 = firedPlayer;
		this.Vector3_0 = playerPosOnFiredFlare;
		this.Vector3_1 = flarePosition;
		this.AmmoTemplate_0 = ammoTemplate;
		base.Invoke();
	}

	// Token: 0x0600D67B RID: 54907 RVA: 0x00205FD4 File Offset: 0x002041D4
	public override void Reset()
	{
		this.Iplayer_0 = null;
	}

	// Token: 0x0400A538 RID: 42296
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A539 RID: 42297
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A53A RID: 42298
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400A53B RID: 42299
	[NonSerialized]
	public AmmoTemplate AmmoTemplate_0;
}
