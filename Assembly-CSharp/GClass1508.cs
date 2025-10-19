using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using CommonAssets.Scripts.ArtilleryShelling;
using EFT;
using EFT.Communications;
using EFT.GlobalEvents;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using UnityEngine;

// Token: 0x02000E65 RID: 3685
public class GClass1508 : IDisposable
{
	// Token: 0x06007210 RID: 29200 RVA: 0x001C485C File Offset: 0x001C2A5C
	public void Init(ClientShellingControllerClass controller)
	{
		this.ClientShellingControllerClass = controller;
		this.method_0();
		this.AudioClip_0 = (AudioClip)Resources.Load("Audio/item_mobile_phone_vibration_oneshot");
	}

	// Token: 0x06007211 RID: 29201 RVA: 0x001C4880 File Offset: 0x001C2A80
	public void OnUpdate()
	{
		this.method_4();
		this.method_5();
	}

	// Token: 0x06007212 RID: 29202 RVA: 0x001C488E File Offset: 0x001C2A8E
	public void ReceiveShellingNotificationToPlayers(string zoneId, int[] playersToNotify)
	{
		if (playersToNotify.Contains(GamePlayerOwner.MyPlayer.PlayerId))
		{
			this.Queue_0.Enqueue(zoneId);
		}
	}

	// Token: 0x06007213 RID: 29203 RVA: 0x0044E680 File Offset: 0x0044C880
	public void ReceiveChangeAlertPlayerState(int playerId, string zoneId, Vector3 nearestPoint)
	{
		IPlayer player;
		if (!Singleton<GameWorld>.Instance.TryGetAlivePlayerByID(playerId, out player))
		{
			return;
		}
		ArtilleryShellingZone artilleryShellingZone;
		bool flag;
		if (!(flag = this.method_8(zoneId, out artilleryShellingZone)))
		{
			artilleryShellingZone = this.ClientShellingControllerClass.CurrentMapConfiguration.ShellingZones.FirstOrDefault(new Func<ArtilleryShellingZone, bool>(GClass1508.Class1002.class1002_0.method_0));
			flag = !artilleryShellingZone.Equals(null);
		}
		if (!flag || string.IsNullOrEmpty(zoneId))
		{
			this.method_7(playerId);
			return;
		}
		if (player == null)
		{
			return;
		}
		float num = Vector3.Distance(player.Position, nearestPoint);
		foreach (GStruct150 gstruct in artilleryShellingZone.AlarmStages)
		{
			if (num <= gstruct.Value.x)
			{
				Vector2 value = gstruct.Value;
				this.method_6(playerId, value, player, artilleryShellingZone, nearestPoint);
				return;
			}
		}
	}

	// Token: 0x06007214 RID: 29204 RVA: 0x0044E760 File Offset: 0x0044C960
	public void method_0()
	{
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<ShellingNotifyEvent>(new Action<ShellingNotifyEvent>(this.method_2)));
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<ChangePlayerShellingAlertStateEvent>(new Action<ChangePlayerShellingAlertStateEvent>(this.method_3)));
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<NotifyEvent>(new Action<NotifyEvent>(this.method_1)));
	}

	// Token: 0x06007215 RID: 29205 RVA: 0x0044E7F4 File Offset: 0x0044C9F4
	public void method_1(NotifyEvent notifyEvent)
	{
		if (!notifyEvent.ReceiverId.Equals(GamePlayerOwner.MyPlayer.PlayerId))
		{
			return;
		}
		if (notifyEvent.MessageType != NotifyEvent.EMessageType.ArtilleryBusy)
		{
			return;
		}
		NotificationManagerClass.DisplayMessageNotification("ShellingBusy".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x06007216 RID: 29206 RVA: 0x001C48AE File Offset: 0x001C2AAE
	public void method_2(ShellingNotifyEvent notifyEvent)
	{
		this.ReceiveShellingNotificationToPlayers(notifyEvent.ZoneId, notifyEvent.PlayersIDs);
	}

	// Token: 0x06007217 RID: 29207 RVA: 0x001C48C2 File Offset: 0x001C2AC2
	public void method_3(ChangePlayerShellingAlertStateEvent changeStateEvent)
	{
		this.ReceiveChangeAlertPlayerState(changeStateEvent.PlayerId, changeStateEvent.ZoneId, changeStateEvent.NearestPoint);
	}

	// Token: 0x06007218 RID: 29208 RVA: 0x0044E840 File Offset: 0x0044CA40
	public void method_4()
	{
		if (this.Queue_0.Count == 0)
		{
			return;
		}
		this.Float_3 += Time.deltaTime;
		if (this.Float_3 < 1f)
		{
			return;
		}
		string zoneId = this.Queue_0.Dequeue();
		this.method_10(zoneId);
		this.Float_3 = 0f;
	}

	// Token: 0x06007219 RID: 29209 RVA: 0x0044E89C File Offset: 0x0044CA9C
	public void method_5()
	{
		using (Dictionary<int, GClass1509>.Enumerator enumerator = this.Dictionary_0.GetEnumerator())
		{
			IL_138:
			while (enumerator.MoveNext())
			{
				KeyValuePair<int, GClass1509> keyValuePair = enumerator.Current;
				int num;
				GClass1509 gclass;
				keyValuePair.Deconstruct(out num, out gclass);
				GClass1509 gclass2 = gclass;
				if (gclass2.AlarmOn)
				{
					Vector3 position = gclass2.Player.Position;
					position.y = gclass2.NearestShellingPoint.y;
					float num2 = Vector3.Distance(position, gclass2.NearestShellingPoint);
					GStruct150[] alarmStages = gclass2.Zone.AlarmStages;
					float x = alarmStages[alarmStages.Length - 1].Value.x;
					if (num2 <= x)
					{
						int i = 0;
						while (i < alarmStages.Length)
						{
							if (num2 > alarmStages[i].Value.x)
							{
								i++;
							}
							else
							{
								gclass2.AlarmStage.x = alarmStages[i].Value.x;
								gclass2.AlarmStage.y = alarmStages[i].Value.y;
								IL_F8:
								gclass2.ElapsedTime += Time.deltaTime;
								float y = gclass2.AlarmStage.y;
								if (gclass2.ElapsedTime >= y)
								{
									gclass2.ElapsedTime = 0f;
									this.method_9(gclass2.Player);
									goto IL_138;
								}
								goto IL_138;
							}
						}
						goto IL_F8;
					}
				}
			}
		}
	}

	// Token: 0x0600721A RID: 29210 RVA: 0x0044EA1C File Offset: 0x0044CC1C
	public void method_6(int playerId, Vector2 alarmStage, IPlayer player, ArtilleryShellingZone zone, Vector3 nearestPoint)
	{
		if (!this.Dictionary_0.ContainsKey(playerId))
		{
			this.Dictionary_0.Add(playerId, new GClass1509
			{
				Player = player,
				AlarmStage = alarmStage,
				Zone = zone,
				NearestShellingPoint = nearestPoint
			});
		}
		else
		{
			this.Dictionary_0[playerId].AlarmStage.x = alarmStage.x;
			this.Dictionary_0[playerId].AlarmStage.y = alarmStage.y;
			this.Dictionary_0[playerId].NearestShellingPoint = nearestPoint;
		}
		this.Dictionary_0[playerId].AlarmOn = true;
	}

	// Token: 0x0600721B RID: 29211 RVA: 0x0044EAC8 File Offset: 0x0044CCC8
	public void method_7(int playerId)
	{
		GClass1509 gclass;
		if (!this.Dictionary_0.TryGetValue(playerId, out gclass))
		{
			return;
		}
		gclass.AlarmStage.x = 0f;
		gclass.AlarmStage.y = 0f;
		gclass.AlarmOn = false;
		gclass.NearestShellingPoint = Vector3.zero;
	}

	// Token: 0x0600721C RID: 29212 RVA: 0x0044EB18 File Offset: 0x0044CD18
	public bool method_8(string zoneId, out ArtilleryShellingZone foundZone)
	{
		foreach (ArtilleryShellingZone artilleryShellingZone in this.ClientShellingControllerClass.CurrentMapConfiguration.ShellingZones)
		{
			if (artilleryShellingZone.ID == zoneId)
			{
				foundZone = artilleryShellingZone;
				return true;
			}
		}
		foundZone = default(ArtilleryShellingZone);
		return false;
	}

	// Token: 0x0600721D RID: 29213 RVA: 0x0044EB6C File Offset: 0x0044CD6C
	public void method_9(IPlayer player)
	{
		if (GamePlayerOwner.MyPlayer == null || player == null)
		{
			return;
		}
		if (!player.HealthController.IsAlive)
		{
			return;
		}
		bool isYourPlayer = player.IsYourPlayer;
		Vector3 position = player.Position;
		if (!isYourPlayer && !GClass2313.IsInRange(position, 15f))
		{
			return;
		}
		BetterAudio.AudioSourceGroupType sourceGroup = BetterAudio.AudioSourceGroupType.Environment;
		if (isYourPlayer)
		{
			sourceGroup = BetterAudio.AudioSourceGroupType.Nonspatial;
		}
		BetterSource betterSource;
		if (!MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out betterSource, player.Position, this.AudioClip_0, sourceGroup, 15, 0.3f, EOcclusionTest.None, null, !isYourPlayer, true, true, true))
		{
			return;
		}
		if (isYourPlayer)
		{
			betterSource.EnableStereo(true);
			return;
		}
		if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(player, betterSource, false);
		}
	}

	// Token: 0x0600721E RID: 29214 RVA: 0x0044EC14 File Offset: 0x0044CE14
	public void method_10(string zoneId)
	{
		string text = "ShellingWarningMessage/" + zoneId;
		string text2 = text.Localized(null);
		if (text2 == text)
		{
			text2 = "ShellingWarningMessage".Localized(null);
		}
		NotificationManagerClass.DisplayMessageNotification(text2, ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0600721F RID: 29215 RVA: 0x001C48DC File Offset: 0x001C2ADC
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x04006316 RID: 25366
	[NonSerialized]
	public const string String_0 = "Audio/item_mobile_phone_vibration_oneshot";

	// Token: 0x04006317 RID: 25367
	[NonSerialized]
	public const int Int_0 = 15;

	// Token: 0x04006318 RID: 25368
	[NonSerialized]
	public const float Float_0 = 0.3f;

	// Token: 0x04006319 RID: 25369
	[NonSerialized]
	public const string String_1 = "ShellingWarningMessage";

	// Token: 0x0400631A RID: 25370
	[NonSerialized]
	public const string String_2 = "ShellingBusy";

	// Token: 0x0400631B RID: 25371
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x0400631C RID: 25372
	[NonSerialized]
	public AudioClip AudioClip_0;

	// Token: 0x0400631D RID: 25373
	[NonSerialized]
	public ClientShellingControllerClass ClientShellingControllerClass;

	// Token: 0x0400631E RID: 25374
	[NonSerialized]
	public Dictionary<int, GClass1509> Dictionary_0 = new Dictionary<int, GClass1509>();

	// Token: 0x0400631F RID: 25375
	[NonSerialized]
	public float Float_2;

	// Token: 0x04006320 RID: 25376
	[NonSerialized]
	public float Float_3;

	// Token: 0x04006321 RID: 25377
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04006322 RID: 25378
	[NonSerialized]
	public Queue<string> Queue_0 = new Queue<string>();

	// Token: 0x0200282A RID: 10282
	[CompilerGenerated]
	[Serializable]
	public class Class1002
	{
		// Token: 0x06011F2B RID: 73515 RVA: 0x0023B163 File Offset: 0x00239363
		public bool method_0(ArtilleryShellingZone x)
		{
			return x.UseInCalledShelling;
		}

		// Token: 0x0400E763 RID: 59235
		public static readonly GClass1508.Class1002 class1002_0 = new GClass1508.Class1002();

		// Token: 0x0400E764 RID: 59236
		public static Func<ArtilleryShellingZone, bool> func_0;
	}
}
