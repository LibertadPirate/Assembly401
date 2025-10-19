using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CD7 RID: 7383
	public class KeycardDoor : Door
	{
		// Token: 0x0600E1C2 RID: 57794 RVA: 0x0059B1E0 File Offset: 0x005993E0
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
				base.StartCoroutine(this.method_8());
				return;
			case EInteractionType.Breach:
				base.KickOpen(false);
				break;
			default:
				return;
			}
		}

		// Token: 0x0600E1C3 RID: 57795 RVA: 0x0020E31D File Offset: 0x0020C51D
		public IEnumerator method_8()
		{
			DoorHandle handle = this.GetHandle();
			if (handle != null)
			{
				yield return handle.OpenCoroutine();
			}
			this.DoorState = base.FallbackState;
			yield return this.method_9(false);
			yield break;
		}

		// Token: 0x0600E1C4 RID: 57796 RVA: 0x0020E32C File Offset: 0x0020C52C
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			KeycardDoor.Class2675 @class = new KeycardDoor.Class2675(0);
			@class.keycardDoor_0 = this;
			@class.state = state;
			@class.isLocalInteraction = isLocalInteraction;
			@class.speed = speed;
			return @class;
		}

		// Token: 0x0600E1C5 RID: 57797 RVA: 0x0020E350 File Offset: 0x0020C550
		public override IEnumerator UnlockCoroutine()
		{
			DoorHandle handle = this.GetHandle();
			if (handle != null)
			{
				yield return handle.OpenCoroutine();
			}
			if (!this._openOnUnlock)
			{
				this.DoorState = EDoorState.Shut;
			}
			this.CurrentAngle = this.GetAngle(EDoorState.Shut);
			yield return this.method_9(true);
			if (this._openOnUnlock)
			{
				base.LockForInteraction();
				this.Interact(new InteractionResult(EInteractionType.Open));
			}
			yield break;
		}

		// Token: 0x0600E1C6 RID: 57798 RVA: 0x0020E35F File Offset: 0x0020C55F
		public IEnumerator method_9(bool success)
		{
			yield return new WaitForSeconds(0.5f);
			AudioClip audioClip = success ? this.GrantedBeep : this.DeniedBeep;
			if (audioClip != null)
			{
				Vector3 position = (this.gripPose_0 != null) ? this.gripPose_0.transform.position : base.transform.position;
				BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, audioClip, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, 15, 0.7f, EOcclusionTest.None, null, false);
				if (betterSource != null)
				{
					this.ProcessOcclusion(betterSource, position);
				}
			}
			if (!success)
			{
				InteractiveProxy[] proxies = this.Proxies;
				for (int i = 0; i < proxies.Length; i++)
				{
					proxies[i].StartFlicker();
				}
				yield break;
			}
			float seconds = (audioClip != null) ? audioClip.length : 0f;
			yield return new WaitForSeconds(seconds);
			Vector3 position2 = (this.gripPose_0 != null) ? this.gripPose_0.transform.position : base.transform.position;
			BetterSource betterSource2 = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position2, this.UnlockSound, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, 10, 0.7f, EOcclusionTest.None, null, false);
			if (betterSource2 != null)
			{
				this.ProcessOcclusion(betterSource2, position2);
			}
			yield break;
		}

		// Token: 0x0600E1C7 RID: 57799 RVA: 0x0059B24C File Offset: 0x0059944C
		public override void OnEnable()
		{
			base.OnEnable();
			foreach (InteractiveProxy interactiveProxy in this.Proxies)
			{
				this.Grips = this.Grips.Concat(interactiveProxy.Grips).ToArray<GripPose>();
			}
		}

		// Token: 0x0600E1C8 RID: 57800 RVA: 0x0059B294 File Offset: 0x00599494
		public DoorHandle GetHandle()
		{
			InteractiveProxy interactiveProxy = null;
			if (this.gripPose_0 != null)
			{
				interactiveProxy = this.Proxies.FirstOrDefault(new Func<InteractiveProxy, bool>(this.method_11));
			}
			if (interactiveProxy != null)
			{
				return interactiveProxy.Handle;
			}
			return this.Proxies[0].Handle;
		}

		// Token: 0x0600E1C9 RID: 57801 RVA: 0x0059B2E8 File Offset: 0x005994E8
		public override WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			if (this.DoorState != EDoorState.Locked)
			{
				return base.GetInteractionParameters(yourPosition);
			}
			this.gripPose_0 = this.GetClosestGrip(yourPosition);
			InteractiveProxy interactiveProxy = this.Proxies.FirstOrDefault(new Func<InteractiveProxy, bool>(this.method_12));
			DoorHandle handle = this.GetHandle();
			if (handle != null)
			{
				handle.DefPos();
			}
			if (interactiveProxy != null)
			{
				return new WorldInteractiveObject.GStruct436
				{
					InteractionPosition = interactiveProxy.GetInteractionPosition(yourPosition),
					Grip = this.GetClosestGrip(yourPosition),
					AnimationId = 38,
					ViewTarget = interactiveProxy.GetViewDirection(yourPosition),
					Snap = true,
					InitialState = this.DoorState,
					RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTarget
				};
			}
			return base.GetInteractionParameters(yourPosition);
		}

		// Token: 0x0600E1CA RID: 57802 RVA: 0x0059B3AC File Offset: 0x005995AC
		public override GStruct156<KeyInteractionResultClass> UnlockOperation(KeyComponent key, Player player, WorldInteractiveObject wio)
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
			bool flag = key.Template.KeyId == this.KeyId || (this._additionalKeys != null && this._additionalKeys.Contains(key.Template.KeyId));
			GStruct154<GClass3408> gstruct = default(GStruct154<GClass3408>);
			if (!flag)
			{
				return new KeyInteractionResultClass(key, null, false);
			}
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

		// Token: 0x0600E1CC RID: 57804 RVA: 0x0020E37D File Offset: 0x0020C57D
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_10(EDoorState state, bool isLocalInteraction, float speed)
		{
			return base.SmoothDoorOpenCoroutine(state, isLocalInteraction, speed);
		}

		// Token: 0x0600E1CD RID: 57805 RVA: 0x0020E388 File Offset: 0x0020C588
		[CompilerGenerated]
		public bool method_11(InteractiveProxy x)
		{
			return x.Grips.Contains(this.gripPose_0);
		}

		// Token: 0x0600E1CE RID: 57806 RVA: 0x0020E39B File Offset: 0x0020C59B
		[CompilerGenerated]
		public bool method_12(InteractiveProxy p)
		{
			return p.Grips.Contains(this.gripPose_0);
		}

		// Token: 0x0400AA63 RID: 43619
		[SerializeField]
		private string[] _additionalKeys;

		// Token: 0x0400AA64 RID: 43620
		[SerializeField]
		private bool _openOnUnlock;

		// Token: 0x0400AA65 RID: 43621
		[SerializeField]
		private bool _lockOnShut;

		// Token: 0x0400AA66 RID: 43622
		public AudioClip DeniedBeep;

		// Token: 0x0400AA67 RID: 43623
		public AudioClip GrantedBeep;

		// Token: 0x0400AA68 RID: 43624
		public AudioClip UnlockSound;

		// Token: 0x0400AA69 RID: 43625
		private GripPose gripPose_0;

		// Token: 0x0400AA6A RID: 43626
		public InteractiveProxy[] Proxies;
	}
}
