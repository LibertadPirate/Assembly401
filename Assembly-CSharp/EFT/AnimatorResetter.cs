using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012A2 RID: 4770
	public class AnimatorResetter : MonoBehaviour
	{
		// Token: 0x06009895 RID: 39061 RVA: 0x004C5394 File Offset: 0x004C3594
		public void SoftReset()
		{
			if (this._animator == null)
			{
				return;
			}
			foreach (AnimatorResetter.ParameterDefault parameterDefault in this._defaultParameters)
			{
				AnimatorControllerParameterType type = parameterDefault.type;
				switch (type)
				{
				case AnimatorControllerParameterType.Float:
					this._animator.SetFloat(parameterDefault.name, parameterDefault.floatValue);
					break;
				case (AnimatorControllerParameterType)2:
					break;
				case AnimatorControllerParameterType.Int:
					this._animator.SetInteger(parameterDefault.name, parameterDefault.intValue);
					break;
				case AnimatorControllerParameterType.Bool:
					this._animator.SetBool(parameterDefault.name, parameterDefault.boolValue);
					break;
				default:
					if (type == AnimatorControllerParameterType.Trigger)
					{
						this._animator.ResetTrigger(parameterDefault.name);
					}
					break;
				}
			}
			for (int i = 0; i < this._animator.layerCount; i++)
			{
				AnimatorResetter.Class1677 @class = new AnimatorResetter.Class1677();
				@class.runtimeLayerName = this._animator.GetLayerName(i);
				AnimatorResetter.LayerState layerState = this._entryStates.Find(new Predicate<AnimatorResetter.LayerState>(@class.method_0));
				if (layerState != null && !string.IsNullOrEmpty(layerState.stateName))
				{
					this._animator.Play(layerState.stateName, i, 0f);
				}
			}
			this._animator.Update(0f);
		}

		// Token: 0x04007CF2 RID: 31986
		[SerializeField]
		private Animator _animator;

		// Token: 0x04007CF3 RID: 31987
		[SerializeField]
		private List<AnimatorResetter.LayerState> _entryStates = new List<AnimatorResetter.LayerState>();

		// Token: 0x04007CF4 RID: 31988
		[SerializeField]
		private List<AnimatorResetter.ParameterDefault> _defaultParameters = new List<AnimatorResetter.ParameterDefault>();

		// Token: 0x02002C1B RID: 11291
		[Serializable]
		public class LayerState
		{
			// Token: 0x0400F8B0 RID: 63664
			public string layerName;

			// Token: 0x0400F8B1 RID: 63665
			public string stateName;
		}

		// Token: 0x02002C1C RID: 11292
		[Serializable]
		public class ParameterDefault
		{
			// Token: 0x0400F8B2 RID: 63666
			public string name;

			// Token: 0x0400F8B3 RID: 63667
			public AnimatorControllerParameterType type;

			// Token: 0x0400F8B4 RID: 63668
			public float floatValue;

			// Token: 0x0400F8B5 RID: 63669
			public int intValue;

			// Token: 0x0400F8B6 RID: 63670
			public bool boolValue;
		}

		// Token: 0x02002C1D RID: 11293
		[CompilerGenerated]
		public class Class1677
		{
			// Token: 0x06012F89 RID: 77705 RVA: 0x002462C8 File Offset: 0x002444C8
			public bool method_0(AnimatorResetter.LayerState e)
			{
				return e.layerName == this.runtimeLayerName;
			}

			// Token: 0x0400F8B7 RID: 63671
			public string runtimeLayerName;
		}
	}
}
