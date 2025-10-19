using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200082B RID: 2091
public class CameraLightSwitcher : MonoBehaviour
{
	// Token: 0x06004411 RID: 17425 RVA: 0x001A4E86 File Offset: 0x001A3086
	public virtual void OnPreCull()
	{
		this.TurnLights(true);
	}

	// Token: 0x06004412 RID: 17426 RVA: 0x001A4E8F File Offset: 0x001A308F
	public virtual void OnPostRender()
	{
		this.TurnLights(false);
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x001A4E98 File Offset: 0x001A3098
	public virtual void OnEnable()
	{
		this.TurnLights(false);
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x0037B5B4 File Offset: 0x003797B4
	public void TurnLights(bool on)
	{
		for (int i = 0; i < this.Lights.Count; i++)
		{
			this.Lights[i].enabled = on;
		}
	}

	// Token: 0x040037EF RID: 14319
	public List<Light> Lights;
}
