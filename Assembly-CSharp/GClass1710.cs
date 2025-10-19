using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000F64 RID: 3940
public class GClass1710 : IPlayerOwner
{
	// Token: 0x1700120C RID: 4620
	// (get) Token: 0x06007BCB RID: 31691 RVA: 0x001CAB50 File Offset: 0x001C8D50
	public IPlayer iPlayer
	{
		get
		{
			return this.Player_0;
		}
	}

	// Token: 0x1700120D RID: 4621
	// (get) Token: 0x06007BCC RID: 31692 RVA: 0x001CAB58 File Offset: 0x001C8D58
	public IAIData AIData
	{
		get
		{
			return this.Player_0.AIData;
		}
	}

	// Token: 0x1700120E RID: 4622
	// (get) Token: 0x06007BCD RID: 31693 RVA: 0x001CAB65 File Offset: 0x001C8D65
	public float AverageRotationSpeed
	{
		get
		{
			return this.Player_0.MovementContext.AverageRotationSpeed.Avarage;
		}
	}

	// Token: 0x1700120F RID: 4623
	// (get) Token: 0x06007BCE RID: 31694 RVA: 0x001CAB7C File Offset: 0x001C8D7C
	public float BotSoundCoef
	{
		get
		{
			return this.Player_0.Skills.BotSoundCoef;
		}
	}

	// Token: 0x17001210 RID: 4624
	// (get) Token: 0x06007BCF RID: 31695 RVA: 0x001CAB93 File Offset: 0x001C8D93
	public float SoundRadius
	{
		get
		{
			return this.Player_0.Physical.SoundRadius;
		}
	}

	// Token: 0x17001211 RID: 4625
	// (get) Token: 0x06007BD0 RID: 31696 RVA: 0x001CABA5 File Offset: 0x001C8DA5
	public Vector3 Velocity
	{
		get
		{
			return this.Player_0._characterController.velocity;
		}
	}

	// Token: 0x17001212 RID: 4626
	// (get) Token: 0x06007BD1 RID: 31697 RVA: 0x001CABB7 File Offset: 0x001C8DB7
	public bool IsAI
	{
		get
		{
			return this.Player_0.IsAI;
		}
	}

	// Token: 0x17001213 RID: 4627
	// (get) Token: 0x06007BD2 RID: 31698 RVA: 0x001CABC4 File Offset: 0x001C8DC4
	public bool IsZombie
	{
		get
		{
			IPlayer iPlayer = this.iPlayer;
			return iPlayer != null && iPlayer.Profile.Info.Settings.UseSimpleAnimator;
		}
	}

	// Token: 0x06007BD3 RID: 31699 RVA: 0x001CABE6 File Offset: 0x001C8DE6
	public bool HasBodyPartCollider(Collider col)
	{
		return this.Player_0.HasBodyPartCollider(col);
	}

	// Token: 0x17001214 RID: 4628
	// (get) Token: 0x06007BD4 RID: 31700 RVA: 0x001CABF4 File Offset: 0x001C8DF4
	public ICharacterController CharacterController
	{
		get
		{
			return this.Player_0.CharacterController;
		}
	}

	// Token: 0x17001215 RID: 4629
	// (get) Token: 0x06007BD5 RID: 31701 RVA: 0x001CAC01 File Offset: 0x001C8E01
	public EPlayerState CurrentStataName
	{
		get
		{
			return this.Player_0.MovementContext.CurrentState.Name;
		}
	}

	// Token: 0x17001216 RID: 4630
	// (get) Token: 0x06007BD6 RID: 31702 RVA: 0x001CAC18 File Offset: 0x001C8E18
	public float CharacterSpeed
	{
		get
		{
			return this.Player_0.MovementContext.ClampedSpeed;
		}
	}

	// Token: 0x17001217 RID: 4631
	// (get) Token: 0x06007BD7 RID: 31703 RVA: 0x001CAC2A File Offset: 0x001C8E2A
	public string Nickname
	{
		get
		{
			return this.Player_0.Profile.Nickname;
		}
	}

	// Token: 0x17001218 RID: 4632
	// (get) Token: 0x06007BD8 RID: 31704 RVA: 0x00469374 File Offset: 0x00467574
	public WeaponSoundPlayer WeaponSoundPlayer
	{
		get
		{
			Player.FirearmController firearmController = this.Player_0.HandsController as Player.FirearmController;
			if (firearmController != null)
			{
				return firearmController.WeaponSoundPlayer;
			}
			return null;
		}
	}

	// Token: 0x17001219 RID: 4633
	// (get) Token: 0x06007BD9 RID: 31705 RVA: 0x001CAC3C File Offset: 0x001C8E3C
	public HitReaction HitReaction
	{
		get
		{
			return this.Player_0.HitReaction;
		}
	}

	// Token: 0x1700121A RID: 4634
	// (get) Token: 0x06007BDA RID: 31706 RVA: 0x001CAC49 File Offset: 0x001C8E49
	public GInterface270 MovementContextAdapter { get; }

	// Token: 0x1700121B RID: 4635
	// (get) Token: 0x06007BDB RID: 31707 RVA: 0x001CAC51 File Offset: 0x001C8E51
	public EPointOfView PointOfView
	{
		get
		{
			return this.Player_0.PointOfView;
		}
	}

	// Token: 0x1700121C RID: 4636
	// (get) Token: 0x06007BDC RID: 31708 RVA: 0x004693A0 File Offset: 0x004675A0
	public string ItemInHandTemplateID
	{
		get
		{
			Item item = this.Player_0.TryGetItemInHands<Item>();
			MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
			if (mongoID == null)
			{
				return null;
			}
			return mongoID.GetValueOrDefault();
		}
	}

	// Token: 0x06007BDD RID: 31709 RVA: 0x001CAC5E File Offset: 0x001C8E5E
	public void ShotReactions(DamageInfoStruct shot, EBodyPart bodyPart)
	{
		this.Player_0.ShotReactions(shot, bodyPart);
	}

	// Token: 0x06007BDE RID: 31710 RVA: 0x001CAC6D File Offset: 0x001C8E6D
	public ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId)
	{
		return this.Player_0.ApplyShot(damageInfo, bodyPartType, colliderType, armorPlateCollider, shotId);
	}

	// Token: 0x06007BDF RID: 31711 RVA: 0x001CAC81 File Offset: 0x001C8E81
	public GClass1710(Player player)
	{
		this.Player_0 = player;
		this.MovementContextAdapter = new GClass2583(this.Player_0.MovementContext);
	}

	// Token: 0x06007BE0 RID: 31712 RVA: 0x001CACA6 File Offset: 0x001C8EA6
	public void Dispose()
	{
		GInterface270 movementContextAdapter = this.MovementContextAdapter;
		if (movementContextAdapter == null)
		{
			return;
		}
		movementContextAdapter.Dispose();
	}

	// Token: 0x0400682B RID: 26667
	[CompilerGenerated]
	[NonSerialized]
	public GInterface270 Ginterface270_0;

	// Token: 0x0400682C RID: 26668
	[NonSerialized]
	public Player Player_0;
}
