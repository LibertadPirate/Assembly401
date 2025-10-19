using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.StreamingAnimatorSystem
{
	// Token: 0x020015CA RID: 5578
	[RequireComponent(typeof(Animator))]
	public class StreamingAnimator : MonoBehaviour, GInterface280
	{
		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x0600B074 RID: 45172 RVA: 0x001ED6A2 File Offset: 0x001EB8A2
		public AnimatorControllerParameter[] RecipientParameters
		{
			get
			{
				return this._recipientAnimator.parameters;
			}
		}

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x0600B075 RID: 45173 RVA: 0x001ED6AF File Offset: 0x001EB8AF
		public RuntimeAnimatorController RecipientController
		{
			get
			{
				return this._recipientAnimator.runtimeAnimatorController;
			}
		}

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x0600B076 RID: 45174 RVA: 0x001ED6BC File Offset: 0x001EB8BC
		public GInterface137[] EventBehaviours
		{
			get
			{
				return this._recipientAnimator.GetBehaviours<StateMachineBehaviour>().OfType<GInterface137>().ToArray<GInterface137>();
			}
		}

		// Token: 0x0600B077 RID: 45175 RVA: 0x00514D28 File Offset: 0x00512F28
		public void OnEnable()
		{
			if (this.nullable_0 == null)
			{
				return;
			}
			if (Time.time - this.float_0 > 0.1f)
			{
				this.nullable_0 = null;
				return;
			}
			this._recipientAnimator.Play(this.nullable_0.Value.shortNameHash);
		}

		// Token: 0x0600B078 RID: 45176 RVA: 0x001ED6D3 File Offset: 0x001EB8D3
		public void OnDisable()
		{
			this.float_0 = Time.time;
			this.nullable_0 = new AnimatorStateInfo?(this._recipientAnimator.GetCurrentAnimatorStateInfo(0));
		}

		// Token: 0x0600B079 RID: 45177 RVA: 0x001ED6F7 File Offset: 0x001EB8F7
		public void SetDonorAnimator(IAnimator weaponAnimator)
		{
			this._donorAnimator = weaponAnimator;
			this.method_0();
			this.method_1();
			base.enabled = true;
		}

		// Token: 0x0600B07A RID: 45178 RVA: 0x001ED713 File Offset: 0x001EB913
		public void ClearData()
		{
			this.method_2();
			this._donorAnimator = null;
			this.hashSet_0.Clear();
			base.enabled = false;
		}

		// Token: 0x0600B07B RID: 45179 RVA: 0x00514D84 File Offset: 0x00512F84
		public void method_0()
		{
			this.hashSet_0.Clear();
			foreach (string name in this.StreamingParameters)
			{
				this.hashSet_0.Add(Animator.StringToHash(name));
			}
		}

		// Token: 0x0600B07C RID: 45180 RVA: 0x00514DF0 File Offset: 0x00512FF0
		public void method_1()
		{
			this._donorAnimator.OnBoolValueChanged += this.method_4;
			this._donorAnimator.OnIntegerValueChanged += this.method_5;
			this._donorAnimator.OnFloatValueChanged += this.method_6;
			this._donorAnimator.OnTriggerChanged += this.method_7;
		}

		// Token: 0x0600B07D RID: 45181 RVA: 0x00514E5C File Offset: 0x0051305C
		public void method_2()
		{
			this._donorAnimator.OnBoolValueChanged -= this.method_4;
			this._donorAnimator.OnIntegerValueChanged -= this.method_5;
			this._donorAnimator.OnFloatValueChanged -= this.method_6;
			this._donorAnimator.OnTriggerChanged -= this.method_7;
		}

		// Token: 0x0600B07E RID: 45182 RVA: 0x001ED734 File Offset: 0x001EB934
		public bool method_3(int hash)
		{
			return this.hashSet_0.Contains(hash);
		}

		// Token: 0x0600B07F RID: 45183 RVA: 0x001ED742 File Offset: 0x001EB942
		public void method_4(int hash, bool value)
		{
			if (this.method_3(hash))
			{
				this._recipientAnimator.SetBool(hash, value);
			}
		}

		// Token: 0x0600B080 RID: 45184 RVA: 0x001ED75A File Offset: 0x001EB95A
		public void method_5(int hash, int value)
		{
			if (this.method_3(hash))
			{
				this._recipientAnimator.SetInteger(hash, value);
			}
		}

		// Token: 0x0600B081 RID: 45185 RVA: 0x001ED772 File Offset: 0x001EB972
		public void method_6(int hash, float value)
		{
			if (this.method_3(hash))
			{
				this._recipientAnimator.SetFloat(hash, value);
			}
		}

		// Token: 0x0600B082 RID: 45186 RVA: 0x001ED78A File Offset: 0x001EB98A
		public void method_7(int hash, bool value)
		{
			if (this.method_3(hash))
			{
				if (value)
				{
					this._recipientAnimator.SetTrigger(hash);
					return;
				}
				this._recipientAnimator.ResetTrigger(hash);
			}
		}

		// Token: 0x04008F04 RID: 36612
		[HideInInspector]
		public List<string> StreamingParameters;

		// Token: 0x04008F05 RID: 36613
		[SerializeField]
		private Animator _recipientAnimator;

		// Token: 0x04008F06 RID: 36614
		[SerializeField]
		private IAnimator _donorAnimator;

		// Token: 0x04008F07 RID: 36615
		private float float_0;

		// Token: 0x04008F08 RID: 36616
		private AnimatorStateInfo? nullable_0;

		// Token: 0x04008F09 RID: 36617
		private HashSet<int> hashSet_0 = new HashSet<int>();
	}
}
