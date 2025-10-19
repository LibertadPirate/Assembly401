using System;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x02002182 RID: 8578
public class GClass731 : LoggerClass
{
	// Token: 0x17002C43 RID: 11331
	// (get) Token: 0x06010AD3 RID: 68307 RVA: 0x0022D677 File Offset: 0x0022B877
	public static GClass731 Instance { get; } = new GClass731();

	// Token: 0x06010AD4 RID: 68308 RVA: 0x0022D67E File Offset: 0x0022B87E
	public GClass731() : base("quests", LoggerMode.Add, false)
	{
	}

	// Token: 0x06010AD5 RID: 68309 RVA: 0x0022D68D File Offset: 0x0022B88D
	public void LogCondition(Condition condition, string text)
	{
	}

	// Token: 0x0400CCA7 RID: 52391
	[NonSerialized]
	public const string String_0 = "quests";

	// Token: 0x0400CCA8 RID: 52392
	[CompilerGenerated]
	[NonSerialized]
	public static GClass731 Gclass731_0;
}
