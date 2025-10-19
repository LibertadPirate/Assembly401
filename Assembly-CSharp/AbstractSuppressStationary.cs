using System;
using EFT;
using UnityEngine;

// Token: 0x0200043A RID: 1082
public abstract class AbstractSuppressStationary : GClass429
{
	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x06002330 RID: 9008 RVA: 0x0018E381 File Offset: 0x0018C581
	// (set) Token: 0x06002331 RID: 9009 RVA: 0x0018E389 File Offset: 0x0018C589
	public float EndSuppressTime { get; set; }

	// Token: 0x170005B7 RID: 1463
	// (get) Token: 0x06002332 RID: 9010 RVA: 0x0018E392 File Offset: 0x0018C592
	// (set) Token: 0x06002333 RID: 9011 RVA: 0x0018E39A File Offset: 0x0018C59A
	public float StartArtSupress { get; set; }

	// Token: 0x170005B8 RID: 1464
	// (get) Token: 0x06002334 RID: 9012
	public abstract bool Usable { get; }

	// Token: 0x06002335 RID: 9013 RVA: 0x0018E3A3 File Offset: 0x0018C5A3
	public AbstractSuppressStationary(BotSuppressStationary suppressStationary, BotOwner bot) : base(bot)
	{
		this.SuppressStationary = suppressStationary;
	}

	// Token: 0x06002336 RID: 9014
	public abstract bool CanStartSuppressAt(Vector3 enemyPos);

	// Token: 0x06002337 RID: 9015
	public abstract bool CanStartSupressEnemy(EnemyInfo memoryGoalEnemy);

	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x06002338 RID: 9016 RVA: 0x0018E3B3 File Offset: 0x0018C5B3
	public bool IsInProcess
	{
		get
		{
			return this.EndSuppressTime > Time.time;
		}
	}

	// Token: 0x06002339 RID: 9017 RVA: 0x0018E3C2 File Offset: 0x0018C5C2
	public virtual bool IsReady()
	{
		return this.SuppressStationary.PointToArtSuppress != null && this.EndSuppressTime > Time.time;
	}

	// Token: 0x0600233A RID: 9018
	public abstract void StopExternal(Vector3 badPos);

	// Token: 0x0600233B RID: 9019 RVA: 0x0018E3E1 File Offset: 0x0018C5E1
	public void SetPeriod(float sec)
	{
		this.EndSuppressTime = Time.time + sec;
		this.StartArtSupress = Time.time;
	}

	// Token: 0x0600233C RID: 9020 RVA: 0x003055E8 File Offset: 0x003037E8
	public bool IsAtSector(Vector3 point)
	{
		return !(this.BotOwner_0.WeaponManager.Stationary.CurLink == null) && this.BotOwner_0.WeaponManager.Stationary.IsEnemyAtSector(this.BotOwner_0.WeaponManager.Stationary.CurLink, point);
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x0018E3FB File Offset: 0x0018C5FB
	public void Stop()
	{
		this.EndSuppressTime = Time.time;
	}

	// Token: 0x04001918 RID: 6424
	[NonSerialized]
	public BotSuppressStationary SuppressStationary;
}
