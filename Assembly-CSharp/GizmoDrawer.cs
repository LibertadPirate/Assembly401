using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006E5 RID: 1765
public class GizmoDrawer : MonoBehaviour
{
	// Token: 0x06003A42 RID: 14914 RVA: 0x0019E15F File Offset: 0x0019C35F
	public static void AddGizmo(Action drawGizmo)
	{
		GizmoDrawer.action_0 = (Action)Delegate.Combine(GizmoDrawer.action_0, drawGizmo);
	}

	// Token: 0x06003A43 RID: 14915 RVA: 0x0019E176 File Offset: 0x0019C376
	public static void RemoveGizmos()
	{
		GizmoDrawer.action_0 = null;
	}

	// Token: 0x06003A44 RID: 14916 RVA: 0x00352F9C File Offset: 0x0035119C
	public void OnDrawGizmos()
	{
		if (GizmoDrawer.action_0 != null)
		{
			GizmoDrawer.action_0();
		}
		if (GizmoDrawer.list_0 != null)
		{
			foreach (Bounds bounds in GizmoDrawer.list_0)
			{
				Gizmos.DrawWireCube(bounds.center, bounds.size);
			}
		}
	}

	// Token: 0x06003A45 RID: 14917 RVA: 0x0019E17E File Offset: 0x0019C37E
	public static void DrawBoxes(List<Bounds> boxes)
	{
		GizmoDrawer.list_0 = boxes;
	}

	// Token: 0x06003A46 RID: 14918 RVA: 0x0019E186 File Offset: 0x0019C386
	public static void DrawWireCapsule(Vector3 pos, Vector3 pos2, float radius, Color color = default(Color))
	{
	}

	// Token: 0x06003A47 RID: 14919 RVA: 0x0019E188 File Offset: 0x0019C388
	public static void smethod_0(float arg1, float arg2, float forward)
	{
	}

	// Token: 0x04002E9B RID: 11931
	private static Action action_0;

	// Token: 0x04002E9C RID: 11932
	private static List<Bounds> list_0;
}
