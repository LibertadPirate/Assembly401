using System;
using System.Collections.Generic;
using System.Linq;
using Audio.AudioCulling;
using Audio.RadioSystem;
using Comfort.Common;
using CommonAssets.Scripts.Audio.RadioSystem;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using UnityEngine;

// Token: 0x02000A64 RID: 2660
public class ClientBroadcastSyncControllerClass : GInterface79, IDisposable
{
	// Token: 0x060055A3 RID: 21923 RVA: 0x003DD184 File Offset: 0x003DB384
	public ClientBroadcastSyncControllerClass()
	{
		GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, instance.SubscribeOnEvent<BroadcastItemChangedEvent>(new Action<BroadcastItemChangedEvent>(this.method_0)));
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, instance.SubscribeOnEvent<RadioStationsSyncEvent>(new Action<RadioStationsSyncEvent>(this.method_1)));
		Transform transform = Singleton<AudioListenerConsistencyManager>.Instance.transform;
		this.Ginterface93_0 = new GClass1182(transform, 10, 25f);
		this.ClientBroadcastPlayer_0 = LocationScene.GetAllObjects<ClientBroadcastPlayer>(true).ToArray<ClientBroadcastPlayer>();
		foreach (ClientBroadcastPlayer clientBroadcastPlayer in this.ClientBroadcastPlayer_0)
		{
			this.RegisterBroadcastPlayer(clientBroadcastPlayer);
			this.Ginterface93_0.Register(clientBroadcastPlayer);
			clientBroadcastPlayer.AudibleStateChanged += this.method_2;
		}
	}

	// Token: 0x060055A4 RID: 21924 RVA: 0x003DD280 File Offset: 0x003DB480
	public bool TryGetClipAndBroadcastTime(ERadioStation station, out AudioClip clip, out double broadcastTime)
	{
		clip = null;
		broadcastTime = 0.0;
		double num;
		if (!this.Dictionary_1.TryGetValue(station, out num))
		{
			return false;
		}
		if (AudioSettings.dspTime > num)
		{
			return false;
		}
		if (!this.Dictionary_0.TryGetValue(station, out clip))
		{
			return false;
		}
		broadcastTime = (double)clip.length - (num - AudioSettings.dspTime);
		return true;
	}

	// Token: 0x060055A5 RID: 21925 RVA: 0x003DD2DC File Offset: 0x003DB4DC
	public void method_0(BroadcastItemChangedEvent changedEvent)
	{
		if (!MonoBehaviourSingleton<RadioBroadcastController>.Instantiated)
		{
			return;
		}
		ERadioStation radioStation = changedEvent.RadioStation;
		AudioClip audioClip;
		if (!MonoBehaviourSingleton<RadioBroadcastController>.Instance.TryGetConcreteStationClipByIndex(radioStation, changedEvent.ItemType, changedEvent.ClipIndex, out audioClip))
		{
			return;
		}
		List<GInterface80> list;
		if (this.Dictionary_2.TryGetValue(radioStation, out list))
		{
			foreach (GInterface80 ginterface in list)
			{
				ginterface.SyncBroadcast(audioClip, 0.0, changedEvent.CrossfadeDuration);
			}
		}
		this.Dictionary_0[radioStation] = audioClip;
		this.Dictionary_1[radioStation] = AudioSettings.dspTime + (double)audioClip.length;
	}

	// Token: 0x060055A6 RID: 21926 RVA: 0x003DD39C File Offset: 0x003DB59C
	public void method_1(RadioStationsSyncEvent syncEvent)
	{
		List<BroadcastDataPacket> broadcastData = syncEvent.BroadcastData;
		if (broadcastData == null || broadcastData.Count == 0)
		{
			Debug.LogError("broadcast data failed");
			return;
		}
		if (!(GamePlayerOwner.MyPlayer == null) && !(syncEvent.ProfileID != GamePlayerOwner.MyPlayer.ProfileId))
		{
			foreach (BroadcastDataPacket broadcastDataPacket in broadcastData)
			{
				ERadioStation radioStation = (ERadioStation)broadcastDataPacket.radioStation;
				EBroadcastItemType broadcastItemType = (EBroadcastItemType)broadcastDataPacket.broadcastItemType;
				float currentClipTime = broadcastDataPacket.currentClipTime;
				AudioClip audioClip;
				if (!MonoBehaviourSingleton<RadioBroadcastController>.Instance.TryGetConcreteStationClipByIndex(radioStation, broadcastItemType, broadcastDataPacket.broadcastItemIndex, out audioClip))
				{
					break;
				}
				List<GInterface80> list;
				if (this.Dictionary_2.TryGetValue(radioStation, out list))
				{
					foreach (GInterface80 ginterface in list)
					{
						ginterface.SyncBroadcast(audioClip, (double)currentClipTime, 1f);
					}
				}
				this.Dictionary_0[radioStation] = audioClip;
				this.Dictionary_1[radioStation] = AudioSettings.dspTime + (double)Mathf.Max(0f, audioClip.length - broadcastDataPacket.currentClipTime);
			}
			return;
		}
	}

	// Token: 0x060055A7 RID: 21927 RVA: 0x003DD4FC File Offset: 0x003DB6FC
	public void RegisterBroadcastPlayer(GInterface80 player)
	{
		ERadioStation radioStation = player.RadioStation;
		List<GInterface80> list;
		if (this.Dictionary_2.TryGetValue(radioStation, out list))
		{
			list.Add(player);
		}
		else
		{
			this.Dictionary_2[radioStation] = new List<GInterface80>
			{
				player
			};
		}
		player.Initialize();
		this.method_3(player);
	}

	// Token: 0x060055A8 RID: 21928 RVA: 0x003DD550 File Offset: 0x003DB750
	public void ChangePlayerStation(GInterface80 player, ERadioStation newStation)
	{
		List<GInterface80> list;
		if (this.Dictionary_2.TryGetValue(player.RadioStation, out list))
		{
			list.Remove(player);
		}
		player.ChangeStation(newStation);
		this.RegisterBroadcastPlayer(player);
	}

	// Token: 0x060055A9 RID: 21929 RVA: 0x003DD588 File Offset: 0x003DB788
	public void method_2(EAudibleState state)
	{
		if (state == EAudibleState.Mute)
		{
			return;
		}
		for (int i = 0; i < this.ClientBroadcastPlayer_0.Length; i++)
		{
			ClientBroadcastPlayer clientBroadcastPlayer = this.ClientBroadcastPlayer_0[i];
			if (!(clientBroadcastPlayer == null) && clientBroadcastPlayer.CurrentAudibleState != EAudibleState.Mute)
			{
				this.method_3(clientBroadcastPlayer);
			}
		}
	}

	// Token: 0x060055AA RID: 21930 RVA: 0x003DD5D0 File Offset: 0x003DB7D0
	public void method_3(GInterface80 player)
	{
		AudioClip clip;
		double time;
		if (this.TryGetClipAndBroadcastTime(player.RadioStation, out clip, out time))
		{
			player.SyncBroadcast(clip, time, 1f);
		}
	}

	// Token: 0x060055AB RID: 21931 RVA: 0x003DD5FC File Offset: 0x003DB7FC
	public void Dispose()
	{
		foreach (ClientBroadcastPlayer clientBroadcastPlayer in this.ClientBroadcastPlayer_0)
		{
			if (!(clientBroadcastPlayer == null))
			{
				clientBroadcastPlayer.Stop();
				clientBroadcastPlayer.AudibleStateChanged -= this.method_2;
			}
		}
		GInterface93 ginterface93_ = this.Ginterface93_0;
		if (ginterface93_ != null)
		{
			ginterface93_.Dispose();
		}
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x04004B88 RID: 19336
	[NonSerialized]
	public GInterface93 Ginterface93_0;

	// Token: 0x04004B89 RID: 19337
	[NonSerialized]
	public Dictionary<ERadioStation, AudioClip> Dictionary_0 = new Dictionary<ERadioStation, AudioClip>();

	// Token: 0x04004B8A RID: 19338
	[NonSerialized]
	public Dictionary<ERadioStation, double> Dictionary_1 = new Dictionary<ERadioStation, double>();

	// Token: 0x04004B8B RID: 19339
	[NonSerialized]
	public Dictionary<ERadioStation, List<GInterface80>> Dictionary_2 = new Dictionary<ERadioStation, List<GInterface80>>();

	// Token: 0x04004B8C RID: 19340
	[NonSerialized]
	public ClientBroadcastPlayer[] ClientBroadcastPlayer_0;

	// Token: 0x04004B8D RID: 19341
	[NonSerialized]
	public Action Action_0;
}
