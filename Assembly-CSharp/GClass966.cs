using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200087D RID: 2173
public class GClass966 : GClass965<StaticDeferredDecal, GClass963>
{
	// Token: 0x06004666 RID: 18022 RVA: 0x00389740 File Offset: 0x00387940
	public void Dispose()
	{
		if (GClass966.CancellationTokenSource_0 != null)
		{
			GClass966.CancellationTokenSource_0.Cancel();
		}
		if (this.Thread_0 != null)
		{
			this.Thread_0.Join();
		}
		this.Thread_0 = null;
		GClass966.CancellationTokenSource_0.Dispose();
		GClass966.CancellationTokenSource_0 = null;
		if (this.Gclass962_0 != null)
		{
			(this.Gclass962_0 as GClass963).Dispose();
		}
	}

	// Token: 0x06004667 RID: 18023 RVA: 0x001A6797 File Offset: 0x001A4997
	public GClass966()
	{
		GClass966.CancellationTokenSource_0 = new CancellationTokenSource();
		GClass966.CancellationToken_0 = GClass966.CancellationTokenSource_0.Token;
	}

	// Token: 0x06004668 RID: 18024 RVA: 0x001A67CE File Offset: 0x001A49CE
	public override GClass962<StaticDeferredDecal> CreateQuadrant(GClass962<StaticDeferredDecal> parent, Rect bounds)
	{
		return new GClass963(parent as GClass963, bounds);
	}

	// Token: 0x06004669 RID: 18025 RVA: 0x003897A0 File Offset: 0x003879A0
	public void Insert(StaticDeferredDecal decal, Mesh mesh)
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		GClass963.ComputeDecalMinMaxPoints(decal, ref zero, ref zero2, mesh);
		Bounds bounds = new Bounds((zero + zero2) * 0.5f, zero2 - zero);
		float x = bounds.min.x;
		float z = bounds.min.z;
		float x2 = bounds.size.x;
		float z2 = bounds.size.z;
		base.Insert(decal, new Rect(x, z, x2, z2));
	}

	// Token: 0x0600466A RID: 18026 RVA: 0x00389830 File Offset: 0x00387A30
	public Dictionary<Texture2D, GClass967> ConstructCommandBuffersAndTexturesTrees(Mesh mesh, GClass963.GDelegate34 preDrawCallback)
	{
		List<GClass963.GStruct65> item = (this.Gclass962_0 as GClass963).ConstructSubtreeCommandBuffers(mesh, preDrawCallback).Item2;
		Dictionary<Texture2D, List<GClass971>> dictionary = new Dictionary<Texture2D, List<GClass971>>();
		foreach (GClass963.GStruct65 gstruct in item)
		{
			if (!dictionary.ContainsKey(gstruct.Texture))
			{
				dictionary.Add(gstruct.Texture, new List<GClass971>());
			}
			dictionary[gstruct.Texture].Add(new GClass971
			{
				maxSize = gstruct.MaxSize,
				pos = gstruct.Position,
				uvStartEnd = gstruct.uvStartEnd
			});
		}
		Dictionary<Texture2D, GClass967> dictionary2 = new Dictionary<Texture2D, GClass967>();
		foreach (KeyValuePair<Texture2D, List<GClass971>> keyValuePair in dictionary)
		{
			GClass967 gclass = new GClass967();
			gclass.SizeLimit = base.SizeLimit;
			List<GClass971> value = keyValuePair.Value;
			gclass.Insert(ref value, keyValuePair.Key);
			dictionary2.Add(keyValuePair.Key, gclass);
		}
		return dictionary2;
	}

	// Token: 0x0600466B RID: 18027 RVA: 0x001A67DC File Offset: 0x001A49DC
	public CommandBuffer GetRootCommandBuffer()
	{
		if (this.Gclass962_0 != null)
		{
			return (this.Gclass962_0 as GClass963)._subtreeCommandBuffer;
		}
		return null;
	}

	// Token: 0x0600466C RID: 18028 RVA: 0x001A67F8 File Offset: 0x001A49F8
	public void GetCommandBuffers(GClass2380 frustum, ref List<CommandBuffer> commandBuffers, int maxDepth)
	{
		commandBuffers.Clear();
		if (this.Gclass962_0 != null)
		{
			(this.Gclass962_0 as GClass963).GetCommandBuffers(frustum, ref commandBuffers, maxDepth);
		}
	}

	// Token: 0x0600466D RID: 18029 RVA: 0x001A681C File Offset: 0x001A4A1C
	public void RecordCommandBuffer(GClass2380 frustum, CommandBuffer commandBuffer, int maxDepth, GClass963.GDelegate34 preDrawCallback, Mesh mesh)
	{
		commandBuffer.Clear();
		if (preDrawCallback != null)
		{
			preDrawCallback(commandBuffer);
		}
		if (this.Gclass962_0 != null)
		{
			(this.Gclass962_0 as GClass963).RecordCommandBuffer(frustum, commandBuffer, maxDepth, mesh);
		}
	}

	// Token: 0x0600466E RID: 18030 RVA: 0x00389974 File Offset: 0x00387B74
	public void SetThreadParams(GClass2380 frustum, int maxDepth)
	{
		if (Monitor.TryEnter(this.Object_0))
		{
			frustum.CopyTo(GClass966.Class605_0.frustum);
			GClass966.Class605_0.maxDepth = maxDepth;
			if (this.Thread_0 == null)
			{
				GClass966.Class604 @class = new GClass966.Class604();
				@class.tree = this;
				this.Thread_0 = new Thread(new ParameterizedThreadStart(GClass966.smethod_0));
				this.Thread_0.Start(@class);
			}
			Monitor.Exit(this.Object_0);
		}
	}

	// Token: 0x0600466F RID: 18031 RVA: 0x003899EC File Offset: 0x00387BEC
	public bool GetThreadResults(ref List<CommandBuffer> commandBuffers)
	{
		bool result = false;
		if (Monitor.TryEnter(this.Object_1))
		{
			result = true;
			commandBuffers.Clear();
			commandBuffers.AddRange(GClass966.Class605_0.threadResults);
			Monitor.Exit(this.Object_1);
		}
		return result;
	}

	// Token: 0x06004670 RID: 18032 RVA: 0x00389A30 File Offset: 0x00387C30
	public static void smethod_0(object p)
	{
		GClass2380 gclass = new GClass2380();
		int maxDepth = 0;
		GClass966 tree = (p as GClass966.Class604).tree;
		List<CommandBuffer> collection = new List<CommandBuffer>();
		while (!GClass966.CancellationToken_0.IsCancellationRequested)
		{
			if (!GClass966.ThreadSkipJob)
			{
				bool flag = false;
				if (Monitor.TryEnter(tree.Object_0))
				{
					GClass966.Class605_0.frustum.CopyTo(gclass);
					maxDepth = GClass966.Class605_0.maxDepth;
					flag = true;
					Monitor.Exit(tree.Object_0);
				}
				if (flag)
				{
					tree.GetCommandBuffers(gclass, ref collection, maxDepth);
					Monitor.Enter(tree.Object_1);
					GClass966.Class605_0.threadResults.Clear();
					GClass966.Class605_0.threadResults.AddRange(collection);
					Monitor.Exit(tree.Object_1);
				}
			}
			Thread.Sleep(GClass966.ThreadSleepTime);
		}
	}

	// Token: 0x04003AD9 RID: 15065
	[NonSerialized]
	public Thread Thread_0;

	// Token: 0x04003ADA RID: 15066
	[NonSerialized]
	public static CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04003ADB RID: 15067
	[NonSerialized]
	public static CancellationToken CancellationToken_0;

	// Token: 0x04003ADC RID: 15068
	public static int ThreadSleepTime = 100;

	// Token: 0x04003ADD RID: 15069
	public static bool ThreadSkipJob = false;

	// Token: 0x04003ADE RID: 15070
	[NonSerialized]
	public object Object_0 = new object();

	// Token: 0x04003ADF RID: 15071
	[NonSerialized]
	public object Object_1 = new object();

	// Token: 0x04003AE0 RID: 15072
	[NonSerialized]
	public static GClass966.Class605 Class605_0 = new GClass966.Class605();

	// Token: 0x02002545 RID: 9541
	public class Class604
	{
		// Token: 0x0400DBB9 RID: 56249
		public GClass966 tree;
	}

	// Token: 0x02002546 RID: 9542
	public class Class605
	{
		// Token: 0x0400DBBA RID: 56250
		public GClass2380 frustum = new GClass2380();

		// Token: 0x0400DBBB RID: 56251
		public int maxDepth;

		// Token: 0x0400DBBC RID: 56252
		public List<CommandBuffer> threadResults = new List<CommandBuffer>();
	}
}
