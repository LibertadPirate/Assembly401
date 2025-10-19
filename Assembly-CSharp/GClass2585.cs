using System;
using System.Collections;
using System.Collections.Generic;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;

// Token: 0x02001529 RID: 5417
public class GClass2585 : IDisposable
{
	// Token: 0x0600AC59 RID: 44121 RVA: 0x00502808 File Offset: 0x00500A08
	public GClass2585(SpatialAudioSystem spatialSystem, Transform listenerTransform, float maxDistance = 100f, int framesToProcess = 30)
	{
		this.SpatialAudioSystem_0 = spatialSystem;
		this.Transform_0 = listenerTransform;
		this.Float_0 = maxDistance * maxDistance;
		this.Int_2 = framesToProcess;
		this.Int_3 = 10;
	}

	// Token: 0x17001A32 RID: 6706
	// (get) Token: 0x0600AC5A RID: 44122 RVA: 0x001EA7DF File Offset: 0x001E89DF
	public int RegisteredContainersCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17001A33 RID: 6707
	// (get) Token: 0x0600AC5B RID: 44123 RVA: 0x001EA7EC File Offset: 0x001E89EC
	public bool Boolean_0
	{
		get
		{
			return this.Dictionary_1.Count >= this.Int_3;
		}
	}

	// Token: 0x0600AC5C RID: 44124 RVA: 0x00502864 File Offset: 0x00500A64
	public void StartWork()
	{
		this.Bool_0 = true;
		StaticManager instance = StaticManager.Instance;
		if (instance != null)
		{
			this.Coroutine_0 = instance.StartCoroutine(this.method_3());
		}
	}

	// Token: 0x0600AC5D RID: 44125 RVA: 0x0050289C File Offset: 0x00500A9C
	public void StopWork()
	{
		this.Bool_0 = false;
		StaticManager instance = StaticManager.Instance;
		if (this.Coroutine_0 != null & instance != null)
		{
			instance.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
		}
	}

	// Token: 0x0600AC5E RID: 44126 RVA: 0x005028DC File Offset: 0x00500ADC
	public void RegisterPlayer(IPlayer observer, bool forceActivate = true)
	{
		if (this.Dictionary_0.ContainsKey(observer.Id))
		{
			return;
		}
		observer.OnIPlayerDeadOrUnspawn += this.method_1;
		SourceContainerClass container;
		if (!this.SpatialAudioSystem_0.TryGetPlayerAudioContainer(observer.Id, out container))
		{
			return;
		}
		this.RegisterContainer(observer.Id, container, forceActivate);
	}

	// Token: 0x0600AC5F RID: 44127 RVA: 0x001EA804 File Offset: 0x001E8A04
	public void UnregisterPlayer(IPlayer player)
	{
		player.OnIPlayerDeadOrUnspawn -= this.method_1;
		this.UnregisterContainer(player.Id);
	}

	// Token: 0x0600AC60 RID: 44128 RVA: 0x00502934 File Offset: 0x00500B34
	public void RegisterContainer(int playerID, SourceContainerClass container, bool forceActivate = true)
	{
		if (this.Dictionary_0.ContainsKey(playerID))
		{
			return;
		}
		this.Dictionary_0[playerID] = container;
		this.List_0.Add(container);
		this.method_0();
		this.method_2();
		if (!this.Bool_0 && forceActivate)
		{
			this.StartWork();
		}
	}

	// Token: 0x0600AC61 RID: 44129 RVA: 0x00502988 File Offset: 0x00500B88
	public void UnregisterContainer(int playerID)
	{
		SourceContainerClass sourceContainerClass;
		if (!this.Dictionary_0.TryGetValue(playerID, out sourceContainerClass))
		{
			return;
		}
		this.List_0.Remove(sourceContainerClass);
		this.Dictionary_1.Remove(sourceContainerClass.ID);
		this.Dictionary_0.Remove(playerID);
		this.method_5(sourceContainerClass, true);
		this.method_0();
		this.method_2();
	}

	// Token: 0x0600AC62 RID: 44130 RVA: 0x001EA824 File Offset: 0x001E8A24
	public void method_0()
	{
		this.Int_5 = Mathf.CeilToInt((float)this.RegisteredContainersCount / (float)this.Int_2);
	}

	// Token: 0x0600AC63 RID: 44131 RVA: 0x001EA840 File Offset: 0x001E8A40
	public void method_1(IPlayer player)
	{
		this.UnregisterPlayer(player);
	}

	// Token: 0x0600AC64 RID: 44132 RVA: 0x005029E8 File Offset: 0x00500BE8
	public void method_2()
	{
		float t = (float)this.RegisteredContainersCount / 20f;
		this.Int_3 = (int)Mathf.Lerp(20f, 10f, t);
	}

	// Token: 0x0600AC65 RID: 44133 RVA: 0x001EA849 File Offset: 0x001E8A49
	public IEnumerator method_3()
	{
		this.Int_4 = 0;
		while (this.Bool_0 && this.RegisteredContainersCount > 0)
		{
			int num = 0;
			while (num < this.Int_5 && this.Int_4 < this.RegisteredContainersCount)
			{
				SourceContainerClass sourceContainerClass = this.List_0[this.Int_4];
				bool isOutOfHearingRange = sourceContainerClass.IsOutOfHearingRange;
				this.method_7(sourceContainerClass, isOutOfHearingRange);
				this.method_4(sourceContainerClass, isOutOfHearingRange);
				this.Int_4++;
				num++;
			}
			if (this.Int_4 >= this.RegisteredContainersCount)
			{
				this.Int_4 = 0;
			}
			yield return null;
		}
		this.Bool_0 = false;
		yield break;
	}

	// Token: 0x0600AC66 RID: 44134 RVA: 0x00502A1C File Offset: 0x00500C1C
	public void method_4(SourceContainerClass checkedContainer, bool isOutOfHearingRange)
	{
		int id = checkedContainer.ID;
		if (isOutOfHearingRange || checkedContainer.IsPlaying)
		{
			return;
		}
		RoomPair roomPair;
		if (!this.Dictionary_1.ContainsKey(id) && !this.SpatialAudioSystem_0.IsSourceInListenerRoom(checkedContainer) && !this.SpatialAudioSystem_0.TryGetMatchingRoomPair(checkedContainer.CurrentAudioRoom, out roomPair))
		{
			return;
		}
		float num = this.method_6(checkedContainer);
		if (!GClass2313.IsInRange(num, this.Float_0) && !this.Dictionary_1.ContainsKey(id))
		{
			this.method_5(checkedContainer, false);
			return;
		}
		if (this.Boolean_0)
		{
			int num2 = -1;
			foreach (KeyValuePair<int, SourceContainerClass> keyValuePair in this.Dictionary_1)
			{
				int num3;
				SourceContainerClass sourceContainerClass;
				keyValuePair.Deconstruct(out num3, out sourceContainerClass);
				SourceContainerClass sourceContainerClass2 = sourceContainerClass;
				if (GClass2313.IsInRange(sourceContainerClass2.CurrentPosition, this.Float_0))
				{
					this.method_5(sourceContainerClass2, true);
				}
				else
				{
					float num4 = this.method_6(sourceContainerClass2);
					if (num < num4)
					{
						num2 = sourceContainerClass2.ID;
						break;
					}
				}
			}
			bool enabled;
			if (enabled = (num2 > -1))
			{
				this.method_5(this.Dictionary_1[num2], false);
				this.Dictionary_1.Remove(num2);
				this.Dictionary_1[id] = checkedContainer;
			}
			this.method_5(checkedContainer, enabled);
			return;
		}
		this.method_5(checkedContainer, true);
		this.Dictionary_1[id] = checkedContainer;
	}

	// Token: 0x0600AC67 RID: 44135 RVA: 0x00502B8C File Offset: 0x00500D8C
	public void method_5(SourceContainerClass container, bool enabled)
	{
		for (int i = 0; i < container.Count; i++)
		{
			BetterSource betterSource = container[i];
			bool muted = container.IsSourceAllowedLimit(betterSource.GetInstanceID()) && !enabled;
			betterSource.Mute(muted);
		}
	}

	// Token: 0x0600AC68 RID: 44136 RVA: 0x001EA858 File Offset: 0x001E8A58
	public float method_6(SourceContainerClass container)
	{
		return Vector3.SqrMagnitude(container.CurrentPosition - this.Transform_0.position);
	}

	// Token: 0x0600AC69 RID: 44137 RVA: 0x001EA875 File Offset: 0x001E8A75
	public void method_7(SourceContainerClass container, bool isOutOfHearingRange)
	{
		if (isOutOfHearingRange)
		{
			this.SpatialAudioSystem_0.PauseContainerUpdate(container.ID);
			return;
		}
		this.SpatialAudioSystem_0.ResumeContainerUpdate(container.ID);
	}

	// Token: 0x0600AC6A RID: 44138 RVA: 0x001EA89D File Offset: 0x001E8A9D
	public void Dispose()
	{
		this.StopWork();
	}

	// Token: 0x04008A7C RID: 35452
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x04008A7D RID: 35453
	[NonSerialized]
	public const int Int_1 = 10;

	// Token: 0x04008A7E RID: 35454
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04008A7F RID: 35455
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04008A80 RID: 35456
	[NonSerialized]
	public int Int_2;

	// Token: 0x04008A81 RID: 35457
	[NonSerialized]
	public int Int_3;

	// Token: 0x04008A82 RID: 35458
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008A83 RID: 35459
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008A84 RID: 35460
	[NonSerialized]
	public int Int_4;

	// Token: 0x04008A85 RID: 35461
	[NonSerialized]
	public int Int_5;

	// Token: 0x04008A86 RID: 35462
	[NonSerialized]
	public Dictionary<int, SourceContainerClass> Dictionary_0 = new Dictionary<int, SourceContainerClass>();

	// Token: 0x04008A87 RID: 35463
	[NonSerialized]
	public List<SourceContainerClass> List_0 = new List<SourceContainerClass>();

	// Token: 0x04008A88 RID: 35464
	[NonSerialized]
	public Dictionary<int, SourceContainerClass> Dictionary_1 = new Dictionary<int, SourceContainerClass>();

	// Token: 0x04008A89 RID: 35465
	[NonSerialized]
	public Coroutine Coroutine_0;
}
