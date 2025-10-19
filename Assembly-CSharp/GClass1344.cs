using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000CE9 RID: 3305
public class GClass1344
{
	// Token: 0x17000E65 RID: 3685
	// (get) Token: 0x06006691 RID: 26257 RVA: 0x001BC9A4 File Offset: 0x001BABA4
	// (set) Token: 0x06006692 RID: 26258 RVA: 0x001BC9AC File Offset: 0x001BABAC
	public CurrentStateAbstractClass CurrentState { get; set; }

	// Token: 0x17000E66 RID: 3686
	// (get) Token: 0x06006693 RID: 26259 RVA: 0x001BC9B5 File Offset: 0x001BABB5
	// (set) Token: 0x06006694 RID: 26260 RVA: 0x001BC9BD File Offset: 0x001BABBD
	public TransitionClass Transition { get; set; }

	// Token: 0x17000E67 RID: 3687
	// (get) Token: 0x06006695 RID: 26261 RVA: 0x001BC9C6 File Offset: 0x001BABC6
	public CurrentStateAbstractClass DestinationState
	{
		get
		{
			if (this.Transition != null)
			{
				return this.Transition.DestinationState;
			}
			return null;
		}
	}

	// Token: 0x17000E68 RID: 3688
	// (get) Token: 0x06006696 RID: 26262 RVA: 0x00424398 File Offset: 0x00422598
	public float CurrentStateNormalizedTime
	{
		get
		{
			if (this.CurrentState == null)
			{
				return -1f;
			}
			this.CurrentStateAbsoluteTime = Mathf.Max(0f, this.CurrentStateAbsoluteTime);
			if (this.Float_0 != this.CurrentStateAbsoluteTime)
			{
				this.Float_0 = this.CurrentStateAbsoluteTime;
				this.Float_1 = GClass1344.smethod_0(this.CurrentState, this.CurrentStateAbsoluteTime);
			}
			return this.Float_1;
		}
	}

	// Token: 0x17000E69 RID: 3689
	// (get) Token: 0x06006697 RID: 26263 RVA: 0x00424400 File Offset: 0x00422600
	public float TransitionAbsDuration
	{
		get
		{
			TransitionClass transition = this.Transition;
			if (transition == null)
			{
				return 0f;
			}
			if (!transition.IsFixedDuration)
			{
				return transition.Duration * transition.SourceState.MotionDuration;
			}
			return transition.Duration;
		}
	}

	// Token: 0x17000E6A RID: 3690
	// (get) Token: 0x06006698 RID: 26264 RVA: 0x00424440 File Offset: 0x00422640
	public float DestinationStateNormalizedTime
	{
		get
		{
			if (this.DestinationState == null)
			{
				return -1f;
			}
			if (this.Float_2 != this.DestinationStateAbsoluteTime)
			{
				this.Float_2 = this.DestinationStateAbsoluteTime;
				this.Float_3 = GClass1344.smethod_0(this.DestinationState, this.DestinationStateAbsoluteTime);
			}
			return this.Float_3;
		}
	}

	// Token: 0x06006699 RID: 26265 RVA: 0x00424494 File Offset: 0x00422694
	public override string ToString()
	{
		return string.Format("{0}:[NormT: {1:F5}, AbsT: {2:F5}] -> {3}:[NormT: {4:F5}, AbsT: {5:F5}]", new object[]
		{
			(this.CurrentState != null) ? this.CurrentState.Name : "NULL",
			this.CurrentStateNormalizedTime,
			this.CurrentStateAbsoluteTime,
			(this.DestinationState != null) ? this.DestinationState.Name : "NULL",
			this.DestinationStateNormalizedTime,
			this.DestinationStateAbsoluteTime
		});
	}

	// Token: 0x0600669A RID: 26266 RVA: 0x001BC9DD File Offset: 0x001BABDD
	public static float smethod_0(CurrentStateAbstractClass state, float absoluteTime)
	{
		return absoluteTime / state.MotionDuration;
	}

	// Token: 0x040059E8 RID: 23016
	[CompilerGenerated]
	[NonSerialized]
	public CurrentStateAbstractClass CurrentStateAbstractClass;

	// Token: 0x040059E9 RID: 23017
	[CompilerGenerated]
	[NonSerialized]
	public TransitionClass TransitionClass;

	// Token: 0x040059EA RID: 23018
	[NonSerialized]
	public float Float_0 = -1f;

	// Token: 0x040059EB RID: 23019
	[NonSerialized]
	public float Float_1 = -1f;

	// Token: 0x040059EC RID: 23020
	public float CurrentStateAbsoluteTime;

	// Token: 0x040059ED RID: 23021
	public float TransitionAbsTime;

	// Token: 0x040059EE RID: 23022
	public float DestinationStateAbsoluteTime;

	// Token: 0x040059EF RID: 23023
	[NonSerialized]
	public float Float_2 = -1f;

	// Token: 0x040059F0 RID: 23024
	[NonSerialized]
	public float Float_3 = -1f;

	// Token: 0x040059F1 RID: 23025
	public GClass1312 ForcePlayState;

	// Token: 0x040059F2 RID: 23026
	public float ForcePlayStateNT;
}
