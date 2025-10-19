using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020006C0 RID: 1728
public abstract class GClass860
{
	// Token: 0x06003968 RID: 14696 RVA: 0x0019D5D9 File Offset: 0x0019B7D9
	public static bool IsVisibleFrom(this Renderer renderer, Camera camera)
	{
		return GeometryUtility.TestPlanesAABB(GClass823.CalculateFrustumPlanesNonAlloc(camera), renderer.bounds);
	}

	// Token: 0x06003969 RID: 14697 RVA: 0x00350520 File Offset: 0x0034E720
	public static bool IsFullyVisibleByCamera(this Camera camera, Bounds bounds)
	{
		GClass860.Class485 @class = new GClass860.Class485();
		@class.bounds = bounds;
		return GClass823.CalculateFrustumPlanesNonAlloc(camera).All(new Func<Plane, bool>(@class.method_0));
	}

	// Token: 0x0600396A RID: 14698 RVA: 0x0019D5EC File Offset: 0x0019B7EC
	public static void ClearTexture(this RenderTexture tex)
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(tex);
		GL.Clear(true, true, new Color(0f, 0f, 0f, 0f));
		RenderTexture.active = active;
	}

	// Token: 0x0600396B RID: 14699 RVA: 0x00350554 File Offset: 0x0034E754
	public static void PlaceInClosestPosition(this Camera camera, Bounds bounds, string itemTemplateId, GStruct55<float>? clampPosition = null)
	{
		if (camera == null)
		{
			return;
		}
		Transform transform = camera.transform;
		if (GClass860.Dictionary_0.ContainsKey(itemTemplateId))
		{
			transform.localPosition = GClass860.Dictionary_0[itemTemplateId];
			return;
		}
		transform.localPosition = new Vector3(0f, 0f, -3f);
		int num = 0;
		while ((float)num < Mathf.Abs(-20f) + 1f)
		{
			transform.Translate(new Vector3(0f, 0f, 0.15f));
			if (!camera.IsFullyVisibleByCamera(bounds))
			{
				do
				{
					transform.Translate(new Vector3(0f, 0f, -0.01f));
				}
				while (!camera.IsFullyVisibleByCamera(bounds));
				IL_AE:
				if (clampPosition != null)
				{
					Vector3 localPosition = transform.localPosition;
					localPosition.z = Mathf.Clamp(localPosition.z, clampPosition.Value.Min, clampPosition.Value.Max);
					transform.localPosition = localPosition;
				}
				GClass860.Dictionary_0.Add(itemTemplateId, transform.localPosition);
				return;
			}
			num++;
		}
		goto IL_AE;
	}

	// Token: 0x0600396C RID: 14700 RVA: 0x00350664 File Offset: 0x0034E864
	public static IEnumerable<Vector3> smethod_0(Bounds bounds)
	{
		List<Vector3> list = new List<Vector3>();
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		list.Add(min);
		list.Add(max);
		list.Add(new Vector3(min.x, min.y, max.z));
		list.Add(new Vector3(min.x, max.y, min.z));
		list.Add(new Vector3(max.x, min.y, min.z));
		list.Add(new Vector3(min.x, max.y, max.z));
		list.Add(new Vector3(max.x, min.y, max.z));
		list.Add(new Vector3(max.x, max.y, min.z));
		return list;
	}

	// Token: 0x0600396D RID: 14701 RVA: 0x00350744 File Offset: 0x0034E944
	public static bool ContainsPointConsiderCenter(this BoxCollider box, Vector3 point)
	{
		Vector3 vector = box.transform.InverseTransformPoint(point) - box.center;
		return Mathf.Abs(vector.x) < box.size.x / 2f && Mathf.Abs(vector.y) < box.size.y / 2f && Mathf.Abs(vector.z) < box.size.z / 2f;
	}

	// Token: 0x0600396E RID: 14702 RVA: 0x003507C8 File Offset: 0x0034E9C8
	public static bool ContainsPoint(this BoxCollider box, Vector3 point)
	{
		Vector3 vector = box.transform.InverseTransformPoint(point);
		return Mathf.Abs(vector.x) < box.size.x / 2f && Mathf.Abs(vector.y) < box.size.y / 2f && Mathf.Abs(vector.z) < box.size.z / 2f;
	}

	// Token: 0x0600396F RID: 14703 RVA: 0x0019D61E File Offset: 0x0019B81E
	public static void BlitOrCopy(RenderTexture scr, RenderTexture dst)
	{
		if (dst == null)
		{
			Graphics.Blit(scr, dst);
			return;
		}
		Graphics.CopyTexture(scr, dst);
	}

	// Token: 0x06003970 RID: 14704 RVA: 0x00350840 File Offset: 0x0034EA40
	public static void BlitOrCopy(CommandBuffer cmdBuf, RenderTexture scr, RenderTexture dst)
	{
		if (dst == null)
		{
			cmdBuf.BlitFullscreenTriangle(scr, dst, false, null);
			return;
		}
		cmdBuf.CopyTexture(scr, dst);
	}

	// Token: 0x04002E10 RID: 11792
	[NonSerialized]
	public const int Int_0 = -3;

	// Token: 0x04002E11 RID: 11793
	[NonSerialized]
	public const float Float_0 = 0.15f;

	// Token: 0x04002E12 RID: 11794
	[NonSerialized]
	public static Dictionary<string, Vector3> Dictionary_0 = new Dictionary<string, Vector3>();

	// Token: 0x0200242E RID: 9262
	[CompilerGenerated]
	public class Class485
	{
		// Token: 0x0601137A RID: 70522 RVA: 0x00233100 File Offset: 0x00231300
		public bool method_0(Plane plane)
		{
			return GClass860.smethod_0(this.bounds).All(new Func<Vector3, bool>(plane.GetSide));
		}

		// Token: 0x0400D6BD RID: 54973
		public Bounds bounds;
	}
}
