using System;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x0200054B RID: 1355
public class AutoPopper : MonoBehaviour
{
	// Token: 0x06002C2B RID: 11307 RVA: 0x00193F87 File Offset: 0x00192187
	public void Start()
	{
		this.Target.OnHitAction += this.method_0;
	}

	// Token: 0x06002C2C RID: 11308 RVA: 0x00193FA0 File Offset: 0x001921A0
	public void method_0(DamageInfoStruct obj)
	{
		this.MovingPart.localRotation = Quaternion.Euler(this.HitRotation);
		this.float_0 = this.HitTime;
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x003260E4 File Offset: 0x003242E4
	public void Update()
	{
		if (this.float_0 > 0f)
		{
			this.float_0 -= Time.deltaTime;
			if (this.float_0 <= 0f)
			{
				this.MovingPart.localRotation = Quaternion.Euler(this.DefaultRotation);
			}
		}
	}

	// Token: 0x0400231F RID: 8991
	public Transform MovingPart;

	// Token: 0x04002320 RID: 8992
	public BallisticCollider Target;

	// Token: 0x04002321 RID: 8993
	public Vector3 DefaultRotation;

	// Token: 0x04002322 RID: 8994
	public Vector3 HitRotation = new Vector3(90f, 0f, 0f);

	// Token: 0x04002323 RID: 8995
	public float HitTime = 3f;

	// Token: 0x04002324 RID: 8996
	private float float_0;
}
