using System;
using System.Runtime.CompilerServices;
using Audio.Data;
using Comfort.Common;
using CommonAssets.Scripts.Audio;
using UnityEngine;

// Token: 0x02001239 RID: 4665
public abstract class GClass2313
{
	// Token: 0x0600932A RID: 37674 RVA: 0x001DA966 File Offset: 0x001D8B66
	public static float ConvertNormalizedVolumeToDB(float volumeNormalized)
	{
		return Mathf.Log10(Mathf.Clamp(volumeNormalized, 0.0001f, 1f)) * 20f;
	}

	// Token: 0x0600932B RID: 37675 RVA: 0x001DA983 File Offset: 0x001D8B83
	public static float ConvertNormalizedValueToCutoffFrequency(float valueNormalized)
	{
		return valueNormalized * ((float)AudioSettings.outputSampleRate / 2f);
	}

	// Token: 0x0600932C RID: 37676 RVA: 0x001DA993 File Offset: 0x001D8B93
	public static float ConvertPercentageToDB(int percentage, float maxVolumeDb = 0f)
	{
		percentage = Mathf.Clamp(percentage, 0, 100);
		return maxVolumeDb + 20f * Mathf.Log10((float)percentage / 100f);
	}

	// Token: 0x0600932D RID: 37677 RVA: 0x004B6EE0 File Offset: 0x004B50E0
	public static float CalculateHeightPercentageRelativeToBounds(Vector3 point, in Bounds bounds)
	{
		Bounds bounds2 = bounds;
		float y = bounds2.size.y;
		float y2 = point.y;
		bounds2 = bounds;
		return Mathf.Clamp(y2 - bounds2.min.y, 0f, y) / y * 100f;
	}

	// Token: 0x0600932E RID: 37678 RVA: 0x001DA9B7 File Offset: 0x001D8BB7
	public static float CalculateSoundDelay(float distance)
	{
		return distance / 343.2f;
	}

	// Token: 0x0600932F RID: 37679 RVA: 0x001DA9C0 File Offset: 0x001D8BC0
	public static bool IsInRange(Vector3 position, float maxDistance)
	{
		return GClass2313.GetSqrDistanceToListener(position) < maxDistance * maxDistance;
	}

	// Token: 0x06009330 RID: 37680 RVA: 0x001DA9CD File Offset: 0x001D8BCD
	public static bool IsInRange(float sqrDistanceToListener, float maxDistance)
	{
		return sqrDistanceToListener < maxDistance * maxDistance;
	}

	// Token: 0x06009331 RID: 37681 RVA: 0x001DA9D5 File Offset: 0x001D8BD5
	public static float GetSqrDistanceToListener(Vector3 position)
	{
		if (!CameraClass.Exist)
		{
			return float.MaxValue;
		}
		return CameraClass.Instance.SqrDistance(position);
	}

	// Token: 0x06009332 RID: 37682 RVA: 0x001DA9EF File Offset: 0x001D8BEF
	public static float CalculatePhysicSoundDelay(Vector3 soundPosition)
	{
		return (CameraClass.Exist ? CameraClass.Instance.Distance(soundPosition) : 0f) / 343.2f;
	}

	// Token: 0x06009333 RID: 37683 RVA: 0x001DAA10 File Offset: 0x001D8C10
	public static float CalculatePhysicSoundDelay(Vector3 listenerPosition, Vector3 soundPosition)
	{
		return Vector3.Distance(listenerPosition, soundPosition) / 343.2f;
	}

	// Token: 0x06009334 RID: 37684 RVA: 0x004B6F30 File Offset: 0x004B5130
	public static float CalculateVolumeInDB(float baseDb, float multiplier)
	{
		float f = Mathf.Pow(10f, baseDb / 20f) * multiplier;
		return 20f * Mathf.Log10(f);
	}

	// Token: 0x06009335 RID: 37685 RVA: 0x001DAA1F File Offset: 0x001D8C1F
	public static AudioClip CreateEmptyMonoClip()
	{
		return AudioClip.Create("empty_clip", 4096, 1, AudioSettings.outputSampleRate, false);
	}

	// Token: 0x06009336 RID: 37686 RVA: 0x004B6F60 File Offset: 0x004B5160
	public static void ResetAudioBuffer()
	{
		AudioListener.pause = true;
		AudioConfiguration configuration = AudioSettings.GetConfiguration();
		configuration.dspBufferSize = 0;
		GClass722 instance = GClass722.Instance;
		if (!AudioSettings.Reset(configuration) && instance != null)
		{
			instance.LogError("Audio buffer not reset", Array.Empty<object>());
		}
		if (Singleton<SharedGameSettingsClass>.Instantiated)
		{
			Singleton<SharedGameSettingsClass>.Instance.Sound.Settings.ForceApplyVolumeSettings();
		}
		int num;
		int num2;
		AudioSettings.GetDSPBufferSize(out num, out num2);
		if (instance != null)
		{
			instance.LogInfo(string.Format("Current DSP buffer length: {0}, buffers num: {1}", num, num2), Array.Empty<object>());
		}
		AudioListener.pause = false;
	}

	// Token: 0x06009337 RID: 37687 RVA: 0x004B6FF0 File Offset: 0x004B51F0
	public static bool CheckClipping(float[] samples)
	{
		bool result = false;
		for (int i = 0; i < samples.Length; i++)
		{
			if (Mathf.Abs(samples[i]) > 1f)
			{
				result = true;
				return result;
			}
		}
		return result;
	}

	// Token: 0x06009338 RID: 37688 RVA: 0x004B7024 File Offset: 0x004B5224
	public static float GetOutputVolume(float[] samples)
	{
		if (samples.Length == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (float num2 in samples)
		{
			num += num2 * num2;
		}
		float num3 = Mathf.Sqrt(num / (float)samples.Length);
		if (num3 <= 0f)
		{
			return -80f;
		}
		float num4 = GClass2313.ConvertRmsToDecibels(num3, -80f, 1f);
		num4 = Mathf.Clamp(num4, -80f, 0f);
		if (float.IsNaN(num4))
		{
			return 0f;
		}
		return (float)Math.Round((double)num4, 2);
	}

	// Token: 0x06009339 RID: 37689 RVA: 0x004B70B8 File Offset: 0x004B52B8
	public static float ConvertRmsToDecibels(float rms, float minDb, float refValue)
	{
		float num = rms / refValue;
		if (num <= 0f)
		{
			return 0f;
		}
		return Mathf.Max(minDb, 20f * Mathf.Log10(num));
	}

	// Token: 0x0600933A RID: 37690 RVA: 0x004B70EC File Offset: 0x004B52EC
	public static Func<float, float> GetEasingFunction(EAudioFadeType fadeType)
	{
		Func<float, float> result;
		switch (fadeType)
		{
		case EAudioFadeType.Linear:
			result = new Func<float, float>(GClass2313.Class1531.class1531_0.method_0);
			break;
		case EAudioFadeType.EaseIn:
			result = new Func<float, float>(GClass2313.EaseInInterpolation);
			break;
		case EAudioFadeType.EaseOut:
			result = new Func<float, float>(GClass2313.EaseOutInterpolation);
			break;
		case EAudioFadeType.EaseInOut:
			result = new Func<float, float>(GClass2313.EaseInOutInterpolation);
			break;
		case EAudioFadeType.Exponential:
			result = new Func<float, float>(GClass2313.ExponentialInterpolation);
			break;
		case EAudioFadeType.InverseExponential:
			result = new Func<float, float>(GClass2313.InverseExponentialInterpolation);
			break;
		case EAudioFadeType.Logarithmic:
			result = new Func<float, float>(GClass2313.LogarithmicInterpolation);
			break;
		case EAudioFadeType.SmoothStep:
			result = new Func<float, float>(GClass2313.SmoothStepInterpolation);
			break;
		case EAudioFadeType.Logistic:
			result = new Func<float, float>(GClass2313.LogisticInterpolation);
			break;
		default:
			throw new ArgumentOutOfRangeException("fadeType", fadeType, null);
		}
		return result;
	}

	// Token: 0x0600933B RID: 37691 RVA: 0x001DAA37 File Offset: 0x001D8C37
	public static float EaseInInterpolation(float t)
	{
		return t * t;
	}

	// Token: 0x0600933C RID: 37692 RVA: 0x001DAA3C File Offset: 0x001D8C3C
	public static float EaseOutInterpolation(float t)
	{
		return 1f - (1f - t) * (1f - t);
	}

	// Token: 0x0600933D RID: 37693 RVA: 0x001DAA53 File Offset: 0x001D8C53
	public static float EaseInOutInterpolation(float t)
	{
		if (t >= 0.5f)
		{
			return 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
		}
		return 2f * t * t;
	}

	// Token: 0x0600933E RID: 37694 RVA: 0x001DAA8A File Offset: 0x001D8C8A
	public static float ExponentialInterpolation(float t)
	{
		return Mathf.Pow(2f, 10f * (t - 1f));
	}

	// Token: 0x0600933F RID: 37695 RVA: 0x001DAAA3 File Offset: 0x001D8CA3
	public static float LogarithmicInterpolation(float t)
	{
		return Mathf.Log10(t * 9f + 1f);
	}

	// Token: 0x06009340 RID: 37696 RVA: 0x001DAAB7 File Offset: 0x001D8CB7
	public static float InverseExponentialInterpolation(float t)
	{
		return 1f - Mathf.Pow(2f, -10f * t);
	}

	// Token: 0x06009341 RID: 37697 RVA: 0x001DAAD0 File Offset: 0x001D8CD0
	public static float SmoothStepInterpolation(float t)
	{
		return t * t * t * (t * (t * 6f - 15f) + 10f);
	}

	// Token: 0x06009342 RID: 37698 RVA: 0x001DAAED File Offset: 0x001D8CED
	public static float LogisticInterpolation(float t)
	{
		return 1f / (1f + Mathf.Exp(-10f * (t - 0.5f)));
	}

	// Token: 0x06009343 RID: 37699 RVA: 0x004B71D0 File Offset: 0x004B53D0
	public static float EvaluateFade(EAudioFadeType fadeType, float t)
	{
		switch (fadeType)
		{
		case EAudioFadeType.Linear:
			return t;
		case EAudioFadeType.EaseIn:
			return GClass2313.EaseInInterpolation(t);
		case EAudioFadeType.EaseOut:
			return GClass2313.EaseOutInterpolation(t);
		case EAudioFadeType.EaseInOut:
			return GClass2313.EaseInOutInterpolation(t);
		case EAudioFadeType.Exponential:
			return GClass2313.ExponentialInterpolation(t);
		case EAudioFadeType.InverseExponential:
			return GClass2313.InverseExponentialInterpolation(t);
		case EAudioFadeType.Logarithmic:
			return GClass2313.LogarithmicInterpolation(t);
		case EAudioFadeType.SmoothStep:
			return GClass2313.SmoothStepInterpolation(t);
		case EAudioFadeType.Logistic:
			return GClass2313.LogisticInterpolation(t);
		default:
			return t;
		}
	}

	// Token: 0x06009344 RID: 37700 RVA: 0x004B7244 File Offset: 0x004B5444
	public static EAudioQuality GetQualityByLogicCores()
	{
		int processorCount = SystemInfo.processorCount;
		if (processorCount >= 12)
		{
			return EAudioQuality.High;
		}
		if (processorCount < 8)
		{
			return EAudioQuality.Low;
		}
		return EAudioQuality.Medium;
	}

	// Token: 0x04007AAB RID: 31403
	public const float SOUND_SPEED_MS = 343.2f;

	// Token: 0x04007AAC RID: 31404
	public const float MIN_DB = -80f;

	// Token: 0x04007AAD RID: 31405
	public const float MAX_DB = 0f;

	// Token: 0x04007AAE RID: 31406
	public const float DECIBEL_SCALE_FACTOR = 20f;

	// Token: 0x02002B31 RID: 11057
	[CompilerGenerated]
	[Serializable]
	public class Class1531
	{
		// Token: 0x06012C03 RID: 76803 RVA: 0x00243F31 File Offset: 0x00242131
		public float method_0(float t)
		{
			return t;
		}

		// Token: 0x0400F531 RID: 62769
		public static readonly GClass2313.Class1531 class1531_0 = new GClass2313.Class1531();

		// Token: 0x0400F532 RID: 62770
		public static Func<float, float> func_0;
	}
}
