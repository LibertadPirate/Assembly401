using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B0D RID: 6925
public class GClass3486 : GClass3475<GClass3440>
{
	// Token: 0x0600D271 RID: 53873 RVA: 0x00202E29 File Offset: 0x00201029
	public GClass3486(ushort id, TraderControllerClass controller, GClass3440 deleteMarkerResult) : base(id, controller, deleteMarkerResult)
	{
		this.Int_0 = deleteMarkerResult.X;
		this.Int_1 = deleteMarkerResult.Y;
		this.MapComponent_0 = deleteMarkerResult.Map;
	}

	// Token: 0x0600D272 RID: 53874 RVA: 0x00202E58 File Offset: 0x00201058
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D273 RID: 53875 RVA: 0x00202E65 File Offset: 0x00201065
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1962
		{
			Operation = this,
			MapItemId = this.MapComponent_0.Item.Id,
			X = this.Int_0,
			Y = this.Int_1
		};
	}

	// Token: 0x0600D274 RID: 53876 RVA: 0x0056CC70 File Offset: 0x0056AE70
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3486.DeleteMapMarkerCommand
		{
			Item = this.MapComponent_0.Item.Id,
			X = this.Int_0,
			Y = this.Int_1,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.MapComponent_0.Item.Parent, this.MapComponent_0.Item.OriginalAddress), ownerId)
		};
	}

	// Token: 0x0400A2DC RID: 41692
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A2DD RID: 41693
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400A2DE RID: 41694
	[NonSerialized]
	public MapComponent MapComponent_0;

	// Token: 0x0200320D RID: 12813
	[Serializable]
	public class DeleteMapMarkerCommand : GClass3472
	{
		// Token: 0x04010D99 RID: 69017
		[JsonProperty("Action")]
		public string Action = "DeleteMapMarker";

		// Token: 0x04010D9A RID: 69018
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010D9B RID: 69019
		[JsonProperty("X")]
		public int X;

		// Token: 0x04010D9C RID: 69020
		[JsonProperty("Y")]
		public int Y;
	}
}
