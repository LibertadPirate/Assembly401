using System;
using EFT;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000F63 RID: 3939
public interface IPlayerOwner
{
	// Token: 0x170011FB RID: 4603
	// (get) Token: 0x06007BB6 RID: 31670
	IPlayer iPlayer { get; }

	// Token: 0x170011FC RID: 4604
	// (get) Token: 0x06007BB7 RID: 31671
	IAIData AIData { get; }

	// Token: 0x170011FD RID: 4605
	// (get) Token: 0x06007BB8 RID: 31672
	float AverageRotationSpeed { get; }

	// Token: 0x170011FE RID: 4606
	// (get) Token: 0x06007BB9 RID: 31673
	float BotSoundCoef { get; }

	// Token: 0x170011FF RID: 4607
	// (get) Token: 0x06007BBA RID: 31674
	float SoundRadius { get; }

	// Token: 0x17001200 RID: 4608
	// (get) Token: 0x06007BBB RID: 31675
	Vector3 Velocity { get; }

	// Token: 0x06007BBC RID: 31676
	bool HasBodyPartCollider(Collider col);

	// Token: 0x17001201 RID: 4609
	// (get) Token: 0x06007BBD RID: 31677
	bool IsAI { get; }

	// Token: 0x17001202 RID: 4610
	// (get) Token: 0x06007BBE RID: 31678
	ICharacterController CharacterController { get; }

	// Token: 0x17001203 RID: 4611
	// (get) Token: 0x06007BBF RID: 31679
	EPlayerState CurrentStataName { get; }

	// Token: 0x17001204 RID: 4612
	// (get) Token: 0x06007BC0 RID: 31680
	float CharacterSpeed { get; }

	// Token: 0x17001205 RID: 4613
	// (get) Token: 0x06007BC1 RID: 31681
	string Nickname { get; }

	// Token: 0x17001206 RID: 4614
	// (get) Token: 0x06007BC2 RID: 31682
	bool IsZombie { get; }

	// Token: 0x17001207 RID: 4615
	// (get) Token: 0x06007BC3 RID: 31683
	WeaponSoundPlayer WeaponSoundPlayer { get; }

	// Token: 0x17001208 RID: 4616
	// (get) Token: 0x06007BC4 RID: 31684
	HitReaction HitReaction { get; }

	// Token: 0x17001209 RID: 4617
	// (get) Token: 0x06007BC5 RID: 31685
	GInterface270 MovementContextAdapter { get; }

	// Token: 0x1700120A RID: 4618
	// (get) Token: 0x06007BC6 RID: 31686
	EPointOfView PointOfView { get; }

	// Token: 0x1700120B RID: 4619
	// (get) Token: 0x06007BC7 RID: 31687
	string ItemInHandTemplateID { get; }

	// Token: 0x06007BC8 RID: 31688
	void ShotReactions(DamageInfoStruct shot, EBodyPart bodyPart);

	// Token: 0x06007BC9 RID: 31689
	ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId);

	// Token: 0x06007BCA RID: 31690
	void Dispose();
}
