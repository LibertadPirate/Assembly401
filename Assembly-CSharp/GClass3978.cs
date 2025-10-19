using System;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020020FB RID: 8443
public class GClass3978 : GInterface505
{
	// Token: 0x0601081F RID: 67615 RVA: 0x0022BC68 File Offset: 0x00229E68
	public GClass3978()
	{
		this.Collider_0 = new Collider[1];
	}

	// Token: 0x06010820 RID: 67616 RVA: 0x0022BC7C File Offset: 0x00229E7C
	public void Initialize(Weapon weapon, IPlayer player, GInterface509 settings, WeightMultipliers weightMultipliers)
	{
		this.Ginterface509_0 = settings;
		this.Iplayer_0 = player;
		this.Weapon_0 = weapon;
		this.WeightMultipliers_0 = weightMultipliers;
	}

	// Token: 0x06010821 RID: 67617 RVA: 0x0062F7A8 File Offset: 0x0062D9A8
	public bool HandleCollider(Collider collider, GStruct455 unit)
	{
		if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
		{
			this.method_1(collider, unit);
		}
		return this.method_0(collider) || Singleton<GameWorld>.Instance.GetPlayerByCollider(collider) != null || !this.method_2(collider, LayerMaskClass.PlayerCollisionsMask);
	}

	// Token: 0x06010822 RID: 67618 RVA: 0x0062F7FC File Offset: 0x0062D9FC
	public bool method_0(Collider collision)
	{
		WindowBreaker componentInParent = collision.gameObject.GetComponentInParent<WindowBreaker>();
		if (componentInParent == null)
		{
			return false;
		}
		BallisticCollider ballisticCollider = componentInParent.IsDamaged ? collision.gameObject.GetComponent<BallisticCollider>() : componentInParent.GlassBallisticCollider;
		if (!(ballisticCollider == null))
		{
			if (ballisticCollider.TypeOfMaterial == MaterialType.Glass)
			{
				DamageInfoStruct damageInfo = new DamageInfoStruct
				{
					DamageType = EDamageType.Explosion,
					HitPoint = collision.transform.position
				};
				ballisticCollider.ApplyHit(damageInfo, ShotIdStruct.EMPTY_SHOT_ID);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06010823 RID: 67619 RVA: 0x0062F888 File Offset: 0x0062DA88
	public void method_1(Collider collision, GStruct455 unit)
	{
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(collision);
		if (playerByCollider == null)
		{
			return;
		}
		if (playerByCollider.ActiveHealthController == null)
		{
			return;
		}
		if (!playerByCollider.ActiveHealthController.IsAlive)
		{
			return;
		}
		if (playerByCollider.BtrState == EPlayerBtrState.Inside)
		{
			ActiveHealthController activeHealthController = playerByCollider.ActiveHealthController;
			if (activeHealthController == null)
			{
				return;
			}
			activeHealthController.DoContusion(30f * unit.Weight, 1f);
			return;
		}
		else
		{
			ActiveHealthController activeHealthController2 = playerByCollider.ActiveHealthController;
			if (activeHealthController2 != null)
			{
				activeHealthController2.DoContusion(30f * unit.Weight, 1f);
			}
			ActiveHealthController activeHealthController3 = playerByCollider.ActiveHealthController;
			if (activeHealthController3 != null)
			{
				activeHealthController3.ChangeHydration(-100f * unit.Weight);
			}
			ActiveHealthController activeHealthController4 = playerByCollider.ActiveHealthController;
			if (activeHealthController4 != null)
			{
				activeHealthController4.ChangeEnergy(-100f * unit.Weight);
			}
			if (Physics.OverlapBoxNonAlloc(unit.WorldPosition, this.Ginterface509_0.Size * 0.5f * Vector3.one, this.Collider_0, Quaternion.identity, LayerMaskClass.HitColliderMask, QueryTriggerInteraction.Ignore) == 0)
			{
				return;
			}
			BodyPartCollider bodyPartCollider;
			if (this.Collider_0[0].TryGetComponent<BodyPartCollider>(out bodyPartCollider))
			{
				IPlayerOwner everExistedBridgeByProfileID = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(this.Iplayer_0.Profile.ProfileId);
				IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(collision);
				ArmorPlateCollider armorPlateCollider = bodyPartCollider as ArmorPlateCollider;
				EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
				float t = this.method_3(unit.Weight);
				DamageInfoStruct damageInfoStruct = new DamageInfoStruct
				{
					DamageType = EDamageType.ThermobaricExplosion,
					Damage = this.Ginterface509_0.UnitDamage.Evaluate(t),
					HitCollider = bodyPartCollider.Collider,
					Player = everExistedBridgeByProfileID,
					BodyPartColliderType = bodyPartCollider.BodyPartColliderType,
					Weapon = this.Weapon_0
				};
				alivePlayerBridgeByCollider.ApplyShot(damageInfoStruct, bodyPartCollider.BodyPartType, bodyPartCollider.BodyPartColliderType, armorPlateCollider2, ShotIdStruct.EMPTY_SHOT_ID);
				ActiveHealthController activeHealthController5 = playerByCollider.ActiveHealthController;
				if (activeHealthController5 == null)
				{
					return;
				}
				activeHealthController5.ApplyDamage(bodyPartCollider.BodyPartType, damageInfoStruct.Damage, damageInfoStruct);
			}
			return;
		}
	}

	// Token: 0x06010824 RID: 67620 RVA: 0x0022BC9B File Offset: 0x00229E9B
	public bool method_2(Collider collider, LayerMask layerMask)
	{
		return (layerMask.value & 1 << collider.gameObject.layer) != 0;
	}

	// Token: 0x06010825 RID: 67621 RVA: 0x0062FA88 File Offset: 0x0062DC88
	public float method_3(float weight)
	{
		foreach (CurveMultiplier curveMultiplier in this.WeightMultipliers_0.multipliers)
		{
			if (weight >= curveMultiplier.from && weight < curveMultiplier.to)
			{
				float t = Mathf.InverseLerp(curveMultiplier.from, curveMultiplier.to, weight);
				return Mathf.Lerp(curveMultiplier.multiplierFrom, curveMultiplier.multiplierTo, t);
			}
		}
		return weight;
	}

	// Token: 0x0400CB58 RID: 52056
	[NonSerialized]
	public Collider[] Collider_0;

	// Token: 0x0400CB59 RID: 52057
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400CB5A RID: 52058
	[NonSerialized]
	public Weapon Weapon_0;

	// Token: 0x0400CB5B RID: 52059
	[NonSerialized]
	public GInterface509 Ginterface509_0;

	// Token: 0x0400CB5C RID: 52060
	[NonSerialized]
	public WeightMultipliers WeightMultipliers_0;
}
