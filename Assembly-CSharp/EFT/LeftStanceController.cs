using System;

namespace EFT
{
	// Token: 0x02001148 RID: 4424
	public class LeftStanceController
	{
		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060089F8 RID: 35320 RVA: 0x001D4131 File Offset: 0x001D2331
		// (set) Token: 0x060089F9 RID: 35321 RVA: 0x001D4139 File Offset: 0x001D2339
		public virtual bool LeftStance { get; set; }

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060089FA RID: 35322 RVA: 0x001D4142 File Offset: 0x001D2342
		// (set) Token: 0x060089FB RID: 35323 RVA: 0x001D414A File Offset: 0x001D234A
		public virtual bool LastAnimValue { get; set; }

		// Token: 0x060089FC RID: 35324 RVA: 0x001D4153 File Offset: 0x001D2353
		public LeftStanceController(Action<bool> setLeftStanceInPlayerAnimator, Action setLeftStanceInOneFrameInPlayerAnimator, Func<bool> canSetAnimatorLeftStanceToCacheValue)
		{
			this.SetLeftStanceInPlayerAnimator = setLeftStanceInPlayerAnimator;
			this.CanSetAnimatorLeftStanceToCacheValue = canSetAnimatorLeftStanceToCacheValue;
			this.SetLeftStanceInOneFrameInPlayerAnimator = setLeftStanceInOneFrameInPlayerAnimator;
		}

		// Token: 0x060089FD RID: 35325 RVA: 0x001D4170 File Offset: 0x001D2370
		public void ToggleLeftStance()
		{
			this.LeftStance = !this.LeftStance;
			if (!this.BlockChangeToLeftStanceFromBodyAction && this.AllowBodyChangeAnim)
			{
				this.SetLeftStanceInPlayerAnimator(this.LeftStance);
				this.LastAnimValue = this.LeftStance;
			}
		}

		// Token: 0x060089FE RID: 35326 RVA: 0x001D41AE File Offset: 0x001D23AE
		public void SetLeftStanceForce(bool value)
		{
			this.LeftStance = value;
			this.SetLeftStanceInPlayerAnimator(value);
		}

		// Token: 0x060089FF RID: 35327 RVA: 0x001D41C3 File Offset: 0x001D23C3
		public void DisableLeftStanceAnimFromBodyAction()
		{
			if (this.AllowBodyChangeAnim)
			{
				this.SetLeftStanceInPlayerAnimator(false);
				this.LastAnimValue = false;
			}
			else
			{
				this.LastBodyActionTypeRequest = LeftStanceController.ELeftStanceBodyActionType.DisableAnimLeftStance;
			}
			this.BlockChangeAnimationFromBodyAction();
		}

		// Token: 0x06008A00 RID: 35328 RVA: 0x001D41EF File Offset: 0x001D23EF
		public void DisableLeftStanceAnimFromHandsAction()
		{
			this.SetLeftStanceInPlayerAnimator(false);
			this.AllowBodyChangeAnim = false;
			this.AllowBodyChangeAnimOnUnblockFromBodyAction = false;
			this.LastAnimValue = false;
			this.BlockingLeftStanceOperationInProcess = true;
		}

		// Token: 0x06008A01 RID: 35329 RVA: 0x001D4219 File Offset: 0x001D2419
		public void DisableLeftStanceAnimFromOpenInventory()
		{
			this.SetLeftStanceInPlayerAnimator(false);
			this.AllowBodyChangeAnim = false;
			this.AllowBodyChangeAnimOnUnblockFromBodyAction = false;
			this.LastAnimValue = false;
		}

		// Token: 0x06008A02 RID: 35330 RVA: 0x001D423C File Offset: 0x001D243C
		public void UnblockChangeAnimationFromBodyAction()
		{
			this.BlockChangeToLeftStanceFromBodyAction = false;
			if (this.AllowBodyChangeAnimOnUnblockFromBodyAction)
			{
				this.AllowBodyChangeAnim = true;
			}
		}

		// Token: 0x06008A03 RID: 35331 RVA: 0x001D4254 File Offset: 0x001D2454
		public void BlockChangeAnimationFromBodyAction()
		{
			this.BlockChangeToLeftStanceFromBodyAction = true;
		}

		// Token: 0x06008A04 RID: 35332 RVA: 0x0049854C File Offset: 0x0049674C
		public void SetAnimatorLeftStanceToCacheFromBodyAction(bool forceInOneFrame = false)
		{
			if (!this.CanSetAnimatorLeftStanceToCacheValue())
			{
				return;
			}
			if (this.AllowBodyChangeAnim)
			{
				if (this.LeftStance && forceInOneFrame)
				{
					this.SetLeftStanceInOneFrameInPlayerAnimator();
				}
				else
				{
					this.SetLeftStanceInPlayerAnimator(this.LeftStance);
				}
				this.LastAnimValue = this.LeftStance;
			}
			else
			{
				this.LastBodyActionTypeRequest = LeftStanceController.ELeftStanceBodyActionType.SetToCacheValue;
			}
			this.UnblockChangeAnimationFromBodyAction();
		}

		// Token: 0x06008A05 RID: 35333 RVA: 0x001D425D File Offset: 0x001D245D
		public void SetAnimatorLeftStanceToCacheFromCloseInventory()
		{
			if (this.BlockingLeftStanceOperationInProcess)
			{
				return;
			}
			this.SetAnimatorLeftStanceToCacheFromHandsAction();
		}

		// Token: 0x06008A06 RID: 35334 RVA: 0x004985B4 File Offset: 0x004967B4
		public void SetAnimatorLeftStanceToCacheFromHandsAction()
		{
			if (!this.CanSetAnimatorLeftStanceToCacheValue())
			{
				return;
			}
			if (this.LastBodyActionTypeRequest != LeftStanceController.ELeftStanceBodyActionType.None)
			{
				if (this.LastBodyActionTypeRequest != LeftStanceController.ELeftStanceBodyActionType.SetToCacheValue)
				{
					if (this.LastBodyActionTypeRequest == LeftStanceController.ELeftStanceBodyActionType.DisableAnimLeftStance && !this.BlockChangeToLeftStanceFromBodyAction)
					{
						this.SetLeftStanceInPlayerAnimator(false);
						this.LastAnimValue = false;
						goto IL_6C;
					}
					goto IL_6C;
				}
			}
			if (!this.BlockChangeToLeftStanceFromBodyAction)
			{
				this.SetLeftStanceInPlayerAnimator(this.LeftStance);
				this.LastAnimValue = this.LeftStance;
			}
			IL_6C:
			if (this.BlockChangeToLeftStanceFromBodyAction)
			{
				this.AllowBodyChangeAnimOnUnblockFromBodyAction = true;
				return;
			}
			this.AllowBodyChangeAnim = true;
			this.LastBodyActionTypeRequest = LeftStanceController.ELeftStanceBodyActionType.None;
		}

		// Token: 0x06008A07 RID: 35335 RVA: 0x001D426E File Offset: 0x001D246E
		public void Clear()
		{
			this.LeftStance = false;
			this.SetLeftStanceInPlayerAnimator = null;
			this.CanSetAnimatorLeftStanceToCacheValue = null;
		}

		// Token: 0x040072C2 RID: 29378
		[NonSerialized]
		public Action<bool> SetLeftStanceInPlayerAnimator;

		// Token: 0x040072C3 RID: 29379
		[NonSerialized]
		public Action SetLeftStanceInOneFrameInPlayerAnimator;

		// Token: 0x040072C4 RID: 29380
		[NonSerialized]
		public Func<bool> CanSetAnimatorLeftStanceToCacheValue;

		// Token: 0x040072C5 RID: 29381
		[NonSerialized]
		public LeftStanceController.ELeftStanceBodyActionType LastBodyActionTypeRequest;

		// Token: 0x040072C6 RID: 29382
		[NonSerialized]
		public bool AllowBodyChangeAnim;

		// Token: 0x040072C7 RID: 29383
		[NonSerialized]
		public bool AllowBodyChangeAnimOnUnblockFromBodyAction;

		// Token: 0x040072C8 RID: 29384
		[NonSerialized]
		public bool BlockingLeftStanceOperationInProcess;

		// Token: 0x040072C9 RID: 29385
		[NonSerialized]
		public bool BlockChangeToLeftStanceFromBodyAction;

		// Token: 0x02002A1B RID: 10779
		public enum ELeftStanceBodyActionType
		{
			// Token: 0x0400EFA4 RID: 61348
			None,
			// Token: 0x0400EFA5 RID: 61349
			DisableAnimLeftStance,
			// Token: 0x0400EFA6 RID: 61350
			SetToCacheValue
		}
	}
}
