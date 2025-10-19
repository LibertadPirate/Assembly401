using System;
using UnityEngine;

// Token: 0x02000D9C RID: 3484
public class GClass1461
{
	// Token: 0x06006B12 RID: 27410 RVA: 0x00430758 File Offset: 0x0042E958
	public static bool HierarchyIsValid(Transform[] bones)
	{
		for (int i = 1; i < bones.Length; i++)
		{
			if (!GClass1461.IsAncestor(bones[i], bones[i - 1]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06006B13 RID: 27411 RVA: 0x00430788 File Offset: 0x0042E988
	public static UnityEngine.Object ContainsDuplicate(UnityEngine.Object[] objects)
	{
		for (int i = 0; i < objects.Length; i++)
		{
			for (int j = 0; j < objects.Length; j++)
			{
				if (i != j && objects[i] == objects[j])
				{
					return objects[i];
				}
			}
		}
		return null;
	}

	// Token: 0x06006B14 RID: 27412 RVA: 0x004307C8 File Offset: 0x0042E9C8
	public static bool IsAncestor(Transform transform, Transform ancestor)
	{
		return transform == null || ancestor == null || (!(transform.parent == null) && (transform.parent == ancestor || GClass1461.IsAncestor(transform.parent, ancestor)));
	}

	// Token: 0x06006B15 RID: 27413 RVA: 0x00430818 File Offset: 0x0042EA18
	public static bool ContainsChild(Transform transform, Transform child)
	{
		if (transform == child)
		{
			return true;
		}
		Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] == child)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006B16 RID: 27414 RVA: 0x00430854 File Offset: 0x0042EA54
	public static void AddAncestors(Transform transform, Transform blocker, ref Transform[] array)
	{
		if (transform.parent != null && transform.parent != blocker)
		{
			if (transform.parent.position != transform.position && transform.parent.position != blocker.position)
			{
				Array.Resize<Transform>(ref array, array.Length + 1);
				array[array.Length - 1] = transform.parent;
			}
			GClass1461.AddAncestors(transform.parent, blocker, ref array);
		}
	}

	// Token: 0x06006B17 RID: 27415 RVA: 0x001BF6ED File Offset: 0x001BD8ED
	public static Transform GetAncestor(Transform transform, int minChildCount)
	{
		if (transform == null)
		{
			return null;
		}
		if (!(transform.parent != null))
		{
			return null;
		}
		if (transform.parent.childCount >= minChildCount)
		{
			return transform.parent;
		}
		return GClass1461.GetAncestor(transform.parent, minChildCount);
	}

	// Token: 0x06006B18 RID: 27416 RVA: 0x004308D8 File Offset: 0x0042EAD8
	public static Transform GetFirstCommonAncestor(Transform t1, Transform t2)
	{
		if (t1 == null)
		{
			return null;
		}
		if (t2 == null)
		{
			return null;
		}
		if (t1.parent == null)
		{
			return null;
		}
		if (t2.parent == null)
		{
			return null;
		}
		if (GClass1461.IsAncestor(t2, t1.parent))
		{
			return t1.parent;
		}
		return GClass1461.GetFirstCommonAncestor(t1.parent, t2);
	}

	// Token: 0x06006B19 RID: 27417 RVA: 0x0043093C File Offset: 0x0042EB3C
	public static Transform GetFirstCommonAncestor(Transform[] transforms)
	{
		if (transforms == null)
		{
			Debug.LogWarning("Transforms is null.");
			return null;
		}
		if (transforms.Length == 0)
		{
			Debug.LogWarning("Transforms.Length is 0.");
			return null;
		}
		for (int i = 0; i < transforms.Length; i++)
		{
			if (transforms[i] == null)
			{
				return null;
			}
			if (GClass1461.IsCommonAncestor(transforms[i], transforms))
			{
				return transforms[i];
			}
		}
		return GClass1461.GetFirstCommonAncestorRecursive(transforms[0], transforms);
	}

	// Token: 0x06006B1A RID: 27418 RVA: 0x0043099C File Offset: 0x0042EB9C
	public static Transform GetFirstCommonAncestorRecursive(Transform transform, Transform[] transforms)
	{
		if (transform == null)
		{
			Debug.LogWarning("Transform is null.");
			return null;
		}
		if (transforms == null)
		{
			Debug.LogWarning("Transforms is null.");
			return null;
		}
		if (transforms.Length == 0)
		{
			Debug.LogWarning("Transforms.Length is 0.");
			return null;
		}
		if (GClass1461.IsCommonAncestor(transform, transforms))
		{
			return transform;
		}
		if (transform.parent == null)
		{
			return null;
		}
		return GClass1461.GetFirstCommonAncestorRecursive(transform.parent, transforms);
	}

	// Token: 0x06006B1B RID: 27419 RVA: 0x00430A04 File Offset: 0x0042EC04
	public static bool IsCommonAncestor(Transform transform, Transform[] transforms)
	{
		if (transform == null)
		{
			Debug.LogWarning("Transform is null.");
			return false;
		}
		for (int i = 0; i < transforms.Length; i++)
		{
			if (transforms[i] == null)
			{
				Debug.Log("Transforms[" + i.ToString() + "] is null.");
				return false;
			}
			if (!GClass1461.IsAncestor(transforms[i], transform) && transforms[i] != transform)
			{
				return false;
			}
		}
		return true;
	}
}
