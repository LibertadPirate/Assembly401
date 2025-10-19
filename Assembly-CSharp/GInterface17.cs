using System;
using JetBrains.Annotations;

// Token: 0x02000524 RID: 1316
public interface GInterface17 : IDisposable
{
	// Token: 0x06002B48 RID: 11080
	bool Exists(string url);

	// Token: 0x06002B49 RID: 11081
	[CanBeNull]
	string Load(string url);

	// Token: 0x06002B4A RID: 11082
	void Save(string url, string data);
}
