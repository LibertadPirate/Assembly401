using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.NextObservedPlayer
{
	// Token: 0x020017AF RID: 6063
	public class ObservedPlayerMovementContext : MonoBehaviour
	{
		// Token: 0x17001E66 RID: 7782
		// (get) Token: 0x0600BF86 RID: 49030 RVA: 0x001F6F80 File Offset: 0x001F5180
		// (set) Token: 0x0600BF87 RID: 49031 RVA: 0x001F6F88 File Offset: 0x001F5188
		public ICharacterController ObserverCharacterController { get; set; }

		// Token: 0x17001E67 RID: 7783
		// (get) Token: 0x0600BF88 RID: 49032 RVA: 0x001F6F91 File Offset: 0x001F5191
		// (set) Token: 0x0600BF89 RID: 49033 RVA: 0x001F6F99 File Offset: 0x001F5199
		public MovementInfoPacketStruct CurrentPacket { get; set; }

		// Token: 0x17001E68 RID: 7784
		// (get) Token: 0x0600BF8A RID: 49034 RVA: 0x001F6FA2 File Offset: 0x001F51A2
		// (set) Token: 0x0600BF8B RID: 49035 RVA: 0x001F6FAA File Offset: 0x001F51AA
		public Vector2 Rotation
		{
			get
			{
				return this.vector2_0;
			}
			set
			{
				this.vector2_0 = value;
				this.ApplyRotation(Quaternion.AngleAxis(this.vector2_0.x, Vector3.up));
			}
		}

		// Token: 0x17001E69 RID: 7785
		// (get) Token: 0x0600BF8C RID: 49036 RVA: 0x001F6FCE File Offset: 0x001F51CE
		// (set) Token: 0x0600BF8D RID: 49037 RVA: 0x001F6FD6 File Offset: 0x001F51D6
		public EPlayerState CurrentState { get; set; }

		// Token: 0x17001E6A RID: 7786
		// (get) Token: 0x0600BF8E RID: 49038 RVA: 0x001F6FDF File Offset: 0x001F51DF
		// (set) Token: 0x0600BF8F RID: 49039 RVA: 0x001F6FE7 File Offset: 0x001F51E7
		public EPlayerState PreviousState { get; set; }

		// Token: 0x0600BF90 RID: 49040 RVA: 0x0053A1F4 File Offset: 0x005383F4
		public void Initialize(BifacialTransform playerTransform, ICharacterController characterController, PlayerAnimator animator)
		{
			this.ObserverCharacterController = characterController;
			this.bifacialTransform_0 = playerTransform;
			this.CurrentPacket = default(MovementInfoPacketStruct);
			this._playerAnimator = animator;
			if (this.CurrentState != this.CurrentPacket.EPlayerState)
			{
				this.PreviousState = this.CurrentState;
				this.CurrentState = this.CurrentPacket.EPlayerState;
			}
		}

		// Token: 0x0600BF91 RID: 49041 RVA: 0x001F6FF0 File Offset: 0x001F51F0
		public void ApplyRotation(Quaternion rotation)
		{
			this.bifacialTransform_0.rotation = rotation;
			this.UpdateAnimatorRotationParameters();
		}

		// Token: 0x0600BF92 RID: 49042 RVA: 0x0053A258 File Offset: 0x00538458
		public virtual void UpdateAnimatorRotationParameters()
		{
			this.float_0 = Mathf.DeltaAngle(360f + this.bifacialTransform_0.eulerAngles.y, 360f + this.Rotation.x);
			this.PlayerAnimatorSetDeltaRotation(this.float_0);
			this.PlayerAnimatorSetAimAngle(this.Rotation.y);
		}

		// Token: 0x0600BF93 RID: 49043 RVA: 0x001F7004 File Offset: 0x001F5204
		public virtual void PlayerAnimatorSetAimAngle(float movementContextPitch)
		{
			this._playerAnimator.SetAimAngle(movementContextPitch);
		}

		// Token: 0x0600BF94 RID: 49044 RVA: 0x001F7012 File Offset: 0x001F5212
		public virtual void PlayerAnimatorSetDeltaRotation(float movementContextPitch)
		{
			this._playerAnimator.SetDeltaRotation(movementContextPitch);
		}

		// Token: 0x04009861 RID: 39009
		[CompilerGenerated]
		private ICharacterController icharacterController_0;

		// Token: 0x04009862 RID: 39010
		[CompilerGenerated]
		private MovementInfoPacketStruct movementInfoPacketStruct;

		// Token: 0x04009863 RID: 39011
		protected PlayerAnimator _playerAnimator;

		// Token: 0x04009864 RID: 39012
		[CompilerGenerated]
		private EPlayerState eplayerState_0;

		// Token: 0x04009865 RID: 39013
		[CompilerGenerated]
		private EPlayerState eplayerState_1;

		// Token: 0x04009866 RID: 39014
		private Vector2 vector2_0;

		// Token: 0x04009867 RID: 39015
		private float float_0;

		// Token: 0x04009868 RID: 39016
		private BifacialTransform bifacialTransform_0;
	}
}
