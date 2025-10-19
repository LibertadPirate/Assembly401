using System;
using System.Collections.Generic;
using EFT.HealthSystem;

// Token: 0x02001F94 RID: 8084
public class GClass3847 : GClass3846
{
	// Token: 0x170029A8 RID: 10664
	// (get) Token: 0x0600F915 RID: 63765 RVA: 0x0022016C File Offset: 0x0021E36C
	public override EHealthFactorType FactorType
	{
		get
		{
			return EHealthFactorType.Health;
		}
	}

	// Token: 0x170029A9 RID: 10665
	// (get) Token: 0x0600F916 RID: 63766 RVA: 0x0022016F File Offset: 0x0021E36F
	public override float HealPrice
	{
		get
		{
			return GClass3846.GClass1730_0.HealthPointPrice;
		}
	}

	// Token: 0x0600F917 RID: 63767 RVA: 0x005F2FA0 File Offset: 0x005F11A0
	public override void Store(TreatmentDataClass treatmentData, out float cost)
	{
		foreach (KeyValuePair<EBodyPart, float> keyValuePair in this.ValuesToHeal)
		{
			EBodyPart ebodyPart;
			float num;
			keyValuePair.Deconstruct(out ebodyPart, out num);
			EBodyPart key = ebodyPart;
			float health = num;
			treatmentData.BodyParts[key].Health = health;
		}
		cost = base.TreatmentCost;
	}

	// Token: 0x0600F918 RID: 63768 RVA: 0x005F3018 File Offset: 0x005F1218
	public override float GetValueToHeal()
	{
		float num = 0f;
		this.ValuesToHeal.Clear();
		foreach (EBodyPart ebodyPart in GClass3058.RealBodyParts)
		{
			ValueStruct bodyPartHealth = this.HealthControllerClass.GetBodyPartHealth(ebodyPart, false);
			float num2 = bodyPartHealth.Maximum - bodyPartHealth.Current;
			num2 = (float)Math.Round((double)num2, 2, MidpointRounding.AwayFromZero);
			this.ValuesToHeal.Add(ebodyPart, num2);
			num += num2;
		}
		return num;
	}

	// Token: 0x0600F919 RID: 63769 RVA: 0x0022017B File Offset: 0x0021E37B
	public override void Dispose()
	{
		this.HealthControllerClass.HealthChangedEvent -= this.method_2;
	}

	// Token: 0x0600F91A RID: 63770 RVA: 0x00220194 File Offset: 0x0021E394
	public override void Init()
	{
		this.HealthControllerClass.HealthChangedEvent += this.method_2;
	}

	// Token: 0x0600F91B RID: 63771 RVA: 0x002201AD File Offset: 0x0021E3AD
	public void method_2(EBodyPart bodyPart, float delta, DamageInfoStruct damageInfo)
	{
		base.method_0();
	}

	// Token: 0x0400BEE8 RID: 48872
	public readonly Dictionary<EBodyPart, float> ValuesToHeal = new Dictionary<EBodyPart, float>();
}
