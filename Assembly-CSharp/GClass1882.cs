using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000FF5 RID: 4085
public abstract class GClass1882<T> : GInterface175 where T : GClass1882<T>
{
	// Token: 0x170012CB RID: 4811
	// (get) Token: 0x06007E86 RID: 32390 RVA: 0x001CC6FB File Offset: 0x001CA8FB
	public int Count { get; }

	// Token: 0x170012CC RID: 4812
	// (get) Token: 0x06007E87 RID: 32391 RVA: 0x001CC703 File Offset: 0x001CA903
	public BotCreationDataClass Data { get; }

	// Token: 0x170012CD RID: 4813
	// (get) Token: 0x06007E88 RID: 32392 RVA: 0x001CC70B File Offset: 0x001CA90B
	public bool CanBeRemoved { get; }

	// Token: 0x170012CE RID: 4814
	// (get) Token: 0x06007E89 RID: 32393 RVA: 0x001CC713 File Offset: 0x001CA913
	public float CreatedTime { get; }

	// Token: 0x170012CF RID: 4815
	// (get) Token: 0x06007E8A RID: 32394 RVA: 0x001CC71B File Offset: 0x001CA91B
	// (set) Token: 0x06007E8B RID: 32395 RVA: 0x001CC723 File Offset: 0x001CA923
	public float LastCheckTime { get; set; }

	// Token: 0x06007E8C RID: 32396 RVA: 0x00470AC8 File Offset: 0x0046ECC8
	public GClass1882(int count, BotCreationDataClass creationData, Action<T> callback)
	{
		this.Count = count;
		this.Data = creationData;
		this.ContinuationCallback = callback;
		this.CanBeRemoved = creationData.IsValidSpawnType(WildSpawnType.marksman);
		this.LastCheckTime = (this.CreatedTime = Time.time);
		if (GClass398.Instance.IsTraceEnable())
		{
			this.String_0 = Environment.StackTrace;
		}
	}

	// Token: 0x06007E8D RID: 32397 RVA: 0x001CC72C File Offset: 0x001CA92C
	public void OnDelayFinished()
	{
		Action<T> continuationCallback = this.ContinuationCallback;
		if (continuationCallback == null)
		{
			return;
		}
		continuationCallback((T)((object)this));
	}

	// Token: 0x06007E8E RID: 32398 RVA: 0x001CC744 File Offset: 0x001CA944
	public override string ToString()
	{
		return "creationDataId:" + this.Data.Id.ToString();
	}

	// Token: 0x04006B2E RID: 27438
	[NonSerialized]
	public string String_0;

	// Token: 0x04006B2F RID: 27439
	public readonly Action<T> ContinuationCallback;

	// Token: 0x04006B30 RID: 27440
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006B31 RID: 27441
	[CompilerGenerated]
	[NonSerialized]
	public BotCreationDataClass BotCreationDataClass;

	// Token: 0x04006B32 RID: 27442
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006B33 RID: 27443
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04006B34 RID: 27444
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;
}
