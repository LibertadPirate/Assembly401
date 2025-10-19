using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents;
using EFT.Interactive;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AB2 RID: 2738
	[RequireComponent(typeof(BoxCollider))]
	[Serializable]
	public class SpatialAudioPortal : BaseSpatialAudioPortal, IIdentifiable
	{
		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x0600588A RID: 22666 RVA: 0x001B3391 File Offset: 0x001B1591
		public IReadOnlyCollection<string> Ids
		{
			get
			{
				return this._ids;
			}
		}

		// Token: 0x0600588B RID: 22667 RVA: 0x001B3399 File Offset: 0x001B1599
		public override void Subscribe()
		{
			this._unsubscribeOnDestroy = GlobalEventHandlerClass.Instance.SubscribeOnEvent<InteractiveObjectInteractionResultEvent>(new Action<InteractiveObjectInteractionResultEvent>(this.method_7));
			base.Subscribe();
		}

		// Token: 0x0600588C RID: 22668 RVA: 0x003E6F00 File Offset: 0x003E5100
		public override Task Init()
		{
			SpatialAudioPortal.Struct212 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.spatialAudioPortal_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SpatialAudioPortal.Struct212>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600588D RID: 22669 RVA: 0x003E6F44 File Offset: 0x003E5144
		public override void SyncState()
		{
			if (this.portalType == BaseSpatialAudioPortal.PortalType.Opening && Singleton<ClientWorld>.Instantiated)
			{
				WorldInteractiveObject worldInteractiveObject = Singleton<ClientWorld>.Instance.FindDoor(this.DoorID);
				if (worldInteractiveObject != null && base.IsPositionIdentical(worldInteractiveObject.transform.position))
				{
					base.State = ((worldInteractiveObject.DoorState == EDoorState.Open) ? BaseSpatialAudioPortal.PortalState.Open : BaseSpatialAudioPortal.PortalState.Closed);
				}
			}
			WindowBreaker windowBreaker;
			if (this.portalType == BaseSpatialAudioPortal.PortalType.Window && Singleton<GameWorld>.Instance.Windows.TryGetByKey(this.DoorID.GetHashCode(), out windowBreaker))
			{
				if (base.IsPositionIdentical(windowBreaker.transform.position))
				{
					base.State = ((windowBreaker.IsDamaged || windowBreaker.BrakeByDefault) ? BaseSpatialAudioPortal.PortalState.Open : BaseSpatialAudioPortal.PortalState.Closed);
				}
				WindowBreaker.OnWindowHitAction += this.method_8;
			}
			base.SetPortalStatus(this.state, false);
			base.SyncState();
		}

		// Token: 0x0600588E RID: 22670 RVA: 0x003E7018 File Offset: 0x003E5218
		public void method_7(InteractiveObjectInteractionResultEvent resultEvent)
		{
			if (this.portalType != BaseSpatialAudioPortal.PortalType.Opening || !this.DoorID.Equals(resultEvent.ObjectID))
			{
				return;
			}
			if (!resultEvent.Operatable || !base.IsPositionIdentical(resultEvent.Position))
			{
				return;
			}
			if ((this.state == BaseSpatialAudioPortal.PortalState.Closed || this.state == BaseSpatialAudioPortal.PortalState.InProgressClose) && resultEvent.InteractionResult == EDoorState.Open)
			{
				base.SetPortalStatus(BaseSpatialAudioPortal.PortalState.Open, true);
				return;
			}
			if ((this.state != BaseSpatialAudioPortal.PortalState.Closed || this.state != BaseSpatialAudioPortal.PortalState.InProgressClose) && resultEvent.InteractionResult == EDoorState.Shut)
			{
				base.SetPortalStatus(BaseSpatialAudioPortal.PortalState.Closed, true);
			}
		}

		// Token: 0x0600588F RID: 22671 RVA: 0x003E70A0 File Offset: 0x003E52A0
		public void method_8(WindowBreaker breaker, DamageInfoStruct info, WindowBreakingConfig.Crack crack, float damage)
		{
			if (this.portalType != BaseSpatialAudioPortal.PortalType.Window || breaker == null || !this.DoorID.Equals(breaker.Id))
			{
				return;
			}
			if (!base.IsPositionIdentical(breaker.transform.position))
			{
				return;
			}
			if (breaker.IsDamaged)
			{
				base.SetPortalOpen(false);
			}
		}

		// Token: 0x06005890 RID: 22672 RVA: 0x001B33BD File Offset: 0x001B15BD
		public override void Unsubscribe()
		{
			Action unsubscribeOnDestroy = this._unsubscribeOnDestroy;
			if (unsubscribeOnDestroy != null)
			{
				unsubscribeOnDestroy();
			}
			this._unsubscribeOnDestroy = null;
			WindowBreaker.OnWindowHitAction -= this.method_8;
			base.Unsubscribe();
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x001B3401 File Offset: 0x001B1601
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_9()
		{
			return base.Init();
		}

		// Token: 0x04004D72 RID: 19826
		public string DoorID;

		// Token: 0x04004D73 RID: 19827
		private Action _unsubscribeOnDestroy;

		// Token: 0x04004D74 RID: 19828
		private List<string> _ids = new List<string>();
	}
}
