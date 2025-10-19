using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000967 RID: 2407
public abstract class GClass1002
{
	// Token: 0x06004E9D RID: 20125 RVA: 0x003BF164 File Offset: 0x003BD364
	public static void AddAtFirstCommandBuffer(this Camera cam, CameraEvent evn, CommandBuffer cmd)
	{
		CommandBuffer[] commandBuffers = cam.GetCommandBuffers(evn);
		cam.RemoveCommandBuffers(evn);
		cam.AddCommandBuffer(evn, cmd);
		for (int i = 0; i < commandBuffers.Length; i++)
		{
			cam.AddCommandBuffer(evn, commandBuffers[i]);
		}
	}

	// Token: 0x06004E9E RID: 20126 RVA: 0x003BF1A0 File Offset: 0x003BD3A0
	public static void SortCommandBuffers(this Camera cam, CameraEvent evn)
	{
		CommandBuffer[] commandBuffers = cam.GetCommandBuffers(evn);
		List<GClass1002.GStruct71> list = new List<GClass1002.GStruct71>();
		for (int i = 0; i < commandBuffers.Length; i++)
		{
			string name = commandBuffers[i].name;
			int num = name.IndexOf('+');
			num = ((num < 0) ? name.Length : num);
			string orderName = name.Substring(num);
			GClass1002.GStruct71 item = new GClass1002.GStruct71
			{
				orderName = orderName,
				id = i
			};
			list.Add(item);
		}
		List<GClass1002.GStruct71> list2 = list.OrderBy(new Func<GClass1002.GStruct71, string>(GClass1002.Class703.class703_0.method_0)).ToList<GClass1002.GStruct71>();
		cam.RemoveCommandBuffers(evn);
		for (int j = 0; j < list.Count; j++)
		{
			int id = list2[j].id;
			cam.AddCommandBuffer(evn, commandBuffers[id]);
		}
	}

	// Token: 0x06004E9F RID: 20127 RVA: 0x001AC515 File Offset: 0x001AA715
	public static void SetKeyword(this Material mat, string key, bool enable)
	{
		if (enable)
		{
			mat.EnableKeyword(key);
			return;
		}
		mat.DisableKeyword(key);
	}

	// Token: 0x020025F2 RID: 9714
	public struct GStruct71
	{
		// Token: 0x0400DEB1 RID: 57009
		public string orderName;

		// Token: 0x0400DEB2 RID: 57010
		public int id;
	}

	// Token: 0x020025F3 RID: 9715
	[CompilerGenerated]
	[Serializable]
	public class Class703
	{
		// Token: 0x06011859 RID: 71769 RVA: 0x00236503 File Offset: 0x00234703
		public string method_0(GClass1002.GStruct71 t)
		{
			return t.orderName;
		}

		// Token: 0x0400DEB3 RID: 57011
		public static readonly GClass1002.Class703 class703_0 = new GClass1002.Class703();

		// Token: 0x0400DEB4 RID: 57012
		public static Func<GClass1002.GStruct71, string> func_0;
	}
}
