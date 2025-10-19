using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Cutscene;
using EFT;
using EFT.CameraControl;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

// Token: 0x020009FE RID: 2558
public class GClass1048
{
	// Token: 0x06005352 RID: 21330 RVA: 0x001AF9D7 File Offset: 0x001ADBD7
	public GClass1048()
	{
		GameWorld.OnDispose -= this.method_0;
		GameWorld.OnDispose += this.method_0;
	}

	// Token: 0x17000C17 RID: 3095
	// (get) Token: 0x06005353 RID: 21331 RVA: 0x001AFA0C File Offset: 0x001ADC0C
	public static GClass1048 Instance
	{
		get
		{
			if (GClass1048.Gclass1048_0 == null)
			{
				GClass1048.smethod_0();
			}
			return GClass1048.Gclass1048_0;
		}
	}

	// Token: 0x06005354 RID: 21332 RVA: 0x003D7F84 File Offset: 0x003D6184
	public static void smethod_0()
	{
		GClass1048.Gclass1048_0 = new GClass1048();
		PlayerCameraController.OnPlayerCameraControllerCreated += GClass1048.Gclass1048_0.method_1;
		GameObject gameObject = new GameObject("PlayerCutscenesDirector");
		GClass1048.Gclass1048_0.PlayableDirector_0 = gameObject.AddComponent<PlayableDirector>();
		GClass1048.Gclass1048_0.PlayableDirector_0.playOnAwake = false;
		GClass1048.Gclass1048_0.PlayableDirector_0.stopped += GClass1048.Gclass1048_0.method_4;
	}

	// Token: 0x06005355 RID: 21333 RVA: 0x001AFA1F File Offset: 0x001ADC1F
	public void method_0()
	{
		GClass1048.Gclass1048_0 = null;
		if (this.CancellationTokenSource_0 != null)
		{
			this.CancellationTokenSource_0.Cancel();
		}
		GameWorld.OnDispose -= this.method_0;
		PlayerCameraController.OnPlayerCameraControllerCreated -= this.method_1;
	}

	// Token: 0x06005356 RID: 21334 RVA: 0x001AFA5C File Offset: 0x001ADC5C
	public void method_1(PlayerCameraController playerCameraController, Camera camera)
	{
		PlayerCameraController.OnPlayerCameraControllerCreated -= this.method_1;
		this.PlayerCameraController_0 = playerCameraController;
	}

	// Token: 0x06005357 RID: 21335 RVA: 0x001AFA76 File Offset: 0x001ADC76
	public void AddActiveCutsceneTrigger(BaseCutsceneTrigger trigger)
	{
		trigger.OnPlayerCausesCutscene += this.method_2;
		this.cutscenesTriggers[trigger.CutsceneID] = trigger;
	}

	// Token: 0x06005358 RID: 21336 RVA: 0x001AFA9C File Offset: 0x001ADC9C
	public void method_2(BaseCutsceneTrigger causedTrigger, Player player)
	{
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		this.method_3(causedTrigger, player, this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x06005359 RID: 21337 RVA: 0x001AFAC1 File Offset: 0x001ADCC1
	public bool IsPlaying()
	{
		return !(this.PlayableDirector_0 == null) && this.PlayableDirector_0.state == PlayState.Playing;
	}

	// Token: 0x0600535A RID: 21338 RVA: 0x003D7FFC File Offset: 0x003D61FC
	public Task method_3(BaseCutsceneTrigger causedTrigger, Player player, CancellationToken cToken)
	{
		GClass1048.Struct192 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1048_0 = this;
		@struct.causedTrigger = causedTrigger;
		@struct.player = player;
		@struct.cToken = cToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1048.Struct192>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600535B RID: 21339 RVA: 0x003D8058 File Offset: 0x003D6258
	public void method_4(PlayableDirector director)
	{
		if (this.Player_0 == null)
		{
			return;
		}
		this.PlayerCameraController_0.Camera.transform.SetParent(null);
		SceneManager.MoveGameObjectToScene(this.PlayerCameraController_0.Camera.gameObject, this.Scene_0);
		this.Player_0.HandsController.ControllerGameObject.transform.SetParent(null);
		this.Player_0.MovementContext.ToggleBlockInputPlayerRotation(false);
		GamePlayerOwner.SetIgnoreInput(false);
		Vector2 vector = new Vector2(this.Player_0.CameraContainer.transform.rotation.eulerAngles.y, this.Player_0.CameraContainer.transform.rotation.eulerAngles.x);
		this.Player_0.MovementContext.SetDirectlyLookRotations(vector, vector);
		this.BaseCutsceneTrigger_0.CallEndCutscene();
		if (this.BaseCutsceneTrigger_0.fakePlayerSteps != null)
		{
			this.BaseCutsceneTrigger_0.fakePlayerSteps.ToggleFakeStepsSound(null, false);
		}
		this.BaseCutsceneTrigger_0 = null;
		this.Player_0 = null;
	}

	// Token: 0x0600535C RID: 21340 RVA: 0x003D8174 File Offset: 0x003D6374
	public static CutsceneTriggerStartInfoSO.StartPlayerValues CalculateMyPlayerInfoOnStartCutscene(Player player)
	{
		Vector3 startViewDirection = player.HandsController.WeaponRoot.position + player.HandsController.WeaponRoot.up * -2f;
		return new CutsceneTriggerStartInfoSO.StartPlayerValues
		{
			startPosition = player.MovementContext.TransformPosition,
			startViewDirection = startViewDirection,
			startPlayerPosLevel = player.PoseLevel,
			needToProneAtStart = player.IsInPronePose
		};
	}

	// Token: 0x040049D8 RID: 18904
	[NonSerialized]
	public static GClass1048 Gclass1048_0;

	// Token: 0x040049D9 RID: 18905
	public Dictionary<int, BaseCutsceneTrigger> cutscenesTriggers = new Dictionary<int, BaseCutsceneTrigger>();

	// Token: 0x040049DA RID: 18906
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x040049DB RID: 18907
	[NonSerialized]
	public PlayerCameraController PlayerCameraController_0;

	// Token: 0x040049DC RID: 18908
	[NonSerialized]
	public Player Player_0;

	// Token: 0x040049DD RID: 18909
	[NonSerialized]
	public PlayableDirector PlayableDirector_0;

	// Token: 0x040049DE RID: 18910
	[NonSerialized]
	public BaseCutsceneTrigger BaseCutsceneTrigger_0;

	// Token: 0x040049DF RID: 18911
	[NonSerialized]
	public Scene Scene_0;
}
