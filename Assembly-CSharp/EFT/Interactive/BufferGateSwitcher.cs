using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.BufferZone;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CA6 RID: 7334
	public class BufferGateSwitcher : Switch
	{
		// Token: 0x170026B0 RID: 9904
		// (get) Token: 0x0600E050 RID: 57424 RVA: 0x0020D47F File Offset: 0x0020B67F
		public bool Interactable
		{
			get
			{
				return this.bufferInnerZone_0.IsZoneAvailableForInteractions;
			}
		}

		// Token: 0x170026B1 RID: 9905
		// (get) Token: 0x0600E051 RID: 57425 RVA: 0x0020D48C File Offset: 0x0020B68C
		public EDoorState BufferGatesState
		{
			get
			{
				return this.bufferGates_0.DoorState;
			}
		}

		// Token: 0x140003AE RID: 942
		// (add) Token: 0x0600E052 RID: 57426 RVA: 0x00596800 File Offset: 0x00594A00
		// (remove) Token: 0x0600E053 RID: 57427 RVA: 0x00596838 File Offset: 0x00594A38
		public event Action<EInteractionType, bool, IPlayer> OnIntercatWithSwitch
		{
			[CompilerGenerated]
			add
			{
				Action<EInteractionType, bool, IPlayer> action = this.action_0;
				Action<EInteractionType, bool, IPlayer> action2;
				do
				{
					action2 = action;
					Action<EInteractionType, bool, IPlayer> value2 = (Action<EInteractionType, bool, IPlayer>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EInteractionType, bool, IPlayer>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EInteractionType, bool, IPlayer> action = this.action_0;
				Action<EInteractionType, bool, IPlayer> action2;
				do
				{
					action2 = action;
					Action<EInteractionType, bool, IPlayer> value2 = (Action<EInteractionType, bool, IPlayer>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EInteractionType, bool, IPlayer>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600E054 RID: 57428 RVA: 0x0020D499 File Offset: 0x0020B699
		public void SetUpReferences(BufferZoneContainer bufferZoneContainer)
		{
			this.bufferGates_0 = bufferZoneContainer.Gates;
			this.bufferInnerZone_0 = bufferZoneContainer.InnerZone;
		}

		// Token: 0x0600E055 RID: 57429 RVA: 0x0020D4B3 File Offset: 0x0020B6B3
		public void SetNextInteractionWithoutSound()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600E056 RID: 57430 RVA: 0x0020D4BC File Offset: 0x0020B6BC
		public override bool CanStartInteraction(EDoorState state, bool logFalse = false)
		{
			return this.DoorState != state;
		}

		// Token: 0x0600E057 RID: 57431 RVA: 0x0020D4CA File Offset: 0x0020B6CA
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			yield return this.method_8(state, isLocalInteraction, speed);
			if (this.Delay > 0f)
			{
				yield return new WaitForSeconds(this.Delay);
			}
			if (this._isOpeningEntranceGates && !this.Interactable)
			{
				if (base.InteractingPlayer != null && base.InteractingPlayer.IsYourPlayer)
				{
					BufferZoneControllerClass.Instance.ShowGateNotAvailableNotification();
				}
				this.method_7(false);
				yield break;
			}
			EInteractionType einteractionType = EInteractionType.Open;
			if (this.bufferGates_0.DoorState == EDoorState.Interacting)
			{
				if (!this.bufferGates_0.Boolean_0)
				{
					this.method_7(false);
					yield break;
				}
				if (this.iplayer_0 != null && base.InteractingPlayer != this.iplayer_0)
				{
					this.method_7(false);
					yield break;
				}
				einteractionType = EInteractionType.Close;
			}
			if (this._isOpeningEntranceGates && isLocalInteraction)
			{
				BufferAccessStatusType bufferAccessStatusType;
				if (base.InteractingPlayer != null && !BufferZoneControllerClass.Instance.IsPlayerCanAccessBufferZone(base.InteractingPlayer.ProfileId, out bufferAccessStatusType))
				{
					if (base.InteractingPlayer.IsYourPlayer)
					{
						if (bufferAccessStatusType == BufferAccessStatusType.UnavailableByTime)
						{
							BufferZoneControllerClass.Instance.ShowUsageTimeEndedNotification();
						}
						else if (bufferAccessStatusType == BufferAccessStatusType.UnavailableByAccess)
						{
							BufferZoneControllerClass.Instance.ShowAccessDeniedNotification();
						}
					}
					this.method_7(false);
					yield break;
				}
				if (this.bufferInnerZone_0.HasCustomer && (base.InteractingPlayer == null || !this.bufferInnerZone_0.IsPlayerInZone(base.InteractingPlayer)))
				{
					if (base.InteractingPlayer.IsYourPlayer && einteractionType == EInteractionType.Open)
					{
						BufferZoneControllerClass.Instance.ShowAlreadyHaveCustomersNotification();
					}
					this.method_7(false);
					yield break;
				}
			}
			if (this.bufferGates_0.DoorState == EDoorState.Locked)
			{
				this.method_7(false);
				yield break;
			}
			if (einteractionType == EInteractionType.Open && isLocalInteraction)
			{
				this.bufferInnerZone_0.AllowCustomerPassFilter(base.InteractingPlayer, true);
			}
			Action<EInteractionType, bool, IPlayer> action = this.action_0;
			if (action != null)
			{
				action(einteractionType, this._isOpeningEntranceGates, base.InteractingPlayer);
			}
			if (einteractionType == EInteractionType.Open)
			{
				this.iplayer_0 = (isLocalInteraction ? base.InteractingPlayer : null);
			}
			this.method_7(true);
			if (!base.HasAuthority)
			{
				yield break;
			}
			this.bufferGates_0.LockForInteraction();
			this.bufferGates_0.Interact(new InteractionResult(einteractionType));
			yield break;
		}

		// Token: 0x0600E058 RID: 57432 RVA: 0x00596870 File Offset: 0x00594A70
		public void method_7(bool isSuccessful)
		{
			if (this.bool_0)
			{
				this.bool_0 = false;
				return;
			}
			IPlayer interactingPlayer = base.InteractingPlayer;
			bool flag = interactingPlayer == null || !interactingPlayer.IsYourPlayer;
			BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, isSuccessful ? this._successfulInteractionSound : this._rejectedInteractionSound, BetterAudio.AudioSourceGroupType.Collisions, 35, UnityEngine.Random.Range(0.8f, 1f), EOcclusionTest.None, null, true, false, true, true);
			if (flag && betterSource != null)
			{
				this.ProcessOcclusion(betterSource, base.transform.position);
			}
		}

		// Token: 0x0600E05A RID: 57434 RVA: 0x0020D4F6 File Offset: 0x0020B6F6
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_8(EDoorState state, bool isLocalInteraction, float speed)
		{
			return base.SmoothDoorOpenCoroutine(state, isLocalInteraction, speed);
		}

		// Token: 0x0400A978 RID: 43384
		[SerializeField]
		private bool _isOpeningEntranceGates;

		// Token: 0x0400A979 RID: 43385
		[SerializeField]
		private AudioClip _successfulInteractionSound;

		// Token: 0x0400A97A RID: 43386
		[SerializeField]
		private AudioClip _rejectedInteractionSound;

		// Token: 0x0400A97B RID: 43387
		private BufferGates bufferGates_0;

		// Token: 0x0400A97C RID: 43388
		private BufferInnerZone bufferInnerZone_0;

		// Token: 0x0400A97D RID: 43389
		private IPlayer iplayer_0;

		// Token: 0x0400A97E RID: 43390
		private bool bool_0;

		// Token: 0x0400A97F RID: 43391
		[CompilerGenerated]
		private Action<EInteractionType, bool, IPlayer> action_0;
	}
}
