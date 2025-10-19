using System;
using EFT;

// Token: 0x02000F5B RID: 3931
public struct GStruct161
{
	// Token: 0x06007B01 RID: 31489 RVA: 0x001CA5B9 File Offset: 0x001C87B9
	public override string ToString()
	{
		return string.Format("DisconnectionCode: {0}, AdditionalInfo: {1}, OriginalTechnicalMessage: {2}", this.DisconnectionCode, this.AdditionalInfo, this.OriginalTechnicalMessage);
	}

	// Token: 0x04006780 RID: 26496
	public EDisconnectionCode DisconnectionCode;

	// Token: 0x04006781 RID: 26497
	public string AdditionalInfo;

	// Token: 0x04006782 RID: 26498
	public string OriginalTechnicalMessage;
}
