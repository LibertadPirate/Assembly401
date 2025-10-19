using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x0200073B RID: 1851
public interface IBackendInterface<T> : IBackendStatus where T : IBackEndSession
{
	// Token: 0x170009B1 RID: 2481
	// (get) Token: 0x06003D73 RID: 15731
	T Session { get; }

	// Token: 0x06003D74 RID: 15732
	Task<T> CreateClientSession();

	// Token: 0x06003D75 RID: 15733
	Task<ESessionMode> GetSessionMode(ESessionMode sessionMode, bool sessionIsRecreated);

	// Token: 0x06003D76 RID: 15734
	Task<GClass1408> GetTemplates(GClass1408 returnInCaseOfCache);

	// Token: 0x06003D77 RID: 15735
	void RegisterDevice(string email, string activateCode, Callback onFinished);

	// Token: 0x06003D78 RID: 15736
	Task RegenerateToken();

	// Token: 0x06003D79 RID: 15737
	Task ValidateVersion();

	// Token: 0x06003D7A RID: 15738
	Task<Result<GClass903>> Login(string login, string password);

	// Token: 0x06003D7B RID: 15739
	Task<GClass1807> GetMainMenuLocalization(string locale);

	// Token: 0x06003D7C RID: 15740
	Task<Dictionary<string, string>> GetAvailableLanguages();

	// Token: 0x06003D7D RID: 15741
	Task Logout();

	// Token: 0x06003D7E RID: 15742
	Task Destroy();

	// Token: 0x06003D7F RID: 15743
	void EnableDiagnostics(bool webDiagnosticsEnabled);
}
