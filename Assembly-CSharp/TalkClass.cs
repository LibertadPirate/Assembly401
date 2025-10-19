using System;
using System.Runtime.CompilerServices;

// Token: 0x02000C7D RID: 3197
public abstract class TalkClass
{
	// Token: 0x17000E12 RID: 3602
	// (get) Token: 0x06006307 RID: 25351 RVA: 0x001B9FF8 File Offset: 0x001B81F8
	// (set) Token: 0x06006308 RID: 25352 RVA: 0x001B9FFF File Offset: 0x001B81FF
	public static DateTime DateTime { get; set; }

	// Token: 0x06006309 RID: 25353 RVA: 0x004166AC File Offset: 0x004148AC
	public static bool IsTalkDetected()
	{
		return (DateTime.UtcNow - TalkClass.DateTime).TotalMilliseconds <= 200.0;
	}

	// Token: 0x0600630A RID: 25354 RVA: 0x001BA007 File Offset: 0x001B8207
	public static void SetTalkDateTime()
	{
		TalkClass.DateTime = DateTime.UtcNow;
	}

	// Token: 0x17000E13 RID: 3603
	// (get) Token: 0x0600630B RID: 25355 RVA: 0x001BA013 File Offset: 0x001B8213
	// (set) Token: 0x0600630C RID: 25356 RVA: 0x001BA01A File Offset: 0x001B821A
	public static bool Blocked { get; set; }

	// Token: 0x0400583C RID: 22588
	[CompilerGenerated]
	[NonSerialized]
	public static DateTime DateTime_0;

	// Token: 0x0400583D RID: 22589
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_0;
}
