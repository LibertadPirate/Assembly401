using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Token: 0x020006A8 RID: 1704
public abstract class GClass842
{
	// Token: 0x06003862 RID: 14434 RVA: 0x0019C545 File Offset: 0x0019A745
	public static void ClearLog()
	{
	}

	// Token: 0x06003863 RID: 14435 RVA: 0x0019C547 File Offset: 0x0019A747
	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	// Token: 0x06003864 RID: 14436 RVA: 0x0034D5D0 File Offset: 0x0034B7D0
	public static float ClampAngle360Sensitive(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		float num = (angle > 0f) ? (angle - 360f) : (angle + 360f);
		if (num > min && num < max)
		{
			return angle;
		}
		return Mathf.Clamp(angle, min, max);
	}

	// Token: 0x06003865 RID: 14437 RVA: 0x0034D630 File Offset: 0x0034B830
	public static float ZipAngle(float angle)
	{
		float num = angle % 360f;
		if (num < 0f)
		{
			return 360f + num;
		}
		return num;
	}

	// Token: 0x06003866 RID: 14438 RVA: 0x0019C577 File Offset: 0x0019A777
	public static float GetVerticalFovFromHorizontal(float fov, float aspect)
	{
		return Mathf.Atan(Mathf.Tan(fov * 0.017453292f * 0.5f) / aspect) * 2f * 57.29578f;
	}

	// Token: 0x06003867 RID: 14439 RVA: 0x0034D658 File Offset: 0x0034B858
	public static float GetHorizontalFovFromVertical(float fov, float aspect)
	{
		float num = fov * 0.017453292f;
		float num2 = 2f * (float)Math.Atan((double)(Mathf.Tan(num / 2f) * aspect));
		return 57.29578f * num2;
	}

	// Token: 0x06003868 RID: 14440 RVA: 0x0034D690 File Offset: 0x0034B890
	public static float GetDuration(this AnimationCurve c)
	{
		if (c.length >= 1)
		{
			return c[c.length - 1].time;
		}
		return 0f;
	}

	// Token: 0x06003869 RID: 14441 RVA: 0x0034D6C4 File Offset: 0x0034B8C4
	public static float GetTime(this AnimationCurve c, float value, float checkFrequency, uint valueOrder = 0U)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < c.length; i++)
		{
			if (c[i].value > value)
			{
				if ((long)num2 == (long)((ulong)valueOrder))
				{
					break;
				}
				num2++;
			}
			num = i;
		}
		if (num == c.length - 1)
		{
			return c[num].time;
		}
		float num3 = c[num].time;
		float time = c[num + 1].time;
		int num4 = 100;
		checkFrequency = Math.Max(c.GetDuration() / 100f, checkFrequency);
		while (num3 < time && num4 > 0)
		{
			float num5 = num3 + checkFrequency;
			if (c.Evaluate(num5) > value)
			{
				return num3;
			}
			num3 = num5;
			num4--;
		}
		if (num4 == 0)
		{
			Debug.LogError("Didn't find time for appropriate loops count.");
		}
		return time;
	}

	// Token: 0x0600386A RID: 14442 RVA: 0x0034D7A0 File Offset: 0x0034B9A0
	public static float RoundFloatValue(float value, int digits)
	{
		float num = Mathf.Pow(10f, (float)digits);
		return Mathf.Round(value * num) / num;
	}

	// Token: 0x0600386B RID: 14443 RVA: 0x0034D7C4 File Offset: 0x0034B9C4
	public static Vector3 GetDestination(this NavMeshAgent agent)
	{
		Vector3 destination = agent.destination;
		if (!float.IsInfinity(destination.x) && !float.IsInfinity(destination.y) && !float.IsInfinity(destination.z))
		{
			return destination;
		}
		Debug.LogException(new Exception("No NavMesh found!"));
		return Vector3.zero;
	}

	// Token: 0x0600386C RID: 14444 RVA: 0x0019C59E File Offset: 0x0019A79E
	public static T Do<T>(this T t, Action<T> action)
	{
		action(t);
		return t;
	}

	// Token: 0x0600386D RID: 14445 RVA: 0x0019C5A8 File Offset: 0x0019A7A8
	public static IEnumerable<T> DoMap<T>(this IEnumerable<T> t, Action<T> action)
	{
		GClass842.Class460<T> @class = new GClass842.Class460<T>(-2);
		@class.ienumerable_1 = t;
		@class.action_1 = action;
		return @class;
	}

	// Token: 0x0600386E RID: 14446 RVA: 0x0034D818 File Offset: 0x0034BA18
	public static T[] FillWith<T>(this T[] list, T value)
	{
		for (int i = 0; i < list.Length; i++)
		{
			list[i] = value;
		}
		return list;
	}

	// Token: 0x0600386F RID: 14447 RVA: 0x0034D83C File Offset: 0x0034BA3C
	public static List<T> FillWith<T>(this List<T> list, T value)
	{
		for (int i = 0; i < list.Count; i++)
		{
			list[i] = value;
		}
		return list;
	}

	// Token: 0x06003870 RID: 14448 RVA: 0x0019C5BF File Offset: 0x0019A7BF
	public static string GetFullPathWithoutExtension(string path)
	{
		return Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x0034D864 File Offset: 0x0034BA64
	public static void ToggleStaticRecursively(GameObject go, bool isStatic)
	{
		go.isStatic = isStatic;
		foreach (object obj in go.transform)
		{
			GClass842.ToggleStaticRecursively(((Transform)obj).gameObject, isStatic);
		}
	}

	// Token: 0x06003872 RID: 14450 RVA: 0x0034D8C8 File Offset: 0x0034BAC8
	public static ICollection<T> GetAllComponentsOfType<T>(bool includeInactive) where T : Component
	{
		List<T> list = new List<T>();
		GameObject[] array = Enumerable.Range(0, SceneManager.sceneCount).Select(new Func<int, Scene>(SceneManager.GetSceneAt)).Where(new Func<Scene, bool>(GClass842.Class459<T>.class459_0.method_0)).SelectMany(new Func<Scene, IEnumerable<GameObject>>(GClass842.Class459<T>.class459_0.method_1)).ToArray<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			foreach (T t in array[i].GetComponentsInChildren<T>(includeInactive))
			{
				if (includeInactive || GClass842.IsComponentEnabled<T>(t))
				{
					list.Add(t);
				}
			}
		}
		return list;
	}

	// Token: 0x06003873 RID: 14451 RVA: 0x0034D994 File Offset: 0x0034BB94
	public static bool IsComponentEnabled<T>(Component component) where T : Component
	{
		Renderer renderer = component as Renderer;
		LODGroup lodgroup = component as LODGroup;
		if (renderer != null)
		{
			return renderer.enabled;
		}
		return !(lodgroup != null) || lodgroup.enabled;
	}

	// Token: 0x06003874 RID: 14452 RVA: 0x0034D9D0 File Offset: 0x0034BBD0
	public static Bounds GetColliderBoundsWithoutRotation(Collider collider)
	{
		BoxCollider boxCollider = collider as BoxCollider;
		SphereCollider sphereCollider = collider as SphereCollider;
		MeshCollider meshCollider = collider as MeshCollider;
		CapsuleCollider capsuleCollider = collider as CapsuleCollider;
		Vector3 vector;
		if (boxCollider != null)
		{
			vector = Vector3.Scale(boxCollider.size, collider.transform.lossyScale);
		}
		else if (sphereCollider != null)
		{
			float num = sphereCollider.radius * 2f;
			vector = Vector3.Scale(new Vector3(num, num, num), collider.transform.lossyScale);
		}
		else if (meshCollider != null && meshCollider.sharedMesh != null)
		{
			vector = Vector3.Scale(meshCollider.sharedMesh.bounds.size, collider.transform.lossyScale);
		}
		else if (capsuleCollider != null)
		{
			float num2 = capsuleCollider.radius * 2f;
			float value = Mathf.Max(capsuleCollider.height, num2);
			vector = new Vector3(num2, num2, num2);
			vector[capsuleCollider.direction] = value;
			vector = Vector3.Scale(vector, collider.transform.lossyScale);
		}
		else
		{
			vector = collider.bounds.size;
		}
		return new Bounds(collider.bounds.center, vector);
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x0034DB10 File Offset: 0x0034BD10
	public static bool HasTagInParent(this GameObject gameObject, string tag)
	{
		Transform transform = gameObject.transform;
		while (!(transform.gameObject.tag == tag))
		{
			if (!((transform = transform.parent) != null))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x0034DB4C File Offset: 0x0034BD4C
	public static bool Contains(this LODGroup lodGroup, Renderer renderer)
	{
		LOD[] lods = lodGroup.GetLODs();
		for (int i = 0; i < lods.Length; i++)
		{
			Renderer[] renderers = lods[i].renderers;
			for (int j = 0; j < renderers.Length; j++)
			{
				if (renderers[j] == renderer)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04002C60 RID: 11360
	public static bool False = false;

	// Token: 0x04002C61 RID: 11361
	public static bool True = true;

	// Token: 0x04002C62 RID: 11362
	public static bool DisabledForNow = true;

	// Token: 0x04002C63 RID: 11363
	public static readonly Vector2 Vector2Zero = Vector2.zero;

	// Token: 0x04002C64 RID: 11364
	public static readonly Vector3 Vector3Zero = Vector3.zero;

	// Token: 0x04002C65 RID: 11365
	public static readonly Vector4 Vector4Zero = Vector4.zero;

	// Token: 0x04002C66 RID: 11366
	public static readonly Vector3 Vector3Up = Vector3.up;

	// Token: 0x04002C67 RID: 11367
	public static readonly Vector3 Vector3Down = Vector3.down;

	// Token: 0x04002C68 RID: 11368
	public static readonly Color WHITE_COLOR = Color.white;

	// Token: 0x04002C69 RID: 11369
	public static readonly Color GREEN_COLOR = Color.green;

	// Token: 0x04002C6A RID: 11370
	public static readonly Color YELLOW_COLOR = Color.yellow;

	// Token: 0x04002C6B RID: 11371
	public static readonly Color RED_COLOR = Color.red;

	// Token: 0x02002410 RID: 9232
	public abstract class GClass843
	{
		// Token: 0x0601130F RID: 70415 RVA: 0x00232C6D File Offset: 0x00230E6D
		public static Color ToRTTColor(double rtt)
		{
			if (rtt < 0.0 || rtt > 120.0)
			{
				return GClass842.RED_COLOR;
			}
			if (rtt > 80.0)
			{
				return GClass842.YELLOW_COLOR;
			}
			return GClass842.GREEN_COLOR;
		}

		// Token: 0x06011310 RID: 70416 RVA: 0x00232CA4 File Offset: 0x00230EA4
		public static Color ToLossColor(int loss)
		{
			if (loss < 0 || loss >= 3)
			{
				return GClass842.RED_COLOR;
			}
			if (loss >= 1)
			{
				return GClass842.YELLOW_COLOR;
			}
			return GClass842.GREEN_COLOR;
		}

		// Token: 0x06011311 RID: 70417 RVA: 0x00232CC3 File Offset: 0x00230EC3
		public static Color ToPlayerRTTColor(double rtt)
		{
			if (rtt < 0.0 || rtt > 120.0)
			{
				return GClass842.RED_COLOR;
			}
			if (rtt > 60.0)
			{
				return GClass842.YELLOW_COLOR;
			}
			return GClass842.GREEN_COLOR;
		}
	}

	// Token: 0x02002411 RID: 9233
	[CompilerGenerated]
	[Serializable]
	public class Class459<T> where T : Component
	{
		// Token: 0x06011314 RID: 70420 RVA: 0x00232D0E File Offset: 0x00230F0E
		public bool method_0(Scene s)
		{
			return s.isLoaded;
		}

		// Token: 0x06011315 RID: 70421 RVA: 0x00232D17 File Offset: 0x00230F17
		public IEnumerable<GameObject> method_1(Scene s)
		{
			return s.GetRootGameObjects();
		}

		// Token: 0x0400D657 RID: 54871
		public static readonly GClass842.Class459<T> class459_0 = new GClass842.Class459<T>();

		// Token: 0x0400D658 RID: 54872
		public static Func<Scene, bool> func_0;

		// Token: 0x0400D659 RID: 54873
		public static Func<Scene, IEnumerable<GameObject>> func_1;
	}
}
