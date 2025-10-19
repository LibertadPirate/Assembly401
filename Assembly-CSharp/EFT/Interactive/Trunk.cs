using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF9 RID: 7417
	public class Trunk : WorldInteractiveObject
	{
		// Token: 0x17002721 RID: 10017
		// (get) Token: 0x0600E300 RID: 58112 RVA: 0x0020F01C File Offset: 0x0020D21C
		public override string TypeKey
		{
			get
			{
				return "trunk";
			}
		}

		// Token: 0x0600E301 RID: 58113 RVA: 0x0059FEF8 File Offset: 0x0059E0F8
		public override void Interact(InteractionResult interactionResult)
		{
			Trunk.Class2695 @class = new Trunk.Class2695();
			@class.interactionResult = interactionResult;
			@class.trunk_0 = this;
			this.StartBehaviourTimer(EFTHardSettings.Instance.DelayToOpenContainer, new Action(@class.method_0));
		}

		// Token: 0x0600E302 RID: 58114 RVA: 0x0059FF38 File Offset: 0x0059E138
		public override WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			Vector3 interactionPosition = this.GetInteractionPosition(yourPosition);
			int animationId;
			if (this.DoorState == EDoorState.Locked)
			{
				animationId = 29;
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

		// Token: 0x0600E303 RID: 58115 RVA: 0x0059FFC8 File Offset: 0x0059E1C8
		public override int CalculateInteractionIndex(Vector3 playerPosition)
		{
			int result = 0;
			if (this.DoorState == EDoorState.Shut)
			{
				result = (int)((this._openInteraction == EInteraction.None) ? EInteraction.ContainerOpenDefault : this._openInteraction);
			}
			else if (this.DoorState == EDoorState.Open)
			{
				result = (int)((this._closeInteraction == EInteraction.None) ? EInteraction.ContainerCloseDefault : this._closeInteraction);
			}
			return result;
		}

		// Token: 0x0600E304 RID: 58116 RVA: 0x005A0014 File Offset: 0x0059E214
		public override void ProcessOcclusion(BetterSource source, Vector3 position)
		{
			SpatialAudioSystem spatialAudioSystem;
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Exist(out spatialAudioSystem))
			{
				EOcclusionTest soundOcclusionTest = base.GetSoundOcclusionTest(position);
				spatialAudioSystem.ProcessSourceOcclusion(base.gameObject, source, soundOcclusionTest, 30000f, default(Vector3), true);
			}
		}

		// Token: 0x0400AB84 RID: 43908
		[Header("Interactions")]
		[SerializeField]
		private EInteraction _openInteraction;

		// Token: 0x0400AB85 RID: 43909
		[SerializeField]
		private EInteraction _closeInteraction;

		// Token: 0x02003365 RID: 13157
		[CompilerGenerated]
		public class Class2695
		{
			// Token: 0x0601481B RID: 83995 RVA: 0x006F0A18 File Offset: 0x006EEC18
			public void method_0()
			{
				switch (this.interactionResult.InteractionType)
				{
				case EInteractionType.Open:
					if (this.trunk_0.DoorState != EDoorState.Locked)
					{
						this.trunk_0.Open();
						return;
					}
					break;
				case EInteractionType.Close:
					this.trunk_0.Close();
					return;
				case EInteractionType.Unlock:
					if (((KeyInteractionResultClass)this.interactionResult).Succeed)
					{
						this.trunk_0.Unlock();
						return;
					}
					break;
				case EInteractionType.Breach:
					break;
				case EInteractionType.Lock:
					this.trunk_0.Lock();
					break;
				default:
					return;
				}
			}

			// Token: 0x0401129F RID: 70303
			public InteractionResult interactionResult;

			// Token: 0x040112A0 RID: 70304
			public Trunk trunk_0;
		}
	}
}
