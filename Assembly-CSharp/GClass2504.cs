using System;
using Newtonsoft.Json;

// Token: 0x020014CF RID: 5327
public class GClass2504 : NotificationAbstractClass
{
	// Token: 0x17001986 RID: 6534
	// (get) Token: 0x0600AA5E RID: 43614 RVA: 0x001E9593 File Offset: 0x001E7793
	[JsonIgnore]
	public string HeaderLocalized
	{
		get
		{
			return (this.Message + " Name").Localized(null);
		}
	}

	// Token: 0x17001987 RID: 6535
	// (get) Token: 0x0600AA5F RID: 43615 RVA: 0x001E95AB File Offset: 0x001E77AB
	[JsonIgnore]
	public string DescriptionLocalized
	{
		get
		{
			return (this.Message + " Description").Localized(null);
		}
	}

	// Token: 0x17001988 RID: 6536
	// (get) Token: 0x0600AA60 RID: 43616 RVA: 0x001E95C3 File Offset: 0x001E77C3
	public override string Description
	{
		get
		{
			return this.Message;
		}
	}

	// Token: 0x17001989 RID: 6537
	// (get) Token: 0x0600AA61 RID: 43617 RVA: 0x001E95CB File Offset: 0x001E77CB
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04008979 RID: 35193
	[JsonProperty("message")]
	public string Message;

	// Token: 0x0400897A RID: 35194
	[JsonProperty("image")]
	public string ImageUrl;
}
