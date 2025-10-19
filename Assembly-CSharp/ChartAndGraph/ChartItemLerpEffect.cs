using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EE4 RID: 3812
	public abstract class ChartItemLerpEffect : ChartItemEffect
	{
		// Token: 0x060075D9 RID: 30169 RVA: 0x001C6F30 File Offset: 0x001C5130
		public override void Start()
		{
			base.Start();
			base.enabled = false;
		}

		// Token: 0x060075DA RID: 30170 RVA: 0x001C6F3F File Offset: 0x001C513F
		public void GrowAndShrink()
		{
			this.float_0 = Time.time;
			this.float_1 = Mathf.Clamp(this.GetStartValue(), 0f, 1f);
			this.int_5 = 3;
			base.enabled = true;
		}

		// Token: 0x060075DB RID: 30171 RVA: 0x00457638 File Offset: 0x00455838
		public bool CheckAnimationEnded(float time, AnimationCurve curve)
		{
			if (curve.length == 0)
			{
				return true;
			}
			bool flag = time > curve.keys[curve.length - 1].time;
			if (flag && this.bool_0)
			{
				base.RaiseDeactivated();
				base.gameObject.SetActive(false);
				this.bool_0 = false;
			}
			return flag;
		}

		// Token: 0x060075DC RID: 30172 RVA: 0x001C6F75 File Offset: 0x001C5175
		public void method_2(AnimationCurve curve)
		{
			curve.postWrapMode = WrapMode.Once;
			curve.preWrapMode = WrapMode.Once;
		}

		// Token: 0x060075DD RID: 30173
		public abstract void ApplyLerp(float value);

		// Token: 0x060075DE RID: 30174
		public abstract float GetStartValue();

		// Token: 0x060075DF RID: 30175 RVA: 0x00457690 File Offset: 0x00455890
		public void Update()
		{
			float num = Time.time - this.float_0;
			num *= this.TimeScale;
			switch (this.int_5)
			{
			case 1:
			{
				this.method_2(this.GrowEaseFunction);
				float num2 = this.GrowEaseFunction.Evaluate(num);
				num2 = Mathf.Lerp(this.float_1, 1f, num2);
				this.ApplyLerp(num2);
				if (this.CheckAnimationEnded(num, this.GrowEaseFunction))
				{
					this.int_5 = 0;
					this.ApplyLerp(1f);
					base.enabled = false;
					return;
				}
				break;
			}
			case 2:
			{
				this.method_2(this.ShrinkEaseFunction);
				float num2 = this.ShrinkEaseFunction.Evaluate(num);
				num2 = Mathf.Lerp(this.float_1, 0f, num2);
				this.ApplyLerp(num2);
				if (this.CheckAnimationEnded(num, this.ShrinkEaseFunction))
				{
					this.int_5 = 0;
					this.ApplyLerp(0f);
					base.enabled = false;
					return;
				}
				break;
			}
			case 3:
			{
				this.method_2(this.GrowEaseFunction);
				float num2 = this.GrowEaseFunction.Evaluate(num);
				num2 = Mathf.Lerp(this.float_1, 1f, num2);
				this.ApplyLerp(num2);
				if (this.CheckAnimationEnded(num, this.GrowEaseFunction))
				{
					this.ApplyLerp(1f);
					this.Shrink();
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060075E0 RID: 30176 RVA: 0x001C6F85 File Offset: 0x001C5185
		public override void TriggerOut(bool deactivateOnEnd)
		{
			this.bool_0 = deactivateOnEnd;
			this.Shrink();
		}

		// Token: 0x060075E1 RID: 30177 RVA: 0x001C6F94 File Offset: 0x001C5194
		public override void TriggerIn(bool deactivateOnEnd)
		{
			this.bool_0 = deactivateOnEnd;
			this.Grow();
		}

		// Token: 0x060075E2 RID: 30178 RVA: 0x001C6FA3 File Offset: 0x001C51A3
		public void Grow()
		{
			this.float_0 = Time.time;
			this.float_1 = Mathf.Clamp(this.GetStartValue(), 0f, 1f);
			this.int_5 = 1;
			base.enabled = true;
		}

		// Token: 0x060075E3 RID: 30179 RVA: 0x001C6FD9 File Offset: 0x001C51D9
		public void Shrink()
		{
			this.float_0 = Time.time;
			this.float_1 = Mathf.Clamp(this.GetStartValue(), 0f, 1f);
			this.int_5 = 2;
			base.enabled = true;
		}

		// Token: 0x060075E4 RID: 30180 RVA: 0x004577DC File Offset: 0x004559DC
		public ChartItemLerpEffect()
		{
		}

		// Token: 0x040064EA RID: 25834
		private const int int_1 = 0;

		// Token: 0x040064EB RID: 25835
		private const int int_2 = 1;

		// Token: 0x040064EC RID: 25836
		private const int int_3 = 2;

		// Token: 0x040064ED RID: 25837
		private const int int_4 = 3;

		// Token: 0x040064EE RID: 25838
		public float TimeScale = 1f;

		// Token: 0x040064EF RID: 25839
		public AnimationCurve GrowEaseFunction = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x040064F0 RID: 25840
		public AnimationCurve ShrinkEaseFunction = AnimationCurve.EaseInOut(1f, 1f, 0f, 0f);

		// Token: 0x040064F1 RID: 25841
		private float float_0;

		// Token: 0x040064F2 RID: 25842
		private float float_1;

		// Token: 0x040064F3 RID: 25843
		private int int_5;

		// Token: 0x040064F4 RID: 25844
		private bool bool_0;
	}
}
