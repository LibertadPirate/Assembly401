using System;
using UnityEngine;

// Token: 0x02000599 RID: 1433
public class PlayOnFall : MonoBehaviour
{
	// Token: 0x06002EB9 RID: 11961 RVA: 0x00195B52 File Offset: 0x00193D52
	public void method_0()
	{
		if (this._target == null)
		{
			return;
		}
		this._target.Play();
	}

	// Token: 0x040024F0 RID: 9456
	[SerializeField]
	private ParticleSystem _target;
}
