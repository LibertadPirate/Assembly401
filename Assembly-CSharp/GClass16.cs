using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x020000DB RID: 219
public class GClass16 : IDisposable
{
	// Token: 0x060005CB RID: 1483 RVA: 0x0027EC2C File Offset: 0x0027CE2C
	public GClass16(string workingDirectory, IReadOnlyList<GStruct2> addRecorders, IReadOnlyList<GStruct2> subtractRecorders, float triggerTime, int framesPerFile, bool paused, params ProfilerArea[] profilerAreas)
	{
		this.String_0 = workingDirectory;
		this.Float_0 = triggerTime;
		this.Recorder_0 = Recorder.Get("EmbeddedProfiler.Update");
		this.Class97_0 = GClass16.smethod_0(addRecorders);
		this.Class97_1 = GClass16.smethod_0(subtractRecorders);
		if (!Directory.Exists(this.String_0))
		{
			Directory.CreateDirectory(this.String_0);
		}
		this.String_1 = Path.GetFileName(this.String_0);
		this.WaitCallback_0 = new WaitCallback(this.method_3);
		GClass13.Instance.OnUpdate += this.method_1;
		GClass13.Instance.BeforeNewFileCreated += this.method_2;
		GClass13.Instance.StartProfiling(new Func<int, string>(this.method_0), framesPerFile, 1, paused, profilerAreas);
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x0027ECFC File Offset: 0x0027CEFC
	public void Dispose()
	{
		GClass13.Instance.OnUpdate -= this.method_1;
		GClass13.Instance.BeforeNewFileCreated -= this.method_2;
		GClass13.Instance.StopProfiling();
		GClass13.Instance.PruneAllFiles();
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x0027ED4C File Offset: 0x0027CF4C
	public static GClass16.Class97[] smethod_0(IReadOnlyList<GStruct2> configs)
	{
		GClass16.Class97[] array = new GClass16.Class97[configs.Count];
		for (int i = 0; i < configs.Count; i++)
		{
			GStruct2 gstruct = configs[i];
			Recorder recorder = Recorder.Get(gstruct.SamplerName);
			array[i] = new GClass16.Class97(recorder, gstruct.DivideBySamplesCount);
		}
		return array;
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x0017954F File Offset: 0x0017774F
	public string method_0(int fileNumber)
	{
		this.String_2 = string.Format("{0}/{1}__{2}", this.String_0, this.String_1, this.Int_0);
		return this.String_2;
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x0027ED9C File Offset: 0x0027CF9C
	public static long smethod_1(GClass16.Class97[] recorders)
	{
		long num = 0L;
		foreach (GClass16.Class97 @class in recorders)
		{
			num += @class.method_0();
		}
		return num;
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x0027EDD4 File Offset: 0x0027CFD4
	public void method_1()
	{
		float num = (float)GClass16.smethod_1(this.Class97_0);
		long num2 = GClass16.smethod_1(this.Class97_1);
		float num3 = (float)((long)num - num2 - this.Recorder_0.elapsedNanoseconds) / 1000000f;
		if (num3 < this.Float_0)
		{
			return;
		}
		if (num3 > this.Struct5_0.time)
		{
			this.Struct5_0.time = num3;
			this.Struct5_0.profilerFrame = GClass13.Instance.CurrentFrameCounter;
			this.Struct5_0.gameFrame = Time.frameCount;
		}
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x0027EE58 File Offset: 0x0027D058
	public void method_2()
	{
		if (this.Struct5_0.time <= 0f)
		{
			return;
		}
		GClass13.Instance.KeepCurrentFile();
		this.Struct5_0.path = this.String_2;
		ThreadPool.QueueUserWorkItem(this.WaitCallback_0, this.Struct5_0);
		this.Int_0++;
		this.Struct5_0 = default(GClass16.Struct5);
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x0017957E File Offset: 0x0017777E
	public void Pause()
	{
		GClass13.Instance.Paused = true;
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x0017958B File Offset: 0x0017778B
	public void Resume()
	{
		GClass13.Instance.Paused = false;
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x0027EEC4 File Offset: 0x0027D0C4
	public void method_3(object state)
	{
		GClass16.Struct5 @struct = (GClass16.Struct5)state;
		string text = @struct.path + ".raw";
		if (File.Exists(text))
		{
			File.Move(text, string.Format("{0}/{1}__gf{2}__pf{3}__{4:###.##}ms{5}", new object[]
			{
				Path.GetDirectoryName(text),
				Path.GetFileNameWithoutExtension(text),
				@struct.gameFrame,
				@struct.profilerFrame,
				@struct.time,
				Path.GetExtension(text)
			}));
		}
	}

	// Token: 0x040005A3 RID: 1443
	[NonSerialized]
	public GClass16.Class97[] Class97_0;

	// Token: 0x040005A4 RID: 1444
	[NonSerialized]
	public GClass16.Class97[] Class97_1;

	// Token: 0x040005A5 RID: 1445
	[NonSerialized]
	public Recorder Recorder_0;

	// Token: 0x040005A6 RID: 1446
	[NonSerialized]
	public float Float_0;

	// Token: 0x040005A7 RID: 1447
	[NonSerialized]
	public string String_0;

	// Token: 0x040005A8 RID: 1448
	[NonSerialized]
	public string String_1;

	// Token: 0x040005A9 RID: 1449
	[NonSerialized]
	public WaitCallback WaitCallback_0;

	// Token: 0x040005AA RID: 1450
	[NonSerialized]
	public int Int_0;

	// Token: 0x040005AB RID: 1451
	[NonSerialized]
	public GClass16.Struct5 Struct5_0;

	// Token: 0x040005AC RID: 1452
	[NonSerialized]
	public string String_2;

	// Token: 0x0200220A RID: 8714
	public struct Struct5
	{
		// Token: 0x0400CFD5 RID: 53205
		public string path;

		// Token: 0x0400CFD6 RID: 53206
		public float time;

		// Token: 0x0400CFD7 RID: 53207
		public int profilerFrame;

		// Token: 0x0400CFD8 RID: 53208
		public int gameFrame;
	}

	// Token: 0x0200220B RID: 8715
	public class Class97
	{
		// Token: 0x06010D4D RID: 68941 RVA: 0x0022EEF4 File Offset: 0x0022D0F4
		public Class97(Recorder recorder, bool divideBySamplesCount = false)
		{
			this.Recorder_0 = recorder;
			this.Bool_0 = divideBySamplesCount;
		}

		// Token: 0x06010D4E RID: 68942 RVA: 0x006444EC File Offset: 0x006426EC
		public long method_0()
		{
			long num = this.Recorder_0.elapsedNanoseconds;
			if (this.Bool_0 && this.Recorder_0.sampleBlockCount > 0)
			{
				num /= (long)this.Recorder_0.sampleBlockCount;
			}
			return num;
		}

		// Token: 0x0400CFD9 RID: 53209
		[NonSerialized]
		public Recorder Recorder_0;

		// Token: 0x0400CFDA RID: 53210
		[NonSerialized]
		public bool Bool_0;
	}
}
