using System;
using System.Collections.Generic;
using FastAnimatorSystem;
using UnityEngine;

// Token: 0x02000CD9 RID: 3289
public abstract class CurrentStateAbstractClass : GClass1312, IValueListener
{
	// Token: 0x17000E41 RID: 3649
	// (get) Token: 0x060065CD RID: 26061
	public abstract bool Loop { get; }

	// Token: 0x060065CE RID: 26062 RVA: 0x00421620 File Offset: 0x0041F820
	public override void ResetCache()
	{
		this.Bool_3 = true;
		this.Bool_2 = true;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].ResetCache();
		}
		base.ResetCache();
	}

	// Token: 0x060065CF RID: 26063 RVA: 0x00421668 File Offset: 0x0041F868
	public CurrentStateAbstractClass(string name, int hash, List<TransitionClass> outTransitions, float speedMultiplier, SpeedAnimParamClass speedAnimatorParameterMultiplier) : base(name, hash)
	{
		this.List_0 = outTransitions;
		this._outTransitions__NO_EXIT_TIME = new List<TransitionClass>();
		this._outTransitions__WITH_EXIT_TIME = new List<TransitionClass>();
		this.Float_0 = speedMultiplier;
		this.SpeedAnimParamClass = speedAnimatorParameterMultiplier;
		if (this.SpeedAnimParamClass != null)
		{
			this.SpeedAnimParamClass.AddValueListener(this);
		}
		this.Bool_3 = true;
		this.Bool_2 = true;
	}

	// Token: 0x060065D0 RID: 26064 RVA: 0x001BC385 File Offset: 0x001BA585
	public CurrentStateAbstractClass(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimatorParameterMultiplier) : this(name, hash, new List<TransitionClass>(), speedMultiplier, speedAnimatorParameterMultiplier)
	{
	}

	// Token: 0x17000E42 RID: 3650
	// (get) Token: 0x060065D1 RID: 26065 RVA: 0x001BC397 File Offset: 0x001BA597
	public int OutTransitionsCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x060065D2 RID: 26066 RVA: 0x001BC3A4 File Offset: 0x001BA5A4
	public TransitionClass GetOutTransition(int outTransitionIndex)
	{
		return this.List_0[outTransitionIndex];
	}

	// Token: 0x17000E43 RID: 3651
	// (get) Token: 0x060065D3 RID: 26067
	public abstract float RealMotionDuration { get; }

	// Token: 0x17000E44 RID: 3652
	// (get) Token: 0x060065D4 RID: 26068 RVA: 0x001BC3B2 File Offset: 0x001BA5B2
	public float Real
	{
		get
		{
			return this.RealMotionDuration;
		}
	}

	// Token: 0x17000E45 RID: 3653
	// (get) Token: 0x060065D5 RID: 26069 RVA: 0x004216D4 File Offset: 0x0041F8D4
	public float MotionDuration
	{
		get
		{
			if (!this.Bool_3)
			{
				return this.Float_1;
			}
			if (this.SpeedAnimParamClass == null)
			{
				this.Float_1 = this.RealMotionDuration / Mathf.Abs(this.Float_0);
			}
			else
			{
				float num = Mathf.Abs(this.Float_0 * this.SpeedAnimParamClass.GetFloatValue());
				if (num <= Mathf.Epsilon)
				{
					this.Float_1 = 0f;
				}
				else
				{
					this.Float_1 = this.RealMotionDuration / num;
				}
			}
			this.Bool_3 = false;
			return this.Float_1;
		}
	}

	// Token: 0x17000E46 RID: 3654
	// (get) Token: 0x060065D6 RID: 26070 RVA: 0x001BC3BA File Offset: 0x001BA5BA
	public GClass1313 ParentStateMachine
	{
		get
		{
			return this.Gclass1313_0;
		}
	}

	// Token: 0x060065D7 RID: 26071 RVA: 0x001BC3C2 File Offset: 0x001BA5C2
	public IEnumerable<TransitionClass> GetOutTransitions()
	{
		return this.List_0;
	}

	// Token: 0x060065D8 RID: 26072 RVA: 0x0042175C File Offset: 0x0041F95C
	public void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			this.Gclass1328_0[i].OnStateEnter(fastAnimatorProcessor, layerInfo, layerIndex);
		}
	}

	// Token: 0x060065D9 RID: 26073 RVA: 0x0042178C File Offset: 0x0041F98C
	public void OnStateUpdate(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			this.Gclass1328_0[i].OnStateUpdate(fastAnimatorProcessor, layerInfo, layerIndex);
		}
	}

	// Token: 0x060065DA RID: 26074 RVA: 0x004217BC File Offset: 0x0041F9BC
	public void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			this.Gclass1328_0[i].OnStateExit(fastAnimatorProcessor, layerInfo, layerIndex);
		}
	}

	// Token: 0x060065DB RID: 26075 RVA: 0x004217EC File Offset: 0x0041F9EC
	public void OnStateMove(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			this.Gclass1328_0[i].OnStateMove(fastAnimatorProcessor, layerInfo, layerIndex);
		}
	}

	// Token: 0x060065DC RID: 26076 RVA: 0x0042181C File Offset: 0x0041FA1C
	public override string ToString()
	{
		return string.Format("{0}, MotionDuration: {1} (ClipDuration: {2}, Speed: {3}), Loop: {4}", new object[]
		{
			base.ToString(),
			this.MotionDuration,
			this.RealMotionDuration,
			this.Float_0,
			this.Loop
		});
	}

	// Token: 0x060065DD RID: 26077 RVA: 0x001BC3CA File Offset: 0x001BA5CA
	public void OnParameterValueChanged()
	{
		this.Bool_3 = true;
	}

	// Token: 0x060065DE RID: 26078 RVA: 0x0042187C File Offset: 0x0041FA7C
	public TransitionClass GetInterruptedTriggeredTransition(CurrentStateAbstractClass current, CurrentStateAbstractClass next, float currentStateAbsTime, float nextStateAbsTime, float dt, TransitionClass currentTransition)
	{
		if (this.Bool_2 || this.Bool_1)
		{
			bool bool_ = false;
			List<TransitionClass> outTransitions__NO_EXIT_TIME = this._outTransitions__NO_EXIT_TIME;
			if (outTransitions__NO_EXIT_TIME != null)
			{
				int count = outTransitions__NO_EXIT_TIME.Count;
				for (int i = 0; i < count; i++)
				{
					TransitionClass transitionClass = outTransitions__NO_EXIT_TIME[i];
					if (currentTransition != transitionClass && transitionClass.method_0())
					{
						this.Bool_1 = true;
						if (!this.method_0(currentTransition, transitionClass))
						{
							return transitionClass;
						}
						bool_ = true;
					}
				}
			}
			this.Bool_1 = bool_;
		}
		if (this.Bool_2 || this.Bool_0)
		{
			this.Bool_0 = false;
			List<TransitionClass> outTransitions__WITH_EXIT_TIME = this._outTransitions__WITH_EXIT_TIME;
			if (outTransitions__WITH_EXIT_TIME != null)
			{
				int count2 = outTransitions__WITH_EXIT_TIME.Count;
				for (int j = 0; j < count2; j++)
				{
					TransitionClass transitionClass2 = outTransitions__WITH_EXIT_TIME[j];
					bool flag = currentTransition != transitionClass2 && transitionClass2.method_0();
					this.Bool_0 = (this.Bool_0 || flag);
					if (!this.method_0(currentTransition, transitionClass2))
					{
						float num = 0f;
						if (transitionClass2.SourceState == current)
						{
							num = currentStateAbsTime;
						}
						else if (transitionClass2.SourceState == next)
						{
							num = nextStateAbsTime;
						}
						else
						{
							flag = false;
						}
						float endFrameTime = num + dt;
						if (flag && transitionClass2.method_2(num, endFrameTime))
						{
							return transitionClass2;
						}
					}
				}
			}
		}
		this.Bool_2 = false;
		return null;
	}

	// Token: 0x060065DF RID: 26079 RVA: 0x004219C0 File Offset: 0x0041FBC0
	public TransitionClass GetTriggeredTransition(float absoluteStartFrameTime, float absoluteEndFrameTime)
	{
		if (this.Bool_2 || this.Bool_1)
		{
			List<TransitionClass> outTransitions__NO_EXIT_TIME = this._outTransitions__NO_EXIT_TIME;
			if (outTransitions__NO_EXIT_TIME != null)
			{
				int count = outTransitions__NO_EXIT_TIME.Count;
				for (int i = 0; i < count; i++)
				{
					TransitionClass transitionClass = outTransitions__NO_EXIT_TIME[i];
					if (transitionClass.method_0())
					{
						this.Bool_1 = true;
						return transitionClass;
					}
				}
			}
			this.Bool_1 = false;
		}
		if (this.Bool_2 || this.Bool_0)
		{
			this.Bool_0 = false;
			List<TransitionClass> outTransitions__WITH_EXIT_TIME = this._outTransitions__WITH_EXIT_TIME;
			if (outTransitions__WITH_EXIT_TIME != null)
			{
				int count2 = outTransitions__WITH_EXIT_TIME.Count;
				for (int j = 0; j < count2; j++)
				{
					TransitionClass transitionClass2 = outTransitions__WITH_EXIT_TIME[j];
					bool flag = transitionClass2.method_0();
					this.Bool_0 = (this.Bool_0 || flag);
					if (flag && transitionClass2.method_2(absoluteStartFrameTime, absoluteEndFrameTime))
					{
						return transitionClass2;
					}
				}
			}
		}
		this.Bool_2 = false;
		return null;
	}

	// Token: 0x060065E0 RID: 26080 RVA: 0x00421A98 File Offset: 0x0041FC98
	public bool method_0(TransitionClass currentTransition, TransitionClass transition)
	{
		return currentTransition.IsOrderedInterruption && ((currentTransition.SourceState == transition.SourceState && currentTransition.OrderIndex < transition.OrderIndex) || (currentTransition.SourceState != transition.SourceState && currentTransition.InterruptionSource == ETransitionInterruptionSource.SourceThenDestination));
	}

	// Token: 0x060065E1 RID: 26081 RVA: 0x00421AE8 File Offset: 0x0041FCE8
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (this._outTransitions__WITH_EXIT_TIME != null)
			{
				for (int i = 0; i < this._outTransitions__WITH_EXIT_TIME.Count; i++)
				{
					this._outTransitions__WITH_EXIT_TIME[i] = null;
				}
				this._outTransitions__WITH_EXIT_TIME.Clear();
				this._outTransitions__WITH_EXIT_TIME = null;
			}
			if (this._outTransitions__NO_EXIT_TIME != null)
			{
				for (int j = 0; j < this._outTransitions__NO_EXIT_TIME.Count; j++)
				{
					this._outTransitions__NO_EXIT_TIME[j] = null;
				}
				this._outTransitions__NO_EXIT_TIME.Clear();
				this._outTransitions__NO_EXIT_TIME = null;
			}
			if (this.SpeedAnimParamClass != null)
			{
				this.SpeedAnimParamClass.RemoveValueListener(this);
			}
			List<TransitionClass> list_ = this.List_0;
			if (list_ != null)
			{
				list_.Clear();
			}
			this.List_0 = null;
			this.Gclass1313_0 = null;
		}
		base.Dispose(disposing);
	}

	// Token: 0x060065E2 RID: 26082 RVA: 0x001BC3D3 File Offset: 0x001BA5D3
	public void MarkDependentParameterDirty()
	{
		this.Bool_3 = true;
	}

	// Token: 0x060065E3 RID: 26083 RVA: 0x001BC3DC File Offset: 0x001BA5DC
	public void MarkTransitionDirty()
	{
		this.Bool_2 = true;
	}

	// Token: 0x0400598E RID: 22926
	[NonSerialized]
	public GClass1313 Gclass1313_0;

	// Token: 0x0400598F RID: 22927
	[NonSerialized]
	public List<TransitionClass> List_0;

	// Token: 0x04005990 RID: 22928
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005991 RID: 22929
	[NonSerialized]
	public SpeedAnimParamClass SpeedAnimParamClass;

	// Token: 0x04005992 RID: 22930
	public List<TransitionClass> _outTransitions__WITH_EXIT_TIME;

	// Token: 0x04005993 RID: 22931
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005994 RID: 22932
	public List<TransitionClass> _outTransitions__NO_EXIT_TIME;

	// Token: 0x04005995 RID: 22933
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04005996 RID: 22934
	[NonSerialized]
	public bool Bool_2 = true;

	// Token: 0x04005997 RID: 22935
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04005998 RID: 22936
	[NonSerialized]
	public float Float_1;
}
