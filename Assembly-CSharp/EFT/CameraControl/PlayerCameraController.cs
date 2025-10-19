using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BSG.CameraEffects;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C8B RID: 7307
	public class PlayerCameraController : MonoBehaviour
	{
		// Token: 0x140003A9 RID: 937
		// (add) Token: 0x0600DD4A RID: 56650 RVA: 0x00587330 File Offset: 0x00585530
		// (remove) Token: 0x0600DD4B RID: 56651 RVA: 0x00587364 File Offset: 0x00585564
		public static event Action<PlayerCameraController, Camera> OnPlayerCameraControllerCreated
		{
			[CompilerGenerated]
			add
			{
				Action<PlayerCameraController, Camera> action = PlayerCameraController.action_0;
				Action<PlayerCameraController, Camera> action2;
				do
				{
					action2 = action;
					Action<PlayerCameraController, Camera> value2 = (Action<PlayerCameraController, Camera>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<PlayerCameraController, Camera>>(ref PlayerCameraController.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<PlayerCameraController, Camera> action = PlayerCameraController.action_0;
				Action<PlayerCameraController, Camera> action2;
				do
				{
					action2 = action;
					Action<PlayerCameraController, Camera> value2 = (Action<PlayerCameraController, Camera>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<PlayerCameraController, Camera>>(ref PlayerCameraController.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003AA RID: 938
		// (add) Token: 0x0600DD4C RID: 56652 RVA: 0x00587398 File Offset: 0x00585598
		// (remove) Token: 0x0600DD4D RID: 56653 RVA: 0x005873CC File Offset: 0x005855CC
		public static event Action OnPlayerCameraControllerDestroyed
		{
			[CompilerGenerated]
			add
			{
				Action action = PlayerCameraController.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref PlayerCameraController.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = PlayerCameraController.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref PlayerCameraController.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002675 RID: 9845
		// (get) Token: 0x0600DD4E RID: 56654 RVA: 0x0020A66F File Offset: 0x0020886F
		public Camera Camera
		{
			get
			{
				return CameraClass.Instance.Camera;
			}
		}

		// Token: 0x17002676 RID: 9846
		// (get) Token: 0x0600DD4F RID: 56655 RVA: 0x0020A67B File Offset: 0x0020887B
		// (set) Token: 0x0600DD50 RID: 56656 RVA: 0x0020A683 File Offset: 0x00208883
		public Player Player { get; set; }

		// Token: 0x17002677 RID: 9847
		// (get) Token: 0x0600DD51 RID: 56657 RVA: 0x0020A68C File Offset: 0x0020888C
		public CameraClass CameraClass
		{
			get
			{
				return CameraClass.Instance;
			}
		}

		// Token: 0x0600DD52 RID: 56658 RVA: 0x00587400 File Offset: 0x00585600
		public static PlayerCameraController Create(Player player)
		{
			PlayerCameraController playerCameraController = player.gameObject.GetComponent<PlayerCameraController>();
			if (playerCameraController == null)
			{
				playerCameraController = player.gameObject.AddComponent<PlayerCameraController>().method_0(player);
			}
			return playerCameraController;
		}

		// Token: 0x0600DD53 RID: 56659 RVA: 0x00587438 File Offset: 0x00585638
		public static void Destroy(Player player)
		{
			if (player == null)
			{
				return;
			}
			PlayerCameraController playerCameraController;
			if (player.gameObject.TryGetComponent<PlayerCameraController>(out playerCameraController))
			{
				UnityEngine.Object.Destroy(playerCameraController);
				Singleton<PlayerCameraController>.Release(playerCameraController);
			}
		}

		// Token: 0x0600DD54 RID: 56660 RVA: 0x0058746C File Offset: 0x0058566C
		public PlayerCameraController method_0(Player player)
		{
			this.Player = player;
			this._playerUpdateQueue = this.Player.UpdateQueue;
			LevelSettings instance = Singleton<LevelSettings>.Instance;
			this.CameraClass.SetCameraFromSettings(instance);
			this.CameraClass.SetPlayer(player);
			if (this.Player.PointOfView == EPointOfView.FirstPerson)
			{
				this.InitiateOperation<FirstPersonCameraOperationClass>();
			}
			else if (this.Player.PointOfView == EPointOfView.FreeCamera)
			{
				this.InitiateOperation<GClass3690>();
			}
			this.bool_0 = false;
			this.visorEffect_0 = this.CameraClass.VisorEffect;
			this.hysteresisFilter_0 = this.CameraClass.VisorSwitcher;
			this.action_3 = this.Player.NightVisionObserver.Changed.Bind(new Action(this.method_4));
			this.action_4 = this.Player.ThermalVisionObserver.Changed.Bind(new Action(this.method_5));
			this.action_5 = this.Player.FaceShieldObserver.Changed.Bind(new Action(this.method_1));
			this.action_6 = this.Player.FaceCoverObserver.Changed.Bind(new Action(this.method_2));
			this.action_2 = this.Player.PointOfViewChanged.Bind(new Action(this.UpdatePointOfView));
			PlayerCameraController.action_0(this, this.Camera);
			Singleton<PlayerCameraController>.Create(this);
			return this;
		}

		// Token: 0x0600DD55 RID: 56661 RVA: 0x005875D8 File Offset: 0x005857D8
		public void method_1()
		{
			FaceShieldComponent component = this.Player.FaceShieldObserver.Component;
			if (this.Player.FaceCoverObserver.Component == null)
			{
				this.method_3(component);
			}
		}

		// Token: 0x0600DD56 RID: 56662 RVA: 0x00587610 File Offset: 0x00585810
		public void method_2()
		{
			FaceShieldComponent component = this.Player.FaceCoverObserver.Component;
			if (this.Player.FaceShieldObserver.Component == null)
			{
				this.method_3(component);
			}
		}

		// Token: 0x0600DD57 RID: 56663 RVA: 0x00587648 File Offset: 0x00585848
		public void method_3(FaceShieldComponent faceShield)
		{
			bool flag = this.bool_0;
			this.bool_0 = true;
			if (faceShield != null)
			{
				RepairableComponent itemComponent = faceShield.Item.GetItemComponent<RepairableComponent>();
				if (itemComponent != null)
				{
					this.visorEffect_0.BreakCompletely(faceShield.HitSeed, Math.Abs(itemComponent.Durability) < 0.001f);
				}
				this.visorEffect_0.SetMask((VisorEffect.EMask)faceShield.Mask);
				this.visorEffect_0.DrawScratches(faceShield.HitSeed, Mathf.Min((int)faceShield.Hits, 20));
			}
			bool isOn = faceShield != null && (faceShield.Togglable == null || faceShield.Togglable.On);
			this.hysteresisFilter_0.Set(isOn, !flag);
		}

		// Token: 0x0600DD58 RID: 56664 RVA: 0x005876F4 File Offset: 0x005858F4
		public void method_4()
		{
			NightVision nightVision = CameraClass.Instance.NightVision;
			if (!nightVision.enabled)
			{
				return;
			}
			NightVisionComponent component = this.Player.NightVisionObserver.Component;
			bool flag = component != null && component.Togglable.On;
			if (component != null)
			{
				ThermalVision thermalVision = CameraClass.Instance.ThermalVision;
				if (thermalVision != null && thermalVision.InProcessSwitching)
				{
					thermalVision.FastForwardSwitch();
					if (thermalVision.On && flag)
					{
						thermalVision.StartSwitch(false);
						thermalVision.FastForwardSwitch();
					}
				}
				nightVision.Intensity = component.Template.Intensity;
				nightVision.MaskSize = component.Template.MaskSize;
				nightVision.NoiseIntensity = component.Template.NoiseIntensity;
				nightVision.NoiseScale = component.Template.NoiseScale;
				nightVision.Color = component.Template.Color;
				nightVision.SetMask(component.Template.Mask);
				nightVision.ApplySettings();
			}
			nightVision.StartSwitch(flag);
		}

		// Token: 0x0600DD59 RID: 56665 RVA: 0x005877EC File Offset: 0x005859EC
		public void method_5()
		{
			ThermalVision thermalVision = CameraClass.Instance.ThermalVision;
			if (!thermalVision.enabled)
			{
				return;
			}
			ThermalVisionComponent component = this.Player.ThermalVisionObserver.Component;
			bool flag = component != null && component.Togglable.On;
			if (component != null)
			{
				NightVision nightVision = CameraClass.Instance.NightVision;
				if (nightVision != null && nightVision.InProcessSwitching)
				{
					nightVision.FastForwardSwitch();
					if (nightVision.On && flag)
					{
						nightVision.StartSwitch(false);
						nightVision.FastForwardSwitch();
					}
				}
				thermalVision.ThermalVisionUtilities.CurrentRampPalette = component.Template.RampPalette;
				thermalVision.ThermalVisionUtilities.DepthFade = component.Template.DepthFade;
				ValuesCoefs valuesCoefs = thermalVision.ThermalVisionUtilities.ValuesCoefs;
				valuesCoefs.MainTexColorCoef = component.Template.MainTexColorCoef;
				valuesCoefs.MinimumTemperatureValue = component.Template.MinimumTemperatureValue;
				valuesCoefs.RampShift = component.Template.RampShift;
				thermalVision.IsNoisy = component.Template.IsNoisy;
				thermalVision.ThermalVisionUtilities.NoiseParameters.NoiseIntensity = component.Template.NoiseInstensity;
				thermalVision.IsFpsStuck = component.Template.IsFpsStuck;
				thermalVision.IsGlitch = component.Template.IsGlitch;
				thermalVision.IsMotionBlurred = component.Template.IsMotionBlurred;
				MaskDescription maskDescription = thermalVision.ThermalVisionUtilities.MaskDescription;
				thermalVision.SetMask(component.Template.Mask);
				maskDescription.MaskSize = component.Template.MaskSize;
				thermalVision.IsPixelated = component.Template.IsPixelated;
				thermalVision.PixelationUtilities.BlockCount = (float)component.Template.PixelationBlockCount;
				thermalVision.SetMaterialProperties();
			}
			thermalVision.StartSwitch(flag);
		}

		// Token: 0x0600DD5A RID: 56666 RVA: 0x00587998 File Offset: 0x00585B98
		public void InitiateOperation<TCreateOperation>() where TCreateOperation : GClass3688
		{
			if (this.dictionary_1 == null)
			{
				this.dictionary_1 = this.method_6();
			}
			Type typeFromHandle = typeof(TCreateOperation);
			if (!this.dictionary_0.ContainsKey(typeFromHandle))
			{
				this.dictionary_0[typeFromHandle] = this.dictionary_1[typeFromHandle](this);
			}
			GClass3688 gclass = this.gclass3688_0;
			if (gclass != null)
			{
				gclass.OnExit();
			}
			this.gclass3688_0 = this.dictionary_0[typeFromHandle];
			this.gclass3688_0.OnEnter();
			this.gclass3688_0.ManualLateUpdate(0f);
		}

		// Token: 0x0600DD5B RID: 56667 RVA: 0x00587A30 File Offset: 0x00585C30
		public Dictionary<Type, PlayerCameraController.Delegate12> method_6()
		{
			Dictionary<Type, PlayerCameraController.Delegate12> dictionary = new Dictionary<Type, PlayerCameraController.Delegate12>();
			dictionary.Add(typeof(FirstPersonCameraOperationClass), new PlayerCameraController.Delegate12(PlayerCameraController.Class2641.class2641_0.method_0));
			dictionary.Add(typeof(GClass3690), new PlayerCameraController.Delegate12(PlayerCameraController.Class2641.class2641_0.method_1));
			return dictionary;
		}

		// Token: 0x0600DD5C RID: 56668 RVA: 0x0020A693 File Offset: 0x00208893
		public void UpdatePointOfView()
		{
			GClass3688 gclass = this.gclass3688_0;
			if (gclass == null)
			{
				return;
			}
			gclass.SetPointOfView(this.Player.PointOfView);
		}

		// Token: 0x0600DD5D RID: 56669 RVA: 0x00587AA0 File Offset: 0x00585CA0
		public void LateUpdate()
		{
			GClass3688 gclass = this.gclass3688_0;
			if (gclass != null)
			{
				gclass.ManualLateUpdate(Time.deltaTime);
			}
			if (!GClass2340.InRaid)
			{
				return;
			}
			if (!this.Player.IsInBufferZone && this.Player.BtrState == EPlayerBtrState.Outside)
			{
				if (CameraClass.Instance.SqrDistanceWithZero(this.Player.Transform.position) > 4f)
				{
					CameraClass.Instance.ForceSetPosition(this.Player.CameraPosition.position);
				}
				return;
			}
		}

		// Token: 0x0600DD5E RID: 56670 RVA: 0x0020A6B0 File Offset: 0x002088B0
		public void FixedUpdate()
		{
			if (this._playerUpdateQueue == EUpdateQueue.FixedUpdate)
			{
				GClass3688 gclass = this.gclass3688_0;
				if (gclass == null)
				{
					return;
				}
				gclass.ManualFixedUpdate(Time.deltaTime);
			}
		}

		// Token: 0x0600DD5F RID: 56671 RVA: 0x00587B24 File Offset: 0x00585D24
		public void Update()
		{
			if (this._playerUpdateQueue == EUpdateQueue.Update)
			{
				GClass3688 gclass = this.gclass3688_0;
				if (gclass != null)
				{
					gclass.ManualFixedUpdate(Time.deltaTime);
				}
			}
			if (this.visorEffect_0 != null)
			{
				this.visorEffect_0.StepFrequency = this.Player.ProceduralWeaponAnimation.VisorStepFrequency;
				Vector2 vector = new Vector2(this.Player.MovementContext.Velocity.x, this.Player.MovementContext.Velocity.z);
				this.visorEffect_0.Velocity = vector.magnitude;
			}
		}

		// Token: 0x0600DD60 RID: 56672 RVA: 0x00587BBC File Offset: 0x00585DBC
		public void OnDestroy()
		{
			this.action_2();
			this.action_3();
			this.action_4();
			this.action_5();
			this.action_6();
			this.hysteresisFilter_0.Deinit();
			if (Singleton<AudioListenerConsistencyManager>.Instantiated)
			{
				Singleton<AudioListenerConsistencyManager>.Instance.Reset();
			}
			if (Singleton<PlayerCameraController>.Instantiated)
			{
				Singleton<PlayerCameraController>.Release(Singleton<PlayerCameraController>.Instance);
			}
			Action action = PlayerCameraController.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400A89C RID: 43164
		[SerializeField]
		private EUpdateQueue _playerUpdateQueue;

		// Token: 0x0400A89D RID: 43165
		[CompilerGenerated]
		private static Action<PlayerCameraController, Camera> action_0;

		// Token: 0x0400A89E RID: 43166
		[CompilerGenerated]
		private static Action action_1;

		// Token: 0x0400A89F RID: 43167
		[CompilerGenerated]
		private Player player_0;

		// Token: 0x0400A8A0 RID: 43168
		private GClass3688 gclass3688_0;

		// Token: 0x0400A8A1 RID: 43169
		private readonly Dictionary<Type, GClass3688> dictionary_0 = new Dictionary<Type, GClass3688>();

		// Token: 0x0400A8A2 RID: 43170
		private Dictionary<Type, PlayerCameraController.Delegate12> dictionary_1;

		// Token: 0x0400A8A3 RID: 43171
		private VisorEffect visorEffect_0;

		// Token: 0x0400A8A4 RID: 43172
		private Action action_2;

		// Token: 0x0400A8A5 RID: 43173
		private bool bool_0;

		// Token: 0x0400A8A6 RID: 43174
		private Action action_3;

		// Token: 0x0400A8A7 RID: 43175
		private Action action_4;

		// Token: 0x0400A8A8 RID: 43176
		private Action action_5;

		// Token: 0x0400A8A9 RID: 43177
		private Action action_6;

		// Token: 0x0400A8AA RID: 43178
		private HysteresisFilter hysteresisFilter_0;

		// Token: 0x0200331F RID: 13087
		// (Invoke) Token: 0x06014723 RID: 83747
		public delegate GClass3688 Delegate12(PlayerCameraController playerCameraController);

		// Token: 0x02003320 RID: 13088
		[CompilerGenerated]
		[Serializable]
		public class Class2641
		{
			// Token: 0x06014728 RID: 83752 RVA: 0x002561EE File Offset: 0x002543EE
			public GClass3688 method_0(PlayerCameraController playerCamera)
			{
				return new FirstPersonCameraOperationClass(playerCamera);
			}

			// Token: 0x06014729 RID: 83753 RVA: 0x002561F6 File Offset: 0x002543F6
			public GClass3688 method_1(PlayerCameraController playerCamera)
			{
				return new GClass3690(playerCamera);
			}

			// Token: 0x04011191 RID: 70033
			public static readonly PlayerCameraController.Class2641 class2641_0 = new PlayerCameraController.Class2641();

			// Token: 0x04011192 RID: 70034
			public static PlayerCameraController.Delegate12 delegate12_0;

			// Token: 0x04011193 RID: 70035
			public static PlayerCameraController.Delegate12 delegate12_1;
		}
	}
}
