using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020003D0 RID: 976
public class BotHealAnotherTarget : GClass429
{
	// Token: 0x1400003C RID: 60
	// (add) Token: 0x06001F88 RID: 8072 RVA: 0x002F44E8 File Offset: 0x002F26E8
	// (remove) Token: 0x06001F89 RID: 8073 RVA: 0x002F4520 File Offset: 0x002F2720
	public event Action<IPlayer> OnHealAsked;

	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x06001F8A RID: 8074 RVA: 0x0018BD36 File Offset: 0x00189F36
	// (set) Token: 0x06001F8B RID: 8075 RVA: 0x0018BD3E File Offset: 0x00189F3E
	public bool IsInProcess { get; set; }

	// Token: 0x06001F8C RID: 8076 RVA: 0x0018BD47 File Offset: 0x00189F47
	public BotHealAnotherTarget(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x0018BD50 File Offset: 0x00189F50
	public void HealAsk(IPlayer target)
	{
		if (this.IsInProcess)
		{
			return;
		}
		Action<IPlayer> onHealAsked = this.OnHealAsked;
		if (onHealAsked != null)
		{
			onHealAsked(target);
		}
		this.Target = target;
		this.AskTime = Time.time;
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x002F4558 File Offset: 0x002F2758
	public bool ShallDoHeal()
	{
		return this.IsInProcess || (Time.time - this.AskTime < 2f && this.Target != null && (this.Target.Position - this.BotOwner_0.Position).sqrMagnitude < 4f);
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x002F45B8 File Offset: 0x002F27B8
	public void ManualUpdate()
	{
		if (this.Target != null)
		{
			Vector3 dir = this.Target.Position - this.BotOwner_0.Position;
			dir.y = 0f;
			this.BotOwner_0.Steering.LookToDirection(dir);
			if (this.NextPosible < Time.time && !this.IsInProcess)
			{
				if (this.ShallDoHeal())
				{
					this.IsInProcess = true;
					Debug.LogError(string.Format("START Heal another {0}", Time.time));
					this.BotOwner_0.Medecine.Stimulators.StartApplyToTarget(new Action<bool>(this.method_0));
					this.NextPosible = Time.time + 15f;
					return;
				}
				this.NextPosible = Time.time + 1f;
			}
		}
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x002F468C File Offset: 0x002F288C
	public void method_0(bool isOok)
	{
		Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.Target.ProfileId).ActiveHealthController.RestoreFullHealth();
		Debug.LogError(string.Format("Heal another completed {0}", Time.time));
		this.IsInProcess = false;
		this.Target = null;
	}

	// Token: 0x040016B5 RID: 5813
	[NonSerialized]
	public const float MAX_SDIST_TO_START_HEAL = 4f;

	// Token: 0x040016B6 RID: 5814
	public IPlayer Target;

	// Token: 0x040016B7 RID: 5815
	[NonSerialized]
	public float NextPosible;

	// Token: 0x040016B8 RID: 5816
	[NonSerialized]
	public float AskTime;
}
