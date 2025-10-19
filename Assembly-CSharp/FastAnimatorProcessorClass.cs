using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using FastAnimatorSystem;
using UnityEngine;

// Token: 0x02000CE7 RID: 3303
public class FastAnimatorProcessorClass : IAnimator, IAnimatorNotificator
{
	// Token: 0x17000E58 RID: 3672
	// (get) Token: 0x0600663C RID: 26172 RVA: 0x001BC657 File Offset: 0x001BA857
	public int Int32_0
	{
		get
		{
			if (this.Int_0 == -2147483648)
			{
				this.Int_0 = this.GetLayerIndex("TagillaSyncLayerForRegularOperations");
			}
			return this.Int_0;
		}
	}

	// Token: 0x0600663D RID: 26173 RVA: 0x00422EA8 File Offset: 0x004210A8
	public FastAnimatorProcessorClass(FastAnimatorControllerClass fastAnimatorController, Dictionary<int, GClass1448> computedNodes, Transform rootBone, GInterface123 playableAnimator)
	{
		if (FastAnimatorProcessorClass.Gclass713_0 == null)
		{
			FastAnimatorProcessorClass.Gclass713_0 = new GClass713(LoggerMode.Add);
		}
		this.Dictionary_0 = computedNodes;
		this.Transform_0 = rootBone;
		this.Ginterface123_0 = playableAnimator;
		this.FastAnimatorController = fastAnimatorController;
		this.Reset();
		if (computedNodes == null)
		{
			return;
		}
		foreach (GClass1312 gclass in this.FastAnimatorController.AllStates)
		{
			if (gclass is GClass1320)
			{
				GClass1320 gclass2 = gclass as GClass1320;
				if (this.Dictionary_0.ContainsKey(gclass.Hash))
				{
					gclass2.InitParametersCacheAndRootMotionTable(this.Gclass1342_0, this.Dictionary_0[gclass.Hash]);
				}
			}
		}
	}

	// Token: 0x0600663E RID: 26174 RVA: 0x00422F90 File Offset: 0x00421190
	public bool Reset()
	{
		this.FastControllerInfo = new GClass1343(this.FastAnimatorController);
		this.Gclass1342_0 = new FastAnimatorProcessorClass.GClass1342(this.FastAnimatorController, FastAnimatorProcessorClass.Gclass713_0);
		this.Bool_0 = false;
		this.FastAnimatorController.ResetCache();
		this.method_0();
		return true;
	}

	// Token: 0x0600663F RID: 26175 RVA: 0x001BC67D File Offset: 0x001BA87D
	public GInterface134 GetParametersCache()
	{
		return this.Gclass1342_0;
	}

	// Token: 0x06006640 RID: 26176 RVA: 0x00422FE0 File Offset: 0x004211E0
	public void method_0()
	{
		foreach (SpeedAnimParamClass speedAnimParamClass in this.FastAnimatorController.List_0)
		{
			if (!speedAnimParamClass.IsControlledByAnimationCurve)
			{
				switch (speedAnimParamClass.ValueType)
				{
				case ThresholdClass.EAnimatorValueType.Undefined:
					throw new NotImplementedException("parameter.ValueType == AnimatorValue.EAnimatorValueType.Undefined");
				case ThresholdClass.EAnimatorValueType.Int:
					speedAnimParamClass.SetValue(speedAnimParamClass.DefaultIntValue);
					break;
				case ThresholdClass.EAnimatorValueType.Float:
					speedAnimParamClass.SetValue(speedAnimParamClass.DefaultFloatValue);
					break;
				case ThresholdClass.EAnimatorValueType.Boolean:
					speedAnimParamClass.SetValue(speedAnimParamClass.DefaultBoolValue);
					break;
				case ThresholdClass.EAnimatorValueType.Trigger:
					speedAnimParamClass.SetValue(speedAnimParamClass.DefaultBoolValue);
					break;
				}
			}
		}
	}

	// Token: 0x17000E59 RID: 3673
	// (get) Token: 0x06006641 RID: 26177 RVA: 0x001BC685 File Offset: 0x001BA885
	public string name
	{
		get
		{
			return this.FastAnimatorController.Name;
		}
	}

	// Token: 0x17000E5A RID: 3674
	// (get) Token: 0x06006642 RID: 26178 RVA: 0x001BC692 File Offset: 0x001BA892
	// (set) Token: 0x06006643 RID: 26179 RVA: 0x001BC69A File Offset: 0x001BA89A
	public bool enabled
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			this.Bool_1 = value;
		}
	}

	// Token: 0x17000E5B RID: 3675
	// (get) Token: 0x06006644 RID: 26180 RVA: 0x001BC6A3 File Offset: 0x001BA8A3
	// (set) Token: 0x06006645 RID: 26181 RVA: 0x001BC6BD File Offset: 0x001BA8BD
	public RuntimeAnimatorController runtimeAnimatorController
	{
		get
		{
			this.Reset();
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("Get::runtimeAnimatorController", this);
			return null;
		}
		set
		{
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("Set::runtimeAnimatorController", this);
		}
	}

	// Token: 0x17000E5C RID: 3676
	// (get) Token: 0x06006646 RID: 26182 RVA: 0x001BC6CF File Offset: 0x001BA8CF
	// (set) Token: 0x06006647 RID: 26183 RVA: 0x001BC6D7 File Offset: 0x001BA8D7
	public AnimatorUpdateMode updateMode
	{
		get
		{
			return this.AnimatorUpdateMode_0;
		}
		set
		{
			this.AnimatorUpdateMode_0 = value;
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("Set::_animatorUpdateMode", this);
		}
	}

	// Token: 0x17000E5D RID: 3677
	// (get) Token: 0x06006648 RID: 26184 RVA: 0x001BC6F0 File Offset: 0x001BA8F0
	// (set) Token: 0x06006649 RID: 26185 RVA: 0x001BC6F8 File Offset: 0x001BA8F8
	public AnimatorCullingMode cullingMode { get; set; }

	// Token: 0x17000E5E RID: 3678
	// (get) Token: 0x0600664A RID: 26186 RVA: 0x001BC701 File Offset: 0x001BA901
	public int layerCount
	{
		get
		{
			return this.FastAnimatorController.LayersCount;
		}
	}

	// Token: 0x17000E5F RID: 3679
	// (get) Token: 0x0600664B RID: 26187 RVA: 0x001BC70E File Offset: 0x001BA90E
	// (set) Token: 0x0600664C RID: 26188 RVA: 0x001BC716 File Offset: 0x001BA916
	public float speed
	{
		get
		{
			return this.Float_1;
		}
		set
		{
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("Set::_speed", this);
			this.Float_1 = value;
		}
	}

	// Token: 0x0600664D RID: 26189 RVA: 0x001BC72F File Offset: 0x001BA92F
	public AnimatorParameterInfo GetParameter(int parameterIndex)
	{
		return this.method_1(this.FastAnimatorController.GetParameter(parameterIndex));
	}

	// Token: 0x0600664E RID: 26190 RVA: 0x001BC743 File Offset: 0x001BA943
	public AnimatorParameterInfo method_1(SpeedAnimParamClass parameter)
	{
		return new AnimatorParameterInfo(parameter.NameHash, FastAnimatorProcessorClass.smethod_0(parameter.ValueType));
	}

	// Token: 0x0600664F RID: 26191 RVA: 0x001BC75B File Offset: 0x001BA95B
	public static AnimatorControllerParameterType smethod_0(ThresholdClass.EAnimatorValueType parameterType)
	{
		switch (parameterType)
		{
		case ThresholdClass.EAnimatorValueType.Int:
			return AnimatorControllerParameterType.Int;
		case ThresholdClass.EAnimatorValueType.Float:
			return AnimatorControllerParameterType.Float;
		case ThresholdClass.EAnimatorValueType.Boolean:
			return AnimatorControllerParameterType.Bool;
		case ThresholdClass.EAnimatorValueType.Trigger:
			return AnimatorControllerParameterType.Trigger;
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x17000E60 RID: 3680
	// (get) Token: 0x06006650 RID: 26192 RVA: 0x001BC781 File Offset: 0x001BA981
	public int parameterCount
	{
		get
		{
			return this.FastAnimatorController.ParametersCount;
		}
	}

	// Token: 0x17000E61 RID: 3681
	// (get) Token: 0x06006651 RID: 26193 RVA: 0x004230A4 File Offset: 0x004212A4
	public Vector3 deltaPosition
	{
		get
		{
			int layerIndex = (this.Int32_0 < 0 || this.GetLayerWeight(this.Int32_0) <= 0f || this.GetCurrentAnimatorStateInfo(this.Int32_0).IsName("TagillaOverride.SledgeHammer_Idle")) ? 0 : this.Int32_0;
			GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
			Vector3 vector = this.method_2(stateInfo.CurrentState, stateInfo.CurrentStateNormalizedTime);
			if (this.IsInTransition(layerIndex) && stateInfo.Transition.Duration >= Mathf.Epsilon)
			{
				Vector3 a = this.method_2(stateInfo.DestinationState, stateInfo.DestinationStateNormalizedTime);
				float num = stateInfo.TransitionAbsTime / stateInfo.TransitionAbsDuration;
				return Time.timeScale * (this.Transform_0.rotation * (vector * (1f - num) + a * num));
			}
			return Time.timeScale * (this.Transform_0.rotation * vector);
		}
	}

	// Token: 0x17000E62 RID: 3682
	// (get) Token: 0x06006652 RID: 26194 RVA: 0x004231A4 File Offset: 0x004213A4
	public Quaternion deltaRotation
	{
		get
		{
			int layerIndex = (this.Int32_0 < 0 || this.GetLayerWeight(this.Int32_0) <= 0f || this.GetCurrentAnimatorStateInfo(this.Int32_0).IsName("TagillaOverride.SledgeHammer_Idle")) ? 0 : this.Int32_0;
			GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
			if (stateInfo.CurrentState == null)
			{
				return Quaternion.identity;
			}
			Quaternion quaternion = this.method_3(stateInfo.CurrentState);
			if (this.IsInTransition(layerIndex) && stateInfo.Transition.Duration >= Mathf.Epsilon)
			{
				Quaternion quaternion2 = this.method_3(stateInfo.DestinationState);
				float num = stateInfo.TransitionAbsTime / stateInfo.TransitionAbsDuration;
				float num2 = 1f - num;
				return new Quaternion(quaternion.x * num2 + quaternion2.x * num, quaternion.y * num2 + quaternion2.y * num, quaternion.z * num2 + quaternion2.z * num, quaternion.w * num2 + quaternion2.w * num);
			}
			return quaternion;
		}
	}

	// Token: 0x14000124 RID: 292
	// (add) Token: 0x06006653 RID: 26195 RVA: 0x004232B4 File Offset: 0x004214B4
	// (remove) Token: 0x06006654 RID: 26196 RVA: 0x004232EC File Offset: 0x004214EC
	public event Action<int, bool> OnBoolValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = this.action_0;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = this.action_0;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000125 RID: 293
	// (add) Token: 0x06006655 RID: 26197 RVA: 0x00423324 File Offset: 0x00421524
	// (remove) Token: 0x06006656 RID: 26198 RVA: 0x0042335C File Offset: 0x0042155C
	public event Action<int, int> OnIntegerValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.action_1;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.action_1;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000126 RID: 294
	// (add) Token: 0x06006657 RID: 26199 RVA: 0x00423394 File Offset: 0x00421594
	// (remove) Token: 0x06006658 RID: 26200 RVA: 0x004233CC File Offset: 0x004215CC
	public event Action<int, float> OnFloatValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, float> action = this.action_2;
			Action<int, float> action2;
			do
			{
				action2 = action;
				Action<int, float> value2 = (Action<int, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, float> action = this.action_2;
			Action<int, float> action2;
			do
			{
				action2 = action;
				Action<int, float> value2 = (Action<int, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000127 RID: 295
	// (add) Token: 0x06006659 RID: 26201 RVA: 0x00423404 File Offset: 0x00421604
	// (remove) Token: 0x0600665A RID: 26202 RVA: 0x0042343C File Offset: 0x0042163C
	public event Action<int, bool> OnTriggerChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = this.action_3;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = this.action_3;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000E63 RID: 3683
	// (get) Token: 0x0600665B RID: 26203 RVA: 0x001BC78E File Offset: 0x001BA98E
	// (set) Token: 0x0600665C RID: 26204 RVA: 0x001BC7A6 File Offset: 0x001BA9A6
	public Avatar avatar
	{
		get
		{
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("GET:_avatar", this);
			return this.Avatar_0;
		}
		set
		{
			this.Avatar_0 = value;
			FastAnimatorProcessorClass.Gclass713_0.LogNotUsed("SET:_avatar", this);
		}
	}

	// Token: 0x0600665D RID: 26205 RVA: 0x001BC7BF File Offset: 0x001BA9BF
	public int StringToHash(string parameterName)
	{
		return Animator.StringToHash(parameterName);
	}

	// Token: 0x0600665E RID: 26206 RVA: 0x00423474 File Offset: 0x00421674
	public bool IsParameterControlledByCurve(int parameterNameHash)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterNameHash);
		if (speedAnimParamClass == null)
		{
			Debug.LogErrorFormat("Parameter is null for hash:{0}", new object[]
			{
				parameterNameHash
			});
			return false;
		}
		return speedAnimParamClass.IsControlledByAnimationCurve;
	}

	// Token: 0x0600665F RID: 26207 RVA: 0x001BC7C7 File Offset: 0x001BA9C7
	public string GetParameterName(int hash)
	{
		return this.Gclass1342_0.GetParameterName(hash);
	}

	// Token: 0x06006660 RID: 26208 RVA: 0x004234B4 File Offset: 0x004216B4
	public string GetStateName(in AnimatorStateInfoWrapper stateInfo)
	{
		GClass1312 gclass;
		if (this.Gclass1342_0.GetState(stateInfo.fullPathHash, out gclass))
		{
			return gclass.Name;
		}
		FastAnimatorProcessorClass.Gclass713_0.LogError("state {0} not found", new object[]
		{
			stateInfo.fullPathHash
		});
		return "";
	}

	// Token: 0x06006661 RID: 26209 RVA: 0x00423508 File Offset: 0x00421708
	public float GetStateAbsTime(in AnimatorStateInfoWrapper stateInfo, int layerIndex)
	{
		GClass1344 stateInfo2 = this.FastControllerInfo.GetStateInfo(layerIndex);
		if (stateInfo2.CurrentState.Hash == stateInfo.fullPathHash)
		{
			return stateInfo2.CurrentStateAbsoluteTime;
		}
		if (!this.IsInTransition(0))
		{
			return 0f;
		}
		if (stateInfo2.DestinationState.Hash != stateInfo.fullPathHash)
		{
			return 0f;
		}
		return stateInfo2.DestinationStateAbsoluteTime;
	}

	// Token: 0x06006662 RID: 26210 RVA: 0x001BC7D5 File Offset: 0x001BA9D5
	public bool IsInTransition(int layerIndex)
	{
		return this.FastControllerInfo.GetStateInfo(layerIndex).Transition != null;
	}

	// Token: 0x06006663 RID: 26211 RVA: 0x0042356C File Offset: 0x0042176C
	public void GetTransitionInfo(int layerIndex, out string tranName, out float tranDuration, out float tranTimeNormalized)
	{
		if (!this.IsInTransition(layerIndex))
		{
			tranName = "no transition";
			tranDuration = -1f;
			tranTimeNormalized = 0f;
			return;
		}
		GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
		tranName = stateInfo.Transition.Name;
		tranDuration = stateInfo.TransitionAbsDuration;
		tranTimeNormalized = stateInfo.TransitionAbsTime / tranDuration;
	}

	// Token: 0x06006664 RID: 26212 RVA: 0x004235C8 File Offset: 0x004217C8
	public float GetTransitionNormalizedTime(int layerIndex)
	{
		if (!this.IsInTransition(layerIndex))
		{
			return 0f;
		}
		GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
		return stateInfo.TransitionAbsTime / stateInfo.TransitionAbsDuration;
	}

	// Token: 0x06006665 RID: 26213 RVA: 0x00423600 File Offset: 0x00421800
	public AnimatorStateInfoWrapper GetNextAnimatorStateInfo(int layerIndex)
	{
		GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
		return FastAnimatorProcessorClass.smethod_1(stateInfo.DestinationState, stateInfo.DestinationStateNormalizedTime);
	}

	// Token: 0x06006666 RID: 26214 RVA: 0x0042362C File Offset: 0x0042182C
	public AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
	{
		GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layerIndex);
		return FastAnimatorProcessorClass.smethod_1(stateInfo.CurrentState, stateInfo.CurrentStateNormalizedTime);
	}

	// Token: 0x06006667 RID: 26215 RVA: 0x00423658 File Offset: 0x00421858
	public Vector3 method_2(CurrentStateAbstractClass animState, float stateNormalizedTime)
	{
		if (animState == null)
		{
			return Vector3.zero;
		}
		int hash = animState.Hash;
		GClass1448 gclass = this.Dictionary_0.ContainsKey(hash) ? this.Dictionary_0[hash] : null;
		if (gclass == null)
		{
			return Vector3.zero;
		}
		Vector3 a = gclass.ComputeRootPosition(this.Float_0, stateNormalizedTime, this.Gclass1342_0);
		float d = 1f;
		if (animState.SpeedAnimParamClass != null)
		{
			d = Mathf.Abs(animState.SpeedAnimParamClass.GetFloatValue());
		}
		return a * Mathf.Abs(animState.Float_0) * d;
	}

	// Token: 0x06006668 RID: 26216 RVA: 0x004236E4 File Offset: 0x004218E4
	public Quaternion method_3(CurrentStateAbstractClass animState)
	{
		int hash = animState.Hash;
		return (this.Dictionary_0.ContainsKey(hash) ? this.Dictionary_0[hash] : null).ComputeDeltaRotation(this.Float_0, this.Gclass1342_0);
	}

	// Token: 0x06006669 RID: 26217 RVA: 0x00423728 File Offset: 0x00421928
	public static AnimatorStateInfoWrapper smethod_1(CurrentStateAbstractClass state, float normalizedTime)
	{
		if (state == null)
		{
			return new AnimatorStateInfoWrapper(-1, normalizedTime, false, -1, -1, 0f, 0f);
		}
		int hash = state.Hash;
		SpeedAnimParamClass speedAnimParamClass = state.SpeedAnimParamClass;
		float speed = (speedAnimParamClass != null) ? speedAnimParamClass.GetFloatValue() : state.Float_0;
		return new AnimatorStateInfoWrapper(hash, normalizedTime, state.Loop, hash, hash, state.MotionDuration, speed);
	}

	// Token: 0x0600666A RID: 26218 RVA: 0x001BC7EB File Offset: 0x001BA9EB
	public T[] GetBehaviours<T>() where T : IStateBehaviour
	{
		return this.FastAnimatorController.GetBehaviors<T>();
	}

	// Token: 0x0600666B RID: 26219 RVA: 0x00423784 File Offset: 0x00421984
	public void SetLayerWeight(int layerIndex, float weight)
	{
		if (layerIndex >= 0 && layerIndex < this.layerCount)
		{
			this.FastAnimatorController.List_1[layerIndex].LayerWeight = weight;
			if (this.Ginterface123_0 != null)
			{
				this.Ginterface123_0.SetLayerWeight(layerIndex, weight);
				return;
			}
		}
		else
		{
			FastAnimatorProcessorClass.Gclass713_0.LogErrorOnSetLayerWeight(layerIndex, weight, this);
		}
	}

	// Token: 0x0600666C RID: 26220 RVA: 0x001BC7F8 File Offset: 0x001BA9F8
	public float GetLayerWeight(int layerIndex)
	{
		if (layerIndex >= 0 && layerIndex < this.layerCount)
		{
			return this.FastAnimatorController.List_1[layerIndex].LayerWeight;
		}
		FastAnimatorProcessorClass.Gclass713_0.LogErrorOnGetLayerWeight(layerIndex, this);
		return -1f;
	}

	// Token: 0x0600666D RID: 26221 RVA: 0x004237D8 File Offset: 0x004219D8
	public int GetLayerIndex(string layerName)
	{
		int num = -1;
		for (int i = 0; i < this.FastAnimatorController.List_1.Count; i++)
		{
			if (this.FastAnimatorController.List_1[i].Name.Equals(layerName))
			{
				num = i;
				IL_3F:
				if (num < 0 || num > this.FastAnimatorController.List_1.Count)
				{
					FastAnimatorProcessorClass.Gclass713_0.LogLayerGetByNameWarning(layerName, this);
				}
				return num;
			}
		}
		goto IL_3F;
	}

	// Token: 0x0600666E RID: 26222 RVA: 0x00423848 File Offset: 0x00421A48
	public string GetLayerName(int layerIndex)
	{
		if (layerIndex >= 0 && layerIndex < this.FastAnimatorController.List_1.Count)
		{
			return this.FastAnimatorController.List_1[layerIndex].Name;
		}
		FastAnimatorProcessorClass.Gclass713_0.LogGetLayerNameWarning(layerIndex, this);
		return string.Empty;
	}

	// Token: 0x0600666F RID: 26223 RVA: 0x001BC82F File Offset: 0x001BAA2F
	public float GetCurrentTransitionStartOffset(int layerIndex)
	{
		if (!this.IsInTransition(layerIndex))
		{
			return 0f;
		}
		return this.FastControllerInfo.GetStateInfo(layerIndex).Transition.NormalizedDestinationStateOffset;
	}

	// Token: 0x06006670 RID: 26224 RVA: 0x00423894 File Offset: 0x00421A94
	public float GetFloat(int parameterNameHash)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterNameHash);
		if (speedAnimParamClass != null)
		{
			return speedAnimParamClass.GetFloatValue();
		}
		return 0f;
	}

	// Token: 0x06006671 RID: 26225 RVA: 0x004238C0 File Offset: 0x00421AC0
	public float GetFloat(string parameterName)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterName);
		if (speedAnimParamClass != null)
		{
			return speedAnimParamClass.GetFloatValue();
		}
		return 0f;
	}

	// Token: 0x06006672 RID: 26226 RVA: 0x004238EC File Offset: 0x00421AEC
	public int GetInteger(int parameterNameHash)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterNameHash);
		if (speedAnimParamClass != null)
		{
			return speedAnimParamClass.GetIntValue();
		}
		return 0;
	}

	// Token: 0x06006673 RID: 26227 RVA: 0x00423914 File Offset: 0x00421B14
	public int GetInteger(string parameterName)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterName);
		if (speedAnimParamClass != null)
		{
			return speedAnimParamClass.GetIntValue();
		}
		return 0;
	}

	// Token: 0x06006674 RID: 26228 RVA: 0x0042393C File Offset: 0x00421B3C
	public bool GetBool(int parameterNameHash)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterNameHash);
		return speedAnimParamClass != null && speedAnimParamClass.GetBoolValue();
	}

	// Token: 0x06006675 RID: 26229 RVA: 0x00423964 File Offset: 0x00421B64
	public bool GetBool(string parameterName)
	{
		SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorController.FindParameter(parameterName);
		return speedAnimParamClass != null && speedAnimParamClass.GetBoolValue();
	}

	// Token: 0x06006676 RID: 26230 RVA: 0x001BC856 File Offset: 0x001BAA56
	public void SetBool(string valueName, bool value)
	{
		this.Gclass1342_0.SetParameter(valueName, value);
	}

	// Token: 0x06006677 RID: 26231 RVA: 0x001BC865 File Offset: 0x001BAA65
	public void SetBool(int valueNameHash, bool value)
	{
		this.Gclass1342_0.SetParameter(valueNameHash, value);
		Action<int, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x06006678 RID: 26232 RVA: 0x001BC886 File Offset: 0x001BAA86
	public void SetInteger(string valueName, int value)
	{
		this.Gclass1342_0.SetParameter(valueName, value);
	}

	// Token: 0x06006679 RID: 26233 RVA: 0x001BC895 File Offset: 0x001BAA95
	public void SetInteger(int valueNameHash, int value)
	{
		this.Gclass1342_0.SetParameter(valueNameHash, value);
		Action<int, int> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x0600667A RID: 26234 RVA: 0x001BC8B6 File Offset: 0x001BAAB6
	public void SetFloat(int valueNameHash, float value)
	{
		this.Gclass1342_0.SetParameter(valueNameHash, value);
		Action<int, float> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x0600667B RID: 26235 RVA: 0x001BC8D7 File Offset: 0x001BAAD7
	public void SetFloat(string valueName, float value)
	{
		this.Gclass1342_0.SetParameter(valueName, value);
	}

	// Token: 0x0600667C RID: 26236 RVA: 0x001BC8E6 File Offset: 0x001BAAE6
	public void SetTrigger(int valueNameHash)
	{
		this.Gclass1342_0.SetParameter(valueNameHash, true);
		Action<int, bool> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, true);
	}

	// Token: 0x0600667D RID: 26237 RVA: 0x001BC907 File Offset: 0x001BAB07
	public void SetTrigger(string triggerName)
	{
		this.Gclass1342_0.SetParameter(triggerName, true);
	}

	// Token: 0x0600667E RID: 26238 RVA: 0x001BC916 File Offset: 0x001BAB16
	public void ResetTrigger(int triggerNameHash)
	{
		this.Gclass1342_0.SetParameter(triggerNameHash, false);
		Action<int, bool> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(triggerNameHash, false);
	}

	// Token: 0x0600667F RID: 26239 RVA: 0x001BC937 File Offset: 0x001BAB37
	public void ResetTrigger(string triggerName)
	{
		this.Gclass1342_0.SetParameter(triggerName, false);
	}

	// Token: 0x06006680 RID: 26240 RVA: 0x001BC946 File Offset: 0x001BAB46
	public bool HasParameter(int parameterHash)
	{
		return this.Gclass1342_0.HasParameter(parameterHash);
	}

	// Token: 0x06006681 RID: 26241 RVA: 0x0042398C File Offset: 0x00421B8C
	public void Update(float deltaTime)
	{
		this.Float_0 = deltaTime;
		for (int i = 0; i < this.FastAnimatorController.LayersCount; i++)
		{
			this.method_4(deltaTime, i, this.FastAnimatorController, this.FastControllerInfo);
		}
	}

	// Token: 0x06006682 RID: 26242 RVA: 0x004239CC File Offset: 0x00421BCC
	public void Play(string stateName, int layer, float normalizedTime)
	{
		GClass1312 forcePlayState;
		if (this.Gclass1342_0.GetState(stateName, layer, out forcePlayState))
		{
			GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layer);
			stateInfo.ForcePlayState = forcePlayState;
			stateInfo.ForcePlayStateNT = normalizedTime;
		}
	}

	// Token: 0x06006683 RID: 26243 RVA: 0x00423A04 File Offset: 0x00421C04
	public void Play(int stateNameHash, int layer, float normalizedTime)
	{
		GClass1312 forcePlayState;
		if (!this.Gclass1342_0.GetState(stateNameHash, out forcePlayState))
		{
			return;
		}
		GClass1344 stateInfo = this.FastControllerInfo.GetStateInfo(layer);
		stateInfo.ForcePlayState = forcePlayState;
		stateInfo.ForcePlayStateNT = normalizedTime;
	}

	// Token: 0x06006684 RID: 26244 RVA: 0x001BC954 File Offset: 0x001BAB54
	public void RebindBones()
	{
	}

	// Token: 0x06006685 RID: 26245 RVA: 0x00423A3C File Offset: 0x00421C3C
	public void method_4(float deltaTime, int layerIndex, FastAnimatorControllerClass fastAnimatorController, GClass1343 fastControllerInfo)
	{
		GClass1344 stateInfo = fastControllerInfo.GetStateInfo(layerIndex);
		if (stateInfo.CurrentState == null)
		{
			return;
		}
		this.method_5(stateInfo, deltaTime, layerIndex, 0);
	}

	// Token: 0x06006686 RID: 26246 RVA: 0x00423A68 File Offset: 0x00421C68
	public void method_5(GClass1344 layerInfo, float deltaTime, int layerIndex, int recursionLevel = 0)
	{
		if (layerInfo.ForcePlayState != null)
		{
			layerInfo.CurrentStateAbsoluteTime += deltaTime;
			AnimatorStateInfoWrapper animatorStateInfoWrapper = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
			layerInfo.CurrentState.OnStateExit(this, animatorStateInfoWrapper, layerIndex);
			layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper, layerIndex);
			if (layerInfo.Transition != null)
			{
				AnimatorStateInfoWrapper animatorStateInfoWrapper2 = FastAnimatorProcessorClass.smethod_1(layerInfo.DestinationState, layerInfo.DestinationStateAbsoluteTime);
				layerInfo.DestinationState.OnStateExit(this, animatorStateInfoWrapper2, layerIndex);
				layerInfo.DestinationState.OnStateMove(this, animatorStateInfoWrapper2, layerIndex);
				layerInfo.Transition.MarkDependentParameterDirty();
				layerInfo.Transition = null;
				layerInfo.TransitionAbsTime = 0f;
				layerInfo.DestinationStateAbsoluteTime = 0f;
			}
			layerInfo.CurrentState = (layerInfo.ForcePlayState as CurrentStateAbstractClass);
			layerInfo.CurrentStateAbsoluteTime = layerInfo.CurrentState.MotionDuration * layerInfo.ForcePlayStateNT;
			animatorStateInfoWrapper = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
			layerInfo.CurrentState.OnStateEnter(this, animatorStateInfoWrapper, layerIndex);
			layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper, layerIndex);
			layerInfo.ForcePlayState = null;
			return;
		}
		bool flag = true;
		if (layerInfo.Transition != null)
		{
			TransitionClass transition = layerInfo.Transition;
			if (transition.InterruptionSource != ETransitionInterruptionSource.None)
			{
				CurrentStateAbstractClass currentState = layerInfo.CurrentState;
				CurrentStateAbstractClass destinationState = layerInfo.DestinationState;
				TransitionClass transitionClass = this.method_7(currentState, destinationState, layerInfo.CurrentStateAbsoluteTime, layerInfo.DestinationStateAbsoluteTime, deltaTime, transition);
				if (transitionClass != null)
				{
					layerInfo.CurrentStateAbsoluteTime += deltaTime;
					layerInfo.DestinationStateAbsoluteTime += deltaTime;
					CurrentStateAbstractClass destinationState2 = layerInfo.DestinationState;
					AnimatorStateInfoWrapper animatorStateInfoWrapper3 = FastAnimatorProcessorClass.smethod_1(layerInfo.DestinationState, layerInfo.DestinationStateNormalizedTime);
					destinationState2.OnStateExit(this, animatorStateInfoWrapper3, layerIndex);
					layerInfo.Transition = transitionClass;
					layerInfo.CurrentState.MarkTransitionDirty();
					layerInfo.TransitionAbsTime = 0f;
					float num = transitionClass.HasExitTime ? deltaTime : 0f;
					layerInfo.DestinationStateAbsoluteTime = num + transitionClass.NormalizedDestinationStateOffset * transitionClass.DestinationState.MotionDuration;
					AnimatorStateInfoWrapper animatorStateInfoWrapper4 = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
					AnimatorStateInfoWrapper animatorStateInfoWrapper5 = FastAnimatorProcessorClass.smethod_1(layerInfo.DestinationState, layerInfo.DestinationStateNormalizedTime);
					if (this.Bool_0)
					{
						layerInfo.CurrentState.OnStateUpdate(this, animatorStateInfoWrapper4, layerIndex);
					}
					else
					{
						layerInfo.CurrentState.OnStateEnter(this, animatorStateInfoWrapper4, layerIndex);
					}
					layerInfo.DestinationState.OnStateEnter(this, animatorStateInfoWrapper5, layerIndex);
					layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper4, layerIndex);
					layerInfo.DestinationState.OnStateMove(this, animatorStateInfoWrapper5, layerIndex);
					this.Bool_0 = true;
					return;
				}
			}
			if (layerInfo.TransitionAbsTime + deltaTime < layerInfo.TransitionAbsDuration)
			{
				layerInfo.CurrentStateAbsoluteTime += deltaTime;
				layerInfo.DestinationStateAbsoluteTime += deltaTime;
				layerInfo.TransitionAbsTime += deltaTime;
				AnimatorStateInfoWrapper animatorStateInfoWrapper6 = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
				AnimatorStateInfoWrapper animatorStateInfoWrapper7 = FastAnimatorProcessorClass.smethod_1(layerInfo.DestinationState, layerInfo.DestinationStateNormalizedTime);
				layerInfo.CurrentState.OnStateUpdate(this, animatorStateInfoWrapper6, layerIndex);
				layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper6, layerIndex);
				layerInfo.DestinationState.OnStateUpdate(this, animatorStateInfoWrapper7, layerIndex);
				layerInfo.DestinationState.OnStateMove(this, animatorStateInfoWrapper7, layerIndex);
				this.Bool_0 = true;
				return;
			}
			float num2 = transition.NormalizedDestinationStateOffset * transition.DestinationState.MotionDuration + transition.Duration * transition.SourceState.MotionDuration - layerInfo.DestinationStateAbsoluteTime;
			layerInfo.CurrentStateAbsoluteTime += num2;
			layerInfo.DestinationStateAbsoluteTime += num2;
			CurrentStateAbstractClass currentState2 = layerInfo.CurrentState;
			float currentStateNormalizedTime = layerInfo.CurrentStateNormalizedTime;
			CurrentStateAbstractClass destinationState3 = layerInfo.DestinationState;
			float destinationStateNormalizedTime = layerInfo.DestinationStateNormalizedTime;
			layerInfo.CurrentState = layerInfo.DestinationState;
			layerInfo.CurrentStateAbsoluteTime = layerInfo.DestinationStateAbsoluteTime;
			layerInfo.Transition.MarkDependentParameterDirty();
			layerInfo.Transition = null;
			layerInfo.CurrentState.MarkTransitionDirty();
			layerInfo.TransitionAbsTime = 0f;
			layerInfo.DestinationStateAbsoluteTime = 0f;
			float num3 = deltaTime - num2;
			layerInfo.CurrentStateAbsoluteTime += num3;
			flag = false;
			AnimatorStateInfoWrapper animatorStateInfoWrapper8 = FastAnimatorProcessorClass.smethod_1(currentState2, currentStateNormalizedTime);
			AnimatorStateInfoWrapper animatorStateInfoWrapper9 = FastAnimatorProcessorClass.smethod_1(destinationState3, destinationStateNormalizedTime);
			currentState2.OnStateExit(this, animatorStateInfoWrapper8, layerIndex);
			if (this.Bool_0)
			{
				destinationState3.OnStateUpdate(this, animatorStateInfoWrapper9, layerIndex);
			}
			else
			{
				destinationState3.OnStateEnter(this, animatorStateInfoWrapper9, layerIndex);
			}
			currentState2.OnStateMove(this, animatorStateInfoWrapper8, layerIndex);
			destinationState3.OnStateMove(this, animatorStateInfoWrapper9, layerIndex);
			this.Bool_0 = true;
		}
		CurrentStateAbstractClass currentState3 = layerInfo.CurrentState;
		float currentStateAbsoluteTime = layerInfo.CurrentStateAbsoluteTime;
		float num4 = currentStateAbsoluteTime + deltaTime;
		TransitionClass transitionClass2 = this.method_8(currentState3, currentStateAbsoluteTime, num4);
		if (transitionClass2 != null || !flag)
		{
			if (transitionClass2 != null)
			{
				FastAnimatorProcessorClass.Gclass713_0.LogTriggInfo(currentState3, layerInfo.CurrentStateNormalizedTime, currentStateAbsoluteTime, num4);
				FastAnimatorProcessorClass.Gclass713_0.LogTriggeredTransition(transitionClass2);
				this.method_6(transitionClass2);
				if (transitionClass2.Duration > 0f)
				{
					float num5 = deltaTime;
					if (num4 > transitionClass2.SourceState.MotionDuration)
					{
						num4 = (transitionClass2.SourceState.Loop ? (num4 % transitionClass2.SourceState.MotionDuration) : transitionClass2.SourceState.MotionDuration);
					}
					if (num5 > transitionClass2.Duration * transitionClass2.SourceState.MotionDuration && transitionClass2.HasExitTime)
					{
						CurrentStateAbstractClass destinationState4 = transitionClass2.DestinationState;
						CurrentStateAbstractClass currentState4 = layerInfo.CurrentState;
						float currentStateNormalizedTime2 = layerInfo.CurrentStateNormalizedTime;
						layerInfo.CurrentState = destinationState4;
						float num6 = transitionClass2.NormalizedDestinationStateOffset * transitionClass2.DestinationState.MotionDuration;
						layerInfo.CurrentStateAbsoluteTime = num6 + num5;
						float currentStateNormalizedTime3 = layerInfo.CurrentStateNormalizedTime;
						AnimatorStateInfoWrapper animatorStateInfoWrapper10 = FastAnimatorProcessorClass.smethod_1(currentState4, currentStateNormalizedTime2);
						AnimatorStateInfoWrapper animatorStateInfoWrapper11 = FastAnimatorProcessorClass.smethod_1(destinationState4, currentStateNormalizedTime3);
						currentState4.OnStateExit(this, animatorStateInfoWrapper10, layerIndex);
						destinationState4.OnStateEnter(this, animatorStateInfoWrapper11, layerIndex);
						currentState4.OnStateMove(this, animatorStateInfoWrapper10, layerIndex);
						destinationState4.OnStateMove(this, animatorStateInfoWrapper11, layerIndex);
						this.Bool_0 = true;
						return;
					}
					if (!transitionClass2.HasExitTime)
					{
						num5 = 0f;
					}
					layerInfo.Transition = transitionClass2;
					layerInfo.CurrentState.MarkTransitionDirty();
					layerInfo.TransitionAbsTime = 0f;
					layerInfo.CurrentStateAbsoluteTime = num4;
					layerInfo.DestinationStateAbsoluteTime = num5 + transitionClass2.NormalizedDestinationStateOffset * layerInfo.DestinationState.MotionDuration;
					AnimatorStateInfoWrapper animatorStateInfoWrapper12 = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
					AnimatorStateInfoWrapper animatorStateInfoWrapper13 = FastAnimatorProcessorClass.smethod_1(layerInfo.DestinationState, layerInfo.DestinationStateNormalizedTime);
					if (this.Bool_0)
					{
						layerInfo.CurrentState.OnStateUpdate(this, animatorStateInfoWrapper12, layerIndex);
					}
					else
					{
						layerInfo.CurrentState.OnStateEnter(this, animatorStateInfoWrapper12, layerIndex);
					}
					layerInfo.DestinationState.OnStateEnter(this, animatorStateInfoWrapper13, layerIndex);
					layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper12, layerIndex);
					layerInfo.DestinationState.OnStateMove(this, animatorStateInfoWrapper13, layerIndex);
					this.Bool_0 = true;
					return;
				}
				else
				{
					float num7 = 0f;
					if (num7 > transitionClass2.SourceState.MotionDuration)
					{
						num7 = (transitionClass2.SourceState.Loop ? (num7 % transitionClass2.SourceState.MotionDuration) : transitionClass2.SourceState.MotionDuration);
					}
					if (transitionClass2.HasExitTime)
					{
						float num8 = transitionClass2.SourceState.MotionDuration * transitionClass2.ExitTimeNormalized;
						num7 = num4 - num8;
					}
					float prevstatDt = num4 - currentStateAbsoluteTime;
					this.method_9(layerInfo, num7, recursionLevel, transitionClass2, layerIndex, prevstatDt);
				}
			}
			return;
		}
		layerInfo.CurrentStateAbsoluteTime = num4;
		AnimatorStateInfoWrapper animatorStateInfoWrapper14 = FastAnimatorProcessorClass.smethod_1(layerInfo.CurrentState, layerInfo.CurrentStateNormalizedTime);
		if (this.Bool_0)
		{
			layerInfo.CurrentState.OnStateUpdate(this, animatorStateInfoWrapper14, layerIndex);
			layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper14, layerIndex);
			return;
		}
		layerInfo.CurrentState.OnStateEnter(this, animatorStateInfoWrapper14, layerIndex);
		layerInfo.CurrentState.OnStateMove(this, animatorStateInfoWrapper14, layerIndex);
		this.Bool_0 = true;
	}

	// Token: 0x06006687 RID: 26247 RVA: 0x001BC956 File Offset: 0x001BAB56
	public void method_6(TransitionClass triggeredTransition)
	{
		triggeredTransition.ResetTriggeredTriggers();
	}

	// Token: 0x06006688 RID: 26248 RVA: 0x004241C8 File Offset: 0x004223C8
	public TransitionClass method_7(CurrentStateAbstractClass current, CurrentStateAbstractClass next, float currentStateAbsTime, float nextStateAbsTime, float dt, TransitionClass transition)
	{
		switch (transition.InterruptionSource)
		{
		case ETransitionInterruptionSource.None:
			return null;
		case ETransitionInterruptionSource.Source:
			return current.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition);
		case ETransitionInterruptionSource.Destination:
			return next.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition);
		case ETransitionInterruptionSource.SourceThenDestination:
			return current.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition) ?? next.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition);
		case ETransitionInterruptionSource.DestinationThenSource:
			return next.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition) ?? current.GetInterruptedTriggeredTransition(current, next, currentStateAbsTime, nextStateAbsTime, dt, transition);
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x06006689 RID: 26249 RVA: 0x001BC95E File Offset: 0x001BAB5E
	public TransitionClass method_8(CurrentStateAbstractClass state, float absoluteStartFrameTime, float absoluteEndFrameTime)
	{
		return state.GetTriggeredTransition(absoluteStartFrameTime, absoluteEndFrameTime);
	}

	// Token: 0x0600668A RID: 26250 RVA: 0x00424264 File Offset: 0x00422464
	public void method_9(GClass1344 layerInfo, float destStateDT, int recursionLevel, TransitionClass triggeredTransition, int layerIndex, float prevstatDt)
	{
		CurrentStateAbstractClass destinationState = triggeredTransition.DestinationState;
		CurrentStateAbstractClass currentState = layerInfo.CurrentState;
		GInterface123 ginterface123_ = this.Ginterface123_0;
		if (ginterface123_ != null)
		{
			ginterface123_.RaiseImmediateTransitionHappened(layerIndex);
		}
		layerInfo.CurrentStateAbsoluteTime += prevstatDt;
		float currentStateNormalizedTime = layerInfo.CurrentStateNormalizedTime;
		float num = triggeredTransition.NormalizedDestinationStateOffset * triggeredTransition.DestinationState.MotionDuration + destStateDT;
		float normalizedTime = num / triggeredTransition.DestinationState.MotionDuration;
		AnimatorStateInfoWrapper animatorStateInfoWrapper = FastAnimatorProcessorClass.smethod_1(currentState, currentStateNormalizedTime);
		AnimatorStateInfoWrapper animatorStateInfoWrapper2 = FastAnimatorProcessorClass.smethod_1(destinationState, normalizedTime);
		currentState.OnStateExit(this, animatorStateInfoWrapper, layerIndex);
		destinationState.OnStateEnter(this, animatorStateInfoWrapper2, layerIndex);
		layerInfo.CurrentState = destinationState;
		layerInfo.CurrentStateAbsoluteTime = num;
		currentState.OnStateMove(this, animatorStateInfoWrapper, layerIndex);
		destinationState.OnStateMove(this, animatorStateInfoWrapper2, layerIndex);
		this.Bool_0 = true;
	}

	// Token: 0x0600668B RID: 26251 RVA: 0x001BC968 File Offset: 0x001BAB68
	public override string ToString()
	{
		return string.Format("{0}({1})", base.GetType(), this.name);
	}

	// Token: 0x17000E64 RID: 3684
	// (get) Token: 0x0600668C RID: 26252 RVA: 0x001BC980 File Offset: 0x001BAB80
	// (set) Token: 0x0600668D RID: 26253 RVA: 0x001BC988 File Offset: 0x001BAB88
	public bool keepAnimatorControllerStateOnDisable { get; set; }

	// Token: 0x0600668E RID: 26254 RVA: 0x001BC991 File Offset: 0x001BAB91
	public string GetStateName_1(in AnimatorStateInfoWrapper stateInfo)
	{
		return this.GetStateName(stateInfo);
	}

	// Token: 0x040059D2 RID: 22994
	[NonSerialized]
	public static GClass713 Gclass713_0;

	// Token: 0x040059D3 RID: 22995
	public readonly FastAnimatorControllerClass FastAnimatorController;

	// Token: 0x040059D4 RID: 22996
	public GClass1343 FastControllerInfo;

	// Token: 0x040059D5 RID: 22997
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040059D6 RID: 22998
	[NonSerialized]
	public FastAnimatorProcessorClass.GClass1342 Gclass1342_0;

	// Token: 0x040059D7 RID: 22999
	[NonSerialized]
	public Dictionary<int, GClass1448> Dictionary_0;

	// Token: 0x040059D8 RID: 23000
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040059D9 RID: 23001
	[NonSerialized]
	public float Float_0;

	// Token: 0x040059DA RID: 23002
	[NonSerialized]
	public GInterface123 Ginterface123_0;

	// Token: 0x040059DB RID: 23003
	[NonSerialized]
	public int Int_0 = int.MinValue;

	// Token: 0x040059DC RID: 23004
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040059DD RID: 23005
	[NonSerialized]
	public AnimatorUpdateMode AnimatorUpdateMode_0;

	// Token: 0x040059DE RID: 23006
	[CompilerGenerated]
	[NonSerialized]
	public AnimatorCullingMode AnimatorCullingMode_0;

	// Token: 0x040059DF RID: 23007
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x040059E0 RID: 23008
	[NonSerialized]
	public Avatar Avatar_0;

	// Token: 0x040059E1 RID: 23009
	[CompilerGenerated]
	private Action<int, bool> action_0;

	// Token: 0x040059E2 RID: 23010
	[CompilerGenerated]
	private Action<int, int> action_1;

	// Token: 0x040059E3 RID: 23011
	[CompilerGenerated]
	private Action<int, float> action_2;

	// Token: 0x040059E4 RID: 23012
	[CompilerGenerated]
	private Action<int, bool> action_3;

	// Token: 0x040059E5 RID: 23013
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x02002767 RID: 10087
	public class GClass1342 : GInterface134
	{
		// Token: 0x06011C3D RID: 72765 RVA: 0x00671AB4 File Offset: 0x0066FCB4
		public GClass1342(FastAnimatorControllerClass animatorController, GClass713 logger)
		{
			this.FastAnimatorControllerClass = animatorController;
			this.Gclass713_0 = logger;
			this.List_0 = animatorController.AllStates;
			this.Dictionary_0 = new Dictionary<int, GClass1312>(this.List_0.Count);
			this.Dictionary_2 = new Dictionary<string, GClass1312>(this.List_0.Count);
			foreach (GClass1312 gclass in this.List_0)
			{
				this.Dictionary_0.Add(gclass.Hash, gclass);
				this.Dictionary_2.Add(gclass.Name, gclass);
			}
			this.Dictionary_1 = new Dictionary<int, string>(animatorController.LayersCount);
			for (int i = 0; i < animatorController.LayersCount; i++)
			{
				this.Dictionary_1.Add(i, animatorController.GetLayerStateMachine(i).Name);
			}
		}

		// Token: 0x06011C3E RID: 72766 RVA: 0x00238DE1 File Offset: 0x00236FE1
		public bool GetState(int stateInfoFullPathHash, out GClass1312 state)
		{
			return this.Dictionary_0.TryGetValue(stateInfoFullPathHash, out state);
		}

		// Token: 0x06011C3F RID: 72767 RVA: 0x00671BC8 File Offset: 0x0066FDC8
		public bool GetState(string stateName, int layer, out GClass1312 state)
		{
			if (this.Dictionary_2.TryGetValue(stateName, out state))
			{
				return true;
			}
			string key = this.GetLayerName(layer) + "." + stateName;
			return this.Dictionary_2.TryGetValue(key, out state);
		}

		// Token: 0x06011C40 RID: 72768 RVA: 0x00671C0C File Offset: 0x0066FE0C
		public string GetLayerName(int layer)
		{
			string result;
			if (!this.Dictionary_1.TryGetValue(layer, out result))
			{
				return string.Empty;
			}
			return result;
		}

		// Token: 0x06011C41 RID: 72769 RVA: 0x00671C30 File Offset: 0x0066FE30
		public void SetParameter(string paramaterName, bool value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_0(paramaterName);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C42 RID: 72770 RVA: 0x00671C50 File Offset: 0x0066FE50
		public void SetParameter(int paramaterHash, bool value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(paramaterHash);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C43 RID: 72771 RVA: 0x00671C70 File Offset: 0x0066FE70
		public void SetParameter(string paramaterName, int value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_0(paramaterName);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C44 RID: 72772 RVA: 0x00671C90 File Offset: 0x0066FE90
		public void SetParameter(int valueNameHash, int value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(valueNameHash);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C45 RID: 72773 RVA: 0x00671CB0 File Offset: 0x0066FEB0
		public void SetParameter(int valueNameHash, float value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(valueNameHash);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C46 RID: 72774 RVA: 0x00671CD0 File Offset: 0x0066FED0
		public void SetParameter(string valueNameHash, float value)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_0(valueNameHash);
			if (speedAnimParamClass != null)
			{
				speedAnimParamClass.SetValue(value);
			}
		}

		// Token: 0x06011C47 RID: 72775 RVA: 0x00671CF0 File Offset: 0x0066FEF0
		public void AddDependencyToParameter(int parameterHash, CurrentStateAbstractClass animatorState)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(parameterHash);
			if (speedAnimParamClass == null)
			{
				return;
			}
			speedAnimParamClass.AddValueListener(animatorState);
		}

		// Token: 0x06011C48 RID: 72776 RVA: 0x00671D10 File Offset: 0x0066FF10
		public void RemoveDependencyFromParameter(int parameterHash, CurrentStateAbstractClass animatorState)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(parameterHash);
			if (speedAnimParamClass == null)
			{
				return;
			}
			speedAnimParamClass.RemoveValueListener(animatorState);
		}

		// Token: 0x06011C49 RID: 72777 RVA: 0x00671D30 File Offset: 0x0066FF30
		public SpeedAnimParamClass method_0(string paramaterName)
		{
			SpeedAnimParamClass result;
			if (this.Dictionary_4.TryGetValue(paramaterName, out result))
			{
				return result;
			}
			SpeedAnimParamClass speedAnimParamClass = this.FastAnimatorControllerClass.FindParameter(paramaterName);
			if (speedAnimParamClass != null)
			{
				this.Dictionary_4.Add(speedAnimParamClass.Name, speedAnimParamClass);
				this.Dictionary_3.Add(speedAnimParamClass.NameHash, speedAnimParamClass);
			}
			else
			{
				this.Dictionary_4.Add(paramaterName, null);
			}
			return speedAnimParamClass;
		}

		// Token: 0x06011C4A RID: 72778 RVA: 0x00671D94 File Offset: 0x0066FF94
		public SpeedAnimParamClass method_1(int parameterHash)
		{
			SpeedAnimParamClass speedAnimParamClass;
			if (this.Dictionary_3.TryGetValue(parameterHash, out speedAnimParamClass))
			{
				return speedAnimParamClass;
			}
			speedAnimParamClass = this.FastAnimatorControllerClass.FindParameter(parameterHash);
			if (speedAnimParamClass != null)
			{
				this.Dictionary_4.Add(speedAnimParamClass.Name, speedAnimParamClass);
				this.Dictionary_3.Add(speedAnimParamClass.NameHash, speedAnimParamClass);
			}
			else
			{
				this.Dictionary_3.Add(parameterHash, null);
			}
			return speedAnimParamClass;
		}

		// Token: 0x06011C4B RID: 72779 RVA: 0x00671DF8 File Offset: 0x0066FFF8
		public float GetParameter(int nameHash)
		{
			SpeedAnimParamClass speedAnimParamClass = this.method_1(nameHash);
			if (speedAnimParamClass == null)
			{
				Debug.LogErrorFormat("Can't get parameter from hash:{0}", new object[]
				{
					nameHash
				});
				return 0f;
			}
			return speedAnimParamClass.GetFloatValue();
		}

		// Token: 0x06011C4C RID: 72780 RVA: 0x00238DF0 File Offset: 0x00236FF0
		public bool HasParameter(int parameterHash)
		{
			return this.Dictionary_3.ContainsKey(parameterHash) || this.FastAnimatorControllerClass.FindParameter(parameterHash) != null;
		}

		// Token: 0x06011C4D RID: 72781 RVA: 0x00238E11 File Offset: 0x00237011
		public string GetParameterName(int nameHash)
		{
			return this.method_1(nameHash).Name;
		}

		// Token: 0x0400E48F RID: 58511
		[NonSerialized]
		public FastAnimatorControllerClass FastAnimatorControllerClass;

		// Token: 0x0400E490 RID: 58512
		[NonSerialized]
		public Dictionary<int, GClass1312> Dictionary_0;

		// Token: 0x0400E491 RID: 58513
		[NonSerialized]
		public Dictionary<int, string> Dictionary_1;

		// Token: 0x0400E492 RID: 58514
		[NonSerialized]
		public Dictionary<string, GClass1312> Dictionary_2;

		// Token: 0x0400E493 RID: 58515
		[NonSerialized]
		public Dictionary<int, SpeedAnimParamClass> Dictionary_3 = new Dictionary<int, SpeedAnimParamClass>(70);

		// Token: 0x0400E494 RID: 58516
		[NonSerialized]
		public GClass713 Gclass713_0;

		// Token: 0x0400E495 RID: 58517
		[NonSerialized]
		public Dictionary<string, SpeedAnimParamClass> Dictionary_4 = new Dictionary<string, SpeedAnimParamClass>(30);

		// Token: 0x0400E496 RID: 58518
		[NonSerialized]
		public List<GClass1312> List_0;
	}
}
