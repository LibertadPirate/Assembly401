using System;
using EFT;

// Token: 0x020011E5 RID: 4581
public class GClass2270 : GClass2266
{
	// Token: 0x06008FE6 RID: 36838 RVA: 0x001D8526 File Offset: 0x001D6726
	public override void ShowStatNotification(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value)
	{
		if (value > 0)
		{
			NotificationManagerClass.DisplayNotification(new StatNotificationClass(localizationKey1, localizationKey2, value));
		}
	}

	// Token: 0x06008FE7 RID: 36839 RVA: 0x001D8539 File Offset: 0x001D6739
	public override void StartDamageHistory()
	{
		this.Gclass2198_0 = base.Profile_0.EftStats.DamageHistory;
	}

	// Token: 0x06008FE8 RID: 36840 RVA: 0x001D8551 File Offset: 0x001D6751
	public override void LogDamage(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
	{
	}

	// Token: 0x06008FE9 RID: 36841 RVA: 0x001D8553 File Offset: 0x001D6753
	public override void RemoveOldDamage(EBodyPart bodyPart, float healthDiff)
	{
	}

	// Token: 0x06008FEA RID: 36842 RVA: 0x001D8555 File Offset: 0x001D6755
	public void EndStatisticsSession()
	{
		base.method_0();
	}

	// Token: 0x06008FEB RID: 36843 RVA: 0x004ACD40 File Offset: 0x004AAF40
	public override void ExperienceGained(float experience)
	{
		experience += this.Float_4;
		int num = (int)Math.Floor((double)experience);
		this.Float_4 = experience - (float)num;
		base.Profile_0.Info.Experience += num;
	}

	// Token: 0x06008FEC RID: 36844 RVA: 0x001D855D File Offset: 0x001D675D
	public override void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfoStruct damageInfo)
	{
		if (damageInfo.DamageType == EDamageType.Existence)
		{
			return;
		}
		base.OnHealthChanged(bodyPart, diff, damageInfo);
	}

	// Token: 0x06008FED RID: 36845 RVA: 0x001D8576 File Offset: 0x001D6776
	public override void ShowHealingNotification(float exp)
	{
		this.ShowStatNotification(LocalizationKey.StatsTreatment, LocalizationKey.StatsHealed, (int)exp);
		this.Float_3 = 0f;
	}

	// Token: 0x040078DA RID: 30938
	[NonSerialized]
	public float Float_4;
}
