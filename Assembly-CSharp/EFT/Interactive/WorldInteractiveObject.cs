using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.SpatialSystem;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

namespace EFT.Interactive
{
	// Token: 0x02001CFE RID: 7422
	public class WorldInteractiveObject : InteractableObject, GInterface468, GInterface457
	{
		// Token: 0x140003B3 RID: 947
		// (add) Token: 0x0600E318 RID: 58136 RVA: 0x005A00D4 File Offset: 0x0059E2D4
		// (remove) Token: 0x0600E319 RID: 58137 RVA: 0x005A010C File Offset: 0x0059E30C
		public event GDelegate83 OnDoorStateChanged;

		// Token: 0x0600E31A RID: 58138 RVA: 0x0020F096 File Offset: 0x0020D296
		public int mboitRenderersCount()
		{
			if (this._mboitRenderers != null)
			{
				return this._mboitRenderers.Length;
			}
			return 0;
		}

		// Token: 0x0600E31B RID: 58139 RVA: 0x0020F0AA File Offset: 0x0020D2AA
		public string mboitRendererId(int idx)
		{
			return this._mboitRenderers[idx].id;
		}

		// Token: 0x17002729 RID: 10025
		// (get) Token: 0x0600E31C RID: 58140 RVA: 0x0020F0B9 File Offset: 0x0020D2B9
		// (set) Token: 0x0600E31D RID: 58141 RVA: 0x0020F0C1 File Offset: 0x0020D2C1
		public IPlayer InteractingPlayer { get; set; }

		// Token: 0x1700272A RID: 10026
		// (get) Token: 0x0600E31E RID: 58142 RVA: 0x0020F0CA File Offset: 0x0020D2CA
		public bool ForceLocalInteraction
		{
			get
			{
				return this._forceLocalInteraction;
			}
		}

		// Token: 0x1700272B RID: 10027
		// (get) Token: 0x0600E31F RID: 58143 RVA: 0x0020F0D2 File Offset: 0x0020D2D2
		// (set) Token: 0x0600E320 RID: 58144 RVA: 0x0020F0DA File Offset: 0x0020D2DA
		public string IdEditable
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x1700272C RID: 10028
		// (get) Token: 0x0600E321 RID: 58145 RVA: 0x0020F0E3 File Offset: 0x0020D2E3
		// (set) Token: 0x0600E322 RID: 58146 RVA: 0x0020F103 File Offset: 0x0020D303
		public int NetId
		{
			get
			{
				if (this._netId == 0)
				{
					this._netId = Interlocked.Increment(ref WorldInteractiveObject.NextNetId);
				}
				return this._netId;
			}
			set
			{
				this._netId = value;
			}
		}

		// Token: 0x1700272D RID: 10029
		// (get) Token: 0x0600E323 RID: 58147 RVA: 0x0020F10C File Offset: 0x0020D30C
		// (set) Token: 0x0600E324 RID: 58148 RVA: 0x005A0144 File Offset: 0x0059E344
		public virtual float CurrentAngle
		{
			get
			{
				return this._currentAngle;
			}
			set
			{
				float currentAngle = this._currentAngle;
				this._currentAngleChanged = true;
				this._currentAngle = value;
				if (base.transform.parent != null && !this._keepRotation)
				{
					base.transform.rotation = this.GetDoorRotation(this._currentAngle) * base.transform.parent.rotation;
				}
				if (value != currentAngle && this._shouldUpdateTransformWindowsManager && WindowsManager.InstanceIsActive())
				{
					for (int i = 0; i < this._mboitRenderers.Length; i++)
					{
						WindowsManager.Instance.UpdateInteractableTransform(this._mboitRenderers[i].id, this._mboitRenderers[i].renderer.transform);
					}
				}
			}
		}

		// Token: 0x1700272E RID: 10030
		// (get) Token: 0x0600E325 RID: 58149 RVA: 0x0020F114 File Offset: 0x0020D314
		// (set) Token: 0x0600E326 RID: 58150 RVA: 0x005A01FC File Offset: 0x0059E3FC
		public virtual EDoorState DoorState
		{
			get
			{
				return this._doorState;
			}
			set
			{
				EDoorState doorState = this._doorState;
				this._doorState = value;
				if (this._doorState == EDoorState.Open && Singleton<BotEventHandler>.Instance != null)
				{
					Singleton<BotEventHandler>.Instance.InteractObject(this.Id, base.transform.position);
				}
				if (this._doorState != doorState)
				{
					GDelegate83 onDoorStateChanged = this.OnDoorStateChanged;
					if (onDoorStateChanged != null)
					{
						onDoorStateChanged(this, doorState, this.DoorState);
					}
					this.DoorStateChanged(this._doorState);
				}
			}
		}

		// Token: 0x1700272F RID: 10031
		// (get) Token: 0x0600E327 RID: 58151 RVA: 0x0020F11C File Offset: 0x0020D31C
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002730 RID: 10032
		// (get) Token: 0x0600E328 RID: 58152 RVA: 0x0020F124 File Offset: 0x0020D324
		public virtual float AngleSyncForSync
		{
			get
			{
				return 30f;
			}
		}

		// Token: 0x17002731 RID: 10033
		// (get) Token: 0x0600E329 RID: 58153 RVA: 0x0020F12B File Offset: 0x0020D32B
		public virtual float MaxAllowedAngleDesync
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x17002732 RID: 10034
		// (get) Token: 0x0600E32A RID: 58154 RVA: 0x0020F132 File Offset: 0x0020D332
		public virtual string TypeKey
		{
			get
			{
				return "interactive";
			}
		}

		// Token: 0x17002733 RID: 10035
		// (get) Token: 0x0600E32B RID: 58155 RVA: 0x0020F139 File Offset: 0x0020D339
		public virtual AnimationCurve ProgressCurve
		{
			get
			{
				return EFTHardSettings.Instance.DoorCurve;
			}
		}

		// Token: 0x17002734 RID: 10036
		// (get) Token: 0x0600E32C RID: 58156 RVA: 0x0020F145 File Offset: 0x0020D345
		public virtual float LockDistance
		{
			get
			{
				return 0.8f;
			}
		}

		// Token: 0x17002735 RID: 10037
		// (get) Token: 0x0600E32D RID: 58157 RVA: 0x0020F14C File Offset: 0x0020D34C
		// (set) Token: 0x0600E32E RID: 58158 RVA: 0x0020F154 File Offset: 0x0020D354
		public Collider Collider { get; set; }

		// Token: 0x17002736 RID: 10038
		// (get) Token: 0x0600E32F RID: 58159 RVA: 0x0020F15D File Offset: 0x0020D35D
		// (set) Token: 0x0600E330 RID: 58160 RVA: 0x0020F165 File Offset: 0x0020D365
		public EDoorState FallbackState { get; set; }

		// Token: 0x17002737 RID: 10039
		// (get) Token: 0x0600E331 RID: 58161 RVA: 0x0020F16E File Offset: 0x0020D36E
		// (set) Token: 0x0600E332 RID: 58162 RVA: 0x0020F176 File Offset: 0x0020D376
		public EDoorState InitialDoorState { get; set; }

		// Token: 0x17002738 RID: 10040
		// (get) Token: 0x0600E333 RID: 58163 RVA: 0x0020F17F File Offset: 0x0020D37F
		public Transform Handle
		{
			get
			{
				return this._handle.transform;
			}
		}

		// Token: 0x17002739 RID: 10041
		// (get) Token: 0x0600E334 RID: 58164 RVA: 0x0020F18C File Offset: 0x0020D38C
		public virtual Vector2 OpenSoundVolumeRange
		{
			get
			{
				return new Vector2(0.6f, 0.75f);
			}
		}

		// Token: 0x1700273A RID: 10042
		// (get) Token: 0x0600E335 RID: 58165 RVA: 0x0020F19D File Offset: 0x0020D39D
		public virtual Vector2 ShutSoundVolumeRange
		{
			get
			{
				return new Vector2(0.2f, 0.3f);
			}
		}

		// Token: 0x0600E336 RID: 58166 RVA: 0x0020F1AE File Offset: 0x0020D3AE
		public void Awake()
		{
			this.OnAwake();
		}

		// Token: 0x0600E337 RID: 58167 RVA: 0x005A0270 File Offset: 0x0059E470
		public virtual void OnAwake()
		{
			if (this._handle != null)
			{
				this._handle.OnPlaySound += this.ProcessOcclusion;
			}
			if (this.LockHandle != null)
			{
				this.LockHandle.OnPlaySound += this.ProcessOcclusion;
			}
		}

		// Token: 0x0600E338 RID: 58168 RVA: 0x005A02CC File Offset: 0x0059E4CC
		public virtual void OnEnable()
		{
			if (this.Collider == null)
			{
				this.Collider = base.GetComponentsInChildren<Collider>().FirstOrDefault(new Func<Collider, bool>(WorldInteractiveObject.Class2696.class2696_0.method_0));
			}
			this.Grips = base.GetComponentsInChildren<GripPose>();
			this.CurrentAngle = this.GetAngle(this.DoorState);
			this.InitialDoorState = this.DoorState;
			this._syncState = this.DoorState;
			foreach (GripPose gripPose in this.Grips)
			{
				Transform parent = gripPose.transform.parent;
				gripPose.transform.parent = null;
				gripPose.transform.localScale = Vector3.one;
				gripPose.transform.parent = parent;
			}
			base.GetComponentsInChildren<Renderer>();
			if (this._mboitRenderers != null)
			{
				this._shouldUpdateTransformWindowsManager = true;
				this._rendererToMBOITRenderer = this.method_1(this._mboitRenderers);
			}
		}

		// Token: 0x0600E339 RID: 58169 RVA: 0x005A03C0 File Offset: 0x0059E5C0
		public void Interact(EInteractionType interactionType)
		{
			if (interactionType.HasFlag(EInteractionType.Open) && this.DoorState.HasFlag(EDoorState.Locked))
			{
				this.SetDoorState(EDoorState.Shut, true);
			}
			InteractionResult interactionResult = new InteractionResult(interactionType);
			if (interactionType == EInteractionType.Unlock)
			{
				interactionResult = new KeyInteractionResultClass(null, null, true);
			}
			this.Interact(interactionResult);
		}

		// Token: 0x0600E33A RID: 58170 RVA: 0x0020F1B6 File Offset: 0x0020D3B6
		public virtual void DoorStateChanged(EDoorState newState)
		{
		}

		// Token: 0x0600E33B RID: 58171 RVA: 0x0020F1B8 File Offset: 0x0020D3B8
		public virtual int CalculateInteractionIndex(Vector3 playerPosition)
		{
			return 0;
		}

		// Token: 0x0600E33C RID: 58172 RVA: 0x0020F1BB File Offset: 0x0020D3BB
		public override void OnReturnToPool(AssetPoolObject assetPoolObject)
		{
			base.OnReturnToPool(assetPoolObject);
			this._interaction = new WorldInteractiveObject.InteractionState();
			this._previousInteraction = new WorldInteractiveObject.InteractionState();
		}

		// Token: 0x0600E33D RID: 58173 RVA: 0x005A041C File Offset: 0x0059E61C
		public virtual GripPose GetClosestGrip(Vector3 yourPosition)
		{
			if (this.DoorState == EDoorState.Locked && this.LockHandle != null)
			{
				this.LockHandle.DefPos();
			}
			float num = float.MaxValue;
			GripPose result = null;
			for (int i = 0; i < this.Grips.Length; i++)
			{
				if ((this.Grips[i].DoorState & this.DoorState) != EDoorState.None)
				{
					float num2 = yourPosition.SqrDistance(this.Grips[i].transform.position);
					if (num2 <= num)
					{
						num = num2;
						result = this.Grips[i];
					}
				}
			}
			return result;
		}

		// Token: 0x0600E33E RID: 58174 RVA: 0x005A04AC File Offset: 0x0059E6AC
		public virtual Vector3 GetInteractionPosition(Vector3 yourPosition)
		{
			Vector3 normalized = Vector3.Cross(WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform), WorldInteractiveObject.GetRotationAxis(this.DoorAxis, base.transform)).normalized;
			Vector3 a = (this.LockHandle != null) ? Vector3.Lerp(this.LockHandle.transform.position, base.transform.position, 0.1f) : base.transform.position;
			Vector3 vector = (this.DoorState == EDoorState.Locked || this.DoorState == EDoorState.Shut) ? (a + normalized * this.LockDistance) : (base.transform.rotation * this.interactPosition1 + base.transform.position);
			vector = new Vector3(vector.x, yourPosition.y, vector.z);
			Vector3 lhs = a - vector;
			if (Vector3.Dot(a - yourPosition, normalized) > 0f ^ Vector3.Dot(lhs, normalized) > 0f)
			{
				vector = ((this.DoorState == EDoorState.Locked || this.DoorState == EDoorState.Shut) ? (a - normalized * this.LockDistance) : (base.transform.rotation * this.interactPosition2 + base.transform.position));
				return new Vector3(vector.x, yourPosition.y, vector.z);
			}
			return vector;
		}

		// Token: 0x0600E33F RID: 58175 RVA: 0x005A0624 File Offset: 0x0059E824
		public bool SetMBOITRenderers(MeshRenderer[] renderers)
		{
			if (this._mboitRenderers != null && this._mboitRenderers.Length == renderers.Length)
			{
				bool flag = false;
				int i = 0;
				while (i < renderers.Length)
				{
					if (!(renderers[i] != this._mboitRenderers[i].renderer))
					{
						i++;
					}
					else
					{
						flag = true;
						IL_40:
						if (!flag)
						{
							return false;
						}
						goto IL_45;
					}
				}
				goto IL_40;
			}
			IL_45:
			this._mboitRenderers = new WorldInteractiveObject.MBOITRenderer[renderers.Length];
			for (int j = 0; j < renderers.Length; j++)
			{
				this._mboitRenderers[j] = new WorldInteractiveObject.MBOITRenderer
				{
					id = this.Id + "_" + j.ToString(),
					renderer = renderers[j]
				};
			}
			this._rendererToMBOITRenderer = this.method_1(this._mboitRenderers);
			return true;
		}

		// Token: 0x0600E340 RID: 58176 RVA: 0x005A06D8 File Offset: 0x0059E8D8
		public Dictionary<Renderer, WorldInteractiveObject.MBOITRenderer> method_1(WorldInteractiveObject.MBOITRenderer[] renderers)
		{
			Dictionary<Renderer, WorldInteractiveObject.MBOITRenderer> dictionary = new Dictionary<Renderer, WorldInteractiveObject.MBOITRenderer>();
			for (int i = 0; i < renderers.Length; i++)
			{
				dictionary[renderers[i].renderer] = renderers[i];
			}
			return dictionary;
		}

		// Token: 0x0600E341 RID: 58177 RVA: 0x005A070C File Offset: 0x0059E90C
		public string GetRendererId(Renderer renderer)
		{
			if (this._rendererToMBOITRenderer == null)
			{
				if (this._mboitRenderers == null)
				{
					return string.Empty;
				}
				this._rendererToMBOITRenderer = this.method_1(this._mboitRenderers);
			}
			WorldInteractiveObject.MBOITRenderer mboitrenderer;
			if (this._rendererToMBOITRenderer.TryGetValue(renderer, out mboitrenderer))
			{
				return mboitrenderer.id;
			}
			return string.Empty;
		}

		// Token: 0x0600E342 RID: 58178 RVA: 0x0020F1DA File Offset: 0x0020D3DA
		public void LockForInteraction()
		{
			if (this.DoorState != EDoorState.Interacting)
			{
				this.FallbackState = this.DoorState;
			}
			if (this.DoorState != EDoorState.Interacting)
			{
				this.DoorState = EDoorState.Interacting;
			}
		}

		// Token: 0x0600E343 RID: 58179 RVA: 0x005A0760 File Offset: 0x0059E960
		public virtual void SetInitialSyncState(WorldInteractiveObject.WorldInteractiveDataPacketStruct info)
		{
			if ((info.State & 4) == 0 && (info.State & 2) == 0 && (info.State & 1) == 0)
			{
				return;
			}
			this.DoorState = (EDoorState)(info.State & 231);
			this.CurrentAngle = this.GetAngle(this.DoorState);
		}

		// Token: 0x0600E344 RID: 58180 RVA: 0x005A07B0 File Offset: 0x0059E9B0
		public virtual void SyncInteractState(WorldInteractiveObject.WorldInteractiveDataPacketStruct info)
		{
			EDoorState edoorState = (EDoorState)(info.State & 231);
			bool flag = (info.State & 8) > 0;
			if (this.DoorState != edoorState && edoorState != EDoorState.None && (info.State & 16) == 0)
			{
				if (flag)
				{
					if (this._interaction.ResultState == edoorState)
					{
						this._interaction.IsConfirmed = true;
					}
					if (!this.method_2((float)info.Angle, edoorState))
					{
						this.LockForInteraction();
						bool flag2 = false;
						if ((this._interaction.TimeIsOver && !this._interaction.Break) || this._interaction.Break)
						{
							this.InitializeSmoothOpenInteraction(edoorState, true);
							flag2 = true;
						}
						else if (edoorState != this._interaction.ResultState)
						{
							this._previousInteraction.SetEndData(this._interaction);
							this.InitializeSmoothOpenInteraction(edoorState, true);
						}
						if (flag2)
						{
							base.StartCoroutine(this.SmoothDoorOpenCoroutine(edoorState, false, 1.5f));
						}
						this._interaction.SyncAngle((float)info.Angle);
						return;
					}
					if (this.CanStartInteraction(edoorState, false))
					{
						this.LockForInteraction();
						this.InitializeSmoothOpenInteraction(edoorState, false);
						this._interaction.IsConfirmed = true;
						base.StartCoroutine(this.SmoothDoorOpenCoroutine(edoorState, false, 1.5f));
						return;
					}
				}
				else
				{
					if (this.CanStartInteraction(edoorState, false) || this._interaction.Break || !this.method_2((float)info.Angle, edoorState))
					{
						this._interaction.Break = true;
						this._interaction.ResultState = edoorState;
						this._previousInteraction.SetEndData(edoorState, this.ProgressCurve);
						this.CurrentAngle = this.GetAngle(edoorState);
						this.DoorState = edoorState;
						return;
					}
					if (this._interaction.IsInProgress && this._interaction.ResultState == edoorState)
					{
						this._interaction.IsConfirmed = true;
					}
				}
				return;
			}
		}

		// Token: 0x0600E345 RID: 58181 RVA: 0x005A097C File Offset: 0x0059EB7C
		public bool method_2(float syncAngle, EDoorState state)
		{
			float angle = this.GetAngle(state);
			float num = Mathf.DeltaAngle(this.CurrentAngle, angle);
			if (num == 0f)
			{
				return true;
			}
			float num2 = num - Mathf.DeltaAngle(syncAngle, angle);
			return Mathf.Sign(num2) != Mathf.Sign(num) || Math.Abs(num2) <= this.MaxAllowedAngleDesync;
		}

		// Token: 0x0600E346 RID: 58182 RVA: 0x005A09D4 File Offset: 0x0059EBD4
		public virtual bool CanStartInteraction(EDoorState state, bool logFalse = false)
		{
			return this.DoorState != state && (this._interaction.ResultState != state || this._interaction.Break) && (this._previousInteraction.ResultState != state || this._previousInteraction.EndTime + this._interaction.Duration < Time.time);
		}

		// Token: 0x0600E347 RID: 58183 RVA: 0x005A0A38 File Offset: 0x0059EC38
		public void SetDoorState(EDoorState state, bool force = false)
		{
			if (!this.CanStartInteraction(state, true))
			{
				if (!this._interaction.IsInProgress && this.DoorState == EDoorState.Interacting)
				{
					this.DoorState = this.FallbackState;
				}
				return;
			}
			if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.IsLocalGame())
			{
				GlobalEventHandlerClass.CreateEvent<InteractiveObjectInteractionResultEvent>().Invoke(this, state);
			}
			this._interaction.ResultState = state;
			if (force)
			{
				this.CurrentAngle = this.GetAngle(state);
				this.DoorState = state;
			}
			else
			{
				this.InitializeSmoothOpenInteraction(state, false);
				base.StartCoroutine(this.SmoothDoorOpenCoroutine(state, true, 1.5f));
			}
			if (Singleton<GameWorld>.Instantiated && !Singleton<GameWorld>.Instance.IsLocalGame())
			{
				return;
			}
			this.method_3(state);
		}

		// Token: 0x0600E348 RID: 58184 RVA: 0x005A0AF0 File Offset: 0x0059ECF0
		public void method_3(EDoorState state)
		{
			foreach (WorldInteractiveObject.TriggerOnStatePair triggerOnStatePair in this.TriggersMap)
			{
				if (triggerOnStatePair.State.Equals(state))
				{
					GClass3592.Instance.Emit(triggerOnStatePair.TriggerId, this.InteractingPlayer.ProfileId);
				}
			}
		}

		// Token: 0x0600E349 RID: 58185 RVA: 0x0020F201 File Offset: 0x0020D401
		public virtual void InitializeSmoothOpenInteraction(EDoorState state, bool confirmed = false)
		{
			this._interaction.InitSmoothOpen(state, this.CurrentAngle, this.GetAngle(state), this.ProgressCurve, confirmed);
		}

		// Token: 0x0600E34A RID: 58186 RVA: 0x0020F223 File Offset: 0x0020D423
		public virtual void OnValidate()
		{
			GClass3713.ValidateOnDuplicateOrPaste<WorldInteractiveObject>(this);
			this.CurrentAngle = this.GetAngle((this.DoorState == EDoorState.Open) ? EDoorState.Open : EDoorState.Shut);
		}

		// Token: 0x0600E34B RID: 58187 RVA: 0x0020F244 File Offset: 0x0020D444
		public Quaternion GetDoorRotation(float currentAngle)
		{
			return Quaternion.AngleAxis(currentAngle, WorldInteractiveObject.GetRotationAxis(this.DoorAxis, base.transform.parent));
		}

		// Token: 0x0600E34C RID: 58188 RVA: 0x005A0B50 File Offset: 0x0059ED50
		public static Vector3 GetRotationAxis(WorldInteractiveObject.EDoorAxis doorAxis, Transform objectTransform)
		{
			if (objectTransform == null)
			{
				return Vector3.zero;
			}
			switch (doorAxis)
			{
			case WorldInteractiveObject.EDoorAxis.X:
				return objectTransform.right;
			case WorldInteractiveObject.EDoorAxis.Y:
				return objectTransform.up;
			case WorldInteractiveObject.EDoorAxis.Z:
				return objectTransform.forward;
			case WorldInteractiveObject.EDoorAxis.XNegative:
				return -objectTransform.right;
			case WorldInteractiveObject.EDoorAxis.YNegative:
				return -objectTransform.up;
			case WorldInteractiveObject.EDoorAxis.ZNegative:
				return -objectTransform.forward;
			default:
				return Vector3.zero;
			}
		}

		// Token: 0x0600E34D RID: 58189 RVA: 0x005A0BC8 File Offset: 0x0059EDC8
		public void PlaySound(EDoorState state, float volume = 1f)
		{
			if (this.OpenSound.Length != 0 && state == EDoorState.Open)
			{
				AudioClip audioClip = this.OpenSound[UnityEngine.Random.Range(0, this.OpenSound.Length)];
				if (audioClip)
				{
					this.PlaySoundAtPoint(this.GetSoundPos(), audioClip, BetterAudio.AudioSourceGroupType.InteractiveObjects, this._openSoundRolloff, volume);
				}
				else
				{
					Debug.LogError(string.Format("Door {0}/{1} has empty array of sounds", base.transform.parent, base.gameObject.name));
				}
			}
			if (this.SqueakSound.Length != 0 && this.FallbackState != EDoorState.Locked)
			{
				AudioClip audioClip2 = this.SqueakSound[UnityEngine.Random.Range(0, this.SqueakSound.Length)];
				if (audioClip2)
				{
					this.PlaySoundAtPoint(this.GetSoundPos(), audioClip2, BetterAudio.AudioSourceGroupType.InteractiveObjects, this._squeakSoundRolloff, volume);
					return;
				}
				Debug.LogError(string.Format("Door {0}/{1} has empty array of sounds", base.transform.parent, base.gameObject.name));
			}
		}

		// Token: 0x0600E34E RID: 58190 RVA: 0x0020F262 File Offset: 0x0020D462
		public virtual IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			if (this._interaction.Break)
			{
				yield break;
			}
			this._interaction.StartTime = Time.time;
			if (this._handle != null && this._interaction.ResultState == EDoorState.Open)
			{
				base.StartCoroutine(this._handle.OpenCoroutine());
				yield return new WaitForSeconds(this._handle.OpenAnimation.keys.FirstOrDefault(new Func<Keyframe, bool>(WorldInteractiveObject.Class2696.class2696_0.method_1)).time);
			}
			this.PlaySound(this._interaction.ResultState, this.OpenSoundVolumeRange.Random(false));
			this._shutPlayed = false;
			this._interaction.Speed = speed;
			int num = (int)(this._interaction.Duration * 1000f);
			while (this._interaction.IsInProgress)
			{
				int num2 = num;
				num = num2 - 1;
				if (num2 <= 0)
				{
					break;
				}
				if (!this.ForceLocalInteraction && WorldInteractiveObject.InteractionShouldBeConfirmed && !this._interaction.IsConfirmed && this._interaction.StartTime + 1f < Time.time)
				{
					Debug.LogErrorFormat(string.Format("Interaction is not confirmed. Door: {0}. {1} time has wasted. RTT: {2}", this.Id, Time.time - this._interaction.StartTime, NetworkGameSession.Rtt), Array.Empty<object>());
					this.DoorState = this.FallbackState;
					this.CurrentAngle = this.GetAngle(this.DoorState);
					this._interaction.Break = true;
					break;
				}
				this.CurrentAngle = this._interaction.CurrentAngle;
				this._interaction.UpdateTime(Time.deltaTime);
				if (this._interaction.ResultState == EDoorState.Shut && this.FallbackState != EDoorState.Locked && !this._shutPlayed && this._interaction.ProgressTime > this._interaction.Duration - this.ShutShift)
				{
					this.PlayShut();
				}
				yield return null;
			}
			if (num <= 0)
			{
				Debug.LogErrorFormat("Curve processing took too long. Door Id {0} on scene {1} Type {2}", new object[]
				{
					this.Id,
					base.gameObject.scene.name,
					base.GetType().Name
				});
				yield break;
			}
			if (this._interaction.Break)
			{
				yield break;
			}
			if (!this._shutPlayed && this._interaction.ResultState == EDoorState.Shut && this.FallbackState != EDoorState.Locked)
			{
				this.PlayShut();
			}
			this.DoorState = ((this._interaction.ResultState == EDoorState.Breaching) ? EDoorState.Open : this._interaction.ResultState);
			this.CurrentAngle = this._interaction.ResultAngle;
			this._previousInteraction.SetEndData(this._interaction);
			yield break;
		}

		// Token: 0x0600E34F RID: 58191 RVA: 0x005A0CAC File Offset: 0x0059EEAC
		public void PlayShut()
		{
			this._shutPlayed = true;
			if (this.ShutSound.Length != 0)
			{
				AudioClip audioClip = this.ShutSound[UnityEngine.Random.Range(0, this.ShutSound.Length)];
				if (audioClip)
				{
					this.PlaySoundAtPoint(this.GetSoundPos(), audioClip, BetterAudio.AudioSourceGroupType.InteractiveObjects, this._shutSoundRolloff, this.ShutSoundVolumeRange.Random(false));
					return;
				}
				Debug.LogError(string.Format("Door {0}/{1} has empty array of sounds", base.transform.parent, base.gameObject.name));
			}
		}

		// Token: 0x0600E350 RID: 58192 RVA: 0x0020F278 File Offset: 0x0020D478
		public virtual float GetAngle(EDoorState state)
		{
			if (state - EDoorState.Locked <= 1)
			{
				return this.CloseAngle;
			}
			if (state != EDoorState.Open)
			{
				return this._currentAngle;
			}
			return this.OpenAngle;
		}

		// Token: 0x0600E351 RID: 58193 RVA: 0x0020F298 File Offset: 0x0020D498
		public float GetInitAngle(EDoorState state)
		{
			if (state == EDoorState.Shut)
			{
				return this.OpenAngle;
			}
			if (state != EDoorState.Open && state != EDoorState.Breaching)
			{
				return this._currentAngle;
			}
			return this.CloseAngle;
		}

		// Token: 0x0600E352 RID: 58194 RVA: 0x005A0D30 File Offset: 0x0059EF30
		public override void OnDrawGizmosSelected()
		{
			base.OnDrawGizmosSelected();
			Gizmos.color = Color.red;
			Gizmos.DrawRay(base.transform.position, this.GetDoorRotation(this.GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform));
			Gizmos.color = Color.green;
			Gizmos.DrawRay(base.transform.position, this.GetDoorRotation(this.GetAngle(EDoorState.Open)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform));
			Gizmos.color = Color.blue;
			Gizmos.DrawCube(base.transform.parent.rotation * this.interactPosition1 + base.transform.position, Vector3.one * 0.1f);
			Gizmos.DrawCube(base.transform.parent.rotation * this.interactPosition2 + base.transform.position, Vector3.one * 0.1f);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(base.transform.TransformPoint(this.viewTarget1), 0.05f);
		}

		// Token: 0x0600E353 RID: 58195 RVA: 0x005A0E6C File Offset: 0x0059F06C
		public virtual WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			Vector3 interactionPosition = this.GetInteractionPosition(yourPosition);
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = interactionPosition,
				Grip = this.GetClosestGrip(yourPosition),
				AnimationId = 0,
				ViewTarget = this.GetViewDirection(yourPosition),
				Snap = ((this.DoorState & this.Snap) > EDoorState.None),
				InitialState = this.DoorState,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTarget
			};
		}

		// Token: 0x0600E354 RID: 58196 RVA: 0x0020F2BB File Offset: 0x0020D4BB
		public virtual void SetUser(Player player)
		{
			this.InteractingPlayer = player;
		}

		// Token: 0x0600E355 RID: 58197 RVA: 0x005A0EE4 File Offset: 0x0059F0E4
		public virtual void Interact(InteractionResult interactionResult)
		{
			WorldInteractiveObject.Class2697 @class = new WorldInteractiveObject.Class2697();
			@class.interactionResult = interactionResult;
			@class.worldInteractiveObject_0 = this;
			this.StartBehaviourTimer(EFTHardSettings.Instance.DelayToOpenContainer, new Action(@class.method_0));
		}

		// Token: 0x0600E356 RID: 58198 RVA: 0x005A0F24 File Offset: 0x0059F124
		public void Lock()
		{
			this._interaction.ResultState = EDoorState.Locked;
			this.DoorState = EDoorState.Locked;
			this.CurrentAngle = this.GetAngle(this.DoorState);
		}

		// Token: 0x0600E357 RID: 58199 RVA: 0x0020F2C4 File Offset: 0x0020D4C4
		public void Unlock()
		{
			base.StartCoroutine(this.UnlockCoroutine());
		}

		// Token: 0x0600E358 RID: 58200 RVA: 0x0020F2D3 File Offset: 0x0020D4D3
		public virtual IEnumerator UnlockCoroutine()
		{
			if (this.LockHandle != null)
			{
				yield return this.LockHandle.OpenCoroutine();
			}
			this.DoorState = EDoorState.Shut;
			this.CurrentAngle = this.GetAngle(this.DoorState);
			this.method_3(this.DoorState);
			yield break;
		}

		// Token: 0x0600E359 RID: 58201 RVA: 0x0020F2E2 File Offset: 0x0020D4E2
		public virtual void Open()
		{
			this.SetDoorState(EDoorState.Open, false);
		}

		// Token: 0x0600E35A RID: 58202 RVA: 0x0020F2EC File Offset: 0x0020D4EC
		public void Close()
		{
			this.SetDoorState(EDoorState.Shut, false);
		}

		// Token: 0x0600E35B RID: 58203 RVA: 0x0020F2F6 File Offset: 0x0020D4F6
		public void ForceCloseLocalDoor(bool playSound)
		{
			if (!this.ForceLocalInteraction)
			{
				return;
			}
			this.SetDoorState(EDoorState.Shut, true);
			if (playSound)
			{
				this.PlayShut();
			}
		}

		// Token: 0x0600E35C RID: 58204 RVA: 0x005A0F58 File Offset: 0x0059F158
		public virtual Vector3 GetViewDirection(Vector3 position)
		{
			if ((this.DoorState == EDoorState.Locked || this.DoorState == EDoorState.Shut) && this.LockHandle != null)
			{
				return Vector3.Lerp(this.LockHandle.transform.position, new Vector3(base.transform.position.x, this.LockHandle.transform.position.y, base.transform.position.z), 0.1f);
			}
			return base.transform.TransformPoint(this.viewTarget1);
		}

		// Token: 0x0600E35D RID: 58205 RVA: 0x0020F312 File Offset: 0x0020D512
		public void SetFromStatusInfo(WorldInteractiveObject.WorldInteractiveDataPacketStruct info)
		{
			this.SetDoorState((EDoorState)info.State, true);
		}

		// Token: 0x0600E35E RID: 58206 RVA: 0x005A0FEC File Offset: 0x0059F1EC
		public bool IsInteractionSuitsCurrentState(EInteractionType interaction)
		{
			EDoorState edoorState = this.DoorState;
			if (edoorState == EDoorState.Interacting)
			{
				edoorState = this.FallbackState;
			}
			if (interaction != EInteractionType.Open)
			{
				if (interaction != EInteractionType.Breach)
				{
					if (interaction == EInteractionType.Close && edoorState == EDoorState.Shut)
					{
						return false;
					}
					return true;
				}
			}
			if (edoorState == EDoorState.Open)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600E35F RID: 58207 RVA: 0x005A1028 File Offset: 0x0059F228
		public virtual WorldInteractiveObject.WorldInteractiveDataPacketStruct GetStatusInfo(bool solidState = false)
		{
			this._syncAngle = this.CurrentAngle;
			this._currentAngleChanged = false;
			EDoorState edoorState = this.DoorState;
			if (this.DoorState == EDoorState.Interacting)
			{
				edoorState |= this._interaction.ResultState;
			}
			if (solidState)
			{
				edoorState &= ~EDoorState.Interacting;
				if (edoorState == EDoorState.Breaching)
				{
					edoorState = EDoorState.Open;
				}
			}
			this._syncState = edoorState;
			this._forceSync = false;
			return new WorldInteractiveObject.WorldInteractiveDataPacketStruct(this.Id, edoorState, this.CurrentAngle)
			{
				NetId = this.NetId
			};
		}

		// Token: 0x0600E360 RID: 58208 RVA: 0x005A10A8 File Offset: 0x0059F2A8
		public virtual GStruct156<KeyInteractionResultClass> UnlockOperation(KeyComponent key, Player player, WorldInteractiveObject wio)
		{
			Error canInteract = player.MovementContext.CanInteract;
			if (canInteract != null)
			{
				return canInteract;
			}
			SkillClass skillClass;
			if (wio.HasSkillRequirement && player.Skills.TryGetSkill(wio.SkillRequirement, out skillClass) && wio.SkillMinLevelRequirement < skillClass.Level)
			{
				return new GClass1522(string.Format("{0} low level", wio.SkillRequirement));
			}
			if (!(key.Template.KeyId == this.KeyId))
			{
				return new GClass1522("Key doesn't match");
			}
			GStruct154<GClass3408> gstruct = default(GStruct154<GClass3408>);
			key.NumberOfUsages++;
			if (key.NumberOfUsages >= key.Template.MaximumNumberOfUsage && key.Template.MaximumNumberOfUsage > 0)
			{
				gstruct = InteractionsHandlerClass.Discard(key.Item, (TraderControllerClass)key.Item.Parent.GetOwner(), false);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
			}
			return new KeyInteractionResultClass(key, gstruct.Value, true);
		}

		// Token: 0x0600E361 RID: 58209 RVA: 0x005A11C0 File Offset: 0x0059F3C0
		public void PlaySoundAtPoint(Vector3 position, AudioClip clip, BetterAudio.AudioSourceGroupType groupType, int rolloff, float volume)
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				return;
			}
			bool spatialize = this.GetSqrDistanceToMyPlayer(position) > 9f;
			BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, clip, groupType, rolloff, volume, EOcclusionTest.None, null, spatialize, false, true, true);
			if (betterSource == null)
			{
				return;
			}
			this.ProcessOcclusion(betterSource, position);
		}

		// Token: 0x0600E362 RID: 58210 RVA: 0x005A1210 File Offset: 0x0059F410
		public float GetSqrDistanceToMyPlayer(Vector3 position)
		{
			Vector3 b = GamePlayerOwner.MyPlayer.PlayerColliderPointOnCenterAxis(0.5f);
			return Vector3.SqrMagnitude(position - b);
		}

		// Token: 0x0600E363 RID: 58211 RVA: 0x005A123C File Offset: 0x0059F43C
		public virtual void ProcessOcclusion(BetterSource source, Vector3 position)
		{
			SpatialAudioSystem spatialAudioSystem;
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Exist(out spatialAudioSystem))
			{
				spatialAudioSystem.ProcessInteractiveObjectOcclusion(this.Id, source, position, EOcclusionTest.OneShotPropagation);
			}
		}

		// Token: 0x0600E364 RID: 58212 RVA: 0x005A1264 File Offset: 0x0059F464
		public EOcclusionTest GetSoundOcclusionTest(Vector3 position)
		{
			Player myPlayer = GamePlayerOwner.MyPlayer;
			if (!(myPlayer == null) && myPlayer.HealthController.IsAlive)
			{
				bool flag = this.GetSqrDistanceToMyPlayer(position) > 0.1f;
				EOcclusionTest result = EOcclusionTest.None;
				if (flag)
				{
					result = EOcclusionTest.OneShotPropagation;
				}
				return result;
			}
			return EOcclusionTest.OneShotPropagation;
		}

		// Token: 0x0600E365 RID: 58213 RVA: 0x005A12A4 File Offset: 0x0059F4A4
		public virtual Vector3 GetSoundPos()
		{
			Vector3 vector = base.transform.TransformPoint(this.viewTarget1);
			Vector3 position = base.transform.position;
			return new Vector3(position.x, vector.y, position.z);
		}

		// Token: 0x0600E366 RID: 58214 RVA: 0x005A12E8 File Offset: 0x0059F4E8
		public Vector3 GetSoundOcclusionOffset()
		{
			Vector3 soundPos = this.GetSoundPos();
			Vector3 position = base.transform.position;
			Vector3 vector = soundPos - position;
			float y = Mathf.Abs(position.y - soundPos.y);
			return new Vector3(vector.x, y, vector.z);
		}

		// Token: 0x0600E367 RID: 58215 RVA: 0x005A1338 File Offset: 0x0059F538
		public void OnDestroy()
		{
			if (this._handle != null)
			{
				this._handle.OnPlaySound -= this.ProcessOcclusion;
			}
			if (this.LockHandle != null)
			{
				this.LockHandle.OnPlaySound -= this.ProcessOcclusion;
			}
		}

		// Token: 0x1700273B RID: 10043
		// (get) Token: 0x0600E368 RID: 58216 RVA: 0x0020F321 File Offset: 0x0020D521
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x1700273C RID: 10044
		// (get) Token: 0x0600E369 RID: 58217 RVA: 0x0020F32A File Offset: 0x0020D52A
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				WorldInteractiveObject.Class2702 @class = new WorldInteractiveObject.Class2702(-2);
				@class.worldInteractiveObject_0 = this;
				return @class;
			}
		}

		// Token: 0x0600E36A RID: 58218 RVA: 0x005A1394 File Offset: 0x0059F594
		public bool TryRenameId(string oldId, string newId)
		{
			WorldInteractiveObject.Class2698 @class = new WorldInteractiveObject.Class2698();
			@class.oldId = oldId;
			if (string.IsNullOrEmpty(@class.oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			WorldInteractiveObject.TriggerOnStatePair triggerOnStatePair = this.TriggersMap.FirstOrDefault(new Func<WorldInteractiveObject.TriggerOnStatePair, bool>(@class.method_0));
			if (triggerOnStatePair.Equals(null))
			{
				return false;
			}
			int num = this.TriggersMap.IndexOf(triggerOnStatePair);
			this.TriggersMap[num] = new WorldInteractiveObject.TriggerOnStatePair
			{
				State = triggerOnStatePair.State,
				TriggerId = newId
			};
			return true;
		}

		// Token: 0x1700273D RID: 10045
		// (get) Token: 0x0600E36B RID: 58219 RVA: 0x0020F33A File Offset: 0x0020D53A
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700273E RID: 10046
		// (get) Token: 0x0600E36C RID: 58220 RVA: 0x0020F33D File Offset: 0x0020D53D
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0400AB92 RID: 43922
		public static bool InteractionShouldBeConfirmed;

		// Token: 0x0400AB93 RID: 43923
		private static int NextNetId;

		// Token: 0x0400AB94 RID: 43924
		private const float MAX_APPROPRIATE_STATE_CHANGE_DELTA = 1f;

		// Token: 0x0400AB95 RID: 43925
		private const float MAX_ALLOWED_ANGLE_DESYNC = 20f;

		// Token: 0x0400AB96 RID: 43926
		private const float ANGLE_SYNC_FOR_SYNC = 30f;

		// Token: 0x0400AB97 RID: 43927
		private const int MAX_SMOOTH_INTERACT_STEPS = 1000;

		// Token: 0x0400AB98 RID: 43928
		private const float LOCK_DISTANCE = 0.8f;

		// Token: 0x0400AB99 RID: 43929
		private const float PIVOT_2_LOCK = 0.1f;

		// Token: 0x0400AB9A RID: 43930
		[SerializeField]
		private WorldInteractiveObject.TriggerOnStatePair[] TriggersMap;

		// Token: 0x0400AB9B RID: 43931
		[Header("States that take control of a player")]
		[GAttribute10(typeof(EDoorState))]
		public EDoorState Snap = EDoorState.Locked | EDoorState.Shut | EDoorState.Open | EDoorState.Interacting;

		// Token: 0x0400AB9C RID: 43932
		[Space]
		[Header("KeyRequirement")]
		public string KeyId;

		// Token: 0x0400AB9D RID: 43933
		[Space]
		[Header("SkillLevelRequirement")]
		public bool HasSkillRequirement;

		// Token: 0x0400AB9E RID: 43934
		public ESkillId SkillRequirement;

		// Token: 0x0400AB9F RID: 43935
		public int SkillMinLevelRequirement;

		// Token: 0x0400ABA0 RID: 43936
		[Space]
		public string Id;

		// Token: 0x0400ABA1 RID: 43937
		[SerializeField]
		protected float _currentAngle;

		// Token: 0x0400ABA2 RID: 43938
		[SerializeField]
		private bool _keepRotation;

		// Token: 0x0400ABA3 RID: 43939
		public Vector3 interactPosition1;

		// Token: 0x0400ABA4 RID: 43940
		public Vector3 interactPosition2;

		// Token: 0x0400ABA5 RID: 43941
		public Vector3 viewTarget1;

		// Token: 0x0400ABA6 RID: 43942
		[GAttribute9]
		public DoorHandle LockHandle;

		// Token: 0x0400ABA7 RID: 43943
		public float OpenAngle = 60f;

		// Token: 0x0400ABA8 RID: 43944
		public float CloseAngle;

		// Token: 0x0400ABA9 RID: 43945
		public WorldInteractiveObject.EDoorAxis DoorAxis = WorldInteractiveObject.EDoorAxis.Z;

		// Token: 0x0400ABAA RID: 43946
		public WorldInteractiveObject.EDoorAxis DoorForward = WorldInteractiveObject.EDoorAxis.Z;

		// Token: 0x0400ABAB RID: 43947
		[Header("Animations")]
		public bool interactWithoutAnimation;

		// Token: 0x0400ABAC RID: 43948
		public float ShutShift;

		// Token: 0x0400ABAD RID: 43949
		public NavMeshObstacle Obstacle;

		// Token: 0x0400ABAE RID: 43950
		[SerializeField]
		protected EDoorState _doorState;

		// Token: 0x0400ABAF RID: 43951
		[GAttribute9]
		protected WorldInteractiveObject.InteractionState _interaction = new WorldInteractiveObject.InteractionState();

		// Token: 0x0400ABB0 RID: 43952
		[GAttribute9]
		protected WorldInteractiveObject.InteractionState _previousInteraction = new WorldInteractiveObject.InteractionState();

		// Token: 0x0400ABB1 RID: 43953
		[SerializeField]
		protected DoorHandle _handle;

		// Token: 0x0400ABB2 RID: 43954
		[GAttribute9]
		protected GripPose[] Grips;

		// Token: 0x0400ABB3 RID: 43955
		[SerializeField]
		private bool _forceLocalInteraction;

		// Token: 0x0400ABB4 RID: 43956
		[SerializeField]
		public bool NoInteractionsAllowed;

		// Token: 0x0400ABB5 RID: 43957
		[GAttribute9]
		[SerializeField]
		private WorldInteractiveObject.MBOITRenderer[] _mboitRenderers;

		// Token: 0x0400ABB6 RID: 43958
		private Dictionary<Renderer, WorldInteractiveObject.MBOITRenderer> _rendererToMBOITRenderer;

		// Token: 0x0400ABB7 RID: 43959
		public EInteraction DoorKeyOpenInteraction = EInteraction.DoorKeyOpen;

		// Token: 0x0400ABB8 RID: 43960
		[Header("Actions")]
		[Space(10f)]
		public bool Operatable = true;

		// Token: 0x0400ABB9 RID: 43961
		private int _netId;

		// Token: 0x0400ABBA RID: 43962
		protected bool _forceSync;

		// Token: 0x0400ABBB RID: 43963
		private bool _currentAngleChanged;

		// Token: 0x0400ABBC RID: 43964
		private EDoorState _syncState;

		// Token: 0x0400ABBD RID: 43965
		private float _syncAngle;

		// Token: 0x0400ABBE RID: 43966
		protected bool _shutPlayed;

		// Token: 0x0400ABBF RID: 43967
		[Header("Sound")]
		[Space]
		[GAttribute9]
		public AudioClip[] ShutSound;

		// Token: 0x0400ABC0 RID: 43968
		[GAttribute9]
		public AudioClip[] SqueakSound;

		// Token: 0x0400ABC1 RID: 43969
		[GAttribute9]
		public AudioClip[] OpenSound;

		// Token: 0x0400ABC2 RID: 43970
		[SerializeField]
		protected int _shutSoundRolloff = 50;

		// Token: 0x0400ABC3 RID: 43971
		[SerializeField]
		protected int _squeakSoundRolloff = 35;

		// Token: 0x0400ABC4 RID: 43972
		[SerializeField]
		protected int _openSoundRolloff = 35;

		// Token: 0x0400ABC5 RID: 43973
		private bool _shouldUpdateTransformWindowsManager;

		// Token: 0x02003367 RID: 13159
		[Serializable]
		public struct TriggerOnStatePair
		{
			// Token: 0x040112A9 RID: 70313
			public EDoorState State;

			// Token: 0x040112AA RID: 70314
			public string TriggerId;
		}

		// Token: 0x02003368 RID: 13160
		[Serializable]
		public class MBOITRenderer
		{
			// Token: 0x040112AB RID: 70315
			public string id;

			// Token: 0x040112AC RID: 70316
			public MeshRenderer renderer;
		}

		// Token: 0x02003369 RID: 13161
		public class InteractionState
		{
			// Token: 0x17003354 RID: 13140
			// (get) Token: 0x0601481D RID: 83997 RVA: 0x00256A50 File Offset: 0x00254C50
			// (set) Token: 0x0601481E RID: 83998 RVA: 0x00256A58 File Offset: 0x00254C58
			public EDoorState ResultState { get; set; }

			// Token: 0x17003355 RID: 13141
			// (get) Token: 0x0601481F RID: 83999 RVA: 0x00256A61 File Offset: 0x00254C61
			// (set) Token: 0x06014820 RID: 84000 RVA: 0x00256A69 File Offset: 0x00254C69
			public bool Break { get; set; }

			// Token: 0x17003356 RID: 13142
			// (get) Token: 0x06014821 RID: 84001 RVA: 0x00256A72 File Offset: 0x00254C72
			// (set) Token: 0x06014822 RID: 84002 RVA: 0x00256A7A File Offset: 0x00254C7A
			public float ResultAngle { get; set; }

			// Token: 0x17003357 RID: 13143
			// (get) Token: 0x06014823 RID: 84003 RVA: 0x00256A83 File Offset: 0x00254C83
			// (set) Token: 0x06014824 RID: 84004 RVA: 0x00256A8B File Offset: 0x00254C8B
			public float ProgressTime { get; set; }

			// Token: 0x17003358 RID: 13144
			// (get) Token: 0x06014825 RID: 84005 RVA: 0x00256A94 File Offset: 0x00254C94
			// (set) Token: 0x06014826 RID: 84006 RVA: 0x00256A9C File Offset: 0x00254C9C
			public float Duration { get; set; }

			// Token: 0x17003359 RID: 13145
			// (get) Token: 0x06014827 RID: 84007 RVA: 0x00256AA5 File Offset: 0x00254CA5
			// (set) Token: 0x06014828 RID: 84008 RVA: 0x00256AAD File Offset: 0x00254CAD
			public float Speed { get; set; }

			// Token: 0x1700335A RID: 13146
			// (get) Token: 0x06014829 RID: 84009 RVA: 0x00256AB6 File Offset: 0x00254CB6
			// (set) Token: 0x0601482A RID: 84010 RVA: 0x00256ABE File Offset: 0x00254CBE
			public float StartTime { get; set; }

			// Token: 0x1700335B RID: 13147
			// (get) Token: 0x0601482B RID: 84011 RVA: 0x00256AC7 File Offset: 0x00254CC7
			// (set) Token: 0x0601482C RID: 84012 RVA: 0x00256ACF File Offset: 0x00254CCF
			public float EndTime { get; set; }

			// Token: 0x1700335C RID: 13148
			// (get) Token: 0x0601482D RID: 84013 RVA: 0x00256AD8 File Offset: 0x00254CD8
			// (set) Token: 0x0601482E RID: 84014 RVA: 0x00256AE0 File Offset: 0x00254CE0
			public bool IsConfirmed { get; set; }

			// Token: 0x1700335D RID: 13149
			// (get) Token: 0x0601482F RID: 84015 RVA: 0x00256AE9 File Offset: 0x00254CE9
			public bool TimeIsOver
			{
				get
				{
					return this.ProgressTime >= this.Duration;
				}
			}

			// Token: 0x1700335E RID: 13150
			// (get) Token: 0x06014830 RID: 84016 RVA: 0x00256AFC File Offset: 0x00254CFC
			public bool IsInProgress
			{
				get
				{
					return this.ProgressTime < this.Duration && !this.Break;
				}
			}

			// Token: 0x1700335F RID: 13151
			// (get) Token: 0x06014831 RID: 84017 RVA: 0x00256B17 File Offset: 0x00254D17
			public float CurrentAngle
			{
				get
				{
					return this.Float_0 + this.ProgressCurve.Evaluate(this.ProgressTime) * this.Float_1;
				}
			}

			// Token: 0x17003360 RID: 13152
			// (get) Token: 0x06014832 RID: 84018 RVA: 0x00256B38 File Offset: 0x00254D38
			public bool NearToResult
			{
				get
				{
					return Mathf.Abs(this.ResultAngle - this.Float_0) / 5f > Mathf.Abs(this.ResultAngle - this.CurrentAngle);
				}
			}

			// Token: 0x17003361 RID: 13153
			// (get) Token: 0x06014833 RID: 84019 RVA: 0x00256B66 File Offset: 0x00254D66
			// (set) Token: 0x06014834 RID: 84020 RVA: 0x00256B7C File Offset: 0x00254D7C
			public AnimationCurve ProgressCurve
			{
				get
				{
					return this.AnimationCurve_0 ?? EFTHardSettings.Instance.DoorCurve;
				}
				set
				{
					this.AnimationCurve_0 = value;
				}
			}

			// Token: 0x06014835 RID: 84021 RVA: 0x00256B85 File Offset: 0x00254D85
			public void UpdateTime(float deltaTime)
			{
				this.ProgressTime += deltaTime * this.Speed;
			}

			// Token: 0x06014836 RID: 84022 RVA: 0x006F0A9C File Offset: 0x006EEC9C
			public void SyncAngle(float angle)
			{
				float value = 1f - Mathf.DeltaAngle(angle, this.ResultAngle) / this.Float_1;
				this.ProgressTime = this.ProgressCurve.GetTime(value, 0.2f, 0U);
			}

			// Token: 0x06014837 RID: 84023 RVA: 0x006F0ADC File Offset: 0x006EECDC
			public void InitSmoothOpen(EDoorState state, float initAngle, float resultAngle, AnimationCurve progressCurve = null, bool confirmed = false)
			{
				this.ProgressCurve = (progressCurve ?? EFTHardSettings.Instance.DoorCurve);
				this.Duration = this.ProgressCurve.GetDuration();
				this.Break = false;
				this.ResultState = state;
				this.ResultAngle = resultAngle * this.ProgressCurve[this.ProgressCurve.length - 1].value;
				this.Float_0 = initAngle;
				this.Float_1 = Mathf.DeltaAngle(initAngle, resultAngle);
				this.ProgressTime = 0f;
				this.IsConfirmed = confirmed;
			}

			// Token: 0x06014838 RID: 84024 RVA: 0x00256B9C File Offset: 0x00254D9C
			public void SetEndData(EDoorState state, AnimationCurve curve)
			{
				this.ResultState = state;
				this.ProgressCurve = curve;
				this.Duration = curve.GetDuration();
				this.EndTime = Time.time;
			}

			// Token: 0x06014839 RID: 84025 RVA: 0x00256BC3 File Offset: 0x00254DC3
			public void SetEndData(WorldInteractiveObject.InteractionState otherState)
			{
				this.SetEndData(otherState.ResultState, otherState.ProgressCurve);
			}

			// Token: 0x0601483A RID: 84026 RVA: 0x006F0B70 File Offset: 0x006EED70
			public override string ToString()
			{
				return string.Format("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}{0}{7}{0}{8}", new object[]
				{
					"|",
					this.ResultState,
					this.Break,
					this.ResultAngle,
					this.ProgressTime,
					this.Duration,
					this.Speed,
					this.StartTime,
					this.EndTime
				});
			}

			// Token: 0x040112AD RID: 70317
			[NonSerialized]
			public float Float_0;

			// Token: 0x040112AE RID: 70318
			[NonSerialized]
			public float Float_1;

			// Token: 0x040112AF RID: 70319
			[NonSerialized]
			public AnimationCurve AnimationCurve_0;

			// Token: 0x040112B0 RID: 70320
			[CompilerGenerated]
			[NonSerialized]
			public EDoorState EdoorState_0;

			// Token: 0x040112B1 RID: 70321
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x040112B2 RID: 70322
			[CompilerGenerated]
			[NonSerialized]
			public float Float_2;

			// Token: 0x040112B3 RID: 70323
			[CompilerGenerated]
			[NonSerialized]
			public float Float_3;

			// Token: 0x040112B4 RID: 70324
			[CompilerGenerated]
			[NonSerialized]
			public float Float_4;

			// Token: 0x040112B5 RID: 70325
			[CompilerGenerated]
			[NonSerialized]
			public float Float_5;

			// Token: 0x040112B6 RID: 70326
			[CompilerGenerated]
			[NonSerialized]
			public float Float_6;

			// Token: 0x040112B7 RID: 70327
			[CompilerGenerated]
			[NonSerialized]
			public float Float_7;

			// Token: 0x040112B8 RID: 70328
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_1;
		}

		// Token: 0x0200336A RID: 13162
		public enum EDoorAxis
		{
			// Token: 0x040112BA RID: 70330
			X,
			// Token: 0x040112BB RID: 70331
			Y,
			// Token: 0x040112BC RID: 70332
			Z,
			// Token: 0x040112BD RID: 70333
			XNegative,
			// Token: 0x040112BE RID: 70334
			YNegative,
			// Token: 0x040112BF RID: 70335
			ZNegative
		}

		// Token: 0x0200336B RID: 13163
		public enum EDoorInteractionAction
		{
			// Token: 0x040112C1 RID: 70337
			Pull,
			// Token: 0x040112C2 RID: 70338
			Push
		}

		// Token: 0x0200336C RID: 13164
		public enum EDoorHingePosition
		{
			// Token: 0x040112C4 RID: 70340
			HingeRight,
			// Token: 0x040112C5 RID: 70341
			HingeLeft
		}

		// Token: 0x0200336D RID: 13165
		public enum ERotationInterpolationMode
		{
			// Token: 0x040112C7 RID: 70343
			ViewTarget,
			// Token: 0x040112C8 RID: 70344
			ViewTargetWithZeroPitch,
			// Token: 0x040112C9 RID: 70345
			ViewTargetAsOrientation
		}

		// Token: 0x0200336E RID: 13166
		public struct WorldInteractiveDataPacketStruct
		{
			// Token: 0x0601483C RID: 84028 RVA: 0x00256BDF File Offset: 0x00254DDF
			public WorldInteractiveDataPacketStruct(string id, EDoorState state, float angle)
			{
				this = default(WorldInteractiveObject.WorldInteractiveDataPacketStruct);
				this.Id = id;
				this.State = (byte)state;
				this.Angle = Mathf.FloorToInt(angle);
			}

			// Token: 0x17003362 RID: 13154
			// (get) Token: 0x0601483D RID: 84029 RVA: 0x00256C02 File Offset: 0x00254E02
			// (set) Token: 0x0601483E RID: 84030 RVA: 0x00256C0A File Offset: 0x00254E0A
			public int NetId { readonly get; set; }

			// Token: 0x040112CA RID: 70346
			public string Id;

			// Token: 0x040112CB RID: 70347
			public byte State;

			// Token: 0x040112CC RID: 70348
			public int Angle;

			// Token: 0x040112CD RID: 70349
			public bool Updated;

			// Token: 0x040112CE RID: 70350
			public bool IsBroken;

			// Token: 0x040112CF RID: 70351
			[CompilerGenerated]
			[NonSerialized]
			public int Int_0;
		}

		// Token: 0x0200336F RID: 13167
		public struct GStruct436
		{
			// Token: 0x040112D0 RID: 70352
			public EDoorState InitialState;

			// Token: 0x040112D1 RID: 70353
			public Vector3 ViewTarget;

			// Token: 0x040112D2 RID: 70354
			public Vector3 InteractionPosition;

			// Token: 0x040112D3 RID: 70355
			public GripPose Grip;

			// Token: 0x040112D4 RID: 70356
			public int AnimationId;

			// Token: 0x040112D5 RID: 70357
			public bool Snap;

			// Token: 0x040112D6 RID: 70358
			public bool Sit;

			// Token: 0x040112D7 RID: 70359
			public WorldInteractiveObject.ERotationInterpolationMode RotationMode;

			// Token: 0x040112D8 RID: 70360
			public bool BlockChangePosLevel;
		}

		// Token: 0x02003370 RID: 13168
		[CompilerGenerated]
		[Serializable]
		public class Class2696
		{
			// Token: 0x06014841 RID: 84033 RVA: 0x00256C27 File Offset: 0x00254E27
			public bool method_0(Collider c)
			{
				return c.gameObject.layer == LayerMaskClass.DoorLayer;
			}

			// Token: 0x06014842 RID: 84034 RVA: 0x00256C3B File Offset: 0x00254E3B
			public bool method_1(Keyframe k)
			{
				return k.value >= 1f;
			}

			// Token: 0x040112D9 RID: 70361
			public static readonly WorldInteractiveObject.Class2696 class2696_0 = new WorldInteractiveObject.Class2696();

			// Token: 0x040112DA RID: 70362
			public static Func<Collider, bool> func_0;

			// Token: 0x040112DB RID: 70363
			public static Func<Keyframe, bool> func_1;
		}

		// Token: 0x02003371 RID: 13169
		[CompilerGenerated]
		public class Class2697
		{
			// Token: 0x06014844 RID: 84036 RVA: 0x006F0C08 File Offset: 0x006EEE08
			public void method_0()
			{
				switch (this.interactionResult.InteractionType)
				{
				case EInteractionType.Open:
					this.worldInteractiveObject_0.Open();
					return;
				case EInteractionType.Close:
					this.worldInteractiveObject_0.Close();
					return;
				case EInteractionType.Unlock:
					this.worldInteractiveObject_0.Unlock();
					return;
				case EInteractionType.Breach:
					break;
				case EInteractionType.Lock:
					this.worldInteractiveObject_0.Lock();
					break;
				default:
					return;
				}
			}

			// Token: 0x040112DC RID: 70364
			public InteractionResult interactionResult;

			// Token: 0x040112DD RID: 70365
			public WorldInteractiveObject worldInteractiveObject_0;
		}

		// Token: 0x02003372 RID: 13170
		[CompilerGenerated]
		public class Class2698
		{
			// Token: 0x06014846 RID: 84038 RVA: 0x00256C5E File Offset: 0x00254E5E
			public bool method_0(WorldInteractiveObject.TriggerOnStatePair triggerPair)
			{
				return triggerPair.TriggerId.Equals(this.oldId);
			}

			// Token: 0x040112DE RID: 70366
			public string oldId;
		}
	}
}
