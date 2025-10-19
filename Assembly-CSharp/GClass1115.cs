using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.Data;
using EFT.GlobalEvents;
using UnityEngine;

// Token: 0x02000A6D RID: 2669
public class GClass1115 : GInterface82, IDisposable
{
	// Token: 0x14000102 RID: 258
	// (add) Token: 0x060055D2 RID: 21970 RVA: 0x003DD928 File Offset: 0x003DBB28
	// (remove) Token: 0x060055D3 RID: 21971 RVA: 0x003DD960 File Offset: 0x003DBB60
	public event Action EventReceived
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060055D4 RID: 21972 RVA: 0x001B1722 File Offset: 0x001AF922
	public GClass1115(GInterface81 speaker)
	{
		this.Ginterface81_0 = speaker;
		this.method_0();
	}

	// Token: 0x060055D5 RID: 21973 RVA: 0x003DD998 File Offset: 0x003DBB98
	public void method_0()
	{
		this.Action_1 = (Action)Delegate.Combine(this.Action_1, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3544>(new Action<GClass3544>(this.method_1)));
		this.Action_1 = (Action)Delegate.Combine(this.Action_1, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrReadyToDepartureEvent>(new Action<BtrReadyToDepartureEvent>(this.method_2)));
		this.Action_1 = (Action)Delegate.Combine(this.Action_1, GlobalEventHandlerClass.Instance.SubscribeOnEvent<BtrIncomingToDestinationGlobalEvent>(new Action<BtrIncomingToDestinationGlobalEvent>(this.method_3)));
	}

	// Token: 0x060055D6 RID: 21974 RVA: 0x003DDA2C File Offset: 0x003DBC2C
	public void method_1(GClass3544 goInEvent)
	{
		GClass1175 gclass;
		if (!GClass3670.TryGetData<GClass1175>(out gclass))
		{
			return;
		}
		EBtrDriverPhraseTrigger trigger;
		if (gclass.TryGetGreetingTrigger(goInEvent.PlayerSide, out trigger))
		{
			this.method_5(trigger);
		}
	}

	// Token: 0x060055D7 RID: 21975 RVA: 0x001B1737 File Offset: 0x001AF937
	public void method_2(BtrReadyToDepartureEvent readyToDepartureEvent)
	{
		this.method_5(EBtrDriverPhraseTrigger.ReadyToDepartment);
	}

	// Token: 0x060055D8 RID: 21976 RVA: 0x003DDA5C File Offset: 0x003DBC5C
	public void method_3(BtrIncomingToDestinationGlobalEvent incomingToDestinationEvent)
	{
		string pathID = incomingToDestinationEvent.PathID;
		bool isAnyPassengerInGroupWithAggressor = incomingToDestinationEvent.IsAnyPassengerInGroupWithAggressor;
		bool isAnyEnemyNearBtr = incomingToDestinationEvent.IsAnyEnemyNearBtr;
		EBtrDriverPhraseTrigger trigger;
		if (isAnyPassengerInGroupWithAggressor)
		{
			trigger = EBtrDriverPhraseTrigger.FarewellAngry;
		}
		else if (isAnyEnemyNearBtr)
		{
			trigger = EBtrDriverPhraseTrigger.FarewellEnemyNear;
		}
		else
		{
			trigger = this.method_4(pathID);
		}
		this.method_5(trigger);
	}

	// Token: 0x060055D9 RID: 21977 RVA: 0x003DDA9C File Offset: 0x003DBC9C
	public EBtrDriverPhraseTrigger method_4(string point)
	{
		float value = UnityEngine.Random.value;
		GClass1175 gclass;
		if (!GClass3670.TryGetData<GClass1175>(out gclass))
		{
			return EBtrDriverPhraseTrigger.FarewellCalm;
		}
		EBtrDriverPhraseTrigger result;
		if (!gclass.TryGetNamedStationTrigger(point, out result) || value < 0.5f)
		{
			result = EBtrDriverPhraseTrigger.FarewellCalm;
		}
		return result;
	}

	// Token: 0x060055DA RID: 21978 RVA: 0x003DDAD0 File Offset: 0x003DBCD0
	public void method_5(EBtrDriverPhraseTrigger trigger)
	{
		GClass1175 gclass;
		if (!GClass3670.TryGetData<GClass1175>(out gclass))
		{
			return;
		}
		SoundBankWithSettings bank;
		if (gclass.TryGetBank(trigger, out bank))
		{
			this.Ginterface81_0.Play(bank, false);
		}
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060055DB RID: 21979 RVA: 0x001B1740 File Offset: 0x001AF940
	public void method_6()
	{
		Action action_ = this.Action_1;
		if (action_ != null)
		{
			action_();
		}
		this.Action_1 = null;
	}

	// Token: 0x060055DC RID: 21980 RVA: 0x001B175A File Offset: 0x001AF95A
	public void Dispose()
	{
		this.method_6();
	}

	// Token: 0x04004B9D RID: 19357
	[NonSerialized]
	public GInterface81 Ginterface81_0;

	// Token: 0x04004B9E RID: 19358
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04004B9F RID: 19359
	[NonSerialized]
	public Action Action_1;
}
