using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020011FD RID: 4605
public class LocalGameRunddansControllerClass : RunddansControllerClass
{
	// Token: 0x0600907C RID: 36988 RVA: 0x001D8B18 File Offset: 0x001D6D18
	public LocalGameRunddansControllerClass(BackendConfigSettingsClass.GClass1748 settings, LocationSettingsClass.Location location) : base(settings, location)
	{
		base.method_3();
		this.method_15(settings.ApplyFrozenEveryMS, this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x0600907D RID: 36989 RVA: 0x004AEA4C File Offset: 0x004ACC4C
	public Task method_15(int delay, CancellationToken token)
	{
		LocalGameRunddansControllerClass.Struct344 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.LocalGameRunddansControllerClass = this;
		@struct.delay = delay;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalGameRunddansControllerClass.Struct344>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600907E RID: 36990 RVA: 0x004AEAA0 File Offset: 0x004ACCA0
	public override void OnTriggerStateChanged(EventObject.EState state)
	{
		base.OnTriggerStateChanged(state);
		LocalGameTransitControllerClass localGameTransitControllerClass;
		if (!TransitControllerAbstractClass.Exist<LocalGameTransitControllerClass>(out localGameTransitControllerClass))
		{
			Debug.LogError("TransitController not found");
			return;
		}
		localGameTransitControllerClass.UpdateTimers();
	}

	// Token: 0x0600907F RID: 36991 RVA: 0x004AEAD0 File Offset: 0x004ACCD0
	public override void InteractWithEventObject(Player player, InteractPacketStruct packet)
	{
		LocalGameTransitControllerClass localGameTransitControllerClass;
		TransitDataClass transitDataClass;
		if (!base.IsValid<LocalGameTransitControllerClass>(player, out localGameTransitControllerClass, out transitDataClass) || !transitDataClass.events)
		{
			return;
		}
		EventObject eventObject;
		if (!this.Objects.TryGetValue(packet.objectId, out eventObject))
		{
			Debug.LogError(string.Format("EventObject with id {0} not found)", packet.objectId));
			return;
		}
		EventObject.EInteraction interaction = packet.interaction;
		if (interaction != EventObject.EInteraction.Run)
		{
			if (interaction != EventObject.EInteraction.Repair)
			{
				return;
			}
		}
		else
		{
			Item item;
			if (!base.method_5(player, out item))
			{
				base.method_13();
				return;
			}
			if (!base.method_10(item))
			{
				Debug.LogError("Remove consumable error");
				return;
			}
		}
		base.method_4(packet.objectId, EventObject.EState.Running);
		localGameTransitControllerClass.EnablePoints(false);
		localGameTransitControllerClass.UpdateTimers();
	}
}
