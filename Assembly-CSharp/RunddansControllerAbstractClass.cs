using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x020011FF RID: 4607
public abstract class RunddansControllerAbstractClass : GClass2282, IDisposable
{
	// Token: 0x06009085 RID: 36997 RVA: 0x004AEC88 File Offset: 0x004ACE88
	public RunddansControllerAbstractClass(BackendConfigSettingsClass.GClass1748 settings, LocationSettingsClass.Location location)
	{
		this.Gclass1748_0 = settings;
		this.Location_0 = location;
		RunddansControllerAbstractClass.ToggleEventEnvironment(true);
		this.method_1();
		this.FlameDamageTrigger_0 = LocationScene.GetAllObjects<FlameDamageTrigger>(false).ToArray<FlameDamageTrigger>();
		this.method_2(true);
		this.Random_0 = new Unity.Mathematics.Random((uint)DateTime.Now.Millisecond);
		this.CancellationTokenSource_0 = new CancellationTokenSource();
	}

	// Token: 0x06009086 RID: 36998 RVA: 0x004AECFC File Offset: 0x004ACEFC
	public bool method_0(Player player)
	{
		foreach (FlameDamageTrigger flameDamageTrigger in this.FlameDamageTrigger_0)
		{
			if ((player.Position - flameDamageTrigger.transform.position).sqrMagnitude < this.Gclass1748_0.FireDistanceToHeatSqr)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06009087 RID: 36999 RVA: 0x004AED50 File Offset: 0x004ACF50
	public static void ToggleEventEnvironment(bool isOn)
	{
		foreach (EventEnvironment eventEnvironment in LocationScene.GetAllObjects<EventEnvironment>(false).ToArray<EventEnvironment>())
		{
			if (!(eventEnvironment == null))
			{
				eventEnvironment.gameObject.SetActive(isOn);
			}
		}
		if (!isOn)
		{
			RunddansControllerAbstractClass.smethod_0();
		}
	}

	// Token: 0x06009088 RID: 37000 RVA: 0x004AED98 File Offset: 0x004ACF98
	public static void smethod_0()
	{
		foreach (EventObject eventObject in LocationScene.GetAllObjects<EventObject>(false).ToArray<EventObject>())
		{
			if (!(eventObject == null))
			{
				eventObject.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06009089 RID: 37001 RVA: 0x004AEDD8 File Offset: 0x004ACFD8
	public void method_1()
	{
		foreach (EventObject eventObject in LocationScene.GetAllObjects<EventObject>(false).ToArray<EventObject>())
		{
			if (!(eventObject == null))
			{
				eventObject.Controller = this;
				eventObject.SetState(EventObject.EState.Ready);
				this.Objects.Add(eventObject.id, eventObject);
			}
		}
	}

	// Token: 0x0600908A RID: 37002 RVA: 0x004AEE2C File Offset: 0x004AD02C
	public void method_2(bool flag)
	{
		TransitControllerAbstractClass transitControllerAbstractClass;
		if (!TransitControllerAbstractClass.Exist<TransitControllerAbstractClass>(out transitControllerAbstractClass))
		{
			return;
		}
		foreach (KeyValuePair<int, EventObject> keyValuePair in this.Objects)
		{
			int num;
			EventObject eventObject;
			keyValuePair.Deconstruct(out num, out eventObject);
			EventObject @object = eventObject;
			if (flag)
			{
				TransitControllerAbstractClass transitControllerAbstractClass2 = transitControllerAbstractClass;
				transitControllerAbstractClass2.OnSetTimers = (Action<ICollection<TransitPoint>>)Delegate.Combine(transitControllerAbstractClass2.OnSetTimers, new Action<ICollection<TransitPoint>>(@object.SetTime));
			}
			else
			{
				TransitControllerAbstractClass transitControllerAbstractClass3 = transitControllerAbstractClass;
				transitControllerAbstractClass3.OnSetTimers = (Action<ICollection<TransitPoint>>)Delegate.Remove(transitControllerAbstractClass3.OnSetTimers, new Action<ICollection<TransitPoint>>(@object.SetTime));
			}
		}
	}

	// Token: 0x0600908B RID: 37003 RVA: 0x004AEEDC File Offset: 0x004AD0DC
	public void method_3()
	{
		foreach (KeyValuePair<int, EventObject> keyValuePair in this.Objects)
		{
			int num;
			EventObject eventObject;
			keyValuePair.Deconstruct(out num, out eventObject);
			EventObject eventObject2 = eventObject;
			eventObject2.Handled = true;
			eventObject2.OnStateChanged += this.OnTriggerStateChanged;
		}
	}

	// Token: 0x0600908C RID: 37004 RVA: 0x004AEF50 File Offset: 0x004AD150
	public virtual void OnTriggerStateChanged(EventObject.EState state)
	{
		if (state == EventObject.EState.Broken)
		{
			TransitControllerAbstractClass transitControllerAbstractClass;
			if (!TransitControllerAbstractClass.Exist<TransitControllerAbstractClass>(out transitControllerAbstractClass))
			{
				Debug.LogError("TransitController not found");
				return;
			}
			transitControllerAbstractClass.PauseEventPoints();
		}
	}

	// Token: 0x170015F2 RID: 5618
	// (get) Token: 0x0600908D RID: 37005 RVA: 0x001D8B87 File Offset: 0x001D6D87
	public float InteractionDistanceSqr
	{
		get
		{
			return this.Gclass1748_0.interactionDistance * this.Gclass1748_0.interactionDistance;
		}
	}

	// Token: 0x170015F3 RID: 5619
	// (get) Token: 0x0600908E RID: 37006 RVA: 0x001D8BA0 File Offset: 0x001D6DA0
	public float GetSecToBreak
	{
		get
		{
			return this.Random_0.NextFloat(this.Gclass1748_0.secToBreak.x, this.Gclass1748_0.secToBreak.y);
		}
	}

	// Token: 0x170015F4 RID: 5620
	// (get) Token: 0x0600908F RID: 37007 RVA: 0x001D8BCD File Offset: 0x001D6DCD
	public float GetDurability
	{
		get
		{
			return this.Random_0.NextFloat(this.Gclass1748_0.durability.x, this.Gclass1748_0.durability.y);
		}
	}

	// Token: 0x170015F5 RID: 5621
	// (get) Token: 0x06009090 RID: 37008 RVA: 0x001D8BFA File Offset: 0x001D6DFA
	public float GrenadeDistanceSqr
	{
		get
		{
			return this.Gclass1748_0.grenadeDistanceToBreak * this.Gclass1748_0.grenadeDistanceToBreak;
		}
	}

	// Token: 0x170015F6 RID: 5622
	// (get) Token: 0x06009091 RID: 37009 RVA: 0x001D8C13 File Offset: 0x001D6E13
	public bool GetKnifeCritToBreak
	{
		get
		{
			return this.Random_0.NextFloat(0f, 1f) <= this.Gclass1748_0.knifeCritChanceToBreak;
		}
	}

	// Token: 0x06009092 RID: 37010 RVA: 0x004AEF7C File Offset: 0x004AD17C
	public bool IsValid<T>(Player player, out T transitController, out TransitDataClass info) where T : TransitControllerAbstractClass
	{
		info = null;
		if (!TransitControllerAbstractClass.Exist<T>(out transitController))
		{
			Debug.LogError("TransitController not found");
			return false;
		}
		if (!transitController.summonedTransits.TryGetValue(player.ProfileId, out info))
		{
			Debug.LogError("Player not found in summoned");
			return false;
		}
		return true;
	}

	// Token: 0x06009093 RID: 37011 RVA: 0x004AEFCC File Offset: 0x004AD1CC
	public void method_4(int objectId, EventObject.EState state)
	{
		EventObject eventObject;
		if (!this.Objects.TryGetValue(objectId, out eventObject))
		{
			Debug.LogError(string.Format("EventObject with id {0} not found)", objectId));
			return;
		}
		eventObject.SetState(state);
	}

	// Token: 0x06009094 RID: 37012 RVA: 0x001D8C3A File Offset: 0x001D6E3A
	public override void InteractWithEventObject(Player player, InteractPacketStruct packet)
	{
	}

	// Token: 0x06009095 RID: 37013 RVA: 0x004AF008 File Offset: 0x004AD208
	public override InteractPacketStruct GetInteractPacket(int objectId, EventObject.EInteraction interaction)
	{
		return new InteractPacketStruct
		{
			hasInteraction = true,
			objectId = objectId,
			interaction = interaction
		};
	}

	// Token: 0x06009096 RID: 37014 RVA: 0x004AF038 File Offset: 0x004AD238
	public bool method_5(Player player, out Item item)
	{
		item = null;
		IEnumerable<Item> playerItems = player.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment);
		if (playerItems == null)
		{
			return false;
		}
		item = playerItems.FirstOrDefault(new Func<Item, bool>(this.method_6));
		return item != null;
	}

	// Token: 0x06009097 RID: 37015 RVA: 0x001D8C3C File Offset: 0x001D6E3C
	public bool TryGetAirplaneId(out int id)
	{
		id = 0;
		if (!this.Gclass1748_0.sleighLocations.Contains(this.Location_0.Id))
		{
			return false;
		}
		id = 1;
		return true;
	}

	// Token: 0x06009098 RID: 37016 RVA: 0x001D8C64 File Offset: 0x001D6E64
	public bool IsNonExitLocation()
	{
		string[] nonExitsLocations = this.Gclass1748_0.nonExitsLocations;
		return nonExitsLocations != null && nonExitsLocations.Contains(this.Location_0.Id);
	}

	// Token: 0x06009099 RID: 37017 RVA: 0x004AF078 File Offset: 0x004AD278
	public static bool Exist<T>(out T runddansController) where T : RunddansControllerAbstractClass
	{
		if (Singleton<GameWorld>.Instance != null)
		{
			T t = Singleton<GameWorld>.Instance.RunddansController as T;
			if (t != null)
			{
				runddansController = t;
				return true;
			}
		}
		runddansController = default(T);
		return false;
	}

	// Token: 0x0600909A RID: 37018 RVA: 0x004AF0C0 File Offset: 0x004AD2C0
	public virtual void Dispose()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		this.method_2(false);
		foreach (KeyValuePair<int, EventObject> keyValuePair in this.Objects)
		{
			int num;
			EventObject eventObject;
			keyValuePair.Deconstruct(out num, out eventObject);
			eventObject.SetState(EventObject.EState.Disable);
		}
		this.Objects.Clear();
	}

	// Token: 0x0600909B RID: 37019 RVA: 0x001D8C87 File Offset: 0x001D6E87
	[CompilerGenerated]
	public bool method_6(Item i)
	{
		return this.Gclass1748_0.consumables.Contains(i.StringTemplateId);
	}

	// Token: 0x04007936 RID: 31030
	public readonly Dictionary<int, EventObject> Objects = new Dictionary<int, EventObject>();

	// Token: 0x04007937 RID: 31031
	[NonSerialized]
	public FlameDamageTrigger[] FlameDamageTrigger_0;

	// Token: 0x04007938 RID: 31032
	[NonSerialized]
	public BackendConfigSettingsClass.GClass1748 Gclass1748_0;

	// Token: 0x04007939 RID: 31033
	[NonSerialized]
	public LocationSettingsClass.Location Location_0;

	// Token: 0x0400793A RID: 31034
	[NonSerialized]
	public Unity.Mathematics.Random Random_0;

	// Token: 0x0400793B RID: 31035
	[NonSerialized]
	public const string String_0 = "Buffs_Frostbite";

	// Token: 0x0400793C RID: 31036
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;
}
