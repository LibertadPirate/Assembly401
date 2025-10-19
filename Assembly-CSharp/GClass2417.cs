using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200139E RID: 5022
public class GClass2417
{
	// Token: 0x1700179A RID: 6042
	// (get) Token: 0x0600A068 RID: 41064 RVA: 0x001E2A46 File Offset: 0x001E0C46
	// (set) Token: 0x0600A069 RID: 41065 RVA: 0x001E2A4E File Offset: 0x001E0C4E
	public int TimerStart { get; set; }

	// Token: 0x1700179B RID: 6043
	// (get) Token: 0x0600A06A RID: 41066 RVA: 0x001E2A57 File Offset: 0x001E0C57
	// (set) Token: 0x0600A06B RID: 41067 RVA: 0x001E2A5F File Offset: 0x001E0C5F
	public int TimeLeftFromStart { get; set; }

	// Token: 0x1700179C RID: 6044
	// (get) Token: 0x0600A06C RID: 41068 RVA: 0x001E2A68 File Offset: 0x001E0C68
	// (set) Token: 0x0600A06D RID: 41069 RVA: 0x001E2A70 File Offset: 0x001E0C70
	public bool IsRunning { get; set; }

	// Token: 0x1700179D RID: 6045
	// (get) Token: 0x0600A06E RID: 41070 RVA: 0x001E2A79 File Offset: 0x001E0C79
	public int TimeLeft
	{
		get
		{
			if (!this.IsRunning)
			{
				return this.TimeLeftFromStart;
			}
			return this.Int32_0;
		}
	}

	// Token: 0x1700179E RID: 6046
	// (get) Token: 0x0600A06F RID: 41071 RVA: 0x001E2A90 File Offset: 0x001E0C90
	public int Int32_0
	{
		get
		{
			return Mathf.Max(this.TimerStart + this.TimeLeftFromStart - EFTDateTimeClass.UtcNowUnixInt, 0);
		}
	}

	// Token: 0x0600A070 RID: 41072 RVA: 0x001E2AAB File Offset: 0x001E0CAB
	public void Pause()
	{
		this.IsRunning = false;
		this.method_0(EFTDateTimeClass.UtcNowUnixInt, this.Int32_0);
	}

	// Token: 0x0600A071 RID: 41073 RVA: 0x001E2AC5 File Offset: 0x001E0CC5
	public void Start(int timeLeft)
	{
		this.IsRunning = true;
		this.method_0(EFTDateTimeClass.UtcNowUnixInt, timeLeft);
	}

	// Token: 0x0600A072 RID: 41074 RVA: 0x001E2ADA File Offset: 0x001E0CDA
	public void method_0(int startTime, int timeLeft)
	{
		this.TimerStart = startTime;
		this.TimeLeftFromStart = timeLeft;
	}

	// Token: 0x040082EE RID: 33518
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040082EF RID: 33519
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x040082F0 RID: 33520
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
