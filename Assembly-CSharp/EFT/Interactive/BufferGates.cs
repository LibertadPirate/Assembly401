using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CA5 RID: 7333
	public class BufferGates : Switch
	{
		// Token: 0x170026AF RID: 9903
		// (get) Token: 0x0600E046 RID: 57414 RVA: 0x0020D3E7 File Offset: 0x0020B5E7
		public bool Boolean_0
		{
			get
			{
				return this.float_0 >= 1f;
			}
		}

		// Token: 0x0600E047 RID: 57415 RVA: 0x0020D3F9 File Offset: 0x0020B5F9
		public override void ProcessAngleAsShift(float value)
		{
			if (this._interaction.ResultState == EDoorState.Open)
			{
				this.method_7();
				return;
			}
			if (this._interaction.ResultState == EDoorState.Shut)
			{
				this.method_8();
			}
		}

		// Token: 0x0600E048 RID: 57416 RVA: 0x005965E4 File Offset: 0x005947E4
		public override void DoorStateChanged(EDoorState newState)
		{
			if (this.DoorState == EDoorState.Open)
			{
				this.DoorState = EDoorState.Shut;
			}
			if (this.DoorState == EDoorState.Shut)
			{
				this.gatePartsDisabler.ToggleCheck(false);
				if (this._interaction != null && this._interaction.ProgressTime < this._interaction.Duration)
				{
					base.transform.localPosition = this.ShutPosition;
				}
			}
		}

		// Token: 0x0600E049 RID: 57417 RVA: 0x0020D424 File Offset: 0x0020B624
		public override void InitializeSmoothOpenInteraction(EDoorState state, bool confirmed)
		{
			this._interaction.InitSmoothOpen(state, this.CurrentAngle, this.GetAngle(state), (state == EDoorState.Open) ? this._gatesMovementCurve : this._gatesCloseMovementCurve, confirmed);
			this.gatePartsDisabler.ToggleCheck(true);
		}

		// Token: 0x0600E04A RID: 57418 RVA: 0x0020D45E File Offset: 0x0020B65E
		public override bool CanStartInteraction(EDoorState state, bool logFalse = false)
		{
			return this.DoorState != state;
		}

		// Token: 0x0600E04B RID: 57419 RVA: 0x00596648 File Offset: 0x00594848
		public void method_7()
		{
			this.float_0 = this._gatesMovementCurve.Evaluate(this._interaction.ProgressTime);
			if (this.float_1 > this.float_0)
			{
				if (this.float_0 <= this._curveValueOnStartAutoClosing)
				{
					this.method_10();
				}
			}
			else
			{
				this.method_9();
			}
			this.float_1 = this.float_0;
			base.transform.localPosition = Vector3.Lerp(this.ShutPosition, this.OpenPosition, this.float_0);
		}

		// Token: 0x0600E04C RID: 57420 RVA: 0x005966CC File Offset: 0x005948CC
		public void method_8()
		{
			this.method_10();
			this.float_0 = 0f;
			float t = this._gatesCloseMovementCurve.Evaluate(this._interaction.ProgressTime);
			base.transform.localPosition = Vector3.Lerp(this.OpenPosition, this.ShutPosition, t);
		}

		// Token: 0x0600E04D RID: 57421 RVA: 0x00596720 File Offset: 0x00594920
		public void method_9()
		{
			BetterAudio betterAudio;
			if (!this.bool_0 && MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
			{
				this.bool_0 = true;
				this.bool_1 = false;
				BetterSource betterSource = betterAudio.PlayAtPoint(base.transform.position, this._gatesOpenSound, BetterAudio.AudioSourceGroupType.InteractiveObjects, 50, 1.1f, EOcclusionTest.None, null, true, true, true, true);
				if (betterSource != null)
				{
					this.ProcessOcclusion(betterSource, base.transform.position);
				}
			}
		}

		// Token: 0x0600E04E RID: 57422 RVA: 0x00596790 File Offset: 0x00594990
		public void method_10()
		{
			BetterAudio betterAudio;
			if (!this.bool_1 && MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
			{
				this.bool_1 = true;
				this.bool_0 = false;
				BetterSource betterSource = betterAudio.PlayAtPoint(base.transform.position, this._gatesCloseSound, BetterAudio.AudioSourceGroupType.InteractiveObjects, 50, 1f, EOcclusionTest.None, null, true, true, true, true);
				if (betterSource != null)
				{
					this.ProcessOcclusion(betterSource, base.transform.position);
				}
			}
		}

		// Token: 0x0400A96E RID: 43374
		[SerializeField]
		private AnimationCurve _gatesMovementCurve;

		// Token: 0x0400A96F RID: 43375
		[SerializeField]
		private AnimationCurve _gatesCloseMovementCurve;

		// Token: 0x0400A970 RID: 43376
		[SerializeField]
		private GameObjectsToggleByDistance gatePartsDisabler;

		// Token: 0x0400A971 RID: 43377
		[SerializeField]
		private AudioClip _gatesOpenSound;

		// Token: 0x0400A972 RID: 43378
		[SerializeField]
		private AudioClip _gatesCloseSound;

		// Token: 0x0400A973 RID: 43379
		[SerializeField]
		private float _curveValueOnStartAutoClosing = 0.86f;

		// Token: 0x0400A974 RID: 43380
		private float float_0;

		// Token: 0x0400A975 RID: 43381
		private float float_1;

		// Token: 0x0400A976 RID: 43382
		private bool bool_0;

		// Token: 0x0400A977 RID: 43383
		private bool bool_1;
	}
}
