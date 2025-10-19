using System;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using UnityEngine.Audio;

// Token: 0x02000B37 RID: 2871
public class GClass1184 : IDisposable
{
	// Token: 0x06005B18 RID: 23320 RVA: 0x001B4FFC File Offset: 0x001B31FC
	public GClass1184(params IEnvironmentMixerParamsHandler[] paramsHandlers)
	{
		this.IenvironmentMixerParamsHandler_0 = paramsHandlers;
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3573>(new Action<GClass3573>(this.method_0));
		this.method_2();
	}

	// Token: 0x06005B19 RID: 23321 RVA: 0x001B502D File Offset: 0x001B322D
	public void method_0(GClass3573 changedEvent)
	{
		this.method_1(changedEvent.CurrentRoomType);
	}

	// Token: 0x06005B1A RID: 23322 RVA: 0x003EFC48 File Offset: 0x003EDE48
	public void method_1(EAudioRoomTypeMask roomTypeMask)
	{
		if (!this.EaudioRoomTypeMask_0.Is(roomTypeMask) && MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			AudioMixer master = MonoBehaviourSingleton<BetterAudio>.Instance.Master;
			IEnvironmentMixerParamsHandler[] ienvironmentMixerParamsHandler_ = this.IenvironmentMixerParamsHandler_0;
			for (int i = 0; i < ienvironmentMixerParamsHandler_.Length; i++)
			{
				ienvironmentMixerParamsHandler_[i].Apply(master, roomTypeMask);
			}
			this.EaudioRoomTypeMask_0 = roomTypeMask;
			return;
		}
	}

	// Token: 0x06005B1B RID: 23323 RVA: 0x003EFC9C File Offset: 0x003EDE9C
	public void method_2()
	{
		if (SpatialAudioSystem.Initialized)
		{
			ISpatialAudioRoom listenerCurrentRoom = MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ListenerCurrentRoom;
			this.method_1(listenerCurrentRoom.Type);
			this.EaudioRoomTypeMask_0 = listenerCurrentRoom.Type;
		}
	}

	// Token: 0x06005B1C RID: 23324 RVA: 0x003EFCD4 File Offset: 0x003EDED4
	public ~GClass1184()
	{
		this.Dispose();
	}

	// Token: 0x06005B1D RID: 23325 RVA: 0x001B503B File Offset: 0x001B323B
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x04005066 RID: 20582
	[NonSerialized]
	public IEnvironmentMixerParamsHandler[] IenvironmentMixerParamsHandler_0;

	// Token: 0x04005067 RID: 20583
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04005068 RID: 20584
	[NonSerialized]
	public EAudioRoomTypeMask EaudioRoomTypeMask_0;
}
