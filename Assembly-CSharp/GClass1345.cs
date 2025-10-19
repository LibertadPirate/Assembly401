using System;

// Token: 0x02000CEC RID: 3308
public class GClass1345 : IDisposable
{
	// Token: 0x0600669F RID: 26271 RVA: 0x00424578 File Offset: 0x00422778
	static GClass1345()
	{
		GClass1345.Delegate3_0[0] = new GClass1345.Delegate3(GClass1345.smethod_0);
		GClass1345.Delegate3_0[1] = new GClass1345.Delegate3(GClass1345.smethod_2);
		GClass1345.Delegate3_0[2] = new GClass1345.Delegate3(GClass1345.smethod_3);
		GClass1345.Delegate3_0[3] = new GClass1345.Delegate3(GClass1345.smethod_4);
		GClass1345.Delegate3_0[4] = new GClass1345.Delegate3(GClass1345.smethod_5);
		GClass1345.Delegate3_0[5] = new GClass1345.Delegate3(GClass1345.smethod_6);
		GClass1345.Delegate3_0[6] = new GClass1345.Delegate3(GClass1345.smethod_7);
		GClass1345.Delegate3_0[7] = new GClass1345.Delegate3(GClass1345.smethod_1);
	}

	// Token: 0x060066A0 RID: 26272 RVA: 0x001BCA32 File Offset: 0x001BAC32
	public static bool smethod_0(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetIntValue() == threshold.GetIntValue();
	}

	// Token: 0x060066A1 RID: 26273 RVA: 0x001BCA42 File Offset: 0x001BAC42
	public static bool smethod_1(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetIntValue() != threshold.GetIntValue();
	}

	// Token: 0x060066A2 RID: 26274 RVA: 0x001BCA55 File Offset: 0x001BAC55
	public static bool smethod_2(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetBoolValue() == threshold.GetBoolValue();
	}

	// Token: 0x060066A3 RID: 26275 RVA: 0x001BCA65 File Offset: 0x001BAC65
	public static bool smethod_3(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetBoolValue();
	}

	// Token: 0x060066A4 RID: 26276 RVA: 0x001BCA6D File Offset: 0x001BAC6D
	public static bool smethod_4(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetIntValue() > threshold.GetIntValue();
	}

	// Token: 0x060066A5 RID: 26277 RVA: 0x001BCA7D File Offset: 0x001BAC7D
	public static bool smethod_5(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetFloatValue() > threshold.GetFloatValue();
	}

	// Token: 0x060066A6 RID: 26278 RVA: 0x001BCA8D File Offset: 0x001BAC8D
	public static bool smethod_6(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetIntValue() < threshold.GetIntValue();
	}

	// Token: 0x060066A7 RID: 26279 RVA: 0x001BCA9D File Offset: 0x001BAC9D
	public static bool smethod_7(SpeedAnimParamClass animatorParameter, ThresholdClass threshold)
	{
		return animatorParameter.GetFloatValue() < threshold.GetFloatValue();
	}

	// Token: 0x060066A8 RID: 26280 RVA: 0x001BCAAD File Offset: 0x001BACAD
	public GClass1345(SpeedAnimParamClass parameter, ThresholdClass threshold, GClass1345.EConditionModes conditionMode)
	{
		this.Parameter = parameter;
		this.Threshold = threshold;
		this.ConditionMode = conditionMode;
		this.Int_0 = (int)GClass1345.smethod_8(this.ConditionMode, this.Parameter, this.Threshold);
	}

	// Token: 0x060066A9 RID: 26281 RVA: 0x00424628 File Offset: 0x00422828
	public static GClass1345.EConditionDelegateType smethod_8(GClass1345.EConditionModes conditionMode, SpeedAnimParamClass parameter, ThresholdClass threshold)
	{
		switch (conditionMode)
		{
		case GClass1345.EConditionModes.Equal:
			switch (parameter.ValueType)
			{
			case ThresholdClass.EAnimatorValueType.Int:
				return GClass1345.EConditionDelegateType.EqualInt;
			case ThresholdClass.EAnimatorValueType.Boolean:
				return GClass1345.EConditionDelegateType.EqualBool;
			case ThresholdClass.EAnimatorValueType.Trigger:
				return GClass1345.EConditionDelegateType.EqualTrigger;
			}
			throw new NotImplementedException(string.Format("Can't generate check delegate, for {0} {1} {2}", parameter.Name, conditionMode, threshold.GetStringValue()));
		case GClass1345.EConditionModes.NotEqual:
			if (parameter.ValueType == ThresholdClass.EAnimatorValueType.Int)
			{
				return GClass1345.EConditionDelegateType.NotEqualInt;
			}
			throw new NotImplementedException(string.Format("Can't generate check delegate, for {0} {1} {2}", parameter.Name, conditionMode, threshold.GetStringValue()));
		case GClass1345.EConditionModes.GreaterThan:
		{
			ThresholdClass.EAnimatorValueType valueType = parameter.ValueType;
			if (valueType == ThresholdClass.EAnimatorValueType.Int)
			{
				return GClass1345.EConditionDelegateType.GreaterThanInt;
			}
			if (valueType != ThresholdClass.EAnimatorValueType.Float)
			{
				throw new NotImplementedException(string.Format("Can't generate check delegate, for {0} {1} {2}", parameter.Name, conditionMode, threshold.GetStringValue()));
			}
			return GClass1345.EConditionDelegateType.GreaterThanFloat;
		}
		case GClass1345.EConditionModes.LessThan:
		{
			ThresholdClass.EAnimatorValueType valueType = parameter.ValueType;
			if (valueType == ThresholdClass.EAnimatorValueType.Int)
			{
				return GClass1345.EConditionDelegateType.LessThanInt;
			}
			if (valueType != ThresholdClass.EAnimatorValueType.Float)
			{
				throw new NotImplementedException(string.Format("Can't generate check delegate, for {0} {1} {2}", parameter.Name, conditionMode, threshold.GetStringValue()));
			}
			return GClass1345.EConditionDelegateType.LessThanFloat;
		}
		default:
			throw new NotImplementedException(string.Format("Can't generate check delegate, for {0} {1} {2}", parameter.Name, conditionMode, threshold.GetStringValue()));
		}
	}

	// Token: 0x060066AA RID: 26282 RVA: 0x001BCAE7 File Offset: 0x001BACE7
	public bool CheckThreshold()
	{
		return GClass1345.Delegate3_0[this.Int_0](this.Parameter, this.Threshold);
	}

	// Token: 0x060066AB RID: 26283 RVA: 0x00424748 File Offset: 0x00422948
	public override string ToString()
	{
		return string.Format("[{3}]{0} {1} {2}", new object[]
		{
			this.Parameter.Name,
			this.ConditionMode,
			this.Threshold.GetStringValue(),
			this.Parameter.ValueType
		});
	}

	// Token: 0x060066AC RID: 26284 RVA: 0x001BCB06 File Offset: 0x001BAD06
	public void Dispose()
	{
		if (this.Threshold != null)
		{
			this.Threshold.Dispose();
		}
	}

	// Token: 0x040059F4 RID: 23028
	[NonSerialized]
	public static GClass1345.Delegate3[] Delegate3_0 = new GClass1345.Delegate3[8];

	// Token: 0x040059F5 RID: 23029
	public readonly SpeedAnimParamClass Parameter;

	// Token: 0x040059F6 RID: 23030
	public readonly ThresholdClass Threshold;

	// Token: 0x040059F7 RID: 23031
	public readonly GClass1345.EConditionModes ConditionMode;

	// Token: 0x040059F8 RID: 23032
	[NonSerialized]
	public int Int_0;

	// Token: 0x02002768 RID: 10088
	// (Invoke) Token: 0x06011C4F RID: 72783
	public delegate bool Delegate3(SpeedAnimParamClass animatorParameter, ThresholdClass threshold);

	// Token: 0x02002769 RID: 10089
	public enum EConditionModes
	{
		// Token: 0x0400E498 RID: 58520
		Equal,
		// Token: 0x0400E499 RID: 58521
		NotEqual,
		// Token: 0x0400E49A RID: 58522
		GreaterThan,
		// Token: 0x0400E49B RID: 58523
		LessThan
	}

	// Token: 0x0200276A RID: 10090
	public enum EConditionDelegateType
	{
		// Token: 0x0400E49D RID: 58525
		EqualInt,
		// Token: 0x0400E49E RID: 58526
		EqualBool,
		// Token: 0x0400E49F RID: 58527
		EqualTrigger,
		// Token: 0x0400E4A0 RID: 58528
		GreaterThanInt,
		// Token: 0x0400E4A1 RID: 58529
		GreaterThanFloat,
		// Token: 0x0400E4A2 RID: 58530
		LessThanInt,
		// Token: 0x0400E4A3 RID: 58531
		LessThanFloat,
		// Token: 0x0400E4A4 RID: 58532
		NotEqualInt,
		// Token: 0x0400E4A5 RID: 58533
		Length
	}
}
