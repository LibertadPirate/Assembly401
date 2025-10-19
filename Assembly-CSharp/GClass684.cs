using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x0200058A RID: 1418
public class GClass684
{
	// Token: 0x170007DE RID: 2014
	// (get) Token: 0x06002E14 RID: 11796 RVA: 0x001956B0 File Offset: 0x001938B0
	public int LoadsProcess
	{
		get
		{
			return this.Int_3;
		}
	}

	// Token: 0x170007DF RID: 2015
	// (get) Token: 0x06002E15 RID: 11797 RVA: 0x001956B8 File Offset: 0x001938B8
	public int TotalBackups
	{
		get
		{
			return this.Int_4;
		}
	}

	// Token: 0x170007E0 RID: 2016
	// (get) Token: 0x06002E16 RID: 11798 RVA: 0x001956C0 File Offset: 0x001938C0
	public List<float> PeriodsForBackups
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x0032C720 File Offset: 0x0032A920
	public GClass684(GClass680 profileCreator, GClass680.GDelegate9 profileLoader, Action<List<Profile>> callback)
	{
		this.Gclass624_0.Add(WildSpawnType.assault, BotDifficulty.easy, 8);
		this.Gclass624_0.Add(WildSpawnType.assault, BotDifficulty.normal, 8);
		this.Gclass624_0.Add(WildSpawnType.assault, BotDifficulty.hard, 8);
		this.Gclass624_0.Add(WildSpawnType.marksman, BotDifficulty.easy, 8);
		this.Gclass624_0.Add(WildSpawnType.marksman, BotDifficulty.normal, 8);
		this.Gclass624_0.Add(WildSpawnType.marksman, BotDifficulty.hard, 8);
		this.Gclass680_0 = profileCreator;
		this.Gdelegate9_0 = profileLoader;
		this.Action_0 = callback;
		this.IBotTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(5.0), true);
		this.IBotTimer.OnTimer += this.Update;
		this.IBotTimer_1 = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(5.0), true);
		this.IBotTimer_1.OnTimer += this.method_0;
		this.Float_2 = Time.time + 60f;
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x0032C84C File Offset: 0x0032AA4C
	public void method_0()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Float_4 > Time.time)
		{
			return;
		}
		GClass624<WildSpawnType, BotDifficulty, GClass679> gclass = this.Gclass680_0.CurCacheddProfilesCount();
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder("Cache results");
		stringBuilder.AppendLine();
		bool flag = GClass398.Instance.IsTraceEnable();
		foreach (GClass623<WildSpawnType, BotDifficulty, int> gclass2 in this.Gclass624_0.GetAllVals())
		{
			GClass679 gclass3;
			if (gclass.TryGet(gclass2.PrimaryKey, gclass2.SecondaryKey, out gclass3))
			{
				int num2 = gclass2.Value - gclass3.Val;
				if (num2 - 3 > 0)
				{
					num += num2;
					WaveInfoClass item = new WaveInfoClass(num2, gclass2.PrimaryKey, gclass2.SecondaryKey);
					if (flag)
					{
						stringBuilder.AppendLine(string.Format("Add to cache:{0}  {1}  {2}", num2, gclass2.PrimaryKey.ToString(), gclass2.SecondaryKey.ToString()));
					}
					this.List_1.Add(item);
				}
				else if (flag)
				{
					stringBuilder.AppendLine(string.Format("All fine to cache:{0}  {1}  {2}", num2, gclass2.PrimaryKey.ToString(), gclass2.SecondaryKey.ToString()));
				}
			}
			else
			{
				WaveInfoClass item2 = new WaveInfoClass(gclass2.Value, gclass2.PrimaryKey, gclass2.SecondaryKey);
				this.List_1.Add(item2);
				if (flag)
				{
					stringBuilder.AppendLine(string.Format("Add to cache:{0}  {1}  {2}", gclass2.Value, gclass2.PrimaryKey.ToString(), gclass2.SecondaryKey.ToString()));
				}
			}
		}
		if (flag)
		{
			string.Format("deltaTotal:{0} {1}", num, stringBuilder.ToString());
		}
		if (num > 0)
		{
			this.Bool_0 = false;
		}
		this.Float_4 = Time.time + 30f;
		this.List_1 = GClass378.OptimizeBotWavesSimple(this.List_1);
		int num3 = this.List_1.Sum(new Func<WaveInfoClass, int>(GClass684.Class353.class353_0.method_0));
		if (num3 > 100)
		{
			int num4 = 100 / num3;
			foreach (WaveInfoClass waveInfoClass in this.List_1)
			{
				waveInfoClass.Limit = Mathf.Clamp(waveInfoClass.Limit * num4, 1, 100);
			}
			this.List_1.Sum(new Func<WaveInfoClass, int>(GClass684.Class353.class353_0.method_1));
		}
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x0032CB4C File Offset: 0x0032AD4C
	public void AddProfileForBackup(BotCreationDataClass data)
	{
		WaveInfoClass[] collection = data.PrepareToLoadBackend(1);
		this.List_1.AddRange(collection);
		this.List_1 = GClass378.OptimizeBotWavesSimple(this.List_1);
		if (this.List_1.Sum(new Func<WaveInfoClass, int>(GClass684.Class353.class353_0.method_2)) > 10)
		{
			this.method_1().HandleExceptions();
		}
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x0032CBB8 File Offset: 0x0032ADB8
	public void Update()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 2f;
			if (this.List_1.Count > 0 && Time.time - this.Float_2 > 50f)
			{
				this.method_1().HandleExceptions();
			}
		}
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x0032CC10 File Offset: 0x0032AE10
	public Task method_1()
	{
		GClass684.Struct65 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass684_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass684.Struct65>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x001956C8 File Offset: 0x001938C8
	public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
	{
		if (this.Gclass624_0.ContainsKey(role, difficulty))
		{
			return;
		}
		this.Gclass624_0.Add(role, difficulty, count);
	}

	// Token: 0x0400249F RID: 9375
	[NonSerialized]
	public const int Int_0 = 3;

	// Token: 0x040024A0 RID: 9376
	[NonSerialized]
	public const int Int_1 = 8;

	// Token: 0x040024A1 RID: 9377
	[NonSerialized]
	public const int Int_2 = 10;

	// Token: 0x040024A2 RID: 9378
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x040024A3 RID: 9379
	[NonSerialized]
	public const float Float_1 = 50f;

	// Token: 0x040024A4 RID: 9380
	[NonSerialized]
	public int Int_3;

	// Token: 0x040024A5 RID: 9381
	[NonSerialized]
	public int Int_4;

	// Token: 0x040024A6 RID: 9382
	[NonSerialized]
	public List<float> List_0 = new List<float>();

	// Token: 0x040024A7 RID: 9383
	[NonSerialized]
	public float Float_2;

	// Token: 0x040024A8 RID: 9384
	[NonSerialized]
	public float Float_3;

	// Token: 0x040024A9 RID: 9385
	[NonSerialized]
	public GClass680.GDelegate9 Gdelegate9_0;

	// Token: 0x040024AA RID: 9386
	[NonSerialized]
	public GClass680 Gclass680_0;

	// Token: 0x040024AB RID: 9387
	[NonSerialized]
	public Action<List<Profile>> Action_0;

	// Token: 0x040024AC RID: 9388
	[NonSerialized]
	public List<WaveInfoClass> List_1 = new List<WaveInfoClass>();

	// Token: 0x040024AD RID: 9389
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer;

	// Token: 0x040024AE RID: 9390
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer_1;

	// Token: 0x040024AF RID: 9391
	[NonSerialized]
	public GClass624<WildSpawnType, BotDifficulty, int> Gclass624_0 = new GClass624<WildSpawnType, BotDifficulty, int>();

	// Token: 0x040024B0 RID: 9392
	[NonSerialized]
	public float Float_4;

	// Token: 0x040024B1 RID: 9393
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x02002367 RID: 9063
	[CompilerGenerated]
	[Serializable]
	public class Class353
	{
		// Token: 0x060110AD RID: 69805 RVA: 0x00231687 File Offset: 0x0022F887
		public int method_0(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x060110AE RID: 69806 RVA: 0x0023168F File Offset: 0x0022F88F
		public int method_1(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x060110AF RID: 69807 RVA: 0x00231697 File Offset: 0x0022F897
		public int method_2(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x060110B0 RID: 69808 RVA: 0x0023169F File Offset: 0x0022F89F
		public int method_3(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x0400D427 RID: 54311
		public static readonly GClass684.Class353 class353_0 = new GClass684.Class353();

		// Token: 0x0400D428 RID: 54312
		public static Func<WaveInfoClass, int> func_0;

		// Token: 0x0400D429 RID: 54313
		public static Func<WaveInfoClass, int> func_1;

		// Token: 0x0400D42A RID: 54314
		public static Func<WaveInfoClass, int> func_2;

		// Token: 0x0400D42B RID: 54315
		public static Func<WaveInfoClass, int> func_3;
	}
}
