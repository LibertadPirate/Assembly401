using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020000F9 RID: 249
public abstract class GClass373
{
	// Token: 0x060006B5 RID: 1717 RVA: 0x00179E06 File Offset: 0x00178006
	public static void DrawPathDebug(this NavMeshPath path, Color color, float time)
	{
		GClass371.DrawPathDebug(path.corners, color, time, 0.1f);
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00179E1A File Offset: 0x0017801A
	public static Vector2 ScreenCenter
	{
		get
		{
			return new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		}
	}
}
