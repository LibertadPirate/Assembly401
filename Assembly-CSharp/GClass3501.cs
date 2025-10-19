using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B2F RID: 6959
public class GClass3501 : GClass3475<GClass3441>
{
	// Token: 0x0600D34B RID: 54091 RVA: 0x00203AAE File Offset: 0x00201CAE
	public GClass3501(ushort id, TraderControllerClass controller, GClass3441 tagResult) : base(id, controller, tagResult)
	{
		this.TagComponent_0 = tagResult.Tag;
		this.String_0 = tagResult.Name;
		this.Int_0 = tagResult.Color;
	}

	// Token: 0x0600D34C RID: 54092 RVA: 0x00203ADD File Offset: 0x00201CDD
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D34D RID: 54093 RVA: 0x00203AEA File Offset: 0x00201CEA
	public override BaseDescriptorClass ToDescriptor()
	{
		return new TagDescriptorClass
		{
			Operation = this,
			ItemId = this.TagComponent_0.Item.Id,
			TagName = this.String_0,
			TagColor = this.Int_0
		};
	}

	// Token: 0x0600D34E RID: 54094 RVA: 0x00203B26 File Offset: 0x00201D26
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3501.TagCommand
		{
			Item = this.TagComponent_0.Item.Id,
			TagName = this.String_0,
			TagColor = this.Int_0
		};
	}

	// Token: 0x0400A347 RID: 41799
	[NonSerialized]
	public TagComponent TagComponent_0;

	// Token: 0x0400A348 RID: 41800
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A349 RID: 41801
	[NonSerialized]
	public int Int_0;

	// Token: 0x02003228 RID: 12840
	[Serializable]
	public class TagCommand : GClass3472
	{
		// Token: 0x04010DF7 RID: 69111
		[JsonProperty("Action")]
		public string Action = "Tag";

		// Token: 0x04010DF8 RID: 69112
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DF9 RID: 69113
		[JsonProperty("TagName")]
		public string TagName;

		// Token: 0x04010DFA RID: 69114
		[JsonProperty("TagColor")]
		public int TagColor;
	}
}
