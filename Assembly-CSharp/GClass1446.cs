using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000D6C RID: 3436
public class GClass1446 : IAnimator, IAnimatorNotificator
{
	// Token: 0x06006931 RID: 26929 RVA: 0x001BE0EF File Offset: 0x001BC2EF
	public static GClass1446 Create()
	{
		if (GClass1446.Gclass713_0 == null)
		{
			GClass1446.Gclass713_0 = new GClass713(LoggerMode.Add);
		}
		return new GClass1446();
	}

	// Token: 0x06006932 RID: 26930 RVA: 0x001BE108 File Offset: 0x001BC308
	public static GClass1446 Create(Animator animator)
	{
		GClass1446 gclass = GClass1446.Create();
		gclass.SetAnimator(animator);
		return gclass;
	}

	// Token: 0x06006934 RID: 26932 RVA: 0x001BE129 File Offset: 0x001BC329
	public void SetAnimator(Animator animator)
	{
		if (animator == this.Animator_0)
		{
			return;
		}
		this.String_0 = animator.name;
		this.Animator_0 = animator;
		this.Animator_0.logWarnings = false;
		this.method_0();
	}

	// Token: 0x17000ED9 RID: 3801
	// (get) Token: 0x06006935 RID: 26933 RVA: 0x001BE15A File Offset: 0x001BC35A
	public Animator Animator
	{
		get
		{
			return this.Animator_0;
		}
	}

	// Token: 0x06006936 RID: 26934 RVA: 0x001BE162 File Offset: 0x001BC362
	public float GetLayerWeight(int layerIndex)
	{
		if (layerIndex < 0 || layerIndex >= this.layerCount)
		{
			GClass1446.Gclass713_0.LogErrorOnGetLayerWeight(layerIndex, this);
		}
		return this.Animator_0.GetLayerWeight(layerIndex);
	}

	// Token: 0x06006937 RID: 26935 RVA: 0x001BE189 File Offset: 0x001BC389
	public float GetCurrentTransitionStartOffset(int layerIndex)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06006938 RID: 26936 RVA: 0x001BE190 File Offset: 0x001BC390
	public float GetTransitionNormalizedTime(int layerIndex)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06006939 RID: 26937 RVA: 0x001BE197 File Offset: 0x001BC397
	public float GetFloat(int conditionCachedNameHash)
	{
		return this.Animator_0.GetFloat(conditionCachedNameHash);
	}

	// Token: 0x0600693A RID: 26938 RVA: 0x001BE1A5 File Offset: 0x001BC3A5
	public int GetInteger(int conditionCachedNameHash)
	{
		return this.Animator_0.GetInteger(conditionCachedNameHash);
	}

	// Token: 0x0600693B RID: 26939 RVA: 0x001BE1B3 File Offset: 0x001BC3B3
	public bool GetBool(int conditionCachedNameHash)
	{
		return this.Animator_0.GetBool(conditionCachedNameHash);
	}

	// Token: 0x0600693C RID: 26940 RVA: 0x001BE1C1 File Offset: 0x001BC3C1
	public float GetFloat(string parameterName)
	{
		return this.Animator_0.GetFloat(parameterName);
	}

	// Token: 0x0600693D RID: 26941 RVA: 0x001BE1CF File Offset: 0x001BC3CF
	public int GetInteger(string parameterName)
	{
		return this.Animator_0.GetInteger(parameterName);
	}

	// Token: 0x0600693E RID: 26942 RVA: 0x001BE1DD File Offset: 0x001BC3DD
	public bool GetBool(string parameterName)
	{
		return this.Animator_0.GetBool(parameterName);
	}

	// Token: 0x0600693F RID: 26943 RVA: 0x001BE1EB File Offset: 0x001BC3EB
	public int StringToHash(string parameterName)
	{
		return Animator.StringToHash(parameterName);
	}

	// Token: 0x06006940 RID: 26944 RVA: 0x00429CA4 File Offset: 0x00427EA4
	public string GetParameterName(int hash)
	{
		foreach (AnimatorControllerParameter animatorControllerParameter in this.Animator_0.parameters)
		{
			if (animatorControllerParameter.nameHash == hash)
			{
				return animatorControllerParameter.name;
			}
		}
		return string.Empty;
	}

	// Token: 0x06006941 RID: 26945 RVA: 0x001BE1F3 File Offset: 0x001BC3F3
	public string GetStateName(in AnimatorStateInfoWrapper stateInfo)
	{
		return GClass3598.GetStateName(this.Animator_0, stateInfo.fullPathHash);
	}

	// Token: 0x06006942 RID: 26946 RVA: 0x001BE206 File Offset: 0x001BC406
	public bool IsInTransition(int layerIndex)
	{
		return this.Animator_0.IsInTransition(layerIndex);
	}

	// Token: 0x06006943 RID: 26947 RVA: 0x001BE214 File Offset: 0x001BC414
	public AnimatorStateInfoWrapper GetNextAnimatorStateInfo(int layerIndex)
	{
		return GClass1446.CreateAnimatorStateInfoWrapper(this.Animator_0.GetNextAnimatorStateInfo(layerIndex));
	}

	// Token: 0x06006944 RID: 26948 RVA: 0x001BE227 File Offset: 0x001BC427
	public static AnimatorStateInfoWrapper CreateAnimatorStateInfoWrapper(AnimatorStateInfo stateInfo)
	{
		return new AnimatorStateInfoWrapper(stateInfo.fullPathHash, stateInfo.normalizedTime, stateInfo.loop, stateInfo.shortNameHash, stateInfo.fullPathHash, stateInfo.length, stateInfo.speed);
	}

	// Token: 0x06006945 RID: 26949 RVA: 0x001BE25F File Offset: 0x001BC45F
	public virtual AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
	{
		return GClass1446.CreateAnimatorStateInfoWrapper(this.Animator_0.GetCurrentAnimatorStateInfo(layerIndex));
	}

	// Token: 0x06006946 RID: 26950 RVA: 0x001BE272 File Offset: 0x001BC472
	public T[] GetBehaviours<T>() where T : IStateBehaviour
	{
		return this.Animator_0.GetBehaviours<StateMachineBehaviour>().OfType<T>().ToArray<T>();
	}

	// Token: 0x17000EDA RID: 3802
	// (get) Token: 0x06006947 RID: 26951 RVA: 0x001BE289 File Offset: 0x001BC489
	public string name
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x17000EDB RID: 3803
	// (get) Token: 0x06006948 RID: 26952 RVA: 0x001BE291 File Offset: 0x001BC491
	// (set) Token: 0x06006949 RID: 26953 RVA: 0x001BE29E File Offset: 0x001BC49E
	public RuntimeAnimatorController runtimeAnimatorController
	{
		get
		{
			return this.Animator_0.runtimeAnimatorController;
		}
		set
		{
			this.Animator_0.runtimeAnimatorController = value;
			this.method_0();
		}
	}

	// Token: 0x0600694A RID: 26954 RVA: 0x00429CE8 File Offset: 0x00427EE8
	public void method_0()
	{
		if (this.Animator_0 != null && this.Animator_0.runtimeAnimatorController != null && this.Animator_0.gameObject.activeInHierarchy)
		{
			this.AnimatorControllerParameter_0 = this.Animator_0.parameters;
			this.HashSet_0.Clear();
			foreach (AnimatorControllerParameter animatorControllerParameter in this.AnimatorControllerParameter_0)
			{
				this.HashSet_0.Add(animatorControllerParameter.nameHash);
			}
		}
	}

	// Token: 0x17000EDC RID: 3804
	// (get) Token: 0x0600694B RID: 26955 RVA: 0x001BE2B2 File Offset: 0x001BC4B2
	// (set) Token: 0x0600694C RID: 26956 RVA: 0x001BE2BF File Offset: 0x001BC4BF
	public bool enabled
	{
		get
		{
			return this.Animator_0.enabled;
		}
		set
		{
			this.Animator_0.enabled = value;
		}
	}

	// Token: 0x17000EDD RID: 3805
	// (get) Token: 0x0600694D RID: 26957 RVA: 0x001BE2CD File Offset: 0x001BC4CD
	// (set) Token: 0x0600694E RID: 26958 RVA: 0x001BE2DA File Offset: 0x001BC4DA
	public AnimatorUpdateMode updateMode
	{
		get
		{
			return this.Animator_0.updateMode;
		}
		set
		{
			this.Animator_0.updateMode = value;
		}
	}

	// Token: 0x17000EDE RID: 3806
	// (get) Token: 0x0600694F RID: 26959 RVA: 0x001BE2E8 File Offset: 0x001BC4E8
	// (set) Token: 0x06006950 RID: 26960 RVA: 0x001BE2F5 File Offset: 0x001BC4F5
	public AnimatorCullingMode cullingMode
	{
		get
		{
			return this.Animator_0.cullingMode;
		}
		set
		{
			this.Animator_0.cullingMode = value;
		}
	}

	// Token: 0x06006951 RID: 26961 RVA: 0x001BE303 File Offset: 0x001BC503
	public void SetBool(string valueName, bool value)
	{
		this.Animator_0.SetBool(valueName, value);
	}

	// Token: 0x17000EDF RID: 3807
	// (get) Token: 0x06006952 RID: 26962 RVA: 0x001BE312 File Offset: 0x001BC512
	public int parameterCount
	{
		get
		{
			return this.Animator_0.parameterCount;
		}
	}

	// Token: 0x17000EE0 RID: 3808
	// (get) Token: 0x06006953 RID: 26963 RVA: 0x001BE31F File Offset: 0x001BC51F
	public Vector3 deltaPosition
	{
		get
		{
			return this.Animator_0.deltaPosition;
		}
	}

	// Token: 0x17000EE1 RID: 3809
	// (get) Token: 0x06006954 RID: 26964 RVA: 0x001BE32C File Offset: 0x001BC52C
	public Quaternion deltaRotation
	{
		get
		{
			return this.Animator_0.deltaRotation;
		}
	}

	// Token: 0x17000EE2 RID: 3810
	// (get) Token: 0x06006955 RID: 26965 RVA: 0x001BE339 File Offset: 0x001BC539
	// (set) Token: 0x06006956 RID: 26966 RVA: 0x001BE346 File Offset: 0x001BC546
	public Avatar avatar
	{
		get
		{
			return this.Animator_0.avatar;
		}
		set
		{
			this.Animator_0.avatar = value;
		}
	}

	// Token: 0x06006957 RID: 26967 RVA: 0x001BE354 File Offset: 0x001BC554
	public void SetLayerWeight(int layerIndex, float weight)
	{
		if (layerIndex >= 0 && layerIndex < this.Animator_0.layerCount)
		{
			this.Animator_0.SetLayerWeight(layerIndex, weight);
			return;
		}
		GClass1446.Gclass713_0.LogErrorOnSetLayerWeight(layerIndex, weight, this);
	}

	// Token: 0x17000EE3 RID: 3811
	// (get) Token: 0x06006958 RID: 26968 RVA: 0x001BE383 File Offset: 0x001BC583
	public int layerCount
	{
		get
		{
			return this.Animator_0.layerCount;
		}
	}

	// Token: 0x17000EE4 RID: 3812
	// (get) Token: 0x06006959 RID: 26969 RVA: 0x001BE390 File Offset: 0x001BC590
	// (set) Token: 0x0600695A RID: 26970 RVA: 0x001BE39D File Offset: 0x001BC59D
	public float speed
	{
		get
		{
			return this.Animator_0.speed;
		}
		set
		{
			this.Animator_0.speed = value;
		}
	}

	// Token: 0x14000135 RID: 309
	// (add) Token: 0x0600695B RID: 26971 RVA: 0x00429D70 File Offset: 0x00427F70
	// (remove) Token: 0x0600695C RID: 26972 RVA: 0x00429DA8 File Offset: 0x00427FA8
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

	// Token: 0x14000136 RID: 310
	// (add) Token: 0x0600695D RID: 26973 RVA: 0x00429DE0 File Offset: 0x00427FE0
	// (remove) Token: 0x0600695E RID: 26974 RVA: 0x00429E18 File Offset: 0x00428018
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

	// Token: 0x14000137 RID: 311
	// (add) Token: 0x0600695F RID: 26975 RVA: 0x00429E50 File Offset: 0x00428050
	// (remove) Token: 0x06006960 RID: 26976 RVA: 0x00429E88 File Offset: 0x00428088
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

	// Token: 0x14000138 RID: 312
	// (add) Token: 0x06006961 RID: 26977 RVA: 0x00429EC0 File Offset: 0x004280C0
	// (remove) Token: 0x06006962 RID: 26978 RVA: 0x00429EF8 File Offset: 0x004280F8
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

	// Token: 0x06006963 RID: 26979 RVA: 0x001BE3AB File Offset: 0x001BC5AB
	public void SetInteger(int valueNameHash, int value)
	{
		this.Animator_0.SetInteger(valueNameHash, value);
		Action<int, int> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x06006964 RID: 26980 RVA: 0x001BE3CC File Offset: 0x001BC5CC
	public void SetBool(int valueNameHash, bool value)
	{
		this.Animator_0.SetBool(valueNameHash, value);
		Action<int, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x06006965 RID: 26981 RVA: 0x001BE3ED File Offset: 0x001BC5ED
	public void SetFloat(int valueNameHash, float value)
	{
		this.Animator_0.SetFloat(valueNameHash, value);
		Action<int, float> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(valueNameHash, value);
	}

	// Token: 0x06006966 RID: 26982 RVA: 0x001BE40E File Offset: 0x001BC60E
	public void SetTrigger(int triggerNameHash)
	{
		this.Animator_0.SetTrigger(triggerNameHash);
		Action<int, bool> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(triggerNameHash, true);
	}

	// Token: 0x06006967 RID: 26983 RVA: 0x001BE42E File Offset: 0x001BC62E
	public void ResetTrigger(int triggerNameHash)
	{
		this.Animator_0.ResetTrigger(triggerNameHash);
		Action<int, bool> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(triggerNameHash, false);
	}

	// Token: 0x06006968 RID: 26984 RVA: 0x001BE44E File Offset: 0x001BC64E
	public void SetInteger(string valueName, int value)
	{
		this.Animator_0.SetInteger(valueName, value);
	}

	// Token: 0x06006969 RID: 26985 RVA: 0x001BE45D File Offset: 0x001BC65D
	public void SetFloat(string floatValueHash, float value)
	{
		this.Animator_0.SetFloat(floatValueHash, value);
	}

	// Token: 0x0600696A RID: 26986 RVA: 0x001BE46C File Offset: 0x001BC66C
	public void SetTrigger(string triggerName)
	{
		this.Animator_0.SetTrigger(triggerName);
	}

	// Token: 0x0600696B RID: 26987 RVA: 0x001BE47A File Offset: 0x001BC67A
	public void ResetTrigger(string triggerName)
	{
		this.Animator_0.ResetTrigger(triggerName);
	}

	// Token: 0x0600696C RID: 26988 RVA: 0x001BE488 File Offset: 0x001BC688
	public bool HasParameter(int parameterHash)
	{
		return this.HashSet_0.Contains(parameterHash);
	}

	// Token: 0x0600696D RID: 26989 RVA: 0x00429F30 File Offset: 0x00428130
	public virtual void Update(float dt)
	{
		if (this.Animator_0 == null)
		{
			Debug.LogError(Time.frameCount.ToString() + " Animator is destroyed but still receives updates: " + this.String_0);
			return;
		}
		this.Animator_0.Update(dt);
	}

	// Token: 0x0600696E RID: 26990 RVA: 0x001BE496 File Offset: 0x001BC696
	public void Play(string stateName)
	{
		this.Animator_0.Play(stateName);
	}

	// Token: 0x0600696F RID: 26991 RVA: 0x00429F7C File Offset: 0x0042817C
	public int GetLayerIndex(string layerName)
	{
		int layerIndex = this.Animator_0.GetLayerIndex(layerName);
		if (layerIndex < 0 || layerIndex > this.Animator_0.layerCount)
		{
			GClass1446.Gclass713_0.LogLayerGetByNameWarning(layerName, this);
		}
		return layerIndex;
	}

	// Token: 0x06006970 RID: 26992 RVA: 0x001BE4A4 File Offset: 0x001BC6A4
	public string GetLayerName(int layerIndex)
	{
		if (layerIndex < 0 || layerIndex > this.Animator_0.layerCount)
		{
			GClass1446.Gclass713_0.LogGetLayerNameWarning(layerIndex, this);
		}
		return this.Animator_0.GetLayerName(layerIndex);
	}

	// Token: 0x06006971 RID: 26993 RVA: 0x001BE4D0 File Offset: 0x001BC6D0
	public bool IsParameterControlledByCurve(int parameterNameHash)
	{
		return this.Animator_0.IsParameterControlledByCurve(parameterNameHash);
	}

	// Token: 0x06006972 RID: 26994 RVA: 0x001BE4DE File Offset: 0x001BC6DE
	public void Play(int stateNameHash, int layer, float normalizedTime)
	{
		this.Animator_0.Play(stateNameHash, layer, normalizedTime);
	}

	// Token: 0x06006973 RID: 26995 RVA: 0x001BE4EE File Offset: 0x001BC6EE
	public void RebindBones()
	{
		GClass3599.RebindAnimatorWithStateRcovering(this.Animator_0);
	}

	// Token: 0x06006974 RID: 26996 RVA: 0x001BE4FB File Offset: 0x001BC6FB
	public void Play(string stateName, int layer, float normalizedTime)
	{
		this.Animator_0.Play(stateName, layer, normalizedTime);
	}

	// Token: 0x06006975 RID: 26997 RVA: 0x00429FB8 File Offset: 0x004281B8
	public AnimatorParameterInfo GetParameter(int parameterIndex)
	{
		if (this.AnimatorControllerParameter_0 == null)
		{
			this.method_0();
		}
		AnimatorControllerParameter animatorControllerParameter = this.AnimatorControllerParameter_0[parameterIndex];
		return new AnimatorParameterInfo(animatorControllerParameter.nameHash, animatorControllerParameter.type);
	}

	// Token: 0x06006976 RID: 26998 RVA: 0x001BE50B File Offset: 0x001BC70B
	public bool Reset()
	{
		return this.method_1();
	}

	// Token: 0x06006977 RID: 26999 RVA: 0x00429FF0 File Offset: 0x004281F0
	public bool method_1()
	{
		if (!this.Animator_0.gameObject.activeInHierarchy)
		{
			return false;
		}
		foreach (AnimatorControllerParameter animatorControllerParameter in this.Animator_0.parameters)
		{
			int nameHash = animatorControllerParameter.nameHash;
			if (!this.Animator_0.IsParameterControlledByCurve(nameHash))
			{
				AnimatorControllerParameterType type = animatorControllerParameter.type;
				switch (type)
				{
				case AnimatorControllerParameterType.Float:
					this.Animator_0.SetFloat(nameHash, animatorControllerParameter.defaultFloat);
					break;
				case (AnimatorControllerParameterType)2:
					break;
				case AnimatorControllerParameterType.Int:
					this.Animator_0.SetInteger(nameHash, animatorControllerParameter.defaultInt);
					break;
				case AnimatorControllerParameterType.Bool:
					this.Animator_0.SetBool(nameHash, animatorControllerParameter.defaultBool);
					break;
				default:
					if (type == AnimatorControllerParameterType.Trigger)
					{
						this.Animator_0.SetBool(nameHash, animatorControllerParameter.defaultBool);
					}
					break;
				}
			}
		}
		return true;
	}

	// Token: 0x17000EE5 RID: 3813
	// (get) Token: 0x06006978 RID: 27000 RVA: 0x001BE513 File Offset: 0x001BC713
	// (set) Token: 0x06006979 RID: 27001 RVA: 0x001BE520 File Offset: 0x001BC720
	public bool keepAnimatorControllerStateOnDisable
	{
		get
		{
			return this.Animator_0.keepAnimatorStateOnDisable;
		}
		set
		{
			this.Animator_0.keepAnimatorStateOnDisable = value;
		}
	}

	// Token: 0x0600697A RID: 27002 RVA: 0x001BE52E File Offset: 0x001BC72E
	public string GetStateName_1(in AnimatorStateInfoWrapper stateInfo)
	{
		return this.GetStateName(stateInfo);
	}

	// Token: 0x04005CEE RID: 23790
	[NonSerialized]
	public static GClass713 Gclass713_0;

	// Token: 0x04005CEF RID: 23791
	[NonSerialized]
	public Animator Animator_0;

	// Token: 0x04005CF0 RID: 23792
	[NonSerialized]
	public string String_0;

	// Token: 0x04005CF1 RID: 23793
	[NonSerialized]
	public AnimatorControllerParameter[] AnimatorControllerParameter_0;

	// Token: 0x04005CF2 RID: 23794
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04005CF3 RID: 23795
	[CompilerGenerated]
	private Action<int, bool> action_0;

	// Token: 0x04005CF4 RID: 23796
	[CompilerGenerated]
	private Action<int, int> action_1;

	// Token: 0x04005CF5 RID: 23797
	[CompilerGenerated]
	private Action<int, float> action_2;

	// Token: 0x04005CF6 RID: 23798
	[CompilerGenerated]
	private Action<int, bool> action_3;
}
