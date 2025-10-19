using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using uLipSync;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009FB RID: 2555
	public class LipSyncPlayer : MonoBehaviour
	{
		// Token: 0x140000FA RID: 250
		// (add) Token: 0x0600531E RID: 21278 RVA: 0x003D73D0 File Offset: 0x003D55D0
		// (remove) Token: 0x0600531F RID: 21279 RVA: 0x003D7408 File Offset: 0x003D5608
		public event Action OnStartPlay
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140000FB RID: 251
		// (add) Token: 0x06005320 RID: 21280 RVA: 0x003D7440 File Offset: 0x003D5640
		// (remove) Token: 0x06005321 RID: 21281 RVA: 0x003D7478 File Offset: 0x003D5678
		public event Action OnStopPlay
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_3;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_3;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140000FC RID: 252
		// (add) Token: 0x06005322 RID: 21282 RVA: 0x003D74B0 File Offset: 0x003D56B0
		// (remove) Token: 0x06005323 RID: 21283 RVA: 0x003D74E4 File Offset: 0x003D56E4
		public static event Action<string> TestOnStartPlay
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = LipSyncPlayer.action_4;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref LipSyncPlayer.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = LipSyncPlayer.action_4;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref LipSyncPlayer.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06005324 RID: 21284 RVA: 0x001AF801 File Offset: 0x001ADA01
		// (set) Token: 0x06005325 RID: 21285 RVA: 0x001AF809 File Offset: 0x001ADA09
		public bool IsPlaying { get; set; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06005326 RID: 21286 RVA: 0x001AF812 File Offset: 0x001ADA12
		// (set) Token: 0x06005327 RID: 21287 RVA: 0x001AF81A File Offset: 0x001ADA1A
		public bool IsAllowPlaySound
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
				if (!this.bool_0)
				{
					this.method_8();
				}
			}
		}

		// Token: 0x06005328 RID: 21288 RVA: 0x003D7518 File Offset: 0x003D5718
		public void ApplySettings(GameObject source, GameObject target)
		{
			uLipSyncBlendShape component = source.GetComponent<uLipSyncBlendShape>();
			if (!(component == null) && !(component.skinnedMeshRenderer == null))
			{
				this.list_0 = component.blendShapes;
				this.minVolume = component.minVolume;
				this.maxVolume = component.maxVolume;
				this.smoothness = component.smoothness;
				component.updateMethod = UpdateMethod.External;
				this.skinnedMeshRenderer_0 = base.transform.Find(component.skinnedMeshRenderer.gameObject.name).GetComponent<SkinnedMeshRenderer>();
				uLipSyncBakedDataPlayer component2 = source.GetComponent<uLipSyncBakedDataPlayer>();
				if (component2 != null)
				{
					this.playVolume = component2.volume;
					this.timeOffset = component2.timeOffset;
					component2.playOnAwake = false;
					this.audioSource_0 = component2.audioSource;
				}
				this.animator_0 = target.GetComponent<Animator>();
				if (this.audioSource_0 == null)
				{
					this.audioSource_0 = target.GetComponent<AudioSource>();
				}
				this.bool_1 = (this.animator_0 != null && this.list_0 != null);
				return;
			}
		}

		// Token: 0x06005329 RID: 21289 RVA: 0x003D7628 File Offset: 0x003D5828
		public void StartPlay(BakedData bakedData)
		{
			if (!this.bool_1)
			{
				return;
			}
			bool flag = this.StopPlay();
			this.curveData_0 = Array.Empty<BakedDataWithCurves.CurveData>();
			BakedDataWithCurves bakedDataWithCurves = bakedData as BakedDataWithCurves;
			if (bakedDataWithCurves != null && bakedDataWithCurves.curves != null)
			{
				this.curveData_0 = bakedDataWithCurves.curves.ToArray();
			}
			this.bakedData_0 = bakedData;
			this.audioClip_0 = bakedData.audioClip;
			Action<string> action = this.action_0;
			if (action != null)
			{
				action(this.audioClip_0.name);
			}
			this.action_0 = null;
			if (flag)
			{
				this.float_1 = 0f;
				this.float_0 = 0f;
			}
			this.float_4 = 0f;
			this.float_2 = 0f;
			this.IsPlaying = true;
			if (this.IsAllowPlaySound)
			{
				this.method_5();
			}
			this.method_10();
			this.UpdatePlay(0f);
			Action action2 = this.action_2;
			if (action2 != null)
			{
				action2();
			}
			Action<string> action3 = LipSyncPlayer.action_4;
			if (action3 == null)
			{
				return;
			}
			action3(bakedData.name);
		}

		// Token: 0x0600532A RID: 21290 RVA: 0x003D7724 File Offset: 0x003D5924
		public void UpdatePlay(float normalizedTime)
		{
			if (!this.bool_1)
			{
				return;
			}
			if (Math.Abs(this.float_2 - normalizedTime) > Mathf.Epsilon)
			{
				float num = Mathf.Abs(this.float_2 - normalizedTime);
				this.float_3 = num * this.bakedData_0.duration;
				this.float_2 = normalizedTime;
			}
			else
			{
				this.float_3 = Time.deltaTime;
			}
			BakedFrame frame = this.bakedData_0.GetFrame(normalizedTime * this.bakedData_0.duration);
			frame.volume *= this.playVolume;
			LipSyncInfo lipSyncInfo = BakedData.GetLipSyncInfo(frame);
			this.method_9(normalizedTime);
			this.ApplyBakeFrame(lipSyncInfo);
			this.float_4 = this.bakedData_0.duration * normalizedTime;
		}

		// Token: 0x0600532B RID: 21291 RVA: 0x003D77D8 File Offset: 0x003D59D8
		public void LateUpdate()
		{
			if (this.lipSyncInfo_0.phonemeRatios == null)
			{
				return;
			}
			this.method_0();
			this.method_1();
			this.method_2();
			if (Mathf.Approximately(this.float_0, 0f))
			{
				this.method_3();
				this.lipSyncInfo_0 = default(LipSyncInfo);
			}
		}

		// Token: 0x0600532C RID: 21292 RVA: 0x001AF831 File Offset: 0x001ADA31
		public void ApplyBakeFrame(LipSyncInfo info)
		{
			this.lipSyncInfo_0 = info;
		}

		// Token: 0x0600532D RID: 21293 RVA: 0x001AF83A File Offset: 0x001ADA3A
		public void ContinueDetachedPlay()
		{
			this.coroutine_0 = base.StartCoroutine(this.method_7(this.float_4));
		}

		// Token: 0x0600532E RID: 21294 RVA: 0x003D782C File Offset: 0x003D5A2C
		public bool StopPlay()
		{
			if (!this.bool_1)
			{
				return false;
			}
			bool result = false;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
				result = true;
			}
			if (this.action_1 != null)
			{
				this.action_1();
				this.action_1 = null;
			}
			if (this.IsPlaying)
			{
				Action action = this.action_3;
				if (action != null)
				{
					action();
				}
			}
			this.method_10();
			this.method_8();
			this.float_4 = 0f;
			this.float_2 = 0f;
			this.IsPlaying = false;
			return result;
		}

		// Token: 0x0600532F RID: 21295 RVA: 0x003D78C0 File Offset: 0x003D5AC0
		public void method_0()
		{
			float num = 0f;
			if (this.lipSyncInfo_0.rawVolume > 0f)
			{
				num = Mathf.Log10(this.lipSyncInfo_0.rawVolume);
				num = (num - this.minVolume) / Mathf.Max(this.maxVolume - this.minVolume, 0.0001f);
				num = Mathf.Clamp(num, 0f, 1f);
			}
			this.float_0 = this.method_4(this.float_0, num, ref this.float_1);
		}

		// Token: 0x06005330 RID: 21296 RVA: 0x003D7944 File Offset: 0x003D5B44
		public void method_1()
		{
			float num = 0f;
			Dictionary<string, float> phonemeRatios = this.lipSyncInfo_0.phonemeRatios;
			foreach (uLipSyncBlendShape.BlendShapeInfo blendShapeInfo in this.list_0)
			{
				float target = 0f;
				if (phonemeRatios != null && !string.IsNullOrEmpty(blendShapeInfo.phoneme))
				{
					phonemeRatios.TryGetValue(blendShapeInfo.phoneme, out target);
				}
				float weightVelocity = blendShapeInfo.weightVelocity;
				blendShapeInfo.weight = this.method_4(blendShapeInfo.weight, target, ref weightVelocity);
				blendShapeInfo.weightVelocity = weightVelocity;
				num += blendShapeInfo.weight;
			}
			foreach (uLipSyncBlendShape.BlendShapeInfo blendShapeInfo2 in this.list_0)
			{
				blendShapeInfo2.weight = ((num > 0f) ? (blendShapeInfo2.weight / num) : 0f);
			}
		}

		// Token: 0x06005331 RID: 21297 RVA: 0x003D7A54 File Offset: 0x003D5C54
		public void method_2()
		{
			if (!this.skinnedMeshRenderer_0)
			{
				return;
			}
			foreach (uLipSyncBlendShape.BlendShapeInfo blendShapeInfo in this.list_0)
			{
				if (blendShapeInfo.index >= 0)
				{
					this.skinnedMeshRenderer_0.SetBlendShapeWeight(blendShapeInfo.index, 0f);
				}
			}
			foreach (uLipSyncBlendShape.BlendShapeInfo blendShapeInfo2 in this.list_0)
			{
				if (blendShapeInfo2.index >= 0)
				{
					float num = this.skinnedMeshRenderer_0.GetBlendShapeWeight(blendShapeInfo2.index);
					num += blendShapeInfo2.weight * blendShapeInfo2.maxWeight * this.float_0 * 100f;
					this.skinnedMeshRenderer_0.SetBlendShapeWeight(blendShapeInfo2.index, num);
				}
			}
		}

		// Token: 0x06005332 RID: 21298 RVA: 0x003D7B54 File Offset: 0x003D5D54
		public void method_3()
		{
			foreach (uLipSyncBlendShape.BlendShapeInfo blendShapeInfo in this.list_0)
			{
				this.skinnedMeshRenderer_0.SetBlendShapeWeight(blendShapeInfo.index, 0f);
			}
		}

		// Token: 0x06005333 RID: 21299 RVA: 0x001AF854 File Offset: 0x001ADA54
		public float method_4(float value, float target, ref float velocity)
		{
			return Mathf.SmoothDamp(value, target, ref velocity, this.smoothness);
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x001AF864 File Offset: 0x001ADA64
		public void method_5()
		{
			this.audioSource_0.clip = this.audioClip_0;
			this.audioSource_0.volume = this.playVolume;
			this.audioSource_0.loop = false;
			this.audioSource_0.PlayDelayed(0.01f);
		}

		// Token: 0x06005335 RID: 21301 RVA: 0x001AF8A4 File Offset: 0x001ADAA4
		public void method_6(AnimationTrack data, Action<string> onStart, Action onFinish)
		{
			this.action_0 = onStart;
			this.StartPlay(data.GetBackedDataForPlay());
			this.action_1 = onFinish;
			this.coroutine_0 = base.StartCoroutine(this.method_7(0f));
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x001AF8D7 File Offset: 0x001ADAD7
		public IEnumerator method_7(float startTime)
		{
			LipSyncPlayer.Class743 @class = new LipSyncPlayer.Class743(0);
			@class.lipSyncPlayer_0 = this;
			@class.startTime = startTime;
			return @class;
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x001AF8ED File Offset: 0x001ADAED
		public void method_8()
		{
			this.audioSource_0.Stop();
		}

		// Token: 0x06005338 RID: 21304 RVA: 0x003D7BB8 File Offset: 0x003D5DB8
		public void method_9(float normalizedTime)
		{
			if (this.curveData_0 == null)
			{
				return;
			}
			foreach (BakedDataWithCurves.CurveData curveData in this.curveData_0)
			{
				float value = curveData.curve.Evaluate(normalizedTime * this.bakedData_0.duration);
				if (curveData.isBlendShape)
				{
					this.skinnedMeshRenderer_0.SetBlendShapeWeight(curveData.blendShapeIndex, value);
				}
				else
				{
					this.animator_0.SetFloat(this.method_11(curveData.paramName), value);
				}
			}
		}

		// Token: 0x06005339 RID: 21305 RVA: 0x003D7C34 File Offset: 0x003D5E34
		public void method_10()
		{
			if (this.curveData_0 == null)
			{
				return;
			}
			foreach (BakedDataWithCurves.CurveData curveData in this.curveData_0)
			{
				if (curveData.isBlendShape)
				{
					this.skinnedMeshRenderer_0.SetBlendShapeWeight(curveData.blendShapeIndex, curveData.resetValue);
				}
				else
				{
					this.animator_0.SetFloat(this.method_11(curveData.paramName), curveData.resetValue);
				}
			}
		}

		// Token: 0x0600533A RID: 21306 RVA: 0x003D7CA4 File Offset: 0x003D5EA4
		public int method_11(string param)
		{
			if (this.dictionary_0 == null)
			{
				this.dictionary_0 = new Dictionary<string, int>();
			}
			int result;
			if (this.dictionary_0.TryGetValue(param, out result))
			{
				return result;
			}
			return this.dictionary_0[param] = Animator.StringToHash(param);
		}

		// Token: 0x0600533B RID: 21307 RVA: 0x003D7CEC File Offset: 0x003D5EEC
		public static LipSyncPlayer GetPlayer(GameObject target)
		{
			LipSyncPlayer lipSyncPlayer = target.GetComponent<LipSyncPlayer>();
			if (lipSyncPlayer == null)
			{
				lipSyncPlayer = target.AddComponent<LipSyncPlayer>();
				lipSyncPlayer.ApplySettings(target, target);
			}
			return lipSyncPlayer;
		}

		// Token: 0x0600533C RID: 21308 RVA: 0x001AF8FA File Offset: 0x001ADAFA
		public static void Play(AnimationTrack data, GameObject target, Action<string> onStart, Action onFinish)
		{
			LipSyncPlayer.GetPlayer(target).method_6(data, onStart, onFinish);
		}

		// Token: 0x040049AB RID: 18859
		private SkinnedMeshRenderer skinnedMeshRenderer_0;

		// Token: 0x040049AC RID: 18860
		private BakedData bakedData_0;

		// Token: 0x040049AD RID: 18861
		private BakedDataWithCurves.CurveData[] curveData_0;

		// Token: 0x040049AE RID: 18862
		private List<uLipSyncBlendShape.BlendShapeInfo> list_0;

		// Token: 0x040049AF RID: 18863
		[SerializeField]
		private float minVolume = -2.5f;

		// Token: 0x040049B0 RID: 18864
		[SerializeField]
		private float maxVolume = -1.5f;

		// Token: 0x040049B1 RID: 18865
		[SerializeField]
		private float smoothness = 0.05f;

		// Token: 0x040049B2 RID: 18866
		[SerializeField]
		private float timeOffset = 0.1f;

		// Token: 0x040049B3 RID: 18867
		[SerializeField]
		private float playVolume = 1f;

		// Token: 0x040049B4 RID: 18868
		private AudioClip audioClip_0;

		// Token: 0x040049B5 RID: 18869
		private AudioSource audioSource_0;

		// Token: 0x040049B6 RID: 18870
		private Animator animator_0;

		// Token: 0x040049B7 RID: 18871
		private bool bool_0 = true;

		// Token: 0x040049B8 RID: 18872
		private float float_0;

		// Token: 0x040049B9 RID: 18873
		private float float_1;

		// Token: 0x040049BA RID: 18874
		private bool bool_1;

		// Token: 0x040049BB RID: 18875
		private float float_2;

		// Token: 0x040049BC RID: 18876
		private float float_3 = 0.016666668f;

		// Token: 0x040049BD RID: 18877
		private float float_4;

		// Token: 0x040049BE RID: 18878
		private Dictionary<string, int> dictionary_0;

		// Token: 0x040049BF RID: 18879
		private Action<string> action_0;

		// Token: 0x040049C0 RID: 18880
		private Action action_1;

		// Token: 0x040049C1 RID: 18881
		private Coroutine coroutine_0;

		// Token: 0x040049C2 RID: 18882
		private LipSyncInfo lipSyncInfo_0;

		// Token: 0x040049C3 RID: 18883
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x040049C4 RID: 18884
		[CompilerGenerated]
		private Action action_3;

		// Token: 0x040049C5 RID: 18885
		[CompilerGenerated]
		private static Action<string> action_4;

		// Token: 0x040049C6 RID: 18886
		[CompilerGenerated]
		private bool bool_2;
	}
}
