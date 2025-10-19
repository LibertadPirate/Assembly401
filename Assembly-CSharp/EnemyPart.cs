using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020003C9 RID: 969
public class EnemyPart
{
	// Token: 0x06001F28 RID: 7976 RVA: 0x002F2C30 File Offset: 0x002F0E30
	public static Dictionary<BodyPartType, EnemyPart> Create(IPlayer person, PlayerBones bones)
	{
		return new Dictionary<BodyPartType, EnemyPart>
		{
			{
				BodyPartType.body,
				new EnemyPart(BodyPartType.body, person, bones.Spine3)
			},
			{
				BodyPartType.leftArm,
				new EnemyPart(BodyPartType.leftArm, person, bones.LeftShoulder)
			},
			{
				BodyPartType.rightArm,
				new EnemyPart(BodyPartType.rightArm, person, bones.RightShoulder)
			},
			{
				BodyPartType.head,
				new EnemyPart(BodyPartType.head, person, bones.Head, bones.BodyPartCollidersDictionary[EBodyPartColliderType.HeadCommon])
			},
			{
				BodyPartType.rightLeg,
				new EnemyPart(BodyPartType.rightLeg, person, bones.RightThigh1)
			},
			{
				BodyPartType.leftLeg,
				new EnemyPart(BodyPartType.leftLeg, person, bones.LeftThigh1)
			}
		};
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x06001F29 RID: 7977 RVA: 0x0018B9AA File Offset: 0x00189BAA
	public IPlayer EnemyPlayer { get; }

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0018B9B2 File Offset: 0x00189BB2
	public Vector3 Position
	{
		get
		{
			if (Time.frameCount != this.PosCachedForFrame)
			{
				this.PositionCached = this.BifacialTransform.position;
				this.PosCachedForFrame = Time.frameCount;
			}
			return this.PositionCached;
		}
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x06001F2B RID: 7979 RVA: 0x0018B9E3 File Offset: 0x00189BE3
	// (set) Token: 0x06001F2C RID: 7980 RVA: 0x0018B9EB File Offset: 0x00189BEB
	public bool CanShoot
	{
		get
		{
			return this.CanShoot_1;
		}
		set
		{
			if (this.CanAimToPart)
			{
				this.CanShoot_1 = value;
			}
		}
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x06001F2D RID: 7981 RVA: 0x0018B9FC File Offset: 0x00189BFC
	public BodyPartType BodyPartType { get; }

	// Token: 0x06001F2E RID: 7982 RVA: 0x0018BA04 File Offset: 0x00189C04
	public EnemyPart(BodyPartType bodyPartType, IPlayer enemy, BifacialTransform bifacialTransform)
	{
		this.EnemyPlayer = enemy;
		this.BodyPartType = bodyPartType;
		this.BifacialTransform = bifacialTransform;
		if (bodyPartType == BodyPartType.head)
		{
			this.CanAimToPart = LocalBotSettingsProviderClass.Core.CAN_SHOOT_TO_HEAD;
		}
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x0018BA3B File Offset: 0x00189C3B
	public EnemyPart(BodyPartType bodyPartType, IPlayer enemy, BifacialTransform bifacialTransform, BodyPartCollider partCollider) : this(bodyPartType, enemy, bifacialTransform)
	{
		this.BodyPartCollider = partCollider;
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x0018BA4E File Offset: 0x00189C4E
	public Vector3 GetPartPositionWithOffset()
	{
		return this.BifacialTransform.position + this.BifacialTransform.TransformVector(this.LastShootCastOffsetLocal);
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x002F2CC8 File Offset: 0x002F0EC8
	public Vector3 GetPartRaycastTarget(bool hasLineOfSight, Vector3 sensorOrigin)
	{
		Vector3 vector = this.Position;
		Vector3 vector2 = Vector3.zero;
		if (this.BodyPartCollider != null)
		{
			vector2 = (hasLineOfSight ? this.LastVisibilityCastOffsetLocal : this.BodyPartCollider.GetRandomPointToCastLocal(sensorOrigin));
			vector += this.BodyPartCollider.transform.TransformVector(vector2);
		}
		this.LastVisibilityCastOffsetLocal = vector2;
		return vector;
	}

	// Token: 0x06001F32 RID: 7986 RVA: 0x002F2D28 File Offset: 0x002F0F28
	public void CheckCanShoot(BotOwner botOwner, GClass542 partVision, bool checkOnlyIfVisible = true)
	{
		if (checkOnlyIfVisible && !partVision.Visible)
		{
			this.CanShoot = false;
			return;
		}
		Vector3 shootStartPos = botOwner.LookSensor.ShootStartPos;
		Vector3 vector = this.Position;
		Vector3 vector2 = Vector3.zero;
		if (this.BodyPartCollider != null)
		{
			if (this.CanShootLastValue)
			{
				vector2 = this.LastShootCastOffsetLocal;
			}
			else if (!this.VisCastForShootIsTried && partVision.HasLineOfSight)
			{
				vector2 = this.LastVisibilityCastOffsetLocal;
				this.VisCastForShootIsTried = true;
			}
			else
			{
				vector2 = this.BodyPartCollider.GetRandomPointToCastLocal(shootStartPos);
			}
			Vector3 b = this.BodyPartCollider.TransformCached.TransformVector(vector2);
			vector += b;
		}
		float magnitude = (vector - shootStartPos).magnitude;
		RaycastHit raycastHit;
		if (Physics.Linecast(shootStartPos, vector, out raycastHit, LayerMaskClass.HighPolyWithTerrainMask))
		{
			this.CanShoot = false;
		}
		else
		{
			bool flag = false;
			if (partVision.VisibleType == EEnemyPartVisibleType.Sence)
			{
				flag = partVision.IsFullDisappearForShoot(botOwner);
			}
			this.CanShoot = (!flag && botOwner.LookSensor.MaxShootDist > magnitude);
		}
		this.CanShootLastValue = this.CanShoot;
		this.LastShootCastOffsetLocal = vector2;
		if (this.CanShoot)
		{
			this.VisCastForShootIsTried = false;
		}
	}

	// Token: 0x04001678 RID: 5752
	[NonSerialized]
	public bool CanAimToPart = true;

	// Token: 0x04001679 RID: 5753
	[NonSerialized]
	public BifacialTransform BifacialTransform;

	// Token: 0x0400167A RID: 5754
	[NonSerialized]
	public BodyPartCollider BodyPartCollider;

	// Token: 0x0400167B RID: 5755
	[NonSerialized]
	public bool CanShoot_1;

	// Token: 0x0400167C RID: 5756
	[NonSerialized]
	public int PosCachedForFrame;

	// Token: 0x0400167D RID: 5757
	[NonSerialized]
	public Vector3 PositionCached;

	// Token: 0x0400167E RID: 5758
	[NonSerialized]
	public bool CanShootLastValue;

	// Token: 0x0400167F RID: 5759
	[NonSerialized]
	public bool VisCastForShootIsTried;

	// Token: 0x04001680 RID: 5760
	[NonSerialized]
	public Vector3 LastVisibilityCastOffsetLocal;

	// Token: 0x04001681 RID: 5761
	[NonSerialized]
	public Vector3 LastShootCastOffsetLocal;
}
