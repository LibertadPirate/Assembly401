using System;
using Audio.SpatialSystem;

// Token: 0x02000B3C RID: 2876
public class GClass1185 : IDisposable
{
	// Token: 0x06005B24 RID: 23332 RVA: 0x001B5082 File Offset: 0x001B3282
	public GClass1185()
	{
		this.method_1(MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ListenerCurrentRoom);
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_0));
	}

	// Token: 0x06005B25 RID: 23333 RVA: 0x001B50BD File Offset: 0x001B32BD
	public void method_0(GClass3573 roomChangedEvent)
	{
		this.method_1(roomChangedEvent.Room);
	}

	// Token: 0x06005B26 RID: 23334 RVA: 0x003EFDC4 File Offset: 0x003EDFC4
	public void method_1(ISpatialAudioRoom newRoom)
	{
		ISpatialAudioRoom ispatialAudioRoom_ = this.IspatialAudioRoom_0;
		short? num = (ispatialAudioRoom_ != null) ? new short?(ispatialAudioRoom_.ID) : null;
		int? num2 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
		num = ((newRoom != null) ? new short?(newRoom.ID) : null);
		int? num3 = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
		if (num2.GetValueOrDefault() == num3.GetValueOrDefault() & num2 != null == (num3 != null))
		{
			return;
		}
		this.Bool_0 = (this.IspatialAudioRoom_0 != null && !this.IspatialAudioRoom_0.Type.IsOutdoor());
		if (newRoom != null && !newRoom.Type.IsOutdoor())
		{
			int roomToneClipHash = newRoom.RoomAmbientData.RoomToneClipHash;
			if (roomToneClipHash != -1 && roomToneClipHash != this.Int_1)
			{
				this.method_2();
				newRoom.PlayRoomToneSound();
				this.Int_1 = roomToneClipHash;
				this.IspatialAudioRoom_0 = newRoom;
			}
			return;
		}
		this.method_2();
		this.method_3();
	}

	// Token: 0x06005B27 RID: 23335 RVA: 0x001B50CB File Offset: 0x001B32CB
	public void method_2()
	{
		if (this.Bool_0)
		{
			this.IspatialAudioRoom_0.StopRoomToneSound();
		}
	}

	// Token: 0x06005B28 RID: 23336 RVA: 0x001B50E0 File Offset: 0x001B32E0
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
		this.method_2();
		this.method_3();
	}

	// Token: 0x06005B29 RID: 23337 RVA: 0x001B5106 File Offset: 0x001B3306
	public void method_3()
	{
		this.Bool_0 = false;
		this.Int_1 = -1;
		this.IspatialAudioRoom_0 = null;
	}

	// Token: 0x04005076 RID: 20598
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x04005077 RID: 20599
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005078 RID: 20600
	[NonSerialized]
	public ISpatialAudioRoom IspatialAudioRoom_0;

	// Token: 0x04005079 RID: 20601
	[NonSerialized]
	public int Int_1 = -1;

	// Token: 0x0400507A RID: 20602
	[NonSerialized]
	public Action Action_0;
}
