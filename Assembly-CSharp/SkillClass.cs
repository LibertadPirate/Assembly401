using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT;
using UnityEngine;

// Token: 0x020011DA RID: 4570
public class SkillClass : AbstractSkillClass
{
	// Token: 0x170015D5 RID: 5589
	// (get) Token: 0x06008F6D RID: 36717 RVA: 0x001D80F5 File Offset: 0x001D62F5
	public SkillManager SkillManager { get; }

	// Token: 0x170015D6 RID: 5590
	// (get) Token: 0x06008F6E RID: 36718 RVA: 0x001D80FD File Offset: 0x001D62FD
	public int LevelExp
	{
		get
		{
			return this.method_2(base.Level);
		}
	}

	// Token: 0x170015D7 RID: 5591
	// (get) Token: 0x06008F6F RID: 36719 RVA: 0x001D810B File Offset: 0x001D630B
	public bool IsEliteLevel
	{
		get
		{
			return base.Level > 50;
		}
	}

	// Token: 0x170015D8 RID: 5592
	// (get) Token: 0x06008F70 RID: 36720 RVA: 0x001D8117 File Offset: 0x001D6317
	public float BaseProgress
	{
		get
		{
			return Math.Max(GClass2340.InRaid ? (this.LevelProgress - this.PointsEarned / (float)this.LevelExp) : base.method_0(base.Current - this.PointsEarned), 0f);
		}
	}

	// Token: 0x170015D9 RID: 5593
	// (get) Token: 0x06008F71 RID: 36721 RVA: 0x001D8154 File Offset: 0x001D6354
	public float ProgressValue
	{
		get
		{
			return (float)Math.Round((double)(GClass2340.InRaid ? this.PointsEarned : this.method_4()), 2);
		}
	}

	// Token: 0x170015DA RID: 5594
	// (get) Token: 0x06008F72 RID: 36722 RVA: 0x001D8173 File Offset: 0x001D6373
	public override float PointsEarned
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x170015DB RID: 5595
	// (get) Token: 0x06008F73 RID: 36723 RVA: 0x001D817B File Offset: 0x001D637B
	public override float Effectiveness
	{
		get
		{
			return this.Float_3;
		}
	}

	// Token: 0x06008F74 RID: 36724 RVA: 0x004AA190 File Offset: 0x004A8390
	public SkillClass(SkillManager skillManager, ESkillId id, ESkillClass skillClass, SkillManager.SkillActionClass[] actions, SkillManager.SkillBuffAbstractClass[] buffs) : base(actions)
	{
		this.SkillManager = skillManager;
		this.Id = id;
		this.Class = skillClass;
		this.Buffs = buffs;
		this.Float_3 = this.SkillManager.GetEffectiveness(0);
		this.Locked = (buffs.Length == 0);
	}

	// Token: 0x06008F75 RID: 36725 RVA: 0x001D8183 File Offset: 0x001D6383
	public void UpdateFromServer(GStruct261 skillPacket, bool silent = false)
	{
		this.Float_3 = skillPacket.Effectiveness;
		this.Float_2 = skillPacket.PointsEarned;
		this.SetCurrent(skillPacket.Value, silent);
	}

	// Token: 0x06008F76 RID: 36726 RVA: 0x004AA1F8 File Offset: 0x004A83F8
	public void UpdateFromInfo(SkillsDescriptorClass.GClass2225 skillInfo)
	{
		float progress = skillInfo.Progress;
		base.Current = Mathf.Max(progress, 0f);
		this.SetPointsEarnedInSession(skillInfo.PointsEarnedDuringSession, true);
		this.LastCall = EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)skillInfo.LastAccess);
		this.method_3();
	}

	// Token: 0x06008F77 RID: 36727 RVA: 0x001D81AA File Offset: 0x001D63AA
	public override void SetPointsEarnedInSession(float fatigue, bool updateEffectiveness = true)
	{
		this.Float_2 = fatigue;
		if (updateEffectiveness)
		{
			this.Float_3 = this.SkillManager.GetEffectiveness((int)this.Float_2);
		}
	}

	// Token: 0x06008F78 RID: 36728 RVA: 0x004AA244 File Offset: 0x004A8444
	public float CalculateExpOnFirstLevels(float val)
	{
		float num = val;
		val = 0f;
		int num2 = base.Level;
		float num3 = base.Current % 100f * (float)(num2 + 1) / 10f;
		while (num > 0f && num2 < 9)
		{
			float num4 = (float)this.method_2(num2) - num3;
			float num5 = Mathf.Min(num, num4);
			val += 10f / (float)(num2 + 1) * num5;
			num -= num4;
			num3 = 0f;
			num2++;
		}
		if (num > 0f)
		{
			val += num;
		}
		return val;
	}

	// Token: 0x06008F79 RID: 36729 RVA: 0x001D81CE File Offset: 0x001D63CE
	public int method_2(int level)
	{
		if (level >= 9)
		{
			return 100;
		}
		return (level + 1) * 10;
	}

	// Token: 0x06008F7A RID: 36730 RVA: 0x001D81DE File Offset: 0x001D63DE
	public void AddPointsEarnedForWorkout(float pointsEarnedDelta)
	{
		this.Float_2 += pointsEarnedDelta;
	}

	// Token: 0x06008F7B RID: 36731 RVA: 0x004AA2D0 File Offset: 0x004A84D0
	public float UseEffectiveness(float input)
	{
		if (Time.time > this.Float_4)
		{
			this.Float_3 = 1f;
			this.Float_2 = Mathf.Min(this.Float_2, (float)Singleton<BackendConfigSettingsClass>.Instance.SkillFreshPoints);
		}
		float num = 0f;
		int num2 = Mathf.CeilToInt(input);
		for (int i = 0; i < num2; i++)
		{
			float float_ = this.Float_2;
			float num3 = Mathf.Min(1f, input);
			input -= num3;
			float num4 = num3 * this.Float_3;
			num += num4;
			this.Float_2 += num4;
			if ((int)this.Float_2 > (int)float_)
			{
				this.Float_3 = this.SkillManager.GetEffectiveness((int)this.Float_2);
			}
		}
		if (this.Float_3 <= 1f)
		{
			this.Float_4 = Time.time + (float)Singleton<BackendConfigSettingsClass>.Instance.SkillFatigueReset;
		}
		return num;
	}

	// Token: 0x06008F7C RID: 36732 RVA: 0x001D81EE File Offset: 0x001D63EE
	public override void LevelChanged()
	{
		this.method_3();
		this.SkillManager.AnySkillUp.Complete(this, 1f);
		this.LastCall = EFTDateTimeClass.UtcNow;
		base.LevelChanged();
		BindableEvent onLevelUp = this.OnLevelUp;
		if (onLevelUp == null)
		{
			return;
		}
		onLevelUp.Invoke();
	}

	// Token: 0x06008F7D RID: 36733 RVA: 0x004AA3B0 File Offset: 0x004A85B0
	public void method_3()
	{
		int obj = Math.Min(base.SummaryLevel, 50);
		SkillManager.SkillBuffAbstractClass[] buffs = this.Buffs;
		for (int i = 0; i < buffs.Length; i++)
		{
			Action<int> baseRuleFunc = buffs[i].BaseRuleFunc;
			if (baseRuleFunc != null)
			{
				baseRuleFunc(obj);
			}
		}
		if (base.SummaryLevel > 50)
		{
			buffs = this.Buffs;
			for (int i = 0; i < buffs.Length; i++)
			{
				Action eliteRuleFunc = buffs[i].EliteRuleFunc;
				if (eliteRuleFunc != null)
				{
					eliteRuleFunc();
				}
			}
			if (base.Level > 50)
			{
				this.Unsubscribe();
			}
		}
	}

	// Token: 0x06008F7E RID: 36734 RVA: 0x004AA438 File Offset: 0x004A8638
	public float method_4()
	{
		if ((int)(base.Current / 100f) == (int)((base.Current - this.PointsEarned) / 100f))
		{
			return this.PointsEarned / 100f * (float)this.method_2(base.Level);
		}
		float num = 100f - (base.Current - this.PointsEarned) % 100f;
		float num2 = (this.PointsEarned - num) % 100f;
		float num3 = (float)Math.Floor((double)((this.PointsEarned - num) / 100f));
		int num4 = base.Level;
		float num5 = 0f;
		if (num2 > 0f)
		{
			num5 += num2 / 100f * (float)this.method_2(num4);
			num4--;
		}
		int num6 = 0;
		while ((float)num6 < num3)
		{
			num5 += (float)this.method_2(num4);
			num4--;
			num6++;
		}
		return num5 + num / 100f * (float)this.method_2(num4);
	}

	// Token: 0x06008F7F RID: 36735 RVA: 0x004AA52C File Offset: 0x004A872C
	public override void OnTrigger(SkillManager.SkillActionClass skillAction, float val)
	{
		this.SkillManager.SkillProgress.Complete(this, val);
		if (!skillAction.SimpleCalculation)
		{
			val = this.UseEffectiveness(val);
			val = (float)this.SkillManager.BonusController.Calculate(this, (double)val);
		}
		if (base.Level < 9)
		{
			val = this.CalculateExpOnFirstLevels(val);
		}
		base.OnTrigger(skillAction, val);
	}

	// Token: 0x170015DC RID: 5596
	// (get) Token: 0x06008F80 RID: 36736 RVA: 0x001D822D File Offset: 0x001D642D
	// (set) Token: 0x06008F81 RID: 36737 RVA: 0x001D8235 File Offset: 0x001D6435
	public override int Buff
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = value;
			this.method_3();
			BindableEvent onLevelUp = this.OnLevelUp;
			if (onLevelUp == null)
			{
				return;
			}
			onLevelUp.Invoke();
		}
	}

	// Token: 0x06008F82 RID: 36738 RVA: 0x001D8254 File Offset: 0x001D6454
	public void SetLevel(int level)
	{
		base.Current = 100f * (float)level;
		this.LevelChanged();
	}

	// Token: 0x0400785D RID: 30813
	public const int MAX_LEVEL = 50;

	// Token: 0x0400785E RID: 30814
	public const int DEFAULT_EXP_LEVEL = 9;

	// Token: 0x0400785F RID: 30815
	public const int ADDITIONAL_EXP_PER_LEVEL = 10;

	// Token: 0x04007860 RID: 30816
	public readonly SkillManager.SkillBuffAbstractClass[] Buffs;

	// Token: 0x04007861 RID: 30817
	public readonly ESkillClass Class;

	// Token: 0x04007862 RID: 30818
	[NonSerialized]
	public float Float_2;

	// Token: 0x04007863 RID: 30819
	[NonSerialized]
	public float Float_3;

	// Token: 0x04007864 RID: 30820
	[NonSerialized]
	public float Float_4 = float.MaxValue;

	// Token: 0x04007865 RID: 30821
	public readonly BindableEvent OnLevelUp = new BindableEvent();

	// Token: 0x04007866 RID: 30822
	[CompilerGenerated]
	[NonSerialized]
	public SkillManager SkillManager_0;

	// Token: 0x04007867 RID: 30823
	public readonly bool Locked;
}
