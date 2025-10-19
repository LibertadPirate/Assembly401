using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Cutscene;
using EFT.Interactive;
using EFT.UI;
using EFT.UI.Screens;
using EFT.Visual;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT
{
	// Token: 0x0200129A RID: 4762
	public class LighthouseKeeperZone : MonoBehaviour
	{
		// Token: 0x0600984A RID: 38986 RVA: 0x004C4398 File Offset: 0x004C2598
		public TraderDialogScreen.BTRDialogClass method_0()
		{
			Player myPlayer = GamePlayerOwner.MyPlayer;
			this.gclass2573_0 = new GClass2573(this._npc, myPlayer.GClass3617_0);
			this.bTRDialogClass = new TraderDialogScreen.BTRDialogClass(myPlayer.Profile, "638f541a29ffd1183d187f57", myPlayer.AbstractQuestControllerClass, myPlayer.InventoryController, this.gclass2573_0, myPlayer.GClass3617_0, null);
			this.bTRDialogClass.DialogController.OnActionFinished += this.method_1;
			return this.bTRDialogClass;
		}

		// Token: 0x0600984B RID: 38987 RVA: 0x001DD0B6 File Offset: 0x001DB2B6
		public void method_1(GClass3629 action)
		{
			if (action.Type != GClass3629.EActionType.QuitAction)
			{
				return;
			}
			this.method_2().HandleExceptions();
		}

		// Token: 0x0600984C RID: 38988 RVA: 0x004C441C File Offset: 0x004C261C
		public Task method_2()
		{
			LighthouseKeeperZone.Struct553 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.lighthouseKeeperZone_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LighthouseKeeperZone.Struct553>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600984D RID: 38989 RVA: 0x004C4460 File Offset: 0x004C2660
		public void Awake()
		{
			this._enterZoneTrigger.OnPlayerCausesCutscene += this.method_5;
			this._enterZoneTrigger.OnCutsceneEnded += this.method_6;
			this._exitZoneTrigger.OnPlayerCausesCutscene += this.method_7;
			this._exitZoneTrigger.OnCutsceneEnded += this.method_8;
			this._bufferGates.OnDoorStateChanged += this.method_11;
			this._lookAt.SetTransformToLookAt(this._transformForFollowPlayerCam);
			this._keeperEntranceDoor.OnDoorStateChanged += this.method_10;
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3545>(new Action<GClass3545>(this.method_12));
			this.action_0 = (Action)Delegate.Combine(this.action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3557>(new Action<GClass3557>(this.method_13)));
			foreach (Renderer renderer in this._rendersOnlyForCutscene)
			{
				renderer.enabled = true;
				renderer.forceRenderingOff = true;
			}
		}

		// Token: 0x0600984E RID: 38990 RVA: 0x001DD0CD File Offset: 0x001DB2CD
		public void Start()
		{
			this._keeperEntranceDoor.Operatable = false;
		}

		// Token: 0x0600984F RID: 38991 RVA: 0x001DD0DB File Offset: 0x001DB2DB
		public void OnDestroy()
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3565>().Invoke(false);
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x06009850 RID: 38992 RVA: 0x001DD105 File Offset: 0x001DB305
		public void method_3(GClass3557 invokedEvent)
		{
			if (invokedEvent.InsideZone && invokedEvent.AfterReconnect && !this.bool_1)
			{
				this._keeperEntranceDoor.Operatable = true;
			}
		}

		// Token: 0x06009851 RID: 38993 RVA: 0x004C459C File Offset: 0x004C279C
		public void method_4(GClass3545 zoneEvent)
		{
			if (this.bool_1)
			{
				return;
			}
			if (this.bool_0)
			{
				this.gclass2573_0.BufferZoneStateChanged(zoneEvent.ZoneState);
			}
			GClass3545.EZoneState zoneState = zoneEvent.ZoneState;
			if (zoneState - GClass3545.EZoneState.KickSoon <= 2)
			{
				this._keeperEntranceDoor.Operatable = false;
				this.bool_1 = true;
			}
		}

		// Token: 0x06009852 RID: 38994 RVA: 0x004C45EC File Offset: 0x004C27EC
		public void method_5(BaseCutsceneTrigger trigger, Player myPlayer)
		{
			foreach (Renderer renderer in this._rendersOnlyForCutscene)
			{
				renderer.forceRenderingOff = false;
			}
			myPlayer.InventoryController.GetTraderServicesDataFromServer("638f541a29ffd1183d187f57");
			this.bool_0 = true;
			GClass2178.Instance.PauseEffects();
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3555>().Invoke(myPlayer, GClass3555.EInteractState.IsEntering);
			this.einteractState_0 = GClass3555.EInteractState.IsEntering;
			this.method_0().ShowScreen(EScreenState.Queued);
			if (!this.bool_1)
			{
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3565>().Invoke(true);
			}
		}

		// Token: 0x06009853 RID: 38995 RVA: 0x004C469C File Offset: 0x004C289C
		public void method_6(Player myPlayer)
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3555>().Invoke(myPlayer, GClass3555.EInteractState.Entered);
			this.einteractState_0 = GClass3555.EInteractState.Entered;
			this._keeperEntranceDoor.ForceCloseLocalDoor(true);
			this._lookAt.SetTransformForRotation(myPlayer.CameraContainer.transform);
			this.method_9(myPlayer).HandleExceptions();
			LoddedSkin loddedSkin;
			if (myPlayer.PlayerBody.BodySkins.TryGetValue(EBodyModelPart.Hands, out loddedSkin))
			{
				loddedSkin.SetShadowCastingMode(ShadowCastingMode.ShadowsOnly);
			}
		}

		// Token: 0x06009854 RID: 38996 RVA: 0x004C470C File Offset: 0x004C290C
		public void method_7(BaseCutsceneTrigger trigger, Player myPlayer)
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3555>().Invoke(myPlayer, GClass3555.EInteractState.IsExiting);
			this.einteractState_0 = GClass3555.EInteractState.IsExiting;
			this._playerCameraCamFovChanger.ReturnFov(1f);
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3565>().Invoke(false);
			this._keeperEntranceDoor.Interact(new InteractionResult(EInteractionType.Open));
			this._lookAt.ToggleWorking(false);
		}

		// Token: 0x06009855 RID: 38997 RVA: 0x004C4770 File Offset: 0x004C2970
		public void method_8(Player myPlayer)
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3555>().Invoke(myPlayer, GClass3555.EInteractState.Exited);
			this.einteractState_0 = GClass3555.EInteractState.Exited;
			this._keeperEntranceDoor.ForceCloseLocalDoor(true);
			GClass2178.Instance.UnpauseEffects();
			LoddedSkin loddedSkin;
			if (myPlayer.PlayerBody.BodySkins.TryGetValue(EBodyModelPart.Hands, out loddedSkin))
			{
				loddedSkin.SetShadowCastingMode(ShadowCastingMode.On);
			}
			this.bool_0 = false;
			foreach (Renderer renderer in this._rendersOnlyForCutscene)
			{
				renderer.forceRenderingOff = true;
			}
		}

		// Token: 0x06009856 RID: 38998 RVA: 0x004C4814 File Offset: 0x004C2A14
		public Task method_9(Player myPlayer)
		{
			LighthouseKeeperZone.Struct552 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.lighthouseKeeperZone_0 = this;
			@struct.myPlayer = myPlayer;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LighthouseKeeperZone.Struct552>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009857 RID: 38999 RVA: 0x001DD12B File Offset: 0x001DB32B
		public void method_10(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
		{
		}

		// Token: 0x06009858 RID: 39000 RVA: 0x001DD12D File Offset: 0x001DB32D
		public void method_11(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
		{
			if (nextState != EDoorState.Shut)
			{
				if (nextState == EDoorState.Open || nextState == EDoorState.Interacting)
				{
					this._keeperEntranceDoor.Operatable = false;
					return;
				}
			}
			else if (!this.bool_1)
			{
				this._keeperEntranceDoor.Operatable = true;
			}
		}

		// Token: 0x0600985A RID: 39002 RVA: 0x001DD16F File Offset: 0x001DB36F
		[CompilerGenerated]
		public void method_12(GClass3545 invokedEvent)
		{
			this.method_4(invokedEvent);
		}

		// Token: 0x0600985B RID: 39003 RVA: 0x001DD178 File Offset: 0x001DB378
		[CompilerGenerated]
		public void method_13(GClass3557 invokedEvent)
		{
			this.method_3(invokedEvent);
		}

		// Token: 0x04007CC1 RID: 31937
		[SerializeField]
		private NPCObject _npc;

		// Token: 0x04007CC2 RID: 31938
		[SerializeField]
		private BaseCutsceneTrigger _enterZoneTrigger;

		// Token: 0x04007CC3 RID: 31939
		[SerializeField]
		private BaseCutsceneTrigger _exitZoneTrigger;

		// Token: 0x04007CC4 RID: 31940
		[SerializeField]
		private BufferGates _bufferGates;

		// Token: 0x04007CC5 RID: 31941
		[SerializeField]
		private Door _keeperEntranceDoor;

		// Token: 0x04007CC6 RID: 31942
		[SerializeField]
		private SmoothLookAt _lookAt;

		// Token: 0x04007CC7 RID: 31943
		[SerializeField]
		private Transform _transformForFollowPlayerCam;

		// Token: 0x04007CC8 RID: 31944
		[SerializeField]
		private float _fovInDialog;

		// Token: 0x04007CC9 RID: 31945
		[SerializeField]
		private PlayerCameraFovChanger _playerCameraCamFovChanger;

		// Token: 0x04007CCA RID: 31946
		[SerializeField]
		private List<Renderer> _rendersOnlyForCutscene = new List<Renderer>();

		// Token: 0x04007CCB RID: 31947
		private Action action_0;

		// Token: 0x04007CCC RID: 31948
		private bool bool_0;

		// Token: 0x04007CCD RID: 31949
		private bool bool_1;

		// Token: 0x04007CCE RID: 31950
		private TraderDialogScreen.BTRDialogClass bTRDialogClass;

		// Token: 0x04007CCF RID: 31951
		private GClass2573 gclass2573_0;

		// Token: 0x04007CD0 RID: 31952
		private GClass3555.EInteractState einteractState_0;
	}
}
