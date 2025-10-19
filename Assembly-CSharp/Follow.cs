using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x020006E0 RID: 1760
public class Follow : MonoBehaviour
{
	// Token: 0x06003A33 RID: 14899 RVA: 0x0019E07F File Offset: 0x0019C27F
	public void Start()
	{
		this.tweener_0 = base.transform.DOMove(this.target.position, 2f, false).SetAutoKill(false);
		this.vector3_0 = this.target.position;
	}

	// Token: 0x06003A34 RID: 14900 RVA: 0x00352D24 File Offset: 0x00350F24
	public void Update()
	{
		if (this.vector3_0 == this.target.position)
		{
			return;
		}
		this.tweener_0.ChangeEndValue(this.target.position, true).Restart(true, -1f);
		this.vector3_0 = this.target.position;
	}

	// Token: 0x04002E89 RID: 11913
	public Transform target;

	// Token: 0x04002E8A RID: 11914
	private Vector3 vector3_0;

	// Token: 0x04002E8B RID: 11915
	private Tweener tweener_0;
}
