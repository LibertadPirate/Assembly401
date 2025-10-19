using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001C2B RID: 7211
[JsonObject(MemberSerialization.OptIn)]
public class GClass3615
{
	// Token: 0x170025AA RID: 9642
	// (get) Token: 0x0600DAA0 RID: 55968 RVA: 0x00208B22 File Offset: 0x00206D22
	// (set) Token: 0x0600DAA1 RID: 55969 RVA: 0x00208B2A File Offset: 0x00206D2A
	[JsonProperty("playback")]
	public GClass3616 Playback { get; set; }

	// Token: 0x170025AB RID: 9643
	// (get) Token: 0x0600DAA2 RID: 55970 RVA: 0x00208B33 File Offset: 0x00206D33
	public IEnumerable<MongoID> Children
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x0600DAA3 RID: 55971 RVA: 0x00580FB4 File Offset: 0x0057F1B4
	[JsonConstructor]
	public GClass3615([JsonProperty("id")] MongoID id, [JsonProperty("type")] GClass3615.EBackendDialogNodeType type, [JsonProperty("outputs")] MongoID[] outputs, [JsonProperty("text")] string text, [JsonProperty("clientIcon")] string iconType, [JsonProperty("random")] uint? random, [JsonProperty("conditionGroup")] GClass3603 mainCondition, [JsonProperty("actions")] IReadOnlyList<GClass3629> actions, [JsonProperty("checkpointType")] GClass3666.ESaveStateType checkpointType, [JsonProperty("playback")] GClass3616 playback)
	{
		this.ID = id;
		this.Type = type;
		this.IsSplitter = (this.Type == GClass3615.EBackendDialogNodeType.Splitter);
		this.MongoID_0 = outputs;
		this.Text = text;
		this.CheckpointType = checkpointType;
		this.Playback = playback;
		this.Random = random;
		this.MainCondition = mainCondition;
		this.Actions = actions;
		if (iconType.IsNullOrEmpty())
		{
			this.IconType = new GClass3666.EDialogLineIconType?(GClass3666.EDialogLineIconType.DialogBubble);
			return;
		}
		GClass3666.EDialogLineIconType value;
		if (GClass866<GClass3666.EDialogLineIconType>.TryDeserializeValue(iconType, out value))
		{
			this.IconType = new GClass3666.EDialogLineIconType?(value);
			return;
		}
		Debug.LogWarning(string.Format("Failed to parse IconType '{0}' for dialog node {1}. Using default DialogBubble.", iconType, id));
		this.IconType = new GClass3666.EDialogLineIconType?(GClass3666.EDialogLineIconType.DialogBubble);
	}

	// Token: 0x0600DAA4 RID: 55972 RVA: 0x00581078 File Offset: 0x0057F278
	public void Init(IReadOnlyList<GClass3600> connections)
	{
		this.List_0.Clear();
		MongoID[] mongoID_ = this.MongoID_0;
		for (int i = 0; i < mongoID_.Length; i++)
		{
			GClass3615.Class2611 @class = new GClass3615.Class2611();
			@class.output = mongoID_[i];
			GClass3600 gclass = connections.First(new Func<GClass3600, bool>(@class.method_0));
			this.List_0.Add(gclass.TargetID);
		}
	}

	// Token: 0x0600DAA5 RID: 55973 RVA: 0x00208B3B File Offset: 0x00206D3B
	public void SetAnimationData(GClass3616 animationData)
	{
		this.Playback = animationData;
	}

	// Token: 0x0400A737 RID: 42807
	[JsonProperty("id")]
	public readonly MongoID ID;

	// Token: 0x0400A738 RID: 42808
	[JsonProperty("type")]
	public readonly GClass3615.EBackendDialogNodeType Type;

	// Token: 0x0400A739 RID: 42809
	[JsonProperty("text")]
	public readonly string Text;

	// Token: 0x0400A73A RID: 42810
	[JsonProperty("clientIcon")]
	public readonly GClass3666.EDialogLineIconType? IconType;

	// Token: 0x0400A73B RID: 42811
	[JsonProperty("checkpointType")]
	public readonly GClass3666.ESaveStateType CheckpointType;

	// Token: 0x0400A73C RID: 42812
	[JsonProperty("random")]
	public readonly uint? Random;

	// Token: 0x0400A73D RID: 42813
	[JsonProperty("conditionGroup")]
	public readonly GClass3603 MainCondition;

	// Token: 0x0400A73E RID: 42814
	[JsonProperty("actions")]
	public readonly IReadOnlyList<GClass3629> Actions;

	// Token: 0x0400A73F RID: 42815
	[CompilerGenerated]
	[NonSerialized]
	public GClass3616 Gclass3616_0;

	// Token: 0x0400A740 RID: 42816
	public readonly bool IsSplitter;

	// Token: 0x0400A741 RID: 42817
	[JsonProperty("outputs")]
	public MongoID[] MongoID_0;

	// Token: 0x0400A742 RID: 42818
	[NonSerialized]
	public List<MongoID> List_0 = new List<MongoID>();

	// Token: 0x020032EE RID: 13038
	[JsonConverter(typeof(GClass1866<GClass3615.EBackendDialogNodeType>))]
	public enum EBackendDialogNodeType
	{
		// Token: 0x040110B9 RID: 69817
		[GAttribute24("splitter")]
		Splitter,
		// Token: 0x040110BA RID: 69818
		[GAttribute24("npc")]
		Npc,
		// Token: 0x040110BB RID: 69819
		[GAttribute24("player")]
		Player
	}

	// Token: 0x020032EF RID: 13039
	[CompilerGenerated]
	public class Class2611
	{
		// Token: 0x0601466C RID: 83564 RVA: 0x00255B1D File Offset: 0x00253D1D
		public bool method_0(GClass3600 con)
		{
			return con.ID == this.output;
		}

		// Token: 0x040110BC RID: 69820
		public MongoID output;
	}
}
