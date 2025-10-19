using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.GlobalEvents;
using UnityEngine;
using UnityEngine.AI;

namespace EFT.Interactive
{
	// Token: 0x02001CCB RID: 7371
	public class Door : WorldInteractiveObject
	{
		// Token: 0x170026DA RID: 9946
		// (get) Token: 0x0600E176 RID: 57718 RVA: 0x0020DFF3 File Offset: 0x0020C1F3
		// (set) Token: 0x0600E177 RID: 57719 RVA: 0x0020DFFB File Offset: 0x0020C1FB
		public override EDoorState DoorState
		{
			get
			{
				return base.DoorState;
			}
			set
			{
				base.DoorState = value;
				this.method_4();
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3550>().Invoke(this);
			}
		}

		// Token: 0x170026DB RID: 9947
		// (get) Token: 0x0600E178 RID: 57720 RVA: 0x0020E01A File Offset: 0x0020C21A
		// (set) Token: 0x0600E179 RID: 57721 RVA: 0x0020E022 File Offset: 0x0020C222
		public override float CurrentAngle
		{
			get
			{
				return base.CurrentAngle;
			}
			set
			{
				base.CurrentAngle = value;
			}
		}

		// Token: 0x170026DC RID: 9948
		// (get) Token: 0x0600E17A RID: 57722 RVA: 0x0020E02B File Offset: 0x0020C22B
		public override string TypeKey
		{
			get
			{
				return "door";
			}
		}

		// Token: 0x0600E17B RID: 57723 RVA: 0x0020E032 File Offset: 0x0020C232
		public override void OnValidate()
		{
			base.OnValidate();
			this.method_4();
		}

		// Token: 0x0600E17C RID: 57724 RVA: 0x0020E040 File Offset: 0x0020C240
		public void method_4()
		{
			if (this._occlusionPortal != null)
			{
				this._occlusionPortal.open = (this.DoorState != EDoorState.Shut && this.DoorState != EDoorState.Locked);
			}
		}

		// Token: 0x0600E17D RID: 57725 RVA: 0x0059A51C File Offset: 0x0059871C
		public bool IsBreachAngle(Vector3 yourPosition)
		{
			Vector3 vector = base.transform.TransformPoint(this.viewTarget1) - yourPosition;
			Vector3 vector2 = base.GetDoorRotation(this.GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
			return Mathf.Abs(Vector2.Dot(new Vector2(vector.x, vector.z).normalized, new Vector2(vector2.x, vector2.z).normalized)) < EFTHardSettings.Instance.DOOR_BREACH_THRESHOLD;
		}

		// Token: 0x0600E17E RID: 57726 RVA: 0x0059A5B0 File Offset: 0x005987B0
		public bool BreachSuccessRoll(Vector3 yourPosition)
		{
			if (this.CanBeBreached && this.Operatable)
			{
				Vector3 vector = base.transform.TransformPoint(this.viewTarget1) - yourPosition;
				Vector3 a = base.GetDoorRotation(this.GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				Vector3 b = base.GetDoorRotation(this.GetAngle(EDoorState.Open)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				Vector3 vector2 = a + b;
				return Vector2.Dot(new Vector2(vector.x, vector.z).normalized, new Vector2(vector2.x, vector2.z).normalized) > 0f;
			}
			return false;
		}

		// Token: 0x0600E17F RID: 57727 RVA: 0x0059A67C File Offset: 0x0059887C
		public static GStruct156<InteractionResult> Interact(Player player, EInteractionType interactionType)
		{
			Error canInteract = player.MovementContext.CanInteract;
			if (canInteract != null)
			{
				return canInteract;
			}
			return new InteractionResult(interactionType);
		}

		// Token: 0x0600E180 RID: 57728 RVA: 0x0059A6AC File Offset: 0x005988AC
		public override void Interact(InteractionResult interactionResult)
		{
			switch (interactionResult.InteractionType)
			{
			case EInteractionType.Open:
				if (this.DoorState != EDoorState.Locked)
				{
					this.Open();
					return;
				}
				break;
			case EInteractionType.Close:
				base.Close();
				return;
			case EInteractionType.Unlock:
				if (((KeyInteractionResultClass)interactionResult).Succeed)
				{
					base.Unlock();
					return;
				}
				break;
			case EInteractionType.Breach:
				this.KickOpen(false);
				break;
			default:
				return;
			}
		}

		// Token: 0x0600E181 RID: 57729 RVA: 0x0059A70C File Offset: 0x0059890C
		public override WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			Vector3 interactionPosition = this.GetInteractionPosition(yourPosition);
			int animationId;
			if (this.DoorState == EDoorState.Locked)
			{
				animationId = (int)this.DoorKeyOpenInteraction;
			}
			else
			{
				animationId = this.CalculateInteractionIndex(yourPosition);
			}
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = interactionPosition,
				Grip = this.GetClosestGrip(yourPosition),
				AnimationId = animationId,
				ViewTarget = this.GetViewDirection(yourPosition),
				Snap = ((this.DoorState & this.Snap) > EDoorState.None),
				InitialState = this.DoorState,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTarget
			};
		}

		// Token: 0x0600E182 RID: 57730 RVA: 0x0059A7A0 File Offset: 0x005989A0
		public override int CalculateInteractionIndex(Vector3 playerPosition)
		{
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			Vector3 vector3 = playerPosition - base.transform.position;
			if (this.DoorState == EDoorState.Shut)
			{
				vector = base.GetDoorRotation(this.GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				UnityEngine.Debug.DrawRay(base.transform.position, vector, Color.red, 5f);
				vector2 = base.GetDoorRotation(this.GetAngle(EDoorState.Open)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				UnityEngine.Debug.DrawRay(base.transform.position, vector2, Color.green, 5f);
			}
			else if (this.DoorState == EDoorState.Open)
			{
				vector = base.GetDoorRotation(-this.GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				UnityEngine.Debug.DrawRay(base.transform.position, vector, Color.red, 5f);
				vector2 = base.GetDoorRotation(-this.GetAngle(EDoorState.Open)) * WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
				UnityEngine.Debug.DrawRay(base.transform.position, vector2, Color.green, 5f);
			}
			Vector3 a = Vector3.Project(vector3, vector);
			Vector3 b = Vector3.Project(vector2, vector);
			Vector3 vector4 = a - vector3;
			Vector3 rhs = vector2 - b;
			ref Vector3 ptr = Vector3.Cross(vector, vector4);
			float num = Vector3.Dot(vector4, rhs);
			if (ptr.y > 0f)
			{
				if (this.DoorState == EDoorState.Shut)
				{
					if (num <= 0f)
					{
						return 26;
					}
					return 27;
				}
				else
				{
					if (num <= 0f)
					{
						return 28;
					}
					return 25;
				}
			}
			else if (this.DoorState == EDoorState.Shut)
			{
				if (num <= 0f)
				{
					return 24;
				}
				return 27;
			}
			else
			{
				if (num <= 0f)
				{
					return 28;
				}
				return 23;
			}
		}

		// Token: 0x0600E183 RID: 57731 RVA: 0x0059A974 File Offset: 0x00598B74
		public void FailBreach(Vector3 yourPosition)
		{
			if (this.HitEffect != null)
			{
				this.HitEffect.Play();
			}
			if (this.HitClip != null)
			{
				base.PlaySoundAtPoint(this.GetSoundPos(), this.HitClip, BetterAudio.AudioSourceGroupType.InteractiveObjects, this._hitSoundRolloff, 1f);
			}
			base.StartCoroutine(this.method_5());
		}

		// Token: 0x0600E184 RID: 57732 RVA: 0x0020E073 File Offset: 0x0020C273
		public IEnumerator method_5()
		{
			Door.Class2671 @class = new Door.Class2671(0);
			@class.door_0 = this;
			return @class;
		}

		// Token: 0x0600E185 RID: 57733 RVA: 0x0020E082 File Offset: 0x0020C282
		public override void SetInitialSyncState(WorldInteractiveObject.WorldInteractiveDataPacketStruct info)
		{
			if (!this.IsBroken && info.IsBroken)
			{
				this.IsBroken = true;
				if (this.brokenDoor_0 != null)
				{
					this.brokenDoor_0.BreachQuick();
				}
			}
			base.SetInitialSyncState(info);
		}

		// Token: 0x0600E186 RID: 57734 RVA: 0x0059A9D4 File Offset: 0x00598BD4
		public override void SyncInteractState(WorldInteractiveObject.WorldInteractiveDataPacketStruct info)
		{
			if ((info.State & 16) != 0)
			{
				if (this._interaction.ResultState != EDoorState.Breaching)
				{
					if (this.CanStartInteraction(EDoorState.Breaching, false))
					{
						if ((info.State & 8) != 0)
						{
							base.LockForInteraction();
							this.KickOpen(true);
							return;
						}
						this.DoorState = EDoorState.Open;
						this.CurrentAngle = this.GetAngle(EDoorState.Breaching);
						return;
					}
				}
				else
				{
					this._interaction.IsConfirmed = true;
				}
				return;
			}
			base.SyncInteractState(info);
		}

		// Token: 0x0600E187 RID: 57735 RVA: 0x0020E0BB File Offset: 0x0020C2BB
		public void KickOpen(bool confirmed)
		{
			this.KickOpen(base.transform.position, confirmed);
		}

		// Token: 0x0600E188 RID: 57736 RVA: 0x0059AA48 File Offset: 0x00598C48
		public void KickOpen(Vector3 yourPosition, bool confirmed = false)
		{
			if (this._interaction.ResultState == EDoorState.Breaching && !this._interaction.Break)
			{
				return;
			}
			this._interaction.InitSmoothOpen(EDoorState.Breaching, this.CloseAngle, this.OpenAngle, this.KickCurve, false);
			this._interaction.IsConfirmed = confirmed;
			base.StartCoroutine(this.SmoothDoorOpenCoroutine(EDoorState.Open, true, 1f));
			this.IsBroken = true;
			if (this.brokenDoor_0 != null)
			{
				this.brokenDoor_0.Breach(yourPosition);
			}
			if (this.BreachSound != null)
			{
				base.PlaySoundAtPoint(this.GetSoundPos(), this.BreachSound, BetterAudio.AudioSourceGroupType.InteractiveObjects, this._breachSoundRolloff, 1f);
			}
			if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.IsLocalGame())
			{
				GlobalEventHandlerClass.CreateEvent<InteractiveObjectInteractionResultEvent>().Invoke(this, EDoorState.Open);
			}
		}

		// Token: 0x0600E189 RID: 57737 RVA: 0x0059AB1C File Offset: 0x00598D1C
		public override float GetAngle(EDoorState state)
		{
			if (state == EDoorState.Breaching)
			{
				return this.KickCurve[this.KickCurve.length - 1].value * this.OpenAngle;
			}
			return base.GetAngle(state);
		}

		// Token: 0x0600E18A RID: 57738 RVA: 0x0059AB60 File Offset: 0x00598D60
		public void Start()
		{
			bool flag = this.AIEditorPosibleState();
			if (this.Operatable && flag)
			{
				if (this.Obstacle == null)
				{
					this.Obstacle = this.FindSelfObstalce();
				}
				if (this.Obstacle != null)
				{
					this.Obstacle.enabled = true;
					this.Obstacle.carving = false;
				}
				this.brokenDoor_0 = base.transform.parent.GetComponentInChildren<BrokenDoor>(true);
				if (this.brokenDoor_0 != null)
				{
					this.brokenDoor_0.Init();
				}
				return;
			}
		}

		// Token: 0x0600E18B RID: 57739 RVA: 0x0020E0CF File Offset: 0x0020C2CF
		public bool AIEditorPosibleState()
		{
			return this.DoorState == EDoorState.Open || this.DoorState == EDoorState.Shut;
		}

		// Token: 0x0600E18C RID: 57740 RVA: 0x0059ABEC File Offset: 0x00598DEC
		public WorldInteractiveObject.GStruct436 GetBreakInParameters(Vector3 yourPosition)
		{
			Vector3 interactionPosition = this.method_6(yourPosition);
			Vector3 viewDirection = this.GetViewDirection(yourPosition);
			Vector3 vector = WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform) * 0.5f + base.transform.position;
			viewDirection.x = vector.x;
			viewDirection.z = vector.z;
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = interactionPosition,
				Grip = null,
				AnimationId = 0,
				ViewTarget = viewDirection,
				Snap = ((this.DoorState & this.Snap) > EDoorState.None),
				InitialState = this.DoorState,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTargetWithZeroPitch
			};
		}

		// Token: 0x0600E18D RID: 57741 RVA: 0x0020E0E5 File Offset: 0x0020C2E5
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			if (this._interaction.ResultState != EDoorState.Breaching)
			{
				yield return new WaitForSeconds(0.5f);
			}
			yield return this.method_7(state, isLocalInteraction, 1f);
			yield break;
		}

		// Token: 0x0600E18E RID: 57742 RVA: 0x0059ACA4 File Offset: 0x00598EA4
		public Vector3 method_6(Vector3 yourPosition)
		{
			Vector3 rotationAxis = WorldInteractiveObject.GetRotationAxis(this.DoorForward, base.transform);
			Vector3 a = Vector3.Cross(rotationAxis, Vector3.up);
			Vector3 vector = base.transform.position + a * 1.3f + rotationAxis * 0.5f;
			vector.y = yourPosition.y;
			Vector3 vector2 = base.transform.position - a * 1.3f + rotationAxis * 0.5f;
			vector2.y = yourPosition.y;
			if (Vector3.Distance(vector, yourPosition) >= Vector3.Distance(vector2, yourPosition))
			{
				return vector2;
			}
			return vector;
		}

		// Token: 0x0600E18F RID: 57743 RVA: 0x0059AD54 File Offset: 0x00598F54
		public NavMeshObstacle FindSelfObstalce()
		{
			List<NavMeshObstacle> list = new List<NavMeshObstacle>();
			GClass856.SearchTransform<NavMeshObstacle>(base.transform, list);
			if (list.Count == 1)
			{
				NavMeshObstacle navMeshObstacle = list[0];
				if (navMeshObstacle.GetComponent<Door>() != null)
				{
					return navMeshObstacle;
				}
			}
			return null;
		}

		// Token: 0x170026DD RID: 9949
		// (get) Token: 0x0600E190 RID: 57744 RVA: 0x0059AD98 File Offset: 0x00598F98
		public List<Collider> CollisionColliders
		{
			get
			{
				if (this.list_0 == null)
				{
					this.list_0 = new List<Collider>();
					foreach (Collider collider in base.gameObject.GetComponentsInChildren<Collider>())
					{
						if ((LayerMaskClass.PlayerStaticCollisionsMask & 1 << collider.gameObject.layer) != 0)
						{
							this.list_0.Add(collider);
						}
					}
				}
				return this.list_0;
			}
		}

		// Token: 0x0600E191 RID: 57745 RVA: 0x0059AE08 File Offset: 0x00599008
		public override WorldInteractiveObject.WorldInteractiveDataPacketStruct GetStatusInfo(bool solidState = false)
		{
			WorldInteractiveObject.WorldInteractiveDataPacketStruct statusInfo = base.GetStatusInfo(false);
			statusInfo.IsBroken = this.IsBroken;
			return statusInfo;
		}

		// Token: 0x0600E192 RID: 57746 RVA: 0x0059AE2C File Offset: 0x0059902C
		public override Vector3 GetSoundPos()
		{
			Vector3 soundPos = base.GetSoundPos();
			Player myPlayer = GamePlayerOwner.MyPlayer;
			Vector3 vector = base.transform.TransformPoint(this.viewTarget1);
			if (!(myPlayer == null) && myPlayer.HealthController.IsAlive)
			{
				return soundPos + (myPlayer.PlayerColliderPointOnCenterAxis(0.5f) - vector).normalized / 2f;
			}
			return vector;
		}

		// Token: 0x0600E194 RID: 57748 RVA: 0x0020E102 File Offset: 0x0020C302
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_7(EDoorState state, bool isLocalInteraction, float speed)
		{
			return base.SmoothDoorOpenCoroutine(state, isLocalInteraction, speed);
		}

		// Token: 0x0400AA3D RID: 43581
		private BrokenDoor brokenDoor_0;

		// Token: 0x0400AA3E RID: 43582
		public AudioClip HitClip;

		// Token: 0x0400AA3F RID: 43583
		public AudioClip BreachSound;

		// Token: 0x0400AA40 RID: 43584
		[SerializeField]
		private int _hitSoundRolloff = 40;

		// Token: 0x0400AA41 RID: 43585
		[SerializeField]
		private int _breachSoundRolloff = 60;

		// Token: 0x0400AA42 RID: 43586
		[Space]
		public bool IsBroken;

		// Token: 0x0400AA43 RID: 43587
		public bool CanBeBreached = true;

		// Token: 0x0400AA44 RID: 43588
		public bool CanInteractWithBreach = true;

		// Token: 0x0400AA45 RID: 43589
		[Space(10f)]
		[GAttribute9]
		public AnimationCurve KickCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 1f, 1f),
			new Keyframe(0.5f, 1f, 1f, 1f)
		});

		// Token: 0x0400AA46 RID: 43590
		public ParticleSystem HitEffect;

		// Token: 0x0400AA47 RID: 43591
		[SerializeField]
		private OcclusionPortal _occlusionPortal;

		// Token: 0x0400AA48 RID: 43592
		private List<Collider> list_0;
	}
}
