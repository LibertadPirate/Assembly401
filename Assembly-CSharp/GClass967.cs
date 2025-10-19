using System;
using System.Collections.Generic;
using System.Threading;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000880 RID: 2176
public class GClass967 : GClass965<GClass971, GClass964>
{
	// Token: 0x17000AB1 RID: 2737
	// (get) Token: 0x060046AF RID: 18095 RVA: 0x001A6AF2 File Offset: 0x001A4CF2
	public Texture2D Texture
	{
		get
		{
			return this.Texture2D_0;
		}
	}

	// Token: 0x060046B0 RID: 18096 RVA: 0x0038B7B4 File Offset: 0x003899B4
	public void Dispose()
	{
		Monitor.Enter(GClass967.Object_0);
		GClass967.HashSet_0.Remove(this);
		Monitor.Exit(GClass967.Object_0);
		if (GClass967.HashSet_0.Count == 0)
		{
			if (GClass967.CancellationTokenSource_0 != null)
			{
				GClass967.CancellationTokenSource_0.Cancel();
			}
			if (GClass967.Thread_0 != null)
			{
				GClass967.Thread_0.Join();
			}
			GClass967.Thread_0 = null;
			GClass967.CancellationTokenSource_0.Dispose();
			GClass967.CancellationTokenSource_0 = null;
		}
		if (this.Gclass962_0 != null)
		{
			(this.Gclass962_0 as GClass964).Dispose();
		}
	}

	// Token: 0x060046B1 RID: 18097 RVA: 0x0038B840 File Offset: 0x00389A40
	public GClass967()
	{
		GClass967.CancellationTokenSource_0 = new CancellationTokenSource();
		GClass967.CancellationToken_0 = GClass967.CancellationTokenSource_0.Token;
		Monitor.Enter(GClass967.Object_0);
		GClass967.HashSet_0.Add(this);
		Monitor.Exit(GClass967.Object_0);
	}

	// Token: 0x060046B2 RID: 18098 RVA: 0x001A6AFA File Offset: 0x001A4CFA
	public override GClass962<GClass971> CreateQuadrant(GClass962<GClass971> parent, Rect bounds)
	{
		return new GClass964(parent as GClass964, bounds);
	}

	// Token: 0x060046B3 RID: 18099 RVA: 0x0038B8A4 File Offset: 0x00389AA4
	public void SetThreadParams(Camera camera, GClass2380 frustum, float maxScreenHScale, float maxScreenVScale)
	{
		if (Monitor.TryEnter(this.Object_1))
		{
			frustum.CopyTo(GClass967.Class609_0.frustum);
			GClass967.Class609_0.maxScreenHScale = maxScreenHScale;
			GClass967.Class609_0.maxScreenVScale = maxScreenVScale;
			GClass967.Class609_0.cameraInstanceID = camera.GetInstanceID();
			GClass967.Class609_0.frameIndex = Time.frameCount;
			if (GClass967.Thread_0 == null)
			{
				GClass967.Class608 @class = new GClass967.Class608();
				@class.tree = this;
				GClass967.Thread_0 = new Thread(new ParameterizedThreadStart(GClass967.smethod_0));
				GClass967.Thread_0.Start(@class);
			}
			Monitor.Exit(this.Object_1);
		}
	}

	// Token: 0x060046B4 RID: 18100 RVA: 0x0038B948 File Offset: 0x00389B48
	public void UpdateTextureRequestedMipMapLevel()
	{
		int num = 0;
		if (Singleton<SharedGameSettingsClass>.Instantiated)
		{
			num = GraphicsSettingsClass.TextureQualityToMipBias(Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.TextureQuality);
		}
		int num2 = this.Int_0 - 1;
		int frameCount = Time.frameCount;
		foreach (KeyValuePair<int, GClass967.Class607> keyValuePair in this.Dictionary_0)
		{
			if (frameCount - keyValuePair.Value.updatedDuringFrame <= GClass967.DropResultsAfterFramesCount)
			{
				int num3 = Math.Min(keyValuePair.Value.requestedMipMapLevel, this.Int_0 - 1);
				num3 = Math.Min(num3 + GClass967.MipOffset + num, this.Int_0 - 1);
				num3 = Math.Max(num3, -1);
				num2 = Math.Min(num2, num3);
			}
		}
		this.Texture2D_0.requestedMipmapLevel = num2;
	}

	// Token: 0x060046B5 RID: 18101 RVA: 0x0038BA38 File Offset: 0x00389C38
	public void Insert(ref List<GClass971> infosList, Texture2D texture)
	{
		Rect bounds = default(Rect);
		bool flag = false;
		foreach (GClass971 gclass in infosList)
		{
			Rect rect = default(Rect);
			rect.center = new Vector2(gclass.pos.x, gclass.pos.z);
			rect.size = new Vector2(gclass.maxSize, gclass.maxSize);
			if (flag)
			{
				bounds.min = Vector2.Min(rect.min, bounds.min);
				bounds.max = Vector2.Max(rect.max, bounds.max);
			}
			else
			{
				bounds = rect;
			}
		}
		base.Bounds = bounds;
		foreach (GClass971 gclass2 in infosList)
		{
			base.Insert(gclass2, new Rect
			{
				center = new Vector2(gclass2.pos.x, gclass2.pos.z),
				size = new Vector2(gclass2.maxSize, gclass2.maxSize)
			});
		}
		this.Texture2D_0 = texture;
		this.Int_0 = this.Texture2D_0.mipmapCount;
		this.Int_1 = this.Texture2D_0.width;
		this.Int_2 = this.Texture2D_0.height;
		this.String_0 = this.Texture2D_0.name;
		(this.Gclass962_0 as GClass964).ComputeBounds();
	}

	// Token: 0x060046B6 RID: 18102 RVA: 0x0038BBFC File Offset: 0x00389DFC
	public ValueTuple<float, float, float> method_2(GClass2380 frustum)
	{
		float item = 0f;
		float item2 = 0f;
		float item3 = 0f;
		if (this.Gclass962_0 != null)
		{
			ValueTuple<float, float, float> maxMipFactor = (this.Gclass962_0 as GClass964).GetMaxMipFactor(frustum);
			item = maxMipFactor.Item1;
			item2 = maxMipFactor.Item2;
			item3 = maxMipFactor.Item3;
		}
		return new ValueTuple<float, float, float>(item, item2, item3);
	}

	// Token: 0x060046B7 RID: 18103 RVA: 0x0038BC50 File Offset: 0x00389E50
	public static void smethod_0(object p)
	{
		GClass2380 gclass = new GClass2380();
		float num = 0f;
		float num2 = 0f;
		int updatedDuringFrame = 0;
		GClass967 tree = (p as GClass967.Class608).tree;
		int key = 0;
		while (!GClass967.CancellationToken_0.IsCancellationRequested)
		{
			if (!GClass967.ThreadSkipJob)
			{
				bool flag = false;
				if (Monitor.TryEnter(tree.Object_1))
				{
					GClass967.Class609_0.frustum.CopyTo(gclass);
					num = GClass967.Class609_0.maxScreenHScale;
					num2 = GClass967.Class609_0.maxScreenVScale;
					key = GClass967.Class609_0.cameraInstanceID;
					updatedDuringFrame = GClass967.Class609_0.frameIndex;
					flag = true;
					Monitor.Exit(tree.Object_1);
				}
				if (flag)
				{
					Monitor.Enter(GClass967.Object_0);
					float nearHeight = gclass.GetNearHeight();
					int count = GClass967.HashSet_0.Count;
					if (count > 0)
					{
						int millisecondsTimeout = Math.Max(GClass967.ThreadSleepTime / count, GClass967.ThreadMinSleepTime);
						using (HashSet<GClass967>.Enumerator enumerator = GClass967.HashSet_0.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								GClass967 gclass2 = enumerator.Current;
								if (!gclass2.Dictionary_0.ContainsKey(key))
								{
									gclass2.Dictionary_0.Add(key, new GClass967.Class607());
								}
								ValueTuple<float, float, float> valueTuple = gclass2.method_2(gclass);
								float item = valueTuple.Item1;
								float item2 = valueTuple.Item2;
								float item3 = valueTuple.Item3;
								if (item != 0f)
								{
									if (item2 != 0f)
									{
										float num3 = item * num / nearHeight;
										float num4 = item2 * num2 / nearHeight;
										gclass2.Dictionary_0[key].pixelsHBuf = num3;
										gclass2.Dictionary_0[key].pixelsVBuf = num4;
										gclass2.Dictionary_0[key].closestDist = item3;
										int val = 0;
										int num5 = 1;
										while (num5 < gclass2.Int_0 && (float)(gclass2.Int_1 >> num5) >= num3)
										{
											val = num5;
											num5++;
										}
										int val2 = 0;
										int num6 = 1;
										while (num6 < gclass2.Int_0 && (float)(gclass2.Int_2 >> num6) >= num4)
										{
											val2 = num6;
											num6++;
										}
										int requestedMipMapLevel = Math.Min(val, val2);
										gclass2.Dictionary_0[key].requestedMipMapLevel = requestedMipMapLevel;
										gclass2.Dictionary_0[key].updatedDuringFrame = updatedDuringFrame;
										Thread.Sleep(millisecondsTimeout);
										continue;
									}
								}
								gclass2.Dictionary_0[key].requestedMipMapLevel = 100;
							}
							goto IL_284;
						}
						goto IL_27A;
					}
					goto IL_27A;
					IL_284:
					Monitor.Exit(GClass967.Object_0);
					continue;
					IL_27A:
					Thread.Sleep(GClass967.ThreadSleepTime);
					goto IL_284;
				}
			}
			else
			{
				Thread.Sleep(GClass967.ThreadSleepTime);
			}
		}
	}

	// Token: 0x04003B18 RID: 15128
	[NonSerialized]
	public static Thread Thread_0;

	// Token: 0x04003B19 RID: 15129
	[NonSerialized]
	public static CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04003B1A RID: 15130
	[NonSerialized]
	public static CancellationToken CancellationToken_0;

	// Token: 0x04003B1B RID: 15131
	public static int ThreadSleepTime = 100;

	// Token: 0x04003B1C RID: 15132
	public static int ThreadMinSleepTime = 10;

	// Token: 0x04003B1D RID: 15133
	public static bool ThreadSkipJob = false;

	// Token: 0x04003B1E RID: 15134
	public static int MipOffset = -1;

	// Token: 0x04003B1F RID: 15135
	public static int DropResultsAfterFramesCount = 240;

	// Token: 0x04003B20 RID: 15136
	[NonSerialized]
	public static HashSet<GClass967> HashSet_0 = new HashSet<GClass967>();

	// Token: 0x04003B21 RID: 15137
	[NonSerialized]
	public static object Object_0 = new object();

	// Token: 0x04003B22 RID: 15138
	[NonSerialized]
	public Texture2D Texture2D_0;

	// Token: 0x04003B23 RID: 15139
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003B24 RID: 15140
	[NonSerialized]
	public int Int_1;

	// Token: 0x04003B25 RID: 15141
	[NonSerialized]
	public int Int_2;

	// Token: 0x04003B26 RID: 15142
	[NonSerialized]
	public string String_0;

	// Token: 0x04003B27 RID: 15143
	[NonSerialized]
	public Dictionary<int, GClass967.Class607> Dictionary_0 = new Dictionary<int, GClass967.Class607>();

	// Token: 0x04003B28 RID: 15144
	[NonSerialized]
	public object Object_1 = new object();

	// Token: 0x04003B29 RID: 15145
	[NonSerialized]
	public static GClass967.Class609 Class609_0 = new GClass967.Class609();

	// Token: 0x02002549 RID: 9545
	public class Class607
	{
		// Token: 0x0400DBC6 RID: 56262
		public int updatedDuringFrame;

		// Token: 0x0400DBC7 RID: 56263
		public int requestedMipMapLevel = 100;

		// Token: 0x0400DBC8 RID: 56264
		public float pixelsHBuf;

		// Token: 0x0400DBC9 RID: 56265
		public float pixelsVBuf;

		// Token: 0x0400DBCA RID: 56266
		public float closestDist;
	}

	// Token: 0x0200254A RID: 9546
	public class Class608
	{
		// Token: 0x0400DBCB RID: 56267
		public GClass967 tree;
	}

	// Token: 0x0200254B RID: 9547
	public class Class609
	{
		// Token: 0x0400DBCC RID: 56268
		public GClass2380 frustum = new GClass2380();

		// Token: 0x0400DBCD RID: 56269
		public float maxScreenHScale;

		// Token: 0x0400DBCE RID: 56270
		public float maxScreenVScale;

		// Token: 0x0400DBCF RID: 56271
		public int cameraInstanceID;

		// Token: 0x0400DBD0 RID: 56272
		public int frameIndex;
	}
}
