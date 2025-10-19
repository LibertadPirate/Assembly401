using System;
using EFT;
using UnityEngine;

// Token: 0x02000504 RID: 1284
[Serializable]
public class KhorovodPosition
{
	// Token: 0x06002A8C RID: 10892 RVA: 0x00192F25 File Offset: 0x00191125
	public Vector3 CalcPosition(float radius, float time)
	{
		return new Vector3(Mathf.Cos(this.angle + time), 0f, Mathf.Sin(this.angle + time)) * radius;
	}

	// Token: 0x040021E5 RID: 8677
	[HideInInspector]
	public float angle;

	// Token: 0x040021E6 RID: 8678
	public BotOwner attachedOwner;

	// Token: 0x040021E7 RID: 8679
	public bool havePhrase;
}
