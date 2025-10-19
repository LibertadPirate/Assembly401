using System;
using UnityEngine;

// Token: 0x020005F8 RID: 1528
public class AnimatorDefaultStateCache : MonoBehaviour
{
	// Token: 0x060031E2 RID: 12770 RVA: 0x00338210 File Offset: 0x00336410
	public void SetupDefaultParameter()
	{
		AnimatorDefaultStateCache.AnimatorParameterDefaultValue[] parameters = this._parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			AnimatorDefaultStateCache.AnimatorParameterDefaultValue.SetDefaultParameter(parameters[i], this._animator);
		}
		AnimatorDefaultStateCache.DefaultLayerState[] layersState = this._layersState;
		for (int i = 0; i < layersState.Length; i++)
		{
			AnimatorDefaultStateCache.DefaultLayerState.SetDefaultState(layersState[i], this._animator);
		}
	}

	// Token: 0x04002761 RID: 10081
	[SerializeField]
	private AnimatorDefaultStateCache.AnimatorParameterDefaultValue[] _parameters;

	// Token: 0x04002762 RID: 10082
	[SerializeField]
	private AnimatorDefaultStateCache.DefaultLayerState[] _layersState;

	// Token: 0x04002763 RID: 10083
	[SerializeField]
	private Animator _animator;

	// Token: 0x020023C5 RID: 9157
	[Serializable]
	public struct AnimatorParameterDefaultValue
	{
		// Token: 0x06011239 RID: 70201 RVA: 0x006513F8 File Offset: 0x0064F5F8
		public AnimatorParameterDefaultValue(AnimatorControllerParameter parameter)
		{
			this._type = parameter.type;
			this._defaultIntValue = 0;
			this._defaultFloatValue = 0f;
			this._defaultBoolValue = false;
			if (this._type == AnimatorControllerParameterType.Int)
			{
				this._defaultIntValue = parameter.defaultInt;
			}
			else if (this._type == AnimatorControllerParameterType.Float)
			{
				this._defaultFloatValue = parameter.defaultFloat;
			}
			else if (this._type == AnimatorControllerParameterType.Bool)
			{
				this._defaultBoolValue = parameter.defaultBool;
			}
			this._parameterNameHash = parameter.nameHash;
		}

		// Token: 0x0601123A RID: 70202 RVA: 0x0065147C File Offset: 0x0064F67C
		public static void SetDefaultParameter(AnimatorDefaultStateCache.AnimatorParameterDefaultValue defaultValue, Animator animator)
		{
			if (animator.IsParameterControlledByCurve(defaultValue._parameterNameHash))
			{
				return;
			}
			if (defaultValue._type == AnimatorControllerParameterType.Int)
			{
				animator.SetInteger(defaultValue._parameterNameHash, defaultValue._defaultIntValue);
				return;
			}
			if (defaultValue._type == AnimatorControllerParameterType.Float)
			{
				animator.SetFloat(defaultValue._parameterNameHash, defaultValue._defaultFloatValue);
				return;
			}
			if (defaultValue._type == AnimatorControllerParameterType.Bool)
			{
				animator.SetBool(defaultValue._parameterNameHash, defaultValue._defaultBoolValue);
			}
		}

		// Token: 0x0400D56A RID: 54634
		[SerializeField]
		public int _parameterNameHash;

		// Token: 0x0400D56B RID: 54635
		[SerializeField]
		public AnimatorControllerParameterType _type;

		// Token: 0x0400D56C RID: 54636
		[SerializeField]
		public int _defaultIntValue;

		// Token: 0x0400D56D RID: 54637
		[SerializeField]
		public float _defaultFloatValue;

		// Token: 0x0400D56E RID: 54638
		[SerializeField]
		public bool _defaultBoolValue;
	}

	// Token: 0x020023C6 RID: 9158
	[Serializable]
	public struct DefaultLayerState
	{
		// Token: 0x0601123B RID: 70203 RVA: 0x00232328 File Offset: 0x00230528
		public DefaultLayerState(int layerIndex, float weight, int defaultStateHash)
		{
			this._layerIndex = layerIndex;
			this._weight = weight;
			this._defaultStateHash = defaultStateHash;
		}

		// Token: 0x0601123C RID: 70204 RVA: 0x0023233F File Offset: 0x0023053F
		public static void SetDefaultState(AnimatorDefaultStateCache.DefaultLayerState layerState, Animator animator)
		{
			animator.SetLayerWeight(layerState._layerIndex, layerState._weight);
			animator.Play(layerState._defaultStateHash, layerState._layerIndex);
		}

		// Token: 0x0400D56F RID: 54639
		[SerializeField]
		public int _layerIndex;

		// Token: 0x0400D570 RID: 54640
		[SerializeField]
		public float _weight;

		// Token: 0x0400D571 RID: 54641
		[SerializeField]
		public int _defaultStateHash;
	}
}
