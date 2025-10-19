using System;
using System.Runtime.CompilerServices;
using FastAnimatorSystem;

// Token: 0x02000CCF RID: 3279
public class TransitionClass : GClass1312, IValueListener
{
	// Token: 0x17000E30 RID: 3632
	// (get) Token: 0x06006583 RID: 25987 RVA: 0x001BBF84 File Offset: 0x001BA184
	// (set) Token: 0x06006584 RID: 25988 RVA: 0x001BBF8C File Offset: 0x001BA18C
	public int OrderIndex { get; set; }

	// Token: 0x06006585 RID: 25989 RVA: 0x001BBF95 File Offset: 0x001BA195
	public override void ResetCache()
	{
		this.Bool_0 = true;
		base.ResetCache();
	}

	// Token: 0x06006586 RID: 25990 RVA: 0x00420FDC File Offset: 0x0041F1DC
	public TransitionClass(string name, int hash, CurrentStateAbstractClass sourceState, CurrentStateAbstractClass destinationState, bool isMuted, bool isSolo, bool isFixedDuration, float exitTimeNormalized, float duration, bool hasExitTime, float normalizedDestinationStateOffset, GClass1345[] conditions, ETransitionInterruptionSource interruptionSource, bool isOrderedInterruption) : base(name, hash)
	{
		this.SourceState = sourceState;
		this.DestinationState = destinationState;
		this.IsMuted = isMuted;
		this.IsSolo = isSolo;
		this.IsFixedDuration = isFixedDuration;
		this.ExitTimeNormalized = exitTimeNormalized;
		this.Duration = duration;
		this.HasExitTime = hasExitTime;
		this.NormalizedDestinationStateOffset = normalizedDestinationStateOffset;
		this.Conditions = conditions;
		this.InterruptionSource = interruptionSource;
		this.IsOrderedInterruption = isOrderedInterruption;
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i].Parameter.AddValueListener(this);
		}
		this.Bool_0 = true;
		if (isMuted && isSolo)
		{
			throw new NotImplementedException("Can't create transition with 'isMuted && isSolo'");
		}
		if (isSolo)
		{
			throw new NotImplementedException("Can't create transition with 'isSolo == true'");
		}
	}

	// Token: 0x06006587 RID: 25991 RVA: 0x001BBFA4 File Offset: 0x001BA1A4
	public bool method_0()
	{
		if (this.IsMuted)
		{
			return false;
		}
		if (this.Bool_0)
		{
			this.Bool_1 = this.method_1();
			this.Bool_0 = false;
		}
		return this.Bool_1;
	}

	// Token: 0x06006588 RID: 25992 RVA: 0x00421098 File Offset: 0x0041F298
	public bool method_1()
	{
		bool flag = true;
		GClass1345[] conditions = this.Conditions;
		int num = conditions.Length;
		int num2 = 0;
		while (flag && num2 < num)
		{
			GClass1345 gclass = conditions[num2];
			flag &= gclass.CheckThreshold();
			num2++;
		}
		return flag;
	}

	// Token: 0x06006589 RID: 25993 RVA: 0x004210D4 File Offset: 0x0041F2D4
	public bool method_2(float startFrameTime, float endFrameTime)
	{
		if (!this.HasExitTime)
		{
			return true;
		}
		float motionDuration = this.SourceState.MotionDuration;
		float num = -1f;
		if (startFrameTime > motionDuration)
		{
			startFrameTime %= motionDuration;
		}
		if (endFrameTime > motionDuration)
		{
			endFrameTime %= motionDuration;
			if (endFrameTime < startFrameTime)
			{
				num = endFrameTime;
				endFrameTime += motionDuration;
			}
		}
		float num2 = motionDuration * this.ExitTimeNormalized;
		return (startFrameTime <= num2 && num2 <= endFrameTime) || (num >= 0f && 0f <= num2 && num2 <= num);
	}

	// Token: 0x0600658A RID: 25994 RVA: 0x0042114C File Offset: 0x0041F34C
	public void ResetTriggeredTriggers()
	{
		int num = this.Conditions.Length;
		for (int i = 0; i < num; i++)
		{
			SpeedAnimParamClass parameter = this.Conditions[i].Parameter;
			if (parameter.ValueType == ThresholdClass.EAnimatorValueType.Trigger)
			{
				parameter.SetValue(false);
			}
		}
	}

	// Token: 0x0600658B RID: 25995 RVA: 0x001BBFD1 File Offset: 0x001BA1D1
	public void MarkDependentParameterDirty()
	{
		this.Bool_0 = true;
		this.SourceState.MarkTransitionDirty();
	}

	// Token: 0x0600658C RID: 25996 RVA: 0x0042118C File Offset: 0x0041F38C
	public override void Dispose(bool disposing)
	{
		if (disposing && this.Conditions != null)
		{
			for (int i = 0; i < this.Conditions.Length; i++)
			{
				GClass1345 gclass = this.Conditions[i];
				if (gclass != null)
				{
					gclass.Dispose();
					this.Conditions[i] = null;
				}
			}
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600658D RID: 25997 RVA: 0x004211DC File Offset: 0x0041F3DC
	public override string ToString()
	{
		return string.Format(" {0} -> {1}: [mute:{3}, solo:{4}]   {2}", new object[]
		{
			this.SourceState.Name,
			this.DestinationState.Name,
			this.method_3(),
			this.IsMuted,
			this.IsSolo
		});
	}

	// Token: 0x0600658E RID: 25998 RVA: 0x001BBFE5 File Offset: 0x001BA1E5
	public void OnParameterValueChanged()
	{
		this.MarkDependentParameterDirty();
	}

	// Token: 0x0600658F RID: 25999 RVA: 0x0042123C File Offset: 0x0041F43C
	public string method_3()
	{
		return string.Format("NormalizedExitTime: {0}, NormalizedDuration: {1}, HasExitTime: {2}, NormalizedDestOffset {3}", new object[]
		{
			this.ExitTimeNormalized,
			this.Duration,
			this.HasExitTime,
			this.NormalizedDestinationStateOffset
		});
	}

	// Token: 0x0400596B RID: 22891
	public readonly CurrentStateAbstractClass DestinationState;

	// Token: 0x0400596C RID: 22892
	public readonly CurrentStateAbstractClass SourceState;

	// Token: 0x0400596D RID: 22893
	public readonly bool IsMuted;

	// Token: 0x0400596E RID: 22894
	public readonly bool IsSolo;

	// Token: 0x0400596F RID: 22895
	public readonly bool IsFixedDuration;

	// Token: 0x04005970 RID: 22896
	public readonly float ExitTimeNormalized;

	// Token: 0x04005971 RID: 22897
	public readonly float Duration;

	// Token: 0x04005972 RID: 22898
	public readonly bool HasExitTime;

	// Token: 0x04005973 RID: 22899
	public readonly float NormalizedDestinationStateOffset;

	// Token: 0x04005974 RID: 22900
	public readonly GClass1345[] Conditions;

	// Token: 0x04005975 RID: 22901
	public readonly ETransitionInterruptionSource InterruptionSource;

	// Token: 0x04005976 RID: 22902
	public readonly bool IsOrderedInterruption;

	// Token: 0x04005977 RID: 22903
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005978 RID: 22904
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005979 RID: 22905
	[NonSerialized]
	public bool Bool_1;
}
