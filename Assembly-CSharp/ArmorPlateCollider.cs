using System;

// Token: 0x0200054A RID: 1354
public class ArmorPlateCollider : BodyPartCollider
{
	// Token: 0x06002C28 RID: 11304 RVA: 0x00193F4A File Offset: 0x0019214A
	public override void InitColliderSettings()
	{
	}

	// Token: 0x06002C29 RID: 11305 RVA: 0x00193F4C File Offset: 0x0019214C
	public override ShotInfoClass ApplyHit(DamageInfoStruct damageInfo, ShotIdStruct shotID)
	{
		if (this.playerBridge != null && damageInfo.IsForwardHit)
		{
			return this.playerBridge.ApplyShot(damageInfo, this.BodyPartType, this.BodyPartColliderType, this.ArmorPlateColliderType, shotID);
		}
		return null;
	}

	// Token: 0x0400231E RID: 8990
	public EArmorPlateCollider ArmorPlateColliderType;
}
