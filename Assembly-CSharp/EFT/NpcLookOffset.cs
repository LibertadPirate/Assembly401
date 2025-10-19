using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012A3 RID: 4771
	public class NpcLookOffset : MonoBehaviour
	{
		// Token: 0x06009897 RID: 39063 RVA: 0x004C54FC File Offset: 0x004C36FC
		public void Awake()
		{
			this.int_6 = this._animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
			this.method_0();
			base.enabled = false;
		}

		// Token: 0x06009898 RID: 39064 RVA: 0x004C5530 File Offset: 0x004C3730
		public void method_0()
		{
			this.int_0 = Animator.StringToHash("lookX");
			this.int_1 = Animator.StringToHash("lookY");
			this.int_2 = Animator.StringToHash("lookXSpine");
			this.int_3 = Animator.StringToHash("lookYSpine");
			this.int_4 = Animator.StringToHash("offsetWeight");
			this.int_5 = Animator.StringToHash("GestureAnimTrigger");
		}

		// Token: 0x06009899 RID: 39065 RVA: 0x001DD49E File Offset: 0x001DB69E
		public void OnPlayerEnter(EftGamePlayerOwner playerOwner, Transform cameraTransform)
		{
			this.transform_0 = cameraTransform;
			base.enabled = true;
		}

		// Token: 0x0600989A RID: 39066 RVA: 0x001DD4AE File Offset: 0x001DB6AE
		public void OnPlayerExit()
		{
			base.enabled = false;
		}

		// Token: 0x0600989B RID: 39067 RVA: 0x001DD4B7 File Offset: 0x001DB6B7
		public void Update()
		{
			this.method_1();
			this.method_2();
			this._animator.SetFloat(this.int_4, this.float_1, this._gestureBlendSpeed, Time.deltaTime);
		}

		// Token: 0x0600989C RID: 39068 RVA: 0x004C55A0 File Offset: 0x004C37A0
		public void method_1()
		{
			if (this.transform_0 && this._spineTransform)
			{
				float value = Vector3.Dot(this.transform_0.forward, this._spineTransform.up);
				float value2 = Vector3.Dot(this.transform_0.forward, this._spineTransform.forward);
				this._animator.SetFloat(this.int_0, value2, this._degreesPerSecond, Time.deltaTime);
				this._animator.SetFloat(this.int_1, value, this._degreesPerSecond, Time.deltaTime);
				this._animator.SetFloat(this.int_2, value2, this._degreesPerSecondSpine, Time.deltaTime);
				this._animator.SetFloat(this.int_3, value, this._degreesPerSecondSpine, Time.deltaTime);
				return;
			}
		}

		// Token: 0x0600989D RID: 39069 RVA: 0x004C567C File Offset: 0x004C387C
		public void method_2()
		{
			if (this._animator.GetBool(this.int_5))
			{
				this.bool_0 = true;
			}
			if (this.bool_0)
			{
				if (this._animator.GetAnimatorTransitionInfo(0).fullPathHash != this.int_6)
				{
					this.float_1 = 1f;
				}
				AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.fullPathHash != this.int_6 && currentAnimatorStateInfo.normalizedTime > this._animThreshold)
				{
					this.bool_0 = false;
					return;
				}
			}
			else
			{
				this.float_1 = 0f;
			}
		}

		// Token: 0x04007CF5 RID: 31989
		[SerializeField]
		private Transform _spineTransform;

		// Token: 0x04007CF6 RID: 31990
		[SerializeField]
		private Animator _animator;

		// Token: 0x04007CF7 RID: 31991
		[Tooltip("Head turning speed")]
		[SerializeField]
		private float _degreesPerSecond = 90f;

		// Token: 0x04007CF8 RID: 31992
		[Tooltip("Spine turning speed")]
		[SerializeField]
		private float _degreesPerSecondSpine = 90f;

		// Token: 0x04007CF9 RID: 31993
		[Tooltip("Define percentage or current animState progress to fire the StopOffsetting trigger")]
		[SerializeField]
		[Range(0.2f, 1f)]
		private float _animThreshold = 0.75f;

		// Token: 0x04007CFA RID: 31994
		[SerializeField]
		private float _gestureBlendSpeed;

		// Token: 0x04007CFB RID: 31995
		private int int_0;

		// Token: 0x04007CFC RID: 31996
		private int int_1;

		// Token: 0x04007CFD RID: 31997
		private int int_2;

		// Token: 0x04007CFE RID: 31998
		private int int_3;

		// Token: 0x04007CFF RID: 31999
		private int int_4;

		// Token: 0x04007D00 RID: 32000
		private float float_0;

		// Token: 0x04007D01 RID: 32001
		private float float_1;

		// Token: 0x04007D02 RID: 32002
		private int int_5;

		// Token: 0x04007D03 RID: 32003
		private int int_6;

		// Token: 0x04007D04 RID: 32004
		private Transform transform_0;

		// Token: 0x04007D05 RID: 32005
		private bool bool_0;
	}
}
