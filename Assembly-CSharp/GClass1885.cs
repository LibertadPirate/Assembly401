using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000FF6 RID: 4086
public class GClass1885 : IDisposable
{
	// Token: 0x170012D0 RID: 4816
	// (get) Token: 0x06007E8F RID: 32399 RVA: 0x001CC760 File Offset: 0x001CA960
	public List<GInterface175> DelaysModels { get; } = new List<GInterface175>(LocalBotSettingsProviderClass.Core.MAX_SIMPLE_BOTS_IN_DELAY);

	// Token: 0x170012D1 RID: 4817
	// (get) Token: 0x06007E90 RID: 32400 RVA: 0x001CC768 File Offset: 0x001CA968
	public int WaitCount
	{
		get
		{
			return this.DelaysModels.Sum(new Func<GInterface175, int>(GClass1885.Class1161.class1161_0.method_0));
		}
	}

	// Token: 0x06007E91 RID: 32401 RVA: 0x00470B28 File Offset: 0x0046ED28
	public GClass1885()
	{
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		Singleton<BotEventHandler>.Instance.OnStopBotSpawn += this.method_1;
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x06007E92 RID: 32402 RVA: 0x001CC794 File Offset: 0x001CA994
	public void Add(GInterface175 simpleBotSpawnSpawnDelayResult)
	{
		if (this.WaitCount >= this.DelaysModels.Capacity)
		{
			return;
		}
		if (simpleBotSpawnSpawnDelayResult.Data.SpawnStopped)
		{
			return;
		}
		this.DelaysModels.Add(simpleBotSpawnSpawnDelayResult);
	}

	// Token: 0x06007E93 RID: 32403 RVA: 0x001CC7C4 File Offset: 0x001CA9C4
	public void Remove(GInterface175 delayedBotsInfo, GClass1885.ERemoveDelayReason reason)
	{
		this.List_1.Add(delayedBotsInfo);
	}

	// Token: 0x06007E94 RID: 32404 RVA: 0x00470BA0 File Offset: 0x0046EDA0
	public Task method_0(CancellationToken token)
	{
		GClass1885.Struct292 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1885_0 = this;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1885.Struct292>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007E95 RID: 32405 RVA: 0x00470BEC File Offset: 0x0046EDEC
	public static bool smethod_0(GInterface175 delayModel)
	{
		bool flag = Singleton<AbstractGame>.Instance.GameTimer.PastTime.TotalMilliseconds > 0.0;
		bool flag2 = Time.time - delayModel.CreatedTime > 3f;
		bool flag3 = Time.time - delayModel.LastCheckTime > 1f;
		delayModel.LastCheckTime = Time.time;
		return flag2 && flag3 && flag;
	}

	// Token: 0x06007E96 RID: 32406 RVA: 0x00470C54 File Offset: 0x0046EE54
	public static bool smethod_1(GInterface175 delayModel, out GClass1885.ERemoveDelayReason reason)
	{
		if (delayModel.Count == 0 || delayModel.Data.Count == 0)
		{
			reason = GClass1885.ERemoveDelayReason.NoOneToSpawn;
			return true;
		}
		if (!delayModel.CanBeRemoved)
		{
			reason = GClass1885.ERemoveDelayReason.CantBeRemoved;
			return false;
		}
		reason = GClass1885.ERemoveDelayReason.Timeout;
		return Time.time - delayModel.CreatedTime > (float)LocalBotSettingsProviderClass.Core.SIMPLE_BOTS_IN_DELAY_PERIOD;
	}

	// Token: 0x06007E97 RID: 32407 RVA: 0x001CC7D2 File Offset: 0x001CA9D2
	public void method_1()
	{
		this.List_1.AddRange(this.DelaysModels);
	}

	// Token: 0x06007E98 RID: 32408 RVA: 0x00470CA4 File Offset: 0x0046EEA4
	public void method_2()
	{
		if (this.List_1.Count <= 0)
		{
			return;
		}
		foreach (GInterface175 item in this.List_1)
		{
			this.DelaysModels.Remove(item);
		}
		this.List_1.Clear();
	}

	// Token: 0x06007E99 RID: 32409 RVA: 0x001CC7E5 File Offset: 0x001CA9E5
	public void Dispose()
	{
		this.CancellationTokenSource_0.Cancel();
	}

	// Token: 0x04006B35 RID: 27445
	[NonSerialized]
	public List<GInterface175> List_0 = new List<GInterface175>();

	// Token: 0x04006B36 RID: 27446
	[NonSerialized]
	public List<GInterface175> List_1 = new List<GInterface175>();

	// Token: 0x04006B37 RID: 27447
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04006B38 RID: 27448
	[CompilerGenerated]
	[NonSerialized]
	public List<GInterface175> List_2;

	// Token: 0x0200293C RID: 10556
	public enum ERemoveDelayReason
	{
		// Token: 0x0400EC65 RID: 60517
		NoOneToSpawn,
		// Token: 0x0400EC66 RID: 60518
		CantBeRemoved,
		// Token: 0x0400EC67 RID: 60519
		Timeout
	}

	// Token: 0x0200293D RID: 10557
	[CompilerGenerated]
	[Serializable]
	public class Class1161
	{
		// Token: 0x06012252 RID: 74322 RVA: 0x0023D59D File Offset: 0x0023B79D
		public int method_0(GInterface175 delayedParams)
		{
			return delayedParams.Count;
		}

		// Token: 0x0400EC68 RID: 60520
		public static readonly GClass1885.Class1161 class1161_0 = new GClass1885.Class1161();

		// Token: 0x0400EC69 RID: 60521
		public static Func<GInterface175, int> func_0;
	}
}
