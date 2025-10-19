using System;
using UnityEngine;

// Token: 0x0200045B RID: 1115
public class BotsGroupLaying
{
	// Token: 0x06002430 RID: 9264 RVA: 0x0018F094 File Offset: 0x0018D294
	public void StartLay()
	{
		this.EndLay = Time.time + GClass856.GreateRandom(2f);
	}

	// Token: 0x06002431 RID: 9265 RVA: 0x0018F0AC File Offset: 0x0018D2AC
	public bool CanLay()
	{
		return Time.time > this.EndLay;
	}

	// Token: 0x04001990 RID: 6544
	[NonSerialized]
	public const float STANDART_PERIOD = 2f;

	// Token: 0x04001991 RID: 6545
	[NonSerialized]
	public float EndLay;
}
