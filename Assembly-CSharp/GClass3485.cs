using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B0C RID: 6924
public class GClass3485 : GClass3475<GClass3438>
{
	// Token: 0x0600D26D RID: 53869 RVA: 0x00202DC9 File Offset: 0x00200FC9
	public GClass3485(ushort id, TraderControllerClass controller, GClass3438 createMapMarkerResult) : base(id, controller, createMapMarkerResult)
	{
		this.MapComponent_0 = createMapMarkerResult.Map;
		this.MapMarker_0 = createMapMarkerResult.Marker;
	}

	// Token: 0x0600D26E RID: 53870 RVA: 0x00202DEC File Offset: 0x00200FEC
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D26F RID: 53871 RVA: 0x00202DF9 File Offset: 0x00200FF9
	public override BaseDescriptorClass ToDescriptor()
	{
		return new CreateMapMarkerDescriptorClass
		{
			Operation = this,
			MapItemId = this.MapComponent_0.Item.Id,
			MapMarker = this.MapMarker_0
		};
	}

	// Token: 0x0600D270 RID: 53872 RVA: 0x0056CC08 File Offset: 0x0056AE08
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3485.CreateMapMarkerCommand
		{
			Item = this.MapComponent_0.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.MapComponent_0.Item.Parent, this.MapComponent_0.Item.OriginalAddress), ownerId),
			MapMarker = this.MapMarker_0
		};
	}

	// Token: 0x0400A2DA RID: 41690
	[NonSerialized]
	public MapComponent MapComponent_0;

	// Token: 0x0400A2DB RID: 41691
	[NonSerialized]
	public MapMarker MapMarker_0;

	// Token: 0x0200320C RID: 12812
	[Serializable]
	public class CreateMapMarkerCommand : GClass3472
	{
		// Token: 0x04010D96 RID: 69014
		[JsonProperty("Action")]
		public string Action = "CreateMapMarker";

		// Token: 0x04010D97 RID: 69015
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010D98 RID: 69016
		[JsonProperty("mapMarker")]
		public MapMarker MapMarker;
	}
}
