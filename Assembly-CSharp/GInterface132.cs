using System;

// Token: 0x02000D6A RID: 3434
public interface GInterface132
{
	// Token: 0x17000ED8 RID: 3800
	// (get) Token: 0x0600692B RID: 26923
	// (set) Token: 0x0600692C RID: 26924
	float Value { get; set; }

	// Token: 0x0600692D RID: 26925
	string GetStringValue(string postfix = "");

	// Token: 0x0600692E RID: 26926
	string GetFullStringValue(string displayName);
}
