using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x020003BA RID: 954
public class GClass541 : EnemyInfo
{
	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x06001ECA RID: 7882 RVA: 0x0018B68D File Offset: 0x0018988D
	public override bool CanShoot
	{
		get
		{
			return (this.Bool_3 || this.Bool_1) && this.CanShoot_1;
		}
	}

	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x06001ECB RID: 7883 RVA: 0x0018B6A7 File Offset: 0x001898A7
	public override bool IsVisible
	{
		get
		{
			return this.Bool_0 || base.IsVisible;
		}
	}

	// Token: 0x17000514 RID: 1300
	// (get) Token: 0x06001ECC RID: 7884 RVA: 0x0018B6B9 File Offset: 0x001898B9
	public override EEnemyPartVisibleType VisibleType
	{
		get
		{
			if (!this.Bool_0)
			{
				return base.VisibleType;
			}
			return EEnemyPartVisibleType.Visible;
		}
	}

	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x06001ECD RID: 7885 RVA: 0x0018B6CB File Offset: 0x001898CB
	public override bool CheckPartCanShootOnlyIfVisible
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x002F0D40 File Offset: 0x002EEF40
	public GClass541(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotSettingsClass groupInfo) : base(botsGroup, enemy, owner, groupInfo)
	{
		base.Person.AIData.OnComeToPlace += this.method_26;
		base.Person.AIData.OnLeavePlace += this.method_25;
		base.Owner.GetPlayer.BeingHitAction += this.method_23;
		this.method_22();
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x002F0DC8 File Offset: 0x002EEFC8
	public void method_22()
	{
		foreach (AIPlaceInfo aiplaceInfo in base.Person.AIData.CurrentZones)
		{
			if (aiplaceInfo.InfoLogicAllEnemy != null)
			{
				AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
				if (aiplaceInfoLogicZryachiy != null)
				{
					this.HashSet_0.Add(aiplaceInfoLogicZryachiy);
					bool boolean_ = this.Boolean_0;
				}
			}
		}
		this.method_27(this.HashSet_0);
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x0018B6CE File Offset: 0x001898CE
	public bool CanShootCauseTime()
	{
		return this.Bool_2 && Time.time - this.Float_1 > 12f;
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x002F0E5C File Offset: 0x002EF05C
	public void method_23(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (arg1.Player != null && arg1.Player.iPlayer.Id == base.Person.Id)
		{
			this.SetGetHitFrom();
			if (base.GroupOwner.BossGroup != null)
			{
				BotOwner boss = base.GroupOwner.BossGroup.Boss;
				this.method_24(boss);
				foreach (BotOwner bot in boss.Boss.Followers)
				{
					this.method_24(bot);
				}
			}
			base.Owner.GetPlayer.BeingHitAction -= this.method_23;
		}
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x002F0F28 File Offset: 0x002EF128
	public void method_24(BotOwner bot)
	{
		EnemyInfo enemyInfo;
		if (bot.EnemiesController.EnemyInfos.TryGetValue(base.Person, out enemyInfo))
		{
			GClass541 gclass = enemyInfo as GClass541;
			if (gclass != null)
			{
				gclass.Bool_1 = true;
			}
		}
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x002F0F60 File Offset: 0x002EF160
	public override string GetDebugInfo()
	{
		return string.Format(" [V:{0} origin:{1}]  [S:{2}(origin:{3})] ", new object[]
		{
			this.IsVisible,
			base.IsVisible,
			this.CanShoot,
			this.CanShoot_1
		}) + string.Format(" AttackPossible:{0}  GetHitFromThis:{1}  ", this.Bool_3, this.Bool_1) + string.Format("VisibleType:{0}  VisibleDist:{1} EnemyDistance:{2}  ", this.VisibleType, base.Owner.LookSensor.VisibleDist, base.Distance);
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x002F1010 File Offset: 0x002EF210
	public void method_25(AIPlaceInfo place)
	{
		if (place.InfoLogicAllEnemy != null)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = place.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy != null)
			{
				this.HashSet_0.Remove(aiplaceInfoLogicZryachiy);
				bool boolean_ = this.Boolean_0;
			}
		}
		this.method_27(this.HashSet_0);
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x002F105C File Offset: 0x002EF25C
	public void method_26(AIPlaceInfo place)
	{
		if (place.InfoLogicAllEnemy != null)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = place.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy != null)
			{
				this.HashSet_0.Add(aiplaceInfoLogicZryachiy);
				bool boolean_ = this.Boolean_0;
			}
		}
		this.method_27(this.HashSet_0);
	}

	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x0018B6ED File Offset: 0x001898ED
	public bool Boolean_0
	{
		get
		{
			return GClass398.Instance.IsTraceEnable();
		}
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x002F10A8 File Offset: 0x002EF2A8
	public void method_27(HashSet<AIPlaceInfoLogicZryachiy> current)
	{
		bool bool_ = false;
		bool flag = false;
		bool closeZone = false;
		foreach (AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy in current)
		{
			if (aiplaceInfoLogicZryachiy.PermanentVision)
			{
				bool_ = true;
			}
			if (aiplaceInfoLogicZryachiy.AttackPossible)
			{
				if (!this.Bool_2)
				{
					this.Float_1 = Time.time;
					this.Bool_2 = true;
				}
				flag = true;
			}
			if (aiplaceInfoLogicZryachiy.CloseZone)
			{
				closeZone = true;
			}
		}
		this.Bool_0 = bool_;
		if (!this.Bool_3 && flag)
		{
			this.Float_2 = Time.time;
		}
		if (this.Bool_3 != flag)
		{
			this.Bool_3 = flag;
		}
		if (this.Boolean_0)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format("Recheck zryachiy. Count:{0}  botId:{1}  enemy:{2} ", current.Count, base.Owner.Id, base.Person.Profile.Nickname));
			stringBuilder.AppendLine(" Recheck:");
			foreach (AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy2 in current)
			{
				stringBuilder.Append(string.Format(" {0} logic.PermanentVision:{1}  logic.AttackPossible:{2}", aiplaceInfoLogicZryachiy2.name, aiplaceInfoLogicZryachiy2.PermanentVision, aiplaceInfoLogicZryachiy2.AttackPossible));
			}
			stringBuilder.AppendLine("");
			stringBuilder.Append(string.Format("RESULT: _isPermanentVision:{0} _attackPossible:{1}", this.Bool_0, this.Bool_3));
		}
		this.CloseZone = closeZone;
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x002F1254 File Offset: 0x002EF454
	public override void Dispose()
	{
		base.Person.AIData.OnComeToPlace -= this.method_26;
		base.Person.AIData.OnLeavePlace -= this.method_25;
		base.Owner.GetPlayer.BeingHitAction -= this.method_23;
		base.Dispose();
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x0018B6F9 File Offset: 0x001898F9
	public bool SpendedAtAttackZone(float period)
	{
		return this.Float_2 >= 0f && Time.time - this.Float_2 > period;
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x002F12BC File Offset: 0x002EF4BC
	public void SetGetHitFrom()
	{
		this.Bool_1 = true;
		if (base.FirstTimeShoot <= 0f && base.GroupOwner.BossGroup != null)
		{
			ZyriachyBossLogicClass zyriachyBossLogicClass = base.GroupOwner.BossGroup.Boss.Boss.BossLogic as ZyriachyBossLogicClass;
			if (zyriachyBossLogicClass != null)
			{
				zyriachyBossLogicClass.MarkEnemyAsFirstAttacker(base.Person.Id);
			}
		}
	}

	// Token: 0x0400163B RID: 5691
	[NonSerialized]
	public const float Float_0 = 12f;

	// Token: 0x0400163C RID: 5692
	public bool CloseZone;

	// Token: 0x0400163D RID: 5693
	[NonSerialized]
	public HashSet<AIPlaceInfoLogicZryachiy> HashSet_0 = new HashSet<AIPlaceInfoLogicZryachiy>();

	// Token: 0x0400163E RID: 5694
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400163F RID: 5695
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001640 RID: 5696
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001641 RID: 5697
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001642 RID: 5698
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001643 RID: 5699
	[NonSerialized]
	public float Float_2 = -1f;
}
