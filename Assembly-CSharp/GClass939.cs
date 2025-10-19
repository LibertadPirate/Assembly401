using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000831 RID: 2097
public abstract class GClass939
{
	// Token: 0x06004436 RID: 17462 RVA: 0x0037BCB4 File Offset: 0x00379EB4
	public static List<GClass939.Struct144> smethod_0(Vector3 cameraPosition, float maxDistance)
	{
		List<GClass939.Struct144> list = new List<GClass939.Struct144>();
		foreach (Renderer renderer in GClass870.FindUnityObjectsOfType<Renderer>())
		{
			if (renderer.isVisible)
			{
				float num = Vector3.Distance(renderer.bounds.center, cameraPosition);
				if (num <= maxDistance)
				{
					GClass939.Struct144 item = new GClass939.Struct144
					{
						renderer = renderer,
						distance = num
					};
					list.Add(item);
				}
			}
		}
		list.Sort(new Comparison<GClass939.Struct144>(GClass939.Class590.class590_0.method_0));
		return list;
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x0037BD50 File Offset: 0x00379F50
	public static string StringOfAllRenderersInFrustum(Vector3 cameraPosition, float maxDistance)
	{
		List<GClass939.Struct144> list = GClass939.smethod_0(cameraPosition, maxDistance);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GClass939.Struct144 @struct in list)
		{
			stringBuilder.AppendFormat("{0}\t{1}:{2}\n", @struct.distance, @struct.renderer.gameObject.scene.name, @struct.renderer.transform.GetFullPath(false));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x0037BDEC File Offset: 0x00379FEC
	public static void SaveAllRenderersInFrustum(string path, Vector3 cameraPosition, float maxDistance)
	{
		string contents = GClass939.StringOfAllRenderersInFrustum(cameraPosition, maxDistance);
		File.WriteAllText(path, contents);
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x0037BE08 File Offset: 0x0037A008
	public static void PrintAllRenderersInFrustum(Vector3 cameraPosition, float maxDistance)
	{
		string str = GClass939.StringOfAllRenderersInFrustum(cameraPosition, maxDistance);
		Debug.LogError("In Frustrum:\n" + str);
	}

	// Token: 0x02002518 RID: 9496
	public struct Struct144
	{
		// Token: 0x0400DAEA RID: 56042
		public Renderer renderer;

		// Token: 0x0400DAEB RID: 56043
		public float distance;
	}

	// Token: 0x02002519 RID: 9497
	[CompilerGenerated]
	[Serializable]
	public class Class590
	{
		// Token: 0x06011643 RID: 71235 RVA: 0x00234B74 File Offset: 0x00232D74
		public int method_0(GClass939.Struct144 renderer1, GClass939.Struct144 renderer2)
		{
			return renderer1.distance.CompareTo(renderer2.distance);
		}

		// Token: 0x0400DAEC RID: 56044
		public static readonly GClass939.Class590 class590_0 = new GClass939.Class590();

		// Token: 0x0400DAED RID: 56045
		public static Comparison<GClass939.Struct144> comparison_0;
	}
}
