using System;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000769 RID: 1897
[Serializable]
public class WalkPreset : ScriptableObject
{
	// Token: 0x170009D5 RID: 2517
	public AnimVal this[int index]
	{
		get
		{
			return this.Curves[index];
		}
	}

	// Token: 0x04003345 RID: 13125
	public AnimVal[] Curves;
}
