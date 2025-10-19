using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x020014A1 RID: 5281
	public class Turnstile : InteractiveShootingRange
	{
		// Token: 0x0600A98E RID: 43406 RVA: 0x004FBA94 File Offset: 0x004F9C94
		public override ActionsReturnClass InteractionStates(HideoutPlayerOwner owner)
		{
			ActionsReturnClass actionsReturnClass = base.InteractionStates(owner);
			if (this._opened)
			{
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = "Close",
					Action = new Action(this.Close)
				});
			}
			else
			{
				actionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = "Open",
					Action = new Action(this.Open)
				});
			}
			actionsReturnClass.SelectedAction = actionsReturnClass.Actions[0];
			return actionsReturnClass;
		}

		// Token: 0x0600A98F RID: 43407 RVA: 0x001E8E9F File Offset: 0x001E709F
		public void Awake()
		{
			this.float_0 = Quaternion.Angle(this.quaternion_0, this.quaternion_1);
		}

		// Token: 0x0600A990 RID: 43408 RVA: 0x004FBB20 File Offset: 0x004F9D20
		public void Open()
		{
			this._opened = true;
			float duration = this.method_1(base.transform.localRotation, this.quaternion_0);
			this.tween_0.Kill(false);
			this.tween_0 = base.transform.DOLocalRotate(this.quaternion_0.eulerAngles, duration, RotateMode.Fast).SetEase(Ease.Linear);
			base.SetStateUpdateTime();
		}

		// Token: 0x0600A991 RID: 43409 RVA: 0x004FBB84 File Offset: 0x004F9D84
		public void Close()
		{
			this._opened = false;
			float duration = this.method_1(base.transform.localRotation, this.quaternion_1);
			this.tween_0.Kill(false);
			this.tween_0 = base.transform.DOLocalRotate(this.quaternion_1.eulerAngles, duration, RotateMode.Fast).SetEase(Ease.Linear);
			base.SetStateUpdateTime();
		}

		// Token: 0x0600A992 RID: 43410 RVA: 0x001E8EB8 File Offset: 0x001E70B8
		public float method_1(Quaternion leftRotation, Quaternion rightRotation)
		{
			return Quaternion.Angle(leftRotation, rightRotation) / this.float_0 * this._duration;
		}

		// Token: 0x040088CF RID: 35023
		[Range(0f, 1f)]
		[SerializeField]
		private float _duration = 1f;

		// Token: 0x040088D0 RID: 35024
		[SerializeField]
		private bool _opened;

		// Token: 0x040088D1 RID: 35025
		private Quaternion quaternion_0 = Quaternion.Euler(0f, 0f, 90f);

		// Token: 0x040088D2 RID: 35026
		private Quaternion quaternion_1 = Quaternion.Euler(0f, 0f, 0f);

		// Token: 0x040088D3 RID: 35027
		private float float_0;

		// Token: 0x040088D4 RID: 35028
		private Tween tween_0;
	}
}
