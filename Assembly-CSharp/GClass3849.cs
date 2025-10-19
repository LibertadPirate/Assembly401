using System;
using EFT.HealthSystem;

// Token: 0x02001F96 RID: 8086
public class GClass3849 : GClass3846
{
	// Token: 0x170029AC RID: 10668
	// (get) Token: 0x0600F925 RID: 63781 RVA: 0x0022022F File Offset: 0x0021E42F
	public override EHealthFactorType FactorType
	{
		get
		{
			return EHealthFactorType.Energy;
		}
	}

	// Token: 0x170029AD RID: 10669
	// (get) Token: 0x0600F926 RID: 63782 RVA: 0x00220232 File Offset: 0x0021E432
	public override float HealPrice
	{
		get
		{
			return GClass3846.GClass1730_0.EnergyPointPrice;
		}
	}

	// Token: 0x0600F927 RID: 63783 RVA: 0x0022023E File Offset: 0x0021E43E
	public override void Store(TreatmentDataClass treatmentData, out float cost)
	{
		treatmentData.Energy = base.ValueToHeal;
		cost = base.TreatmentCost;
	}

	// Token: 0x0600F928 RID: 63784 RVA: 0x005F30D8 File Offset: 0x005F12D8
	public override float GetValueToHeal()
	{
		ValueStruct energy = this.HealthControllerClass.Energy;
		return energy.Maximum - energy.Current;
	}

	// Token: 0x0600F929 RID: 63785 RVA: 0x00220254 File Offset: 0x0021E454
	public override void Dispose()
	{
		this.HealthControllerClass.EnergyChangedEvent -= this.method_2;
	}

	// Token: 0x0600F92A RID: 63786 RVA: 0x0022026D File Offset: 0x0021E46D
	public override void Init()
	{
		this.HealthControllerClass.EnergyChangedEvent += this.method_2;
	}

	// Token: 0x0600F92B RID: 63787 RVA: 0x00220286 File Offset: 0x0021E486
	public void method_2(float delta)
	{
		base.method_0();
	}
}
