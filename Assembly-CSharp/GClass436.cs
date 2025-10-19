using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000254 RID: 596
public class GClass436 : ABossLogic
{
	// Token: 0x14000017 RID: 23
	// (add) Token: 0x06000EEF RID: 3823 RVA: 0x002A3E4C File Offset: 0x002A204C
	// (remove) Token: 0x06000EF0 RID: 3824 RVA: 0x002A3E84 File Offset: 0x002A2084
	public event Action<bool> OnAlarmChange
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0017FB5C File Offset: 0x0017DD5C
	// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0017FB64 File Offset: 0x0017DD64
	public AIPlaceInfo AlarmBounds { get; set; }

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0017FB6D File Offset: 0x0017DD6D
	// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x0017FB75 File Offset: 0x0017DD75
	public bool HaveSecurityInfo { get; set; }

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x0017FB7E File Offset: 0x0017DD7E
	// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x0017FB86 File Offset: 0x0017DD86
	public bool AlarmActivated { get; set; }

	// Token: 0x06000EF7 RID: 3831 RVA: 0x002A3EBC File Offset: 0x002A20BC
	public GClass436(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.BotOwner_0.Memory.OnBulletNear += this.method_2;
		this.BotOwner_0.Memory.OnPeaceChange += this.method_0;
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x002A3F10 File Offset: 0x002A2110
	public override void SetPatrolMode()
	{
		GClass559 pointChooser = new GClass559(this.BotOwner_0, this.BotOwner_0.SpawnProfileData, "KILLA_PATROL_ALT");
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtect, pointChooser);
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x002A3F4C File Offset: 0x002A214C
	public override void Activate()
	{
		this.BotOwner_0.GetPlayer.ActiveHealthController.DoPainKiller();
		AIPlaceInfo alarmBounds = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.FindPlace("AlarmBounds");
		this.AlarmBounds = alarmBounds;
		this.HaveSecurityInfo = (this.AlarmBounds != null);
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnInteractObject += this.method_3;
		}
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x0017FB8F File Offset: 0x0017DD8F
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x0017FB91 File Offset: 0x0017DD91
	public void method_0(bool isPeace)
	{
		if (this.BotOwner_0.Memory.IsPeace)
		{
			this.Int_0 = 0;
			this.method_1();
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0017FBB2 File Offset: 0x0017DDB2
	public void method_1()
	{
		if (this.BotLastBlindEffectModifierClass != null && this.BotLastBlindEffectModifierClass.IsApplyed)
		{
			this.BotOwner_0.Settings.Current.Dismiss(this.BotLastBlindEffectModifierClass);
		}
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x002A3FCC File Offset: 0x002A21CC
	public void method_2(BotOwner bot, IPlayer source)
	{
		this.method_1();
		this.Int_0++;
		this.Int_0 = Mathf.Clamp(this.Int_0, 0, 6);
		this.BotLastBlindEffectModifierClass = new BotLastBlindEffectModifierClass();
		this.BotLastBlindEffectModifierClass.TriggerDownDelay = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_TRIGGER_DOWN_DELAY * (float)this.Int_0;
		this.BotLastBlindEffectModifierClass.WaitInCoverCoef = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_WAIT_IN_COVER_COEF * (float)this.Int_0;
		this.BotOwner_0.Settings.Current.Apply(this.BotLastBlindEffectModifierClass, -1f);
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x002A4088 File Offset: 0x002A2288
	public void method_3(string doorId, Vector3 position)
	{
		if (!(doorId == "autoId_00000_ALARM_KIBA") || this.Bool_0)
		{
			if ("autoId_00000_ALARM_KIBA_CONSOLE" == doorId && this.Bool_0)
			{
				this.AlarmActivated = false;
				Action<bool> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.AlarmActivated);
			}
			return;
		}
		this.Bool_0 = true;
		this.AlarmActivated = true;
		Action<bool> action2 = this.action_0;
		if (action2 == null)
		{
			return;
		}
		action2(this.AlarmActivated);
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x002A4104 File Offset: 0x002A2304
	public override void Dispose()
	{
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnBulletNear -= this.method_2;
			this.BotOwner_0.Memory.OnPeaceChange -= this.method_0;
		}
	}

	// Token: 0x04000C9B RID: 3227
	public const string ALARM_EVENT_END = "autoId_00000_ALARM_KIBA_CONSOLE";

	// Token: 0x04000C9C RID: 3228
	public const string ALARM_EVENT_START = "autoId_00000_ALARM_KIBA";

	// Token: 0x04000C9D RID: 3229
	[NonSerialized]
	public const string String_0 = "AlarmBounds";

	// Token: 0x04000C9E RID: 3230
	[NonSerialized]
	public const string String_1 = "KILLA_PATROL_ALT";

	// Token: 0x04000C9F RID: 3231
	[NonSerialized]
	public BotLastBlindEffectModifierClass BotLastBlindEffectModifierClass;

	// Token: 0x04000CA0 RID: 3232
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x04000CA1 RID: 3233
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000CA2 RID: 3234
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x04000CA3 RID: 3235
	[CompilerGenerated]
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04000CA4 RID: 3236
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000CA5 RID: 3237
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;
}
