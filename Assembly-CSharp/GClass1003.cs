using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200096C RID: 2412
public class GClass1003
{
	// Token: 0x06004EB2 RID: 20146 RVA: 0x003BFC90 File Offset: 0x003BDE90
	public static void MakeTexture(GameObject gObject, Action<Texture> callback)
	{
		PhotoCamera photoCamera;
		if (GClass1003.Queue_0.Count == 0)
		{
			photoCamera = new GameObject("PhotoCamera")
			{
				transform = 
				{
					position = GClass1003.CameraPosition
				}
			}.AddComponent<PhotoCamera>();
			photoCamera.OnTextureRenderFinished += GClass1003.smethod_0;
		}
		else
		{
			photoCamera = GClass1003.Queue_0.Dequeue();
		}
		photoCamera.MakeTexture(gObject, callback, 3, new Vector2(1024f, 768f));
		GClass1003.Int_0++;
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x001AC5C5 File Offset: 0x001AA7C5
	public static void smethod_0(PhotoCamera sender)
	{
		GClass1003.Queue_0.Enqueue(sender);
	}

	// Token: 0x040045E8 RID: 17896
	public static int MaxPoolSize = 20;

	// Token: 0x040045E9 RID: 17897
	public static Vector3 CameraPosition = new Vector3(10000f, 10000f);

	// Token: 0x040045EA RID: 17898
	[NonSerialized]
	public static Queue<PhotoCamera> Queue_0 = new Queue<PhotoCamera>();

	// Token: 0x040045EB RID: 17899
	[NonSerialized]
	public static int Int_0 = 0;
}
