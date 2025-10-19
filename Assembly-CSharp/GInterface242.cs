using System;
using System.Threading.Tasks;
using EFT;
using EFT.Hideout;

// Token: 0x0200138E RID: 5006
public interface GInterface242
{
	// Token: 0x1700178D RID: 6029
	// (get) Token: 0x0600A00F RID: 40975
	EAreaType AreaType { get; }

	// Token: 0x0600A010 RID: 40976
	void Init(AreaTemplate areaTemplate);

	// Token: 0x0600A011 RID: 40977
	Task<bool> PerformInteraction(ELightStatus status);
}
