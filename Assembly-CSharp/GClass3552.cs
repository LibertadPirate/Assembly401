using System;
using EFT.InventoryLogic;

// Token: 0x02001B95 RID: 7061
public class GClass3552 : GClass3542
{
	// Token: 0x1700248B RID: 9355
	// (get) Token: 0x0600D670 RID: 54896 RVA: 0x00205F41 File Offset: 0x00204141
	public GClass3552.EZoneEventType ZoneEventType
	{
		get
		{
			return this.EzoneEventType_0;
		}
	}

	// Token: 0x1700248C RID: 9356
	// (get) Token: 0x0600D671 RID: 54897 RVA: 0x00205F49 File Offset: 0x00204149
	public string PlayerProfileID
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x1700248D RID: 9357
	// (get) Token: 0x0600D672 RID: 54898 RVA: 0x00205F51 File Offset: 0x00204151
	public FlareEventType FlareEventType
	{
		get
		{
			return this.FlareEventType_0;
		}
	}

	// Token: 0x1700248E RID: 9358
	// (get) Token: 0x0600D673 RID: 54899 RVA: 0x00205F59 File Offset: 0x00204159
	public string ZoneID
	{
		get
		{
			return this.String_1;
		}
	}

	// Token: 0x0600D674 RID: 54900 RVA: 0x00205F61 File Offset: 0x00204161
	public void Invoke(FlareEventType flareType, GClass3552.EZoneEventType eventType, string playerProfileID, string zoneID)
	{
		this.FlareEventType_0 = flareType;
		this.EzoneEventType_0 = eventType;
		this.String_0 = playerProfileID;
		this.String_1 = zoneID;
		base.Invoke();
	}

	// Token: 0x0600D675 RID: 54901 RVA: 0x00205F86 File Offset: 0x00204186
	public override void Reset()
	{
		this.EzoneEventType_0 = GClass3552.EZoneEventType.None;
	}

	// Token: 0x0400A534 RID: 42292
	[NonSerialized]
	public GClass3552.EZoneEventType EzoneEventType_0;

	// Token: 0x0400A535 RID: 42293
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A536 RID: 42294
	[NonSerialized]
	public FlareEventType FlareEventType_0;

	// Token: 0x0400A537 RID: 42295
	[NonSerialized]
	public string String_1;

	// Token: 0x0200326E RID: 12910
	public enum EZoneEventType
	{
		// Token: 0x04010F15 RID: 69397
		None,
		// Token: 0x04010F16 RID: 69398
		PlayerEnteredZone,
		// Token: 0x04010F17 RID: 69399
		PlayerExitedZone,
		// Token: 0x04010F18 RID: 69400
		FiredPlayerAddedInShotList,
		// Token: 0x04010F19 RID: 69401
		PlayerByPartyAddedInShotList
	}
}
