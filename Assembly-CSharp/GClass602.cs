using System;
using EFT;
using UnityEngine;

// Token: 0x0200048A RID: 1162
public class GClass602
{
	// Token: 0x060026C1 RID: 9921 RVA: 0x001907AE File Offset: 0x0018E9AE
	public GClass602(EnemyInfo enemyByRequester)
	{
		this.EnemyByRequester = enemyByRequester;
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x001907BD File Offset: 0x0018E9BD
	public GClass602(Vector3 point)
	{
		this.Vector3_0 = point;
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x001907CC File Offset: 0x0018E9CC
	public bool IsTarget(IPlayer person)
	{
		return this.EnemyByRequester != null && this.EnemyByRequester.Person == person;
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x0030E3E0 File Offset: 0x0030C5E0
	public Vector3 ShootPos()
	{
		if (this.EnemyByRequester != null)
		{
			return this.EnemyByRequester.EnemyLastPosition + Vector3.up * 0.8f;
		}
		return this.Vector3_0 + Vector3.up * 0.8f;
	}

	// Token: 0x04001AED RID: 6893
	public EnemyInfo EnemyByRequester;

	// Token: 0x04001AEE RID: 6894
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001AEF RID: 6895
	[NonSerialized]
	public Vector3 Vector3_1;
}
