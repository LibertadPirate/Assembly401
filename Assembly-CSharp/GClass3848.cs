using System;
using EFT.HealthSystem;

// Token: 0x02001F95 RID: 8085
public class GClass3848 : GClass3846
{
	// Token: 0x170029AA RID: 10666
	// (get) Token: 0x0600F91D RID: 63773 RVA: 0x002201C8 File Offset: 0x0021E3C8
	public override EHealthFactorType FactorType
	{
		get
		{
			return EHealthFactorType.Hydration;
		}
	}

	// Token: 0x170029AB RID: 10667
	// (get) Token: 0x0600F91E RID: 63774 RVA: 0x002201CB File Offset: 0x0021E3CB
	public override float HealPrice
	{
		get
		{
			return GClass3846.GClass1730_0.HydrationPointPrice;
		}
	}

	// Token: 0x0600F91F RID: 63775 RVA: 0x002201D7 File Offset: 0x0021E3D7
	public override void Store(TreatmentDataClass treatmentData, out float cost)
	{
		treatmentData.Hydration = base.ValueToHeal;
		cost = base.TreatmentCost;
	}

	// Token: 0x0600F920 RID: 63776 RVA: 0x005F30B0 File Offset: 0x005F12B0
	public override float GetValueToHeal()
	{
		ValueStruct hydration = this.HealthControllerClass.Hydration;
		return hydration.Maximum - hydration.Current;
	}

	// Token: 0x0600F921 RID: 63777 RVA: 0x002201ED File Offset: 0x0021E3ED
	public override void Dispose()
	{
		this.HealthControllerClass.HydrationChangedEvent -= this.method_2;
	}

	// Token: 0x0600F922 RID: 63778 RVA: 0x00220206 File Offset: 0x0021E406
	public override void Init()
	{
		this.HealthControllerClass.HydrationChangedEvent += this.method_2;
	}

	// Token: 0x0600F923 RID: 63779 RVA: 0x0022021F File Offset: 0x0021E41F
	public void method_2(float delta)
	{
		base.method_0();
	}
}
