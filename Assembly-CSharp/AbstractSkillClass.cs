using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT;
using UnityEngine;

// Token: 0x020011D4 RID: 4564
public abstract class AbstractSkillClass
{
	// Token: 0x170015BE RID: 5566
	// (get) Token: 0x06008F1B RID: 36635 RVA: 0x001D7DB0 File Offset: 0x001D5FB0
	// (set) Token: 0x06008F1C RID: 36636 RVA: 0x001D7DB8 File Offset: 0x001D5FB8
	public float Current { get; set; }

	// Token: 0x170015BF RID: 5567
	// (get) Token: 0x06008F1D RID: 36637 RVA: 0x001D7DC1 File Offset: 0x001D5FC1
	public SkillManager.SkillActionClass[] Actions { get; }

	// Token: 0x170015C0 RID: 5568
	// (get) Token: 0x06008F1E RID: 36638 RVA: 0x001D7DC9 File Offset: 0x001D5FC9
	public int Level
	{
		get
		{
			return this.GetLevelForValue(this.method_1(this.Current));
		}
	}

	// Token: 0x170015C1 RID: 5569
	// (get) Token: 0x06008F1F RID: 36639 RVA: 0x001D7DDD File Offset: 0x001D5FDD
	public int SummaryLevel
	{
		get
		{
			return Mathf.Min((this.Buff > 0) ? 60 : 51, this.Level + this.Buff);
		}
	}

	// Token: 0x170015C2 RID: 5570
	// (get) Token: 0x06008F20 RID: 36640 RVA: 0x001D7E00 File Offset: 0x001D6000
	// (set) Token: 0x06008F21 RID: 36641 RVA: 0x001D7E08 File Offset: 0x001D6008
	public virtual int Buff
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = value;
		}
	}

	// Token: 0x06008F22 RID: 36642 RVA: 0x001D7E11 File Offset: 0x001D6011
	public virtual int GetLevelForValue(float value)
	{
		return (int)(value / 100f);
	}

	// Token: 0x170015C3 RID: 5571
	// (get) Token: 0x06008F23 RID: 36643 RVA: 0x001D7E1B File Offset: 0x001D601B
	public virtual float PointsEarned
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x170015C4 RID: 5572
	// (get) Token: 0x06008F24 RID: 36644 RVA: 0x001D7E22 File Offset: 0x001D6022
	public virtual float Effectiveness
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x170015C5 RID: 5573
	// (get) Token: 0x06008F25 RID: 36645 RVA: 0x001D7E29 File Offset: 0x001D6029
	public virtual float LevelProgress
	{
		get
		{
			return this.method_0(this.Current);
		}
	}

	// Token: 0x06008F26 RID: 36646 RVA: 0x004A6A9C File Offset: 0x004A4C9C
	public AbstractSkillClass(SkillManager.SkillActionClass[] actions)
	{
		this.Actions = actions;
		SkillManager.SkillActionClass[] actions2 = this.Actions;
		for (int i = 0; i < actions2.Length; i++)
		{
			actions2[i].ExternalEvent += this.OnTrigger;
		}
	}

	// Token: 0x06008F27 RID: 36647 RVA: 0x001D7E37 File Offset: 0x001D6037
	public float method_0(float progress)
	{
		return progress / 100f - (float)this.Level;
	}

	// Token: 0x06008F28 RID: 36648 RVA: 0x001D7E48 File Offset: 0x001D6048
	public virtual void OnTrigger(SkillManager.SkillActionClass skillAction, float val)
	{
		this.SetCurrent(this.Current + val, true);
		this.LastCall = EFTDateTimeClass.UtcNow;
	}

	// Token: 0x06008F29 RID: 36649 RVA: 0x001D7E64 File Offset: 0x001D6064
	public virtual void SetPointsEarnedInSession(float fatigue, bool updateEffectiveness = true)
	{
	}

	// Token: 0x06008F2A RID: 36650 RVA: 0x001D7E66 File Offset: 0x001D6066
	public float method_1(float value)
	{
		return Mathf.Clamp(value, 0f, 5100f);
	}

	// Token: 0x06008F2B RID: 36651 RVA: 0x004A6AF8 File Offset: 0x004A4CF8
	public virtual void SetCurrent(float value, bool silent = false)
	{
		bool flag;
		if ((flag = Mathf.Approximately(this.Current, value)) && silent)
		{
			return;
		}
		int level = this.Level;
		float num = this.Current;
		this.Current = this.method_1(value);
		if (!flag)
		{
			BindableEvent skillExperienceChanged = this.SkillExperienceChanged;
			if (skillExperienceChanged != null)
			{
				skillExperienceChanged.Invoke();
			}
		}
		if (!silent || this.Level != level)
		{
			this.LevelChanged();
		}
	}

	// Token: 0x06008F2C RID: 36652 RVA: 0x001D7E78 File Offset: 0x001D6078
	public virtual void LevelChanged()
	{
		BindableEvent skillLevelChanged = this.SkillLevelChanged;
		if (skillLevelChanged == null)
		{
			return;
		}
		skillLevelChanged.Invoke();
	}

	// Token: 0x06008F2D RID: 36653 RVA: 0x004A6B5C File Offset: 0x004A4D5C
	public virtual void Unsubscribe()
	{
		SkillManager.SkillActionClass[] actions = this.Actions;
		for (int i = 0; i < actions.Length; i++)
		{
			actions[i].ExternalEvent -= this.OnTrigger;
		}
	}

	// Token: 0x06008F2E RID: 36654 RVA: 0x001D7E8A File Offset: 0x001D608A
	public void UpdateFromAnother(AbstractSkillClass baseSkill)
	{
		bool flag = this.Level != baseSkill.Level;
		this.Current = baseSkill.Current;
		this.SetPointsEarnedInSession(baseSkill.PointsEarned, true);
		if (flag)
		{
			this.LevelChanged();
		}
	}

	// Token: 0x040076DA RID: 30426
	[NonSerialized]
	public const float Float_0 = 100f;

	// Token: 0x040076DB RID: 30427
	public const int MAX_LEVEL_W_BUFF = 60;

	// Token: 0x040076DC RID: 30428
	public ESkillId Id;

	// Token: 0x040076DD RID: 30429
	[NonSerialized]
	public readonly BindableEvent SkillLevelChanged = new BindableEvent();

	// Token: 0x040076DE RID: 30430
	[NonSerialized]
	public readonly BindableEvent SkillExperienceChanged = new BindableEvent();

	// Token: 0x040076DF RID: 30431
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040076E0 RID: 30432
	public DateTime LastCall;

	// Token: 0x040076E1 RID: 30433
	[NonSerialized]
	public int Int_0;

	// Token: 0x040076E2 RID: 30434
	[CompilerGenerated]
	[NonSerialized]
	public SkillManager.SkillActionClass[] Gclass2259_0;
}
