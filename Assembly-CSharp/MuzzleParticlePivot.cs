using System;
using UnityEngine;

// Token: 0x020008C3 RID: 2243
public class MuzzleParticlePivot : MuzzleEffect
{
	// Token: 0x060048D3 RID: 18643 RVA: 0x001A842A File Offset: 0x001A662A
	public void Play(GInterface53 system)
	{
		system.Play(this._pivot, base.transform);
	}

	// Token: 0x04003E6D RID: 15981
	[SerializeField]
	private EMuzzleParticlePivot _pivot;
}
