using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000F65 RID: 3941
public class GClass1711 : IPlayerOwner
{
	// Token: 0x1700121D RID: 4637
	// (get) Token: 0x06007BE1 RID: 31713 RVA: 0x001CACB8 File Offset: 0x001C8EB8
	public IPlayer iPlayer
	{
		get
		{
			return this.ObservedPlayerView_0;
		}
	}

	// Token: 0x1700121E RID: 4638
	// (get) Token: 0x06007BE2 RID: 31714 RVA: 0x001CACC0 File Offset: 0x001C8EC0
	public IAIData AIData
	{
		get
		{
			return this.ObservedPlayerView_0.AIData;
		}
	}

	// Token: 0x1700121F RID: 4639
	// (get) Token: 0x06007BE3 RID: 31715 RVA: 0x001CACCD File Offset: 0x001C8ECD
	public float AverageRotationSpeed
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.StateContext.AverageRotationSpeed;
		}
	}

	// Token: 0x17001220 RID: 4640
	// (get) Token: 0x06007BE4 RID: 31716 RVA: 0x001CACE4 File Offset: 0x001C8EE4
	public float BotSoundCoef
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.InfoContainer.BotSoundCoef;
		}
	}

	// Token: 0x17001221 RID: 4641
	// (get) Token: 0x06007BE5 RID: 31717 RVA: 0x001CACFB File Offset: 0x001C8EFB
	public float SoundRadius
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.InfoContainer.SoundRadius;
		}
	}

	// Token: 0x17001222 RID: 4642
	// (get) Token: 0x06007BE6 RID: 31718 RVA: 0x001CAD12 File Offset: 0x001C8F12
	public Vector3 Velocity
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.StateContext.Velocity;
		}
	}

	// Token: 0x17001223 RID: 4643
	// (get) Token: 0x06007BE7 RID: 31719 RVA: 0x001CAD29 File Offset: 0x001C8F29
	public bool IsAI
	{
		get
		{
			return this.ObservedPlayerView_0.IsAI;
		}
	}

	// Token: 0x17001224 RID: 4644
	// (get) Token: 0x06007BE8 RID: 31720 RVA: 0x001CAD36 File Offset: 0x001C8F36
	public string Nickname
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.InfoContainer.NickName;
		}
	}

	// Token: 0x17001225 RID: 4645
	// (get) Token: 0x06007BE9 RID: 31721 RVA: 0x001CAD4D File Offset: 0x001C8F4D
	public bool IsZombie
	{
		get
		{
			IPlayer iPlayer = this.iPlayer;
			return iPlayer != null && iPlayer.Profile.Info.Settings.UseSimpleAnimator;
		}
	}

	// Token: 0x06007BEA RID: 31722 RVA: 0x001CAD6F File Offset: 0x001C8F6F
	public bool HasBodyPartCollider(Collider col)
	{
		return this.ObservedPlayerView_0.PlayerBones.BodyPartCollidersHashSet.Contains(col);
	}

	// Token: 0x17001226 RID: 4646
	// (get) Token: 0x06007BEB RID: 31723 RVA: 0x001CAD87 File Offset: 0x001C8F87
	public ICharacterController CharacterController
	{
		get
		{
			return this.ObservedPlayerView_0.CharacterController;
		}
	}

	// Token: 0x17001227 RID: 4647
	// (get) Token: 0x06007BEC RID: 31724 RVA: 0x001CAD94 File Offset: 0x001C8F94
	public EPlayerState CurrentStataName
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CurrentStateName;
		}
	}

	// Token: 0x17001228 RID: 4648
	// (get) Token: 0x06007BED RID: 31725 RVA: 0x001CADB0 File Offset: 0x001C8FB0
	public float CharacterSpeed
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CharacterMovementSpeed;
		}
	}

	// Token: 0x17001229 RID: 4649
	// (get) Token: 0x06007BEE RID: 31726 RVA: 0x001CADCC File Offset: 0x001C8FCC
	public WeaponSoundPlayer WeaponSoundPlayer
	{
		get
		{
			ObservedPlayerControllerClass observedPlayerController = this.ObservedPlayerView_0.ObservedPlayerController;
			if (observedPlayerController == null)
			{
				return null;
			}
			HandsControllerClass handsController = observedPlayerController.HandsController;
			if (handsController == null)
			{
				return null;
			}
			return handsController.WeaponSoundPlayer;
		}
	}

	// Token: 0x1700122A RID: 4650
	// (get) Token: 0x06007BEF RID: 31727 RVA: 0x004693EC File Offset: 0x004675EC
	public string ItemInHandTemplateID
	{
		get
		{
			Item itemInHands = this.ObservedPlayerView_0.ObservedPlayerController.HandsController.ItemInHands;
			MongoID? mongoID = (itemInHands != null) ? new MongoID?(itemInHands.TemplateId) : null;
			if (mongoID == null)
			{
				return null;
			}
			return mongoID.GetValueOrDefault();
		}
	}

	// Token: 0x1700122B RID: 4651
	// (get) Token: 0x06007BF0 RID: 31728 RVA: 0x001CADEF File Offset: 0x001C8FEF
	public GInterface270 MovementContextAdapter { get; }

	// Token: 0x1700122C RID: 4652
	// (get) Token: 0x06007BF1 RID: 31729 RVA: 0x001CADF7 File Offset: 0x001C8FF7
	public EPointOfView PointOfView
	{
		get
		{
			return EPointOfView.ThirdPerson;
		}
	}

	// Token: 0x06007BF2 RID: 31730 RVA: 0x001CADFA File Offset: 0x001C8FFA
	public void ShotReactions(DamageInfoStruct shot, EBodyPart bodyPart)
	{
		this.ObservedPlayerView_0.ReactionOnShot(shot, bodyPart);
	}

	// Token: 0x06007BF3 RID: 31731 RVA: 0x00469440 File Offset: 0x00467640
	public ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId)
	{
		if (!this.ObservedPlayerView_0.HealthController.IsAlive)
		{
			return null;
		}
		bool flag = damageInfo.DeflectedBy != null;
		MaterialType material = MaterialType.Body;
		MongoID? hitArmorID = null;
		if (flag)
		{
			material = MaterialType.HelmetRicochet;
		}
		else
		{
			foreach (GClass2903 gclass in this.IEnumerable_0)
			{
				if (gclass.ShotMatches(colliderType, armorPlateCollider))
				{
					material = gclass.material;
					hitArmorID = new MongoID?(gclass.itemID);
					break;
				}
			}
		}
		ShotInfoClass shotInfoClass = new ShotInfoClass();
		shotInfoClass.PoV = EPointOfView.ThirdPerson;
		shotInfoClass.Penetrated = damageInfo.Penetrated;
		shotInfoClass.Material = material;
		shotInfoClass.HitArmorID = hitArmorID;
		this.ObservedPlayerView_0.ReactionOnShot(damageInfo, bodyPartType);
		return shotInfoClass;
	}

	// Token: 0x1700122D RID: 4653
	// (get) Token: 0x06007BF4 RID: 31732 RVA: 0x001CAE09 File Offset: 0x001C9009
	public HitReaction HitReaction
	{
		get
		{
			return this.ObservedPlayerView_0.HitReaction;
		}
	}

	// Token: 0x1700122E RID: 4654
	// (get) Token: 0x06007BF5 RID: 31733 RVA: 0x001CAE16 File Offset: 0x001C9016
	public IEnumerable<GClass2903> IEnumerable_0
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.ArmorInfoController.ObservedPlayerArmors.Values;
		}
	}

	// Token: 0x06007BF6 RID: 31734 RVA: 0x001CAE32 File Offset: 0x001C9032
	public GClass1711(ObservedPlayerView player)
	{
		this.ObservedPlayerView_0 = player;
		this.MovementContextAdapter = new GClass2584(this.ObservedPlayerView_0.ObservedPlayerController.StateContext);
	}

	// Token: 0x06007BF7 RID: 31735 RVA: 0x001CAE5C File Offset: 0x001C905C
	public void Dispose()
	{
		GInterface270 movementContextAdapter = this.MovementContextAdapter;
		if (movementContextAdapter == null)
		{
			return;
		}
		movementContextAdapter.Dispose();
	}

	// Token: 0x0400682D RID: 26669
	[CompilerGenerated]
	[NonSerialized]
	public GInterface270 Ginterface270_0;

	// Token: 0x0400682E RID: 26670
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;
}
