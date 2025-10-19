using System;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001D42 RID: 7490
public struct DamageInfoStruct
{
	// Token: 0x1700278D RID: 10125
	// (get) Token: 0x0600E534 RID: 58676 RVA: 0x002106EE File Offset: 0x0020E8EE
	public bool Blunt
	{
		get
		{
			return this.DeflectedBy != null || this.BlockedBy != null;
		}
	}

	// Token: 0x1700278E RID: 10126
	// (get) Token: 0x0600E535 RID: 58677 RVA: 0x0021070A File Offset: 0x0020E90A
	public bool HaveOwner
	{
		get
		{
			return this.Player != null && this.Player.iPlayer != null;
		}
	}

	// Token: 0x1700278F RID: 10127
	// (get) Token: 0x0600E536 RID: 58678 RVA: 0x00210724 File Offset: 0x0020E924
	public bool Penetrated
	{
		get
		{
			return this.BlockedBy == null || this.DeflectedBy == null;
		}
	}

	// Token: 0x0600E537 RID: 58679 RVA: 0x005A7814 File Offset: 0x005A5A14
	public DamageInfoStruct(EDamageType damageType, EftBulletClass shot)
	{
		this.DamageType = damageType;
		this.Damage = (shot.AvoidAdditionalDamage ? 0f : shot.Damage);
		this.PenetrationPower = shot.PenetrationPower;
		this.HitCollider = shot.HitCollider;
		this.Direction = shot.Direction;
		this.HitPoint = shot.HitPoint;
		this.HitNormal = shot.HitNormal;
		this.HittedBallisticCollider = shot.HittedBallisticCollider;
		this.Player = shot.Player;
		this.Weapon = shot.Weapon;
		this.FireIndex = shot.FireIndex;
		this.DelayedDamage = shot.DelayedDamage;
		this.ArmorDamage = shot.ArmorDamage;
		this.DeflectedBy = shot.DeflectedBy;
		this.BlockedBy = shot.BlockedBy;
		this.MasterOrigin = shot.MasterOrigin;
		this.IsForwardHit = shot.IsForwardHit;
		this.SourceId = shot.Ammo.TemplateId;
		AmmoItemClass ammoItemClass = shot.Ammo as AmmoItemClass;
		if (ammoItemClass != null)
		{
			this.StaminaBurnRate = ammoItemClass.StaminaBurnRate;
			this.HeavyBleedingDelta = ammoItemClass.HeavyBleedingDelta;
			this.LightBleedingDelta = ammoItemClass.LightBleedingDelta;
		}
		else
		{
			float lightBleedingDelta = 0f;
			float num = 0f;
			this.LightBleedingDelta = lightBleedingDelta;
			float heavyBleedingDelta = num;
			num = 0f;
			this.HeavyBleedingDelta = heavyBleedingDelta;
			this.StaminaBurnRate = num;
			KnifeItemClass knifeItemClass = this.Weapon as KnifeItemClass;
			if (knifeItemClass != null)
			{
				this.StaminaBurnRate = knifeItemClass.KnifeComponent.Template.StaminaBurnRate;
			}
		}
		this.DidBodyDamage = 0f;
		this.DidArmorDamage = 0f;
		this.OverDamageFrom = null;
		this.BodyPartColliderType = EBodyPartColliderType.None;
		this.BleedBlock = false;
	}

	// Token: 0x0600E538 RID: 58680 RVA: 0x005A79BC File Offset: 0x005A5BBC
	public DamageInfoStruct GetOverDamage(EBodyPart sourceBodyPart)
	{
		DamageInfoStruct result = this;
		result.OverDamageFrom = new EBodyPart?(sourceBodyPart);
		return result;
	}

	// Token: 0x0400AD36 RID: 44342
	public EDamageType DamageType;

	// Token: 0x0400AD37 RID: 44343
	public float Damage;

	// Token: 0x0400AD38 RID: 44344
	public float PenetrationPower;

	// Token: 0x0400AD39 RID: 44345
	public Collider HitCollider;

	// Token: 0x0400AD3A RID: 44346
	public Vector3 Direction;

	// Token: 0x0400AD3B RID: 44347
	public Vector3 HitPoint;

	// Token: 0x0400AD3C RID: 44348
	public Vector3 MasterOrigin;

	// Token: 0x0400AD3D RID: 44349
	public Vector3 HitNormal;

	// Token: 0x0400AD3E RID: 44350
	public BallisticCollider HittedBallisticCollider;

	// Token: 0x0400AD3F RID: 44351
	public IPlayerOwner Player;

	// Token: 0x0400AD40 RID: 44352
	public Item Weapon;

	// Token: 0x0400AD41 RID: 44353
	public int FireIndex;

	// Token: 0x0400AD42 RID: 44354
	public float ArmorDamage;

	// Token: 0x0400AD43 RID: 44355
	public bool IsForwardHit;

	// Token: 0x0400AD44 RID: 44356
	public float HeavyBleedingDelta;

	// Token: 0x0400AD45 RID: 44357
	public float LightBleedingDelta;

	// Token: 0x0400AD46 RID: 44358
	public bool BleedBlock;

	// Token: 0x0400AD47 RID: 44359
	public bool DelayedDamage;

	// Token: 0x0400AD48 RID: 44360
	public MongoID? DeflectedBy;

	// Token: 0x0400AD49 RID: 44361
	public MongoID? BlockedBy;

	// Token: 0x0400AD4A RID: 44362
	public float StaminaBurnRate;

	// Token: 0x0400AD4B RID: 44363
	public float DidBodyDamage;

	// Token: 0x0400AD4C RID: 44364
	public float DidArmorDamage;

	// Token: 0x0400AD4D RID: 44365
	public string SourceId;

	// Token: 0x0400AD4E RID: 44366
	public EBodyPart? OverDamageFrom;

	// Token: 0x0400AD4F RID: 44367
	public EBodyPartColliderType BodyPartColliderType;
}
