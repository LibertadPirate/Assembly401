using System;
using EFT.HealthSystem;

// Token: 0x02001F91 RID: 8081
public interface GInterface492 : IDisposable
{
	// Token: 0x1700299C RID: 10652
	// (get) Token: 0x0600F8F3 RID: 63731
	EHealthFactorType FactorType { get; }

	// Token: 0x1700299D RID: 10653
	// (get) Token: 0x0600F8F4 RID: 63732
	string TreatmentName { get; }

	// Token: 0x1700299E RID: 10654
	// (get) Token: 0x0600F8F5 RID: 63733
	float TreatmentCost { get; }

	// Token: 0x1700299F RID: 10655
	// (get) Token: 0x0600F8F6 RID: 63734
	bool Active { get; }

	// Token: 0x0600F8F7 RID: 63735
	void ApplyTreatment();

	// Token: 0x0600F8F8 RID: 63736
	void Store(TreatmentDataClass treatmentData, out float cost);

	// Token: 0x0600F8F9 RID: 63737
	Action Subscribe(Action handler);

	// Token: 0x0600F8FA RID: 63738
	void Unsubscribe(Action handler);
}
