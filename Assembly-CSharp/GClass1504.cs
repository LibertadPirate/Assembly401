using System;
using System.Collections;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Audio.RadioSystem;
using EFT.GlobalEvents.AudioEvents;
using UnityEngine;

// Token: 0x02000E5A RID: 3674
public class GClass1504 : GInterface148
{
	// Token: 0x17000FDE RID: 4062
	// (get) Token: 0x060071DE RID: 29150 RVA: 0x001C467A File Offset: 0x001C287A
	public ERadioStation Station { get; }

	// Token: 0x17000FDF RID: 4063
	// (get) Token: 0x060071DF RID: 29151 RVA: 0x001C4682 File Offset: 0x001C2882
	// (set) Token: 0x060071E0 RID: 29152 RVA: 0x001C468A File Offset: 0x001C288A
	public BroadcastItemData CurrentBroadcastItem { get; set; } = new BroadcastItemData();

	// Token: 0x17000FE0 RID: 4064
	// (get) Token: 0x060071E1 RID: 29153 RVA: 0x001C4693 File Offset: 0x001C2893
	// (set) Token: 0x060071E2 RID: 29154 RVA: 0x001C469B File Offset: 0x001C289B
	public float CurrentBroadcastTime { get; set; }

	// Token: 0x17000FE1 RID: 4065
	// (get) Token: 0x060071E3 RID: 29155 RVA: 0x001C46A4 File Offset: 0x001C28A4
	// (set) Token: 0x060071E4 RID: 29156 RVA: 0x001C46AC File Offset: 0x001C28AC
	public EBroadcastState BroadcastState { get; set; }

	// Token: 0x060071E5 RID: 29157 RVA: 0x0044E00C File Offset: 0x0044C20C
	public GClass1504(ERadioStation station, BroadcastItemsContainer container, BroadcastRule rule, MonoBehaviour coroutineBehaviour)
	{
		this.Station = station;
		this.BroadcastRule_0 = rule;
		this.BroadcastGrid_0 = new BroadcastGrid(container, rule);
		this.Bool_0 = rule.restartBroadcastAfterFinished;
		this.MonoBehaviour_0 = coroutineBehaviour;
	}

	// Token: 0x060071E6 RID: 29158 RVA: 0x001C46B5 File Offset: 0x001C28B5
	public void StartBroadcast()
	{
		this.BroadcastState = EBroadcastState.Started;
		this.MonoBehaviour_0.TryStopCoroutine(ref this.Coroutine_0);
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_0());
	}

	// Token: 0x060071E7 RID: 29159 RVA: 0x001C46E6 File Offset: 0x001C28E6
	public void Pause()
	{
		this.BroadcastState = EBroadcastState.Paused;
	}

	// Token: 0x060071E8 RID: 29160 RVA: 0x001C46EF File Offset: 0x001C28EF
	public IEnumerator method_0()
	{
		do
		{
			this.BroadcastGrid_0.RebuildGrid();
			while (this.BroadcastGrid_0.Count > 0)
			{
				if (this.BroadcastState == EBroadcastState.Started)
				{
					BroadcastItemData broadcastItemData;
					if (this.CurrentBroadcastTime >= this.CurrentBroadcastItem.clipLength - this.Float_1 && this.BroadcastGrid_0.TryGetBroadcastItemData(out broadcastItemData))
					{
						if (broadcastItemData.itemType != EBroadcastItemType.None)
						{
							GlobalEventHandlerClass.CreateEvent<BroadcastItemChangedEvent>().Invoke(this.Station, broadcastItemData, this.Float_1);
						}
						this.CurrentBroadcastItem = broadcastItemData;
						this.CurrentBroadcastTime = 0f;
						this.Float_1 = this.BroadcastRule_0.GetCrossfadeDuration(this.CurrentBroadcastItem.itemType);
						this.Float_0 = Time.realtimeSinceStartup;
					}
					if (this.CurrentBroadcastItem.clipLength > 0f)
					{
						this.CurrentBroadcastTime = Time.realtimeSinceStartup - this.Float_0;
					}
				}
				yield return null;
			}
			yield return null;
		}
		while (this.BroadcastState == EBroadcastState.Started && this.Bool_0);
		yield break;
	}

	// Token: 0x060071E9 RID: 29161 RVA: 0x001C46FE File Offset: 0x001C28FE
	public void StopBroadcast()
	{
		this.BroadcastState = EBroadcastState.Stopped;
		if (this.MonoBehaviour_0 != null)
		{
			this.MonoBehaviour_0.TryStopCoroutine(ref this.Coroutine_0);
		}
	}

	// Token: 0x040062BB RID: 25275
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040062BC RID: 25276
	[NonSerialized]
	public BroadcastGrid BroadcastGrid_0;

	// Token: 0x040062BD RID: 25277
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x040062BE RID: 25278
	[NonSerialized]
	public BroadcastRule BroadcastRule_0;

	// Token: 0x040062BF RID: 25279
	[NonSerialized]
	public float Float_0;

	// Token: 0x040062C0 RID: 25280
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x040062C1 RID: 25281
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x040062C2 RID: 25282
	[CompilerGenerated]
	[NonSerialized]
	public ERadioStation EradioStation_0;

	// Token: 0x040062C3 RID: 25283
	[CompilerGenerated]
	[NonSerialized]
	public BroadcastItemData BroadcastItemData_0;

	// Token: 0x040062C4 RID: 25284
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x040062C5 RID: 25285
	[CompilerGenerated]
	[NonSerialized]
	public EBroadcastState EbroadcastState_0;
}
