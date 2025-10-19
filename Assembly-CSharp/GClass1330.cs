using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnimationEventSystem;

// Token: 0x02000D89 RID: 3465
public class GClass1330 : GClass1328, GInterface137, IStateBehaviour
{
	// Token: 0x17000F17 RID: 3863
	// (get) Token: 0x06006A58 RID: 27224 RVA: 0x001BEE70 File Offset: 0x001BD070
	// (set) Token: 0x06006A59 RID: 27225 RVA: 0x001BEE78 File Offset: 0x001BD078
	public AnimationEventsContainer EventsContainer
	{
		get
		{
			return this.EventsContainer;
		}
		set
		{
			this.EventsContainer = value;
		}
	}

	// Token: 0x17000F18 RID: 3864
	// (get) Token: 0x06006A5A RID: 27226 RVA: 0x001BEE81 File Offset: 0x001BD081
	public int FullNameHash
	{
		get
		{
			return this.FullNameHash;
		}
	}

	// Token: 0x06006A5B RID: 27227 RVA: 0x001BEE89 File Offset: 0x001BD089
	public GClass1330()
	{
		this.EventsContainer = new AnimationEventsContainer();
	}

	// Token: 0x06006A5C RID: 27228 RVA: 0x001BEE9C File Offset: 0x001BD09C
	public override void ResetCache()
	{
		base.ResetCache();
		this.EventsContainer.ResetCache();
	}

	// Token: 0x06006A5D RID: 27229 RVA: 0x0042D744 File Offset: 0x0042B944
	public override GClass1328 Clone()
	{
		GClass1330 gclass = new GClass1330();
		gclass.FullName = this.FullName;
		gclass.FullNameHash = this.FullNameHash;
		gclass.EventsContainer = (this.EventsContainer.Clone() as AnimationEventsContainer);
		if (this.AnimationEvents != null)
		{
			gclass.AnimationEvents = new List<AnimationEvent>(this.AnimationEvents.Count);
			for (int i = 0; i < this.AnimationEvents.Count; i++)
			{
				gclass.AnimationEvents.Add(this.AnimationEvents[i].Clone() as AnimationEvent);
			}
		}
		return gclass;
	}

	// Token: 0x06006A5E RID: 27230 RVA: 0x0042D7DC File Offset: 0x0042B9DC
	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(this.FullName);
		writer.Write(this.FullNameHash);
		if (this.AnimationEvents == null)
		{
			writer.Write(0);
			return;
		}
		writer.Write((short)this.AnimationEvents.Count);
		for (int i = 0; i < this.AnimationEvents.Count; i++)
		{
			this.AnimationEvents[i].Serialize(writer);
		}
	}

	// Token: 0x06006A5F RID: 27231 RVA: 0x0042D84C File Offset: 0x0042BA4C
	public override void Deserialize(BinaryReader reader)
	{
		this.FullName = reader.ReadString();
		this.FullNameHash = reader.ReadInt32();
		short num = reader.ReadInt16();
		if (num == 0)
		{
			this.AnimationEvents = new List<AnimationEvent>();
			return;
		}
		this.AnimationEvents = new List<AnimationEvent>((int)num);
		for (int i = 0; i < (int)num; i++)
		{
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.Deserialize(reader);
			this.AnimationEvents.Add(animationEvent);
		}
	}

	// Token: 0x06006A60 RID: 27232 RVA: 0x001BEEAF File Offset: 0x001BD0AF
	public override bool Equals(object obj)
	{
		return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1330)obj)));
	}

	// Token: 0x06006A61 RID: 27233 RVA: 0x0042D8B8 File Offset: 0x0042BAB8
	public override int GetHashCode()
	{
		return (((this.FullName != null) ? this.FullName.GetHashCode() : 0) * 397 ^ this.FullNameHash) * 397 ^ ((this.AnimationEvents != null) ? this.AnimationEvents.GetHashCode() : 0);
	}

	// Token: 0x06006A62 RID: 27234 RVA: 0x001BEEDD File Offset: 0x001BD0DD
	public override void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.EventsContainer.OnStateEnter(fastAnimatorProcessor, layerInfo, layerIndex, this.AnimationEvents);
	}

	// Token: 0x06006A63 RID: 27235 RVA: 0x001BEEF3 File Offset: 0x001BD0F3
	public override void OnStateUpdate(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.EventsContainer.OnStateUpdate(fastAnimatorProcessor, layerInfo, layerIndex, this.AnimationEvents);
	}

	// Token: 0x06006A64 RID: 27236 RVA: 0x001BEF09 File Offset: 0x001BD109
	public override void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
		this.EventsContainer.OnStateExit(fastAnimatorProcessor, layerInfo, layerIndex, this.AnimationEvents);
	}

	// Token: 0x06006A65 RID: 27237 RVA: 0x001BEF1F File Offset: 0x001BD11F
	public override void OnStateMove(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x06006A66 RID: 27238 RVA: 0x0042D908 File Offset: 0x0042BB08
	public bool method_0(GClass1330 other)
	{
		return this.AnimationEvents == null == (other.AnimationEvents == null) && (this.AnimationEvents == null || this.AnimationEvents.SequenceEqual(other.AnimationEvents)) && this.FullName == other.FullName && this.FullNameHash == other.FullNameHash;
	}

	// Token: 0x04005D7C RID: 23932
	public string FullName;

	// Token: 0x04005D7D RID: 23933
	public int FullNameHash;

	// Token: 0x04005D7E RID: 23934
	public AnimationEventsContainer EventsContainer;

	// Token: 0x04005D7F RID: 23935
	public List<AnimationEvent> AnimationEvents;
}
