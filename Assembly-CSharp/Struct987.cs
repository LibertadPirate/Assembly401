using System;
using System.Runtime.CompilerServices;
using EFT.BackEnd;

// Token: 0x02001D4B RID: 7499
public struct Struct987
{
	// Token: 0x170027AE RID: 10158
	// (get) Token: 0x0600E59E RID: 58782 RVA: 0x00210BAD File Offset: 0x0020EDAD
	public readonly EDiagnosisSource EDiagnosisSource_0 { get; }

	// Token: 0x170027AF RID: 10159
	// (get) Token: 0x0600E59F RID: 58783 RVA: 0x00210BB5 File Offset: 0x0020EDB5
	public readonly bool Boolean_0 { get; }

	// Token: 0x170027B0 RID: 10160
	// (get) Token: 0x0600E5A0 RID: 58784 RVA: 0x00210BBD File Offset: 0x0020EDBD
	public readonly string String_0 { get; }

	// Token: 0x0600E5A1 RID: 58785 RVA: 0x00210BC5 File Offset: 0x0020EDC5
	public Struct987(EDiagnosisSource source, bool succeed, string description)
	{
		this.EDiagnosisSource_0 = source;
		this.Boolean_0 = succeed;
		this.String_0 = description;
	}

	// Token: 0x0400ADC8 RID: 44488
	[CompilerGenerated]
	[NonSerialized]
	public EDiagnosisSource EdiagnosisSource_0;

	// Token: 0x0400ADC9 RID: 44489
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400ADCA RID: 44490
	[CompilerGenerated]
	[NonSerialized]
	public string String_0_1;
}
