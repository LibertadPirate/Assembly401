using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;

// Token: 0x02001BB6 RID: 7094
public class GClass3573 : GClass3542
{
	// Token: 0x170024BE RID: 9406
	// (get) Token: 0x0600D72F RID: 55087 RVA: 0x002068BD File Offset: 0x00204ABD
	// (set) Token: 0x0600D730 RID: 55088 RVA: 0x002068C5 File Offset: 0x00204AC5
	public ISpatialAudioRoom Room { get; set; }

	// Token: 0x170024BF RID: 9407
	// (get) Token: 0x0600D731 RID: 55089 RVA: 0x002068CE File Offset: 0x00204ACE
	// (set) Token: 0x0600D732 RID: 55090 RVA: 0x002068D6 File Offset: 0x00204AD6
	public int CurrentRoomID { get; set; } = -1;

	// Token: 0x170024C0 RID: 9408
	// (get) Token: 0x0600D733 RID: 55091 RVA: 0x002068DF File Offset: 0x00204ADF
	// (set) Token: 0x0600D734 RID: 55092 RVA: 0x002068E7 File Offset: 0x00204AE7
	public EAudioRoomTypeMask CurrentRoomType { get; set; } = EAudioRoomTypeMask.Outdoor;

	// Token: 0x170024C1 RID: 9409
	// (get) Token: 0x0600D735 RID: 55093 RVA: 0x002068F0 File Offset: 0x00204AF0
	// (set) Token: 0x0600D736 RID: 55094 RVA: 0x002068F8 File Offset: 0x00204AF8
	public int CurrentOutdoorRoomID { get; set; } = -1;

	// Token: 0x170024C2 RID: 9410
	// (get) Token: 0x0600D737 RID: 55095 RVA: 0x00206901 File Offset: 0x00204B01
	// (set) Token: 0x0600D738 RID: 55096 RVA: 0x00206909 File Offset: 0x00204B09
	public EPlayerRoomInteractionState InteractionState { get; set; }

	// Token: 0x0600D739 RID: 55097 RVA: 0x00206912 File Offset: 0x00204B12
	public void Invoke(ISpatialAudioRoom room, int roomID, EAudioRoomTypeMask roomTypeMask, int currentOutdoorRoomID, EPlayerRoomInteractionState roomInteractionState)
	{
		this.Room = room;
		this.CurrentOutdoorRoomID = currentOutdoorRoomID;
		this.CurrentRoomID = roomID;
		this.CurrentRoomType = roomTypeMask;
		this.InteractionState = roomInteractionState;
		base.Invoke();
	}

	// Token: 0x0600D73A RID: 55098 RVA: 0x0020693F File Offset: 0x00204B3F
	public override void Reset()
	{
		this.Room = null;
		this.CurrentOutdoorRoomID = -1;
		this.CurrentRoomID = -1;
		this.CurrentRoomType = EAudioRoomTypeMask.None;
		this.InteractionState = EPlayerRoomInteractionState.Enter;
	}

	// Token: 0x0400A578 RID: 42360
	[CompilerGenerated]
	[NonSerialized]
	public ISpatialAudioRoom IspatialAudioRoom_0;

	// Token: 0x0400A579 RID: 42361
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A57A RID: 42362
	[CompilerGenerated]
	[NonSerialized]
	public EAudioRoomTypeMask EaudioRoomTypeMask_0;

	// Token: 0x0400A57B RID: 42363
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400A57C RID: 42364
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerRoomInteractionState EplayerRoomInteractionState_0;
}
