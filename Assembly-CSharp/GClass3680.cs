using System;
using EFT.Customization;
using Newtonsoft.Json;

// Token: 0x02001C78 RID: 7288
public class GClass3680 : GClass3672
{
	// Token: 0x17002649 RID: 9801
	// (get) Token: 0x0600DC91 RID: 56465 RVA: 0x00209E76 File Offset: 0x00208076
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.MannequinPose;
		}
	}

	// Token: 0x0400A80F RID: 43023
	[JsonProperty("MannequinPoseName")]
	public string PoseName;
}
