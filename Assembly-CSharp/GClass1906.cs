using System;
using System.Collections.Generic;
using EFT;
using EFT.Communications;
using EFT.GlobalEvents;
using EFT.Interactive;
using EFT.UI;
using UnityEngine;

// Token: 0x02001017 RID: 4119
public class GClass1906 : TransitInteractionControllerAbstractClass
{
	// Token: 0x06007F9C RID: 32668 RVA: 0x0047549C File Offset: 0x0047369C
	public GClass1906(BackendConfigSettingsClass.TransitSettingsClass settings, LocationSettingsClass.Location.TransitParameters[] parameters) : base(settings, parameters)
	{
		this.method_19();
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitInitEvent>(new Action<TransitInitEvent>(this.method_20));
		this.Action_1 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitUpdateEvent>(new Action<TransitUpdateEvent>(this.Update));
		this.Action_3 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitGroupTimerEvent>(new Action<TransitGroupTimerEvent>(this.method_25));
		this.Action_4 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitGroupSizeEvent>(new Action<TransitGroupSizeEvent>(this.method_24));
		this.Action_2 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitInteractionEvent>(new Action<TransitInteractionEvent>(this.method_22));
		this.Action_5 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<TransitMessagesEvent>(new Action<TransitMessagesEvent>(this.method_26));
	}

	// Token: 0x06007F9D RID: 32669 RVA: 0x00475560 File Offset: 0x00473760
	public void method_19()
	{
		foreach (TransitPoint transitPoint in this.Dictionary_0.Values)
		{
			transitPoint.gameObject.SetActive(false);
		}
	}

	// Token: 0x06007F9E RID: 32670 RVA: 0x001CCFCC File Offset: 0x001CB1CC
	public static bool smethod_2(int playerId, out Player player)
	{
		player = GamePlayerOwner.MyPlayer;
		return playerId == -1 || (player != null && player.PlayerId == playerId);
	}

	// Token: 0x06007F9F RID: 32671 RVA: 0x004755BC File Offset: 0x004737BC
	public void method_20(TransitInitEvent data)
	{
		Player player;
		if (!GClass1906.smethod_2(data.PlayerId, out player))
		{
			return;
		}
		this.summonedTransits[player.ProfileId] = new TransitDataClass(null, (int)data.TransitionCount, null, data.EventPlayer);
		List<TransitPoint> activePoints = this.method_21(data.Points, player.Side);
		base.method_8(activePoints, player, false);
		base.method_2(activePoints, player);
		Debug.LogError(string.Format("[Transit] `{0}` Count:{1}, EventPlayer:{2}", player.ProfileId, data.TransitionCount, data.EventPlayer));
	}

	// Token: 0x06007FA0 RID: 32672 RVA: 0x0047564C File Offset: 0x0047384C
	public void Update(TransitUpdateEvent data)
	{
		Player player;
		if (!GClass1906.smethod_2(data.PlayerId, out player))
		{
			return;
		}
		base.method_8(this.method_21(data.Points, player.Side), player, data.EventOnly);
	}

	// Token: 0x06007FA1 RID: 32673 RVA: 0x00475688 File Offset: 0x00473888
	public List<TransitPoint> method_21(Dictionary<int, LocationSettingsClass.Location.TransitParameters> activePoints, EPlayerSide side)
	{
		List<TransitPoint> list = new List<TransitPoint>();
		foreach (KeyValuePair<int, LocationSettingsClass.Location.TransitParameters> keyValuePair in activePoints)
		{
			int num;
			LocationSettingsClass.Location.TransitParameters transitParameters;
			keyValuePair.Deconstruct(out num, out transitParameters);
			int num2 = num;
			LocationSettingsClass.Location.TransitParameters transitParameters2 = transitParameters;
			TransitPoint transitPoint;
			if (!this.Dictionary_0.TryGetValue(num2, out transitPoint))
			{
				throw new NullReferenceException("TransitPoint not found");
			}
			transitPoint.parameters.activateAfterSec = transitParameters2.activateAfterSec;
			transitPoint.parameters.eventsEnable = transitParameters2.eventsEnable;
			string[] array;
			if (side != EPlayerSide.Savage || !base.method_10(num2, out array))
			{
				if (!base.method_7(transitPoint))
				{
					this.HashSet_0.Add(transitPoint);
				}
				else
				{
					list.Add(transitPoint);
				}
			}
		}
		return list;
	}

	// Token: 0x06007FA2 RID: 32674 RVA: 0x00475760 File Offset: 0x00473960
	public void method_22(TransitInteractionEvent data)
	{
		Player player;
		if (!GClass1906.smethod_2(data.PlayerId, out player))
		{
			return;
		}
		switch (data.Type)
		{
		case TransitInteractionEvent.EType.Show:
			base.method_14(data.PointId, player, base.method_17());
			break;
		case TransitInteractionEvent.EType.Hide:
			base.method_18(player);
			break;
		case TransitInteractionEvent.EType.CheckAccess:
		{
			string keyId;
			if (base.method_11(player, data.PointId, out keyId))
			{
				player.vmethod_3(this, data.PointId, keyId, base.method_17());
			}
			else
			{
				base.method_13();
			}
			break;
		}
		case TransitInteractionEvent.EType.InactivePoint:
			this.InactivePointNotification(player.Id, data.PointId);
			break;
		case TransitInteractionEvent.EType.Confirm:
			base.method_18(player);
			this.DisableExits(player);
			break;
		}
		this.method_23(data.PointId);
	}

	// Token: 0x06007FA3 RID: 32675 RVA: 0x0047581C File Offset: 0x00473A1C
	public void method_23(int pointId)
	{
		TarkovApplication tarkovApplication;
		if (!TarkovApplication.Exist(out tarkovApplication))
		{
			return;
		}
		TransitPoint transitPoint;
		if (!this.Dictionary_0.TryGetValue(pointId, out transitPoint))
		{
			return;
		}
		if (tarkovApplication.transitionStatus.InTransition && tarkovApplication.transitionStatus.Location.Equals(transitPoint.parameters.location))
		{
			return;
		}
		tarkovApplication.transitionStatus = new TransitionStatusStruct(transitPoint.parameters.location, false, tarkovApplication.CurrentRaidSettings.Side, tarkovApplication.CurrentRaidSettings.RaidMode, tarkovApplication.CurrentRaidSettings.SelectedDateTime);
	}

	// Token: 0x06007FA4 RID: 32676 RVA: 0x001CCFF1 File Offset: 0x001CB1F1
	public void method_24(TransitGroupSizeEvent data)
	{
		this.Sizes(data.Sizes);
	}

	// Token: 0x06007FA5 RID: 32677 RVA: 0x004758A8 File Offset: 0x00473AA8
	public override void Sizes(Dictionary<int, byte> sizes)
	{
		foreach (KeyValuePair<int, byte> keyValuePair in sizes)
		{
			int num;
			byte b;
			keyValuePair.Deconstruct(out num, out b);
			int playerId = num;
			byte size = b;
			Player player;
			if (GClass1906.smethod_2(playerId, out player))
			{
				MonoBehaviourSingleton<GameUI>.Instance.LocationTransitGroupSize.Display();
				MonoBehaviourSingleton<GameUI>.Instance.LocationTransitGroupSize.Show((int)size);
			}
		}
	}

	// Token: 0x06007FA6 RID: 32678 RVA: 0x001CCFFF File Offset: 0x001CB1FF
	public void method_25(TransitGroupTimerEvent data)
	{
		this.Timers(data.PointId, data.Timers);
	}

	// Token: 0x06007FA7 RID: 32679 RVA: 0x00475928 File Offset: 0x00473B28
	public override void Timers(int pointId, Dictionary<int, ushort> timers)
	{
		foreach (KeyValuePair<int, ushort> keyValuePair in timers)
		{
			int num;
			ushort num2;
			keyValuePair.Deconstruct(out num, out num2);
			int playerId = num;
			ushort num3 = num2;
			Player player;
			if (GClass1906.smethod_2(playerId, out player))
			{
				base.method_12(pointId);
				MonoBehaviourSingleton<GameUI>.Instance.LocationTransitTimerPanel.Display();
				MonoBehaviourSingleton<GameUI>.Instance.LocationTransitTimerPanel.Show((float)num3, null);
			}
		}
	}

	// Token: 0x06007FA8 RID: 32680 RVA: 0x004759B0 File Offset: 0x00473BB0
	public void method_26(TransitMessagesEvent data)
	{
		foreach (KeyValuePair<int, TransitMessagesEvent.EType> keyValuePair in data.Messages)
		{
			int num;
			TransitMessagesEvent.EType etype;
			keyValuePair.Deconstruct(out num, out etype);
			int playerId = num;
			TransitMessagesEvent.EType etype2 = etype;
			Player player;
			if (GClass1906.smethod_2(playerId, out player))
			{
				NotificationManagerClass.DisplayWarningNotification(etype2.ToString(), ENotificationDurationType.Default);
			}
		}
	}

	// Token: 0x06007FA9 RID: 32681 RVA: 0x00475A28 File Offset: 0x00473C28
	public override void Dispose()
	{
		base.Dispose();
		this.Action_0();
		this.Action_1();
		this.Action_2();
		this.Action_3();
		this.Action_4();
		this.Action_5();
		CompositeDisposableClass compositeDisposableClass = this.CompositeDisposableClass;
		if (compositeDisposableClass == null)
		{
			return;
		}
		compositeDisposableClass.Dispose();
	}

	// Token: 0x04006BE3 RID: 27619
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04006BE4 RID: 27620
	[NonSerialized]
	public Action Action_1;

	// Token: 0x04006BE5 RID: 27621
	[NonSerialized]
	public Action Action_2;

	// Token: 0x04006BE6 RID: 27622
	[NonSerialized]
	public Action Action_3;

	// Token: 0x04006BE7 RID: 27623
	[NonSerialized]
	public Action Action_4;

	// Token: 0x04006BE8 RID: 27624
	[NonSerialized]
	public Action Action_5;
}
