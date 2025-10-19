using System;
using NLog;
using UnityEngine;

// Token: 0x02000CE6 RID: 3302
public class GClass713 : LoggerClass
{
	// Token: 0x06006634 RID: 26164 RVA: 0x001BC62D File Offset: 0x001BA82D
	public GClass713(LoggerMode mode) : base("fast-animator-controller", mode, false)
	{
	}

	// Token: 0x06006635 RID: 26165 RVA: 0x00422BB4 File Offset: 0x00420DB4
	public void LogTriggInfo(CurrentStateAbstractClass currentState, float currentNormTime, float absoluteStartFrameTime, float absoluteEndFrameTime)
	{
		if (!base.IsEnabled(LogLevel.Trace))
		{
			return;
		}
		float motionDuration = currentState.MotionDuration;
		float num = (currentState.SpeedAnimParamClass != null) ? currentState.SpeedAnimParamClass.GetFloatValue() : 1f;
		string format = "[{0}] Triggered info: {1}";
		object[] array = new object[4];
		array[0] = "<b>[{0}]</b> Triggered info {1}";
		array[1] = LogLevel.Debug;
		array[2] = Time.frameCount;
		int num2 = 3;
		string[] array2 = new string[15];
		array2[0] = ((currentState != null) ? currentState.ToString() : null);
		array2[1] = " motDuration ";
		array2[2] = motionDuration.ToString();
		array2[3] = " speedMult ";
		array2[4] = num.ToString();
		array2[5] = " speedMult2 ";
		int num3 = 6;
		float float_ = currentState.Float_0;
		array2[num3] = float_.ToString();
		array2[7] = " currentNormTime ";
		array2[8] = currentNormTime.ToString();
		array2[9] = " absStartFrameTime ";
		array2[10] = absoluteStartFrameTime.ToString();
		array2[11] = " absEndFrameTime ";
		array2[12] = absoluteEndFrameTime.ToString();
		array2[13] = " real motion duration ";
		array2[14] = currentState.Real.ToString();
		array[num2] = string.Concat(array2);
		base.LogTrace(format, array);
	}

	// Token: 0x06006636 RID: 26166 RVA: 0x00422CD0 File Offset: 0x00420ED0
	public void LogTriggeredTransition(TransitionClass triggeredTransition)
	{
		if (!base.IsEnabled(LogLevel.Trace))
		{
			return;
		}
		base.LogTrace("[{0}] Triggered transition: {1}", new object[]
		{
			"<b>[{0}]</b> Triggered transition: {1}",
			LogLevel.Debug,
			Time.frameCount,
			triggeredTransition
		});
	}

	// Token: 0x06006637 RID: 26167 RVA: 0x001BC63C File Offset: 0x001BA83C
	public void LogNotUsed(string notUsedFeature, IAnimator animator)
	{
		base.LogDebug("{0} - not used by FastAC, {1}", new object[]
		{
			notUsedFeature,
			animator
		});
	}

	// Token: 0x06006638 RID: 26168 RVA: 0x00422D20 File Offset: 0x00420F20
	public void LogLayerGetByNameWarning(string layerName, IAnimator animator)
	{
		if (!base.IsEnabled(LogLevel.Warn))
		{
			return;
		}
		string text = string.Empty;
		for (int i = 0; i < animator.layerCount; i++)
		{
			text = text + animator.GetLayerName(i) + ", ";
		}
		base.Log("[{0}][{1}] Attempting to get not existed layer '{2}' index. Available layers: [{3}]", "<color=red>[{0}][{1}] Attempting to get not existed layer '{2}' index. Available layers: [{3}]</color>", LogLevel.Warn, new object[]
		{
			Time.frameCount,
			animator.name,
			layerName,
			text
		});
	}

	// Token: 0x06006639 RID: 26169 RVA: 0x00422DA0 File Offset: 0x00420FA0
	public void LogErrorOnSetLayerWeight(int layerIndex, float weight, IAnimator animator)
	{
		LogLevel warn = LogLevel.Warn;
		this.Log(warn, "[{0}][{1}] Attempting to set layer '{2}' weight: {3}. Layers count: {4}", new object[]
		{
			Time.frameCount,
			animator.name,
			layerIndex,
			weight,
			animator.layerCount
		});
	}

	// Token: 0x0600663A RID: 26170 RVA: 0x00422DFC File Offset: 0x00420FFC
	public void LogErrorOnGetLayerWeight(int layerIndex, IAnimator animator)
	{
		LogLevel warn = LogLevel.Warn;
		this.Log(warn, "[{0}][{1}] Attempting to get layer '{2}'. Layers count: {3}", new object[]
		{
			Time.frameCount,
			animator.name,
			layerIndex,
			animator.layerCount
		});
	}

	// Token: 0x0600663B RID: 26171 RVA: 0x00422E50 File Offset: 0x00421050
	public void LogGetLayerNameWarning(int layerIndex, IAnimator animator)
	{
		base.Log("[{0}][{1}] Attempting to get not existed layer '{2}' name. Layers count: [{3}]", "<color=red>[{0}][{1}] Attempting to get not existed layer '{2}' name. Layers count: [{3}]</color>", LogLevel.Warn, new object[]
		{
			Time.frameCount,
			animator.name,
			layerIndex,
			animator.layerCount
		});
	}
}
