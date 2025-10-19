using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EE3 RID: 3811
	public class ChartItemGrowEffect : ChartItemEffect
	{
		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x060075CD RID: 30157 RVA: 0x001C6E5D File Offset: 0x001C505D
		public override Vector3 Vector3_0
		{
			get
			{
				if (this.VerticalOnly)
				{
					return new Vector3(1f, this.float_0, 1f);
				}
				return new Vector3(this.float_0, this.float_0, this.float_0);
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x060075CE RID: 30158 RVA: 0x001C6E94 File Offset: 0x001C5094
		public override Quaternion Quaternion_0
		{
			get
			{
				return Quaternion.identity;
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x060075CF RID: 30159 RVA: 0x001C6E9B File Offset: 0x001C509B
		public override Vector3 Vector3_1
		{
			get
			{
				return Vector3.zero;
			}
		}

		// Token: 0x060075D0 RID: 30160 RVA: 0x001C6EA2 File Offset: 0x001C50A2
		public void GrowAndShrink()
		{
			this.float_1 = Time.time;
			this.float_2 = this.float_0;
			this.int_5 = 3;
		}

		// Token: 0x060075D1 RID: 30161 RVA: 0x00457430 File Offset: 0x00455630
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

		// Token: 0x060075D2 RID: 30162 RVA: 0x001C6EC2 File Offset: 0x001C50C2
		public void method_2(AnimationCurve curve)
		{
			curve.postWrapMode = WrapMode.Once;
			curve.preWrapMode = WrapMode.Once;
		}

		// Token: 0x060075D3 RID: 30163 RVA: 0x00457488 File Offset: 0x00455688
		public void Update()
		{
			float num = Time.time - this.float_1;
			num *= this.TimeScale;
			switch (this.int_5)
			{
			case 1:
			{
				this.method_2(this.GrowEaseFunction);
				float factor = this.GrowEaseFunction.Evaluate(num);
				this.float_0 = GClass1664.smethod_0(this.float_2, this.GrowMultiplier, factor);
				if (this.CheckAnimationEnded(num, this.GrowEaseFunction))
				{
					this.int_5 = 0;
					this.float_0 = this.GrowMultiplier;
					return;
				}
				break;
			}
			case 2:
			{
				this.method_2(this.ShrinkEaseFunction);
				float factor = this.ShrinkEaseFunction.Evaluate(num);
				this.float_0 = GClass1664.smethod_0(this.float_2, 1f, factor);
				if (this.CheckAnimationEnded(num, this.ShrinkEaseFunction))
				{
					this.int_5 = 0;
					this.float_0 = 1f;
					return;
				}
				break;
			}
			case 3:
			{
				this.method_2(this.GrowEaseFunction);
				float factor = this.GrowEaseFunction.Evaluate(num);
				this.float_0 = GClass1664.smethod_0(this.float_2, this.GrowMultiplier, factor);
				if (this.CheckAnimationEnded(num, this.GrowEaseFunction))
				{
					this.float_0 = this.GrowMultiplier;
					this.Shrink();
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060075D4 RID: 30164 RVA: 0x001C6ED2 File Offset: 0x001C50D2
		public override void TriggerOut(bool deactivateOnEnd)
		{
			this.bool_0 = deactivateOnEnd;
			this.Shrink();
		}

		// Token: 0x060075D5 RID: 30165 RVA: 0x001C6EE1 File Offset: 0x001C50E1
		public override void TriggerIn(bool deactivateOnEnd)
		{
			this.bool_0 = deactivateOnEnd;
			this.Grow();
		}

		// Token: 0x060075D6 RID: 30166 RVA: 0x001C6EF0 File Offset: 0x001C50F0
		public void Grow()
		{
			this.float_1 = Time.time;
			this.float_2 = this.float_0;
			this.int_5 = 1;
		}

		// Token: 0x060075D7 RID: 30167 RVA: 0x001C6F10 File Offset: 0x001C5110
		public void Shrink()
		{
			this.float_1 = Time.time;
			this.float_2 = this.float_0;
			this.int_5 = 2;
		}

		// Token: 0x040064DC RID: 25820
		private const int int_1 = 0;

		// Token: 0x040064DD RID: 25821
		private const int int_2 = 1;

		// Token: 0x040064DE RID: 25822
		private const int int_3 = 2;

		// Token: 0x040064DF RID: 25823
		private const int int_4 = 3;

		// Token: 0x040064E0 RID: 25824
		public float GrowMultiplier = 1.2f;

		// Token: 0x040064E1 RID: 25825
		public bool VerticalOnly;

		// Token: 0x040064E2 RID: 25826
		public float TimeScale = 1f;

		// Token: 0x040064E3 RID: 25827
		public AnimationCurve GrowEaseFunction = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x040064E4 RID: 25828
		public AnimationCurve ShrinkEaseFunction = AnimationCurve.EaseInOut(1f, 1f, 0f, 0f);

		// Token: 0x040064E5 RID: 25829
		private float float_0 = 1f;

		// Token: 0x040064E6 RID: 25830
		private float float_1;

		// Token: 0x040064E7 RID: 25831
		private float float_2;

		// Token: 0x040064E8 RID: 25832
		private int int_5;

		// Token: 0x040064E9 RID: 25833
		private bool bool_0;
	}
}
