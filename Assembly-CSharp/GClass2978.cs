using System;

// Token: 0x020017AB RID: 6059
public class GClass2978
{
	// Token: 0x0600BF76 RID: 49014 RVA: 0x001F6EAB File Offset: 0x001F50AB
	public static void Initialization()
	{
		GClass2978.Gclass2979_0 = new GClass2979();
		GClass2978.Gclass2979_1 = new GClass2979();
		GClass2978.Gclass2979_2 = new GClass2979();
		GClass2978.Gclass2979_3 = new GClass2979();
		GClass2978.Gclass2979_4 = new GClass2979();
		GClass2978.Gclass2979_5 = new GClass2979();
	}

	// Token: 0x0600BF77 RID: 49015 RVA: 0x001F6EE9 File Offset: 0x001F50E9
	public static void OnSnapshot()
	{
		GClass2978.Gclass2979_0.OnTick();
	}

	// Token: 0x0600BF78 RID: 49016 RVA: 0x001F6EF5 File Offset: 0x001F50F5
	public static void OnCommands()
	{
		GClass2978.Gclass2979_1.OnTick();
	}

	// Token: 0x0600BF79 RID: 49017 RVA: 0x001F6F01 File Offset: 0x001F5101
	public static void OnPlayer()
	{
		GClass2978.Gclass2979_2.OnTick();
	}

	// Token: 0x0600BF7A RID: 49018 RVA: 0x001F6F0D File Offset: 0x001F510D
	public static void OnWorld()
	{
		GClass2978.Gclass2979_3.OnTick();
	}

	// Token: 0x0600BF7B RID: 49019 RVA: 0x001F6F19 File Offset: 0x001F5119
	public static void OnUpdate()
	{
		GClass2978.Gclass2979_4.OnTick();
	}

	// Token: 0x0600BF7C RID: 49020 RVA: 0x001F6F25 File Offset: 0x001F5125
	public static void OnLateUpdate()
	{
		GClass2978.Gclass2979_5.OnTick();
	}

	// Token: 0x0600BF7D RID: 49021 RVA: 0x0053A064 File Offset: 0x00538264
	public static void OnLateUpdateFinished(DateTime time)
	{
		GClass2978.Double_0 = Math.Max(GClass2978.Double_0, (DateTime.Now - time).TotalMilliseconds);
	}

	// Token: 0x0600BF7E RID: 49022 RVA: 0x0053A094 File Offset: 0x00538294
	public static void Update()
	{
		if (DateTime.Now - GClass2978.DateTime_0 > TimeSpan.FromSeconds(30.0))
		{
			GClass2978.Gclass726_0.LogInfo(string.Format("rpi:{0:0.00}|rwi:{1:0.00}|rsi:{2:0.00}|rci:{3:0.00}|ui:{4:0.00}|lui:{5:0.00}|lud:{6}", new object[]
			{
				GClass2978.Gclass2979_2.Max(),
				GClass2978.Gclass2979_3.Max(),
				GClass2978.Gclass2979_0.Max(),
				GClass2978.Gclass2979_1.Max(),
				GClass2978.Gclass2979_4.Max(),
				GClass2978.Gclass2979_5.Max(),
				GClass2978.Double_0
			}), Array.Empty<object>());
			GClass2978.DateTime_0 = DateTime.Now;
			GClass2978.Gclass2979_0.Clear();
			GClass2978.Gclass2979_1.Clear();
			GClass2978.Gclass2979_2.Clear();
			GClass2978.Gclass2979_3.Clear();
			GClass2978.Gclass2979_4.Clear();
			GClass2978.Gclass2979_5.Clear();
			GClass2978.Double_0 = 0.0;
		}
	}

	// Token: 0x04009850 RID: 38992
	[NonSerialized]
	public static GClass726 Gclass726_0 = new GClass726();

	// Token: 0x04009851 RID: 38993
	[NonSerialized]
	public static GClass2979 Gclass2979_0;

	// Token: 0x04009852 RID: 38994
	[NonSerialized]
	public static GClass2979 Gclass2979_1;

	// Token: 0x04009853 RID: 38995
	[NonSerialized]
	public static GClass2979 Gclass2979_2;

	// Token: 0x04009854 RID: 38996
	[NonSerialized]
	public static GClass2979 Gclass2979_3;

	// Token: 0x04009855 RID: 38997
	[NonSerialized]
	public static GClass2979 Gclass2979_4;

	// Token: 0x04009856 RID: 38998
	[NonSerialized]
	public static GClass2979 Gclass2979_5;

	// Token: 0x04009857 RID: 38999
	[NonSerialized]
	public static double Double_0;

	// Token: 0x04009858 RID: 39000
	[NonSerialized]
	public static DateTime DateTime_0;
}
