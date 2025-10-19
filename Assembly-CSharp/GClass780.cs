using System;

// Token: 0x0200063D RID: 1597
public abstract class GClass780
{
	// Token: 0x06003608 RID: 13832 RVA: 0x0019AB80 File Offset: 0x00198D80
	public static bool IsHeadCollider(this EBodyPartColliderType colliderType)
	{
		return colliderType == EBodyPartColliderType.Ears || colliderType == EBodyPartColliderType.Eyes || colliderType == EBodyPartColliderType.Jaw || colliderType == EBodyPartColliderType.BackHead || colliderType == EBodyPartColliderType.HeadCommon || colliderType == EBodyPartColliderType.NeckBack || colliderType == EBodyPartColliderType.NeckFront || colliderType == EBodyPartColliderType.ParietalHead;
	}
}
