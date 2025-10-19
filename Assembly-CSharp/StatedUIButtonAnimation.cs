using System;
using System.Collections.Generic;
using EFT.UI;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x02000806 RID: 2054
public class StatedUIButtonAnimation : SerializedMonoBehaviour, GInterface473, GInterface474<EButtonAnimationState>
{
	// Token: 0x06004333 RID: 17203 RVA: 0x001A4705 File Offset: 0x001A2905
	public void TransitionToState(EButtonAnimationState state)
	{
		this.method_0(state);
	}

	// Token: 0x06004334 RID: 17204 RVA: 0x001A470E File Offset: 0x001A290E
	public void SetState(EButtonAnimationState state)
	{
		this.method_0(state);
	}

	// Token: 0x06004335 RID: 17205 RVA: 0x00378A50 File Offset: 0x00376C50
	public void method_0(EButtonAnimationState state)
	{
		GameObject[] array;
		foreach (KeyValuePair<EButtonAnimationState, GameObject[]> keyValuePair in this._states)
		{
			EButtonAnimationState ebuttonAnimationState;
			keyValuePair.Deconstruct(out ebuttonAnimationState, out array);
			EButtonAnimationState ebuttonAnimationState2 = ebuttonAnimationState;
			GameObject[] array2 = array;
			if (ebuttonAnimationState2 != state && array2 != null)
			{
				array = array2;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(false);
				}
			}
		}
		GameObject[] array3;
		if (!this._states.TryGetValue(state, out array3))
		{
			return;
		}
		array = array3;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
	}

	// Token: 0x06004336 RID: 17206 RVA: 0x001A4717 File Offset: 0x001A2917
	public void Stop()
	{
	}

	// Token: 0x04003707 RID: 14087
	[SerializeField]
	private Dictionary<EButtonAnimationState, GameObject[]> _states;
}
