using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x02001260 RID: 4704
public interface GInterface220
{
	// Token: 0x06009528 RID: 38184
	Task<Result<ECaptchaResult>> RequestCaptcha();

	// Token: 0x06009529 RID: 38185
	void RequestCaptcha(object operation, Callback callback);

	// Token: 0x0600952A RID: 38186
	void Activate();

	// Token: 0x0600952B RID: 38187
	void Deactivate();
}
