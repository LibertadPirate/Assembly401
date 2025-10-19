using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF6 RID: 7414
	public class Switch : WorldInteractiveObject
	{
		// Token: 0x17002716 RID: 10006
		// (get) Token: 0x0600E2DB RID: 58075 RVA: 0x0020EEBA File Offset: 0x0020D0BA
		// (set) Token: 0x0600E2DC RID: 58076 RVA: 0x0059F874 File Offset: 0x0059DA74
		public override float CurrentAngle
		{
			get
			{
				return base.CurrentAngle;
			}
			set
			{
				if (this.DontAnimateRotation)
				{
					this._currentAngle = value;
				}
				else
				{
					base.CurrentAngle = value;
				}
				if (this.ShutPosition.sqrMagnitude > 0f || this.OpenPosition.sqrMagnitude > 0f)
				{
					this.ProcessAngleAsShift(value);
				}
			}
		}

		// Token: 0x17002717 RID: 10007
		// (get) Token: 0x0600E2DD RID: 58077 RVA: 0x0020EEC2 File Offset: 0x0020D0C2
		public bool HasAuthority
		{
			get
			{
				return !WorldInteractiveObject.InteractionShouldBeConfirmed;
			}
		}

		// Token: 0x17002718 RID: 10008
		// (get) Token: 0x0600E2DE RID: 58078 RVA: 0x0020EECC File Offset: 0x0020D0CC
		public override string TypeKey
		{
			get
			{
				return "switch";
			}
		}

		// Token: 0x17002719 RID: 10009
		// (get) Token: 0x0600E2DF RID: 58079 RVA: 0x0020EED3 File Offset: 0x0020D0D3
		public override AnimationCurve ProgressCurve
		{
			get
			{
				return this.CustomProgressCurve;
			}
		}

		// Token: 0x1700271A RID: 10010
		// (get) Token: 0x0600E2E0 RID: 58080 RVA: 0x0020EEDB File Offset: 0x0020D0DB
		public override float AngleSyncForSync
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x1700271B RID: 10011
		// (get) Token: 0x0600E2E1 RID: 58081 RVA: 0x0020EEE2 File Offset: 0x0020D0E2
		public override float MaxAllowedAngleDesync
		{
			get
			{
				return 10f;
			}
		}

		// Token: 0x0600E2E2 RID: 58082 RVA: 0x0059F8C4 File Offset: 0x0059DAC4
		public override void Interact(InteractionResult interactionResult)
		{
			switch (interactionResult.InteractionType)
			{
			case EInteractionType.Open:
				this.Open();
				return;
			case EInteractionType.Close:
				base.Close();
				return;
			case EInteractionType.Unlock:
				base.Unlock();
				return;
			case EInteractionType.Breach:
				break;
			case EInteractionType.Lock:
				base.Lock();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600E2E3 RID: 58083 RVA: 0x0020EEE9 File Offset: 0x0020D0E9
		public override void Open()
		{
			base.Open();
			this.method_5(Turnable.EState.On);
			base.StartCoroutine(this.method_4());
		}

		// Token: 0x0600E2E4 RID: 58084 RVA: 0x0020EF05 File Offset: 0x0020D105
		public IEnumerator method_4()
		{
			Switch.Class2693 @class = new Switch.Class2693(0);
			@class.switch_0 = this;
			return @class;
		}

		// Token: 0x0600E2E5 RID: 58085 RVA: 0x0020EF14 File Offset: 0x0020D114
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			yield return this.method_6(state, isLocalInteraction, speed);
			if (this.Delay > 0f)
			{
				yield return new WaitForSeconds(this.Delay);
			}
			if (state != EDoorState.Open)
			{
				yield break;
			}
			foreach (Switch.SwitchAndOperation switchAndOperation in this.NextSwitches)
			{
				if (switchAndOperation.Switch.DoorState != EDoorState.Interacting && (switchAndOperation.Operation != EInteractionType.Open || switchAndOperation.Switch.DoorState != EDoorState.Locked) && this.HasAuthority)
				{
					switchAndOperation.Switch.LockForInteraction();
					switchAndOperation.Switch.Interact(new InteractionResult(switchAndOperation.Operation));
				}
			}
			if (this.Door && this.Door.DoorState != EDoorState.Interacting)
			{
				if (this.Door.DoorState == EDoorState.Locked)
				{
					this.Door.DoorState = EDoorState.Shut;
				}
				this.Door.LockForInteraction();
				this.Door.Interact(new InteractionResult(this.Interaction));
			}
			if (this.ExfiltrationPoint != null && (this.ConditionStatus == null || this.ConditionStatus.Length < 1 || this.ConditionStatus.Contains(this.ExfiltrationPoint.Status)))
			{
				this.ExfiltrationPoint.ExternalSetStatus(this.TargetStatus, "");
			}
			this.method_5(Turnable.EState.On);
			yield break;
		}

		// Token: 0x0600E2E6 RID: 58086 RVA: 0x0059F910 File Offset: 0x0059DB10
		public void method_5(Turnable.EState state)
		{
			if (this.Lamps == null)
			{
				return;
			}
			foreach (LampController lampController in this.Lamps)
			{
				if (!(lampController == null) && lampController.LampState != Turnable.EState.Destroyed)
				{
					lampController.Switch(state);
				}
			}
		}

		// Token: 0x0600E2E7 RID: 58087 RVA: 0x0059F958 File Offset: 0x0059DB58
		public override WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = base.transform.position,
				Grip = null,
				AnimationId = 0,
				ViewTarget = this.GetViewDirection(yourPosition),
				Snap = ((this.DoorState & this.Snap) > EDoorState.None),
				InitialState = this.DoorState,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTarget
			};
		}

		// Token: 0x0600E2E8 RID: 58088 RVA: 0x0059F9CC File Offset: 0x0059DBCC
		public string GetTip()
		{
			if (this.PreviousSwitch == null)
			{
				return this.ExtractionZoneTip;
			}
			if (this.DoorState != EDoorState.Locked && (this.DoorState != EDoorState.Shut || this.Operatable) && this.PreviousSwitch.DoorState != EDoorState.Shut)
			{
				if (this.PreviousSwitch.DoorState != EDoorState.Interacting)
				{
					return this.ExtractionZoneTip;
				}
			}
			return this.PreviousSwitch.GetTip();
		}

		// Token: 0x0600E2E9 RID: 58089 RVA: 0x0020EF38 File Offset: 0x0020D138
		public virtual void ProcessAngleAsShift(float value)
		{
			base.transform.localPosition = Vector3.Lerp(this.ShutPosition, this.OpenPosition, value / this.OpenAngle);
		}

		// Token: 0x0600E2EA RID: 58090 RVA: 0x0059FA38 File Offset: 0x0059DC38
		public override void ProcessOcclusion(BetterSource source, Vector3 position)
		{
			SpatialAudioSystem spatialAudioSystem;
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Exist(out spatialAudioSystem))
			{
				EOcclusionTest soundOcclusionTest = base.GetSoundOcclusionTest(position);
				spatialAudioSystem.ProcessSourceOcclusion(source, soundOcclusionTest, base.GetSoundOcclusionOffset());
			}
		}

		// Token: 0x0600E2EC RID: 58092 RVA: 0x0020EF5E File Offset: 0x0020D15E
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_6(EDoorState state, bool isLocalInteraction, float speed)
		{
			return base.SmoothDoorOpenCoroutine(state, isLocalInteraction, speed);
		}

		// Token: 0x0400AB65 RID: 43877
		[Header("-------------  Switch -----------")]
		public bool DontAnimateRotation;

		// Token: 0x0400AB66 RID: 43878
		public string ContextMenuTip;

		// Token: 0x0400AB67 RID: 43879
		public float Delay;

		// Token: 0x0400AB68 RID: 43880
		[Header("Exfiltration Zone")]
		public ExfiltrationPoint ExfiltrationPoint;

		// Token: 0x0400AB69 RID: 43881
		public EExfiltrationStatus TargetStatus;

		// Token: 0x0400AB6A RID: 43882
		public EExfiltrationStatus[] ConditionStatus;

		// Token: 0x0400AB6B RID: 43883
		public string ExtractionZoneTip;

		// Token: 0x0400AB6C RID: 43884
		[Header("Other Switches")]
		public Switch.SwitchAndOperation[] NextSwitches;

		// Token: 0x0400AB6D RID: 43885
		public Switch PreviousSwitch;

		// Token: 0x0400AB6E RID: 43886
		public bool AutoTurnOff;

		// Token: 0x0400AB6F RID: 43887
		public int AutoTurnOffSecondsDelay;

		// Token: 0x0400AB70 RID: 43888
		[Header("Door")]
		public Door Door;

		// Token: 0x0400AB71 RID: 43889
		public EInteractionType Interaction;

		// Token: 0x0400AB72 RID: 43890
		[Header("Lamps")]
		public LampController[] Lamps;

		// Token: 0x0400AB73 RID: 43891
		[Header("Curve is played 1.5x faster. Consider!")]
		public AnimationCurve CustomProgressCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x0400AB74 RID: 43892
		public Vector3 ShutPosition;

		// Token: 0x0400AB75 RID: 43893
		public Vector3 OpenPosition;

		// Token: 0x02003362 RID: 13154
		[Serializable]
		public class SwitchAndOperation
		{
			// Token: 0x04011294 RID: 70292
			public Switch Switch;

			// Token: 0x04011295 RID: 70293
			public EInteractionType Operation;
		}
	}
}
