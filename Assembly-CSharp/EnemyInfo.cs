using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using EFT.InventoryLogic;
using NLog;
using UnityEngine;

// Token: 0x020003B5 RID: 949
public class EnemyInfo
{
	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06001E55 RID: 7765 RVA: 0x0018B174 File Offset: 0x00189374
	public int EnemyPlayerId
	{
		get
		{
			return this.AllParts[BodyPartType.body].EnemyPlayer.Id;
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x06001E56 RID: 7766 RVA: 0x0018B18C File Offset: 0x0018938C
	public virtual bool CheckPartCanShootOnlyIfVisible
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06001E57 RID: 7767 RVA: 0x0018B18F File Offset: 0x0018938F
	// (set) Token: 0x06001E58 RID: 7768 RVA: 0x0018B197 File Offset: 0x00189397
	public bool HaveSeenPersonal { get; set; }

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x06001E59 RID: 7769 RVA: 0x0018B1A0 File Offset: 0x001893A0
	public virtual EEnemyPartVisibleType VisibleType
	{
		get
		{
			return this.VisibleType_1;
		}
	}

	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x06001E5A RID: 7770 RVA: 0x0018B1A8 File Offset: 0x001893A8
	public virtual bool CanShoot
	{
		get
		{
			return this.CanShoot_1;
		}
	}

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x06001E5B RID: 7771 RVA: 0x0018B1B0 File Offset: 0x001893B0
	// (set) Token: 0x06001E5C RID: 7772 RVA: 0x0018B1B8 File Offset: 0x001893B8
	public virtual bool IsVisible { get; set; }

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06001E5D RID: 7773 RVA: 0x0018B1C1 File Offset: 0x001893C1
	// (set) Token: 0x06001E5E RID: 7774 RVA: 0x0018B1C9 File Offset: 0x001893C9
	public int SearchIndex { get; set; }

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x06001E5F RID: 7775 RVA: 0x0018B1D2 File Offset: 0x001893D2
	public IPlayer Person { get; }

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x06001E60 RID: 7776 RVA: 0x0018B1DA File Offset: 0x001893DA
	public HashSet<BodyPartType> AllActiveParts
	{
		get
		{
			if (this.ActiveParts.Count != 0)
			{
				return this.ActiveParts;
			}
			return this.FarParts;
		}
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x06001E61 RID: 7777 RVA: 0x0018B1F6 File Offset: 0x001893F6
	public BotsGroup GroupOwner { get; }

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x06001E62 RID: 7778 RVA: 0x0018B1FE File Offset: 0x001893FE
	public float TimeLastSeen
	{
		get
		{
			return this.GroupInfo.EnemyLastSeenTimeSense;
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x06001E63 RID: 7779 RVA: 0x0018B20B File Offset: 0x0018940B
	public float TimeLastSeenReal
	{
		get
		{
			return this.GroupInfo.EnemyLastSeenTimeReal;
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06001E64 RID: 7780 RVA: 0x0018B218 File Offset: 0x00189418
	// (set) Token: 0x06001E65 RID: 7781 RVA: 0x0018B220 File Offset: 0x00189420
	public float LastChangeVisionTypeTime { get; set; }

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06001E66 RID: 7782 RVA: 0x0018B229 File Offset: 0x00189429
	// (set) Token: 0x06001E67 RID: 7783 RVA: 0x0018B231 File Offset: 0x00189431
	public float PersonalSeenTime { get; set; }

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0018B23A File Offset: 0x0018943A
	// (set) Token: 0x06001E69 RID: 7785 RVA: 0x0018B242 File Offset: 0x00189442
	public float PersonalLastSeenTime { get; set; }

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06001E6A RID: 7786 RVA: 0x0018B24B File Offset: 0x0018944B
	// (set) Token: 0x06001E6B RID: 7787 RVA: 0x0018B253 File Offset: 0x00189453
	public float PersonalLastShootTime { get; set; } = -1f;

	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06001E6C RID: 7788 RVA: 0x0018B25C File Offset: 0x0018945C
	// (set) Token: 0x06001E6D RID: 7789 RVA: 0x0018B264 File Offset: 0x00189464
	public Vector3 PersonalLastPos { get; set; }

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0018B26D File Offset: 0x0018946D
	// (set) Token: 0x06001E6F RID: 7791 RVA: 0x0018B275 File Offset: 0x00189475
	public float FirstTimeSeen { get; set; }

	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x06001E70 RID: 7792 RVA: 0x0018B27E File Offset: 0x0018947E
	public float AddTime { get; }

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x06001E71 RID: 7793 RVA: 0x0018B286 File Offset: 0x00189486
	public string ProfileId { get; }

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x06001E72 RID: 7794 RVA: 0x0018B28E File Offset: 0x0018948E
	// (set) Token: 0x06001E73 RID: 7795 RVA: 0x0018B296 File Offset: 0x00189496
	public EnemyPart LastPartToShoot { get; set; }

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0018B29F File Offset: 0x0018949F
	// (set) Token: 0x06001E75 RID: 7797 RVA: 0x0018B2A7 File Offset: 0x001894A7
	public float Distance
	{
		get
		{
			return this.Distance_1;
		}
		set
		{
			this.Distance_1 = value;
			this.Owner.EnemiesController.UpdateFor(this);
		}
	}

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x06001E76 RID: 7798 RVA: 0x0018B2C1 File Offset: 0x001894C1
	public Vector3 CurrPosition
	{
		get
		{
			return this.Person.Transform.position;
		}
	}

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x06001E77 RID: 7799 RVA: 0x0018B2D3 File Offset: 0x001894D3
	// (set) Token: 0x06001E78 RID: 7800 RVA: 0x002EEA6C File Offset: 0x002ECC6C
	public int PriorityIndex
	{
		get
		{
			return this.PriorityIndex_1;
		}
		set
		{
			this.PriorityIndex_1 = value;
			if (this.PriorityIndex_1 < 6)
			{
				this.Priority = EEnemyPriority.High;
				this.method_2();
				return;
			}
			if (this.PriorityIndex_1 < 8)
			{
				this.Priority = EEnemyPriority.Medium;
				this.method_1();
				return;
			}
			this.Priority = EEnemyPriority.Low;
			this.method_0();
		}
	}

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x06001E79 RID: 7801 RVA: 0x0018B2DB File Offset: 0x001894DB
	public BotOwner Owner { get; }

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x06001E7A RID: 7802 RVA: 0x0018B2E3 File Offset: 0x001894E3
	public bool HaveSeen
	{
		get
		{
			return this.TimeLastSeen > 0f;
		}
	}

	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x06001E7B RID: 7803 RVA: 0x0018B2F2 File Offset: 0x001894F2
	public Vector3 EnemyLastPosition
	{
		get
		{
			return this.GroupInfo.EnemyLastPosition;
		}
	}

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x06001E7C RID: 7804 RVA: 0x0018B2FF File Offset: 0x001894FF
	public Vector3 EnemyLastPositionReal
	{
		get
		{
			return this.GroupInfo.EnemyLastVisiblePosition;
		}
	}

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x06001E7D RID: 7805 RVA: 0x0018B30C File Offset: 0x0018950C
	public bool EnemyLastPositionCheck
	{
		get
		{
			return this.GroupOwner.Enemies[this.Person].IsLastPositionChecked;
		}
	}

	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0018B329 File Offset: 0x00189529
	public Vector3 EnemyWeaponRootLastPos
	{
		get
		{
			return this.GroupOwner.Enemies[this.Person].EnemyWeaponRootLastPos;
		}
	}

	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0018B346 File Offset: 0x00189546
	// (set) Token: 0x06001E80 RID: 7808 RVA: 0x0018B34E File Offset: 0x0018954E
	public bool IgnoreUntilAggression { get; set; }

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x06001E81 RID: 7809 RVA: 0x0018B357 File Offset: 0x00189557
	// (set) Token: 0x06001E82 RID: 7810 RVA: 0x0018B35F File Offset: 0x0018955F
	public float LastDoHitTime { get; set; } = -10f;

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x06001E83 RID: 7811 RVA: 0x0018B368 File Offset: 0x00189568
	// (set) Token: 0x06001E84 RID: 7812 RVA: 0x0018B370 File Offset: 0x00189570
	public float LastGetHitTime { get; set; } = -10f;

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x06001E85 RID: 7813 RVA: 0x0018B379 File Offset: 0x00189579
	// (set) Token: 0x06001E86 RID: 7814 RVA: 0x0018B381 File Offset: 0x00189581
	public float FirstTimeShoot { get; set; } = -10f;

	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x06001E87 RID: 7815 RVA: 0x0018B38A File Offset: 0x0018958A
	public string Nickname
	{
		get
		{
			return this.Person.Profile.Nickname;
		}
	}

	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x06001E88 RID: 7816 RVA: 0x0018B39C File Offset: 0x0018959C
	public float VisibilityLevel
	{
		get
		{
			return this.EnemyVision.VisibilityLevel;
		}
	}

	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x06001E89 RID: 7817 RVA: 0x0018B3A9 File Offset: 0x001895A9
	// (set) Token: 0x06001E8A RID: 7818 RVA: 0x0018B3B1 File Offset: 0x001895B1
	public int MissRemain { get; set; }

	// Token: 0x06001E8B RID: 7819 RVA: 0x002EEABC File Offset: 0x002ECCBC
	public EnemyInfo(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotSettingsClass groupInfo)
	{
		BotGlobalAimingSettings aiming = owner.Settings.FileSettings.Aiming;
		this.MissRemain = aiming.MISS_ON_START;
		this.AddTime = Time.time;
		this.GroupInfo = groupInfo;
		this.Owner = owner;
		this.ForceHeadCheck = owner.Settings.FileSettings.Look.CHECK_HEAD_ANY_DIST;
		this.GroupOwner = botsGroup;
		this.Person = enemy;
		this.ProfileId = enemy.Profile.Id;
		this.AllParts = enemy.MainParts;
		foreach (KeyValuePair<BodyPartType, EnemyPart> keyValuePair in this.AllParts)
		{
			this.AllPartsVision[keyValuePair.Key] = new GClass542();
		}
		if (owner.Settings.FileSettings.Look.MIDDLE_DIST_CAN_SHOOT_HEAD)
		{
			EnemyInfo.smethod_0(this.AllParts, this.MiddleParts, BodyPartType.head);
		}
		EnemyInfo.smethod_0(this.AllParts, this.MiddleParts, BodyPartType.leftArm);
		EnemyInfo.smethod_0(this.AllParts, this.MiddleParts, BodyPartType.rightArm);
		EnemyInfo.smethod_0(this.AllParts, this.FarParts, BodyPartType.body);
		EnemyInfo.smethod_0(this.AllParts, this.Maxparts, BodyPartType.leftArm);
		EnemyInfo.smethod_0(this.AllParts, this.Maxparts, BodyPartType.rightArm);
		EnemyInfo.smethod_0(this.AllParts, this.Maxparts, BodyPartType.leftLeg);
		EnemyInfo.smethod_0(this.AllParts, this.Maxparts, BodyPartType.rightLeg);
		if (!this.ForceHeadCheck || owner.Settings.FileSettings.Look.MIDDLE_DIST_CAN_SHOOT_HEAD)
		{
			EnemyInfo.smethod_0(this.AllParts, this.Maxparts, BodyPartType.head);
		}
		this.method_0();
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x0018B3BA File Offset: 0x001895BA
	public void SetIgnoreState(bool state = true)
	{
		this.IgnoreUntilAggression = state;
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x002EED08 File Offset: 0x002ECF08
	public float AdditionalWeightCauseHit()
	{
		if (!this.IsVisible || !this.CanShoot)
		{
			float num = Time.time - this.LastGetHitTime;
			if (num > 1f)
			{
				return Mathf.Clamp(1200f * num, 0f, 10000f);
			}
		}
		return 0f;
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x002EED58 File Offset: 0x002ECF58
	public void SetVisible(bool value)
	{
		bool isVisible = this.IsVisible;
		this.IsVisible = value;
		if (!value && isVisible)
		{
			if (GClass856.IsTrue100(35f))
			{
				this.Owner.BotTalk.TrySay(EPhraseTrigger.OnLostVisual, true);
			}
			if (this.Owner.Memory.GoalEnemy != null && this.Owner.Memory.GoalEnemy == this)
			{
				this.Owner.Memory.LoseVisionCurrentEnemy();
			}
			this.GroupOwner.LoseVision(this.Person);
		}
		if (value && !isVisible)
		{
			bool haveSeenPersonal = this.HaveSeenPersonal;
			if (!this.HaveSeenPersonal)
			{
				this.HaveSeenPersonal = true;
				this.FirstTimeSeen = Time.time;
			}
			this.PersonalSeenTime = Time.time;
			EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
			ETagStatus? additionaMask = null;
			if (goalEnemy == null)
			{
				this.Owner.BotsGroup.CalcGoalForBot(this.Owner);
			}
			if (this.Distance < 25f && GClass856.IsTrue100(this.Owner.Settings.FileSettings.Mind.CHANCE_FUCK_YOU_ON_CONTACT_100))
			{
				this.Owner.Gesture.TryGestus(EInteraction.GetOffGesture, true);
			}
			if (goalEnemy != null)
			{
				switch (goalEnemy.Person.Profile.Info.Side)
				{
				case EPlayerSide.Usec:
					additionaMask = new ETagStatus?(ETagStatus.Usec);
					break;
				case EPlayerSide.Bear:
					additionaMask = new ETagStatus?(ETagStatus.Bear);
					break;
				case EPlayerSide.Savage:
					additionaMask = new ETagStatus?(ETagStatus.Scav);
					break;
				}
			}
			int num = 0;
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.Owner.EnemiesController.EnemyInfos)
			{
				if (keyValuePair.Value.IsVisible)
				{
					num++;
				}
			}
			if (num > 3)
			{
				this.Owner.BotTalk.TrySay(EPhraseTrigger.HurtHeavy);
			}
			if (this.HaveSeen)
			{
				bool flag;
				if (!this.method_19(haveSeenPersonal, out flag))
				{
					this.Owner.BotTalk.TrySay(EPhraseTrigger.OnRepeatedContact);
				}
			}
			else
			{
				if (GClass856.IsTrue100(this.Owner.Settings.FileSettings.Aiming.FIRST_CONTACT_ADD_CHANCE_100))
				{
					float nextAimingDelay = GClass856.GreateRandom(this.Owner.Settings.FileSettings.Aiming.FIRST_CONTACT_ADD_SEC);
					this.Owner.AimingManager.CurrentAiming.SetNextAimingDelay(nextAimingDelay);
				}
				bool flag2;
				if (!this.method_19(haveSeenPersonal, out flag2))
				{
					EPhraseTrigger type = EPhraseTrigger.OnFirstContact;
					if (this.Owner.BotsGroup.GroupTalk.CanSay(this.Owner, EPhraseTrigger.OnFirstContact))
					{
						this.Owner.BotTalk.TrySay(type, additionaMask, true);
					}
				}
				if (!flag2)
				{
					this.method_18();
				}
			}
			this.Owner.BotPersonalStats.AddGetVision(this.Distance, this.VisibilityChangeSpeedK);
			this.GroupOwner.GetVision();
		}
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x0018B3C3 File Offset: 0x001895C3
	public bool IsFullDisappear(BotOwner owner)
	{
		return Time.time - this.TimeLastSeenReal > owner.Settings.FileSettings.Look.GOAL_TO_FULL_DISSAPEAR;
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x0018B3E8 File Offset: 0x001895E8
	public bool IsFullDissapearGreen(BotOwner owner)
	{
		return Time.time - this.TimeLastSeenReal > owner.Settings.FileSettings.Look.GOAL_TO_FULL_DISSAPEAR_GREEN;
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x0018B40D File Offset: 0x0018960D
	public bool ShallKnowEnemy()
	{
		return Time.time - this.TimeLastSeen < this.Owner.Settings.FileSettings.Mind.TIME_TO_FORGOR_ABOUT_ENEMY_SEC;
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x002EF054 File Offset: 0x002ED254
	public bool ShallKnowEnemyLate()
	{
		float num = Time.time - this.TimeLastSeen;
		return num < this.Owner.Settings.FileSettings.Mind.TIME_TO_FORGOR_ABOUT_ENEMY_SEC && num > this.Owner.Settings.FileSettings.Mind.TIME_TO_FIND_ENEMY;
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x0018B437 File Offset: 0x00189637
	public void SetSuppressEndTime(float supressedEndTime)
	{
		this.GroupInfo.SetSuppressEndTime(supressedEndTime);
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x0018B445 File Offset: 0x00189645
	public bool IsSuppressed()
	{
		return this.GroupInfo.IsSuppressed();
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x0018B452 File Offset: 0x00189652
	public bool ShallISuppress()
	{
		return this.GroupInfo.ShallISuppress();
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x0018B45F File Offset: 0x0018965F
	public void method_0()
	{
		this.ActiveParts = this.FarParts;
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x0018B46D File Offset: 0x0018966D
	public void method_1()
	{
		this.ActiveParts = this.MiddleParts;
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x0018B47B File Offset: 0x0018967B
	public void method_2()
	{
		this.ActiveParts = this.Maxparts;
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x0018B489 File Offset: 0x00189689
	public GClass542 GetBodyPartVision()
	{
		return this.AllPartsVision[BodyPartType.body];
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x0018B497 File Offset: 0x00189697
	public Vector3 GetBodyPartPosition()
	{
		return this.AllParts[BodyPartType.body].Position;
	}

	// Token: 0x06001E9B RID: 7835 RVA: 0x002EF0AC File Offset: 0x002ED2AC
	public Vector3 GetPartToShoot()
	{
		EEnemyPartVisibleType visibleType = this.VisibleType;
		if (visibleType - EEnemyPartVisibleType.GreenSence <= 1)
		{
			return this.method_7();
		}
		if (visibleType == EEnemyPartVisibleType.Visible)
		{
			return this.method_8();
		}
		if (!this.Owner.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			return this.GetBodyPartPosition();
		}
		return this.CurrPosition;
	}

	// Token: 0x06001E9C RID: 7836 RVA: 0x0018B4AA File Offset: 0x001896AA
	public override string ToString()
	{
		return string.Format("S:{0}  V:{1}", this.CanShoot, this.IsVisible);
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x0018B4CC File Offset: 0x001896CC
	public void method_3(bool p0)
	{
		if (this.LastCheckVision != p0)
		{
			this.LastChangeVisionTime = Time.time;
			this.GroupInfo.SetLastVisionChange(this.LastChangeVisionTime);
		}
		this.LastCheckVision = p0;
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x002EF0FC File Offset: 0x002ED2FC
	public bool HaveNightVision()
	{
		CompoundItem compoundItem = this.Person.AIData.Player.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Headwear).ContainedItem as CompoundItem;
		return compoundItem != null && compoundItem.GetItemComponentsInChildren(true).Any<NightVisionComponent>();
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x0018B4FA File Offset: 0x001896FA
	public void SetCanShoot(bool can)
	{
		this.CanShoot_1 = can;
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x0018B503 File Offset: 0x00189703
	public virtual string GetDebugInfo()
	{
		return string.Format("V:{0} S:{1}  VisibleType:{2}", this.IsVisible, this.CanShoot, this.VisibleType_1);
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x002EF14C File Offset: 0x002ED34C
	public void CheckLookEnemy(LookAllDataClass lookAll, float deltaTime)
	{
		IPlayer person = this.Person;
		UnityEngine.Object x;
		if (person == null)
		{
			x = null;
		}
		else
		{
			BifacialTransform transform = person.Transform;
			x = ((transform != null) ? transform.Original : null);
		}
		if (x == null)
		{
			return;
		}
		this.Direction = this.CurrPosition - this.Owner.Transform.position;
		this.Distance = this.Direction.magnitude;
		float num = Mathf.Min(this.Distance, this.Owner.Settings.FileSettings.Look.MAX_DIST_CLAMP_TO_SEEN_SPEED);
		float distanceToEnemyNormalized = num / this.Owner.Settings.FileSettings.Look.MAX_DIST_CLAMP_TO_SEEN_SPEED;
		this.VisibilityChangeSpeedK = this.method_9(this.Owner.Settings, this.Person.AIData, this.PersonalLastSeenTime, this.PersonalLastPos, distanceToEnemyNormalized, num, deltaTime);
		if (this.Distance < lookAll.MinDistance)
		{
			lookAll.MinDistance = this.Distance;
		}
		this.method_5();
		HashSet<BodyPartType> allActiveParts = this.AllActiveParts;
		float addSensorDistance = this.method_4(this.Owner);
		bool onSense = !this.IsFullDisappear(this.Owner);
		bool onSenceGreen = !this.IsFullDissapearGreen(this.Owner);
		if (this.Owner.FlashGrenade.IsFlashed)
		{
			onSense = false;
			addSensorDistance = -1f;
		}
		this.EnemyVision.VisibleType = EEnemyPartVisibleType.NotVisible;
		this.EnemyVision.CanShoot = false;
		LayerMask lookSensorMask = this.Owner.LookSensor.Mask;
		if (!this.Owner.Settings.FileSettings.Look.LOOK_THROUGH_GRASS)
		{
			if (num < this.Owner.Settings.FileSettings.Look.NO_GREEN_DIST)
			{
				lookSensorMask = LayerMaskClass.HighPolyWithTerrainMask;
			}
			else if (num < this.Owner.Settings.FileSettings.Look.NO_GRASS_DIST)
			{
				lookSensorMask = LayerMaskClass.HighPolyWithTerrainNoGrassMask;
			}
		}
		float num2 = 0f;
		if (!allActiveParts.Contains(BodyPartType.head) && this.ForceHeadCheck)
		{
			GClass542 gclass = this.AllPartsVision[BodyPartType.head];
			EnemyPart enemyPart = this.AllParts[BodyPartType.head];
			gclass.CalculatePartVisibility(this.Owner, enemyPart, lookSensorMask, onSense, onSenceGreen, addSensorDistance, this.VisibilityChangeSpeedK, deltaTime);
			enemyPart.CheckCanShoot(this.Owner, gclass, this.CheckPartCanShootOnlyIfVisible);
			EnemyInfo.smethod_1(gclass, enemyPart.CanShoot, this.EnemyVision);
			num2 = Mathf.Max(num2, gclass.VisibilityLevel);
		}
		foreach (BodyPartType key in allActiveParts)
		{
			GClass542 gclass2 = this.AllPartsVision[key];
			EnemyPart enemyPart2 = this.AllParts[key];
			gclass2.CalculatePartVisibility(this.Owner, enemyPart2, lookSensorMask, onSense, onSenceGreen, addSensorDistance, this.VisibilityChangeSpeedK, deltaTime);
			enemyPart2.CheckCanShoot(this.Owner, gclass2, this.CheckPartCanShootOnlyIfVisible);
			EnemyInfo.smethod_1(gclass2, enemyPart2.CanShoot, this.EnemyVision);
			num2 = Mathf.Max(num2, gclass2.VisibilityLevel);
		}
		this.EnemyVision.VisibilityLevel = num2;
		this.method_17(allActiveParts, this.EnemyVision.VisibilityLevel == 0f && num2 != 0f);
		this.SetCanShoot(this.EnemyVision.CanShoot);
		bool isVisible = this.IsVisible;
		this.SetVisible(this.EnemyVision.Visible);
		this.method_6(this.EnemyVision.VisibleType);
		if (this.EnemyVision.Visible)
		{
			if (this.VisibleType_1 == EEnemyPartVisibleType.Visible)
			{
				this.method_3(true);
				this.PersonalLastSeenTime = Time.time;
				this.PersonalLastPos = this.CurrPosition;
			}
			else
			{
				this.method_3(false);
			}
			BotReportsDataClass item = new BotReportsDataClass(this.Owner, this.Person, this.Person.Transform.position, this.VisibleType_1);
			lookAll.ReportsData.Add(item);
			if (!isVisible)
			{
				lookAll.ShallRecalcGoal = true;
				return;
			}
		}
		else
		{
			this.method_3(false);
		}
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x002EF55C File Offset: 0x002ED75C
	public float method_4(BotOwner owner)
	{
		float result = 1f;
		if (this.Person.AIData.UsingLight && this.Owner.LookSensor.VisibleDist < owner.Settings.FileSettings.Look.ENEMY_LIGHT_START_DIST)
		{
			result = owner.Settings.FileSettings.Look.ENEMY_LIGHT_ADD;
		}
		return result;
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x002EF5C0 File Offset: 0x002ED7C0
	public void method_5()
	{
		if (this.Distance > this.Owner.Settings.FileSettings.Look.FAR_DISTANCE)
		{
			this.method_0();
			return;
		}
		if (this.Distance > this.Owner.Settings.FileSettings.Look.MIDDLE_DIST)
		{
			if (this.Priority == EEnemyPriority.Low)
			{
				this.method_0();
				return;
			}
			this.method_1();
			return;
		}
		else
		{
			switch (this.Priority)
			{
			case EEnemyPriority.High:
				this.method_2();
				return;
			case EEnemyPriority.Medium:
				this.method_1();
				return;
			case EEnemyPriority.Low:
				this.method_0();
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x0018B530 File Offset: 0x00189730
	public float GetLastBodyHitDistance()
	{
		return this.AllPartsVision[BodyPartType.body].BotToTargetHit.distance;
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x0018B548 File Offset: 0x00189748
	public void SetLastShootTime()
	{
		this.PersonalShoot++;
		this.PersonalLastShootTime = Time.time;
		this.GroupInfo.SetLastShootTime();
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x0018B56E File Offset: 0x0018976E
	public void method_6(EEnemyPartVisibleType totalCheckOnlySense)
	{
		if (this.VisibleType_1 != totalCheckOnlySense)
		{
			this.VisibleType_1 = totalCheckOnlySense;
			this.LastChangeVisionTypeTime = Time.time;
		}
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x0018B58B File Offset: 0x0018978B
	public static void smethod_0(Dictionary<BodyPartType, EnemyPart> from, HashSet<BodyPartType> to, BodyPartType partType)
	{
		if (from.ContainsKey(partType))
		{
			to.Add(partType);
		}
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x0018B59E File Offset: 0x0018979E
	public Vector3 method_7()
	{
		if (!this.Owner.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			return this.EnemyLastPositionReal + Vector3.up * 0.8f;
		}
		return this.EnemyLastPositionReal;
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x002EF660 File Offset: 0x002ED860
	public Vector3 method_8()
	{
		if (this.Owner.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			return this.CurrPosition;
		}
		EnemyPart enemyPart = this.AllParts[BodyPartType.body];
		if (enemyPart.CanShoot)
		{
			this.LastPartToShoot = enemyPart;
			return this.LastPartToShoot.GetPartPositionWithOffset();
		}
		int aiming_TYPE = this.Owner.Settings.FileSettings.Aiming.AIMING_TYPE;
		if (!this.HaveSeenPersonal || Time.time - this.FirstTimeSeen <= this.Owner.Settings.FileSettings.Aiming.ANY_PART_SHOOT_TIME)
		{
			switch (aiming_TYPE)
			{
			case 1:
				break;
			case 2:
				this.method_16(false, true);
				goto IL_1A8;
			case 3:
			{
				using (HashSet<BodyPartType>.Enumerator enumerator = this.AllActiveParts.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						BodyPartType key = enumerator.Current;
						if (this.AllParts[key].CanShoot)
						{
							this.LastPartToShoot = this.AllParts[key];
							return this.LastPartToShoot.GetPartPositionWithOffset();
						}
					}
					goto IL_1A8;
				}
				Vector3 result;
				return result;
			}
			case 4:
				this.method_16(true, false);
				goto IL_1A8;
			case 5:
				this.method_16(false, false);
				goto IL_1A8;
			case 6:
				if (this.AllParts[BodyPartType.head].CanShoot && this.AllPartsVision[BodyPartType.head].Visible)
				{
					this.LastPartToShoot = this.AllParts[BodyPartType.head];
					goto IL_1A8;
				}
				this.method_16(false, false);
				goto IL_1A8;
			default:
				this.LastPartToShoot = this.AllParts[BodyPartType.head];
				goto IL_1A8;
			}
		}
		this.method_16(true, true);
		IL_1A8:
		if (this.LastPartToShoot == null)
		{
			return Vector3.zero;
		}
		return this.LastPartToShoot.GetPartPositionWithOffset();
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x002EF840 File Offset: 0x002EDA40
	public static void smethod_1(GClass542 partVision, bool partCanShoot, GClass543 enemyVision)
	{
		if (partCanShoot)
		{
			enemyVision.CanShoot = true;
		}
		int visibleType = (int)partVision.VisibleType;
		int visibleType2 = (int)enemyVision.VisibleType;
		enemyVision.VisibleType = (EEnemyPartVisibleType)Mathf.Max(visibleType, visibleType2);
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x002EF874 File Offset: 0x002EDA74
	public float method_9(BotDifficultySettingsClass settings, IAIData enemyAiData, float personalLastSeenTime, Vector3 personalLastSeenPos, float distanceToEnemyNormalized, float clampedDistance, float deltaTime)
	{
		float num = this.method_13(distanceToEnemyNormalized);
		float flarePower = enemyAiData.FlarePower;
		float poseVisibilityCoef = enemyAiData.PoseVisibilityCoef;
		float num2 = this.method_15(personalLastSeenTime, personalLastSeenPos);
		float value;
		float num3 = this.method_14(settings, distanceToEnemyNormalized, out value);
		float num4 = this.method_12();
		float num6;
		float num5 = this.method_10(out num6);
		float value2;
		float value3;
		float num7 = this.method_11(enemyAiData.IsInside, out value2, out value3);
		float num8 = num * flarePower * poseVisibilityCoef * settings.Current.RuntimeVisionEffectsK * num2 * num3 * num4 * num5 * num7;
		EnemyInfo.VisibilityKBuilder.Clear();
		if (GClass398.Instance.IsVisionLogEnabled(LogLevel.Trace))
		{
			EnemyInfo.VisibilityKBuilder.Append("t2bVis:").Append(EnemyInfo.smethod_2(1f / (this.Owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED * num8), "F2")).Append(" sec | ").Append("main:").Append(EnemyInfo.smethod_2(this.Owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED, "F2")).Append(" | baseSpdK:").Append(EnemyInfo.smethod_2(num8, "F6")).Append(" | Δ:").Append(EnemyInfo.smethod_2(deltaTime * num8, "F6")).Append(" | dist:(").Append(EnemyInfo.smethod_2(clampedDistance, "F2")).Append(")").Append(EnemyInfo.smethod_2(num, "F2")).Append(" max:").Append(EnemyInfo.smethod_2(this.Owner.Settings.FileSettings.Look.MAX_DIST_CLAMP_TO_SEEN_SPEED, "F2")).Append(" | pose:").Append(EnemyInfo.smethod_2(poseVisibilityCoef, "F2")).Append(" | ang:(").Append(EnemyInfo.smethod_2(value, "F2")).Append(")").Append(EnemyInfo.smethod_2(num3, "F6")).Append(" | flare:").Append(EnemyInfo.smethod_2(flarePower, "F2")).Append(" | repeat:").Append(EnemyInfo.smethod_2(num2, "F2")).Append(" | rtFx:").Append(EnemyInfo.smethod_2(settings.Current.RuntimeVisionEffectsK, "F2")).Append(" | infect:").Append(EnemyInfo.smethod_2(num4, "F2")).Append(" | foli:").Append(EnemyInfo.smethod_2(num5, "F2")).Append(" (").Append(num6.ToString("P0", CultureInfo.InvariantCulture)).Append(")").Append(" | wth:").Append(EnemyInfo.smethod_2(num7, "F2")).Append("=rain:").Append(EnemyInfo.smethod_2(value2, "F2")).Append("*fog:").Append(EnemyInfo.smethod_2(value3, "F2"));
		}
		else if (GClass398.Instance.IsVisionLogEnabled(LogLevel.Debug) || GClass398.Instance.IsVisionLogEnabled(LogLevel.Info))
		{
			EnemyInfo.VisibilityKBuilder.Append("t2bVis:").Append(EnemyInfo.smethod_2(1f / (this.Owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED * num8), "F2")).Append(" sec | ").Append("main:").Append(EnemyInfo.smethod_2(this.Owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED, "F2")).Append(" | run:").Append(EnemyInfo.smethod_2(num8, "F2"));
		}
		return num8;
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x002EFC54 File Offset: 0x002EDE54
	public float method_10(out float foliageIntersectionPercent)
	{
		foliageIntersectionPercent = this.Owner.AIData.FoliageIntersectionPercent;
		if (this.Owner.AIData.IsInTree && this.Owner.AIData.FoliageIntersectionPercent > 0.7f)
		{
			return this.Owner.Settings.FileSettings.Look.INSIDE_BUSH_COEF;
		}
		return 1f;
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x002EFCBC File Offset: 0x002EDEBC
	public float method_11(bool enemyIsInside, out float rainK, out float fogK)
	{
		IAIData aidata = this.Owner.AIData;
		if (aidata != null && aidata.IsInside && enemyIsInside)
		{
			float num = 1f;
			float num2 = 1f;
			fogK = num;
			float num3 = num2;
			num2 = 1f;
			rainK = num3;
			return num2;
		}
		return this.Owner.LookSensor.WeatherVisibilityK(this.Owner.Settings.FileSettings.Look.RAIN_DEBUFF_SEENCOEFF_MULTIPLYER, this.Owner.Settings.FileSettings.Look.FOG_DEBUFF_SEENCOEFF_MULTIPLYER, out rainK, out fogK);
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x002EFD44 File Offset: 0x002EDF44
	public float method_12()
	{
		if (this.Owner.Profile.Info.Settings.Role.IsInfected() && this.Owner.BotsController.EventsController.BotHalloweenWithZombies != null)
		{
			return this.Owner.BotsController.EventsController.BotHalloweenWithZombies.ZombieLookCoeff;
		}
		return 1f;
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x002EFDAC File Offset: 0x002EDFAC
	public float method_13(float distanceToEnemyNormalized)
	{
		return Mathf.Lerp(this.Owner.Settings.FileSettings.Look.MIN_DISTANCE_VISIBILITY_CHANGE_SPEED_K, this.Owner.Settings.FileSettings.Look.MAX_DISTANCE_VISIBILITY_CHANGE_SPEED_K, Mathf.Pow(distanceToEnemyNormalized, 2f));
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x002EFE00 File Offset: 0x002EE000
	public float method_14(BotDifficultySettingsClass settings, float distanceToEnemyNormalized, out float angleToEnemy)
	{
		angleToEnemy = (this.Owner.LookSensor.IsFullSectorView ? 0.1f : Vector3.Angle(this.Owner.LookDirection, this.Direction));
		float b = settings.Curv.VisionAngCoef.Evaluate(angleToEnemy / 90f);
		return Mathf.Lerp(1f, b, 1f - Mathf.Pow(1f - distanceToEnemyNormalized, this.Owner.Settings.FileSettings.Look.ANGLE_VISION_COEF_FILTER));
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x002EFE90 File Offset: 0x002EE090
	public float method_15(float personalLastSeenTime, Vector3 personalLastSeenPos)
	{
		if (Time.time - personalLastSeenTime < this.Owner.Settings.FileSettings.Look.SEC_REPEATED_SEEN && (double)(personalLastSeenPos - this.CurrPosition).sqrMagnitude < this.Owner.Settings.FileSettings.Look.DIST_SQRT_REPEATED_SEEN)
		{
			return this.Owner.Settings.FileSettings.Look.COEF_REPEATED_SEEN;
		}
		return 1f;
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x002EFF14 File Offset: 0x002EE114
	public void method_16(bool withLegs, bool canBeHead)
	{
		HashSet<BodyPartType> allActiveParts = this.AllActiveParts;
		List<BodyPartType> list = new List<BodyPartType>();
		foreach (BodyPartType bodyPartType in allActiveParts)
		{
			if ((this.AllParts[bodyPartType].CanShoot || bodyPartType == BodyPartType.body) && (withLegs || (bodyPartType != BodyPartType.leftLeg && bodyPartType != BodyPartType.rightLeg)) && (canBeHead || bodyPartType != BodyPartType.head))
			{
				list.Add(bodyPartType);
			}
		}
		BodyPartType key = list.RandomElement<BodyPartType>();
		if (this.LastPartToShoot != null && allActiveParts.Contains(this.LastPartToShoot.BodyPartType) && !this.AllParts[this.LastPartToShoot.BodyPartType].CanShoot)
		{
			this.LastPartToShoot = this.AllParts[key];
		}
		else if (this.NextPartRndTime < Time.time)
		{
			this.NextPartRndTime = Time.time + LocalBotSettingsProviderClass.Core.SHOOT_TO_CHANGE_RND_PART_DELTA;
			this.LastPartToShoot = this.AllParts[key];
		}
		if (this.LastPartToShoot == null)
		{
			this.LastPartToShoot = (this.AllParts[key] ?? this.AllParts[BodyPartType.body]);
		}
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x002F0054 File Offset: 0x002EE254
	public void method_17(HashSet<BodyPartType> activePartsTypes, bool startSeeing)
	{
		if (GClass398.Instance.IsVisionLogEnabled(LogLevel.Trace))
		{
			if (this.EnemyVision.VisibilityLevel > 0f)
			{
				EnemyInfo.EnemyBuilder.Append("botId: ").Append(this.Owner.Id).Append("\tenemyId:").Append(this.Person.Id).Append("\t").Append(startSeeing ? "start " : string.Empty).Append(this.EnemyVision);
				EnemyInfo.EnemyBuilder.AppendFormat("vis_k: {0}|", EnemyInfo.VisibilityKBuilder);
				EnemyInfo.EnemyBuilder.AppendJoin<string>(string.Empty, activePartsTypes.Select(new Func<BodyPartType, string>(this.method_20)));
				EnemyInfo.EnemyBuilder.Clear();
			}
		}
		else if (GClass398.Instance.IsVisionLogEnabled(LogLevel.Debug))
		{
			if (this.EnemyVision.VisibilityLevel > 0f)
			{
				EnemyInfo.EnemyBuilder.Append("botId: ").Append(this.Owner.Id).Append("\tenemyId: ").Append(this.Person.Id).Append("\t").Append(startSeeing ? "start " : string.Empty).Append(this.EnemyVision);
				EnemyInfo.EnemyBuilder.AppendFormat("vis_k: {0}|", EnemyInfo.VisibilityKBuilder);
				EnemyInfo.EnemyBuilder.AppendJoin<string>(string.Empty, activePartsTypes.Select(new Func<BodyPartType, string>(this.method_21)));
				EnemyInfo.EnemyBuilder.Clear();
			}
		}
		else if (GClass398.Instance.IsVisionLogEnabled(LogLevel.Info) && this.PreviousVisibleType != this.EnemyVision.VisibleType)
		{
			this.PreviousVisibleType = this.EnemyVision.VisibleType;
			EnemyInfo.EnemyBuilder.Append("botId: ").Append(this.Owner.Id).Append("\tenemyId: ").Append(this.Person.Id).Append("\t").Append(this.EnemyVision).Append(EnemyInfo.VisibilityKBuilder);
			EnemyInfo.EnemyBuilder.Clear();
		}
		EnemyInfo.VisibilityKBuilder.Clear();
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x0018B5D8 File Offset: 0x001897D8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string smethod_2(float value, string formatString = "F2")
	{
		return value.ToString(formatString, CultureInfo.InvariantCulture).PadLeft(6);
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x0018B5ED File Offset: 0x001897ED
	public virtual void Dispose()
	{
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x002F02B0 File Offset: 0x002EE4B0
	[CompilerGenerated]
	public void method_18()
	{
		if (Vector3.Dot(this.Owner.LookDirection, this.Person.LookDirection) > 0f && GClass856.IsTrue100(this.Owner.Settings.FileSettings.Aiming.NEXT_SHOT_MISS_CHANCE_100))
		{
			this.Owner.AimingManager.CurrentAiming.NextShotMiss(1);
		}
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x002F0318 File Offset: 0x002EE518
	[CompilerGenerated]
	public bool method_19(bool haveSeenPersonal, out bool missShots)
	{
		missShots = false;
		if (haveSeenPersonal)
		{
			return false;
		}
		if (this.Person.IsAI)
		{
			return false;
		}
		if (!this.Owner.LookSensor.HardToSeeFor(this))
		{
			return false;
		}
		this.Owner.BotTalk.DropNextSayPeriod();
		this.Owner.BotTalk.Say(EPhraseTrigger.OnFirstContact, true, null);
		float first_CONTACT_HARD_TO_SEE_MISS_SHOOTS_DISTANCE = this.Owner.Settings.FileSettings.Aiming.FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_DISTANCE;
		if (this.Distance <= first_CONTACT_HARD_TO_SEE_MISS_SHOOTS_DISTANCE)
		{
			return true;
		}
		missShots = true;
		this.Owner.AimingManager.CurrentAiming.NextShotMiss(this.Owner.Settings.FileSettings.Aiming.FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_COUNT);
		return true;
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x002F03D8 File Offset: 0x002EE5D8
	[CompilerGenerated]
	public string method_20(BodyPartType partType)
	{
		GClass542 gclass = this.AllPartsVision[partType];
		EnemyPart enemyPart = this.AllParts[partType];
		EnemyInfo.PartBuilder.Append(" p:").Append(partType.GetSymbol()).Append(" | shoot:").Append(enemyPart.CanShoot.ToString().PadRight(5)).Append(" | ");
		gclass.AppendLogInfo(EnemyInfo.PartBuilder, LogLevel.Trace);
		string result = EnemyInfo.PartBuilder.ToString();
		EnemyInfo.PartBuilder.Clear();
		return result;
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x002F046C File Offset: 0x002EE66C
	[CompilerGenerated]
	public string method_21(BodyPartType partType)
	{
		GClass542 gclass = this.AllPartsVision[partType];
		EnemyPart enemyPart = this.AllParts[partType];
		EnemyInfo.PartBuilder.Append(" p:").Append(partType.GetSymbol()).Append(" | shoot:").Append(enemyPart.CanShoot.ToString().PadRight(5)).Append(" | ");
		gclass.AppendLogInfo(EnemyInfo.PartBuilder, LogLevel.Debug);
		string result = EnemyInfo.PartBuilder.ToString();
		EnemyInfo.PartBuilder.Clear();
		return result;
	}

	// Token: 0x04001605 RID: 5637
	public BotSettingsClass GroupInfo;

	// Token: 0x04001606 RID: 5638
	public bool CanISearch;

	// Token: 0x04001607 RID: 5639
	public Vector3 Direction;

	// Token: 0x04001608 RID: 5640
	public float LastChangeVisionTime;

	// Token: 0x04001609 RID: 5641
	[NonSerialized]
	public GClass543 EnemyVision = new GClass543(EEnemyPartVisibleType.NotVisible, false, 0f);

	// Token: 0x0400160A RID: 5642
	[NonSerialized]
	public EEnemyPartVisibleType VisibleType_1;

	// Token: 0x0400160B RID: 5643
	[NonSerialized]
	public bool CanShoot_1;

	// Token: 0x0400160C RID: 5644
	[NonSerialized]
	public bool ForceHeadCheck;

	// Token: 0x0400160D RID: 5645
	[NonSerialized]
	public int PriorityIndex_1;

	// Token: 0x0400160E RID: 5646
	[NonSerialized]
	public float NextPartRndTime;

	// Token: 0x0400160F RID: 5647
	[NonSerialized]
	public EEnemyPriority Priority = EEnemyPriority.Low;

	// Token: 0x04001610 RID: 5648
	[NonSerialized]
	public Dictionary<BodyPartType, EnemyPart> AllParts;

	// Token: 0x04001611 RID: 5649
	[NonSerialized]
	public Dictionary<BodyPartType, GClass542> AllPartsVision = new Dictionary<BodyPartType, GClass542>();

	// Token: 0x04001612 RID: 5650
	[NonSerialized]
	public HashSet<BodyPartType> ActiveParts = new HashSet<BodyPartType>();

	// Token: 0x04001613 RID: 5651
	[NonSerialized]
	public HashSet<BodyPartType> Maxparts = new HashSet<BodyPartType>();

	// Token: 0x04001614 RID: 5652
	[NonSerialized]
	public HashSet<BodyPartType> MiddleParts = new HashSet<BodyPartType>();

	// Token: 0x04001615 RID: 5653
	[NonSerialized]
	public HashSet<BodyPartType> FarParts = new HashSet<BodyPartType>();

	// Token: 0x04001616 RID: 5654
	[NonSerialized]
	public float Distance_1 = float.MaxValue;

	// Token: 0x04001617 RID: 5655
	[NonSerialized]
	public bool LastCheckVision;

	// Token: 0x04001618 RID: 5656
	[NonSerialized]
	public float VisibilityLevel_1;

	// Token: 0x04001619 RID: 5657
	[NonSerialized]
	public static StringBuilder EnemyBuilder = new StringBuilder();

	// Token: 0x0400161A RID: 5658
	[NonSerialized]
	public static StringBuilder PartBuilder = new StringBuilder();

	// Token: 0x0400161B RID: 5659
	[NonSerialized]
	public static StringBuilder VisibilityKBuilder = new StringBuilder();

	// Token: 0x04001625 RID: 5669
	public int PersonalShoot;

	// Token: 0x04001631 RID: 5681
	[NonSerialized]
	public EEnemyPartVisibleType PreviousVisibleType;

	// Token: 0x04001632 RID: 5682
	[NonSerialized]
	public float VisibilityChangeSpeedK;
}
