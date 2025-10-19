using System;
using System.Collections.Generic;
using Diz.DependencyManager;

// Token: 0x02000EC5 RID: 3781
public interface GInterface161
{
	// Token: 0x17001048 RID: 4168
	// (get) Token: 0x0600747B RID: 29819
	BindableStateClass<ELoadState> LoadState { get; }

	// Token: 0x0600747C RID: 29820
	void Load();

	// Token: 0x0600747D RID: 29821
	void Unload();

	// Token: 0x17001049 RID: 4169
	// (get) Token: 0x0600747E RID: 29822
	float Progress { get; }

	// Token: 0x1700104A RID: 4170
	// (get) Token: 0x0600747F RID: 29823
	string Key { get; }

	// Token: 0x1700104B RID: 4171
	// (get) Token: 0x06007480 RID: 29824
	IEnumerable<string> DependencyKeys { get; }
}
