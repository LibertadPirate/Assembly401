using System;

// Token: 0x0200110F RID: 4367
public struct ExplosiveHitArmorColliderStruct
{
	// Token: 0x06008813 RID: 34835 RVA: 0x001D2978 File Offset: 0x001D0B78
	public override int GetHashCode()
	{
		return (391 + this.BodyPartColliderType.GetHashCode()) * 23 + this.ArmorPlateCollider.GetHashCode();
	}

	// Token: 0x06008814 RID: 34836 RVA: 0x001D29A6 File Offset: 0x001D0BA6
	public ExplosiveHitArmorColliderStruct(EBodyPartColliderType bodyPartColliderType, EArmorPlateCollider armorPlateCollider)
	{
		this.BodyPartColliderType = bodyPartColliderType;
		this.ArmorPlateCollider = armorPlateCollider;
	}

	// Token: 0x04007155 RID: 29013
	public EBodyPartColliderType BodyPartColliderType;

	// Token: 0x04007156 RID: 29014
	public EArmorPlateCollider ArmorPlateCollider;
}
